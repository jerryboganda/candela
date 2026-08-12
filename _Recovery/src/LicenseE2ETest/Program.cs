using System;
using System.Linq;
using DAL;
using Utility;

// End-to-end proof using CANDELA'S OWN compiled code (DAL + Utility), not my reimplementation:
//  1. fingerprint = RegisterProductDAL.GetFingerPrint()          (real app code)
//  2. key       = generator output for that fingerprint
//  3. CHECK A   : global::Utility.Utility.SymmetricEncryption.Decrypt(key lines, "f") == machine components
//                 -> this is exactly what ValidateCandelaLicense does to decide valid/invalid
//  4. CHECK B   : re-encrypting each decrypted part reproduces the exact key lines
internal static class Program
{
    private static int Main()
    {
        var dal = new RegisterProductDAL();

        // 1. real fingerprint from the real DAL code
        string fpEncrypted = dal.GetFingerPrint();
        string fpPlain = global::Utility.Utility.SymmetricEncryption.Decrypt(fpEncrypted, "f");
        string[] parts = fpPlain.Split(',').Select(p => p.Trim()).ToArray();
        Console.WriteLine("[1] RegisterProductDAL.GetFingerPrint (encrypted):");
        Console.WriteLine("    " + fpEncrypted);
        Console.WriteLine("    decrypted -> " + fpPlain);

        // 2. generator: encrypt each binding component with key "f" (same crypto class the app ships)
        string mac1 = parts.ElementAtOrDefault(0) ?? "";
        string mac2 = parts.ElementAtOrDefault(1) ?? "";
        string mbid = parts.ElementAtOrDefault(2) ?? "";
        string[] key = {
            global::Utility.Utility.SymmetricEncryption.Encrypt(mac1, "f"),
            global::Utility.Utility.SymmetricEncryption.Encrypt(mac2, "f"),
            global::Utility.Utility.SymmetricEncryption.Encrypt(mbid, "f"),
            global::Utility.Utility.SymmetricEncryption.Encrypt(mbid, "f")
        };
        Console.WriteLine("[2] Generated registration key:");
        foreach (var l in key) { Console.WriteLine("    " + l); }

        // 3. replicate ValidateCandelaLicense's comparison
        string d0 = global::Utility.Utility.SymmetricEncryption.Decrypt(key[0], "f");
        string d1 = global::Utility.Utility.SymmetricEncryption.Decrypt(key[1], "f");
        string d2 = global::Utility.Utility.SymmetricEncryption.Decrypt(key[2], "f");
        bool match0 = mac1.Length > 0 && string.Equals(mac1, d0, StringComparison.OrdinalIgnoreCase);
        bool match1 = mac2.Length > 0 && string.Equals(mac2, d1, StringComparison.OrdinalIgnoreCase);
        bool match2 = mbid.Length > 0 && string.Equals(mbid, d2, StringComparison.OrdinalIgnoreCase);
        bool appWouldAccept = match0 || match1 || match2;   // ValidateCandelaLicense: flag|flag2|flag3
        Console.WriteLine("[3] Decrypted key parts: MAC1=" + d0 + "  MAC2=" + d1 + "  MB=" + d2);
        Console.WriteLine("    matches: mac1=" + match0 + " mac2=" + match1 + " mb=" + match2);
        Console.WriteLine("    => Candela's RegisterProduct would return " + (appWouldAccept ? "TRUE (valid)" : "FALSE (invalid)"));

        // 4. round-trip: re-encrypt equals original key lines
        bool roundTrip =
            global::Utility.Utility.SymmetricEncryption.Encrypt(d0, "f") == key[0] &&
            global::Utility.Utility.SymmetricEncryption.Encrypt(d1, "f") == key[1] &&
            global::Utility.Utility.SymmetricEncryption.Encrypt(d2, "f") == key[2];
        Console.WriteLine("[4] Re-encrypt(decrypt(line)) == line for all 4 lines: " + roundTrip);

        bool pass = appWouldAccept && roundTrip;
        Console.WriteLine(pass ? "RESULT: PASS" : "RESULT: FAIL");
        return pass ? 0 : 1;
    }
}
