using System.Diagnostics;

namespace Model;

public class SecurityGroupRights
{
	private int _RightID;

	private int _ControlID;

	private SecurityGroup _GroupInfo;

	private SecurityForm _FormInfo;

	private bool _IsSelected;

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

	public bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			_IsSelected = value;
		}
	}

	public SecurityForm FormInfo
	{
		get
		{
			return _FormInfo;
		}
		set
		{
			_FormInfo = value;
		}
	}

	public SecurityGroup GroupInfo
	{
		get
		{
			return _GroupInfo;
		}
		set
		{
			_GroupInfo = value;
		}
	}

	public int ControlID
	{
		get
		{
			return _ControlID;
		}
		set
		{
			_ControlID = value;
		}
	}

	public int RightID
	{
		get
		{
			return _RightID;
		}
		set
		{
			_RightID = value;
		}
	}

	[DebuggerNonUserCode]
	public SecurityGroupRights()
	{
	}
}
