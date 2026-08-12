using System;

namespace Model;

public class Doctors
{
	private ActivityLog _ActivityLog;

	private int _DoctorID;

	private string _Salutation;

	private string _FirstName;

	private string _LastName;

	private string _Specialization;

	private string _Education;

	private string _Mobile1;

	private string _Mobile2;

	private string _Landline;

	private string _Description;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = ActivityLog;
		}
	}

	public int DoctorID
	{
		get
		{
			return _DoctorID;
		}
		set
		{
			_DoctorID = value;
		}
	}

	public string Salutation
	{
		get
		{
			return _Salutation;
		}
		set
		{
			_Salutation = value;
		}
	}

	public string FirstName
	{
		get
		{
			return _FirstName;
		}
		set
		{
			_FirstName = value;
		}
	}

	public string LastName
	{
		get
		{
			return _LastName;
		}
		set
		{
			_LastName = value;
		}
	}

	public string Specialization
	{
		get
		{
			return _Specialization;
		}
		set
		{
			_Specialization = value;
		}
	}

	public string Education
	{
		get
		{
			return _Education;
		}
		set
		{
			_Education = value;
		}
	}

	public string Mobile1
	{
		get
		{
			return _Mobile1;
		}
		set
		{
			_Mobile1 = value;
		}
	}

	public string Mobile2
	{
		get
		{
			return _Mobile2;
		}
		set
		{
			_Mobile2 = value;
		}
	}

	public string Landline
	{
		get
		{
			return _Landline;
		}
		set
		{
			_Landline = value;
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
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

	public Doctors()
	{
		_ActivityLog = new ActivityLog();
	}
}
