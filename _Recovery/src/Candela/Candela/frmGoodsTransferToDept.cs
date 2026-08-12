using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmGoodsTransferToDept : Form, IGeneral
{
	private enum EnumGrdGoodsToTransfer
	{
		ProductItemId,
		Product,
		ColorID,
		Color,
		SizeId,
		Size,
		ColorQty,
		AlreadyTransfered,
		QtyToTransfer,
		Delete
	}

	private enum EnumGrdWastage
	{
		ProductItemId,
		ColorId,
		Color,
		SizeId,
		Size,
		AlreadyWasted,
		WastageQty,
		WastageType,
		Reason
	}

	private enum EnumGrdAllRecords
	{
		GTNId,
		GTNNO,
		ReferenceNo,
		WOId,
		WONo,
		WORefNo,
		Product,
		Color,
		GTNQty,
		TransferDate,
		DispatchDeptId,
		DispatchDeptName,
		ReceiveDeptId,
		ReceiveDeptName,
		GTNStatus,
		IsDispatch,
		GRNId,
		WareHouseId,
		isBPair,
		Comments,
		EnteredUserId,
		EnteredUser,
		EnteredDate,
		EditedUserId,
		EditedUser,
		EditedDate
	}

	private enum EnumProductDetails
	{
		Product_Id,
		Pur_Con_Unit,
		Pur_con_Factor,
		Sale_Tax,
		Tax_At_Retail_Price,
		Cost
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGT")]
	private TabControl _TabGT;

	[AccessedThroughProperty("TabPgGT")]
	private TabPage _TabPgGT;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("cboFromDept")]
	private ComboBox _cboFromDept;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("lblTransferNo")]
	private Label _lblTransferNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboWorkOrder")]
	private ComboBox _cboWorkOrder;

	[AccessedThroughProperty("dtpTransferDate")]
	private DateTimePicker _dtpTransferDate;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("rdoReceive")]
	private RadioButton _rdoReceive;

	[AccessedThroughProperty("rdoDispatch")]
	private RadioButton _rdoDispatch;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("lblToDept")]
	private Label _lblToDept;

	[AccessedThroughProperty("lblGTNStatus")]
	private Label _lblGTNStatus;

	[AccessedThroughProperty("txtTransferNo")]
	private TextBox _txtTransferNo;

	[AccessedThroughProperty("txtToDept")]
	private TextBox _txtToDept;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdWastageDetails")]
	private GridEX _grdWastageDetails;

	[AccessedThroughProperty("grdGoodToTransfer")]
	private GridEX _grdGoodToTransfer;

	[AccessedThroughProperty("lblGoodsTo")]
	private Label _lblGoodsTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("cboGtn")]
	private ComboBox _cboGtn;

	[AccessedThroughProperty("cboWareHouse")]
	private ComboBox _cboWareHouse;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("chkBPair")]
	private CheckBox _chkBPair;

	[AccessedThroughProperty("lblSerailNo")]
	private Label _lblSerailNo;

	[AccessedThroughProperty("grdDummy")]
	private GridEX _grdDummy;

	[AccessedThroughProperty("cmbSuppliers")]
	private ComboBox _cmbSuppliers;

	[AccessedThroughProperty("lblSuppliers")]
	private Label _lblSuppliers;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("grpPaymentMode")]
	private GroupBox _grpPaymentMode;

	[AccessedThroughProperty("rdoCredit")]
	private RadioButton _rdoCredit;

	[AccessedThroughProperty("rdoCash")]
	private RadioButton _rdoCash;

	private NameValueCollection mobjControlList;

	private GoodsTransferToDepartment mobjModel;

	private SupplierInvoice mobjModelGRN;

	private int intPkId;

	private int intQtyRound;

	private List<WastageType> lstWastageType;

	private WastageType obj;

	private DataTable dtGrid;

	private DataTable dtWastage;

	private bool isDispatch;

	private int GRNID;

	private int WareHouseID;

	private bool isBpair;

	internal virtual TabControl TabGT
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabGT_SelectedIndexChanged;
			EventHandler value3 = TabGT_Click;
			if (_TabGT != null)
			{
				_TabGT.SelectedIndexChanged -= value2;
				_TabGT.Click -= value3;
			}
			_TabGT = value;
			if (_TabGT != null)
			{
				_TabGT.SelectedIndexChanged += value2;
				_TabGT.Click += value3;
			}
		}
	}

	internal virtual TabPage TabPgGT
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgGT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgGT = value;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TabPage TabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecords = value;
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
			EventHandler value3 = grdAllRecords_SelectionChanged;
			KeyEventHandler value4 = grdAllRecords_KeyDown;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.KeyDown -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.KeyDown += value4;
			}
		}
	}

	internal virtual ComboBox cboFromDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFromDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboFromDept_SelectedIndexChanged;
			if (_cboFromDept != null)
			{
				_cboFromDept.SelectedIndexChanged -= value2;
			}
			_cboFromDept = value;
			if (_cboFromDept != null)
			{
				_cboFromDept.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Label lblTransferNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransferNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransferNo = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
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

	internal virtual ComboBox cboWorkOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboWorkOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboWorkOrder_SelectedIndexChanged;
			if (_cboWorkOrder != null)
			{
				_cboWorkOrder.SelectedIndexChanged -= value2;
			}
			_cboWorkOrder = value;
			if (_cboWorkOrder != null)
			{
				_cboWorkOrder.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpTransferDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTransferDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTransferDate = value;
		}
	}

	internal virtual TextBox txtRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefNo = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual RadioButton rdoReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoReceive = value;
		}
	}

	internal virtual RadioButton rdoDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDispatch_CheckedChanged;
			if (_rdoDispatch != null)
			{
				_rdoDispatch.CheckedChanged -= value2;
			}
			_rdoDispatch = value;
			if (_rdoDispatch != null)
			{
				_rdoDispatch.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpTo_ValueChanged;
			if (_dtpTo != null)
			{
				_dtpTo.ValueChanged -= value2;
			}
			_dtpTo = value;
			if (_dtpTo != null)
			{
				_dtpTo.ValueChanged += value2;
			}
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFrom_ValueChanged;
			if (_dtpFrom != null)
			{
				_dtpFrom.ValueChanged -= value2;
			}
			_dtpFrom = value;
			if (_dtpFrom != null)
			{
				_dtpFrom.ValueChanged += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label lblToDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDept = value;
		}
	}

	internal virtual Label lblGTNStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGTNStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGTNStatus = value;
		}
	}

	internal virtual TextBox txtTransferNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransferNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransferNo = value;
		}
	}

	internal virtual TextBox txtToDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtToDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtToDept = value;
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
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

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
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

	internal virtual GridEX grdWastageDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWastageDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdWastageDetails_Enter;
			ColumnActionEventHandler value3 = grdWastageDetails_CellUpdated;
			if (_grdWastageDetails != null)
			{
				_grdWastageDetails.Enter -= value2;
				_grdWastageDetails.CellUpdated -= value3;
			}
			_grdWastageDetails = value;
			if (_grdWastageDetails != null)
			{
				_grdWastageDetails.Enter += value2;
				_grdWastageDetails.CellUpdated += value3;
			}
		}
	}

	internal virtual GridEX grdGoodToTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdGoodToTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdGoodToTransfer_ColumnButtonClick;
			EventHandler value3 = grdGoodToTransfer_Enter;
			ColumnActionEventHandler value4 = grdGoodToTransfer_CellUpdated;
			if (_grdGoodToTransfer != null)
			{
				_grdGoodToTransfer.ColumnButtonClick -= value2;
				_grdGoodToTransfer.Enter -= value3;
				_grdGoodToTransfer.CellUpdated -= value4;
			}
			_grdGoodToTransfer = value;
			if (_grdGoodToTransfer != null)
			{
				_grdGoodToTransfer.ColumnButtonClick += value2;
				_grdGoodToTransfer.Enter += value3;
				_grdGoodToTransfer.CellUpdated += value4;
			}
		}
	}

	internal virtual Label lblGoodsTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGoodsTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGoodsTo = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual ComboBox cboGtn
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGtn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboGtn_SelectedIndexChanged;
			if (_cboGtn != null)
			{
				_cboGtn.SelectedIndexChanged -= value2;
			}
			_cboGtn = value;
			if (_cboGtn != null)
			{
				_cboGtn.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboWareHouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboWareHouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboWareHouse = value;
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

	internal virtual TextBox txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProduct = value;
		}
	}

	internal virtual CheckBox chkBPair
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBPair;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkBPair_CheckedChanged;
			if (_chkBPair != null)
			{
				_chkBPair.CheckedChanged -= value2;
			}
			_chkBPair = value;
			if (_chkBPair != null)
			{
				_chkBPair.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblSerailNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSerailNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSerailNo = value;
		}
	}

	internal virtual GridEX grdDummy
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDummy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDummy = value;
		}
	}

	internal virtual ComboBox cmbSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSuppliers = value;
		}
	}

	internal virtual Label lblSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSuppliers = value;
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

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpPaymentMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPaymentMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPaymentMode = value;
		}
	}

	internal virtual RadioButton rdoCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCredit = value;
		}
	}

	internal virtual RadioButton rdoCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoCash = value;
		}
	}

	public frmGoodsTransferToDept()
	{
		base.Load += frmGoodsTransferToDept_Load;
		base.KeyDown += frmGoodsTransferToDept_KeyDown;
		__ENCAddToList(this);
		intPkId = 0;
		intQtyRound = Convert.ToInt32(Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty")));
		lstWastageType = new List<WastageType>();
		obj = new WastageType();
		isDispatch = true;
		GRNID = 0;
		WareHouseID = 0;
		isBpair = false;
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
		this.TabGT = new System.Windows.Forms.TabControl();
		this.TabPgGT = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdWastageDetails = new Janus.Windows.GridEX.GridEX();
		this.grdDummy = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.grdGoodToTransfer = new Janus.Windows.GridEX.GridEX();
		this.lblGoodsTo = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbSuppliers = new System.Windows.Forms.ComboBox();
		this.lblSuppliers = new System.Windows.Forms.Label();
		this.lblSerailNo = new System.Windows.Forms.Label();
		this.chkBPair = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.cboWareHouse = new System.Windows.Forms.ComboBox();
		this.cboGtn = new System.Windows.Forms.ComboBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtTransferNo = new System.Windows.Forms.TextBox();
		this.txtToDept = new System.Windows.Forms.TextBox();
		this.lblGTNStatus = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.lblToDept = new System.Windows.Forms.Label();
		this.rdoReceive = new System.Windows.Forms.RadioButton();
		this.rdoDispatch = new System.Windows.Forms.RadioButton();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.dtpTransferDate = new System.Windows.Forms.DateTimePicker();
		this.cboWorkOrder = new System.Windows.Forms.ComboBox();
		this.cboFromDept = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.lblTransferNo = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label9 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grpPaymentMode = new System.Windows.Forms.GroupBox();
		this.rdoCredit = new System.Windows.Forms.RadioButton();
		this.rdoCash = new System.Windows.Forms.RadioButton();
		this.TabGT.SuspendLayout();
		this.TabPgGT.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWastageDetails).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdDummy).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdGoodToTransfer).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.grpPaymentMode.SuspendLayout();
		this.SuspendLayout();
		this.TabGT.Controls.Add(this.TabPgGT);
		this.TabGT.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabGT.Location = location;
		System.Windows.Forms.TabControl tabGT2 = this.TabGT;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGT2.Margin = margin;
		this.TabGT.Name = "TabGT";
		System.Windows.Forms.TabControl tabGT3 = this.TabGT;
		location = new System.Drawing.Point(0, 0);
		tabGT3.Padding = location;
		this.TabGT.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGT4 = this.TabGT;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabGT4.Size = size;
		this.TabGT.TabIndex = 0;
		this.TabPgGT.Controls.Add(this.GroupBox3);
		this.TabPgGT.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgGT = this.TabPgGT;
		location = new System.Drawing.Point(4, 22);
		tabPgGT.Location = location;
		System.Windows.Forms.TabPage tabPgGT2 = this.TabPgGT;
		margin = new System.Windows.Forms.Padding(0);
		tabPgGT2.Margin = margin;
		this.TabPgGT.Name = "TabPgGT";
		System.Windows.Forms.TabPage tabPgGT3 = this.TabPgGT;
		size = new System.Drawing.Size(1020, 530);
		tabPgGT3.Size = size;
		this.TabPgGT.TabIndex = 0;
		this.TabPgGT.Text = "Goods Transfer to Department";
		this.TabPgGT.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.Controls.Add(this.grdDummy);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox3.Controls.Add(this.grdWastageDetails);
		this.GroupBox3.Controls.Add(this.grdGoodToTransfer);
		this.GroupBox3.Controls.Add(this.lblGoodsTo);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(2, 154);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 373);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(488, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdWastageDetails;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(512, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 36;
		this.grdWastageDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdWastageDetails.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdWastageDetails;
		location = new System.Drawing.Point(488, 61);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdWastageDetails;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdWastageDetails.Name = "grdWastageDetails";
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdWastageDetails;
		size = new System.Drawing.Size(516, 297);
		gridEX3.Size = size;
		this.grdWastageDetails.TabIndex = 10;
		this.grdDummy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDummy.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDummy;
		location = new System.Drawing.Point(488, 61);
		gridEX4.Location = location;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdDummy;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX5.Margin = margin;
		this.grdDummy.Name = "grdDummy";
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdDummy;
		size = new System.Drawing.Size(516, 297);
		gridEX6.Size = size;
		this.grdDummy.TabIndex = 35;
		this.grdDummy.Visible = false;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(18, 11);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = null;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(463, 25);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 34;
		this.grdGoodToTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdGoodToTransfer.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdGoodToTransfer;
		location = new System.Drawing.Point(5, 61);
		gridEX7.Location = location;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdGoodToTransfer;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX8.Margin = margin;
		this.grdGoodToTransfer.Name = "grdGoodToTransfer";
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdGoodToTransfer;
		size = new System.Drawing.Size(476, 297);
		gridEX9.Size = size;
		this.grdGoodToTransfer.TabIndex = 9;
		this.lblGoodsTo.AutoSize = true;
		this.lblGoodsTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblGoodsTo;
		location = new System.Drawing.Point(6, 41);
		label.Location = location;
		this.lblGoodsTo.Name = "lblGoodsTo";
		System.Windows.Forms.Label label2 = this.lblGoodsTo;
		size = new System.Drawing.Size(74, 17);
		label2.Size = size;
		this.lblGoodsTo.TabIndex = 7;
		this.lblGoodsTo.Text = "Goods to";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(485, 41);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(126, 17);
		label4.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "Wastage Details";
		this.GroupBox1.Controls.Add(this.grpPaymentMode);
		this.GroupBox1.Controls.Add(this.cmbSuppliers);
		this.GroupBox1.Controls.Add(this.lblSuppliers);
		this.GroupBox1.Controls.Add(this.lblSerailNo);
		this.GroupBox1.Controls.Add(this.chkBPair);
		this.GroupBox1.Controls.Add(this.lblProduct);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.Controls.Add(this.cboWareHouse);
		this.GroupBox1.Controls.Add(this.cboGtn);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.Label13);
		this.GroupBox1.Controls.Add(this.txtTransferNo);
		this.GroupBox1.Controls.Add(this.txtToDept);
		this.GroupBox1.Controls.Add(this.lblGTNStatus);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.lblToDept);
		this.GroupBox1.Controls.Add(this.rdoReceive);
		this.GroupBox1.Controls.Add(this.rdoDispatch);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.dtpTransferDate);
		this.GroupBox1.Controls.Add(this.cboWorkOrder);
		this.GroupBox1.Controls.Add(this.cboFromDept);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.lblTransferNo);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(2, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 148);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.cmbSuppliers.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSuppliers;
		location = new System.Drawing.Point(332, 121);
		comboBox.Location = location;
		this.cmbSuppliers.Name = "cmbSuppliers";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSuppliers;
		size = new System.Drawing.Size(175, 21);
		comboBox2.Size = size;
		this.cmbSuppliers.TabIndex = 48;
		this.cmbSuppliers.Tag = "ProductionSupplier";
		this.lblSuppliers.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblSuppliers;
		location = new System.Drawing.Point(245, 126);
		label5.Location = location;
		this.lblSuppliers.Name = "lblSuppliers";
		System.Windows.Forms.Label label6 = this.lblSuppliers;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.lblSuppliers.TabIndex = 47;
		this.lblSuppliers.Text = "Supplier";
		System.Windows.Forms.Label label7 = this.lblSerailNo;
		location = new System.Drawing.Point(927, 17);
		label7.Location = location;
		this.lblSerailNo.Name = "lblSerailNo";
		System.Windows.Forms.Label label8 = this.lblSerailNo;
		size = new System.Drawing.Size(62, 15);
		label8.Size = size;
		this.lblSerailNo.TabIndex = 46;
		this.lblSerailNo.Visible = false;
		this.chkBPair.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkBPair;
		location = new System.Drawing.Point(517, 41);
		checkBox.Location = location;
		this.chkBPair.Name = "chkBPair";
		System.Windows.Forms.CheckBox checkBox2 = this.chkBPair;
		size = new System.Drawing.Size(54, 17);
		checkBox2.Size = size;
		this.chkBPair.TabIndex = 6;
		this.chkBPair.Text = "B Pair";
		this.chkBPair.UseVisualStyleBackColor = true;
		this.chkBPair.Visible = false;
		System.Windows.Forms.Label label9 = this.lblProduct;
		location = new System.Drawing.Point(245, 43);
		label9.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label10 = this.lblProduct;
		size = new System.Drawing.Size(67, 15);
		label10.Size = size;
		this.lblProduct.TabIndex = 44;
		this.lblProduct.Text = "Product";
		System.Windows.Forms.TextBox textBox = this.txtProduct;
		location = new System.Drawing.Point(333, 40);
		textBox.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtProduct;
		size = new System.Drawing.Size(175, 20);
		textBox2.Size = size;
		this.txtProduct.TabIndex = 43;
		this.cboWareHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboWareHouse.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboWareHouse;
		location = new System.Drawing.Point(89, 94);
		comboBox3.Location = location;
		this.cboWareHouse.Name = "cboWareHouse";
		System.Windows.Forms.ComboBox comboBox4 = this.cboWareHouse;
		size = new System.Drawing.Size(145, 21);
		comboBox4.Size = size;
		this.cboWareHouse.TabIndex = 2;
		this.cboWareHouse.Visible = false;
		this.cboGtn.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboGtn;
		location = new System.Drawing.Point(333, 68);
		comboBox5.Location = location;
		this.cboGtn.Name = "cboGtn";
		System.Windows.Forms.ComboBox comboBox6 = this.cboGtn;
		size = new System.Drawing.Size(175, 21);
		comboBox6.Size = size;
		this.cboGtn.TabIndex = 7;
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(658, 40);
		textBox3.Location = location;
		this.txtComments.MaxLength = 500;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(251, 76);
		textBox4.Size = size;
		this.txtComments.TabIndex = 9;
		System.Windows.Forms.Label label11 = this.Label13;
		location = new System.Drawing.Point(603, 42);
		label11.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label12 = this.Label13;
		size = new System.Drawing.Size(58, 15);
		label12.Size = size;
		this.Label13.TabIndex = 39;
		this.Label13.Text = "Comments";
		System.Windows.Forms.TextBox textBox5 = this.txtTransferNo;
		location = new System.Drawing.Point(89, 16);
		textBox5.Location = location;
		this.txtTransferNo.Name = "txtTransferNo";
		this.txtTransferNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtTransferNo;
		size = new System.Drawing.Size(145, 20);
		textBox6.Size = size;
		this.txtTransferNo.TabIndex = 37;
		this.txtToDept.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtToDept;
		location = new System.Drawing.Point(88, 95);
		textBox7.Location = location;
		this.txtToDept.Name = "txtToDept";
		this.txtToDept.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtToDept;
		size = new System.Drawing.Size(145, 20);
		textBox8.Size = size;
		this.txtToDept.TabIndex = 2;
		this.lblGTNStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblGTNStatus.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label13 = this.lblGTNStatus;
		location = new System.Drawing.Point(532, 12);
		label13.Location = location;
		this.lblGTNStatus.Name = "lblGTNStatus";
		System.Windows.Forms.Label label14 = this.lblGTNStatus;
		size = new System.Drawing.Size(468, 24);
		label14.Size = size;
		this.lblGTNStatus.TabIndex = 35;
		this.lblGTNStatus.Text = "Goods Dispatch/ Receive : ";
		System.Windows.Forms.Label label15 = this.Label12;
		location = new System.Drawing.Point(10, 71);
		label15.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label16 = this.Label12;
		size = new System.Drawing.Size(70, 15);
		label16.Size = size;
		this.Label12.TabIndex = 33;
		this.Label12.Text = "Department";
		System.Windows.Forms.Label label17 = this.lblToDept;
		location = new System.Drawing.Point(10, 94);
		label17.Location = location;
		this.lblToDept.Name = "lblToDept";
		System.Windows.Forms.Label label18 = this.lblToDept;
		size = new System.Drawing.Size(67, 15);
		label18.Size = size;
		this.lblToDept.TabIndex = 32;
		this.lblToDept.Text = "To";
		this.rdoReceive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoReceive;
		location = new System.Drawing.Point(121, 120);
		radioButton.Location = location;
		this.rdoReceive.Name = "rdoReceive";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoReceive;
		size = new System.Drawing.Size(65, 17);
		radioButton2.Size = size;
		this.rdoReceive.TabIndex = 4;
		this.rdoReceive.TabStop = true;
		this.rdoReceive.Text = "Receive";
		this.rdoReceive.UseVisualStyleBackColor = true;
		this.rdoDispatch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDispatch;
		location = new System.Drawing.Point(14, 120);
		radioButton3.Location = location;
		this.rdoDispatch.Name = "rdoDispatch";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDispatch;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rdoDispatch.TabIndex = 3;
		this.rdoDispatch.TabStop = true;
		this.rdoDispatch.Text = "Dispatch";
		this.rdoDispatch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtRefNo;
		location = new System.Drawing.Point(89, 43);
		textBox9.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox10 = this.txtRefNo;
		size = new System.Drawing.Size(145, 20);
		textBox10.Size = size;
		this.txtRefNo.TabIndex = 0;
		System.Windows.Forms.Label label19 = this.Label5;
		location = new System.Drawing.Point(11, 45);
		label19.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label20 = this.Label5;
		size = new System.Drawing.Size(60, 15);
		label20.Size = size;
		this.Label5.TabIndex = 25;
		this.Label5.Text = "Ref #";
		this.dtpTransferDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTransferDate;
		location = new System.Drawing.Point(333, 95);
		dateTimePicker.Location = location;
		this.dtpTransferDate.Name = "dtpTransferDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTransferDate;
		size = new System.Drawing.Size(175, 20);
		dateTimePicker2.Size = size;
		this.dtpTransferDate.TabIndex = 8;
		this.cboWorkOrder.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboWorkOrder;
		location = new System.Drawing.Point(333, 15);
		comboBox7.Location = location;
		this.cboWorkOrder.Name = "cboWorkOrder";
		System.Windows.Forms.ComboBox comboBox8 = this.cboWorkOrder;
		size = new System.Drawing.Size(175, 21);
		comboBox8.Size = size;
		this.cboWorkOrder.TabIndex = 5;
		this.cboFromDept.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboFromDept;
		location = new System.Drawing.Point(89, 67);
		comboBox9.Location = location;
		this.cboFromDept.Name = "cboFromDept";
		System.Windows.Forms.ComboBox comboBox10 = this.cboFromDept;
		size = new System.Drawing.Size(145, 21);
		comboBox10.Size = size;
		this.cboFromDept.TabIndex = 1;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(245, 73);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(67, 15);
		label22.Size = size;
		this.Label8.TabIndex = 16;
		this.Label8.Text = "GTN #";
		System.Windows.Forms.Label label23 = this.lblTransferNo;
		location = new System.Drawing.Point(10, 18);
		label23.Location = location;
		this.lblTransferNo.Name = "lblTransferNo";
		System.Windows.Forms.Label label24 = this.lblTransferNo;
		size = new System.Drawing.Size(86, 15);
		label24.Size = size;
		this.lblTransferNo.TabIndex = 12;
		this.lblTransferNo.Text = "Transfer #";
		System.Windows.Forms.Label label25 = this.Label2;
		location = new System.Drawing.Point(245, 100);
		label25.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label26 = this.Label2;
		size = new System.Drawing.Size(80, 15);
		label26.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Transfer Date";
		System.Windows.Forms.Label label27 = this.Label1;
		location = new System.Drawing.Point(245, 17);
		label27.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label28 = this.Label1;
		size = new System.Drawing.Size(74, 15);
		label28.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "WorkOrder #";
		this.TabPgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecords3 = this.TabPgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabPgRecords3.Size = size;
		this.TabPgRecords.TabIndex = 1;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.btnRefresh);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox5.Controls.Add(this.dtpTo);
		this.GroupBox5.Controls.Add(this.Label9);
		this.GroupBox5.Controls.Add(this.dtpFrom);
		this.GroupBox5.Controls.Add(this.Label7);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.Button button = this.btnRefresh;
		location = new System.Drawing.Point(576, 13);
		button.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button2 = this.btnRefresh;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnRefresh.TabIndex = 36;
		this.btnRefresh.Text = "Refresh";
		this.btnRefresh.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(14, 40);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(982, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 35;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 72);
		gridEX10.Location = location;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX11.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 442);
		gridEX12.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTo;
		location = new System.Drawing.Point(439, 14);
		dateTimePicker3.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTo;
		size = new System.Drawing.Size(121, 20);
		dateTimePicker4.Size = size;
		this.dtpTo.TabIndex = 28;
		System.Windows.Forms.Label label29 = this.Label9;
		location = new System.Drawing.Point(412, 18);
		label29.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label30 = this.Label9;
		size = new System.Drawing.Size(31, 15);
		label30.Size = size;
		this.Label9.TabIndex = 27;
		this.Label9.Text = "To";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFrom;
		location = new System.Drawing.Point(246, 14);
		dateTimePicker5.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFrom;
		size = new System.Drawing.Size(121, 20);
		dateTimePicker6.Size = size;
		this.dtpFrom.TabIndex = 26;
		System.Windows.Forms.Label label31 = this.Label7;
		location = new System.Drawing.Point(208, 18);
		label31.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label32 = this.Label7;
		size = new System.Drawing.Size(32, 15);
		label32.Size = size;
		this.Label7.TabIndex = 25;
		this.Label7.Text = "Date";
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button13.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button14 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnPrint);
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button23 = this.btnPrint;
		location = new System.Drawing.Point(907, 0);
		button23.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button24 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.grpPaymentMode.Controls.Add(this.rdoCredit);
		this.grpPaymentMode.Controls.Add(this.rdoCash);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPaymentMode;
		location = new System.Drawing.Point(517, 95);
		groupBox7.Location = location;
		this.grpPaymentMode.Name = "grpPaymentMode";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPaymentMode;
		size = new System.Drawing.Size(126, 48);
		groupBox8.Size = size;
		this.grpPaymentMode.TabIndex = 49;
		this.grpPaymentMode.TabStop = false;
		this.grpPaymentMode.Text = "Payment Mode";
		this.rdoCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoCredit;
		location = new System.Drawing.Point(71, 18);
		radioButton5.Location = location;
		this.rdoCredit.Name = "rdoCredit";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoCredit;
		size = new System.Drawing.Size(52, 17);
		radioButton6.Size = size;
		this.rdoCredit.TabIndex = 9;
		this.rdoCredit.Text = "Credit";
		this.rdoCredit.UseVisualStyleBackColor = true;
		this.rdoCash.AutoSize = true;
		this.rdoCash.Checked = true;
		this.rdoCash.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoCash;
		location = new System.Drawing.Point(8, 18);
		radioButton7.Location = location;
		this.rdoCash.Name = "rdoCash";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoCash;
		size = new System.Drawing.Size(49, 17);
		radioButton8.Size = size;
		this.rdoCash.TabIndex = 8;
		this.rdoCash.TabStop = true;
		this.rdoCash.Text = "Cash";
		this.rdoCash.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.KeyPreview = true;
		this.Name = "frmGoodsTransferToDept";
		this.Text = "Goods Tansfer to Department";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabGT.ResumeLayout(false);
		this.TabPgGT.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWastageDetails).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdDummy).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdGoodToTransfer).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.grpPaymentMode.ResumeLayout(false);
		this.grpPaymentMode.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			GridEXTable rootTable = grdAllRecords.RootTable;
			rootTable.Columns[0].Visible = false;
			rootTable.Columns[3].Visible = false;
			rootTable.Columns[15].Visible = false;
			rootTable.Columns[16].Visible = false;
			rootTable.Columns[17].Visible = false;
			rootTable.Columns[18].Visible = false;
			rootTable.Columns[10].Visible = false;
			rootTable.Columns[12].Visible = false;
			rootTable.Columns[20].Visible = false;
			rootTable.Columns[23].Visible = false;
			rootTable.Columns[7].Visible = Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowColorColumnOnRecordTab"));
			rootTable.Columns[8].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			rootTable.Columns[8].TextAlignment = TextAlignment.Far;
			rootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound)));
			rootTable = null;
			if (grdGoodToTransfer.RowCount > 0)
			{
				GridEXTable rootTable2 = grdGoodToTransfer.RootTable;
				rootTable2.Columns[0].Visible = false;
				rootTable2.Columns[1].Visible = false;
				rootTable2.Columns[2].Visible = false;
				rootTable2.Columns[4].Visible = false;
				rootTable2.Columns[9].Visible = false;
				rootTable2.Columns[8].Selectable = true;
				if (rdoDispatch.Checked)
				{
					rootTable2.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				rootTable2.Columns[6].EditType = EditType.NoEdit;
				rootTable2.Columns[3].EditType = EditType.NoEdit;
				rootTable2.Columns[5].EditType = EditType.NoEdit;
				rootTable2.Columns[7].EditType = EditType.NoEdit;
				rootTable2.Columns[8].FilterEditType = FilterEditType.NoEdit;
				rootTable2.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				rootTable2.Columns[8].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				rootTable2.Columns[7].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				rootTable2.Columns[9].ButtonStyle = ButtonStyle.ButtonCell;
				rootTable2.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
				rootTable2.Columns[6].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[7].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[8].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[6].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[7].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[8].AggregateFunction = AggregateFunction.Sum;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				try
				{
					rootTable2.Columns[9].ButtonText = filterDataFromDataTable[0][4].ToString();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				rootTable2 = null;
				if (grdWastageDetails.RowCount > 0)
				{
					GridEXTable rootTable3 = grdWastageDetails.RootTable;
					rootTable3.Columns[0].Visible = false;
					rootTable3.Columns[1].Visible = false;
					rootTable3.Columns[3].Visible = false;
					rootTable3.Columns[6].Selectable = true;
					rootTable3.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					rootTable3.Columns[7].Selectable = true;
					rootTable3.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					rootTable3.Columns[8].Selectable = true;
					rootTable3.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					rootTable3.Columns[2].EditType = EditType.NoEdit;
					rootTable3.Columns[4].EditType = EditType.NoEdit;
					rootTable3.Columns[5].EditType = EditType.NoEdit;
					rootTable3.Columns[6].FilterEditType = FilterEditType.NoEdit;
					rootTable3.Columns[7].FilterRowButtonStyle = FilterRowButtonStyle.None;
					rootTable3.Columns[7].FilterEditType = FilterEditType.NoEdit;
					rootTable3.Columns[8].FilterEditType = FilterEditType.NoEdit;
					rootTable3.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
					rootTable3.Columns[5].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
					rootTable3.Columns[7].FormatString = "";
					rootTable3.Columns[7].EditType = EditType.DropDownList;
					rootTable3.Columns[7].FilterEditType = FilterEditType.DropDownList;
					rootTable3.Columns[6].TextAlignment = TextAlignment.Far;
					rootTable3.Columns[5].TextAlignment = TextAlignment.Far;
					rootTable3.Columns[6].AggregateFunction = AggregateFunction.Sum;
					rootTable3.Columns[5].AggregateFunction = AggregateFunction.Sum;
					rootTable3 = null;
					FillGridCombo();
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
				UiCtrlGridBar1.btnPrint.Enabled = false;
				btnPrint.Enabled = false;
			}
			txtRefNo.Enabled = true;
			cboFromDept.Enabled = true;
			rdoDispatch.Enabled = true;
			cboWorkOrder.Enabled = true;
			dtpTransferDate.Enabled = true;
			txtComments.Enabled = true;
			grdGoodToTransfer.Enabled = true;
			grdWastageDetails.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				txtRefNo.Enabled = false;
				cboFromDept.Enabled = false;
				rdoDispatch.Enabled = false;
				cboWorkOrder.Enabled = false;
				dtpTransferDate.Enabled = false;
				txtComments.Enabled = false;
				grdGoodToTransfer.Enabled = false;
				grdWastageDetails.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				btnPrint.Enabled = false;
				cboWorkOrder.Enabled = true;
				cboFromDept.Enabled = true;
				rdoDispatch.Enabled = true;
				rdoReceive.Enabled = true;
				SetNavigationButtons(Mode);
				grdGoodToTransfer.DataSource = null;
				grdWastageDetails.DataSource = null;
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				if (mobjControlList["btnPrint"] == null)
				{
					btnPrint.Enabled = false;
				}
				else
				{
					btnPrint.Enabled = true;
				}
				btnCancel.Enabled = false;
				cboWorkOrder.Enabled = false;
				cboFromDept.Enabled = false;
				rdoDispatch.Enabled = false;
				rdoReceive.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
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
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Delete"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						if (rdoDispatch.Checked)
						{
							if (new GoodsTransferToDepartmentDAL().Deleted(mobjModel, mobjModelGRN, "Dispatch"))
							{
								int num = grdAllRecords.Row;
								GetAllRecords();
								ShowDetail();
								if (num > grdAllRecords.RowCount - 1)
								{
									num = grdAllRecords.RowCount - 1;
								}
								if (num >= 0)
								{
									grdAllRecords.Row = num;
								}
							}
						}
						else if (new GoodsTransferToDepartmentDAL().Deleted(mobjModel, mobjModelGRN, "Receive"))
						{
							int num2 = grdAllRecords.Row;
							GetAllRecords();
							ShowDetail();
							if (num2 > grdAllRecords.RowCount - 1)
							{
								num2 = grdAllRecords.RowCount - 1;
							}
							if (num2 >= 0)
							{
								grdAllRecords.Row = num2;
							}
						}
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
		try
		{
			DataTable all = new UserRightsDAL().GetAll(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID, ModUtlVariables.gObjUserInfo.UserID);
			foreach (DataRow row in all.Rows)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["User Id"])))
				{
					row.Delete();
				}
			}
			all.AcceptChanges();
			DataRow dataRow2 = all.NewRow();
			dataRow2["Dept ID"] = 0;
			dataRow2["Dept Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow2, 0);
			cboFromDept.DataSource = all;
			cboFromDept.DisplayMember = "Dept Name";
			cboFromDept.ValueMember = "Dept ID";
			all = null;
			dataRow2 = null;
			all = new GoodsTransferToDepartmentDAL().GetWarehouse();
			dataRow2 = all.NewRow();
			dataRow2["Shop id"] = 0;
			dataRow2["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow2, 0);
			cboWareHouse.DataSource = all;
			cboWareHouse.DisplayMember = "Shop";
			cboWareHouse.ValueMember = "Shop id";
			DataTable all2 = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow3 = all2.NewRow();
			dataRow3["Supplier ID"] = 0;
			dataRow3["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow3, 0);
			cmbSuppliers.DisplayMember = "Supplier Name";
			cmbSuppliers.ValueMember = "Supplier ID";
			cmbSuppliers.DataSource = all2;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row2 in all2.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row2["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row2["Supplier Name"]));
				}
			}
			cmbSuppliers.AutoCompleteCustomSource = autoCompleteStringCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			string deptCode = new GoodsTransferToDepartmentDAL().GetDeptCode(Conversions.ToInteger(cboFromDept.SelectedValue));
			mobjModel = new GoodsTransferToDepartment();
			GoodsTransferToDepartment goodsTransferToDepartment = mobjModel;
			if (!btnSave.Enabled)
			{
				goodsTransferToDepartment.GTNId = intPkId;
			}
			else
			{
				goodsTransferToDepartment.GTNId = Conversions.ToInteger(cboGtn.SelectedValue);
			}
			goodsTransferToDepartment.GTNPrefix = "GTN-" + deptCode + "-";
			goodsTransferToDepartment.GTNNo = new GoodsTransferToDepartmentDAL().GetMaxGTNNo();
			goodsTransferToDepartment.isLastDept = isSeqLastDept(Conversions.ToInteger(cboFromDept.SelectedValue), global::Utility.Utility.EnumDataMode.Edit.ToString());
			if ((chkBPair.Visible && chkBPair.Checked) ? true : false)
			{
				goodsTransferToDepartment.isBPair = true;
			}
			else
			{
				goodsTransferToDepartment.isBPair = false;
			}
			goodsTransferToDepartment.RefNo = txtRefNo.Text;
			goodsTransferToDepartment.DispatchDeptId = Conversions.ToInteger(cboFromDept.SelectedValue);
			if (rdoDispatch.Checked)
			{
				goodsTransferToDepartment.GTNStatus = rdoDispatch.Text;
				goodsTransferToDepartment.IsDispatch = isCompleteDispatch(dtGrid, dtWastage);
			}
			else
			{
				goodsTransferToDepartment.GTNStatus = "Receive";
				goodsTransferToDepartment.IsDispatch = false;
			}
			if (cboWorkOrder.Enabled)
			{
				goodsTransferToDepartment.WorkOrderId = Conversions.ToInteger(cboWorkOrder.SelectedValue);
			}
			else
			{
				goodsTransferToDepartment.WorkOrderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag));
			}
			if (goodsTransferToDepartment.isLastDept)
			{
				goodsTransferToDepartment.WareHouseId = Conversions.ToInteger(cboWareHouse.SelectedValue);
				goodsTransferToDepartment.ReceiveDeptId = 0;
				FillModelGRN(goodsTransferToDepartment.WorkOrderId);
			}
			else
			{
				goodsTransferToDepartment.WareHouseId = 0;
				goodsTransferToDepartment.ReceiveDeptId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(txtToDept.Tag));
			}
			goodsTransferToDepartment.GRNID = GRNID;
			goodsTransferToDepartment.TransferDate = dtpTransferDate.Value;
			goodsTransferToDepartment.Comments = txtComments.Text;
			goodsTransferToDepartment.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
			goodsTransferToDepartment.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			goodsTransferToDepartment.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
			goodsTransferToDepartment.EditedDate = CBOCollectionDAL.GetServerDateTime();
			ApplyGridSettings();
			if (rdoDispatch.Checked)
			{
				FillModelDetail(ref mobjModel, dtGrid, dtWastage);
			}
			goodsTransferToDepartment = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Getting Records");
			DataTable all = new GoodsTransferToDepartmentDAL().GetAll(" Where G.TransferDate Between '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpTo.Value.Date.AddDays(1.0), "yyyy-MM-dd") + "' ");
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			bool result = default(bool);
			try
			{
				int num = 0;
				num = ((!cboWorkOrder.Enabled) ? new GoodsTransferToDepartmentDAL().GetSeqNo(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), Conversions.ToInteger(cboFromDept.SelectedValue)) : new GoodsTransferToDepartmentDAL().GetSeqNo(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue)));
				grdGoodToTransfer.UpdateData();
				grdWastageDetails.UpdateData();
				grdGoodToTransfer.RetrieveStructure();
				grdWastageDetails.RetrieveStructure();
				ApplyGridSettings();
				if (rdoReceive.Checked)
				{
					ReceiveGridSetting();
				}
				if (grdGoodToTransfer.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					cboWorkOrder.Focus();
					result = false;
				}
				else
				{
					try
					{
						if ((int)Math.Round(Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ProductionSupplier"))) != 0)
						{
							goto end_IL_0102;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Please select the Production supplier from Production configuration");
						result = false;
						goto end_IL_0002;
						end_IL_0102:;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowValidationMessage("Please select the Production supplier from Production configuration");
						result = false;
						ProjectData.ClearProjectError();
						goto end_IL_0002;
					}
					dtGrid = (DataTable)grdGoodToTransfer.DataSource;
					if (rdoDispatch.Checked)
					{
						dtWastage = (DataTable)grdWastageDetails.DataSource;
						dtWastage.AcceptChanges();
					}
					dtGrid.AcceptChanges();
					if (cboFromDept.SelectedIndex < 1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						cboFromDept.Focus();
						result = false;
					}
					else if ((cboWareHouse.Visible && cboWareHouse.SelectedIndex < 1) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Warehouse " + ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						cboWareHouse.Focus();
						result = false;
					}
					else if ((cmbSuppliers.Visible && cmbSuppliers.SelectedIndex < 1) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Supplier " + ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						cmbSuppliers.Focus();
						result = false;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0 && cboWorkOrder.SelectedIndex < 1) ? true : false)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
						cboWorkOrder.Focus();
						result = false;
					}
					else if (grdGoodToTransfer.RecordCount == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSaveDetailValidation"));
						cboWorkOrder.Focus();
						result = false;
					}
					else
					{
						string text = "";
						string text2 = "";
						if (!rdoDispatch.Checked)
						{
							goto IL_0518;
						}
						if (num != 1)
						{
							int num2 = dtGrid.Rows.Count - 1;
							int num3 = 0;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								if (!((double)GetToalQty(num3, dtGrid, dtWastage) > Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[num3][6]))))
								{
									num3++;
									continue;
								}
								text = Conversions.ToString(dtGrid.Rows[num3][3]);
								text2 = Conversions.ToString(dtGrid.Rows[num3][5]);
								ModUtlGlobalFunctions.ShowInformationMessage("Sum of quantities of Color " + text + " and Size " + text2 + " is greater than Color Qty.");
								grdGoodToTransfer.Focus();
								grdGoodToTransfer.Row = num3;
								result = false;
								goto end_IL_0002;
							}
						}
						if ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdGoodToTransfer.GetTotal(grdGoodToTransfer.RootTable.Columns[8], AggregateFunction.Sum), 0, TextCompare: false) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdWastageDetails.GetTotal(grdWastageDetails.RootTable.Columns[6], AggregateFunction.Sum), 0, TextCompare: false)) && 0 == 0)
						{
							goto IL_0518;
						}
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterQtyInGrid"));
						grdGoodToTransfer.Focus();
						result = false;
					}
				}
				goto end_IL_0002;
				IL_0518:
				if (rdoDispatch.Checked)
				{
					int num6 = dtWastage.Rows.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dtWastage.Rows[num7][6], 0, TextCompare: false) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtWastage.Rows[num7][7].ToString(), "---Select---", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtWastage.Rows[num7][7].ToString(), "", TextCompare: false) == 0)))
						{
							num7++;
							continue;
						}
						ModUtlGlobalFunctions.ShowInformationMessage("Select Wastage Type in Grid.");
						grdWastageDetails.Focus();
						grdWastageDetails.Col = 7;
						grdWastageDetails.MoveFirst();
						result = false;
						goto end_IL_0002;
					}
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) != 0 || !rdoReceive.Checked) && 0 == 0)
				{
					goto IL_076e;
				}
				grdWastageDetails.ClearStructure();
				DataTable seqNextDepartment = new GoodsTransferToDepartmentDAL().GetSeqNextDepartment(Conversions.ToInteger(cboFromDept.SelectedValue), Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)));
				int dispatchDeptId = -1;
				if (seqNextDepartment.Rows.Count > 0)
				{
					dispatchDeptId = Convert.ToInt32(seqNextDepartment.Rows[0]["DeptId"].ToString());
				}
				int deptDispatchQty = new GoodsTransferToDepartmentDAL().GetDeptDispatchQty(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), Conversions.ToInteger(cboFromDept.SelectedValue));
				int num9 = Conversions.ToInteger(grdGoodToTransfer.GetTotal(grdGoodToTransfer.RootTable.Columns[8], AggregateFunction.Sum));
				int deptDispatchQty2 = new GoodsTransferToDepartmentDAL().GetDeptDispatchQty(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), dispatchDeptId);
				if (deptDispatchQty - num9 >= deptDispatchQty2)
				{
					goto IL_076e;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDependentRecord"));
				result = false;
				goto end_IL_0002;
				IL_076e:
				FillModel();
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0 && mobjModel.isLastDept) ? true : false)
				{
					new GRNDAL().IsValidateForSave(ref mobjModelGRN);
				}
				if ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)) || !mobjModel.isLastDept) && 0 == 0)
				{
					goto IL_086b;
				}
				if (!new GRNDAL().IsPosting_Exists(Conversions.ToInteger(cboWareHouse.SelectedValue), new GoodsTransferToDepartmentDAL().GetGRNBatchNo(mobjModelGRN.invoice_id, mobjModel.WareHouseId), ForSave: false, DateTime.MinValue))
				{
					new GRNDAL().IsValidateForDelete(mobjModelGRN);
					goto IL_086b;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("You can not delete GRN when Posting exists");
				goto end_IL_0002;
				IL_086b:
				result = true;
				end_IL_0002:;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			return result;
		}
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
			TabGT.SelectedIndex = 0;
			txtTransferNo.Text = string.Empty;
			txtRefNo.Text = string.Empty;
			cboFromDept.SelectedIndex = 0;
			rdoDispatch.Checked = true;
			cboWorkOrder.Text = string.Empty;
			cboWorkOrder.DataSource = null;
			cboGtn.Text = string.Empty;
			txtProduct.Text = string.Empty;
			chkBPair.Visible = false;
			cboWareHouse.Visible = false;
			cmbSuppliers.Visible = false;
			lblSuppliers.Visible = false;
			txtToDept.Visible = true;
			txtToDept.Text = string.Empty;
			txtToDept.Tag = 0;
			dtpTransferDate.Value = DateTime.Now;
			txtComments.Text = string.Empty;
			lblGTNStatus.Text = string.Empty;
			grdGoodToTransfer.ClearStructure();
			grdWastageDetails.ClearStructure();
			UiCtrlGridBar.MyGrid = grdGoodToTransfer;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-7.0);
			grpPaymentMode.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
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
				if (dialogResult == DialogResult.Yes && new GoodsTransferToDepartmentDAL().Add(mobjModel, mobjModelGRN))
				{
					GetAllRecords();
					ReSetControls();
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
		bool result = default(bool);
		return result;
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	public bool Update1(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new GoodsTransferToDepartmentDAL().Update(mobjModel, mobjModelGRN))
					{
						GetAllRecords();
						int num = grdAllRecords.RowCount - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.GTNId, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2++;
						}
						ShowDetail();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void FillModelGRN(int workorderid)
	{
		checked
		{
			try
			{
				DataTable dataTable = ((!cboWorkOrder.Enabled) ? new GoodsTransferToDepartmentDAL().GetProductDetails(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag))) : new GoodsTransferToDepartmentDAL().GetProductDetails(Conversions.ToInteger(cboWorkOrder.SelectedValue)));
				mobjModelGRN = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjModelGRN;
				supplierInvoice.transaction_time = Conversions.ToDate(CBOCollectionDAL.GetServerDateTime().ToString("hh:mm:ss tt"));
				if (cboWorkOrder.Enabled)
				{
					supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(Conversions.ToDouble(cboWareHouse.SelectedValue)));
					supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(Conversions.ToDouble(cboWareHouse.SelectedValue), global::Utility.Utility.EnumTransactionType.Purchase));
					supplierInvoice.shop_id = Conversions.ToInteger(cboWareHouse.SelectedValue);
				}
				else
				{
					supplierInvoice.invoice_id = GRNID;
					supplierInvoice.shop_id = WareHouseID;
					supplierInvoice.batch_no = new GoodsTransferToDepartmentDAL().GetGRNBatchNo(supplierInvoice.invoice_id, supplierInvoice.shop_id);
				}
				supplierInvoice.supplier_id = Conversions.ToInteger(cmbSuppliers.SelectedValue);
				supplierInvoice.invoice_no = Conversions.ToString(supplierInvoice.batch_no);
				supplierInvoice.invoice_date = dtpTransferDate.Value;
				supplierInvoice.prev_invoice_date = supplierInvoice.invoice_date;
				if (!grpPaymentMode.Visible)
				{
					supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Cash.ToString();
				}
				else if (rdoCash.Checked)
				{
					supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Cash.ToString();
				}
				else
				{
					supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Credit.ToString();
				}
				supplierInvoice.due_date = supplierInvoice.invoice_date;
				supplierInvoice.bill_no = string.Empty;
				supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice.bill_date = supplierInvoice.invoice_date;
				supplierInvoice.adjustment_amount = 0.0;
				supplierInvoice.po_id = 0;
				supplierInvoice.sales_tax = 0.0;
				supplierInvoice.GRN_Comment = "GTN" + Conversions.ToString(supplierInvoice.batch_no);
				supplierInvoice.LoadingExp = 0.0;
				supplierInvoice.FreightExp = 0.0;
				supplierInvoice.OtherExp = 0.0;
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				supplierInvoice.IsProduction = true;
				bool flag = new GoodsTransferToDepartmentDAL().UpdateWoMaterialQty(workorderid);
				DataTable wOProfit = new GoodsTransferToDepartmentDAL().GetWOProfit(workorderid);
				object left = new WorkOrderDAL().GetWOOpetationCost(workorderid) + new WorkOrderDAL().GetWOMaterialCost(workorderid) + new WorkOrderDAL().GetWOOverHeadCost(workorderid) + new WorkOrderDAL().GetWOAdditionalCost(workorderid);
				string text = wOProfit.Rows[0][0].ToString();
				int num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(wOProfit.Rows[0][1])));
				int num2 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(wOProfit.Rows[0][2])));
				decimal num3 = 0m;
				double num4 = 0.0;
				DataTable dataTable2 = (DataTable)grdGoodToTransfer.DataSource;
				double num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(left, num2));
				int num6 = dataTable2.Rows.Count - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num9 = num6;
					if (num8 > num9)
					{
						break;
					}
					double num10 = new GoodsTransferToDepartmentDAL().GetProductPrice((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num7][0]))));
					double num11 = new GoodsTransferToDepartmentDAL().GetProductCost((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num7][0]))), workorderid);
					switch (text)
					{
					case "Value":
						num11 = Math.Round(num11 + (double)num, global::Utility.Utility.gintAmountRound);
						break;
					case "Percentage":
						num11 = Math.Round(num11 + num5 * (double)num / 100.0, global::Utility.Utility.gintAmountRound);
						break;
					case "Sale Price":
						num10 = Convert.ToDouble(Math.Round(new decimal(num), 0));
						break;
					}
					double num12 = num11 * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num7][8]));
					num4 += num12;
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = mobjModelGRN.invoice_date;
					supplierInvoice.ProInv.shop_id = Conversions.ToInteger(cboWareHouse.SelectedValue);
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable2.Rows[num7][0]));
					if (Conversion.Val(dataTable.Rows[0][2].ToString()) > 0.0)
					{
						supplierInvoice.ProInv.Purchase_qty = Conversion.Val(dataTable2.Rows[num7][8].ToString()) / Conversion.Val(dataTable.Rows[0][2].ToString());
						supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable2.Rows[num7][8].ToString());
					}
					else
					{
						supplierInvoice.ProInv.Purchase_qty = Conversion.Val(dataTable2.Rows[num7][8].ToString());
						supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable2.Rows[num7][8].ToString());
					}
					supplierInvoice.ProInv.comments = string.Empty;
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					decimal num13 = 0m;
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][3])) > 0.0)
					{
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][4])) == 1.0)
						{
							num13 = new decimal(num10 - num10 / (1.0 + Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[0][3], 100))));
							num3 = new decimal(Convert.ToDouble(num3) + Convert.ToDouble(num13) * supplierInvoice.ProInv.transfer_quantity);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][4], 0, TextCompare: false))
						{
							num13 = new decimal(num11 * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][3])) / 100.0);
							num3 = new decimal(Convert.ToDouble(num3) + Convert.ToDouble(num13) * supplierInvoice.ProInv.transfer_quantity);
						}
					}
					if (Conversion.Val(dataTable.Rows[0][2].ToString()) > 0.0)
					{
						supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(num11 * Conversion.Val(dataTable.Rows[0][2].ToString()), global::Utility.Utility.gintAmountRound);
					}
					else
					{
						supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(num11, global::Utility.Utility.gintAmountRound);
					}
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(num11 + Convert.ToDouble(num13), global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice.ProInv.Sale_Tax_Amount = Conversions.ToDouble(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])) > 0.0, Convert.ToDouble(num13) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])), num13));
					supplierInvoice.ProInv.product_ref_no = Conversions.ToString(0);
					supplierInvoice.ProInv.Product_distcount = 0.0;
					supplierInvoice.ProInv.Product_Sampling = 0.0;
					supplierInvoice.ProInv.Product_scheme = 0.0;
					supplierInvoice.ProInv.Purchase_Unit = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][1])));
					supplierInvoice.ProInv.Purchase_factor = Conversions.ToDouble(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])) > 0.0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])), 1));
					supplierInvoice.ProInv.Sale_Tax = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][3]));
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][4])) == 1.0)
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
					}
					else
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					}
					supplierInvoice.ProInv.price = num10;
					supplierInvoice.ProInv.N_Rate = num11;
					supplierInvoice.ProInv.pro_Weight = 0;
					supplierInvoice.ProInv.RowState = "New";
					supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])))));
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num7++;
				}
				supplierInvoice.invoice_amount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num4, Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])) > 0.0, Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])), 1)), num3));
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				supplierInvoice.User = ModUtlVariables.gObjUserInfo;
				supplierInvoice.ActivityLog.ShopID = Conversions.ToInteger(cboWareHouse.SelectedValue);
				supplierInvoice.ActivityLog.ScreenTitle = Text;
				supplierInvoice.ActivityLog.LogGroup = "Purchase";
				supplierInvoice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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

	private void UserDepartmentRights()
	{
		try
		{
			DataTable all = new UserRightsDAL().GetAll(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID, ModUtlVariables.gObjUserInfo.UserID);
			all.Columns[2].ColumnName = "DeptID";
			all.AcceptChanges();
			DataRow[] array = all.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DeptID = ", cboFromDept.SelectedValue), " ")));
			if (array == null)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ReceiveGridSetting()
	{
		try
		{
			if (grdGoodToTransfer.RowCount > 0)
			{
				grdGoodToTransfer.RootTable.Columns[7].Visible = false;
				grdGoodToTransfer.RootTable.Columns[8].Caption = "Quantity To Receive";
				grdGoodToTransfer.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdGoodToTransfer.RootTable.Columns[6].Visible = false;
				grdGoodToTransfer.RootTable.Columns[9].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillGridCombo()
	{
		try
		{
			DataTable all = new WastageTypeDAL().GetAll();
			DataRow dataRow = all.NewRow();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "");
			grdWastageDetails.RootTable.Columns[7].HasValueList = true;
			grdWastageDetails.RootTable.Columns[7].ValueList.PopulateValueList(filterDataFromDataTable, "WastageType ID", "Wastage Type");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool isCompleteDispatch(DataTable dtGrid, DataTable dtWastage)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = dtGrid.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					num = GetToalQty(num3, dtGrid, dtWastage);
					if (!((double)num >= Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[num3][6]))))
					{
						return false;
					}
					num3++;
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

	private int GetToalQty(int index, DataTable dtGrid, DataTable dtWastage)
	{
		try
		{
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[index][7]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[index][7]))));
			int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[index][8]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dtGrid.Rows[index][8]))));
			int num3 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(dtWastage.Rows[index][5]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dtWastage.Rows[index][5]))));
			int num4 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(dtWastage.Rows[index][6]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(dtWastage.Rows[index][6]))));
			return checked(num + num2 + num3 + num4);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool isSeqLastDept(int DeptId, string Mode = "")
	{
		try
		{
			if (cboWorkOrder.SelectedIndex > 0)
			{
				int seqNo = new GoodsTransferToDepartmentDAL().GetSeqNo(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue));
				int maxSeqNo = new GoodsTransferToDepartmentDAL().GetMaxSeqNo(Conversions.ToInteger(cboWorkOrder.SelectedValue));
				if ((seqNo == maxSeqNo && maxSeqNo != 0) ? true : false)
				{
					return true;
				}
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0)
			{
				int seqNo = new GoodsTransferToDepartmentDAL().GetSeqNo(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), Conversions.ToInteger(cboFromDept.SelectedValue));
				int maxSeqNo = new GoodsTransferToDepartmentDAL().GetMaxSeqNo(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)));
				if ((seqNo == maxSeqNo && maxSeqNo != 0) ? true : false)
				{
					return true;
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	private void ShowDetail()
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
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
			txtRefNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
			txtTransferNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, grdAllRecords.GetValue(1).ToString()));
			string left = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), "", grdAllRecords.GetValue(14).ToString()));
			isDispatch = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Receive", TextCompare: false) == 0)
			{
				rdoReceive.Checked = true;
			}
			else
			{
				rdoDispatch.Checked = true;
			}
			cboFromDept.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(10).ToString()))));
			cboWorkOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
			cboWorkOrder.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(3).ToString()))));
			txtProduct.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
			txtToDept.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), "", grdAllRecords.GetValue(13).ToString()));
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(19).ToString()), "", grdAllRecords.GetValue(19).ToString()));
			dtpTransferDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), "", grdAllRecords.GetValue(9).ToString()));
			GRNID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(16).ToString()))));
			WareHouseID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(17).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(17).ToString()))));
			isBpair = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))));
			if (WareHouseID > 0)
			{
				cboWareHouse.SelectedValue = WareHouseID;
				cboWareHouse.Visible = true;
				chkBPair.Visible = true;
				chkBPair.Enabled = false;
				cmbSuppliers.Visible = true;
				lblSuppliers.Visible = true;
				cmbSuppliers.SelectedValue = new GoodsTransferToDepartmentDAL().GetSupplierId(GRNID, WareHouseID);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowPaymentModeonGTN").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grpPaymentMode.Visible = true;
				}
			}
			chkBPair.Checked = isBpair;
			DataTable dispatchDetails = new GoodsTransferToDepartmentDAL().GetDispatchDetails(intPkId, Conversions.ToInteger(cboFromDept.SelectedValue));
			grdGoodToTransfer.DataSource = dispatchDetails;
			grdGoodToTransfer.RetrieveStructure();
			if (grdGoodToTransfer.RecordCount > 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Receive", TextCompare: false) == 0)
			{
				ReceiveGridSetting();
				btnUpdate.Enabled = false;
				cboWareHouse.Visible = false;
				cboGtn.Enabled = false;
				lblGTNStatus.Text = "Status : " + cboFromDept.Text + " to " + txtToDept.Text + "\t (Receive)";
				return;
			}
			dispatchDetails = null;
			dispatchDetails = new GoodsTransferToDepartmentDAL().GetWastageDetails(intPkId, Conversions.ToInteger(cboFromDept.SelectedValue));
			grdWastageDetails.DataSource = dispatchDetails;
			grdWastageDetails.RetrieveStructure();
			if (!isSeqLastDept(Conversions.ToInteger(cboFromDept.SelectedValue), global::Utility.Utility.EnumDataMode.Edit.ToString()))
			{
				chkBPair.Visible = false;
				cboWareHouse.Visible = false;
				cmbSuppliers.Visible = false;
				lblSuppliers.Visible = false;
				grpPaymentMode.Visible = false;
			}
			lblGTNStatus.Text = "Status : " + cboFromDept.Text + " to " + txtToDept.Text + "\t (Dispatch)";
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillComboWorkOrder()
	{
		try
		{
			if (cboFromDept.SelectedIndex > 0)
			{
				cboWorkOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
				DataTable dataTable = new DataTable();
				dataTable = ((!rdoDispatch.Checked) ? new GoodsTransferToDepartmentDAL().GetWONo(Conversions.ToInteger(cboFromDept.SelectedValue), "Receive") : new GoodsTransferToDepartmentDAL().GetWONo(Conversions.ToInteger(cboFromDept.SelectedValue), rdoDispatch.Text));
				DataRow dataRow = dataTable.NewRow();
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboWorkOrder.Text.Trim(), "", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboWorkOrder.Text.Trim(), ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0) && 0 == 0)
				{
					dataRow["WorkOrderId"] = 0;
					dataRow["WO No"] = ModUtlVariables.gstrComboZeroIndexString;
					dataTable.Rows.InsertAt(dataRow, 0);
					dataTable.AcceptChanges();
					cboWorkOrder.DataSource = dataTable;
					cboWorkOrder.DisplayMember = "WO No";
					cboWorkOrder.ValueMember = "WorkOrderId";
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelDetail(ref GoodsTransferToDepartment mObjModel, DataTable dtSet, DataTable dtWastage)
	{
		checked
		{
			try
			{
				GoodsTransferToDepartment goodsTransferToDepartment = mObjModel;
				foreach (DataRow row in dtSet.Rows)
				{
					goodsTransferToDepartment.GTDetail = new GoodsTransferToDepartmentDetails();
					goodsTransferToDepartment.GTDetail.GTNId = goodsTransferToDepartment.GTNId;
					goodsTransferToDepartment.GTDetail.ProductItemId = Conversions.ToInteger(row[0]);
					goodsTransferToDepartment.GTDetail.ColorId = Conversions.ToInteger(row[2]);
					goodsTransferToDepartment.GTDetail.SizeId = Conversions.ToInteger(row[4]);
					goodsTransferToDepartment.GTDetail.ColorQty = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[6])));
					goodsTransferToDepartment.GTDetail.AlreadyTransferQty = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[7])));
					goodsTransferToDepartment.GTDetail.QtyToTransfer = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(row[8]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row[8]))));
					goodsTransferToDepartment.GTDetailList.Add(goodsTransferToDepartment.GTDetail);
				}
				goodsTransferToDepartment = null;
				GoodsTransferToDepartment goodsTransferToDepartment2 = mObjModel;
				foreach (DataRow row2 in dtWastage.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row2[6], 0, TextCompare: false))
					{
						goodsTransferToDepartment2.GWDetail = new GoodsWastageDetails();
						goodsTransferToDepartment2.GWDetail.GTNId = goodsTransferToDepartment2.GTNId;
						goodsTransferToDepartment2.GWDetail.ProductItemId = Conversions.ToInteger(row2[0]);
						goodsTransferToDepartment2.GWDetail.ColorId = Conversions.ToInteger(row2[1]);
						goodsTransferToDepartment2.GWDetail.SizeId = Conversions.ToInteger(row2[3]);
						goodsTransferToDepartment2.GWDetail.AlreadyWastedQty = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row2[5])));
						goodsTransferToDepartment2.GWDetail.WastageQty = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(row2[6]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row2[6]))));
						goodsTransferToDepartment2.GWDetail.WastageTypeId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row2[7])));
						goodsTransferToDepartment2.GWDetail.WastageReason = Conversions.ToString(row2[8]);
						goodsTransferToDepartment2.GWDetailList.Add(goodsTransferToDepartment2.GWDetail);
						goodsTransferToDepartment2.HasWastage = true;
					}
				}
				goodsTransferToDepartment2 = null;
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

	private void GetToDepartment()
	{
		try
		{
			DataTable dataTable = new DataTable();
			if ((cboWorkOrder.SelectedIndex > 0 && cboFromDept.SelectedIndex > 0) ? true : false)
			{
				dataTable = new GoodsTransferToDepartmentDAL().GetSeqNextDepartment(Conversions.ToInteger(cboFromDept.SelectedValue), Conversions.ToInteger(cboWorkOrder.SelectedValue));
				if (dataTable.Rows.Count > 0)
				{
					txtToDept.Text = dataTable.Rows[0]["DeptName"].ToString();
					txtToDept.Tag = dataTable.Rows[0]["DeptId"].ToString();
					cboFromDept.Tag = dataTable.Rows[0]["CurrentSeq"].ToString();
					lblGTNStatus.Text = "Status : " + cboFromDept.Text + " to " + txtToDept.Text;
				}
				else if (!isSeqLastDept(Conversions.ToInteger(cboFromDept.SelectedValue)))
				{
					grdWastageDetails.ClearStructure();
					grdGoodToTransfer.ClearStructure();
					throw new Exception("Work order's sequence in not defined");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GoodsToTransferDispatch(string Mode = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				grdGoodToTransfer.DataSource = null;
				grdWastageDetails.DataSource = null;
				if (!((cboWorkOrder.SelectedIndex > 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0)))
				{
					return;
				}
				if (cboWorkOrder.SelectedIndex > 0)
				{
					dataTable = new GoodsTransferToDepartmentDAL().GetGoodsToTransferDispatch(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue), chkBPair.Checked);
					dataTable2 = new GoodsTransferToDepartmentDAL().GetGoodsWastage(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue));
				}
				else
				{
					dataTable = new GoodsTransferToDepartmentDAL().GetGoodsToTransferDispatch(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), Conversions.ToInteger(cboFromDept.SelectedValue), chkBPair.Checked);
					dataTable2 = new GoodsTransferToDepartmentDAL().GetGoodsWastage(Convert.ToInt32(RuntimeHelpers.GetObjectValue(cboWorkOrder.Tag)), Conversions.ToInteger(cboFromDept.SelectedValue));
				}
				if (dataTable.Rows.Count > 0)
				{
					txtProduct.Text = dataTable.Rows[0][1].ToString();
				}
				if (dataTable.Rows.Count == dataTable2.Rows.Count)
				{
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
						dataTable.Rows[num2][8] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num2][6], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[num2][7], dataTable2.Rows[num2][5]));
						num2++;
					}
				}
				dataTable.AcceptChanges();
				grdGoodToTransfer.DataSource = dataTable;
				grdGoodToTransfer.RetrieveStructure();
				dataTable2 = new GoodsTransferToDepartmentDAL().GetGoodsWastage(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue));
				grdWastageDetails.DataSource = dataTable2;
				grdWastageDetails.RetrieveStructure();
				FillGridCombo();
				if (chkBPair.Visible)
				{
				}
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void GoodsToReceive()
	{
		try
		{
			grdWastageDetails.DataSource = null;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboWorkOrder.ValueMember, "", TextCompare: false) != 0)
			{
				DataTable goodsToReceive = new GoodsTransferToDepartmentDAL().GetGoodsToReceive(Conversions.ToInteger(cboGtn.SelectedValue));
				grdGoodToTransfer.DataSource = null;
				grdGoodToTransfer.DataSource = goodsToReceive;
				grdGoodToTransfer.RetrieveStructure();
				ApplyGridSettings();
				if (grdGoodToTransfer.RowCount > 0)
				{
					grdGoodToTransfer.RootTable.Columns[6].Visible = false;
					grdGoodToTransfer.RootTable.Columns[7].Visible = false;
					grdGoodToTransfer.RootTable.Columns[9].Visible = false;
					grdGoodToTransfer.RootTable.Columns[3].EditType = EditType.NoEdit;
					grdGoodToTransfer.RootTable.Columns[5].EditType = EditType.NoEdit;
					grdGoodToTransfer.RootTable.Columns[8].EditType = EditType.NoEdit;
				}
				txtToDept.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ReceiveGTN()
	{
		try
		{
			if ((cboWorkOrder.SelectedIndex > 0 && cboFromDept.SelectedIndex > 0) ? true : false)
			{
				DataTable receiveGTN = new GoodsTransferToDepartmentDAL().GetReceiveGTN(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue));
				txtProduct.Text = receiveGTN.Rows[0]["Product"].ToString();
				DataRow dataRow = receiveGTN.NewRow();
				dataRow["GTNId"] = 0;
				dataRow["GTN No"] = ModUtlVariables.gstrComboZeroIndexString;
				receiveGTN.Rows.InsertAt(dataRow, 0);
				receiveGTN.AcceptChanges();
				cboGtn.DataSource = receiveGTN;
				cboGtn.ValueMember = "GTNID";
				cboGtn.DisplayMember = "GTN No";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetFilteredData()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Getting Records");
			grdAllRecords.DataSource = new GoodsTransferToDepartmentDAL().GetAll(" Where G.TransferDate Between '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpTo.Value.Date.AddDays(1.0), "yyyy-MM-dd") + "' ");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void frmGoodsTransferToDept_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			ReSetControls();
			lblGTNStatus.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdoDispatch_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			FillComboWorkOrder();
			cboGtn.Enabled = !rdoDispatch.Checked;
			if (!cboGtn.Enabled)
			{
				cboGtn.DataSource = null;
			}
			if (rdoReceive.Checked)
			{
				grdWastageDetails.ClearStructure();
				lblGoodsTo.Text = "Goods to Receive";
			}
			else
			{
				lblGoodsTo.Text = "Goods to Dispatch";
			}
			grdWastageDetails.ClearStructure();
			grdGoodToTransfer.ClearStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboFromDept_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillComboWorkOrder();
			GetToDepartment();
			cboWareHouse.Visible = false;
			cmbSuppliers.Visible = false;
			lblSuppliers.Visible = false;
			chkBPair.Visible = false;
			chkBPair.Checked = false;
			txtToDept.Visible = true;
			grpPaymentMode.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboWorkOrder_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboWorkOrder.SelectedIndex > 0)
			{
				int seqNo = new GoodsTransferToDepartmentDAL().GetSeqNo(Conversions.ToInteger(cboWorkOrder.SelectedValue), Conversions.ToInteger(cboFromDept.SelectedValue));
				if (isSeqLastDept(Conversions.ToInteger(cboFromDept.SelectedValue)))
				{
					if (rdoDispatch.Checked)
					{
						chkBPair.Visible = true;
						chkBPair.Enabled = true;
						cboWareHouse.Visible = true;
						cmbSuppliers.Visible = true;
						lblSuppliers.Visible = true;
						txtToDept.Visible = false;
						cboWareHouse.SelectedValue = Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ConfiguredWarehouse"));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("WarehouseLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0)
						{
							cboWareHouse.Enabled = false;
						}
						else
						{
							cboWareHouse.Enabled = true;
						}
						cmbSuppliers.SelectedValue = Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ConfiguredSupplier"));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("SupplierLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0)
						{
							cmbSuppliers.Enabled = false;
						}
						else
						{
							cmbSuppliers.Enabled = true;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowPaymentModeonGTN").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							grpPaymentMode.Visible = true;
						}
					}
					else
					{
						chkBPair.Visible = false;
						chkBPair.Checked = false;
						cboWareHouse.Visible = false;
						cmbSuppliers.Visible = false;
						lblSuppliers.Visible = false;
						txtToDept.Visible = true;
						grpPaymentMode.Visible = false;
					}
				}
				else if (seqNo == 1)
				{
					rdoReceive.Enabled = false;
					rdoReceive.Checked = false;
					chkBPair.Visible = false;
					chkBPair.Checked = false;
					cboWareHouse.Visible = false;
					cmbSuppliers.Visible = false;
					txtToDept.Visible = true;
				}
				else
				{
					chkBPair.Visible = false;
					cboWareHouse.Visible = false;
					cmbSuppliers.Visible = false;
					lblSuppliers.Visible = false;
					txtToDept.Visible = true;
				}
			}
			else if (cboWorkOrder.SelectedIndex == 0)
			{
				rdoDispatch.Enabled = true;
				rdoReceive.Enabled = true;
			}
			if (rdoDispatch.Checked)
			{
				GetToDepartment();
				GoodsToTransferDispatch();
			}
			else
			{
				ReceiveGTN();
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

	private void btnNew_Click(object sender, EventArgs e)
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
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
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
					if (grdAllRecords.Row >= 0)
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

	private void frmGoodsTransferToDept_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update1();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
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
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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
	}

	private void grdGoodToTransfer_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 8 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdGoodToTransfer.GetValue(8))))
			{
				grdGoodToTransfer.SetValue(8, 0);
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

	private void grdGoodToTransfer_Enter(object sender, EventArgs e)
	{
		try
		{
			UiCtrlGridBar.MyGrid = grdGoodToTransfer;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWastageDetails_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 6 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdWastageDetails.GetValue(6))))
			{
				grdWastageDetails.SetValue(6, 0);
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

	private void grdWastageDetails_Enter(object sender, EventArgs e)
	{
		try
		{
			UiCtrlGridBar.MyGrid = grdWastageDetails;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdGoodToTransfer_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdWastageDetails.AllowDelete = InheritableBoolean.True;
			grdWastageDetails.Row = grdGoodToTransfer.CurrentRow.RowIndex;
			grdGoodToTransfer.AllowDelete = InheritableBoolean.True;
			grdGoodToTransfer.Delete();
			grdWastageDetails.CurrentRow.Delete();
			ApplyGridSettings();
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
			TabGT.SelectedIndex = 0;
			ShowDetail();
			if (cboFromDept.SelectedValue == null)
			{
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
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

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabGT.SelectedIndex = 0;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				grdGoodToTransfer.DataSource = null;
				grdWastageDetails.DataSource = null;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				return;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			if (TabGT.SelectedIndex != 0)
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

	private void cboGtn_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboGtn.SelectedIndex > 0)
			{
				GoodsToReceive();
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

	private void dtpFrom_ValueChanged(object sender, EventArgs e)
	{
	}

	private void dtpTo_ValueChanged(object sender, EventArgs e)
	{
	}

	private void chkBPair_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GoodsToTransferDispatch(global::Utility.Utility.EnumDataMode.Edit.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabGT_Click(object sender, EventArgs e)
	{
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Production\\rptGTN.rpt");
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@GTNId", intPkId);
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

	private void TabGT_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		GetFilteredData();
	}
}
