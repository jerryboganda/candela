using System.Diagnostics;

namespace Model;

public class InventoryAdjustmentDetailModel
{
	private int _shop_id;

	private double _transfer_quantity;

	private int _Product_Item_ID;

	private double _price;

	private double _Purchase_factor;

	private double _Product_Unit_Price;

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public double transfer_quantity
	{
		get
		{
			return _transfer_quantity;
		}
		set
		{
			_transfer_quantity = value;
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

	public double price
	{
		get
		{
			return _price;
		}
		set
		{
			_price = value;
		}
	}

	public double Purchase_factor
	{
		get
		{
			return _Purchase_factor;
		}
		set
		{
			_Purchase_factor = value;
		}
	}

	public double Product_Unit_Price
	{
		get
		{
			return _Product_Unit_Price;
		}
		set
		{
			_Product_Unit_Price = value;
		}
	}

	[DebuggerNonUserCode]
	public InventoryAdjustmentDetailModel()
	{
	}
}
