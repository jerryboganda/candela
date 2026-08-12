using System;

namespace Model;

[Serializable]
public class DefShopDepartments
{
	private int _ShopDepartmentID;

	private string _ShopDepartmentName;

	private string _ShopDepartmentCode;

	private Shop _Shop;

	private string _Discription;

	private bool _IsReadOnly;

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

	public int ShopDepartmentID
	{
		get
		{
			return _ShopDepartmentID;
		}
		set
		{
			_ShopDepartmentID = value;
		}
	}

	public string ShopDepartmentName
	{
		get
		{
			return _ShopDepartmentName;
		}
		set
		{
			_ShopDepartmentName = value;
		}
	}

	public string ShopDepartmentCode
	{
		get
		{
			return _ShopDepartmentCode;
		}
		set
		{
			_ShopDepartmentCode = value;
		}
	}

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public string Discription
	{
		get
		{
			return _Discription;
		}
		set
		{
			_Discription = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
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

	public DefShopDepartments()
	{
		_ShopDepartmentName = string.Empty;
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
	}
}
