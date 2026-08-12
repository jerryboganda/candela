using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDResponseData
{
	public string TPIN;

	public string TaxpayerName;

	public string BuyerTPIN;

	public string BuyerName;

	public string Addreess;

	public string ESDTime;

	public string TerminalID;

	public string InvoiceCode;

	public string InvoiceNumber;

	public string FiscalCode;

	public string TalkTime;

	public string operatorName;

	public ESDResponseItems[] TaxItems;

	public string TotalAmount;

	public string VerificationUrl;

	public string VerificationQRCode;

	[DebuggerNonUserCode]
	public ESDResponseData()
	{
	}
}
