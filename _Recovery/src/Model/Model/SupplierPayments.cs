using System;
using System.Collections.Generic;
using Utility;

namespace Model;

public class SupplierPayments
{
	private int _ID;

	private int _InvoiceShopId;

	private Supplier _Supplier;

	private double _PaymentAmount;

	private SupplierPaymentMode _PaymentMode;

	private string _Comments;

	private string _ChequeNo;

	private string _BankName;

	private double _OpeningBalance;

	private double _TotalPurchases;

	private double _TotalReturns;

	private double _PaidAmount;

	private double _NetPayables;

	private Invoice _InvoiceNo;

	private Shop _Shop;

	private ActivityLog _ActivityLog;

	private bool _IsCheckBounce;

	private global::Utility.Utility.EnumTransactionType _TransactionType;

	private DateTime _PaymentDate;

	private SecurityUser _User;

	private SupplierLedger _SupplierLedger;

	private double _ExchangeRate;

	private double _CashAmount;

	private object _CreditCard;

	private List<TenderPaymentDetails> _ListOfTenderPaymentDetails;

	public int InvoiceShopId
	{
		get
		{
			return _InvoiceShopId;
		}
		set
		{
			_InvoiceShopId = value;
		}
	}

	public SupplierLedger SupplierLedger
	{
		get
		{
			return _SupplierLedger;
		}
		set
		{
			_SupplierLedger = value;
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

	public DateTime PaymentDate
	{
		get
		{
			return _PaymentDate;
		}
		set
		{
			_PaymentDate = value;
		}
	}

	public global::Utility.Utility.EnumTransactionType TransactionType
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

	public bool IsCechkBounce
	{
		get
		{
			return _IsCheckBounce;
		}
		set
		{
			_IsCheckBounce = value;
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

	public Invoice Invoice
	{
		get
		{
			return _InvoiceNo;
		}
		set
		{
			_InvoiceNo = value;
		}
	}

	public double NetPayables => Math.Round(_OpeningBalance + _TotalPurchases - _PaidAmount + _TotalReturns, global::Utility.Utility.gintAmountRound);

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

	public double TotalReturns
	{
		get
		{
			return _TotalReturns;
		}
		set
		{
			_TotalReturns = value;
		}
	}

	public double TotalPurchases
	{
		get
		{
			return _TotalPurchases;
		}
		set
		{
			_TotalPurchases = value;
		}
	}

	public double OpeningBalance
	{
		get
		{
			return _OpeningBalance;
		}
		set
		{
			_OpeningBalance = value;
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

	public SupplierPaymentMode PaymentMode
	{
		get
		{
			return _PaymentMode;
		}
		set
		{
			_PaymentMode = value;
		}
	}

	public double PaymentAmount
	{
		get
		{
			return _PaymentAmount;
		}
		set
		{
			_PaymentAmount = value;
		}
	}

	public Supplier Supplier
	{
		get
		{
			return _Supplier;
		}
		set
		{
			_Supplier = value;
		}
	}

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

	public CreditCard CreditCard
	{
		get
		{
			return (CreditCard)_CreditCard;
		}
		set
		{
			_CreditCard = value;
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

	public SupplierPayments()
	{
		_ID = 0;
		_InvoiceShopId = 0;
		_PaymentAmount = 0.0;
		_Comments = string.Empty;
		_ChequeNo = string.Empty;
		_BankName = string.Empty;
		_OpeningBalance = 0.0;
		_TotalPurchases = 0.0;
		_TotalReturns = 0.0;
		_PaidAmount = 0.0;
		_NetPayables = 0.0;
		_TransactionType = global::Utility.Utility.EnumTransactionType.Payment;
		_ExchangeRate = 1.0;
		_CashAmount = 0.0;
		_CreditCard = new CreditCard();
		_ListOfTenderPaymentDetails = new List<TenderPaymentDetails>();
	}
}
