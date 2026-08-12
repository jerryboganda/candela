using System;
using System.Diagnostics;

namespace Model;

public class DefProductInventoryLevelLog
{
	private string _sqlStatement;

	private DateTime _fromDate;

	private DateTime _toDate;

	private string _sourceShopInfo;

	private string _destinationShop;

	private string _noOfDays;

	private string _filterType;

	private int _Userid;

	private string _CopyMinToMax;

	public string SqlStatement
	{
		get
		{
			return _sqlStatement;
		}
		set
		{
			_sqlStatement = value;
		}
	}

	public DateTime FromDate
	{
		get
		{
			return _fromDate;
		}
		set
		{
			_fromDate = value;
		}
	}

	public DateTime ToDate
	{
		get
		{
			return _toDate;
		}
		set
		{
			_toDate = value;
		}
	}

	public string SourceShopInfo
	{
		get
		{
			return _sourceShopInfo;
		}
		set
		{
			_sourceShopInfo = value;
		}
	}

	public string DestinationShopInfo
	{
		get
		{
			return _destinationShop;
		}
		set
		{
			_destinationShop = value;
		}
	}

	public string NoOfDays
	{
		get
		{
			return _noOfDays;
		}
		set
		{
			_noOfDays = value;
		}
	}

	public string FilterType
	{
		get
		{
			return _filterType;
		}
		set
		{
			_filterType = value;
		}
	}

	public int UserId
	{
		get
		{
			return _Userid;
		}
		set
		{
			_Userid = value;
		}
	}

	public string CopyMinToMax
	{
		get
		{
			return _CopyMinToMax;
		}
		set
		{
			_CopyMinToMax = value;
		}
	}

	[DebuggerNonUserCode]
	public DefProductInventoryLevelLog()
	{
	}
}
