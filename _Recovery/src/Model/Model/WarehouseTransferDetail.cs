namespace Model;

public class WarehouseTransferDetail
{
	private int _warehouse_transfer_detail_id;

	private int _warehouse_transfer_id;

	private int _shop_id;

	private int _product_item_id;

	private double _unit_Price;

	private double _qty;

	private double _warehouse_qty;

	private double _shop_qty;

	private string _RowState;

	private ActivityLog _ActivityLog;

	public int TransferDetailID
	{
		get
		{
			return _warehouse_transfer_detail_id;
		}
		set
		{
			_warehouse_transfer_detail_id = value;
		}
	}

	public int WarehouseTransferID
	{
		get
		{
			return _warehouse_transfer_id;
		}
		set
		{
			_warehouse_transfer_id = value;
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

	public double ProductRate
	{
		get
		{
			return _unit_Price;
		}
		set
		{
			_unit_Price = value;
		}
	}

	public double TransferQty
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

	public double WarehouseQty
	{
		get
		{
			return _warehouse_qty;
		}
		set
		{
			_warehouse_qty = value;
		}
	}

	public double ShopQty
	{
		get
		{
			return _shop_qty;
		}
		set
		{
			_shop_qty = value;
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

	public WarehouseTransferDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
