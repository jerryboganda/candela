using System;

namespace Model;

[Serializable]
public class LoyaltyClubThresholdConfiguration
{
	private int _ThersholdID;

	private int _member_type_id;

	private int _UpgradationPoints;

	private double _BonusPointsPer;

	private int _CardDuplicationPoints;

	private int _UpgradeTo;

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

	public int member_type_id
	{
		get
		{
			return _member_type_id;
		}
		set
		{
			_member_type_id = value;
		}
	}

	public double BonusPointsPer
	{
		get
		{
			return _BonusPointsPer;
		}
		set
		{
			_BonusPointsPer = value;
		}
	}

	public int CardDuplicationPoints
	{
		get
		{
			return _CardDuplicationPoints;
		}
		set
		{
			_CardDuplicationPoints = value;
		}
	}

	public int UpgradationPoints
	{
		get
		{
			return _UpgradationPoints;
		}
		set
		{
			_UpgradationPoints = value;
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

	public int ThersholdID
	{
		get
		{
			return _ThersholdID;
		}
		set
		{
			_ThersholdID = value;
		}
	}

	public LoyaltyClubThresholdConfiguration()
	{
		_ActivityLog = new ActivityLog();
	}
}
