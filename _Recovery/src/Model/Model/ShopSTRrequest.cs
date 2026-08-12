using System;

namespace Model;

public class ShopSTRrequest
{
	private int _StrID;

	private int _Str_Shop_ID;

	private int _FromShopID;

	private int _toShopID;

	private bool _is_Dispatch;

	private bool _is_receive;

	private int _Product_Item_id;

	private bool _Shop_STR_Status;

	private bool _HO_STR_Status;

	private bool _Request_Status_HO;

	private DateTime _STR_Date;

	private int _STR_Req_No;

	private string _Str_Req_Comments;

	private bool _AutoStr;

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

	public bool AutoStr
	{
		get
		{
			return _AutoStr;
		}
		set
		{
			_AutoStr = value;
		}
	}

	public int Str_Shop_ID
	{
		get
		{
			return _Str_Shop_ID;
		}
		set
		{
			_Str_Shop_ID = value;
		}
	}

	public int FromShopID
	{
		get
		{
			return _FromShopID;
		}
		set
		{
			_FromShopID = value;
		}
	}

	public int toShopID
	{
		get
		{
			return _toShopID;
		}
		set
		{
			_toShopID = value;
		}
	}

	public bool is_Dispatch
	{
		get
		{
			return _is_Dispatch;
		}
		set
		{
			_is_Dispatch = value;
		}
	}

	public bool is_receive
	{
		get
		{
			return _is_receive;
		}
		set
		{
			_is_receive = value;
		}
	}

	public int Product_Item_id
	{
		get
		{
			return _Product_Item_id;
		}
		set
		{
			_Product_Item_id = value;
		}
	}

	public int StrID
	{
		get
		{
			return _StrID;
		}
		set
		{
			_StrID = value;
		}
	}

	public bool Shop_STR_Status
	{
		get
		{
			return _Shop_STR_Status;
		}
		set
		{
			_Shop_STR_Status = value;
		}
	}

	public bool HO_STR_Status
	{
		get
		{
			return _HO_STR_Status;
		}
		set
		{
			_HO_STR_Status = value;
		}
	}

	public bool Request_Status_HO
	{
		get
		{
			return _Request_Status_HO;
		}
		set
		{
			_Request_Status_HO = value;
		}
	}

	public DateTime STR_Date
	{
		get
		{
			return _STR_Date;
		}
		set
		{
			_STR_Date = value;
		}
	}

	public int STr_Req_NO
	{
		get
		{
			return _STR_Req_No;
		}
		set
		{
			_STR_Req_No = value;
		}
	}

	public string STr_Req_Comments
	{
		get
		{
			return _Str_Req_Comments;
		}
		set
		{
			_Str_Req_Comments = value;
		}
	}

	public ShopSTRrequest()
	{
		_ActivityLog = new ActivityLog();
	}
}
