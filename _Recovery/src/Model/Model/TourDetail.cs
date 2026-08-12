using System.Diagnostics;

namespace Model;

public class TourDetail
{
	private int _ID;

	private int _TourID;

	private int _VisitorType;

	private string _Nation;

	private string _City;

	private string _Ethnic;

	private string _Province;

	private string _Barcode;

	private int _ShopID;

	private int _AgeGroupID;

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public int TourID
	{
		get
		{
			return _TourID;
		}
		set
		{
			_TourID = value;
		}
	}

	public int VisitorType
	{
		get
		{
			return _VisitorType;
		}
		set
		{
			_VisitorType = value;
		}
	}

	public string Nation
	{
		get
		{
			return _Nation;
		}
		set
		{
			_Nation = value;
		}
	}

	public string City
	{
		get
		{
			return _City;
		}
		set
		{
			_City = value;
		}
	}

	public string Ethnic
	{
		get
		{
			return _Ethnic;
		}
		set
		{
			_Ethnic = value;
		}
	}

	public string Province
	{
		get
		{
			return _Province;
		}
		set
		{
			_Province = value;
		}
	}

	public string Barcode
	{
		get
		{
			return _Barcode;
		}
		set
		{
			_Barcode = value;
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

	public int AgeGroupID
	{
		get
		{
			return _AgeGroupID;
		}
		set
		{
			_AgeGroupID = value;
		}
	}

	[DebuggerNonUserCode]
	public TourDetail()
	{
	}
}
