using System.Diagnostics;

namespace Model;

public class LanguageTranslater
{
	private string _FormName;

	private int _ControlID;

	private string _Form_Label;

	private string _ControlType;

	private string _ControlName;

	private string _Engl_US;

	private string _Urdu_PK;

	private string _Arabic_UAE;

	private ActivityLog _ActivityLog;

	private string _Swedish;

	private string _Other;

	public string Swedish
	{
		get
		{
			return _Swedish;
		}
		set
		{
			_Swedish = value;
		}
	}

	public string Other
	{
		get
		{
			return _Other;
		}
		set
		{
			_Other = value;
		}
	}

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

	public string FormName
	{
		get
		{
			return _FormName;
		}
		set
		{
			_FormName = value;
		}
	}

	public string ControlType
	{
		get
		{
			return _ControlType;
		}
		set
		{
			_ControlType = value;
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

	public string Engl_US
	{
		get
		{
			return _Engl_US;
		}
		set
		{
			_Engl_US = value;
		}
	}

	public string Urdu_PK
	{
		get
		{
			return _Urdu_PK;
		}
		set
		{
			_Urdu_PK = value;
		}
	}

	public string Arabic_UAE
	{
		get
		{
			return _Arabic_UAE;
		}
		set
		{
			_Arabic_UAE = value;
		}
	}

	[DebuggerNonUserCode]
	public LanguageTranslater()
	{
	}
}
