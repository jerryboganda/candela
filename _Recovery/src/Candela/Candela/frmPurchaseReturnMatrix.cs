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
public class frmPurchaseReturnMatrix : Form, IGeneral, IReportsInterface
{
	private enum EnumDtlGrid
	{
		Transaction_Date,
		Product_Item_ID,
		product_id,
		Product_Code,
		Product_Name,
		Size,
		Combination,
		Unit,
		R_Price,
		QtyPerUnit,
		RP_Unit,
		Rate,
		DiscPercent,
		Disc_Amt,
		STPercent,
		ST_Amt,
		N_Rate,
		OtherCost,
		NetCostPU,
		Order_Qty,
		Received_Qty,
		Bal_Qty,
		Pack_Qty,
		Total_Amount,
		Sampling,
		Scheme,
		FOC,
		Total_Qty,
		Cost_Price,
		Unit_Qty,
		Product_Batch_No,
		Expiry_Date,
		Comments,
		Delete,
		FOC_Qty,
		Product_Cost_Type,
		Tax_At_Retail_Price,
		Count
	}

	private enum EnumAllGrid
	{
		return_id,
		Return_No,
		Return_Date,
		Return_Qty,
		Total_Amount,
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
		ShowVoucher
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGRN")]
	private TabControl _TabGRN;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("btnReportNew")]
	private Button _btnReportNew;

	[AccessedThroughProperty("btnReport")]
	private Button _btnReport;

	[AccessedThroughProperty("chkPrintPrice")]
	private CheckBox _chkPrintPrice;

