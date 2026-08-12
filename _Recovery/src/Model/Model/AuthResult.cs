using System.Diagnostics;

namespace Model;

public class AuthResult
{
	public string access
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string refresh
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public AuthResult()
	{
	}
}
