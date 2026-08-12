namespace Model;

public class JobTemplateDetail
{
	private int _JobTempDId;

	private int _JobTempId;

	private int _DeptId;

	private int _JobId;

	private double _JobCost;

	private string _Comments;

	private ActivityLog _ActivityLog;

	public int JobTempDId
	{
		get
		{
			return _JobTempDId;
		}
		set
		{
			_JobTempDId = value;
		}
	}

	public int JobTempId
	{
		get
		{
			return _JobTempId;
		}
		set
		{
			_JobTempId = value;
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

	public double JobCost
	{
		get
		{
			return _JobCost;
		}
		set
		{
			_JobCost = value;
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

	public JobTemplateDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
