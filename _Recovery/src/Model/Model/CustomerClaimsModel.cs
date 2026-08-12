using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class CustomerClaimsModel
{
	private ActivityLog _ActivityLog;

	private string _ShopIDs;

	private string _formName;

	private string _Username;

	private string _CCFNoSearchFrom;

	private string _CCFNoSearchTo;

	private string _MemberSearch;

	private DateTime _FromDateSearch;

	private DateTime _ToDateSearch;

	private int _DateFlag;

	private string _SelectedCCF;

	private string _CCFStatus;

	private SecurityUser _User;

	private int _ERFID;

	private List<Product> _ProductInfo;

	private Customer _Member;

	private string _ERFNO;

	private DateTime _IssueDate;

	private string _Comments;

	private int _Erf_Item_ID;

	private DateTime _ToDate;

	private double _CurrentPrice;

	private double _Discount;

	private double _MemberPercentage;

	private double _HODecision;

	private int _MemberID;

	private string _Customer_name;

	private int _mem_Shop_ID;

	public string MemberID
	{
		get
		{
			return Conversions.ToString(_MemberID);
		}
		set
		{
			_MemberID = Conversions.ToInteger(value);
		}
	}

	public string Customer_name
	{
		get
		{
			return _Customer_name;
		}
		set
		{
			_Customer_name = value;
		}
	}

	public int mem_Shop_ID
	{
		get
		{
			return _mem_Shop_ID;
		}
		set
		{
			_mem_Shop_ID = value;
		}
	}

	public int DateFlag
	{
		get
		{
			return _DateFlag;
		}
		set
		{
			_DateFlag = value;
		}
	}

	public double CurrentPrice
	{
		get
		{
			return _CurrentPrice;
		}
		set
		{
			_CurrentPrice = value;
		}
	}

	public double HODecision
	{
		get
		{
			return _HODecision;
		}
		set
		{
			_HODecision = value;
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

	public double MemberPercentage
	{
		get
		{
			return _MemberPercentage;
		}
		set
		{
			_MemberPercentage = value;
		}
	}

	public DateTime ToDate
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

	public int Erf_Item_ID
	{
		get
		{
			return _Erf_Item_ID;
		}
		set
		{
			_Erf_Item_ID = value;
		}
	}

	public string ERFNO
	{
		get
		{
			return _ERFNO;
		}
		set
		{
			_ERFNO = value;
		}
	}

	public DateTime IssueDate
	{
		get
		{
			return _IssueDate;
		}
		set
		{
			_IssueDate = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public Customer Member
	{
		get
		{
			return _Member;
		}
		set
		{
			_Member = value;
		}
	}

	public int ERFID
	{
		get
		{
			return _ERFID;
		}
		set
		{
			_ERFID = value;
		}
	}

	public SecurityUser User
	{
		get
		{
			return _User;
		}
		set
		{
			_User = value;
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

	public List<Product> ProductInfo
	{
		get
		{
			return _ProductInfo;
		}
		set
		{
			_ProductInfo = value;
		}
	}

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

	public string CCFNoSearchFrom
	{
		get
		{
			return _CCFNoSearchFrom;
		}
		set
		{
			_CCFNoSearchFrom = value;
		}
	}

	public string CCFNoSearchTo
	{
		get
		{
			return _CCFNoSearchTo;
		}
		set
		{
			_CCFNoSearchTo = value;
		}
	}

	public string MemberSearch
	{
		get
		{
			return _MemberSearch;
		}
		set
		{
			_MemberSearch = value;
		}
	}

	public DateTime FromDateSearch
	{
		get
		{
			return _FromDateSearch;
		}
		set
		{
			_FromDateSearch = value;
		}
	}

	public DateTime ToDateSearch
	{
		get
		{
			return _ToDateSearch;
		}
		set
		{
			_ToDateSearch = value;
		}
	}

	public string SelectedCCF
	{
		get
		{
			return _SelectedCCF;
		}
		set
		{
			_SelectedCCF = value;
		}
	}

	public string CCFStatus
	{
		get
		{
			return _CCFStatus;
		}
		set
		{
			_CCFStatus = value;
		}
	}

	public string formName
	{
		get
		{
			return _formName;
		}
		set
		{
			_formName = value;
		}
	}

	public string UserName
	{
		get
		{
			return _Username;
		}
		set
		{
			_Username = value;
		}
	}

	public CustomerClaimsModel()
	{
		_ActivityLog = new ActivityLog();
		_ProductInfo = new List<Product>();
		Member = new Customer();
	}
}
