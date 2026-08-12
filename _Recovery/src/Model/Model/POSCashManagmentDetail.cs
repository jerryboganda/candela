using System;
using System.Diagnostics;

namespace Model;

public class POSCashManagmentDetail
{
	private int _POSCashManagementDetailID;

	private int _POSCashManagementID;

	private int _ShopId;

	private int _ShopClosingID;

	private DateTime _DetailDate;

	private double _Amount;

	private string _Notes;

	private POSCashManagmentDetailType.POSCashTypes _Type;

	private ActivityLog _ActivityLog;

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

	public int POSCashManagementDetailID
	{
		get
		{
			return _POSCashManagementDetailID;
		}
		set
		{
			_POSCashManagementDetailID = value;
		}
	}

	public int POSCashManagementID
	{
		get
		{
			return _POSCashManagementID;
		}
		set
		{
			_POSCashManagementID = value;
		}
	}

	public int ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public int ShopClosingID
	{
		get
		{
			return _ShopClosingID;
		}
		set
		{
			_ShopClosingID = value;
		}
	}

	public DateTime DetailDate
	{
		get
		{
			return _DetailDate;
		}
		set
		{
			_DetailDate = value;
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

	public string Notes
	{
		get
		{
			return _Notes;
		}
		set
		{
			_Notes = value;
		}
	}

	public POSCashManagmentDetailType.POSCashTypes Type
	{
		get
		{
			return _Type;
		}
		set
		{
			_Type = value;
		}
	}

	[DebuggerNonUserCode]
	public POSCashManagmentDetail()
	{
	}
}
