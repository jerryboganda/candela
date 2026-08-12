using System.Diagnostics;

namespace Model;

public class HoldProductDetailModel
{
	private int _HoldDetailId;

	private int _HoldId;

	private int _Product_Item_ID;

	private double _Qty;

	public int HoldDetailId
	{
		get
		{
			return _HoldDetailId;
		}
		set
		{
			_HoldDetailId = value;
		}
	}

	public int HoldId
	{
		get
		{
			return _HoldId;
		}
		set
		{
			_HoldId = value;
		}
	}

	public int Product_Item_ID
	{
		get
		{
			return _Product_Item_ID;
		}
		set
		{
			_Product_Item_ID = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	[DebuggerNonUserCode]
	public HoldProductDetailModel()
	{
	}
}
