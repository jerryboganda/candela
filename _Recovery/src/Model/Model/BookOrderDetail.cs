namespace Model;

public class BookOrderDetail
{
	private ActivityLog _ActivityLog;

	private int _DetailID;

	private int _OrderID;

	private int _ShopID;

	private int _ProductItemID;

	private double _Qty;

	private double _Price;

	private double _ReturnQty;

	private double _ReturnAmount;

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

	public int DetailID
	{
		get
		{
			return _DetailID;
		}
		set
		{
			_DetailID = value;
		}
	}

	public int OrderID
	{
		get
		{
			return _OrderID;
		}
		set
		{
			_OrderID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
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

	public double Price
	{
		get
		{
			return _Price;
		}
		set
		{
			_Price = value;
		}
	}

	public double ReturnQty
	{
		get
		{
			return _ReturnQty;
		}
		set
		{
			_ReturnQty = value;
		}
	}

	public double ReturnAmount
	{
		get
		{
			return _ReturnAmount;
		}
		set
		{
			_ReturnAmount = value;
		}
	}

	public BookOrderDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
