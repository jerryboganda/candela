using System;
using System.Diagnostics;

namespace Model;

public class ARMOPDetails
{
	private string _ShopCode;

	private string _BankCode;

	private double _Amount;

	private DateTime _SaleDate;

	public string ShopCode
	{
		get
		{
			return _ShopCode;
		}
		set
		{
			_ShopCode = value;
		}
	}

	public string BankCode
	{
		get
		{
			return _BankCode;
		}
		set
		{
			_BankCode = value;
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

	public DateTime SaleDate
	{
		get
		{
			return _SaleDate;
		}
		set
		{
			_SaleDate = value;
		}
	}

	[DebuggerNonUserCode]
	public ARMOPDetails()
	{
	}
}
