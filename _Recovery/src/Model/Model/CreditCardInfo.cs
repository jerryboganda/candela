using System;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class CreditCardInfo
{
	private ActivityLog _ActivityLog;

	private int _Shop_Id;

	private string _MsgTypeIdentifier;

	private string _TransSeqNo;

	private string _cardExpDate;

	private string _BatchNo;

	private string _CreditCardType;

	private int _CreditCardTypeID;

	private string _InvoiceNo;

	private string _ApprovalCode;

	private string _TerminalID;

	private string _MerchantID;

	private string _CardRespncCode;

	private string _TransRefNo;

	private string _AdditionalDataField;

	private string _CardNo;

	private string _CardHolderName;

	private string _Amount;

	private bool _ManualCharged;

	private bool _TestTransaction;

	private int _integratedMachine;

	private int _creditcardID;

	private DateTime _TransDate;

	private string _AuthNo;

	private string _Response;

	public string Shop_Id
	{
		get
		{
			return Conversions.ToString(_Shop_Id);
		}
		set
		{
			_Shop_Id = Conversions.ToInteger(value);
		}
	}

	public string MsgTypeIdentifier
	{
		get
		{
			return _MsgTypeIdentifier;
		}
		set
		{
			_MsgTypeIdentifier = value;
		}
	}

	public string TransSeqNo
	{
		get
		{
			return _TransSeqNo;
		}
		set
		{
			_TransSeqNo = value;
		}
	}

	public string cardExpDate
	{
		get
		{
			return _cardExpDate;
		}
		set
		{
			_cardExpDate = value;
		}
	}

	public string BatchNo
	{
		get
		{
			return _BatchNo;
		}
		set
		{
			_BatchNo = value;
		}
	}

	public string CreditCardType
	{
		get
		{
			return _CreditCardType;
		}
		set
		{
			_CreditCardType = value;
		}
	}

	public int CreditCardTypeID
	{
		get
		{
			return _CreditCardTypeID;
		}
		set
		{
			_CreditCardTypeID = value;
		}
	}

	public string InvoiceNo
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

	public string ApprovalCode
	{
		get
		{
			return _ApprovalCode;
		}
		set
		{
			_ApprovalCode = value;
		}
	}

	public string TerminalID
	{
		get
		{
			return _TerminalID;
		}
		set
		{
			_TerminalID = value;
		}
	}

	public string MerchantID
	{
		get
		{
			return _MerchantID;
		}
		set
		{
			_MerchantID = value;
		}
	}

	public string CardRespncCode
	{
		get
		{
			return _CardRespncCode;
		}
		set
		{
			_CardRespncCode = value;
		}
	}

	public string TransRefNo
	{
		get
		{
			return _TransRefNo;
		}
		set
		{
			_TransRefNo = value;
		}
	}

	public string AdditionalDataField
	{
		get
		{
			return _AdditionalDataField;
		}
		set
		{
			_AdditionalDataField = value;
		}
	}

	public string CardNo
	{
		get
		{
			return _CardNo;
		}
		set
		{
			_CardNo = value;
		}
	}

	public string CardHolderName
	{
		get
		{
			return _CardHolderName;
		}
		set
		{
			_CardHolderName = value;
		}
	}

	public string Amount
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

	public bool ManualCharged
	{
		get
		{
			return _ManualCharged;
		}
		set
		{
			_ManualCharged = value;
		}
	}

	public bool TestTransaction
	{
		get
		{
			return _TestTransaction;
		}
		set
		{
			_TestTransaction = value;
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

	public int integratedMachine
	{
		get
		{
			return _integratedMachine;
		}
		set
		{
			_integratedMachine = value;
		}
	}

	public int creditcardID
	{
		get
		{
			return _creditcardID;
		}
		set
		{
			_creditcardID = value;
		}
	}

	public DateTime TransDate
	{
		get
		{
			return _TransDate;
		}
		set
		{
			_TransDate = value;
		}
	}

	public string AuthNo
	{
		get
		{
			return _AuthNo;
		}
		set
		{
			_AuthNo = value;
		}
	}

	public string Response
	{
		get
		{
			return _Response;
		}
		set
		{
			_Response = value;
		}
	}

	[DebuggerNonUserCode]
	public CreditCardInfo()
	{
	}
}
