namespace Model;

public class WorkOrderOperationDetail
{
	private int _WorkOrderId;

	private int _ColorId;

	private int _WoOperationCostId;

	private int _DeptId;

	private int _JobId;

	private double _Rate;

	private double _StandardRate;

	private string _Remarks;

	private ActivityLog _ActivityLog;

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

	public int ColorId
	{
		get
		{
			return _ColorId;
		}
		set
		{
			_ColorId = value;
		}
	}

	public int WoOperationCostId
	{
		get
		{
			return _WoOperationCostId;
		}
		set
		{
			_WoOperationCostId = value;
		}
	}

	public int DeptId
	{
		get
		{
			return _DeptId;
		}
		set
		{
			_DeptId = value;
		}
	}

	public int JobId
	{
		get
		{
			return _JobId;
		}
		set
		{
			_JobId = value;
		}
	}

	public double Rate
	{
		get
		{
			return _Rate;
		}
		set
		{
			_Rate = value;
		}
	}

	public double StandardRate
	{
		get
		{
			return _StandardRate;
		}
		set
		{
			_StandardRate = value;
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

	public WorkOrderOperationDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
