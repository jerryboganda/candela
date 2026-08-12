using System;

namespace Model;

[Serializable]
public class BuyingPurpose
{
	private int _BuyingPurposeId;

	private string _BuyingPurposeCode;

	private int _SortOrder;

	private string _Description;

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

	public int BuyingPurposeId
	{
		get
		{
			return _BuyingPurposeId;
		}
		set
		{
			_BuyingPurposeId = value;
		}
	}

	public string BuyingPurposeCode
	{
		get
		{
			return _BuyingPurposeCode;
		}
		set
		{
			_BuyingPurposeCode = value;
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

	public BuyingPurpose()
	{
		_BuyingPurposeCode = string.Empty;
		_Description = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
