using System;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;

namespace CandelaLicenseGen.Gui
{
    internal static class Fingerprint
    {
        public static string[] GetMacs()
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .Select(n => n.GetPhysicalAddress()?.ToString())
                .Where(a => !string.IsNullOrEmpty(a))
                .Select(a => string.Join("-", Enumerable.Range(0, a.Length / 2).Select(i => a.Substring(i * 2, 2))))
                .Take(2)
                .ToArray();
        }

        public static string GetMotherboardId()
        {
            string id = "";
            try
            {
                id = (QueryWmi("Win32_BaseBoard", "SerialNumber") ?? "").Trim();
                if (id.Length == 0) { id = (QueryWmi("Win32_BIOS", "SerialNumber") ?? "").Trim(); }
            }
            catch { id = GetHardDiskId(); }
            if (id.Length == 0) { id = GetHardDiskId(); }
            return id.Trim();
        }

        public static string GetHardDiskId()
        {
            using (ManagementObject mo = new ManagementObject("Win32_LogicalDisk.DeviceID=\"C:\""))
            {
                return mo.Properties["VolumeSerialNumber"].Value?.ToString() ?? "";
            }
        }

        private static string QueryWmi(string wmiClass, string prop)
        {
            using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM " + wmiClass))
            {
                string text = "";
                foreach (ManagementObject mo in s.Get())
                {
                    object v = mo[prop];
                    if (v != null) { text = string.IsNullOrEmpty(text) ? v.ToString() : text + ", " + v; }
                }
                if (text.Replace("0", string.Empty).Length == 0) { return string.Empty; }
                return text;
            }
        }
    }
}
