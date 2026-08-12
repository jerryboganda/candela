using System;

namespace Model;

public class MemberPointsCustomers
{
	private int _ID;

	private int _MemberID;

	private int _MemberShopID;

	private string _earnedPoints;

	private ActivityLog _ActivityLog;

	private string _Pointsvalue;

	private string _exsistingCardNo;

	private double _OnePointPrice;

	private DateTime _Date;

	private string _remarks;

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

	public int Id
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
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

	public string earnedPoints
	{
		get
		{
			return _earnedPoints;
		}
		set
		{
			_earnedPoints = value;
		}
	}

	public string Pointsvalue
	{
		get
		{
			return _Pointsvalue;
		}
		set
		{
			_Pointsvalue = value;
		}
	}

	public string exsistingCardNo
	{
		get
		{
			return _exsistingCardNo;
		}
		set
		{
			_exsistingCardNo = value;
		}
	}

	public double OnePointPrice
	{
		get
		{
			return _OnePointPrice;
		}
		set
		{
			_OnePointPrice = value;
		}
	}

	public DateTime Datee
	{
		get
		{
			return _Date;
		}
		set
		{
			_Date = value;
		}
	}

	public string remarks
	{
		get
		{
			return _remarks;
		}
		set
		{
			_remarks = value;
		}
	}

	public MemberPointsCustomers()
	{
		_ActivityLog = new ActivityLog();
	}
}
