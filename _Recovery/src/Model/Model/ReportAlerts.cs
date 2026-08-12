namespace Model;

public class ReportAlerts
{
	private int _AlertID;

	private string _AlertName;

	private bool _Daily;

	private bool _Weekly;

	private bool _Monthly;

	private string _UserList;

	private string _Report_Template_List;

	private string _AlertType;

	private ActivityLog _ActivityLog;

	private string _GeneratedTime;

	private bool _GeneratedStatus;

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

	public int LineItemID
	{
		get
		{
			return _AlertID;
		}
		set
		{
			_AlertID = value;
		}
	}

	public string AlertName
	{
		get
		{
			return _AlertName;
		}
		set
		{
			_AlertName = value;
		}
	}

	public string UserList
	{
		get
		{
			return _UserList;
		}
		set
		{
			_UserList = value;
		}
	}

	public string Report_Template_List
	{
		get
		{
			return _Report_Template_List;
		}
		set
		{
			_Report_Template_List = value;
		}
	}

	public string AlertType
	{
		get
		{
			return _AlertType;
		}
		set
		{
			_AlertType = value;
		}
	}

	public bool Daily
	{
		get
		{
			return _Daily;
		}
		set
		{
			_Daily = value;
		}
	}

	public bool Weekly
	{
		get
		{
			return _Weekly;
		}
		set
		{
			_Weekly = value;
		}
	}

	public bool Monthly
	{
		get
		{
			return _Monthly;
		}
		set
		{
			_Monthly = value;
		}
	}

	public string GeneratedTime
	{
		get
		{
			return _GeneratedTime;
		}
		set
		{
			_GeneratedTime = value;
		}
	}

	public bool GeneratedStatus
	{
		get
		{
			return _GeneratedStatus;
		}
		set
		{
			_GeneratedStatus = value;
		}
	}

	public ReportAlerts()
	{
		_ActivityLog = new ActivityLog();
	}
}
