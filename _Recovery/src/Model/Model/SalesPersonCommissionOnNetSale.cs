using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class SalesPersonCommissionOnNetSale
{
	private int _EmployeeID;

	private double _CommisionPercentage;

	public int EmployeeID
	{
		get
		{
			return _EmployeeID;
		}
		set
		{
			_EmployeeID = value;
		}
	}

	public double CommisionPercentage
	{
		get
		{
			return _CommisionPercentage;
		}
		set
		{
			_CommisionPercentage = value;
		}
	}

	[DebuggerNonUserCode]
	public SalesPersonCommissionOnNetSale()
	{
	}
}
