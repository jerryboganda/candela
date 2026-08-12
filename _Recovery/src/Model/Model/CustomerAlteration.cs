using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class CustomerAlteration
{
	private int _OrderAltrationID;

	private int _ShopID;

	private int _RefNo;

	private int _OrderNo;

	private DateTime _OrderDate;

	private DateTime _DeliveryDate;

	private string _CustomerName;

	private string _CustomerAddress;

	private string _CustomerContactNo;

	private double _TotalAmount;

	private double _AdvanceReceived;

	private string _RefType;

	private string _Status;

	private int _EmployeeID;

	private string _Comments;

	private DateTime _DispToHoDate;

	private string _DispToHoComments;

	private DateTime _RecvAtHoDate;

	private string _RecvAtHoDateComments;

	private DateTime _SendToShopDate;

	private string _SendToShopComments;

	private DateTime _RecvAtShopFromHoDate;

	private DateTime _TryDate;

	private string _RecvAtShopFromHoComments;

	private DateTime _ClearAtShopDate;

	private string _ClearAtShopComments;

	private DateTime _TimeBarredDate;

	private string _TimeBarredComments;

	private double _BalanceAmount;

	private string _PaymentModeforAdvance;

	private int _CreditCardIDForAdvance;

	private string _PaymentModeForBalance;

	private double _CreditCardIDforBalance;

	private List<CustomerAlterationDtlItems> _ListofAlterations;

	private List<CustomOrderDetailsDtItems> _Listoforders;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

	private string _ListOfDeletedIDs;

	private string _POSCode;

	private DateTime _DBDateForUpdate;

	private bool _BlnUpdatingBalance;

	private bool _IsAdvanceSale;

	private bool _BlnIsLayWayOrder;

	private double _CancelAmount;

	private string _Remarks;

	private double _AmountPaid;

	private double _AdjustmentAmount;

	private int _SuperUserId;

	private double _CashAmount;

	private double _CreditAmount;

	private List<TenderPaymentDetails> _ListOfTenderPaymentDetails;

	private bool _AllowOrderWOPayment;

	private string _SaleComments;

	private DateTime _StatusDate;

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

	public DateTime StatusDate
	{
		get
		{
			return _StatusDate;
		}
		set
		{
			_StatusDate = value;
		}
	}

	public double AmountPaid
	{
		get
		{
			return _AmountPaid;
		}
		set
		{
			_AmountPaid = value;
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

	public int OrderAltrationID
	{
		get
		{
			return _OrderAltrationID;
		}
		set
		{
			_OrderAltrationID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int RefNo
	{
		get
		{
			return _RefNo;
		}
		set
		{
			_RefNo = value;
		}
	}

	public int OrderNo
	{
		get
		{
			return _OrderNo;
		}
		set
		{
			_OrderNo = value;
		}
	}

	public DateTime OrderDate
	{
		get
		{
			return _OrderDate;
		}
		set
		{
			_OrderDate = value;
		}
	}

	public DateTime DeliveryDate
	{
		get
		{
			return _DeliveryDate;
		}
		set
		{
			_DeliveryDate = value;
		}
	}

	public string CustomerName
	{
		get
		{
			return _CustomerName;
		}
		set
		{
			_CustomerName = value;
		}
	}

	public string CustomerAddress
	{
		get
		{
			return _CustomerAddress;
		}
		set
		{
			_CustomerAddress = value;
		}
	}

	public string CustomerContactNo
	{
		get
		{
			return _CustomerContactNo;
		}
		set
		{
			_CustomerContactNo = value;
		}
	}

	public double TotalAmount
	{
		get
		{
			return _TotalAmount;
		}
		set
		{
			_TotalAmount = value;
		}
	}

	public double AdvanceReceived
	{
		get
		{
			return _AdvanceReceived;
		}
		set
		{
			_AdvanceReceived = value;
		}
	}

	public string RefType
	{
		get
		{
			return _RefType;
		}
		set
		{
			_RefType = value;
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
		}
	}

	public int EmployeeID
	{
		get
		{
			return _EmployeeID;
		}
		set
		{
			_EmployeeID = value;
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

	public DateTime DispToHoDate
	{
		get
		{
			return _DispToHoDate;
		}
		set
		{
			_DispToHoDate = value;
		}
	}

	public string DispToHoComments
	{
		get
		{
			return _DispToHoComments;
		}
		set
		{
			_DispToHoComments = value;
		}
	}

	public DateTime RecvAtHoDate
	{
		get
		{
			return _RecvAtHoDate;
		}
		set
		{
			_RecvAtHoDate = value;
		}
	}

	public DateTime TryDate
	{
		get
		{
			return _TryDate;
		}
		set
		{
			_TryDate = value;
		}
	}

	public string RecvAtHoDateComments
	{
		get
		{
			return _RecvAtHoDateComments;
		}
		set
		{
			_RecvAtHoDateComments = value;
		}
	}

	public DateTime SendToShopDate
	{
		get
		{
			return _SendToShopDate;
		}
		set
		{
			_SendToShopDate = value;
		}
	}

	public string SendToShopComments
	{
		get
		{
			return _SendToShopComments;
		}
		set
		{
			_SendToShopComments = value;
		}
	}

	public DateTime RecvAtShopFromHoDate
	{
		get
		{
			return _RecvAtShopFromHoDate;
		}
		set
		{
			_RecvAtShopFromHoDate = value;
		}
	}

	public string RecvAtShopFromHoComments
	{
		get
		{
			return _RecvAtShopFromHoComments;
		}
		set
		{
			_RecvAtShopFromHoComments = value;
		}
	}

	public DateTime ClearAtShopDate
	{
		get
		{
			return _ClearAtShopDate;
		}
		set
		{
			_ClearAtShopDate = value;
		}
	}

	public string ClearAtShopComments
	{
		get
		{
			return _ClearAtShopComments;
		}
		set
		{
			_ClearAtShopComments = value;
		}
	}

	public DateTime TimeBarredDate
	{
		get
		{
			return _TimeBarredDate;
		}
		set
		{
			_TimeBarredDate = value;
		}
	}

	public string TimeBarredComments
	{
		get
		{
			return _TimeBarredComments;
		}
		set
		{
			_TimeBarredComments = value;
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

	public bool AllowOrderWOPayment
	{
		get
		{
			return _AllowOrderWOPayment;
		}
		set
		{
			_AllowOrderWOPayment = value;
		}
	}

	public string PaymentModeforAdvance
	{
		get
		{
			return _PaymentModeforAdvance;
		}
		set
		{
			_PaymentModeforAdvance = value;
		}
	}

	public int CreditCardIDForAdvance
	{
		get
		{
			return _CreditCardIDForAdvance;
		}
		set
		{
			_CreditCardIDForAdvance = value;
		}
	}

	public string PaymentModeForBalance
	{
		get
		{
			return _PaymentModeForBalance;
		}
		set
		{
			_PaymentModeForBalance = value;
		}
	}

	public int CreditCardIDforBalance
	{
		get
		{
			return checked((int)Math.Round(_CreditCardIDforBalance));
		}
		set
		{
			_CreditCardIDforBalance = value;
		}
	}

	public List<CustomerAlterationDtlItems> ListofAlterations
	{
		get
		{
			return _ListofAlterations;
		}
		set
		{
			_ListofAlterations = value;
		}
	}

	public string ListOfDeletedIDs
	{
		get
		{
			return _ListOfDeletedIDs;
		}
		set
		{
			_ListOfDeletedIDs = value;
		}
	}

	public List<CustomOrderDetailsDtItems> Listoforders
	{
		get
		{
			return _Listoforders;
		}
		set
		{
			_Listoforders = value;
		}
	}

	public double CancelAmount
	{
		get
		{
			return _CancelAmount;
		}
		set
		{
			_CancelAmount = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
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

	public DateTime DBDateForUpdate
	{
		get
		{
			return _DBDateForUpdate;
		}
		set
		{
			_DBDateForUpdate = value;
		}
	}

	public bool BlnUpdatingBalance
	{
		get
		{
			return _BlnUpdatingBalance;
		}
		set
		{
			_BlnUpdatingBalance = value;
		}
	}

	public bool IsAdvanceSale
	{
		get
		{
			return _IsAdvanceSale;
		}
		set
		{
			_IsAdvanceSale = value;
		}
	}

	public bool BlnIsLayWayOrder
	{
		get
		{
			return _BlnIsLayWayOrder;
		}
		set
		{
			_BlnIsLayWayOrder = value;
		}
	}

	public int SuperUserId
	{
		get
		{
			return _SuperUserId;
		}
		set
		{
			_SuperUserId = value;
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

	public double CreditAmount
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

	public string SaleComments
	{
		get
		{
			return _SaleComments;
		}
		set
		{
			_SaleComments = value;
		}
	}

	public CustomerAlteration()
	{
		_AdjustmentAmount = 0.0;
		_SuperUserId = 0;
		_CashAmount = 0.0;
		_CreditAmount = 0.0;
		_ListOfTenderPaymentDetails = new List<TenderPaymentDetails>();
		_AllowOrderWOPayment = false;
		_SaleComments = string.Empty;
		_ListofAlterations = new List<CustomerAlterationDtlItems>();
		_Listoforders = new List<CustomOrderDetailsDtItems>();
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
