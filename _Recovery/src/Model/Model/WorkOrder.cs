using System;
using System.Collections.Generic;

namespace Model;

public class WorkOrder
{
	private int _WorkOrderId;

	private string _WONoPrefix;

	private int _WONo;

	private string _RefNo;

	private int _ProductionLineId;

	private int _LineItemId;

	private int _ProductId;

	private int _WOQty;

	private DateTime _CompletionDate;

	private string _WOStatus;

	private string _WOType;

	private int _ProfitMargin;

	private string _ProfitType;

	private int _CostPrice;

	private int _BPairProductId;

	private int _WOOverheadCost;

	private int _WOAdditionalCost;

	private string _Comments;

	private DateTime _CreationDate;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

	private QtyDetail _QuantityDetail;

	private WorkOrderOperationDetail _WOOperationDetail;

	private List<WorkOrderOperationDetail> _WOOperationDetailList;

	private WorkOrderQtyDetail _WOQDetail;

	private List<WorkOrderQtyDetail> _WorkOrderQtyDetailList;

	private WorkOrderMaterialDetail _WOMaterialDetail;

	private List<WorkOrderMaterialDetail> _WOMaterialDetailList;

	private WorkOrderSequenceDetail _WOSequenceDetail;

	private List<WorkOrderSequenceDetail> _WorkOrderSequenceDetailList;

	public List<WorkOrderQtyDetail> WorkOrderQtyDetailList
	{
		get
		{
			return _WorkOrderQtyDetailList;
		}
		set
		{
			_WorkOrderQtyDetailList = value;
		}
	}

	public List<WorkOrderOperationDetail> WOOperationDetailList
	{
		get
		{
			return _WOOperationDetailList;
		}
		set
		{
			_WOOperationDetailList = value;
		}
	}

	public List<WorkOrderMaterialDetail> WOMaterialDetailList
	{
		get
		{
			return _WOMaterialDetailList;
		}
		set
		{
			_WOMaterialDetailList = value;
		}
	}

	public List<WorkOrderSequenceDetail> WorkOrderSequenceDetailList
	{
		get
		{
			return _WorkOrderSequenceDetailList;
		}
		set
		{
			_WorkOrderSequenceDetailList = value;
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

	public string WONoPrefix
	{
		get
		{
			return _WONoPrefix;
		}
		set
		{
			_WONoPrefix = value;
		}
	}

	public int WONo
	{
		get
		{
			return _WONo;
		}
		set
		{
			_WONo = value;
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

	public int ProductionLineId
	{
		get
		{
			return _ProductionLineId;
		}
		set
		{
			_ProductionLineId = value;
		}
	}

	public int LineItemId
	{
		get
		{
			return _LineItemId;
		}
		set
		{
			_LineItemId = value;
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

	public int WOQty
	{
		get
		{
			return _WOQty;
		}
		set
		{
			_WOQty = value;
		}
	}

	public DateTime CompletionDate
	{
		get
		{
			return _CompletionDate;
		}
		set
		{
			_CompletionDate = value;
		}
	}

	public string WOStatus
	{
		get
		{
			return _WOStatus;
		}
		set
		{
			_WOStatus = value;
		}
	}

	public string WOType
	{
		get
		{
			return _WOType;
		}
		set
		{
			_WOType = value;
		}
	}

	public int ProfitMargin
	{
		get
		{
			return _ProfitMargin;
		}
		set
		{
			_ProfitMargin = value;
		}
	}

	public string ProfitType
	{
		get
		{
			return _ProfitType;
		}
		set
		{
			_ProfitType = value;
		}
	}

	public int CostPrice
	{
		get
		{
			return _CostPrice;
		}
		set
		{
			_CostPrice = value;
		}
	}

	public int BPairProductId
	{
		get
		{
			return _BPairProductId;
		}
		set
		{
			_BPairProductId = value;
		}
	}

	public int WOOverheadCost
	{
		get
		{
			return _WOOverheadCost;
		}
		set
		{
			_WOOverheadCost = value;
		}
	}

	public int WOAdditionalCost
	{
		get
		{
			return _WOAdditionalCost;
		}
		set
		{
			_WOAdditionalCost = value;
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

	public DateTime CreationDate
	{
		get
		{
			return _CreationDate;
		}
		set
		{
			_CreationDate = value;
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

	public WorkOrderQtyDetail WOQDetail
	{
		get
		{
			return _WOQDetail;
		}
		set
		{
			_WOQDetail = value;
		}
	}

	public QtyDetail QuantityDetail
	{
		get
		{
			return _QuantityDetail;
		}
		set
		{
			_QuantityDetail = value;
		}
	}

	public WorkOrderOperationDetail WOOperationDetail
	{
		get
		{
			return _WOOperationDetail;
		}
		set
		{
			_WOOperationDetail = value;
		}
	}

	public WorkOrderMaterialDetail WOMaterialDetail
	{
		get
		{
			return _WOMaterialDetail;
		}
		set
		{
			_WOMaterialDetail = value;
		}
	}

	public WorkOrderSequenceDetail WOSequenceDetail
	{
		get
		{
			return _WOSequenceDetail;
		}
		set
		{
			_WOSequenceDetail = value;
		}
	}

	public WorkOrder()
	{
		_WOOperationDetailList = new List<WorkOrderOperationDetail>();
		_WorkOrderQtyDetailList = new List<WorkOrderQtyDetail>();
		_WOMaterialDetailList = new List<WorkOrderMaterialDetail>();
		_WorkOrderSequenceDetailList = new List<WorkOrderSequenceDetail>();
		_ActivityLog = new ActivityLog();
	}
}
