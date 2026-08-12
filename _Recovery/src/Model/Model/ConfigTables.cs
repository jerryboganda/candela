using System.Diagnostics;

namespace Model;

public class ConfigTables
{
	private int _TableId;

	private int _TableGroupId;

	private string _TableCode;

	private string _TableName;

	private bool _IsActive;

	private int _SortOrder;

	private int _NoOfPersons;

	public int TableId
	{
		get
		{
			return _TableId;
		}
		set
		{
			_TableId = value;
		}
	}

	public int TableGroupId
	{
		get
		{
			return _TableGroupId;
		}
		set
		{
			_TableGroupId = value;
		}
	}

	public string TableCode
	{
		get
		{
			return _TableCode;
		}
		set
		{
			_TableCode = value;
		}
	}

	public string TableName
	{
		get
		{
			return _TableName;
		}
		set
		{
			_TableName = value;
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

	public int NoOfPersons
	{
		get
		{
			return _NoOfPersons;
		}
		set
		{
			_NoOfPersons = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigTables()
	{
	}
}
