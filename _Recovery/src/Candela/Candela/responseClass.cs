using System.Collections.Generic;
using System.Diagnostics;

namespace Candela;

public class responseClass
{
	public bool IsError
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string message
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public List<ShopifyLocations> data
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public responseClass()
	{
	}
}
