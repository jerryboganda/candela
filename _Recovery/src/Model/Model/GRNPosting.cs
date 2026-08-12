using System;

namespace Model;

public class GRNPosting
{
	private int _GRN_CostPosting_ID;

	private DateTime _Posting_Timestamp;

	private string _UserName;

	private DateTime _Posting_Date;

	private DateTime _Last_Posting_Date;

	private int _ShopID;

	private bool _CopmpanyOwned;

	public int GRN_CostPosting_ID
	{
		get
		{
			return _GRN_CostPosting_ID;
		}
		set
		{
			_GRN_CostPosting_ID = value;
		}
	}

	public DateTime Posting_TimeStamp
	{
		get
		{
			return _Posting_Timestamp;
		}
		set
		{
			_Posting_Timestamp = value;
		}
	}

	public string UserName
	{
		get
		{
			return _UserName;
		}
		set
		{
			_UserName = value;
		}
	}

	public DateTime Posting_Date
	{
		get
		{
			return _Posting_Date;
		}
		set
		{
			_Posting_Date = value;
		}
	}

	public DateTime Last_Posting_Date
	{
		get
		{
			return _Last_Posting_Date;
		}
		set
		{
			_Last_Posting_Date = value;
		}
	}

	public int Shop_ID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public bool CompanyOwned
	{
		get
		{
			return _CopmpanyOwned;
		}
		set
		{
			_CopmpanyOwned = value;
		}
	}

	public GRNPosting()
	{
		_CopmpanyOwned = true;
	}
}
