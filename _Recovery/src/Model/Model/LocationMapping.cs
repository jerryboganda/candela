using System.Diagnostics;

namespace Model;

public class LocationMapping
{
	private string _EnteredBy;

	private string _ShopID;

	private ActivityLog _ActivityLog;

	public string ShopID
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

	public string EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
		}
	}

	[DebuggerNonUserCode]
	public LocationMapping()
	{
	}
}
