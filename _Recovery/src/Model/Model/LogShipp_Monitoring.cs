using System;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class LogShipp_Monitoring
{
	private int _ID;

	private int _LogShippID;

	private string _InstanceName;

	private string _SQLUser;

	private string _SQLPass;

	private DateTime _CreatedON;

	private DateTime _UpdatedON;

	private int _ConnectMode;

	public int Id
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

	public string SQLUser
	{
		get
		{
			return _SQLUser;
		}
		set
		{
			_SQLUser = value;
		}
	}

	public string SQLPass
	{
		get
		{
			return _SQLPass;
		}
		set
		{
			_SQLPass = value;
		}
	}

	public string ConnectMode
	{
		get
		{
			return Conversions.ToString(_ConnectMode);
		}
		set
		{
			_ConnectMode = Conversions.ToInteger(value);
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
	public LogShipp_Monitoring()
	{
	}
}
