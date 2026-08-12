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
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMaterialReturn : Form, IGeneral
{
	public enum EnumGrdMaterials
	{
		DeptId,
		deptName,
		MaterialId,
		MaterialName,
		ColorId,
		colorName,
		IssuedQty,
		ReturnQty,
		UOM,
		Rate,
		TotalReturnCost,
		Delete
	}

	public enum EnumGrdRecords
	{
		ReturnId,
		ReturnNo,
		RefNo,
		WorkOrderId,
		WorkOrderNo,
		shopId,
		shop,
		GRNID,
		ProductId,
		ProductName,
		Color,
		DeptUserId,
		DeptUserName,
		ReturnDate,
		Comments,
		TotalReturnCost,
		EnteredUserId,
		EnteredDate,
		EditedUserId,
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

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TbPgMaterialReturn")]
	private TabPage _TbPgMaterialReturn;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdMaterials")]
	private GridEX _grdMaterials;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("dtpIssueDate")]
	private GroupBox _dtpIssueDate;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtReturnNo")]
	private TextBox _txtReturnNo;

	[AccessedThroughProperty("txtRefno")]
	private TextBox _txtRefno;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbWorkOrder")]
	private ComboBox _cmbWorkOrder;

	[AccessedThroughProperty("lblIssueNo")]
	private Label _lblIssueNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TbPgRecords")]
	private TabPage _TbPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grdMaterialRecords")]
	private GridEX _grdMaterialRecords;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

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

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("dtpIssue")]
	private DateTimePicker _dtpIssue;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("chkAllUsers")]
	private CheckBox _chkAllUsers;

	[AccessedThroughProperty("cmbUsers")]
	private ComboBox _cmbUsers;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("cmbRawMaterials")]
	private ComboBox _cmbRawMaterials;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[AccessedThroughProperty("UiListControl1")]
	private uiListControl _UiListControl1;

	[AccessedThroughProperty("cmbWH")]
	private ComboBox _cmbWH;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbColor")]
	private ComboBox _cmbColor;

	[AccessedThroughProperty("ChkPrintCost")]
	private CheckBox _ChkPrintCost;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnPrint")]
	private ToolStripSplitButton _btnPrint;

	[AccessedThroughProperty("btnMaterialReturnReport")]
	private ToolStripMenuItem _btnMaterialReturnReport;

	[AccessedThroughProperty("btnMaterialReturnReportDetail")]
	private ToolStripMenuItem _btnMaterialReturnReportDetail;

	private NameValueCollection mobjControlList;

	private MaterialReturn mobjModel;

	private SupplierInvoice mobjModelGRN;

	private int GRNID;

	private int intPkId;

	private int shopID;

	private int invoiceID;

	private int seq;

	private string shopName;

	private int intQtyRound;

	private int intValueRound;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabControl1_Selecting;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TbPgMaterialReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPgMaterialReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPgMaterialReturn = value;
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

	internal virtual GridEX grdMaterials
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMaterials;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdMaterials_UpdatingCell;
			ColumnActionEventHandler value3 = grdMaterials_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdMaterials_CellUpdated;
			if (_grdMaterials != null)
			{
				_grdMaterials.UpdatingCell -= value2;
				_grdMaterials.ColumnButtonClick -= value3;
				_grdMaterials.CellUpdated -= value4;
			}
			_grdMaterials = value;
			if (_grdMaterials != null)
			{
				_grdMaterials.UpdatingCell += value2;
				_grdMaterials.ColumnButtonClick += value3;
				_grdMaterials.CellUpdated += value4;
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

	internal virtual GroupBox dtpIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIssueDate = value;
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

	internal virtual TextBox txtReturnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReturnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReturnNo = value;
		}
	}

	internal virtual TextBox txtRefno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefno = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual ComboBox cmbWorkOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWorkOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbWorkOrder_SelectedIndexChanged;
			if (_cmbWorkOrder != null)
			{
				_cmbWorkOrder.SelectedIndexChanged -= value2;
			}
			_cmbWorkOrder = value;
			if (_cmbWorkOrder != null)
			{
				_cmbWorkOrder.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblIssueNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssueNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssueNo = value;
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

	internal virtual TabPage TbPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPgRecords = value;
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

	internal virtual GridEX grdMaterialRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMaterialRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdMaterialRecords_DoubleClick;
			EventHandler value3 = grdMaterialRecords_SelectionChanged;
			if (_grdMaterialRecords != null)
			{
				_grdMaterialRecords.DoubleClick -= value2;
				_grdMaterialRecords.SelectionChanged -= value3;
			}
			_grdMaterialRecords = value;
			if (_grdMaterialRecords != null)
			{
				_grdMaterialRecords.DoubleClick += value2;
				_grdMaterialRecords.SelectionChanged += value3;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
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

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual DateTimePicker dtpIssue
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpIssue = value;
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

	internal virtual CheckBox chkAllUsers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllUsers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllUsers_CheckedChanged;
			if (_chkAllUsers != null)
			{
				_chkAllUsers.CheckedChanged -= value2;
			}
			_chkAllUsers = value;
			if (_chkAllUsers != null)
			{
				_chkAllUsers.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbUsers
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbUsers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbUsers = value;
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

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual ComboBox cmbRawMaterials
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRawMaterials;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbRawMaterials_SelectedIndexChanged;
			if (_cmbRawMaterials != null)
			{
				_cmbRawMaterials.SelectedIndexChanged -= value2;
			}
			_cmbRawMaterials = value;
			if (_cmbRawMaterials != null)
			{
				_cmbRawMaterials.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual ComboBox cmbDepartment
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDepartment_SelectedIndexChanged;
			if (_cmbDepartment != null)
			{
				_cmbDepartment.SelectedIndexChanged -= value2;
			}
			_cmbDepartment = value;
			if (_cmbDepartment != null)
			{
				_cmbDepartment.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual uiListControl UiListControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = UiListControl1_SelectedIndexChaned;
			if (_UiListControl1 != null)
			{
				_UiListControl1.SelectedIndexChaned -= obj;
			}
			_UiListControl1 = value;
			if (_UiListControl1 != null)
			{
				_UiListControl1.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual ComboBox cmbWH
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWH = value;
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

	internal virtual ComboBox cmbColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbColor = value;
		}
	}

	internal virtual CheckBox ChkPrintCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkPrintCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkPrintCost = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnPrint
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
			_btnPrint = value;
		}
	}

	internal virtual ToolStripMenuItem btnMaterialReturnReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMaterialReturnReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnMaterialReturnReport != null)
			{
				_btnMaterialReturnReport.Click -= value2;
			}
			_btnMaterialReturnReport = value;
			if (_btnMaterialReturnReport != null)
			{
				_btnMaterialReturnReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMaterialReturnReportDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMaterialReturnReportDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialReturnReportDetail_Click;
			if (_btnMaterialReturnReportDetail != null)
			{
				_btnMaterialReturnReportDetail.Click -= value2;
			}
			_btnMaterialReturnReportDetail = value;
			if (_btnMaterialReturnReportDetail != null)
			{
				_btnMaterialReturnReportDetail.Click += value2;
			}
		}
	}

	public frmMaterialReturn()
	{
		base.KeyDown += frmMaterialReturn_KeyDown;
		base.Load += frmMaterialReturn_Load;
		__ENCAddToList(this);
		mobjControlList = new NameValueCollection();
		GRNID = 0;
		shopID = 0;
		invoiceID = 0;
		seq = 0;
		shopName = string.Empty;
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TbPgMaterialReturn = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdMaterials = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.dtpIssueDate = new System.Windows.Forms.GroupBox();
		this.cmbWH = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.UiListControl1 = new Candela.uiListControl();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbColor = new System.Windows.Forms.ComboBox();
		this.cmbRawMaterials = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label31 = new System.Windows.Forms.Label();
		this.cmbDepartment = new System.Windows.Forms.ComboBox();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.dtpIssue = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.chkAllUsers = new System.Windows.Forms.CheckBox();
		this.cmbUsers = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtReturnNo = new System.Windows.Forms.TextBox();
		this.txtRefno = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbWorkOrder = new System.Windows.Forms.ComboBox();
		this.lblIssueNo = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TbPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grdMaterialRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnPrint = new System.Windows.Forms.ToolStripSplitButton();
		this.btnMaterialReturnReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMaterialReturnReportDetail = new System.Windows.Forms.ToolStripMenuItem();
		this.ChkPrintCost = new System.Windows.Forms.CheckBox();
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
		this.TabControl1.SuspendLayout();
		this.TbPgMaterialReturn.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMaterials).BeginInit();
		this.dtpIssueDate.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.TbPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMaterialRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TbPgMaterialReturn);
		this.TabControl1.Controls.Add(this.TbPgRecords);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(4, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1019, 550);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TbPgMaterialReturn.Controls.Add(this.GroupBox3);
		this.TbPgMaterialReturn.Controls.Add(this.dtpIssueDate);
		System.Windows.Forms.TabPage tbPgMaterialReturn = this.TbPgMaterialReturn;
		location = new System.Drawing.Point(4, 22);
		tbPgMaterialReturn.Location = location;
		this.TbPgMaterialReturn.Name = "TbPgMaterialReturn";
		System.Windows.Forms.TabPage tbPgMaterialReturn2 = this.TbPgMaterialReturn;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tbPgMaterialReturn2.Padding = padding;
		System.Windows.Forms.TabPage tbPgMaterialReturn3 = this.TbPgMaterialReturn;
		size = new System.Drawing.Size(1011, 524);
		tbPgMaterialReturn3.Size = size;
		this.TbPgMaterialReturn.TabIndex = 0;
		this.TbPgMaterialReturn.Text = "Material Return";
		this.TbPgMaterialReturn.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grdMaterials);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 181);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1002, 337);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 14;
		this.GroupBox3.TabStop = false;
		this.grdMaterials.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdMaterials.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMaterials.EmptyRows = true;
		this.grdMaterials.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMaterials.GroupByBoxVisible = false;
		this.grdMaterials.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdMaterials;
		location = new System.Drawing.Point(8, 61);
		gridEX.Location = location;
		this.grdMaterials.Name = "grdMaterials";
		this.grdMaterials.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdMaterials;
		size = new System.Drawing.Size(916, 278);
		gridEX2.Size = size;
		this.grdMaterials.TabIndex = 4;
		this.grdMaterials.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMaterials.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(14, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdMaterials;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(985, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.dtpIssueDate.Controls.Add(this.cmbWH);
		this.dtpIssueDate.Controls.Add(this.Label5);
		this.dtpIssueDate.Controls.Add(this.UiListControl1);
		this.dtpIssueDate.Controls.Add(this.GroupBox14);
		this.dtpIssueDate.Controls.Add(this.txtProduct);
		this.dtpIssueDate.Controls.Add(this.dtpIssue);
		this.dtpIssueDate.Controls.Add(this.Label2);
		this.dtpIssueDate.Controls.Add(this.chkAllUsers);
		this.dtpIssueDate.Controls.Add(this.cmbUsers);
		this.dtpIssueDate.Controls.Add(this.Label3);
		this.dtpIssueDate.Controls.Add(this.lblName);
		this.dtpIssueDate.Controls.Add(this.lblComments);
		this.dtpIssueDate.Controls.Add(this.txtComments);
		this.dtpIssueDate.Controls.Add(this.txtReturnNo);
		this.dtpIssueDate.Controls.Add(this.txtRefno);
		this.dtpIssueDate.Controls.Add(this.Label6);
		this.dtpIssueDate.Controls.Add(this.Label4);
		this.dtpIssueDate.Controls.Add(this.cmbWorkOrder);
		this.dtpIssueDate.Controls.Add(this.lblIssueNo);
		this.dtpIssueDate.Controls.Add(this.Label1);
		this.dtpIssueDate.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.dtpIssueDate;
		location = new System.Drawing.Point(3, 0);
		groupBox3.Location = location;
		this.dtpIssueDate.Name = "dtpIssueDate";
		System.Windows.Forms.GroupBox groupBox4 = this.dtpIssueDate;
		size = new System.Drawing.Size(1002, 175);
		groupBox4.Size = size;
		this.dtpIssueDate.TabIndex = 12;
		this.dtpIssueDate.TabStop = false;
		this.cmbWH.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbWH;
		location = new System.Drawing.Point(532, 39);
		comboBox.Location = location;
		this.cmbWH.Name = "cmbWH";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbWH;
		size = new System.Drawing.Size(124, 21);
		comboBox2.Size = size;
		this.cmbWH.TabIndex = 79;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(443, 45);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(62, 15);
		label2.Size = size;
		this.Label5.TabIndex = 78;
		this.Label5.Text = "Warehouse";
		this.UiListControl1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl1.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl1.disableWhenChecked = false;
		this.UiListControl1.HeadingLabelName = null;
		this.UiListControl1.HeadingText = null;
		Candela.uiListControl uiListControl2 = this.UiListControl1;
		location = new System.Drawing.Point(275, 31);
		uiListControl2.Location = location;
		this.UiListControl1.Name = "UiListControl1";
		this.UiListControl1.ShopOwnerID = null;
		this.UiListControl1.ShowAddNewButton = false;
		this.UiListControl1.ShowFilterButton = true;
		this.UiListControl1.ShowInverse = true;
		this.UiListControl1.ShowMagnifierButton = false;
		this.UiListControl1.ShowNoCheck = false;
		this.UiListControl1.ShowResetAllButton = false;
		this.UiListControl1.ShowSelectall = true;
		Candela.uiListControl uiListControl3 = this.UiListControl1;
		size = new System.Drawing.Size(144, 138);
		uiListControl3.Size = size;
		this.UiListControl1.TabIndex = 77;
		this.UiListControl1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox14.Controls.Add(this.Label7);
		this.GroupBox14.Controls.Add(this.cmbColor);
		this.GroupBox14.Controls.Add(this.cmbRawMaterials);
		this.GroupBox14.Controls.Add(this.Label30);
		this.GroupBox14.Controls.Add(this.btnAdd);
		this.GroupBox14.Controls.Add(this.Label31);
		this.GroupBox14.Controls.Add(this.cmbDepartment);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox14;
		location = new System.Drawing.Point(425, 64);
		groupBox5.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox14;
		size = new System.Drawing.Size(339, 105);
		groupBox6.Size = size;
		this.GroupBox14.TabIndex = 76;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Add Raw Material";
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(17, 78);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(63, 15);
		label4.Size = size;
		this.Label7.TabIndex = 41;
		this.Label7.Text = "Color";
		this.cmbColor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbColor;
		location = new System.Drawing.Point(106, 75);
		comboBox3.Location = location;
		this.cmbColor.Name = "cmbColor";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbColor;
		size = new System.Drawing.Size(164, 21);
		comboBox4.Size = size;
		this.cmbColor.TabIndex = 42;
		this.cmbRawMaterials.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbRawMaterials;
		location = new System.Drawing.Point(106, 21);
		comboBox5.Location = location;
		this.cmbRawMaterials.Name = "cmbRawMaterials";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbRawMaterials;
		size = new System.Drawing.Size(164, 21);
		comboBox6.Size = size;
		this.cmbRawMaterials.TabIndex = 40;
		System.Windows.Forms.Label label5 = this.Label30;
		location = new System.Drawing.Point(17, 29);
		label5.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label6 = this.Label30;
		size = new System.Drawing.Size(80, 15);
		label6.Size = size;
		this.Label30.TabIndex = 39;
		this.Label30.Text = "Raw Material";
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(281, 74);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(46, 23);
		button2.Size = size;
		this.btnAdd.TabIndex = 31;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label7 = this.Label31;
		location = new System.Drawing.Point(17, 51);
		label7.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label8 = this.Label31;
		size = new System.Drawing.Size(63, 15);
		label8.Size = size;
		this.Label31.TabIndex = 29;
		this.Label31.Text = "Department";
		this.cmbDepartment.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbDepartment;
		location = new System.Drawing.Point(106, 48);
		comboBox7.Location = location;
		this.cmbDepartment.Name = "cmbDepartment";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbDepartment;
		size = new System.Drawing.Size(164, 21);
		comboBox8.Size = size;
		this.cmbDepartment.TabIndex = 30;
		this.txtProduct.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtProduct;
		location = new System.Drawing.Point(98, 102);
		textBox.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtProduct;
		size = new System.Drawing.Size(131, 20);
		textBox2.Size = size;
		this.txtProduct.TabIndex = 75;
		this.dtpIssue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpIssue;
		location = new System.Drawing.Point(97, 134);
		dateTimePicker.Location = location;
		this.dtpIssue.Name = "dtpIssue";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpIssue;
		size = new System.Drawing.Size(132, 20);
		dateTimePicker2.Size = size;
		this.dtpIssue.TabIndex = 61;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(9, 137);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(75, 14);
		label10.Size = size;
		this.Label2.TabIndex = 59;
		this.Label2.Text = "Return Date";
		this.chkAllUsers.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAllUsers;
		location = new System.Drawing.Point(662, 41);
		checkBox.Location = location;
		this.chkAllUsers.Name = "chkAllUsers";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllUsers;
		size = new System.Drawing.Size(67, 17);
		checkBox2.Size = size;
		this.chkAllUsers.TabIndex = 57;
		this.chkAllUsers.Text = "All Users";
		this.chkAllUsers.UseVisualStyleBackColor = true;
		this.chkAllUsers.Visible = false;
		this.cmbUsers.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbUsers;
		location = new System.Drawing.Point(531, 11);
		comboBox9.Location = location;
		this.cmbUsers.Name = "cmbUsers";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbUsers;
		size = new System.Drawing.Size(124, 21);
		comboBox10.Size = size;
		this.cmbUsers.TabIndex = 56;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(442, 17);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(55, 15);
		label12.Size = size;
		this.Label3.TabIndex = 55;
		this.Label3.Text = "User";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(272, 14);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblName.TabIndex = 53;
		this.lblName.Text = "Department";
		System.Windows.Forms.Label label15 = this.lblComments;
		location = new System.Drawing.Point(709, 18);
		label15.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label16 = this.lblComments;
		size = new System.Drawing.Size(67, 16);
		label16.Size = size;
		this.lblComments.TabIndex = 52;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(782, 12);
		textBox3.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(160, 127);
		textBox4.Size = size;
		this.txtComments.TabIndex = 51;
		this.txtReturnNo.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtReturnNo;
		location = new System.Drawing.Point(97, 19);
		textBox5.Location = location;
		this.txtReturnNo.Name = "txtReturnNo";
		this.txtReturnNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtReturnNo;
		size = new System.Drawing.Size(132, 20);
		textBox6.Size = size;
		this.txtReturnNo.TabIndex = 34;
		System.Windows.Forms.TextBox textBox7 = this.txtRefno;
		location = new System.Drawing.Point(98, 45);
		textBox7.Location = location;
		this.txtRefno.Name = "txtRefno";
		System.Windows.Forms.TextBox textBox8 = this.txtRefno;
		size = new System.Drawing.Size(132, 20);
		textBox8.Size = size;
		this.txtRefno.TabIndex = 31;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(14, 47);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.Label6.TabIndex = 30;
		this.Label6.Text = "Ref #";
		System.Windows.Forms.Label label19 = this.Label4;
		location = new System.Drawing.Point(11, 102);
		label19.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label20 = this.Label4;
		size = new System.Drawing.Size(73, 15);
		label20.Size = size;
		this.Label4.TabIndex = 26;
		this.Label4.Text = "Product";
		this.cmbWorkOrder.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbWorkOrder;
		location = new System.Drawing.Point(98, 72);
		comboBox11.Location = location;
		this.cmbWorkOrder.Name = "cmbWorkOrder";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbWorkOrder;
		size = new System.Drawing.Size(132, 21);
		comboBox12.Size = size;
		this.cmbWorkOrder.TabIndex = 20;
		System.Windows.Forms.Label label21 = this.lblIssueNo;
		location = new System.Drawing.Point(14, 22);
		label21.Location = location;
		this.lblIssueNo.Name = "lblIssueNo";
		System.Windows.Forms.Label label22 = this.lblIssueNo;
		size = new System.Drawing.Size(76, 15);
		label22.Size = size;
		this.lblIssueNo.TabIndex = 12;
		this.lblIssueNo.Text = "Return No";
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(7, 75);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Work Order #";
		this.TbPgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tbPgRecords = this.TbPgRecords;
		location = new System.Drawing.Point(4, 22);
		tbPgRecords.Location = location;
		this.TbPgRecords.Name = "TbPgRecords";
		System.Windows.Forms.TabPage tbPgRecords2 = this.TbPgRecords;
		padding = new System.Windows.Forms.Padding(3);
		tbPgRecords2.Padding = padding;
		System.Windows.Forms.TabPage tbPgRecords3 = this.TbPgRecords;
		size = new System.Drawing.Size(1011, 524);
		tbPgRecords3.Size = size;
		this.TbPgRecords.TabIndex = 1;
		this.TbPgRecords.Text = "Records";
		this.TbPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.grdMaterialRecords);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1005, 520);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 5;
		this.GroupBox5.TabStop = false;
		this.grdMaterialRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdMaterialRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMaterialRecords.EmptyRows = true;
		this.grdMaterialRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdMaterialRecords.FrozenColumns = 4;
		this.grdMaterialRecords.GroupByBoxVisible = false;
		this.grdMaterialRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdMaterialRecords;
		location = new System.Drawing.Point(8, 56);
		gridEX3.Location = location;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdMaterialRecords;
		padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX4.Margin = padding;
		this.grdMaterialRecords.Name = "grdMaterialRecords";
		this.grdMaterialRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdMaterialRecords;
		size = new System.Drawing.Size(988, 458);
		gridEX5.Size = size;
		this.grdMaterialRecords.TabIndex = 4;
		this.grdMaterialRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMaterialRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(8, 17);
		uiCtrlGridBar4.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar4;
		padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
		uiCtrlGridBar5.Margin = padding;
		this.UiCtrlGridBar4.MyGrid = this.grdMaterialRecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(988, 30);
		uiCtrlGridBar6.Size = size;
		this.UiCtrlGridBar4.TabIndex = 2;
		this.UiCtrlGridBar4.TabStop = false;
		this.Panel1.Controls.Add(this.ToolStrip1);
		this.Panel1.Controls.Add(this.ChkPrintCost);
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
		location = new System.Drawing.Point(4, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1019, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnPrint });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(859, 7);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnPrint.AutoSize = false;
		this.btnPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnPrint.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnMaterialReturnReport, this.btnMaterialReturnReportDetail });
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrint.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnPrint;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnPrint.Text = "btnPrint";
		this.btnPrint.ToolTipText = "Select Report to Print";
		this.btnMaterialReturnReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnMaterialReturnReport.Name = "btnMaterialReturnReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnMaterialReturnReport;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem.Size = size;
		this.btnMaterialReturnReport.Text = "Material Return Report";
		this.btnMaterialReturnReportDetail.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnMaterialReturnReportDetail.Name = "btnMaterialReturnReportDetail";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnMaterialReturnReportDetail;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem2.Size = size;
		this.btnMaterialReturnReportDetail.Text = "Material Return Detail Report ";
		this.ChkPrintCost.AutoSize = true;
		System.Windows.Forms.CheckBox chkPrintCost = this.ChkPrintCost;
		location = new System.Drawing.Point(773, 22);
		chkPrintCost.Location = location;
		this.ChkPrintCost.Name = "ChkPrintCost";
		System.Windows.Forms.CheckBox chkPrintCost2 = this.ChkPrintCost;
		size = new System.Drawing.Size(71, 17);
		chkPrintCost2.Size = size;
		this.ChkPrintCost.TabIndex = 12;
		this.ChkPrintCost.Text = "Print Cost";
		this.ChkPrintCost.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmMaterialReturn";
		this.Tag = "frmMaterialReturn";
		this.Text = "Material Return";
		this.TabControl1.ResumeLayout(false);
		this.TbPgMaterialReturn.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMaterials).EndInit();
		this.dtpIssueDate.ResumeLayout(false);
		this.dtpIssueDate.PerformLayout();
		this.GroupBox14.ResumeLayout(false);
		this.TbPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMaterialRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdMaterials.EmptyRows = false;
		grdMaterials.AllowEdit = InheritableBoolean.True;
		grdMaterials.RootTable.Columns[2].FormatString = "";
		grdMaterials.RootTable.Columns[2].Visible = false;
		grdMaterials.RootTable.Columns[0].Visible = false;
		grdMaterials.RootTable.Columns[4].Visible = false;
		grdMaterials.RootTable.Columns[0].FormatString = "";
		grdMaterials.RootTable.Columns[1].Width = 120;
		grdMaterials.RootTable.Columns[1].FormatString = "";
		grdMaterials.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[3].Width = 120;
		grdMaterials.RootTable.Columns[3].FormatString = "";
		grdMaterials.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[8].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[5].Width = 120;
		grdMaterials.RootTable.Columns[5].FormatString = "";
		grdMaterials.RootTable.Columns[5].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[7].EditType = EditType.TextBox;
		grdMaterials.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdMaterials.RootTable.Columns[7].Selectable = true;
		grdMaterials.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdMaterials.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdMaterials.RootTable.Columns[6].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[9].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterials.RootTable.Columns[9].EditType = EditType.NoEdit;
		grdMaterials.RootTable.Columns[10].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterials.RootTable.Columns[10].EditType = EditType.NoEdit;
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdMaterials.RootTable.Columns[9].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdMaterials.RootTable.Columns[10].Visible = false;
		}
		grdMaterials.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdMaterials.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdMaterials.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		grdMaterials.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
		grdMaterials.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdMaterials.Name, grdMaterials);
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridRecordsSettings(string Condition = "")
	{
		grdMaterialRecords.EmptyRows = false;
		grdMaterialRecords.AllowEdit = InheritableBoolean.True;
		grdMaterialRecords.RootTable.Columns[0].FormatString = "";
		grdMaterialRecords.RootTable.Columns[0].Visible = false;
		grdMaterialRecords.RootTable.Columns[3].Visible = false;
		grdMaterialRecords.RootTable.Columns[3].FormatString = "";
		grdMaterialRecords.RootTable.Columns[8].FormatString = "";
		grdMaterialRecords.RootTable.Columns[8].Visible = false;
		grdMaterialRecords.RootTable.Columns[11].Visible = false;
		grdMaterialRecords.RootTable.Columns[11].FormatString = "";
		grdMaterialRecords.RootTable.Columns[5].Visible = false;
		grdMaterialRecords.RootTable.Columns[5].FormatString = "";
		grdMaterialRecords.RootTable.Columns[7].Visible = false;
		grdMaterialRecords.RootTable.Columns[7].FormatString = "";
		grdMaterialRecords.RootTable.Columns[4].Width = 120;
		grdMaterialRecords.RootTable.Columns[4].FormatString = "";
		grdMaterialRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[6].Width = 120;
		grdMaterialRecords.RootTable.Columns[6].FormatString = "";
		grdMaterialRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[9].Width = 120;
		grdMaterialRecords.RootTable.Columns[9].FormatString = "";
		grdMaterialRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[12].Width = 120;
		grdMaterialRecords.RootTable.Columns[12].FormatString = "";
		grdMaterialRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[2].Width = 80;
		grdMaterialRecords.RootTable.Columns[2].FormatString = "";
		grdMaterialRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[14].Width = 120;
		grdMaterialRecords.RootTable.Columns[14].FormatString = "";
		grdMaterialRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[18].FormatString = "";
		grdMaterialRecords.RootTable.Columns[18].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[15].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterialRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
		grdMaterialRecords.RootTable.Columns[10].FormatString = "";
		grdMaterialRecords.RootTable.Columns[10].FilterEditType = FilterEditType.TextBox;
		grdMaterialRecords.RootTable.Columns[10].Visible = Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowColorColumnOnRecordTab"));
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdMaterialRecords.Name, grdMaterialRecords);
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				cmbWorkOrder.Enabled = true;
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
				SetNavigationButtons(Mode);
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				cmbWorkOrder.Enabled = false;
				btnPrint.Enabled = true;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar4.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar4.btnPrint.Enabled = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				ChkPrintCost.Visible = false;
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
				if (new MaterialReturnDAL().MIexists(Conversions.ToInteger(cmbWorkOrder.SelectedValue)))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Material Issuance against this WorkOrder has been deleted..Continue?", MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.No)
					{
						return false;
					}
				}
				else
				{
					int num = new MaterialReturnDAL().GetshopId(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
					DataTable dataTable = (DataTable)cmbWH.DataSource;
					if (dataTable.Rows.Count == 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Define non-replicated Warehouse to Return Materials.");
						cmbWH.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWH.SelectedValue, 0, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Select a Warehouse first");
						cmbWH.Focus();
						return false;
					}
					if (num != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, cmbWH.SelectedValue, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Select '" + shopName + "' to Return Material against this WorkOrder");
						return false;
					}
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Delete"))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult2 == DialogResult.Yes)
					{
						FillModelGRN(intPkId, "Delete");
						if (new MaterialReturnDAL().Delete(mobjModel, mobjModelGRN, intPkId))
						{
							int num2 = grdMaterialRecords.Row;
							GetAllRecords();
							FillCombos();
							grdMaterialRecords_SelectionChanged(null, null);
							if (num2 > grdMaterialRecords.RowCount - 1)
							{
								num2 = grdMaterialRecords.RowCount - 1;
							}
							if (num2 >= 0)
							{
								grdMaterialRecords.Row = num2;
							}
						}
						if (grdMaterialRecords.RowCount == 0)
						{
							ReSetControls();
						}
					}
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
			DataTable workOrders = new MaterialReturnDAL().GetWorkOrders();
			DataRow dataRow = workOrders.NewRow();
			dataRow["WorkOrderId"] = 0;
			dataRow["WO No"] = ModUtlVariables.gstrComboZeroIndexString;
			workOrders.Rows.InsertAt(dataRow, 0);
			cmbWorkOrder.DisplayMember = "WO No";
			cmbWorkOrder.ValueMember = "WorkOrderId";
			cmbWorkOrder.DataSource = workOrders;
			cmbWorkOrder.DropDownStyle = ComboBoxStyle.DropDown;
			cmbWorkOrder.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbWorkOrder.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable wareHouses = new MaterialIssuanceDAL().GetWareHouses();
			DataRow dataRow2 = wareHouses.NewRow();
			dataRow2["Shop ID"] = 0;
			dataRow2["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
			wareHouses.Rows.InsertAt(dataRow2, 0);
			cmbWH.DisplayMember = "Shop";
			cmbWH.ValueMember = "Shop ID";
			cmbWH.DataSource = wareHouses;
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

	public void FillComboRawMaterials(int WOId)
	{
		try
		{
			DataTable wORawMaterials = new MaterialReturnDAL().GetWORawMaterials(WOId);
			DataRow dataRow = wORawMaterials.NewRow();
			dataRow["RawMaterialId"] = 0;
			dataRow["Raw Material Name"] = ModUtlVariables.gstrComboZeroIndexString;
			wORawMaterials.Rows.InsertAt(dataRow, 0);
			cmbRawMaterials.DisplayMember = "Raw material Name";
			cmbRawMaterials.ValueMember = "RawMaterialId";
			cmbRawMaterials.DataSource = wORawMaterials;
			cmbRawMaterials.DropDownStyle = ComboBoxStyle.DropDown;
			cmbRawMaterials.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbRawMaterials.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillComboDepartments(int RawMaterialId, int WOId)
	{
		try
		{
			DataTable rawMaterialDepartments = new MaterialReturnDAL().GetRawMaterialDepartments(RawMaterialId, WOId);
			DataRow dataRow = rawMaterialDepartments.NewRow();
			dataRow["DeptId"] = 0;
			dataRow["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			rawMaterialDepartments.Rows.InsertAt(dataRow, 0);
			cmbDepartment.DisplayMember = "Department Name";
			cmbDepartment.ValueMember = "DeptId";
			cmbDepartment.DataSource = rawMaterialDepartments;
			cmbDepartment.DropDownStyle = ComboBoxStyle.DropDown;
			cmbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbDepartment.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillComboDepartmentUsers(List<int> DeptId)
	{
		try
		{
			DataTable departmentUsers = new MaterialReturnDAL().GetDepartmentUsers(DeptId);
			DataRow dataRow = departmentUsers.NewRow();
			dataRow["DeptUserid"] = 0;
			dataRow["User Name"] = ModUtlVariables.gstrComboZeroIndexString;
			departmentUsers.Rows.InsertAt(dataRow, 0);
			cmbUsers.DisplayMember = "User Name";
			cmbUsers.ValueMember = "DeptUserid";
			cmbUsers.DataSource = departmentUsers;
			cmbUsers.DropDownStyle = ComboBoxStyle.DropDown;
			cmbUsers.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbUsers.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelGRN(int workorderid, string Condition = "")
	{
		checked
		{
			try
			{
				mobjModelGRN = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjModelGRN;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0))
				{
					supplierInvoice.shop_id = shopID;
					supplierInvoice.invoice_id = invoiceID;
					supplierInvoice.batch_no = invoiceID;
				}
				else
				{
					supplierInvoice.shop_id = Conversions.ToInteger(cmbWH.SelectedValue);
					supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(Conversions.ToDouble(cmbWH.SelectedValue)));
					supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(Conversions.ToDouble(cmbWH.SelectedValue), global::Utility.Utility.EnumTransactionType.Purchase));
				}
				supplierInvoice.transaction_time = Conversions.ToDate(CBOCollectionDAL.GetServerDateTime().ToString("hh:mm:ss tt"));
				supplierInvoice.supplier_id = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("ProductionSupplier"));
				supplierInvoice.invoice_no = Conversions.ToString(supplierInvoice.batch_no);
				supplierInvoice.invoice_date = dtpIssue.Value;
				supplierInvoice.prev_invoice_date = supplierInvoice.invoice_date;
				supplierInvoice.shop_id = Conversions.ToInteger(cmbWH.SelectedValue);
				supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Cash.ToString();
				supplierInvoice.due_date = supplierInvoice.invoice_date;
				supplierInvoice.bill_no = string.Empty;
				supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice.bill_date = supplierInvoice.invoice_date;
				supplierInvoice.adjustment_amount = 0.0;
				supplierInvoice.po_id = 0;
				supplierInvoice.sales_tax = 0.0;
				supplierInvoice.GRN_Comment = "Material Return " + Conversions.ToString(supplierInvoice.batch_no);
				supplierInvoice.LoadingExp = 0.0;
				supplierInvoice.FreightExp = 0.0;
				supplierInvoice.OtherExp = 0.0;
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				supplierInvoice.IsProduction = true;
				decimal value = 0m;
				double num = 0.0;
				DataTable dataTable = (DataTable)grdMaterials.DataSource;
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
				{
					foreach (DataColumn column in dataTable.Columns)
					{
						dataTable2.Columns.Add(column.ColumnName);
						dataTable2.AcceptChanges();
					}
					foreach (DataRow row in dataTable.Rows)
					{
						int rawmaterialid = Conversions.ToInteger(row["Product_Item_Id"]);
						double itemReturnQty = new MaterialReturnDAL().GetItemReturnQty(intPkId, rawmaterialid);
						row["ReturnQty"] = itemReturnQty;
						dataTable.AcceptChanges();
					}
					foreach (DataRow row2 in dataTable.Rows)
					{
						DataRow[] array = dataTable2.Select("(Product_Item_Id) = " + row2["Product_Item_Id"].ToString());
						if (array.Length <= 0)
						{
							dataTable2.ImportRow(row2);
							dataTable2.AcceptChanges();
						}
					}
					dataTable3 = dataTable2;
				}
				else
				{
					dataTable3 = dataTable;
				}
				int num2 = dataTable3.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					DataTable productDetails = new MaterialReturnDAL().GetProductDetails(Conversions.ToInteger(dataTable3.Rows[num3][2]));
					int num6 = (int)Math.Round(new MaterialReturnDAL().Getworate(workorderid, Conversions.ToInteger(dataTable3.Rows[num3][2])));
					double productRetailPrice = new MaterialReturnDAL().GetProductRetailPrice((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num3][2]))));
					double num7 = productRetailPrice * Conversion.Val(dataTable3.Rows[num3][7].ToString());
					num += num7;
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = mobjModelGRN.invoice_date;
					supplierInvoice.ProInv.shop_id = Conversions.ToInteger(cmbWH.SelectedValue);
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable3.Rows[num3][2]));
					if (Conversion.Val(productDetails.Rows[0][2].ToString()) > 0.0)
					{
						supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable3.Rows[num3][7].ToString());
						supplierInvoice.ProInv.Purchase_qty = Conversion.Val(dataTable3.Rows[num3][7].ToString()) / Conversion.Val(productDetails.Rows[0][2].ToString());
					}
					else
					{
						supplierInvoice.ProInv.Purchase_qty = Conversion.Val(dataTable3.Rows[num3][7].ToString());
						supplierInvoice.ProInv.transfer_quantity = Conversion.Val(dataTable3.Rows[num3][7].ToString());
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
						{
							supplierInvoice.ProInv.comments = "Production Backend Purchase Return";
							supplierInvoice.ProInv.Old_transfer_quantity = Math.Round(Conversion.Val(dataTable3.Rows[num3][7].ToString()), intQtyRound);
						}
						else
						{
							supplierInvoice.ProInv.comments = string.Empty;
						}
					}
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					decimal num8 = 0m;
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][3])), 0, RuntimeHelpers.GetObjectValue(productDetails.Rows[0][3])))) > 0.0)
					{
						if (Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][4])) == 1.0)
						{
							num8 = new decimal(productRetailPrice - productRetailPrice / (1.0 + Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(productDetails.Rows[0][3], 100))));
							value = new decimal(Convert.ToDouble(value) + Convert.ToDouble(num8) * supplierInvoice.ProInv.transfer_quantity);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(productDetails.Rows[0][4], 0, TextCompare: false))
						{
							num8 = new decimal(Conversion.Val(Conversion.Val(num6) * Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][3])) / 100.0));
							value = new decimal(Convert.ToDouble(value) + Convert.ToDouble(num8) * supplierInvoice.ProInv.transfer_quantity);
						}
					}
					if (Conversion.Val(productDetails.Rows[0][2].ToString()) > 0.0)
					{
						supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(num6) * Conversion.Val(productDetails.Rows[0][2].ToString()), global::Utility.Utility.gintAmountRound);
					}
					else
					{
						supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(num6), global::Utility.Utility.gintAmountRound);
					}
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(num6) + Convert.ToDouble(num8), global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice.ProInv.Sale_Tax_Amount = Conversions.ToDouble(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][2])) > 0.0, Convert.ToDouble(num8) * Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][2])), num8));
					supplierInvoice.ProInv.product_ref_no = Conversions.ToString(0);
					supplierInvoice.ProInv.Product_distcount = 0.0;
					supplierInvoice.ProInv.Product_Sampling = 0.0;
					supplierInvoice.ProInv.Product_scheme = 0.0;
					supplierInvoice.ProInv.comments = string.Empty;
					supplierInvoice.ProInv.Purchase_Unit = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][1])), 0, RuntimeHelpers.GetObjectValue(productDetails.Rows[0][1])))));
					supplierInvoice.ProInv.Purchase_factor = Conversions.ToDouble(Interaction.IIf(Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][2])) > 0.0, Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][2])), 1));
					supplierInvoice.ProInv.Sale_Tax = Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][3])), 0, RuntimeHelpers.GetObjectValue(productDetails.Rows[0][3]))));
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][4])), 0, RuntimeHelpers.GetObjectValue(productDetails.Rows[0][4])))) == 1.0)
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 1.0;
					}
					else
					{
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					}
					supplierInvoice.ProInv.price = productRetailPrice;
					supplierInvoice.ProInv.N_Rate = Conversion.Val(num6);
					supplierInvoice.ProInv.pro_Weight = 0;
					supplierInvoice.ProInv.RowState = "New";
					supplierInvoice.ProInv.Product_Cost_Type = Conversions.ToString(ProductDAL.GetProductCostingMethod((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(productDetails.Rows[0][0])))));
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num3++;
				}
				supplierInvoice.invoice_amount = num;
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				supplierInvoice.User = ModUtlVariables.gObjUserInfo;
				supplierInvoice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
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

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new MaterialReturn();
			MaterialReturn materialReturn = mobjModel;
			materialReturn.ReturnId = intPkId;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.EnumDataMode.New.ToString(), "New", TextCompare: false) == 0)
			{
				string lineItem = new MaterialReturnDAL().GetLineItem(Convert.ToInt32(RuntimeHelpers.GetObjectValue(txtProduct.Tag)));
				materialReturn.ReturnPrefix = string.Concat("MR-", lineItem + "-");
				materialReturn.ReturnNo = new MaterialReturnDAL().GetMaxMRNo();
			}
			materialReturn.RefNo = txtRefno.Text.Trim();
			materialReturn.WorkOrderId = Conversions.ToInteger(cmbWorkOrder.SelectedValue);
			materialReturn.ProductId = Conversions.ToInteger(txtProduct.Tag);
			materialReturn.DeptUserId = Conversions.ToInteger(cmbUsers.SelectedValue);
			materialReturn.ReturnDate = dtpIssue.Value;
			materialReturn.Comments = txtComments.Text.Trim();
			materialReturn.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
			materialReturn.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
			materialReturn.EnteredDate = DateTime.Now;
			materialReturn.EditedDate = DateTime.Now;
			grdMaterials.RetrieveStructure();
			if (grdMaterials.DataSource != null)
			{
				ApplyGridSettings();
				DataTable dtSet = (DataTable)grdMaterials.DataSource;
				FillModelDetail(ref mobjModel, dtSet);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
			{
				FillModelGRN(mobjModel.WorkOrderId, "Update");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
			{
				FillModelGRN(mobjModel.WorkOrderId, "Delete");
			}
			else
			{
				FillModelGRN(mobjModel.WorkOrderId);
			}
			materialReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			materialReturn.ActivityLog.ScreenTitle = "Work Order";
			materialReturn.ActivityLog.LogGroup = "Production";
			materialReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			materialReturn = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("Unique values"))
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("Sequence No is not unique"));
			}
			else
			{
				MessageBox.Show(ex2.ToString());
			}
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void FillModelDetail(ref MaterialReturn mObjModel, DataTable dtSet)
	{
		checked
		{
			try
			{
				MaterialReturn materialReturn = mObjModel;
				foreach (DataRow row in dtSet.Rows)
				{
					materialReturn.ReturnDetail = new MaterialReturnDetail();
					materialReturn.ReturnDetail.ReturnId = intPkId;
					materialReturn.ReturnDetail.DeptId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])));
					materialReturn.ReturnDetail.MaterialId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])));
					materialReturn.ReturnDetail.ColorId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])));
					materialReturn.ReturnDetail.ReturnQty = Conversion.Val(row[7].ToString());
					int rate = new MaterialReturnDAL().Getmatrialrate(materialReturn.ReturnDetail.MaterialId, Conversions.ToInteger(cmbWorkOrder.SelectedValue));
					materialReturn.ReturnDetail.Rate = rate;
					materialReturn.ReturnDetailList.Add(materialReturn.ReturnDetail);
				}
				materialReturn = null;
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
		try
		{
			DataTable all = new MaterialReturnDAL().GetAll();
			grdMaterialRecords.DataSource = all;
			grdMaterialRecords.RetrieveStructure();
			ApplyGridRecordsSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			bool result;
			try
			{
				if (grdMaterials.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Add some Material to return");
					cmbRawMaterials.Focus();
					result = false;
				}
				else
				{
					try
					{
						if ((int)Math.Round(Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ProductionSupplier"))) != 0)
						{
							goto end_IL_0036;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Please select the Production supplier from Production configuration");
						result = false;
						goto end_IL_0002;
						end_IL_0036:;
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
					GridEXRow[] rows = grdMaterials.GetRows();
					int num = 0;
					while (true)
					{
						if (num < rows.Length)
						{
							GridEXRow gridEXRow = rows[num];
							int rowIndex = gridEXRow.RowIndex;
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(Conversion.Val(gridEXRow.Cells[6].Value.ToString()), gridEXRow.Cells[7].Value, TextCompare: false))
							{
								ModUtlGlobalFunctions.ShowInformationMessage("Return Qty of Dept. '" + gridEXRow.Cells[1].Value.ToString() + "' Material '" + gridEXRow.Cells[3].Value.ToString() + "' and Color '" + gridEXRow.Cells[5].Value.ToString() + " is greater than Issued Qty.");
								grdMaterials.Focus();
								grdMaterials.Row = rowIndex;
								grdMaterials.Col = 7;
								result = false;
								break;
							}
							num++;
							continue;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
						{
							FillModel("Update");
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
						{
							FillModel("Delete");
						}
						else
						{
							FillModel();
						}
						foreach (MaterialReturnDetail returnDetail in mobjModel.ReturnDetailList)
						{
							if (returnDetail.ReturnQty == 0.0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Return Qty can not be zero");
								grdMaterials.Focus();
								result = false;
								goto end_IL_01c5;
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
						{
							new GRNDAL().IsValidateForSave(ref mobjModelGRN);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
						{
							new GRNDAL().IsValidateForDelete(mobjModelGRN);
						}
						result = true;
						break;
						continue;
						end_IL_01c5:
						break;
					}
				}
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
			intPkId = 0;
			shopID = 0;
			invoiceID = 0;
			txtReturnNo.Text = string.Empty;
			txtRefno.Text = string.Empty;
			txtProduct.Text = string.Empty;
			txtProduct.Tag = null;
			cmbWorkOrder.SelectedValue = 0;
			cmbRawMaterials.SelectedValue = 0;
			cmbRawMaterials.DataSource = null;
			cmbDepartment.SelectedValue = 0;
			cmbDepartment.DataSource = null;
			cmbUsers.DataSource = null;
			UiListControl1.ListItem.DataSource = null;
			UiListControl1.ListItem.SelectedValue = 0;
			dtpIssue.Value = DateTime.Now;
			txtComments.Text = string.Empty;
			cmbWorkOrder.Focus();
			grdMaterials.DataSource = null;
			cmbWH.SelectedValue = Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ConfiguredWarehouse"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("WarehouseLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0)
			{
				cmbWH.Enabled = false;
			}
			else
			{
				cmbWH.Enabled = true;
			}
			shopName = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
				int num = new MaterialReturnDAL().GetshopId(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				DataTable dataTable = (DataTable)cmbWH.DataSource;
				if (dataTable.Rows.Count == 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Define non-replicated Warehouse to Return Materials.");
					cmbWH.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWH.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select a Warehouse first");
					cmbWH.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, cmbWH.SelectedValue, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select same Warehouse as Material Issuance against this WorkOrder");
					return false;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new MaterialReturnDAL().Add(mobjModel, mobjModelGRN))
				{
					GetAllRecords();
					ReSetControls();
					FillCombos();
				}
				return true;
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

	public bool Update(string Condition = "")
	{
		try
		{
			if (new MaterialReturnDAL().MIexists(Conversions.ToInteger(cmbWorkOrder.SelectedValue)))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Materail Issuance against this WorkOrder has been deleted");
				return false;
			}
			int num = new MaterialReturnDAL().GetshopId(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
			DataTable dataTable = (DataTable)cmbWH.DataSource;
			if (dataTable.Rows.Count == 1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Define non-replicated Warehouse to Return Materials.");
				cmbWH.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWH.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select a Warehouse first");
				cmbWH.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, cmbWH.SelectedValue, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select '" + shopName + "' to Return Material against this WorkOrder");
				return false;
			}
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new MaterialReturnDAL().Update(mobjModel, mobjModelGRN))
				{
					GetAllRecords();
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
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmMaterialReturn_KeyDown(object sender, KeyEventArgs e)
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
					Update();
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
					grdMaterialRecords_DoubleClick(null, null);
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
		finally
		{
		}
	}

	private void frmMaterialReturn_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			chkAllUsers.Enabled = false;
			GetAllRecords();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
				grdMaterialRecords_DoubleClick(null, null);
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
				if (grdMaterialRecords.RowCount == 0)
				{
					return;
				}
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdMaterialRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdMaterialRecords.Row > 0)
					{
						grdMaterialRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdMaterialRecords.Row < grdMaterialRecords.RowCount - 1)
					{
						grdMaterialRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdMaterialRecords.Row = grdMaterialRecords.RowCount - 1;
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

	private void cmbWorkOrder_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbWorkOrder.SelectedIndex > 0)
			{
				grdMaterials.DataSource = null;
				cmbDepartment.DataSource = null;
				FillComboRawMaterials(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				DataTable dataTable = new DataTable();
				dataTable = new MaterialReturnDAL().GetWorkorderProduct(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				txtProduct.Text = dataTable.Rows[0][1].ToString();
				txtProduct.Tag = Conversion.Val(dataTable.Rows[0][0].ToString());
				WorkOrderDepartments(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				chkAllUsers.Enabled = true;
			}
			else
			{
				chkAllUsers.Enabled = false;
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

	private void cmbRawMaterials_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbRawMaterials.SelectedIndex > 0)
			{
				FillComboDepartments(Conversions.ToInteger(cmbRawMaterials.SelectedValue), Conversions.ToInteger(cmbWorkOrder.SelectedValue));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void WorkOrderDepartments(int woid)
	{
		try
		{
			DataTable workOrderDepartments = new MaterialIssuanceDAL().GetWorkOrderDepartments(woid);
			UiListControl1.ListItem.ValueMember = "Department ID";
			UiListControl1.ListItem.DisplayMember = "Work Order Departments";
			UiListControl1.ListItem.DataSource = workOrderDepartments;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiListControl1_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (UiListControl1.ListItem.SelectedIndex >= 0)
			{
				cmbUsers.DataSource = null;
				DataTable all = new DeptUsersDAL().GetAll();
				DataView dataView = new DataView();
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(all, " [Department Id] in (" + e.IDs + ")");
				cmbUsers.DisplayMember = "User Name";
				cmbUsers.ValueMember = "User ID";
				cmbUsers.DataSource = dataView;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable AddColumnsInGrid(int ProductId = 0)
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (grdMaterials.DataSource != null)
			{
				dataTable = (DataTable)grdMaterials.DataSource;
			}
			else
			{
				dataTable.Columns.Add("DeptId");
				dataTable.Columns.Add("DeptName");
				dataTable.Columns.Add("Product_Item_Id");
				dataTable.Columns.Add("RawMaterialName");
				dataTable.Columns.Add("ColorID");
				dataTable.Columns.Add("Color");
				dataTable.Columns.Add("IssuedQty", typeof(double));
				dataTable.Columns.Add("ReturnQty", typeof(double));
				dataTable.Columns.Add("UOM", typeof(string));
				dataTable.Columns.Add("Rate", typeof(int));
				dataTable.Columns.Add("TotalReturnCost", typeof(int));
				dataTable.Columns.Add("Delete");
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if ((cmbRawMaterials.SelectedIndex > 0) & (cmbDepartment.SelectedIndex > 0) & (cmbColor.SelectedIndex > 0))
			{
				int num = Conversions.ToInteger(cmbWorkOrder.SelectedValue);
				DataTable dataTable = new DataTable();
				dataTable = AddColumnsInGrid();
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select field_name from tbldefcombinitions where combinition_id =  ", cmbColor.SelectedValue));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				string text = Conversions.ToString(dataRow[0]);
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select distinct a.DeptId,b.DeptName,a.rawmaterialid as [Product_Item_Id],D.item_name  as [RawMaterialName], a.colorid as [ColorID],  cmb.field_name as [Color] ,  a.issueQty  as [IssuedQty],'0' as [ReturnQty],E.field_code as [UOM],a.unitCost as [Rate],(a.UnitCost * 0) as [TotalReturnCost] ,'Delete' as [Delete]  from tblmmmaterialissuedetail as a inner join tblmmdefdepartment as  b on a.deptid=b.deptid  inner  join  tblproductitem as C on a.rawmaterialid=C.Product_item_id inner join tbldefproducts as D on C.product_id=D.Product_id   inner join tblmmmaterialIssuemaster as IM on a.materialIssueid=IM.materialissueid  inner join tbldefcombinitions as cmb  on cmb.combinition_id = a.colorid left outer join dbo.cboProductLifeType as E ON E.Product_Life_Type_ID = D.product_life_type where IM.workorderid=" + Conversions.ToString(num), " and rawmaterialid="), cmbRawMaterials.SelectedValue), " and a.DeptId="), cmbDepartment.SelectedValue), "and a.ColorId="), cmbColor.SelectedValue), " "));
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
				DataRow[] array = dataTable.Select("(Product_Item_Id) = " + dataRow2["Product_Item_Id"].ToString());
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow2);
					dataTable.AcceptChanges();
				}
				else if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DeptId"], dataRow2["DeptId"].ToString(), TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Product_Item_Id"], dataRow2["Product_Item_Id"].ToString(), TextCompare: false))))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Selected Raw Material against this Department is already added");
							return;
						}
					}
					dataTable.ImportRow(dataRow2);
					dataTable.AcceptChanges();
				}
				grdMaterials.DataSource = dataTable;
				grdMaterials.RetrieveStructure();
				ApplyGridSettings();
			}
			else if (cmbDepartment.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Department to add Material");
			}
			else if (cmbColor.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Color to add Material");
			}
			else if (cmbRawMaterials.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Raw Material to add");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterialRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdMaterialRecords.RowCount > 0)
			{
				if (grdMaterialRecords.GetRow().RowType != RowType.FilterRow)
				{
					grdMaterials.DataSource = null;
					TabControl1.SelectedIndex = 0;
					ShowDetail();
				}
			}
			else
			{
				ReSetControls();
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

	private void ShowDetail(string strcondtion = "")
	{
		try
		{
			if (((DataTable)grdMaterialRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdMaterialRecords.GetRow() != null)
			{
				if (grdMaterialRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdMaterialRecords.Row = checked(grdMaterialRecords.Row - 1);
				}
				else if (grdMaterialRecords.GetRow().RowType != RowType.FilterRow)
				{
					FillCombos();
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdMaterialRecords.GetValue(0).ToString())));
					shopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(5).ToString()), 0, Convert.ToInt32(grdMaterialRecords.GetValue(5).ToString())));
					invoiceID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(7).ToString()), 0, Convert.ToInt32(grdMaterialRecords.GetValue(7).ToString())));
					string text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(1).ToString()), " ", grdMaterialRecords.GetValue(1).ToString()));
					txtReturnNo.Text = text;
					cmbWorkOrder.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(3).ToString()), " ", grdMaterialRecords.GetValue(3).ToString()));
					int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(11).ToString()), " ", grdMaterialRecords.GetValue(11).ToString()));
					int departmentid = new MaterialReturnDAL().GetDepartmentid(num);
					UiListControl1.SelectItemsByIDs(departmentid.ToString());
					cmbUsers.SelectedValue = num;
					txtRefno.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(2).ToString()), " ", grdMaterialRecords.GetValue(2).ToString()));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(14).ToString()), " ", grdMaterialRecords.GetValue(14).ToString()));
					txtProduct.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(8).ToString()), " ", grdMaterialRecords.GetValue(8).ToString()));
					txtProduct.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(9).ToString()), " ", grdMaterialRecords.GetValue(9).ToString()));
					dtpIssue.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(13).ToString()), " ", grdMaterialRecords.GetValue(13).ToString()));
					shopName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdMaterialRecords.GetValue(6).ToString()), " ", grdMaterialRecords.GetValue(6).ToString()));
					cmbWH.SelectedValue = shopID;
					DataTable allDetail = new MaterialReturnDAL().GetAllDetail(intPkId);
					grdMaterials.DataSource = allDetail;
					grdMaterials.RetrieveStructure();
					ApplyGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void grdMaterialRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdMaterialRecords.RowCount > 0 && grdMaterialRecords.GetRow().RowType != RowType.FilterRow)
			{
				grdMaterials.DataSource = null;
				ShowDetail();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterials_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			GridEXRow currentRow = grdMaterials.CurrentRow;
			if (e.Column.Caption.Equals("Return Qty"))
			{
				int materialid = checked((int)Math.Round(Conversion.Val(currentRow.Cells[2].Value.ToString())));
				int num = new MaterialReturnDAL().Getmatrialrate(materialid, Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				currentRow.Cells["TotalReturnCost"].Value = Conversion.Val(currentRow.Cells["ReturnQty"].Value.ToString()) * (double)num;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterials_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdMaterials.AllowDelete = InheritableBoolean.True;
			grdMaterials.Delete();
			DataTable dataTable = (DataTable)grdMaterials.DataSource;
			dataTable.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkAllUsers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllUsers.Checked)
			{
				UiListControl1.Enabled = false;
				DataTable all = new DeptUsersDAL().GetAll();
				cmbUsers.DataSource = all;
				cmbUsers.DisplayMember = "User Name";
				cmbUsers.ValueMember = "User ID";
			}
			else
			{
				UiListControl1.Enabled = true;
				cmbUsers.DataSource = null;
				UiListControl1.ListItem.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				grdMaterialRecords_SelectionChanged(null, null);
			}
			else if (e.TabPageIndex == 0)
			{
				if (intPkId == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			throw ex2;
		}
	}

	private void grdMaterials_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Caption.Equals("ReturnQty"))
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), " ", TextCompare: false) == 0)
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					e.Cancel = true;
				}
				else if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					e.Cancel = true;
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdMaterials.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			FillModel();
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2 = new rptViewer();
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

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			flag = (ChkPrintCost.Checked ? true : false);
			hashtable.Add("ReportPath", "\\Production\\rptMaterialReturn.rpt");
			hashtable.Add("@ReturnId", mobjModel.ReturnId);
			hashtable.Add("blnEnablePointInQty", intQtyRound);
			hashtable.Add("blnEnablePointInValue", intValueRound);
			hashtable.Add("@PrintCost", flag);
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

	public void FillComboColors(int RawMaterialId, int WOId, int deptid)
	{
		try
		{
			DataTable rawMaterialDepartmentColors = new MaterialReturnDAL().GetRawMaterialDepartmentColors(RawMaterialId, WOId, deptid);
			DataRow dataRow = rawMaterialDepartmentColors.NewRow();
			dataRow["ColorId"] = 0;
			dataRow["Color Name"] = ModUtlVariables.gstrComboZeroIndexString;
			rawMaterialDepartmentColors.Rows.InsertAt(dataRow, 0);
			cmbColor.DisplayMember = "Color Name";
			cmbColor.ValueMember = "ColorId";
			cmbColor.DataSource = rawMaterialDepartmentColors;
			cmbColor.DropDownStyle = ComboBoxStyle.DropDown;
			cmbColor.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbColor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepartment.SelectedIndex > 0)
			{
				FillComboColors(Conversions.ToInteger(cmbRawMaterials.SelectedValue), Conversions.ToInteger(cmbWorkOrder.SelectedValue), Conversions.ToInteger(cmbDepartment.SelectedValue));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddDetailReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			if (!ChkPrintCost.Checked)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
			hashtable.Add("ReportPath", "\\Production\\rptMaterialReturnDetail.rpt");
			hashtable.Add("@ReturnId", intPkId);
			hashtable.Add("blnEnablePointInQty", intQtyRound);
			hashtable.Add("blnEnablePointInValue", intValueRound);
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Reports\\Sales Reports\\Sales Invoices\\Logo.jpg") : (Application.StartupPath + "Reports\\Sales Reports\\Sales Invoices\\Logo.jpg"));
			if (File.Exists(empty))
			{
				hashtable.Add("LogoPath", empty);
			}
			else
			{
				hashtable.Add("LogoPath", "Empty");
			}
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

	private void btnMaterialReturnReportDetail_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdMaterials.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record is not found");
				return;
			}
			FunAddDetailReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2 = new rptViewer();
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
}
