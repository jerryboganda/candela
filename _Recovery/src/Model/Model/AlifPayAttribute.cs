using System.Diagnostics;

namespace Model;

public class AlifPayAttribute
{
	public string items
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public AlifPayAttribute()
	{
	}
}
