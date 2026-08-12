using System;
using System.Diagnostics;

namespace Model;

public class LogShipp_Restore
{
	private int _ID;

	private int _LogShippID;

	private string _RestoreLocation;

	private int _Restore_Interval;

	private int _Interval_Measure;

	private DateTime _RestoreStart_Date;

	private DateTime _RestoreEnd_Date;

	private DateTime _RestoreStart_Time;

	private DateTime _RestoreEnd_Time;

	private string _AlertMsg_Failure;

	private DateTime _CreatedON;

	private DateTime _UpdatedON;

	private bool _Restore_OnceDaily;

	private DateTime _Restore_Daily_On;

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

	public string RestoreLocation
	{
		get
		{
			return _RestoreLocation;
		}
		set
		{
			_RestoreLocation = value;
		}
	}

	public int Restore_Interval
	{
		get
		{
			return _Restore_Interval;
		}
		set
		{
			_Restore_Interval = value;
		}
	}

	public int Interval_Measure
	{
		get
		{
			return _Interval_Measure;
		}
		set
		{
			_Interval_Measure = value;
		}
	}

	public DateTime RestoreStart_Date
	{
		get
		{
			return _RestoreStart_Date;
		}
		set
		{
			_RestoreStart_Date = value;
		}
	}

	public DateTime RestoreEnd_Date
	{
		get
		{
			return _RestoreEnd_Date;
		}
		set
		{
			_RestoreEnd_Date = value;
		}
	}

	public DateTime RestoreStart_Time
	{
		get
		{
			return _RestoreStart_Time;
		}
		set
		{
			_RestoreStart_Time = value;
		}
	}

	public DateTime RestoreEnd_Time
	{
		get
		{
			return _RestoreEnd_Time;
		}
		set
		{
			_RestoreEnd_Time = value;
		}
	}

	public string AlertMsg_Failure
	{
		get
		{
			return _AlertMsg_Failure;
		}
		set
		{
			_AlertMsg_Failure = value;
		}
	}

	public bool Restore_OnceDaily
	{
		get
		{
			return _Restore_OnceDaily;
		}
		set
		{
			_Restore_OnceDaily = value;
		}
	}

	public DateTime Restore_Daily_On
	{
		get
		{
			return _Restore_Daily_On;
		}
		set
		{
			_Restore_Daily_On = value;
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
	public LogShipp_Restore()
	{
	}
}
