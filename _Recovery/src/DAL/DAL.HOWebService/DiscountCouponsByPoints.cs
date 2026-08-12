using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

[Serializable]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class DiscountCouponsByPoints
{
	private PointsRedemption memberPointsRedeemedField;

	private DataTable dtLineItemsField;

	private ActivityLog activityLogField;

	private int lineItemIdField;

	private int couponIDField;

	private string couponCodeField;

	private double disc_Amt_LimitField;

	private DateTime validFromField;

	private DateTime validToField;

	private int shopidField;

	private string couponNoSingleField;

	private double disc_PercField;

	private string statusField;

	private CouponNoDetail[] couponNoField;

	private int enterdByIDField;

	/// <remarks />
	public PointsRedemption MemberPointsRedeemed
	{
		get
		{
			return memberPointsRedeemedField;
		}
		set
		{
			memberPointsRedeemedField = value;
		}
	}

	public DataTable dtLineItems
	{
		get
		{
			return dtLineItemsField;
		}
		set
		{
			dtLineItemsField = value;
		}
	}

	/// <remarks />
	public ActivityLog ActivityLog
	{
		get
		{
			return activityLogField;
		}
		set
		{
			activityLogField = value;
		}
	}

	public int LineItemId
	{
		get
		{
			return lineItemIdField;
		}
		set
		{
			lineItemIdField = value;
		}
	}

	/// <remarks />
	public int CouponID
	{
		get
		{
			return couponIDField;
		}
		set
		{
			couponIDField = value;
		}
	}

	public string CouponCode
	{
		get
		{
			return couponCodeField;
		}
		set
		{
			couponCodeField = value;
		}
	}

	/// <remarks />
	public double Disc_Amt_Limit
	{
		get
		{
			return disc_Amt_LimitField;
		}
		set
		{
			disc_Amt_LimitField = value;
		}
	}

	public DateTime ValidFrom
	{
		get
		{
			return validFromField;
		}
		set
		{
			validFromField = value;
		}
	}

	/// <remarks />
	public DateTime ValidTo
	{
		get
		{
			return validToField;
		}
		set
		{
			validToField = value;
		}
	}

	public int shopid
	{
		get
		{
			return shopidField;
		}
		set
		{
			shopidField = value;
		}
	}

	/// <remarks />
	public string couponNoSingle
	{
		get
		{
			return couponNoSingleField;
		}
		set
		{
			couponNoSingleField = value;
		}
	}

	public double Disc_Perc
	{
		get
		{
			return disc_PercField;
		}
		set
		{
			disc_PercField = value;
		}
	}

	/// <remarks />
	public string Status
	{
		get
		{
			return statusField;
		}
		set
		{
			statusField = value;
		}
	}

	public CouponNoDetail[] CouponNo
	{
		get
		{
			return couponNoField;
		}
		set
		{
			couponNoField = value;
		}
	}

	/// <remarks />
	public int EnterdByID
	{
		get
		{
			return enterdByIDField;
		}
		set
		{
			enterdByIDField = value;
		}
	}

	[DebuggerNonUserCode]
	public DiscountCouponsByPoints()
	{
	}
}
