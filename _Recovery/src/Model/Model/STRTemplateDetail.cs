namespace Model;

public class STRTemplateDetail
{
	private int _ShopID;

	private int _SizeID;

	private double _Qty;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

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

	public int SizeID
	{
		get
		{
			return _SizeID;
		}
		set
		{
			_SizeID = value;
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

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	public STRTemplateDetail()
	{
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
