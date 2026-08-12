using System;

namespace Model;

public class Size
{
	private int _SizeID;

	private int _LineItemID;

	private string _SizeName;

	private string _SizeCode;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private bool _Inactive;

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

	public int SizeID
	{
		get
		{
			return _SizeID;
		}
		set
		{
			_SizeID = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public string SizeName
	{
		get
		{
			return _SizeName;
		}
		set
		{
			_SizeName = value;
		}
	}

	public string SizeCode
	{
		get
		{
			return _SizeCode;
		}
		set
		{
			_SizeCode = value;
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

	public bool Inactive
	{
		get
		{
			return _Inactive;
		}
		set
		{
			_Inactive = value;
		}
	}

	public Size()
	{
		_ActivityLog = new ActivityLog();
	}
}
