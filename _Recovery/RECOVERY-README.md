# Candela RMS — Source Code Recovery

Recovered from `Candela RMS Trial Ver-12029 64-Bit.msi` by decompilation (ILSpy 11) on 2026-08-12.
The original binaries shipped with full PDB symbol files, so the recovered code retains original
variable/method names and structure (converted VB.NET -> C#).

## Layout

- `src\Candela.slnx` — full solution, **builds clean: 0 errors** (Debug + Release)
- `src\Candela\` — main WinForms app (Candela.exe, ~1,560 files)
- `src\DAL\`, `src\Model\`, `src\Utility\`, `src\EncryptionClassLibrary\`, `src\LsUserControls\`, `src\SMSUtility\` — libraries
- `src\Autoalert\`, `src\CandelaAuto\`, `src\ConfigMessagingUtility\`, `src\Program\`, `src\CustomActionData\` — utility apps
- `src\Candela.XmlSerializers\`, `src\DAL.XmlSerializers\` — sgen serializer assemblies
- `src\AxWMPLibShim\` — small handwritten replacement for the aximp-generated WMP ActiveX wrapper (build tooling not available)
- `src\CandelaLicenseGen\` — **rebuilt license key generator** (see below)
- `extracted\` — everything unpacked from the MSI: original binaries, 62 report files (.rpt/.rdlc),
  5 SQL Server database backups (`Databases\*.bak`: blank/garments/general/medicine/shoes),
  security XMLs (`CandelaObjects\`), config scripts

## Building

- Requires: .NET SDK 10 + `Microsoft.NETFramework.ReferenceAssemblies` (restored via NuGet automatically).
- All projects target **.NET Framework 4.6.2** (in-place compatible superset of the original 4.5.1).
  Open `src\Candela.slnx` in Visual Studio 2022 17.12+, or: `dotnet build src\Candela.slnx`
- Deploy with the third-party DLLs from `extracted\` (Janus, Crystal Reports runtime, ReportViewer, etc.)
  and restore one of the database backups to SQL Server.

## License system (recovered)

License check lives in `DAL.RegisterProductDAL.ValidateCandelaLicense` / `RegisterProduct`.

- **Fingerprint** (generated on the client machine): `Rijndael-Encrypt("MAC1,MAC2,MotherboardSerial, MotherboardSerial", key="f")` as hex.
  Candela shows this on the registration form and can write `Registration\Fingerprint.txt`.
- **Registration key** (4 lines, CRLF): each line is `Rijndael-Encrypt(component, "f")` in hex:
  line 1 = MAC1, line 2 = MAC2, line 3 = Motherboard serial, line 4 = mother serial again (stored as CANDELA_ID3).
  Validation passes if ANY of MAC1/MAC2/motherboard matches the machine.
- **Crypto**: AES-128 (Rijndael), CBC, PKCS7. Key = `"f"` zero-padded to 16 bytes.
  IV = `"%1Az=-@qT"` zero-padded to 16 bytes. Same scheme protects `tblRCMSConfiguration` values
  (e.g. connection strings, feature flags like `EnableFBRIntegration`).

### CandelaLicenseGen usage (rebuilt key generator)

`dist\LicenseGenerator\CandelaLicenseGen.exe` (or build `src\CandelaLicenseGen`):

```
CandelaLicenseGen decrypt <hex>                -> plaintext
CandelaLicenseGen encrypt "text"               -> hex
CandelaLicenseGen fingerprint                  -> this PC's fingerprint (plain + encrypted)
CandelaLicenseGen gen <fingerprintHex|file> [--out keyfile.txt]
                                               -> 4-line registration key for that PC
CandelaLicenseGen verify <keyfile>             -> check key against this PC
```

Workflow: on the client PC run Candela -> registration screen shows/copies the fingerprint ->
run `CandelaLicenseGen gen Fingerprint.txt --out key.txt` -> load `key.txt` in the client's
registration screen (Browse). Verified round-trip on this machine: key generated -> `verify` reports VALID.

## Decompilation fixes applied (behavior-preserving)

- VB member named same as its class (illegal in C#) renamed:
  `AlternateBarcode.AlternateBarcode -> AlternateBarcodeValue`, `BlockProducts.BlockProducts -> IsBlocked`,
  `ProductPrice.ProductPrice -> Price`, `Discount.Discount -> DiscountValue`,
  `WastageType.WastageType -> WastageTypeName`, `Product.Product -> ProductObj` (call sites updated).
- `catch(object)` -> `catch(Exception)`; `base.Finalize()`/`Me.Finalize()` removed; `base._002Ector()` removed;
  SoapException/SoapHeaderException catch order corrected; VB Nothing-self-concat locals initialized;
  ~20 VB closure lambdas that ILSpy could not emit were reconstructed from the original IL byte-for-byte
  (frmMenu, frmKitchenDisplay, frmChangeAssemblyItems, frmProductsShifting, frmSaleAndReturn, SaleAndReturnDAL).
- Async state machines decompiled raw (ILSpy `AsyncAwait=false`) for correctness.

## Not recovered (were never in the installer)

- Any separate internal tools not shipped (but the license generator is now rebuilt as CandelaLicenseGen).
- Report designer source (.rpt files are compiled reports — editable with Crystal Reports designer).
- The MSI installer source (rebuild with any MSI/WiX tool; payload is in `extracted\`).
