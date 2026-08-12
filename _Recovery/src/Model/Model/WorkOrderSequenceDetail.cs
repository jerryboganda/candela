namespace Model;

public class WorkOrderSequenceDetail
{
	private int _WorkOrderId;

	private int _SequenceId;

	private int _DeptId;

	private int _SequenceNo;

	private string _DeptType;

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

	public int SequenceId
	{
		get
		{
			return _SequenceId;
		}
		set
		{
			_SequenceId = value;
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

	public int SequenceNo
	{
		get
		{
			return _SequenceNo;
		}
		set
		{
			_SequenceNo = value;
		}
	}

	public string DeptType
	{
		get
		{
			return _DeptType;
		}
		set
		{
			_DeptType = value;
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

	public WorkOrderSequenceDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
