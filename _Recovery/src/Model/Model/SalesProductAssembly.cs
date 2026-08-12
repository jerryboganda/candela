using System;

namespace Model;

[Serializable]
public class SalesProductAssembly
{
	private int _SaleID;

	private int _ShopID;

	private int _AssemblyID;

	private int _productIDPart;

	private double _Quantity;

	private double _ProductPrice;

	private string _RowState;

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

	public int AssemblyID
	{
		get
		{
			return _AssemblyID;
		}
		set
		{
			_AssemblyID = value;
		}
	}

	public int SaleID
	{
		get
		{
			return _SaleID;
		}
		set
		{
			_SaleID = value;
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

	public int ProductIDPart
	{
		get
		{
			return _productIDPart;
		}
		set
		{
			_productIDPart = value;
		}
	}

	public double Quantity
	{
		get
		{
			return _Quantity;
		}
		set
		{
			_Quantity = value;
		}
	}

	public double ProductPrice
	{
		get
		{
			return _ProductPrice;
		}
		set
		{
			_ProductPrice = value;
		}
	}

	public string RowState
	{
		get
		{
			return _RowState;
		}
		set
		{
			_RowState = value;
		}
	}

	public SalesProductAssembly()
	{
		_SaleID = 0;
		_ShopID = 0;
		_AssemblyID = 0;
		_productIDPart = 0;
		_Quantity = 0.0;
		_ProductPrice = 0.0;
		_RowState = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