	[AccessedThroughProperty("chkPrintPreview")]
	private CheckBox _chkPrintPreview;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("cboLineItem")]
	private ComboBox _cboLineItem;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("dtpReturnDate")]
	private DateTimePicker _dtpReturnDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("txtReturnAmount")]
	private TextBox _txtReturnAmount;

	[AccessedThroughProperty("txtPurchaseReturnNo")]
	private TextBox _txtPurchaseReturnNo;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblReturnDate")]
	private Label _lblReturnDate;

	[AccessedThroughProperty("lblReturnAmount")]
	private Label _lblReturnAmount;

	[AccessedThroughProperty("lblPurchaseReturnNo")]
	private Label _lblPurchaseReturnNo;

	[AccessedThroughProperty("lblBatchNo")]
	private Label _lblBatchNo;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("txtInvBatchNo")]
	private TextBox _txtInvBatchNo;

	[AccessedThroughProperty("lblInvoiceBatchNo")]
	private Label _lblInvoiceBatchNo;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("lblInvoiceNo")]
	private Label _lblInvoiceNo;

	[AccessedThroughProperty("txtInvoiceAmount")]
	private TextBox _txtInvoiceAmount;

	[AccessedThroughProperty("lblInvoiceAmount")]
	private Label _lblInvoiceAmount;

	[AccessedThroughProperty("lblInvoiceDate")]
	private Label _lblInvoiceDate;

	[AccessedThroughProperty("chkShowAll")]
	private CheckBox _chkShowAll;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("chkLastClosing")]
	private CheckBox _chkLastClosing;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("cboPurchaseInv")]
	private MultiColumnCombo _cboPurchaseInv;

	[AccessedThroughProperty("lblPurchaseInvNo")]
	private Label _lblPurchaseInvNo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("dtpInvTo")]
	private DateTimePicker _dtpInvTo;

	[AccessedThroughProperty("dtpInvFrom")]
	private DateTimePicker _dtpInvFrom;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtSearchInvNo")]
	private TextBox _txtSearchInvNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtBatchNoto")]
	private TextBox _txtBatchNoto;

	[AccessedThroughProperty("txtBatchNoFrom")]
	private TextBox _txtBatchNoFrom;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnSupplier")]
	private ToolStripMenuItem _btnSupplier;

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

	private bool blnWeightedPrice;

	private bool blnEditablePrice;

	private bool blnIsEnblePurchaseAtReplicatedShop;

	private DataTable dtPO;

	private DateTime PrevRetDate;

	private bool blnFromPO;

	private int invoice_id;

	private string chrArray;

	private bool var;

	private bool Basic;

	private string MyVersion;

	private SMSConfigurationDAL objdall;

	internal virtual TabControl TabGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = TabGRN_MouseDown;
			EventHandler value3 = TabGRN_Click;
			if (_TabGRN != null)
			{
				_TabGRN.MouseDown -= value2;
				_TabGRN.Click -= value3;
			}
			_TabGRN = value;
			if (_TabGRN != null)
			{
				_TabGRN.MouseDown += value2;
				_TabGRN.Click += value3;
			}
		}
	}

	internal virtual TabPage TabPgPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPurchaseOrder = value;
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

	internal virtual Button btnReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReport_Click;
			if (_btnReport != null)
			{
				_btnReport.Click -= value2;
			}
			_btnReport = value;
			if (_btnReport != null)
			{
				_btnReport.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkPrintPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintPrice = value;
		}
	}

	internal virtual CheckBox chkPrintPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintPreview = value;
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
			UpdatingCellEventHandler value2 = grdDtlRecords_UpdatingCell;
			CancelEventHandler value3 = grdDtlRecords_DeletingRecords;
			RowActionEventHandler value4 = grdDtlRecords_RowDoubleClick;
			ColumnActionEventHandler value5 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value6 = grdDtlRecords_CellUpdated;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell -= value2;
				_grdDtlRecords.DeletingRecords -= value3;
				_grdDtlRecords.RowDoubleClick -= value4;
				_grdDtlRecords.ColumnButtonClick -= value5;
				_grdDtlRecords.CellUpdated -= value6;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell += value2;
				_grdDtlRecords.DeletingRecords += value3;
				_grdDtlRecords.RowDoubleClick += value4;
				_grdDtlRecords.ColumnButtonClick += value5;
				_grdDtlRecords.CellUpdated += value6;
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

	internal virtual ComboBox cboLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboLineItem_SelectedIndexChanged;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged -= value2;
			}
			_cboLineItem = value;
			if (_cboLineItem != null)
			{
				_cboLineItem.SelectedIndexChanged += value2;
			}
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

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			KeyEventHandler value3 = grdAllRecords_KeyDown;
			ColumnActionEventHandler value4 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.KeyDown -= value3;
				_grdAllRecords.ColumnButtonClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.KeyDown += value3;
				_grdAllRecords.ColumnButtonClick += value4;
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

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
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

	internal virtual TextBox txtSearchInvNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchInvNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchInvNo = value;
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
			EventHandler value2 = btnSearch_Click;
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

	internal virtual TextBox txtBatchNoto
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNoto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNoto_KeyPress;
			if (_txtBatchNoto != null)
			{
				_txtBatchNoto.KeyPress -= value2;
			}
			_txtBatchNoto = value;
			if (_txtBatchNoto != null)
			{
				_txtBatchNoto.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtBatchNoFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNoFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtBatchNoFrom_KeyPress;
			if (_txtBatchNoFrom != null)
			{
				_txtBatchNoFrom.KeyPress -= value2;
			}
			_txtBatchNoFrom = value;
			if (_txtBatchNoFrom != null)
			{
				_txtBatchNoFrom.KeyPress += value2;
			}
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
			EventHandler value2 = btnGRNMatrix_Click;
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

	public frmPurchaseReturnMatrix()
	{
		base.Activated += frmGRNMatrix_Activated;
		base.FormClosing += frmPurchaseReturnMatrix_FormClosing;
		base.KeyDown += frmGRNMatrix_KeyDown;
		base.Load += frmGRNMatrix_Load;
		__ENCAddToList(this);
		strDeletedIds = "";
		blnFromPO = false;
		var = true;
		Basic = false;
		MyVersion = string.Empty;
		objdall = new SMSConfigurationDAL();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPurchaseReturnMatrix));
		this.TabGRN = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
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
		this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.txtReturnAmount = new System.Windows.Forms.TextBox();
		this.txtPurchaseReturnNo = new System.Windows.Forms.TextBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblReturnDate = new System.Windows.Forms.Label();
		this.lblReturnAmount = new System.Windows.Forms.Label();
		this.lblPurchaseReturnNo = new System.Windows.Forms.Label();
		this.lblBatchNo = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.cboPurchaseInv = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.lblPurchaseInvNo = new System.Windows.Forms.Label();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.cboLineItem = new System.Windows.Forms.ComboBox();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnReportNew = new System.Windows.Forms.Button();
		this.chkPrintPreview = new System.Windows.Forms.CheckBox();
		this.btnReport = new System.Windows.Forms.Button();
		this.chkPrintPrice = new System.Windows.Forms.CheckBox();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtSearchInvNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtBatchNoto = new System.Windows.Forms.TextBox();
		this.txtBatchNoFrom = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpInvTo = new System.Windows.Forms.DateTimePicker();
		this.dtpInvFrom = new System.Windows.Forms.DateTimePicker();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.chkLastClosing = new System.Windows.Forms.CheckBox();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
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
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnSupplier = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNMatrix = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGRNPosting = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDefProducts = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUser = new System.Windows.Forms.ToolStripMenuItem();
		this.btnGroupRight = new System.Windows.Forms.ToolStripMenuItem();
		this.TabGRN.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPurchaseInv).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabGRN.Controls.Add(this.TabPgPurchaseOrder);
		this.TabGRN.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabGRN = this.TabGRN;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabGRN.Location = location;
		System.Windows.Forms.TabControl tabGRN2 = this.TabGRN;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGRN2.Margin = margin;
		this.TabGRN.Name = "TabGRN";
		System.Windows.Forms.TabControl tabGRN3 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN3.Padding = location;
		this.TabGRN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRN4 = this.TabGRN;
		System.Drawing.Size size = new System.Drawing.Size(1028, 554);
		tabGRN4.Size = size;
		this.TabGRN.TabIndex = 1;
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox9);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseOrder.Controls.Add(this.gboxProduct);
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = margin;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1020, 528);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "Purchase Return Matrix";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.dtpDate);
		this.GroupBox9.Controls.Add(this.txtInvBatchNo);
		this.GroupBox9.Controls.Add(this.lblInvoiceBatchNo);
		this.GroupBox9.Controls.Add(this.txtInvoiceNo);
		this.GroupBox9.Controls.Add(this.lblInvoiceNo);
		this.GroupBox9.Controls.Add(this.txtInvoiceAmount);
		this.GroupBox9.Controls.Add(this.lblInvoiceAmount);
		this.GroupBox9.Controls.Add(this.lblInvoiceDate);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox9;
		location = new System.Drawing.Point(690, 3);
		groupBox.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox9;
		size = new System.Drawing.Size(322, 129);
		groupBox2.Size = size;
		this.GroupBox9.TabIndex = 13;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Selected Purchase Invoice";
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDate;
		location = new System.Drawing.Point(108, 73);
		dateTimePicker.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpDate.TabIndex = 2;
		this.dtpDate.Tag = "ReadOnly";
		System.Windows.Forms.TextBox textBox = this.txtInvBatchNo;
		location = new System.Drawing.Point(108, 99);
		textBox.Location = location;
		this.txtInvBatchNo.MaxLength = 50;
		this.txtInvBatchNo.Name = "txtInvBatchNo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvBatchNo;
		size = new System.Drawing.Size(122, 20);
		textBox2.Size = size;
		this.txtInvBatchNo.TabIndex = 1;
		this.txtInvBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label = this.lblInvoiceBatchNo;
		location = new System.Drawing.Point(29, 102);
		label.Location = location;
		this.lblInvoiceBatchNo.Name = "lblInvoiceBatchNo";
		System.Windows.Forms.Label label2 = this.lblInvoiceBatchNo;
		size = new System.Drawing.Size(76, 17);
		label2.Size = size;
		this.lblInvoiceBatchNo.TabIndex = 10;
		this.lblInvoiceBatchNo.Text = "Batch No";
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceNo;
		location = new System.Drawing.Point(108, 22);
		textBox3.Location = location;
		this.txtInvoiceNo.MaxLength = 50;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceNo;
		size = new System.Drawing.Size(122, 20);
		textBox4.Size = size;
		this.txtInvoiceNo.TabIndex = 1;
		this.txtInvoiceNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label3 = this.lblInvoiceNo;
		location = new System.Drawing.Point(26, 24);
		label3.Location = location;
		this.lblInvoiceNo.Name = "lblInvoiceNo";
		System.Windows.Forms.Label label4 = this.lblInvoiceNo;
		size = new System.Drawing.Size(90, 19);
		label4.Size = size;
		this.lblInvoiceNo.TabIndex = 10;
		this.lblInvoiceNo.Text = "Invoice No";
		System.Windows.Forms.TextBox textBox5 = this.txtInvoiceAmount;
		location = new System.Drawing.Point(108, 48);
		textBox5.Location = location;
		this.txtInvoiceAmount.MaxLength = 50;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		System.Windows.Forms.TextBox textBox6 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(122, 20);
		textBox6.Size = size;
		this.txtInvoiceAmount.TabIndex = 1;
		this.txtInvoiceAmount.Tag = "ReadOnly";
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label5 = this.lblInvoiceAmount;
		location = new System.Drawing.Point(26, 50);
		label5.Location = location;
		this.lblInvoiceAmount.Name = "lblInvoiceAmount";
		System.Windows.Forms.Label label6 = this.lblInvoiceAmount;
		size = new System.Drawing.Size(90, 19);
		label6.Size = size;
		this.lblInvoiceAmount.TabIndex = 10;
		this.lblInvoiceAmount.Text = "Invoice Amount";
		System.Windows.Forms.Label label7 = this.lblInvoiceDate;
		location = new System.Drawing.Point(29, 77);
		label7.Location = location;
		this.lblInvoiceDate.Name = "lblInvoiceDate";
		System.Windows.Forms.Label label8 = this.lblInvoiceDate;
		size = new System.Drawing.Size(32, 15);
		label8.Size = size;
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
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(677, 129);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 12;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label9 = this.lblComments;
		location = new System.Drawing.Point(359, 79);
		label9.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label10 = this.lblComments;
		size = new System.Drawing.Size(80, 15);
		label10.Size = size;
		this.lblComments.TabIndex = 21;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox7 = this.txtComments;
		location = new System.Drawing.Point(468, 76);
		textBox7.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox8 = this.txtComments;
		size = new System.Drawing.Size(153, 41);
		textBox8.Size = size;
		this.txtComments.TabIndex = 20;
		this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpReturnDate;
		location = new System.Drawing.Point(81, 75);
		dateTimePicker3.Location = location;
		this.dtpReturnDate.Name = "dtpReturnDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpReturnDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker4.Size = size;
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
		System.Windows.Forms.Label label11 = this.lblSupplier;
		location = new System.Drawing.Point(24, 25);
		label11.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label12 = this.lblSupplier;
		size = new System.Drawing.Size(55, 15);
		label12.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.TextBox textBox9 = this.txtReturnAmount;
		location = new System.Drawing.Point(468, 49);
		textBox9.Location = location;
		this.txtReturnAmount.MaxLength = 50;
		this.txtReturnAmount.Name = "txtReturnAmount";
		System.Windows.Forms.TextBox textBox10 = this.txtReturnAmount;
		size = new System.Drawing.Size(153, 20);
		textBox10.Size = size;
		this.txtReturnAmount.TabIndex = 1;
		this.txtReturnAmount.Tag = "ReadOnly";
		this.txtReturnAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtPurchaseReturnNo;
		location = new System.Drawing.Point(468, 22);
		textBox11.Location = location;
		this.txtPurchaseReturnNo.MaxLength = 10;
		this.txtPurchaseReturnNo.Name = "txtPurchaseReturnNo";
		System.Windows.Forms.TextBox textBox12 = this.txtPurchaseReturnNo;
		size = new System.Drawing.Size(153, 20);
		textBox12.Size = size;
		this.txtPurchaseReturnNo.TabIndex = 1;
		this.txtPurchaseReturnNo.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox13 = this.txtBatchNo;
		location = new System.Drawing.Point(81, 49);
		textBox13.Location = location;
		this.txtBatchNo.MaxLength = 50;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox14 = this.txtBatchNo;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label13 = this.lblReturnDate;
		location = new System.Drawing.Point(24, 79);
		label13.Location = location;
		this.lblReturnDate.Name = "lblReturnDate";
		System.Windows.Forms.Label label14 = this.lblReturnDate;
		size = new System.Drawing.Size(35, 15);
		label14.Size = size;
		this.lblReturnDate.TabIndex = 10;
		this.lblReturnDate.Text = "Date";
		System.Windows.Forms.Label label15 = this.lblReturnAmount;
		location = new System.Drawing.Point(359, 52);
		label15.Location = location;
		this.lblReturnAmount.Name = "lblReturnAmount";
		System.Windows.Forms.Label label16 = this.lblReturnAmount;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblReturnAmount.TabIndex = 10;
		this.lblReturnAmount.Text = "Return Amount";
		System.Windows.Forms.Label label17 = this.lblPurchaseReturnNo;
		location = new System.Drawing.Point(359, 25);
		label17.Location = location;
		this.lblPurchaseReturnNo.Name = "lblPurchaseReturnNo";
		System.Windows.Forms.Label label18 = this.lblPurchaseReturnNo;
		size = new System.Drawing.Size(112, 17);
		label18.Size = size;
		this.lblPurchaseReturnNo.TabIndex = 10;
		this.lblPurchaseReturnNo.Text = "Purchase Return No";
		System.Windows.Forms.Label label19 = this.lblBatchNo;
		location = new System.Drawing.Point(24, 52);
		label19.Location = location;
		this.lblBatchNo.Name = "lblBatchNo";
		System.Windows.Forms.Label label20 = this.lblBatchNo;
		size = new System.Drawing.Size(55, 14);
		label20.Size = size;
		this.lblBatchNo.TabIndex = 10;
		this.lblBatchNo.Text = "Batch No";
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(8, 246);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1005, 278);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdDtlRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdDtlRecords.DesignTimeLayout = gridEXLayout;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecords;
		location = new System.Drawing.Point(6, 50);
		gridEX.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.ShowErrors = false;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecords;
		size = new System.Drawing.Size(993, 220);
		gridEX2.Size = size;
		this.grdDtlRecords.TabIndex = 4;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.Tag = "NotSearchScreen";
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(993, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.gboxProduct.Controls.Add(this.cboPurchaseInv);
		this.gboxProduct.Controls.Add(this.lblPurchaseInvNo);
		this.gboxProduct.Controls.Add(this.chkProductDetail);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.cboLineItem);
		this.gboxProduct.Controls.Add(this.lblLineItem);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.gboxProduct;
		location = new System.Drawing.Point(8, 138);
		groupBox7.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox8 = this.gboxProduct;
		size = new System.Drawing.Size(523, 102);
		groupBox8.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		gridEXLayout2.LayoutString = resources.GetString("cboPurchaseInv_DesignTimeLayout.LayoutString");
		this.cboPurchaseInv.DesignTimeLayout = gridEXLayout2;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboPurchaseInv;
		location = new System.Drawing.Point(140, 75);
		multiColumnCombo.Location = location;
		this.cboPurchaseInv.Name = "cboPurchaseInv";
		this.cboPurchaseInv.SelectedIndex = -1;
		this.cboPurchaseInv.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboPurchaseInv;
		size = new System.Drawing.Size(176, 20);
		multiColumnCombo2.Size = size;
		this.cboPurchaseInv.TabIndex = 22;
		this.cboPurchaseInv.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		System.Windows.Forms.Label label21 = this.lblPurchaseInvNo;
		location = new System.Drawing.Point(8, 76);
		label21.Location = location;
		this.lblPurchaseInvNo.Name = "lblPurchaseInvNo";
		System.Windows.Forms.Label label22 = this.lblPurchaseInvNo;
		size = new System.Drawing.Size(115, 19);
		label22.Size = size;
		this.lblPurchaseInvNo.TabIndex = 21;
		this.lblPurchaseInvNo.Text = "Purchase Invoice No.";
		this.chkProductDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(362, 61);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(123, 17);
		checkBox2.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = true;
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
		this.uiCtrlProductCode.FilterByLineItemCombo = this.cboLineItem;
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
		location = new System.Drawing.Point(140, 49);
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
		size = new System.Drawing.Size(176, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cboLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboLineItem;
		location = new System.Drawing.Point(140, 22);
		comboBox3.Location = location;
		this.cboLineItem.Name = "cboLineItem";
		System.Windows.Forms.ComboBox comboBox4 = this.cboLineItem;
		size = new System.Drawing.Size(176, 21);
		comboBox4.Size = size;
		this.cboLineItem.TabIndex = 0;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkKeepFocus;
		location = new System.Drawing.Point(362, 21);
		checkBox3.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox4 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox4.Size = size;
		this.chkKeepFocus.TabIndex = 4;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHoldProduct;
		location = new System.Drawing.Point(362, 41);
		checkBox5.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkHoldProduct.TabIndex = 3;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label23 = this.lblLineItem;
		location = new System.Drawing.Point(8, 25);
		label23.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label24 = this.lblLineItem;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblLineItem.TabIndex = 10;
		this.lblLineItem.Text = "Line Item";
		System.Windows.Forms.Label label25 = this.lblProduct;
		location = new System.Drawing.Point(8, 50);
		label25.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label26 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox5.Controls.Add(this.btnReportNew);
		this.GroupBox5.Controls.Add(this.chkPrintPreview);
		this.GroupBox5.Controls.Add(this.btnReport);
		this.GroupBox5.Controls.Add(this.chkPrintPrice);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(537, 138);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(470, 102);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.btnReportNew.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnReportNew.Image = (System.Drawing.Image)resources.GetObject("btnReportNew.Image");
		System.Windows.Forms.Button button = this.btnReportNew;
		location = new System.Drawing.Point(154, 27);
		button.Location = location;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.Button button2 = this.btnReportNew;
		size = new System.Drawing.Size(38, 32);
		button2.Size = size;
		this.btnReportNew.TabIndex = 11;
		this.btnReportNew.Tag = "HideText";
		this.btnReportNew.UseVisualStyleBackColor = true;
		this.chkPrintPreview.AutoSize = true;
		this.chkPrintPreview.Checked = true;
		this.chkPrintPreview.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkPrintPreview;
		location = new System.Drawing.Point(6, 28);
		checkBox7.Location = location;
		this.chkPrintPreview.Name = "chkPrintPreview";
		System.Windows.Forms.CheckBox checkBox8 = this.chkPrintPreview;
		size = new System.Drawing.Size(88, 17);
		checkBox8.Size = size;
		this.chkPrintPreview.TabIndex = 2;
		this.chkPrintPreview.Text = "Print Preview";
		this.chkPrintPreview.UseVisualStyleBackColor = true;
		this.btnReport.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnReport.Image = (System.Drawing.Image)resources.GetObject("btnReport.Image");
		System.Windows.Forms.Button button3 = this.btnReport;
		location = new System.Drawing.Point(110, 27);
		button3.Location = location;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.Button button4 = this.btnReport;
		size = new System.Drawing.Size(38, 32);
		button4.Size = size;
		this.btnReport.TabIndex = 11;
		this.btnReport.Tag = "HideText";
		this.btnReport.UseVisualStyleBackColor = true;
		this.chkPrintPrice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkPrintPrice;
		location = new System.Drawing.Point(6, 44);
		checkBox9.Location = location;
		this.chkPrintPrice.Name = "chkPrintPrice";
		System.Windows.Forms.CheckBox checkBox10 = this.chkPrintPrice;
		size = new System.Drawing.Size(104, 17);
		checkBox10.Size = size;
		this.chkPrintPrice.TabIndex = 2;
		this.chkPrintPrice.Text = "Print Retail Price";
		this.chkPrintPrice.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1020, 528);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.btnSearch);
		this.GroupBox6.Controls.Add(this.txtSearchInvNo);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.GroupBox4);
		this.GroupBox6.Controls.Add(this.GroupBox3);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.chkLastClosing);
		this.GroupBox6.Controls.Add(this.cboSupplierRecords);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(7, 6);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 79);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 13;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(764, 17);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button6.Size = size;
		this.btnSearch.TabIndex = 45;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox15 = this.txtSearchInvNo;
		location = new System.Drawing.Point(680, 34);
		textBox15.Location = location;
		this.txtSearchInvNo.Name = "txtSearchInvNo";
		System.Windows.Forms.TextBox textBox16 = this.txtSearchInvNo;
		size = new System.Drawing.Size(78, 20);
		textBox16.Size = size;
		this.txtSearchInvNo.TabIndex = 43;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label1;
		location = new System.Drawing.Point(680, 19);
		label27.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label28 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label28.Size = size;
		this.Label1.TabIndex = 44;
		this.Label1.Text = "Invoice No";
		this.GroupBox4.Controls.Add(this.txtBatchNoto);
		this.GroupBox4.Controls.Add(this.txtBatchNoFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(495, 13);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(179, 50);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 41;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox17 = this.txtBatchNoto;
		location = new System.Drawing.Point(89, 21);
		textBox17.Location = location;
		this.txtBatchNoto.Name = "txtBatchNoto";
		System.Windows.Forms.TextBox textBox18 = this.txtBatchNoto;
		size = new System.Drawing.Size(78, 20);
		textBox18.Size = size;
		this.txtBatchNoto.TabIndex = 45;
		System.Windows.Forms.TextBox textBox19 = this.txtBatchNoFrom;
		location = new System.Drawing.Point(5, 21);
		textBox19.Location = location;
		this.txtBatchNoFrom.Name = "txtBatchNoFrom";
		System.Windows.Forms.TextBox textBox20 = this.txtBatchNoFrom;
		size = new System.Drawing.Size(78, 20);
		textBox20.Size = size;
		this.txtBatchNoFrom.TabIndex = 44;
		this.GroupBox3.Controls.Add(this.dtpInvTo);
		this.GroupBox3.Controls.Add(this.dtpInvFrom);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(261, 13);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(228, 48);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 40;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Date Range";
		this.dtpInvTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpInvTo;
		location = new System.Drawing.Point(118, 19);
		dateTimePicker5.Location = location;
		this.dtpInvTo.Name = "dtpInvTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpInvTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker6.Size = size;
		this.dtpInvTo.TabIndex = 34;
		this.dtpInvFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpInvFrom;
		location = new System.Drawing.Point(6, 19);
		dateTimePicker7.Location = location;
		this.dtpInvFrom.Name = "dtpInvFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpInvFrom;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker8.Size = size;
		this.dtpInvFrom.TabIndex = 33;
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label29 = this.lblSupplierRecords;
		location = new System.Drawing.Point(16, 20);
		label29.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label30 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label30.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		this.chkLastClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkLastClosing;
		location = new System.Drawing.Point(67, 44);
		checkBox11.Location = location;
		this.chkLastClosing.Name = "chkLastClosing";
		System.Windows.Forms.CheckBox checkBox12 = this.chkLastClosing;
		size = new System.Drawing.Size(188, 17);
		checkBox12.Size = size;
		this.chkLastClosing.TabIndex = 3;
		this.chkLastClosing.Text = "Display Records After Last Closing";
		this.chkLastClosing.UseVisualStyleBackColor = true;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSupplierRecords;
		location = new System.Drawing.Point(67, 17);
		comboBox5.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSupplierRecords;
		size = new System.Drawing.Size(188, 21);
		comboBox6.Size = size;
		this.cboSupplierRecords.TabIndex = 0;
		this.GroupBox7.Controls.Add(this.chkShowAll);
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox7;
		location = new System.Drawing.Point(8, 91);
		groupBox17.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox7;
		size = new System.Drawing.Size(996, 438);
		groupBox18.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.chkShowAll.AutoSize = true;
		this.chkShowAll.Checked = true;
		this.chkShowAll.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkShowAll;
		location = new System.Drawing.Point(806, 19);
		checkBox13.Location = location;
		this.chkShowAll.Name = "chkShowAll";
		System.Windows.Forms.CheckBox checkBox14 = this.chkShowAll;
		size = new System.Drawing.Size(183, 17);
		checkBox14.Size = size;
		this.chkShowAll.TabIndex = 8;
		this.chkShowAll.Text = "Show Assembly Purchase Return";
		this.chkShowAll.UseVisualStyleBackColor = true;
		this.chkShowAll.Visible = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 392);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(796, 25);
		uiCtrlGridBar5.Size = size;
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
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(651, 6);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 62;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.btnSupplier, this.btnGRNMatrix, this.btnGRNPosting, this.btnDefProducts, this.btnSysConfig, this.btnUser, this.btnGroupRight });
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
		this.btnGRNMatrix.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNMatrix.Name = "btnGRNMatrix";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnGRNMatrix;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem2.Size = size;
		this.btnGRNMatrix.Text = "GRN Matrix";
		this.btnGRNPosting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnGRNPosting.Name = "btnGRNPosting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnGRNPosting;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem3.Size = size;
		this.btnGRNPosting.Text = "Goods Receipts Posting";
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
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGRN);
		this.Name = "frmPurchaseReturnMatrix";
		this.Text = "Purchase Return Matrix";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		this.TabGRN.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cboPurchaseInv).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void FunAddBarCodePramaters(bool isPrintPreview, double LeftMargin, double RightMargin, double TopMargin, string rptFileName)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\" + rptFileName + "");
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

	public void FunAddReportNewPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("mPos_Code", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.POSCode == null, "", ModUtlVariables.gObjUserInfo.POSCode)));
			hashtable.Add("strAdjment", 0);
			hashtable.Add("strsaletax", 0);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("ReportPath", "\\Purchase\\rptReturnMatrix.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", mobjModel.return_id);
			hashtable.Add("@shopid", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("Decimals", global::Utility.Utility.gintQtyRound);
			hashtable.Add("ReportPath", "\\Purchase\\crptPurchaseReturn.rpt");
			hashtable.Add("ShopAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("ShopName", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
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
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				btnReport.Enabled = false;
				btnReportNew.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				cboSupplier.Enabled = false;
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
				btnNew.Enabled = true;
				btnSave.Enabled = false;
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
				btnReport.Enabled = true;
				btnReportNew.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					btnReportNew.Enabled = false;
					btnReport.Enabled = false;
					UiCtrlGridBar1.btnPrint.Enabled = false;
					UiCtrlGridBar2.btnPrint.Enabled = false;
				}
				else
				{
					btnReportNew.Enabled = true;
					btnReport.Enabled = true;
					UiCtrlGridBar1.btnPrint.Enabled = true;
					UiCtrlGridBar2.btnPrint.Enabled = true;
				}
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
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
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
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
				if (TabGRN.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new PurchaseReturnDAL().Deleted(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-PRM-003;SMS-PRM-006", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?BatchNo?="), mobjModel.return_batchno), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						int num = grdDtlRecords.Row;
						GetAllRecords();
						if (TabGRN.SelectedIndex == 1)
						{
							ShowDetail("ButtonClick");
						}
						else
						{
							ShowDetail();
						}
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
		AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
		foreach (DataRow row in all.Rows)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
			{
				autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
			}
		}
		cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
		DataTable all2 = new SupplierDAL().GetAll("DeActive");
		DataRow dataRow3 = all2.NewRow();
		dataRow3["Supplier ID"] = 0;
		dataRow3["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all2.Rows.InsertAt(dataRow3, 0);
		cboSupplierRecords.DisplayMember = "Supplier Name";
		cboSupplierRecords.ValueMember = "Supplier ID";
		cboSupplierRecords.DataSource = all2;
		DataTable all3 = new LineItemDAL().GetAll();
		DataRow dataRow4 = all3.NewRow();
		cboLineItem.DisplayMember = "Line Item Name";
		cboLineItem.ValueMember = "Line Item ID";
		cboLineItem.DataSource = all3;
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
			suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
			string s = txtReturnAmount.Text.Trim();
			SuppPurchaseReturn suppPurchaseReturn2 = suppPurchaseReturn;
			double result = suppPurchaseReturn2.return_amount;
			double.TryParse(s, out result);
			suppPurchaseReturn2.return_amount = result;
			suppPurchaseReturn.return_amount *= -1.0;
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
			}
			suppPurchaseReturn.User = ModUtlVariables.gObjUserInfo;
			suppPurchaseReturn.CallFromPurchaseReturnMatrix = true;
			suppPurchaseReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.ActivityLog.ScreenTitle = TabPgPurchaseOrder.Text;
			suppPurchaseReturn.ActivityLog.LogGroup = "Purchase";
			suppPurchaseReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			suppPurchaseReturn.ActivityLog.Source = "Purchase Return Matrix";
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
		int[] array = new int[1];
		int num = 0;
		checked
		{
			try
			{
				int length = Enum.GetValues(typeof(EnumDtlGrid)).Length;
				int num2 = grdDtlRecords.RootTable.Columns.Count - 3;
				int num3 = length;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDtlRecords.GetTotalRow().Cells[num3].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdDtlRecords.GetTotalRow().Cells[num3].Text) >= 0.0) ? true : false)
					{
						array[num] = num3;
						array = (int[])Utils.CopyArray(array, new int[array.GetUpperBound(0) + 1 + 1]);
						num++;
					}
					num3++;
				}
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				SuppPurchaseReturn suppPurchaseReturn = mObjModel;
				int num6 = dtSet.Rows.Count - 1;
				int num7 = 0;
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					int num9 = array.Length - 2;
					num = 0;
					while (true)
					{
						int num10 = num;
						num5 = num9;
						if (num10 > num5)
						{
							break;
						}
						string caption = dtSet.Columns[array[num]].Caption;
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID]= '", dtSet.Rows[num7]["product_id"]), "' And [Size]= '"), caption), "' And [Combinition Name]= '"), dtSet.Rows[num7]["Color"]), "'")));
						if (!((filterDataFromDataTable == null) | (filterDataFromDataTable.Count == 0)))
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RowState, "Added", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])), 1, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])), 0, TextCompare: false)) ? true : false)
							{
								if (mObjModel.DeletedIDs.Length == 0)
								{
									mObjModel.DeletedIDs = Conversions.ToString(filterDataFromDataTable[0]["Product Item ID"]);
								}
								else
								{
									mObjModel.DeletedIDs = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(mObjModel.DeletedIDs + ",", filterDataFromDataTable[0]["Product Item ID"]));
								}
							}
							else
							{
								suppPurchaseReturn.ProInv = new ProductionInventory();
								if (global::Utility.Utility.gblnMultiCurrencyON)
								{
									suppPurchaseReturn.ExchangeRate = ModUtlVariables.ExchangeRate;
								}
								suppPurchaseReturn.ProInv.transaction_date = mObjModel.return_date;
								suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								suppPurchaseReturn.ProInv.Product_Item_ID = Conversions.ToInteger(filterDataFromDataTable[0]["Product Item ID"]);
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7][array[num]])))
								{
									dtSet.Rows[num7][array[num]] = 0;
								}
								suppPurchaseReturn.ProInv.transfer_quantity = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dtSet.Rows[num7][array[num]], -1));
								suppPurchaseReturn.ProInv.Purchase_qty = Conversions.ToDouble(dtSet.Rows[num7][array[num]]);
								suppPurchaseReturn.ProInv.comments = dtSet.Rows[num7]["Comments"].ToString();
								suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
								suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])))
								{
									suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])), global::Utility.Utility.gintAmountRound);
									suppPurchaseReturn.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Rate"])), global::Utility.Utility.gintAmountRound);
								}
								suppPurchaseReturn.ProInv.product_ref_no = "";
								suppPurchaseReturn.ProInv.expiry_date = expiry_date;
								suppPurchaseReturn.ProInv.Purchase_Unit = dtSet.Rows[num7]["Unit"].ToString().Replace("'", "");
								suppPurchaseReturn.ProInv.Purchase_factor = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Qty/Unit"]));
								ProductionInventory proInv = suppPurchaseReturn.ProInv;
								Type typeFromHandle = typeof(Math);
								object[] array2 = new object[2]
								{
									RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["R Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["R Price"]))),
									global::Utility.Utility.gintAmountRound
								};
								object[] arguments = array2;
								bool[] array3 = new bool[2] { false, true };
								object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array3);
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
								}
								proInv.price = Conversions.ToDouble(value);
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(37))))
								{
									suppPurchaseReturn.ProInv.pro_Weight = 0;
								}
								else
								{
									suppPurchaseReturn.ProInv.pro_Weight = (int)Math.Round(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(37))), global::Utility.Utility.gintQtyRound));
								}
								ProductionInventory proInv2 = suppPurchaseReturn.ProInv;
								Type typeFromHandle2 = typeof(Math);
								object[] array4 = new object[2]
								{
									RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Total Amt"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num7]["Total Amt"]))),
									global::Utility.Utility.gintAmountRound
								};
								object[] arguments2 = array4;
								array3 = new bool[2] { false, true };
								object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array3);
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
								}
								proInv2.Total_Amount = Conversions.ToDouble(value2);
								suppPurchaseReturn.ProInv.RowState = RowState;
								suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
							}
						}
						num++;
					}
					num7++;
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
			text = " Where (tblSuppPurchaseReturn.shop_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "')  AND (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "')";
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSearchInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblSupplierInvoice.invoice_no  = '" + txtSearchInvNo.Text.Trim() + "'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchNoFrom.Text, string.Empty, TextCompare: false) != 0 && Conversions.ToInteger(txtBatchNoFrom.Text) > 0)
			{
				text = text + " AND retqty.batch_No  >= " + Conversions.ToString(Conversions.ToInteger(txtBatchNoFrom.Text));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchNoto.Text.Trim(), string.Empty, TextCompare: false) != 0 && Conversions.ToInteger(txtBatchNoto.Text) > 0)
			{
				text = text + " AND retqty.batch_No  <= " + Conversions.ToString(Conversions.ToInteger(txtBatchNoto.Text));
			}
			if (dataRow == null)
			{
				text = text + " AND  convert(datetime, convert(varchar , left(tblSuppPurchaseReturn.return_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			chkShowAll.Checked = false;
			if (!chkShowAll.Checked)
			{
				text = text + " AND tblSuppPurchaseReturn.IsAssembly = " + Conversions.ToString(Convert.ToByte(chkShowAll.Checked));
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
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
					result = false;
					return result;
				}
				if (cboSupplier.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					cboSupplier.Focus();
					result = false;
					return result;
				}
				if (Conversion.Val(txtBatchNo.Text) == 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchCntZero"));
					txtBatchNo.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtPurchaseReturnNo.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterReturnInvNo"));
					txtPurchaseReturnNo.Focus();
					result = false;
					return result;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && grdDtlRecords.RecordCount == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					uiCtrlProductCode.Focus();
					result = false;
					return result;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns["Total Quantity"], AggregateFunction.Sum), 0, TextCompare: false)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
					grdDtlRecords.MoveLast();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ZeroRate() && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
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
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				if (!BlockNegativeInventoryOnSave())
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
			FillModel();
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPurchaseReturnMatrix"));
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				result = new PurchaseReturnDAL().IsValidateForDelete(mobjModel);
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0)
			{
				result = new PurchaseReturnDAL().isValidateForUpdate(mobjModel);
				return result;
			}
			result = new PurchaseReturnDAL().IsValidateForSave(ref mobjModel);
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

	private bool BlockNegativeInventoryOnSave()
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR"), "True", TextCompare: false) == 0)
				{
					int num = 0;
					int[] array = new int[1];
					int num2 = 0;
					string empty = string.Empty;
					int num3 = 0;
					DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
					int length = Enum.GetValues(typeof(EnumDtlGrid)).Length;
					int num4 = grdDtlRecords.RootTable.Columns.Count - 3;
					num2 = length;
					while (true)
					{
						int num5 = num2;
						int num6 = num4;
						if (num5 > num6)
						{
							break;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDtlRecords.GetTotalRow().Cells[num2].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdDtlRecords.GetTotalRow().Cells[num2].Text) >= 0.0) ? true : false)
						{
							array[num3] = num2;
							array = (int[])Utils.CopyArray(array, new int[array.GetUpperBound(0) + 1 + 1]);
							num3++;
						}
						num2++;
					}
					DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
					int num7 = dataTable.Rows.Count - 1;
					num = 0;
					string text = default(string);
					while (true)
					{
						int num8 = num;
						int num6 = num7;
						if (num8 > num6)
						{
							break;
						}
						int num9 = array.Length - 2;
						num3 = 0;
						while (true)
						{
							int num10 = num3;
							num6 = num9;
							if (num10 > num6)
							{
								break;
							}
							empty = dataTable.Columns[array[num3]].Caption;
							DataRow[] array2 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID]= '", dataTable.Rows[num]["product_id"]), "' And [Size]= '"), empty), "' And [Combinition Name]= '"), dataTable.Rows[num]["Color"]), "'")));
							if (array2.Length > 0)
							{
								double num11 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num][array[num3]])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num][array[num3]]))));
								long sKUId = Convert.ToInt64(RuntimeHelpers.GetObjectValue(array2[0]["Product Item ID"]));
								if (!CheckStock(sKUId, num11))
								{
									dataTable.Rows[num][array[num3]] = Math.Round(0m, global::Utility.Utility.gintAmountRound);
									DataRow dataRow = dataTable.Rows[num];
									Type typeFromHandle = typeof(Math);
									object[] array3 = new object[2]
									{
										Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num]["Total Quantity"], num11),
										global::Utility.Utility.gintQtyRound
									};
									object[] arguments = array3;
									bool[] array4 = new bool[2] { false, true };
									object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
									if (array4[1])
									{
										global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
									}
									dataRow["Total Quantity"] = RuntimeHelpers.GetObjectValue(obj);
									DataRow dataRow2 = dataTable.Rows[num];
									Type typeFromHandle2 = typeof(Math);
									object[] array5 = new object[2]
									{
										Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num]["Total Quantity"], dataTable.Rows[num]["Rate"]),
										global::Utility.Utility.gintAmountRound
									};
									object[] arguments2 = array5;
									array4 = new bool[2] { false, true };
									object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
									if (array4[1])
									{
										global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
									}
									dataRow2["Total Amount"] = RuntimeHelpers.GetObjectValue(obj2);
									text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", array2[0]["Product Code"])) : Conversions.ToString(array2[0]["Product Code"]));
								}
							}
							num3++;
						}
						num++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventoryPurchase") + " Following Products have negative stock:  " + text);
						txtReturnAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotalRow().Cells["Total Amount"].Value)), global::Utility.Utility.gintAmountRound));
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
	}

	private bool BlockNegativeInventoryOnUpdate()
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Stock_PR"), "True", TextCompare: false) == 0)
				{
					int num = 0;
					int[] array = new int[1];
					int num2 = 0;
					string empty = string.Empty;
					int num3 = 0;
					DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
					int length = Enum.GetValues(typeof(EnumDtlGrid)).Length;
					int num4 = grdDtlRecords.RootTable.Columns.Count - 3;
					num2 = length;
					while (true)
					{
						int num5 = num2;
						int num6 = num4;
						if (num5 > num6)
						{
							break;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdDtlRecords.GetTotalRow().Cells[num2].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdDtlRecords.GetTotalRow().Cells[num2].Text) >= 0.0) ? true : false)
						{
							array[num3] = num2;
							array = (int[])Utils.CopyArray(array, new int[array.GetUpperBound(0) + 1 + 1]);
							num3++;
						}
						num2++;
					}
					DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
					DataTable dataTable3 = new PurchaseReturnDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtBatchNo.Text), dtpDate.Value);
					int num7 = dataTable.Rows.Count - 1;
					num = 0;
					string text = default(string);
					while (true)
					{
						int num8 = num;
						int num6 = num7;
						if (num8 > num6)
						{
							break;
						}
						int num9 = array.Length - 2;
						num3 = 0;
						while (true)
						{
							int num10 = num3;
							num6 = num9;
							if (num10 > num6)
							{
								break;
							}
							if (dataTable.Rows[num].RowState != DataRowState.Deleted)
							{
								empty = dataTable.Columns[array[num3]].Caption;
								DataRow[] array2 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID]= '", dataTable.Rows[num]["product_id"]), "' And [Size]= '"), empty), "' And [Combinition Name]= '"), dataTable.Rows[num]["Color"]), "'")));
								if (array2.Length > 0)
								{
									double num11 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num][array[num3]])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num][array[num3]]))));
									long num12 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(array2[0]["Product Item ID"]));
									DataRow[] array3 = dataTable3.Select("Product_Item_ID = " + Conversions.ToString(num12));
									if (array3.Length > 0)
									{
										double num13 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num11, array3[0]["Unit Qty"]));
										if (num13 > 0.0)
										{
											double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num12);
											if (num13 > currentSKUStock)
											{
												dataTable.Rows[num][array[num3]] = Math.Round(0m, global::Utility.Utility.gintQtyRound);
												DataRow dataRow = dataTable.Rows[num];
												Type typeFromHandle = typeof(Math);
												object[] array4 = new object[2]
												{
													Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num]["Total Quantity"], num11),
													global::Utility.Utility.gintQtyRound
												};
												object[] arguments = array4;
												bool[] array5 = new bool[2] { false, true };
												object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array5);
												if (array5[1])
												{
													global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
												}
												dataRow["Total Quantity"] = RuntimeHelpers.GetObjectValue(obj);
												DataRow dataRow2 = dataTable.Rows[num];
												Type typeFromHandle2 = typeof(Math);
												object[] array6 = new object[2]
												{
													Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num]["Total Quantity"], dataTable.Rows[num]["Rate"]),
													global::Utility.Utility.gintAmountRound
												};
												object[] arguments2 = array6;
												array5 = new bool[2] { false, true };
												object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array5);
												if (array5[1])
												{
													global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[1]), typeof(int));
												}
												dataRow2["Total Amount"] = RuntimeHelpers.GetObjectValue(obj2);
												text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", array2[0]["Product Code"])) : Conversions.ToString(array2[0]["Product Code"]));
											}
										}
									}
									else
									{
										double currentSKUStock2 = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num12);
										if (num11 > currentSKUStock2)
										{
											dataTable.Rows[num][array[num3]] = Math.Round(0m, global::Utility.Utility.gintAmountRound);
											DataRow dataRow3 = dataTable.Rows[num];
											Type typeFromHandle3 = typeof(Math);
											object[] array6 = new object[2]
											{
												Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num]["Total Quantity"], num11),
												global::Utility.Utility.gintQtyRound
											};
											object[] arguments3 = array6;
											bool[] array5 = new bool[2] { false, true };
											object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array5);
											if (array5[1])
											{
												global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[1]), typeof(int));
											}
											dataRow3["Total Quantity"] = RuntimeHelpers.GetObjectValue(obj3);
											DataRow dataRow4 = dataTable.Rows[num];
											Type typeFromHandle4 = typeof(Math);
											array6 = new object[2]
											{
												Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num]["Total Quantity"], dataTable.Rows[num]["Rate"]),
												global::Utility.Utility.gintAmountRound
											};
											object[] arguments4 = array6;
											array5 = new bool[2] { false, true };
											object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array5);
											if (array5[1])
											{
												global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[1]), typeof(int));
											}
											dataRow4["Total Amount"] = RuntimeHelpers.GetObjectValue(obj4);
											text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", array2[0]["Product Code"])) : Conversions.ToString(array2[0]["Product Code"]));
										}
									}
								}
							}
							num3++;
						}
						num++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventoryPurchase") + " Following Products have negative stock:  " + text);
						txtReturnAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotalRow().Cells["Total Amount"].Value)), global::Utility.Utility.gintAmountRound));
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
	}

	public bool CheckStock(long SKUId, double QtyToAdd)
	{
		try
		{
			if ((QtyToAdd < 0.0) | (QtyToAdd == 0.0))
			{
				return true;
			}
			double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SKUId);
			if (currentSKUStock < QtyToAdd)
			{
				return false;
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			Mode = 0;
			strDeletedIds = "";
			grdDtlRecords.DataSource = null;
			cboSupplier.SelectedIndex = 0;
			intPkId = 0;
			txtComments.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpReturnDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			uiCtrlProductCode.Text = string.Empty;
			cboSupplier.Focus();
			uiCtrlProductCode.ProductCode = string.Empty;
			uiCtrlProductCode.Text = string.Empty;
			uiCtrlProductCode.ProductID = 0;
			uiCtrlProductCode.SizeID = 0;
			uiCtrlProductCode.CombinitionID = 0;
			uiCtrlProductCode.ProductItemID = 0;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			txtPurchaseReturnNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return));
			txtBatchNo.Text = Conversions.ToString(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return));
			cboLineItem.Enabled = true;
			gboxProduct.Enabled = true;
			TabGRN.TabIndex = 0;
			txtReturnAmount.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			cboPurchaseInv.Text = ModUtlVariables.gstrComboZeroIndexString;
			invoice_id = 0;
			txtInvBatchNo.Text = string.Empty;
			chkKeepFocus.Checked = false;
			PrevRetDate = dtpReturnDate.Value.Date;
			cboSupplier.Focus();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			TabGRN.SelectTab(0);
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
							objdall.SendSMS("SMS-PRM-001;SMS-PRM-004", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?BatchNo?="), mobjModel.return_batchno), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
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
						if (grdAllRecords.RowCount > 0)
						{
							grdAllRecords.Row = grdAllRecords.RowCount - 1;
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
				if (TabGRN.SelectedIndex == 1)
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
							objdall.SendSMS("SMS-PRM-002;SMS-PRM-005", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?Quantity?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 2], AggregateFunction.Sum)))), ";?Amount?="), Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1], AggregateFunction.Sum)))), ";?BatchNo?="), mobjModel.return_batchno), ";?SupplierName?="), cboSupplier.Text), "")), mobjModel.supplier_id);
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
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

	private void frmGRNMatrix_Activated(object sender, EventArgs e)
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

	private void frmPurchaseReturnMatrix_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmGRNMatrix_KeyDown(object sender, KeyEventArgs e)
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
					Update();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ShowDetail();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdDtlRecords.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdDtlRecords, null);
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Purchase Return Matrix");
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
			if ((e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F2))
			{
				uiCtrlProductCode.Focus();
				uiCtrlProductCode.txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.F6)
			{
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyVersion, "1", TextCompare: false) == 0) & Basic))
				{
					uiCtrlProductCode.Focus();
					uiCtrlProductCode.txtProductCode.SelectAll();
				}
			}
			else
			{
				if (!(e.Control & (e.KeyCode == Keys.P)))
				{
					return;
				}
				if (chkPrintPrice.Checked)
				{
					if (btnReportNew.Enabled)
					{
						EventArgs e2 = new EventArgs();
						btnReportNew_Click(btnReportNew, e2);
					}
				}
				else if (btnReport.Enabled)
				{
					EventArgs e3 = new EventArgs();
					btnReport_Click(btnReport, e3);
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
	}

	private void frmGRNMatrix_Load(object sender, EventArgs e)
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
			blnWeightedPrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Weighted_Price"), "True", TextCompare: false) == 0, true, false));
			blnEditablePrice = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"), "True", TextCompare: false) == 0, true, false));
			blnIsEnblePurchaseAtReplicatedShop = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("IsEnblePurchaseAtReplicatedShop")) != 0.0;
			chkProductDetail.Checked = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")) != 0.0;
			dtpDate.Value = CBOCollectionDAL.GetServerDateTime();
			if (blnIsEnblePurchaseAtReplicatedShop)
			{
				if (Conversions.ToBoolean("Not Publisher"))
				{
					uiCtrlProductCode.Enabled = false;
					chkKeepFocus.Visible = false;
					blnEditablePrice = false;
				}
				if (((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("HO")) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("Admin")))
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
			}
			UiCtrlGridBar1.btnGridReSize.Enabled = true;
			chkPrintPreview.Checked = true;
			KeyPreview = true;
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
			SetConfigurationBaseSetting();
			UiCtrlGridBar1.txtGridTitle.Text = "Purchase Return Matrix";
			UiCtrlGridBar2.txtGridTitle.Text = "Purchase Return Matrix";
			chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "True", TextCompare: false) == 0, true, false));
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				txtReturnAmount.PasswordChar = '*';
				txtInvoiceAmount.PasswordChar = '*';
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount != 0)
			{
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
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

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				grdDtlRecords.SetValue(grdDtlRecords.RootTable.Columns.Count - 1, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(grdDtlRecords.RootTable.Columns.Count - 2), grdDtlRecords.GetValue(11)));
				grdDtlRecords.Refresh();
				grdDtlRecords.UpdateData();
				txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[grdDtlRecords.RootTable.Columns.Count - 1].Text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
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
					string empty = string.Empty;
					short num = (short)Enum.GetValues(typeof(EnumDtlGrid)).Length;
					short num2 = (short)(grdDtlRecords.CurrentRow.Cells.Count - 3);
					short num3 = num;
					while (true)
					{
						short num4 = num3;
						short num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblProductItem.Product_Item_ID FROM         tblProductItem INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id WHERE     (tblProductItem.Product_ID = ", grdDtlRecords.CurrentRow.Cells[2].Value), ") AND (tblDefSizes.field_code = '"), grdDtlRecords.RootTable.Columns[num3].Caption), "') AND (tblDefCombinitions.field_name = '"), grdDtlRecords.CurrentRow.Cells[6].Value), "') AND "), " (tblDefSizes.line_item_id = "), cboLineItem.SelectedValue), ") AND (tblDefCombinitions.line_item_id = "), cboLineItem.SelectedValue), ")"));
						int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
						if (num6 != 0)
						{
							strDeletedIds = strDeletedIds + "," + num6;
						}
						num3 = (short)unchecked(num3 + 1);
					}
				}
				grdDtlRecords.AllowDelete = InheritableBoolean.True;
				if (grdDtlRecords.RecordCount == 1)
				{
					grdDtlRecords.DataSource = null;
					GetDetailRecords();
					txtInvoiceAmount.Text = string.Empty;
				}
				else
				{
					grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
					grdDtlRecords.Delete();
					grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
				}
				CalcInvAmt();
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
			cboPurchaseInv.ValueChanged -= cboPurchaseInv_ValueChanged;
			cboPurchaseInv.Text = ModUtlVariables.gstrComboZeroIndexString;
			cboPurchaseInv.ValueChanged += cboPurchaseInv_ValueChanged;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     tblDefSizes.field_code       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.product_id ='" + Conversions.ToString(uiCtrlProductCode.ProductID), "') AND (tblDefProducts.line_item_id IN ("), cboLineItem.SelectedValue), ")) AND (tblDefCombinitions.field_name = '"), uiCtrlProductCode.CombinitionName.Replace("'", "''")), "') AND (tblDefProductPrice.end_date is Null ) And "), " (tblDefSizes.field_Code = '"), uiCtrlProductCode.SizeCode), "') "));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeNotExisitsValidation"));
				return;
			}
			GetDetailRecords();
			if (!chkKeepFocus.Checked)
			{
				chkHoldProduct.Focus();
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

	private void txtLoadingExpense_TextChanged(object sender, EventArgs e)
	{
		CalcInvAmt();
	}

	private void btnRates_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				grdDtlRecords.MoveFirst();
				int num = grdDtlRecords.RecordCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						grdDtlRecords.SetValue(11, 0);
						grdDtlRecords.SetValue(23, 0);
						grdDtlRecords.Refresh();
						grdDtlRecords.MoveNext();
						num2++;
						continue;
					}
					break;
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				Mode = 1;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			string value = Conversions.ToString(grdAllRecords.CurrentRow.Cells["return no"].Value);
			int num = Conversions.ToInteger(grdAllRecords.CurrentRow.Cells["shop_Id"].Value);
			string text = " and shop_id=" + Conversions.ToString(num);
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
			TabGRN.SelectedIndex = 0;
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

	private void cboSupplierRecords_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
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

	private void TabGRN_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
			{
				if ((grdAllRecords.DataSource == null) | (grdAllRecords.RecordCount == 0))
				{
					Mode = 3;
				}
				else
				{
					Mode = 1;
				}
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
				cboSupplierRecords.DisplayMember = "Supplier Name";
				cboSupplierRecords.ValueMember = "Supplier ID";
				cboSupplierRecords.DataSource = dataTable;
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
					{
						autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
					}
				}
				cboSupplierRecords.AutoCompleteCustomSource = autoCompleteStringCollection;
				return;
			}
			DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = dataTable2;
			AutoCompleteStringCollection autoCompleteStringCollection2 = new AutoCompleteStringCollection();
			foreach (DataRow row2 in dataTable2.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row2["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection2.Add(Conversions.ToString(row2["Supplier Name"]));
				}
			}
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection2;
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
			PurchaseReturnDAL.proPurchasePrint(mobjModel, Conversions.ToInteger(Interaction.IIf(chkPrintPrice.Checked, 1, 0)), ModUtlVariables.gObjUserInfo.POSCode);
			FunAddReportNewPramaters();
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

	private void btnReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			FillModel();
			FunAddReportPramaters();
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

	private void cboSupplier_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cboSupplier.FindStringExact(cboSupplier.Text) < 0)
			{
				cboSupplier.SelectedIndex = 0;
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

	private void UiCtrlAddSupplier1_SupplierAdded(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = dataTable;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cboSupplier.AutoCompleteCustomSource = autoCompleteStringCollection;
			if (cboSupplierRecords.Items.Count > 0)
			{
				cboSupplierRecords.SelectedIndex = 0;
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

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			cboLineItem.Enabled = false;
			if ((TabGRN.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			checked
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row -= 1;
				}
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", grdAllRecords.GetValue(11).ToString()));
				txtBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))), "", grdAllRecords.GetValue(6).ToString()));
				dtpDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8))), DateAndTime.Now, grdAllRecords.GetValue(8).ToString()));
				dtpReturnDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(2))), DateAndTime.Now, grdAllRecords.GetValue(2).ToString()));
				PrevRetDate = dtpReturnDate.Value;
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), "", grdAllRecords.GetValue(12).ToString()));
				txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), "", grdAllRecords.GetValue(10).ToString()))), 2));
				txtPurchaseReturnNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(1))), "", grdAllRecords.GetValue(1).ToString()));
				txtReturnAmount.Text = Conversions.ToString(Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString())))));
				txtInvBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), "", grdAllRecords.GetValue(9).ToString()));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				DataTable dataTable = new PurchaseReturnDAL().RetrieveRecord_Matrix(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtBatchNo.Text), blnMatrix: true);
				string text = string.Empty;
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", dataTable.Rows[num2]["product_id"]));
					num2++;
				}
				text = text.Remove(0, 1);
				string text2 = "Select Count(Distinct(line_item_id)) AS LineItemCount from tbldefProducts where product_id in (" + text + ")";
				DataTable dataTable2 = (DataTable)new GRNDAL().GetLineItemCount(text);
				int index = dataTable2.Rows.Count - 1;
				if (dataTable2.Rows.Count >= 2)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPReturnCantOpen"));
					ReSetControls();
					return;
				}
				if ((dataTable2.Rows.Count != 0) | (dataTable2 != null))
				{
					cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable2.Rows[index]["LineItem"]);
				}
				if (Mode == 1)
				{
					cboLineItem.Enabled = false;
				}
				DataTable dataTable3 = dataTable.Clone();
				dataTable3.Clear();
				text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, field_Code as size, line_item_id  From tblDefSizes  Where (line_item_id in (", cboLineItem.SelectedValue), ")) "), " Order By tblDefSizes.sort_order,  tblDefSizes.field_code asc"));
				DataTable dataTable4 = new DALReports().GetDataTable(text2);
				foreach (DataRow row in dataTable4.Rows)
				{
					DataColumn dataColumn = new DataColumn(Conversions.ToString(row["Size"]), typeof(double));
					DataColumn dataColumn2 = new DataColumn(Conversions.ToString(row["Size"]), typeof(double));
					if (!dataTable.Columns.Contains(dataColumn.ColumnName))
					{
						dataTable.Columns.Add(dataColumn);
					}
					if (!dataTable3.Columns.Contains(dataColumn2.ColumnName))
					{
						dataTable3.Columns.Add(dataColumn2);
					}
				}
				dataTable3.Columns.Add("Total Quantity", typeof(double));
				dataTable3.Columns.Add("Total Amount", typeof(double));
				dataTable.Columns.Add("Total Quantity", typeof(double));
				dataTable.Columns.Add("Total Amount", typeof(double));
				string[] array = new string[2];
				dataTable3.PrimaryKey = new DataColumn[2]
				{
					dataTable3.Columns["Product"],
					dataTable3.Columns["Color"]
				};
				int num5 = dataTable.Rows.Count - 1;
				int num6 = 0;
				bool flag = default(bool);
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (dataTable3.Rows.Count != 0)
					{
						array[0] = Conversions.ToString(dataTable.Rows[num6]["Product"]);
						array[1] = Conversions.ToString(dataTable.Rows[num6]["Color"]);
						flag = false;
						DataRow dataRow2 = dataTable3.Rows.Find(array);
						if (dataRow2 != null)
						{
							NewLateBinding.LateSet(dataRow2, null, "Item", new object[2]
							{
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Size"]),
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Pack Qty"])
							}, null, null);
							dataRow2["Total Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Total Quantity"], dataTable.Rows[num6]["Pack Qty"]);
							dataRow2["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Rate"])), 0, RuntimeHelpers.GetObjectValue(dataRow2["Rate"])), dataRow2["Total Quantity"]);
							flag = true;
						}
					}
					if (!flag)
					{
						DataRow dataRow3 = dataTable3.NewRow();
						dataRow3.ItemArray = dataTable.Rows[num6].ItemArray;
						dataTable3.Rows.Add(dataRow3);
						array[0] = Conversions.ToString(dataTable.Rows[num6]["Product"]);
						array[1] = Conversions.ToString(dataTable.Rows[num6]["Color"]);
						DataRow dataRow4 = dataTable3.Rows.Find(array);
						if (dataRow4 != null)
						{
							NewLateBinding.LateSet(dataRow4, null, "Item", new object[2]
							{
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Size"]),
								RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Pack Qty"])
							}, null, null);
							dataRow4["Total Quantity"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Pack Qty"]);
							dataRow4["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow4["Rate"])), 0, RuntimeHelpers.GetObjectValue(dataRow4["Rate"])), dataRow4["Total Quantity"]);
						}
					}
					num6++;
				}
				grdDtlRecords.ClearStructure();
				grdDtlRecords.DataSource = dataTable3;
				grdDtlRecords.RetrieveStructure();
				Mode = 1;
				ApplyDetailGridSettings();
			}
			if (grdDtlRecords.RecordCount > 0)
			{
				ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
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
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(11))) == 0.0)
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

	private void CalcInvAmt()
	{
		try
		{
			if (grdDtlRecords.RowCount > 0)
			{
				txtReturnAmount.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[checked(grdDtlRecords.RootTable.Columns.Count - 1)], AggregateFunction.Sum))));
			}
			else
			{
				txtReturnAmount.Text = "";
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

	public void GetDetailRecords(int PONo = 0, int SKU = 0, string Condition = "")
	{
		int num = 6;
		try
		{
			int num2 = Conversions.ToInteger(Interaction.IIf(Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(cboPurchaseInv.Value)), RuntimeHelpers.GetObjectValue(cboPurchaseInv.Value), 0));
			int noOfSKUs = new PurchaseReturnDAL().GetNoOfSKUs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cboSupplier.SelectedValue), num2, txtInvBatchNo.Text);
			if (grdDtlRecords.RecordCount > 0)
			{
				grdDtlRecords.MoveFirst();
			}
			int num3 = checked(grdDtlRecords.RecordCount - 1);
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (((double)uiCtrlProductCode.ProductID == Conversions.ToDouble(grdDtlRecords.GetValue(2).ToString())) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uiCtrlProductCode.CombinitionName, grdDtlRecords.GetValue(6).ToString(), TextCompare: false) == 0))
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdDtlRecords.DataSource;
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num4][uiCtrlProductCode.SizeCode])))
					{
						dataTable.Rows[num4][uiCtrlProductCode.SizeCode] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
					}
					else
					{
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
						{
							num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAlreadyExistsGRN") + " ", dataTable.Rows[num4][uiCtrlProductCode.SizeCode]), ","), ModUtlGlobalFunctions.GetMessageString("gMsgAddMoreQty"))), ModUtlGlobalFunctions.GetMessageString("gMsgConfirmation"), MessageBoxButtons.YesNo);
						}
						if (num == 6)
						{
							dataTable.Rows[num4][uiCtrlProductCode.SizeCode] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num4][uiCtrlProductCode.SizeCode], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
						}
					}
					dataTable.Rows[num4]["Total Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num4]["Total Quantity"], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
					dataTable.Rows[num4]["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[num4]["Total Quantity"], dataTable.Rows[num4]["Rate"]);
					grdDtlRecords.RootTable.Columns[uiCtrlProductCode.SizeCode.ToString()].Visible = true;
					grdDtlRecords.DataSource = dataTable;
					grdDtlRecords.Refresh();
					CalcInvAmt();
					return;
				}
				grdDtlRecords.MoveNext();
				num4 = checked(num4 + 1);
			}
			DataTable detailForMatrix = new PurchaseReturnDAL().GetDetailForMatrix(Conversions.ToInteger(cboLineItem.SelectedValue), uiCtrlProductCode.ProductItemID, dtpDate.Value, noOfSKUs, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, num2, "", uiCtrlProductCode.Qty);
			if ((detailForMatrix.Rows.Count > 0) & !blnFromPO)
			{
				detailForMatrix.Rows[0][22] = uiCtrlProductCode.Qty;
				detailForMatrix.Rows[0][22] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(uiCtrlProductCode.Qty, detailForMatrix.Rows[0][9]);
			}
			if (num2 != 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID] = ", detailForMatrix.Rows[0]["product_id"])));
				if ((filterDataFromDataTable.Count != 0) | (filterDataFromDataTable != null))
				{
					cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0][0]);
				}
				cboLineItem.Enabled = false;
			}
			DataTable dataTable2 = new DataTable();
			if (grdDtlRecords.RecordCount == 0)
			{
				grdDtlRecords.ClearStructure();
				grdDtlRecords.DataSource = detailForMatrix;
			}
			else
			{
				if (detailForMatrix.Rows.Count == 0)
				{
					return;
				}
				dataTable2 = (DataTable)grdDtlRecords.DataSource;
				dataTable2.ImportRow(detailForMatrix.Rows[0]);
				grdDtlRecords.DataSource = dataTable2;
			}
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
					grdDtlRecords.RootTable.Columns[num2].Selectable = false;
					num2++;
				}
				int num5 = grdDtlRecords.RootTable.Columns.Count - 1;
				num2 = 0;
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].FormatString = "";
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[3].Visible = true;
				grdDtlRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecords.RootTable.Columns[6].Visible = true;
				grdDtlRecords.RootTable.Columns[8].Visible = true;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[11].Visible = true;
				grdDtlRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				foreach (GridEXColumn column in grdDtlRecords.RootTable.Columns)
				{
					if (column.Index <= Enum.GetValues(typeof(EnumDtlGrid)).Length - 1)
					{
						continue;
					}
					column.Visible = true;
					if (column.Index < grdDtlRecords.RootTable.Columns.Count - 2)
					{
						column.Selectable = true;
						column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						column.TextAlignment = TextAlignment.Far;
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						if (Mode == 1 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdDtlRecords.GetTotal(grdDtlRecords.RootTable.Columns[column.Index], AggregateFunction.Sum), 0, TextCompare: false))
						{
							grdDtlRecords.RootTable.Columns[column.Index].Visible = false;
						}
					}
					else
					{
						column.TextAlignment = TextAlignment.Far;
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					}
				}
				grdDtlRecords.RootTable.Columns[3].Width = 130;
				grdDtlRecords.RootTable.Columns[4].Width = 220;
				grdDtlRecords.RootTable.Columns[6].Width = 75;
				grdDtlRecords.RootTable.Columns[8].Width = 75;
				grdDtlRecords.RootTable.Columns[11].Width = 75;
				if (blnWeightedPrice)
				{
					grdDtlRecords.RootTable.Columns[11].Selectable = true;
					grdDtlRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				if (blnEditablePrice)
				{
					grdDtlRecords.RootTable.Columns[8].Selectable = true;
					grdDtlRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				grdDtlRecords.RootTable.Columns[22].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[32].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[33].Selectable = true;
				grdDtlRecords.RootTable.Columns[33].ButtonStyle = ButtonStyle.ButtonCell;
				int num7 = grdDtlRecords.RootTable.Columns.Count - 1;
				num2 = 35;
				while (true)
				{
					int num8 = num2;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					grdDtlRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					num2++;
				}
				CalcInvAmt();
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[33].Position = grdDtlRecords.RootTable.Columns.Count - 1;
				grdDtlRecords.RootTable.Columns[33].Visible = true;
				grdDtlRecords.RootTable.Columns[33].ButtonDisplayMode = CellButtonDisplayMode.Always;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[11].Visible = true;
					grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = true;
					if (mobjControlList["Editable_Rate"] == null)
					{
						grdDtlRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[11].EditType = EditType.TextBox;
					}
				}
				else
				{
					grdDtlRecords.RootTable.Columns[11].Visible = false;
					grdDtlRecords.RootTable.Columns[grdDtlRecords.RootTable.Columns.Count - 1].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
					if (grdAllRecords.Row < grdAllRecords.RowCount - 1)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RecordCount == 0)
					{
						return;
					}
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

	private void cboLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				if (dataTable != null && var)
				{
					string text = string.Empty;
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ", ", dataTable.Rows[num2]["product_id"]));
						num2++;
					}
					text = text.Remove(0, 1);
					DataTable dataTable2 = (DataTable)new GRNDAL().GetLineItemCount(text);
					if (!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboLineItem.SelectedValue, dataTable2.Rows[0]["LineItem"], TextCompare: false))))
					{
						return;
					}
					if ((cboLineItem.Enabled && grdDtlRecords.RowCount != 0) ? true : false)
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you shure you want to clear the grid?", MessageBoxDefaultButton.Button1);
						}
						if (dialogResult != DialogResult.Yes)
						{
							var = false;
							cboLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["LineItem"]);
							return;
						}
					}
					grdDtlRecords.DataSource = null;
					if (cboPurchaseInv.SelectedIndex <= 0)
					{
						txtInvBatchNo.Text = "";
						txtInvoiceAmount.Text = "";
						txtInvoiceNo.Text = "";
					}
				}
				var = true;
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

	private void grdDtlRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		checked
		{
			try
			{
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(e.Value, 0, TextCompare: false))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
				if ((e.Column.Index > Enum.GetValues(typeof(EnumDtlGrid)).Length - 1) & (e.Column.Index < grdDtlRecords.RootTable.Columns.Count - 2))
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true, 7);
				}
				if (e.Column.Index == 11)
				{
					ModUtlGlobalFunctions.Input_ForGridCell(e, IsNumeric: true);
				}
				if (e.Column.Index >= Enum.GetValues(typeof(EnumDtlGrid)).Length)
				{
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     tblDefSizes.field_code       FROM         tblDefProducts INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE     (tblDefProducts.product_id ='" + e.Column.GridEX.GetRow().Cells[2].Value.ToString(), "') AND (tblDefProducts.line_item_id IN ("), cboLineItem.SelectedValue), ")) AND (tblDefCombinitions.field_name = '"), e.Column.GridEX.GetRow().Cells[6].Value.ToString()), "') AND (tblDefProductPrice.end_date is Null ) And "), " (tblDefSizes.field_Code = '"), e.Column.Caption), "') "));
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					if (dataRow == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeorPriceValidation"));
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					}
					int num = Enum.GetValues(typeof(EnumDtlGrid)).Length - 1;
					int num2 = grdDtlRecords.RootTable.Columns.Count - 3;
					int num3 = num;
					double num6 = default(double);
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(e.Value, 0, TextCompare: false))
						{
							Type typeFromHandle = typeof(Math);
							object[] array = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), 0, RuntimeHelpers.GetObjectValue(e.Value))),
								global::Utility.Utility.gintQtyRound
							};
							bool[] array2 = new bool[2] { false, true };
							object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							e.Value = RuntimeHelpers.GetObjectValue(obj);
						}
						num6 = ((num3 != e.Column.Index) ? (num6 + Conversion.Val(grdDtlRecords.GetRow().Cells[num3].Text)) : (num6 + Conversion.Val(e.Value.ToString())));
						num3++;
					}
					grdDtlRecords.GetRow().Cells["Total Quantity"].Value = num6;
					grdDtlRecords.GetRow().Cells["Total Amount"].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(num6), grdDtlRecords.GetRow().Cells["Rate"].Value);
					if (e.Column.Index == 11)
					{
						DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " [Product Name] = '" + grdDtlRecords.GetValue(4).ToString() + "'");
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0][20], 2, TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPercCostNotChange"));
							e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
						}
					}
				}
				grdDtlRecords.Refresh();
				txtReturnAmount.Text = grdDtlRecords.GetTotalRow().Cells[grdDtlRecords.RootTable.Columns.Count - 1].Text;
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

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				TabGRN.SelectedIndex = 0;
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

	private void TabGRN_MouseDown(object sender, MouseEventArgs e)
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

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txtInvBatchNo.Text = "";
			txtInvoiceAmount.Text = "";
			txtInvoiceNo.Text = "";
			DataTable invoices = new PurchaseReturnDAL().GetInvoices(Conversions.ToInteger(cboSupplier.SelectedValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "GRNMatrix");
			cboPurchaseInv.ValueMember = "invoice_id";
			cboPurchaseInv.DisplayMember = "invoice_no";
			DataRow dataRow = invoices.NewRow();
			dataRow["invoice_id"] = 0;
			dataRow["invoice_no"] = ModUtlVariables.gstrComboZeroIndexString;
			invoices.Rows.InsertAt(dataRow, 0);
			cboPurchaseInv.DataSource = invoices;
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
			grdDtlRecords.DataSource = null;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(cboPurchaseInv.Text), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				uiCtrlProductCode.Text = "";
				uiCtrlProductCode.ProductCode = "";
				uiCtrlProductCode.ProductItemID = 0;
				uiCtrlProductCode.SizeID = 0;
				uiCtrlProductCode.CombinitionID = 0;
				if (cboPurchaseInv.NotInList)
				{
					cboPurchaseInv.Text = string.Empty;
					return;
				}
				blnFromPO = true;
				GetInvoiceInfo();
				GetDetailRecords();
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
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtInvoiceAmount.Text), global::Utility.Utility.gintAmountRound));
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
			grdDtlRecords_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells["Total Quantity"].Value, 0, TextCompare: false))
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
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabGRN.SelectedIndex == 1)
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

	private void txtBatchNoFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57))
		{
			e.Handled = true;
		}
		if (Strings.Asc(e.KeyChar) == 8)
		{
			e.Handled = false;
		}
	}

	private void txtBatchNoto_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57))
		{
			e.Handled = true;
		}
		if (Strings.Asc(e.KeyChar) == 8)
		{
			e.Handled = false;
		}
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

	private void btnGRNMatrix_Click(object sender, EventArgs e)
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
