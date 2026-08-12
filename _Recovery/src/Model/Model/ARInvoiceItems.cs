using System.Diagnostics;

namespace Model;

public class ARInvoiceItems
{
	private int _DocEntry;

	private int _LineNum;

	private string _ItemCode;

	private double _Quantity;

	private double _Price;

	private double _Total;

	private double _Discounts;

	private double _Tax;

	public int DocEntry
	{
		get
		{
			return _DocEntry;
		}
		set
		{
			_DocEntry = value;
		}
	}

	public int LineNum
	{
		get
		{
			return _LineNum;
		}
		set
		{
			_LineNum = value;
		}
	}

	public string ItemCode
	{
		get
		{
			return _ItemCode;
		}
		set
		{
			_ItemCode = value;
		}
	}

	public double Quantity
	{
		get
		{
			return _Quantity;
		}
		set
		{
			_Quantity = value;
		}
	}

	public double Price
	{
		get
		{
			return _Price;
		}
		set
		{
			_Price = value;
		}
	}

	public double Total
	{
		get
		{
			return _Total;
		}
		set
		{
			_Total = value;
		}
	}

	public double Discounts
	{
		get
		{
			return _Discounts;
		}
		set
		{
			_Discounts = value;
		}
	}

	public double Tax
	{
		get
		{
			return _Tax;
		}
		set
		{
			_Tax = value;
		}
	}

	[DebuggerNonUserCode]
	public ARInvoiceItems()
	{
	}
}
