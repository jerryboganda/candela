namespace Model;

public class GoodsTransferToDepartmentDetails
{
	private int _GTNDetailId;

	private int _GTNId;

	private int _ProductItemId;

	private int _ColorId;

	private int _SizeId;

	private int _ColorQty;

	private int _AlreadyTransferQty;

	private int _QtyToTransfer;

	private ActivityLog _ActivityLog;

	public int GTNDetailId
	{
		get
		{
			return _GTNDetailId;
		}
		set
		{
			_GTNDetailId = value;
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

	public int AlreadyTransferQty
	{
		get
		{
			return _AlreadyTransferQty;
		}
		set
		{
			_AlreadyTransferQty = value;
		}
	}

	public int ColorQty
	{
		get
		{
			return _ColorQty;
		}
		set
		{
			_ColorQty = value;
		}
	}

	public int QtyToTransfer
	{
		get
		{
			return _QtyToTransfer;
		}
		set
		{
			_QtyToTransfer = value;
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

	public GoodsTransferToDepartmentDetails()
	{
		_ActivityLog = new ActivityLog();
	}
}
