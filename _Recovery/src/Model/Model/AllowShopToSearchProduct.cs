namespace Model;

public class AllowShopToSearchProduct
{
	private int _AllowShopID;

	private int _ShopID;

	private string _AllowedShopsIds;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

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

	public int AllowShopID
	{
		get
		{
			return _AllowShopID;
		}
		set
		{
			_AllowShopID = value;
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

	public string AllowedShopsIds
	{
		get
		{
			return _AllowedShopsIds;
		}
		set
		{
			_AllowedShopsIds = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
		}
	}

	public AllowShopToSearchProduct()
	{
		_AllowedShopsIds = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
