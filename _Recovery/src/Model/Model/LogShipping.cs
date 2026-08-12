using System;
using System.Diagnostics;

namespace Model;

public class LogShipping
{
	private int _ID;

	private string _Name;

	private bool _Enabled;

	private string _DBName;

	private bool _IsReplicated;

	private bool _IsPublisher;

	private string _Comments;

	private string _PrimaryServerName;

	private DateTime? _CreatedON;

	private DateTime? _UpdatedON;

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return _Enabled;
		}
		set
		{
			_Enabled = value;
		}
	}

	public string DBName
	{
		get
		{
			return _DBName;
		}
		set
		{
			_DBName = value;
		}
	}

	public bool IsPublisher
	{
		get
		{
			return _IsPublisher;
		}
		set
		{
			_IsPublisher = value;
		}
	}

	public bool IsReplicated
	{
		get
		{
			return _IsReplicated;
		}
		set
		{
			_IsReplicated = value;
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

	public string PrimaryServerName
	{
		get
		{
			return _PrimaryServerName;
		}
		set
		{
			_PrimaryServerName = value;
		}
	}

	public DateTime CreatedON
	{
		get
		{
			return (DateTime)_CreatedON;
		}
		set
		{
			_CreatedON = value;
		}
	}

	public DateTime UpdatedON
	{
		get
		{
			return (DateTime)_UpdatedON;
		}
		set
		{
			_UpdatedON = value;
		}
	}

	[DebuggerNonUserCode]
	public LogShipping()
	{
	}
}
