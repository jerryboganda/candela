using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Management;

// Replicates RegisterProductDAL.GetFingerPrint():
//   plain = MAC1 + "," + MAC2 + "," + MBID + ", " + MBID   (MBID = baseboard serial,
//   fallback BIOS serial, fallback C: volume serial); MACs use "-" delimiters.
internal static class Fingerprint
{
    public static string GetPlain()
    {
        string[] macs = GetMacs();
        string mac1 = macs.Length > 0 ? macs[0] : "";
        string mac2 = macs.Length > 1 ? macs[1] : "";
        string mbid = "";
        try
        {
            mbid = (QueryWmi("Win32_BaseBoard", "SerialNumber") ?? "").Trim();
            if (mbid.Length == 0)
            {
                mbid = (QueryWmi("Win32_BIOS", "SerialNumber") ?? "").Trim();
            }
        }
        catch
        {
            mbid = GetHardDiskId();
        }
        if (mbid.Length == 0)
        {
            mbid = GetHardDiskId();
        }
        mbid = mbid.Trim();
        return mac1.Trim() + "," + mac2.Trim() + "," + mbid + ", " + mbid;
    }

    public static string GetEncrypted()
    {
        return CandelaCrypto.Encrypt(GetPlain());
    }

    private static string[] GetMacs()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(n => n.GetPhysicalAddress()?.ToString())
            .Where(a => !string.IsNullOrEmpty(a))
            .Select(a => string.Join("-", Enumerable.Range(0, a.Length / 2).Select(i => a.Substring(i * 2, 2))))
            .Take(2)
            .ToArray();
    }

    private static string QueryWmi(string wmiClass, string prop)
    {
        using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM " + wmiClass))
        {
            string text = "";
            foreach (ManagementObject mo in s.Get())
            {
                object v = mo[prop];
                if (v != null)
                {
                    text = string.IsNullOrEmpty(text) ? v.ToString() : text + ", " + v;
                }
            }
            if (text.Replace("0", string.Empty).Length == 0)
            {
                return string.Empty;
            }
            return text;
        }
    }

    private static string GetHardDiskId()
    {
        using (ManagementObject mo = new ManagementObject("Win32_LogicalDisk.DeviceID=\"C:\""))
        {
            return mo.Properties["VolumeSerialNumber"].Value?.ToString() ?? "";
        }
    }
}
