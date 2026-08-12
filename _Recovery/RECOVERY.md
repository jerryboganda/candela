# CANDELA RMS — COMPLETE RECOVERY DOCUMENTATION

> **Purpose:** This file is the single source of truth for any AI agent or developer continuing
> this project. It documents what was recovered, how, the architecture, the licensing system,
> how to build/run/deploy, and every gotcha encountered. Read this before doing anything else.

**Recovery date:** 2026-08-12/13 · **Recovered by:** GitHub Copilot CLI (Kimi K3) · **Tool:** ILSpy 11.0.0.9375
**Source:** `Candela RMS Trial Ver-12029 64-Bit.msi` (the only artifact that survived a fire; no source backup existed)

---

## 1. WHAT WAS RECOVERED (and what was not)

| Artifact | Where | State |
|---|---|---|
| **Complete source code** | `_Recovery\src\` | ✅ 19 projects, builds clean (Debug + Release, 0 errors) |
| **Rebuilt Candela.exe** | `_Recovery\RunCandela\Candela.exe` | ✅ Runs, logs in, fully licensed |
| **License key generator** | `_Recovery\src\CandelaLicenseGen\` (CLI) + `_Recovery\src\CandelaLicenseGen.Gui\` (GUI) | ✅ Byte-identical output, validated against app's own crypto |
| **Your license** | `_Recovery\License\` | ✅ Applied, expiry 9999-12-31 |
| **5 database backups** | `_Recovery\extracted\Databases\*.bak` | ✅ `CandelaBlank.bak` restored as DB `Candela` |
| **62 reports** (.rpt/.rdlc) | `_Recovery\extracted\Reports\` | ✅ (compiled reports — edit with Crystal Reports designer) |
| **Security/config XMLs** | `_Recovery\extracted\CandelaObjects\` | ✅ RCMSKeys.xml, SecurityForms.xml, etc. |
| **All 3rd-party DLLs** | `_Recovery\extracted\` (root) | ✅ Janus, Crystal, ReportViewer, Newtonsoft, itextsharp, etc. |
| ~~Original VB.NET source~~ | — | ❌ Lost forever; recovered as **C#** via decompiler |
| ~~Installer project~~ | — | ❌ Not in MSI payload; rebuild with WiX/InstallShield |
| ~~Report .rpt source~~ | — | ❌ Only compiled .rpt files exist |

**Lucky break:** the MSI shipped with `.pdb` debug symbols (`Candela.pdb`, `DAL.pdb`, `Model.pdb`,
`Utility.pdb`), so ILSpy recovered **original variable/method/type names** — the recovered code is
very close to the original (just converted VB.NET → C#).

---

## 2. ARCHITECTURE

Candela RMS is a **.NET Framework 4.5.1 WinForms** app (retargeted to **4.6.2** — in-place compatible).
Original language was **VB.NET**; recovered code is C#.

### Project dependency graph (build order)

```
EncryptionClassLibrary          (crypto: Rijndael/AES, key "f", IV "%1Az=-@qT")
SMSUtility                      (no deps)
Utility                         (→ EncryptionClassLibrary)          [SymmetricEncryption wrapper lives here]
Model                           (→ Utility, Newtonsoft.Json)
DAL                             (→ Model, Utility, SMSUtility, EncryptionClassLibrary, Neodynamic barcode, JsonFx)
LsUserControls                  (→ Utility, MySql.Data)
Candela (MAIN EXE)              (→ DAL, Model, Utility, EncryptionClassLibrary, LsUserControls, AxWMPLibShim,
                                 Janus, Crystal, ReportViewer, SMO, WebServices3, POS, Oracle, Hana, ...)
