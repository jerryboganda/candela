using System.Diagnostics;

namespace Model;

public class MaxisCustomAttribute
{
	public string attribute_code
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string value
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public MaxisCustomAttribute()
	{
	}
}
