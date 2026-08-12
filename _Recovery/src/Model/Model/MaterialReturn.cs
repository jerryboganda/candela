using System;
using System.Collections.Generic;

namespace Model;

public class MaterialReturn
{
	private int _ReturnId;

	private string _ReturnPrefix;

	private int _ReturnNo;

	private string _RefNo;

	private int _WorkOrderId;

	private int _ProductId;

	private int _DeptUserId;

	private DateTime _ReturnDate;

	private int _ShopId;

	private int _GRNId;

	private string _Comments;

	private int _TotalReturnCost;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

	private MaterialReturnDetail _ReturnDetail;

	private List<MaterialReturnDetail> _ReturnDetailList;

	public List<MaterialReturnDetail> ReturnDetailList
	{
		get
		{
			return _ReturnDetailList;
		}
		set
		{
			_ReturnDetailList = value;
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

	public int ReturnId
	{
		get
		{
			return _ReturnId;
		}
		set
		{
			_ReturnId = value;
		}
	}

	public string ReturnPrefix
	{
		get
		{
			return _ReturnPrefix;
		}
		set
		{
			_ReturnPrefix = value;
		}
	}

	public int ReturnNo
	{
		get
		{
			return _ReturnNo;
		}
		set
		{
			_ReturnNo = value;
		}
	}

	public string RefNo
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

	public int WorkOrderId
	{
		get
		{
			return _WorkOrderId;
		}
		set
		{
			_WorkOrderId = value;
		}
	}

	public int ProductId
	{
		get
		{
			return _ProductId;
		}
		set
		{
			_ProductId = value;
		}
	}

	public int ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public int GRNId
	{
		get
		{
			return _GRNId;
		}
		set
		{
			_GRNId = value;
		}
	}

	public int DeptUserId
	{
		get
		{
			return _DeptUserId;
		}
		set
		{
			_DeptUserId = value;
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

	public int TotalReturnCost
	{
		get
		{
			return _TotalReturnCost;
		}
		set
		{
			_TotalReturnCost = value;
		}
	}

	public DateTime ReturnDate
	{
		get
		{
			return _ReturnDate;
		}
		set
		{
			_ReturnDate = value;
		}
	}

	public int EnteredUserId
	{
		get
		{
			return _EnteredUserId;
		}
		set
		{
			_EnteredUserId = value;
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

	public int EditedUserId
	{
		get
		{
			return _EditedUserId;
		}
		set
		{
			_EditedUserId = value;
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

	public MaterialReturnDetail ReturnDetail
	{
		get
		{
			return _ReturnDetail;
		}
		set
		{
			_ReturnDetail = value;
		}
	}

	public MaterialReturn()
	{
		_ReturnDetailList = new List<MaterialReturnDetail>();
		_ActivityLog = new ActivityLog();
	}
}
