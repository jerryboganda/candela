using System.Collections.Generic;

namespace Model;

public class STRTemplate
{
	private int _TemplateID;

	private int _LineItemID;

	private string _FieldName;

	private string _Comments;

	private List<STRTemplateDetail> _ListofTemplate;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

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

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	public int TemplateID
	{
		get
		{
			return _TemplateID;
		}
		set
		{
			_TemplateID = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public string FieldName
	{
		get
		{
			return _FieldName;
		}
		set
		{
			_FieldName = value;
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

	public List<STRTemplateDetail> ListofTemplate
	{
		get
		{
			return _ListofTemplate;
		}
		set
		{
			_ListofTemplate = value;
		}
	}

	public STRTemplate()
	{
		_ListofTemplate = new List<STRTemplateDetail>();
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
