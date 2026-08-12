using System;
using System.Collections.Generic;

namespace Model;

public class GoodsTransferToDepartment
{
	private int _GTNId;

	private string _GTNPrefix;

	private int _GTNNo;

	private string _RefNo;

	private int _WorkOrderId;

	private DateTime _TransferDate;

	private int _DispatchDeptId;

	private int _ReceiveDeptId;

	private string _GTNStatus;

	private bool _IsDispatch;

	private bool _isLastDept;

	private int _SerialNo;

	private int _GRNID;

	private int _WareHouseId;

	private bool _isBPair;

	private string _Comments;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private bool _HasWastage;

	private ActivityLog _ActivityLog;

	private GoodsTransferToDepartmentDetails _GTDetail;

	private List<GoodsTransferToDepartmentDetails> _GTDetailList;

	private GoodsWastageDetails _GWDetail;

	private List<GoodsWastageDetails> _GWDetailList;

	public List<GoodsTransferToDepartmentDetails> GTDetailList
	{
		get
		{
			return _GTDetailList;
		}
		set
		{
			_GTDetailList = value;
		}
	}

	public bool HasWastage
	{
		get
		{
			return _HasWastage;
		}
		set
		{
			_HasWastage = value;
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

	public int GTNId
	{
		get
		{
			return _GTNId;
		}
		set
		{
			_GTNId = value;
		}
	}

	public string GTNPrefix
	{
		get
		{
			return _GTNPrefix;
		}
		set
		{
			_GTNPrefix = value;
		}
	}

	public int GTNNo
	{
		get
		{
			return _GTNNo;
		}
		set
		{
			_GTNNo = value;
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

	public DateTime TransferDate
	{
		get
		{
			return _TransferDate;
		}
		set
		{
			_TransferDate = value;
		}
	}

	public int DispatchDeptId
	{
		get
		{
			return _DispatchDeptId;
		}
		set
		{
			_DispatchDeptId = value;
		}
	}

	public int ReceiveDeptId
	{
		get
		{
			return _ReceiveDeptId;
		}
		set
		{
			_ReceiveDeptId = value;
		}
	}

	public string GTNStatus
	{
		get
		{
			return _GTNStatus;
		}
		set
		{
			_GTNStatus = value;
		}
	}

	public bool isLastDept
	{
		get
		{
			return _isLastDept;
		}
		set
		{
			_isLastDept = value;
		}
	}

	public bool IsDispatch
	{
		get
		{
			return _IsDispatch;
		}
		set
		{
			_IsDispatch = value;
		}
	}

	public int SerialNo
	{
		get
		{
			return _SerialNo;
		}
		set
		{
			_SerialNo = value;
		}
	}

	public int GRNID
	{
		get
		{
			return _GRNID;
		}
		set
		{
			_GRNID = value;
		}
	}

	public int WareHouseId
	{
		get
		{
			return _WareHouseId;
		}
		set
		{
			_WareHouseId = value;
		}
	}

	public bool isBPair
	{
		get
		{
			return _isBPair;
		}
		set
		{
			_isBPair = value;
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

	public GoodsTransferToDepartmentDetails GTDetail
	{
		get
		{
			return _GTDetail;
		}
		set
		{
			_GTDetail = value;
		}
	}

	public GoodsWastageDetails GWDetail
	{
		get
		{
			return _GWDetail;
		}
		set
		{
			_GWDetail = value;
		}
	}

	public List<GoodsWastageDetails> GWDetailList
	{
		get
		{
			return _GWDetailList;
		}
		set
		{
			_GWDetailList = value;
		}
	}

	public GoodsTransferToDepartment()
	{
		_isLastDept = false;
		_GTDetailList = new List<GoodsTransferToDepartmentDetails>();
		_GWDetailList = new List<GoodsWastageDetails>();
		_ActivityLog = new ActivityLog();
	}
}
