using System;

namespace Model;

[Serializable]
public class MemberTypeUpgradationUtility
{
	private int _MemberID;

	private int _ShopID;

	private int _UpgradeTo;

	private int _UpgradeFrom;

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

	public int MemberID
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

	public int UpgradeTo
	{
		get
		{
			return _UpgradeTo;
		}
		set
		{
			_UpgradeTo = value;
		}
	}

	public int UpgradeFrom
	{
		get
		{
			return _UpgradeFrom;
		}
		set
		{
			_UpgradeFrom = value;
		}
	}

	public MemberTypeUpgradationUtility()
	{
		_ActivityLog = new ActivityLog();
	}
}
