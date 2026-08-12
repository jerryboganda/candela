using System;
using System.Collections.Generic;

namespace Model;

public class HoldProductModel
{
	private int _HoldId;

	private int _shop_id;

	private DateTime _HoldDate;

	private string _Comments;

	private bool _ReportType;

	private string _CustomerName;

	private string _CustomerIdentity;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

	private HoldProductDetailModel _HoldDtl;

	private List<HoldProductDetailModel> _lstHoldDetail;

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

	public List<HoldProductDetailModel> lstHoldDetail
	{
		get
		{
			return _lstHoldDetail;
		}
		set
		{
			_lstHoldDetail = value;
		}
	}

	public HoldProductDetailModel HoldDtl
	{
		get
		{
			return _HoldDtl;
		}
		set
		{
			_HoldDtl = value;
		}
	}

	public bool ReportType
	{
		get
		{
			return _ReportType;
		}
		set
		{
			_ReportType = value;
		}
	}

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public int HoldId
	{
		get
		{
			return _HoldId;
		}
		set
		{
			_HoldId = value;
		}
	}

	public DateTime HoldDate
	{
		get
		{
			return _HoldDate;
		}
		set
		{
			_HoldDate = value;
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

	public string CustomerIdentity
	{
		get
		{
			return _CustomerIdentity;
		}
		set
		{
			_CustomerIdentity = value;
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

	public HoldProductModel()
	{
		lstHoldDetail = new List<HoldProductDetailModel>();
		_ActivityLog = new ActivityLog();
	}
}
