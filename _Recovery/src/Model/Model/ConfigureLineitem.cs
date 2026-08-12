namespace Model;

public class ConfigureLineitem
{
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

	public ConfigureLineitem()
	{
		_ActivityLog = new ActivityLog();
	}
}
