using System.Diagnostics;

namespace Model;

public class POSCashManagmentDetailType
{
	public enum POSCashTypes
	{
		Received,
		Skimmed
	}

	[DebuggerNonUserCode]
	public POSCashManagmentDetailType()
	{
	}
}
