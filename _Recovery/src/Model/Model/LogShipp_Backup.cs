using System;
using System.Diagnostics;

namespace Model;

public class LogShipp_Backup
{
	private int _ID;

	private int _LogShippID;

	private string _BackupLocation;

	private int _Backup_Interval;

	private int _Interval_Measure;

	private DateTime _BackupStart_Date;

	private DateTime _BackupEnd_Date;

	private DateTime _BackupStart_Time;

	private DateTime _BackupEnd_Time;

	private string _AlertMsg_Failure;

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

	public string BackupLocation
	{
		get
		{
			return _BackupLocation;
		}
		set
		{
			_BackupLocation = value;
		}
	}

	public int Backup_Interval
	{
		get
		{
			return _Backup_Interval;
		}
		set
		{
			_Backup_Interval = value;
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

	public DateTime BackupStart_Date
	{
		get
		{
			return _BackupStart_Date;
		}
		set
		{
			_BackupStart_Date = value;
		}
	}

	public DateTime BackupEnd_Date
	{
		get
		{
			return _BackupEnd_Date;
		}
		set
		{
			_BackupEnd_Date = value;
		}
	}

	public DateTime BackupStart_Time
	{
		get
		{
			return _BackupStart_Time;
		}
		set
		{
			_BackupStart_Time = value;
		}
	}

	public DateTime BackupEnd_Time
	{
		get
		{
			return _BackupEnd_Time;
		}
		set
		{
			_BackupEnd_Time = value;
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
	public LogShipp_Backup()
	{
	}
}
