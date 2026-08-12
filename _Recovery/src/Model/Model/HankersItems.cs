using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class HankersItems
{
	public string productName;

	public string productCode;

	public string productCategory;

	public string technicalDetail;

	public string size;

	public string color;

	public double quantity;

	public double cost;

	public double price;

	public double discount;

	public double item_total;

	[DebuggerNonUserCode]
	public HankersItems()
	{
	}
}