Candela.XmlSerializers          (→ Candela)     [sgen-generated; optional perf]
DAL.XmlSerializers              (→ DAL)         [sgen-generated; optional perf]
Autoalert / CandelaAuto         (→ DAL, Utility, EncryptionClassLibrary)  [background utility EXEs]
ConfigMessagingUtility          (→ EncryptionClassLibrary)               [service-broker config tool]
CustomActionData / Program      (installer helpers)
CandelaLicenseGen               (CLI key generator, .NET 10)
CandelaLicenseGen.Gui           (WinForms key generator, net462)
AxWMPLibShim                    (handwritten WMP ActiveX wrapper — replaces aximp-generated interop)
LicenseE2ETest                  (test harness proving the license pipeline against real DAL+Utility)
```

### Key classes you must know

- `Utility.Utility.SymmetricEncryption` (in `Utility\Utility.cs` ~line 411): the **one** crypto wrapper the whole app uses. `Encrypt(text,"f")` / `Decrypt(hex,"f")`.
- `EncryptionClassLibrary.Encryption.Symmetric` / `Data` / `Hash`: the underlying crypto. `Data` uses **Windows-1252** encoding and zero-pads/truncates keys.
- `DAL.RegisterProductDAL`: license validation + registration + fingerprint.
- `DAL.SQLHelper`: DB access; `SQLHelper.CON_STR` static field = connection string.
- `Utility.Utility.GetSystemConfigurationValue(name)`: reads `tblRCMSConfiguration`.

---

## 3. THE LICENSING SYSTEM (fully reverse-engineered)

### Crypto (exact)
- Algorithm: **AES / Rijndael**, CBC, PKCS7, 128-bit
- Key = `"f"` (Windows-1252 bytes `[0x66]`, zero-padded to 16)
- IV = `"%1Az=-@qT"` (zero-padded to 16)
- Output/input format: **uppercase hex**
- Same scheme encrypts: connection string (`CON_STR`), feature flags, config values, license components.

### Machine fingerprint (client side)
`RegisterProductDAL.GetFingerPrint()` builds plaintext:
```
"MAC1,MAC2,MotherboardSerial, MotherboardSerial"
```
- MAC1/MAC2: first two non-loopback NIC MACs, `-` delimited (not `:`)
- MotherboardSerial: `Win32_BaseBoard.SerialNumber` → fallback `Win32_BIOS.SerialNumber` → fallback C: volume serial
- The fingerprint shown to the user / written to `Registration\Fingerprint.txt` is `Encrypt(plaintext, "f")`.

### Registration key (what you load in the app)
4 lines (CRLF-separated). Each line = `Encrypt(component, "f")`:
```
line1 = Encrypt(MAC1, "f")
line2 = Encrypt(MAC2, "f")
line3 = Encrypt(MotherboardSerial, "f")
line4 = Encrypt(MotherboardSerial, "f")   ; same as line3
```
`RegisterProductDAL.RegisterProduct` splits the key by CRLF, decrypts each line, and stores:
line1→`CANDELA_ID`, line2→`CANDELA_ID1`, line3→`CANDELA_ID2`, line4→(decrypted)→`CANDELA_ID3`.

### Validation (`ValidateCandelaLicense`)
Reads `CANDELA_ID/1/2` from `tblRCMSConfiguration`, decrypts each with "f", and passes if **ANY** of:
- decrypted CANDELA_ID == MAC1
- decrypted CANDELA_ID1 == MAC2
- decrypted CANDELA_ID2 == MotherboardSerial
- (remote-server case) CANDELA_ID3 == decrypted CANDELA_ID2
If all fail → sets `CANDELA_ID3 = 'Trial'` and returns false → app shows trial path.

### Expiry
- `CandelaLED` config value = `Encrypt(expiryDateString, "f")`, e.g. `"9999-12-31"`.
- Read via `Convert.ToDateTime(Decrypt(CandelaLED))` — so any `Convert.ToDateTime`-parseable string works.
- `Version` config value = `Encrypt("1","f")` = full build. (`IsTrialVersion` is NOT read from Version; it's set at login purely from whether `ValidateCandelaLicense` passes.)

### This machine's values (DESKTOP-ISMR85K)
```
Fingerprint plaintext: 8C-DC-D4-34-28-6F,,1CD7CA92, 1CD7CA92     (note: only 1 NIC, MAC2 empty)
Registration key:
  EA1FF2CE001B79FA48D1A37F1F2059B0994E886CD0A947DA2E22D2AC00C32B1B
  AC60E35818C512D09235B17397D89A4CE21732F169619A21DFEF34EECCCE086B
  B5F4B33A35382AB84218B3FD54FFE67C
  B5F4B33A35382AB84218B3FD54FFE67C
