using System.Collections.Generic;
using System.Diagnostics;

namespace Candela;

public class responseInventoryClass
{
	public List<ProductsListInventory> items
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

	[DebuggerNonUserCode]
	public responseInventoryClass()
	{
	}
}
