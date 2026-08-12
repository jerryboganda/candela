using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ItemsResponse
{
	public int TaxLabel;

	public string CategoryName;

	public double Rate;

	public double TaxAmount;

	public double TotalAmount;

	public string VerificationURL;

	public string VerificationQRCode;

	[DebuggerNonUserCode]
	public ItemsResponse()
	{
	}
}
