using System.Diagnostics;

namespace Model;

public class PhysicalInventoryItems
{
	private long _PCheckItemsID;

	private int _PCheckID;

	private int _ShopID;

	private double _SystemQuantity;

	private double _PhysicalQuantity;

	private string _ChargedTo;

	private string _Comments;

	private int _ProductPrice;

	private int _OtherDiscountID;

	private int _OtherDiscountAmount;

	private int _MemDiscountAmount;

	private int _ProductItemID;

	private bool _DisplayItem;

	private int _CostPrice;

	private string _Flag;

	private double _Amount;

	private double _ExchangeRate;

	public double ExchangeRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

	public long PCheckItemsID
	{
		get
		{
			return _PCheckItemsID;
		}
		set
		{
			_PCheckItemsID = value;
		}
	}

	public int PCheckID
	{
		get
		{
			return _PCheckID;
		}
		set
		{
			_PCheckID = value;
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

	public double SystemQuantity
	{
		get
		{
			return _SystemQuantity;
		}
		set
		{
			_SystemQuantity = value;
		}
	}

	public double PhysicalQuantity
	{
		get
		{
			return _PhysicalQuantity;
		}
		set
		{
			_PhysicalQuantity = value;
		}
	}

	public string ChargedTo
	{
		get
		{
			return _ChargedTo;
		}
		set
		{
			_ChargedTo = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public int ProductPrice
	{
		get
		{
			return _ProductPrice;
		}
		set
		{
			_ProductPrice = value;
		}
	}

	public int OtherDiscountID
	{
		get
		{
			return _OtherDiscountID;
		}
		set
		{
			_OtherDiscountID = value;
		}
	}

	public int OtherDiscountAmount
	{
		get
		{
			return _OtherDiscountAmount;
		}
		set
		{
			_OtherDiscountAmount = value;
		}
	}

	public int MemDiscountAmount
	{
		get
		{
			return _MemDiscountAmount;
		}
		set
		{
			_MemDiscountAmount = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public bool DisplayItem
	{
		get
		{
			return _DisplayItem;
		}
		set
		{
			_DisplayItem = value;
		}
	}

	public int CostPrice
	{
		get
		{
			return _CostPrice;
		}
		set
		{
			_CostPrice = value;
		}
	}

	public string Flag
	{
		get
		{
			return _Flag;
		}
		set
		{
			_Flag = value;
		}
	}

	public double Amount
	{
		get
		{
			return _Amount;
		}
		set
		{
			_Amount = value;
		}
	}

	[DebuggerNonUserCode]
	public PhysicalInventoryItems()
	{
	}
}
