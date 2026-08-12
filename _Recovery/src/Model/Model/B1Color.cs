using System.Diagnostics;

namespace Model;

public class B1Color
{
	private string _LineItemCode;

	private string _ColorName;

	private string _ColorCode;

	public string LineItemCode
	{
		get
		{
			return _LineItemCode;
		}
		set
		{
			_LineItemCode = value;
		}
	}

	public string ColorName
	{
		get
		{
			return _ColorName;
		}
		set
		{
			_ColorName = value;
		}
	}

	public string ColorCode
	{
		get
		{
			return _ColorCode;
		}
		set
		{
			_ColorCode = value;
		}
	}

	[DebuggerNonUserCode]
	public B1Color()
	{
	}
}
