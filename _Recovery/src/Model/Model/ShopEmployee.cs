using System;

namespace Model;

[Serializable]
public class ShopEmployee
{
	private Shop _Shop;

	private int _ShopEmployeeID;

	private int _AttachedUser;

	private string _EmployeeCode;

	private string _EmployeeName;

	private EmployeeType _EmployeeType;

	private long _EmployeeSalary;

	private string _EmployeePhone;

	private string _EmployeeEmail;

	private string _EmployeeRegistrationNumber;

	private DateTime _EmployeeStartDate;

	private DateTime _EmployeeEndDate;

	private bool _IsSalesPerson;

	private double _SPCommission;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public int AttachedUser
	{
		get
		{
			return _AttachedUser;
		}
		set
		{
			_AttachedUser = value;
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

	public int ShopEmployeeID
	{
		get
		{
			return _ShopEmployeeID;
		}
		set
		{
			_ShopEmployeeID = value;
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

	public string EmployeeCode
	{
		get
		{
			return _EmployeeCode;
		}
		set
		{
			_EmployeeCode = value;
		}
	}

	public string EmployeeName
	{
		get
		{
			return _EmployeeName;
		}
		set
		{
			_EmployeeName = value;
		}
	}

	public EmployeeType EmployeeType
	{
		get
		{
			return _EmployeeType;
		}
		set
		{
			_EmployeeType = value;
		}
	}

	public long EmployeeSalary
	{
		get
		{
			return _EmployeeSalary;
		}
		set
		{
			_EmployeeSalary = value;
		}
	}

	public double SPCommission
	{
		get
		{
			return _SPCommission;
		}
		set
		{
			_SPCommission = value;
		}
	}

	public string EmployeePhone
	{
		get
		{
			return _EmployeePhone;
		}
		set
		{
			_EmployeePhone = value;
		}
	}

	public string EmployeeEmail
	{
		get
		{
			return _EmployeeEmail;
		}
		set
		{
			_EmployeeEmail = value;
		}
	}

	public string EmployeeRegistrationNumber
	{
		get
		{
			return _EmployeeRegistrationNumber;
		}
		set
		{
			_EmployeeRegistrationNumber = value;
		}
	}

	public DateTime EmployeeStartDate
	{
		get
		{
			return _EmployeeStartDate;
		}
		set
		{
			_EmployeeStartDate = value;
		}
	}

	public DateTime EmployeeEndDate
	{
		get
		{
			return _EmployeeEndDate;
		}
		set
		{
			_EmployeeEndDate = value;
		}
	}

	public bool IsSalesPerson
	{
		get
		{
			return _IsSalesPerson;
		}
		set
		{
			_IsSalesPerson = value;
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

	public ShopEmployee()
	{
		_EmployeeCode = string.Empty;
		_EmployeeName = string.Empty;
		_EmployeeSalary = 0L;
		_EmployeePhone = string.Empty;
		_EmployeeEmail = string.Empty;
		_EmployeeRegistrationNumber = string.Empty;
		_EmployeeStartDate = DateTime.MinValue;
		_EmployeeEndDate = DateTime.MinValue;
		_IsSalesPerson = false;
		_ActivityLog = new ActivityLog();
		_EmployeeType = new EmployeeType();
		_Shop = new Shop();
	}
}
