using System;

namespace Model;

[Serializable]
public class ShopGroup
{
	private int _ShopGroupID;

	private string _ShopGroupName;

	private string _ShopGroupCode;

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

	public int ShopGroupID
	{
		get
		{
			return _ShopGroupID;
		}
		set
		{
			_ShopGroupID = value;
		}
	}

	public string ShopGroupName
	{
		get
		{
			return _ShopGroupName;
		}
		set
		{
			_ShopGroupName = value;
		}
	}

	public string ShopGroupCode
	{
		get
		{
			return _ShopGroupCode;
		}
		set
		{
			_ShopGroupCode = value;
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

	public ShopGroup()
	{
		_ShopGroupName = string.Empty;
		_ShopGroupCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
