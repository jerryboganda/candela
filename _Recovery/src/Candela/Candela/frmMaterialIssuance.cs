using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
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
public class frmMaterialIssuance : Form, IGeneral
{
	private enum EnumgrdMaterials
	{
		ColorID,
		Color,
		DepartmentID,
		DepartmentName,
		RawMaterialID,
		RawMaterialName,
		RawMaterialCode,
		UnitQty,
		UOM,
		WOQty,
		ExtraPercenatge,
		ExtraQty,
		TotalWOQty,
		AlreadyIssuedQty,
		Stock,
		IssueQty,
		UnitCost,
		TotalCost,
		Delete,
		Size
	}

	private enum EnumGrdAllRecords
	{
		ShopID,
		BatchNo,
		IssueID,
		IssueNo,
		ReferanceNo,
		WorkOrderID,
		WorkOrderNo,
		WORefNo,
		Shop,
		WorkOrderQty,
		ProductID,
		WorkOrderProduct,
		Color,
		UserID,
		IssuedUser,
		IssueDate,
		Comments,
		EnteredUser,
		EnteredDate,
		ModifiedUser,
		ModifiedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMaterialIssuance")]
	private TabControl _TabMaterialIssuance;

	[AccessedThroughProperty("TabPgMaterialIssuance")]
	private TabPage _TabPgMaterialIssuance;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("lblIssueNo")]
	private Label _lblIssueNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbWorkOrder")]
	private ComboBox _cmbWorkOrder;

	[AccessedThroughProperty("dtpIssue")]
	private DateTimePicker _dtpIssue;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtRefno")]
	private TextBox _txtRefno;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtIssueNo")]
	private TextBox _txtIssueNo;

