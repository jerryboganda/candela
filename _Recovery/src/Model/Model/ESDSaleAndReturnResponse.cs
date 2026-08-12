using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDSaleAndReturnResponse
{
	public string TPIN;

	public string TaxpayerName;

	public string Address;

	public string ESDTime;

	public string TerminalID;

	public string InvoiceCode;

	public string InvoiceNumber;

	public string FiscalCode;

	public string TalkTime;

	public string OperatorCompany;

	public List<ItemsResponse> TaxItems;

	[DebuggerNonUserCode]
	public ESDSaleAndReturnResponse()
	{
	}
}
