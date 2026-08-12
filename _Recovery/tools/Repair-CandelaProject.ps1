# Re-applies all build fixes to the freshly regenerated Candela project.
param([string]$Src = "D:\Projects\Candela\_Recovery\src")

$p = "$Src\Candela\Candela.csproj"
$t = Get-Content $p -Raw

# SDK + target framework
$t = $t -replace 'Sdk="Microsoft\.NET\.Sdk\.WindowsDesktop"', 'Sdk="Microsoft.NET.Sdk"'
$t = [regex]::Replace($t, '\s*<UseWindowsForms>True</UseWindowsForms>', '')
$t = $t -replace '<TargetFramework>net\d+</TargetFramework>', '<TargetFramework>net462</TargetFramework>'

# Strip absolute HintPaths
$t = [regex]::Replace($t, '(?s)\s*<HintPath>C:\\Program Files\\dotnet[^<]*</HintPath>', '')
$t = [regex]::Replace($t, '(?s)\s*<HintPath>C:\\WINDOWS\\Microsoft\.NET[^<]*</HintPath>', '')

# First-party binary refs -> project refs
foreach ($fp in @("Model","DAL","Utility","SMSUtility","EncryptionClassLibrary","LsUserControls")) {
  $pat = '(?s)<Reference Include="' + $fp + '">\s*<HintPath>[^<]*</HintPath>\s*</Reference>'
  $rep = '<ProjectReference Include="..\' + $fp + '\' + $fp + '.csproj" />'
  $t = [regex]::Replace($t, $pat, $rep)
}

# WMPLib plain refs out (shim replaces them)
$t = $t -replace '\s*<Reference Include="AxInterop\.WMPLib" />', ''
$t = $t -replace '\s*<Reference Include="Interop\.WMPLib" />', ''

# WinForms + Drawing + shim reference
if ($t -notmatch 'System\.Windows\.Forms') {
  $t = $t -replace '(<ItemGroup>\s*<Reference Include="Microsoft\.VisualBasic" ?/?>)', ("<ItemGroup>`n    <Reference Include=`"System.Windows.Forms`" />`n    <Reference Include=`"System.Drawing`" />`n    <Reference Include=`"Microsoft.VisualBasic`" />")
}
$t = $t -replace '</Project>', ("  <ItemGroup>`n    <ProjectReference Include=`"..\AxWMPLibShim\AxWMPLibShim.csproj`" />`n  </ItemGroup>`n</Project>")
Set-Content $p $t -Encoding UTF8
"csproj patched"

# Strip [OptionText] everywhere (invalid on delegates in C#)
$stripped = 0
Get-ChildItem "$Src\Candela" -Recurse -Filter *.cs | ForEach-Object {
  $c = [System.IO.File]::ReadAllText($_.FullName)
  if ($c -match '\[OptionText\]') {
    $c = [regex]::Replace($c, '\s*\[OptionText\]', '')
    [System.IO.File]::WriteAllText($_.FullName, $c, [System.Text.Encoding]::UTF8)
    $script:stripped++
  }
}
"OptionText stripped from $stripped files"

# Fix catch(object) -> catch(Exception)
$cfixed = 0
Get-ChildItem "$Src\Candela" -Recurse -Filter *.cs | ForEach-Object {
  $c = [System.IO.File]::ReadAllText($_.FullName)
  if ($c -match 'catch \(object \w+\)') {
    $c = [regex]::Replace($c, 'catch \(object (\w+)\)', 'catch (Exception $1)')
    [System.IO.File]::WriteAllText($_.FullName, $c, [System.Text.Encoding]::UTF8)
    $script:cfixed++
  }
}
"catch(object) fixed in $cfixed files"

# Remove base.Finalize() calls (CS0250)
$ffixed = 0
Get-ChildItem "$Src\Candela" -Recurse -Filter *.cs | ForEach-Object {
  $c = [System.IO.File]::ReadAllText($_.FullName)
  if ($c -match 'base\.Finalize\(\);') {
    $c = [regex]::Replace($c, '\s*base\.Finalize\(\);', '')
    [System.IO.File]::WriteAllText($_.FullName, $c, [System.Text.Encoding]::UTF8)
    $script:ffixed++
  }
}
"Finalize removed in $ffixed files"

# Remove _002Ector artifacts
$xfixed = 0
Get-ChildItem "$Src\Candela" -Recurse -Filter *.cs | ForEach-Object {
  $c = [System.IO.File]::ReadAllText($_.FullName)
  if ($c -match '_002Ector') {
    $c = [regex]::Replace($c, '\s*base\._002Ector\(\);', '')
    $c = [regex]::Replace($c, '\s*\(\([A-Za-z0-9_.]+\)this\)\._002Ector\(\);', '')
    [System.IO.File]::WriteAllText($_.FullName, $c, [System.Text.Encoding]::UTF8)
    $script:xfixed++
  }
}
"_002Ector removed in $xfixed files"
