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
public class frmWorkOrder : Form, IGeneral
{
	public enum EunmWOSequence
	{
		DeptId,
		deptName,
		SequenceNo,
		DepartmentType,
		Delete
	}

	public enum EunmWOQty
	{
		ProductItemId,
		CombinitionId,
		ColorName,
		SizeId,
		Quantity,
		TotalQty,
		Delete
	}

	public enum EnumWORecords
	{
		WorkOrderId,
		WONo,
		RefNo,
		ProductionLineId,
		ProductionLineName,
		LineItemId,
		LineItemName,
		ProductId,
		ProductName,
		Color,
		WOQty,
		WOStatus,
		WOType,
		ProfitMargin,
		ProfitType,
		BPairProductId,
		BPairProduct,
		WOOverHeadCost,
		WOAdditionalCost,
		CompletionDate,
		Comments,
		EnteredUserId,
		EnteredDate,
		EditedUserId,
		EditedDate,
		Close
	}

	public enum EnumWOMaterials
	{
		DeptId,
		DepartmentName,
		RawMaterialId,
		ItemName,
		Rate,
		UnitQty,
		UOM,
		UnitCost,
		WOQty,
		WOCost,
		Remarks,
		Delete
	}

	public enum EnumWOOperaions
	{
		DeptId,
		DepartmentName,
		DeptJobId,
		DeptJobName,
		Rate,
		StandardRate,
		WOQty,
		WOCost,
		Remarks,
		Delete,
		WorkOrderId
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabWO")]
	private TabControl _TabWO;

	[AccessedThroughProperty("TabPgWO")]
	private TabPage _TabPgWO;

	[AccessedThroughProperty("dtpIssueDate")]
	private GroupBox _dtpIssueDate;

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

	[AccessedThroughProperty("grdWORecords")]
	private GridEX _grdWORecords;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblIssueNo")]
	private Label _lblIssueNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRefno")]
	private TextBox _txtRefno;

	[AccessedThroughProperty("dtpClosing")]
	private DateTimePicker _dtpClosing;

	[AccessedThroughProperty("cmbWOStatus")]
	private ComboBox _cmbWOStatus;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbWOType")]
	private ComboBox _cmbWOType;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbLineItem")]
	private ComboBox _cmbLineItem;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cmbProdLines")]
	private ComboBox _cmbProdLines;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TabPgWOTemp")]
	private TabPage _TabPgWOTemp;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbTemplates")]
	private ComboBox _cmbTemplates;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdWOSequence")]
	private GridEX _grdWOSequence;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdWOQty")]
	private GridEX _grdWOQty;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtLineItemSeq")]
	private TextBox _txtLineItemSeq;

	[AccessedThroughProperty("txtProductSeq")]
	private TextBox _txtProductSeq;

	[AccessedThroughProperty("txtWONoSeq")]
	private TextBox _txtWONoSeq;

	[AccessedThroughProperty("TabPgWOCost")]
	private TabPage _TabPgWOCost;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdWOOperations")]
	private GridEX _grdWOOperations;

	[AccessedThroughProperty("grdMaterial")]
	private GridEX _grdMaterial;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtLineItemCost")]
	private TextBox _txtLineItemCost;

	[AccessedThroughProperty("txtProductCost")]
	private TextBox _txtProductCost;

