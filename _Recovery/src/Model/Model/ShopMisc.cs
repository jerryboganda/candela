using System;

namespace Model;

[Serializable]
public class ShopMisc
{
	private string _ShopIP;

	private Shop _shop;

	private string _ShopWindowusername;

	private ActivityLog _ActivityLog;

	private string _ShopSQLInstance;

	private string _ShopCandelaPath;

	private string _ShopwindowPass;

	private string _MailServer;

	private string _EmailAddress;

	private string _UserName;

	private string _Password;

	private string _MerchantShop;

	private bool _EnableSSL;

	private string _OneLoadUserName;

	private string _OneLoadPass;

	private string _PrescriptionPath;

	public Shop Shop
	{
		get
		{
			return _shop;
		}
		set
		{
			_shop = value;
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

	public string Merchantshop
	{
		get
		{
			return _MerchantShop;
		}
		set
		{
			_MerchantShop = value;
		}
	}

	public string MailServer
	{
		get
		{
			return _MailServer;
		}
		set
		{
			_MailServer = value;
		}
	}

	public string EmailAddress
	{
		get
		{
			return _EmailAddress;
		}
		set
		{
			_EmailAddress = value;
		}
	}

	public string UserName
	{
		get
		{
			return _UserName;
		}
		set
		{
			_UserName = value;
		}
	}

	public string Password
	{
		get
		{
			return _Password;
		}
		set
		{
			_Password = value;
		}
	}

	public bool EnableSSL
	{
		get
		{
			return _EnableSSL;
		}
		set
		{
			_EnableSSL = value;
		}
	}

	public string ShopIP
	{
		get
		{
			return _ShopIP;
		}
		set
		{
			_ShopIP = value;
		}
	}

	public string ShopWindowusername
	{
		get
		{
			return _ShopWindowusername;
		}
		set
		{
			_ShopWindowusername = value;
		}
	}

	public string ShopSqlinstancename
	{
		get
		{
			return _ShopSQLInstance;
		}
		set
		{
			_ShopSQLInstance = value;
		}
	}

	public string ShopCAndelaPath
	{
		get
		{
			return _ShopCandelaPath;
		}
		set
		{
			_ShopCandelaPath = value;
		}
	}

	public string ShopWindowPass
	{
		get
		{
			return _ShopwindowPass;
		}
		set
		{
			_ShopwindowPass = value;
		}
	}

	public string OneLoadUserName
	{
		get
		{
			return _OneLoadUserName;
		}
		set
		{
			_OneLoadUserName = value;
		}
	}

	public string OneLoadPass
	{
		get
		{
			return _OneLoadPass;
		}
		set
		{
			_OneLoadPass = value;
		}
	}

	public string PrescriptionPath
	{
		get
		{
			return _PrescriptionPath;
		}
		set
		{
			_PrescriptionPath = value;
		}
	}

	public ShopMisc()
	{
		_ActivityLog = new ActivityLog();
	}
}
