using System;

namespace Model;

[Serializable]
public class ShopArea
{
	private int _ShopAreaID;

	private int _ShopID;

	private int _LineItemID;

	private int _Area;

	private int _MaxQuantity;

	private int _MaxValue;

	private bool _ForCompleteShop;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public int ShopAreaID
	{
		get
		{
			return _ShopAreaID;
		}
		set
		{
			_ShopAreaID = value;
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

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public int Area
	{
		get
		{
			return _Area;
		}
		set
		{
			_Area = value;
		}
	}

	public int MaxQuantity
	{
		get
		{
			return _MaxQuantity;
		}
		set
		{
			_MaxQuantity = value;
		}
	}

	public int MaxValue
	{
		get
		{
			return _MaxValue;
		}
		set
		{
			_MaxValue = value;
		}
	}

	public bool ForCompleteShop
	{
		get
		{
			return _ForCompleteShop;
		}
		set
		{
			_ForCompleteShop = value;
		}
	}

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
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

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public ShopArea()
	{
		_ActivityLog = new ActivityLog();
	}
}
