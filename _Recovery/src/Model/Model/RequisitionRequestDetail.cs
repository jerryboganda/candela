using System.Diagnostics;

namespace Model;

public class RequisitionRequestDetail
{
	private int _ro_detail_id;

	private int _ro_id;

	private int _product_item_id;

	private double _row_qty;

	private double _approved_qty;

	private string _comments;

	private int _shop_id;

	private ActivityLog _ActivityLog;

	public int ro_detail_id
	{
		get
		{
			return _ro_detail_id;
		}
		set
		{
			_ro_detail_id = value;
		}
	}

	public int ro_id
	{
		get
		{
			return _ro_id;
		}
		set
		{
			_ro_id = value;
		}
	}

	public int product_item_id
	{
		get
		{
			return _product_item_id;
		}
		set
		{
			_product_item_id = value;
		}
	}

	public double row_qty
	{
		get
		{
			return _row_qty;
		}
		set
		{
			_row_qty = value;
		}
	}

	public double approved_qty
	{
		get
		{
			return _approved_qty;
		}
		set
		{
			_approved_qty = value;
		}
	}

	public string comments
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

	public int shop_id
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

	private int _missed_sale_id
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int missed_sale_id
	{
		get
		{
			return _missed_sale_id;
		}
		set
		{
			_missed_sale_id = value;
		}
	}

	public RequisitionRequestDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
