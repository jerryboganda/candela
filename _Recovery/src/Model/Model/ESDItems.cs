using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDItems
{
	public int ItemId;

	public string Description;

	public string BarCode;

	public int Quantity;

	public double UnitPrice;

	public string[] TaxLabels;

	public double TotalAmount;

	public bool isTaxInclusive;

	public double RRP;

	[DebuggerNonUserCode]
	public ESDItems()
	{
	}
}
