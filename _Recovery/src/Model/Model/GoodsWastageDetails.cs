namespace Model;

public class GoodsWastageDetails
{
	private int _WastageId;

	private int _GTNId;

	private int _ProductItemId;

	private int _ColorId;

	private int _SizeId;

	private int _WastageQty;

	private int _AlreadyWastedQty;

	private int _WastageTypeId;

	private string _WastageReason;

	private ActivityLog _ActivityLog;

	public int WastageId
	{
		get
		{
			return _WastageId;
		}
		set
		{
			_WastageId = value;
		}
	}

	public int GTNId
	{
		get
		{
			return _GTNId;
		}
		set
		{
			_GTNId = value;
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public int ColorId
	{
		get
		{
			return _ColorId;
		}
		set
		{
			_ColorId = value;
		}
	}

	public int SizeId
	{
		get
		{
			return _SizeId;
		}
		set
		{
			_SizeId = value;
		}
	}

	public int AlreadyWastedQty
	{
		get
		{
			return _AlreadyWastedQty;
		}
		set
		{
			_AlreadyWastedQty = value;
		}
	}

	public int WastageQty
	{
		get
		{
			return _WastageQty;
		}
		set
		{
			_WastageQty = value;
		}
	}

	public int WastageTypeId
	{
		get
		{
			return _WastageTypeId;
		}
		set
		{
			_WastageTypeId = value;
		}
	}

	public string WastageReason
	{
		get
		{
			return _WastageReason;
		}
		set
		{
			_WastageReason = value;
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

	public GoodsWastageDetails()
	{
		_ActivityLog = new ActivityLog();
	}
}