CandelaLED (9999-12-31): 553E061F5F3219B442BB0E5CDFCEEA62
Version (full, "1"):     2939F1166AD1C7B2C0A1A1870E5DA5B8
```
**Keys are machine-bound.** For another PC: run the GUI generator, click "Paste fingerprint…" (or "Detect this PC"), Generate, Save.

---

## 4. HOW TO BUILD

- Requires: **.NET SDK 10** + NuGet package `Microsoft.NETFramework.ReferenceAssemblies` (auto-restored, listed in `src\Directory.Build.props`) + `System.Resources.Extensions`.
- All framework projects target **net462**; the two keygens target net10.0 (CLI) / net462 (GUI).
- Solution: `src\Candela.slnx` (VS 2022 17.12+ / `dotnet build`).
  ```
  cd D:\Projects\Candela\_Recovery\src
  dotnet build Candela.slnx -c Release        # 0 errors
  ```

---

## 5. HOW TO RUN / DEPLOY

A working runnable copy lives at `_Recovery\RunCandela\`. To reproduce it:

1. Copy everything from `_Recovery\extracted\` EXCEPT the old first-party binaries.
2. Drop in the freshly built `Candela.exe`, `DAL.dll`, `Model.dll`, `Utility.dll`,
   `EncryptionClassLibrary.dll`, `Candela.XmlSerializers.dll`, `DAL.XmlSerializers.dll`,
   `LsUserControls.dll`, `SMSUtility.dll`, `AxWMPLibShim.dll`.
3. **Copy ALL `*.dll` from each built project's `bin\Release\net462\` folder** — critically
   `System.Resources.Extensions.dll` (needed because of `GenerateResourceUsePreserializedResources`).
4. Write `Candela.exe.config` (see §6).
5. Restore a database (see §7) and register the PC in `tblComputerList` (see §8).

---

## 6. Candela.exe.config (CRITICAL — the SDK build overwrites it!)

`dotnet build` generates a config containing ONLY binding redirects — it **deletes the real settings**.
The app will crash at startup (`DAL.SQLHelper` type initializer) without a proper config. Write this
(generate the encrypted values with the CLI `writeconfig` command):

```
CandelaLicenseGen.exe writeconfig <cfgPath> <server> <db> <user> <pass>
```

For this machine it produces:
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <connectionStrings>
    <add name="CON_STR" connectionString="<Encrypt("Persist Security Info=True;User ID=sa;Password=lumensoft2003;Initial Catalog=Candela;Data Source=(local)", "f")>"/>
  </connectionStrings>
  <appSettings>
    <add key="StrUserName" value="<Encrypt("sa","f")>"/>
    <add key="StrPassword" value="<Encrypt("lumensoft2003","f")>"/>
    <add key="StrDBServerName" value="(local)"/>
    <add key="StrDBName" value="Candela"/>
    <add key="ReportPath" value="Reports"/>
  </appSettings>
  <startup><supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.6.2"/></startup>
</configuration>
```
Notes:
- `CON_STR` must be the **encrypted** hex. `SQLHelper.CON_STR` reads it raw; startup code (`frmLogin` etc.) checks `if (!CON_STR.Contains("Data Source")) Decrypt(...)` and assigns the decrypted value back.
- The password contains `;` and `=` — do NOT pass it through a shell. Use the `writeconfig` command (encrypts via the DLL, no shell mangling).

---

## 7. DATABASE SETUP

- Candela is designed for **SQL Server Express** (`.\SQLEXPRESS`) with `sa` / `lumensoft2003`
  (see `extracted\config.sql` + `InstallSQL.bat`). This machine runs **SQL Server 2022 `(local)`** instead.
- `sa` was enabled with password `lumensoft2003` on `(local)`:
  ```sql
  ALTER LOGIN sa ENABLE;
  ALTER LOGIN sa WITH PASSWORD='lumensoft2003', CHECK_POLICY=OFF, CHECK_EXPIRATION=OFF;
  ```
- Database restored from `extracted\Databases\CandelaBlank.bak` as `Candela`:
  ```sql
  RESTORE DATABASE [Candela] FROM DISK='...CandelaBlank.bak'
   WITH MOVE 'Candela' TO '<datapath>Candela.mdf', MOVE 'Candela_log' TO '<datapath>Candela_log.ldf', REPLACE;
  ```
  (Get `<datapath>` via `SELECT SERVERPROPERTY('InstanceDefaultDataPath')`.)
