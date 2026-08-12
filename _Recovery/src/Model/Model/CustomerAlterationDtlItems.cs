using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class CustomerAlterationDtlItems
{
	private int _OrderAltrationDtlID;

	private string _ItemName;

	private double _Qty;

	private double _UnitPrice;

	private double _UnitDiscAmt;

	private string _Garment;

	private string _Fabric;

	private string _Occasion;

	private string _Embroidery;

	private string _Instructions;

	private int _ShopId;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

	public int OrderAltrationDtlID
	{
		get
		{
			return _OrderAltrationDtlID;
		}
		set
		{
			_OrderAltrationDtlID = value;
		}
	}

	public string ItemName
	{
		get
		{
			return _ItemName;
		}
		set
		{
			_ItemName = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	public double UnitPrice
	{
		get
		{
			return _UnitPrice;
		}
		set
		{
			_UnitPrice = value;
		}
	}

	public double UnitDiscAmt
	{
		get
		{
			return _UnitDiscAmt;
		}
		set
		{
			_UnitDiscAmt = value;
		}
	}

	public string Garment
	{
		get
		{
			return _Garment;
		}
		set
		{
			_Garment = value;
		}
	}

	public string Fabric
	{
		get
		{
			return _Fabric;
		}
		set
		{
			_Fabric = value;
		}
	}

	public double Occasion
	{
		get
		{
			return Conversions.ToDouble(_Occasion);
		}
		set
		{
			_Occasion = Conversions.ToString(value);
		}
	}

	public double Embroidery
	{
		get
		{
			return Conversions.ToDouble(_Embroidery);
		}
		set
		{
			_Embroidery = Conversions.ToString(value);
		}
	}

	public string Instructions
	{
		get
		{
			return _Instructions;
		}
		set
		{
			_Instructions = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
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

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	public CustomerAlterationDtlItems()
	{
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
