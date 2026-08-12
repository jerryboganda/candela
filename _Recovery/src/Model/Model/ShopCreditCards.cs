using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class ShopCreditCards
{
	private int _ShopCreditCardID;

	private int _DiscountMaxLimit;

	private int _DiscountPercentage;

	private Shop _shop;

	private CreditCard _CreditCard;

	private ActivityLog _ActivityLog;

	private double _ShopCreditCardCommission;

	private string _Comments;

	private int _GLID;

	private List<ShopCreditCards> _ShopCreditCardLists;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public int ShopCreditCardID
	{
		get
		{
			return _ShopCreditCardID;
		}
		set
		{
			_ShopCreditCardID = value;
		}
	}

	public double ShopCreditCardCommission
	{
		get
		{
			return _ShopCreditCardCommission;
		}
		set
		{
			_ShopCreditCardCommission = value;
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

	public CreditCard CreditCard
	{
		get
		{
			return _CreditCard;
		}
		set
		{
			_CreditCard = value;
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

	public int DiscountMaxLimit
	{
		get
		{
			return _DiscountMaxLimit;
		}
		set
		{
			_DiscountMaxLimit = value;
		}
	}

	public int DiscountPercentage
	{
		get
		{
			return _DiscountPercentage;
		}
		set
		{
			_DiscountPercentage = value;
		}
	}

	public int GLID
	{
		get
		{
			return _GLID;
		}
		set
		{
			_GLID = value;
		}
	}

	public List<ShopCreditCards> ShopCreditCardList
	{
		get
		{
			return _ShopCreditCardLists;
		}
		set
		{
			_ShopCreditCardLists = value;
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

	public ShopCreditCards()
	{
		_Comments = string.Empty;
		_ShopCreditCardLists = new List<ShopCreditCards>();
		_ActivityLog = new ActivityLog();
	}
}
