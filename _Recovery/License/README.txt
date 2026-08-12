CANDELA RMS - LIFETIME LICENSE (this PC only)
=============================================

FILES
- CandelaKey-ThisPC.txt      -> the 4-line registration key for THIS computer
- expiry-9999-12-31.hex      -> encrypted CandelaLED value (expiry 9999-12-31)
- version-full.hex           -> encrypted Version value ("1" = full build)
- Apply-LifetimeLicense.sql  -> ready-to-run SQL applying both to tblRCMSConfiguration

HOW TO ACTIVATE (this PC)
1. Start Candela -> when the Register Product screen appears, click Browse and
   select CandelaKey-ThisPC.txt  (registration succeeds if fingerprint matches).
2. Run Apply-LifetimeLicense.sql against the Candela database in SQL Server
   (updates maintenance-expiry to 9999-12-31 and marks the build as full).

FOR ANY OTHER PC
The key is fingerprint-bound. On the other computer run:
    CandelaLicenseGen.exe fingerprint            -> shows its fingerprint (2nd line = encrypted)
    CandelaLicenseGen.exe gen <encryptedFp> --out CandelaKey-ThatPC.txt
Then activate that PC with its own key file and re-run the same SQL.
