using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class ShopDiscountSharingAttrDisc
{
	private int _ShopDiscountSharingID;

	private Shop _shop;

	private int _DiscountID;

	private string _DiscountType;

	private decimal _ShopShare;

	private decimal _HOShare;

	private DateTime? _StartDate;

	private DateTime? _StartDateForUpdate;

	private DateTime? _EndDate;

	private string _Comments;

	private bool _IsNewEntry;

	private int _Attribute_id;

	private ActivityLog _ActivityLog;

	private List<ShopDiscountSharingAttrDisc> _ShopDiscountSharingListsAttr;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public int ShopDiscountSharingID
	{
		get
		{
			return _ShopDiscountSharingID;
		}
		set
		{
			_ShopDiscountSharingID = value;
		}
	}

	public int DiscountID
	{
		get
		{
			return _DiscountID;
		}
		set
		{
			_DiscountID = value;
		}
	}

	public string DiscountType
	{
		get
		{
			return _DiscountType;
		}
		set
		{
			_DiscountType = value;
		}
	}

	public decimal ShopShare
	{
		get
		{
			return _ShopShare;
		}
		set
		{
			_ShopShare = value;
		}
	}

	public decimal HOShare
	{
		get
		{
			return _HOShare;
		}
		set
		{
			_HOShare = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return (DateTime)_StartDate;
		}
		set
		{
			_StartDate = value;
		}
	}

	public DateTime StartDateForUpdate
	{
		get
		{
			return (DateTime)_StartDateForUpdate;
		}
		set
		{
			_StartDateForUpdate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return (DateTime)_EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public string Comments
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

	public bool IsNewEntry
	{
		get
		{
			return _IsNewEntry;
		}
		set
		{
			_IsNewEntry = value;
		}
	}

	public List<ShopDiscountSharingAttrDisc> ShopDiscountSharingListsAttr
	{
		get
		{
			return _ShopDiscountSharingListsAttr;
		}
		set
		{
			_ShopDiscountSharingListsAttr = value;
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

	public Shop Shop
	{
		get
		{
			return _shop;
		}
		set
		{
			_shop = value;
		}
	}

	public int Attribute_id
	{
		get
		{
			return _Attribute_id;
		}
		set
		{
			_Attribute_id = value;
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

	public ShopDiscountSharingAttrDisc()
	{
		_DiscountID = 0;
		_DiscountType = string.Empty;
		_Comments = string.Empty;
		_IsNewEntry = false;
		_Attribute_id = 0;
		_ShopDiscountSharingListsAttr = new List<ShopDiscountSharingAttrDisc>();
		_ActivityLog = new ActivityLog();
	}
}
