namespace Model;

public class GiftCard
{
	private ActivityLog _ActivityLog;

	private int _GiftCardID;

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

	public int GiftCardID
	{
		get
		{
			return _GiftCardID;
		}
		set
		{
			_GiftCardID = value;
		}
	}

	public GiftCard()
	{
		_ActivityLog = new ActivityLog();
	}
}
