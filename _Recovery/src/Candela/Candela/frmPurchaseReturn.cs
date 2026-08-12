using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPurchaseReturn : Form, IGeneral, IReportsInterface
{
	private enum EnumDtlGrid
	{
		transaction_date,
		Product_Item_ID,
		Product_Id,
		Product,
		Product_Name,
		Size,
		Color,
		RPrice,
		Rate,
		Return_Qty,
		Return_Amount,
		Size_ID,
		Color_ID,
		UnitQty,
		Comments,
		Product_number,
		Size_Code,
		Color_Code,
		CostType,
		IsUserDefine,
		pro_Weight,
		BatchDetails,
		Delete,
		product_batch_no,
		expiry_date,
		product_ref_no,
		Discount,
		Product_Sampling,
		Product_scheme,
		Factor,
		Unit,
		Purchase_qty,
		Sale_Tax,
		Product_Discount_amount,
		Sale_Tax_Amount,
		Tax_At_Retail_Price,
		Net_Rate
	}

	private enum EnumAllGrid
	{
		return_id,
		Return_No,
		Return_Date,
		Return_Qty,
		Return_Amount,
		invoice_id,
		Ret_Batch_No,
		Invoice_No,
		Invoice_Date,
		batch_no,
		Invoice_Amount,
		supplier_id,
		comments,
		IsAssembly,
		Supplier_Name,
		ShowVoucher,
		shop_id
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtpReturnDate")]
	private DateTimePicker _dtpReturnDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblReturnDate")]
	private Label _lblReturnDate;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("lblBatchNo")]
	private Label _lblBatchNo;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("TabPgPurchaseReturn")]
	private TabPage _TabPgPurchaseReturn;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TabPurchaseReturn")]
	private TabControl _TabPurchaseReturn;

	[AccessedThroughProperty("txtReturnAmount")]
	private TextBox _txtReturnAmount;

	[AccessedThroughProperty("txtPurchaseReturnNo")]
	private TextBox _txtPurchaseReturnNo;

	[AccessedThroughProperty("lblReturnAmount")]
	private Label _lblReturnAmount;

	[AccessedThroughProperty("lblPurchaseReturnNo")]
	private Label _lblPurchaseReturnNo;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtInvoiceAmount")]
	private TextBox _txtInvoiceAmount;

	[AccessedThroughProperty("lblInvoiceAmount")]
	private Label _lblInvoiceAmount;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("txtInvBatchNo")]
	private TextBox _txtInvBatchNo;

	[AccessedThroughProperty("lblInvoiceBatchNo")]
	private Label _lblInvoiceBatchNo;

	[AccessedThroughProperty("lblInvoiceDate")]
	private Label _lblInvoiceDate;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("chkLastClosing")]
	private CheckBox _chkLastClosing;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("lblPurchaseInvNo")]
	private Label _lblPurchaseInvNo;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("lblInvoiceNo")]
	private Label _lblInvoiceNo;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("uiCtrlProductCode1")]
	private GridEX _uiCtrlProductCode1;

	[AccessedThroughProperty("cboPurchaseInv")]
	private MultiColumnCombo _cboPurchaseInv;

	[AccessedThroughProperty("chkShowAll")]
	private CheckBox _chkShowAll;

	[AccessedThroughProperty("btnReportNew")]
	private Button _btnReportNew;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtInvNo")]
	private TextBox _txtInvNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpInvTo")]
	private DateTimePicker _dtpInvTo;

	[AccessedThroughProperty("dtpInvFrom")]
	private DateTimePicker _dtpInvFrom;

	[AccessedThroughProperty("txtBatchFrom")]
	private TextBox _txtBatchFrom;

	[AccessedThroughProperty("txtBatchTo")]
	private TextBox _txtBatchTo;

	[AccessedThroughProperty("UiCtrlSessions1")]
	private uiCtrlSessions _UiCtrlSessions1;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkEnablePacksInPR")]
	private CheckBox _chkEnablePacksInPR;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

	[AccessedThroughProperty("btnGRN")]
	private ToolStripMenuItem _btnGRN;

	[AccessedThroughProperty("btnGRNMatrix")]
	private ToolStripMenuItem _btnGRNMatrix;

	[AccessedThroughProperty("btnGRNPosting")]
	private ToolStripMenuItem _btnGRNPosting;

	[AccessedThroughProperty("btnDefProducts")]
	private ToolStripMenuItem _btnDefProducts;

	[AccessedThroughProperty("btnSysConfig")]
	private ToolStripMenuItem _btnSysConfig;

	[AccessedThroughProperty("btnUser")]
	private ToolStripMenuItem _btnUser;

	[AccessedThroughProperty("btnGroupRight")]
	private ToolStripMenuItem _btnGroupRight;

	private NameValueCollection mobjControlList;

	private SuppPurchaseReturn mobjModel;

	private int intPkId;

	private int Mode;

	private string strDeletedIds;

	private int invoice_id;

	private bool blnWeightedPrice;

	private bool blnEditablePrice;

	private DateTime PrevRetDate;

	private double AddQty;

	private double ConvFactor;

	private double initialvalue;

	private bool blnFromPO;

	private bool Basic;

	private string MyVersion;

	private List<ProductControl> ListOfProducts;

	private SMSConfigurationDAL objdall;

	private DataTable dtDelete;

	public DataTable dtProductBatchDetail;

	internal virtual DateTimePicker dtpReturnDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReturnDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpReturnDate = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSupplier_SelectedIndexChanged;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged -= value2;
			}
			_cboSupplier = value;
			if (_cboSupplier != null)
			{
				_cboSupplier.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
		}
	}

	internal virtual Label lblReturnDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReturnDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReturnDate = value;
		}
	}

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
		}
	}

	internal virtual Label lblBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBatchNo = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			EventHandler value4 = grdAllRecords_DoubleClick;
			KeyEventHandler value5 = grdAllRecords_KeyDown;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.DoubleClick -= value4;
				_grdAllRecords.KeyDown -= value5;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.DoubleClick += value4;
				_grdAllRecords.KeyDown += value5;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
		}
	}

	internal virtual TabPage TabPgPurchaseReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPurchaseReturn = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual GridEX grdDtlRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdDtlRecords_RowDoubleClick;
			UpdatingCellEventHandler value3 = grdDtlRecords_UpdatingCell;
			CancelEventHandler value4 = grdDtlRecords_DeletingRecords;
			ColumnActionEventHandler value5 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value6 = grdDtlRecords_CellUpdated;
			CancelEventHandler value7 = grdDtlRecords_AddingRecord;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick -= value2;
				_grdDtlRecords.UpdatingCell -= value3;
				_grdDtlRecords.DeletingRecords -= value4;
				_grdDtlRecords.ColumnButtonClick -= value5;
				_grdDtlRecords.CellUpdated -= value6;
				_grdDtlRecords.AddingRecord -= value7;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.RowDoubleClick += value2;
				_grdDtlRecords.UpdatingCell += value3;
				_grdDtlRecords.DeletingRecords += value4;
				_grdDtlRecords.ColumnButtonClick += value5;
				_grdDtlRecords.CellUpdated += value6;
				_grdDtlRecords.AddingRecord += value7;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
		}
	}

	internal virtual CheckBox chkKeepFocus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkKeepFocus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkKeepFocus_CheckedChanged;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged -= value2;
			}
			_chkKeepFocus = value;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual TabControl TabPurchaseReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPurchaseReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = TabPurchaseReturn_MouseDown;
			EventHandler value3 = tabPurchaseReturn_Click;
			if (_TabPurchaseReturn != null)
			{
				_TabPurchaseReturn.MouseDown -= value2;
				_TabPurchaseReturn.Click -= value3;
			}
			_TabPurchaseReturn = value;
			if (_TabPurchaseReturn != null)
			{
				_TabPurchaseReturn.MouseDown += value2;
				_TabPurchaseReturn.Click += value3;
			}
		}
	}

	internal virtual TextBox txtReturnAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReturnAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReturnAmount = value;
		}
	}

	internal virtual TextBox txtPurchaseReturnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseReturnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchaseReturnNo = value;
		}
	}

	internal virtual Label lblReturnAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReturnAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReturnAmount = value;
		}
	}

	internal virtual Label lblPurchaseReturnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchaseReturnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchaseReturnNo = value;
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual TextBox txtInvoiceAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceAmount = value;
		}
	}

	internal virtual Label lblInvoiceAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceAmount = value;
		}
	}

	internal virtual DateTimePicker dtpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDate = value;
		}
	}

	internal virtual TextBox txtInvBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvBatchNo = value;
		}
	}

	internal virtual Label lblInvoiceBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceBatchNo = value;
		}
	}

	internal virtual Label lblInvoiceDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceDate = value;
		}
	}

	internal virtual CheckBox chkProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged -= value2;
			}
			_chkProductDetail = value;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual Label lblSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplierRecords = value;
		}
	}

	internal virtual CheckBox chkLastClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLastClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLastClosing_CheckedChanged;
			if (_chkLastClosing != null)
			{
				_chkLastClosing.CheckedChanged -= value2;
			}
			_chkLastClosing = value;
			if (_chkLastClosing != null)
			{
				_chkLastClosing.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSupplierRecords_SelectedIndexChanged;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged -= value2;
			}
			_cboSupplierRecords = value;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblPurchaseInvNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchaseInvNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchaseInvNo = value;
		}
	}

	internal virtual TextBox txtInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNo = value;
		}
	}

	internal virtual Label lblInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceNo = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual GridEX uiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiCtrlProductCode1 = value;
		}
	}

	internal virtual MultiColumnCombo cboPurchaseInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPurchaseInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPurchaseInv_ValueChanged;
			if (_cboPurchaseInv != null)
			{
				_cboPurchaseInv.ValueChanged -= value2;
			}
			_cboPurchaseInv = value;
			if (_cboPurchaseInv != null)
			{
				_cboPurchaseInv.ValueChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkShowAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowAll = value;
		}
	}

	internal virtual Button btnReportNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReportNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportNew_Click;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click -= value2;
			}
			_btnReportNew = value;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click += value2;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual TextBox txtInvNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvNo = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual DateTimePicker dtpInvTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpInvTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpInvTo = value;
		}
	}

	internal virtual DateTimePicker dtpInvFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpInvFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpInvFrom = value;
		}
	}

	internal virtual TextBox txtBatchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchFrom_KeyPress;
			EventHandler value3 = txtBatchFrom_Leave;
			EventHandler value4 = txtBatchFrom_GotFocus;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.KeyPress -= value2;
				_txtBatchFrom.Leave -= value3;
				_txtBatchFrom.GotFocus -= value4;
			}
			_txtBatchFrom = value;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.KeyPress += value2;
				_txtBatchFrom.Leave += value3;
				_txtBatchFrom.GotFocus += value4;
			}
		}
	}

	internal virtual TextBox txtBatchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchFrom_KeyPress;
			EventHandler value3 = txtBatchFrom_GotFocus;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.KeyPress -= value2;
				_txtBatchTo.GotFocus -= value3;
			}
			_txtBatchTo = value;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.KeyPress += value2;
				_txtBatchTo.GotFocus += value3;
			}
		}
	}

	internal virtual uiCtrlSessions UiCtrlSessions1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlSessions1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlSessions.UpdateData obj = UiCtrlSessions1_GetUpdatedData;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData -= obj;
			}
			_UiCtrlSessions1 = value;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData += obj;
			}
		}
	}

	internal virtual CheckBox chkDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDiscount_CheckedChanged;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged -= value2;
			}
			_chkDiscount = value;
			if (_chkDiscount != null)
			{
				_chkDiscount.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkEnablePacksInPR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnablePacksInPR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnablePacksInPR = value;
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSupplier_Click;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click -= value2;
			}
			_btnSupplier = value;
			if (_btnSupplier != null)
			{
				_btnSupplier.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRN_Click;
			if (_btnGRN != null)
			{
				_btnGRN.Click -= value2;
			}
			_btnGRN = value;
			if (_btnGRN != null)
			{
				_btnGRN.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNMatrix
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNMatrix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNMatarix_Click;
			if (_btnGRNMatrix != null)
			{
				_btnGRNMatrix.Click -= value2;
			}
			_btnGRNMatrix = value;
			if (_btnGRNMatrix != null)
			{
				_btnGRNMatrix.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGRNPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGRNPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGRNPosting_Click;
			if (_btnGRNPosting != null)
			{
				_btnGRNPosting.Click -= value2;
			}
			_btnGRNPosting = value;
			if (_btnGRNPosting != null)
			{
				_btnGRNPosting.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnDefProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefProducts_Click;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click -= value2;
			}
			_btnDefProducts = value;
			if (_btnDefProducts != null)
			{
				_btnDefProducts.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSysConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSysConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSysConfig_Click;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click -= value2;
			}
			_btnSysConfig = value;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUser_Click;
			if (_btnUser != null)
			{
				_btnUser.Click -= value2;
			}
			_btnUser = value;
			if (_btnUser != null)
			{
				_btnUser.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnGroupRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGroupRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGroupRights_Click;
			if (_btnGroupRight != null)
			{
				_btnGroupRight.Click -= value2;
			}
			_btnGroupRight = value;
			if (_btnGroupRight != null)
			{
				_btnGroupRight.Click += value2;
			}
		}
	}

	public frmPurchaseReturn()
	{
		base.Activated += frmPurchaseReturn_Activated;
		base.KeyDown += frmPurchaseReturn_KeyDown;
		base.Load += frmPurchaseReturn_Load;
		base.FormClosing += frmPurchaseReturn_FormClosing;
		__ENCAddToList(this);
		strDeletedIds = "";
		AddQty = 0.0;
		blnFromPO = false;
		Basic = false;
		MyVersion = string.Empty;
		ListOfProducts = new List<ProductControl>();
		objdall = new SMSConfigurationDAL();
		dtProductBatchDetail = null;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPurchaseReturn));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblReturnDate = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.lblBatchNo = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkShowAll = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtInvNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtBatchFrom = new System.Windows.Forms.TextBox();
		this.txtBatchTo = new System.Windows.Forms.TextBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dtpInvTo = new System.Windows.Forms.DateTimePicker();
		this.dtpInvFrom = new System.Windows.Forms.DateTimePicker();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.chkLastClosing = new System.Windows.Forms.CheckBox();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.TabPgPurchaseReturn = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.chkEnablePacksInPR = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.UiCtrlSessions1 = new Candela.uiCtrlSessions();
		this.btnReportNew = new System.Windows.Forms.Button();
		this.cboPurchaseInv = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.lblPurchaseInvNo = new System.Windows.Forms.Label();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.txtInvBatchNo = new System.Windows.Forms.TextBox();
		this.lblInvoiceBatchNo = new System.Windows.Forms.Label();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.lblInvoiceNo = new System.Windows.Forms.Label();
		this.txtInvoiceAmount = new System.Windows.Forms.TextBox();
		this.lblInvoiceAmount = new System.Windows.Forms.Label();
		this.lblInvoiceDate = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtReturnAmount = new System.Windows.Forms.TextBox();
		this.txtPurchaseReturnNo = new System.Windows.Forms.TextBox();
		this.lblReturnAmount = new System.Windows.Forms.Label();
		this.lblPurchaseReturnNo = new System.Windows.Forms.Label();
		this.TabPurchaseReturn = new System.Windows.Forms.TabControl();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRN = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNMatrix = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGroupRight = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNPosting = new System.Windows.Forms.ToolStripMenuItem();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabPgPurchaseReturn.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPurchaseInv).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPurchaseReturn.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpReturnDate;
		System.Drawing.Point location = new System.Drawing.Point(81, 75);
		dateTimePicker.Location = location;
		this.dtpReturnDate.Name = "dtpReturnDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpReturnDate;
		System.Drawing.Size size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpReturnDate.TabIndex = 2;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(81, 22);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 0;
		System.Windows.Forms.TextBox textBox = this.txtBatchNo;
		location = new System.Drawing.Point(81, 49);
		textBox.Location = location;
		this.txtBatchNo.MaxLength = 50;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox2 = this.txtBatchNo;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label = this.lblReturnDate;
		location = new System.Drawing.Point(24, 79);
		label.Location = location;
		this.lblReturnDate.Name = "lblReturnDate";
		System.Windows.Forms.Label label2 = this.lblReturnDate;
		size = new System.Drawing.Size(35, 15);
		label2.Size = size;
		this.lblReturnDate.TabIndex = 10;
		this.lblReturnDate.Text = "Date";
		System.Windows.Forms.Label label3 = this.lblSupplier;
		location = new System.Drawing.Point(24, 25);
		label3.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label4 = this.lblSupplier;
		size = new System.Drawing.Size(55, 15);
		label4.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.Label label5 = this.lblBatchNo;
		location = new System.Drawing.Point(24, 52);
		label5.Location = location;
		this.lblBatchNo.Name = "lblBatchNo";
		System.Windows.Forms.Label label6 = this.lblBatchNo;
		size = new System.Drawing.Size(55, 14);
		label6.Size = size;
		this.lblBatchNo.TabIndex = 10;
		this.lblBatchNo.Text = "Batch No";
		this.GroupBox7.Controls.Add(this.chkShowAll);
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(8, 91);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(1006, 438);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.chkShowAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowAll;
		location = new System.Drawing.Point(817, 14);
		checkBox.Location = location;
		this.chkShowAll.Name = "chkShowAll";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowAll;
		size = new System.Drawing.Size(183, 17);
		checkBox2.Size = size;
		this.chkShowAll.TabIndex = 7;
		this.chkShowAll.Text = "Show Assembly Purchase Return";
		this.chkShowAll.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(997, 392);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(807, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabpgRecords.Controls.Add(this.GroupBox6);
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.txtInvNo);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.GroupBox3);
		this.GroupBox6.Controls.Add(this.GroupBox5);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.chkLastClosing);
		this.GroupBox6.Controls.Add(this.cboSupplierRecords);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 79);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 12;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnSearch;
		location = new System.Drawing.Point(795, 20);
		button21.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button22 = this.btnSearch;
		size = new System.Drawing.Size(122, 41);
		button22.Size = size;
		this.btnSearch.TabIndex = 38;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtInvNo;
		location = new System.Drawing.Point(688, 34);
		textBox3.Location = location;
		this.txtInvNo.Name = "txtInvNo";
		System.Windows.Forms.TextBox textBox4 = this.txtInvNo;
		size = new System.Drawing.Size(101, 20);
		textBox4.Size = size;
		this.txtInvNo.TabIndex = 37;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(688, 16);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(101, 16);
		label8.Size = size;
		this.Label1.TabIndex = 42;
		this.Label1.Text = "Return No";
		this.GroupBox3.Controls.Add(this.txtBatchFrom);
		this.GroupBox3.Controls.Add(this.txtBatchTo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(503, 13);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(179, 48);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 40;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox5 = this.txtBatchFrom;
		location = new System.Drawing.Point(8, 22);
		textBox5.Location = location;
		this.txtBatchFrom.MaxLength = 0;
		this.txtBatchFrom.Name = "txtBatchFrom";
		System.Windows.Forms.TextBox textBox6 = this.txtBatchFrom;
		size = new System.Drawing.Size(78, 20);
		textBox6.Size = size;
		this.txtBatchFrom.TabIndex = 39;
		this.txtBatchFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox7 = this.txtBatchTo;
		location = new System.Drawing.Point(92, 22);
		textBox7.Location = location;
		this.txtBatchTo.MaxLength = 0;
		this.txtBatchTo.Name = "txtBatchTo";
		System.Windows.Forms.TextBox textBox8 = this.txtBatchTo;
		size = new System.Drawing.Size(78, 20);
		textBox8.Size = size;
		this.txtBatchTo.TabIndex = 40;
		this.txtBatchTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox5.Controls.Add(this.dtpInvTo);
		this.GroupBox5.Controls.Add(this.dtpInvFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(265, 13);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(228, 48);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 39;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		this.dtpInvTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpInvTo;
		location = new System.Drawing.Point(118, 19);
		dateTimePicker3.Location = location;
		this.dtpInvTo.Name = "dtpInvTo";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpInvTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker4.Size = size;
		this.dtpInvTo.TabIndex = 34;
		this.dtpInvFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpInvFrom;
		location = new System.Drawing.Point(6, 19);
		dateTimePicker5.Location = location;
		this.dtpInvFrom.Name = "dtpInvFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpInvFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker6.Size = size;
		this.dtpInvFrom.TabIndex = 33;
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblSupplierRecords;
		location = new System.Drawing.Point(16, 20);
		label9.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label10 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label10.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		this.chkLastClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkLastClosing;
		location = new System.Drawing.Point(67, 44);
		checkBox3.Location = location;
		this.chkLastClosing.Name = "chkLastClosing";
		System.Windows.Forms.CheckBox checkBox4 = this.chkLastClosing;
		size = new System.Drawing.Size(188, 17);
		checkBox4.Size = size;
		this.chkLastClosing.TabIndex = 3;
		this.chkLastClosing.Text = "Display Records After Last Closing";
		this.chkLastClosing.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSupplierRecords;
		location = new System.Drawing.Point(67, 17);
		comboBox3.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSupplierRecords;
		size = new System.Drawing.Size(188, 21);
		comboBox4.Size = size;
		this.cboSupplierRecords.TabIndex = 0;
		this.TabPgPurchaseReturn.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseReturn.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseReturn.Controls.Add(this.GroupBox4);
		this.TabPgPurchaseReturn.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPurchaseReturn = this.TabPgPurchaseReturn;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseReturn.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseReturn2 = this.TabPgPurchaseReturn;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseReturn2.Margin = margin;
		this.TabPgPurchaseReturn.Name = "TabPgPurchaseReturn";
		System.Windows.Forms.TabPage tabPgPurchaseReturn3 = this.TabPgPurchaseReturn;
		size = new System.Drawing.Size(1020, 530);
		tabPgPurchaseReturn3.Size = size;
		this.TabPgPurchaseReturn.TabIndex = 0;
		this.TabPgPurchaseReturn.Text = "Purchase Return";
		this.TabPgPurchaseReturn.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(9, 225);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1003, 303);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX3.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecords;
		size = new System.Drawing.Size(994, 260);
		gridEX4.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(985, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.gboxProduct.Controls.Add(this.chkEnablePacksInPR);
		this.gboxProduct.Controls.Add(this.chkDiscount);
		this.gboxProduct.Controls.Add(this.UiCtrlSessions1);
		this.gboxProduct.Controls.Add(this.btnReportNew);
		this.gboxProduct.Controls.Add(this.cboPurchaseInv);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.lblPurchaseInvNo);
		this.gboxProduct.Controls.Add(this.chkProductDetail);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.gboxProduct;
		location = new System.Drawing.Point(9, 139);
		groupBox11.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox12 = this.gboxProduct;
		size = new System.Drawing.Size(1000, 80);
		groupBox12.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		System.Windows.Forms.CheckBox checkBox5 = this.chkEnablePacksInPR;
		location = new System.Drawing.Point(639, 19);
		checkBox5.Location = location;
		this.chkEnablePacksInPR.Name = "chkEnablePacksInPR";
		System.Windows.Forms.CheckBox checkBox6 = this.chkEnablePacksInPR;
		size = new System.Drawing.Size(193, 22);
		checkBox6.Size = size;
		this.chkEnablePacksInPR.TabIndex = 37;
		this.chkEnablePacksInPR.Tag = "";
		this.chkEnablePacksInPR.Text = "Enable Packs";
		this.chkEnablePacksInPR.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDiscount;
		location = new System.Drawing.Point(639, 49);
		checkBox7.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDiscount;
		size = new System.Drawing.Size(226, 17);
		checkBox8.Size = size;
		this.chkDiscount.TabIndex = 13;
		this.chkDiscount.Text = "Show Discount and Sales Tax Detail";
		this.chkDiscount.UseVisualStyleBackColor = true;
		this.UiCtrlSessions1.Action = null;
		this.UiCtrlSessions1.DispatchProducts = null;
		Candela.uiCtrlSessions uiCtrlSessions2 = this.UiCtrlSessions1;
		location = new System.Drawing.Point(402, 43);
		uiCtrlSessions2.Location = location;
		this.UiCtrlSessions1.Name = "UiCtrlSessions1";
		this.UiCtrlSessions1.PhysicalInvChecks = null;
		this.UiCtrlSessions1.ResetPhysical = false;
		Candela.uiCtrlSessions uiCtrlSessions3 = this.UiCtrlSessions1;
		size = new System.Drawing.Size(147, 29);
		uiCtrlSessions3.Size = size;
		this.UiCtrlSessions1.STRAction = null;
		this.UiCtrlSessions1.SupplierInvoice = null;
		this.UiCtrlSessions1.TabIndex = 22;
		this.UiCtrlSessions1.TblUpdates = null;
		this.UiCtrlSessions1.UseFor = "Purchase Return";
		this.btnReportNew.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnReportNew.Image = (System.Drawing.Image)resources.GetObject("btnReportNew.Image");
		System.Windows.Forms.Button button23 = this.btnReportNew;
		location = new System.Drawing.Point(358, 40);
		button23.Location = location;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.Button button24 = this.btnReportNew;
		size = new System.Drawing.Size(38, 32);
		button24.Size = size;
		this.btnReportNew.TabIndex = 21;
		this.btnReportNew.TabStop = false;
		this.btnReportNew.Tag = "HideText";
		this.btnReportNew.Text = " ";
		this.btnReportNew.UseVisualStyleBackColor = true;
		gridEXLayout.LayoutString = resources.GetString("cboPurchaseInv_DesignTimeLayout.LayoutString");
		this.cboPurchaseInv.DesignTimeLayout = gridEXLayout;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboPurchaseInv;
		location = new System.Drawing.Point(134, 46);
		multiColumnCombo.Location = location;
		this.cboPurchaseInv.Name = "cboPurchaseInv";
		this.cboPurchaseInv.SelectedIndex = -1;
		this.cboPurchaseInv.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboPurchaseInv;
		size = new System.Drawing.Size(215, 20);
		multiColumnCombo2.Size = size;
		this.cboPurchaseInv.TabIndex = 20;
		this.cboPurchaseInv.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(134, 16);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(215, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 19;
		this.uiCtrlProductCode.Tag = "";
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label11 = this.lblPurchaseInvNo;
		location = new System.Drawing.Point(24, 46);
		label11.Location = location;
		this.lblPurchaseInvNo.Name = "lblPurchaseInvNo";
		System.Windows.Forms.Label label12 = this.lblPurchaseInvNo;
		size = new System.Drawing.Size(115, 19);
		label12.Size = size;
		this.lblPurchaseInvNo.TabIndex = 16;
		this.lblPurchaseInvNo.Text = "Purchase Invoice No";
		this.chkProductDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductDetail;
		location = new System.Drawing.Point(871, 49);
		checkBox9.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductDetail;
		size = new System.Drawing.Size(123, 17);
		checkBox10.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkKeepFocus;
		location = new System.Drawing.Point(487, 22);
		checkBox11.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox12 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox12.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkHoldProduct;
		location = new System.Drawing.Point(358, 22);
		checkBox13.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox14 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox14.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.lblProduct;
		location = new System.Drawing.Point(23, 21);
		label13.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label14 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox4.Controls.Add(this.dtpDate);
		this.GroupBox4.Controls.Add(this.txtInvBatchNo);
		this.GroupBox4.Controls.Add(this.lblInvoiceBatchNo);
		this.GroupBox4.Controls.Add(this.txtInvoiceNo);
		this.GroupBox4.Controls.Add(this.lblInvoiceNo);
		this.GroupBox4.Controls.Add(this.txtInvoiceAmount);
		this.GroupBox4.Controls.Add(this.lblInvoiceAmount);
		this.GroupBox4.Controls.Add(this.lblInvoiceDate);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(692, 6);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(317, 129);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Selected Purchase Invoice";
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpDate;
		location = new System.Drawing.Point(108, 73);
		dateTimePicker7.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker8.Size = size;
		this.dtpDate.TabIndex = 2;
		this.dtpDate.Tag = "ReadOnly";
		System.Windows.Forms.TextBox textBox9 = this.txtInvBatchNo;
		location = new System.Drawing.Point(108, 99);
		textBox9.Location = location;
		this.txtInvBatchNo.MaxLength = 50;
		this.txtInvBatchNo.Name = "txtInvBatchNo";
		System.Windows.Forms.TextBox textBox10 = this.txtInvBatchNo;
		size = new System.Drawing.Size(122, 20);
		textBox10.Size = size;
		this.txtInvBatchNo.TabIndex = 1;
		this.txtInvBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label15 = this.lblInvoiceBatchNo;
		location = new System.Drawing.Point(29, 102);
		label15.Location = location;
		this.lblInvoiceBatchNo.Name = "lblInvoiceBatchNo";
		System.Windows.Forms.Label label16 = this.lblInvoiceBatchNo;
		size = new System.Drawing.Size(76, 17);
		label16.Size = size;
		this.lblInvoiceBatchNo.TabIndex = 10;
		this.lblInvoiceBatchNo.Text = "Batch No";
		System.Windows.Forms.TextBox textBox11 = this.txtInvoiceNo;
		location = new System.Drawing.Point(108, 22);
		textBox11.Location = location;
		this.txtInvoiceNo.MaxLength = 50;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		System.Windows.Forms.TextBox textBox12 = this.txtInvoiceNo;
		size = new System.Drawing.Size(122, 20);
		textBox12.Size = size;
		this.txtInvoiceNo.TabIndex = 1;
		this.txtInvoiceNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label17 = this.lblInvoiceNo;
		location = new System.Drawing.Point(26, 24);
		label17.Location = location;
		this.lblInvoiceNo.Name = "lblInvoiceNo";
		System.Windows.Forms.Label label18 = this.lblInvoiceNo;
		size = new System.Drawing.Size(90, 19);
		label18.Size = size;
		this.lblInvoiceNo.TabIndex = 10;
		this.lblInvoiceNo.Text = "Invoice No";
		System.Windows.Forms.TextBox textBox13 = this.txtInvoiceAmount;
		location = new System.Drawing.Point(108, 48);
		textBox13.Location = location;
		this.txtInvoiceAmount.MaxLength = 50;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		System.Windows.Forms.TextBox textBox14 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(122, 20);
		textBox14.Size = size;
		this.txtInvoiceAmount.TabIndex = 1;
		this.txtInvoiceAmount.Tag = "ReadOnly";
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label19 = this.lblInvoiceAmount;
		location = new System.Drawing.Point(26, 50);
		label19.Location = location;
		this.lblInvoiceAmount.Name = "lblInvoiceAmount";
		System.Windows.Forms.Label label20 = this.lblInvoiceAmount;
		size = new System.Drawing.Size(90, 19);
		label20.Size = size;
		this.lblInvoiceAmount.TabIndex = 10;
		this.lblInvoiceAmount.Text = "Invoice Amount";
		System.Windows.Forms.Label label21 = this.lblInvoiceDate;
		location = new System.Drawing.Point(29, 77);
		label21.Location = location;
		this.lblInvoiceDate.Name = "lblInvoiceDate";
		System.Windows.Forms.Label label22 = this.lblInvoiceDate;
		size = new System.Drawing.Size(32, 15);
		label22.Size = size;
		this.lblInvoiceDate.TabIndex = 10;
		this.lblInvoiceDate.Text = "Date";
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpReturnDate);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.txtReturnAmount);
		this.GroupBox1.Controls.Add(this.txtPurchaseReturnNo);
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.lblReturnDate);
		this.GroupBox1.Controls.Add(this.lblReturnAmount);
		this.GroupBox1.Controls.Add(this.lblPurchaseReturnNo);
		this.GroupBox1.Controls.Add(this.lblBatchNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox15.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(677, 129);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label23 = this.lblComments;
		location = new System.Drawing.Point(359, 79);
		label23.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label24 = this.lblComments;
		size = new System.Drawing.Size(80, 15);
		label24.Size = size;
		this.lblComments.TabIndex = 21;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox15 = this.txtComments;
		location = new System.Drawing.Point(468, 76);
		textBox15.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox16 = this.txtComments;
		size = new System.Drawing.Size(153, 41);
		textBox16.Size = size;
		this.txtComments.TabIndex = 20;
		System.Windows.Forms.TextBox textBox17 = this.txtReturnAmount;
		location = new System.Drawing.Point(468, 49);
		textBox17.Location = location;
		this.txtReturnAmount.MaxLength = 50;
		this.txtReturnAmount.Name = "txtReturnAmount";
		System.Windows.Forms.TextBox textBox18 = this.txtReturnAmount;
		size = new System.Drawing.Size(153, 20);
		textBox18.Size = size;
		this.txtReturnAmount.TabIndex = 1;
		this.txtReturnAmount.Tag = "ReadOnly";
		this.txtReturnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtPurchaseReturnNo;
		location = new System.Drawing.Point(468, 22);
		textBox19.Location = location;
		this.txtPurchaseReturnNo.MaxLength = 10;
		this.txtPurchaseReturnNo.Name = "txtPurchaseReturnNo";
		System.Windows.Forms.TextBox textBox20 = this.txtPurchaseReturnNo;
		size = new System.Drawing.Size(153, 20);
		textBox20.Size = size;
		this.txtPurchaseReturnNo.TabIndex = 1;
		this.txtPurchaseReturnNo.Tag = "IsRequired";
		System.Windows.Forms.Label label25 = this.lblReturnAmount;
		location = new System.Drawing.Point(359, 52);
		label25.Location = location;
		this.lblReturnAmount.Name = "lblReturnAmount";
		System.Windows.Forms.Label label26 = this.lblReturnAmount;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblReturnAmount.TabIndex = 10;
		this.lblReturnAmount.Text = "Return Amount";
		System.Windows.Forms.Label label27 = this.lblPurchaseReturnNo;
		location = new System.Drawing.Point(359, 25);
		label27.Location = location;
		this.lblPurchaseReturnNo.Name = "lblPurchaseReturnNo";
		System.Windows.Forms.Label label28 = this.lblPurchaseReturnNo;
		size = new System.Drawing.Size(112, 17);
		label28.Size = size;
		this.lblPurchaseReturnNo.TabIndex = 10;
		this.lblPurchaseReturnNo.Text = "Purchase Return No";
		this.TabPurchaseReturn.Controls.Add(this.TabPgPurchaseReturn);
		this.TabPurchaseReturn.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabPurchaseReturn = this.TabPurchaseReturn;
		location = new System.Drawing.Point(0, 0);
		tabPurchaseReturn.Location = location;
		System.Windows.Forms.TabControl tabPurchaseReturn2 = this.TabPurchaseReturn;
		margin = new System.Windows.Forms.Padding(0);
		tabPurchaseReturn2.Margin = margin;
		this.TabPurchaseReturn.Name = "TabPurchaseReturn";
		System.Windows.Forms.TabControl tabPurchaseReturn3 = this.TabPurchaseReturn;
		location = new System.Drawing.Point(0, 0);
		tabPurchaseReturn3.Padding = location;
		this.TabPurchaseReturn.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPurchaseReturn4 = this.TabPurchaseReturn;
		size = new System.Drawing.Size(1028, 556);
		tabPurchaseReturn4.Size = size;
		this.TabPurchaseReturn.TabIndex = 11;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(666, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 61;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.btnSupplier, this.btnGRN, this.btnGRNMatrix, this.btnGRNPosting, this.btnDefProducts, this.btnSysConfig, this.btnUser, this.btnGroupRight });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnSupplier.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSupplier.Name = "btnSupplier";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnSupplier;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem.Size = size;
		this.btnSupplier.Text = "Supplier";
		this.btnGRN.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRN.Name = "btnGRN";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnGRN;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem2.Size = size;
		this.btnGRN.Text = "GRN";
		this.btnGRNMatrix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNMatrix.Name = "btnGRNMatrix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnGRNMatrix;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem3.Size = size;
		this.btnGRNMatrix.Text = "GRN Matrix";
		this.btnDefProducts.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefProducts.Name = "btnDefProducts";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnDefProducts;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem4.Size = size;
		this.btnDefProducts.Text = "Product Definition";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnSysConfig;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem5.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.btnUser.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUser.Name = "btnUser";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnUser;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem6.Size = size;
		this.btnUser.Text = "Security Users";
		this.btnGroupRight.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGroupRight.Name = "btnGroupRight";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnGroupRight;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem7.Size = size;
		this.btnGroupRight.Text = "Group Rights";
		this.btnGRNPosting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNPosting.Name = "btnGRNPosting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnGRNPosting;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem8.Size = size;
		this.btnGRNPosting.Text = "Goods Receipts Posting";
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPurchaseReturn);
		this.KeyPreview = true;
		this.Name = "frmPurchaseReturn";
		this.Text = "Purchase  Return";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.TabPgPurchaseReturn.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPurchaseInv).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPurchaseReturn.ResumeLayout(false);
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void FunAddBarCodePramaters(bool isPrintPreview, double LeftMargin, double RightMargin, double TopMargin)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\rptZebraLabels.rpt");
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			if (!isPrintPreview)
			{
				hashtable2.Add("Print Option", "P");
			}
			hashtable2.Add("Left Margin", LeftMargin);
			hashtable2.Add("Right Margin", RightMargin);
			hashtable2.Add("Top Margin", TopMargin);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.invoice_id);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchase.rpt");
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].FormatString = "";
					grdAllRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[1].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.TotalRow = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[14].Visible = true;
				int num5 = grdAllRecords.RootTable.Columns.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num6].Width = 100;
					num6++;
				}
				grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[4].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[10].Visible = true;
					grdAllRecords.RootTable.Columns[4].Visible = true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				txtPurchaseReturnNo.Enabled = true;
				cboPurchaseInv.Enabled = true;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				cboSupplier.Enabled = true;
				txtPurchaseReturnNo.Enabled = true;
				cboPurchaseInv.Enabled = true;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
					UiCtrlGridBar2.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnPrint.Enabled = true;
					UiCtrlGridBar2.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
					UiCtrlGridBar2.btnExport.Enabled = false;
					UiCtrlGridBar1.btnCSV.Enabled = false;
					UiCtrlGridBar2.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnExport.Enabled = true;
					UiCtrlGridBar2.btnExport.Enabled = true;
				}
				chkEnablePacksInPR.Enabled = true;
				chkEnablePacksInPR.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePacksInPR").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				cboSupplier.Enabled = true;
				cboPurchaseInv.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
					btnSave.Enabled = false;
					btnNew.Enabled = true;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnCancel.Enabled = false;
					btnDelete.Enabled = false;
				}
				else
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = true;
					btnCancel.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReportNew.Enabled = false;
					UiCtrlGridBar1.btnPrint.Enabled = false;
					UiCtrlGridBar2.btnPrint.Enabled = false;
				}
				else
				{
					btnReportNew.Enabled = true;
					UiCtrlGridBar1.btnPrint.Enabled = true;
					UiCtrlGridBar2.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
					UiCtrlGridBar2.btnExport.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnExport.Enabled = true;
					UiCtrlGridBar2.btnExport.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				chkEnablePacksInPR.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["Disable Date"] != null)
			{
				dtpReturnDate.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				Mode = 1;
				if (TabPurchaseReturn.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new PurchaseReturnDAL().Deleted(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-PR-003;SMS-PR-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[9], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[10], AggregateFunction.Sum)))) + ";?BatchNo?=" + Conversions.ToString(mobjModel.return_batchno) + "", mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						int num = grdDtlRecords.Row;
						GetAllRecords();
						ShowDetail();
						if (num > grdDtlRecords.RowCount - 1)
						{
							num = grdDtlRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdDtlRecords.Row = num;
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		DataTable all = new SupplierDAL().GetAll("DeActive");
		DataRow dataRow = all.NewRow();
		dataRow["Supplier ID"] = 0;
		dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		cboSupplier.DisplayMember = "Supplier Name";
		cboSupplier.ValueMember = "Supplier ID";
		cboSupplier.DataSource = all;
		DataTable all2 = new SupplierDAL().GetAll();
		DataRow dataRow2 = all2.NewRow();
		dataRow2["Supplier ID"] = 0;
		dataRow2["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all2.Rows.InsertAt(dataRow2, 0);
		cboSupplierRecords.DisplayMember = "Supplier Name";
		cboSupplierRecords.ValueMember = "Supplier ID";
		cboSupplierRecords.DataSource = all2;
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		try
		{
			DateTime return_date = default(DateTime);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type"), "1", TextCompare: false) == 0)
			{
				return_date = Conversions.ToDate(Conversions.ToString(dtpReturnDate.Value.Date) + " " + CBOCollectionDAL.GetServerDateTime().ToShortTimeString());
			}
			mobjModel = new SuppPurchaseReturn();
			SuppPurchaseReturn suppPurchaseReturn = mobjModel;
			if (Mode == 0)
			{
				suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			suppPurchaseReturn.return_id = Conversions.ToInteger(Interaction.IIf(Mode == 0, 0, intPkId));
			suppPurchaseReturn.invoice_id = Conversions.ToString(invoice_id);
			suppPurchaseReturn.return_batchno = Conversions.ToInteger(Interaction.IIf(Mode == 0, CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return), Strings.Trim(txtBatchNo.Text)));
			suppPurchaseReturn.return_no = Strings.Trim(txtPurchaseReturnNo.Text);
			suppPurchaseReturn.return_date = return_date;
			suppPurchaseReturn.prev_return_date = Conversions.ToDate(Interaction.IIf(Mode == 0, dtpReturnDate.Value.Date, PrevRetDate));
			string s = txtReturnAmount.Text;
			SuppPurchaseReturn suppPurchaseReturn2 = suppPurchaseReturn;
			double result = suppPurchaseReturn2.return_amount;
			double.TryParse(s, out result);
			suppPurchaseReturn2.return_amount = result;
			suppPurchaseReturn.return_amount *= -1.0;
			suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
			suppPurchaseReturn.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
			suppPurchaseReturn.comments = Strings.Trim(txtComments.Text);
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				suppPurchaseReturn.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				suppPurchaseReturn.DeletedIDs = strDeletedIds.Remove(0, 1);
			}
			dataTable = (DataTable)grdDtlRecords.DataSource;
			if (Mode == 0)
			{
				dataTable.AcceptChanges();
				FillDetail(ref mobjModel, dataTable, "New");
			}
			else
			{
				dataTable2 = dataTable.GetChanges(DataRowState.Modified);
				dataTable3 = dataTable.GetChanges(DataRowState.Added);
				if ((dataTable2 != null && dataTable2.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref mobjModel, dataTable2, "Modified");
				}
				if ((dataTable3 != null && dataTable3.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref mobjModel, dataTable3, "Added");
				}
				if (dataTable2 == null)
				{
					dataTable.AcceptChanges();
					FillDetail(ref mobjModel, dataTable, "Modified");
				}
			}
			suppPurchaseReturn.dtBatchDetails = dtProductBatchDetail;
			suppPurchaseReturn.User = ModUtlVariables.gObjUserInfo;
			suppPurchaseReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.ActivityLog.ScreenTitle = TabPgPurchaseReturn.Text;
			suppPurchaseReturn.ActivityLog.LogGroup = "Purchase";
			suppPurchaseReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			suppPurchaseReturn.ActivityLog.Source = "Purchase Return";
			suppPurchaseReturn = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetail(ref SuppPurchaseReturn mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SuppPurchaseReturn suppPurchaseReturn = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RowState, "Modified", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])), 1, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])), 0, TextCompare: false)) ? true : false)
					{
						if (mObjModel.DeletedIDs.Length == 0)
						{
							mObjModel.DeletedIDs = Conversions.ToString(dtSet.Rows[num2]["Product_Item_ID"]);
						}
						else
						{
							mObjModel.DeletedIDs = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(mObjModel.DeletedIDs + ",", dtSet.Rows[num2]["Product_Item_ID"]));
						}
					}
					else
					{
						suppPurchaseReturn.ProInv = new ProductionInventory();
						suppPurchaseReturn.ProInv.transaction_date = dtpReturnDate.Value;
						suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Item_ID"]));
						suppPurchaseReturn.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound) * -1.0;
						suppPurchaseReturn.ProInv.comments = dtSet.Rows[num2]["Comments"].ToString();
						suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
						suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
						suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["N Rate"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["N Rate"])))), 6);
						suppPurchaseReturn.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Rate"])), 6);
						suppPurchaseReturn.ProInv.Product_distcount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Discount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Discount"])))), 6);
						suppPurchaseReturn.ProInv.Product_Discount_amount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Discount_amount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Discount_amount"])))), 6);
						suppPurchaseReturn.ProInv.Sale_Tax = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax"])))), 6);
						suppPurchaseReturn.ProInv.Sale_Tax_Amount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax_Amount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax_Amount"])))), 6);
						suppPurchaseReturn.ProInv.product_ref_no = "";
						suppPurchaseReturn.ProInv.expiry_date = expiry_date;
						suppPurchaseReturn.ProInv.Purchase_factor = Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"]));
						suppPurchaseReturn.ProInv.Purchase_qty = Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"]));
						suppPurchaseReturn.ProInv.Purchase_Unit = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Unit"])), "", dtSet.Rows[num2]["Unit"].ToString().Replace("'", "")));
						suppPurchaseReturn.ProInv.Tax_At_Retail_Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtSet.Rows[num2]["Tax_At_Retail_Price"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
						ProductionInventory proInv = suppPurchaseReturn.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["RPrice"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["RPrice"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments = array;
						bool[] array2 = new bool[2] { false, true };
						object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value);
						if (global::Utility.Utility.gblnMultiCurrencyON)
						{
							suppPurchaseReturn.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(20))))
						{
							suppPurchaseReturn.ProInv.pro_Weight = 0;
						}
						else
						{
							suppPurchaseReturn.ProInv.pro_Weight = (int)Math.Round(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(20))), global::Utility.Utility.gintQtyRound));
						}
						suppPurchaseReturn.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][10])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][10]))),
							6
						}, null, null, null));
						suppPurchaseReturn.ProInv.RowState = RowState;
						suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
					}
					num2++;
				}
				suppPurchaseReturn = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		DataRow dataRow = null;
		try
		{
			text = " Where (tblSuppPurchaseReturn.shop_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "') AND NOT (tblSuppPurchaseReturn.return_no LIKE 'inv-%' AND tblSuppPurchaseReturn.comments = 'Adjustment') AND (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "')";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " AND (tblSuppPurchaseReturn.supplier_id  = '", cboSupplierRecords.SelectedValue), "') "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplierRecords.SelectedValue, 0, TextCompare: false) && chkLastClosing.Checked)
			{
				dataRow = CommonDAL.GetLastPurClosingDate(Conversions.ToInteger(cboSupplierRecords.SelectedValue));
				if (dataRow != null)
				{
					text = text + " AND (tblSuppPurchaseReturn.return_date > '" + Conversions.ToDate(dataRow["LastClosing"]).ToString("yyyy/MM/dd hh:mm:ss tt") + "')";
				}
			}
			if (!chkShowAll.Checked)
			{
				text = text + " AND tblSuppPurchaseReturn.IsAssembly = " + Conversions.ToString(Convert.ToByte(chkShowAll.Checked));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSuppPurchaseReturn.return_batchno  >= " + txtBatchFrom.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSuppPurchaseReturn.return_batchno  <= " + txtBatchTo.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSuppPurchaseReturn.return_no  = '" + Strings.Replace(txtInvNo.Text.Trim(), "'", "''") + "'";
			}
			if (dataRow == null)
			{
				text = text + " AND  convert(datetime, convert(varchar , left(tblSuppPurchaseReturn.return_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			DataTable all = new PurchaseReturnDAL().GetAll(text);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RowCount == 0)
			{
				Mode = 0;
			}
			else
			{
				Mode = 1;
			}
			strDeletedIds = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cboSupplier.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					cboSupplier.Focus();
					result = false;
					return result;
				}
				if (Conversion.Val(txtBatchNo.Text) == 0.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchCntZero"));
					txtBatchNo.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtPurchaseReturnNo.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterReturnInvNo"));
					txtPurchaseReturnNo.Focus();
					result = false;
					return result;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && grdDtlRecords.RecordCount == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					uiCtrlProductCode.Focus();
					result = false;
					return result;
				}
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
					txtBatchNo.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
					dataTable.AcceptChanges();
					if (intPkId > 0)
					{
						BatchProductDetail batchProductDetail = new BatchProductDetail();
						batchProductDetail.transactionRefId = intPkId;
						batchProductDetail.transactionType = "GRR";
						frmBatchDetailGRR frmBatchDetailGRR2 = new frmBatchDetailGRR(batchProductDetail);
						frmBatchDetailGRR2.lblProductItemId.Text = "0";
						frmBatchDetailGRR2.LoadGrids();
					}
					foreach (DataRow row in dataTable.Rows)
					{
						if (dtProductBatchDetail != null)
						{
							DataRow[] array = dtProductBatchDetail.Select("ProductItemID=" + Conversions.ToString(Convert.ToInt32(row[1].ToString())) + "");
							if (array.Length > 0)
							{
								double num = Conversions.ToDouble(dtProductBatchDetail.Compute("Sum([Quantity])", "ProductItemId=" + Conversions.ToString(Convert.ToInt32(row[1].ToString())) + ""));
								if (num != Convert.ToDouble(row[13].ToString()))
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
									{
										text = row[4].ToString();
									}
									else if (!text.Contains(row[4].ToString()))
									{
										text = text + "\r\n" + row[4].ToString();
									}
									grdDtlRecords.MoveLast();
									grdDtlRecords.Focus();
									grdDtlRecords.Col = 21;
								}
							}
						}
						DataRow dataRow2 = new DALReports().ReturnDataRow("Select Product_code from tbldefproducts inner join tblProductItem on  tbldefproducts.product_id = tblProductItem.product_id where product_life_type in (Select product_life_type_id from cboProductLifeType where field_name in ('Narcotics','Drug')) AND product_item_id=" + row[1].ToString());
						if (dataRow2 == null)
						{
							continue;
						}
						if (dtProductBatchDetail == null)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
							{
								text2 = row[4].ToString();
							}
							else if (!text2.Contains(row[4].ToString()))
							{
								text2 = text2 + "\r\n" + row[4].ToString();
							}
							continue;
						}
						object objectValue = RuntimeHelpers.GetObjectValue(dtProductBatchDetail.Compute("SUM([Quantity])", "ProductItemId = " + Conversions.ToString(Convert.ToInt32(row[1].ToString())) + " "));
						if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, RuntimeHelpers.GetObjectValue(objectValue)))) != Convert.ToDouble(row[13].ToString()))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
							{
								text2 = row[4].ToString();
							}
							else if (!text2.Contains(row[4].ToString()))
							{
								text2 = text2 + "\r\n" + row[4].ToString();
							}
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchQtyMismatch") + "\r\n" + text);
						result = false;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchNoReqOnDrugItems") + "\r\n" + text2);
						result = false;
						return result;
					}
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[9], AggregateFunction.Sum), 0, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
					grdDtlRecords.MoveLast();
					grdDtlRecords.Focus();
					if (chkDiscount.Checked)
					{
						grdDtlRecords.Col = 14;
					}
					else
					{
						grdDtlRecords.Col = 9;
					}
					result = false;
					return result;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ZeroRate()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					result = false;
					return result;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && CheckZeroQty()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPOProductZeroQty"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					result = false;
					return result;
				}
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)) && !new GRNDAL().IsGRNEditingAllow(IsGRN: false, Conversions.ToInteger(Strings.Trim(txtBatchNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgOldReturnNotAllowed"));
				result = false;
				return result;
			}
			FillModel();
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPurchaseReturn"));
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0)
			{
				result = new PurchaseReturnDAL().isValidateForUpdate(mobjModel);
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				result = new PurchaseReturnDAL().IsValidateForDelete(mobjModel);
				return result;
			}
			new PurchaseReturnDAL().IsValidateForSave(ref mobjModel);
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				if (!NegativeInventory())
				{
					result = false;
					return result;
				}
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				if (!BlockNegativeInventoryOnUpdate())
				{
					result = false;
					return result;
				}
				break;
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Return No. can not be duplicated against supplier", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtPurchaseReturnNo.Focus();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			Mode = 0;
			btnReportNew.Enabled = false;
			strDeletedIds = "";
			grdDtlRecords.DataSource = null;
			intPkId = 0;
			txtComments.Text = string.Empty;
			txtBatchNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return));
			txtPurchaseReturnNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return));
			txtReturnAmount.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			cboPurchaseInv.Text = ModUtlVariables.gstrComboZeroIndexString;
			invoice_id = 0;
			txtInvBatchNo.Text = string.Empty;
			chkKeepFocus.Checked = false;
			uiCtrlProductCode.Text = string.Empty;
			cboSupplier.Focus();
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			gboxProduct.Enabled = true;
			PrevRetDate = dtpReturnDate.Value.Date;
			dtpReturnDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime();
			TabPurchaseReturn.TabIndex = 0;
			cboSupplier.Focus();
			GetDetailRecords();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			cboSupplier.SelectedIndex = 0;
			TabPurchaseReturn.SelectTab(0);
			dtProductBatchDetail = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new PurchaseReturnDAL().Add(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-PR-001;SMS-PR-004", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[9], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[7], AggregateFunction.Sum)))) + ";?BatchNo?=" + Conversions.ToString(mobjModel.return_batchno) + ";?SupplierName?=" + cboSupplier.Text + "", mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[5].Value, mobjModel.invoice_id, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						ReSetControls(Conversions.ToString(0));
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			chkEnablePacksInPR.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePacksInPR").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			if (!mDIParent.mnuSecurityToolStrip.Visible)
			{
				btnUser.Visible = false;
				btnGroupRight.Visible = false;
			}
			if (!mDIParent.mnuConfiguration.Visible)
			{
				btnDefProducts.Visible = false;
				btnSysConfig.Visible = false;
				btnSupplier.Visible = false;
				btnGRNPosting.Visible = false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("product_code_only");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0))
			{
				btnGRNMatrix.Visible = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabPurchaseReturn.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new PurchaseReturnDAL().Update(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-PR-002;SMS-PR-005", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Quantity?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[9], AggregateFunction.Sum)))) + ";?Amount?=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[10], AggregateFunction.Sum)))) + ";?BatchNo?=" + Conversions.ToString(mobjModel.return_batchno) + ";?SupplierName?=" + cboSupplier.Text + "", mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.return_id, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					txtInvoiceNo.Focus();
				}
				else
				{
					txtInvoiceNo.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void tabPurchaseReturn_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseReturn.SelectedIndex == 1)
			{
				Mode = 1;
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				GetAllRecords();
				if (grdAllRecords.RecordCount != 0)
				{
					Mode = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(13), false, TextCompare: false), global::Utility.Utility.EnumDataMode.Edit, global::Utility.Utility.EnumDataMode.ReadOnly));
					ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				}
			}
			else
			{
				ShowDetail();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_AddingRecord(object sender, CancelEventArgs e)
	{
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				if (e.Column.Index == 22)
				{
					uiCtrlProductCode.ProductCode = string.Empty;
					uiCtrlProductCode.Text = string.Empty;
					uiCtrlProductCode.ProductID = 0;
					uiCtrlProductCode.SizeID = 0;
					uiCtrlProductCode.CombinitionID = 0;
					uiCtrlProductCode.ProductItemID = 0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").Trim().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						if (intPkId > 0)
						{
							BatchProductDetail batchProductDetail = new BatchProductDetail();
							batchProductDetail.transactionRefId = intPkId;
							batchProductDetail.transactionType = "GRR";
							frmBatchDetailGRR frmBatchDetailGRR2 = new frmBatchDetailGRR(batchProductDetail);
							frmBatchDetailGRR2.lblProductItemId.Text = "0";
							frmBatchDetailGRR2.LoadGrids();
						}
						if (dtProductBatchDetail != null)
						{
							DataRow[] array = dtProductBatchDetail.Select("ProductItemId = " + Conversions.ToString(Convert.ToInt32(grdDtlRecords.GetValue(1).ToString())) + " ");
							if (array.Length > 0)
							{
								int num = array.Length - 1;
								int num2 = 0;
								while (true)
								{
									int num3 = num2;
									int num4 = num;
									if (num3 > num4)
									{
										break;
									}
									array[num2].Delete();
									num2++;
								}
								dtProductBatchDetail.AcceptChanges();
							}
						}
					}
					if (Mode == 1)
					{
						strDeletedIds = strDeletedIds + "," + grdDtlRecords.GetValue(1).ToString();
					}
					grdDtlRecords.AllowDelete = InheritableBoolean.True;
					if (grdDtlRecords.RecordCount == 1)
					{
						grdDtlRecords.DataSource = null;
						GetDetailRecords();
						txtInvoiceAmount.Text = string.Empty;
						chkEnablePacksInPR.Enabled = true;
					}
					else
					{
						grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
						grdDtlRecords.Delete();
						txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
						grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
					}
				}
				else if (e.Column.Index == 21)
				{
					BatchProductDetail batchProductDetail2 = new BatchProductDetail();
					batchProductDetail2.productItemId = Convert.ToInt32(grdDtlRecords.GetValue(1).ToString());
					batchProductDetail2.productName = grdDtlRecords.GetValue(4).ToString();
					batchProductDetail2.productCode = grdDtlRecords.GetValue(15).ToString();
					batchProductDetail2.factor = Conversions.ToInteger(grdDtlRecords.GetValue(29).ToString());
					if (chkEnablePacksInPR.Checked)
					{
						batchProductDetail2.unitQty = 0.0;
						batchProductDetail2.packQty = Conversions.ToDouble(grdDtlRecords.GetValue(9).ToString());
						batchProductDetail2.totalQty = (double)batchProductDetail2.factor * batchProductDetail2.packQty;
					}
					else
					{
						batchProductDetail2.unitQty = Conversions.ToDouble(grdDtlRecords.GetValue(9).ToString());
						batchProductDetail2.packQty = 0.0;
						batchProductDetail2.totalQty = (double)batchProductDetail2.factor * batchProductDetail2.unitQty;
					}
					batchProductDetail2.isPack = chkEnablePacksInPR.Checked;
					batchProductDetail2.transactionRefId = intPkId;
					batchProductDetail2.transactionType = "GRR";
					frmBatchDetailGRR frmBatchDetailGRR3 = new frmBatchDetailGRR(batchProductDetail2);
					frmBatchDetailGRR3.ShowInTaskbar = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmBatchDetailGRR3, frmBatchDetailGRR3.Name);
					frmBatchDetailGRR3.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void frmPurchaseReturn_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				((MDIParent1)MdiParent).ddlShop.Visible = true;
				((MDIParent1)MdiParent).ddlShop.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPurchaseReturn_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
					Save();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.Focus();
					BlockNegativeInventoryOnUpdate();
					Update();
				}
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Purchase Return");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ShowDetail();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.F6)
			{
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyVersion, "1", TextCompare: false) == 0) & Basic))
				{
					uiCtrlProductCode.Focus();
					uiCtrlProductCode.txtProductCode.SelectAll();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdDtlRecords, null);
				}
			}
			else if ((e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F2))
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F6)
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F9)
			{
				grdDtlRecords.Focus();
				grdDtlRecords.Col = Conversions.ToInteger(Interaction.IIf(chkDiscount.Checked, 14, EnumDtlGrid.Return_Qty));
				grdDtlRecords.MoveLast();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPurchaseReturn_Load(object sender, EventArgs e)
	{
		try
		{
			MyVersion = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out Basic);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ReSetControls();
			dtpReturnDate.Value = CBOCollectionDAL.GetServerDateTime();
			Search_Supplier();
			blnWeightedPrice = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Is_Weighted_Price")) != 0.0;
			blnEditablePrice = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price")) != 0.0;
			chkShowAll.CheckedChanged += chkShowAll_CheckedChanged;
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			SetConfigurationBaseSetting();
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			UiCtrlGridBar1.txtGridTitle.Text = "Purchase Return";
			UiCtrlGridBar2.txtGridTitle.Text = "Purchase Return";
			chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "True", TextCompare: false) == 0, true, false));
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				txtInvoiceAmount.PasswordChar = '*';
				txtReturnAmount.PasswordChar = '*';
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkKeepFocus_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkKeepFocus.Checked)
			{
				uiCtrlProductCode.Focus();
			}
			uiCtrlProductCode.KeepFocus = chkKeepFocus.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else
			{
				if ((TabPurchaseReturn.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
				{
					return;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", grdAllRecords.GetValue(11).ToString()));
				txtBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
				if (!Information.IsDBNull(grdAllRecords.GetValue(8).ToString()) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(8).ToString(), "", TextCompare: false) != 0))
				{
					dtpDate.Value = Conversions.ToDate(grdAllRecords.GetValue(8).ToString());
				}
				dtpReturnDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				PrevRetDate = dtpReturnDate.Value;
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), "", grdAllRecords.GetValue(12).ToString()));
				txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), "", grdAllRecords.GetValue(10).ToString()))), 2));
				txtPurchaseReturnNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
				txtReturnAmount.Text = Conversions.ToString(Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString())))));
				txtInvBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), "", grdAllRecords.GetValue(9).ToString()));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				DataTable dataTable = new PurchaseReturnDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtBatchNo.Text), dtpDate.Value);
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				dtDelete = dataTable.Copy();
				Mode = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(13), false, TextCompare: false), global::Utility.Utility.EnumDataMode.Edit, global::Utility.Utility.EnumDataMode.ReadOnly));
				btnReportNew.Enabled = true;
				ApplyDetailGridSettings();
				if (dataTable != null)
				{
					DataRow[] array = dataTable.Select("Factor > 1");
					if (array.Length > 0)
					{
						chkEnablePacksInPR.Checked = true;
					}
					else
					{
						chkEnablePacksInPR.Checked = false;
					}
				}
				if (grdDtlRecords.RecordCount > 0)
				{
					ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool ZeroRate()
	{
		bool result = default(bool);
		try
		{
			if (grdDtlRecords.RecordCount > 0)
			{
				grdDtlRecords.MoveFirst();
			}
			int recordCount = grdDtlRecords.RecordCount;
			int num = 0;
			while (true)
			{
				int num2 = num;
				int num3 = recordCount;
				if (num2 > num3)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(8))) == 0.0)
				{
					result = true;
					return result;
				}
				grdDtlRecords.MoveNext();
				num = checked(num + 1);
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void GetDetailRecords()
	{
		int num = 6;
		try
		{
			DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
			if (dataTable != null)
			{
				DataRow[] array = dataTable.Select("Product_Item_ID = " + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					if (dataRow == null)
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAlreadyExistsGRN") + " ", dataRow[9]), ","), ModUtlGlobalFunctions.GetMessageString("gMsgAddMoreQty"))), ModUtlGlobalFunctions.GetMessageString("gMsgConfirmation"), MessageBoxButtons.YesNo);
					}
					if (num == 6)
					{
						dataRow[9] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[9], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
						dataRow[10] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[9], dataRow[36]);
						dataRow[13] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[9], dataRow[29]);
						txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
						grdDtlRecords.DataSource = dataTable;
						try
						{
							grdDtlRecords.Row = dataTable.Rows.IndexOf(dataRow);
							return;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
							return;
						}
					}
					return;
				}
			}
			DataTable detail = new PurchaseReturnDAL().GetDetail(uiCtrlProductCode.Text, uiCtrlProductCode.ProductItemID, Conversions.ToString(uiCtrlProductCode.ProductID), uiCtrlProductCode.SizeCode, uiCtrlProductCode.CombinitionCode, dtpDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, chkEnablePacksInPR.Checked);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && detail.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in detail.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			if ((detail.Rows.Count > 0) & !blnFromPO)
			{
				detail.Rows[0][9] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty < 0.0, 0, uiCtrlProductCode.Qty));
				detail.Rows[0][10] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][9], detail.Rows[0][36]);
			}
			DataTable dataTable2 = new DataTable();
			if (grdDtlRecords.RowCount == 0)
			{
				grdDtlRecords.DataSource = detail;
			}
			else
			{
				if (detail.Rows.Count == 0)
				{
					return;
				}
				dataTable2 = (DataTable)grdDtlRecords.DataSource;
				dataTable2.ImportRow(detail.Rows[0]);
				grdDtlRecords.DataSource = dataTable2;
			}
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
			if (grdDtlRecords.RecordCount > 1)
			{
				grdDtlRecords.MoveLast();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecordsByInvoice()
	{
		DataTable dataTable = new DataTable();
		try
		{
			GetInvoiceInfo();
			grdDtlRecords.ClearStructure();
			DataTable detail = new PurchaseReturnDAL().GetDetail(Conversions.ToString(Conversion.Val(txtInvBatchNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && detail.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in detail.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			grdDtlRecords.DataSource = detail;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecords.RecordCount > 1)
			{
				grdDtlRecords.MoveLast();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetInvoiceInfo()
	{
		DataTable dataTable = new DataTable();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(cboPurchaseInv.Text), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				dataTable = PurchaseReturnDAL.GetInvoiceDetail(Strings.Trim(cboPurchaseInv.Text), Conversions.ToInteger(cboSupplier.SelectedValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					return;
				}
				invoice_id = Conversions.ToInteger(dataTable.Rows[0]["invoice_id"]);
				txtInvoiceNo.Text = Strings.Trim(cboPurchaseInv.Text);
				txtInvoiceAmount.Text = Conversions.ToString(dataTable.Rows[0]["invoice_amount"]);
				txtInvBatchNo.Text = Conversions.ToString(dataTable.Rows[0]["batch_no"]);
				dtpDate.Value = Conversions.ToDate(dataTable.Rows[0]["invoice_date"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyDetailGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				int num = grdDtlRecords.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].FormatString = "";
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[3].Visible = true;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[9].Visible = true;
				grdDtlRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[7].Visible = true;
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].Visible = true;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[10].Visible = true;
				grdDtlRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[14].Visible = true;
				grdDtlRecords.RootTable.Columns[22].Visible = true;
				grdDtlRecords.RootTable.Columns[20].Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableShowItemsweight"), "True", TextCompare: false) == 0, true, false));
				grdDtlRecords.RootTable.Columns[3].Width = 130;
				grdDtlRecords.RootTable.Columns[4].Width = 220;
				grdDtlRecords.RootTable.Columns[5].Width = 60;
				grdDtlRecords.RootTable.Columns[6].Width = 75;
				grdDtlRecords.RootTable.Columns[7].Width = 75;
				grdDtlRecords.RootTable.Columns[8].Width = 75;
				grdDtlRecords.RootTable.Columns[9].Width = 75;
				grdDtlRecords.RootTable.Columns[10].Width = 90;
				grdDtlRecords.RootTable.Columns[14].Width = 150;
				grdDtlRecords.RootTable.Columns[22].Width = 75;
				int num5 = grdDtlRecords.RootTable.Columns.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num6].Selectable = false;
					num6++;
				}
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[8].Selectable = true;
				grdDtlRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (blnEditablePrice)
				{
					grdDtlRecords.RootTable.Columns[7].Selectable = true;
					grdDtlRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[22].Selectable = true;
				grdDtlRecords.RootTable.Columns[22].ButtonStyle = ButtonStyle.ButtonCell;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[21].Visible = true;
					grdDtlRecords.RootTable.Columns[21].Selectable = true;
					grdDtlRecords.RootTable.Columns[21].ButtonStyle = ButtonStyle.ButtonCell;
					grdDtlRecords.RootTable.Columns[21].ButtonText = "Batch Detail";
				}
				else
				{
					grdDtlRecords.RootTable.Columns[21].Visible = false;
				}
				grdDtlRecords.GetValue(1);
				grdDtlRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
				grdDtlRecords.RootTable.Columns[26].Caption = "Disc%";
				grdDtlRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].Width = 50;
				grdDtlRecords.RootTable.Columns[26].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[26].Selectable = true;
				grdDtlRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[26].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[26].Position = grdDtlRecords.RootTable.Columns[8].Position + 1;
				grdDtlRecords.RootTable.Columns[33].Caption = "Disc Amt";
				grdDtlRecords.RootTable.Columns[33].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[33].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[33].Width = 50;
				grdDtlRecords.RootTable.Columns[33].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[33].Selectable = true;
				grdDtlRecords.RootTable.Columns[33].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[33].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[33].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[33].Position = grdDtlRecords.RootTable.Columns[26].Position + 1;
				grdDtlRecords.RootTable.Columns[32].Caption = "PT%";
				grdDtlRecords.RootTable.Columns[32].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].Width = 50;
				grdDtlRecords.RootTable.Columns[32].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[32].Selectable = true;
				grdDtlRecords.RootTable.Columns[32].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[32].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[32].Position = grdDtlRecords.RootTable.Columns[33].Position + 1;
				grdDtlRecords.RootTable.Columns[34].Caption = "PT Amt";
				grdDtlRecords.RootTable.Columns[34].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[34].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[34].Width = 50;
				grdDtlRecords.RootTable.Columns[34].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[34].Selectable = true;
				grdDtlRecords.RootTable.Columns[34].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[34].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[34].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[34].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[34].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[34].Position = grdDtlRecords.RootTable.Columns[32].Position + 1;
				grdDtlRecords.RootTable.Columns[36].Caption = "N Rate";
				grdDtlRecords.RootTable.Columns[36].HeaderAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[36].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[36].Width = 50;
				grdDtlRecords.RootTable.Columns[36].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[36].EditType = EditType.NoEdit;
				grdDtlRecords.RootTable.Columns[36].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[36].Position = grdDtlRecords.RootTable.Columns[34].Position + 1;
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[8].Visible = true;
					grdDtlRecords.RootTable.Columns[10].Visible = true;
					if (mobjControlList["Editable_Rate"] == null)
					{
						grdDtlRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[8].EditType = EditType.TextBox;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[8].Visible = false;
					grdDtlRecords.RootTable.Columns[10].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[13].Visible = true;
				grdDtlRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "FALSE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
					grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[5].Visible = false;
					grdDtlRecords.RootTable.Columns[6].Visible = false;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			uiCtrlProductCode.ProdControl.WhichKeyPressed = uiCtrlProductCode.WhichKeyPressed;
			uiCtrlProductCode.ProdControl.SKUShopWiseHelpKeyWithQty = uiCtrlProductCode.SKUShopWiseHelpKeyWithQty;
			uiCtrlProductCode.ProdControl.SKUHelpKeyWithPackQty = uiCtrlProductCode.SKUHelpKeyWithPackQty;
			frmUserPrice frmUserPrice2 = new frmUserPrice();
			frmUserPrice2.ShowInTaskbar = false;
			frmUserPrice2.BackColor = BackColor;
			if (!checkStock(uiCtrlProductCode.ProdControl.ProductItemID, frmUserPrice2.Qty))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventoryPurchase"));
				frmUserPrice2 = null;
				return;
			}
			GetDetailRecords();
			if (!chkKeepFocus.Checked)
			{
				chkHoldProduct.Focus();
			}
			chkEnablePacksInPR.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool checkStock(int skuId, double QtyToAdd)
	{
		try
		{
			if (QtyToAdd < 0.0)
			{
				return true;
			}
			double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, skuId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))
			{
				double num = 0.0;
				GridEXRow[] rows = grdDtlRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[1].Value, skuId, TextCompare: false))
					{
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, gridEXRow.Cells[13].Value));
					}
				}
				if (currentSKUStock < QtyToAdd)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if ((e.Column.Index == 8) | (e.Column.Index == 26) | (e.Column.Index == 32))
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(26))))
				{
					grdDtlRecords.SetValue(33, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(26), 100), grdDtlRecords.GetValue(8)));
				}
				double num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(8), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33)))));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))), true, TextCompare: false))
				{
					grdDtlRecords.SetValue(34, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7))) * Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(29))), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(7))) * Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(29))), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(32), 100)))));
				}
				else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(32))))
				{
					grdDtlRecords.SetValue(34, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(32), 100)));
				}
			}
			else if (e.Column.Index == 33)
			{
				double num2 = Conversions.ToDouble(grdDtlRecords.GetValue(8));
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33))) && num2 != 0.0)
				{
					grdDtlRecords.SetValue(26, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(33), 100), Math.Abs(num2)));
				}
				double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(8), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33)))));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))), false, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))), true, TextCompare: false))
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(32))))
					{
						grdDtlRecords.SetValue(34, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(7), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(32), 100)))));
					}
				}
				else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(32))))
				{
					grdDtlRecords.SetValue(34, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num3, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdDtlRecords.GetValue(32), 100)));
				}
			}
			else if (e.Column.Index == 34)
			{
				double num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(8), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33)))));
				if (num4 != 0.0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))))
				{
					if (new GRNDAL().GetTaxType(Conversions.ToString(grdDtlRecords.GetValue(3))))
					{
						grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(7), 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(7), grdDtlRecords.GetValue(34))), 100));
					}
					else
					{
						grdDtlRecords.SetValue(32, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(34), 100), Math.Abs(num4)));
					}
				}
			}
			grdDtlRecords.SetValue(36, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(8), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(33)))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))));
			grdDtlRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(9), grdDtlRecords.GetValue(36)));
			grdDtlRecords.SetValue(13, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(9), grdDtlRecords.GetValue(29)));
			grdDtlRecords.Refresh();
			grdDtlRecords.UpdateData();
			txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
			{
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
			}
			else
			{
				grdDtlRecords.RootTable.Columns[5].Visible = false;
				grdDtlRecords.RootTable.Columns[6].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboSupplierRecords_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseReturn.SelectedIndex == 1)
			{
				GetAllRecords();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				BlockNegativeInventoryOnUpdate();
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (TabPurchaseReturn.SelectedIndex == 0)
				{
					DataTable dataSource = dtDelete.Copy();
					grdDtlRecords.DataSource = null;
					grdDtlRecords.DataSource = dataSource;
					grdDtlRecords.RetrieveStructure();
					ApplyDetailGridSettings();
				}
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
				GetAllRecords();
				ShowDetail();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private bool NegativeInventory()
	{
		checked
		{
			bool result = default(bool);
			try
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				bool flag = false;
				int num = grdDtlRecords.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataTable.AcceptChanges();
					double qtyToAdd = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][13]));
					int num5 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][1]));
					double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num5);
					if (!checkStock(num5, qtyToAdd))
					{
						flag = true;
						dataTable.Rows[num2][9] = 0;
						dataTable.Rows[num2][13] = 0;
						dataTable.Rows[num2][10] = 0;
						dataTable.Rows[num2][36] = 0;
						grdDtlRecords.Refresh();
						grdDtlRecords.UpdateData();
						txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
					}
					num2++;
				}
				if (flag)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventoryPurchase"));
					txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
					result = false;
					return result;
				}
				result = true;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private bool BlockNegativeInventoryOnUpdate()
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))
				{
					DataTable dataTable = new PurchaseReturnDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtBatchNo.Text), dtpDate.Value);
					DataTable dataTable2 = (DataTable)grdDtlRecords.DataSource;
					bool flag = false;
					DataView dataView = new DataView(dataTable2, "", "", DataViewRowState.Deleted);
					DataTable dataTable3 = dataView.ToTable();
					int num = dataTable2.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (dataTable2.Rows[num2].RowState != DataRowState.Deleted)
						{
							double num5 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][13]));
							int num6 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num2][1]));
							DataRow[] array = dataTable.Select("Product_Item_ID = " + Conversions.ToString(num6));
							DataRow[] array2 = dataTable3.Select("Product_Item_ID = " + Conversions.ToString(num6));
							if ((array.Length > 0) & (array2.Length == 0))
							{
								double num7 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num5, dataTable.Rows[num2][13]));
								if (num7 > 0.0)
								{
									double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num6);
									if (num7 > currentSKUStock)
									{
										dataTable2.Rows[num2][9] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][9]);
										dataTable2.Rows[num2][13] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][13]);
										dataTable2.Rows[num2][10] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[num2][9], dataTable2.Rows[num2][36]);
										txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
										flag = true;
									}
								}
							}
							else
							{
								double currentSKUStock2 = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num6);
								if (num5 > currentSKUStock2)
								{
									dataTable2.Rows[num2][9] = 0;
									dataTable2.Rows[num2][13] = 0;
									dataTable2.Rows[num2][10] = 0;
									dataTable2.Rows[num2][36] = 0;
									flag = true;
									txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
								}
							}
						}
						num2++;
					}
					if (flag)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventoryPurchase"));
						result = false;
						return result;
					}
				}
				result = true;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row < grdAllRecords.RowCount - 1)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
				}
				ShowDetail();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable invoices = new PurchaseReturnDAL().GetInvoices(Conversions.ToInteger(cboSupplier.SelectedValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			cboPurchaseInv.ValueMember = "invoice_id";
			cboPurchaseInv.DisplayMember = "invoice_no";
			DataRow dataRow = invoices.NewRow();
			dataRow["invoice_id"] = 0;
			dataRow["invoice_no"] = ModUtlVariables.gstrComboZeroIndexString;
			invoices.Rows.InsertAt(dataRow, 0);
			cboPurchaseInv.DataSource = invoices;
			ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboPurchaseInv.Name, cboPurchaseInv);
			cboPurchaseInv.Text = ModUtlVariables.gstrComboZeroIndexString;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboPurchaseInv_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(cboPurchaseInv.Text), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				uiCtrlProductCode.Text = "";
				uiCtrlProductCode.ProductCode = "";
				uiCtrlProductCode.ProductItemID = 0;
				uiCtrlProductCode.SizeID = 0;
				uiCtrlProductCode.CombinitionID = 0;
				blnFromPO = true;
				GetDetailRecordsByInvoice();
				blnFromPO = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			if (e.Column.Index == 9)
			{
				ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
				Type typeFromHandle = typeof(Math);
				object[] array = new object[2];
				array[0] = RuntimeHelpers.GetObjectValue(e.Value);
				array[1] = global::Utility.Utility.gintQtyRound;
				object[] array2 = array;
				bool[] array3 = new bool[2] { true, true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
				if (array3[0])
				{
					e.Value = RuntimeHelpers.GetObjectValue(array2[0]);
				}
				if (array3[1])
				{
					global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
				}
				e.Value = RuntimeHelpers.GetObjectValue(obj);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(9), 0, TextCompare: false))
			{
				e.Value = 0;
			}
			if (e.Column.Index == 8)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + grdDtlRecords.GetValue(4).ToString().Replace("'", "''") + "'");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0][20], 2, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPercCostNotChange"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
			grdDtlRecords.Refresh();
			txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			int num = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells["shop_Id"].Value);
			string text = " and shop_id=" + Conversions.ToString(num);
			string value = Conversions.ToString(grdAllRecords.CurrentRow.Cells["return no"].Value);
			text = " and return_batchno=" + grdAllRecords.CurrentRow.Cells["Ret. Batch No"].Value.ToString();
			string voucherCode = new PurchaseReturnDAL().GetVoucherCode(Conversions.ToInteger(value), text);
			if ((voucherCode != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(voucherCode, "''", TextCompare: false) != 0) ? true : false)
			{
				ModUtlGlobalFunctions.ApplyStyleSheet(frmShowVoucherHelp2, frmShowVoucherHelp2.Name);
				DataTable voucherDetail = new GRNDAL().GetVoucherDetail(voucherCode);
				if (voucherDetail.Rows.Count > 0)
				{
					frmShowVoucherHelp2.objDT = voucherDetail;
					frmShowVoucherHelp2.ShowDialog();
					return;
				}
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoVoucherFound"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabPurchaseReturn.SelectedIndex = 0;
			ShowDetail();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabPurchaseReturn.SelectedIndex = 0;
				ShowDetail();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabPurchaseReturn_MouseDown(object sender, MouseEventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				Mode = 0;
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkShowAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnReportNew_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			FillModel();
			FunAddReportPramatersReturn();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramatersReturn()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.return_id);
			hashtable.Add("@shopid", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("Decimals", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseReturn.rpt");
			hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("ShopName", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintShopNameonReports").ToUpper(), "FALSE", TextCompare: false) == 0, "", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPurchaseReturn.SelectedIndex == 1)
			{
				GetAllRecords();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_GotFocus(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			textBox.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchFrom_Leave(object sender, EventArgs e)
	{
		try
		{
			txtBatchTo.Text = txtBatchFrom.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(13), true, TextCompare: false))
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Search_Supplier()
	{
		try
		{
			DataTable all = new SupplierDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplierRecords.AutoCompleteCustomSource = autoCompleteStringCollection;
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Sale and purchase History.");
				frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
				frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdDtlRecords.GetRow().Cells[1].Text);
				frmProductPurchaseHistory2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				frmProductPurchaseHistory2.SupplierID = Conversions.ToInteger(cboSupplier.SelectedValue);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmProductPurchaseHistory2, frmProductPurchaseHistory2.Name);
				frmProductPurchaseHistory2.tabProductHistory.SelectedTab = frmProductPurchaseHistory2.tabpgPurchaseRetrun;
				if (formSecurityControls["Purchase"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgPurchase);
				}
				if (formSecurityControls["Sale"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgSales);
				}
				if (formSecurityControls["ProductInfo"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgProduct);
				}
				ModUtlGlobalFunctions.EndProgressBar();
				frmProductPurchaseHistory2.ShowDialog();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			if (Mode == 1)
			{
				strDeletedIds = strDeletedIds + "," + grdDtlRecords.GetValue(1).ToString();
			}
			grdDtlRecords.AllowDelete = InheritableBoolean.True;
			if (grdDtlRecords.RecordCount == 1)
			{
				grdDtlRecords.DataSource = null;
				GetDetailRecords();
				txtInvoiceAmount.Text = string.Empty;
				chkEnablePacksInPR.Enabled = true;
			}
			else
			{
				grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
				grdDtlRecords.Delete();
				txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[10].Text;
				grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
			}
			e.Cancel = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private bool CheckZeroQty()
	{
		bool result = default(bool);
		try
		{
			GridEXRow[] rows = grdDtlRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[9].Value)) == 0.0)
				{
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void UiCtrlSessions1_GetUpdatedData(uiCtrlSessions sender)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable2 = sender.TblUpdates;
			if (dataTable2 == null)
			{
				return;
			}
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(int);
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(int);
			DataColumn dataColumn3 = new DataColumn();
			dataColumn3.DataType = typeof(string);
			DataColumn dataColumn4 = new DataColumn();
			dataColumn4.DataType = typeof(string);
			DataTable dataTable3 = new DataTable();
			dataTable3 = dataTable2.Clone();
			dataTable3.Columns["Quantity"].DataType = typeof(double);
			if (!dataTable3.Columns.Contains("product_item_id"))
			{
				dataColumn.ColumnName = "product_item_id";
				dataTable3.Columns.Add(dataColumn);
			}
			if (!dataTable3.Columns.Contains("product_id"))
			{
				dataColumn2.ColumnName = "product_id";
				dataTable3.Columns.Add(dataColumn2);
			}
			if (!dataTable3.Columns.Contains("size_code"))
			{
				dataColumn3.ColumnName = "size_code";
				dataTable3.Columns.Add(dataColumn3);
			}
			if (!dataTable3.Columns.Contains("combinition_code"))
			{
				dataColumn4.ColumnName = "combinition_code";
				dataTable3.Columns.Add(dataColumn4);
			}
			dataTable3.Constraints.Add("PKey", dataTable3.Columns["ProductCode"], primaryKey: true);
			dataTable2.Constraints.Add("PK", dataTable2.Columns["ProductCode"], primaryKey: true);
			foreach (DataRow row in dataTable2.Rows)
			{
				DataTable dataTable4 = new DataTable();
				DataRow dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["ProductCode"]));
				if (dataRow2 == null)
				{
					continue;
				}
				DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductCode='", row["ProductCode"]), "'")));
				decimal num = 0m;
				DataRow[] array2 = array;
				foreach (DataRow dataRow3 in array2)
				{
					num = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataRow3["Quantity"]));
				}
				if (dataTable3.Rows.Find(RuntimeHelpers.GetObjectValue(row["ProductCode"])) == null)
				{
					DataRow dataRow4 = dataTable3.NewRow();
					dataRow4["ProductCode"] = RuntimeHelpers.GetObjectValue(row["ProductCode"]);
					if (decimal.Compare(num, 0m) < 0)
					{
						dataRow4["Quantity"] = 0;
					}
					else
					{
						dataRow4["Quantity"] = num;
					}
					dataRow4["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]);
					dataTable4 = (DataTable)new PurchaseReturnDAL().GetSKUInformation(Conversions.ToInteger(row["Product_Item_ID"]));
					if (dataTable4.Rows.Count > 0)
					{
						dataRow4["product_item_id"] = RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["product_item_id"]);
						dataRow4["product_id"] = RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["product_id"]);
						dataRow4["size_code"] = RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["size_code"]);
						dataRow4["combinition_code"] = RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["combination_code"]);
					}
					dataTable3.Rows.Add(dataRow4);
				}
			}
			grdDtlRecords.DataSource = null;
			dataTable3.PrimaryKey = null;
			dataTable = new PurchaseReturnDAL().GetDetail(dataTable3, dtpDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, chkEnablePacksInPR.Checked);
			grdDtlRecords.DataSource = dataTable;
			grdDtlRecords.RetrieveStructure();
			ApplyDetailGridSettings();
			UiCtrlGridBar1.txtGridTitle.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdDtlRecords.RootTable.Columns[26].Visible = false;
				grdDtlRecords.RootTable.Columns[33].Visible = false;
				grdDtlRecords.RootTable.Columns[32].Visible = false;
				grdDtlRecords.RootTable.Columns[34].Visible = false;
				grdDtlRecords.RootTable.Columns[36].Visible = false;
			}
			else
			{
				grdDtlRecords.RootTable.Columns[26].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[33].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[32].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[34].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[36].Visible = chkDiscount.Checked;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkLastClosing_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				GetAllRecords();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPurchaseReturn_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void btnDefProducts_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGroupRights_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.FrmGroupRights);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRNMatarix_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmGRNMatrix);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSupplier_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefSupplier);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRN_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmGRN);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnUser_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefSecurityUser);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSysConfig_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnGRNPosting_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmGRNPosting);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
