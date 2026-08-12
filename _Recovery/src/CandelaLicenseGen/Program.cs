// CandelaLicenseGen - recovered license key generator for Candela RMS
// Crypto recovered from decompiled EncryptionClassLibrary + Utility.SymmetricEncryption:
//   Rijndael/AES, CBC, PKCS7, key = "f" (Windows-1252, zero-padded to 16 bytes),
//   IV = "%1Az=-@qT" (zero-padded to 16 bytes), output/input as uppercase hex.
using System;
using System.IO;
using System.Linq;
using System.Text;

internal static class Program
{
    private static readonly Encoding Encoding1252 = Get1252();

    private static Encoding Get1252()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding("Windows-1252");
    }

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Usage();
            return 1;
        }
        try
        {
            switch (args[0].ToLowerInvariant())
            {
                case "encrypt":
                    Console.WriteLine(CandelaCrypto.Encrypt(args[1]));
                    break;
                case "decrypt":
                    Console.WriteLine(CandelaCrypto.Decrypt(args[1]));
                    break;
                case "fingerprint":
                    Console.WriteLine(Fingerprint.GetPlain());
                    Console.WriteLine(Fingerprint.GetEncrypted());
                    break;
                case "gen":
                    GenKey(args);
                    break;
                case "writeconfig":
                    WriteConfig(args);
                    break;
                case "verify":
                    return Verify(args) ? 0 : 2;
                default:
                    Usage();
                    return 1;
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("ERROR: " + ex.Message);
            return 3;
        }
    }

    private static void Usage()
    {
        Console.WriteLine(
            "CandelaLicenseGen - Candela RMS license key generator (recovered)\n" +
            "\n" +
            "  encrypt <text>                 Encrypt text -> hex (key 'f')\n" +
            "  decrypt <hex>                  Decrypt hex -> text (key 'f')\n" +
            "  fingerprint                    Show this machine's fingerprint (plain + encrypted)\n" +
            "  gen <fingerprintHex|file> [--out keyfile.txt]\n" +
            "                                 Generate 4-line registration key from a client fingerprint\n" +
            "  verify <keyfile>               Verify a key file against THIS machine\n" +
            "  writeconfig <cfgPath> <server> <db> <user> <pass>\n" +
            "                                 Write a Candela.exe.config with encrypted CON_STR\n");
    }

    // Registration key = 4 lines, each Encrypt(part, "f"):
    //   line0 = MAC1, line1 = MAC2, line2 = MotherboardID, line3 = MotherboardID (stored as CANDELA_ID3)
    private static void GenKey(string[] args)
    {
        string input = args[1];
        if (File.Exists(input))
        {
            input = File.ReadAllText(input).Trim();
        }
        string plain = CandelaCrypto.Decrypt(input); // "MAC1,MAC2,MBID, MBID"
        string[] parts = plain.Split(',').Select(p => p.Trim()).ToArray();
        if (parts.Length < 4)
        {
            throw new Exception("Fingerprint must have 4 comma-separated parts, got: " + plain);
        }
        string[] lines = new[]
        {
            CandelaCrypto.Encrypt(parts[0]),
            CandelaCrypto.Encrypt(parts[1]),
            CandelaCrypto.Encrypt(parts[2]),
            CandelaCrypto.Encrypt(parts[3].Length > 0 ? parts[3] : parts[2])
        };
        string text = string.Join("\r\n", lines) + "\r\n";
        int outIdx = Array.IndexOf(args, "--out");
        if (outIdx >= 0 && outIdx + 1 < args.Length)
        {
            File.WriteAllText(args[outIdx + 1], text);
            Console.WriteLine("Key written to " + args[outIdx + 1]);
        }
        else
        {
            Console.Write(text);
        }
    }

    private static bool Verify(string[] args)
    {
        string[] lines = File.ReadAllText(args[1])
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
        if (lines.Length < 4)
        {
            throw new Exception("Key file must contain 4 lines");
        }
        string[] parts = Fingerprint.GetPlain().Split(',').Select(p => p.Trim()).ToArray();
        string mac1 = CandelaCrypto.Decrypt(lines[0]);
        string mac2 = CandelaCrypto.Decrypt(lines[1]);
        string mbid = CandelaCrypto.Decrypt(lines[2]);
        string id3 = CandelaCrypto.Decrypt(lines[3]);
        Console.WriteLine("Key decrypts to: MAC1={0} MAC2={1} MBID={2} ID3={3}", mac1, mac2, mbid, id3);
        bool ok = (parts[0].Length > 0 && parts[0] == mac1)
               || (parts[1].Length > 0 && parts[1] == mac2)
               || (parts[2].Length > 0 && parts[2] == mbid);
        Console.WriteLine(ok ? "VALID for this machine" : "NOT valid for this machine");
        return ok;
    }

    private static void WriteConfig(string[] args)
    {
        string path = args[1], server = args[2], db = args[3], user = args[4], pass = args[5];
        string cs = "Persist Security Info=True;User ID=" + user + ";Password=" + pass + ";Initial Catalog=" + db + ";Data Source=" + server;
        string e = CandelaCrypto.Encrypt(cs);
        string u = CandelaCrypto.Encrypt(user);
        string pw = CandelaCrypto.Encrypt(pass);
        string cfg = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<configuration>\n" +
            "  <connectionStrings>\n    <add name=\"CON_STR\" connectionString=\"" + e + "\"/>\n  </connectionStrings>\n" +
            "  <appSettings>\n" +
            "    <add key=\"StrUserName\" value=\"" + u + "\"/>\n" +
            "    <add key=\"StrPassword\" value=\"" + pw + "\"/>\n" +
            "    <add key=\"StrDBServerName\" value=\"" + server + "\"/>\n" +
            "    <add key=\"StrDBName\" value=\"" + db + "\"/>\n" +
            "    <add key=\"ReportPath\" value=\"Reports\"/>\n" +
            "  </appSettings>\n  <startup>\n    <supportedRuntime version=\"v4.0\" sku=\".NETFramework,Version=v4.6.2\"/>\n  </startup>\n</configuration>";
        File.WriteAllText(path, cfg);
        Console.WriteLine("Wrote " + path);
        Console.WriteLine("verify decrypt CON_STR: " + CandelaCrypto.Decrypt(e));
    }

    private static byte[] Pad16(byte[] b)
    {
        if (b.Length == 16) { return b; }
        byte[] r = new byte[16];
        Array.Copy(b, r, Math.Min(b.Length, 16));
        return r;
    }
}
