using System;

namespace Model;

[Serializable]
public class Patient
{
	private int _PatientID;

	private string _PatientFirstName;

	private string _PatientLastName;

	private int _CustomerID;

	private string _Mobile1;

	private string _Mobile2;

	private string _Description;

	private int _CustomerShopID;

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

	public int PatientID
	{
		get
		{
			return _PatientID;
		}
		set
		{
			_PatientID = value;
		}
	}

	public int CustomerShopID
	{
		get
		{
			return _CustomerShopID;
		}
		set
		{
			_CustomerShopID = value;
		}
	}

	public string PatientFirstName
	{
		get
		{
			return _PatientFirstName;
		}
		set
		{
			_PatientFirstName = value;
		}
	}

	public string PatientLastName
	{
		get
		{
			return _PatientLastName;
		}
		set
		{
			_PatientLastName = value;
		}
	}

	public int CustomerID
	{
		get
		{
			return _CustomerID;
		}
		set
		{
			_CustomerID = value;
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

	public Patient()
	{
		_PatientID = 0;
		_PatientFirstName = string.Empty;
		_PatientLastName = string.Empty;
		_CustomerID = 0;
		_Mobile1 = string.Empty;
		_Mobile2 = string.Empty;
		_Description = string.Empty;
		_CustomerShopID = 0;
		_ActivityLog = new ActivityLog();
	}
}
