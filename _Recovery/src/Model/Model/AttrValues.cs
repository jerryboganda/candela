using System;

namespace Model;

[Serializable]
public class AttrValues
{
	private int _AttributeID;

	private int _AttributeValueID;

	private string _AttributeValue;

	private int _SortOrder;

	private bool _IsReadOnly;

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

	public int AttributeID
	{
		get
		{
			return _AttributeID;
		}
		set
		{
			_AttributeID = value;
		}
	}

	public int AttributeValueID
	{
		get
		{
			return _AttributeValueID;
		}
		set
		{
			_AttributeValueID = value;
		}
	}

	public string AttributeValue
	{
		get
		{
			return _AttributeValue;
		}
		set
		{
			_AttributeValue = value;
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

	public AttrValues()
	{
		_ActivityLog = new ActivityLog();
	}
}
