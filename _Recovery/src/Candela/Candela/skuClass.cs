using System.Diagnostics;

namespace Candela;

public class skuClass
{
	private string _sku;

	public string sku
	{
		get
		{
			return _sku;
		}
		set
		{
			_sku = value;
		}
	}

	[DebuggerNonUserCode]
	public skuClass()
	{
	}
}
