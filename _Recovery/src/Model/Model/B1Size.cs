using System.Diagnostics;

namespace Model;

public class B1Size
{
	private string _LineItemCode;

	private string _SizeName;

	private string _SizeCode;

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

	public string SizeName
	{
		get
		{
			return _SizeName;
		}
		set
		{
			_SizeName = value;
		}
	}

	public string SizeCode
	{
		get
		{
			return _SizeCode;
		}
		set
		{
			_SizeCode = value;
		}
	}

	[DebuggerNonUserCode]
	public B1Size()
	{
	}
}
