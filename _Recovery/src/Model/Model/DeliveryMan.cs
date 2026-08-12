using System;

namespace Model;

public class DeliveryMan
{
	private ActivityLog _ActivityLog;

	private int _DeliveryManID;

	private string _FirstName;

	private string _LastName;

	private string _Mobile1;

	private string _Mobile2;

	private string _Description;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

	private int _ShopID;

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

	public int DeliveryManID
	{
		get
		{
			return _DeliveryManID;
		}
		set
		{
			_DeliveryManID = value;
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

	public DeliveryMan()
	{
		_ActivityLog = new ActivityLog();
	}
}
