using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class Status
{
	public string PosSerialNumber;

	public string PosVendor;

	public string PosModel;

	public string PosSoftVersion;

	[DebuggerNonUserCode]
	public Status()
	{
	}
}
