namespace Model;

public class ShopPriorityTemplate
{
	private int _ShopPriorityTemplateID;

	private string _TemplateName;

	private string _TemplateOldName;

	private int _ShopID;

	private int _ShopPriority;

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

	public int ShopPriorityTemplateID
	{
		get
		{
			return _ShopPriorityTemplateID;
		}
		set
		{
			_ShopPriorityTemplateID = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _TemplateName;
		}
		set
		{
			_TemplateName = value;
		}
	}

	public string TemplateOldName
	{
		get
		{
			return _TemplateOldName;
		}
		set
		{
			_TemplateOldName = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int ShopPriority
	{
		get
		{
			return _ShopPriority;
		}
		set
		{
			_ShopPriority = value;
		}
	}

	public ShopPriorityTemplate()
	{
		_ActivityLog = new ActivityLog();
	}
}