	[AccessedThroughProperty("txtWONoCost")]
	private TextBox _txtWONoCost;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("TextBox7")]
	private TextBox _TextBox7;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("txtMaterialCost")]
	private TextBox _txtMaterialCost;

	[AccessedThroughProperty("txtOverheadCost")]
	private TextBox _txtOverheadCost;

	[AccessedThroughProperty("txtAdditionalCost")]
	private TextBox _txtAdditionalCost;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtOperationalCost")]
	private TextBox _txtOperationalCost;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("lblProfitMargin")]
	private Label _lblProfitMargin;

	[AccessedThroughProperty("btnRefreshCostSheet")]
	private Button _btnRefreshCostSheet;

	[AccessedThroughProperty("txtProfitCost")]
	private TextBox _txtProfitCost;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("txtWOQty")]
	private TextBox _txtWOQty;

	[AccessedThroughProperty("btnReloadCostSheet")]
	private Button _btnReloadCostSheet;

	[AccessedThroughProperty("txtWOQtyCost")]
	private TextBox _txtWOQtyCost;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("cmbProductColor")]
	private ComboBox _cmbProductColor;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("cmbWOColor")]
	private ComboBox _cmbWOColor;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[AccessedThroughProperty("btnAddMaterial")]
	private Button _btnAddMaterial;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("cmbDepartment1")]
	private ComboBox _cmbDepartment1;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("cmbDeptJobs")]
	private ComboBox _cmbDeptJobs;

	[AccessedThroughProperty("cmbDepartments")]
	private ComboBox _cmbDepartments;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("txtBProduct")]
	private TextBox _txtBProduct;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("txtRawMaterialName")]
	private TextBox _txtRawMaterialName;

	[AccessedThroughProperty("lblProfitTypeCost")]
	private Label _lblProfitTypeCost;

	[AccessedThroughProperty("cmbRawMaterialLineItem")]
	private ComboBox _cmbRawMaterialLineItem;

	[AccessedThroughProperty("lblCostColors")]
	private Label _lblCostColors;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("txtWOProfit")]
	private TextBox _txtWOProfit;

	[AccessedThroughProperty("lblWOProfit")]
	private Label _lblWOProfit;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("lblBProductCode")]
	private Label _lblBProductCode;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("UiCtrlProductCode2")]
	private uiCtrlProductCode _UiCtrlProductCode2;

	[AccessedThroughProperty("UiCtrlProductCode3")]
	private uiCtrlProductCode _UiCtrlProductCode3;

	[AccessedThroughProperty("lstCostColors")]
	private ListBox _lstCostColors;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("btnInventoyCheck")]
	private Button _btnInventoyCheck;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnReport")]
	private ToolStripMenuItem _btnReport;

	[AccessedThroughProperty("btnOperationsReport")]
	private ToolStripMenuItem _btnOperationsReport;

	[AccessedThroughProperty("btnMaterialsReport")]
	private ToolStripMenuItem _btnMaterialsReport;

	[AccessedThroughProperty("btnWOCostSheet")]
	private ToolStripMenuItem _btnWOCostSheet;

	[AccessedThroughProperty("btnWOSequence")]
	private ToolStripMenuItem _btnWOSequence;

	[AccessedThroughProperty("ChkPrintCost")]
	private CheckBox _ChkPrintCost;

	[AccessedThroughProperty("btnCheckDepts")]
	private Button _btnCheckDepts;

	[AccessedThroughProperty("btnPlanCard")]
	private ToolStripMenuItem _btnPlanCard;

	[AccessedThroughProperty("btnRefreshOperationalCost")]
	private Button _btnRefreshOperationalCost;

	private NameValueCollection mobjControlList;

	private WorkOrder mobjModel;

	private int intPkId;

	private int intPkId1;

	private int seq;

	private int intQtyRound;

	private int intValueRound;

	private bool AllowQtyPoints;

	internal virtual TabControl TabWO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabWO_Selecting;
			if (_TabWO != null)
			{
				_TabWO.Selecting -= value2;
			}
			_TabWO = value;
			if (_TabWO != null)
			{
				_TabWO.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgWO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWO = value;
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

	internal virtual GridEX grdWORecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWORecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdWORecords_DoubleClick;
			ColumnActionEventHandler value3 = grdWORecords_ColumnButtonClick;
			if (_grdWORecords != null)
			{
				_grdWORecords.DoubleClick -= value2;
				_grdWORecords.ColumnButtonClick -= value3;
			}
			_grdWORecords = value;
			if (_grdWORecords != null)
			{
				_grdWORecords.DoubleClick += value2;
				_grdWORecords.ColumnButtonClick += value3;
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

	internal virtual DateTimePicker dtpClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClosing = value;
		}
	}

	internal virtual ComboBox cmbWOStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWOStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWOStatus = value;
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

	internal virtual ComboBox cmbWOType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWOType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbWOType_SelectedIndexChanged;
			if (_cmbWOType != null)
			{
				_cmbWOType.SelectedIndexChanged -= value2;
			}
			_cmbWOType = value;
			if (_cmbWOType != null)
			{
				_cmbWOType.SelectedIndexChanged += value2;
			}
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

	internal virtual ComboBox cmbLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItem_SelectedIndexChanged;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged -= value2;
			}
			_cmbLineItem = value;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged += value2;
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

	internal virtual ComboBox cmbProdLines
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbProdLines;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbProdLines = value;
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

	internal virtual TabPage TabPgWOTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWOTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWOTemp = value;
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

	internal virtual ComboBox cmbTemplates
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTemplates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTemplates_SelectedIndexChanged;
			if (_cmbTemplates != null)
			{
				_cmbTemplates.SelectedIndexChanged -= value2;
			}
			_cmbTemplates = value;
			if (_cmbTemplates != null)
			{
				_cmbTemplates.SelectedIndexChanged += value2;
			}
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

	internal virtual GridEX grdWOSequence
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWOSequence;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdWOSequence_UpdatingCell;
			ColumnActionEventHandler value3 = grdWOSequence_ColumnButtonClick;
			if (_grdWOSequence != null)
			{
				_grdWOSequence.UpdatingCell -= value2;
				_grdWOSequence.ColumnButtonClick -= value3;
			}
			_grdWOSequence = value;
			if (_grdWOSequence != null)
			{
				_grdWOSequence.UpdatingCell += value2;
				_grdWOSequence.ColumnButtonClick += value3;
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

	internal virtual GridEX grdWOQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWOQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdWOQty_UpdatingCell;
			ColumnActionEventHandler value3 = grdWOQty_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdWOQty_CellUpdated;
			if (_grdWOQty != null)
			{
				_grdWOQty.UpdatingCell -= value2;
				_grdWOQty.ColumnButtonClick -= value3;
				_grdWOQty.CellUpdated -= value4;
			}
			_grdWOQty = value;
			if (_grdWOQty != null)
			{
				_grdWOQty.UpdatingCell += value2;
				_grdWOQty.ColumnButtonClick += value3;
				_grdWOQty.CellUpdated += value4;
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

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual TextBox txtLineItemSeq
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLineItemSeq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLineItemSeq = value;
		}
	}

	internal virtual TextBox txtProductSeq
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductSeq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductSeq = value;
		}
	}

	internal virtual TextBox txtWONoSeq
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWONoSeq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWONoSeq = value;
		}
	}

	internal virtual TabPage TabPgWOCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWOCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWOCost = value;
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

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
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

	internal virtual GridEX grdWOOperations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWOOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdWOOperations_UpdatingCell;
			ColumnActionEventHandler value3 = grdWOOperations_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdWOOperations_CellUpdated;
			if (_grdWOOperations != null)
			{
				_grdWOOperations.UpdatingCell -= value2;
				_grdWOOperations.ColumnButtonClick -= value3;
				_grdWOOperations.CellUpdated -= value4;
			}
			_grdWOOperations = value;
			if (_grdWOOperations != null)
			{
				_grdWOOperations.UpdatingCell += value2;
				_grdWOOperations.ColumnButtonClick += value3;
				_grdWOOperations.CellUpdated += value4;
			}
		}
	}

	internal virtual GridEX grdMaterial
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMaterial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdMaterial_UpdatingCell;
			ColumnActionEventHandler value3 = grdMaterial_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdMaterial_CellUpdated;
			if (_grdMaterial != null)
			{
				_grdMaterial.UpdatingCell -= value2;
				_grdMaterial.ColumnButtonClick -= value3;
				_grdMaterial.CellUpdated -= value4;
			}
			_grdMaterial = value;
			if (_grdMaterial != null)
			{
				_grdMaterial.UpdatingCell += value2;
				_grdMaterial.ColumnButtonClick += value3;
				_grdMaterial.CellUpdated += value4;
			}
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

	internal virtual TextBox txtLineItemCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLineItemCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLineItemCost = value;
		}
	}

	internal virtual TextBox txtProductCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductCost = value;
		}
	}

	internal virtual TextBox txtWONoCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWONoCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWONoCost = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
		}
	}

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual TextBox TextBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox7 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual TextBox txtMaterialCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaterialCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaterialCost = value;
		}
	}

	internal virtual TextBox txtOverheadCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOverheadCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAdditionalCost_TextChanged;
			if (_txtOverheadCost != null)
			{
				_txtOverheadCost.TextChanged -= value2;
			}
			_txtOverheadCost = value;
			if (_txtOverheadCost != null)
			{
				_txtOverheadCost.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtAdditionalCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdditionalCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAdditionalCost_TextChanged;
			if (_txtAdditionalCost != null)
			{
				_txtAdditionalCost.TextChanged -= value2;
			}
			_txtAdditionalCost = value;
			if (_txtAdditionalCost != null)
			{
				_txtAdditionalCost.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual TextBox txtOperationalCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOperationalCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOperationalCost = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox9 = value;
		}
	}

	internal virtual Label lblProfitMargin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProfitMargin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProfitMargin = value;
		}
	}

	internal virtual Button btnRefreshCostSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefreshCostSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefreshCostSheet_Click;
			if (_btnRefreshCostSheet != null)
			{
				_btnRefreshCostSheet.Click -= value2;
			}
			_btnRefreshCostSheet = value;
			if (_btnRefreshCostSheet != null)
			{
				_btnRefreshCostSheet.Click += value2;
			}
		}
	}

	internal virtual TextBox txtProfitCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProfitCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProfitCost = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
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
			EventHandler value2 = txtWOQty_TextChanged;
			if (_txtWOQty != null)
			{
				_txtWOQty.TextChanged -= value2;
			}
			_txtWOQty = value;
			if (_txtWOQty != null)
			{
				_txtWOQty.TextChanged += value2;
			}
		}
	}

	internal virtual Button btnReloadCostSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReloadCostSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReloadCostSheet_Click;
			if (_btnReloadCostSheet != null)
			{
				_btnReloadCostSheet.Click -= value2;
			}
			_btnReloadCostSheet = value;
			if (_btnReloadCostSheet != null)
			{
				_btnReloadCostSheet.Click += value2;
			}
		}
	}

	internal virtual TextBox txtWOQtyCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWOQtyCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWOQtyCost = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual ComboBox cmbProductColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbProductColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbProductColor_SelectedIndexChanged;
			if (_cmbProductColor != null)
			{
				_cmbProductColor.SelectedIndexChanged -= value2;
			}
			_cmbProductColor = value;
			if (_cmbProductColor != null)
			{
				_cmbProductColor.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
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

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual ComboBox cmbWOColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWOColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbWOColor_SelectedIndexChanged;
			if (_cmbWOColor != null)
			{
				_cmbWOColor.SelectedIndexChanged -= value2;
			}
			_cmbWOColor = value;
			if (_cmbWOColor != null)
			{
				_cmbWOColor.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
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

	internal virtual Button btnAddMaterial
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddMaterial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddMaterial_Click;
			if (_btnAddMaterial != null)
			{
				_btnAddMaterial.Click -= value2;
			}
			_btnAddMaterial = value;
			if (_btnAddMaterial != null)
			{
				_btnAddMaterial.Click += value2;
			}
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual ComboBox cmbDepartment1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepartment1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDepartment1 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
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

	internal virtual ComboBox cmbDeptJobs
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDeptJobs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDeptJobs = value;
		}
	}

	internal virtual ComboBox cmbDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDepartments_SelectedIndexChanged;
			if (_cmbDepartments != null)
			{
				_cmbDepartments.SelectedIndexChanged -= value2;
			}
			_cmbDepartments = value;
			if (_cmbDepartments != null)
			{
				_cmbDepartments.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual TextBox txtBProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBProduct = value;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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

	internal virtual Label lblProfitTypeCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProfitTypeCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProfitTypeCost = value;
		}
	}

	internal virtual ComboBox cmbRawMaterialLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbRawMaterialLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbRawMaterialLineItem = value;
		}
	}

	internal virtual Label lblCostColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCostColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCostColors = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual TextBox txtWOProfit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWOProfit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWOProfit = value;
		}
	}

	internal virtual Label lblWOProfit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWOProfit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWOProfit = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual Label lblBProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBProductCode = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode2_GetProduct;
			if (_UiCtrlProductCode2 != null)
			{
				_UiCtrlProductCode2.GetProduct -= obj;
			}
			_UiCtrlProductCode2 = value;
			if (_UiCtrlProductCode2 != null)
			{
				_UiCtrlProductCode2.GetProduct += obj;
			}
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode3_GetProduct;
			if (_UiCtrlProductCode3 != null)
			{
				_UiCtrlProductCode3.GetProduct -= obj;
			}
			_UiCtrlProductCode3 = value;
			if (_UiCtrlProductCode3 != null)
			{
				_UiCtrlProductCode3.GetProduct += obj;
			}
		}
	}

	internal virtual ListBox lstCostColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCostColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCostColors = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual Button btnInventoyCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInventoyCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInventoyCheck_Click;
			if (_btnInventoyCheck != null)
			{
				_btnInventoyCheck.Click -= value2;
			}
			_btnInventoyCheck = value;
			if (_btnInventoyCheck != null)
			{
				_btnInventoyCheck.Click += value2;
			}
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
			EventHandler value2 = btnReports_Click;
			if (_btnReports != null)
			{
				_btnReports.Click -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.Click += value2;
			}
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
			EventHandler value2 = btnMaterialsReport_ButtonClick;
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

	internal virtual ToolStripMenuItem btnOperationsReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOperationsReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialsReport_ButtonClick;
			if (_btnOperationsReport != null)
			{
				_btnOperationsReport.Click -= value2;
			}
			_btnOperationsReport = value;
			if (_btnOperationsReport != null)
			{
				_btnOperationsReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMaterialsReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMaterialsReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialsReport_ButtonClick;
			if (_btnMaterialsReport != null)
			{
				_btnMaterialsReport.Click -= value2;
			}
			_btnMaterialsReport = value;
			if (_btnMaterialsReport != null)
			{
				_btnMaterialsReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnWOCostSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWOCostSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialsReport_ButtonClick;
			if (_btnWOCostSheet != null)
			{
				_btnWOCostSheet.Click -= value2;
			}
			_btnWOCostSheet = value;
			if (_btnWOCostSheet != null)
			{
				_btnWOCostSheet.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnWOSequence
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnWOSequence;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialsReport_ButtonClick;
			if (_btnWOSequence != null)
			{
				_btnWOSequence.Click -= value2;
			}
			_btnWOSequence = value;
			if (_btnWOSequence != null)
			{
				_btnWOSequence.Click += value2;
			}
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

	internal virtual Button btnCheckDepts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckDepts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckDepts_Click;
			if (_btnCheckDepts != null)
			{
				_btnCheckDepts.Click -= value2;
			}
			_btnCheckDepts = value;
			if (_btnCheckDepts != null)
			{
				_btnCheckDepts.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPlanCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPlanCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMaterialsReport_ButtonClick;
			if (_btnPlanCard != null)
			{
				_btnPlanCard.Click -= value2;
			}
			_btnPlanCard = value;
			if (_btnPlanCard != null)
			{
				_btnPlanCard.Click += value2;
			}
		}
	}

	internal virtual Button btnRefreshOperationalCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefreshOperationalCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefreshOperationalCost_Click;
			if (_btnRefreshOperationalCost != null)
			{
				_btnRefreshOperationalCost.Click -= value2;
			}
			_btnRefreshOperationalCost = value;
			if (_btnRefreshOperationalCost != null)
			{
				_btnRefreshOperationalCost.Click += value2;
			}
		}
	}

	public frmWorkOrder()
	{
		base.Load += frmWorkOrder_Load;
		base.KeyDown += frmWorkOrder_KeyDown;
		__ENCAddToList(this);
		mobjControlList = new NameValueCollection();
		seq = 0;
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		AllowQtyPoints = false;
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
		this.TabWO = new System.Windows.Forms.TabControl();
		this.TabPgWO = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdWOQty = new Janus.Windows.GridEX.GridEX();
		this.dtpIssueDate = new System.Windows.Forms.GroupBox();
		this.cmbLineItem = new System.Windows.Forms.ComboBox();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.lblBProductCode = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtBProduct = new System.Windows.Forms.TextBox();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.cmbProductColor = new System.Windows.Forms.ComboBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.txtWOQty = new System.Windows.Forms.TextBox();
		this.Label26 = new System.Windows.Forms.Label();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.lblProfitMargin = new System.Windows.Forms.Label();
		this.cmbProdLines = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbWOType = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbWOStatus = new System.Windows.Forms.ComboBox();
		this.dtpClosing = new System.Windows.Forms.DateTimePicker();
		this.txtRefno = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblIssueNo = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPgWOCost = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.btnRefreshOperationalCost = new System.Windows.Forms.Button();
		this.btnInventoyCheck = new System.Windows.Forms.Button();
		this.btnReloadCostSheet = new System.Windows.Forms.Button();
		this.btnRefreshCostSheet = new System.Windows.Forms.Button();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.cmbDeptJobs = new System.Windows.Forms.ComboBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label31 = new System.Windows.Forms.Label();
		this.cmbDepartment = new System.Windows.Forms.ComboBox();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.cmbRawMaterialLineItem = new System.Windows.Forms.ComboBox();
		this.txtRawMaterialName = new System.Windows.Forms.TextBox();
		this.btnAddMaterial = new System.Windows.Forms.Button();
		this.Label32 = new System.Windows.Forms.Label();
		this.cmbDepartment1 = new System.Windows.Forms.ComboBox();
		this.Label33 = new System.Windows.Forms.Label();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.lstCostColors = new System.Windows.Forms.ListBox();
		this.txtWOProfit = new System.Windows.Forms.TextBox();
		this.lblWOProfit = new System.Windows.Forms.Label();
		this.lblCostColors = new System.Windows.Forms.Label();
		this.TextBox7 = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.txtMaterialCost = new System.Windows.Forms.TextBox();
		this.txtOverheadCost = new System.Windows.Forms.TextBox();
		this.txtAdditionalCost = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtOperationalCost = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.lblProfitTypeCost = new System.Windows.Forms.Label();
		this.cmbWOColor = new System.Windows.Forms.ComboBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.txtWOQtyCost = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.txtProfitCost = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.txtLineItemCost = new System.Windows.Forms.TextBox();
		this.txtProductCost = new System.Windows.Forms.TextBox();
		this.txtWONoCost = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.grdWOOperations = new Janus.Windows.GridEX.GridEX();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdMaterial = new Janus.Windows.GridEX.GridEX();
		this.TabPgWOTemp = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdWOSequence = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCheckDepts = new System.Windows.Forms.Button();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.cmbDepartments = new System.Windows.Forms.ComboBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.txtLineItemSeq = new System.Windows.Forms.TextBox();
		this.txtProductSeq = new System.Windows.Forms.TextBox();
		this.txtWONoSeq = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.cmbTemplates = new System.Windows.Forms.ComboBox();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grdWORecords = new Janus.Windows.GridEX.GridEX();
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
		this.ChkPrintCost = new System.Windows.Forms.CheckBox();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnOperationsReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMaterialsReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnWOCostSheet = new System.Windows.Forms.ToolStripMenuItem();
		this.btnWOSequence = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPlanCard = new System.Windows.Forms.ToolStripMenuItem();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlProductCode2 = new Candela.uiCtrlProductCode();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.UiCtrlProductCode3 = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.TabWO.SuspendLayout();
		this.TabPgWO.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWOQty).BeginInit();
		this.dtpIssueDate.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.TabPgWOCost.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWOOperations).BeginInit();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMaterial).BeginInit();
		this.TabPgWOTemp.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWOSequence).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWORecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabWO.Controls.Add(this.TabPgWO);
		this.TabWO.Controls.Add(this.TabPgWOCost);
		this.TabWO.Controls.Add(this.TabPgWOTemp);
		this.TabWO.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabWO = this.TabWO;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabWO.Location = location;
		System.Windows.Forms.TabControl tabWO2 = this.TabWO;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabWO2.Margin = margin;
		this.TabWO.Name = "TabWO";
		System.Windows.Forms.TabControl tabWO3 = this.TabWO;
		location = new System.Drawing.Point(0, 0);
		tabWO3.Padding = location;
		this.TabWO.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWO4 = this.TabWO;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabWO4.Size = size;
		this.TabWO.TabIndex = 0;
		this.TabPgWO.Controls.Add(this.GroupBox3);
		this.TabPgWO.Controls.Add(this.dtpIssueDate);
		System.Windows.Forms.TabPage tabPgWO = this.TabPgWO;
		location = new System.Drawing.Point(4, 22);
		tabPgWO.Location = location;
		System.Windows.Forms.TabPage tabPgWO2 = this.TabPgWO;
		margin = new System.Windows.Forms.Padding(0);
		tabPgWO2.Margin = margin;
		this.TabPgWO.Name = "TabPgWO";
		System.Windows.Forms.TabPage tabPgWO3 = this.TabPgWO;
		size = new System.Drawing.Size(1020, 530);
		tabPgWO3.Size = size;
		this.TabPgWO.TabIndex = 0;
		this.TabPgWO.Text = "Work Order";
		this.TabPgWO.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grdWOQty);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(1, 203);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 325);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.grdWOQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWOQty.FrozenColumns = 2;
		this.grdWOQty.GroupByBoxVisible = false;
		this.grdWOQty.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdWOQty;
		location = new System.Drawing.Point(4, 46);
		gridEX.Location = location;
		this.grdWOQty.Name = "grdWOQty";
		this.grdWOQty.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdWOQty;
		size = new System.Drawing.Size(998, 273);
		gridEX2.Size = size;
		this.grdWOQty.TabIndex = 13;
		this.grdWOQty.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWOQty.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.dtpIssueDate.Controls.Add(this.UiCtrlProductCode2);
		this.dtpIssueDate.Controls.Add(this.UiCtrlProductCode1);
		this.dtpIssueDate.Controls.Add(this.lblProductCode);
		this.dtpIssueDate.Controls.Add(this.lblBProductCode);
		this.dtpIssueDate.Controls.Add(this.TextBox1);
		this.dtpIssueDate.Controls.Add(this.txtComments);
		this.dtpIssueDate.Controls.Add(this.txtBProduct);
		this.dtpIssueDate.Controls.Add(this.txtProduct);
		this.dtpIssueDate.Controls.Add(this.cmbProductColor);
		this.dtpIssueDate.Controls.Add(this.Label28);
		this.dtpIssueDate.Controls.Add(this.txtWOQty);
		this.dtpIssueDate.Controls.Add(this.Label26);
		this.dtpIssueDate.Controls.Add(this.GroupBox11);
		this.dtpIssueDate.Controls.Add(this.cmbProdLines);
		this.dtpIssueDate.Controls.Add(this.Label10);
		this.dtpIssueDate.Controls.Add(this.cmbLineItem);
		this.dtpIssueDate.Controls.Add(this.Label9);
		this.dtpIssueDate.Controls.Add(this.Label5);
		this.dtpIssueDate.Controls.Add(this.cmbWOType);
		this.dtpIssueDate.Controls.Add(this.Label4);
		this.dtpIssueDate.Controls.Add(this.Label3);
		this.dtpIssueDate.Controls.Add(this.cmbWOStatus);
		this.dtpIssueDate.Controls.Add(this.dtpClosing);
		this.dtpIssueDate.Controls.Add(this.txtRefno);
		this.dtpIssueDate.Controls.Add(this.Label8);
		this.dtpIssueDate.Controls.Add(this.Label6);
		this.dtpIssueDate.Controls.Add(this.lblIssueNo);
		this.dtpIssueDate.Controls.Add(this.Label2);
		this.dtpIssueDate.Controls.Add(this.Label1);
		this.dtpIssueDate.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.dtpIssueDate;
		location = new System.Drawing.Point(4, 9);
		groupBox3.Location = location;
		this.dtpIssueDate.Name = "dtpIssueDate";
		System.Windows.Forms.GroupBox groupBox4 = this.dtpIssueDate;
		size = new System.Drawing.Size(1010, 188);
		groupBox4.Size = size;
		this.dtpIssueDate.TabIndex = 1;
		this.dtpIssueDate.TabStop = false;
		this.cmbLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItem;
		location = new System.Drawing.Point(109, 84);
		comboBox.Location = location;
		this.cmbLineItem.Name = "cmbLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItem;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbLineItem.TabIndex = 3;
		this.lblProductCode.AutoSize = true;
		System.Windows.Forms.Label label = this.lblProductCode;
		location = new System.Drawing.Point(19, 111);
		label.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label2 = this.lblProductCode;
		size = new System.Drawing.Size(72, 13);
		label2.Size = size;
		this.lblProductCode.TabIndex = 61;
		this.lblProductCode.Text = "Product Code";
		this.lblBProductCode.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblBProductCode;
		location = new System.Drawing.Point(264, 115);
		label3.Location = location;
		this.lblBProductCode.Name = "lblBProductCode";
		System.Windows.Forms.Label label4 = this.lblBProductCode;
		size = new System.Drawing.Size(103, 13);
		label4.Size = size;
		this.lblBProductCode.TabIndex = 60;
		this.lblBProductCode.Text = "B-Pair Product Code";
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(108, 25);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		this.TextBox1.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(121, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 59;
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(804, 70);
		textBox3.Location = location;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(175, 109);
		textBox4.Size = size;
		this.txtComments.TabIndex = 12;
		this.txtBProduct.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtBProduct;
		location = new System.Drawing.Point(369, 139);
		textBox5.Location = location;
		this.txtBProduct.Name = "txtBProduct";
		this.txtBProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtBProduct;
		size = new System.Drawing.Size(121, 20);
		textBox6.Size = size;
		this.txtBProduct.TabIndex = 56;
		this.txtProduct.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtProduct;
		location = new System.Drawing.Point(109, 135);
		textBox7.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtProduct;
		size = new System.Drawing.Size(120, 20);
		textBox8.Size = size;
		this.txtProduct.TabIndex = 55;
		this.cmbProductColor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbProductColor;
		location = new System.Drawing.Point(108, 159);
		comboBox3.Location = location;
		this.cmbProductColor.Name = "cmbProductColor";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbProductColor;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbProductColor.TabIndex = 5;
		System.Windows.Forms.Label label5 = this.Label28;
		location = new System.Drawing.Point(18, 160);
		label5.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label6 = this.Label28;
		size = new System.Drawing.Size(87, 15);
		label6.Size = size;
		this.Label28.TabIndex = 54;
		this.Label28.Text = "Color";
		System.Windows.Forms.TextBox textBox9 = this.txtWOQty;
		location = new System.Drawing.Point(371, 84);
		textBox9.Location = location;
		this.txtWOQty.Name = "txtWOQty";
		this.txtWOQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtWOQty;
		size = new System.Drawing.Size(122, 20);
		textBox10.Size = size;
		this.txtWOQty.TabIndex = 6;
		this.txtWOQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.Label26;
		location = new System.Drawing.Point(265, 142);
		label7.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label8 = this.Label26;
		size = new System.Drawing.Size(92, 15);
		label8.Size = size;
		this.Label26.TabIndex = 51;
		this.Label26.Text = "B-Pair Product";
		this.GroupBox11.Controls.Add(this.RadioButton2);
		this.GroupBox11.Controls.Add(this.RadioButton1);
		this.GroupBox11.Controls.Add(this.TextBox9);
		this.GroupBox11.Controls.Add(this.lblProfitMargin);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox11;
		location = new System.Drawing.Point(523, 111);
		groupBox5.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox11;
		size = new System.Drawing.Size(262, 67);
		groupBox6.Size = size;
		this.GroupBox11.TabIndex = 50;
		this.GroupBox11.TabStop = false;
		this.RadioButton2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.RadioButton2;
		location = new System.Drawing.Point(171, 41);
		radioButton.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton2;
		size = new System.Drawing.Size(80, 17);
		radioButton2.Size = size;
		this.RadioButton2.TabIndex = 54;
		this.RadioButton2.TabStop = true;
		this.RadioButton2.Text = "Percentage";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.RadioButton1.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton1;
		location = new System.Drawing.Point(98, 42);
		radioButton3.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton1;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.RadioButton1.TabIndex = 53;
		this.RadioButton1.TabStop = true;
		this.RadioButton1.Text = "Value";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.TextBox9.BackColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.TextBox textBox11 = this.TextBox9;
		location = new System.Drawing.Point(135, 18);
		textBox11.Location = location;
		this.TextBox9.Name = "TextBox9";
		System.Windows.Forms.TextBox textBox12 = this.TextBox9;
		size = new System.Drawing.Size(122, 20);
		textBox12.Size = size;
		this.TextBox9.TabIndex = 52;
		this.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.lblProfitMargin;
		location = new System.Drawing.Point(18, 19);
		label9.Location = location;
		this.lblProfitMargin.Name = "lblProfitMargin";
		System.Windows.Forms.Label label10 = this.lblProfitMargin;
		size = new System.Drawing.Size(100, 35);
		label10.Size = size;
		this.lblProfitMargin.TabIndex = 51;
		this.lblProfitMargin.Text = "Profit Margin Per Piece";
		this.cmbProdLines.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbProdLines;
		location = new System.Drawing.Point(109, 53);
		comboBox5.Location = location;
		this.cmbProdLines.Name = "cmbProdLines";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbProdLines;
		size = new System.Drawing.Size(121, 21);
		comboBox6.Size = size;
		this.cmbProdLines.TabIndex = 2;
		System.Windows.Forms.Label label11 = this.Label10;
		location = new System.Drawing.Point(17, 57);
		label11.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label12 = this.Label10;
		size = new System.Drawing.Size(91, 15);
		label12.Size = size;
		this.Label10.TabIndex = 43;
		this.Label10.Text = "Production Line";
		System.Windows.Forms.Label label13 = this.Label9;
		location = new System.Drawing.Point(17, 85);
		label13.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label14 = this.Label9;
		size = new System.Drawing.Size(87, 15);
		label14.Size = size;
		this.Label9.TabIndex = 41;
		this.Label9.Text = "Line Item";
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(804, 50);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(74, 19);
		label16.Size = size;
		this.Label5.TabIndex = 33;
		this.Label5.Text = "Comments";
		this.cmbWOType.FormattingEnabled = true;
		this.cmbWOType.Items.AddRange(new object[2] { "Internal", "External" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbWOType;
		location = new System.Drawing.Point(638, 68);
		comboBox7.Location = location;
		this.cmbWOType.Name = "cmbWOType";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbWOType;
		size = new System.Drawing.Size(122, 21);
		comboBox8.Size = size;
		this.cmbWOType.TabIndex = 8;
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(537, 70);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(54, 15);
		label18.Size = size;
		this.Label4.TabIndex = 30;
		this.Label4.Text = "WO Type";
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(537, 33);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(60, 15);
		label20.Size = size;
		this.Label3.TabIndex = 29;
		this.Label3.Text = "WO Status";
		this.cmbWOStatus.FormattingEnabled = true;
		this.cmbWOStatus.Items.AddRange(new object[2] { "Planned", "Ok To Go " });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbWOStatus;
		location = new System.Drawing.Point(637, 30);
		comboBox9.Location = location;
		this.cmbWOStatus.Name = "cmbWOStatus";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbWOStatus;
		size = new System.Drawing.Size(121, 21);
		comboBox10.Size = size;
		this.cmbWOStatus.TabIndex = 10;
		this.dtpClosing.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpClosing;
		location = new System.Drawing.Point(370, 52);
		dateTimePicker.Location = location;
		this.dtpClosing.Name = "dtpClosing";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpClosing;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker2.Size = size;
		this.dtpClosing.TabIndex = 7;
		this.txtRefno.BackColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.TextBox textBox13 = this.txtRefno;
		location = new System.Drawing.Point(371, 25);
		textBox13.Location = location;
		this.txtRefno.Name = "txtRefno";
		System.Windows.Forms.TextBox textBox14 = this.txtRefno;
		size = new System.Drawing.Size(121, 20);
		textBox14.Size = size;
		this.txtRefno.TabIndex = 0;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(17, 134);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.Label8.TabIndex = 16;
		this.Label8.Text = "Product";
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(264, 30);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.Label6.TabIndex = 14;
		this.Label6.Text = "Ref #";
		System.Windows.Forms.Label label25 = this.lblIssueNo;
		location = new System.Drawing.Point(264, 59);
		label25.Location = location;
		this.lblIssueNo.Name = "lblIssueNo";
		System.Windows.Forms.Label label26 = this.lblIssueNo;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblIssueNo.TabIndex = 12;
		this.lblIssueNo.Text = "Completion Date";
		System.Windows.Forms.Label label27 = this.Label2;
		location = new System.Drawing.Point(265, 88);
		label27.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label28 = this.Label2;
		size = new System.Drawing.Size(79, 15);
		label28.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "WO Quantity";
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(16, 33);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "Work Order #";
		this.TabPgWOCost.Controls.Add(this.GroupBox12);
		this.TabPgWOCost.Controls.Add(this.GroupBox14);
		this.TabPgWOCost.Controls.Add(this.GroupBox13);
		this.TabPgWOCost.Controls.Add(this.GroupBox10);
		this.TabPgWOCost.Controls.Add(this.GroupBox9);
		this.TabPgWOCost.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPgWOCost = this.TabPgWOCost;
		location = new System.Drawing.Point(4, 22);
		tabPgWOCost.Location = location;
		this.TabPgWOCost.Name = "TabPgWOCost";
		System.Windows.Forms.TabPage tabPgWOCost2 = this.TabPgWOCost;
		margin = new System.Windows.Forms.Padding(3);
		tabPgWOCost2.Padding = margin;
		System.Windows.Forms.TabPage tabPgWOCost3 = this.TabPgWOCost;
		size = new System.Drawing.Size(1020, 530);
		tabPgWOCost3.Size = size;
		this.TabPgWOCost.TabIndex = 3;
		this.TabPgWOCost.Text = "WO Cost";
		this.TabPgWOCost.UseVisualStyleBackColor = true;
		this.GroupBox12.Controls.Add(this.btnRefreshOperationalCost);
		this.GroupBox12.Controls.Add(this.btnInventoyCheck);
		this.GroupBox12.Controls.Add(this.btnReloadCostSheet);
		this.GroupBox12.Controls.Add(this.btnRefreshCostSheet);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox12;
		location = new System.Drawing.Point(871, 95);
		groupBox7.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox12;
		size = new System.Drawing.Size(141, 98);
		groupBox8.Size = size;
		this.GroupBox12.TabIndex = 53;
		this.GroupBox12.TabStop = false;
		System.Windows.Forms.Button button = this.btnRefreshOperationalCost;
		location = new System.Drawing.Point(4, 30);
		button.Location = location;
		this.btnRefreshOperationalCost.Name = "btnRefreshOperationalCost";
		System.Windows.Forms.Button button2 = this.btnRefreshOperationalCost;
		size = new System.Drawing.Size(134, 21);
		button2.Size = size;
		this.btnRefreshOperationalCost.TabIndex = 77;
		this.btnRefreshOperationalCost.Text = "Refresh Operational Cost";
		this.btnRefreshOperationalCost.UseVisualStyleBackColor = true;
		this.btnInventoyCheck.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Button button3 = this.btnInventoyCheck;
		location = new System.Drawing.Point(4, 74);
		button3.Location = location;
		this.btnInventoyCheck.Name = "btnInventoyCheck";
		System.Windows.Forms.Button button4 = this.btnInventoyCheck;
		size = new System.Drawing.Size(134, 21);
		button4.Size = size;
		this.btnInventoyCheck.TabIndex = 76;
		this.btnInventoyCheck.Text = "WO Inv Level";
		this.btnInventoyCheck.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnReloadCostSheet;
		location = new System.Drawing.Point(4, 52);
		button5.Location = location;
		this.btnReloadCostSheet.Name = "btnReloadCostSheet";
		System.Windows.Forms.Button button6 = this.btnReloadCostSheet;
		size = new System.Drawing.Size(134, 21);
		button6.Size = size;
		this.btnReloadCostSheet.TabIndex = 52;
		this.btnReloadCostSheet.Text = "Reload Cost Sheet";
		this.btnReloadCostSheet.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnRefreshCostSheet;
		location = new System.Drawing.Point(4, 8);
		button7.Location = location;
		this.btnRefreshCostSheet.Name = "btnRefreshCostSheet";
		System.Windows.Forms.Button button8 = this.btnRefreshCostSheet;
		size = new System.Drawing.Size(134, 21);
		button8.Size = size;
		this.btnRefreshCostSheet.TabIndex = 51;
		this.btnRefreshCostSheet.Text = "Refresh Material Cost";
		this.btnRefreshCostSheet.UseVisualStyleBackColor = true;
		this.GroupBox14.Controls.Add(this.cmbDeptJobs);
		this.GroupBox14.Controls.Add(this.Label30);
		this.GroupBox14.Controls.Add(this.btnAdd);
		this.GroupBox14.Controls.Add(this.Label31);
		this.GroupBox14.Controls.Add(this.cmbDepartment);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox14;
		location = new System.Drawing.Point(312, 95);
		groupBox9.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox14;
		size = new System.Drawing.Size(244, 98);
		groupBox10.Size = size;
		this.GroupBox14.TabIndex = 26;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Add Operation";
		this.cmbDeptJobs.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbDeptJobs;
		location = new System.Drawing.Point(83, 56);
		comboBox11.Location = location;
		this.cmbDeptJobs.Name = "cmbDeptJobs";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbDeptJobs;
		size = new System.Drawing.Size(106, 21);
		comboBox12.Size = size;
		this.cmbDeptJobs.TabIndex = 40;
		System.Windows.Forms.Label label31 = this.Label30;
		location = new System.Drawing.Point(10, 64);
		label31.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label32 = this.Label30;
		size = new System.Drawing.Size(80, 15);
		label32.Size = size;
		this.Label30.TabIndex = 39;
		this.Label30.Text = "Dept. Job";
		System.Windows.Forms.Button button9 = this.btnAdd;
		location = new System.Drawing.Point(195, 56);
		button9.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button10 = this.btnAdd;
		size = new System.Drawing.Size(46, 23);
		button10.Size = size;
		this.btnAdd.TabIndex = 31;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label33 = this.Label31;
		location = new System.Drawing.Point(10, 26);
		label33.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label34 = this.Label31;
		size = new System.Drawing.Size(63, 15);
		label34.Size = size;
		this.Label31.TabIndex = 29;
		this.Label31.Text = "Department";
		this.cmbDepartment.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbDepartment;
		location = new System.Drawing.Point(83, 23);
		comboBox13.Location = location;
		this.cmbDepartment.Name = "cmbDepartment";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbDepartment;
		size = new System.Drawing.Size(143, 21);
		comboBox14.Size = size;
		this.cmbDepartment.TabIndex = 30;
		this.GroupBox13.Controls.Add(this.UiCtrlProductCode3);
		this.GroupBox13.Controls.Add(this.cmbRawMaterialLineItem);
		this.GroupBox13.Controls.Add(this.txtRawMaterialName);
		this.GroupBox13.Controls.Add(this.btnAddMaterial);
		this.GroupBox13.Controls.Add(this.Label32);
		this.GroupBox13.Controls.Add(this.cmbDepartment1);
		this.GroupBox13.Controls.Add(this.Label33);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox13;
		location = new System.Drawing.Point(562, 99);
		groupBox11.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox13;
		size = new System.Drawing.Size(303, 94);
		groupBox12.Size = size;
		this.GroupBox13.TabIndex = 25;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "Add Raw Material";
		this.cmbRawMaterialLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.cmbRawMaterialLineItem;
		location = new System.Drawing.Point(257, 56);
		comboBox15.Location = location;
		this.cmbRawMaterialLineItem.Name = "cmbRawMaterialLineItem";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbRawMaterialLineItem;
		size = new System.Drawing.Size(24, 21);
		comboBox16.Size = size;
		this.cmbRawMaterialLineItem.TabIndex = 53;
		this.cmbRawMaterialLineItem.Visible = false;
		System.Windows.Forms.TextBox textBox15 = this.txtRawMaterialName;
		location = new System.Drawing.Point(78, 22);
		textBox15.Location = location;
		this.txtRawMaterialName.Name = "txtRawMaterialName";
		this.txtRawMaterialName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtRawMaterialName;
		size = new System.Drawing.Size(86, 20);
		textBox16.Size = size;
		this.txtRawMaterialName.TabIndex = 53;
		System.Windows.Forms.Button button11 = this.btnAddMaterial;
		location = new System.Drawing.Point(205, 54);
		button11.Location = location;
		this.btnAddMaterial.Name = "btnAddMaterial";
		System.Windows.Forms.Button button12 = this.btnAddMaterial;
		size = new System.Drawing.Size(46, 23);
		button12.Size = size;
		this.btnAddMaterial.TabIndex = 36;
		this.btnAddMaterial.Text = "Add";
		this.btnAddMaterial.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label35 = this.Label32;
		location = new System.Drawing.Point(8, 26);
		label35.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label36 = this.Label32;
		size = new System.Drawing.Size(80, 15);
		label36.Size = size;
		this.Label32.TabIndex = 38;
		this.Label32.Text = "Raw Material";
		this.cmbDepartment1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.cmbDepartment1;
		location = new System.Drawing.Point(78, 56);
		comboBox17.Location = location;
		this.cmbDepartment1.Name = "cmbDepartment1";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbDepartment1;
		size = new System.Drawing.Size(121, 21);
		comboBox18.Size = size;
		this.cmbDepartment1.TabIndex = 35;
		System.Windows.Forms.Label label37 = this.Label33;
		location = new System.Drawing.Point(8, 56);
		label37.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label38 = this.Label33;
		size = new System.Drawing.Size(63, 15);
		label38.Size = size;
		this.Label33.TabIndex = 34;
		this.Label33.Text = "Department";
		this.GroupBox10.Controls.Add(this.lstCostColors);
		this.GroupBox10.Controls.Add(this.txtWOProfit);
		this.GroupBox10.Controls.Add(this.lblWOProfit);
		this.GroupBox10.Controls.Add(this.lblCostColors);
		this.GroupBox10.Controls.Add(this.TextBox7);
		this.GroupBox10.Controls.Add(this.Label22);
		this.GroupBox10.Controls.Add(this.txtMaterialCost);
		this.GroupBox10.Controls.Add(this.txtOverheadCost);
		this.GroupBox10.Controls.Add(this.txtAdditionalCost);
		this.GroupBox10.Controls.Add(this.Label18);
		this.GroupBox10.Controls.Add(this.Label19);
		this.GroupBox10.Controls.Add(this.Label20);
		this.GroupBox10.Controls.Add(this.txtOperationalCost);
		this.GroupBox10.Controls.Add(this.Label21);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox10;
		location = new System.Drawing.Point(312, 3);
		groupBox13.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox10;
		size = new System.Drawing.Size(700, 90);
		groupBox14.Size = size;
		this.GroupBox10.TabIndex = 24;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Summary Cost";
		this.lstCostColors.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstCostColors;
		location = new System.Drawing.Point(588, 17);
		listBox.Location = location;
		this.lstCostColors.Name = "lstCostColors";
		this.lstCostColors.SelectionMode = System.Windows.Forms.SelectionMode.None;
		System.Windows.Forms.ListBox listBox2 = this.lstCostColors;
		size = new System.Drawing.Size(101, 69);
		listBox2.Size = size;
		this.lstCostColors.TabIndex = 56;
		System.Windows.Forms.TextBox textBox17 = this.txtWOProfit;
		location = new System.Drawing.Point(385, 65);
		textBox17.Location = location;
		this.txtWOProfit.Name = "txtWOProfit";
		this.txtWOProfit.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtWOProfit;
		size = new System.Drawing.Size(106, 20);
		textBox18.Size = size;
		this.txtWOProfit.TabIndex = 55;
		this.txtWOProfit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblWOProfit.AutoSize = true;
		System.Windows.Forms.Label label39 = this.lblWOProfit;
		location = new System.Drawing.Point(270, 69);
		label39.Location = location;
		this.lblWOProfit.Name = "lblWOProfit";
		System.Windows.Forms.Label label40 = this.lblWOProfit;
		size = new System.Drawing.Size(89, 13);
		label40.Size = size;
		this.lblWOProfit.TabIndex = 54;
		this.lblWOProfit.Text = "Work Order Profit";
		this.lblCostColors.AutoSize = true;
		System.Windows.Forms.Label label41 = this.lblCostColors;
		location = new System.Drawing.Point(495, 20);
		label41.Location = location;
		this.lblCostColors.Name = "lblCostColors";
		System.Windows.Forms.Label label42 = this.lblCostColors;
		size = new System.Drawing.Size(91, 13);
		label42.Size = size;
		this.lblCostColors.TabIndex = 53;
		this.lblCostColors.Text = "Cost Sheet Colors";
		System.Windows.Forms.TextBox textBox19 = this.TextBox7;
		location = new System.Drawing.Point(385, 42);
		textBox19.Location = location;
		this.TextBox7.Name = "TextBox7";
		this.TextBox7.ReadOnly = true;
		System.Windows.Forms.TextBox textBox20 = this.TextBox7;
		size = new System.Drawing.Size(106, 20);
		textBox20.Size = size;
		this.TextBox7.TabIndex = 30;
		this.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label22;
		location = new System.Drawing.Point(258, 46);
		label43.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label44 = this.Label22;
		size = new System.Drawing.Size(113, 13);
		label44.Size = size;
		this.Label22.TabIndex = 29;
		this.Label22.Text = "Total Work Order Cost";
		System.Windows.Forms.TextBox textBox21 = this.txtMaterialCost;
		location = new System.Drawing.Point(113, 42);
		textBox21.Location = location;
		this.txtMaterialCost.Name = "txtMaterialCost";
		this.txtMaterialCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtMaterialCost;
		size = new System.Drawing.Size(130, 20);
		textBox22.Size = size;
		this.txtMaterialCost.TabIndex = 26;
		this.txtMaterialCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtOverheadCost.BackColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.TextBox textBox23 = this.txtOverheadCost;
		location = new System.Drawing.Point(113, 66);
		textBox23.Location = location;
		this.txtOverheadCost.Name = "txtOverheadCost";
		System.Windows.Forms.TextBox textBox24 = this.txtOverheadCost;
		size = new System.Drawing.Size(130, 20);
		textBox24.Size = size;
		this.txtOverheadCost.TabIndex = 25;
		this.txtOverheadCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtAdditionalCost.BackColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.TextBox textBox25 = this.txtAdditionalCost;
		location = new System.Drawing.Point(385, 20);
		textBox25.Location = location;
		this.txtAdditionalCost.Name = "txtAdditionalCost";
		System.Windows.Forms.TextBox textBox26 = this.txtAdditionalCost;
		size = new System.Drawing.Size(106, 20);
		textBox26.Size = size;
		this.txtAdditionalCost.TabIndex = 24;
		this.txtAdditionalCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label18;
		location = new System.Drawing.Point(266, 20);
		label45.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label46 = this.Label18;
		size = new System.Drawing.Size(77, 13);
		label46.Size = size;
		this.Label18.TabIndex = 23;
		this.Label18.Text = "Additional Cost";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label19;
		location = new System.Drawing.Point(17, 69);
		label47.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label48 = this.Label19;
		size = new System.Drawing.Size(80, 13);
		label48.Size = size;
		this.Label19.TabIndex = 22;
		this.Label19.Text = "OverHead Cost";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label20;
		location = new System.Drawing.Point(17, 23);
		label49.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label50 = this.Label20;
		size = new System.Drawing.Size(85, 13);
		label50.Size = size;
		this.Label20.TabIndex = 21;
		this.Label20.Text = "Operational Cost";
		System.Windows.Forms.TextBox textBox27 = this.txtOperationalCost;
		location = new System.Drawing.Point(113, 19);
		textBox27.Location = location;
		this.txtOperationalCost.Name = "txtOperationalCost";
		this.txtOperationalCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.txtOperationalCost;
		size = new System.Drawing.Size(130, 20);
		textBox28.Size = size;
		this.txtOperationalCost.TabIndex = 19;
		this.txtOperationalCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label21;
		location = new System.Drawing.Point(21, 46);
		label51.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label52 = this.Label21;
		size = new System.Drawing.Size(68, 13);
		label52.Size = size;
		this.Label21.TabIndex = 20;
		this.Label21.Text = "Material Cost";
		this.GroupBox9.Controls.Add(this.lblProfitTypeCost);
		this.GroupBox9.Controls.Add(this.cmbWOColor);
		this.GroupBox9.Controls.Add(this.Label23);
		this.GroupBox9.Controls.Add(this.txtWOQtyCost);
		this.GroupBox9.Controls.Add(this.Label27);
		this.GroupBox9.Controls.Add(this.txtProfitCost);
		this.GroupBox9.Controls.Add(this.Label25);
		this.GroupBox9.Controls.Add(this.txtLineItemCost);
		this.GroupBox9.Controls.Add(this.txtProductCost);
		this.GroupBox9.Controls.Add(this.txtWONoCost);
		this.GroupBox9.Controls.Add(this.Label15);
		this.GroupBox9.Controls.Add(this.Label16);
		this.GroupBox9.Controls.Add(this.Label17);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox9;
		location = new System.Drawing.Point(6, 6);
		groupBox15.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox9;
		size = new System.Drawing.Size(300, 187);
		groupBox16.Size = size;
		this.GroupBox9.TabIndex = 10;
		this.GroupBox9.TabStop = false;
		System.Windows.Forms.Label label53 = this.lblProfitTypeCost;
		location = new System.Drawing.Point(194, 97);
		label53.Location = location;
		this.lblProfitTypeCost.Name = "lblProfitTypeCost";
		System.Windows.Forms.Label label54 = this.lblProfitTypeCost;
		size = new System.Drawing.Size(89, 15);
		label54.Size = size;
		this.lblProfitTypeCost.TabIndex = 63;
		this.lblProfitTypeCost.Text = "Profit Margin";
		this.cmbWOColor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox19 = this.cmbWOColor;
		location = new System.Drawing.Point(110, 146);
		comboBox19.Location = location;
		this.cmbWOColor.Name = "cmbWOColor";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbWOColor;
		size = new System.Drawing.Size(162, 21);
		comboBox20.Size = size;
		this.cmbWOColor.TabIndex = 62;
		System.Windows.Forms.Label label55 = this.Label23;
		location = new System.Drawing.Point(18, 147);
		label55.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label56 = this.Label23;
		size = new System.Drawing.Size(87, 15);
		label56.Size = size;
		this.Label23.TabIndex = 61;
		this.Label23.Text = "Color";
		System.Windows.Forms.TextBox textBox29 = this.txtWOQtyCost;
		location = new System.Drawing.Point(108, 119);
		textBox29.Location = location;
		this.txtWOQtyCost.Name = "txtWOQtyCost";
		this.txtWOQtyCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.txtWOQtyCost;
		size = new System.Drawing.Size(162, 20);
		textBox30.Size = size;
		this.txtWOQtyCost.TabIndex = 60;
		this.txtWOQtyCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label57 = this.Label27;
		location = new System.Drawing.Point(18, 120);
		label57.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label58 = this.Label27;
		size = new System.Drawing.Size(100, 15);
		label58.Size = size;
		this.Label27.TabIndex = 59;
		this.Label27.Text = "WO Quantity";
		System.Windows.Forms.TextBox textBox31 = this.txtProfitCost;
		location = new System.Drawing.Point(108, 93);
		textBox31.Location = location;
		this.txtProfitCost.Name = "txtProfitCost";
		this.txtProfitCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox32 = this.txtProfitCost;
		size = new System.Drawing.Size(84, 20);
		textBox32.Size = size;
		this.txtProfitCost.TabIndex = 58;
		this.txtProfitCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label59 = this.Label25;
		location = new System.Drawing.Point(18, 93);
		label59.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label60 = this.Label25;
		size = new System.Drawing.Size(84, 15);
		label60.Size = size;
		this.Label25.TabIndex = 57;
		this.Label25.Text = "Profit Margin";
		System.Windows.Forms.TextBox textBox33 = this.txtLineItemCost;
		location = new System.Drawing.Point(108, 41);
		textBox33.Location = location;
		this.txtLineItemCost.Name = "txtLineItemCost";
		this.txtLineItemCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox34 = this.txtLineItemCost;
		size = new System.Drawing.Size(162, 20);
		textBox34.Size = size;
		this.txtLineItemCost.TabIndex = 56;
		this.txtProductCost.Enabled = false;
		System.Windows.Forms.TextBox textBox35 = this.txtProductCost;
		location = new System.Drawing.Point(108, 67);
		textBox35.Location = location;
		this.txtProductCost.Name = "txtProductCost";
		this.txtProductCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox36 = this.txtProductCost;
		size = new System.Drawing.Size(162, 20);
		textBox36.Size = size;
		this.txtProductCost.TabIndex = 55;
		System.Windows.Forms.TextBox textBox37 = this.txtWONoCost;
		location = new System.Drawing.Point(108, 14);
		textBox37.Location = location;
		this.txtWONoCost.Name = "txtWONoCost";
		this.txtWONoCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox38 = this.txtWONoCost;
		size = new System.Drawing.Size(162, 20);
		textBox38.Size = size;
		this.txtWONoCost.TabIndex = 54;
		System.Windows.Forms.Label label61 = this.Label15;
		location = new System.Drawing.Point(18, 41);
		label61.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label62 = this.Label15;
		size = new System.Drawing.Size(87, 15);
		label62.Size = size;
		this.Label15.TabIndex = 53;
		this.Label15.Text = "Line Item";
		System.Windows.Forms.Label label63 = this.Label16;
		location = new System.Drawing.Point(18, 67);
		label63.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label64 = this.Label16;
		size = new System.Drawing.Size(100, 15);
		label64.Size = size;
		this.Label16.TabIndex = 52;
		this.Label16.Text = "Product";
		System.Windows.Forms.Label label65 = this.Label17;
		location = new System.Drawing.Point(18, 17);
		label65.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label66 = this.Label17;
		size = new System.Drawing.Size(100, 15);
		label66.Size = size;
		this.Label17.TabIndex = 51;
		this.Label17.Text = "Work Order #";
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox6;
		location = new System.Drawing.Point(6, 199);
		groupBox17.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 327);
		groupBox18.Size = size;
		this.GroupBox6.TabIndex = 10;
		this.GroupBox6.TabStop = false;
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox8.Controls.Add(this.grdWOOperations);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox8;
		location = new System.Drawing.Point(6, 11);
		groupBox19.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox8;
		size = new System.Drawing.Size(495, 310);
		groupBox20.Size = size;
		this.GroupBox8.TabIndex = 8;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Operational Cost";
		this.grdWOOperations.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdWOOperations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWOOperations.FrozenColumns = 4;
		this.grdWOOperations.GroupByBoxVisible = false;
		this.grdWOOperations.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdWOOperations;
		location = new System.Drawing.Point(3, 52);
		gridEX3.Location = location;
		this.grdWOOperations.Name = "grdWOOperations";
		this.grdWOOperations.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdWOOperations;
		size = new System.Drawing.Size(486, 251);
		gridEX4.Size = size;
		this.grdWOOperations.TabIndex = 5;
		this.grdWOOperations.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWOOperations.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox7.Controls.Add(this.grdMaterial);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox7;
		location = new System.Drawing.Point(507, 11);
		groupBox21.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox7;
		size = new System.Drawing.Size(496, 310);
		groupBox22.Size = size;
		this.GroupBox7.TabIndex = 7;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Material Cost";
		this.grdMaterial.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdMaterial.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMaterial.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMaterial.FrozenColumns = 4;
		this.grdMaterial.GroupByBoxVisible = false;
		this.grdMaterial.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdMaterial;
		location = new System.Drawing.Point(3, 52);
		gridEX5.Location = location;
		this.grdMaterial.Name = "grdMaterial";
		this.grdMaterial.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdMaterial;
		size = new System.Drawing.Size(488, 251);
		gridEX6.Size = size;
		this.grdMaterial.TabIndex = 5;
		this.grdMaterial.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMaterial.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgWOTemp.Controls.Add(this.GroupBox2);
		this.TabPgWOTemp.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgWOTemp = this.TabPgWOTemp;
		location = new System.Drawing.Point(4, 22);
		tabPgWOTemp.Location = location;
		this.TabPgWOTemp.Name = "TabPgWOTemp";
		System.Windows.Forms.TabPage tabPgWOTemp2 = this.TabPgWOTemp;
		margin = new System.Windows.Forms.Padding(3);
		tabPgWOTemp2.Padding = margin;
		System.Windows.Forms.TabPage tabPgWOTemp3 = this.TabPgWOTemp;
		size = new System.Drawing.Size(1020, 530);
		tabPgWOTemp3.Size = size;
		this.TabPgWOTemp.TabIndex = 2;
		this.TabPgWOTemp.Text = "WO Sequence";
		this.TabPgWOTemp.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdWOSequence);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox2;
		location = new System.Drawing.Point(5, 142);
		groupBox23.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 379);
		groupBox24.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.grdWOSequence.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdWOSequence.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWOSequence.GroupByBoxVisible = false;
		this.grdWOSequence.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdWOSequence;
		location = new System.Drawing.Point(6, 54);
		gridEX7.Location = location;
		this.grdWOSequence.Name = "grdWOSequence";
		this.grdWOSequence.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdWOSequence;
		size = new System.Drawing.Size(999, 319);
		gridEX8.Size = size;
		this.grdWOSequence.TabIndex = 4;
		this.grdWOSequence.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWOSequence.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.btnCheckDepts);
		this.GroupBox1.Controls.Add(this.GroupBox15);
		this.GroupBox1.Controls.Add(this.txtLineItemSeq);
		this.GroupBox1.Controls.Add(this.txtProductSeq);
		this.GroupBox1.Controls.Add(this.txtWONoSeq);
		this.GroupBox1.Controls.Add(this.Label11);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.Label14);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox1;
		location = new System.Drawing.Point(4, 8);
		groupBox25.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 128);
		groupBox26.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button13 = this.btnCheckDepts;
		location = new System.Drawing.Point(677, 68);
		button13.Location = location;
		this.btnCheckDepts.Name = "btnCheckDepts";
		System.Windows.Forms.Button button14 = this.btnCheckDepts;
		size = new System.Drawing.Size(117, 44);
		button14.Size = size;
		this.btnCheckDepts.TabIndex = 54;
		this.btnCheckDepts.Text = "Check Departments";
		this.btnCheckDepts.UseVisualStyleBackColor = true;
		this.GroupBox15.Controls.Add(this.cmbDepartments);
		this.GroupBox15.Controls.Add(this.Label34);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox15;
		location = new System.Drawing.Point(304, 17);
		groupBox27.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox15;
		size = new System.Drawing.Size(328, 49);
		groupBox28.Size = size;
		this.GroupBox15.TabIndex = 53;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "Add Departments";
		this.cmbDepartments.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox21 = this.cmbDepartments;
		location = new System.Drawing.Point(138, 19);
		comboBox21.Location = location;
		this.cmbDepartments.Name = "cmbDepartments";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbDepartments;
		size = new System.Drawing.Size(165, 21);
		comboBox22.Size = size;
		this.cmbDepartments.TabIndex = 52;
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label34;
		location = new System.Drawing.Point(24, 22);
		label67.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label68 = this.Label34;
		size = new System.Drawing.Size(67, 13);
		label68.Size = size;
		this.Label34.TabIndex = 51;
		this.Label34.Text = "Departments";
		this.txtLineItemSeq.Enabled = false;
		System.Windows.Forms.TextBox textBox39 = this.txtLineItemSeq;
		location = new System.Drawing.Point(112, 61);
		textBox39.Location = location;
		this.txtLineItemSeq.Name = "txtLineItemSeq";
		this.txtLineItemSeq.ReadOnly = true;
		System.Windows.Forms.TextBox textBox40 = this.txtLineItemSeq;
		size = new System.Drawing.Size(121, 20);
		textBox40.Size = size;
		this.txtLineItemSeq.TabIndex = 50;
		this.txtProductSeq.Enabled = false;
		System.Windows.Forms.TextBox textBox41 = this.txtProductSeq;
		location = new System.Drawing.Point(112, 93);
		textBox41.Location = location;
		this.txtProductSeq.Name = "txtProductSeq";
		this.txtProductSeq.ReadOnly = true;
		System.Windows.Forms.TextBox textBox42 = this.txtProductSeq;
		size = new System.Drawing.Size(121, 20);
		textBox42.Size = size;
		this.txtProductSeq.TabIndex = 49;
		System.Windows.Forms.TextBox textBox43 = this.txtWONoSeq;
		location = new System.Drawing.Point(112, 25);
		textBox43.Location = location;
		this.txtWONoSeq.Name = "txtWONoSeq";
		this.txtWONoSeq.ReadOnly = true;
		System.Windows.Forms.TextBox textBox44 = this.txtWONoSeq;
		size = new System.Drawing.Size(121, 20);
		textBox44.Size = size;
		this.txtWONoSeq.TabIndex = 48;
		System.Windows.Forms.Label label69 = this.Label11;
		location = new System.Drawing.Point(22, 61);
		label69.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label70 = this.Label11;
		size = new System.Drawing.Size(87, 15);
		label70.Size = size;
		this.Label11.TabIndex = 44;
		this.Label11.Text = "Line Item";
		System.Windows.Forms.Label label71 = this.Label12;
		location = new System.Drawing.Point(22, 93);
		label71.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label72 = this.Label12;
		size = new System.Drawing.Size(100, 15);
		label72.Size = size;
		this.Label12.TabIndex = 43;
		this.Label12.Text = "Product";
		System.Windows.Forms.Label label73 = this.Label14;
		location = new System.Drawing.Point(22, 28);
		label73.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label74 = this.Label14;
		size = new System.Drawing.Size(100, 15);
		label74.Size = size;
		this.Label14.TabIndex = 42;
		this.Label14.Text = "Work Order #";
		this.GroupBox4.Controls.Add(this.Label13);
		this.GroupBox4.Controls.Add(this.cmbTemplates);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox4;
		location = new System.Drawing.Point(303, 68);
		groupBox29.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox4;
		size = new System.Drawing.Size(326, 54);
		groupBox30.Size = size;
		this.GroupBox4.TabIndex = 11;
		this.GroupBox4.TabStop = false;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label13;
		location = new System.Drawing.Point(12, 23);
		label75.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label76 = this.Label13;
		size = new System.Drawing.Size(109, 13);
		label76.Size = size;
		this.Label13.TabIndex = 9;
		this.Label13.Text = "Load From Templates";
		this.cmbTemplates.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox23 = this.cmbTemplates;
		location = new System.Drawing.Point(138, 19);
		comboBox23.Location = location;
		this.cmbTemplates.Name = "cmbTemplates";
		System.Windows.Forms.ComboBox comboBox24 = this.cmbTemplates;
		size = new System.Drawing.Size(166, 21);
		comboBox24.Size = size;
		this.cmbTemplates.TabIndex = 10;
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
		this.GroupBox5.Controls.Add(this.grdWORecords);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox31.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox32.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.grdWORecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdWORecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdWORecords.EmptyRows = true;
		this.grdWORecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWORecords.FrozenColumns = 4;
		this.grdWORecords.GroupByBoxVisible = false;
		this.grdWORecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdWORecords;
		location = new System.Drawing.Point(8, 56);
		gridEX9.Location = location;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdWORecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX10.Margin = margin;
		this.grdWORecords.Name = "grdWORecords";
		this.grdWORecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdWORecords;
		size = new System.Drawing.Size(1001, 458);
		gridEX11.Size = size;
		this.grdWORecords.TabIndex = 4;
		this.grdWORecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWORecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 14;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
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
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button29.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button30 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button31.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button32 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button33.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button34 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ChkPrintCost);
		this.Panel1.Controls.Add(this.ToolStrip1);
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
		this.ChkPrintCost.AutoSize = true;
		System.Windows.Forms.CheckBox chkPrintCost = this.ChkPrintCost;
		location = new System.Drawing.Point(777, 22);
		chkPrintCost.Location = location;
		this.ChkPrintCost.Name = "ChkPrintCost";
		System.Windows.Forms.CheckBox chkPrintCost2 = this.ChkPrintCost;
		size = new System.Drawing.Size(71, 17);
		chkPrintCost2.Size = size;
		this.ChkPrintCost.TabIndex = 55;
		this.ChkPrintCost.Text = "Print Cost";
		this.ChkPrintCost.UseVisualStyleBackColor = true;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(861, 7);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 54;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.btnReport, this.btnOperationsReport, this.btnMaterialsReport, this.btnWOCostSheet, this.btnWOSequence, this.btnPlanCard });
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
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem.Size = size;
		this.btnReport.Text = "WO Qty Report";
		this.btnOperationsReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnOperationsReport.Name = "btnOperationsReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnOperationsReport;
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem2.Size = size;
		this.btnOperationsReport.Text = "WO Operations Report";
		this.btnMaterialsReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnMaterialsReport.Name = "btnMaterialsReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnMaterialsReport;
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem3.Size = size;
		this.btnMaterialsReport.Text = "WO Materials Report";
		this.btnWOCostSheet.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnWOCostSheet.Name = "btnWOCostSheet";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnWOCostSheet;
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem4.Size = size;
		this.btnWOCostSheet.Text = "WO Cost Sheet";
		this.btnWOSequence.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnWOSequence.Name = "btnWOSequence";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnWOSequence;
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem5.Size = size;
		this.btnWOSequence.Text = "WO Sequence";
		this.btnPlanCard.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPlanCard.Name = "btnPlanCard";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnPlanCard;
		size = new System.Drawing.Size(193, 22);
		toolStripMenuItem6.Size = size;
		this.btnPlanCard.Text = "Plan Card";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 16);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdWOQty;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlProductCode2.AllowHold = false;
		this.UiCtrlProductCode2.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode2.ApplyLineItemFilter = true;
		this.UiCtrlProductCode2.BarcodeType = "";
		this.UiCtrlProductCode2.batchNo = "";
		this.UiCtrlProductCode2.ClearAfterSelection = false;
		this.UiCtrlProductCode2.CombinitionCode = "";
		this.UiCtrlProductCode2.CombinitionID = 0;
		this.UiCtrlProductCode2.CombinitionName = "";
		this.UiCtrlProductCode2.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode2.ConFactor = 1.0;
		this.UiCtrlProductCode2.CostPrice = 0.0;
		this.UiCtrlProductCode2.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode2.EditMask = null;
		this.UiCtrlProductCode2.EnableMissedSale = false;
		this.UiCtrlProductCode2.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode2.FilterByLineItemCombo = this.cmbLineItem;
		this.UiCtrlProductCode2.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode2.IsNestedBarcode = false;
		this.UiCtrlProductCode2.IsNewRecord = false;
		this.UiCtrlProductCode2.IsOneLoadLineItem = false;
		this.UiCtrlProductCode2.IsWeightedBarcode = false;
		this.UiCtrlProductCode2.KeepFocus = false;
		this.UiCtrlProductCode2.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.LastSelectedLineItem = null;
		this.UiCtrlProductCode2.LineItemID = 0;
		this.UiCtrlProductCode2.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode2;
		location = new System.Drawing.Point(370, 113);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode2.Name = "UiCtrlProductCode2";
		this.UiCtrlProductCode2.NestedBarcodeID = 0L;
		this.UiCtrlProductCode2.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode2.NewMode = true;
		this.UiCtrlProductCode2.Price = 0.0;
		this.UiCtrlProductCode2.ProdControl = null;
		this.UiCtrlProductCode2.ProductCode = "";
		this.UiCtrlProductCode2.ProductCombinitionID = 0;
		this.UiCtrlProductCode2.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode2.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductID = 0;
		this.UiCtrlProductCode2.ProductItemID = 0;
		this.UiCtrlProductCode2.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Remarks = "";
		this.UiCtrlProductCode2.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode2.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode2;
		size = new System.Drawing.Size(120, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode2.SizeCode = "";
		this.UiCtrlProductCode2.SizeID = 0;
		this.UiCtrlProductCode2.SizeName = "";
		this.UiCtrlProductCode2.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Stock = 0.0;
		this.UiCtrlProductCode2.SupplierID = "";
		this.UiCtrlProductCode2.TabIndex = 74;
		this.UiCtrlProductCode2.Tag = null;
		this.UiCtrlProductCode2.UsingForSessions = false;
		this.UiCtrlProductCode2.VAT = 0.0;
		this.UiCtrlProductCode2.VatType = "";
		this.UiCtrlProductCode2.VatValue = 0.0;
		this.UiCtrlProductCode2.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = false;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.Enabled = false;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.cmbLineItem;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = true;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode4 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(108, 111);
		uiCtrlProductCode4.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = true;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode5 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(122, 20);
		uiCtrlProductCode5.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 73;
		this.UiCtrlProductCode1.Tag = null;
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.AllowHold = false;
		this.UiCtrlProductCode3.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode3.ApplyLineItemFilter = true;
		this.UiCtrlProductCode3.BarcodeType = "";
		this.UiCtrlProductCode3.batchNo = "";
		this.UiCtrlProductCode3.ClearAfterSelection = false;
		this.UiCtrlProductCode3.CombinitionCode = "";
		this.UiCtrlProductCode3.CombinitionID = 0;
		this.UiCtrlProductCode3.CombinitionName = "";
		this.UiCtrlProductCode3.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode3.ConFactor = 1.0;
		this.UiCtrlProductCode3.CostPrice = 0.0;
		this.UiCtrlProductCode3.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode3.EditMask = null;
		this.UiCtrlProductCode3.EnableMissedSale = false;
		this.UiCtrlProductCode3.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode3.FilterByLineItemCombo = this.cmbRawMaterialLineItem;
		this.UiCtrlProductCode3.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode3.IsNestedBarcode = false;
		this.UiCtrlProductCode3.IsNewRecord = false;
		this.UiCtrlProductCode3.IsOneLoadLineItem = false;
		this.UiCtrlProductCode3.IsWeightedBarcode = false;
		this.UiCtrlProductCode3.KeepFocus = false;
		this.UiCtrlProductCode3.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.LastSelectedLineItem = null;
		this.UiCtrlProductCode3.LineItemID = 0;
		this.UiCtrlProductCode3.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode6 = this.UiCtrlProductCode3;
		location = new System.Drawing.Point(170, 21);
		uiCtrlProductCode6.Location = location;
		this.UiCtrlProductCode3.Name = "UiCtrlProductCode3";
		this.UiCtrlProductCode3.NestedBarcodeID = 0L;
		this.UiCtrlProductCode3.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode3.NewMode = true;
		this.UiCtrlProductCode3.Price = 0.0;
		this.UiCtrlProductCode3.ProdControl = null;
		this.UiCtrlProductCode3.ProductCode = "";
		this.UiCtrlProductCode3.ProductCombinitionID = 0;
		this.UiCtrlProductCode3.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.ProductID = 0;
		this.UiCtrlProductCode3.ProductItemID = 0;
		this.UiCtrlProductCode3.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.Remarks = "";
		this.UiCtrlProductCode3.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode3.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode7 = this.UiCtrlProductCode3;
		size = new System.Drawing.Size(119, 20);
		uiCtrlProductCode7.Size = size;
		this.UiCtrlProductCode3.SizeCode = "";
		this.UiCtrlProductCode3.SizeID = 0;
		this.UiCtrlProductCode3.SizeName = "";
		this.UiCtrlProductCode3.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode3.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode3.Stock = 0.0;
		this.UiCtrlProductCode3.SupplierID = "";
		this.UiCtrlProductCode3.TabIndex = 73;
		this.UiCtrlProductCode3.Tag = null;
		this.UiCtrlProductCode3.UsingForSessions = false;
		this.UiCtrlProductCode3.VAT = 0.0;
		this.UiCtrlProductCode3.VatType = "";
		this.UiCtrlProductCode3.VatValue = 0.0;
		this.UiCtrlProductCode3.WhichKeyPressed = System.Windows.Forms.Keys.None;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(3, 17);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdWOOperations;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(486, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 9;
		this.UiCtrlGridBar3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(6, 17);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdMaterial;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(486, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar5.TabIndex = 10;
		this.UiCtrlGridBar5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 19);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdWOSequence;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(8, 20);
		uiCtrlGridBar10.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar4;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		uiCtrlGridBar11.Margin = margin;
		this.UiCtrlGridBar4.MyGrid = this.grdWORecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(995, 30);
		uiCtrlGridBar12.Size = size;
		this.UiCtrlGridBar4.TabIndex = 2;
		this.UiCtrlGridBar4.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabWO);
		this.KeyPreview = true;
		this.Name = "frmWorkOrder";
		this.Tag = "frmWorkOrder";
		this.Text = "Work Order";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabWO.ResumeLayout(false);
		this.TabPgWO.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWOQty).EndInit();
		this.dtpIssueDate.ResumeLayout(false);
		this.dtpIssueDate.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.TabPgWOCost.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWOOperations).EndInit();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMaterial).EndInit();
		this.TabPgWOTemp.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWOSequence).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWORecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdWOSequence.AllowEdit = InheritableBoolean.True;
		grdWOSequence.RootTable.Columns[0].FormatString = "";
		grdWOSequence.RootTable.Columns[0].Visible = false;
		grdWOSequence.RootTable.Columns[2].Width = 60;
		grdWOSequence.RootTable.Columns[2].EditType = EditType.TextBox;
		grdWOSequence.RootTable.Columns[2].FormatString = "";
		grdWOSequence.RootTable.Columns[2].Selectable = true;
		grdWOSequence.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdWOSequence.RootTable.Columns[3].Width = 120;
		grdWOSequence.RootTable.Columns[3].FormatString = "";
		grdWOSequence.RootTable.Columns[1].Width = 120;
		grdWOSequence.RootTable.Columns[1].FormatString = "";
		grdWOSequence.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdWOSequence.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdWOSequence.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdWOSequence.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdWOSequence.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWOSequence.Name, grdWOSequence);
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyOperationGridSettings(string Condition = "")
	{
		grdWOOperations.AllowEdit = InheritableBoolean.True;
		grdWOOperations.RootTable.Columns[0].FormatString = "";
		grdWOOperations.RootTable.Columns[0].Visible = false;
		grdWOOperations.RootTable.Columns[2].FormatString = "";
		grdWOOperations.RootTable.Columns[2].Visible = false;
		grdWOOperations.RootTable.Columns[1].Width = 120;
		grdWOOperations.RootTable.Columns[1].FormatString = "";
		grdWOOperations.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdWOOperations.RootTable.Columns[3].FormatString = "";
		grdWOOperations.RootTable.Columns[3].Width = 120;
		grdWOOperations.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdWOOperations.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		bool flag = new WorkOrderDAL().CheckWO(intPkId);
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag))
		{
			grdWOOperations.RootTable.Columns[4].EditType = EditType.NoEdit;
		}
		else
		{
			grdWOOperations.RootTable.Columns[4].Selectable = true;
			grdWOOperations.RootTable.Columns[4].EditType = EditType.TextBox;
		}
		grdWOOperations.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdWOOperations.RootTable.Columns[5].Width = 60;
		grdWOOperations.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdWOOperations.RootTable.Columns[5].EditType = EditType.NoEdit;
		grdWOOperations.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdWOOperations.RootTable.Columns[6].EditType = EditType.NoEdit;
		grdWOOperations.RootTable.Columns[7].Width = 60;
		grdWOOperations.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdWOOperations.RootTable.Columns[7].EditType = EditType.NoEdit;
		grdWOOperations.RootTable.Columns[8].FormatString = "";
		grdWOOperations.RootTable.Columns[8].Width = 120;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag))
		{
			grdWOOperations.RootTable.Columns[8].EditType = EditType.NoEdit;
		}
		else
		{
			grdWOOperations.RootTable.Columns[8].EditType = EditType.TextBox;
		}
		grdWOOperations.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
		grdWOOperations.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdWOOperations.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
		grdWOOperations.RootTable.Columns[4].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdWOOperations.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		grdWOOperations.RootTable.Columns[5].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdWOOperations.RootTable.Columns[7].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdWOOperations.RootTable.Columns[4].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdWOOperations.RootTable.Columns[5].Visible = false;
		}
		grdWOOperations.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdWOOperations.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		if (mobjControlList["disableCost"] == null)
		{
			grdWOOperations.RootTable.Columns[4].EditType = EditType.TextBox;
			grdWOOperations.RootTable.Columns[8].EditType = EditType.TextBox;
			grdWOOperations.RootTable.Columns["Delete"].Visible = true;
		}
		else
		{
			grdWOOperations.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdWOOperations.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdWOOperations.RootTable.Columns["Delete"].Visible = false;
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdWOOperations.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWOOperations.Name, grdWOOperations);
	}

	public void ApplyMaterialGridSettings(string Condition = "")
	{
		grdMaterial.AllowEdit = InheritableBoolean.True;
		grdMaterial.RootTable.Columns[0].FormatString = "";
		grdMaterial.RootTable.Columns[0].Visible = false;
		grdMaterial.RootTable.Columns[2].FormatString = "";
		grdMaterial.RootTable.Columns[2].Visible = false;
		grdMaterial.RootTable.Columns[1].Width = 120;
		grdMaterial.RootTable.Columns[1].FormatString = "";
		grdMaterial.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns[3].FormatString = "";
		grdMaterial.RootTable.Columns[3].Width = 120;
		grdMaterial.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdMaterial.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		bool flag = new WorkOrderDAL().CheckWO(intPkId);
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag))
		{
			grdMaterial.RootTable.Columns[4].EditType = EditType.NoEdit;
		}
		else
		{
			grdMaterial.RootTable.Columns[4].Selectable = true;
			grdMaterial.RootTable.Columns[4].EditType = EditType.TextBox;
		}
		grdMaterial.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdMaterial.RootTable.Columns[5].Width = 60;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag))
		{
			grdMaterial.RootTable.Columns[5].EditType = EditType.NoEdit;
		}
		else
		{
			grdMaterial.RootTable.Columns[5].Selectable = true;
			grdMaterial.RootTable.Columns[5].EditType = EditType.TextBox;
		}
		grdMaterial.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdMaterial.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterial.RootTable.Columns[7].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns[7].Width = 60;
		grdMaterial.RootTable.Columns[8].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdMaterial.RootTable.Columns[8].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns[9].Width = 60;
		grdMaterial.RootTable.Columns[9].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns[9].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterial.RootTable.Columns[10].FormatString = "";
		grdMaterial.RootTable.Columns[10].Width = 120;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag))
		{
			grdMaterial.RootTable.Columns[10].EditType = EditType.NoEdit;
		}
		else
		{
			grdMaterial.RootTable.Columns[10].EditType = EditType.TextBox;
		}
		grdMaterial.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
		grdMaterial.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterial.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		grdMaterial.RootTable.Columns[5].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
		grdMaterial.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
		grdMaterial.RootTable.Columns[9].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		grdMaterial.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
		grdMaterial.RootTable.Columns[4].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdMaterial.RootTable.Columns[4].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdMaterial.RootTable.Columns[9].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdMaterial.RootTable.Columns[7].Visible = false;
		}
		grdMaterial.RootTable.Columns[6].EditType = EditType.NoEdit;
		grdMaterial.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdMaterial.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		if (mobjControlList["disableCost"] == null)
		{
			grdMaterial.RootTable.Columns[4].EditType = EditType.TextBox;
			grdMaterial.RootTable.Columns[10].EditType = EditType.TextBox;
			grdMaterial.RootTable.Columns[5].EditType = EditType.TextBox;
			grdMaterial.RootTable.Columns["Delete"].Visible = true;
		}
		else
		{
			grdMaterial.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns["Delete"].Visible = false;
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdMaterial.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdMaterial.Name, grdMaterial);
	}

	public void ApplyGridWORecordsSettings(string Condition = "")
	{
		grdWORecords.RootTable.Columns[0].FormatString = "";
		grdWORecords.RootTable.Columns[0].Visible = false;
		grdWORecords.RootTable.Columns[3].Visible = false;
		grdWORecords.RootTable.Columns[3].FormatString = "";
		grdWORecords.RootTable.Columns[5].Visible = false;
		grdWORecords.RootTable.Columns[5].FormatString = "";
		grdWORecords.RootTable.Columns[7].Visible = false;
		grdWORecords.RootTable.Columns[7].FormatString = "";
		grdWORecords.RootTable.Columns[15].Visible = false;
		grdWORecords.RootTable.Columns[15].FormatString = "";
		grdWORecords.RootTable.Columns[2].Width = 60;
		grdWORecords.RootTable.Columns[2].FormatString = "";
		grdWORecords.RootTable.Columns[2].Caption = "Customer Order No";
		grdWORecords.RootTable.Columns[1].Width = 120;
		grdWORecords.RootTable.Columns[1].FormatString = "";
		grdWORecords.RootTable.Columns[4].Width = 120;
		grdWORecords.RootTable.Columns[4].FormatString = "";
		grdWORecords.RootTable.Columns[6].Width = 120;
		grdWORecords.RootTable.Columns[6].FormatString = "";
		grdWORecords.RootTable.Columns[8].Width = 120;
		grdWORecords.RootTable.Columns[8].FormatString = "";
		grdWORecords.RootTable.Columns[10].Width = 60;
		grdWORecords.RootTable.Columns[10].FormatString = "";
		grdWORecords.RootTable.Columns[19].Width = 60;
		grdWORecords.RootTable.Columns[19].FormatString = "";
		grdWORecords.RootTable.Columns[11].Width = 60;
		grdWORecords.RootTable.Columns[11].FormatString = "";
		grdWORecords.RootTable.Columns[12].Width = 60;
		grdWORecords.RootTable.Columns[12].FormatString = "";
		grdWORecords.RootTable.Columns[13].Width = 60;
		grdWORecords.RootTable.Columns[13].FormatString = "";
		grdWORecords.RootTable.Columns[14].Width = 60;
		grdWORecords.RootTable.Columns[14].FormatString = "";
		grdWORecords.RootTable.Columns[16].FormatString = "";
		grdWORecords.RootTable.Columns[16].Width = 120;
		grdWORecords.RootTable.Columns[17].Width = 60;
		grdWORecords.RootTable.Columns[17].FormatString = "";
		grdWORecords.RootTable.Columns[18].Width = 60;
		grdWORecords.RootTable.Columns[18].FormatString = "";
		grdWORecords.RootTable.Columns[20].Width = 120;
		grdWORecords.RootTable.Columns[20].FormatString = "";
		grdWORecords.RootTable.Columns[21].Width = 60;
		grdWORecords.RootTable.Columns[21].FormatString = "";
		grdWORecords.RootTable.Columns[22].Width = 60;
		grdWORecords.RootTable.Columns[22].FormatString = "";
		grdWORecords.RootTable.Columns[23].Width = 60;
		grdWORecords.RootTable.Columns[23].FormatString = "";
		grdWORecords.RootTable.Columns[24].Width = 60;
		grdWORecords.RootTable.Columns[24].FormatString = "";
		grdWORecords.RootTable.Columns[9].FormatString = "";
		grdWORecords.RootTable.Columns[9].Visible = Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("ShowColorColumnOnRecordTab"));
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWORecords.Name, grdWORecords);
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdWORecords.RootTable.Columns[18].Visible = false;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdWORecords.RootTable.Columns[17].Visible = false;
		}
		if (mobjControlList["btnCloseWorkOrder"] == null)
		{
			grdWORecords.RootTable.Columns[25].Visible = false;
		}
		else
		{
			grdWORecords.RootTable.Columns[25].ButtonStyle = ButtonStyle.ButtonCell;
			grdWORecords.RootTable.Columns[25].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdWORecords.RootTable.Columns[25].Visible = true;
			grdWORecords.EmptyRows = false;
		}
		if (mobjControlList["disableCost"] == null)
		{
			txtOverheadCost.ReadOnly = false;
			txtOverheadCost.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			txtAdditionalCost.ReadOnly = false;
			txtAdditionalCost.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			return;
		}
		txtOverheadCost.ReadOnly = true;
		txtOverheadCost.BackColor = Color.GhostWhite;
		txtAdditionalCost.ReadOnly = true;
		txtAdditionalCost.BackColor = Color.GhostWhite;
		cmbDepartment.Enabled = false;
		cmbDeptJobs.Enabled = false;
		cmbDepartment1.Enabled = false;
		txtRawMaterialName.Enabled = false;
		UiCtrlProductCode3.Enabled = false;
	}

	public void ApplyQtyGridSettings(string Condition = "")
	{
		grdWOQty.EmptyRows = false;
		grdWOQty.RootTable.Columns[0].FormatString = "";
		grdWOQty.RootTable.Columns[0].Visible = false;
		grdWOQty.RootTable.Columns[1].Visible = false;
		grdWOQty.RootTable.Columns[1].FormatString = "";
		grdWOQty.RootTable.Columns[2].Width = 120;
		grdWOQty.RootTable.Columns[2].FormatString = "";
		grdWOQty.RootTable.Columns[2].EditType = EditType.NoEdit;
		checked
		{
			int num = grdWOQty.RootTable.Columns.Count - 3;
			int num2 = num;
			int num3 = 3;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				grdWOQty.RootTable.Columns[num3].EditType = EditType.TextBox;
				if (AllowQtyPoints)
				{
					grdWOQty.RootTable.Columns[num3].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				}
				else
				{
					grdWOQty.RootTable.Columns[num3].FormatString = "";
				}
				grdWOQty.RootTable.Columns[num3].Selectable = true;
				grdWOQty.RootTable.Columns[num3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdWOQty.RootTable.Columns[num3].TextAlignment = TextAlignment.Far;
				num3++;
			}
			grdWOQty.RootTable.Columns["TotalQty"].EditType = EditType.NoEdit;
			grdWOQty.RootTable.Columns[grdWOQty.RootTable.Columns.Count - 2].AggregateFunction = AggregateFunction.Sum;
			grdWOQty.RootTable.Columns[grdWOQty.RootTable.Columns.Count - 2].TextAlignment = TextAlignment.Far;
			if (AllowQtyPoints)
			{
				grdWOQty.RootTable.Columns["TotalQty"].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdWOQty.RootTable.Columns["TotalQty"].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			}
			else if (intPkId != 0)
			{
				grdWOQty.RootTable.Columns["TotalQty"].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdWOQty.RootTable.Columns["TotalQty"].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			}
			else
			{
				grdWOQty.RootTable.Columns["TotalQty"].FormatString = "";
				grdWOQty.RootTable.Columns["TotalQty"].TotalFormatString = "";
			}
			grdWOQty.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
			grdWOQty.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			try
			{
				grdWOQty.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWOQty.Name, grdWOQty);
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnAdd.Enabled = false;
				btnAddMaterial.Enabled = false;
				txtAdditionalCost.Enabled = false;
				txtOverheadCost.Enabled = false;
				cmbDepartments.Enabled = false;
				cmbTemplates.Enabled = false;
				TextBox9.Enabled = false;
				RadioButton1.Enabled = false;
				RadioButton2.Enabled = false;
				btnCheckDepts.Enabled = false;
				cmbProductColor.Enabled = false;
				grdWORecords.Enabled = true;
				grdWOQty.Enabled = false;
				grdWOSequence.Enabled = false;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				cmbLineItem.Enabled = true;
				txtOverheadCost.Enabled = true;
				txtAdditionalCost.Enabled = true;
				cmbDepartments.Enabled = true;
				cmbTemplates.Enabled = true;
				TextBox9.Enabled = true;
				RadioButton1.Enabled = true;
				RadioButton2.Enabled = true;
				btnNew.Enabled = false;
				btnCheckDepts.Enabled = false;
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
				btnReports.Enabled = false;
				SetNavigationButtons(Mode);
				grdWOQty.Enabled = true;
				grdWORecords.Enabled = false;
				cmbWOStatus.Enabled = false;
				grdWOQty.Enabled = true;
				grdWOOperations.Enabled = true;
				grdMaterial.Enabled = true;
				grdWOSequence.Enabled = true;
				grdWORecords.Enabled = true;
				grdWOQty.AllowEdit = InheritableBoolean.True;
				grdWOSequence.AllowEdit = InheritableBoolean.True;
				grdWOOperations.AllowEdit = InheritableBoolean.True;
				grdMaterial.AllowEdit = InheritableBoolean.True;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "In Process", TextCompare: false) == 0)
				{
					cmbLineItem.Enabled = false;
					UiCtrlProductCode1.Enabled = false;
					cmbProductColor.Enabled = true;
					btnReports.Enabled = true;
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnAddMaterial.Enabled = true;
					txtAdditionalCost.Enabled = true;
					txtOverheadCost.Enabled = true;
					btnAdd.Enabled = true;
					cmbDepartments.Enabled = true;
					cmbTemplates.Enabled = false;
					TextBox9.Enabled = true;
					RadioButton1.Enabled = true;
					RadioButton2.Enabled = true;
					btnCheckDepts.Enabled = true;
					cmbProductColor.Enabled = false;
					if (mobjControlList["btnUpdate"] == null)
					{
						btnUpdate.Enabled = false;
					}
					else
					{
						btnUpdate.Enabled = true;
					}
					btnDelete.Enabled = false;
					if ((TabWO.SelectedIndex == 1) | (TabWO.SelectedIndex == 2))
					{
						btnDelete.Enabled = false;
					}
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdWOQty.Enabled = false;
					grdWORecords.Enabled = true;
					grdWOSequence.Enabled = true;
					grdMaterial.Enabled = true;
					grdWOOperations.Enabled = true;
					if ((mobjControlList["cmbWOStatus"] == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0))
					{
						cmbWOStatus.Enabled = false;
					}
					else
					{
						cmbWOStatus.Enabled = true;
					}
					grdWOOperations.AllowEdit = InheritableBoolean.True;
					grdMaterial.AllowEdit = InheritableBoolean.True;
				}
				else
				{
					if (mobjControlList["disableCost"] == null)
					{
						cmbLineItem.Enabled = false;
						UiCtrlProductCode1.Enabled = false;
						cmbProductColor.Enabled = true;
						btnReports.Enabled = true;
						btnNew.Enabled = true;
						btnSave.Enabled = false;
						btnAddMaterial.Enabled = true;
						txtAdditionalCost.Enabled = true;
						txtOverheadCost.Enabled = true;
						btnAdd.Enabled = true;
						cmbDepartments.Enabled = true;
						cmbTemplates.Enabled = true;
						TextBox9.Enabled = true;
						RadioButton1.Enabled = true;
						RadioButton2.Enabled = true;
						btnCheckDepts.Enabled = false;
					}
					else
					{
						cmbLineItem.Enabled = false;
						UiCtrlProductCode1.Enabled = false;
						cmbProductColor.Enabled = true;
						btnReports.Enabled = true;
						btnNew.Enabled = true;
						btnSave.Enabled = false;
						btnAddMaterial.Enabled = false;
						txtAdditionalCost.Enabled = true;
						txtOverheadCost.Enabled = true;
						btnAdd.Enabled = false;
						cmbDepartments.Enabled = true;
						cmbTemplates.Enabled = true;
						TextBox9.Enabled = true;
						RadioButton1.Enabled = true;
						RadioButton2.Enabled = true;
						btnCheckDepts.Enabled = false;
					}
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
					if ((TabWO.SelectedIndex == 1) | (TabWO.SelectedIndex == 2))
					{
						btnDelete.Enabled = false;
					}
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdWOQty.Enabled = true;
					grdWORecords.Enabled = true;
					if ((mobjControlList["cmbWOStatus"] == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0))
					{
						cmbWOStatus.Enabled = false;
					}
					else
					{
						cmbWOStatus.Enabled = true;
					}
					grdWOQty.AllowEdit = InheritableBoolean.True;
					grdWOSequence.AllowEdit = InheritableBoolean.True;
					grdWOOperations.AllowEdit = InheritableBoolean.True;
					grdMaterial.AllowEdit = InheritableBoolean.True;
				}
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
				grdWOQty.Enabled = false;
				grdWORecords.Enabled = true;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = false;
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar4.btnCSV.Enabled = false;
				UiCtrlGridBar5.btnExport.Enabled = false;
				UiCtrlGridBar5.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
				UiCtrlGridBar4.btnPrint.Enabled = false;
				UiCtrlGridBar5.btnPrint.Enabled = false;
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
				if (TabWO.SelectedIndex == 3)
				{
					ShowDetail();
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new WorkOrderDAL().Deleted(mobjModel, intPkId))
					{
						int num = grdWORecords.Row;
						GetAllRecords();
						FillCombos();
						grdWORecords_DoubleClick(null, null);
						if (num > grdWORecords.RowCount - 1)
						{
							num = grdWORecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdWORecords.Row = num;
						}
						else if (grdWORecords.RowCount == 0)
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
			cmbProdLines.ValueMember = "Production Line ID";
			cmbProdLines.DisplayMember = "Production Line Name";
			DataTable all = new ProductionLineDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Production Line ID"] = 0;
			dataRow["Production Line Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbProdLines.DataSource = all;
			cmbProdLines.DropDownStyle = ComboBoxStyle.DropDown;
			cmbProdLines.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbProdLines.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all2 = new LineItemDAL().GetAll();
			DataRow dataRow2 = all2.NewRow();
			dataRow2["Line Item ID"] = 0;
			dataRow2["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow2, 0);
			cmbLineItem.DisplayMember = "Line Item Name";
			cmbLineItem.ValueMember = "Line Item ID";
			cmbLineItem.DataSource = all2;
			cmbLineItem.DropDownStyle = ComboBoxStyle.DropDown;
			cmbLineItem.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbLineItem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all3 = new DepartmentsDAL().GetAll();
			DataRow dataRow3 = all3.NewRow();
			dataRow3["DeptId"] = 0;
			dataRow3["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all3.Rows.InsertAt(dataRow3, 0);
			cmbDepartments.DisplayMember = "Department Name";
			cmbDepartments.ValueMember = "DeptId";
			cmbDepartments.DataSource = all3;
			cmbDepartment.DropDownStyle = ComboBoxStyle.DropDown;
			cmbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbDepartment.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all4 = new DepartmentsDAL().GetAll();
			DataRow dataRow4 = all4.NewRow();
			dataRow4["DeptId"] = 0;
			dataRow4["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all4.Rows.InsertAt(dataRow4, 0);
			cmbDepartment.DisplayMember = "Department Name";
			cmbDepartment.ValueMember = "DeptId";
			cmbDepartment.DataSource = all4;
			cmbDepartment.DropDownStyle = ComboBoxStyle.DropDown;
			cmbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbDepartment.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all5 = new DepartmentsDAL().GetAll();
			DataRow dataRow5 = all5.NewRow();
			dataRow5["DeptId"] = 0;
			dataRow5["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all5.Rows.InsertAt(dataRow5, 0);
			cmbDepartment1.DisplayMember = "Department Name";
			cmbDepartment1.ValueMember = "DeptId";
			cmbDepartment1.DataSource = all5;
			cmbDepartment1.DropDownStyle = ComboBoxStyle.DropDown;
			cmbDepartment1.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbDepartment1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all6 = new WorkOrderTemplateDAL().GetAll();
			DataRow dataRow6 = all6.NewRow();
			dataRow6["SeqTempId"] = 0;
			dataRow6["SeqTempName"] = ModUtlVariables.gstrComboZeroIndexString;
			all6.Rows.InsertAt(dataRow6, 0);
			cmbTemplates.DisplayMember = "SeqTempName";
			cmbTemplates.ValueMember = "SeqTempId";
			cmbTemplates.DataSource = all6;
			cmbTemplates.DropDownStyle = ComboBoxStyle.DropDown;
			cmbTemplates.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbTemplates.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable rawMaterialLienItem = new ProductCostSheetDAL().GetRawMaterialLienItem();
			cmbRawMaterialLineItem.DisplayMember = "Line Item Name";
			cmbRawMaterialLineItem.ValueMember = "Line Item ID";
			cmbRawMaterialLineItem.DataSource = rawMaterialLienItem;
			cmbWOStatus.SelectedIndex = 0;
			cmbWOType.SelectedIndex = 0;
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

	public void FillColorCombo(int ProductId)
	{
		DataTable productColors = new WorkOrderDAL().GetProductColors1(ProductId);
		DataRow dataRow = productColors.NewRow();
		dataRow["Color ID"] = 0;
		dataRow["Color Name"] = ModUtlVariables.gstrComboZeroIndexString;
		productColors.Rows.InsertAt(dataRow, 0);
		cmbProductColor.DisplayMember = "Color Name";
		cmbProductColor.ValueMember = "Color ID";
		cmbProductColor.DataSource = productColors;
		cmbProductColor.DropDownStyle = ComboBoxStyle.DropDown;
		cmbProductColor.AutoCompleteSource = AutoCompleteSource.ListItems;
		cmbProductColor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
	}

	public void FillWOColorCombo(int WorkOrderId)
	{
		DataTable wOColors = new WorkOrderDAL().GetWOColors(WorkOrderId);
		DataRow dataRow = wOColors.NewRow();
		dataRow["Color ID"] = 0;
		dataRow["Color Name"] = ModUtlVariables.gstrComboZeroIndexString;
		wOColors.Rows.InsertAt(dataRow, 0);
		cmbWOColor.DisplayMember = "Color Name";
		cmbWOColor.ValueMember = "Color ID";
		cmbWOColor.DataSource = wOColors;
		cmbWOColor.DropDownStyle = ComboBoxStyle.DropDown;
		cmbWOColor.AutoCompleteSource = AutoCompleteSource.ListItems;
		cmbWOColor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new WorkOrder();
				WorkOrder workOrder = mobjModel;
				string text = cmbLineItem.Text;
				workOrder.WorkOrderId = intPkId;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.EnumDataMode.New.ToString(), "New", TextCompare: false) == 0)
				{
					workOrder.WONoPrefix = string.Concat("WO-", text + "-");
					workOrder.WONo = new WorkOrderDAL().GetMaxWONo();
				}
				workOrder.RefNo = txtRefno.Text.Trim();
				workOrder.ProductionLineId = Conversions.ToInteger(cmbProdLines.SelectedValue);
				workOrder.LineItemId = Conversions.ToInteger(cmbLineItem.SelectedValue);
				workOrder.ProductId = UiCtrlProductCode1.ProductID;
				workOrder.CompletionDate = dtpClosing.Value;
				workOrder.WOType = Conversions.ToString(cmbWOType.SelectedItem);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(workOrder.WOType, "Internal", TextCompare: false) == 0)
				{
					if (RadioButton1.Checked)
					{
						workOrder.ProfitType = "Value";
					}
					else
					{
						workOrder.ProfitType = "Percentage";
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(workOrder.WOType, "External", TextCompare: false) == 0)
				{
					workOrder.ProfitType = "Sale Price";
				}
				workOrder.ProfitMargin = (int)Math.Round(Conversion.Val(TextBox9.Text));
				workOrder.WOStatus = cmbWOStatus.Text;
				workOrder.WOQty = (int)Math.Round(Conversion.Val(txtWOQty.Text));
				workOrder.BPairProductId = UiCtrlProductCode2.ProductID;
				workOrder.Comments = txtComments.Text.Trim();
				workOrder.WOOverheadCost = (int)Math.Round(Conversion.Val(txtOverheadCost.Text));
				workOrder.WOAdditionalCost = (int)Math.Round(Conversion.Val(txtAdditionalCost.Text));
				workOrder.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
				workOrder.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
				workOrder.EnteredDate = DateTime.Now;
				workOrder.EditedDate = DateTime.Now;
				grdWOQty.RetrieveStructure();
				if (grdWOQty.DataSource != null)
				{
					ApplyQtyGridSettings();
					DataTable dataTable = (DataTable)grdWOQty.DataSource;
					dataTable.AcceptChanges();
					FillModelDetail(ref mobjModel, dataTable);
				}
				grdWOOperations.RetrieveStructure();
				if (grdWOOperations.DataSource != null)
				{
					ApplyOperationGridSettings();
					DataTable dataTable2 = (DataTable)grdWOOperations.DataSource;
					dataTable2.AcceptChanges();
					FillModelOperationDetail(ref mobjModel, dataTable2);
				}
				grdMaterial.RetrieveStructure();
				if (grdMaterial.DataSource != null)
				{
					ApplyMaterialGridSettings();
					DataTable dataTable3 = (DataTable)grdMaterial.DataSource;
					dataTable3.AcceptChanges();
					FillModelMaterialDetail(ref mobjModel, dataTable3);
				}
				grdWOSequence.RetrieveStructure();
				if (grdWOSequence.DataSource != null)
				{
					ApplyGridSettings();
					DataTable dataTable4 = (DataTable)grdWOSequence.DataSource;
					dataTable4.AcceptChanges();
					FillModelSequenceDetail(ref mobjModel, dataTable4);
				}
				workOrder.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				workOrder.ActivityLog.ScreenTitle = "Work Order";
				workOrder.ActivityLog.LogGroup = "Production";
				workOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				workOrder = null;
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void FillModelDetail(ref WorkOrder mObjModel, DataTable dtSet)
	{
		checked
		{
			try
			{
				WorkOrder workOrder = mObjModel;
				foreach (DataRow row in dtSet.Rows)
				{
					workOrder.WOQDetail = new WorkOrderQtyDetail();
					workOrder.WOQDetail.WorkOrderId = intPkId;
					workOrder.WOQDetail.ColorId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[1])));
					int num = 3;
					int num2 = dtSet.Columns.Count - 3;
					int num3 = 3;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[num3])))
						{
							workOrder.QuantityDetail = new QtyDetail();
							workOrder.QuantityDetail.Quantity = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(row[num3])));
							workOrder.QuantityDetail.SizeId = Conversions.ToInteger(dtSet.Columns[num3].ExtendedProperties["Size"]);
							workOrder.WOQDetail.SizeQtyDetailList.Add(workOrder.QuantityDetail);
						}
						num3++;
					}
					workOrder.WorkOrderQtyDetailList.Add(workOrder.WOQDetail);
				}
				workOrder = null;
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

	private void FillModelOperationDetail(ref WorkOrder mObjModel, DataTable dtSet)
	{
		try
		{
			WorkOrder workOrder = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				workOrder.WOOperationDetail = new WorkOrderOperationDetail();
				workOrder.WOOperationDetail.WorkOrderId = intPkId;
				workOrder.WOOperationDetail.ColorId = Conversions.ToInteger(cmbWOColor.SelectedValue);
				workOrder.WOOperationDetail.DeptId = Conversions.ToInteger(row[0]);
				workOrder.WOOperationDetail.JobId = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2]))));
				workOrder.WOOperationDetail.Rate = Conversion.Val(RuntimeHelpers.GetObjectValue(row[4]));
				workOrder.WOOperationDetail.StandardRate = Conversion.Val(RuntimeHelpers.GetObjectValue(row[5]));
				workOrder.WOOperationDetail.Remarks = Conversions.ToString(row[8]);
				workOrder.WOOperationDetailList.Add(workOrder.WOOperationDetail);
			}
			workOrder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelMaterialDetail(ref WorkOrder mObjModel, DataTable dtSet)
	{
		try
		{
			WorkOrder workOrder = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				workOrder.WOMaterialDetail = new WorkOrderMaterialDetail();
				workOrder.WOMaterialDetail.WorkOrderId = intPkId;
				workOrder.WOMaterialDetail.ColorId = Conversions.ToInteger(cmbWOColor.SelectedValue);
				workOrder.WOMaterialDetail.DeptId = Conversions.ToInteger(row[0]);
				workOrder.WOMaterialDetail.ItemId = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2]))));
				workOrder.WOMaterialDetail.UnitRate = Conversion.Val(RuntimeHelpers.GetObjectValue(row[4]));
				workOrder.WOMaterialDetail.UnitQty = Conversion.Val(RuntimeHelpers.GetObjectValue(row[5]));
				workOrder.WOMaterialDetail.Remarks = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[10])), "", RuntimeHelpers.GetObjectValue(row[10])));
				workOrder.WOMaterialDetailList.Add(workOrder.WOMaterialDetail);
			}
			workOrder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelSequenceDetail(ref WorkOrder mObjModel, DataTable dtSet)
	{
		checked
		{
			try
			{
				DataView dataView = new DataView();
				dataView = dtSet.DefaultView;
				dataView.Sort = "SequenceNo";
				WorkOrder workOrder = mObjModel;
				foreach (DataRowView item in dataView)
				{
					DataRow row = item.Row;
					workOrder.WOSequenceDetail = new WorkOrderSequenceDetail();
					workOrder.WOSequenceDetail.WorkOrderId = intPkId;
					workOrder.WOSequenceDetail.SequenceNo = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])));
					workOrder.WOSequenceDetail.DeptId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])));
					workOrder.WOSequenceDetail.DeptType = Conversions.ToString(row[3]);
					workOrder.WorkOrderSequenceDetailList.Add(workOrder.WOSequenceDetail);
				}
				workOrder = null;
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
			DataTable all = new WorkOrderDAL().GetAll();
			grdWORecords.DataSource = all;
			grdWORecords.RetrieveStructure();
			ApplyGridWORecordsSettings();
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

	private bool IsRateZero()
	{
		bool result = default(bool);
		try
		{
			if (grdMaterial.RecordCount == 0)
			{
				result = false;
				return result;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (grdMaterial.RecordCount > 0)
			{
				grdMaterial.MoveFirst();
			}
			int recordCount = grdMaterial.RecordCount;
			int num = 1;
			while (true)
			{
				int num2 = num;
				int num3 = recordCount;
				if (num2 > num3)
				{
					break;
				}
				if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetValue(4))) == 0.0)
				{
					stringBuilder.AppendLine(Conversions.ToString(grdMaterial.GetValue(3)));
				}
				grdMaterial.MoveNext();
				num = checked(num + 1);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Following product(s) have zero rate:\r\n\r\n" + stringBuilder.ToString() + "\r\nDo you want to continue?", MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				result = true;
				return result;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			try
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					if (cmbProdLines.SelectedIndex < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Production Line is required");
						cmbProdLines.Focus();
						return false;
					}
					if (cmbLineItem.SelectedIndex < 1)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Line Item is required");
						cmbLineItem.Focus();
						return false;
					}
					if (Mode == global::Utility.Utility.EnumDataMode.New)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode1.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Product is required");
							UiCtrlProductCode1.Focus();
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode2.Text, "", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("B-Pair Product is required");
							UiCtrlProductCode2.Focus();
							return false;
						}
					}
					if (!BeforeOKTOGO())
					{
						return false;
					}
					if (IsRateZero())
					{
						return false;
					}
					FillModel();
					if (Mode == global::Utility.Utility.EnumDataMode.Edit)
					{
						if (UiCtrlProductCode1.ProductID == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Product is iequired");
							UiCtrlProductCode1.Focus();
							return false;
						}
						if (UiCtrlProductCode2.ProductID == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("B-Pair Product is required");
							UiCtrlProductCode1.Focus();
							return false;
						}
						if (cmbWOStatus.SelectedIndex == 1)
						{
							if (grdWOSequence.DataSource == null)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Add atleast one department in WorkOrder Sequence");
								TabWO.SelectedIndex = 2;
								cmbDepartment.Focus();
								return false;
							}
							DataTable dataTable = (DataTable)grdWOSequence.DataSource;
							if (dataTable.Rows.Count == 0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Add atleast one department in WorkOrder Sequence");
								TabWO.SelectedIndex = 2;
								cmbDepartment.Focus();
								return false;
							}
						}
						int num = 0;
						int sequenceNo = default(int);
						foreach (WorkOrderSequenceDetail workOrderSequenceDetail in mobjModel.WorkOrderSequenceDetailList)
						{
							if ((num == 0) & (workOrderSequenceDetail.SequenceNo != 1))
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Set first sequence no = 1 ");
								grdWOSequence.Focus();
								return false;
							}
							int num2 = 0;
							foreach (WorkOrderSequenceDetail workOrderSequenceDetail2 in mobjModel.WorkOrderSequenceDetailList)
							{
								if (num2 != num && workOrderSequenceDetail.SequenceNo == workOrderSequenceDetail2.SequenceNo)
								{
									ModUtlGlobalFunctions.ShowValidationMessage("Cannot Save: Remove duplicate sequence no ");
									grdWOSequence.Focus();
									return false;
								}
								num2++;
							}
							int num3 = sequenceNo;
							sequenceNo = workOrderSequenceDetail.SequenceNo;
							if (sequenceNo - num3 != 1)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Incorrect sequence no values ");
								grdWOSequence.Focus();
								return false;
							}
							num++;
						}
					}
					if (Conversion.Val(txtWOQty.Text) == 0.0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Work Order quantity cannot be zero");
						grdWOQty.Focus();
						return false;
					}
					if (!new WorkOrderDAL().GetProductColors(UiCtrlProductCode1.ProductID, UiCtrlProductCode2.ProductID))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("select B-Pair Product having same Colors");
						UiCtrlProductCode2.Focus();
						return false;
					}
					if (!new WorkOrderDAL().GetProductSizes(UiCtrlProductCode1.ProductID, UiCtrlProductCode2.ProductID))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("select B-Pair Product having same Sizes");
						UiCtrlProductCode2.Focus();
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
			seq = 0;
			TextBox1.Text = string.Empty;
			TextBox9.Text = Conversions.ToString(0);
			cmbProdLines.SelectedValue = 0;
			cmbLineItem.SelectedValue = 0;
			cmbProductColor.DataSource = null;
			UiCtrlProductCode1.Text = "";
			UiCtrlProductCode1.Enabled = false;
			UiCtrlProductCode2.Enabled = false;
			UiCtrlProductCode2.Text = "";
			cmbProductColor.Enabled = false;
			txtRefno.Text = string.Empty;
			cmbProdLines.Focus();
			grdWOQty.DataSource = null;
			grdWOSequence.DataSource = null;
			dtpClosing.Value = DateAndTime.Now;
			cmbWOType.SelectedIndex = 0;
			cmbWOStatus.SelectedIndex = 0;
			cmbWOStatus.Text = "Planned";
			txtProduct.Text = string.Empty;
			txtBProduct.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtWOQty.Text = Conversions.ToString(0);
			txtProduct.Text = string.Empty;
			RadioButton1.Checked = true;
			txtProductSeq.Text = string.Empty;
			txtWONoSeq.Text = string.Empty;
			txtLineItemSeq.Text = string.Empty;
			txtLineItemCost.Text = string.Empty;
			txtOperationalCost.Text = string.Empty;
			txtWONoCost.Text = string.Empty;
			txtProductCost.Text = string.Empty;
			txtOverheadCost.Text = string.Empty;
			txtAdditionalCost.Text = string.Empty;
			txtMaterialCost.Text = string.Empty;
			txtWOQtyCost.Text = string.Empty;
			grdMaterial.DataSource = null;
			UiCtrlProductCode3.Text = string.Empty;
			grdWOOperations.DataSource = null;
			cmbDepartment1.SelectedIndex = 0;
			txtRawMaterialName.Text = string.Empty;
			TabWO.SelectedIndex = 0;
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
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new WorkOrderDAL().Add(mobjModel))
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
			if (TabWO.SelectedIndex == 3)
			{
				ShowDetail();
			}
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (grdMaterial.RecordCount > 0)
				{
					grdMaterial.UpdateData();
					if (Conversion.Val(grdMaterial.GetTotalRow().Cells[9].Text.ToString()) > new WorkOrderDAL().GetWOMaterialCostfromCopyTable(intPkId) + new WorkOrderDAL().GetWOMaterialCostfromCopyTable(intPkId) * 0.05)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Material cost is exceeded more than 5%, do you want to continue?", MessageBoxDefaultButton.Button1);
						if (dialogResult == DialogResult.No)
						{
							return false;
						}
					}
					else
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
				}
				else
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					int colorid = Conversions.ToInteger(cmbWOColor.SelectedValue);
					if (new WorkOrderDAL().Update(mobjModel, colorid))
					{
						GetAllRecords();
						double wOOpetationCost = new WorkOrderDAL().GetWOOpetationCost(intPkId);
						string text = Strings.FormatNumber(wOOpetationCost, 0, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
						txtOperationalCost.Text = Conversions.ToString(wOOpetationCost);
						double wOMaterialCost = new WorkOrderDAL().GetWOMaterialCost(intPkId);
						txtMaterialCost.Text = Conversions.ToString(wOMaterialCost);
						double wOOverHeadCost = new WorkOrderDAL().GetWOOverHeadCost(intPkId);
						txtOverheadCost.Text = Conversions.ToString(wOOverHeadCost);
						double wOAdditionalCost = new WorkOrderDAL().GetWOAdditionalCost(intPkId);
						txtAdditionalCost.Text = Conversions.ToString(wOAdditionalCost);
						text = Conversions.ToString(Conversion.Val(wOOpetationCost + wOMaterialCost + wOOverHeadCost + wOAdditionalCost));
						TextBox7.Text = text;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOType.Text, "Internal", TextCompare: false) == 0)
						{
							if (RadioButton1.Checked)
							{
								lblProfitTypeCost.Text = "Value";
								RadioButton1.Checked = true;
								txtWOProfit.Text = Conversions.ToString(Convert.ToInt32((double)Conversions.ToInteger(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
								lblWOProfit.Text = "Total Profit";
							}
							else if (RadioButton2.Checked)
							{
								lblProfitTypeCost.Text = "Percentage";
								RadioButton2.Checked = true;
								double num = Convert.ToInt32(Conversion.Val(TextBox9.Text) * Conversion.Val(TextBox7.Text) / 100.0);
								txtWOProfit.Text = Conversions.ToString(num);
							}
						}
						else
						{
							RadioButton1.Visible = false;
							RadioButton2.Visible = false;
							lblProfitMargin.Text = "Sale Price";
							lblWOProfit.Text = "Total Sale Price";
							lblProfitTypeCost.Visible = false;
							txtWOProfit.Text = Conversions.ToString(Convert.ToInt32((double)Conversions.ToInteger(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
						}
						DataTable costColors = new WorkOrderDAL().GetCostColors(intPkId);
						lstCostColors.Items.Clear();
						foreach (DataRow row in costColors.Rows)
						{
							lstCostColors.Items.Add(row[0].ToString());
						}
						cmbTemplates.SelectedValue = 0;
						cmbDepartments.SelectedValue = 0;
						FillWOColorCombo(intPkId);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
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

	private void frmWorkOrder_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (mobjControlList["cmbWOStatus"] == null)
			{
				cmbWOStatus.Enabled = false;
			}
			else
			{
				cmbWOStatus.Enabled = true;
			}
			FillCombos();
			RadioButton1.Checked = true;
			GetAllRecords();
			ReSetControls();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("AllowDecimalPointinWOQTY"), "False", TextCompare: false) == 0)
			{
				AllowQtyPoints = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(new ProductionConfigurationDAL().GetProductionConfigurationValue("AllowDecimalPointinWOQTY"), "True", TextCompare: false) == 0)
			{
				AllowQtyPoints = true;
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				grdWORecords_DoubleClick(null, null);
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
				if (grdWORecords.RowCount == 0)
				{
					return;
				}
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdWORecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdWORecords.Row > 0)
					{
						grdWORecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdWORecords.Row < grdWORecords.RowCount - 1)
					{
						grdWORecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdWORecords.Row = grdWORecords.RowCount - 1;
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

	private void cmbWOType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbWOType.SelectedIndex == 0)
			{
				lblProfitMargin.Text = "Profit Margin Per Piece";
				RadioButton1.Visible = true;
				RadioButton2.Visible = true;
				GroupBox11.Visible = true;
			}
			else if (cmbWOType.SelectedIndex == 1)
			{
				lblProfitMargin.Text = "Sale Price Per Piece";
				RadioButton1.Visible = false;
				RadioButton2.Visible = false;
			}
			TextBox9.Text = Conversions.ToString(0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepartment.SelectedIndex > 0)
			{
				DataTable dataTable = null;
				dataTable = new DepartmentJobsDAL().GetAll(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Where tblmmDefDepartment.DeptId = ", cmbDepartment.SelectedValue), "")));
				DataRow dataRow = dataTable.NewRow();
				dataRow["DeptJobId"] = 0;
				dataRow["Job Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbDeptJobs.DisplayMember = "Job Name";
				cmbDeptJobs.ValueMember = "DeptJobId";
				cmbDeptJobs.DataSource = dataTable;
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

	public void GetTemplateDetail(string Condition = "")
	{
		try
		{
			if (cmbTemplates.SelectedIndex > 0)
			{
				DataTable allDetail = new WorkOrderTemplateDAL().GetAllDetail();
				DataView dataView = new DataView();
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(allDetail, "[SeqTempId] = " + Conversions.ToString(Conversions.ToInteger(cmbTemplates.SelectedValue)));
				DataTable dataTable = dataView.ToTable("TemplateDetails");
				dataTable.Columns.Remove("SeqTempId");
				dataTable.AcceptChanges();
				grdWOSequence.DataSource = dataTable;
				grdWOSequence.RetrieveStructure();
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetTemplateDetail();
	}

	private void cmbDepartments_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (cmbDepartments.SelectedIndex > 0)
				{
					DataTable dataTable = new DataTable();
					if (grdWOSequence.DataSource != null)
					{
						dataTable = (DataTable)grdWOSequence.DataSource;
					}
					else
					{
						dataTable.Columns.Add("DeptId");
						dataTable.Columns.Add("DeptName");
						dataTable.Columns.Add("SequenceNO", typeof(int));
						dataTable.Columns.Add("DepartmentType");
						dataTable.Columns.Add("Delete");
					}
					if (dataTable.Rows.Count == 0)
					{
						seq = 1;
					}
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("select DeptId,DeptName As [DeptName], '" + Conversions.ToString(seq), "'  As [SequenceNo], DeptType As [DepartmentType],'Delete' AS [Delete] From tblmmdefDepartment "), "where DeptId = "), cmbDepartments.SelectedValue), ""));
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					DataRow[] array = dataTable.Select("DeptId = " + dataRow["DeptId"].ToString());
					if (array.Length <= 0)
					{
						dataTable.ImportRow(dataRow);
						dataTable.AcceptChanges();
						seq++;
						dataTable.DefaultView.Sort = "SequenceNo asc";
						grdWOSequence.DataSource = dataTable;
						grdWOSequence.RetrieveStructure();
						ApplyGridSettings();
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
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(cmbDepartment.SelectedIndex > 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(cmbDeptJobs.SelectedValue, 0, TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(cmbWOColor.SelectedValue, 0, TextCompare: false))))
			{
				DataTable dataTable = new DataTable();
				dataTable = AddColumnsInOperationGrid();
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" with  q1 as ( select A.DeptId,B.DeptName As [DeptName],A.DeptJobId,A.DeptJobName As [DeptJobName],A.JobCost As [Rate],A.JobCost As [StandardRate],A.Comments As [Remarks] from tblmmDefDepartmentJobs As A inner join tblmmDefDepartment As B   on A.DeptId=B.DeptId),  q2 as (SELECT     SUM(Quantity) AS [WO Qty]FROM tblmmWOQtyDetail WHERE (WorkOrderId = '" + Conversions.ToString(intPkId), "') AND (ColorId = '"), cmbWOColor.SelectedValue), "')) "), " select DeptId,[DeptName],DeptJobId,[DeptJobName],[Rate],[StandardRate],[WO Qty],[Rate] * [WO Qty] As [WO Cost],[Remarks],'Delete' As [Delete] from q1,q2 "), "  where(DeptId = "), cmbDepartment.SelectedValue), " And DeptJobId = "), cmbDeptJobs.SelectedValue), " )"));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				DataRow[] array = dataTable.Select("(DeptJobId) = " + dataRow["DeptJobId"].ToString());
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow);
					dataTable.AcceptChanges();
					grdWOOperations.DataSource = dataTable;
					grdWOOperations.RetrieveStructure();
					ApplyOperationGridSettings();
					cmbDeptJobs.DataSource = null;
					cmbDepartment.SelectedValue = 0;
				}
				else
				{
					ModUtlGlobalFunctions.ShowValidationMessage("This job is already added ");
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWOColor.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("First select Color");
			}
			else if (cmbDepartment.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Department to add");
			}
			else if (cmbDeptJobs.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Department Job to add");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOSequence_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			int num = checked((int)Math.Round(Conversion.Val(grdWOSequence.GetValue(0).ToString())));
			DataTable receiveDepts = new WorkOrderDAL().GetReceiveDepts(intPkId);
			foreach (DataRow row in receiveDepts.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num, row[0], TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Sequence of this department can't be changed");
					return;
				}
			}
			grdWOSequence.AllowDelete = InheritableBoolean.True;
			grdWOSequence.Delete();
			DataTable dataTable = (DataTable)grdWOSequence.DataSource;
			dataTable.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		grdWOQty.DataSource = null;
		grdWOQty.RetrieveStructure();
		FillColorCombo(UiCtrlProductCode1.ProductID);
		txtProduct.Text = UiCtrlProductCode1.ProductName;
		cmbProductColor.Enabled = true;
	}

	private void UiCtrlProductCode2_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			txtBProduct.Text = UiCtrlProductCode2.ProductName;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiCtrlProductCode3_GetProduct(uiCtrlProductCode sender)
	{
		txtRawMaterialName.Text = UiCtrlProductCode3.ProductName;
	}

	public DataTable AddColumnsInGrid(int ProductId = 0)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable sizes = new WorkOrderDAL().GetSizes(ProductId);
			if (grdWOQty.DataSource != null)
			{
				dataTable = (DataTable)grdWOQty.DataSource;
			}
			else
			{
				string text = Conversions.ToString(sizes.Rows[0][0]);
				dataTable.Columns.Add("Product_Item_Id");
				dataTable.Columns.Add("combinition_Id");
				dataTable.Columns.Add("ColorName");
				int num = 3;
				foreach (DataRow row in sizes.Rows)
				{
					dataTable.Columns.Add(Conversions.ToString(row[1]), typeof(decimal));
					dataTable.Columns[num].ExtendedProperties["Size"] = RuntimeHelpers.GetObjectValue(row[0]);
					num = checked(num + 1);
				}
				dataTable.Columns.Add("TotalQty", typeof(decimal));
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

	public DataTable AddColumnsInMaterialGrid(int ProductId = 0)
	{
		DataTable dataTable = new DataTable();
		if (grdMaterial.DataSource != null)
		{
			dataTable = (DataTable)grdMaterial.DataSource;
		}
		else
		{
			dataTable.Columns.Add("DeptId");
			dataTable.Columns.Add("Department Name");
			dataTable.Columns.Add("RawMaterialID");
			dataTable.Columns.Add("Material Name");
			dataTable.Columns.Add("Rate", typeof(double));
			dataTable.Columns.Add("Unit Qty", typeof(double));
			dataTable.Columns.Add("UOM", typeof(string));
			dataTable.Columns.Add("Unit Cost", typeof(double));
			dataTable.Columns.Add("WO Qty", typeof(int));
			dataTable.Columns.Add("WO Cost", typeof(double));
			dataTable.Columns.Add("Remarks");
			dataTable.Columns.Add("Delete");
		}
		return dataTable;
	}

	public DataTable AddColumnsInOperationGrid(int ProductId = 0)
	{
		DataTable dataTable = new DataTable();
		if (grdWOOperations.DataSource != null)
		{
			dataTable = (DataTable)grdWOOperations.DataSource;
		}
		else
		{
			dataTable.Columns.Add("DeptId");
			dataTable.Columns.Add("Department Name");
			dataTable.Columns.Add("DeptJobId");
			dataTable.Columns.Add("Job Name");
			dataTable.Columns.Add("Rate", typeof(double));
			dataTable.Columns.Add("StandardRate", typeof(double));
			dataTable.Columns.Add("WO Qty", typeof(int));
			dataTable.Columns.Add("WO Cost", typeof(double));
			dataTable.Columns.Add("Remarks");
			dataTable.Columns.Add("Delete");
		}
		return dataTable;
	}

	private void cmbProductColor_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbProductColor.SelectedIndex > 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = AddColumnsInGrid(UiCtrlProductCode1.ProductID);
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select A.Product_item_ID,A.combinition_id,B.field_name As [ColorName],'0' As [TotalQty],'Delete' AS [Delete] From tblProductitem As A inner join tbldefcombinitions As B on A.Combinition_id=B.Combinition_Id where A.Product_id=" + Conversions.ToString(UiCtrlProductCode1.ProductID), " and A.combinition_id = "), cmbProductColor.SelectedValue), ""));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				DataRow[] array = dataTable.Select("Product_Item_Id = " + dataRow["Product_Item_ID"].ToString());
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow);
					dataTable.AcceptChanges();
					grdWOQty.DataSource = dataTable;
					grdWOQty.RetrieveStructure();
					ApplyQtyGridSettings();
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

	private void grdWOQty_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdWOQty.UpdateData();
			txtWOQty.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdWOQty.GetTotal(grdWOQty.RootTable.Columns["TotalQty"], AggregateFunction.Sum))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOQty_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdWOQty.AllowDelete = InheritableBoolean.True;
			grdWOQty.Delete();
			grdWOQty.UpdateData();
			txtWOQty.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdWOQty.GetTotal(grdWOQty.RootTable.Columns["TotalQty"], AggregateFunction.Sum))));
			DataTable dataTable = (DataTable)grdWOQty.DataSource;
			dataTable.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOOperations_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			GridEXRow currentRow = grdWOOperations.CurrentRow;
			if (e.Column.Caption.Equals("Rate"))
			{
				currentRow.Cells["WO Cost"].Value = Conversion.Val(currentRow.Cells["WO Qty"].Value.ToString()) * Conversion.Val(currentRow.Cells["Rate"].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOOperations_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			bool flag = new WorkOrderDAL().CheckWO(intPkId);
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)))
			{
				grdWOOperations.AllowDelete = InheritableBoolean.True;
				grdWOOperations.Delete();
				DataTable dataTable = (DataTable)grdWOOperations.DataSource;
				dataTable.AcceptChanges();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterial_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			GridEXRow currentRow = grdMaterial.CurrentRow;
			if (e.Column.Caption.Equals("Rate") | e.Column.Caption.Equals("Unit Qty"))
			{
				currentRow.Cells["Unit Cost"].Value = Conversion.Val(currentRow.Cells["Unit Qty"].Value.ToString()) * Conversion.Val(currentRow.Cells["Rate"].Value.ToString());
				currentRow.Cells["WO Cost"].Value = Conversion.Val(currentRow.Cells["WO Qty"].Value.ToString()) * Conversion.Val(currentRow.Cells["Unit Cost"].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterial_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			bool flag = new WorkOrderDAL().CheckWO(intPkId);
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)))
			{
				grdMaterial.AllowDelete = InheritableBoolean.True;
				grdMaterial.Delete();
				DataTable dataTable = (DataTable)grdMaterial.DataSource;
				dataTable.AcceptChanges();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOQty_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		checked
		{
			try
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
				else if (AllowQtyPoints)
				{
					e.Value = Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(e.Value)), intQtyRound);
				}
				else if (!AllowQtyPoints)
				{
					int num = Convert.ToInt32(Convert.ToDouble(RuntimeHelpers.GetObjectValue(e.Value)));
					e.Value = Convert.ToString(num);
				}
				int num2 = 3;
				int num3 = grdWOQty.RootTable.Columns.Count - 3;
				double num4 = 0.0;
				if ((e.Column.Index >= num2) & (e.Column.Index < grdWOQty.RootTable.Columns.Count - 2))
				{
					grdWOQty.SetValue(grdWOQty.RootTable.Columns.Count - 2, num4);
					int num5 = num3;
					num2 = 3;
					while (true)
					{
						int num6 = num2;
						int num7 = num5;
						if (num6 > num7)
						{
							break;
						}
						num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdWOQty.GetValue(num2))), 0, RuntimeHelpers.GetObjectValue(grdWOQty.GetValue(num2)))));
						grdWOQty.SetValue(grdWOQty.RootTable.Columns.Count - 2, num4);
						num2++;
					}
				}
				txtWOQty.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdWOQty.GetTotal(grdWOQty.RootTable.Columns["TotalQty"], AggregateFunction.Sum))));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void grdWORecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdWORecords.RowCount > 0)
			{
				if (grdWORecords.GetRow().RowType != RowType.FilterRow)
				{
					grdWOQty.DataSource = null;
					TabWO.SelectedIndex = 0;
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
		checked
		{
			try
			{
				if (((DataTable)grdWORecords.DataSource).Rows.Count == 0)
				{
					ReSetControls();
				}
				else
				{
					if (grdWORecords.GetRow() == null)
					{
						return;
					}
					if (grdWORecords.GetRow().RowType == RowType.TotalRow)
					{
						grdWORecords.Row -= 1;
					}
					else
					{
						if (grdWORecords.GetRow().RowType == RowType.FilterRow)
						{
							return;
						}
						grdWOQty.DataSource = null;
						grdWOSequence.DataSource = null;
						intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdWORecords.GetValue(0).ToString())));
						string text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(1).ToString()), " ", grdWORecords.GetValue(1).ToString()));
						TextBox1.Text = text;
						cmbProdLines.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(3).ToString()), " ", grdWORecords.GetValue(3).ToString()));
						cmbLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(5).ToString()), " ", grdWORecords.GetValue(5).ToString()));
						cmbWOType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(12).ToString()), " ", grdWORecords.GetValue(12).ToString()));
						txtRefno.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(2).ToString()), " ", grdWORecords.GetValue(2).ToString()));
						txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(20).ToString()), " ", grdWORecords.GetValue(20).ToString()));
						int productId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(7).ToString()), " ", grdWORecords.GetValue(7).ToString()));
						FillColorCombo(productId);
						UiCtrlProductCode1.ProductID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(7).ToString()), " ", grdWORecords.GetValue(7).ToString()));
						UiCtrlProductCode2.ProductID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(15).ToString()), " ", grdWORecords.GetValue(15).ToString()));
						dtpClosing.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(19).ToString()), " ", grdWORecords.GetValue(19).ToString()));
						TextBox9.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(13).ToString()), 0, grdWORecords.GetValue(13).ToString()));
						string left = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(14).ToString()), "", grdWORecords.GetValue(14).ToString()));
						txtProductSeq.Text = string.Empty;
						txtWONoSeq.Text = text;
						txtLineItemSeq.Text = cmbLineItem.Text;
						txtLineItemCost.Text = cmbLineItem.Text;
						txtOperationalCost.Text = string.Empty;
						txtWONoCost.Text = text;
						txtProductCost.Text = string.Empty;
						txtOverheadCost.Text = string.Empty;
						txtAdditionalCost.Text = string.Empty;
						txtMaterialCost.Text = string.Empty;
						txtProfitCost.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(13).ToString()), 0, grdWORecords.GetValue(13).ToString()));
						double wOOpetationCost = new WorkOrderDAL().GetWOOpetationCost(intPkId);
						txtOperationalCost.Text = Conversions.ToString(wOOpetationCost);
						double wOMaterialCost = new WorkOrderDAL().GetWOMaterialCost(intPkId);
						txtMaterialCost.Text = Conversions.ToString(wOMaterialCost);
						double wOOverHeadCost = new WorkOrderDAL().GetWOOverHeadCost(intPkId);
						txtOverheadCost.Text = Conversions.ToString(wOOverHeadCost);
						double wOAdditionalCost = new WorkOrderDAL().GetWOAdditionalCost(intPkId);
						txtAdditionalCost.Text = Conversions.ToString(wOAdditionalCost);
						TextBox7.Text = Conversions.ToString(Convert.ToDouble(wOOpetationCost + wOMaterialCost + wOOverHeadCost + wOAdditionalCost));
						DataTable costColors = new WorkOrderDAL().GetCostColors(intPkId);
						lstCostColors.Items.Clear();
						foreach (DataRow row in costColors.Rows)
						{
							lstCostColors.Items.Add(row[0].ToString());
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOType.Text, "Internal", TextCompare: false) == 0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Value", TextCompare: false) == 0)
							{
								lblProfitTypeCost.Text = "Value";
								RadioButton1.Checked = true;
								txtWOProfit.Text = Conversions.ToString(Convert.ToInt32((double)Conversions.ToInteger(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
								lblWOProfit.Text = "Total Profit";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Percentage", TextCompare: false) == 0)
							{
								lblProfitTypeCost.Text = "Percentage";
								RadioButton2.Checked = true;
								double num = Convert.ToInt32(Conversion.Val(TextBox9.Text) * Conversion.Val(TextBox7.Text) / 100.0);
								txtWOProfit.Text = Conversions.ToString(num);
							}
						}
						else
						{
							RadioButton1.Visible = false;
							RadioButton2.Visible = false;
							lblProfitMargin.Text = "Sale Price Per Piece";
							lblWOProfit.Text = "Total Sale Price";
							lblProfitTypeCost.Visible = false;
							txtWOProfit.Text = Conversions.ToString(Convert.ToInt32((double)Conversions.ToInteger(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
						}
						string strCondition = Convert.ToString(intPkId);
						DataTable dataTable = new DataTable();
						dataTable = AddColumnsInGrid(UiCtrlProductCode1.ProductID);
						DataTable allDetail = new WorkOrderDAL().GetAllDetail(strCondition);
						int num2 = 0;
						int index = 0;
						int num3 = default(int);
						DataRow dataRow3 = default(DataRow);
						foreach (DataRow row2 in allDetail.Rows)
						{
							if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["ColorId"], num3, TextCompare: false))))
							{
								dataRow3 = dataTable.NewRow();
								dataRow3["Product_Item_Id"] = RuntimeHelpers.GetObjectValue(row2["ProductItemId"]);
								dataRow3["combinition_Id"] = RuntimeHelpers.GetObjectValue(row2["ColorId"]);
								dataRow3["ColorName"] = RuntimeHelpers.GetObjectValue(row2["Color Name"]);
								index = num2;
							}
							int columnIndex = 0;
							int num4 = dataTable.Columns.Count - 3;
							int num5 = 3;
							while (true)
							{
								int num6 = num5;
								int num7 = num4;
								if (num6 > num7)
								{
									break;
								}
								int num8 = Conversions.ToInteger(dataTable.Columns[num5].ExtendedProperties["Size"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num8, row2["SizeId"], TextCompare: false))
								{
									columnIndex = num5;
									dataRow3[num5] = RuntimeHelpers.GetObjectValue(row2["Quantity"]);
									decimal value = new decimal(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Quantity"])), 0, RuntimeHelpers.GetObjectValue(row2["Quantity"])))));
									dataRow3["TotalQty"] = Conversion.Val(dataRow3["TotalQty"].ToString()) + Convert.ToDouble(value);
								}
								num5++;
							}
							if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["ColorId"], num3, TextCompare: false))))
							{
								dataTable.Rows.InsertAt(dataRow3, num2);
								num3 = Conversions.ToInteger(row2["ColorId"]);
								num2++;
							}
							else
							{
								dataTable.Rows[index][columnIndex] = RuntimeHelpers.GetObjectValue(row2["Quantity"]);
							}
						}
						grdWOQty.DataSource = dataTable;
						grdWOQty.RetrieveStructure();
						ApplyQtyGridSettings();
						txtWOQty.Text = Conversions.ToString(Conversion.Val(dataTable.Compute("sum(TotalQty)", "").ToString()));
						txtWOQtyCost.Text = Conversions.ToString(Conversion.Val(dataTable.Compute("sum(TotalQty)", "").ToString()));
						FillWOColorCombo(intPkId);
						string productName = new WorkOrderDAL().GetProductName(productId);
						txtProduct.Text = productName;
						txtProductCost.Text = productName;
						txtProductSeq.Text = productName;
						string productName2 = new WorkOrderDAL().GetProductName(productId);
						txtBProduct.Text = productName2;
						string productCode = new WorkOrderDAL().GetProductCode(productId);
						UiCtrlProductCode1.Text = productCode;
						string productCode2 = new WorkOrderDAL().GetProductCode(UiCtrlProductCode2.ProductID);
						UiCtrlProductCode2.Text = productCode2;
						DataTable allSequenceDetail = new WorkOrderDAL().GetAllSequenceDetail(strCondition);
						grdWOSequence.DataSource = allSequenceDetail;
						grdWOSequence.RetrieveStructure();
						ApplyGridSettings();
						string left2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(11).ToString()), " ", grdWORecords.GetValue(11).ToString()));
						cmbWOStatus.Text = left2;
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "In Process", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Closed", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Ok To Go ", TextCompare: false) == 0))
						{
							cmbWOStatus.Enabled = false;
						}
						else
						{
							cmbWOStatus.Enabled = true;
						}
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						bool flag = new WorkOrderDAL().CheckWO(intPkId);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "Closed", TextCompare: false) == 0)
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
						}
						else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "In Process", TextCompare: false) == 0) & flag)
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "In Process");
						}
						else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "In Process", TextCompare: false) == 0) & !flag)
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
		}
	}

	private void TabWO_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			bool flag = new WorkOrderDAL().CheckWO(intPkId);
			if ((intPkId == 0) & ((e.TabPageIndex == 1) | (e.TabPageIndex == 2)))
			{
				e.Cancel = true;
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowInformationMessage("Please select Work Order first");
				return;
			}
			if (e.TabPageIndex == 1)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "In Process");
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				try
				{
					btnDelete.Enabled = false;
					txtProfitCost.Text = TextBox9.Text;
					txtWOQtyCost.Text = txtWOQty.Text;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOType.Text, "Internal", TextCompare: false) == 0)
					{
						if (RadioButton1.Checked)
						{
							lblProfitTypeCost.Text = "Value";
							txtWOProfit.Text = Conversions.ToString(Convert.ToInt32(Conversion.Val(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
							lblWOProfit.Text = "Total Profit";
						}
						else if (RadioButton2.Checked)
						{
							lblProfitTypeCost.Text = "Percentage";
							double num = Convert.ToInt32(Conversion.Val(TextBox9.Text) * Conversion.Val(TextBox7.Text) / 100.0);
							txtWOProfit.Text = Conversions.ToString(num);
						}
					}
					else
					{
						RadioButton1.Visible = false;
						RadioButton2.Visible = false;
						lblProfitMargin.Text = "Sale Price";
						lblWOProfit.Text = "Total Sale Price";
						lblProfitTypeCost.Visible = false;
						txtWOProfit.Text = Conversions.ToString(Convert.ToInt32(Conversion.Val(TextBox9.Text) * Conversion.Val(txtWOQtyCost.Text)));
						Label25.Text = "Sale Price";
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
			}
			if (e.TabPageIndex == 3)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "In Process");
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				btnReports.Enabled = false;
			}
			else if (e.TabPageIndex == 2)
			{
				btnDelete.Enabled = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "In Process");
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else if (e.TabPageIndex == 0)
			{
				if (intPkId == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "Closed", TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "In Process");
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbWOStatus.Text, "In Process", TextCompare: false) == 0) & !flag)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void btnAddMaterial_Click(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject((cmbDepartment1.SelectedIndex > 0) & (UiCtrlProductCode3.ProductItemID > 0), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(cmbWOColor.SelectedValue, 0, TextCompare: false))))
			{
				DataTable dataTable = new DataTable();
				dataTable = AddColumnsInMaterialGrid();
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" with q1 as( select D.product_item_id AS [RawMaterialID],P.item_name AS [Material Name],D.Avg_Cost_Price As [Rate],'1' As [Unit Qty],T.field_code as [UOM],  '' As [Remarks]  from  tblproductitem As D inner join tbldefproducts as P on D.Product_id=P.Product_Id left outer join  dbo.cboProductLifeType as T on T.Product_Life_Type_ID = P.product_life_type  ),  q2 as(  select DeptId,DeptName as [Dept Name] from tblmmdefdepartment),  q3 as(select sum(Quantity) as [WO Qty],'", cmbWOColor.SelectedValue), "' As [ColorId] from tblmmWOQtyDetail where workorderid="), intPkId), " and colorid='"), cmbWOColor.SelectedValue), "') "), " select DeptId,[Dept Name],[RawMaterialID],[Material Name],Rate,[Unit Qty],[UOM], "), " Rate * [Unit Qty] As [Unit Cost],[WO Qty],Rate * [Unit Qty] * [WO Qty] As [WO Cost],[Remarks],'Delete' AS [Delete] from q1,q2,q3 "), "  where(DeptId = "), cmbDepartment1.SelectedValue), " And [RawMaterialID] = "), UiCtrlProductCode3.ProductItemID), " )"));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				DataRow[] array = dataTable.Select("(RawMaterialID) = " + dataRow["RawMaterialID"].ToString());
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow);
					dataTable.AcceptChanges();
				}
				else if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DeptId"], dataRow["DeptId"].ToString(), TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["RawMaterialID"], dataRow["RawMaterialID"].ToString(), TextCompare: false))))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("This Material is already added against this Department");
							return;
						}
					}
					dataTable.ImportRow(dataRow);
					dataTable.AcceptChanges();
				}
				grdMaterial.DataSource = dataTable;
				grdMaterial.RetrieveStructure();
				ApplyMaterialGridSettings();
				cmbDepartment1.SelectedValue = 0;
				txtRawMaterialName.Text = "";
				UiCtrlProductCode3.Text = "";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWOColor.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("First select Color");
			}
			else if (UiCtrlProductCode3.ProductItemID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Raw Material to add");
			}
			else if (cmbDepartment1.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Department to add");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnReloadCostSheet_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbWOColor.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Color to reload Product Cost Sheet");
				return;
			}
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Product Cost Sheet of selected Color will be reloaded,Do you want to Continue? ", MessageBoxDefaultButton.Button1);
			}
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			int num = Conversions.ToInteger(cmbWOColor.SelectedValue);
			int costSheetId = new WorkOrderDAL().GetCostSheetId(UiCtrlProductCode1.ProductID, num);
			if (costSheetId == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Cost Sheet against this Color is not defined");
				return;
			}
			DataTable dataSource = new WorkOrderDAL().RetrieveRecord(intPkId, Conversions.ToInteger(cmbLineItem.SelectedValue), UiCtrlProductCode1.ProductID, Conversions.ToInteger(cmbWOColor.SelectedValue), costSheetId);
			grdMaterial.DataSource = dataSource;
			grdMaterial.RetrieveStructure();
			if (grdMaterial.DataSource != null)
			{
				ApplyMaterialGridSettings();
			}
			DataTable dataSource2 = new WorkOrderDAL().RetrieveOperationRecord(intPkId, Conversions.ToInteger(cmbLineItem.SelectedValue), UiCtrlProductCode1.ProductID, num, costSheetId);
			grdWOOperations.DataSource = dataSource2;
			grdWOOperations.RetrieveStructure();
			if (grdWOOperations.DataSource != null)
			{
				ApplyOperationGridSettings();
			}
			ModUtlGlobalFunctions.ShowValidationMessage("Cost Sheet has been reloaded, To save default Cost Sheet click update button");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbWOColor_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbWOColor.SelectedIndex == 0)
			{
				grdWOOperations.DataSource = null;
				grdMaterial.DataSource = null;
			}
			if (cmbWOColor.SelectedIndex > 0)
			{
				int colorid = Conversions.ToInteger(cmbWOColor.SelectedValue);
				int costSheetId = new WorkOrderDAL().GetCostSheetId(UiCtrlProductCode1.ProductID, colorid);
				DataTable allMaterialDetail = new WorkOrderDAL().GetAllMaterialDetail(colorid, Conversions.ToString(intPkId));
				grdMaterial.DataSource = allMaterialDetail;
				grdMaterial.RetrieveStructure();
				if (grdMaterial.DataSource != null)
				{
					ApplyMaterialGridSettings();
				}
				DataTable allOperaionDetail = new WorkOrderDAL().GetAllOperaionDetail(colorid, Conversions.ToString(intPkId));
				grdWOOperations.DataSource = allOperaionDetail;
				grdWOOperations.RetrieveStructure();
				if (grdWOOperations.DataSource != null)
				{
					ApplyOperationGridSettings();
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

	private void btnSaveColorCostSheet_Click(object sender, EventArgs e)
	{
		try
		{
			FillModel();
			int colorId = Conversions.ToInteger(cmbWOColor.SelectedValue);
			if (!new WorkOrderDAL().SaveColorCost(mobjModel, colorId))
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnRefreshCostSheet_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Materials Cost will be replaced with fresh cost,Do you want to Continue? ", MessageBoxDefaultButton.Button1);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable dataTable = new WorkOrderDAL().RefreshMaterialCost(intPkId);
				DataTable allMaterialDetail = new WorkOrderDAL().GetAllMaterialDetail1(intPkId);
				if (allMaterialDetail.Rows.Count > 0)
				{
					int num = allMaterialDetail.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						allMaterialDetail.Rows[num2]["UnitRate"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
						num2++;
					}
					bool flag = new WorkOrderDAL().InsertRefreshed(allMaterialDetail, intPkId);
				}
				int colorid = Conversions.ToInteger(cmbWOColor.SelectedValue);
				int costSheetId = new WorkOrderDAL().GetCostSheetId(UiCtrlProductCode1.ProductID, colorid);
				DataTable allMaterialDetail2 = new WorkOrderDAL().GetAllMaterialDetail(colorid, Conversions.ToString(intPkId));
				grdMaterial.DataSource = allMaterialDetail2;
				grdMaterial.RetrieveStructure();
				if (grdMaterial.DataSource != null)
				{
					ApplyMaterialGridSettings();
				}
				if (allMaterialDetail.Rows.Count > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Material Cost has been Refreshed");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnRefreshOperationalCost_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Operational Cost will be replaced with fresh cost,Do you want to Continue? ", MessageBoxDefaultButton.Button1);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				DataTable dataTable = new WorkOrderDAL().RefreshOperationCost(intPkId);
				DataTable allOperationDetail = new WorkOrderDAL().GetAllOperationDetail1(intPkId);
				if (allOperationDetail.Rows.Count > 0)
				{
					int num = allOperationDetail.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						allOperationDetail.Rows[num2]["Rate"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
						allOperationDetail.Rows[num2]["StandardRate"] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
						num2++;
					}
					bool flag = new WorkOrderDAL().InsertRefreshedOperations(allOperationDetail, intPkId);
				}
				int colorid = Conversions.ToInteger(cmbWOColor.SelectedValue);
				DataTable allOperaionDetail = new WorkOrderDAL().GetAllOperaionDetail(colorid, Conversions.ToString(intPkId));
				grdWOOperations.DataSource = allOperaionDetail;
				grdWOOperations.RetrieveStructure();
				if (grdWOOperations.DataSource != null)
				{
					ApplyOperationGridSettings();
				}
				if (allOperationDetail.Rows.Count > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Operational Cost has been Refreshed");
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

	private void txtAdditionalCost_TextChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = (int)Math.Round(Conversion.Val(txtOperationalCost.Text));
				int num2 = (int)Math.Round(Conversion.Val(txtMaterialCost.Text));
				int num3 = (int)Math.Round(Conversion.Val(txtOverheadCost.Text));
				int num4 = (int)Math.Round(Conversion.Val(txtAdditionalCost.Text));
				TextBox7.Text = Conversions.ToString(Conversion.Val(num + num2 + num3 + num4));
				if (RadioButton2.Checked)
				{
					txtWOProfit.Text = Conversions.ToString(Convert.ToInt32(Conversion.Val(TextBox7.Text) * Conversion.Val(TextBox9.Text) / 100.0));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void grdMaterial_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Caption.Equals("Rate") | e.Column.Caption.Equals("Unit Qty"))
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
			else if (e.Column.Caption.Equals("Unit Qty") && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(e.Value, 0, TextCompare: false))
			{
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdWOOperations_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Caption.Equals("Rate"))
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
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(e.Value, 0, TextCompare: false))
				{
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

	private void grdWOSequence_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			int num = checked((int)Math.Round(Conversion.Val(grdWOSequence.GetValue(0).ToString())));
			DataTable receiveDepts = new WorkOrderDAL().GetReceiveDepts(intPkId);
			foreach (DataRow row in receiveDepts.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num, row[0], TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Sequence of this department can't be changed");
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
			}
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmWorkOrder_KeyDown(object sender, KeyEventArgs e)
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
					grdWORecords_DoubleClick(null, null);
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

	private void cmbLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbLineItem.SelectedIndex > 0)
			{
				UiCtrlProductCode1.Enabled = true;
				UiCtrlProductCode2.Enabled = true;
				txtProduct.Text = "";
				UiCtrlProductCode1.Text = "";
				UiCtrlProductCode2.Text = "";
				txtBProduct.Text = "";
				cmbProductColor.DataSource = null;
				grdWOQty.DataSource = null;
			}
			else
			{
				UiCtrlProductCode1.Enabled = false;
				UiCtrlProductCode2.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtWOQty_TextChanged(object sender, EventArgs e)
	{
	}

	private void btnReports_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters(string btnname, bool PrintCost)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			switch (btnname)
			{
			case "btnReport":
			{
				hashtable.Add("ReportPath", "\\Production\\rptWorkOrder.rpt");
				bool flag = new WorkOrderDAL().AddWorkOrderDetails(mobjModel.WorkOrderId);
				if (AllowQtyPoints)
				{
					hashtable.Add("blnEnablePointInQty", intQtyRound);
				}
				else
				{
					hashtable.Add("blnEnablePointInQty", 0);
				}
				hashtable.Add("blnAllowWOQtyinPoints", AllowQtyPoints);
				break;
			}
			case "btnWOCostSheet":
				hashtable.Add("ReportPath", "\\Production\\rptWorkOrderCost.rpt");
				hashtable.Add("@WorkOrderId", mobjModel.WorkOrderId);
				hashtable.Add("blnEnablePointInQty", intQtyRound);
				hashtable.Add("@PrintCost", PrintCost);
				break;
			case "btnOperationsReport":
				hashtable.Add("ReportPath", "\\Production\\rptWOOperations.rpt");
				hashtable.Add("@WorkOrderId", mobjModel.WorkOrderId);
				hashtable.Add("blnEnablePointInQty", intQtyRound);
				hashtable.Add("@PrintCost", PrintCost);
				break;
			case "btnMaterialsReport":
				hashtable.Add("ReportPath", "\\Production\\rptWOMaterials.rpt");
				hashtable.Add("@WorkOrderId", mobjModel.WorkOrderId);
				hashtable.Add("blnEnablePointInQty", intQtyRound);
				hashtable.Add("@PrintCost", PrintCost);
				break;
			case "btnWOSequence":
				hashtable.Add("ReportPath", "\\Production\\rptWOSequence.rpt");
				hashtable.Add("@WorkOrderId", mobjModel.WorkOrderId);
				hashtable.Add("blnEnablePointInQty", intQtyRound);
				break;
			case "btnPlanCard":
			{
				hashtable.Add("ReportPath", "\\Production\\rptWOPlanCard.rpt");
				string empty = string.Empty;
				string empty2 = string.Empty;
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\" + UiCtrlProductCode1.Text + ".jpg") : (Application.StartupPath + "Images\\products\\" + UiCtrlProductCode1.Text + ".jpg"));
				empty = funFilterReserveText(empty);
				if (File.Exists(empty))
				{
					hashtable.Add("ProductImagePath", empty);
				}
				else
				{
					hashtable.Add("ProductImagePath", "Empty");
				}
				empty2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Reports\\Sales Reports\\Sales Invoices\\Logo.jpg") : (Application.StartupPath + "Reports\\Sales Reports\\Sales Invoices\\Logo.jpg"));
				if (File.Exists(empty2))
				{
					hashtable.Add("LogoPath", empty2);
				}
				else
				{
					hashtable.Add("LogoPath", "Empty");
				}
				hashtable.Add("@WorkOrderId", mobjModel.WorkOrderId);
				hashtable.Add("@QtyRound", intQtyRound);
				hashtable.Add("@ValueRound", intValueRound);
				hashtable.Add("@PrintCost", PrintCost);
				break;
			}
			}
			hashtable.Add("blnEnablePointInValue", intValueRound);
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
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

	private void btnInventoyCheck_Click(object sender, EventArgs e)
	{
		try
		{
			if (((MDIParent1)MdiParent).ddlShop.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Select Shop First.");
				((MDIParent1)MdiParent).ddlShop.Focus();
				return;
			}
			frmWOStockLevel frmWOStockLevel2 = new frmWOStockLevel();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmWOStockLevel2, frmWOStockLevel2.Name);
			frmWOStockLevel2.objModel = new WOStockLevel();
			frmWOStockLevel2.objModel.WorkOrderID = intPkId;
			frmWOStockLevel2.objModel.ColorID = Conversions.ToInteger(cmbWOColor.SelectedValue);
			frmWOStockLevel2.objModel.ShopID = Conversions.ToInteger(((MDIParent1)MdiParent).ddlShop.SelectedValue);
			frmWOStockLevel2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool BeforeOKTOGO()
	{
		try
		{
			if (intPkId != 0 && cmbWOStatus.SelectedIndex == 1)
			{
				DataTable dataTable = (DataTable)grdWOSequence.DataSource;
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Add atleast one department in Work Order Sequence");
					TabWO.SelectedIndex = 2;
					cmbWOStatus.SelectedIndex = 0;
					return false;
				}
				if (((Conversion.Val(txtOverheadCost.Text) == 0.0) | (txtOverheadCost == null)) && ((Conversion.Val(txtAdditionalCost.Text) == 0.0) | (txtAdditionalCost == null)))
				{
					DialogResult dialogResult = DialogResult.Yes;
					switch (ModUtlGlobalFunctions.ShowConfirmationMessage("OverHead and Additional Costs are not given,Do you want to continue?", MessageBoxDefaultButton.Button2))
					{
					case DialogResult.No:
						TabWO.SelectedIndex = 1;
						txtOverheadCost.Focus();
						cmbWOStatus.SelectedIndex = 0;
						return false;
					case DialogResult.Yes:
						return true;
					}
				}
				if ((Conversion.Val(txtOverheadCost.Text) == 0.0) | (txtOverheadCost == null))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage("OverHead Cost is not given,Do you want to continue?", MessageBoxDefaultButton.Button2);
					if (dialogResult2 == DialogResult.No)
					{
						TabWO.SelectedIndex = 1;
						txtOverheadCost.Focus();
						cmbWOStatus.SelectedIndex = 0;
						return false;
					}
				}
				if ((Conversion.Val(txtAdditionalCost.Text) == 0.0) | (txtAdditionalCost == null))
				{
					DialogResult dialogResult3 = DialogResult.Yes;
					dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage("Additional Cost is not given,Do you want to continue?", MessageBoxDefaultButton.Button2);
					if (dialogResult3 == DialogResult.No)
					{
						TabWO.SelectedIndex = 1;
						txtAdditionalCost.Focus();
						cmbWOStatus.SelectedIndex = 0;
						return false;
					}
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

	private void btnMaterialsReport_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			string name = toolStripMenuItem.Name;
			bool flag = false;
			FillModel();
			flag = (ChkPrintCost.Checked ? true : false);
			switch (name)
			{
			case "btnReport":
				FunAddReportPramaters("btnReport", flag);
				break;
			case "btnMaterialsReport":
				FunAddReportPramaters("btnMaterialsReport", flag);
				break;
			case "btnOperationsReport":
				FunAddReportPramaters("btnOperationsReport", flag);
				break;
			case "btnWOCostSheet":
				FunAddReportPramaters("btnWOCostSheet", flag);
				break;
			case "btnWOSequence":
				FunAddReportPramaters("btnWOSequence", flag);
				break;
			case "btnPlanCard":
				FunAddReportPramaters("btnPlanCard", flag);
				break;
			}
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

	private void btnCheckDepts_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				grdWOSequence.Refresh();
				DataTable dataTable = (DataTable)grdWOSequence.DataSource;
				dataTable.AcceptChanges();
				DataTable receiveDepts = new WorkOrderDAL().GetReceiveDepts(intPkId);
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
					int num5 = 0;
					DataRow dataRow = dataTable.Rows[num2];
					foreach (DataRow row in receiveDepts.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], row[0], TextCompare: false))
						{
							num5 = Conversions.ToInteger(dataRow[2]);
							break;
						}
					}
					if (num5 == 0)
					{
						dataRow[2] = 0;
					}
					dataTable.AcceptChanges();
					num2++;
				}
				dataTable.AcceptChanges();
				grdWOSequence.DataSource = dataTable;
				grdWOSequence.RetrieveStructure();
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void grdWORecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index != 25)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdWORecords.GetValue(11).ToString(), "Closed", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Work order is already closed.");
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdWORecords.GetValue(11).ToString(), "In Process", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Only \"In Process\" work orders can be closed.");
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure you want to close work order number " + grdWORecords.GetValue(1).ToString() + " ?", MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes && new WorkOrderDAL().CloseWorkOrder(checked((int)Math.Round(Conversion.Val(grdWORecords.GetValue(0).ToString()))), "Closed", "Forcefully Closed", ModUtlVariables.gObjUserInfo.UserID))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Work order has been closed successfully.");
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
}
