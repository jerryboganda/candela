using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class STRProcess
{
	private int _PhysicalInvWastagID;

	private int _DiscCase;

	private ActivityLog _ActivityLog;

	private string _STRID;

	private string _StrMasterID;

	private string _StrComments;

	private string _STRStatus;

	private string _DispatchStatus;

	private string _ReceiptStatus;

	private int _DispatchShopId;

	private int _ReceiveShopId;

	private bool _BlnProductCodeOnly;

	private bool _BlnIsDispatch;

	private bool _BlnIsReceipt;

	private bool _BlnIsHOAccount;

	private DateTime _DispatchedDate;

	private DateTime _ReceiveDate;

	private double _DispatchQty;

	private string _ProductItemId;

	private string _Comments;

	private int _CurrentUserID;

	private string _DispatchRefNo;

	private string _DeliveryMode;

	private string _RefNumber;

	private string _CartoonNumber;

	private double _ReceiveQty;

	private double _dblDispatchedQty;

	private double _dblReceivedQty;

	private double _dblSwapped;

	private double _dblLoss;

	private double _dblAdjustment;

	private double _dblNewSTRQty;

	private double _dblTotalSTRQty;

	private double _dblSTRShopAdjustment;

	private int _STRItemAdjustmentID;

	private double _ProductPrice;

	private double _SourceShopExchRate;

	private double _DestShopExchRate;

	private int _LogisticPartnerID;

	private string _ConsignmentNo;

	private string _DriverName;

	private string _VehicleNo;

	private string _Weight;

	private string _Boxes;

	private int _GatePassNo;

	public double SourceShopExchRate
	{
		get
		{
			return _SourceShopExchRate;
		}
		set
		{
			_SourceShopExchRate = value;
		}
	}

	public double DestShopExchRate
	{
		get
		{
			return _DestShopExchRate;
		}
		set
		{
			_DestShopExchRate = value;
		}
	}

	public double dblSwapped
	{
		get
		{
			return _dblSwapped;
		}
		set
		{
			_dblSwapped = value;
		}
	}

	public double dblLoss
	{
		get
		{
			return _dblLoss;
		}
		set
		{
			_dblLoss = value;
		}
	}

	public double dblAdjustment
	{
		get
		{
			return _dblAdjustment;
		}
		set
		{
			_dblAdjustment = value;
		}
	}

	public double dblNewSTRQty
	{
		get
		{
			return _dblNewSTRQty;
		}
		set
		{
			_dblNewSTRQty = value;
		}
	}

	public double dblTotalSTRQty
	{
		get
		{
			return _dblTotalSTRQty;
		}
		set
		{
			_dblTotalSTRQty = value;
		}
	}

	public double dblSTRShopAdjustment
	{
		get
		{
			return _dblSTRShopAdjustment;
		}
		set
		{
			_dblSTRShopAdjustment = value;
		}
	}

	public double STRItemAdjustmentID
	{
		get
		{
			return _STRItemAdjustmentID;
		}
		set
		{
			_STRItemAdjustmentID = checked((int)Math.Round(value));
		}
	}

	public double dblReceivedQty
	{
		get
		{
			return _dblReceivedQty;
		}
		set
		{
			_dblReceivedQty = value;
		}
	}

	public double dblDispatchedQty
	{
		get
		{
			return _dblDispatchedQty;
		}
		set
		{
			_dblDispatchedQty = value;
		}
	}

	public string ReceiveShopId
	{
		get
		{
			return Conversions.ToString(_ReceiveShopId);
		}
		set
		{
			_ReceiveShopId = Conversions.ToInteger(value);
		}
	}

	public double ReceiveQty
	{
		get
		{
			return _ReceiveQty;
		}
		set
		{
			_ReceiveQty = value;
		}
	}

	public string CartoonNumber
	{
		get
		{
			return _CartoonNumber;
		}
		set
		{
			_CartoonNumber = value;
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

	public int PhysicalInvWastagID
	{
		get
		{
			return _PhysicalInvWastagID;
		}
		set
		{
			_PhysicalInvWastagID = value;
		}
	}

	public string STRID
	{
		get
		{
			return _STRID;
		}
		set
		{
			_STRID = value;
		}
	}

	public string StrMasterID
	{
		get
		{
			return _StrMasterID;
		}
		set
		{
			_StrMasterID = value;
		}
	}

	public string StrComments
	{
		get
		{
			return _StrComments;
		}
		set
		{
			_StrComments = value;
		}
	}

	public string STRStatus
	{
		get
		{
			return _STRStatus;
		}
		set
		{
			_STRStatus = value;
		}
	}

	public string DispatchStatus
	{
		get
		{
			return _DispatchStatus;
		}
		set
		{
			_DispatchStatus = value;
		}
	}

	public string ReceiptStatus
	{
		get
		{
			return _ReceiptStatus;
		}
		set
		{
			_ReceiptStatus = value;
		}
	}

	public string DispatchShopId
	{
		get
		{
			return Conversions.ToString(_DispatchShopId);
		}
		set
		{
			_DispatchShopId = Conversions.ToInteger(value);
		}
	}

	public bool BlnProductCodeOnly
	{
		get
		{
			return _BlnProductCodeOnly;
		}
		set
		{
			_BlnProductCodeOnly = value;
		}
	}

	public bool BlnIsDispatch
	{
		get
		{
			return _BlnIsDispatch;
		}
		set
		{
			_BlnIsDispatch = value;
		}
	}

	public bool BlnIsReceipt
	{
		get
		{
			return _BlnIsReceipt;
		}
		set
		{
			_BlnIsReceipt = value;
		}
	}

	public bool BlnIsHOAccount
	{
		get
		{
			return _BlnIsHOAccount;
		}
		set
		{
			_BlnIsHOAccount = value;
		}
	}

	public DateTime DispatchedDate
	{
		get
		{
			return _DispatchedDate;
		}
		set
		{
			_DispatchedDate = value;
		}
	}

	public DateTime ReceiveDate
	{
		get
		{
			return _ReceiveDate;
		}
		set
		{
			_ReceiveDate = value;
		}
	}

	public double DispatchQty
	{
		get
		{
			return _DispatchQty;
		}
		set
		{
			_DispatchQty = value;
		}
	}

	public string ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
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

	public int CurrentUserID
	{
		get
		{
			return _CurrentUserID;
		}
		set
		{
			_CurrentUserID = value;
		}
	}

	public int DispatchRefNo
	{
		get
		{
			return Conversions.ToInteger(_DispatchRefNo);
		}
		set
		{
			_DispatchRefNo = Conversions.ToString(value);
		}
	}

	public string DeliveryMode
	{
		get
		{
			return _DeliveryMode;
		}
		set
		{
			_DeliveryMode = value;
		}
	}

	public string RefNumber
	{
		get
		{
			return _RefNumber;
		}
		set
		{
			_RefNumber = value;
		}
	}

	public double ProductPrice
	{
		get
		{
			return _ProductPrice;
		}
		set
		{
			_ProductPrice = value;
		}
	}

	public int LogisticPartnerID
	{
		get
		{
			return _LogisticPartnerID;
		}
		set
		{
			_LogisticPartnerID = value;
		}
	}

	public string ConsignmentNo
	{
		get
		{
			return _ConsignmentNo;
		}
		set
		{
			_ConsignmentNo = value;
		}
	}

	public string DriverName
	{
		get
		{
			return _DriverName;
		}
		set
		{
			_DriverName = value;
		}
	}

	public string VehicleNo
	{
		get
		{
			return _VehicleNo;
		}
		set
		{
			_VehicleNo = value;
		}
	}

	public string Weight
	{
		get
		{
			return _Weight;
		}
		set
		{
			_Weight = value;
		}
	}

	public string Boxes
	{
		get
		{
			return _Boxes;
		}
		set
		{
			_Boxes = value;
		}
	}

	public int GatePassNo
	{
		get
		{
			return _GatePassNo;
		}
		set
		{
			_GatePassNo = value;
		}
	}

	public STRProcess()
	{
		_SourceShopExchRate = 1.0;
		_DestShopExchRate = 1.0;
		_GatePassNo = 0;
		_ActivityLog = new ActivityLog();
	}
}
