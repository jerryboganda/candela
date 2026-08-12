using System.Diagnostics;

namespace Candela;

public class OnlineProductAttributeMapping
{
	public string OnlineStoreAttribute
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string CandelaAttribute
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public OnlineProductAttributeMapping()
	{
	}
}
