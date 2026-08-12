using System;
using System.Collections.Generic;
using System.Data;

namespace Model;

public class DiscountCoupons
{
	private int _CouponID;

	private string _CouponCode;

	private double _Disc_Amt_Limit;

	private DateTime _ValidFrom;

	private DateTime _ValidTo;

	private int _shopid;

	private string _couponNoSingle;

	private DataTable _dtOfflinetill;

	private int _LineItemId;

	private double _Disc_Perc;

	private string _Status;

	private List<CouponNoDetail> _CouponNo;

	private ActivityLog _ActivityLog;

	private DataTable _dtLineItems;

	private PointsRedemption _MemberPointsRedeemed;

	private int _EnterdByID;

	public DataTable dtOfflinetill
	{
		get
		{
			return _dtOfflinetill;
		}
		set
		{
			_dtOfflinetill = value;
		}
	}

	public PointsRedemption MemberPointsRedeemed
	{
		get
		{
			return _MemberPointsRedeemed;
		}
		set
		{
			_MemberPointsRedeemed = value;
		}
	}

	public DataTable dtLineItems
	{
		get
		{
			return _dtLineItems;
		}
		set
		{
			_dtLineItems = value;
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

	public int LineItemId
	{
		get
		{
			return _LineItemId;
		}
		set
		{
			_LineItemId = value;
		}
	}

	public int CouponID
	{
		get
		{
			return _CouponID;
		}
		set
		{
			_CouponID = value;
		}
	}

	public string CouponCode
	{
		get
		{
			return _CouponCode;
		}
		set
		{
			_CouponCode = value;
		}
	}

	public double Disc_Amt_Limit
	{
		get
		{
			return _Disc_Amt_Limit;
		}
		set
		{
			_Disc_Amt_Limit = value;
		}
	}

	public DateTime ValidFrom
	{
		get
		{
			return _ValidFrom;
		}
		set
		{
			_ValidFrom = value;
		}
	}

	public DateTime ValidTo
	{
		get
		{
			return _ValidTo;
		}
		set
		{
			_ValidTo = value;
		}
	}

	public int shopid
	{
		get
		{
			return _shopid;
		}
		set
		{
			_shopid = value;
		}
	}

	public string couponNoSingle
	{
		get
		{
			return _couponNoSingle;
		}
		set
		{
			_couponNoSingle = value;
		}
	}

	public double Disc_Perc
	{
		get
		{
			return _Disc_Perc;
		}
		set
		{
			_Disc_Perc = value;
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
		}
	}

	public List<CouponNoDetail> CouponNo
	{
		get
		{
			return _CouponNo;
		}
		set
		{
			_CouponNo = value;
		}
	}

	public int EnterdByID
	{
		get
		{
			return _EnterdByID;
		}
		set
		{
			_EnterdByID = value;
		}
	}

	public DiscountCoupons()
	{
		_ActivityLog = new ActivityLog();
	}
}
