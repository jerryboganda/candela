# Fixes CS1061 call sites for VB-decompiled properties that were renamed
# because C# forbids member names equal to the enclosing type name.
# Usage: dotnet build ... 2>&1 | Tee to build.log ; then run this with the log.
param(
  [string]$BuildLog = "D:\Projects\Candela\_Recovery\build.log"
)

$map = @{
  'BlockProducts'  = 'IsBlocked'
  'Discount'       = 'DiscountValue'
  'ProductPrice'   = 'Price'
  'AlternateBarcode' = 'AlternateBarcodeValue'
  'WastageType'    = 'WastageTypeName'
  'Product'        = 'ProductObj'
}

$lines = Get-Content $BuildLog
$fixed = 0
foreach ($l in $lines) {
  if ($l -match '^(?<file>[A-Za-z]:[^(]+)\((?<line>\d+),(?<col>\d+)\): error CS1061: ''(?<type>\w+)'' does not contain a definition for ''(?<member>\w+)''') {
    $file = $Matches['file']; $ln = [int]$Matches['line']; $col = [int]$Matches['col']
    $type = $Matches['type']; $member = $Matches['member']
    if ($type -ne $member -or -not $map.ContainsKey($type)) { continue }
    $newName = $map[$type]
    if (-not (Test-Path $file)) { continue }
    $content = [System.IO.File]::ReadAllLines($file)
    if ($ln -gt $content.Count) { continue }
    $text = $content[$ln - 1]
    # find '.member' occurrences; pick the one closest to reported col (1-based, at the identifier)
    $idxs = @()
    $rx = [regex]('\.' + [regex]::Escape($member) + '\b')
    foreach ($mm in $rx.Matches($text)) { $idxs += $mm.Index }
    if ($idxs.Count -eq 0) { continue }
    # identifier starts at dot+1; reported col may point at receiver expression start or the dot; choose nearest
    $best = $idxs | Sort-Object { [Math]::Abs(($_ + 2) - $col) } | Select-Object -First 1
    $content[$ln - 1] = $text.Substring(0, $best) + '.' + $newName + $text.Substring($best + 1 + $member.Length)
    [System.IO.File]::WriteAllLines($file, $content)
    $fixed++
  }
}
"Fixed $fixed call sites"
