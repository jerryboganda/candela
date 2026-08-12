using System.Diagnostics;

namespace Model;

public class GLAccount
{
	private int _ID;

	private string _Code;

	private string _Title;

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
		}
	}

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	[DebuggerNonUserCode]
	public GLAccount()
	{
	}
}