- Other backups available: `candelagarments`, `candelageneral`, `CandelaMedicine`, `candelashoes`.

---

## 8. PC REGISTRATION (tblComputerList)

After licensing, login fails with **"This computer is not found in the list"** until the machine is in
`tblComputerList`. Insert (this machine):
```sql
SET IDENTITY_INSERT tblComputerList ON;
INSERT INTO tblComputerList (computer_id, computer_name, POS_code, ISHeadOfficeComputer, computer_Type, Shop_ID, InActive)
VALUES (1, 'DESKTOP-ISMR85K', '001', 1, 'POS', 1, 0);
SET IDENTITY_INSERT tblComputerList OFF;
```
Default login on a blank DB: **`demo` / `demo`**.

---

## 9. LICENSE APPLICATION (the reliable path)

The trial screen only offers "Continue Unregistered" / "Exit" — it does NOT prompt for a key file
(the `frmRegisterProduct` browse dialog only appears when NOT already in trial). The reliable method
is to write the license straight into the DB (exactly what `RegisterProduct` does), then restart:

```sql
UPDATE tblRCMSConfiguration SET config_value='EA1FF2CE001B79FA48D1A37F1F2059B0994E886CD0A947DA2E22D2AC00C32B1B' WHERE config_name='CANDELA_ID';
UPDATE tblRCMSConfiguration SET config_value='AC60E35818C512D09235B17397D89A4CE21732F169619A21DFEF34EECCCE086B' WHERE config_name='CANDELA_ID1';
UPDATE tblRCMSConfiguration SET config_value='B5F4B33A35382AB84218B3FD54FFE67C' WHERE config_name='CANDELA_ID2';
UPDATE tblRCMSConfiguration SET config_value='B5F4B33A35382AB84218B3FD54FFE67C' WHERE config_name='CANDELA_ID3';
UPDATE tblRCMSConfiguration SET config_value='553E061F5F3219B442BB0E5CDFCEEA62' WHERE config_name='CandelaLED';  -- expiry 9999-12-31
UPDATE tblRCMSConfiguration SET config_value='2939F1166AD1C7B2C0A1A1870E5DA5B8' WHERE config_name='Version';      -- full build
```
(Ready-made: `_Recovery\License\Apply-LifetimeLicense.sql`.)
After restart the app skips the trial dialog and goes straight to the Login Form = license validated.

---

## 10. DECOMPILER FIXES APPLIED (behavior-preserving, ILSpy VB→C# artifacts)

If you re-decompile, you must re-apply these (automated in `_Recovery\tools\Repair-CandelaProject.ps1` for the Candela project):

