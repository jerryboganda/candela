using System;

namespace Model;

[Serializable]
public class MemberEarnedPoints
{
	private Shop _Shop;

	private int _CustomerShopID;

	private int _MemberID;

	private int _EarnedPoints;

	private decimal _EarnedPointsValue;

	private int _EarnedBonusPoints;

	private decimal _EarnedBonusPointsValue;

	private int _EarnedPromoPoints;

	private decimal _EarnedPromoPointsValue;

	private int _EventID;

	private DateTime _EarningDateTime;

	private ActivityLog _ActivityLog;

	private int _PointsType;

	private string _MemberCardNumber;

	public int PointsType
	{
		get
		{
			return _PointsType;
		}
		set
		{
			_PointsType = value;
		}
	}

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public int CustomerShopID
	{
		get
		{
			return _CustomerShopID;
		}
		set
		{
			_CustomerShopID = value;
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

	public int EarnedPoints
	{
		get
		{
			return _EarnedPoints;
		}
		set
		{
			_EarnedPoints = value;
		}
	}

	public decimal EarnedPointsValue
	{
		get
		{
			return _EarnedPointsValue;
		}
		set
		{
			_EarnedPointsValue = value;
		}
	}

	public int EarnedBonusPoints
	{
		get
		{
			return _EarnedBonusPoints;
		}
		set
		{
			_EarnedBonusPoints = value;
		}
	}

	public decimal EarnedBonusPointsValue
	{
		get
		{
			return _EarnedBonusPointsValue;
		}
		set
		{
			_EarnedBonusPointsValue = value;
		}
	}

	public int EarnedPromoPoints
	{
		get
		{
			return _EarnedPromoPoints;
		}
		set
		{
			_EarnedPromoPoints = value;
		}
	}

	public decimal EarnedPromoPointsValue
	{
		get
		{
			return _EarnedPromoPointsValue;
		}
		set
		{
			_EarnedPromoPointsValue = value;
		}
	}

	public int EventID
	{
		get
		{
			return _EventID;
		}
		set
		{
			_EventID = value;
		}
	}

	public DateTime EarningDateTime
	{
		get
		{
			return _EarningDateTime;
		}
		set
		{
			_EarningDateTime = value;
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

	public string MemberCardNumber
	{
		get
		{
			return _MemberCardNumber;
		}
		set
		{
			_MemberCardNumber = value;
		}
	}

	public MemberEarnedPoints()
	{
		_Shop = new Shop();
		_ActivityLog = new ActivityLog();
	}
}
