using System;

namespace Model;

[Serializable]
public class ShopEmail
{
	private string _MailServer;

	private Shop _shop;

	private string _EmailAddress;

	private ActivityLog _ActivityLog;

	private string _UserName;

	private string _Password;

	private bool _EnableSSL;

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

	public ShopEmail()
	{
		_ActivityLog = new ActivityLog();
	}
}
