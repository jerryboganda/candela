using System;

namespace Model;

[Serializable]
public class items
{
	private string _ItemCode;

	private string _ItemName;

	private double _Quantity;

	private double _SaleValue;

	private double _TaxCharged;

	private double _TaxRate;

	private string _PCTCode;

	private double _FurtherTax;

	private int _InvoiceType;

	private double _Discount;

	private double _TotalAmount;

	private string _RefUSIN;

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

	public string ItemName
	{
		get
		{
			return _ItemName;
		}
		set
		{
			_ItemName = value;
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

	public double TaxRate
	{
		get
		{
			return _TaxRate;
		}
		set
		{
			_TaxRate = value;
		}
	}

	public double SaleValue
	{
		get
		{
			return _SaleValue;
		}
		set
		{
			_SaleValue = value;
		}
	}

	public double Discount
	{
		get
		{
			return _Discount;
		}
		set
		{
			_Discount = value;
		}
	}

	public double TaxCharged
	{
		get
		{
			return _TaxCharged;
		}
		set
		{
			_TaxCharged = value;
		}
	}

	public double TotalAmount
	{
		get
		{
			return _TotalAmount;
		}
		set
		{
			_TotalAmount = value;
		}
	}

	public string RefUSIN
	{
		get
		{
			return _RefUSIN;
		}
		set
		{
			_RefUSIN = value;
		}
	}

	public int InvoiceType
	{
		get
		{
			return _InvoiceType;
		}
		set
		{
			_InvoiceType = value;
		}
	}

	public string PCTCode
	{
		get
		{
			return _PCTCode;
		}
		set
		{
			_PCTCode = value;
		}
	}

	public double FurtherTax
	{
		get
		{
			return _FurtherTax;
		}
		set
		{
			_FurtherTax = value;
		}
	}

	public items()
	{
		_Discount = 0.0;
		_RefUSIN = "";
		_PCTCode = "";
	}
}
