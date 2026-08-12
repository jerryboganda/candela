using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

/// <remarks />
[Serializable]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class PointsRedemption
{
	private DateTime _RedemptionDateTimeField;

	private int availablePointsField;

	private decimal availableValueField;

	private int redeemedPointsField;

	private decimal redeemedValueField;

	private int member_IdField;

	private int shop_IdField;

	private int member_Shop_IdField;

	private decimal one_Point_ValueField;

	private int sale_IdField;

	private DateTime redemptionDateTimeField;

	private string orderIdField;

	private bool isFinjaCustomerField;

	private int points_TypeField;

	/// <remarks />
	public DateTime _RedemptionDateTime
	{
		get
		{
			return _RedemptionDateTimeField;
		}
		set
		{
			_RedemptionDateTimeField = value;
		}
	}

	public int AvailablePoints
	{
		get
		{
			return availablePointsField;
		}
		set
		{
			availablePointsField = value;
		}
	}

	/// <remarks />
	public decimal AvailableValue
	{
		get
		{
			return availableValueField;
		}
		set
		{
			availableValueField = value;
		}
	}

	public int RedeemedPoints
	{
		get
		{
			return redeemedPointsField;
		}
		set
		{
			redeemedPointsField = value;
		}
	}

	/// <remarks />
	public decimal RedeemedValue
	{
		get
		{
			return redeemedValueField;
		}
		set
		{
			redeemedValueField = value;
		}
	}

	public int Member_Id
	{
		get
		{
			return member_IdField;
		}
		set
		{
			member_IdField = value;
		}
	}

	/// <remarks />
	public int Shop_Id
	{
		get
		{
			return shop_IdField;
		}
		set
		{
			shop_IdField = value;
		}
	}

	public int Member_Shop_Id
	{
		get
		{
			return member_Shop_IdField;
		}
		set
		{
			member_Shop_IdField = value;
		}
	}

	/// <remarks />
	public decimal One_Point_Value
	{
		get
		{
			return one_Point_ValueField;
		}
		set
		{
			one_Point_ValueField = value;
		}
	}

	public int Sale_Id
	{
		get
		{
			return sale_IdField;
		}
		set
		{
			sale_IdField = value;
		}
	}

	/// <remarks />
	public DateTime RedemptionDateTime
	{
		get
		{
			return redemptionDateTimeField;
		}
		set
		{
			redemptionDateTimeField = value;
		}
	}

	public string OrderId
	{
		get
		{
			return orderIdField;
		}
		set
		{
			orderIdField = value;
		}
	}

	public bool IsFinjaCustomer
	{
		get
		{
			return isFinjaCustomerField;
		}
		set
		{
			isFinjaCustomerField = value;
		}
	}

	public int Points_Type
	{
		get
		{
			return points_TypeField;
		}
		set
		{
			points_TypeField = value;
		}
	}

	[DebuggerNonUserCode]
	public PointsRedemption()
	{
	}
}
