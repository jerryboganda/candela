using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Model;

[Serializable]
public class SaleAndReturn
{
	private string _POSInvoiceNo;

	private Shop _Shop;

	private SecurityUser _UserInfo;

	private ShopEmployee _Employee;

	private int _SaleID;

	private int _FBRPOSID;

	private DateTime _SaleDateTime;

	private Customer _Customer;

	private CreditCard _CreditCard;

	private global::Utility.Utility.EnumSaleTransactionType _TransactionType;

	private double _GrossTotal;

	private double _CustomerDiscount;

	private double _MarketingDiscount;

	private double _AdjustmentAmount;

	private double _VATAmount;

	private double _CashAmount;

	private double _CreditCardAmount;

	private double _BalanceAmount;

	private double _NetTotal;

	private string _Comments;

	private string _NoOfPersons;

	private ActivityLog _ActivityLog;

	private List<SaleAndReturnItems> _ListOfSaleItems;

	private List<TenderPaymentDetails> _ListOfTenderPaymentDetails;

	private List<SalesPersonCommissionOnNetSale> _ListOfSalesPersonCommission;

	private List<gftCardPaymentDetail> _ListOfGiftCardPaymentDetails;

	private int _HoldingSaleID;

	private int _CustomerShopID;

	private bool _AllowCutPieceDiscount;

	private int _NoOfCopies;

	private string _ExternalRefType;

	private string _ExternalRefID;

	private bool _BackEndConfiguration;

	private double _ExchangeRate;

	private MemberEarnedPoints _MemberPoints;

	private PointsRedemption _MemberPointsRedeemed;

	private CustomerEmployees _CustomerEmployee;

	private int _OfflineTillSaleID;

	private bool _IsMultiplePyaments;

	private decimal _CreditAmount;

	private CustomerReceipt _CustomerReceipt;

	private double _CustomerPrevBalance;

	private CustomerPayment _CustomerPayment;

	private int _TableId;

	private int _OrderIdHomeDel;

	private int _deliveryManId;

	private int _SaleReturningNo;

	private int _SaleReturningShopId;

	private bool _ShowTagPrice;

	private string _CouponNO;

	private int _ByPassUserId;

	private List<SalesProductAssembly> _ListOfAssemblyItems;

	private int _SerialNumber;

	private string _AdditionalComments;

	private int? _AdjustmentReasonId;

	private int? _MAKSyncStatus;

	private string _CustomerMobileNo;

	private string _Condition;

	private ESDSaleAndReturn _ESDSale;

	public int AdvanceOrderID;

	public string _OfflineFBRInvoiceNo;

	private double _ServiceCharges;

	public string ESDInvCode;

	public string ESDInvNo;

	public string ESDTPIN;

	public string ESDFiscalCode;

	public string ESDTerminalID;

	public string ESDQRCode;

	public int OrderTypeID;

	public int BuyingPurposeID;

	public string CityName;

	public string LPONumber;

	public string NTNNumber;

	public bool PrivilegedPerson;

	public string RegisterName;

	public string TaxAccountName;

	private bool _IsFinjaCustomer;

	private bool _IsValidRedeemed;

	private bool _IsOrderServe;

	private string _RestaurantMode;

	private int _HomeDeliveryManId;

	private bool _Issplit;

	private int _POSID;

	private string _CustomerEmailAddress;

	private string _CustAddress;

	private string _TransactionId;

	private bool _IsManual;

	private string _Vendor;

	private string _PaymentID;

	private string _RespCode;

	private string _RespMessage;

	private string _ReferenceNum;

	private bool _IsWebSale;

	private bool _IsHMSSale;

	private bool _BookOrderSale;

	private int _ShopIDOrder;

	private int _SaleIDOrder;

	private string _WebSaleOrderId;

	private bool _IsWebProvisionalPoints;

	private CustomerAlteration _AdvanceOrder;

	private string _TableDesc;

	private string _AdditionalTables;

	private string _TableStatus;

	private decimal _giftCardAmount;

	private int _giftCardID;

	private string _GiftCardNo;

	private CreditCardInfo _CreditCardInfo;

	public DataTable _dtBatchDetails;

	private string _DeletedIDs;

	private bool _IsVoided;

	public DataTable _dtScannedRFIDs;

	private EConnectReturn _EConnectReturn;

