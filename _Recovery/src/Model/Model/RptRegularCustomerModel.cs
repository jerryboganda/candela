using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

[Serializable]
public class RptRegularCustomerModel
{
	private List<BookOrderDetail> _lstOrderDetails;

	private DateTime _DeliveryDate;

	private ActivityLog _ActivityLog;

	private int _RegularID;

	private int _OrderID;

	private int _CustomerID;

	private int _ShopID;

	private int _IntervalDays;

	private bool _IsRegular;

	private DateTime _DueDate;

	private string _Status;

	private int _SaleId;

	private double _ActualOrderValue;

	private double _ReturnValue;

	private int _ReturnSaleId;

	private string _CancelReason;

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

	public int RegularID
	{
		get
		{
			return _RegularID;
		}
		set
		{
			_RegularID = value;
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

	private string _Comments
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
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

	public int SaleId
	{
		get
		{
			return _SaleId;
		}
		set
		{
			_SaleId = value;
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

	public int ReturnSaleId
	{
		get
		{
			return _ReturnSaleId;
		}
		set
		{
			_ReturnSaleId = value;
		}
	}

	public string CancelReason
	{
		get
		{
			return _CancelReason;
		}
		set
		{
			_CancelReason = value;
		}
	}

	public RptRegularCustomerModel()
	{
		_ActivityLog = new ActivityLog();
		_RegularID = 0;
		_OrderID = 0;
		_CustomerID = 0;
		_ShopID = 0;
		_IntervalDays = 0;
		_IsRegular = false;
		_DueDate = DateTime.Now;
		lstOrderDetails = new List<BookOrderDetail>();
	}
}
