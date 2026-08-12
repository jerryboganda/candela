using System;

namespace Model;

[Serializable]
public class PurchaseType
{
	private int _PurchaseTypeID;

	private string _PurchaseTypeName;

	private string _PurchaseTypeCode;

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

	public int PurchaseTypeID
	{
		get
		{
			return _PurchaseTypeID;
		}
		set
		{
			_PurchaseTypeID = value;
		}
	}

	public string PurchaseTypeName
	{
		get
		{
			return _PurchaseTypeName;
		}
		set
		{
			_PurchaseTypeName = value;
		}
	}

	public string PurchaseTypeCode
	{
		get
		{
			return _PurchaseTypeCode;
		}
		set
		{
			_PurchaseTypeCode = value;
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

	public PurchaseType()
	{
		_PurchaseTypeName = string.Empty;
		_PurchaseTypeCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