	private bool _isEConnectReturn;

	private int _TourID;

	private int _TouristID;

	private string _Nationality;

	private string _City;

	private int _CurrencyId;

	private string _Denomination;

	private int _OriginalCurrencyPoints;

	private bool _ApplyChargesOnDinning;

	public ESDSaleAndReturn ESDSale
	{
		get
		{
			return _ESDSale;
		}
		set
		{
			_ESDSale = value;
		}
	}

	public string IsFinjaCustomer
	{
		get
		{
			return Conversions.ToString(_IsFinjaCustomer);
		}
		set
		{
			_IsFinjaCustomer = Conversions.ToBoolean(value);
		}
	}

	public bool IsValidRedeemed
	{
		get
		{
			return _IsValidRedeemed;
		}
		set
		{
			_IsValidRedeemed = value;
		}
	}

	public string IsOrderServe
	{
		get
		{
			return Conversions.ToString(_IsOrderServe);
		}
		set
		{
			_IsOrderServe = Conversions.ToBoolean(value);
		}
	}

	public string RestaurantMode
	{
		get
		{
			return _RestaurantMode;
		}
		set
		{
			_RestaurantMode = value;
		}
	}

	public int HomeDeliveryManId
	{
		get
		{
			return _HomeDeliveryManId;
		}
		set
		{
			_HomeDeliveryManId = value;
		}
	}

	public string Condition
	{
		get
		{
			return _Condition;
		}
		set
		{
			_Condition = value;
		}
	}

	public string Issplit
	{
		get
		{
			return Conversions.ToString(_Issplit);
		}
		set
		{
			_Issplit = Conversions.ToBoolean(value);
		}
	}

	public string CustomerMobileNo
	{
		get
		{
			return _CustomerMobileNo;
		}
		set
		{
			_CustomerMobileNo = value;
		}
	}

	public int POSID
	{
		get
		{
			return _POSID;
		}
		set
		{
			_POSID = value;
		}
	}

	public string CustomerEmailAddress
	{
		get
		{
			return _CustomerEmailAddress;
		}
		set
		{
			_CustomerEmailAddress = value;
		}
	}

	public string CustomerAddress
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

	public string CouponNO
	{
		get
		{
			return _CouponNO;
		}
		set
		{
			_CouponNO = value;
		}
	}

	public string TransactionId
	{
		get
		{
			return _TransactionId;
		}
		set
		{
			_TransactionId = value;
		}
	}

	public bool IsManual
	{
		get
		{
			return _IsManual;
		}
		set
		{
			_IsManual = value;
		}
	}

