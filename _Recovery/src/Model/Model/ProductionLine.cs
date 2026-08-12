using System;

namespace Model;

public class ProductionLine
{
	private int _ProductionLineID;

	private string _ProductionLineName;

	private string _ProductionLineCode;

	private int _SortOrder;

	private string _Comments;

	private int _EnteredUserID;

	private DateTime _EnteredDate;

	private int _EditedUserID;

	private DateTime _EditedDate;

	private bool _IsReadOnly;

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

	public int ProductionLineID
	{
		get
		{
			return _ProductionLineID;
		}
		set
		{
			_ProductionLineID = value;
		}
	}

	public string ProductionLineName
	{
		get
		{
			return _ProductionLineName;
		}
		set
		{
			_ProductionLineName = value;
		}
	}

	public string ProductionLineCode
	{
		get
		{
			return _ProductionLineCode;
		}
		set
		{
			_ProductionLineCode = value;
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

	public int EnteredUserID
	{
		get
		{
			return _EnteredUserID;
		}
		set
		{
			_EnteredUserID = value;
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

	public int EditedUserID
	{
		get
		{
			return _EditedUserID;
		}
		set
		{
			_EditedUserID = value;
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

	public ProductionLine()
	{
		_ProductionLineName = string.Empty;
		_ProductionLineCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
