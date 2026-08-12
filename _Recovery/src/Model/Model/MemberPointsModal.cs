using System.Collections.Generic;

namespace Model;

public class MemberPointsModal
{
	private List<MemberPointsCustomers> _ListOfCustomers;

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

	public List<MemberPointsCustomers> ListOfCustomers
	{
		get
		{
			return _ListOfCustomers;
		}
		set
		{
			_ListOfCustomers = value;
		}
	}

	public MemberPointsModal()
	{
		_ActivityLog = new ActivityLog();
		_ListOfCustomers = new List<MemberPointsCustomers>();
	}
}
