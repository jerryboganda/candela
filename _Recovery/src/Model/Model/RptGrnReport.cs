using System;

namespace Model;

public class RptGrnReport
{
	private byte _ApplyDate;

	private DateTime? _FromDate;

	private DateTime? _ToDate;

	private double _RelativeDaysFrom;

	private string _vendorIDs;

	private string _LineItemIDs;

	private string _ProductCode;

	private byte _ItemWise;

	private string _ShopIDs;

	public string ShopIDs
	{
		get
		{
			return _ShopIDs;
		}
		set
		{
			_ShopIDs = value;
		}
	}

	public string vendorIDs
	{
		get
		{
			return _vendorIDs;
		}
		set
		{
			_vendorIDs = value;
		}
	}

	public string LineItemIDs
	{
		get
		{
			return _LineItemIDs;
		}
		set
		{
			_LineItemIDs = value;
		}
	}

	public byte ApplyDate
	{
		get
		{
			return _ApplyDate;
		}
		set
		{
			_ApplyDate = value;
		}
	}

	public byte ItemWise
	{
		get
		{
			return _ItemWise;
		}
		set
		{
			_ItemWise = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
		}
	}

	public double RelativeDaysFrom
	{
		get
		{
			return _RelativeDaysFrom;
		}
		set
		{
			_RelativeDaysFrom = value;
		}
	}

	public DateTime? ToDate
	{
		get
		{
			return _ToDate;
		}
		set
		{
			_ToDate = value;
		}
	}

	public DateTime? FromDate
	{
		get
		{
			return _FromDate;
		}
		set
		{
			_FromDate = value;
		}
	}

	public RptGrnReport()
	{
		_ApplyDate = 0;
		_RelativeDaysFrom = 0.0;
		_vendorIDs = string.Empty;
		_LineItemIDs = string.Empty;
		_ProductCode = string.Empty;
		_ItemWise = 0;
		_ShopIDs = string.Empty;
	}
}
