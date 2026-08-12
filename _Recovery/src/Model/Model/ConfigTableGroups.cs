using System.Diagnostics;

namespace Model;

public class ConfigTableGroups
{
	private int _GroupId;

	private string _GroupName;

	private string _GroupCode;

	private bool _IsActive;

	private int _SortOrder;

	public int GroupId
	{
		get
		{
			return _GroupId;
		}
		set
		{
			_GroupId = value;
		}
	}

	public string GroupName
	{
		get
		{
			return _GroupName;
		}
		set
		{
			_GroupName = value;
		}
	}

	public string GroupCode
	{
		get
		{
			return _GroupCode;
		}
		set
		{
			_GroupCode = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return _IsActive;
		}
		set
		{
			_IsActive = value;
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

	[DebuggerNonUserCode]
	public ConfigTableGroups()
	{
	}
}
