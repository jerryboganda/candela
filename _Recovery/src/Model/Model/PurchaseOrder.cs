using System;
using System.Collections.Generic;

namespace Model;

public class PurchaseOrder
{
	private int _po_id;

	private int _po_no;

	private DateTime _po_date;

	private string _po_inv_level;

	private int _supplier_id;

	private int _status;

	private string _po_type;

	private string _comments;

	private DateTime _Delivery_Date;

	private string _Destination_address;

	private string _Payment_Terms;

	private string _po_ref_no;

	private int _shop_id;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private PurchaseOrderDetail _PODetail;

	private List<PurchaseOrderDetail> _PurchaseOrderDetail;

	private double _ExchangeRate;

	private string _POHoldingName;

	private string _UserType;

	private int _mrpoid;

	private int _MRPOstatus;

	private int _ApprovedBy;

	private int _UserId;

	public string POHoldingName
	{
		get
		{
			return _POHoldingName;
		}
		set
		{
			_POHoldingName = value;
		}
	}

	public string UserType
	{
		get
		{
			return _UserType;
		}
		set
		{
			_UserType = value;
		}
	}

	public int mrpo_id
	{
		get
		{
			return _mrpoid;
		}
		set
		{
			_mrpoid = value;
		}
	}

	public int MRPO_status
	{
		get
		{
			return _MRPOstatus;
		}
		set
		{
			_MRPOstatus = value;
		}
	}

	public List<PurchaseOrderDetail> PurchaseOrderDetail
	{
		get
		{
			return _PurchaseOrderDetail;
		}
		set
		{
			_PurchaseOrderDetail = value;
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

	public int po_id
	{
		get
		{
			return _po_id;
		}
		set
		{
			_po_id = value;
		}
	}

	public int po_no
	{
		get
		{
			return _po_no;
		}
		set
		{
			_po_no = value;
		}
	}

	public DateTime po_date
	{
		get
		{
			return _po_date;
		}
		set
		{
			_po_date = value;
		}
	}

	public string po_inv_level
	{
		get
		{
			return _po_inv_level;
		}
		set
		{
			_po_inv_level = value;
		}
	}

	public int supplier_id
	{
		get
		{
			return _supplier_id;
		}
		set
		{
			_supplier_id = value;
		}
	}

	public int status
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

	public string po_type
	{
		get
		{
			return _po_type;
		}
		set
		{
			_po_type = value;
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

	public DateTime Delivery_Date
	{
		get
		{
			return _Delivery_Date;
		}
		set
		{
			_Delivery_Date = value;
		}
	}

	public string Destination_address
	{
		get
		{
			return _Destination_address;
		}
		set
		{
			_Destination_address = value;
		}
	}

	public string Payment_Terms
	{
		get
		{
			return _Payment_Terms;
		}
		set
		{
			_Payment_Terms = value;
		}
	}

	public string po_ref_no
	{
		get
		{
			return _po_ref_no;
		}
		set
		{
			_po_ref_no = value;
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

	public double ExchanageRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

	public PurchaseOrderDetail PODetail
	{
		get
		{
			return _PODetail;
		}
		set
		{
			_PODetail = value;
		}
	}

	public int ApprovedBy
	{
		get
		{
			return _ApprovedBy;
		}
		set
		{
			_ApprovedBy = value;
		}
	}

	public int UserId
	{
		get
		{
			return _UserId;
		}
		set
		{
			_UserId = value;
		}
	}

	public PurchaseOrder()
	{
		_ExchangeRate = 1.0;
		_POHoldingName = "";
		_ActivityLog = new ActivityLog();
		PurchaseOrderDetail = new List<PurchaseOrderDetail>();
	}
}
