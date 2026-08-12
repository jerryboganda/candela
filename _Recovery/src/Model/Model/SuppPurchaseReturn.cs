using System;
using System.Collections.Generic;
using System.Data;

namespace Model;

public class SuppPurchaseReturn
{
	private int _return_id;

	private int _shop_id;

	private string _return_no;

	private DateTime _return_date;

	private DateTime _prev_return_date;

	private double _return_amount;

	private int _supplier_id;

	private string _invoice_id;

	private int _return_batchno;

	private string _batch_type;

	private string _comments;

	private Guid _rowguid;

	private int _voucher_id;

	private int _location_id;

	private string _DeletedIDs;

	private bool _BeforeLastPhyAuditDate;

	private ActivityLog _ActivityLog;

	private ProductionInventory _ProInv;

	private List<ProductionInventory> _lstProInventory;

	private SecurityUser _User;

	private bool _IsAssembly;

	private bool _CallFromPurchaseReturnMatrix;

	private double _ExchangeRate;

	private double _sales_tax;

	private string _GRRSource;

	private bool _AutoInsert;

	private DataTable _dtBatchDetails;

	public string GRRSource
	{
		get
		{
			return _GRRSource;
		}
		set
		{
			_GRRSource = value;
		}
	}

	public double ExchangeRate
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

	public double sales_tax
	{
		get
		{
			return _sales_tax;
		}
		set
		{
			_sales_tax = value;
		}
	}

	public bool IsAssembly
	{
		get
		{
			return _IsAssembly;
		}
		set
		{
			_IsAssembly = value;
		}
	}

	public List<ProductionInventory> lstProInventory
	{
		get
		{
			return _lstProInventory;
		}
		set
		{
			_lstProInventory = value;
		}
	}

	public ProductionInventory ProInv
	{
		get
		{
			return _ProInv;
		}
		set
		{
			_ProInv = value;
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

	public bool BeforeLastPhyAuditDate
	{
		get
		{
			return _BeforeLastPhyAuditDate;
		}
		set
		{
			_BeforeLastPhyAuditDate = value;
		}
	}

	public int return_id
	{
		get
		{
			return _return_id;
		}
		set
		{
			_return_id = value;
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

	public string return_no
	{
		get
		{
			return _return_no;
		}
		set
		{
			_return_no = value;
		}
	}

	public DateTime return_date
	{
		get
		{
			return _return_date;
		}
		set
		{
			_return_date = value;
		}
	}

	public DateTime prev_return_date
	{
		get
		{
			return _prev_return_date;
		}
		set
		{
			_prev_return_date = value;
		}
	}

	public double return_amount
	{
		get
		{
			return _return_amount;
		}
		set
		{
			_return_amount = value;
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

	public string invoice_id
	{
		get
		{
			return _invoice_id;
		}
		set
		{
			_invoice_id = value;
		}
	}

	public int return_batchno
	{
		get
		{
			return _return_batchno;
		}
		set
		{
			_return_batchno = value;
		}
	}

	public string batch_type
	{
		get
		{
			return _batch_type;
		}
		set
		{
			_batch_type = value;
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

	public Guid rowguid
	{
		get
		{
			return _rowguid;
		}
		set
		{
			_rowguid = value;
		}
	}

	public int voucher_id
	{
		get
		{
			return _voucher_id;
		}
		set
		{
			_voucher_id = value;
		}
	}

	public int location_id
	{
		get
		{
			return _location_id;
		}
		set
		{
			_location_id = value;
		}
	}

	public bool CallFromPurchaseReturnMatrix
	{
		get
		{
			return _CallFromPurchaseReturnMatrix;
		}
		set
		{
			_CallFromPurchaseReturnMatrix = value;
		}
	}

	public DataTable dtBatchDetails
	{
		get
		{
			return _dtBatchDetails;
		}
		set
		{
			_dtBatchDetails = value;
		}
	}

	public bool AutoInsert
	{
		get
		{
			return _AutoInsert;
		}
		set
		{
			_AutoInsert = value;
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

	public SuppPurchaseReturn()
	{
		_DeletedIDs = "";
		_IsAssembly = false;
		_CallFromPurchaseReturnMatrix = false;
		_ExchangeRate = 1.0;
		_GRRSource = "";
		_AutoInsert = false;
		_ActivityLog = new ActivityLog();
		lstProInventory = new List<ProductionInventory>();
	}

	public object CalculateReturnAmount()
	{
		if (lstProInventory == null)
		{
			return 0;
		}
		if (lstProInventory.Count == 0)
		{
			return 0;
		}
		double num = 0.0;
		foreach (ProductionInventory item in lstProInventory)
		{
			num += item.transfer_quantity * item.Product_Unit_Price;
		}
		return num;
	}
}
