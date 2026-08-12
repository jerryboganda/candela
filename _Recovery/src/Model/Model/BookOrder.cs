using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class BookOrder
{
	private ActivityLog _ActivityLog;

	private int _OrderID;

	private int _CustomerID;

	private int _PatientID;

	private int _DoctorID;

	private int _ShopID;

	private DateTime _OrderDate;

	private int _UserID;

	private double _ActualOrderValue;

	private double _ReturnValue;

	private int _DeliveryManID;

	private string _CustomerCallingNumber;

	private string _SMSCommunicationNumber;

	private string _PrescriptionImagePath;

	private DateTime _PrescriptionExpiry;

	private string _Status;

	private string _Comments;

	private int _SaleID;

	private DateTime _DeliveryDate;

	private int _ReturnSaleID;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

	private List<BookOrderDetail> _lstOrderDetails;

	private DateTime _DueDate;

	private bool _IsRegular;

	private int _IntervalDays;

	private int _CustomerShopId;

	private string _DeliveryAddress;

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

	public int OrderID
	{
		get
		{
			return _OrderID;
		}
		set
		{
			_OrderID = value;
		}
	}

	public int CustomerID
	{
		get
		{
			return _CustomerID;
		}
		set
		{
			_CustomerID = value;
		}
	}

	public int PatientID
	{
		get
		{
			return _PatientID;
		}
		set
		{
			_PatientID = value;
		}
	}

	public int DoctorID
	{
		get
		{
			return _DoctorID;
		}
		set
		{
			_DoctorID = value;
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

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
		}
	}

	public double ActualOrderValue
	{
		get
		{
			return _ActualOrderValue;
		}
		set
		{
			_ActualOrderValue = value;
		}
	}

	public double ReturnValue
	{
		get
		{
			return _ReturnValue;
		}
		set
		{
			_ReturnValue = value;
		}
	}

	public int DeliveryManID
	{
		get
		{
			return _DeliveryManID;
		}
		set
		{
			_DeliveryManID = value;
		}
	}

	public string CustomerCallingNumber
	{
		get
		{
			return _CustomerCallingNumber;
		}
		set
		{
			_CustomerCallingNumber = value;
		}
	}

	public string SMSCommunicationNumber
	{
		get
		{
			return _SMSCommunicationNumber;
		}
		set
		{
			_SMSCommunicationNumber = value;
		}
	}

	public string PrescriptionImagePath
	{
		get
		{
			return _PrescriptionImagePath;
		}
		set
		{
			_PrescriptionImagePath = value;
		}
	}

	public DateTime PrescriptionExpiry
	{
		get
		{
			return _PrescriptionExpiry;
		}
		set
		{
			_PrescriptionExpiry = value;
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

	public int ReturnSaleID
	{
		get
		{
			return _ReturnSaleID;
		}
		set
		{
			_ReturnSaleID = value;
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

	public List<BookOrderDetail> lstOrderDetails
	{
		get
		{
			return _lstOrderDetails;
		}
		set
		{
			_lstOrderDetails = value;
		}
	}

	public DateTime DueDate
	{
		get
		{
			return _DueDate;
		}
		set
		{
			_DueDate = value;
		}
	}

	public bool IsRegular
	{
		get
		{
			return _IsRegular;
		}
		set
		{
			_IsRegular = value;
		}
	}

	public int IntervalDays
	{
		get
		{
			return _IntervalDays;
		}
		set
		{
			_IntervalDays = value;
		}
	}

	public int CustomerShopId
	{
		get
		{
			return _CustomerShopId;
		}
		set
		{
			_CustomerShopId = value;
		}
	}

	public string DeliveryAddress
	{
		get
		{
			return _DeliveryAddress;
		}
		set
		{
			_DeliveryAddress = value;
		}
	}

	public BookOrder()
	{
		_ActivityLog = new ActivityLog();
		lstOrderDetails = new List<BookOrderDetail>();
	}
}
