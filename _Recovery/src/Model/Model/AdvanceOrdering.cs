using System;
using System.Collections.Generic;

namespace Model;

public class AdvanceOrdering
{
	private int _order_id;

	private int _order_no;

	private DateTime _order_date;

	private int _shop_id;

	private int _member_id;

	private string _order_ref_no;

	private DateTime _due_Date;

	private string _comments;

	private bool _status;

	private string _DeletedIDs;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private AdvanceOrderingDetail _AODetail;

	private List<AdvanceOrderingDetail> _AdvanceOrderDetail;

	private int _employeeID;

	private int _memberShopID;

	public List<AdvanceOrderingDetail> AdvanceOrderDetail
	{
		get
		{
			return _AdvanceOrderDetail;
		}
		set
		{
			_AdvanceOrderDetail = value;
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

	public int OrderID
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

	public int OrderNo
	{
		get
		{
			return _order_no;
		}
		set
		{
			_order_no = value;
		}
	}

	public DateTime OrderDate
	{
		get
		{
			return _order_date;
		}
		set
		{
			_order_date = value;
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
			return _order_ref_no;
		}
		set
		{
			_order_ref_no = value;
		}
	}

	public DateTime DueDate
	{
		get
		{
			return _due_Date;
		}
		set
		{
			_due_Date = value;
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

	public string DeletedIDs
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

	public AdvanceOrderingDetail AODetail
	{
		get
		{
			return _AODetail;
		}
		set
		{
			_AODetail = value;
		}
	}

	public int membershopID
	{
		get
		{
			return _memberShopID;
		}
		set
		{
			_memberShopID = value;
		}
	}

	public int employeeID
	{
		get
		{
			return _employeeID;
		}
		set
		{
			_employeeID = value;
		}
	}

	public AdvanceOrdering()
	{
		_ActivityLog = new ActivityLog();
		AdvanceOrderDetail = new List<AdvanceOrderingDetail>();
	}
}
