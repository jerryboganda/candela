using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class SalesDeletedLog
{
	private string _POSCode;

	private ActivityLog _ActivityLog;

	private DateTime _SalesDate;

	private int _UserID;

	private int _ProductItemId;

	private double _Quantity;

	private double _Price;

	private double _Cost;

	private double _Discount;

	private double _Total;

	private DateTime _TransactionTimeStamp;

	public string POSCode
	{
		get
		{
			return _POSCode;
		}
		set
		{
			_POSCode = value;
		}
	}

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public DateTime SalesDate
	{
		get
		{
			return _SalesDate;
		}
		set
		{
			_SalesDate = value;
		}
	}

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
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

	public double Cost
	{
		get
		{
			return _Cost;
		}
		set
		{
			_Cost = value;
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

	public DateTime TransactionTimeStamp
	{
		get
		{
			return _TransactionTimeStamp;
		}
		set
		{
			_TransactionTimeStamp = value;
		}
	}

	[DebuggerNonUserCode]
	public SalesDeletedLog()
	{
	}
}
