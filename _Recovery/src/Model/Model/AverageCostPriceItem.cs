using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class AverageCostPriceItem
{
	private int _ItemID;

	private int _ItemCostPrice;

	public string ItemCostPrice
	{
		get
		{
			return Conversions.ToString(_ItemCostPrice);
		}
		set
		{
			_ItemCostPrice = Conversions.ToInteger(value);
		}
	}

	public string ItemID
	{
		get
		{
			return Conversions.ToString(_ItemID);
		}
		set
		{
			_ItemID = Conversions.ToInteger(value);
		}
	}

	[DebuggerNonUserCode]
	public AverageCostPriceItem()
	{
	}
}
