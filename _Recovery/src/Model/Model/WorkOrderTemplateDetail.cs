namespace Model;

public class WorkOrderTemplateDetail
{
	private int _SeqTempDetailId;

	private int _SeqTemplateId;

	private int _DeptId;

	private string _DepartmentType;

	private int _SequenceNo;

	private ActivityLog _ActivityLog;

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

	public int SeqTemplateId
	{
		get
		{
			return _SeqTemplateId;
		}
		set
		{
			_SeqTemplateId = value;
		}
	}

	public int SeqTempDetailId
	{
		get
		{
			return _SeqTempDetailId;
		}
		set
		{
			_SeqTempDetailId = value;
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

	public string DepartmentType
	{
		get
		{
			return _DepartmentType;
		}
		set
		{
			_DepartmentType = value;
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

	public WorkOrderTemplateDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
