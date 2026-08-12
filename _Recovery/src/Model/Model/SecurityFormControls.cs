using System.Diagnostics;

namespace Model;

public class SecurityFormControls
{
	private int _ControlID;

	private string _ControlName;

	private string _ControlCaption;

	private SecurityForm _FormInfo;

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

	public string ControlName
	{
		get
		{
			return _ControlName;
		}
		set
		{
			_ControlName = value;
		}
	}

	public string ControlCaption
	{
		get
		{
			return _ControlCaption;
		}
		set
		{
			_ControlCaption = value;
		}
	}

	public SecurityForm FromInfo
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

	[DebuggerNonUserCode]
	public SecurityFormControls()
	{
	}
}
