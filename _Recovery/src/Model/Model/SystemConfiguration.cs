using System.Collections;

namespace Model;

public class SystemConfiguration
{
	private string _ConfigName;

	private string _ConfigValue;

	private string _SavedIn;

	private ArrayList _SelectedRecord;

	private byte _arrImage;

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

	public string Config_Name
	{
		get
		{
			return _ConfigName;
		}
		set
		{
			_ConfigName = value;
		}
	}

	public string Config_Value
	{
		get
		{
			return _ConfigValue;
		}
		set
		{
			_ConfigValue = value;
		}
	}

	public string Saved_In
	{
		get
		{
			return _SavedIn;
		}
		set
		{
			_SavedIn = value;
		}
	}

	public byte arr_Image
	{
		get
		{
			return _arrImage;
		}
		set
		{
			_arrImage = value;
		}
	}

	public ArrayList SELECTEDRECORD_ARRAYLIST
	{
		get
		{
			return _SelectedRecord;
		}
		set
		{
			_SelectedRecord = value;
		}
	}

	public SystemConfiguration()
	{
		_ActivityLog = new ActivityLog();
	}
}
