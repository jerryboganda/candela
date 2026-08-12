using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class SalespersonPaymentModel
{
	private int _SalespersonPaymentID;

	private int _SalespersonID;

	private Shop _Shop;

	private string _ReceiptNO;

	private DateTime _TransactionDate;

	private double _Amount;

	private string _BankName;

	private string _SalespersonName;

	private string _ChequeNo;

	private int _PaymentTypeID;

	private int _MemberShopID;

	private string _TransactionType;

	private string _Comments;

	private DateTime _TransactionTime;

	private ActivityLog _ActivityLog;

	private double _LastClosingAmount;

	private double _SaleAmount;

	private double _ReceiveAmount;

	private CreditCard _CreditCard;

	private double _ExchangeRate;

	private double _CashAmount;

	private string _POSCOde;

	private List<TenderPaymentDetails> _ListOfTenderPaymentDetails;

	private string _PaymentID;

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

	public int SalespersonPaymentID
	{
		get
		{
			return _SalespersonPaymentID;
		}
		set
		{
			_SalespersonPaymentID = value;
		}
	}

	public int SalespersonID
	{
		get
		{
			return _SalespersonID;
		}
		set
		{
			_SalespersonID = value;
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

	public int MemberShopID
	{
		get
		{
			return _MemberShopID;
		}
		set
		{
			_MemberShopID = value;
		}
	}

	public string ReceiptNO
	{
		get
		{
			return _ReceiptNO;
		}
		set
		{
			_ReceiptNO = value;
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

	public double Amount
	{
		get
		{
			return _Amount;
		}
		set
		{
			_Amount = value;
		}
	}

	public string BankName
	{
		get
		{
			return _BankName;
		}
		set
		{
			_BankName = value;
		}
	}

	public string SalespersonName
	{
		get
		{
			return _SalespersonName;
		}
		set
		{
			_SalespersonName = value;
		}
	}

	public string ChequeNo
	{
		get
		{
			return _ChequeNo;
		}
		set
		{
			_ChequeNo = value;
		}
	}

	public int PaymentTypeID
	{
		get
		{
			return _PaymentTypeID;
		}
		set
		{
			_PaymentTypeID = value;
		}
	}

	public string TransactionType
	{
		get
		{
			return _TransactionType;
		}
		set
		{
			_TransactionType = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public DateTime TransactionTime
	{
		get
		{
			return _TransactionTime;
		}
		set
		{
			_TransactionTime = value;
		}
	}

	public double LastClosingAmount
	{
		get
		{
			return _LastClosingAmount;
		}
		set
		{
			_LastClosingAmount = value;
		}
	}

	public double SaleAmount
	{
		get
		{
			return _SaleAmount;
		}
		set
		{
			_SaleAmount = value;
		}
	}

	public double ReceiveAmount
	{
		get
		{
			return _ReceiveAmount;
		}
		set
		{
			_ReceiveAmount = value;
		}
	}

	public CreditCard CreditCard
	{
		get
		{
			return _CreditCard;
		}
		set
		{
			_CreditCard = value;
		}
	}

	public double CashAmount
	{
		get
		{
			return _CashAmount;
		}
		set
		{
			_CashAmount = value;
		}
	}

	public string POSCode
	{
		get
		{
			return _POSCOde;
		}
		set
		{
			_POSCOde = value;
		}
	}

	public List<TenderPaymentDetails> ListOfTenderPaymentDetails
	{
		get
		{
			return _ListOfTenderPaymentDetails;
		}
		set
		{
			_ListOfTenderPaymentDetails = value;
		}
	}

	public string PaymentID
	{
		get
		{
			return _PaymentID;
		}
		set
		{
			_PaymentID = value;
		}
	}

	public SalespersonPaymentModel()
	{
		_ExchangeRate = 1.0;
		_CashAmount = 0.0;
		_ListOfTenderPaymentDetails = new List<TenderPaymentDetails>();
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
		_CreditCard = new CreditCard();
	}
}
