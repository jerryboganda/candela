using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class EConnectReturn
{
	private string _ReturnType;

	private string _ReturnReason;

	public string ReturnType
	{
		get
		{
			return _ReturnType;
		}
		set
		{
			_ReturnType = value;
		}
	}

	public string ReturnReason
	{
		get
		{
			return _ReturnReason;
		}
		set
		{
			_ReturnReason = value;
		}
	}

	[DebuggerNonUserCode]
	public EConnectReturn()
	{
	}
}
