using System;
using System.Collections.Generic;

namespace Model;

public class JobTemplate
{
	private int _JobTempId;

	private string _TempName;

	private string _TempCode;

	private int _LineItemId;

	private string _Comments;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

	private JobTemplateDetail _JTDetail;

	private List<JobTemplateDetail> _JobTemplateDetailList;

	public List<JobTemplateDetail> JobTemplateDetailList
	{
		get
		{
			return _JobTemplateDetailList;
		}
		set
		{
			_JobTemplateDetailList = value;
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

	public string TempName
	{
		get
		{
			return _TempName;
		}
		set
		{
			_TempName = value;
		}
	}

	public string TempCode
	{
		get
		{
			return _TempCode;
		}
		set
		{
			_TempCode = value;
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

	public JobTemplateDetail JTDetail
	{
		get
		{
			return _JTDetail;
		}
		set
		{
			_JTDetail = value;
		}
	}

	public JobTemplate()
	{
		_JobTemplateDetailList = new List<JobTemplateDetail>();
		_ActivityLog = new ActivityLog();
	}
}
