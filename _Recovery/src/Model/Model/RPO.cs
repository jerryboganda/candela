using System;
using System.Collections.Generic;

namespace Model;

public class RPO
{
	private int _rpoid;

	private int _rpono;

	private DateTime _rpodate;

	private DateTime _rpocCreatedTime;

	private string _po_inv_level;

	private int _supplier_id;

	private string _rpostatus;

	private string _po_type;

	private string _comments;

	private DateTime _Delivery_Date;

	private string _Destination_address;

	private string _Payment_Terms;

	private string _rpo_ref_no;

	private int _shop_id;

	private Guid _rowguid;

	private ActivityLog _ActivityLog;

	private RPODetail _PODetail;

	private List<RPODetail> _PurchaseOrderDetail;

	private double _ExchangeRate;

	private string _UserType;

	private int _mrpono;

	private string _shoplist;

	private int _mrpoid;

	private short _POEditingHours;

	private int _ApprovedBy;

	private int _UserId;

	public short POEditingHours
	{
		get
		{
			return _POEditingHours;
		}
		set
		{
			_POEditingHours = value;
		}
	}

	public string ShopList
	{
		get
		{
			return _shoplist;
		}
		set
		{
			_shoplist = value;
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

	public List<RPODetail> PurchaseOrderDetail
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

	public int rpo_id
	{
		get
		{
			return _rpoid;
		}
		set
		{
			_rpoid = value;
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

	public int mrpo_no
	{
		get
		{
			return _mrpono;
		}
		set
		{
			_mrpono = value;
		}
	}

	public DateTime rpo_date
	{
		get
		{
			return _rpodate;
		}
		set
		{
			_rpodate = value;
		}
	}

	public DateTime rpo_CreatedTime
	{
		get
		{
			return _rpocCreatedTime;
		}
		set
		{
			_rpocCreatedTime = value;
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

	public string rpostatus
	{
		get
		{
			return _rpostatus;
		}
		set
		{
			_rpostatus = value;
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

	public string rpo_ref_no
	{
		get
		{
			return _rpo_ref_no;
		}
		set
		{
			_rpo_ref_no = value;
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

	public RPODetail PODetail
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

	public RPO()
	{
		_ExchangeRate = 1.0;
		_ActivityLog = new ActivityLog();
		PurchaseOrderDetail = new List<RPODetail>();
	}
}
