using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class CustomerOrderConfiguration
{
	private int _LabelID;

	private string _LabelName;

	private int _SortOrder;

	private bool _IsReadOnly;

	private string _LabelGroup;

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

	public int LabelID
	{
		get
		{
			return _LabelID;
		}
		set
		{
			_LabelID = value;
		}
	}

	public string LabelName
	{
		get
		{
			return _LabelName;
		}
		set
		{
			_LabelName = value;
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

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
		}
	}

	public string LabelGroup
	{
		get
		{
			return _LabelGroup;
		}
		set
		{
			_LabelGroup = value;
		}
	}

	public CustomerOrderConfiguration()
	{
		_LabelName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_LabelGroup = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_ActivityLog = new ActivityLog();
	}
}
