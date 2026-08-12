using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class Customer
{
	private string _MemberNTN;

	private int _MemberID;

	private int _MemberNo;

	private Shop _Shop;

	private int _MemberRefNo;

	private int _FeeExemption;

	private int _MemberTypeID;

	private DateTime _StartDate;

	private DateTime _ExpiryDate;

	private string _MemberName;

	private string _MemberOccupation;

	private string _SpouseName;

	private string _SpouseOccupation;

	private string _HouseAddress;

	private string _BlockAddress;

	private string _StreetAddress;

	private int _CityID;

	private Area _CityArea;

	private string _country;

	private string _Email;

	private string _PhoneRes;

	private string _PhoneOff;

	private string _PhoneMobile;

	private string _status;

	private int _MailingStatus;

	private int _GroupID;

	private int _CardDuplicateNO;

	private string _Comments;

	private DateTime? _MemberDOB;

	private DateTime _MemberAnni;

	private string _NICNo;

	private string _Gender;

	private DateTime _EndDate;

	private string _MemberSecurityCode;

	private int _CreditLimit;

	private bool _AllowCredit;

	private int _CreditCardId;

	private string _CustAddress;

	private int _MemberRedemptionShopID;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private int _GLAccountNo;

	private double _MembershipFee;

	private double _RenewFee;

	private double _MemberDiscount;

	private double _TotalPayable;

	private int _PaymentMode;

	private bool _DuplicateCardNo;

	private bool _RenewCard;

	private bool _ChangeMemberCode;

	private string _CustomerRefName;

	private string _RefPhoneRes;

	private bool _OnlyApplied;

	private bool _SingleSearch;

	private bool _ShowExpired;

	private int _ShowPendingRequests;

	private bool _ExactValue;

	private string _PosCode;

	private double _OpeningBalance;

	private DateTime _OpeningDate;

	private string _PurchaseFrom;

	private string _PurchaseTo;

	private DateTime _PurchaseFromDate;

	private DateTime _PurchaseToDate;

	private int _EnteredBy;

	private string _Source;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private int _Defaultbranch;

	private string _CustomerTitle;

	private bool _CardApproval;

	private string _CardPinCode;

	private List<CustAccList> _CustList;

	private string _FamilyCode;

	private string _AlternateCardNo;

	private int _CardRenewReason;

	private string _RenewRemarks;

	private DateTime _RenewDate;

	private bool _Ispermanent;

	private string _RandomNum;

	private string _GSTRegNo;

	private string _ThirdPartyIntg;

	private int _ReasonOfDuplicatCard;

	private string _DescOfDuplicateCard;

	private DateTime _DateOfDuplicateCard;

	private decimal _PointsForDup;

	private int _MobileNetwork;

	private int _MaritalStatus;

	private string _InvoiceNo;

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public int Defaultbranch
	{
		get
		{
			return _Defaultbranch;
		}
		set
		{
			_Defaultbranch = value;
		}
	}

	public string CustomerTitle
	{
		get
		{
			return _CustomerTitle;
		}
		set
		{
			_CustomerTitle = value;
		}
	}

	public bool CardApproval
	{
		get
		{
			return _CardApproval;
		}
		set
		{
			_CardApproval = value;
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

	public string MemberNTN
	{
		get
		{
			return _MemberNTN;
		}
		set
		{
			_MemberNTN = value;
		}
	}

	public int MemberID
	{
		get
		{
			return _MemberID;
		}
		set
		{
			_MemberID = value;
		}
	}

	public int MemberNo
	{
		get
		{
			return _MemberNo;
		}
		set
		{
			_MemberNo = value;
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

	public int MemberRefNo
	{
		get
		{
			return _MemberRefNo;
		}
		set
		{
			_MemberRefNo = value;
		}
	}

	public int FeeExemption
	{
		get
		{
			return _FeeExemption;
		}
		set
		{
			_FeeExemption = value;
		}
	}

	public int MemberTypeID
	{
		get
		{
			return _MemberTypeID;
		}
		set
		{
			_MemberTypeID = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
		}
	}

	public DateTime ExpiryDate
	{
		get
		{
			return _ExpiryDate;
		}
		set
		{
			_ExpiryDate = value;
		}
	}

	public string MemberName
	{
		get
		{
			return _MemberName;
		}
		set
		{
			_MemberName = value;
		}
	}

	public string MemberOccupation
	{
		get
		{
			return _MemberOccupation;
		}
		set
		{
			_MemberOccupation = value;
		}
	}

	public string SpouseName
	{
		get
		{
			return _SpouseName;
		}
		set
		{
			_SpouseName = value;
		}
	}

	public string SpouseOccupation
	{
		get
		{
			return _SpouseOccupation;
		}
		set
		{
			_SpouseOccupation = value;
		}
	}

	public string HouseAddress
	{
		get
		{
			return _HouseAddress;
		}
		set
		{
			_HouseAddress = value;
		}
	}

	public string BlockAddress
	{
		get
		{
			return _BlockAddress;
		}
		set
		{
			_BlockAddress = value;
		}
	}

	public string StreetAddress
	{
		get
		{
			return _StreetAddress;
		}
		set
		{
			_StreetAddress = value;
		}
	}

	public int CityID
	{
		get
		{
			return _CityID;
		}
		set
		{
			_CityID = value;
		}
	}

	public Area CityArea
	{
		get
		{
			return _CityArea;
		}
		set
		{
			_CityArea = value;
		}
	}

	public string country
	{
		get
		{
			return _country;
		}
		set
		{
			_country = value;
		}
	}

	public string Email
	{
		get
		{
			return _Email;
		}
		set
		{
			_Email = value;
		}
	}

	public string PhoneRes
	{
		get
		{
			return _PhoneRes;
		}
		set
		{
			_PhoneRes = value;
		}
	}

	public string PhoneOff
	{
		get
		{
			return _PhoneOff;
		}
		set
		{
			_PhoneOff = value;
		}
	}

	public string PhoneMobile
	{
		get
		{
			return _PhoneMobile;
		}
		set
		{
			_PhoneMobile = value;
		}
	}

	public string status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	public int MailingStatus
	{
		get
		{
			return _MailingStatus;
		}
		set
		{
			_MailingStatus = value;
		}
	}

	public int GroupID
	{
		get
		{
			return _GroupID;
		}
		set
		{
			_GroupID = value;
		}
	}

	public int CardDuplicateNO
	{
		get
		{
			return _CardDuplicateNO;
		}
		set
		{
			_CardDuplicateNO = value;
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

	public DateTime MemberDOB
	{
		get
		{
			return (DateTime)_MemberDOB;
		}
		set
		{
			_MemberDOB = value;
		}
	}

	public DateTime MemberAnni
	{
		get
		{
			return _MemberAnni;
		}
		set
		{
			_MemberAnni = value;
		}
	}

	public string NICNo
	{
		get
		{
			return _NICNo;
		}
		set
		{
			_NICNo = value;
		}
	}

	public string Gender
	{
		get
		{
			return _Gender;
		}
		set
		{
			_Gender = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public string MemberSecurityCode
	{
		get
		{
			return _MemberSecurityCode;
		}
		set
		{
			_MemberSecurityCode = value;
		}
	}

	public int CreditLimit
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

	public bool AllowCredit
	{
		get
		{
			return _AllowCredit;
		}
		set
		{
			_AllowCredit = value;
		}
	}

	public int CreditCardID
	{
		get
		{
			return _CreditCardId;
		}
		set
		{
			_CreditCardId = value;
		}
	}

	public string CustAddress
	{
		get
		{
			return _CustAddress;
		}
		set
		{
			_CustAddress = value;
		}
	}

	public int MemberRedemptionShopID
	{
		get
		{
			return _MemberRedemptionShopID;
		}
		set
		{
			_MemberRedemptionShopID = value;
		}
	}

	public int GlAccNumber
	{
		get
		{
			return _GLAccountNo;
		}
		set
		{
			_GLAccountNo = value;
		}
	}

	public double MmebershipFee
	{
		get
		{
			return _MembershipFee;
		}
		set
		{
			_MembershipFee = value;
		}
	}

	public double RenewFee
	{
		get
		{
			return _RenewFee;
		}
		set
		{
			_RenewFee = value;
		}
	}

	public double MemberDiscount
	{
		get
		{
			return _MemberDiscount;
		}
		set
		{
			_MemberDiscount = value;
		}
	}

	public double TotalPayable
	{
		get
		{
			return _TotalPayable;
		}
		set
		{
			_TotalPayable = value;
		}
	}

	public int PaymentMode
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

	public bool DuplicateCard
	{
		get
		{
			return _DuplicateCardNo;
		}
		set
		{
			_DuplicateCardNo = value;
		}
	}

	public bool ReNewCard
	{
		get
		{
			return _RenewCard;
		}
		set
		{
			_RenewCard = value;
		}
	}

	public bool ChangeMemberCode
	{
		get
		{
			return _ChangeMemberCode;
		}
		set
		{
			_ChangeMemberCode = value;
		}
	}

	public string CustomerRefName
	{
		get
		{
			return _CustomerRefName;
		}
		set
		{
			_CustomerRefName = value;
		}
	}

	public string RefPhoneRes
	{
		get
		{
			return _RefPhoneRes;
		}
		set
		{
			_RefPhoneRes = value;
		}
	}

	public bool OnlyApplied
	{
		get
		{
			return _OnlyApplied;
		}
		set
		{
			_OnlyApplied = value;
		}
	}

	public bool SingleSearch
	{
		get
		{
			return _SingleSearch;
		}
		set
		{
			_SingleSearch = value;
		}
	}

	public bool ExactValue
	{
		get
		{
			return _ExactValue;
		}
		set
		{
			_ExactValue = value;
		}
	}

	public string PosCode
	{
		get
		{
			return _PosCode;
		}
		set
		{
			_PosCode = value;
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

	public DateTime OpeningDate
	{
		get
		{
			return _OpeningDate;
		}
		set
		{
			_OpeningDate = value;
		}
	}

	public List<CustAccList> CustList
	{
		get
		{
			return _CustList;
		}
		set
		{
			_CustList = value;
		}
	}

	public bool ShowExpired
	{
		get
		{
			return _ShowExpired;
		}
		set
		{
			_ShowExpired = value;
		}
	}

	public int ShowPendingRequests
	{
		get
		{
			return _ShowPendingRequests;
		}
		set
		{
			_ShowPendingRequests = value;
		}
	}

	public string PurchaseFrom
	{
		get
		{
			return _PurchaseFrom;
		}
		set
		{
			_PurchaseFrom = value;
		}
	}

	public string PurchaseTo
	{
		get
		{
			return _PurchaseTo;
		}
		set
		{
			_PurchaseTo = value;
		}
	}

	public DateTime PurchaseFromDate
	{
		get
		{
			return _PurchaseFromDate;
		}
		set
		{
			_PurchaseFromDate = value;
		}
	}

	public DateTime PurchaseToDate
	{
		get
		{
			return _PurchaseToDate;
		}
		set
		{
			_PurchaseToDate = value;
		}
	}

	public string FamilyCode
	{
		get
		{
			return _FamilyCode;
		}
		set
		{
			_FamilyCode = value;
		}
	}

	public string AlternateCardNo
	{
		get
		{
			return _AlternateCardNo;
		}
		set
		{
			_AlternateCardNo = value;
		}
	}

	public int CardRenewReason
	{
		get
		{
			return _CardRenewReason;
		}
		set
		{
			_CardRenewReason = value;
		}
	}

	public string RenewRemarks
	{
		get
		{
			return _RenewRemarks;
		}
		set
		{
			_RenewRemarks = value;
		}
	}

	public DateTime RenewDate
	{
		get
		{
			return _RenewDate;
		}
		set
		{
			_RenewDate = value;
		}
	}

	public bool Ispermanent
	{
		get
		{
			return _Ispermanent;
		}
		set
		{
			_Ispermanent = value;
		}
	}

	public string RandomNum
	{
		get
		{
			return _RandomNum;
		}
		set
		{
			_RandomNum = value;
		}
	}

	public string CardPinCode
	{
		get
		{
			return _CardPinCode;
		}
		set
		{
			_CardPinCode = value;
		}
	}

	public string GSTRegNo
	{
		get
		{
			return _GSTRegNo;
		}
		set
		{
			_GSTRegNo = value;
		}
	}

	public string ThirdPartyInteg
	{
		get
		{
			return _ThirdPartyIntg;
		}
		set
		{
			_ThirdPartyIntg = value;
		}
	}

	public int ReasonOfDuplicatCard
	{
		get
		{
			return _ReasonOfDuplicatCard;
		}
		set
		{
			_ReasonOfDuplicatCard = value;
		}
	}

	public string DescOfDuplicateCard
	{
		get
		{
			return _DescOfDuplicateCard;
		}
		set
		{
			_DescOfDuplicateCard = value;
		}
	}

	public DateTime DateOfDuplicateCard
	{
		get
		{
			return _DateOfDuplicateCard;
		}
		set
		{
			_DateOfDuplicateCard = value;
		}
	}

	public decimal PointsForDup
	{
		get
		{
			return _PointsForDup;
		}
		set
		{
			_PointsForDup = value;
		}
	}

	public int MobileNetwork
	{
		get
		{
			return _MobileNetwork;
		}
		set
		{
			_MobileNetwork = value;
		}
	}

	public int MaritalStatus
	{
		get
		{
			return _MaritalStatus;
		}
		set
		{
			_MaritalStatus = value;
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

	public Customer()
	{
		_MemberNTN = "";
		_Source = string.Empty;
		_Defaultbranch = -1;
		_CardApproval = false;
		_CardPinCode = string.Empty;
		_CustList = new List<CustAccList>();
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
		_CityArea = new Area();
	}
}