	[AccessedThroughProperty("txtWOQty")]
	private TextBox _txtWOQty;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("grdMaterials")]
	private GridEX _grdMaterials;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("cmbDepts")]
	private ComboBox _cmbDepts;

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("cmbUsers")]
	private ComboBox _cmbUsers;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("cmbRawMaterial")]
	private ComboBox _cmbRawMaterial;

	[AccessedThroughProperty("UiListControlDepts")]
	private uiListControl _UiListControlDepts;

	[AccessedThroughProperty("UiListControlColors")]
	private uiListControl _UiListControlColors;

	[AccessedThroughProperty("txtRawMaterialName")]
	private TextBox _txtRawMaterialName;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("cmbColors")]
	private ComboBox _cmbColors;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbWH")]
	private ComboBox _cmbWH;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("ChkPrintCost")]
	private CheckBox _ChkPrintCost;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnReport")]
	private ToolStripMenuItem _btnReport;

	[AccessedThroughProperty("btnNewReport")]
	private ToolStripMenuItem _btnNewReport;

	private NameValueCollection mobjControlList;

	private MaterialIssuance objModel;

	private MaterialIssuanceDetail objMaterialModel;

	private SuppPurchaseReturn mobjModelPR;

	private GoodsTransferToDepartment mobjModelGTN;

	private MaterialIssuanceDAL objDAL;

	private int pk_id;

	private int shop_id;

	private int batch_no;

	private int WOID;

	private int intValueRound;

	private int intQtyRound;

	private string[] colorsArray;

	internal virtual TabControl TabMaterialIssuance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMaterialIssuance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabMaterialIssuance_SelectedIndexChanged;
			if (_TabMaterialIssuance != null)
			{
				_TabMaterialIssuance.SelectedIndexChanged -= value2;
			}
			_TabMaterialIssuance = value;
			if (_TabMaterialIssuance != null)
			{
				_TabMaterialIssuance.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgMaterialIssuance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMaterialIssuance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMaterialIssuance = value;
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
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

	internal virtual TextBox txtIssueNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIssueNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIssueNo = value;
		}
	}

	internal virtual TextBox txtWOQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWOQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWOQty = value;
		}
	}

	internal virtual TextBox txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductName = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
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

	internal virtual ComboBox cmbDepts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDepts = value;
		}
	}

	internal virtual Button btnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoad_Click;
			if (_btnLoad != null)
			{
				_btnLoad.Click -= value2;
			}
			_btnLoad = value;
			if (_btnLoad != null)
			{
				_btnLoad.Click += value2;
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

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual ComboBox cmbRawMaterial
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRawMaterial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRawMaterial = value;
		}
	}

	internal virtual uiListControl UiListControlDepts
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControlDepts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = UiListControlDepts_SelectedIndexChaned;
			if (_UiListControlDepts != null)
			{
				_UiListControlDepts.SelectedIndexChaned -= obj;
			}
			_UiListControlDepts = value;
			if (_UiListControlDepts != null)
			{
				_UiListControlDepts.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl UiListControlColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControlColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = UiListControlColors_SelectedIndexChaned;
			if (_UiListControlColors != null)
			{
				_UiListControlColors.SelectedIndexChaned -= obj;
			}
			_UiListControlColors = value;
			if (_UiListControlColors != null)
			{
				_UiListControlColors.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual TextBox txtRawMaterialName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRawMaterialName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRawMaterialName = value;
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

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual ComboBox cmbColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbColors_SelectedIndexChanged;
			if (_cmbColors != null)
			{
				_cmbColors.SelectedIndexChanged -= value2;
			}
			_cmbColors = value;
			if (_cmbColors != null)
			{
				_cmbColors.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtQty_KeyDown;
			if (_txtQty != null)
			{
				_txtQty.KeyDown -= value2;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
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
			EventHandler value2 = cmbWH_SelectedIndexChanged;
			if (_cmbWH != null)
			{
				_cmbWH.SelectedIndexChanged -= value2;
			}
			_cmbWH = value;
			if (_cmbWH != null)
			{
				_cmbWH.SelectedIndexChanged += value2;
			}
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

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnReport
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

	internal virtual ToolStripMenuItem btnNewReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNewReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNewReport_Click;
			if (_btnNewReport != null)
			{
				_btnNewReport.Click -= value2;
			}
			_btnNewReport = value;
			if (_btnNewReport != null)
			{
				_btnNewReport.Click += value2;
			}
		}
	}

	public frmMaterialIssuance()
	{
		base.KeyDown += frmMaterialIssuance_KeyDown;
		base.Deactivate += frmMaterialIssuance_Deactivate;
		base.Activated += frmMaterialIssuance_Activated;
		base.Load += frmMaterialIssuance_Load;
		__ENCAddToList(this);
		objModel = new MaterialIssuance();
		objMaterialModel = new MaterialIssuanceDetail();
		mobjModelPR = new SuppPurchaseReturn();
		mobjModelGTN = new GoodsTransferToDepartment();
		objDAL = new MaterialIssuanceDAL();
		pk_id = 0;
		shop_id = 0;
		batch_no = 0;
		WOID = 0;
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMaterialIssuance));
		Model.ProductControl productControl = new Model.ProductControl();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabMaterialIssuance = new System.Windows.Forms.TabControl();
		this.TabPgMaterialIssuance = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdMaterials = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmbWH = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.cmbColors = new System.Windows.Forms.ComboBox();
		this.txtRawMaterialName = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.cmbRawMaterial = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.cmbDepts = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiListControlDepts = new Candela.uiListControl();
		this.cmbUsers = new System.Windows.Forms.ComboBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.UiListControlColors = new Candela.uiListControl();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.btnLoad = new System.Windows.Forms.Button();
		this.txtIssueNo = new System.Windows.Forms.TextBox();
		this.txtWOQty = new System.Windows.Forms.TextBox();
		this.txtRefno = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.dtpIssue = new System.Windows.Forms.DateTimePicker();
		this.cmbWorkOrder = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.lblIssueNo = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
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
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnNewReport = new System.Windows.Forms.ToolStripMenuItem();
		this.ChkPrintCost = new System.Windows.Forms.CheckBox();
		this.TabMaterialIssuance.SuspendLayout();
		this.TabPgMaterialIssuance.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMaterials).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabMaterialIssuance.Controls.Add(this.TabPgMaterialIssuance);
		this.TabMaterialIssuance.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabMaterialIssuance = this.TabMaterialIssuance;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabMaterialIssuance.Location = location;
		System.Windows.Forms.TabControl tabMaterialIssuance2 = this.TabMaterialIssuance;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMaterialIssuance2.Margin = margin;
		this.TabMaterialIssuance.Name = "TabMaterialIssuance";
		System.Windows.Forms.TabControl tabMaterialIssuance3 = this.TabMaterialIssuance;
		location = new System.Drawing.Point(0, 0);
		tabMaterialIssuance3.Padding = location;
		this.TabMaterialIssuance.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMaterialIssuance4 = this.TabMaterialIssuance;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabMaterialIssuance4.Size = size;
		this.TabMaterialIssuance.TabIndex = 0;
		this.TabPgMaterialIssuance.Controls.Add(this.GroupBox3);
		this.TabPgMaterialIssuance.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgMaterialIssuance = this.TabPgMaterialIssuance;
		location = new System.Drawing.Point(4, 22);
		tabPgMaterialIssuance.Location = location;
		System.Windows.Forms.TabPage tabPgMaterialIssuance2 = this.TabPgMaterialIssuance;
		margin = new System.Windows.Forms.Padding(0);
		tabPgMaterialIssuance2.Margin = margin;
		this.TabPgMaterialIssuance.Name = "TabPgMaterialIssuance";
		System.Windows.Forms.TabPage tabPgMaterialIssuance3 = this.TabPgMaterialIssuance;
		size = new System.Drawing.Size(1020, 530);
		tabPgMaterialIssuance3.Size = size;
		this.TabPgMaterialIssuance.TabIndex = 0;
		this.TabPgMaterialIssuance.Text = "Material Issuance";
		this.TabPgMaterialIssuance.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grdMaterials);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 262);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 264);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		gridEXLayout.LayoutString = resources.GetString("grdMaterials_DesignTimeLayout.LayoutString");
		this.grdMaterials.DesignTimeLayout = gridEXLayout;
		this.grdMaterials.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMaterials.EmptyRows = true;
		this.grdMaterials.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMaterials.GroupByBoxVisible = false;
		this.grdMaterials.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdMaterials;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdMaterials.Name = "grdMaterials";
		this.grdMaterials.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdMaterials;
		size = new System.Drawing.Size(999, 209);
		gridEX2.Size = size;
		this.grdMaterials.TabIndex = 4;
		this.grdMaterials.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMaterials.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdMaterials;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox2.Controls.Add(this.cmbWH);
		this.GroupBox2.Controls.Add(this.Label12);
		this.GroupBox2.Controls.Add(this.GroupBox6);
		this.GroupBox2.Controls.Add(this.UiListControlColors);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.cmbRawMaterial);
		this.GroupBox2.Controls.Add(this.txtProductName);
		this.GroupBox2.Controls.Add(this.btnLoad);
		this.GroupBox2.Controls.Add(this.txtIssueNo);
		this.GroupBox2.Controls.Add(this.txtWOQty);
		this.GroupBox2.Controls.Add(this.txtRefno);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.lblComments);
		this.GroupBox2.Controls.Add(this.txtComments);
		this.GroupBox2.Controls.Add(this.dtpIssue);
		this.GroupBox2.Controls.Add(this.cmbWorkOrder);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.Controls.Add(this.lblIssueNo);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(4, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1010, 253);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.cmbWH.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbWH;
		location = new System.Drawing.Point(586, 222);
		comboBox.Location = location;
		this.cmbWH.Name = "cmbWH";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbWH;
		size = new System.Drawing.Size(95, 21);
		comboBox2.Size = size;
		this.cmbWH.TabIndex = 5;
		System.Windows.Forms.Label label = this.Label12;
		location = new System.Drawing.Point(524, 225);
		label.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label2 = this.Label12;
		size = new System.Drawing.Size(62, 15);
		label2.Size = size;
		this.Label12.TabIndex = 57;
		this.Label12.Text = "Warehouse";
		this.GroupBox6.Controls.Add(this.GroupBox4);
		this.GroupBox6.Controls.Add(this.GroupBox1);
		this.GroupBox6.Controls.Add(this.cmbUsers);
		this.GroupBox6.Controls.Add(this.lblCode);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(515, 8);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(489, 201);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 5;
		this.GroupBox6.TabStop = false;
		this.GroupBox4.Controls.Add(this.txtQty);
		this.GroupBox4.Controls.Add(this.Label11);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.cmbColors);
		this.GroupBox4.Controls.Add(this.txtRawMaterialName);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.btnAdd);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.cmbDepts);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(188, 8);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(281, 184);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Add Raw Material";
		System.Windows.Forms.TextBox textBox = this.txtQty;
		location = new System.Drawing.Point(123, 149);
		textBox.Location = location;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox2 = this.txtQty;
		size = new System.Drawing.Size(95, 20);
		textBox2.Size = size;
		this.txtQty.TabIndex = 12;
		System.Windows.Forms.Label label3 = this.Label11;
		location = new System.Drawing.Point(15, 151);
		label3.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label4 = this.Label11;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label11.TabIndex = 36;
		this.Label11.Text = "Unit Qty";
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(15, 85);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(63, 15);
		label6.Size = size;
		this.Label10.TabIndex = 34;
		this.Label10.Text = "Color";
		this.cmbColors.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbColors;
		location = new System.Drawing.Point(123, 81);
		comboBox3.Location = location;
		this.cmbColors.Name = "cmbColors";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbColors;
		size = new System.Drawing.Size(147, 21);
		comboBox4.Size = size;
		this.cmbColors.TabIndex = 10;
		System.Windows.Forms.TextBox textBox3 = this.txtRawMaterialName;
		location = new System.Drawing.Point(123, 49);
		textBox3.Location = location;
		this.txtRawMaterialName.Name = "txtRawMaterialName";
		this.txtRawMaterialName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtRawMaterialName;
		size = new System.Drawing.Size(147, 20);
		textBox4.Size = size;
		this.txtRawMaterialName.TabIndex = 33;
		this.txtRawMaterialName.TabStop = false;
		System.Windows.Forms.Label label7 = this.Label9;
		location = new System.Drawing.Point(15, 54);
		label7.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label8 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label9.TabIndex = 32;
		this.Label9.Text = "Raw Material Name";
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(224, 147);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(46, 23);
		button2.Size = size;
		this.btnAdd.TabIndex = 13;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(15, 23);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(70, 15);
		label10.Size = size;
		this.Label5.TabIndex = 28;
		this.Label5.Text = "Raw Material";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.cmbRawMaterial;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(123, 18);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		productControl.AllowHold = false;
		productControl.AllowiWeightBarCodeScanning = false;
		productControl.ApplyLineItemFilter = false;
		productControl.BarcodeType = "";
		productControl.batchNo = "";
		productControl.ClearAfterSelection = true;
		productControl.CombinitionCode = "";
		productControl.CombinitionID = 0;
		productControl.CombinitionName = "";
		productControl.ConFactor = 1.0;
		productControl.CostPrice = 0.0;
		productControl.CustomerBarCodeEnabled = false;
		productControl.EditMask = "";
		productControl.IsLoyaltyClubItem = false;
		productControl.IsNestedBarcode = false;
		productControl.IsNewRecord = false;
		productControl.IsOneLoadLineItem = false;
		productControl.IsUserDefine = false;
		productControl.IsWeightedBarcode = false;
		productControl.KeepFocus = true;
		productControl.LastSelectedLineItem = null;
		productControl.LastSelectedSKUID = 0L;
		productControl.LineItemID = 0;
		productControl.LineItemName = "";
		productControl.NestedBarcodeID = 0L;
		productControl.NestedBarcodePackQty = 0.0;
		productControl.NewMode = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl.SessionQty = 0.0;
		productControl.SizeCode = "";
		productControl.SizeID = 0;
		productControl.SizeName = "";
		productControl.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl.Stock = 0.0;
		productControl.SupplierID = "";
		productControl.Tag = "";
		productControl.Text = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProdControl = productControl;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(147, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 9;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cmbRawMaterial.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbRawMaterial;
		location = new System.Drawing.Point(807, 219);
		comboBox5.Location = location;
		this.cmbRawMaterial.Name = "cmbRawMaterial";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbRawMaterial;
		size = new System.Drawing.Size(53, 21);
		comboBox6.Size = size;
		this.cmbRawMaterial.TabIndex = 51;
		this.cmbRawMaterial.Visible = false;
		System.Windows.Forms.Label label11 = this.Label8;
		location = new System.Drawing.Point(15, 118);
		label11.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label12 = this.Label8;
		size = new System.Drawing.Size(63, 15);
		label12.Size = size;
		this.Label8.TabIndex = 9;
		this.Label8.Text = "Department";
		this.cmbDepts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbDepts;
		location = new System.Drawing.Point(123, 115);
		comboBox7.Location = location;
		this.cmbDepts.Name = "cmbDepts";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbDepts;
		size = new System.Drawing.Size(147, 21);
		comboBox8.Size = size;
		this.cmbDepts.TabIndex = 11;
		this.GroupBox1.Controls.Add(this.UiListControlDepts);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(11, 8);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(156, 155);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Department";
		this.UiListControlDepts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControlDepts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControlDepts.BackColor = System.Drawing.Color.Transparent;
		this.UiListControlDepts.disableWhenChecked = false;
		this.UiListControlDepts.HeadingLabelName = null;
		this.UiListControlDepts.HeadingText = null;
		Candela.uiListControl uiListControlDepts = this.UiListControlDepts;
		location = new System.Drawing.Point(9, 18);
		uiListControlDepts.Location = location;
		this.UiListControlDepts.Name = "UiListControlDepts";
		this.UiListControlDepts.ShopOwnerID = null;
		this.UiListControlDepts.ShowAddNewButton = false;
		this.UiListControlDepts.ShowFilterButton = true;
		this.UiListControlDepts.ShowInverse = true;
		this.UiListControlDepts.ShowMagnifierButton = false;
		this.UiListControlDepts.ShowNoCheck = false;
		this.UiListControlDepts.ShowResetAllButton = false;
		this.UiListControlDepts.ShowSelectall = true;
		Candela.uiListControl uiListControlDepts2 = this.UiListControlDepts;
		size = new System.Drawing.Size(141, 131);
		uiListControlDepts2.Size = size;
		this.UiListControlDepts.TabIndex = 0;
		this.UiListControlDepts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.cmbUsers.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbUsers;
		location = new System.Drawing.Point(71, 171);
		comboBox9.Location = location;
		this.cmbUsers.Name = "cmbUsers";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbUsers;
		size = new System.Drawing.Size(95, 21);
		comboBox10.Size = size;
		this.cmbUsers.TabIndex = 1;
		System.Windows.Forms.Label label13 = this.lblCode;
		location = new System.Drawing.Point(9, 172);
		label13.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label14 = this.lblCode;
		size = new System.Drawing.Size(62, 15);
		label14.Size = size;
		this.lblCode.TabIndex = 47;
		this.lblCode.Text = "Dept. User";
		this.UiListControlColors.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControlColors.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControlColors.BackColor = System.Drawing.Color.Transparent;
		this.UiListControlColors.disableWhenChecked = false;
		this.UiListControlColors.HeadingLabelName = null;
		this.UiListControlColors.HeadingText = null;
		Candela.uiListControl uiListControlColors = this.UiListControlColors;
		location = new System.Drawing.Point(104, 80);
		uiListControlColors.Location = location;
		this.UiListControlColors.Name = "UiListControlColors";
		this.UiListControlColors.ShopOwnerID = null;
		this.UiListControlColors.ShowAddNewButton = false;
		this.UiListControlColors.ShowFilterButton = true;
		this.UiListControlColors.ShowInverse = true;
		this.UiListControlColors.ShowMagnifierButton = false;
		this.UiListControlColors.ShowNoCheck = false;
		this.UiListControlColors.ShowResetAllButton = false;
		this.UiListControlColors.ShowSelectall = true;
		Candela.uiListControl uiListControlColors2 = this.UiListControlColors;
		size = new System.Drawing.Size(135, 156);
		uiListControlColors2.Size = size;
		this.UiListControlColors.TabIndex = 1;
		this.UiListControlColors.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(264, 94);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(48, 17);
		label16.Size = size;
		this.Label4.TabIndex = 26;
		this.Label4.Text = "Product";
		this.txtProductName.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtProductName;
		location = new System.Drawing.Point(341, 89);
		textBox5.Location = location;
		this.txtProductName.Name = "txtProductName";
		this.txtProductName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtProductName;
		size = new System.Drawing.Size(156, 20);
		textBox6.Size = size;
		this.txtProductName.TabIndex = 32;
		this.txtProductName.TabStop = false;
		this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnLoad.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button3 = this.btnLoad;
		location = new System.Drawing.Point(899, 213);
		button3.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button4 = this.btnLoad;
		size = new System.Drawing.Size(85, 27);
		button4.Size = size;
		this.btnLoad.TabIndex = 6;
		this.btnLoad.Text = "Load";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.txtIssueNo.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtIssueNo;
		location = new System.Drawing.Point(104, 27);
		textBox7.Location = location;
		this.txtIssueNo.Name = "txtIssueNo";
		this.txtIssueNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtIssueNo;
		size = new System.Drawing.Size(132, 20);
		textBox8.Size = size;
		this.txtIssueNo.TabIndex = 0;
		this.txtIssueNo.TabStop = false;
		this.txtWOQty.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtWOQty;
		location = new System.Drawing.Point(343, 122);
		textBox9.Location = location;
		this.txtWOQty.Name = "txtWOQty";
		this.txtWOQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtWOQty;
		size = new System.Drawing.Size(156, 20);
		textBox10.Size = size;
		this.txtWOQty.TabIndex = 33;
		this.txtWOQty.TabStop = false;
		System.Windows.Forms.TextBox textBox11 = this.txtRefno;
		location = new System.Drawing.Point(343, 56);
		textBox11.Location = location;
		this.txtRefno.Name = "txtRefno";
		System.Windows.Forms.TextBox textBox12 = this.txtRefno;
		size = new System.Drawing.Size(154, 20);
		textBox12.Size = size;
		this.txtRefno.TabIndex = 3;
		System.Windows.Forms.Label label17 = this.Label6;
		location = new System.Drawing.Point(264, 60);
		label17.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label18 = this.Label6;
		size = new System.Drawing.Size(58, 15);
		label18.Size = size;
		this.Label6.TabIndex = 30;
		this.Label6.Text = "Ref #";
		System.Windows.Forms.Label label19 = this.lblComments;
		location = new System.Drawing.Point(264, 156);
		label19.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label20 = this.lblComments;
		size = new System.Drawing.Size(64, 15);
		label20.Size = size;
		this.lblComments.TabIndex = 29;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox13 = this.txtComments;
		location = new System.Drawing.Point(341, 156);
		textBox13.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox14 = this.txtComments;
		size = new System.Drawing.Size(156, 91);
		textBox14.Size = size;
		this.txtComments.TabIndex = 4;
		this.dtpIssue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpIssue;
		location = new System.Drawing.Point(343, 22);
		dateTimePicker.Location = location;
		this.dtpIssue.Name = "dtpIssue";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpIssue;
		size = new System.Drawing.Size(154, 20);
		dateTimePicker2.Size = size;
		this.dtpIssue.TabIndex = 2;
		this.cmbWorkOrder.DropDownWidth = 250;
		this.cmbWorkOrder.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbWorkOrder;
		location = new System.Drawing.Point(104, 57);
		comboBox11.Location = location;
		this.cmbWorkOrder.Name = "cmbWorkOrder";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbWorkOrder;
		size = new System.Drawing.Size(132, 21);
		comboBox12.Size = size;
		this.cmbWorkOrder.TabIndex = 0;
		System.Windows.Forms.Label label21 = this.Label7;
		location = new System.Drawing.Point(264, 126);
		label21.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label22 = this.Label7;
		size = new System.Drawing.Size(77, 15);
		label22.Size = size;
		this.Label7.TabIndex = 15;
		this.Label7.Text = "WO Color Qty";
		System.Windows.Forms.Label label23 = this.lblIssueNo;
		location = new System.Drawing.Point(21, 26);
		label23.Location = location;
		this.lblIssueNo.Name = "lblIssueNo";
		System.Windows.Forms.Label label24 = this.lblIssueNo;
		size = new System.Drawing.Size(76, 15);
		label24.Size = size;
		this.lblIssueNo.TabIndex = 12;
		this.lblIssueNo.Text = "Issue #";
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(23, 94);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(70, 15);
		label26.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "Color";
		System.Windows.Forms.Label label27 = this.Label2;
		location = new System.Drawing.Point(265, 25);
		label27.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label28 = this.Label2;
		size = new System.Drawing.Size(75, 15);
		label28.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Issue Date";
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(23, 60);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Work Order #";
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
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout2;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 56);
		gridEX3.Location = location;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX4.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 458);
		gridEX5.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(8, 20);
		uiCtrlGridBar4.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar4;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		uiCtrlGridBar5.Margin = margin;
		this.UiCtrlGridBar4.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(995, 30);
		uiCtrlGridBar6.Size = size;
		this.UiCtrlGridBar4.TabIndex = 2;
		this.UiCtrlGridBar4.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button11.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button12 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button13.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button14 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button15.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button16 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button23.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button24 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(871, 3);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 54;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnReport, this.btnNewReport });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Select Report to Print";
		this.btnReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnReport;
		size = new System.Drawing.Size(243, 22);
		toolStripMenuItem.Size = size;
		this.btnReport.Text = "Material Issuance";
		this.btnNewReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnNewReport.Name = "btnNewReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnNewReport;
		size = new System.Drawing.Size(243, 22);
		toolStripMenuItem2.Size = size;
		this.btnNewReport.Text = "Material Issuance With Attribute";
		this.ChkPrintCost.AutoSize = true;
		System.Windows.Forms.CheckBox chkPrintCost = this.ChkPrintCost;
		location = new System.Drawing.Point(796, 16);
		chkPrintCost.Location = location;
		this.ChkPrintCost.Name = "ChkPrintCost";
		System.Windows.Forms.CheckBox chkPrintCost2 = this.ChkPrintCost;
		size = new System.Drawing.Size(71, 17);
		chkPrintCost2.Size = size;
		this.ChkPrintCost.TabIndex = 9;
		this.ChkPrintCost.Text = "Print Cost";
		this.ChkPrintCost.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 733);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMaterialIssuance);
		this.KeyPreview = true;
		this.Name = "frmMaterialIssuance";
		this.Tag = "frmMaterialIssuance";
		this.Text = "Material Issuance";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabMaterialIssuance.ResumeLayout(false);
		this.TabPgMaterialIssuance.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMaterials).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[20].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[12].Visible = Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowColorColumnOnRecordTab"));
			grdAllRecords.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyMaterialGridSettings(string Condition = "")
	{
		try
		{
			grdMaterials.RootTable.Columns[0].Visible = false;
			grdMaterials.RootTable.Columns[2].Visible = false;
			grdMaterials.RootTable.Columns[4].Visible = false;
			grdMaterials.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdMaterials.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[13].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[17].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[16].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[14].Width = 70;
			grdMaterials.RootTable.Columns[14].EditType = EditType.NoEdit;
			grdMaterials.RootTable.Columns[14].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[14].Visible = btnSave.Enabled;
			grdMaterials.RootTable.Columns[13].FormatString = "";
			grdMaterials.RootTable.Columns[0].FormatString = "";
			grdMaterials.RootTable.Columns[2].FormatString = "";
			grdMaterials.RootTable.Columns[10].FormatString = "";
			grdMaterials.RootTable.Columns[11].FormatString = "";
			grdMaterials.RootTable.Columns[15].FormatString = "";
			grdMaterials.RootTable.Columns[4].FormatString = "";
			grdMaterials.RootTable.Columns[17].FormatString = "";
			grdMaterials.RootTable.Columns[16].FormatString = "";
			grdMaterials.RootTable.Columns[7].FormatString = "";
			grdMaterials.RootTable.Columns[9].FormatString = "";
			grdMaterials.RootTable.Columns[12].FormatString = "";
			grdMaterials.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdMaterials.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdMaterials.RootTable.Columns[17].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterials.RootTable.Columns[16].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterials.RootTable.Columns[13].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[11].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[15].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[9].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[10].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[12].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[17].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterials.RootTable.Columns[16].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterials.RootTable.Columns[13].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[11].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[15].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[9].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[10].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[12].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterials.RootTable.Columns[18].ButtonStyle = ButtonStyle.ButtonCell;
			grdMaterials.RootTable.Columns[18].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdMaterials.RootTable.Columns[18].ButtonText = "Delete";
			grdMaterials.RootTable.Columns[19].Visible = false;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdMaterials.RootTable.Columns[17].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdMaterials.RootTable.Columns[16].Visible = false;
			}
			grdMaterials.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdMaterials", grdMaterials);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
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
				btnLoad.Enabled = true;
				btnAdd.Enabled = true;
				btnReports.Enabled = false;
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
				btnCancel.Enabled = false;
				btnUpdate.Enabled = false;
				btnLoad.Enabled = false;
				btnAdd.Enabled = false;
				btnReports.Enabled = true;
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
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					FillModelPurchaseReturn("Delete");
					new PurchaseReturnDAL().IsValidateForDelete(mobjModelPR);
					if (objDAL.Delete(pk_id, WOID, mobjModelPR))
					{
						GetAllRecords();
						ReSetControls();
						ShowDetail();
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = objDAL.GetWorkOrders();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Work Order ID"] = 0;
			dataRow["Work Order Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbWorkOrder.DisplayMember = "Work Order Name";
			cmbWorkOrder.ValueMember = "Work Order ID";
			cmbWorkOrder.DataSource = dataTable;
			DataTable rawMaterialLienItem = new ProductCostSheetDAL().GetRawMaterialLienItem();
			cmbRawMaterial.DisplayMember = "Line Item Name";
			cmbRawMaterial.ValueMember = "Line Item ID";
			cmbRawMaterial.DataSource = rawMaterialLienItem;
			DataTable wareHouses = objDAL.GetWareHouses();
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

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				objModel = new MaterialIssuance();
				objModel.MaterialIssueID = objDAL.GetMaxMINo();
				objModel.MIPrefix = "MI-" + txtProductName.Text + "-";
				objModel.WorkOrderID = Conversions.ToInteger(cmbWorkOrder.SelectedValue);
				objModel.RefNo = txtRefno.Text;
				objModel.DeptUserID = Conversions.ToInteger(cmbUsers.SelectedValue);
				objModel.Comments = txtComments.Text;
				objModel.IssueDate = Convert.ToDateTime(dtpIssue.Value.ToString("yyyy-MM-dd hh:mm:ss tt"));
				objModel.EnteredUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EnteredDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt"));
				objModel.EditedUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EditedDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt"));
				DataTable dataTable = (DataTable)grdMaterials.DataSource;
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				List<MaterialIssuanceDetail> list = new List<MaterialIssuanceDetail>();
				foreach (DataRow row in dataTable.Rows)
				{
					objMaterialModel = new MaterialIssuanceDetail();
					double num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[15])), 0, RuntimeHelpers.GetObjectValue(row[15])));
					if (num != 0.0)
					{
						MaterialIssuanceDetail materialIssuanceDetail = objMaterialModel;
						materialIssuanceDetail.ColorID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])));
						materialIssuanceDetail.DepartmentID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])));
						materialIssuanceDetail.ExtraPercentage = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(Conversion.Val(RuntimeHelpers.GetObjectValue(row[10]))), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row[10]))));
						materialIssuanceDetail.IssueQty = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[15])), 0, RuntimeHelpers.GetObjectValue(row[15])));
						materialIssuanceDetail.RawMaterialID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])));
						materialIssuanceDetail.UnitCost = Conversion.Val(RuntimeHelpers.GetObjectValue(row[16]));
						materialIssuanceDetail.UnitQty = Conversion.Val(RuntimeHelpers.GetObjectValue(row[7]));
						materialIssuanceDetail = null;
						list.Add(objMaterialModel);
					}
				}
				objModel.ListOfMIDetail = list;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			objDAL = new MaterialIssuanceDAL();
			DataTable all = objDAL.GetAll();
			grdAllRecords.DataSource = null;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			grdAllRecords_SelectionChanged(null, null);
			grdAllRecords.Enabled = true;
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

	public void FillModelPurchaseReturn(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		try
		{
			mobjModelPR = new SuppPurchaseReturn();
			SuppPurchaseReturn suppPurchaseReturn = mobjModelPR;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
			{
				suppPurchaseReturn.shop_id = shop_id;
				suppPurchaseReturn.return_batchno = batch_no;
				suppPurchaseReturn.return_id = objDAL.GetReturnID(suppPurchaseReturn.shop_id, suppPurchaseReturn.return_batchno);
			}
			else
			{
				suppPurchaseReturn.shop_id = Conversions.ToInteger(cmbWH.SelectedValue);
				suppPurchaseReturn.return_id = 0;
				suppPurchaseReturn.return_batchno = checked((int)Math.Round(CommonDAL.GetNextBatchNo(suppPurchaseReturn.shop_id, global::Utility.Utility.EnumTransactionType.Return)));
			}
			suppPurchaseReturn.invoice_id = Conversions.ToString(0);
			suppPurchaseReturn.IsAssembly = false;
			suppPurchaseReturn.return_no = Conversions.ToString(suppPurchaseReturn.return_batchno);
			suppPurchaseReturn.return_date = dtpIssue.Value;
			suppPurchaseReturn.prev_return_date = CBOCollectionDAL.GetServerDateTime().Date;
			suppPurchaseReturn.supplier_id = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("ProductionSupplier"));
			suppPurchaseReturn.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
			suppPurchaseReturn.comments = "Material Issuance " + suppPurchaseReturn.return_no;
			dataTable = (DataTable)grdMaterials.DataSource;
			DataTable dataTable4 = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
			{
				foreach (DataColumn column in dataTable.Columns)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.ColumnName, "Raw Material ID", TextCompare: false) != 0)
					{
						dataTable4.Columns.Add(column.ColumnName);
						dataTable4.AcceptChanges();
						continue;
					}
					column.ColumnName = "RawMaterialID";
					dataTable.AcceptChanges();
					dataTable4.Columns.Add("RawMaterialID");
					dataTable4.AcceptChanges();
				}
				foreach (DataRow row in dataTable.Rows)
				{
					int rawmaterialid = Conversions.ToInteger(row["RawMaterialID"]);
					double itemIssueQty = objDAL.GetItemIssueQty(pk_id, rawmaterialid);
					row["Issue Qty"] = itemIssueQty;
					dataTable.AcceptChanges();
				}
				foreach (DataRow row2 in dataTable.Rows)
				{
					DataRow[] array = dataTable4.Select("(RawMaterialID) = " + row2["RawMaterialID"].ToString());
					if (array.Length <= 0)
					{
						dataTable4.ImportRow(row2);
						dataTable4.AcceptChanges();
					}
				}
				dataTable4.Columns[4].ColumnName = "Raw Material ID";
				dataTable4.AcceptChanges();
				FillDetailPurchaseReturn(ref mobjModelPR, dataTable4, "New", "Delete");
			}
			else
			{
				FillDetailPurchaseReturn(ref mobjModelPR, dataTable, "New");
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

	public void FillDetailPurchaseReturn(ref SuppPurchaseReturn mObjModel, DataTable dtSet, string RowState, string Condition = "")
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
					suppPurchaseReturn.ProInv.transaction_date = suppPurchaseReturn.return_date;
					suppPurchaseReturn.ProInv.shop_id = Conversions.ToInteger(cmbWH.SelectedValue);
					suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][4]));
					suppPurchaseReturn.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][15])), intQtyRound) * -1.0;
					suppPurchaseReturn.ProInv.comments = string.Empty;
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					suppPurchaseReturn.ProInv.N_Rate = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][16])), intValueRound);
					suppPurchaseReturn.ProInv.product_ref_no = "";
					suppPurchaseReturn.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn.ProInv.Purchase_factor = 1.0;
					suppPurchaseReturn.ProInv.price = new GoodsTransferToDepartmentDAL().GetProductPrice(suppPurchaseReturn.ProInv.Product_Item_ID);
					string commandText = "SELECT     isnull(Avg_Cost_Price,0) FROM tblProductItem WHERE (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID) + ")  ";
					suppPurchaseReturn.ProInv.Product_Unit_Price = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					suppPurchaseReturn.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][16])), intValueRound);
					suppPurchaseReturn.ProInv.pro_Weight = 0;
					suppPurchaseReturn.ProInv.RowState = RowState;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
					{
						suppPurchaseReturn.ProInv.comments = "Production Backend Purchase Return";
						suppPurchaseReturn.ProInv.Old_transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][15])), intQtyRound) * -1.0;
					}
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
					mObjModel.return_amount = suppPurchaseReturn.return_amount + suppPurchaseReturn.ProInv.Gross_Unit_Price * suppPurchaseReturn.ProInv.transfer_quantity;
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

	public void FillModelAutoGTN(string Condition = "")
	{
		try
		{
			mobjModelGTN = new GoodsTransferToDepartment();
			GoodsTransferToDepartment goodsTransferToDepartment = mobjModelGTN;
			goodsTransferToDepartment.GTNPrefix = "GTN-";
			goodsTransferToDepartment.GTNNo = new GoodsTransferToDepartmentDAL().GetMaxGTNNo();
			goodsTransferToDepartment.WareHouseId = 0;
			goodsTransferToDepartment.isBPair = false;
			goodsTransferToDepartment.RefNo = string.Empty;
			goodsTransferToDepartment.DispatchDeptId = 0;
			goodsTransferToDepartment.ReceiveDeptId = objDAL.GetFirstDeptofWO(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
			goodsTransferToDepartment.GTNStatus = "Receive";
			goodsTransferToDepartment.IsDispatch = true;
			goodsTransferToDepartment.isLastDept = false;
			goodsTransferToDepartment.WorkOrderId = Conversions.ToInteger(cmbWorkOrder.SelectedValue);
			goodsTransferToDepartment.TransferDate = dtpIssue.Value.Date;
			goodsTransferToDepartment.Comments = "Auto GTN From Material Issuance";
			goodsTransferToDepartment.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
			goodsTransferToDepartment.EnteredDate = DateTime.Now;
			FillModelGTNDetail(ref mobjModelGTN);
			goodsTransferToDepartment = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelGTNDetail(ref GoodsTransferToDepartment mobjModelGTN)
	{
		checked
		{
			try
			{
				DataTable gTNdatafromWorkORder = objDAL.GetGTNdatafromWorkORder(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				GoodsTransferToDepartment goodsTransferToDepartment = mobjModelGTN;
				int num = gTNdatafromWorkORder.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					goodsTransferToDepartment.GTDetail = new GoodsTransferToDepartmentDetails();
					goodsTransferToDepartment.GTDetail.ProductItemId = Conversions.ToInteger(gTNdatafromWorkORder.Rows[num2][0]);
					goodsTransferToDepartment.GTDetail.ColorId = Conversions.ToInteger(gTNdatafromWorkORder.Rows[num2][1]);
					goodsTransferToDepartment.GTDetail.SizeId = Conversions.ToInteger(gTNdatafromWorkORder.Rows[num2][2]);
					goodsTransferToDepartment.GTDetail.ColorQty = Conversions.ToInteger(gTNdatafromWorkORder.Rows[num2][3]);
					goodsTransferToDepartment.GTDetail.AlreadyTransferQty = 0;
					goodsTransferToDepartment.GTDetail.QtyToTransfer = Conversions.ToInteger(gTNdatafromWorkORder.Rows[num2][3]);
					goodsTransferToDepartment.GTDetailList.Add(goodsTransferToDepartment.GTDetail);
					num2++;
				}
				goodsTransferToDepartment = null;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(cmbWorkOrder.SelectedValue == null, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbWorkOrder.SelectedValue, 0, TextCompare: false))))
				{
					int workOrderID = objDAL.GetWorkOrderID(cmbWorkOrder.Text);
					if (objDAL.IsValidateForDeleteGTN(workOrderID))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("GTN exists against this Work Order ");
						result = false;
					}
					else
					{
						if (!objDAL.IsValidateForDeleteReturn(workOrderID))
						{
							goto IL_0120;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Material Return exists against this Work Order ");
						result = false;
					}
				}
				else if (objDAL.IsValidateForDeleteGTN(Conversions.ToInteger(cmbWorkOrder.SelectedValue)))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("GTN exists against this Work Order ");
					result = false;
				}
				else
				{
					if (!objDAL.IsValidateForDeleteReturn(Conversions.ToInteger(cmbWorkOrder.SelectedValue)))
					{
						goto IL_0120;
					}
					ModUtlGlobalFunctions.ShowValidationMessage("Material Return exists against this Work Order ");
					result = false;
				}
			}
			else
			{
				DataTable dataTable = (DataTable)cmbWH.DataSource;
				if (dataTable.Rows.Count == 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Define non-replicated Warehouse to issue Materials.");
					cmbWH.Focus();
					result = false;
				}
				else if (cmbWH.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Warehouse");
					cmbWH.Focus();
					result = false;
				}
				else if (cmbWorkOrder.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Work Order");
					cmbWorkOrder.Focus();
					result = false;
				}
				else if ((cmbUsers.SelectedIndex <= 0) | (cmbUsers.DataSource == null))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select User to issue Raw Material");
					cmbUsers.Focus();
					result = false;
				}
				else if (grdMaterials.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					result = false;
				}
				else
				{
					try
					{
						if (checked((int)Math.Round(Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ProductionSupplier")))) != 0)
						{
							goto end_IL_0282;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Please select the Production supplier from Production configuration");
						result = false;
						goto end_IL_0002;
						end_IL_0282:;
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
					double num = 0.0;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Required quantity for following item is not available at shop");
					bool flag = true;
					GridEXRow[] rows = grdMaterials.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(Conversions.ToInteger(cmbWH.SelectedValue), Conversions.ToLong(gridEXRow.Cells[4].Text));
						if (currentSKUStock <= 0.0)
						{
							stringBuilder.AppendLine(" (" + gridEXRow.Cells[6].Text + ")");
							flag = false;
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(currentSKUStock, gridEXRow.Cells[15].Value, TextCompare: false))
						{
							stringBuilder.AppendLine(" (" + gridEXRow.Cells[6].Text + ")");
							flag = false;
						}
						num += Convert.ToDouble(gridEXRow.Cells[15].Text);
					}
					if (num <= 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Raw Materials issue Qty cannot be zero");
						result = false;
					}
					else
					{
						if (stringBuilder.Length <= 0)
						{
							goto IL_04db;
						}
						if (mobjControlList["AllowNegativeInvOnMI"] == null)
						{
							if (flag)
							{
								goto IL_04db;
							}
							ModUtlGlobalFunctions.ShowValidationMessage(stringBuilder.ToString());
							result = false;
						}
						else
						{
							if (flag)
							{
								goto IL_04db;
							}
							stringBuilder.AppendLine("");
							stringBuilder.AppendLine("Do you want to continue?");
							if (ModUtlGlobalFunctions.ShowConfirmationMessage(stringBuilder.ToString(), MessageBoxDefaultButton.Button2) != DialogResult.No)
							{
								goto IL_04db;
							}
							result = false;
						}
					}
				}
			}
			goto end_IL_0002;
			IL_04db:
			FillModel();
			FillModelPurchaseReturn();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				new PurchaseReturnDAL().IsValidateForSave(ref mobjModelPR);
			}
			if (objDAL.IsFirstGTN(Conversions.ToInteger(cmbWorkOrder.SelectedValue)))
			{
				FillModelAutoGTN();
			}
			result = true;
			goto end_IL_0002;
			IL_0120:
			if ((grdMaterials.RowCount <= 0) & (TabMaterialIssuance.SelectedIndex == 0))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("You have deleted some items from grid. Kindly load this record again and then delete.");
				result = false;
			}
			else
			{
				result = true;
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtIssueNo.Text = string.Empty;
			UiListControlColors.ListItem.DataSource = null;
			txtRefno.Text = string.Empty;
			txtProductName.Text = string.Empty;
			txtWOQty.Text = string.Empty;
			txtComments.Text = string.Empty;
			dtpIssue.Value = DateTime.Now;
			UiListControlDepts.ListItem.DataSource = null;
			cmbUsers.DataSource = null;
			grdMaterials.DataSource = null;
			txtRawMaterialName.Text = string.Empty;
			cmbDepts.DataSource = null;
			cmbColors.DataSource = null;
			UiCtrlProductCode1.txtProductCode.Text = string.Empty;
			txtQty.Text = string.Empty;
			cmbWorkOrder.SelectedIndex = 0;
			cmbWorkOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
			pk_id = 0;
			shop_id = 0;
			batch_no = 0;
			TabMaterialIssuance.SelectTab(0);
			cmbWH.SelectedValue = Conversion.Val(new ProductionConfigurationDAL().GetProductionConfigurationValue("ConfiguredWarehouse"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("WarehouseLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0)
			{
				cmbWH.Enabled = false;
			}
			else
			{
				cmbWH.Enabled = true;
			}
			cmbUsers.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			grdMaterials.RootTable.Columns[14].Visible = btnSave.Enabled;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.New, "BackEndSaveValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						mobjModelPR.User = ModUtlVariables.gObjUserInfo;
						if (objDAL.Add(objModel, mobjModelPR, mobjModelGTN))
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[2].Value, objModel.MaterialIssueID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2++;
							}
							ShowDetail();
							ReSetControls(Conversions.ToString(0));
							ApplyGridSettings();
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

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmMaterialIssuance_Activated(object sender, EventArgs e)
	{
	}

	private void frmMaterialIssuance_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			ApplyGridSettings();
			ApplyMaterialGridSettings();
			cmbUsers.DataSource = null;
			cmbUsers.Text = string.Empty;
			cmbWorkOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbWorkOrder_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbWorkOrder.SelectedIndex > 0)
			{
				grdMaterials.DataSource = null;
				txtRefno.Text = string.Empty;
				txtWOQty.Text = string.Empty;
				txtComments.Text = string.Empty;
				dtpIssue.Value = DateTime.Now;
				UiCtrlProductCode1.txtProductCode.Text = string.Empty;
				txtRawMaterialName.Text = string.Empty;
				txtQty.Text = string.Empty;
				DataRow workOrderProduct = objDAL.GetWorkOrderProduct(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				txtProductName.Text = workOrderProduct[0].ToString();
				txtProductName.Tag = Conversion.Val(workOrderProduct[1].ToString());
				DataTable dataTable = new DataTable();
				dataTable = objDAL.GetWorkOrderDepartments(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				DataRow dataRow = dataTable.NewRow();
				dataRow["Department ID"] = 0;
				dataRow["Work Order Departments"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbDepts.DisplayMember = "Work Order Departments";
				cmbDepts.ValueMember = "Department ID";
				cmbDepts.DataSource = dataTable;
				DataTable dataTable2 = new DataTable();
				dataTable2 = objDAL.GetWorkOrderColors(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["Color ID"] = 0;
				dataRow2["Work Order Colors"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable2.Rows.InsertAt(dataRow2, 0);
				cmbColors.DisplayMember = "Work Order Colors";
				cmbColors.ValueMember = "Color ID";
				cmbColors.DataSource = dataTable2;
				DataTable dataTable3 = new DataTable();
				dataTable3 = objDAL.GetWorkOrderColors(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				UiListControlColors.ListItem.ValueMember = "Color ID";
				UiListControlColors.ListItem.DisplayMember = "Work Order Colors";
				UiListControlColors.ListItem.DataSource = dataTable3;
				UiListControlColors.Select();
				DataTable dataTable4 = new DataTable();
				dataTable4 = objDAL.GetWorkOrderDepartments(Conversions.ToInteger(cmbWorkOrder.SelectedValue));
				UiListControlDepts.ListItem.ValueMember = "Department ID";
				UiListControlDepts.ListItem.DisplayMember = "Work Order Departments";
				UiListControlDepts.ListItem.DataSource = dataTable4;
				UiListControlDepts.Select();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
				{
					Delete();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.RowCount > 0)
					{
						ShowDetail();
						ApplyMaterialGridSettings();
					}
					else
					{
						ReSetControls(Conversions.ToString(0));
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
				{
					Close();
				}
			}
			ApplyGridSettings();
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
			objModel = null;
		}
	}

	private void PrintInvoice(int MIID, int ShopID)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			flag = (ChkPrintCost.Checked ? true : false);
			hashtable.Add("ReportPath", "\\Production\\rptMaterialIssue.rpt");
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("@QtyRound", intQtyRound);
			hashtable.Add("@ValueRound", intValueRound);
			hashtable.Add("@MIID", MIID);
			hashtable.Add("@shop_id", ShopID);
			hashtable.Add("@PrintCost", flag);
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

	private void UiListControlDepts_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (UiListControlDepts.SelectedIDs.Length > 0)
			{
				DataTable all = new DeptUsersDAL().GetAll();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, " [Department Id] in (" + e.IDs + ")");
				DataTable dataTable = filterDataFromDataTable.ToTable();
				DataRow dataRow = dataTable.NewRow();
				dataRow["User ID"] = 0;
				dataRow["User Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbUsers.DataSource = null;
				cmbUsers.DataSource = dataTable;
				cmbUsers.DisplayMember = "User Name";
				cmbUsers.ValueMember = "User ID";
			}
			else
			{
				cmbUsers.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoad_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (cmbWorkOrder.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Work order to Load Raw Materials");
					return;
				}
				if (cmbWH.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Warehouse to Load Raw Materials");
					return;
				}
				if (UiListControlColors.SelectedIDs.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Color");
					UiListControlColors.Focus();
					return;
				}
				DataTable dataTable = (DataTable)grdMaterials.DataSource;
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				if ((dataTable.Constraints.Count == 0) & (dataTable.Rows.Count > 0))
				{
					dataTable.PrimaryKey = new DataColumn[3]
					{
						dataTable.Columns["Raw Material ID"],
						dataTable.Columns["Department ID"],
						dataTable.Columns["Color ID"]
					};
				}
				try
				{
					dataTable2 = objDAL.GetRawMaterialData(Conversions.ToInteger(cmbWorkOrder.SelectedValue), UiListControlColors.SelectedIDs, UiListControlDepts.SelectedIDs, Conversions.ToInteger(cmbWH.SelectedValue));
					if (grdMaterials.RowCount > 0)
					{
						DataRow[] array = dataTable.Select("[Color ID] in ( " + UiListControlColors.SelectedIDs + ")");
						int num = 0;
						num = dataTable.Rows.Count - 1;
						int num2 = 0;
						if (array.Length > 0)
						{
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Already added Material against this color will be Deleted. Do You want to continue??", MessageBoxDefaultButton.Button1);
							}
							switch (dialogResult)
							{
							case DialogResult.Yes:
							{
								int num3 = num;
								int num4 = 0;
								while (true)
								{
									int num5 = num4;
									int num6 = num3;
									if (num5 > num6)
									{
										break;
									}
									DataRow dataRow = dataTable.Rows[num2];
									if (UiListControlColors.SelectedIDs.Contains(Conversions.ToString(dataRow["Color ID"])))
									{
										dataTable.Rows.Remove(dataRow);
										if (dataTable.Rows.Count == 0)
										{
											break;
										}
									}
									else
									{
										num2++;
									}
									num4++;
								}
								break;
							}
							case DialogResult.No:
								return;
							}
						}
						dataTable.AcceptChanges();
					}
					dataTable.Merge(dataTable2);
					if (Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ApplyRoundingOnMI")))
					{
						int num7 = dataTable.Rows.Count - 1;
						int num8 = 0;
						while (true)
						{
							int num9 = num8;
							int num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							string left = dataTable.Rows[num8]["Size"].ToString();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "999", TextCompare: false) != 0)
							{
								DataRow dataRow2 = dataTable.Rows[num8];
								Type typeFromHandle = typeof(Math);
								object[] array2 = new object[3];
								object[] array3 = array2;
								DataRow dataRow3 = dataTable.Rows[num8];
								DataRow dataRow4 = dataRow3;
								string columnName = "WO Qty";
								array3[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
								array2[1] = 0;
								array2[2] = MidpointRounding.AwayFromZero;
								object[] array4 = array2;
								object[] arguments = array4;
								bool[] array5 = new bool[3] { true, false, false };
								object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array5);
								if (array5[0])
								{
									dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
								}
								dataRow2["WO Qty"] = RuntimeHelpers.GetObjectValue(obj);
								DataRow dataRow5 = dataTable.Rows[num8];
								Type typeFromHandle2 = typeof(Math);
								array4 = new object[3];
								object[] array6 = array4;
								dataRow3 = dataTable.Rows[num8];
								DataRow dataRow6 = dataRow3;
								columnName = "Extra Qty";
								array6[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
								array4[1] = 0;
								array4[2] = MidpointRounding.AwayFromZero;
								array2 = array4;
								object[] arguments2 = array2;
								array5 = new bool[3] { true, false, false };
								object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array5);
								if (array5[0])
								{
									dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								dataRow5["Extra Qty"] = RuntimeHelpers.GetObjectValue(obj2);
								DataRow dataRow7 = dataTable.Rows[num8];
								Type typeFromHandle3 = typeof(Math);
								array4 = new object[3];
								object[] array7 = array4;
								dataRow3 = dataTable.Rows[num8];
								DataRow dataRow8 = dataRow3;
								columnName = "Total Qty";
								array7[0] = RuntimeHelpers.GetObjectValue(dataRow8[columnName]);
								array4[1] = 0;
								array4[2] = MidpointRounding.AwayFromZero;
								array2 = array4;
								object[] arguments3 = array2;
								array5 = new bool[3] { true, false, false };
								object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array5);
								if (array5[0])
								{
									dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								dataRow7["Total Qty"] = RuntimeHelpers.GetObjectValue(obj3);
								DataRow dataRow9 = dataTable.Rows[num8];
								Type typeFromHandle4 = typeof(Math);
								array4 = new object[3];
								object[] array8 = array4;
								dataRow3 = dataTable.Rows[num8];
								DataRow dataRow10 = dataRow3;
								columnName = "Already Issued Qty";
								array8[0] = RuntimeHelpers.GetObjectValue(dataRow10[columnName]);
								array4[1] = 0;
								array4[2] = MidpointRounding.AwayFromZero;
								array2 = array4;
								object[] arguments4 = array2;
								array5 = new bool[3] { true, false, false };
								object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array5);
								if (array5[0])
								{
									dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								dataRow9["Already Issued Qty"] = RuntimeHelpers.GetObjectValue(obj4);
								DataRow dataRow11 = dataTable.Rows[num8];
								Type typeFromHandle5 = typeof(Math);
								array4 = new object[3];
								object[] array9 = array4;
								dataRow3 = dataTable.Rows[num8];
								DataRow dataRow12 = dataRow3;
								columnName = "Issue Qty";
								array9[0] = RuntimeHelpers.GetObjectValue(dataRow12[columnName]);
								array4[1] = 0;
								array4[2] = MidpointRounding.AwayFromZero;
								array2 = array4;
								object[] arguments5 = array2;
								array5 = new bool[3] { true, false, false };
								object obj5 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array5);
								if (array5[0])
								{
									dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								dataRow11["Issue Qty"] = RuntimeHelpers.GetObjectValue(obj5);
							}
							num8++;
						}
					}
					dataTable.AcceptChanges();
					grdMaterials.DataSource = dataTable;
					grdMaterials.RetrieveStructure();
					ApplyMaterialGridSettings();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdMaterials_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			GridEXRow currentRow = grdMaterials.CurrentRow;
			if (!e.Column.Caption.Equals("Issue Qty"))
			{
				return;
			}
			double num = Conversion.Val(currentRow.Cells["Issue Qty"].Value.ToString());
			double num2 = Conversion.Val(currentRow.Cells["Already Issued Qty"].Value.ToString());
			double num3 = Conversion.Val(currentRow.Cells["Total Qty"].Value.ToString());
			if (!(num + num2 > num3))
			{
				return;
			}
			if (mobjControlList["AllowExcessQtyOnMI"] == null)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Issuance of excess quantity is not allowed");
				currentRow.Cells["Issue Qty"].Value = num3 - num2;
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("You are going to issue excess Qty than allowed. Do you want to continue?", MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.No)
			{
				currentRow.Cells["Issue Qty"].Value = num3 - num2;
			}
			currentRow.Cells["Total Cost"].Value = Conversion.Val(currentRow.Cells["Issue Qty"].Value.ToString()) * Conversion.Val(currentRow.Cells["Unit Cost"].Value.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			if (dataTable.Rows.Count == 0)
			{
				grdMaterials.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (cmbWorkOrder.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Work Order First");
				cmbWorkOrder.Focus();
				UiCtrlProductCode1.txtProductCode.Text = string.Empty;
			}
			else
			{
				txtRawMaterialName.Text = UiCtrlProductCode1.ProductName;
				txtRawMaterialName.Tag = UiCtrlProductCode1.ProductItemID;
				UiCtrlProductCode1.txtProductCode.Text = UiCtrlProductCode1.ProductCode;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode1.txtProductCode.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Raw Material First");
					UiCtrlProductCode1.Focus();
					return;
				}
				if (cmbDepts.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Department First");
					cmbDepts.Focus();
					return;
				}
				if (cmbColors.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Color First");
					cmbColors.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Unit Quantity for Raw Material");
					txtQty.Focus();
					return;
				}
				if (!Versioned.IsNumeric(txtQty.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Unit Quantity in Numbers");
					txtQty.Text = string.Empty;
					txtQty.Focus();
					return;
				}
				if (cmbWH.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Warehouse to Load Raw Materials");
					return;
				}
				DataTable dataTable = (DataTable)grdMaterials.DataSource;
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				if (dataTable.Rows.Count <= 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(decimal);
					dataColumn.ColumnName = "Color ID";
					dataTable.Columns.Add(dataColumn);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(string);
					dataColumn2.ColumnName = "Color";
					dataTable.Columns.Add(dataColumn2);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(decimal);
					dataColumn3.ColumnName = "Department ID";
					dataTable.Columns.Add(dataColumn3);
					DataColumn dataColumn4 = new DataColumn();
					dataColumn4.DataType = typeof(string);
					dataColumn4.ColumnName = "Department Name";
					dataTable.Columns.Add(dataColumn4);
					DataColumn dataColumn5 = new DataColumn();
					dataColumn5.DataType = typeof(decimal);
					dataColumn5.ColumnName = "Raw Material ID";
					dataTable.Columns.Add(dataColumn5);
					DataColumn dataColumn6 = new DataColumn();
					dataColumn6.DataType = typeof(string);
					dataColumn6.ColumnName = "Raw Material Name";
					dataTable.Columns.Add(dataColumn6);
					DataColumn dataColumn7 = new DataColumn();
					dataColumn7.DataType = typeof(string);
					dataColumn7.ColumnName = "Raw Material Code";
					dataTable.Columns.Add(dataColumn7);
					DataColumn dataColumn8 = new DataColumn();
					dataColumn8.DataType = typeof(decimal);
					dataColumn8.ColumnName = "Unit Qty";
					dataTable.Columns.Add(dataColumn8);
					DataColumn dataColumn9 = new DataColumn();
					dataColumn9.DataType = typeof(string);
					dataColumn9.ColumnName = "UOM";
					dataTable.Columns.Add(dataColumn9);
					DataColumn dataColumn10 = new DataColumn();
					dataColumn10.DataType = typeof(decimal);
					dataColumn10.ColumnName = "WO Qty";
					dataTable.Columns.Add(dataColumn10);
					DataColumn dataColumn11 = new DataColumn();
					dataColumn11.DataType = typeof(decimal);
					dataColumn11.ColumnName = "Extra %";
					dataTable.Columns.Add(dataColumn11);
					DataColumn dataColumn12 = new DataColumn();
					dataColumn12.DataType = typeof(decimal);
					dataColumn12.ColumnName = "Extra Qty";
					dataTable.Columns.Add(dataColumn12);
					DataColumn dataColumn13 = new DataColumn();
					dataColumn13.DataType = typeof(decimal);
					dataColumn13.ColumnName = "Total Qty";
					dataTable.Columns.Add(dataColumn13);
					DataColumn dataColumn14 = new DataColumn();
					dataColumn14.DataType = typeof(decimal);
					dataColumn14.ColumnName = "Already Issued Qty";
					dataTable.Columns.Add(dataColumn14);
					DataColumn dataColumn15 = new DataColumn();
					dataColumn15.DataType = typeof(decimal);
					dataColumn15.ColumnName = "Stock";
					dataTable.Columns.Add(dataColumn15);
					DataColumn dataColumn16 = new DataColumn();
					dataColumn16.DataType = typeof(decimal);
					dataColumn16.ColumnName = "Issue Qty";
					dataTable.Columns.Add(dataColumn16);
					DataColumn dataColumn17 = new DataColumn();
					dataColumn17.DataType = typeof(decimal);
					dataColumn17.ColumnName = "Unit Cost";
					dataTable.Columns.Add(dataColumn17);
					DataColumn dataColumn18 = new DataColumn();
					dataColumn18.DataType = typeof(decimal);
					dataColumn18.ColumnName = "Total Cost";
					dataTable.Columns.Add(dataColumn18);
					DataColumn dataColumn19 = new DataColumn();
					dataColumn19.DataType = typeof(string);
					dataColumn19.ColumnName = "Delete";
					dataTable.Columns.Add(dataColumn19);
					DataColumn dataColumn20 = new DataColumn();
					dataColumn20.DataType = typeof(string);
					dataColumn20.ColumnName = "Size";
					dataTable.Columns.Add(dataColumn20);
				}
				if (dataTable.Constraints.Count == 0)
				{
					UniqueConstraint constraint = new UniqueConstraint(new DataColumn[3]
					{
						dataTable.Columns["Raw Material ID"],
						dataTable.Columns["Department ID"],
						dataTable.Columns["Color ID"]
					});
					dataTable.Constraints.Add(constraint);
				}
				DataRow dataRow = dataTable.NewRow();
				dataRow["Color ID"] = Conversion.Val(RuntimeHelpers.GetObjectValue(cmbColors.SelectedValue));
				dataRow["Color"] = cmbColors.Text;
				dataRow["Department ID"] = Conversion.Val(RuntimeHelpers.GetObjectValue(cmbDepts.SelectedValue));
				dataRow["Department Name"] = cmbDepts.Text;
				dataRow["Raw Material ID"] = Conversion.Val(RuntimeHelpers.GetObjectValue(txtRawMaterialName.Tag));
				dataRow["Raw Material Name"] = txtRawMaterialName.Text;
				dataRow["Raw Material Code"] = UiCtrlProductCode1.txtProductCode.Text;
				dataRow["Unit Qty"] = Conversion.Val(txtQty.Text.ToString());
				object value = Conversion.Val(RuntimeHelpers.GetObjectValue(txtRawMaterialName.Tag));
				string uOM = GetUOM(Conversions.ToInteger(value));
				dataRow["UOM"] = uOM;
				dataRow["WO Qty"] = Conversion.Val(txtWOQty.Text.ToString()) * Conversion.Val(txtQty.Text.ToString());
				dataRow["Extra %"] = objDAL.GetMIVariance(Conversions.ToInteger(cmbDepts.SelectedValue));
				Type typeFromHandle = typeof(Math);
				object[] array = new object[2]
				{
					Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(objDAL.GetMIVariance(Conversions.ToInteger(cmbDepts.SelectedValue)), dataRow["WO Qty"]), 100),
					intQtyRound
				};
				object[] arguments = array;
				bool[] array2 = new bool[2] { false, true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
				if (array2[1])
				{
					intQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				dataRow["Extra Qty"] = Strings.Format(RuntimeHelpers.GetObjectValue(obj), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				dataRow["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["Extra Qty"], dataRow["WO Qty"]);
				dataRow["Stock"] = objDAL.GetAvailStock((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(txtRawMaterialName.Tag))), Conversions.ToInteger(cmbWH.SelectedValue));
				dataRow["Already Issued Qty"] = objDAL.getIssueQty(Conversions.ToInteger(cmbWorkOrder.SelectedValue), Conversions.ToInteger(txtRawMaterialName.Tag), Conversions.ToInteger(cmbColors.SelectedValue), Conversions.ToInteger(cmbDepts.SelectedValue));
				dataRow["Issue Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow["Total Qty"], dataRow["Already Issued Qty"]);
				dataRow["Unit Cost"] = Strings.Format(Math.Round(UiCtrlProductCode1.CostPrice, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
				dataRow["Total Cost"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow["Issue Qty"], dataRow["Unit Cost"]);
				dataRow["Delete"] = string.Empty;
				dataRow["Size"] = UiCtrlProductCode1.SizeName;
				try
				{
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowValidationMessage("Duplicate Raw Materials against a color and department Could not be Entered");
					ProjectData.ClearProjectError();
					return;
				}
				if (Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ApplyRoundingOnMI")))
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
						string left = dataTable.Rows[num2]["Size"].ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Default", TextCompare: false) != 0)
						{
							DataRow dataRow2 = dataTable.Rows[num2];
							Type typeFromHandle2 = typeof(Math);
							array = new object[3];
							object[] array3 = array;
							DataRow dataRow3 = dataTable.Rows[num2];
							DataRow dataRow4 = dataRow3;
							string columnName = "WO Qty";
							array3[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							object[] array4 = array;
							object[] arguments2 = array4;
							array2 = new bool[3] { true, true, false };
							object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow2["WO Qty"] = RuntimeHelpers.GetObjectValue(obj2);
							DataRow dataRow5 = dataTable.Rows[num2];
							Type typeFromHandle3 = typeof(Math);
							array = new object[3];
							object[] array5 = array;
							dataRow3 = dataTable.Rows[num2];
							DataRow dataRow6 = dataRow3;
							columnName = "Extra Qty";
							array5[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							array4 = array;
							object[] arguments3 = array4;
							array2 = new bool[3] { true, true, false };
							object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow5["Extra Qty"] = RuntimeHelpers.GetObjectValue(obj3);
							DataRow dataRow7 = dataTable.Rows[num2];
							Type typeFromHandle4 = typeof(Math);
							array = new object[3];
							object[] array6 = array;
							dataRow3 = dataTable.Rows[num2];
							DataRow dataRow8 = dataRow3;
							columnName = "Total Qty";
							array6[0] = RuntimeHelpers.GetObjectValue(dataRow8[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							array4 = array;
							object[] arguments4 = array4;
							array2 = new bool[3] { true, true, false };
							object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow7["Total Qty"] = RuntimeHelpers.GetObjectValue(obj4);
							DataRow dataRow9 = dataTable.Rows[num2];
							Type typeFromHandle5 = typeof(Math);
							array = new object[3];
							object[] array7 = array;
							dataRow3 = dataTable.Rows[num2];
							DataRow dataRow10 = dataRow3;
							columnName = "Already Issued Qty";
							array7[0] = RuntimeHelpers.GetObjectValue(dataRow10[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							array4 = array;
							object[] arguments5 = array4;
							array2 = new bool[3] { true, true, false };
							object obj5 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow9["Already Issued Qty"] = RuntimeHelpers.GetObjectValue(obj5);
							DataRow dataRow11 = dataTable.Rows[num2];
							Type typeFromHandle6 = typeof(Math);
							array = new object[3];
							object[] array8 = array;
							dataRow3 = dataTable.Rows[num2];
							DataRow dataRow12 = dataRow3;
							columnName = "Stock";
							array8[0] = RuntimeHelpers.GetObjectValue(dataRow12[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							array4 = array;
							object[] arguments6 = array4;
							array2 = new bool[3] { true, true, false };
							object obj6 = NewLateBinding.LateGet(null, typeFromHandle6, "Round", arguments6, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow11["Stock"] = RuntimeHelpers.GetObjectValue(obj6);
							DataRow dataRow13 = dataTable.Rows[num2];
							Type typeFromHandle7 = typeof(Math);
							array = new object[3];
							object[] array9 = array;
							dataRow3 = dataTable.Rows[num2];
							DataRow dataRow14 = dataRow3;
							columnName = "Issue Qty";
							array9[0] = RuntimeHelpers.GetObjectValue(dataRow14[columnName]);
							array[1] = global::Utility.Utility.gintQtyRound;
							array[2] = MidpointRounding.AwayFromZero;
							array4 = array;
							object[] arguments7 = array4;
							array2 = new bool[3] { true, true, false };
							object obj7 = NewLateBinding.LateGet(null, typeFromHandle7, "Round", arguments7, null, null, array2);
							if (array2[0])
							{
								dataRow3[columnName] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array2[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							dataRow13["Issue Qty"] = RuntimeHelpers.GetObjectValue(obj7);
						}
						num2++;
					}
				}
				dataTable.AcceptChanges();
				grdMaterials.DataSource = null;
				grdMaterials.DataSource = dataTable;
				grdMaterials.RetrieveStructure();
				ApplyMaterialGridSettings();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public string GetUOM(int prodId)
	{
		try
		{
			string result = " ";
			DALReports dALReports = new DALReports();
			string strSql = "Select field_code from dbo.cboProductLifeType Inner Join tblDefProducts On tblDefProducts.product_life_type = dbo.cboProductLifeType.Product_Life_Type_ID Inner Join tblProductItem On tblProductItem.Product_ID = tblDefProducts.product_id WHERE tblProductItem.Product_Item_Id = " + Conversions.ToString(prodId) + "";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				result = Convert.ToString(RuntimeHelpers.GetObjectValue(dataRow[0]));
			}
			return result;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
	}

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			}
			if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				FillCombos();
				cmbWorkOrder.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), 0, grdAllRecords.GetValue(5).ToString()));
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbWorkOrder.SelectedValue, 0, TextCompare: false), cmbWorkOrder.SelectedValue == null)))
				{
					string workOrderName = objDAL.GetWorkOrderName(Conversions.ToInteger(grdAllRecords.GetValue(5)));
					cmbWorkOrder.Text = workOrderName;
				}
				shop_id = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, grdAllRecords.GetValue(0).ToString()));
				batch_no = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, grdAllRecords.GetValue(1).ToString()));
				pk_id = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), 0, grdAllRecords.GetValue(2).ToString()));
				txtIssueNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), "", grdAllRecords.GetValue(3).ToString()));
				txtRefno.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
				txtWOQty.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), 0, grdAllRecords.GetValue(9).ToString()));
				txtProductName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", grdAllRecords.GetValue(11).ToString()));
				txtProductName.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), 0, grdAllRecords.GetValue(10).ToString()));
				dtpIssue.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))), DateTime.Now, grdAllRecords.GetValue(15).ToString()));
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), 0, grdAllRecords.GetValue(16).ToString()));
				WOID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), 0, grdAllRecords.GetValue(5).ToString()));
				cmbWH.SelectedValue = shop_id;
				string empty = string.Empty;
				empty = objDAL.GetColors(pk_id);
				UiListControlColors.SelectItemsByIDs(empty);
				string empty2 = string.Empty;
				empty2 = objDAL.GetDepartmeents(pk_id);
				UiListControlDepts.SelectItemsByIDs(empty2);
				cmbUsers.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))), "", grdAllRecords.GetValue(14).ToString()));
				DataTable dataSource = objDAL.RetrieveRecord(pk_id, WOID);
				grdMaterials.DataSource = dataSource;
				grdMaterials.RetrieveStructure();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				ApplyMaterialGridSettings();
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabMaterialIssuance.SelectedIndex = 0;
				ShowDetail();
				ApplyMaterialGridSettings();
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

	private void grdMaterials_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 15)
		{
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), " ", TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
			else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			grdMaterials.SetValue(17, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdMaterials.GetValue(16), grdMaterials.GetValue(15)));
			ApplyMaterialGridSettings();
		}
	}

	private void frmMaterialIssuance_KeyDown(object sender, KeyEventArgs e)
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
					btnUpdate.PerformClick();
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
					grdAllRecords_SelectionChanged(null, null);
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
			else if (e.KeyCode == Keys.F9)
			{
				grdMaterials.Focus();
				grdMaterials.Col = 15;
				grdMaterials.MoveFirst();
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				ShowDetail();
				ApplyMaterialGridSettings();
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

	private void UiListControlColors_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (UiListControlColors.SelectedIDs.Length > 0)
			{
				int colorQty = objDAL.GetColorQty(Conversions.ToInteger(cmbWorkOrder.SelectedValue), UiListControlColors.SelectedIDs);
				txtWOQty.Text = Conversions.ToString(colorQty);
			}
			else
			{
				txtWOQty.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbColors_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbColors.SelectedIndex > 0)
			{
				int colorQty = objDAL.GetColorQty(Conversions.ToInteger(cmbWorkOrder.SelectedValue), Conversions.ToString(cmbColors.SelectedValue));
				txtWOQty.Text = Conversions.ToString(colorQty);
			}
			else
			{
				txtWOQty.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtQty_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				btnAdd_Click(null, null);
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

	private void TabMaterialIssuance_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabMaterialIssuance.SelectedIndex == 1)
			{
				if (grdAllRecords.RowCount > 0)
				{
					btnUpdate.Enabled = true;
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnCancel.Enabled = false;
					btnDelete.Enabled = true;
					btnNew.Enabled = true;
					btnPrevious.Enabled = true;
					btnFirst.Enabled = true;
					btnLast.Enabled = true;
					grdAllRecords_SelectionChanged(null, null);
				}
				else
				{
					btnUpdate.Enabled = false;
					btnNew.Enabled = false;
					btnSave.Enabled = true;
					btnCancel.Enabled = true;
					btnDelete.Enabled = false;
					btnNew.Enabled = false;
					btnPrevious.Enabled = false;
					btnFirst.Enabled = false;
					btnLast.Enabled = false;
				}
				btnReports.Visible = false;
				ChkPrintCost.Visible = false;
			}
			if (TabMaterialIssuance.SelectedIndex == 0)
			{
				if (grdMaterials.RowCount > 0)
				{
					btnUpdate.Enabled = false;
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnCancel.Enabled = false;
					btnDelete.Enabled = true;
					btnNew.Enabled = true;
					btnPrevious.Enabled = true;
					btnFirst.Enabled = true;
					btnLast.Enabled = true;
				}
				else
				{
					btnUpdate.Enabled = false;
					btnNew.Enabled = false;
					btnSave.Enabled = true;
					btnCancel.Enabled = true;
					btnDelete.Enabled = false;
					btnNew.Enabled = false;
					btnPrevious.Enabled = false;
					btnFirst.Enabled = false;
					btnLast.Enabled = false;
				}
				btnReports.Visible = true;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = true;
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

	private void frmMaterialIssuance_Deactivate(object sender, EventArgs e)
	{
	}

	private void PrintInvoiceNew(int MIID, int ShopID)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			flag = (ChkPrintCost.Checked ? true : false);
			hashtable.Add("ReportPath", "\\Production\\rptMaterialIssuanceWithAttr.rpt");
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("@QtyRound", intQtyRound);
			hashtable.Add("@ValueRound", intValueRound);
			hashtable.Add("@MIID", MIID);
			hashtable.Add("@shop_id", ShopID);
			hashtable.Add("@WOID", RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), 0, grdAllRecords.GetValue(5).ToString())));
			hashtable.Add("logoPath", ModUtlVariables.gstrReportPath + "\\Sales Reports\\Sales Invoices\\Logo.jpg");
			hashtable.Add("@PrintCost", flag);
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

	private void btnReport_Click(object sender, EventArgs e)
	{
		try
		{
			PrintInvoice(pk_id, shop_id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNewReport_Click(object sender, EventArgs e)
	{
		try
		{
			PrintInvoiceNew(pk_id, shop_id);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbWH_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdMaterials.RowCount <= 0 || cmbWH.SelectedIndex <= 0 || 1 == 0)
			{
				return;
			}
			string text = string.Empty;
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdMaterials.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				text = ((text.Length > 0) ? (text + "," + row.ItemArray[4].ToString()) : row.ItemArray[4].ToString());
			}
			DataTable dataTable2 = (DataTable)grdMaterials.DataSource;
			DataTable productShopQty = new BookOrderDAL().GetProductShopQty(text, Conversions.ToInteger(cmbWH.SelectedValue));
			double num = 0.0;
			foreach (DataRow row2 in dataTable2.Rows)
			{
				if (productShopQty.Rows.Count > 0)
				{
					foreach (DataRow row3 in productShopQty.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2[4], row3["Product_Item_Id"], TextCompare: false))
						{
							num = Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Quantity"]));
							row2[14] = num;
						}
					}
				}
				else
				{
					row2[14] = 0;
				}
			}
			grdMaterials.DataSource = dataTable2;
			grdMaterials.RetrieveStructure();
			ApplyMaterialGridSettings();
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
