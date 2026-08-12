using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDMonitoringInfo
{
	public double OfflineNum;

	public double SingleAmount;

	public double MonthlyInvoiceQuantity;

	public double MonthlyCreditNoteAmount;

	public double InvoiceHoldingQuantity;

	public double RemainThreshold;

	public double MonthlyCreditNoteNum;

	[DebuggerNonUserCode]
	public ESDMonitoringInfo()
	{
	}
}
