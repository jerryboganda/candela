using System.Diagnostics;

namespace Model;

public class SecurityControlRight
{
	private int _rightID;

	private SecurityUser _userInfo;

	private SecurityFormControls _formControlInfo;

	public int RightID
	{
		get
		{
			return _rightID;
		}
		set
		{
			_rightID = value;
		}
	}

	public SecurityUser UserInfo
	{
		get
		{
			return _userInfo;
		}
		set
		{
			_userInfo = value;
		}
	}

	public SecurityFormControls FormControlInfo
	{
		get
		{
			return _formControlInfo;
		}
		set
		{
			_formControlInfo = value;
		}
	}

	[DebuggerNonUserCode]
	public SecurityControlRight()
	{
	}
}
