using Model;

namespace Candela;

public class ModelHelp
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

	public ModelHelp()
	{
		_ActivityLog = new ActivityLog();
	}
}
