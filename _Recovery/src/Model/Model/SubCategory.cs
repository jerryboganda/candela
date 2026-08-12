using System;

namespace Model;

public class SubCategory
{
	private int _Defect_ID;

	private int _Line_item_ID;

	private string _Field_Name;

	private string _Field_Code;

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

	public int Defect_Id
	{
		get
		{
			return _Defect_ID;
		}
		set
		{
			_Defect_ID = value;
		}
	}

	public int Line_item_Id
	{
		get
		{
			return _Line_item_ID;
		}
		set
		{
			_Line_item_ID = value;
		}
	}

	public string Field_Name
	{
		get
		{
			return _Field_Name;
		}
		set
		{
			_Field_Name = value;
		}
	}

	public string Field_Code
	{
		get
		{
			return _Field_Code;
		}
		set
		{
			_Field_Code = value;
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

	public SubCategory()
	{
		_ActivityLog = new ActivityLog();
	}
}
