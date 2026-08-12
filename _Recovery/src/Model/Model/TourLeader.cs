using System;
using System.Diagnostics;

namespace Model;

public class TourLeader
{
	private int _ID;

	private int _ParentCompany;

	private string _Code;

	private string _Name;

	private string _License;

	private string _Address;

	private int _Commissionid;

	private string _Phone;

	private bool _IsFreelance;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

	private ActivityLog _ActivityLog;

	private int _FreelanceCommissionid;

	private string _IDNumber;

	public string Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
		}
	}

	public string IDNumber
	{
		get
		{
			return _IDNumber;
		}
		set
		{
			_IDNumber = value;
		}
	}

	public int FreelanceCommission
	{
		get
		{
			return _FreelanceCommissionid;
		}
		set
		{
			_FreelanceCommissionid = value;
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

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public int ParentCompany
	{
		get
		{
			return _ParentCompany;
		}
		set
		{
			_ParentCompany = value;
		}
	}

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public string License
	{
		get
		{
			return _License;
		}
		set
		{
			_License = value;
		}
	}

	public int Commission
	{
		get
		{
			return _Commissionid;
		}
		set
		{
			_Commissionid = value;
		}
	}

	public string Phone
	{
		get
		{
			return _Phone;
		}
		set
		{
			_Phone = value;
		}
	}

	public bool IsFreelance
	{
		get
		{
			return _IsFreelance;
		}
		set
		{
			_IsFreelance = value;
		}
	}

	[DebuggerNonUserCode]
	public TourLeader()
	{
	}
}
