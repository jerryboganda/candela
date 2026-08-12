using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDStatusResponse
{
	public string HardwareVersion;

	public string SoftwareVersion;

	public string SerialNumber;

	public string Manufacture;

	public string Model;

	public string TPIN;

	public string TaxpayerName;

	public string Addreess;

	public string ESDTime;

	public string TerminalID;

	public string isInitialized;

	public string isLocked;

	public ESDMonitoringInfo MonitoringInfo;

	public ESDTaxInfo[] TaxInfo;

	[DebuggerNonUserCode]
	public ESDStatusResponse()
	{
	}
}
