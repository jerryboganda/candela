using System;
using System.Collections.Generic;

namespace Model;

public class ARInvoice
{
	private int _DocEntry;

	private string _CardCode;

	private DateTime _DocDate;

	private bool _FlgPosted;

	private bool _Flg1;

	private double _CashSales;

	private double _CreditSales;

	private List<ARInvoiceItems> _lstItems;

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

	public string CardCode
	{
		get
		{
			return _CardCode;
		}
		set
		{
			_CardCode = value;
		}
	}

	public DateTime DocDate
	{
		get
		{
			return _DocDate;
		}
		set
		{
			_DocDate = value;
		}
	}

	public bool FlgPosted
	{
		get
		{
			return _FlgPosted;
		}
		set
		{
			_FlgPosted = value;
		}
	}

	public bool Flg1
	{
		get
		{
			return _Flg1;
		}
		set
		{
			_Flg1 = value;
		}
	}

	public double CashSales
	{
		get
		{
			return _CashSales;
		}
		set
		{
			_CashSales = value;
		}
	}

	public double CreditSales
	{
		get
		{
			return _CreditSales;
		}
		set
		{
			_CreditSales = value;
		}
	}

	public List<ARInvoiceItems> lstItems
	{
		get
		{
			return _lstItems;
		}
		set
		{
			_lstItems = value;
		}
	}

	public ARInvoice()
	{
		lstItems = new List<ARInvoiceItems>();
	}
}
