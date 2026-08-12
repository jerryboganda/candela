using System;
using System.Diagnostics;

namespace Model;

public class RewardPromoPoints
{
	private int _MemberTypeID;

	private int _MemberID;

	private int _MemberShopID;

	private decimal _PromoPoints;

	private decimal _PromoPointsValue;

	private DateTime _EnteredDate;

	private int _EventID;

	public int MemberTypeId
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

	public int MemberShopID
	{
		get
		{
			return _MemberShopID;
		}
		set
		{
			_MemberShopID = value;
		}
	}

	public decimal promoPoints
	{
		get
		{
			return _PromoPoints;
		}
		set
		{
			_PromoPoints = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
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

	public decimal promoPointsValue
	{
		get
		{
			return _PromoPointsValue;
		}
		set
		{
			_PromoPointsValue = value;
		}
	}

	[DebuggerNonUserCode]
	public RewardPromoPoints()
	{
	}
}
