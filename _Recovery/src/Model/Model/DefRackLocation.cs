using System;

namespace Model;

[Serializable]
public class DefRackLocation
{
	private int _RackID;

	private string _LocationName;

	private int _ShopID;

	private int _EnteredBy;

	private int _EditedBy;

	private DateTime _EnteredDate;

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

	public string LocationName
	{
		get
		{
			return _LocationName;
		}
		set
		{
			_LocationName = value;
		}
	}

	public int RackID
	{
		get
		{
			return _RackID;
		}
		set
		{
			_RackID = value;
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

	public DefRackLocation()
	{
		_ActivityLog = new ActivityLog();
	}
}
