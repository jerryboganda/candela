using System;

namespace Model;

public class ProductAssembly
{
	private int _productAssemblyID;

	private double _Quantity;

	private DateTime _startDate;

	private int _productIDAssembly;

	private int _productIDPart;

	private int _AssemblyConsumptionLevel;

	private Product _productIDs;

	private string _RowState;

	private ActivityLog _ActivityLog;

	public int AssemblyConsumptionLevel
	{
		get
		{
			return _AssemblyConsumptionLevel;
		}
		set
		{
			_AssemblyConsumptionLevel = value;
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

	public int ProductAssemblyID
	{
		get
		{
			return _productAssemblyID;
		}
		set
		{
			_productAssemblyID = value;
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

	public DateTime StartDate
	{
		get
		{
			return _startDate;
		}
		set
		{
			_startDate = value;
		}
	}

	public int ProductIDAssembly
	{
		get
		{
			return _productIDAssembly;
		}
		set
		{
			_productIDAssembly = value;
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

	public Product Product
	{
		get
		{
			return _productIDs;
		}
		set
		{
			_productIDs = value;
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

	public ProductAssembly()
	{
		_ActivityLog = new ActivityLog();
	}
}
