using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class SaleInvoice
{
	private string _FBRInvoiceNumber;

	private int _POSID;

	private string _USIN;

	private string _RefUSIN;

	private string _DateTime;

	private string _BuyerName;

	private string _BuyerNTN;

	private string _BuyerCNIC;

	private string _BuyerPhoneNumber;

	private double _TotalSaleValue;

	private double _TotalTaxCharged;

	private double _Discount;

	private double _FurtherTax;

	private double _TotalBillAmount;

	private int _PaymentMode;

	private int _InvoiceType;

	private double _TotalQuantity;

	private List<items> _Items;

	public string FBRInvoiceNumber
	{
		get
		{
			return _FBRInvoiceNumber;
		}
		set
		{
			_FBRInvoiceNumber = value;
		}
	}

	public int POSID
	{
		get
		{
			return _POSID;
		}
		set
		{
			_POSID = value;
		}
	}

	public string USIN
	{
		get
		{
			return _USIN;
		}
		set
		{
			_USIN = value;
		}
	}

	public string DateTime
	{
		get
		{
			return _DateTime;
		}
		set
		{
			_DateTime = value;
		}
	}

	public string BuyerCNIC
	{
		get
		{
			return _BuyerCNIC;
		}
		set
		{
			_BuyerCNIC = value;
		}
	}

	public string BuyerNTN
	{
		get
		{
			return _BuyerNTN;
		}
		set
		{
			_BuyerNTN = value;
		}
	}

	public string BuyerPhoneNumber
	{
		get
		{
			return _BuyerPhoneNumber;
		}
		set
		{
			_BuyerPhoneNumber = value;
		}
	}

	public string BuyerName
	{
		get
		{
			return _BuyerName;
		}
		set
		{
			_BuyerName = value;
		}
	}

	public double TotalSaleValue
	{
		get
		{
			return _TotalSaleValue;
		}
		set
		{
			_TotalSaleValue = value;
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

	public double TotalTaxCharged
	{
		get
		{
			return _TotalTaxCharged;
		}
		set
		{
			_TotalTaxCharged = value;
		}
	}

	public double TotalBillAmount
	{
		get
		{
			return _TotalBillAmount;
		}
		set
		{
			_TotalBillAmount = value;
		}
	}

	public int PaymentMode
	{
		get
		{
			return _PaymentMode;
		}
		set
		{
			_PaymentMode = value;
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

	public string InvoiceType
	{
		get
		{
			return Conversions.ToString(_InvoiceType);
		}
		set
		{
			_InvoiceType = Conversions.ToInteger(value);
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

	public double TotalQuantity
	{
		get
		{
			return _TotalQuantity;
		}
		set
		{
			_TotalQuantity = value;
		}
	}

	public List<items> Items
	{
		get
		{
			return _Items;
		}
		set
		{
			_Items = value;
		}
	}

	public SaleInvoice()
	{
		FBRInvoiceNumber = "";
		BuyerNTN = "";
		BuyerName = "";
		BuyerPhoneNumber = "";
		TotalBillAmount = 0.0;
		RefUSIN = "";
		Discount = 0.0;
	}
}
