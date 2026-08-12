using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInventoryAdjustment : Form, IGeneral, IReportsInterface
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
		ShopInv,
		Quantity,
		Amount,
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
		AdjustmentID,
		AdjustmentDate,
		Comments,
		SupplierName,
		supplier_id,
		Quantity,
		Amount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtpReturnDate")]
	private DateTimePicker _dtpReturnDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("txtAdjustmentNo")]
	private TextBox _txtAdjustmentNo;

	[AccessedThroughProperty("lblReturnDate")]
	private Label _lblReturnDate;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("lblAdjustmentNo")]
	private Label _lblAdjustmentNo;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TabPurchaseReturn")]
	private TabControl _TabPurchaseReturn;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("uiCtrlProductCode1")]
	private GridEX _uiCtrlProductCode1;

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

	[AccessedThroughProperty("chkEnablePacksInPR")]
	private CheckBox _chkEnablePacksInPR;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private NameValueCollection mobjControlList;

	private SuppPurchaseReturn mobjModel;

	private InventoryAdjustmentModel mobjAdjModel;

	private SupplierInvoice mobjGRNModel;

	private SuppPurchaseReturn mobjModelClone;

	private InventoryAdjustmentModel mobjAdjModelClone;

	private SupplierInvoice mobjGRNModelClone;

	private int AdjID;

	private int intPkId;

	private int Mode;

	private string strDeletedIds;

	private DateTime PrevRetDate;

	private double initialvalue;

	private bool Basic;

	private string MyVersion;

	private List<ProductControl> ListOfProducts;

	private DataTable dtDelete;

	private DataTable dts;

	private DataTable dt_Delete;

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

	internal virtual TextBox txtAdjustmentNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustmentNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjustmentNo = value;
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

	internal virtual Label lblAdjustmentNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdjustmentNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdjustmentNo = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			EventHandler value3 = grdAllRecords_DoubleClick;
			KeyEventHandler value4 = grdAllRecords_KeyDown;
			ColumnActionEventHandler value5 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.DoubleClick -= value3;
				_grdAllRecords.KeyDown -= value4;
				_grdAllRecords.ColumnButtonClick -= value5;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.DoubleClick += value3;
				_grdAllRecords.KeyDown += value4;
				_grdAllRecords.ColumnButtonClick += value5;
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
			UpdatingCellEventHandler value2 = grdDtlRecords_UpdatingCell;
			CancelEventHandler value3 = grdDtlRecords_DeletingRecords;
			ColumnActionEventHandler value4 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value5 = grdDtlRecords_CellUpdated;
			RowActionEventHandler value6 = grdDtlRecords_RowDoubleClick;
			CancelEventHandler value7 = grdDtlRecords_AddingRecord;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell -= value2;
				_grdDtlRecords.DeletingRecords -= value3;
				_grdDtlRecords.ColumnButtonClick -= value4;
				_grdDtlRecords.CellUpdated -= value5;
				_grdDtlRecords.RowDoubleClick -= value6;
				_grdDtlRecords.AddingRecord -= value7;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.UpdatingCell += value2;
				_grdDtlRecords.DeletingRecords += value3;
				_grdDtlRecords.ColumnButtonClick += value4;
				_grdDtlRecords.CellUpdated += value5;
				_grdDtlRecords.RowDoubleClick += value6;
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
			EventHandler value2 = tabPurchaseReturn_Click;
			MouseEventHandler value3 = TabPurchaseReturn_MouseDown;
			if (_TabPurchaseReturn != null)
			{
				_TabPurchaseReturn.Click -= value2;
				_TabPurchaseReturn.MouseDown -= value3;
			}
			_TabPurchaseReturn = value;
			if (_TabPurchaseReturn != null)
			{
				_TabPurchaseReturn.Click += value2;
				_TabPurchaseReturn.MouseDown += value3;
			}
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
			EventHandler value2 = txtInvNo_Leave;
			KeyPressEventHandler value3 = txtBatchFrom_KeyPress;
			if (_txtInvNo != null)
			{
				_txtInvNo.Leave -= value2;
				_txtInvNo.KeyPress -= value3;
			}
			_txtInvNo = value;
			if (_txtInvNo != null)
			{
				_txtInvNo.Leave += value2;
				_txtInvNo.KeyPress += value3;
			}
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
			EventHandler value2 = txtBatchFrom_Leave;
			EventHandler value3 = txtBatchFrom_GotFocus;
			KeyPressEventHandler value4 = txtBatchFrom_KeyPress;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.Leave -= value2;
				_txtBatchFrom.GotFocus -= value3;
				_txtBatchFrom.KeyPress -= value4;
			}
			_txtBatchFrom = value;
			if (_txtBatchFrom != null)
			{
				_txtBatchFrom.Leave += value2;
				_txtBatchFrom.GotFocus += value3;
				_txtBatchFrom.KeyPress += value4;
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
			EventHandler value2 = txtBatchTo_Leave;
			EventHandler value3 = txtBatchFrom_GotFocus;
			KeyPressEventHandler value4 = txtBatchFrom_KeyPress;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.Leave -= value2;
				_txtBatchTo.GotFocus -= value3;
				_txtBatchTo.KeyPress -= value4;
			}
			_txtBatchTo = value;
			if (_txtBatchTo != null)
			{
				_txtBatchTo.Leave += value2;
				_txtBatchTo.GotFocus += value3;
				_txtBatchTo.KeyPress += value4;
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

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
			}
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	public frmInventoryAdjustment()
	{
		base.Activated += frmInventoryAdjustment_Activated;
		base.KeyDown += frmInventoryAdjustment_KeyDown;
		base.Load += frmInventoryAdjustment_Load;
		base.FormClosing += frmInventoryAdjustment_FormClosing;
		__ENCAddToList(this);
		AdjID = 0;
		strDeletedIds = "";
		Basic = false;
		MyVersion = string.Empty;
		ListOfProducts = new List<ProductControl>();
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
		this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.txtAdjustmentNo = new System.Windows.Forms.TextBox();
		this.lblReturnDate = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.lblAdjustmentNo = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnprint = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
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
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.TabPgPurchaseReturn = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.chkEnablePacksInPR = new System.Windows.Forms.CheckBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.TabPurchaseReturn = new System.Windows.Forms.TabControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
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
		this.GroupBox1.SuspendLayout();
		this.TabPurchaseReturn.SuspendLayout();
		this.SuspendLayout();
		this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpReturnDate;
		System.Drawing.Point location = new System.Drawing.Point(419, 22);
		dateTimePicker.Location = location;
		this.dtpReturnDate.Name = "dtpReturnDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpReturnDate;
		System.Drawing.Size size = new System.Drawing.Size(151, 20);
		dateTimePicker2.Size = size;
		this.dtpReturnDate.TabIndex = 2;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(107, 19);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(215, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 0;
		System.Windows.Forms.TextBox textBox = this.txtAdjustmentNo;
		location = new System.Drawing.Point(773, 22);
		textBox.Location = location;
		this.txtAdjustmentNo.MaxLength = 50;
		this.txtAdjustmentNo.Name = "txtAdjustmentNo";
		this.txtAdjustmentNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtAdjustmentNo;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtAdjustmentNo.TabIndex = 1;
		this.txtAdjustmentNo.Tag = "ReadOnly";
		this.txtAdjustmentNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label = this.lblReturnDate;
		location = new System.Drawing.Point(378, 25);
		label.Location = location;
		this.lblReturnDate.Name = "lblReturnDate";
		System.Windows.Forms.Label label2 = this.lblReturnDate;
		size = new System.Drawing.Size(35, 15);
		label2.Size = size;
		this.lblReturnDate.TabIndex = 10;
		this.lblReturnDate.Text = "Date";
		System.Windows.Forms.Label label3 = this.lblSupplier;
		location = new System.Drawing.Point(32, 25);
		label3.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label4 = this.lblSupplier;
		size = new System.Drawing.Size(55, 15);
		label4.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.Label label5 = this.lblAdjustmentNo;
		location = new System.Drawing.Point(672, 25);
		label5.Location = location;
		this.lblAdjustmentNo.Name = "lblAdjustmentNo";
		System.Windows.Forms.Label label6 = this.lblAdjustmentNo;
		size = new System.Drawing.Size(86, 15);
		label6.Size = size;
		this.lblAdjustmentNo.TabIndex = 10;
		this.lblAdjustmentNo.Text = "Adjustment No";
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
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnprint);
		this.Panel1.Controls.Add(this.btnLoadProducts);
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
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(902, 6);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(27, 35);
		button2.Size = size;
		this.btnHelp.TabIndex = 39;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button3 = this.btnprint;
		location = new System.Drawing.Point(701, 2);
		button3.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button4 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnprint.TabIndex = 11;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		this.btnLoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnLoadProducts;
		location = new System.Drawing.Point(807, 0);
		button5.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button6 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 48);
		button6.Size = size;
		this.btnLoadProducts.TabIndex = 38;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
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
		this.btnCancel.TabIndex = 3;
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
		this.btnDelete.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 1;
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
		System.Windows.Forms.Button button27 = this.btnSearch;
		location = new System.Drawing.Point(861, 21);
		button27.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button28 = this.btnSearch;
		size = new System.Drawing.Size(118, 41);
		button28.Size = size;
		this.btnSearch.TabIndex = 38;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtInvNo;
		location = new System.Drawing.Point(688, 34);
		textBox3.Location = location;
		this.txtInvNo.Name = "txtInvNo";
		System.Windows.Forms.TextBox textBox4 = this.txtInvNo;
		size = new System.Drawing.Size(123, 20);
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
		this.Label1.Text = "Adjustment No.";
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
		this.GroupBox3.Text = "Adjustment Range";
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
		location = new System.Drawing.Point(6, 35);
		label9.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label10 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label10.Size = size;
		this.lblSupplierRecords.TabIndex = 32;
		this.lblSupplierRecords.Text = "Supplier";
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSupplierRecords;
		location = new System.Drawing.Point(57, 31);
		comboBox3.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSupplierRecords;
		size = new System.Drawing.Size(202, 21);
		comboBox4.Size = size;
		this.cboSupplierRecords.TabIndex = 0;
		this.TabPgPurchaseReturn.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseReturn.Controls.Add(this.gboxProduct);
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
		this.TabPgPurchaseReturn.Text = "Inventory Adjustment";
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
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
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
		System.Windows.Forms.CheckBox checkBox = this.chkEnablePacksInPR;
		location = new System.Drawing.Point(619, 13);
		checkBox.Location = location;
		this.chkEnablePacksInPR.Name = "chkEnablePacksInPR";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnablePacksInPR;
		size = new System.Drawing.Size(193, 22);
		checkBox2.Size = size;
		this.chkEnablePacksInPR.TabIndex = 37;
		this.chkEnablePacksInPR.Tag = "";
		this.chkEnablePacksInPR.Text = "Enable Packs";
		this.chkEnablePacksInPR.UseVisualStyleBackColor = true;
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
		this.uiCtrlProductCode.HSCode = "";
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
		location = new System.Drawing.Point(107, 13);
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
		this.uiCtrlProductCode.RRP = 0.0;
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
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkKeepFocus;
		location = new System.Drawing.Point(509, 16);
		checkBox3.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox4 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox4.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHoldProduct;
		location = new System.Drawing.Point(365, 16);
		checkBox5.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label11 = this.lblProduct;
		location = new System.Drawing.Point(6, 18);
		label11.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label12 = this.lblProduct;
		size = new System.Drawing.Size(73, 15);
		label12.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpReturnDate);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.txtAdjustmentNo);
		this.GroupBox1.Controls.Add(this.lblReturnDate);
		this.GroupBox1.Controls.Add(this.lblAdjustmentNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 129);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label13 = this.lblComments;
		location = new System.Drawing.Point(24, 73);
		label13.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label14 = this.lblComments;
		size = new System.Drawing.Size(55, 17);
		label14.Size = size;
		this.lblComments.TabIndex = 21;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox9 = this.txtComments;
		location = new System.Drawing.Point(107, 70);
		textBox9.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox10 = this.txtComments;
		size = new System.Drawing.Size(485, 53);
		textBox10.Size = size;
		this.txtComments.TabIndex = 20;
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
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPurchaseReturn);
		this.KeyPreview = true;
		this.Name = "frmInventoryAdjustment";
		this.Text = "Inventory Adjustment";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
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
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPurchaseReturn.ResumeLayout(false);
		this.ResumeLayout(false);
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
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[0].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0" + new string('0', 0)));
				grdAllRecords.RootTable.Columns[0].Visible = true;
				grdAllRecords.RootTable.Columns[1].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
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
					grdAllRecords.RootTable.Columns[num6].Width = 150;
					num6++;
				}
				grdAllRecords.RootTable.Columns[0].Width = 100;
				grdAllRecords.RootTable.Columns[0].Caption = "Adjustment No.";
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				cboSupplier.Enabled = true;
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
				btnprint.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				cboSupplier.Enabled = true;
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
				btnprint.Enabled = true;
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
					if (dialogResult == DialogResult.Yes)
					{
						SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection.Open();
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						try
						{
							DeleteTrans(sqlTransaction);
							sqlTransaction.Commit();
							grdDtlRecords.Focus();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							sqlTransaction.Rollback();
							throw ex2;
						}
						finally
						{
							sqlConnection.Close();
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
						grdDtlRecords.Focus();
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
		cboSupplier.SelectedValue = global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier");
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
			suppPurchaseReturn.return_id = 0;
			suppPurchaseReturn.invoice_id = Conversions.ToString(0);
			suppPurchaseReturn.return_batchno = checked((int)Math.Round(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return)));
			suppPurchaseReturn.return_no = "inv-" + suppPurchaseReturn.return_batchno;
			suppPurchaseReturn.return_date = return_date;
			suppPurchaseReturn.prev_return_date = dtpReturnDate.Value.Date;
			suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
			suppPurchaseReturn.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
			suppPurchaseReturn.comments = Strings.Trim(txtComments.Text);
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				suppPurchaseReturn.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			dataTable = (DataTable)grdDtlRecords.DataSource;
			if (dataTable.Select("[Unit Qty]<0").Length == 0)
			{
				dataTable = null;
				suppPurchaseReturn.ProInv = null;
				return;
			}
			dataTable = dataTable.Select("[Unit Qty]<0").CopyToDataTable();
			suppPurchaseReturn.return_amount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Compute("SUM([Return Amount])", string.Empty))) * -1.0;
			suppPurchaseReturn.return_amount *= -1.0;
			FillDetail(ref mobjModel, dataTable, "New");
			suppPurchaseReturn.dtBatchDetails = null;
			suppPurchaseReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			suppPurchaseReturn.ActivityLog.ScreenTitle = TabPgPurchaseReturn.Text;
			suppPurchaseReturn.ActivityLog.LogGroup = "Purchase";
			suppPurchaseReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			suppPurchaseReturn.ActivityLog.Source = "Purchase Return";
			suppPurchaseReturn.User = ModUtlVariables.gObjUserInfo;
			dataTable.AcceptChanges();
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

	public void FillAdjModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		try
		{
			mobjAdjModel = new InventoryAdjustmentModel();
			InventoryAdjustmentModel inventoryAdjustmentModel = mobjAdjModel;
			inventoryAdjustmentModel.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			inventoryAdjustmentModel.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
			inventoryAdjustmentModel.comments = Strings.Trim(txtComments.Text);
			inventoryAdjustmentModel.Adjustment_date = dtpReturnDate.Value.Date;
			dataTable = (DataTable)grdDtlRecords.DataSource;
			dataTable.AcceptChanges();
			FillAdjustmentDetail(ref mobjModel, dataTable, "New");
			inventoryAdjustmentModel = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillAdjustmentDetail(ref SuppPurchaseReturn mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				InventoryAdjustmentModel inventoryAdjustmentModel = mobjAdjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					inventoryAdjustmentModel.ProInv = new InventoryAdjustmentDetailModel();
					inventoryAdjustmentModel.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					inventoryAdjustmentModel.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Item_ID"]));
					inventoryAdjustmentModel.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound);
					inventoryAdjustmentModel.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])))), 6);
					inventoryAdjustmentModel.ProInv.Purchase_factor = Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"]));
					InventoryAdjustmentDetailModel proInv = inventoryAdjustmentModel.ProInv;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["RPrice"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["RPrice"]))),
						global::Utility.Utility.gintAmountRound
					};
					bool[] array2 = new bool[2] { false, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					proInv.price = Conversions.ToDouble(value);
					inventoryAdjustmentModel.lstProInventory.Add(inventoryAdjustmentModel.ProInv);
					num2++;
				}
				inventoryAdjustmentModel = null;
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
					suppPurchaseReturn.ProInv = new ProductionInventory();
					suppPurchaseReturn.ProInv.transaction_date = dtpReturnDate.Value;
					suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Item_ID"]));
					suppPurchaseReturn.ProInv.transfer_quantity = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound)) * -1.0;
					suppPurchaseReturn.ProInv.comments = dtSet.Rows[num2]["Comments"].ToString();
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])))), 6);
					suppPurchaseReturn.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])), 6);
					suppPurchaseReturn.ProInv.Product_distcount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Discount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Discount"])))), 6);
					suppPurchaseReturn.ProInv.Product_Discount_amount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Discount_amount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Discount_amount"])))), 6);
					suppPurchaseReturn.ProInv.Sale_Tax = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax"])))), 6);
					suppPurchaseReturn.ProInv.Sale_Tax_Amount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax_Amount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale_Tax_Amount"])))), 6);
					suppPurchaseReturn.ProInv.product_ref_no = "";
					suppPurchaseReturn.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn.ProInv.Purchase_factor = Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"]));
					suppPurchaseReturn.ProInv.Purchase_qty = Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])));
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
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(21))))
					{
						suppPurchaseReturn.ProInv.pro_Weight = 0;
					}
					else
					{
						suppPurchaseReturn.ProInv.pro_Weight = (int)Math.Round(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(21))), global::Utility.Utility.gintQtyRound));
					}
					suppPurchaseReturn.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][11])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][11]))),
						6
					}, null, null, null));
					suppPurchaseReturn.ProInv.RowState = RowState;
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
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

	public void FillGRNDeleteModel(DataTable dtSet, int invoice_id, int BatchNo, int SupplierID, DateTime TranDate)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		checked
		{
			try
			{
				mobjGRNModelClone = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjGRNModelClone;
				supplierInvoice.invoice_id = invoice_id;
				supplierInvoice.batch_no = BatchNo;
				supplierInvoice.supplier_id = SupplierID;
				supplierInvoice.invoice_date = TranDate;
				supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				supplierInvoice.batch_type = "Purchase";
				supplierInvoice.Supp_Account_id = mobjModel.supplier_id;
				supplierInvoice.invoice_no = "inv-" + supplierInvoice.batch_no;
				supplierInvoice.payment_mode = "Credit";
				supplierInvoice.due_date = supplierInvoice.invoice_date;
				supplierInvoice.bill_date = supplierInvoice.invoice_date;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					supplierInvoice.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				supplierInvoice.GRN_Comment = "Adjustment";
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				if (dt_Delete.Select("[Unit Qty]>0").Length == 0)
				{
					dt_Delete = null;
					return;
				}
				dataTable = dt_Delete.Select("[Unit Qty]>0").CopyToDataTable();
				supplierInvoice.invoice_amount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Compute("SUM([Return Amount])", string.Empty)));
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				dataTable.AcceptChanges();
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
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = supplierInvoice.invoice_date;
					supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product_Item_ID"]));
					supplierInvoice.ProInv.transfer_quantity = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound));
					supplierInvoice.ProInv.Old_transfer_quantity = supplierInvoice.ProInv.transfer_quantity;
					supplierInvoice.ProInv.quantity_perunit = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = "Purchase";
					supplierInvoice.ProInv.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["factor"]));
					string s = dataTable.Rows[num2]["Cost Price"].ToString();
					ProductionInventory proInv = supplierInvoice.ProInv;
					double result = proInv.Product_Unit_Price;
					double.TryParse(s, out result);
					proInv.Product_Unit_Price = result;
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(supplierInvoice.ProInv.Product_Unit_Price / supplierInvoice.ProInv.Purchase_factor, 6);
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						supplierInvoice.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["expiry_date"].ToString(), "", TextCompare: false) != 0)
					{
						supplierInvoice.ProInv.expiry_date = Conversions.ToDate(dataTable.Rows[num2]["expiry_date"]);
					}
					supplierInvoice.ProInv.product_batch_no = dataTable.Rows[num2]["product_batch_no"].ToString();
					supplierInvoice.ProInv.Purchase_qty = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Tax_At_Retail_Price"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Tax_At_Retail_Price"])) == 0.0)
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					}
					else
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
					}
					ProductionInventory proInv2 = supplierInvoice.ProInv;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["RPrice"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["RPrice"]))),
						global::Utility.Utility.gintAmountRound
					};
					object[] arguments = array;
					bool[] array2 = new bool[2] { false, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					proInv2.price = Conversions.ToDouble(value);
					supplierInvoice.ProInv.N_Rate = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Cost Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Cost Price"])))), 6);
					supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(Conversions.ToInteger(dataTable.Rows[num2]["Product_ID"])));
					supplierInvoice.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11]))),
						6
					}, null, null, null));
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num2++;
				}
				supplierInvoice = null;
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

	public void FillGRRDeleteModel(DataTable dtSet, int invoice_id, int BatchNo, int SupplierID, DateTime TranDate)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		checked
		{
			try
			{
				mobjModelClone = new SuppPurchaseReturn();
				SuppPurchaseReturn suppPurchaseReturn = mobjModelClone;
				suppPurchaseReturn.return_id = invoice_id;
				suppPurchaseReturn.return_batchno = BatchNo;
				suppPurchaseReturn.supplier_id = SupplierID;
				suppPurchaseReturn.return_date = TranDate;
				suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				suppPurchaseReturn.batch_type = "Return";
				suppPurchaseReturn.invoice_id = Conversions.ToString(0);
				suppPurchaseReturn.return_no = "inv-" + suppPurchaseReturn.return_batchno;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					suppPurchaseReturn.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				if (dt_Delete.Select("[Unit Qty]<0").Length == 0)
				{
					dt_Delete = null;
					return;
				}
				dataTable = dt_Delete.Select("[Unit Qty]<0").CopyToDataTable();
				suppPurchaseReturn.return_amount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Compute("SUM([Return Amount])", string.Empty))) * -1.0;
				suppPurchaseReturn.dtBatchDetails = null;
				dataTable.AcceptChanges();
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
					suppPurchaseReturn.ProInv = new ProductionInventory();
					suppPurchaseReturn.ProInv.transaction_date = suppPurchaseReturn.return_date;
					suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product_Item_ID"]));
					suppPurchaseReturn.ProInv.transfer_quantity = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound));
					suppPurchaseReturn.ProInv.Old_transfer_quantity = suppPurchaseReturn.ProInv.transfer_quantity;
					suppPurchaseReturn.ProInv.quantity_perunit = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = "Return";
					suppPurchaseReturn.ProInv.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["factor"]));
					string s = dataTable.Rows[num2]["Cost Price"].ToString();
					ProductionInventory proInv = suppPurchaseReturn.ProInv;
					double result = proInv.Product_Unit_Price;
					double.TryParse(s, out result);
					proInv.Product_Unit_Price = result;
					suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(suppPurchaseReturn.ProInv.Product_Unit_Price / suppPurchaseReturn.ProInv.Purchase_factor, 6);
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						suppPurchaseReturn.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["expiry_date"].ToString(), "", TextCompare: false) != 0)
					{
						suppPurchaseReturn.ProInv.expiry_date = Conversions.ToDate(dataTable.Rows[num2]["expiry_date"]);
					}
					suppPurchaseReturn.ProInv.product_batch_no = dataTable.Rows[num2]["product_batch_no"].ToString();
					suppPurchaseReturn.ProInv.Purchase_qty = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Tax_At_Retail_Price"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Tax_At_Retail_Price"])) == 0.0)
					{
						suppPurchaseReturn.ProInv.Tax_At_Retail_Price = 0.0;
					}
					else
					{
						suppPurchaseReturn.ProInv.Tax_At_Retail_Price = 1.0;
					}
					ProductionInventory proInv2 = suppPurchaseReturn.ProInv;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["RPrice"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["RPrice"]))),
						global::Utility.Utility.gintAmountRound
					};
					object[] arguments = array;
					bool[] array2 = new bool[2] { false, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					proInv2.price = Conversions.ToDouble(value);
					suppPurchaseReturn.ProInv.N_Rate = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Cost Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Cost Price"])))), 6);
					suppPurchaseReturn.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(Conversions.ToInteger(dataTable.Rows[num2]["Product_ID"])));
					suppPurchaseReturn.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11]))),
						6
					}, null, null, null));
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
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
			text = " Where (adjustmentmaster.ShopID = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "') ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " AND (adjustmentmaster.SupplierID  = '", cboSupplierRecords.SelectedValue), "') "));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND detail.Amount  >= " + txtBatchFrom.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchTo.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND detail.Amount  <= " + txtBatchTo.Text;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND adjustmentmaster.PKID  = '" + Strings.Replace(txtInvNo.Text.Trim(), "'", "''") + "'";
			}
			if (dataRow == null)
			{
				text = text + " AND  convert(datetime, convert(varchar , left(adjustmentmaster.TransactionDate,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'";
			}
			DataTable all = new InventoryAdjustmentDAL().GetAll(text);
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
			if (grdAllRecords.RowCount == 0)
			{
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = false;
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
				if (Conversion.Val(txtAdjustmentNo.Text) == 0.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBatchCntZero"));
					txtAdjustmentNo.Focus();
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
					txtAdjustmentNo.Focus();
					result = false;
					return result;
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && ZeroRate()) ? true : false) && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductZeroPrice"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					result = false;
					return result;
				}
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0))
			{
				if (!new InventoryAdjustmentDAL().IsGRNEditingAllow(IsGRN: true, Conversions.ToInteger(Strings.Trim(txtAdjustmentNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgOldReturnNotAllowed"));
					result = false;
					return result;
				}
				if (!new InventoryAdjustmentDAL().IsGRNEditingAllow(IsGRN: false, Conversions.ToInteger(Strings.Trim(txtAdjustmentNo.Text)), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgOldReturnNotAllowed"));
					result = false;
					return result;
				}
			}
			FillModel();
			FillGRNModel();
			FillAdjModel();
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && new SupplierDAL().CheckDeactiveSupplier(mobjModel.supplier_id))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Selected supplier is inactive, therefore this record cannot be saved or updated");
				result = false;
				return result;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				if (mobjGRNModel.ProInv == null || new InventoryAdjustmentDAL().IsValidateForSave(ref mobjGRNModel))
				{
				}
				if (mobjModel.ProInv != null && !new InventoryAdjustmentDAL().IsValidateForSave(ref mobjModel))
				{
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				if (dts.Rows.Count == 0)
				{
					result = false;
					return result;
				}
				if (dts.Rows.Count == 2)
				{
					FillGRNDeleteModel(dt_Delete, Conversions.ToInteger(dts.Rows[0]["ID"]), Conversions.ToInteger(dts.Rows[0]["BatchNo"]), Conversions.ToInteger(dts.Rows[0]["SupplierID"]), Conversions.ToDate(dts.Rows[0]["TranDate"]));
					FillGRRDeleteModel(dt_Delete, Conversions.ToInteger(dts.Rows[1]["ID"]), Conversions.ToInteger(dts.Rows[1]["BatchNo"]), Conversions.ToInteger(dts.Rows[1]["SupplierID"]), Conversions.ToDate(dts.Rows[1]["TranDate"]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dts.Rows[0]["DataSource"], "GRN", TextCompare: false))
				{
					FillGRNDeleteModel(dt_Delete, Conversions.ToInteger(dts.Rows[0]["ID"]), Conversions.ToInteger(dts.Rows[0]["BatchNo"]), Conversions.ToInteger(dts.Rows[0]["SupplierID"]), Conversions.ToDate(dts.Rows[0]["TranDate"]));
					mobjModelClone = null;
				}
				else
				{
					FillGRRDeleteModel(dt_Delete, Conversions.ToInteger(dts.Rows[0]["ID"]), Conversions.ToInteger(dts.Rows[0]["BatchNo"]), Conversions.ToInteger(dts.Rows[0]["SupplierID"]), Conversions.ToDate(dts.Rows[0]["TranDate"]));
					mobjGRNModelClone = null;
				}
				bool flag = false;
				bool flag2 = false;
				flag = !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(dts.Rows.Count == 2, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dts.Rows[0]["DataSource"], "GRR", TextCompare: false))) || new PurchaseReturnDAL().IsValidateForDelete(mobjModelClone);
				flag2 = !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(dts.Rows.Count == 2, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dts.Rows[0]["DataSource"], "GRN", TextCompare: false))) || new GRNDAL().IsValidateForDelete(mobjGRNModelClone);
				if (flag2 & flag)
				{
					result = true;
					return result;
				}
				result = false;
				return result;
			}
			switch (Mode)
			{
			default:
				result = true;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Return No. can not be duplicated against supplier", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			strDeletedIds = "";
			grdDtlRecords.DataSource = null;
			intPkId = 0;
			txtComments.Text = string.Empty;
			txtAdjustmentNo.Text = Conversions.ToString(InventoryAdjustmentDAL.GetNextAdjustmentNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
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
			TabPurchaseReturn.TabIndex = 0;
			cboSupplier.Focus();
			GetDetailRecords();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier")) == 0.0, 0, global::Utility.Utility.GetSystemConfigurationValue("OpeningStockSupplier")));
			TabPurchaseReturn.SelectTab(0);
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
					if (dialogResult == DialogResult.Yes)
					{
						SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection.Open();
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						try
						{
							SaveTrans(sqlTransaction);
							sqlTransaction.Commit();
							grdDtlRecords.Focus();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							sqlTransaction.Rollback();
							throw ex2;
						}
						finally
						{
							sqlConnection.Close();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, AdjID, TextCompare: false))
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
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					MDIParent1 mDIParent = (MDIParent1)openForm;
				}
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
		bool result = default(bool);
		return result;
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
				cboSupplierRecords.SelectedIndex = 0;
				GetAllRecords();
				if (grdAllRecords.RecordCount == 0)
				{
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
				}
				else
				{
					Mode = 1;
					ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
					btnUpdate.Enabled = false;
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
		try
		{
			if (e.Column.Index == 23)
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
					chkEnablePacksInPR.Enabled = true;
				}
				else
				{
					grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
					grdDtlRecords.Delete();
					grdDtlRecords.DeletingRecords += grdDtlRecords_DeletingRecords;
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

	private void frmInventoryAdjustment_Activated(object sender, EventArgs e)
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

	private void frmInventoryAdjustment_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.Control & (e.KeyCode == Keys.S))
				{
					if (btnSave.Enabled)
					{
						btnSave.Focus();
						Save();
						grdDtlRecords.Focus();
					}
					return;
				}
				if (e.Control & (e.KeyCode == Keys.U))
				{
					if (!btnUpdate.Enabled)
					{
						return;
					}
					btnUpdate.Focus();
					if (!IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation") || !IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						return;
					}
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						SaveTrans(sqlTransaction);
						DeleteTrans(sqlTransaction);
						sqlTransaction.Commit();
						grdDtlRecords.Focus();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						sqlTransaction.Rollback();
						throw ex2;
					}
					finally
					{
						sqlConnection.Close();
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
					grdDtlRecords.Focus();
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
				if (e.Control & (e.KeyCode == Keys.P))
				{
					btnprint.PerformClick();
					return;
				}
				if (e.KeyCode == Keys.F6)
				{
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyVersion, "1", TextCompare: false) == 0) & Basic))
					{
						uiCtrlProductCode.Focus();
						uiCtrlProductCode.txtProductCode.SelectAll();
					}
					return;
				}
				if (e.Control & (e.KeyCode == Keys.H))
				{
					try
					{
						ModUtlVariables.gblnShowHelp = false;
						if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
						{
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Inventory Adjustment");
							ModUtlVariables.gblnShowHelp = true;
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
						}
						return;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
					uiCtrlProductCode.Focus();
					uiCtrlProductCode.txtProductCode.SelectAll();
				}
				else if (e.KeyCode == Keys.F9)
				{
					grdDtlRecords.Focus();
					grdDtlRecords.Col = 10;
					grdDtlRecords.MoveLast();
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
	}

	private void frmInventoryAdjustment_Load(object sender, EventArgs e)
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
			UiCtrlGridBar1.txtGridTitle.Text = "Inventory Adjustment";
			UiCtrlGridBar2.txtGridTitle.Text = "Inventory Adjustment";
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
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
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
				txtAdjustmentNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), "", grdAllRecords.GetValue(0).ToString()));
				if (!Information.IsDBNull(grdAllRecords.GetValue(1).ToString()) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(1).ToString(), "", TextCompare: false) != 0))
				{
				}
				dtpReturnDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
				PrevRetDate = dtpReturnDate.Value;
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				DataTable dataTable = new InventoryAdjustmentDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtAdjustmentNo.Text), dtpReturnDate.Value);
				dt_Delete = new InventoryAdjustmentDAL().RetrieveRecord(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtAdjustmentNo.Text), dtpReturnDate.Value);
				dts = new InventoryAdjustmentDAL().GetDataForDelete(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtAdjustmentNo.Text));
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				dtDelete = dataTable.Copy();
				Mode = 1;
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
						num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAlreadyExistsGRN") + " ", dataRow[10]), ","), ModUtlGlobalFunctions.GetMessageString("gMsgAddMoreQty"))), ModUtlGlobalFunctions.GetMessageString("gMsgConfirmation"), MessageBoxButtons.YesNo);
					}
					if (num == 6)
					{
						dataRow[10] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow[10], Interaction.IIf(uiCtrlProductCode.Qty > 0.0, uiCtrlProductCode.Qty, 1));
						dataRow[11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[10], dataRow[37]);
						dataRow[14] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[10], dataRow[30]);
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
			DataTable detail = new InventoryAdjustmentDAL().GetDetail(uiCtrlProductCode.Text, uiCtrlProductCode.ProductItemID, Conversions.ToString(uiCtrlProductCode.ProductID), uiCtrlProductCode.SizeCode, uiCtrlProductCode.CombinitionCode, dtpReturnDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, chkEnablePacksInPR.Checked);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && detail.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in detail.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			if (detail.Rows.Count > 0)
			{
				detail.Rows[0][10] = RuntimeHelpers.GetObjectValue(Interaction.IIf(uiCtrlProductCode.Qty < 0.0, 0, uiCtrlProductCode.Qty));
				detail.Rows[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][10], detail.Rows[0][37]);
				detail.Rows[0][14] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(detail.Rows[0][10], detail.Rows[0][30]);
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
				grdDtlRecords.RootTable.Columns[4].Visible = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[18].Visible = false;
					grdDtlRecords.RootTable.Columns[17].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[18].Visible = true;
					grdDtlRecords.RootTable.Columns[17].Visible = true;
					grdDtlRecords.RootTable.Columns[17].Position = 5;
					grdDtlRecords.RootTable.Columns[18].Position = 6;
				}
				grdDtlRecords.RootTable.Columns[10].Visible = true;
				grdDtlRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[7].Visible = true;
				grdDtlRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].Visible = true;
				grdDtlRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[9].Visible = true;
				grdDtlRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[11].Visible = true;
				grdDtlRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[15].Visible = false;
				grdDtlRecords.RootTable.Columns[23].Visible = true;
				grdDtlRecords.RootTable.Columns[21].Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableShowItemsweight"), "True", TextCompare: false) == 0, true, false));
				grdDtlRecords.RootTable.Columns[3].Width = 120;
				grdDtlRecords.RootTable.Columns[4].Width = 200;
				grdDtlRecords.RootTable.Columns[5].Width = 40;
				grdDtlRecords.RootTable.Columns[6].Width = 40;
				grdDtlRecords.RootTable.Columns[8].Width = 80;
				grdDtlRecords.RootTable.Columns[7].Width = 80;
				grdDtlRecords.RootTable.Columns[10].Width = 80;
				grdDtlRecords.RootTable.Columns[11].Width = 120;
				grdDtlRecords.RootTable.Columns[15].Width = 120;
				grdDtlRecords.RootTable.Columns[23].Width = 60;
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
				grdDtlRecords.RootTable.Columns[10].Selectable = true;
				grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[23].Selectable = true;
				grdDtlRecords.RootTable.Columns[23].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.RootTable.Columns[23].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdDtlRecords.RootTable.Columns[22].Visible = false;
				grdDtlRecords.GetValue(1);
				grdDtlRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[7].Caption = "Retail Price";
				grdDtlRecords.RootTable.Columns[10].Caption = "Quantity";
				grdDtlRecords.RootTable.Columns[11].Caption = "Amount";
				grdDtlRecords.RootTable.Columns[8].Caption = "Cost Price";
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[8].Visible = true;
					grdDtlRecords.RootTable.Columns[11].Visible = true;
					grdDtlRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					grdDtlRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdDtlRecords.RootTable.Columns[8].Visible = false;
					grdDtlRecords.RootTable.Columns[11].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[14].Visible = true;
				grdDtlRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "FALSE", TextCompare: false) != 0)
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
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, gridEXRow.Cells[14].Value));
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
			grdDtlRecords.SetValue(37, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDtlRecords.GetValue(8), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(34)))), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(35)))));
			grdDtlRecords.SetValue(11, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(10), grdDtlRecords.GetValue(37)));
			grdDtlRecords.SetValue(14, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDtlRecords.GetValue(10), grdDtlRecords.GetValue(30)));
			grdDtlRecords.Refresh();
			grdDtlRecords.UpdateData();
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
		checked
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
					if (!IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation") || !IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						return;
					}
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						SaveTrans(sqlTransaction);
						DeleteTrans(sqlTransaction);
						sqlTransaction.Commit();
						grdDtlRecords.Focus();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						sqlTransaction.Rollback();
						throw ex2;
					}
					finally
					{
						sqlConnection.Close();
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
					dts = new InventoryAdjustmentDAL().GetDataForDelete(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversion.Val(txtAdjustmentNo.Text));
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
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				mobjModel = null;
			}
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
			DataRow dataRow = invoices.NewRow();
			dataRow["invoice_id"] = 0;
			dataRow["invoice_no"] = ModUtlVariables.gstrComboZeroIndexString;
			invoices.Rows.InsertAt(dataRow, 0);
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
			if (e.Column.Index == 10)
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdDtlRecords.GetValue(10), 0, TextCompare: false))
			{
			}
			grdDtlRecords.Refresh();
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
			if (!Versioned.IsNumeric(txtBatchFrom.Text))
			{
				txtBatchFrom.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBatchTo.Text, "", TextCompare: false) == 0)
			{
				txtBatchTo.Text = txtBatchFrom.Text;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtInvNo_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtInvNo.Text))
			{
				txtInvNo.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtBatchTo_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtBatchTo.Text))
			{
				txtBatchTo.Text = "";
			}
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
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
				chkEnablePacksInPR.Enabled = true;
			}
			else
			{
				grdDtlRecords.DeletingRecords -= grdDtlRecords_DeletingRecords;
				grdDtlRecords.Delete();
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

	private void frmInventoryAdjustment_FormClosing(object sender, FormClosingEventArgs e)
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

	public void FillGRNModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		int num = 0;
		checked
		{
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type"), "1", TextCompare: false) == 0)
				{
					DateTime dateTime = Conversions.ToDate(Conversions.ToString(dtpReturnDate.Value.Date) + " " + CBOCollectionDAL.GetServerDateTime().ToShortTimeString());
				}
				mobjGRNModel = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjGRNModel;
				if (Mode == 0)
				{
					supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
				supplierInvoice.transaction_time = mobjModel.return_date;
				supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				supplierInvoice.bill_no = Conversions.ToString(0);
				supplierInvoice.Supp_Account_id = mobjModel.supplier_id;
				supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase));
				supplierInvoice.invoice_no = "inv-" + supplierInvoice.batch_no;
				supplierInvoice.invoice_date = mobjModel.return_date;
				supplierInvoice.prev_invoice_date = mobjModel.prev_return_date;
				supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				supplierInvoice.supplier_id = Conversions.ToInteger(cboSupplier.SelectedValue);
				supplierInvoice.payment_mode = "Credit";
				supplierInvoice.due_date = dtpReturnDate.Value.Date;
				supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice.bill_date = dtpReturnDate.Value.Date;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					supplierInvoice.ExchangeRate = ModUtlVariables.ExchangeRate;
				}
				supplierInvoice.GRN_Comment = "Adjustment";
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				dataTable = (DataTable)grdDtlRecords.DataSource;
				if (dataTable.Select("[Unit Qty]>0").Length == 0)
				{
					dataTable = null;
					supplierInvoice.ProInv = null;
					return;
				}
				dataTable = dataTable.Select("[Unit Qty]>0").CopyToDataTable();
				supplierInvoice.invoice_amount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Compute("SUM([Return Amount])", string.Empty)));
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				dataTable.AcceptChanges();
				FillGRNDetail(ref mobjGRNModel, dataTable, "New");
				supplierInvoice.User = ModUtlVariables.gObjUserInfo;
				supplierInvoice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				supplierInvoice.ActivityLog.LogGroup = "Purchase";
				supplierInvoice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				supplierInvoice.ActivityLog.Source = "GRN";
				supplierInvoice.dtBatchDetails = null;
				supplierInvoice.dtRFIDs = null;
				supplierInvoice = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				Cursor.Current = Cursors.Default;
			}
		}
	}

	public void FillGRNDetail(ref SupplierInvoice mobjGRNModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mobjGRNModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = dtpReturnDate.Value;
					supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					supplierInvoice.ProInv.Purchase_Unit = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Unit"])), "", dtSet.Rows[num2]["Unit"].ToString().Replace("'", "")));
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product_Item_ID"]));
					supplierInvoice.ProInv.transfer_quantity = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"])), global::Utility.Utility.gintQtyRound));
					supplierInvoice.ProInv.quantity_perunit = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					supplierInvoice.ProInv.comments = dtSet.Rows[num2]["Comments"].ToString();
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = "Purchase";
					supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])), 6);
					supplierInvoice.ProInv.Purchase_factor = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["factor"]));
					string s = dtSet.Rows[num2]["Cost Price"].ToString();
					ProductionInventory proInv = supplierInvoice.ProInv;
					double result = proInv.Product_Unit_Price;
					double.TryParse(s, out result);
					proInv.Product_Unit_Price = result;
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(supplierInvoice.ProInv.Product_Unit_Price / supplierInvoice.ProInv.Purchase_factor, 6);
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						supplierInvoice.ProInv.ExchangeRate = ModUtlVariables.ExchangeRate;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtSet.Rows[num2]["expiry_date"].ToString(), "", TextCompare: false) != 0)
					{
						supplierInvoice.ProInv.expiry_date = Conversions.ToDate(dtSet.Rows[num2]["expiry_date"]);
					}
					supplierInvoice.ProInv.product_batch_no = dtSet.Rows[num2]["product_batch_no"].ToString();
					supplierInvoice.ProInv.Purchase_qty = Math.Abs(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Return Qty"])), global::Utility.Utility.gintQtyRound));
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Tax_At_Retail_Price"])) || Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Tax_At_Retail_Price"])) == 0.0)
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					}
					else
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
					}
					ProductionInventory proInv2 = supplierInvoice.ProInv;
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
					proInv2.price = Conversions.ToDouble(value);
					supplierInvoice.ProInv.N_Rate = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Cost Price"])))), 6);
					supplierInvoice.ProInv.RowState = RowState;
					supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod(Conversions.ToInteger(dtSet.Rows[num2]["Product_ID"])));
					supplierInvoice.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][11])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][11]))),
						6
					}, null, null, null));
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num2++;
				}
				supplierInvoice = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void DeleteTrans(SqlTransaction trans = null)
	{
		try
		{
			mobjAdjModelClone = mobjAdjModel;
			mobjAdjModelClone.AdjID = Conversions.ToInteger(txtAdjustmentNo.Text);
			mobjAdjModelClone.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if (new InventoryAdjustmentDAL().Deleted(mobjAdjModelClone, trans))
			{
			}
			if (mobjGRNModelClone == null || new GRNDAL().Deleted(mobjGRNModelClone, trans))
			{
			}
			if (mobjModelClone != null && !new PurchaseReturnDAL().Deleted(mobjModelClone, trans))
			{
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
		}
	}

	public void SaveTrans(SqlTransaction trans)
	{
		try
		{
			AdjID = new InventoryAdjustmentDAL().Save(mobjAdjModel, trans);
			if (mobjGRNModel.lstProInventory.Count != 0)
			{
				mobjGRNModel.GRNSource = Convert.ToString(AdjID);
				mobjGRNModel.GRN_Comment = "Adjustment";
				if (!new GRNDAL().Add(mobjGRNModel, trans))
				{
				}
			}
			if (mobjModel.lstProInventory.Count != 0)
			{
				mobjModel.GRRSource = Convert.ToString(AdjID);
				mobjModel.comments = "Adjustment";
				if (!new PurchaseReturnDAL().Add(mobjModel, trans))
				{
				}
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
		}
	}

	private void btnprint_Click(object sender, EventArgs e)
	{
		if (grdDtlRecords.RowCount <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
			return;
		}
		FillModel();
		FunAddReportPramaters();
		FunAddReportCriteria();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Text;
		rptViewer2.Show();
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\crptInventoryAdjustment.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@PoIds", Conversion.Val(txtAdjustmentNo.Text));
			hashtable.Add("@ShopID", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("IsCostUser", ModUtlVariables.gObjUserInfo.IsCostUser);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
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

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		if (cboSupplier.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable2 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()];
				DataTable dataTable3 = dataSet.Tables["MyDataTable"];
				stringBuilder2.AppendLine("SELECT  tblDefProductPrice.product_Item_id,tblDefProductPrice.product_price, ");
				stringBuilder2.AppendLine("CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code] ,");
				stringBuilder2.AppendLine(" tblDefProducts.item_name as [Name], tblProductItem.avg_cost_price as Cost, tblDefProducts.product_id as product_id, tblDefProducts.Pur_Con_factor ");
				stringBuilder2.AppendLine(" ,tblDefSizes.size_id,tblDefSizes.field_code as Size_Code,tblDefSizes.field_name as Size_Name,tblDefCombinitions.combinition_id,tblDefCombinitions.field_code as Comb_Code,tblDefCombinitions.field_name as Comb_Name,isNull(tblShopProductInventory.quantity, 0) as ShopInv");
				stringBuilder2.AppendLine("FROM         tblDefProductPrice INNER JOIN");
				stringBuilder2.AppendLine("   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN");
				stringBuilder2.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder2.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder2.AppendLine("LEFT JOIN tblshopproductinventory ON tblShopProductInventory.Product_Item_ID=tblProductItem.Product_Item_ID and tblShopProductInventory.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ");
				stringBuilder2.AppendLine("Where tblDefProducts.status=1 and tbldefProductPrice.end_date is null ");
				stringBuilder2.AppendLine(" Order by tblDefProductPrice.start_date ");
				dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				foreach (DataRow row in dataTable3.Rows)
				{
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row[1])))
					{
						continue;
					}
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Product code]='" + row[0].ToString().Trim() + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						double num = Conversions.ToDouble(Interaction.IIf(Convert.ToDouble(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Pur_Con_factor"])) == 0.0, 1, Convert.ToDouble(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Pur_Con_factor"]))));
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product]='" + row[0].ToString().Trim() + "'");
						if (filterDataFromDataTable2.Count > 0)
						{
							int num2 = dataTable.Columns.Count - 28;
							int num3 = 10;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 <= num5)
								{
									if (dataTable3.Columns.Count > 1 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
									{
										filterDataFromDataTable2[0][num3] = RuntimeHelpers.GetObjectValue(row[1]);
										filterDataFromDataTable2[0][14] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row[1], num);
										filterDataFromDataTable2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(filterDataFromDataTable[0]["cost"], row[1]), num);
										filterDataFromDataTable2[0][37] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(filterDataFromDataTable[0]["cost"], num);
									}
									num3++;
									continue;
								}
								break;
							}
							continue;
						}
						DataRow dataRow2 = dataTable.NewRow();
						num = Conversions.ToDouble(Interaction.IIf(chkEnablePacksInPR.Checked, num, 1));
						dataRow2[2] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["product_id"]);
						dataRow2[1] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product_item_id"]);
						dataRow2[3] = filterDataFromDataTable[0]["Product Code"].ToString().Trim();
						dataRow2[4] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Name"]);
						dataRow2[7] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["product_price"]);
						dataRow2[8] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(filterDataFromDataTable[0]["cost"], num);
						dataRow2[9] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["ShopInv"]);
						dataRow2[30] = num;
						dataRow2[23] = "Delete";
						dataRow2[11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(filterDataFromDataTable[0]["cost"], row[1]), num);
						dataRow2[37] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(filterDataFromDataTable[0]["cost"], num);
						dataRow2[12] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["size_id"]);
						dataRow2[17] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Size_Code"]);
						dataRow2[13] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["combinition_id"]);
						dataRow2[18] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Comb_Code"]);
						int num6 = dataTable.Columns.Count - 28;
						int num7 = 10;
						while (true)
						{
							int num8 = num7;
							int num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							if (dataTable3.Columns.Count > 1 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
							{
								dataRow2[num7] = RuntimeHelpers.GetObjectValue(row[1]);
								dataRow2[14] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row[1], num);
							}
							num7++;
						}
						dataTable.Rows.Add(dataRow2);
					}
					else
					{
						stringBuilder.AppendLine(row[0].ToString() + "   Invalid product code.");
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\InventoryAdjustment_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\InventoryAdjustment_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\InventoryAdjustment_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You san see log of products in " + Application.StartupPath + " \\InventoryAdjustment_Products.txt");
				}
				grdDtlRecords.DataSource = null;
				grdDtlRecords.DataSource = dataTable;
				ApplyDetailGridSettings();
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Columns sequence of loader file:  Product Code,Quantity");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X - 60), 620);
		Help.ShowPopup(button, caption, location);
	}
}
