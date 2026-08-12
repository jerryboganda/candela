using System;
using System.Collections.Generic;

namespace Model;

public class ShopStockAudit
{
	private int _shop_stock_id;

	private int _shop_id;

	private int _shop_stock_no;

	private DateTime _shop_stock_date;

	private string _comments;

	private string _pos_code;

	private string _DeletedIDs;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private ShopStockAuditDetail _StockAuditDetail;

	private List<ShopStockAuditDetail> _StockAuditDetailList;

	public List<ShopStockAuditDetail> StockAuditDetailList
	{
		get
		{
			return _StockAuditDetailList;
		}
		set
		{
			_StockAuditDetailList = value;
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

	public int ShopStockAuditID
	{
		get
		{
			return _shop_stock_id;
		}
		set
		{
			_shop_stock_id = value;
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

	public int ShopStockAuditNo
	{
		get
		{
			return _shop_stock_no;
		}
		set
		{
			_shop_stock_no = value;
		}
	}

	public DateTime ShopStockAuditDate
	{
		get
		{
			return _shop_stock_date;
		}
		set
		{
			_shop_stock_date = value;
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

	public string POSCode
	{
		get
		{
			return _pos_code;
		}
		set
		{
			_pos_code = value;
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

	public ShopStockAuditDetail StockAuditDetail
	{
		get
		{
			return _StockAuditDetail;
		}
		set
		{
			_StockAuditDetail = value;
		}
	}

	public ShopStockAudit()
	{
		_ActivityLog = new ActivityLog();
		_StockAuditDetailList = new List<ShopStockAuditDetail>();
	}
}
