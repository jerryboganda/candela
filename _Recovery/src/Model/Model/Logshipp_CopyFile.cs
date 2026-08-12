using System;
using System.Diagnostics;

namespace Model;

public class Logshipp_CopyFile
{
	private int _ID;

	private int _LogShippID;

	private bool _Createand_Restore;

	private string _CopyFileLocation;

	private int _CopyFile_Interval;

	private int _Interval_Measure;

	private DateTime _CopyFileStart_Date;

	private DateTime _CopyFileEnd_Date;

	private DateTime _CopyFileStart_Time;

	private DateTime _CopyFileEnd_Time;

	private bool _ISDBExist;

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

	public bool Createand_Restore
	{
		get
		{
			return _Createand_Restore;
		}
		set
		{
			_Createand_Restore = value;
		}
	}

	public string CopyFileLocation
	{
		get
		{
			return _CopyFileLocation;
		}
		set
		{
			_CopyFileLocation = value;
		}
	}

	public int CopyFile_Interval
	{
		get
		{
			return _CopyFile_Interval;
		}
		set
		{
			_CopyFile_Interval = value;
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

	public bool ISDBExist
	{
		get
		{
			return _ISDBExist;
		}
		set
		{
			_ISDBExist = value;
		}
	}

	public DateTime CopyFileStart_Date
	{
		get
		{
			return _CopyFileStart_Date;
		}
		set
		{
			_CopyFileStart_Date = value;
		}
	}

	public DateTime CopyFileEnd_Date
	{
		get
		{
			return _CopyFileEnd_Date;
		}
		set
		{
			_CopyFileEnd_Date = value;
		}
	}

	public DateTime CopyFileStart_Time
	{
		get
		{
			return _CopyFileStart_Time;
		}
		set
		{
			_CopyFileStart_Time = value;
		}
	}

	public DateTime CopyFileEnd_Time
	{
		get
		{
			return _CopyFileEnd_Time;
		}
		set
		{
			_CopyFileEnd_Time = value;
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
	public Logshipp_CopyFile()
	{
	}
}
