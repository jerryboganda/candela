using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;

namespace Model;

public class SupplierInvoice
{
	private int _invoice_id;

	private string _invoice_no;

	private DateTime _invoice_date;

	private DateTime _prev_invoice_date;

	private int _shop_id;

	private int _supplier_id;

	private double _invoice_amount;

	private double _total_amount;

	private string _payment_mode;

	private DateTime _due_date;

	private string _bill_no;

	private DateTime _bill_date;

	private int _batch_no;

	private string _batch_type;

	private double _adjustment_amount;

	private int _po_id;

	private double _sales_tax;

	private string _GRN_Comment;

	private DateTime _transaction_time;

	private Guid _rowguid;

	private double _LoadingExp;

	private double _FreightExp;

	private double _OtherExp;

	private string _DeletedIDs;

	private bool _BeforeLastPhyAuditDate;

	private string _Product_Cost_Type;

	private string _pos_code;

	private ActivityLog _ActivityLog;

	private ProductionInventory _ProInv;

	private List<ProductionInventory> _lstProInventory;

	private bool _IsAssembly;

	private bool _IsProduction;

	private int _Supp_Account_id;

	private SecurityUser _User;

	private string _UserType;

	private double _ExchangeRate;

	private string _GRNSource;

	private NameValueCollection _UpdateR_Price;

	private string _GRNHoldingName;

	private DateTime _CurrentDateTime;

	private bool _AutoInsert;

	private bool _DisableDate;

	private double _advance_tax;

	private string _attachment_name;

	private DataTable _dtBatchDetails;

	private DataTable _dtRFIDs;

	public string GRNHoldingName
	{
		get
		{
			return _GRNHoldingName;
		}
		set
		{
			_GRNHoldingName = value;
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

	public string GRNSource
	{
		get
		{
			return _GRNSource;
		}
		set
		{
			_GRNSource = value;
		}
	}

	public bool IsProduction
	{
		get
		{
			return _IsProduction;
		}
		set
		{
			_IsProduction = value;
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

	public int invoice_id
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

	public string invoice_no
	{
		get
		{
			return _invoice_no;
		}
		set
		{
			_invoice_no = value;
		}
	}

	public DateTime invoice_date
	{
		get
		{
			return _invoice_date;
		}
		set
		{
			_invoice_date = value;
		}
	}

	public DateTime prev_invoice_date
	{
		get
		{
			return _prev_invoice_date;
		}
		set
		{
			_prev_invoice_date = value;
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

	public double invoice_amount
	{
		get
		{
			return _invoice_amount;
		}
		set
		{
			_invoice_amount = value;
		}
	}

	public double total_amount
	{
		get
		{
			return _total_amount;
		}
		set
		{
			_total_amount = value;
		}
	}

	public string payment_mode
	{
		get
		{
			return _payment_mode;
		}
		set
		{
			_payment_mode = value;
		}
	}

	public DateTime due_date
	{
		get
		{
			return _due_date;
		}
		set
		{
			_due_date = value;
		}
	}

	public string bill_no
	{
		get
		{
			return _bill_no;
		}
		set
		{
			_bill_no = value;
		}
	}

	public DateTime bill_date
	{
		get
		{
			return _bill_date;
		}
		set
		{
			_bill_date = value;
		}
	}

	public int batch_no
	{
		get
		{
			return _batch_no;
		}
		set
		{
			_batch_no = value;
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

	public double adjustment_amount
	{
		get
		{
			return _adjustment_amount;
		}
		set
		{
			_adjustment_amount = value;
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

	public double advance_tax
	{
		get
		{
			return _advance_tax;
		}
		set
		{
			_advance_tax = value;
		}
	}

	public string GRN_Comment
	{
		get
		{
			return _GRN_Comment;
		}
		set
		{
			_GRN_Comment = value;
		}
	}

	public DateTime transaction_time
	{
		get
		{
			return _transaction_time;
		}
		set
		{
			_transaction_time = value;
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

	public double LoadingExp
	{
		get
		{
			return _LoadingExp;
		}
		set
		{
			_LoadingExp = value;
		}
	}

	public double FreightExp
	{
		get
		{
			return _FreightExp;
		}
		set
		{
			_FreightExp = value;
		}
	}

	public double OtherExp
	{
		get
		{
			return _OtherExp;
		}
		set
		{
			_OtherExp = value;
		}
	}

	public string Product_Cost_Type
	{
		get
		{
			return _Product_Cost_Type;
		}
		set
		{
			_Product_Cost_Type = value;
		}
	}

	public string pos_code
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

	public int Supp_Account_id
	{
		get
		{
			return _Supp_Account_id;
		}
		set
		{
			_Supp_Account_id = value;
		}
	}

	public NameValueCollection UpdateR_Price
	{
		get
		{
			return _UpdateR_Price;
		}
		set
		{
			_UpdateR_Price = value;
		}
	}

	public DateTime CurrentDateTime
	{
		get
		{
			return _CurrentDateTime;
		}
		set
		{
			_CurrentDateTime = value;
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

	public bool DisableDate
	{
		get
		{
			return _DisableDate;
		}
		set
		{
			_DisableDate = value;
		}
	}

	public DataTable dtRFIDs
	{
		get
		{
			return _dtRFIDs;
		}
		set
		{
			_dtRFIDs = value;
		}
	}

	public string AttachmentName
	{
		get
		{
			return _attachment_name;
		}
		set
		{
			_attachment_name = value;
		}
	}

	public SupplierInvoice()
	{
		_IsAssembly = false;
		_IsProduction = false;
		_ExchangeRate = 1.0;
		_GRNSource = "";
		_GRNHoldingName = "";
		_AutoInsert = false;
		_DisableDate = false;
		_ActivityLog = new ActivityLog();
		lstProInventory = new List<ProductionInventory>();
	}

	public object CalculateInvoiceAmount()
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
			num += item.transfer_quantity * item.Gross_Unit_Price;
		}
		return num;
	}
}
