using System.Diagnostics;

namespace Model;

public class SearchProduct
{
	private string _ServerName;

	private string _DBName;

	private string _UserName;

	private string _Password;

	public string ServerName
	{
		get
		{
			return _ServerName;
		}
		set
		{
			_ServerName = value;
		}
	}

	public string DBName
	{
		get
		{
			return _DBName;
		}
		set
		{
			_DBName = value;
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

	[DebuggerNonUserCode]
	public SearchProduct()
	{
	}
}
