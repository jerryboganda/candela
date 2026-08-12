using System;

namespace Model;

public class Department
{
	private int _DeptId;

	private string _DeptName;

	private string _DeptCode;

	private string _DeptType;

	private int _SortOrder;

	private double _MIVariance;

	private string _Comments;

	private bool _IsReadonly;

	private string _CompanyName;

	private string _ContactPerson;

	private string _MobileNo;

	private string _OfficeNo;

	private string _EmailId;

	private string _CompanyAddress;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

	private ActivityLog _ActivityLog;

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

	public int DeptId
	{
		get
		{
			return _DeptId;
		}
		set
		{
			_DeptId = value;
		}
	}

	public string DeptName
	{
		get
		{
			return _DeptName;
		}
		set
		{
			_DeptName = value;
		}
	}

	public string DeptCode
	{
		get
		{
			return _DeptCode;
		}
		set
		{
			_DeptCode = value;
		}
	}

	public string DeptType
	{
		get
		{
			return _DeptType;
		}
		set
		{
			_DeptType = value;
		}
	}

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
		}
	}

	public double MIVariance
	{
		get
		{
			return _MIVariance;
		}
		set
		{
			_MIVariance = value;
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

	public bool IsReadonly
	{
		get
		{
			return _IsReadonly;
		}
		set
		{
			_IsReadonly = value;
		}
	}

	public string CompanyName
	{
		get
		{
			return _CompanyName;
		}
		set
		{
			_CompanyName = value;
		}
	}

	public string ContactPerson
	{
		get
		{
			return _ContactPerson;
		}
		set
		{
			_ContactPerson = value;
		}
	}

	public string MobileNo
	{
		get
		{
			return _MobileNo;
		}
		set
		{
			_MobileNo = value;
		}
	}

	public string OfficeNo
	{
		get
		{
			return _OfficeNo;
		}
		set
		{
			_OfficeNo = value;
		}
	}

	public string EmailId
	{
		get
		{
			return _EmailId;
		}
		set
		{
			_EmailId = value;
		}
	}

	public string CompanyAddress
	{
		get
		{
			return _CompanyAddress;
		}
		set
		{
			_CompanyAddress = value;
		}
	}

	public int EnteredUserId
	{
		get
		{
			return _EnteredUserId;
		}
		set
		{
			_EnteredUserId = value;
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

	public int EditedUserId
	{
		get
		{
			return _EditedUserId;
		}
		set
		{
			_EditedUserId = value;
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

	public Department()
	{
		_DeptId = 0;
		_DeptName = string.Empty;
		_DeptCode = string.Empty;
		_DeptType = string.Empty;
		_SortOrder = 0;
		_MIVariance = 0.0;
		_Comments = string.Empty;
		_IsReadonly = false;
		_CompanyName = string.Empty;
		_ContactPerson = string.Empty;
		_MobileNo = string.Empty;
		_OfficeNo = string.Empty;
		_EmailId = string.Empty;
		_CompanyAddress = string.Empty;
		_EnteredUserId = 0;
		_EditedUserId = 0;
		_ActivityLog = new ActivityLog();
	}
}
