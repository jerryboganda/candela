using System;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class LogShipp_SecServer
{
	private int _ID;

	private int _LogShippID;

	private string _InstanceName;

	private string _ConnMode;

	private string _SQLUser;

	private string _SQLPass;

	private string _SecServerDB;

	private DateTime _CreatedON;

	private DateTime _UpdatedON;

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

	public int LogShippID
	{
		get
		{
			return _LogShippID;
		}
		set
		{
			_LogShippID = value;
		}
	}

	public string InstanceName
	{
		get
		{
			return _InstanceName;
		}
		set
		{
			_InstanceName = value;
		}
	}

	public string ConnMode
	{
		get
		{
			return _ConnMode;
		}
		set
		{
			_ConnMode = value;
		}
	}

	public int SQLUser
	{
		get
		{
			return Conversions.ToInteger(_SQLUser);
		}
		set
		{
			_SQLUser = Conversions.ToString(value);
		}
	}

	public int SQLPass
	{
		get
		{
			return Conversions.ToInteger(_SQLPass);
		}
		set
		{
			_SQLPass = Conversions.ToString(value);
		}
	}

	public string SecServerDB
	{
		get
		{
			return _SecServerDB;
		}
		set
		{
			_SecServerDB = value;
		}
	}

	public DateTime CreatedON
	{
		get
		{
			return _CreatedON;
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
			return _UpdatedON;
		}
		set
		{
			_UpdatedON = value;
		}
	}

	[DebuggerNonUserCode]
	public LogShipp_SecServer()
	{
	}
}
