using System.Collections;
using System.Diagnostics;

namespace Model;

public class DashboardConfiguration
{
	private string _ConfigName;

	private string _ConfigValue;

	private ArrayList _SelectedRecord;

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

	[DebuggerNonUserCode]
	public DashboardConfiguration()
	{
	}
}
