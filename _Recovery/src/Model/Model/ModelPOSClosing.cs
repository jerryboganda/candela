using System;

namespace Model;

public class ModelPOSClosing
{
	private ActivityLog _ActivityLog;

	private Shop _Shop;

	private string _ShiftName;

	private DateTime _SDRDate;

	private string _Message;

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

	private string _SDRID;

	private double _ClosingBalance;

	private double _CashDifference;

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

	public string Message
	{
		get
		{
			return _Message;
		}
		set
		{
			_Message = value;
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

	public double ClosingBalance
	{
		get
		{
			return _ClosingBalance;
		}
		set
		{
			_ClosingBalance = value;
		}
	}

	public double CashDifference
	{
		get
		{
			return _CashDifference;
		}
		set
		{
			_CashDifference = value;
		}
	}

	public ModelPOSClosing()
	{
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
	}
}
