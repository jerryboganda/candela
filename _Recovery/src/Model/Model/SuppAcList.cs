namespace Model;

public class SuppAcList
{
	private int _SuppCandelaID;

	private int _SuppGLID;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

	public int SuppCandelaID
	{
		get
		{
			return _SuppCandelaID;
		}
		set
		{
			_SuppCandelaID = value;
		}
	}

	public int SuppGLID
	{
		get
		{
			return _SuppGLID;
		}
		set
		{
			_SuppGLID = value;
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

	public SuppAcList()
	{
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