	public string Vendor
	{
		get
		{
			return _Vendor;
		}
		set
		{
			_Vendor = value;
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

	public bool ShowTagPrice
	{
		get
		{
			return _ShowTagPrice;
		}
		set
		{
			_ShowTagPrice = value;
		}
	}

	public int SaleReturningNo
	{
		get
		{
			return _SaleReturningNo;
		}
		set
		{
			_SaleReturningNo = value;
		}
	}

	public int SaleReturningShopId
	{
		get
		{
			return _SaleReturningShopId;
		}
		set
		{
			_SaleReturningShopId = value;
		}
	}

	public bool IsWebSale
	{
		get
		{
			return _IsWebSale;
		}
		set
		{
			_IsWebSale = value;
		}
	}

	public bool IsHMSSale
	{
		get
		{
			return _IsHMSSale;
		}
		set
		{
			_IsHMSSale = value;
		}
	}

	public bool BookOrderSale
	{
		get
		{
			return _BookOrderSale;
		}
		set
		{
			_BookOrderSale = value;
		}
	}

	public int ShopIDOrder
	{
		get
		{
			return _ShopIDOrder;
		}
		set
		{
			_ShopIDOrder = value;
		}
	}

	public int SaleIDOrder
	{
		get
		{
			return _SaleIDOrder;
		}
		set
		{
			_SaleIDOrder = value;
		}
	}

	public string WebSaleOrderId
	{
		get
		{
			return _WebSaleOrderId;
		}
		set
		{
			_WebSaleOrderId = value;
		}
	}

	public bool IsWebProvisionalPoints
	{
		get
		{
			return _IsWebProvisionalPoints;
		}
		set
		{
			_IsWebProvisionalPoints = value;
		}
	}

	public CustomerAlteration AdvanceOrder
	{
		get
		{
			return _AdvanceOrder;
		}
		set
		{
			_AdvanceOrder = value;
		}
	}

	public int TableId
	{
		get
		{
			return _TableId;
		}
		set
		{
			_TableId = value;
		}
	}

	public string TableDesc
	{
		get
		{
			return _TableDesc;
		}
		set
		{
			_TableDesc = value;
		}
	}

	public string AdditionalTables
	{
		get
		{
			return _AdditionalTables;
		}
		set
		{
			_AdditionalTables = value;
		}
	}

	public string TableStatus
	{
		get
		{
			return _TableStatus;
		}
		set
		{
			_TableStatus = value;
		}
	}

	public CustomerReceipt CustomerReceipt
	{
		get
		{
			return _CustomerReceipt;
		}
		set
		{
			_CustomerReceipt = value;
		}
	}

	public CustomerPayment CustomerPayment
	{
		get
		{
			return _CustomerPayment;
		}
		set
		{
			_CustomerPayment = value;
		}
	}

	public double CustomerPrevBalance
	{
		get
		{
			return _CustomerPrevBalance;
		}
		set
		{
			_CustomerPrevBalance = value;
		}
	}

	public int OfflineTillSaleID
	{
		get
		{
			return _OfflineTillSaleID;
		}
		set
		{
			_OfflineTillSaleID = value;
		}
	}

	public bool IsMultiplePyaments
	{
		get
		{
			return _IsMultiplePyaments;
		}
		set
		{
			_IsMultiplePyaments = value;
		}
	}

	public decimal CreditAmount
	{
		get
		{
			return _CreditAmount;
		}
		set
		{
			_CreditAmount = value;
		}
	}

	public decimal GiftCardAmount
	{
		get
		{
			return _giftCardAmount;
		}
		set
		{
			_giftCardAmount = value;
		}
	}

	public int giftCardID
	{
		get
		{
			return _giftCardID;
		}
		set
		{
			_giftCardID = value;
		}
	}

	public string GiftCardNo
	{
		get
		{
			return _GiftCardNo;
		}
		set
		{
			_GiftCardNo = value;
		}
	}

	public bool BackEndConfiguration
	{
		get
		{
			return _BackEndConfiguration;
		}
		set
		{
			_BackEndConfiguration = value;
		}
	}

	public string POSInvoiceNo
	{
		get
		{
			return _POSInvoiceNo;
		}
		set
		{
			_POSInvoiceNo = value;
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

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	public ShopEmployee Employee
	{
		get
		{
			return _Employee;
		}
		set
		{
			_Employee = value;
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

	public int FBRPOSID
	{
		get
		{
			return _FBRPOSID;
		}
		set
		{
			_FBRPOSID = value;
		}
	}

	public DateTime SaleDateTime
	{
		get
		{
			return _SaleDateTime;
		}
		set
		{
			_SaleDateTime = value;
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

	public global::Utility.Utility.EnumSaleTransactionType TransactionType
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

	public double GrossTotal
	{
		get
		{
			return _GrossTotal;
		}
		set
		{
			_GrossTotal = value;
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

	public double CustomerDiscount
	{
		get
		{
			return _CustomerDiscount;
		}
		set
		{
			_CustomerDiscount = value;
		}
	}

	public double MarketingDiscount
	{
		get
		{
			return _MarketingDiscount;
		}
		set
		{
			_MarketingDiscount = value;
		}
	}

	public double AdjustmentAmount
	{
		get
		{
			return _AdjustmentAmount;
		}
		set
		{
			_AdjustmentAmount = value;
		}
	}

	public double VATAmount
	{
		get
		{
			return _VATAmount;
		}
		set
		{
			_VATAmount = value;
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

	public double CreditCardAmount
	{
		get
		{
			return _CreditCardAmount;
		}
		set
		{
			_CreditCardAmount = value;
		}
	}

	public double BalanceAmount
	{
		get
		{
			return _BalanceAmount;
		}
		set
		{
			_BalanceAmount = value;
		}
	}

	public double NetTotal
	{
		get
		{
			return _NetTotal;
		}
		set
		{
			_NetTotal = value;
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

	public string NoOfPersons
	{
		get
		{
			return _NoOfPersons;
		}
		set
		{
			_NoOfPersons = value;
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

	public List<SaleAndReturnItems> ListOfSaleItems
	{
		get
		{
			return _ListOfSaleItems;
		}
		set
		{
			_ListOfSaleItems = value;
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

	public List<gftCardPaymentDetail> ListOfGftcardPaymentDetails
	{
		get
		{
			return _ListOfGiftCardPaymentDetails;
		}
		set
		{
			_ListOfGiftCardPaymentDetails = value;
		}
	}

	public List<SalesPersonCommissionOnNetSale> ListOfSalesPersonCommission
	{
		get
		{
			return _ListOfSalesPersonCommission;
		}
		set
		{
			_ListOfSalesPersonCommission = value;
		}
	}

	public MemberEarnedPoints MemberPoints
	{
		get
		{
			return _MemberPoints;
		}
		set
		{
			_MemberPoints = value;
		}
	}

	public PointsRedemption MemberPointsRedeemed
	{
		get
		{
			return _MemberPointsRedeemed;
		}
		set
		{
			_MemberPointsRedeemed = value;
		}
	}

	public int HoldingSaleID
	{
		get
		{
			return _HoldingSaleID;
		}
		set
		{
			_HoldingSaleID = value;
		}
	}

	public int CustomerShopID
	{
		get
		{
			return _CustomerShopID;
		}
		set
		{
			_CustomerShopID = value;
		}
	}

	public bool AllowCutPieceDiscount
	{
		get
		{
			return _AllowCutPieceDiscount;
		}
		set
		{
			_AllowCutPieceDiscount = value;
		}
	}

	public int NoOfCopies
	{
		get
		{
			return _NoOfCopies;
		}
		set
		{
			_NoOfCopies = value;
		}
	}

	public string ExternalRefID
	{
		get
		{
			return _ExternalRefID;
		}
		set
		{
			_ExternalRefID = value;
		}
	}

	public string ExternalRefType
	{
		get
		{
			return _ExternalRefType;
		}
		set
		{
			_ExternalRefType = value;
		}
	}

	public CustomerEmployees CustomerEmployee
	{
		get
		{
			return _CustomerEmployee;
		}
		set
		{
			_CustomerEmployee = value;
		}
	}

	public CreditCardInfo CreditCardinfo
	{
		get
		{
			return _CreditCardInfo;
		}
		set
		{
			_CreditCardInfo = value;
		}
	}

	public double GetItemsTotal
	{
		get
		{
			double num = 0.0;
			foreach (SaleAndReturnItems listOfSaleItem in _ListOfSaleItems)
			{
				num += Math.Abs(Math.Round(listOfSaleItem.Total, global::Utility.Utility.gintAmountRound));
			}
			return num;
		}
	}

	public int OrderIdHomeDel
	{
		get
		{
			return _OrderIdHomeDel;
		}
		set
		{
			_OrderIdHomeDel = value;
		}
	}

	public int DeliveryManId
	{
		get
		{
			return _deliveryManId;
		}
		set
		{
			_deliveryManId = value;
		}
	}

	public int ByPassUserId
	{
		get
		{
			return _ByPassUserId;
		}
		set
		{
			_ByPassUserId = value;
		}
	}

	public List<SalesProductAssembly> ListOfAssemblyItems
	{
		get
		{
			return _ListOfAssemblyItems;
		}
		set
		{
			_ListOfAssemblyItems = value;
		}
	}

	public DataTable dtBatchDetails
	{
		get
		{
			return _dtBatchDetails;
		}
		set
		{
			_dtBatchDetails = value;
		}
	}

	public string DeletedIDs
	{
		get
		{
			return _DeletedIDs;
		}
		set
		{
			_DeletedIDs = value;
		}
	}

	public int SerialNumber
	{
		get
		{
			return _SerialNumber;
		}
		set
		{
			_SerialNumber = value;
		}
	}

	public string AdditionalComments
	{
		get
		{
			return _AdditionalComments;
		}
		set
		{
			_AdditionalComments = value;
		}
	}

	public bool IsVoided
	{
		get
		{
			return _IsVoided;
		}
		set
		{
			_IsVoided = value;
		}
	}

	public DataTable dtScannedRFIDs
	{
		get
		{
			return _dtScannedRFIDs;
		}
		set
		{
			_dtScannedRFIDs = value;
		}
	}

	public EConnectReturn EConnectReturn
	{
		get
		{
			return _EConnectReturn;
		}
		set
		{
			_EConnectReturn = value;
		}
	}

	public string isEConnectReturn
	{
		get
		{
			return Conversions.ToString(_isEConnectReturn);
		}
		set
		{
			_isEConnectReturn = Conversions.ToBoolean(value);
		}
	}

	public int TourID
	{
		get
		{
			return _TourID;
		}
		set
		{
			_TourID = value;
		}
	}

	public int TouristID
	{
		get
		{
			return _TouristID;
		}
		set
		{
			_TouristID = value;
		}
	}

	public string Nationality
	{
		get
		{
			return _Nationality;
		}
		set
		{
			_Nationality = value;
		}
	}

	public string city
	{
		get
		{
			return _City;
		}
		set
		{
			_City = value;
		}
	}

	public int? AdjustmentReasonId
	{
		get
		{
			return _AdjustmentReasonId;
		}
		set
		{
			_AdjustmentReasonId = value;
		}
	}

	public int? MAKSyncStatus
	{
		get
		{
			return _MAKSyncStatus;
		}
		set
		{
			_MAKSyncStatus = value;
		}
	}

	public string OfflineFBRInvoiceNo
	{
		get
		{
			return _OfflineFBRInvoiceNo;
		}
		set
		{
			_OfflineFBRInvoiceNo = value;
		}
	}

	public int CurrencyId
	{
		get
		{
			return _CurrencyId;
		}
		set
		{
			_CurrencyId = value;
		}
	}

	public string Denomination
	{
		get
		{
			return _Denomination;
		}
		set
		{
			_Denomination = value;
		}
	}

	public int OriginalCurrencyPoints
	{
		get
		{
			return _OriginalCurrencyPoints;
		}
		set
		{
			_OriginalCurrencyPoints = value;
		}
	}

	public double ServiceCharges
	{
		get
		{
			return _ServiceCharges;
		}
		set
		{
			_ServiceCharges = value;
		}
	}

	public bool ApplyChargesOnDinning
	{
		get
		{
			return _ApplyChargesOnDinning;
		}
		set
		{
			_ApplyChargesOnDinning = value;
		}
	}

	public SaleAndReturn()
	{
		_NoOfPersons = string.Empty;
		_AllowCutPieceDiscount = false;
		_ExternalRefType = "";
		_ExternalRefID = "";
		_BackEndConfiguration = false;
		_ExchangeRate = 1.0;
		_IsMultiplePyaments = false;
		_CouponNO = string.Empty;
		_ByPassUserId = 0;
		_AdditionalComments = "";
		AdvanceOrderID = 0;
		_OfflineFBRInvoiceNo = "";
		ESDInvCode = "";
		ESDInvNo = "";
		ESDTPIN = "";
		ESDFiscalCode = "";
		ESDTerminalID = "";
		ESDQRCode = "";
		OrderTypeID = 0;
		BuyingPurposeID = 0;
		CityName = "";
		LPONumber = "";
		NTNNumber = "";
		PrivilegedPerson = false;
		RegisterName = "";
		TaxAccountName = "";
		_IsFinjaCustomer = false;
		_IsOrderServe = false;
		_RestaurantMode = "";
		_Issplit = false;
		_IsManual = false;
		_IsWebSale = false;
		_IsHMSSale = false;
		_BookOrderSale = false;
		_ShopIDOrder = 0;
		_SaleIDOrder = 0;
		_IsWebProvisionalPoints = false;
		_IsVoided = false;
		_dtScannedRFIDs = new DataTable();
		_Nationality = "";
		_City = "";
		_ApplyChargesOnDinning = true;
		_Shop = new Shop();
		_Customer = new Customer();
		_CreditCard = new CreditCard();
		_UserInfo = new SecurityUser();
		_Employee = new ShopEmployee();
		_ListOfSaleItems = new List<SaleAndReturnItems>();
		_ListOfTenderPaymentDetails = new List<TenderPaymentDetails>();
		_ListOfGiftCardPaymentDetails = new List<gftCardPaymentDetail>();
		_ActivityLog = new ActivityLog();
		_CustomerEmployee = new CustomerEmployees();
		_AdvanceOrder = new CustomerAlteration();
		_ListOfAssemblyItems = new List<SalesProductAssembly>();
	}
}
