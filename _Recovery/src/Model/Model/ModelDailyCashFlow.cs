using System;

namespace Model;

public class ModelDailyCashFlow
{
	private Shop _Shop;

	private ActivityLog _ActivityLog;

	private DateTime _SDRDate;

	private string _PosMsg;

	private double _FranchisePaidToHO;

	private double _PhysicalCash5000;

	private double _PhysicalCash1000;

	private double _PhysicalCash500;

	private double _PhysicalCash100;

	private double _PhysicalCash50;

	private double _PhysicalCash20;

	private double _PhysicalCash10;

	private double _PhysicalCash5;

	private double _PhysicalCashOther;

	private DateTime _UpdatedOn;

	private DateTime _TransactionDate;

	private string _ShiftName;

	private string _POSCode;

	private double _SumbittedCash;

	private string _UserName;

	private string _SDRID;

	private double _PhysicalCashTotal;

	private double _ExchangeRate;

	public double PhysicalCashTotal
	{
		get
		{
			return _PhysicalCashTotal;
		}
		set
		{
			_PhysicalCashTotal = value;
		}
	}

	public double ExchanageRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

	public string SDRID
	{
		get
		{
			return _SDRID;
		}
		set
		{
			_SDRID = value;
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

	public double SumbittedCash
	{
		get
		{
			return _SumbittedCash;
		}
		set
		{
			_SumbittedCash = value;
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

	public string ShiftName
	{
		get
		{
			return _ShiftName;
		}
		set
		{
			_ShiftName = value;
		}
	}

	public DateTime TransactionDate
	{
		get
		{
			return _TransactionDate;
		}
		set
		{
			_TransactionDate = value;
		}
	}

	public double PhysicalCash20
	{
		get
		{
			return _PhysicalCash20;
		}
		set
		{
			_PhysicalCash20 = value;
		}
	}

	public double PhysicalCash5000
	{
		get
		{
			return _PhysicalCash5000;
		}
		set
		{
			_PhysicalCash5000 = value;
		}
	}

	public double PhysicalCashOther
	{
		get
		{
			return _PhysicalCashOther;
		}
		set
		{
			_PhysicalCashOther = value;
		}
	}

	public double PhysicalCash10
	{
		get
		{
			return _PhysicalCash10;
		}
		set
		{
			_PhysicalCash10 = value;
		}
	}

	public double PhysicalCash5
	{
		get
		{
			return _PhysicalCash5;
		}
		set
		{
			_PhysicalCash5 = value;
		}
	}

	public double PhysicalCash50
	{
		get
		{
			return _PhysicalCash50;
		}
		set
		{
			_PhysicalCash50 = value;
		}
	}

	public double PhysicalCash100
	{
		get
		{
			return _PhysicalCash100;
		}
		set
		{
			_PhysicalCash100 = value;
		}
	}

	public double PhysicalCash500
	{
		get
		{
			return _PhysicalCash500;
		}
		set
		{
			_PhysicalCash500 = value;
		}
	}

	public double PhysicalCash1000
	{
		get
		{
			return _PhysicalCash1000;
		}
		set
		{
			_PhysicalCash1000 = value;
		}
	}

	public double FranchisePaidToHO
	{
		get
		{
			return _FranchisePaidToHO;
		}
		set
		{
			_FranchisePaidToHO = value;
		}
	}

	public string PosMsg
	{
		get
		{
			return _PosMsg;
		}
		set
		{
			_PosMsg = value;
		}
	}

	public DateTime SDRDate
	{
		get
		{
			return _SDRDate;
		}
		set
		{
			_SDRDate = value;
		}
	}

	public DateTime UpdatedOn
	{
		get
		{
			return _UpdatedOn;
		}
		set
		{
			_UpdatedOn = value;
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

	public ModelDailyCashFlow()
	{
		_ExchangeRate = 1.0;
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
	}
}
