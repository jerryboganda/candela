using System.Collections;

namespace Model;

public class ProductionConfiguration
{
	private string _ConfigName;

	private string _ConfigValue;

	private ArrayList _SelectedRecord;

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

	public ProductionConfiguration()
	{
		_ConfigName = string.Empty;
		_ConfigValue = string.Empty;
		_ActivityLog = new ActivityLog();
		_ActivityLog = new ActivityLog();
	}
}
