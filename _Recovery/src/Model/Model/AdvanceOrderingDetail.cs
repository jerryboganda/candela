namespace Model;

public class AdvanceOrderingDetail
{
	private int _order_detail_id;

	private int _order_id;

	private int _shop_id;

	private int _product_item_id;

	private double _qty;

	private double _Product_Unit_Price;

	private string _RowState;

	private ActivityLog _ActivityLog;

	public int Order_Detail_ID
	{
		get
		{
			return _order_detail_id;
		}
		set
		{
			_order_detail_id = value;
		}
	}

	public int order_ID
	{
		get
		{
			return _order_id;
		}
		set
		{
			_order_id = value;
		}
	}

	public int shop_ID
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

	public int Product_Item_ID
	{
		get
		{
			return _product_item_id;
		}
		set
		{
			_product_item_id = value;
		}
	}

	public double order_Qty
	{
		get
		{
			return _qty;
		}
		set
		{
			_qty = value;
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

	public string RowState
	{
		get
		{
			return _RowState;
		}
		set
		{
			_RowState = value;
		}
	}

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public AdvanceOrderingDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
