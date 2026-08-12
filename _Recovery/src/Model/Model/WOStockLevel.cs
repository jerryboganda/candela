using System.Diagnostics;

namespace Model;

public class WOStockLevel
{
	private int _WOrkOrderID;

	private int _ColorID;

	private int _ShopID;

	public int WorkOrderID
	{
		get
		{
			return _WOrkOrderID;
		}
		set
		{
			_WOrkOrderID = value;
		}
	}

	public int ColorID
	{
		get
		{
			return _ColorID;
		}
		set
		{
			_ColorID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	[DebuggerNonUserCode]
	public WOStockLevel()
	{
	}
}
