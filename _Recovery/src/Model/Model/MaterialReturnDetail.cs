namespace Model;

public class MaterialReturnDetail
{
	private int _ReturnId;

	private int _ReturnDetailId;

	private int _MaterialId;

	private int _DeptId;

	private int _ColorId;

	private double _ReturnQty;

	private int _Rate;

	private ActivityLog _ActivityLog;

	public int ReturnId
	{
		get
		{
			return _ReturnId;
		}
		set
		{
			_ReturnId = value;
		}
	}

	public int ReturnDetailId
	{
		get
		{
			return _ReturnDetailId;
		}
		set
		{
			_ReturnDetailId = value;
		}
	}

	public int DeptId
	{
		get
		{
			return _DeptId;
		}
		set
		{
			_DeptId = value;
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

	public int MaterialId
	{
		get
		{
			return _MaterialId;
		}
		set
		{
			_MaterialId = value;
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

	public int Rate
	{
		get
		{
			return _Rate;
		}
		set
		{
			_Rate = value;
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

	public MaterialReturnDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
