using System;

namespace Model;

[Serializable]
public class ManufacturedBy
{
	private int _ManufacturedByID;

	private string _ManufacturedByName;

	private string _ManufacturedByCode;

	private int _SortOrder;

	private string _Comments;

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

	public int ManufacturedByID
	{
		get
		{
			return _ManufacturedByID;
		}
		set
		{
			_ManufacturedByID = value;
		}
	}

	public string ManufacturedByName
	{
		get
		{
			return _ManufacturedByName;
		}
		set
		{
			_ManufacturedByName = value;
		}
	}

	public string ManufacturedByCode
	{
		get
		{
			return _ManufacturedByCode;
		}
		set
		{
			_ManufacturedByCode = value;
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

	public ManufacturedBy()
	{
		_ManufacturedByName = string.Empty;
		_ManufacturedByCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
