using System;
using System.Collections.Generic;

namespace Model;

public class DispatchAdvanceOrder
{
	private int _dispatch_id;

	private int _dispatch_no;

	private DateTime _dispatch_date;

	private int _shop_id;

	private int _member_id;

	private string _dispatch_ref_no;

	private int _order_id;

	private string _comments;

	private bool _status;

	private string _DeletedIDs;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private DispatchAdvanceOrderDetail _DODetail;

	private List<DispatchAdvanceOrderDetail> _DispatchAdvanceOrderDetail;

	private int _MemberShopID;

	public List<DispatchAdvanceOrderDetail> DispatchAdvanceOrderDetail
	{
		get
		{
			return _DispatchAdvanceOrderDetail;
		}
		set
		{
			_DispatchAdvanceOrderDetail = value;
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

	public int DispatchID
	{
		get
		{
			return _dispatch_id;
		}
		set
		{
			_dispatch_id = value;
		}
	}

	public int DispatchNo
	{
		get
		{
			return _dispatch_no;
		}
		set
		{
			_dispatch_no = value;
		}
	}

	public DateTime DispatchDate
	{
		get
		{
			return _dispatch_date;
		}
		set
		{
			_dispatch_date = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public int MemberID
	{
		get
		{
			return _member_id;
		}
		set
		{
			_member_id = value;
		}
	}

	public string RefNo
	{
		get
		{
			return _dispatch_ref_no;
		}
		set
		{
			_dispatch_ref_no = value;
		}
	}

	public int orderID
	{
		get
		{
			return _order_id;
		}
		set
		{
			_order_id = value;
		}
	}

	public string Comments
	{
		get
		{
			return _comments;
		}
		set
		{
			_comments = value;
		}
	}

	public bool Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	public string DeleteIds
	{
		get
		{
			return _DeletedIDs;
		}
		set
		{
			_DeletedIDs = value;
		}
	}

	public DispatchAdvanceOrderDetail DODetail
	{
		get
		{
			return _DODetail;
		}
		set
		{
			_DODetail = value;
		}
	}

	public int MemberShopID
	{
		get
		{
			return _MemberShopID;
		}
		set
		{
			_MemberShopID = value;
		}
	}

	public DispatchAdvanceOrder()
	{
		_ActivityLog = new ActivityLog();
		DispatchAdvanceOrderDetail = new List<DispatchAdvanceOrderDetail>();
	}
}