1. **net20/net30/net40/net451 → net462** everywhere; `Sdk.WindowsDesktop` → `Sdk`; remove `<UseWindowsForms>`; add `<Reference System.Windows.Forms|System.Drawing>` manually.
2. **Absolute HintPaths** (`C:\Program Files\dotnet\...`, `C:\WINDOWS\Microsoft.NET\...`) removed — use framework reference assemblies instead.
3. **First-party binary refs → ProjectReference** (Model, DAL, Utility, SMSUtility, EncryptionClassLibrary, LsUserControls).
4. **`[OptionText]`** attribute stripped (VB metadata; invalid on C# delegates).
5. **`catch (object x)` → `catch (Exception x)`** (VB On-Error pattern).
6. **`base.Finalize()` / `Me.Finalize()` removed** (CS0250; no-op in original).
7. **`base._002Ector()` / `((Type)this)._002Ector()` removed** (implicit base ctor call artifact).
8. **`private virtual` / `internal virtual` → `private`/`internal`** (VB `WithEvents` synthesized property artifact; CS0621/CS0549).
9. **`[ComImport]` event interfaces** needed `[Guid("...")]` added (CS0596).
10. **Member named same as its class** (legal in VB, illegal C#) renamed + call sites fixed:
    `AlternateBarcode.AlternateBarcode→AlternateBarcodeValue`, `BlockProducts.BlockProducts→IsBlocked`,
    `ProductPrice.ProductPrice→Price`, `Discount.Discount→DiscountValue`, `WastageType.WastageType→WastageTypeName`,
    `Product.Product→ProductObj`, `IntegrationDAL.IntegrationDAL→IntegrationDAL_`.
    (Call-site fixer: `_Recovery\tools\Fix-RenamedMembers.ps1`.)
11. **Self-referencing local initializers** (`string text = text + ...`) — changed to start empty/`0.0`
    (these were VB "Nothing" vars; behavior = empty prefix).
12. **VB catch-order**: `catch(SoapException)` before `catch(SoapHeaderException)` is a compile error in C#
    (header derives from soap) — reordered so derived comes first.
13. **Duplicate locals in same scope** (CS0136) renamed (`tableLayoutPanel`→`tlPanel`, second `margin2`→`margin2b` in frmMenu).
14. **~20 VB closure lambdas dropped by ILSpy in project mode were reconstructed from the original IL**
    (`_Recovery\tools\` TypeDump IL decoder): `frmMenu` (_7,_14,_16), `frmKitchenDisplay` (_80,_81,_82,_85,_86,_87),
    `frmChangeAssemblyItems` (_69–_73), `frmProductsShifting` (_139,_140), `frmSaleAndReturn` (_102,_103,_104,_110),
    `SaleAndReturnDAL` (_5,_8). These are `List.Find/FindAll/RemoveAll/Any` predicates and Control event handlers —
    reconstructed byte-accurate from IL. **Do NOT "clean them up"** — they encode real business logic
    (e.g. matching assembly items by ProductIDPart+RowState, kitchen-display custom painting, WMP-driven menu icons).
15. **Async state machines**: Candela re-decompiled with `-ds AsyncAwait=false` because the async
    reconstruction produced invalid `ref *(...*)` state-machine code. Raw state machine is correct/compilable.
16. **`AxWMPLibShim`**: the original WMP interop (`AxWMPLib.AxWindowsMediaPlayer`) was aximp-generated and
    can't be rebuilt by dotnet MSBuild (ResolveComReference unsupported). Replaced with a handwritten
    `AxHost` subclass exposing `URL`, `settings`, `Ctlcontrols`, `uiMode`, `stretchToFit`, `windowlessVideo`
    via `dynamic` over the real WMP ActiveX (CLSID 6BF52A52-...). Used only by `frmDuplicateDisplay`
    (promotional media on second display). Requires `<Reference Include="Microsoft.CSharp">` in Candela.
17. **`Day` type**: `GetSaleQty(..., Day WeekDay, ...)` in PurchaseOrderDAL/RPODAL references
    `System.Windows.Forms.Day` (a MonthCalendar type) — that's genuinely what the original IL used. Leave it.

---

## 11. TOOLS & SCRIPTS (in _Recovery\tools\)

- `Repair-CandelaProject.ps1` — re-applies csproj + artifact fixes after a fresh ILSpy regeneration of the Candela project.
- `Fix-RenamedMembers.ps1` — parses a build log and fixes CS1061 call sites for the renamed same-name members.
- `TypeDump` (`src\TypeDump\`) — mini metadata/IL dumper used to resolve tokens and read the closure-lambda IL.

## 12. VERIFICATION ALREADY DONE

- `LicenseE2ETest` (net462, references real DAL+Utility+Model+EncryptionClassLibrary): runs
  `RegisterProductDAL.GetFingerPrint()` → generates key with `Utility.SymmetricEncryption.Encrypt` →
  decrypts key lines and confirms they match this machine → result **PASS** (Candela's RegisterProduct would return TRUE).
- GUI generator output is byte-identical to the CLI and to the E2E harness.
- Full solution builds 0 errors (Debug + Release). Rebuilt Candela.exe launches and logs in licensed.

## 13. KNOWN LIMITS / TODO

- **Set up real backups** (cloud git remote / scheduled copy). This was recovered from a single MSI; don't repeat that.
- `Candela.XmlSerializers` / `DAL.XmlSerializers` build but are optional (sgen perf); can be excluded.
- Crystal Reports .rpt files are compiled; editing requires Crystal Reports designer.
- The installer (MSI) source is lost; rebuild packaging with WiX if you need a new installer.
- The app targets x86 (`PlatformTarget x86`) for the main exe; the AxWMPLibShim targets AnyCPU.
