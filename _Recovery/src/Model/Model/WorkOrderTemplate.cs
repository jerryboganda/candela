using System;
using System.Collections.Generic;

namespace Model;

public class WorkOrderTemplate
{
	private int _SeqTemplateId;

	private string _SeqTemplateName;

	private string _SeqTemplateCode;

	private string _Comments;

	private bool _IsReadOnly;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

	private List<WorkOrderTemplateDetail> _WorkOederTemplateDetail;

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

	public string SeqTemplateName
	{
		get
		{
			return _SeqTemplateName;
		}
		set
		{
			_SeqTemplateName = value;
		}
	}

	public string SeqTemplateCode
	{
		get
		{
			return _SeqTemplateCode;
		}
		set
		{
			_SeqTemplateCode = value;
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

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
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

	public List<WorkOrderTemplateDetail> WorkOederTemplateDetail
	{
		get
		{
			return _WorkOederTemplateDetail;
		}
		set
		{
			_WorkOederTemplateDetail = value;
		}
	}

	public WorkOrderTemplate()
	{
		_ActivityLog = new ActivityLog();
	}
}
