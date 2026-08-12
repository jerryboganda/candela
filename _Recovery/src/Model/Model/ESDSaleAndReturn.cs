using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDSaleAndReturn
{
	public string PosVendor;

	public string PosSerialNumber;

	public string PosModel;

	public string PosSoftVersion;

	public string IssueTime;

	public int TransactionType;

	public int PaymentMode;

	public int SaleType;

	public string LocalPurchaseOrder;

	public string Cashier;

	public string BuyerTPIN;

	public string BuyerName;

	public string BuyerTaxAccountName;

	public string BuyerAddress;

	public string BuyerTel;

	public string OriginalInvoiceCode;

	public string OriginalInvoiceNumber;

	public string Memo;

	public List<ESDItems> Items;

	[DebuggerNonUserCode]
	public ESDSaleAndReturn()
	{
	}
}
