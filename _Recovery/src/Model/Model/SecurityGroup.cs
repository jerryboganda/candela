using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class SecurityGroup
{
	private int _groupID;

	private string _groupName;

	private int _groupType;

	private string _groupComments;

	private bool _isSelectedShop;

	private double _SaleReturnLimit;

	private ActivityLog _ActivityLog;

	private int _DataViewLimitation;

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

	public int GroupID
	{
		get
		{
			return _groupID;
		}
		set
		{
			_groupID = value;
		}
	}

	public string GroupName
	{
		get
		{
			return _groupName;
		}
		set
		{
			_groupName = value;
		}
	}

	public int GroupType
	{
		get
		{
			return _groupType;
		}
		set
		{
			_groupType = value;
		}
	}

	public string GroupComments
	{
		get
		{
			return _groupComments;
		}
		set
		{
			_groupComments = value;
		}
	}

	public bool IsSelectedShop
	{
		get
		{
			return _isSelectedShop;
		}
		set
		{
			_isSelectedShop = value;
		}
	}

	public double SaleReturnLimit
	{
		get
		{
			return _SaleReturnLimit;
		}
		set
		{
			_SaleReturnLimit = value;
		}
	}

	public int DataViewLimitation
	{
		get
		{
			return _DataViewLimitation;
		}
		set
		{
			_DataViewLimitation = value;
		}
	}

	[DebuggerNonUserCode]
	public SecurityGroup()
	{
	}
}
