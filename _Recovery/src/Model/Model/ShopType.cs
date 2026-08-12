using System;

namespace Model;

[Serializable]
public class ShopType
{
	private int _ShopTypeID;

	private string _ShopTypeName;

	private string _ShopTypeCode;

	private int _SortOrder;

	private string _Comments;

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

	public int ShopTypeID
	{
		get
		{
			return _ShopTypeID;
		}
		set
		{
			_ShopTypeID = value;
		}
	}

	public string ShopTypeName
	{
		get
		{
			return _ShopTypeName;
		}
		set
		{
			_ShopTypeName = value;
		}
	}

	public string ShopTypeCode
	{
		get
		{
			return _ShopTypeCode;
		}
		set
		{
			_ShopTypeCode = value;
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

	public ShopType()
	{
		_ShopTypeName = string.Empty;
		_ShopTypeCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
