using System;

namespace Model;

public class ShopCashManagment
{
	private double _shopcashid;

	private double _shopid;

	private DateTime? _starttime;

	private double _openingcash;

	private DateTime? _endtime;

	private bool _close_status;

	private double _Customer_Reciept;

	private double _From_Ho;

	private double _From_bank;

	private double _Expenses;

	private double _Supplier_Payment;

	private double _Cash_to_Ho;

	private double _Cash_to_bank;

	private double _Skimmed_cash;

	private double _Cash_to_POS;

	private double _system_cash;

	private double _Physical_cash;

	private double _Difference;

	private double _Cash_submitted;

	private double _Closing_cash_in_shop;

	private double _Closing_cash_in_POS;

	private double _Cash_difference_at_POS;

	private double _Cash_Difference_at_shop;

	private double _Cash_Counted;

	private double _Cash_submitted_to_bank;

	private double _Cash_Submitted_to_HO;

	private int _Headoffice_Account_Id;

	private int _Bank_Account_Id;

	private string _POSCode;

	private double _PosSubmittedCash;

	private double _ExchangeRate;

	private double _MiscIncome;

	private double _OtherInFlow;

	private double _OtherOutFlow;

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

	public double shopcashid
	{
		get
		{
			return _shopcashid;
		}
		set
		{
			_shopcashid = value;
		}
	}

	public double ExchangeRate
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

	public double shopid
	{
		get
		{
			return _shopid;
		}
		set
		{
			_shopid = value;
		}
	}

	public DateTime? starttime
	{
		get
		{
			return _starttime;
		}
		set
		{
			_starttime = value;
		}
	}

	public DateTime? endtime
	{
		get
		{
			return _endtime;
		}
		set
		{
			_endtime = value;
		}
	}

	public double openingcash
	{
		get
		{
			return _openingcash;
		}
		set
		{
			_openingcash = value;
		}
	}

	public bool close_status
	{
		get
		{
			return _close_status;
		}
		set
		{
			_close_status = value;
		}
	}

	public double Customer_Reciept
	{
		get
		{
			return _Customer_Reciept;
		}
		set
		{
			_Customer_Reciept = value;
		}
	}

	public double From_Ho
	{
		get
		{
			return _From_Ho;
		}
		set
		{
			_From_Ho = value;
		}
	}

	public double From_bank
	{
		get
		{
			return _From_bank;
		}
		set
		{
			_From_bank = value;
		}
	}

	public double Expenses
	{
		get
		{
			return _Expenses;
		}
		set
		{
			_Expenses = value;
		}
	}

	public double Supplier_Payment
	{
		get
		{
			return _Supplier_Payment;
		}
		set
		{
			_Supplier_Payment = value;
		}
	}

	public double Cash_to_Ho
	{
		get
		{
			return _Cash_to_Ho;
		}
		set
		{
			_Cash_to_Ho = value;
		}
	}

	public double Cash_to_bank
	{
		get
		{
			return _Cash_to_bank;
		}
		set
		{
			_Cash_to_bank = value;
		}
	}

	public double Skimmed_cash
	{
		get
		{
			return _Skimmed_cash;
		}
		set
		{
			_Skimmed_cash = value;
		}
	}

	public double Cash_to_POS
	{
		get
		{
			return _Cash_to_POS;
		}
		set
		{
			_Cash_to_POS = value;
		}
	}

	public double system_cash
	{
		get
		{
			return _system_cash;
		}
		set
		{
			_system_cash = value;
		}
	}

	public double Physical_cash
	{
		get
		{
			return _Physical_cash;
		}
		set
		{
			_Physical_cash = value;
		}
	}

	public double Difference
	{
		get
		{
			return _Difference;
		}
		set
		{
			_Difference = value;
		}
	}

	public double Cash_submitted
	{
		get
		{
			return _Cash_submitted;
		}
		set
		{
			_Cash_submitted = value;
		}
	}

	public double Closing_cash_in_shop
	{
		get
		{
			return _Closing_cash_in_shop;
		}
		set
		{
			_Closing_cash_in_shop = value;
		}
	}

	public double Closing_cash_in_POS
	{
		get
		{
			return _Closing_cash_in_POS;
		}
		set
		{
			_Closing_cash_in_POS = value;
		}
	}

	public double Cash_difference_at_POS
	{
		get
		{
			return _Cash_difference_at_POS;
		}
		set
		{
			_Cash_difference_at_POS = value;
		}
	}

	public double Cash_Difference_at_shop
	{
		get
		{
			return _Cash_Difference_at_shop;
		}
		set
		{
			_Cash_Difference_at_shop = value;
		}
	}

	public double Cash_Counted
	{
		get
		{
			return _Cash_Counted;
		}
		set
		{
			_Cash_Counted = value;
		}
	}

	public double Cash_submitted_to_bank
	{
		get
		{
			return _Cash_submitted_to_bank;
		}
		set
		{
			_Cash_submitted_to_bank = value;
		}
	}

	public double Cash_Submitted_to_HO
	{
		get
		{
			return _Cash_Submitted_to_HO;
		}
		set
		{
			_Cash_Submitted_to_HO = value;
		}
	}

	public int Headoffice_Account_Id
	{
		get
		{
			return _Headoffice_Account_Id;
		}
		set
		{
			_Headoffice_Account_Id = value;
		}
	}

	public int Bank_Account_Id
	{
		get
		{
			return _Bank_Account_Id;
		}
		set
		{
			_Bank_Account_Id = value;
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

	public double PosSubmittedCash
	{
		get
		{
			return _PosSubmittedCash;
		}
		set
		{
			_PosSubmittedCash = value;
		}
	}

	public double MiscIncome
	{
		get
		{
			return _MiscIncome;
		}
		set
		{
			_MiscIncome = value;
		}
	}

	public double OtherInFlow
	{
		get
		{
			return _OtherInFlow;
		}
		set
		{
			_OtherInFlow = value;
		}
	}

	public double OtherOutFlow
	{
		get
		{
			return _OtherOutFlow;
		}
		set
		{
			_OtherOutFlow = value;
		}
	}

	public ShopCashManagment()
	{
		_ExchangeRate = 1.0;
	}
}
