namespace Model;

public class DispatchAdvanceOrderDetail
{
	private int _dispatch_detail_id;

	private int _dispatch_id;

	private int _shop_id;

	private int _product_item_id;

	private double _qty;

	private double _Product_Unit_Price;

	private string _RowState;

	private ActivityLog _ActivityLog;

	public int Dispatch_Detail_ID
	{
		get
		{
			return _dispatch_detail_id;
		}
		set
		{
			_dispatch_detail_id = value;
		}
	}

	public int Dispatch_ID
	{
		get
		{
			return _dispatch_id;
		}
		set
		{
			_dispatch_id = value;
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

	public double Qty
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

	public double Price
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

	public DispatchAdvanceOrderDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
