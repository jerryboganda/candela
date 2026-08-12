using System;
using System.Collections.Generic;

namespace Model;

[Serializable]
public class ShopAccounts
{
	private int _ShopBABID;

	private Shop _shop;

	private AccountHead _AccountHead;

	private ActivityLog _ActivityLog;

	private string _Comments;

	private List<ShopAccounts> _ShopAccountList;

	private bool _Inactive;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public bool InActive
	{
		get
		{
			return _Inactive;
		}
		set
		{
			_Inactive = value;
		}
	}

	public int ShopBABID
	{
		get
		{
			return _ShopBABID;
		}
		set
		{
			_ShopBABID = value;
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

	public AccountHead AccountHead
	{
		get
		{
			return _AccountHead;
		}
		set
		{
			_AccountHead = value;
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

	public List<ShopAccounts> ShopAccountList
	{
		get
		{
			return _ShopAccountList;
		}
		set
		{
			_ShopAccountList = value;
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

	public ShopAccounts()
	{
		_Comments = string.Empty;
		_Inactive = false;
		_ShopAccountList = new List<ShopAccounts>();
		_ActivityLog = new ActivityLog();
	}
}
