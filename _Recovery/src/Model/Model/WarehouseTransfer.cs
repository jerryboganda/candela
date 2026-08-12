using System;
using System.Collections.Generic;

namespace Model;

public class WarehouseTransfer
{
	private int _warehouse_transfer_id;

	private int _shop_id;

	private int _warehouse_transfer_no;

	private DateTime _warehouse_transfer_date;

	private string _comments;

	private string _DeletedIDs;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private WarehouseTransferDetail _TransferDetail;

	private List<WarehouseTransferDetail> _TransferDetailList;

	public List<WarehouseTransferDetail> TransferDetailList
	{
		get
		{
			return _TransferDetailList;
		}
		set
		{
			_TransferDetailList = value;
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

	public int WarehouseTransferID
	{
		get
		{
			return _warehouse_transfer_id;
		}
		set
		{
			_warehouse_transfer_id = value;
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

	public int WarehouseTransferNo
	{
		get
		{
			return _warehouse_transfer_no;
		}
		set
		{
			_warehouse_transfer_no = value;
		}
	}

	public DateTime WarehouseTransferDate
	{
		get
		{
			return _warehouse_transfer_date;
		}
		set
		{
			_warehouse_transfer_date = value;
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

	public WarehouseTransferDetail TransferDetail
	{
		get
		{
			return _TransferDetail;
		}
		set
		{
			_TransferDetail = value;
		}
	}

	public WarehouseTransfer()
	{
		_ActivityLog = new ActivityLog();
		_TransferDetailList = new List<WarehouseTransferDetail>();
	}
}
