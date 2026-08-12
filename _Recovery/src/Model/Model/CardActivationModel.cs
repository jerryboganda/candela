namespace Model;

public class CardActivationModel
{
	private string _NIC;

	private string _FamilyCode;

	private string _SecurityCode;

	private string _CustomerName;

	private string _MobileNO;

	private string _HomeNO;

	private int _city;

	private int _Area;

	private string _randomNum;

	private Shop _Shop;

	private int _MemberID;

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

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public int MemberID
	{
		get
		{
			return _MemberID;
		}
		set
		{
			_MemberID = value;
		}
	}

	public string NIC
	{
		get
		{
			return _NIC;
		}
		set
		{
			_NIC = value;
		}
	}

	public string SecurityCode
	{
		get
		{
			return _SecurityCode;
		}
		set
		{
			_SecurityCode = value;
		}
	}

	public string FamilyCode
	{
		get
		{
			return _FamilyCode;
		}
		set
		{
			_FamilyCode = value;
		}
	}

	public string CustomerName
	{
		get
		{
			return _CustomerName;
		}
		set
		{
			_CustomerName = value;
		}
	}

	public string MobileNO
	{
		get
		{
			return _MobileNO;
		}
		set
		{
			_MobileNO = value;
		}
	}

	public string HomeNO
	{
		get
		{
			return _HomeNO;
		}
		set
		{
			_HomeNO = value;
		}
	}

	public int city
	{
		get
		{
			return _city;
		}
		set
		{
			_city = value;
		}
	}

	public int Area
	{
		get
		{
			return _Area;
		}
		set
		{
			_Area = value;
		}
	}

	public string randomNum
	{
		get
		{
			return _randomNum;
		}
		set
		{
			_randomNum = value;
		}
	}

	public CardActivationModel()
	{
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
	}
}
