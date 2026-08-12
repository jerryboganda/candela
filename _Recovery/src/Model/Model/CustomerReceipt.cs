using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class CustomerReceipt
{
	private int _CustomerReceiptID;

	private Shop _Shop;

	private Customer _Customer;

	private string _ReceiptNO;

	private DateTime _TransactionDate;

	private double _Amount;

	private string _BankName;

	private string _ChequeNo;

	private int _PaymentTypeID;

	private int _MemberShopID;

	private string _TransactionType;

	private string _Comments;

	private DateTime _TransactionTime;

	private string _PostCode;

	private ActivityLog _ActivityLog;

	private DateTime _LastClosingDate;

	private double _OpeningAmount;

	private double _LastClosingAmount;

	private double _SaleAmount;

	private double _ReceiveAmount;

	private double _PaidAmount;

	private string _POSCOde;

	private long _CreditLimit;

	private CreditCard _CreditCard;

	private double _ExchangeRate;

	private double _CashAmount;

	private List<TenderPaymentDetails> _ListOfTenderPaymentDetails;

	private string _PaymentID;

	private string _RespCode;

	private string _RespMessage;

	private string _ReferenceNum;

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

	public int CustomerReceiptID
	{
		get
		{
			return _CustomerReceiptID;
		}
		set
		{
			_CustomerReceiptID = value;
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

	public Customer Customer
	{
		get
		{
			return _Customer;
		}
		set
		{
			_Customer = value;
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

	public string PostCode
	{
		get
		{
			return _PostCode;
		}
		set
		{
			_PostCode = value;
		}
	}

	public DateTime LastClsoingDate
	{
		get
		{
			return _LastClosingDate;
		}
		set
		{
			_LastClosingDate = value;
		}
	}

	public double OpeningBalance
	{
		get
		{
			return _OpeningAmount;
		}
		set
		{
			_OpeningAmount = value;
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

	public double PaidAmount
	{
		get
		{
			return _PaidAmount;
		}
		set
		{
			_PaidAmount = value;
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

	public long CreditLimit
	{
		get
		{
			return _CreditLimit;
		}
		set
		{
			_CreditLimit = value;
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

	public string RespCode
	{
		get
		{
			return _RespCode;
		}
		set
		{
			_RespCode = value;
		}
	}

	public string RespMessage
	{
		get
		{
			return _RespMessage;
		}
		set
		{
			_RespMessage = value;
		}
	}

	public string ReferenceNum
	{
		get
		{
			return _ReferenceNum;
		}
		set
		{
			_ReferenceNum = value;
		}
	}

	public CustomerReceipt()
	{
		_ExchangeRate = 1.0;
		_CashAmount = 0.0;
		_ListOfTenderPaymentDetails = new List<TenderPaymentDetails>();
		_ActivityLog = new ActivityLog();
		_Customer = new Customer();
		_Shop = new Shop();
		_CreditCard = new CreditCard();
	}
}
