using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class AdditionalAttributes
{
	private int _AttributeID;

	private string _AttributeName;

	private string _AttributeCaption;

	private ActivityLog _ActivityLog;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public string AttributeName
	{
		get
		{
			return _AttributeName;
		}
		set
		{
			_AttributeName = value;
		}
	}

	public string AttributeCaption
	{
		get
		{
			return _AttributeCaption;
		}
		set
		{
			_AttributeCaption = value;
		}
	}

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public AdditionalAttributes()
	{
		_AttributeName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_AttributeCaption = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
