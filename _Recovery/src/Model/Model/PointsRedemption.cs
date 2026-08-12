using System;

namespace Model;

[Serializable]
public class PointsRedemption
{
	private int _AvailablePoints;

	private decimal _AvailableValue;

	private int _RedeemedPoints;

	private decimal _RedeemedValue;

	private int _Member_Id;

	private int _Shop_Id;

	private int _Member_Shop_Id;

	private decimal _One_Point_Value;

	private int _Sale_Id;

	public DateTime _RedemptionDateTime;

	private ActivityLog _ActivityLog;

	private string _OrderId;

	private string _MemberCardNumber;

	private int _PointsType;

	private string _Comments;

	private int _Points_Type;

	private int _BirthdayPoint;

	public int AvailablePoints
	{
		get
		{
			return _AvailablePoints;
		}
		set
		{
			_AvailablePoints = value;
		}
	}

	public decimal AvailableValue
	{
		get
		{
			return _AvailableValue;
		}
		set
		{
			_AvailableValue = value;
		}
	}

	public int RedeemedPoints
	{
		get
		{
			return _RedeemedPoints;
		}
		set
		{
			_RedeemedPoints = value;
		}
	}

	public decimal RedeemedValue
	{
		get
		{
			return _RedeemedValue;
		}
		set
		{
			_RedeemedValue = value;
		}
	}

	public int Member_Id
	{
		get
		{
			return _Member_Id;
		}
		set
		{
			_Member_Id = value;
		}
	}

	public int Shop_Id
	{
		get
		{
			return _Shop_Id;
		}
		set
		{
			_Shop_Id = value;
		}
	}

	public int Member_Shop_Id
	{
		get
		{
			return _Member_Shop_Id;
		}
		set
		{
			_Member_Shop_Id = value;
		}
	}

	public decimal One_Point_Value
	{
		get
		{
			return _One_Point_Value;
		}
		set
		{
			_One_Point_Value = value;
		}
	}

	public int Sale_Id
	{
		get
		{
			return _Sale_Id;
		}
		set
		{
			_Sale_Id = value;
		}
	}

	public DateTime RedemptionDateTime
	{
		get
		{
			return _RedemptionDateTime;
		}
		set
		{
			_RedemptionDateTime = value;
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

	public string OrderId
	{
		get
		{
			return _OrderId;
		}
		set
		{
			_OrderId = value;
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

	public string Commments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public int Points_Type
	{
		get
		{
			return _Points_Type;
		}
		set
		{
			_Points_Type = value;
		}
	}

	public int BirthdayPoint
	{
		get
		{
			return _BirthdayPoint;
		}
		set
		{
			_BirthdayPoint = value;
		}
	}

	public PointsRedemption()
	{
		_ActivityLog = new ActivityLog();
	}
}
