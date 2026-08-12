using System.Diagnostics;

namespace Candela;

public class PasswordModel
{
	private string _CallingFor;

	private int _ShopID;

	private string _SalesPersonCode;

	private string _SalesPersonName;

	private string _SalesPersonType;

	private int _SalesPersonID;

	public string CallingFor
	{
		get
		{
			return _CallingFor;
		}
		set
		{
			_CallingFor = value;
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

	public string SalesPersonCode
	{
		get
		{
			return _SalesPersonCode;
		}
		set
		{
			_SalesPersonCode = value;
		}
	}

	public int SalesPersonID
	{
		get
		{
			return _SalesPersonID;
		}
		set
		{
			_SalesPersonID = value;
		}
	}

	public string SalesPersonName
	{
		get
		{
			return _SalesPersonName;
		}
		set
		{
			_SalesPersonName = value;
		}
	}

	public string SalesPersonType
	{
		get
		{
			return _SalesPersonType;
		}
		set
		{
			_SalesPersonType = value;
		}
	}

	[DebuggerNonUserCode]
	public PasswordModel()
	{
	}
}
