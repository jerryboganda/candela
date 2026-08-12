using System.Diagnostics;

namespace Model;

public class CardStatusReportAndAction
{
	private int _MemberID;

	private int _MemberTypeID;

	public int MemberId
	{
		get
		{
			return _MemberID;
		}
		set
		{
			_MemberID = value;
		}
	}

	public int MEmberTypeID
	{
		get
		{
			return _MemberTypeID;
		}
		set
		{
			_MemberTypeID = value;
		}
	}

	[DebuggerNonUserCode]
	public CardStatusReportAndAction()
	{
	}
}
