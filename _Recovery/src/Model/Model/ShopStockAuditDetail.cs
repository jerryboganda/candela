namespace Model;

public class ShopStockAuditDetail
{
	private int _shop_stock_Detail_ID;

	private int _shop_stock_ID;

	private int _shop_id;

	private int _product_item_id;

	private double _unit_Price;

	private double _system_qty;

	private double _inv_1;

	private double _inv_2;

	private double _inv_3;

	private double _inv_4;

	private double _total_qty;

	private ActivityLog _ActivityLog;

	public int ShopStockDetailID
	{
		get
		{
			return _shop_stock_Detail_ID;
		}
		set
		{
			_shop_stock_Detail_ID = value;
		}
	}

	public int ShopStockAuditID
	{
		get
		{
			return _shop_stock_ID;
		}
		set
		{
			_shop_stock_ID = value;
		}
	}

	public int ShopID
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

	public int ProductItemID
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

	public double SystemQty
	{
		get
		{
			return _system_qty;
		}
		set
		{
			_system_qty = value;
		}
	}

	public double Inventory1
	{
		get
		{
			return _inv_1;
		}
		set
		{
			_inv_1 = value;
		}
	}

	public double Inventory2
	{
		get
		{
			return _inv_2;
		}
		set
		{
			_inv_2 = value;
		}
	}

	public double Inventory3
	{
		get
		{
			return _inv_3;
		}
		set
		{
			_inv_3 = value;
		}
	}

	public double Inventory4
	{
		get
		{
			return _inv_4;
		}
		set
		{
			_inv_4 = value;
		}
	}

	public double TotalQty
	{
		get
		{
			return _total_qty;
		}
		set
		{
			_total_qty = value;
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

	public ShopStockAuditDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
