using System;
using System.Data;

namespace Model;

public class Kitting
{
	private DataTable _SellingProductsDataTable;

	private SecurityUser _User;

	private DataTable _ReturningProductsDataTable;

	private int _ShopID;

	private DateTime _SaleDate;

	private string _POSCode;

	private int _SupplierId;

	private string _StrKUIDs;

	private string _StrQuantities;

	private string _Source;

	public DataTable SellingProductsDataTable
	{
		get
		{
			return _SellingProductsDataTable;
		}
		set
		{
			_SellingProductsDataTable = value;
		}
	}

	public DataTable ReturningProductsDataTable
	{
		get
		{
			return _ReturningProductsDataTable;
		}
		set
		{
			_ReturningProductsDataTable = value;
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

	public DateTime SaleDate
	{
		get
		{
			return _SaleDate;
		}
		set
		{
			_SaleDate = value;
		}
	}

	public string POSCode
	{
		get
		{
			return _POSCode;
		}
		set
		{
			_POSCode = value;
		}
	}

	public int SupplierID
	{
		get
		{
			return _SupplierId;
		}
		set
		{
			_SupplierId = value;
		}
	}

	public string StrSKUIDs
	{
		get
		{
			return _StrKUIDs;
		}
		set
		{
			_StrKUIDs = value;
		}
	}

	public string StrQuantities
	{
		get
		{
			return _StrQuantities;
		}
		set
		{
			_StrQuantities = value;
		}
	}

	public string Source
	{
		get
		{
			return _Source;
		}
		set
		{
			_Source = value;
		}
	}

	public SecurityUser User
	{
		get
		{
			return _User;
		}
		set
		{
			_User = value;
		}
	}

	public Kitting()
	{
		_Source = "";
	}
}
