using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductCostSheet : Form, IGeneral
{
	private enum EnumGrdMaterial
	{
		RawMaterialID,
		RawMaterialName,
		RawMaterialCode,
		Size,
		Color,
		DepartmentID,
		Quantity,
		UnitCost,
		UOM,
		TotalCost,
		Remarks,
		Delete
	}

	private enum EnumGrdOperations
	{
		DepartmentID,
		DepartmentName,
		JobID,
		JobName,
		UnitCost,
		StandardCost,
		Difference,
		Remarks,
		Delete
	}

	private enum EnumGrdAllRecords
	{
		Export,
		CostSheetID,
		LineItem,
		ProductID,
		ProductName,
		ProductCode,
		ColorID,
		Color,
		TotalCost,
		CreatedUser,
		CreatedDate,
		ModifiedUser,
		ModifiedDate,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCostSheet")]
	private TabControl _TabCostSheet;

	[AccessedThroughProperty("TabPgMaterialCost")]
	private TabPage _TabPgMaterialCost;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("grdMaterial")]
	private GridEX _grdMaterial;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("cmbColor")]
	private ComboBox _cmbColor;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpModified")]
	private DateTimePicker _dtpModified;

	[AccessedThroughProperty("dtpCreated")]
	private DateTimePicker _dtpCreated;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TabPgOperationCost")]
	private TabPage _TabPgOperationCost;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdOperations")]
	private GridEX _grdOperations;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("cmbProduct")]
	private ComboBox _cmbProduct;

	[AccessedThroughProperty("TabPgSummryCost")]
	private TabPage _TabPgSummryCost;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtOpeationalCost")]
	private TextBox _txtOpeationalCost;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("txtMaterialCost")]
	private TextBox _txtMaterialCost;

	[AccessedThroughProperty("txtOverHeadCost")]
	private TextBox _txtOverHeadCost;

	[AccessedThroughProperty("txtAdditionalCost")]
	private TextBox _txtAdditionalCost;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("txtTotalCost")]
	private TextBox _txtTotalCost;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("cmbJobTemplate")]
	private ComboBox _cmbJobTemplate;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("RawMaterialsControl")]
	private uiCtrlProductCode _RawMaterialsControl;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("txtColor")]
	private TextBox _txtColor;

	[AccessedThroughProperty("txtLineItem")]
	private TextBox _txtLineItem;

	[AccessedThroughProperty("btnPrintOld")]
	private Button _btnPrintOld;

	[AccessedThroughProperty("btnRefreshCost")]
	private Button _btnRefreshCost;

	[AccessedThroughProperty("cmbLineItems")]
	private ComboBox _cmbLineItems;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbRawMaterial")]
	private ComboBox _cmbRawMaterial;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("chkRefreshGrid")]
	private CheckBox _chkRefreshGrid;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("lblProductCost")]
	private Label _lblProductCost;

	[AccessedThroughProperty("txtProductCost")]
	private TextBox _txtProductCost;

	[AccessedThroughProperty("CachedrptSaleByCampaign1")]
	private CachedrptSaleByCampaign _CachedrptSaleByCampaign1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("cmbJobs")]
	private ComboBox _cmbJobs;

	[AccessedThroughProperty("cmbDepts")]
	private ComboBox _cmbDepts;

	[AccessedThroughProperty("ChkPrintCost")]
	private CheckBox _ChkPrintCost;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtComment")]
	private TextBox _txtComment;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnPrint")]
	private ToolStripSplitButton _btnPrint;

	[AccessedThroughProperty("btnCostSheet")]
	private ToolStripMenuItem _btnCostSheet;

	[AccessedThroughProperty("btnCostSheetDetail")]
	private ToolStripMenuItem _btnCostSheetDetail;

	[AccessedThroughProperty("btnRefreshOperationalCost")]
	private Button _btnRefreshOperationalCost;

	[AccessedThroughProperty("btnExport")]
	private Button _btnExport;

	private NameValueCollection mobjControlList;

	private ProductCostSheet objModel;

	private MaterialCost objMaterialModel;

	private OperationCost objOperationModel;

	private ProductCostSheetDAL objDAL;

	private int pk_id;

	private int intValueRound;

	private int intQtyRound;

	private Hashtable objHashTableParamter;

	private ReportDocument objCr;

	private new string ProductName;

	private string Color;

	private int NoOfFilesFailedToExport;

	internal virtual TabControl TabCostSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCostSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCostSheet_SelectedIndexChanged;
			TabControlCancelEventHandler value3 = TabCostSheet_Selecting;
			if (_TabCostSheet != null)
			{
				_TabCostSheet.SelectedIndexChanged -= value2;
				_TabCostSheet.Selecting -= value3;
			}
			_TabCostSheet = value;
			if (_TabCostSheet != null)
			{
				_TabCostSheet.SelectedIndexChanged += value2;
				_TabCostSheet.Selecting += value3;
			}
		}
	}

	internal virtual TabPage TabPgMaterialCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMaterialCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMaterialCost = value;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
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
			ColumnActionEventHandler value2 = grdMaterial_CellValueChanged;
			UpdatingCellEventHandler value3 = grdMaterial_UpdatingCell;
			ColumnActionEventHandler value4 = grdMaterial_ColumnButtonClick;
			ColumnActionEventHandler value5 = grdMaterial_CellUpdated;
			if (_grdMaterial != null)
			{
				_grdMaterial.CellValueChanged -= value2;
				_grdMaterial.UpdatingCell -= value3;
				_grdMaterial.ColumnButtonClick -= value4;
				_grdMaterial.CellUpdated -= value5;
			}
			_grdMaterial = value;
			if (_grdMaterial != null)
			{
				_grdMaterial.CellValueChanged += value2;
				_grdMaterial.UpdatingCell += value3;
				_grdMaterial.ColumnButtonClick += value4;
				_grdMaterial.CellUpdated += value5;
			}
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
			EventHandler value2 = cmbColor_Click;
			if (_cmbColor != null)
			{
				_cmbColor.Click -= value2;
			}
			_cmbColor = value;
			if (_cmbColor != null)
			{
				_cmbColor.Click += value2;
			}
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

	internal virtual DateTimePicker dtpModified
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpModified;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpModified = value;
		}
	}

	internal virtual DateTimePicker dtpCreated
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpCreated;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpCreated = value;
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

	internal virtual TabPage TabPgOperationCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgOperationCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgOperationCost = value;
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

	internal virtual GridEX grdOperations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdOperations_CellUpdated;
			EventHandler value3 = grdOperations_RowCountChanged;
			UpdatingCellEventHandler value4 = grdOperations_UpdatingCell;
			ColumnActionEventHandler value5 = grdOperations_ColumnButtonClick;
			if (_grdOperations != null)
			{
				_grdOperations.CellUpdated -= value2;
				_grdOperations.RowCountChanged -= value3;
				_grdOperations.UpdatingCell -= value4;
				_grdOperations.ColumnButtonClick -= value5;
			}
			_grdOperations = value;
			if (_grdOperations != null)
			{
				_grdOperations.CellUpdated += value2;
				_grdOperations.RowCountChanged += value3;
				_grdOperations.UpdatingCell += value4;
				_grdOperations.ColumnButtonClick += value5;
			}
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			EventHandler value3 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.DoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.DoubleClick += value3;
			}
		}
	}

	internal virtual ComboBox cmbProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbProduct_SelectedIndexChanged;
			if (_cmbProduct != null)
			{
				_cmbProduct.SelectedIndexChanged -= value2;
			}
			_cmbProduct = value;
			if (_cmbProduct != null)
			{
				_cmbProduct.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgSummryCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSummryCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSummryCost = value;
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

	internal virtual TextBox txtOpeationalCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpeationalCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpeationalCost = value;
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

	internal virtual TextBox txtOverHeadCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOverHeadCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOverHeadCost_LostFocus;
			if (_txtOverHeadCost != null)
			{
				_txtOverHeadCost.LostFocus -= value2;
			}
			_txtOverHeadCost = value;
			if (_txtOverHeadCost != null)
			{
				_txtOverHeadCost.LostFocus += value2;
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
			EventHandler value2 = txtAdditionalCost_LostFocus;
			if (_txtAdditionalCost != null)
			{
				_txtAdditionalCost.LostFocus -= value2;
			}
			_txtAdditionalCost = value;
			if (_txtAdditionalCost != null)
			{
				_txtAdditionalCost.LostFocus += value2;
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

	internal virtual TextBox txtTotalCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalCost = value;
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

	internal virtual ComboBox cmbJobTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbJobTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbJobTemplate_SelectedIndexChanged;
			if (_cmbJobTemplate != null)
			{
				_cmbJobTemplate.SelectedIndexChanged -= value2;
			}
			_cmbJobTemplate = value;
			if (_cmbJobTemplate != null)
			{
				_cmbJobTemplate.SelectedIndexChanged += value2;
			}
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

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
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

	internal virtual uiCtrlProductCode RawMaterialsControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _RawMaterialsControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RawMaterialsControl = value;
		}
	}

	internal virtual CheckBox chkHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHold_CheckedChanged;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged -= value2;
			}
			_chkHold = value;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged += value2;
			}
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

	internal virtual TextBox txtColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtColor = value;
		}
	}

	internal virtual TextBox txtLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLineItem = value;
		}
	}

	internal virtual Button btnPrintOld
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintOld;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnPrintOld != null)
			{
				_btnPrintOld.Click -= value2;
			}
			_btnPrintOld = value;
			if (_btnPrintOld != null)
			{
				_btnPrintOld.Click += value2;
			}
		}
	}

	internal virtual Button btnRefreshCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefreshCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefreshCost_Click;
			if (_btnRefreshCost != null)
			{
				_btnRefreshCost.Click -= value2;
			}
			_btnRefreshCost = value;
			if (_btnRefreshCost != null)
			{
				_btnRefreshCost.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItems_SelectedIndexChanged;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged -= value2;
			}
			_cmbLineItems = value;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged += value2;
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

	internal virtual CheckBox chkRefreshGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRefreshGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRefreshGrid_CheckedChanged;
			if (_chkRefreshGrid != null)
			{
				_chkRefreshGrid.CheckedChanged -= value2;
			}
			_chkRefreshGrid = value;
			if (_chkRefreshGrid != null)
			{
				_chkRefreshGrid.CheckedChanged += value2;
			}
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

	internal virtual TextBox txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductCode = value;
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

	internal virtual Label lblProductCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCost = value;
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

	internal virtual CachedrptSaleByCampaign CachedrptSaleByCampaign1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedrptSaleByCampaign1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedrptSaleByCampaign1 = value;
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

	internal virtual ComboBox cmbJobs
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbJobs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbJobs = value;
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
			EventHandler value2 = cmbDepts_SelectedIndexChanged;
			if (_cmbDepts != null)
			{
				_cmbDepts.SelectedIndexChanged -= value2;
			}
			_cmbDepts = value;
			if (_cmbDepts != null)
			{
				_cmbDepts.SelectedIndexChanged += value2;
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

	internal virtual TextBox txtComment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComment = value;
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

	internal virtual ToolStripMenuItem btnCostSheet
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCostSheet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCostSheet_Click;
			if (_btnCostSheet != null)
			{
				_btnCostSheet.Click -= value2;
			}
			_btnCostSheet = value;
			if (_btnCostSheet != null)
			{
				_btnCostSheet.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCostSheetDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCostSheetDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCostSheetDetail_Click;
			if (_btnCostSheetDetail != null)
			{
				_btnCostSheetDetail.Click -= value2;
			}
			_btnCostSheetDetail = value;
			if (_btnCostSheetDetail != null)
			{
				_btnCostSheetDetail.Click += value2;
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

	internal virtual Button btnExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExport_Click;
			if (_btnExport != null)
			{
				_btnExport.Click -= value2;
			}
			_btnExport = value;
			if (_btnExport != null)
			{
				_btnExport.Click += value2;
			}
		}
	}

	public frmProductCostSheet()
	{
		base.Load += frmProductCostSheet_Load;
		base.KeyDown += frmProductCostSheet_KeyDown;
		__ENCAddToList(this);
		objModel = new ProductCostSheet();
		objMaterialModel = new MaterialCost();
		objOperationModel = new OperationCost();
		objDAL = new ProductCostSheetDAL();
		pk_id = 0;
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
		objCr = new ReportDocument();
		ProductName = "";
		Color = "";
		NoOfFilesFailedToExport = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProductCostSheet));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabCostSheet = new System.Windows.Forms.TabControl();
		this.TabPgMaterialCost = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdMaterial = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnRefreshOperationalCost = new System.Windows.Forms.Button();
		this.txtComment = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.lblProductCost = new System.Windows.Forms.Label();
		this.txtProductCost = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.cmbLineItems = new System.Windows.Forms.ComboBox();
		this.chkRefreshGrid = new System.Windows.Forms.CheckBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.cmbRawMaterial = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnRefreshCost = new System.Windows.Forms.Button();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbProduct = new System.Windows.Forms.ComboBox();
		this.dtpModified = new System.Windows.Forms.DateTimePicker();
		this.dtpCreated = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbColor = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.TabPgOperationCost = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnAdd = new System.Windows.Forms.Button();
		this.cmbJobs = new System.Windows.Forms.ComboBox();
		this.cmbDepts = new System.Windows.Forms.ComboBox();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.txtColor = new System.Windows.Forms.TextBox();
		this.txtLineItem = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.cmbJobTemplate = new System.Windows.Forms.ComboBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdOperations = new Janus.Windows.GridEX.GridEX();
		this.TabPgSummryCost = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.txtTotalCost = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.txtMaterialCost = new System.Windows.Forms.TextBox();
		this.txtOverHeadCost = new System.Windows.Forms.TextBox();
		this.txtAdditionalCost = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtOpeationalCost = new System.Windows.Forms.TextBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.btnExport = new System.Windows.Forms.Button();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnPrint = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCostSheet = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCostSheetDetail = new System.Windows.Forms.ToolStripMenuItem();
		this.ChkPrintCost = new System.Windows.Forms.CheckBox();
		this.btnPrintOld = new System.Windows.Forms.Button();
		this.CachedrptSaleByCampaign1 = new Candela.CachedrptSaleByCampaign();
		this.TabCostSheet.SuspendLayout();
		this.TabPgMaterialCost.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMaterial).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPgOperationCost.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOperations).BeginInit();
		this.TabPgSummryCost.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabCostSheet.Controls.Add(this.TabPgMaterialCost);
		this.TabCostSheet.Controls.Add(this.TabPgOperationCost);
		this.TabCostSheet.Controls.Add(this.TabPgSummryCost);
		this.TabCostSheet.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabCostSheet = this.TabCostSheet;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCostSheet.Location = location;
		System.Windows.Forms.TabControl tabCostSheet2 = this.TabCostSheet;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCostSheet2.Margin = margin;
		this.TabCostSheet.Name = "TabCostSheet";
		System.Windows.Forms.TabControl tabCostSheet3 = this.TabCostSheet;
		location = new System.Drawing.Point(0, 0);
		tabCostSheet3.Padding = location;
		this.TabCostSheet.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCostSheet4 = this.TabCostSheet;
		System.Drawing.Size size = new System.Drawing.Size(1030, 556);
		tabCostSheet4.Size = size;
		this.TabCostSheet.TabIndex = 1;
		this.TabPgMaterialCost.Controls.Add(this.GroupBox2);
		this.TabPgMaterialCost.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgMaterialCost = this.TabPgMaterialCost;
		location = new System.Drawing.Point(4, 22);
		tabPgMaterialCost.Location = location;
		System.Windows.Forms.TabPage tabPgMaterialCost2 = this.TabPgMaterialCost;
		margin = new System.Windows.Forms.Padding(0);
		tabPgMaterialCost2.Margin = margin;
		this.TabPgMaterialCost.Name = "TabPgMaterialCost";
		System.Windows.Forms.TabPage tabPgMaterialCost3 = this.TabPgMaterialCost;
		size = new System.Drawing.Size(1022, 530);
		tabPgMaterialCost3.Size = size;
		this.TabPgMaterialCost.TabIndex = 0;
		this.TabPgMaterialCost.Text = "Material Cost";
		this.TabPgMaterialCost.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.grdMaterial);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 174);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 354);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 15);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdMaterial;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		gridEXLayout.LayoutString = resources.GetString("grdMaterial_DesignTimeLayout.LayoutString");
		this.grdMaterial.DesignTimeLayout = gridEXLayout;
		this.grdMaterial.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdMaterial.GroupByBoxVisible = false;
		this.grdMaterial.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdMaterial;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdMaterial.Name = "grdMaterial";
		this.grdMaterial.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdMaterial;
		size = new System.Drawing.Size(999, 303);
		gridEX2.Size = size;
		this.grdMaterial.TabIndex = 0;
		this.grdMaterial.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMaterial.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.btnRefreshOperationalCost);
		this.GroupBox1.Controls.Add(this.txtComment);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.lblProductCost);
		this.GroupBox1.Controls.Add(this.txtProductCost);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtProductCode);
		this.GroupBox1.Controls.Add(this.txtProductName);
		this.GroupBox1.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox1.Controls.Add(this.chkRefreshGrid);
		this.GroupBox1.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox1.Controls.Add(this.cmbRawMaterial);
		this.GroupBox1.Controls.Add(this.cmbLineItems);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnRefreshCost);
		this.GroupBox1.Controls.Add(this.chkHold);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.cmbProduct);
		this.GroupBox1.Controls.Add(this.dtpModified);
		this.GroupBox1.Controls.Add(this.dtpCreated);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.cmbColor);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 162);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnRefreshOperationalCost;
		location = new System.Drawing.Point(480, 133);
		button.Location = location;
		this.btnRefreshOperationalCost.Name = "btnRefreshOperationalCost";
		System.Windows.Forms.Button button2 = this.btnRefreshOperationalCost;
		size = new System.Drawing.Size(141, 23);
		button2.Size = size;
		this.btnRefreshOperationalCost.TabIndex = 39;
		this.btnRefreshOperationalCost.Text = "Refresh Operational Cost";
		this.btnRefreshOperationalCost.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtComment;
		location = new System.Drawing.Point(749, 84);
		textBox.Location = location;
		this.txtComment.MaxLength = 499;
		this.txtComment.Multiline = true;
		this.txtComment.Name = "txtComment";
		System.Windows.Forms.TextBox textBox2 = this.txtComment;
		size = new System.Drawing.Size(214, 62);
		textBox2.Size = size;
		this.txtComment.TabIndex = 38;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(687, 108);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label8.TabIndex = 37;
		this.Label8.Text = "Comments";
		this.lblProductCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblProductCost;
		location = new System.Drawing.Point(686, 35);
		label3.Location = location;
		this.lblProductCost.Name = "lblProductCost";
		System.Windows.Forms.Label label4 = this.lblProductCost;
		size = new System.Drawing.Size(124, 33);
		label4.Size = size;
		this.lblProductCost.TabIndex = 36;
		this.lblProductCost.Text = "Product Cost";
		this.txtProductCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtProductCost;
		location = new System.Drawing.Point(816, 26);
		textBox3.Location = location;
		this.txtProductCost.Multiline = true;
		this.txtProductCost.Name = "txtProductCost";
		this.txtProductCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtProductCost;
		size = new System.Drawing.Size(147, 43);
		textBox4.Size = size;
		this.txtProductCost.TabIndex = 35;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(17, 82);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(98, 15);
		label6.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "Product Code";
		System.Windows.Forms.TextBox textBox5 = this.txtProductCode;
		location = new System.Drawing.Point(121, 80);
		textBox5.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtProductCode;
		size = new System.Drawing.Size(136, 20);
		textBox6.Size = size;
		this.txtProductCode.TabIndex = 3;
		System.Windows.Forms.TextBox textBox7 = this.txtProductName;
		location = new System.Drawing.Point(121, 54);
		textBox7.Location = location;
		this.txtProductName.Name = "txtProductName";
		this.txtProductName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtProductName;
		size = new System.Drawing.Size(115, 20);
		textBox8.Size = size;
		this.txtProductName.TabIndex = 2;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.cmbLineItems;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(237, 55);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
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
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(20, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 2;
		this.UiCtrlProductCode1.Tag = null;
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cmbLineItems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItems;
		location = new System.Drawing.Point(121, 24);
		comboBox.Location = location;
		this.cmbLineItems.Name = "cmbLineItems";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItems;
		size = new System.Drawing.Size(136, 21);
		comboBox2.Size = size;
		this.cmbLineItems.TabIndex = 0;
		System.Windows.Forms.CheckBox checkBox = this.chkRefreshGrid;
		location = new System.Drawing.Point(522, 84);
		checkBox.Location = location;
		this.chkRefreshGrid.Name = "chkRefreshGrid";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRefreshGrid;
		size = new System.Drawing.Size(118, 17);
		checkBox2.Size = size;
		this.chkRefreshGrid.TabIndex = 31;
		this.chkRefreshGrid.TabStop = false;
		this.chkRefreshGrid.Text = "Copy Cost Sheet";
		this.chkRefreshGrid.UseVisualStyleBackColor = true;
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
		this.uiCtrlProductCode.FilterByLineItemCombo = this.cmbRawMaterial;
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
		location = new System.Drawing.Point(121, 133);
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
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(136, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 4;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cmbRawMaterial.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbRawMaterial;
		location = new System.Drawing.Point(982, 22);
		comboBox3.Location = location;
		this.cmbRawMaterial.Name = "cmbRawMaterial";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbRawMaterial;
		size = new System.Drawing.Size(18, 21);
		comboBox4.Size = size;
		this.cmbRawMaterial.TabIndex = 29;
		this.cmbRawMaterial.Visible = false;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(17, 26);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(72, 15);
		label8.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Line Item";
		System.Windows.Forms.Button button3 = this.btnRefreshCost;
		location = new System.Drawing.Point(480, 109);
		button3.Location = location;
		this.btnRefreshCost.Name = "btnRefreshCost";
		System.Windows.Forms.Button button4 = this.btnRefreshCost;
		size = new System.Drawing.Size(141, 23);
		button4.Size = size;
		this.btnRefreshCost.TabIndex = 25;
		this.btnRefreshCost.Text = "Refresh Material Cost";
		this.btnRefreshCost.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHold;
		location = new System.Drawing.Point(263, 135);
		checkBox3.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHold;
		size = new System.Drawing.Size(126, 17);
		checkBox4.Size = size;
		this.chkHold.TabIndex = 5;
		this.chkHold.Text = "Hold Product Help";
		this.chkHold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label9 = this.Label9;
		location = new System.Drawing.Point(17, 136);
		label9.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label10 = this.Label9;
		size = new System.Drawing.Size(93, 15);
		label10.Size = size;
		this.Label9.TabIndex = 23;
		this.Label9.Text = "Raw Material";
		this.cmbProduct.Enabled = false;
		this.cmbProduct.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbProduct;
		location = new System.Drawing.Point(982, 54);
		comboBox5.Location = location;
		this.cmbProduct.Name = "cmbProduct";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbProduct;
		size = new System.Drawing.Size(18, 21);
		comboBox6.Size = size;
		this.cmbProduct.TabIndex = 19;
		this.cmbProduct.Visible = false;
		this.dtpModified.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpModified;
		location = new System.Drawing.Point(510, 55);
		dateTimePicker.Location = location;
		this.dtpModified.Name = "dtpModified";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpModified;
		size = new System.Drawing.Size(111, 20);
		dateTimePicker2.Size = size;
		this.dtpModified.TabIndex = 16;
		this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpCreated;
		location = new System.Drawing.Point(510, 26);
		dateTimePicker3.Location = location;
		this.dtpCreated.Name = "dtpCreated";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpCreated;
		size = new System.Drawing.Size(111, 20);
		dateTimePicker4.Size = size;
		this.dtpCreated.TabIndex = 6;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(417, 58);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(93, 15);
		label12.Size = size;
		this.Label4.TabIndex = 14;
		this.Label4.Text = "Date Modified";
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(417, 27);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(72, 15);
		label14.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "Date Created";
		this.cmbColor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbColor;
		location = new System.Drawing.Point(121, 108);
		comboBox7.Location = location;
		this.cmbColor.Name = "cmbColor";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbColor;
		size = new System.Drawing.Size(136, 21);
		comboBox8.Size = size;
		this.cmbColor.TabIndex = 3;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(17, 111);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(72, 15);
		label16.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Color";
		System.Windows.Forms.Label label17 = this.lblSortOrder;
		location = new System.Drawing.Point(17, 53);
		label17.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label18 = this.lblSortOrder;
		size = new System.Drawing.Size(98, 15);
		label18.Size = size;
		this.lblSortOrder.TabIndex = 6;
		this.lblSortOrder.Text = "Product Name";
		this.TabPgOperationCost.Controls.Add(this.GroupBox9);
		this.TabPgOperationCost.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgOperationCost = this.TabPgOperationCost;
		location = new System.Drawing.Point(4, 22);
		tabPgOperationCost.Location = location;
		this.TabPgOperationCost.Name = "TabPgOperationCost";
		System.Windows.Forms.TabPage tabPgOperationCost2 = this.TabPgOperationCost;
		margin = new System.Windows.Forms.Padding(3);
		tabPgOperationCost2.Padding = margin;
		System.Windows.Forms.TabPage tabPgOperationCost3 = this.TabPgOperationCost;
		size = new System.Drawing.Size(1022, 530);
		tabPgOperationCost3.Size = size;
		this.TabPgOperationCost.TabIndex = 1;
		this.TabPgOperationCost.Text = "Operation Cost";
		this.TabPgOperationCost.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.GroupBox4);
		this.GroupBox9.Controls.Add(this.txtProduct);
		this.GroupBox9.Controls.Add(this.txtColor);
		this.GroupBox9.Controls.Add(this.txtLineItem);
		this.GroupBox9.Controls.Add(this.Label17);
		this.GroupBox9.Controls.Add(this.cmbJobTemplate);
		this.GroupBox9.Controls.Add(this.Label27);
		this.GroupBox9.Controls.Add(this.Label29);
		this.GroupBox9.Controls.Add(this.Label30);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox9;
		location = new System.Drawing.Point(4, 5);
		groupBox5.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox9;
		size = new System.Drawing.Size(1010, 126);
		groupBox6.Size = size;
		this.GroupBox9.TabIndex = 26;
		this.GroupBox9.TabStop = false;
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.btnAdd);
		this.GroupBox4.Controls.Add(this.cmbJobs);
		this.GroupBox4.Controls.Add(this.cmbDepts);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(318, 10);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(233, 110);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 31;
		this.GroupBox4.TabStop = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label7;
		location = new System.Drawing.Point(15, 51);
		label19.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label20 = this.Label7;
		size = new System.Drawing.Size(53, 13);
		label20.Size = size;
		this.Label7.TabIndex = 4;
		this.Label7.Text = "Dept. Job";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(15, 20);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(62, 13);
		label22.Size = size;
		this.Label6.TabIndex = 3;
		this.Label6.Text = "Department";
		System.Windows.Forms.Button button5 = this.btnAdd;
		location = new System.Drawing.Point(171, 79);
		button5.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button6 = this.btnAdd;
		size = new System.Drawing.Size(45, 23);
		button6.Size = size;
		this.btnAdd.TabIndex = 2;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.cmbJobs.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbJobs;
		location = new System.Drawing.Point(95, 49);
		comboBox9.Location = location;
		this.cmbJobs.Name = "cmbJobs";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbJobs;
		size = new System.Drawing.Size(121, 21);
		comboBox10.Size = size;
		this.cmbJobs.TabIndex = 1;
		this.cmbDepts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbDepts;
		location = new System.Drawing.Point(95, 19);
		comboBox11.Location = location;
		this.cmbDepts.Name = "cmbDepts";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbDepts;
		size = new System.Drawing.Size(121, 21);
		comboBox12.Size = size;
		this.cmbDepts.TabIndex = 0;
		System.Windows.Forms.TextBox textBox9 = this.txtProduct;
		location = new System.Drawing.Point(106, 53);
		textBox9.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtProduct;
		size = new System.Drawing.Size(151, 20);
		textBox10.Size = size;
		this.txtProduct.TabIndex = 30;
		System.Windows.Forms.TextBox textBox11 = this.txtColor;
		location = new System.Drawing.Point(106, 82);
		textBox11.Location = location;
		this.txtColor.Name = "txtColor";
		this.txtColor.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtColor;
		size = new System.Drawing.Size(151, 20);
		textBox12.Size = size;
		this.txtColor.TabIndex = 29;
		System.Windows.Forms.TextBox textBox13 = this.txtLineItem;
		location = new System.Drawing.Point(106, 23);
		textBox13.Location = location;
		this.txtLineItem.Name = "txtLineItem";
		this.txtLineItem.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtLineItem;
		size = new System.Drawing.Size(151, 20);
		textBox14.Size = size;
		this.txtLineItem.TabIndex = 28;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label17;
		location = new System.Drawing.Point(660, 27);
		label23.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label24 = this.Label17;
		size = new System.Drawing.Size(51, 13);
		label24.Size = size;
		this.Label17.TabIndex = 24;
		this.Label17.Text = "Template";
		this.cmbJobTemplate.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbJobTemplate;
		location = new System.Drawing.Point(745, 23);
		comboBox13.Location = location;
		this.cmbJobTemplate.Name = "cmbJobTemplate";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbJobTemplate;
		size = new System.Drawing.Size(124, 21);
		comboBox14.Size = size;
		this.cmbJobTemplate.TabIndex = 0;
		System.Windows.Forms.Label label25 = this.Label27;
		location = new System.Drawing.Point(17, 83);
		label25.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label26 = this.Label27;
		size = new System.Drawing.Size(72, 15);
		label26.Size = size;
		this.Label27.TabIndex = 10;
		this.Label27.Text = "Color";
		System.Windows.Forms.Label label27 = this.Label29;
		location = new System.Drawing.Point(17, 24);
		label27.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label28 = this.Label29;
		size = new System.Drawing.Size(72, 15);
		label28.Size = size;
		this.Label29.TabIndex = 9;
		this.Label29.Text = "Line Item";
		System.Windows.Forms.Label label29 = this.Label30;
		location = new System.Drawing.Point(17, 53);
		label29.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label30 = this.Label30;
		size = new System.Drawing.Size(72, 15);
		label30.Size = size;
		this.Label30.TabIndex = 7;
		this.Label30.Text = "Product";
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox3.Controls.Add(this.grdOperations);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 137);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 387);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 10;
		this.GroupBox3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 12);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdOperations;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		gridEXLayout2.LayoutString = resources.GetString("grdOperations_DesignTimeLayout.LayoutString");
		this.grdOperations.DesignTimeLayout = gridEXLayout2;
		this.grdOperations.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdOperations.GroupByBoxVisible = false;
		this.grdOperations.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdOperations;
		location = new System.Drawing.Point(6, 43);
		gridEX3.Location = location;
		this.grdOperations.Name = "grdOperations";
		this.grdOperations.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdOperations;
		size = new System.Drawing.Size(998, 338);
		gridEX4.Size = size;
		this.grdOperations.TabIndex = 0;
		this.grdOperations.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOperations.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgSummryCost.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgSummryCost = this.TabPgSummryCost;
		location = new System.Drawing.Point(4, 22);
		tabPgSummryCost.Location = location;
		this.TabPgSummryCost.Name = "TabPgSummryCost";
		System.Windows.Forms.TabPage tabPgSummryCost2 = this.TabPgSummryCost;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSummryCost2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSummryCost3 = this.TabPgSummryCost;
		size = new System.Drawing.Size(1022, 530);
		tabPgSummryCost3.Size = size;
		this.TabPgSummryCost.TabIndex = 3;
		this.TabPgSummryCost.Text = "Summary Cost";
		this.TabPgSummryCost.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.GroupBox10);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox8;
		location = new System.Drawing.Point(5, 6);
		groupBox11.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox8;
		size = new System.Drawing.Size(1011, 518);
		groupBox12.Size = size;
		this.GroupBox8.TabIndex = 11;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Visible = false;
		this.GroupBox10.Controls.Add(this.txtTotalCost);
		this.GroupBox10.Controls.Add(this.Label23);
		this.GroupBox10.Controls.Add(this.txtMaterialCost);
		this.GroupBox10.Controls.Add(this.txtOverHeadCost);
		this.GroupBox10.Controls.Add(this.txtAdditionalCost);
		this.GroupBox10.Controls.Add(this.Label18);
		this.GroupBox10.Controls.Add(this.Label19);
		this.GroupBox10.Controls.Add(this.Label20);
		this.GroupBox10.Controls.Add(this.txtOpeationalCost);
		this.GroupBox10.Controls.Add(this.Label21);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox10;
		location = new System.Drawing.Point(13, 17);
		groupBox13.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox10;
		size = new System.Drawing.Size(295, 225);
		groupBox14.Size = size;
		this.GroupBox10.TabIndex = 23;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Summary Cost";
		System.Windows.Forms.TextBox textBox15 = this.txtTotalCost;
		location = new System.Drawing.Point(132, 181);
		textBox15.Location = location;
		this.txtTotalCost.Name = "txtTotalCost";
		this.txtTotalCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtTotalCost;
		size = new System.Drawing.Size(136, 20);
		textBox16.Size = size;
		this.txtTotalCost.TabIndex = 28;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label23;
		location = new System.Drawing.Point(17, 186);
		label31.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label32 = this.Label23;
		size = new System.Drawing.Size(104, 13);
		label32.Size = size;
		this.Label23.TabIndex = 27;
		this.Label23.Text = "Total Cost Per Piece";
		System.Windows.Forms.TextBox textBox17 = this.txtMaterialCost;
		location = new System.Drawing.Point(132, 25);
		textBox17.Location = location;
		this.txtMaterialCost.Name = "txtMaterialCost";
		this.txtMaterialCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtMaterialCost;
		size = new System.Drawing.Size(136, 20);
		textBox18.Size = size;
		this.txtMaterialCost.TabIndex = 26;
		System.Windows.Forms.TextBox textBox19 = this.txtOverHeadCost;
		location = new System.Drawing.Point(132, 95);
		textBox19.Location = location;
		this.txtOverHeadCost.Name = "txtOverHeadCost";
		System.Windows.Forms.TextBox textBox20 = this.txtOverHeadCost;
		size = new System.Drawing.Size(136, 20);
		textBox20.Size = size;
		this.txtOverHeadCost.TabIndex = 0;
		System.Windows.Forms.TextBox textBox21 = this.txtAdditionalCost;
		location = new System.Drawing.Point(132, 128);
		textBox21.Location = location;
		this.txtAdditionalCost.Name = "txtAdditionalCost";
		System.Windows.Forms.TextBox textBox22 = this.txtAdditionalCost;
		size = new System.Drawing.Size(136, 20);
		textBox22.Size = size;
		this.txtAdditionalCost.TabIndex = 1;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label18;
		location = new System.Drawing.Point(17, 128);
		label33.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label34 = this.Label18;
		size = new System.Drawing.Size(77, 13);
		label34.Size = size;
		this.Label18.TabIndex = 23;
		this.Label18.Text = "Additional Cost";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label19;
		location = new System.Drawing.Point(17, 95);
		label35.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label36 = this.Label19;
		size = new System.Drawing.Size(80, 13);
		label36.Size = size;
		this.Label19.TabIndex = 22;
		this.Label19.Text = "OverHead Cost";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label20;
		location = new System.Drawing.Point(17, 63);
		label37.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label38 = this.Label20;
		size = new System.Drawing.Size(85, 13);
		label38.Size = size;
		this.Label20.TabIndex = 21;
		this.Label20.Text = "Operational Cost";
		System.Windows.Forms.TextBox textBox23 = this.txtOpeationalCost;
		location = new System.Drawing.Point(132, 59);
		textBox23.Location = location;
		this.txtOpeationalCost.Name = "txtOpeationalCost";
		this.txtOpeationalCost.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtOpeationalCost;
		size = new System.Drawing.Size(136, 20);
		textBox24.Size = size;
		this.txtOpeationalCost.TabIndex = 19;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label21;
		location = new System.Drawing.Point(17, 30);
		label39.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label40 = this.Label21;
		size = new System.Drawing.Size(68, 13);
		label40.Size = size;
		this.Label21.TabIndex = 20;
		this.Label21.Text = "Material Cost";
		this.TabPgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecords3 = this.TabPgRecords;
		size = new System.Drawing.Size(1022, 530);
		tabPgRecords3.Size = size;
		this.TabPgRecords.TabIndex = 2;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox5;
		location = new System.Drawing.Point(5, 5);
		groupBox15.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox16.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 16);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 5;
		this.UiCtrlGridBar3.TabStop = false;
		gridEXLayout3.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout3;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 56);
		gridEX5.Location = location;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX6.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 458);
		gridEX7.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button15.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button16 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button17.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button18 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button21.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button22 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button23.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button24 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button25.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button26 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnExport);
		this.Panel1.Controls.Add(this.ToolStrip1);
		this.Panel1.Controls.Add(this.ChkPrintCost);
		this.Panel1.Controls.Add(this.btnPrintOld);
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
		System.Windows.Forms.Button button27 = this.btnExport;
		location = new System.Drawing.Point(628, 1);
		button27.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button28 = this.btnExport;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnExport.TabIndex = 55;
		this.btnExport.Text = " Export ";
		this.btnExport.UseVisualStyleBackColor = true;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnPrint });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(848, 3);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 54;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnPrint.AutoSize = false;
		this.btnPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnPrint.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnCostSheet, this.btnCostSheetDetail });
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrint.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnPrint;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnPrint.Text = "ToolStripSplitButton1";
		this.btnPrint.ToolTipText = "Select Report to Print";
		this.btnCostSheet.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnCostSheet.Name = "btnCostSheet";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCostSheet;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem.Size = size;
		this.btnCostSheet.Text = "Cost Sheet";
		this.btnCostSheetDetail.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnCostSheetDetail.Name = "btnCostSheetDetail";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnCostSheetDetail;
		size = new System.Drawing.Size(221, 22);
		toolStripMenuItem2.Size = size;
		this.btnCostSheetDetail.Text = "Cost Sheet with Item Details";
		this.ChkPrintCost.AutoSize = true;
		System.Windows.Forms.CheckBox chkPrintCost = this.ChkPrintCost;
		location = new System.Drawing.Point(774, 18);
		chkPrintCost.Location = location;
		this.ChkPrintCost.Name = "ChkPrintCost";
		System.Windows.Forms.CheckBox chkPrintCost2 = this.ChkPrintCost;
		size = new System.Drawing.Size(71, 17);
		chkPrintCost2.Size = size;
		this.ChkPrintCost.TabIndex = 13;
		this.ChkPrintCost.Text = "Print Cost";
		this.ChkPrintCost.UseVisualStyleBackColor = true;
		this.btnPrintOld.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button29 = this.btnPrintOld;
		location = new System.Drawing.Point(682, 1);
		button29.Location = location;
		this.btnPrintOld.Name = "btnPrintOld";
		System.Windows.Forms.Button button30 = this.btnPrintOld;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnPrintOld.TabIndex = 11;
		this.btnPrintOld.Tag = "HideText";
		this.btnPrintOld.Text = " ";
		this.btnPrintOld.UseVisualStyleBackColor = true;
		this.btnPrintOld.Visible = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCostSheet);
		this.KeyPreview = true;
		this.Name = "frmProductCostSheet";
		this.Tag = "frmProductCostSheet";
		this.Text = "Product Cost Sheet";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCostSheet.ResumeLayout(false);
		this.TabPgMaterialCost.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdMaterial).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgOperationCost.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdOperations).EndInit();
		this.TabPgSummryCost.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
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
			grdMaterial.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdMaterial.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdMaterial.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdMaterial.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdMaterial.RootTable.Columns[5].FormatString = "";
			grdMaterial.RootTable.Columns[5].FilterEditType = FilterEditType.DropDownList;
			grdMaterial.RootTable.Columns[5].EditType = EditType.DropDownList;
			DataTable all = new DepartmentsDAL().GetAll();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "");
			grdMaterial.RootTable.Columns[5].HasValueList = true;
			grdMaterial.RootTable.Columns[5].ValueList.PopulateValueList(filterDataFromDataTable, "DeptId", "Department Name");
			grdMaterial.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
			grdMaterial.RootTable.Columns[0].Visible = false;
			grdMaterial.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdMaterial.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdMaterial.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdMaterial.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdMaterial.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdMaterial.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdMaterial.RootTable.Columns[6].FormatString = "";
			grdMaterial.RootTable.Columns[7].FormatString = "";
			grdMaterial.RootTable.Columns[9].FormatString = "";
			grdMaterial.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterial.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterial.RootTable.Columns[9].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterial.RootTable.Columns[6].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdMaterial.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterial.RootTable.Columns[9].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdMaterial.RootTable.Columns[11].ButtonStyle = ButtonStyle.ButtonCell;
			grdMaterial.RootTable.Columns[11].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdMaterial.RootTable.Columns[11].ButtonText = "Delete";
			grdMaterial.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdMaterial", grdMaterial);
			txtMaterialCost.TextAlign = HorizontalAlignment.Right;
			txtOpeationalCost.TextAlign = HorizontalAlignment.Right;
			txtOverHeadCost.TextAlign = HorizontalAlignment.Right;
			txtAdditionalCost.TextAlign = HorizontalAlignment.Right;
			txtTotalCost.TextAlign = HorizontalAlignment.Right;
			txtProductCost.TextAlign = HorizontalAlignment.Right;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdMaterial.RootTable.Columns[9].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdMaterial.RootTable.Columns[7].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdOperations.RootTable.Columns[4].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdOperations.RootTable.Columns[5].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdOperations.RootTable.Columns[6].Visible = false;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[8].Visible = false;
			}
			grdAllRecords.RootTable.Columns[0].Visible = true;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.CheckBox;
			grdAllRecords.FilterMode = FilterMode.Automatic;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.CheckBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[10].FilterEditType = FilterEditType.CalendarDropDown;
			grdAllRecords.RootTable.Columns[12].FilterEditType = FilterEditType.CalendarDropDown;
			grdAllRecords.RootTable.Columns[11].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[13].FilterEditType = FilterEditType.TextBox;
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

	public void ApplyOperationGridSettings(string Condition = "")
	{
		try
		{
			grdOperations.RootTable.Columns[0].Visible = false;
			grdOperations.RootTable.Columns[2].Visible = false;
			grdOperations.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdOperations.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdOperations.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdOperations.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdOperations.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdOperations.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdOperations.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdOperations.RootTable.Columns[1].TextAlignment = TextAlignment.Near;
			grdOperations.RootTable.Columns[3].TextAlignment = TextAlignment.Near;
			grdOperations.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdOperations.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdOperations.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdOperations.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdOperations.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdOperations.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdOperations.RootTable.Columns[4].FormatString = "";
			grdOperations.RootTable.Columns[5].FormatString = "";
			grdOperations.RootTable.Columns[6].FormatString = "";
			grdOperations.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[4].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[5].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[6].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperations.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdOperations.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdOperations.RootTable.Columns[8].ButtonText = "Delete";
			grdMaterial.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdOperations", grdOperations);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyRecordsGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdMaterial.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
				grdMaterial.Enabled = true;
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
				btnRefreshCost.Enabled = false;
				SetNavigationButtons(Mode);
				dtpModified.Enabled = false;
				dtpCreated.Enabled = true;
				btnPrint.Enabled = false;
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
				if (TabCostSheet.SelectedIndex == 1)
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				dtpModified.Enabled = false;
				dtpCreated.Enabled = false;
				btnRefreshCost.Enabled = true;
				SetNavigationButtons(Mode);
				grdMaterial.Focus();
				btnPrint.Enabled = true;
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
				grdMaterial.Focus();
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
				btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
				if (dialogResult == DialogResult.Yes && objDAL.Delete(pk_id))
				{
					GetAllRecords();
					ReSetControls("Delete");
					ShowDetail();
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
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			cmbLineItems.DisplayMember = "Line Item Name";
			cmbLineItems.ValueMember = "Line Item ID";
			cmbLineItems.DataSource = dataSource;
			DataTable rawMaterialLienItem = objDAL.GetRawMaterialLienItem();
			cmbRawMaterial.DisplayMember = "Line Item Name";
			cmbRawMaterial.ValueMember = "Line Item ID";
			cmbRawMaterial.DataSource = rawMaterialLienItem;
			DataTable jobTemplates = objDAL.GetJobTemplates(Conversions.ToInteger(cmbLineItems.SelectedValue));
			DataRow dataRow = jobTemplates.NewRow();
			dataRow["Template ID"] = 0;
			dataRow["Template Name"] = ModUtlVariables.gstrComboZeroIndexString;
			jobTemplates.Rows.InsertAt(dataRow, 0);
			cmbJobTemplate.DisplayMember = "Template Name";
			cmbJobTemplate.ValueMember = "Template ID";
			cmbJobTemplate.DataSource = jobTemplates;
			DataTable all = new DepartmentsDAL().GetAll();
			DataRow dataRow2 = all.NewRow();
			dataRow2["DeptId"] = 0;
			dataRow2["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow2, 0);
			cmbDepts.DisplayMember = "Department Name";
			cmbDepts.ValueMember = "DeptId";
			cmbDepts.DataSource = all;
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
				objModel = new ProductCostSheet();
				objModel.LineItemID = Conversions.ToInteger(cmbLineItems.SelectedValue);
				objModel.ProductID = Conversions.ToInteger(txtProductName.Tag);
				objModel.ColorID = Conversions.ToInteger(cmbColor.SelectedValue);
				objModel.EnteredUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EnteredDate = dtpCreated.Value;
				objModel.EditedUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EditedDate = dtpModified.Value;
				string text = txtComment.Text.Trim();
				text = text.Replace("'", "''");
				objModel.Comments = text;
				DataTable dataTable = (DataTable)grdMaterial.DataSource;
				if (dataTable.Rows.Count > 0)
				{
					dataTable.AcceptChanges();
				}
				DataTable dataTable2 = (DataTable)grdOperations.DataSource;
				if (dataTable2 == null)
				{
					dataTable2 = new DataTable();
				}
				if (dataTable2.Rows.Count > 0)
				{
					dataTable2.AcceptChanges();
				}
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				if (dataTable2 == null)
				{
					dataTable2 = new DataTable();
				}
				List<MaterialCost> list = new List<MaterialCost>();
				foreach (DataRow row in dataTable.Rows)
				{
					objMaterialModel = new MaterialCost();
					MaterialCost materialCost = objMaterialModel;
					materialCost.RawMaterialID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])));
					materialCost.DepartmentID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[5])));
					materialCost.Qty = Conversion.Val(RuntimeHelpers.GetObjectValue(row[6]));
					materialCost.UnitCost = Conversion.Val(RuntimeHelpers.GetObjectValue(row[7]));
					materialCost.Remarks = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[10])), string.Empty, RuntimeHelpers.GetObjectValue(row[10])));
					materialCost = null;
					list.Add(objMaterialModel);
				}
				objModel.ListOfMaterials = list;
				List<OperationCost> list2 = new List<OperationCost>();
				foreach (DataRow row2 in dataTable2.Rows)
				{
					objOperationModel = new OperationCost();
					OperationCost operationCost = objOperationModel;
					operationCost.DepartmentID = (int)Math.Round(Conversion.Val(row2[0].ToString()));
					operationCost.DepartmentJobID = (int)Math.Round(Conversion.Val(row2[2].ToString()));
					operationCost.UnitCost = Conversion.Val(RuntimeHelpers.GetObjectValue(row2[4]));
					operationCost.StandardCost = Conversion.Val(RuntimeHelpers.GetObjectValue(row2[5]));
					operationCost.Remarks = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[7])), string.Empty, RuntimeHelpers.GetObjectValue(row2[7])));
					operationCost = null;
					list2.Add(objOperationModel);
				}
				objModel.ListOfOperations = list2;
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
			DataTable all = objDAL.GetAll(Conversions.ToInteger(cmbLineItems.SelectedValue));
			grdAllRecords.DataSource = all;
			grdAllRecords.RootTable.Columns[0].ActAsSelector = true;
			ApplyGridSettings();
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (cmbLineItems.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Select a Line Item First");
					cmbLineItems.Focus();
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductName.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Select a Product First");
					txtProductName.Focus();
					result = false;
					return result;
				}
				if (cmbColor.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Select a Color First");
					cmbColor.Focus();
					result = false;
					return result;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && grdMaterial.RecordCount == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("There must be atleast one Raw Material");
					uiCtrlProductCode.Focus();
					result = false;
					return result;
				}
				if (grdMaterial.RecordCount > 0)
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdMaterial.DataSource;
					dataTable.AcceptChanges();
					foreach (DataRow row in dataTable.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[5])))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please select Department from Grid first.");
							grdMaterial.Focus();
							grdMaterial.Col = 5;
							grdMaterial.MoveFirst();
							result = false;
							return result;
						}
					}
				}
				if (grdOperations.RecordCount > 0)
				{
					DataTable dataTable2 = new DataTable();
					dataTable2 = (DataTable)grdOperations.DataSource;
					dataTable2.AcceptChanges();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[3])))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please select Job Against Department from Grid first.");
							grdOperations.Focus();
							grdOperations.Col = 3;
							grdOperations.MoveFirst();
							result = false;
							return result;
						}
					}
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0 && objDAL.IsValidateForDelete(objModel.LineItemID, objModel.ProductID, objModel.ColorID, pk_id))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Work Order exists against this cost sheet");
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0 && objDAL.isValidateForUpdate(objModel.LineItemID, objModel.ProductID, objModel.ColorID, pk_id))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Cost Sheet Against This Product Color is already defined");
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndSaveValidation", TextCompare: false) == 0 && objDAL.IsValidateForSave(objModel.LineItemID, objModel.ProductID, objModel.ColorID))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Cost Sheet Against This Product Color is already defined");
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	private void ShowDetail(string Condition = "")
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount != 0)
				{
					if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
					{
						grdAllRecords.Row -= 1;
					}
					if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
					{
						cmbLineItems.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
						txtProductName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
						txtProductName.Tag = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(3))));
						objDAL = new ProductCostSheetDAL();
						DataTable productColors = objDAL.GetProductColors(Conversions.ToInteger(txtProductName.Tag));
						DataRow dataRow = productColors.NewRow();
						dataRow["Color ID"] = 0;
						dataRow["Color Name"] = ModUtlVariables.gstrComboZeroIndexString;
						productColors.Rows.InsertAt(dataRow, 0);
						cmbColor.DisplayMember = "Color Name";
						cmbColor.ValueMember = "Color ID";
						cmbColor.DataSource = productColors;
						cmbColor.Enabled = true;
						txtProductCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))));
						cmbColor.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))), 0, Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6)))));
						txtLineItem.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
						txtProduct.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
						txtColor.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
						dtpCreated.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), "", grdAllRecords.GetValue(10).ToString()));
						dtpModified.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))), DateTime.Now, grdAllRecords.GetValue(12).ToString()));
						txtComment.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), "", grdAllRecords.GetValue(13).ToString()));
						pk_id = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, grdAllRecords.GetValue(1).ToString()));
						DataTable dataSource = objDAL.RetrieveRecord(Conversions.ToInteger(cmbLineItems.SelectedValue), Conversions.ToInteger(txtProductName.Tag), Conversions.ToInteger(cmbColor.SelectedValue), pk_id);
						grdMaterial.DataSource = dataSource;
						DataTable dataSource2 = objDAL.RetrieveOperationsRecord(pk_id);
						grdOperations.DataSource = dataSource2;
						txtProductCost.Text = Strings.Format(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
						txtMaterialCost.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound));
						txtOpeationalCost.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound));
						int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtMaterialCost.Text), 0, Conversion.Val(txtMaterialCost.Text.ToString())));
						int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOpeationalCost.Text), 0, Conversion.Val(txtOpeationalCost.Text.ToString())));
						txtTotalCost.Text = Conversions.ToString(num + num2);
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						ApplyGridSettings();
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
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			pk_id = 0;
			cmbLineItems.SelectedValue = 0;
			txtProductName.Text = string.Empty;
			txtProductName.Tag = 0;
			txtProductCode.Text = string.Empty;
			cmbColor.SelectedValue = 0;
			grdMaterial.DataSource = null;
			dtpCreated.Value = DateTime.Now;
			dtpModified.Value = DateTime.Now;
			txtProductCost.Text = string.Empty;
			cmbColor.DataSource = null;
			txtLineItem.Text = string.Empty;
			txtProduct.Text = string.Empty;
			txtColor.Text = string.Empty;
			cmbJobTemplate.SelectedValue = 0;
			grdOperations.DataSource = null;
			cmbDepts.SelectedIndex = 0;
			cmbJobs.DataSource = null;
			txtComment.Text = string.Empty;
			txtMaterialCost.Text = string.Empty;
			txtOpeationalCost.Text = string.Empty;
			txtOverHeadCost.Text = string.Empty;
			txtAdditionalCost.Text = string.Empty;
			txtTotalCost.Text = string.Empty;
			if (!Condition.Equals("Delete"))
			{
				TabCostSheet.SelectTab(0);
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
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
					if (dialogResult == DialogResult.Yes && objDAL.Add(objModel))
					{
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[1].Value, objModel.CostSheetID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						if (!chkRefreshGrid.Checked)
						{
							ReSetControls(Conversions.ToString(0));
						}
						else
						{
							btnSave.Enabled = true;
							btnCancel.Enabled = true;
							btnDelete.Enabled = false;
							btnNew.Enabled = false;
							btnUpdate.Enabled = false;
							dtpModified.Enabled = false;
							dtpCreated.Enabled = true;
							txtProductCost.Text = Strings.Format(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
						}
						chkRefreshGrid.Checked = false;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && objDAL.Update(objModel, pk_id))
					{
						GetAllRecords();
						if (!chkRefreshGrid.Checked)
						{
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[1].Value, objModel.CostSheetID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							ShowDetail();
							if (!chkRefreshGrid.Checked)
							{
								ReSetControls(Conversions.ToString(0));
							}
							else
							{
								btnSave.Enabled = true;
								btnCancel.Enabled = true;
								btnDelete.Enabled = false;
								btnNew.Enabled = false;
								btnDelete.Enabled = false;
								btnUpdate.Enabled = false;
								pk_id = 0;
							}
						}
						btnSave.Enabled = true;
						btnCancel.Enabled = true;
						btnDelete.Enabled = false;
						btnNew.Enabled = false;
						btnDelete.Enabled = false;
						btnUpdate.Enabled = false;
						dtpCreated.Enabled = true;
						dtpModified.Enabled = false;
						pk_id = 0;
						txtProductCost.Text = Strings.Format(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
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
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmProductCostSheet_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplyGridSettings();
			ApplyOperationGridSettings();
			ApplyRecordsGridSettings();
			FillCombos();
			cmbRawMaterial.SelectedIndex = 0;
			SetButtonImages();
			GetAllRecords();
			ReSetControls();
			TabCostSheet.TabPages.RemoveAt(2);
			cmbColor.Text = string.Empty;
			txtProductCost.Font = new Font("Microsoft Sans Serif", 16f, FontStyle.Bold);
			lblProductCost.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold);
			btnExport.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbLineItems.SelectedIndex > 0)
			{
				cmbColor.DataSource = null;
				txtProductName.Text = string.Empty;
				txtProductCode.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetProductHelp();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHold.Checked;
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
				if (grdAllRecords.RowCount > 0)
				{
					ShowDetail();
					ApplyGridSettings();
					ApplyOperationGridSettings();
				}
				else
				{
					ReSetControls(Conversions.ToString(0));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrint.Name, TextCompare: false) == 0)
			{
				PrintInvoice(pk_id, printDetailReport: false);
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
			objModel = null;
		}
	}

	private void PrintInvoice(int CostSheetID, bool printDetailReport)
	{
		try
		{
			bool flag = false;
			flag = (ChkPrintCost.Checked ? true : false);
			Hashtable hashtable = new Hashtable();
			if (printDetailReport)
			{
				hashtable.Add("ReportPath", "\\Production\\rptProductCostSheetDetail.rpt");
				string empty = string.Empty;
				string empty2 = string.Empty;
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\" + txtProductCode.Text + ".jpg") : (Application.StartupPath + "Images\\products\\" + txtProductCode.Text + ".jpg"));
				empty = funFilterReserveText(empty);
				if (File.Exists(empty))
				{
					hashtable.Add("ProductImagePath", empty);
				}
				else
				{
					hashtable.Add("ProductImagePath", "Empty");
				}
				empty2 = (File.Exists(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\Cost Sheet.JPG") ? (ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\Cost Sheet.JPG") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Reports\\Sales Reports\\Sales Invoices\\Logo.jpg") : (Application.StartupPath + "Reports\\Sales Reports\\Sales Invoices\\Logo.jpg")));
				if (File.Exists(empty2))
				{
					hashtable.Add("LogoPath", empty2);
				}
				else
				{
					hashtable.Add("LogoPath", "Empty");
				}
			}
			else
			{
				hashtable.Add("ReportPath", "\\Production\\rptProductCostSheet.rpt");
			}
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@QtyRound", intQtyRound);
			hashtable.Add("@ValueRound", intValueRound);
			hashtable.Add("@CostSheetID", CostSheetID);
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

	private void getInvoice(int CostSheetID, bool printDetailReport)
	{
		try
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
			bool flag = true;
			Hashtable hashtable = new Hashtable();
			if (printDetailReport)
			{
				hashtable.Add("ReportPath", "\\Production\\rptProductCostSheetDetail.rpt");
				string empty = string.Empty;
				string empty2 = string.Empty;
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Images\\products\\" + txtProductCode.Text + ".jpg") : (Application.StartupPath + "Images\\products\\" + txtProductCode.Text + ".jpg"));
				empty = funFilterReserveText(empty);
				if (File.Exists(empty))
				{
					hashtable.Add("ProductImagePath", empty);
				}
				else
				{
					hashtable.Add("ProductImagePath", "Empty");
				}
				empty2 = (File.Exists(ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\Cost Sheet.JPG") ? (ModUtlVariables.gstrReportPath + "\\Production\\Shop Logos\\Cost Sheet.JPG") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\Reports\\Sales Reports\\Sales Invoices\\Logo.jpg") : (Application.StartupPath + "Reports\\Sales Reports\\Sales Invoices\\Logo.jpg")));
				if (File.Exists(empty2))
				{
					hashtable.Add("LogoPath", empty2);
				}
				else
				{
					hashtable.Add("LogoPath", "Empty");
				}
			}
			else
			{
				hashtable.Add("ReportPath", "\\Production\\rptProductCostSheet.rpt");
			}
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@QtyRound", intQtyRound);
			hashtable.Add("@ValueRound", intValueRound);
			hashtable.Add("@CostSheetID", CostSheetID);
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
			string rptPath = "\\Production\\rptProductCostSheetDetail.rpt";
			funShowReport(ref rptPath);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void funShowReport(ref string rptPath, string strRecordSelection = "")
	{
		objCr = new ReportDocument();
		string cON_STR = SQLHelper.CON_STR;
		string text = ConfigurationManager.AppSettings["StrDBServerName"];
		string text2 = ConfigurationManager.AppSettings["StrDBName"];
		string text3 = ConfigurationManager.AppSettings["ReportPath"];
		string text4 = default(string);
		string text5 = default(string);
		if (cON_STR.Contains("Password"))
		{
			text4 = ConfigurationManager.AppSettings["StrUserName"];
			text5 = ConfigurationManager.AppSettings["StrPassword"];
			if (!text4.Contains("sa"))
			{
				text4 = global::Utility.Utility.SymmetricEncryption.Decrypt(text4, "f");
			}
			if (!text5.Contains("lumensoft"))
			{
				text5 = global::Utility.Utility.SymmetricEncryption.Decrypt(text5, "f");
			}
		}
		text3 = ModUtlVariables.gstrReportPath;
		ConnectionInfo connectionInfo = new ConnectionInfo();
		ReportDocument reportDocument = new ReportDocument();
		objCr.Load(text3 + rptPath);
		objCr.DataSourceConnections[0].SetConnection(text, text2, useIntegratedSecurity: true);
		if (cON_STR.Contains("Password"))
		{
			objCr.DataSourceConnections[0].SetLogon(text4, text5);
		}
		objHashTableParamter = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList];
		if (objHashTableParamter["DataTable"] != null)
		{
			objCr.SetDataSource(global::Utility.Utility.gReportDataTable);
		}
		ConnectionInfo connectionInfo2 = connectionInfo;
		if (cON_STR.Contains("Password"))
		{
			connectionInfo2.UserID = text4;
			connectionInfo2.Password = text5;
		}
		connectionInfo2.ServerName = text;
		connectionInfo2.DatabaseName = text2;
		connectionInfo2 = null;
		if (!cON_STR.Contains("Password"))
		{
			connectionInfo.IntegratedSecurity = true;
		}
		Database database = objCr.Database;
		Tables tables = database.Tables;
		TableLogOnInfo logOnInfo = default(TableLogOnInfo);
		foreach (Table item in tables)
		{
			logOnInfo = item.LogOnInfo;
			logOnInfo.ConnectionInfo = connectionInfo;
			item.ApplyLogOnInfo(logOnInfo);
		}
		ParameterValues parameterValues = new ParameterValues();
		ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue();
		foreach (object key in objHashTableParamter.Keys)
		{
			string text6 = Conversions.ToString(key);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ReportPath", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ExportRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "PrintRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "DataTable", TextCompare: false) != 0))
			{
				try
				{
					parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text6]);
					ParameterFieldDefinitions parameterFields = objCr.DataDefinition.ParameterFields;
					ParameterFieldDefinition parameterFieldDefinition = parameterFields[text6];
					parameterValues.Add(parameterDiscreteValue);
					parameterFieldDefinition.ApplyCurrentValues(parameterValues);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
		}
		checked
		{
			int num = objCr.ReportDefinition.Sections.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				int num5 = objCr.ReportDefinition.Sections[num2].ReportObjects.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					Section section = objCr.ReportDefinition.Sections[num2];
					if (section.ReportObjects[num6].Kind == ReportObjectKind.SubreportObject)
					{
						SubreportObject subreportObject = (SubreportObject)section.ReportObjects[num6];
						reportDocument = subreportObject.OpenSubreport(subreportObject.SubreportName);
						int num8 = reportDocument.Database.Tables.Count - 1;
						int num9 = 0;
						while (true)
						{
							int num10 = num9;
							num4 = num8;
							if (num10 > num4)
							{
								break;
							}
							reportDocument.Database.Tables[num9].ApplyLogOnInfo(logOnInfo);
							reportDocument.Database.Tables[num9].ApplyLogOnInfo(logOnInfo);
							num9++;
						}
					}
					section = null;
					num6++;
				}
				num2++;
			}
			if (Strings.Len(strRecordSelection.Trim()) > 0)
			{
				objCr.RecordSelectionFormula = strRecordSelection;
			}
			PageMargins pageMargins = objCr.PrintOptions.PageMargins;
			if (objHashTableParamter["ShowHeader"] != null)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address");
				objCr.SetParameterValue("ShowAddress", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2)), "ReportHeader.rpt");
				objCr.SetParameterValue("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "ReportHeader.rpt");
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(rptPath, "\\Shop Activiites\\crptPosDayEndClosingReport.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(rptPath, "\\Shop Activiites\\rptPOSCashManagement.rpt", TextCompare: false) == 0))
				{
					objCr.SetParameterValue("strCompanyAddress", RuntimeHelpers.GetObjectValue(objHashTableParamter["StrCompanyAddress"]), "ReportHeader.rpt");
				}
				else
				{
					objCr.SetParameterValue("strCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "ReportHeader.rpt");
				}
			}
			foreach (ParameterField parameterField in objCr.ParameterFields)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(parameterField.Name.ToString(), "ProductImage", TextCompare: false) == 0)
				{
					objCr.SetParameterValue("ProductImage", Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images\\Products\\"));
				}
			}
			ExportToPDF();
			objCr = null;
		}
	}

	public void ExportToPDF()
	{
		ReportDocument reportDocument = new ReportDocument();
		reportDocument = objCr;
		DiskFileDestinationOptions diskFileDestinationOptions = new DiskFileDestinationOptions();
		PdfRtfWordFormatOptions formatOptions = new PdfRtfWordFormatOptions();
		if (Text.Contains("/"))
		{
			Text = Text.Replace("/", "&");
		}
		object productionConfigurationValue = new ProductionConfigurationDAL().GetProductionConfigurationValue("ReportExportPath");
		string diskFileName = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(productionConfigurationValue, "", TextCompare: false)) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject("", productionConfigurationValue), ""), ProductName), "-"), Color), ".pdf")) : ("D:\\" + ProductName + "-" + Color + ".pdf"));
		diskFileDestinationOptions.DiskFileName = diskFileName;
		ExportOptions exportOptions = reportDocument.ExportOptions;
		ExportOptions exportOptions2 = exportOptions;
		exportOptions2.ExportDestinationType = ExportDestinationType.DiskFile;
		exportOptions2.ExportFormatType = ExportFormatType.PortableDocFormat;
		exportOptions2.DestinationOptions = diskFileDestinationOptions;
		exportOptions2.FormatOptions = formatOptions;
		exportOptions2 = null;
		checked
		{
			try
			{
				reportDocument.Export();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				NoOfFilesFailedToExport++;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.GetType().Name, "IOException", TextCompare: false) == 0)
				{
					throw new Exception("The requested operation cannot be performed on a file " + ProductName + "-" + Color + ".pdf because this file is open.");
				}
				MessageBox.Show(ex2.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdMaterial_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			txtProductCost.Text = Strings.Format(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			GridEXRow currentRow = grdMaterial.CurrentRow;
			if (e.Column.Caption.Equals("Department Name"))
			{
				DataTable dataTable = (DataTable)grdMaterial.DataSource;
				string filterExpression = "[Department Name] = " + Conversions.ToString(Conversion.Val(currentRow.Cells["Department Name"].Value.ToString())) + " AND [Raw Material ID] = " + Conversions.ToString(Conversion.Val(currentRow.Cells["Raw Material ID"].Value.ToString())) + " ";
				DataRow[] array = dataTable.Select(filterExpression);
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Duplicate Department against Same Raw Material");
					grdMaterial.SetValue(5, DBNull.Value);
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

	private void grdMaterial_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
	}

	private void grdMaterial_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdMaterial.AllowDelete = InheritableBoolean.True;
			grdMaterial.Delete();
			DataTable dataTable = (DataTable)grdMaterial.DataSource;
			dataTable.AcceptChanges();
			if (dataTable.Rows.Count == 0)
			{
				grdMaterial.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdOperations_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdOperations.AllowDelete = InheritableBoolean.True;
			grdOperations.Delete();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMaterial_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if ((e.Column.Index == 7) | (e.Column.Index == 6))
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
			grdMaterial.SetValue(9, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdMaterial.GetValue(7), grdMaterial.GetValue(6)));
		}
	}

	private void grdOperations_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 4)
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
		}
	}

	private void frmProductCostSheet_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.KeyCode == Keys.F2)
			{
				cmbLineItems.Focus();
			}
			else if (e.KeyCode == Keys.F9)
			{
				grdMaterial.Focus();
				grdMaterial.Col = 6;
				grdMaterial.MoveFirst();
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
				TabCostSheet.SelectedIndex = 0;
				ShowDetail();
				ApplyGridSettings();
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

	private void cmbJobTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cmbJobTemplate.SelectedValue, 0, TextCompare: false))
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Department ID");
				dataTable.Columns.Add("Department Name");
				dataTable.Columns.Add("Dept. Job ID");
				dataTable.Columns.Add("Dept. Job Name");
				dataTable.Columns.Add("Unit Cost");
				dataTable.Columns.Add("Standard Cost");
				dataTable.Columns.Add("Difference");
				dataTable.Columns.Add("Remarks");
				dataTable.Columns.Add("Delete");
				if (cmbJobTemplate.SelectedIndex > 0)
				{
					dataTable = objDAL.GetTemplateDetails(Conversions.ToInteger(cmbJobTemplate.SelectedValue));
				}
				grdOperations.DataSource = dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdOperations_RowCountChanged(object sender, EventArgs e)
	{
	}

	private void TabCostSheet_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if ((pk_id == 0) & (e.TabPageIndex == 1))
			{
				e.Cancel = true;
				Application.DoEvents();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdOperations_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			GridEXRow currentRow = grdOperations.CurrentRow;
			if (e.Column.Caption.Equals("Dept. Job Name"))
			{
				int jobId = checked((int)Math.Round(Conversion.Val(currentRow.Cells["Dept. Job Name"].Value.ToString())));
				currentRow.Cells["Unit Cost"].Value = objDAL.GetJobCost(jobId);
				currentRow.Cells["Standard Cost"].Value = objDAL.GetJobCost(jobId);
				currentRow.Cells["Difference"].Value = Conversion.Val(currentRow.Cells["Unit Cost"].Value.ToString()) - Conversion.Val(currentRow.Cells["Standard Cost"].Value.ToString());
				grdOperations.UpdateData();
				txtProductCost.Text = Strings.Format(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound) + Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			}
			else if (e.Column.Caption.Equals("Unit Cost"))
			{
				currentRow.Cells["Difference"].Value = Conversion.Val(currentRow.Cells["Unit Cost"].Value.ToString()) - Conversion.Val(currentRow.Cells["Standard Cost"].Value.ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtOverHeadCost_LostFocus(object sender, EventArgs e)
	{
		try
		{
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtMaterialCost.Text), 0, Conversion.Val(txtMaterialCost.Text.ToString())));
			int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOpeationalCost.Text), 0, Conversion.Val(txtOpeationalCost.Text.ToString())));
			int num3 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOverHeadCost.Text), 0, Conversion.Val(txtOverHeadCost.Text.ToString())));
			txtTotalCost.Text = Conversions.ToString(checked(num + num2 + num3));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtAdditionalCost_LostFocus(object sender, EventArgs e)
	{
		try
		{
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtMaterialCost.Text), 0, Conversion.Val(txtMaterialCost.Text.ToString())));
			int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOpeationalCost.Text), 0, Conversion.Val(txtOpeationalCost.Text.ToString())));
			int num3 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOverHeadCost.Text), 0, Conversion.Val(txtOverHeadCost.Text.ToString())));
			int num4 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtAdditionalCost.Text), 0, Conversion.Val(txtAdditionalCost.Text.ToString())));
			txtTotalCost.Text = Conversions.ToString(checked(num + num2 + num3 + num4));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnRefreshCost_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = objDAL.RefreshCost(Conversions.ToInteger(cmbLineItems.SelectedValue), Conversions.ToInteger(txtProductName.Tag), Conversions.ToInteger(cmbColor.SelectedValue), pk_id);
			grdMaterial.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnRefreshOperationalCost_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = objDAL.RefreshOperationCost(pk_id);
			grdOperations.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkRefreshGrid_CheckedChanged(object sender, EventArgs e)
	{
	}

	private DataTable GetProductHelp()
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdMaterial.DataSource;
			ProductCostSheetDAL productCostSheetDAL = new ProductCostSheetDAL();
			if (dataTable == null)
			{
				dataTable = new DataTable();
			}
			if (dataTable.Rows.Count <= 0)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "Raw Material ID";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Raw Material Name";
				dataTable.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(string);
				dataColumn3.ColumnName = "Raw Material Code";
				dataTable.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				dataColumn4.ColumnName = "Size";
				dataTable.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(string);
				dataColumn5.ColumnName = "Color";
				dataTable.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(string);
				dataColumn6.ColumnName = "Department Name";
				dataTable.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Quantity";
				dataTable.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(double);
				dataColumn8.ColumnName = "Unit Cost";
				dataTable.Columns.Add(dataColumn8);
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(string);
				dataColumn9.ColumnName = "UOM";
				dataTable.Columns.Add(dataColumn9);
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(double);
				dataColumn10.ColumnName = "Total Cost";
				dataTable.Columns.Add(dataColumn10);
				DataColumn dataColumn11 = new DataColumn();
				dataColumn11.DataType = typeof(string);
				dataColumn11.ColumnName = "Remarks";
				dataTable.Columns.Add(dataColumn11);
				DataColumn dataColumn12 = new DataColumn();
				dataColumn12.DataType = typeof(string);
				dataColumn12.ColumnName = "Delete";
				dataTable.Columns.Add(dataColumn12);
			}
			DataRow[] array = dataTable.Select("[Raw Material ID]=" + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
			DataRow dataRow = dataTable.NewRow();
			dataRow["Raw Material ID"] = uiCtrlProductCode.ProductItemID;
			dataRow["Raw Material Name"] = uiCtrlProductCode.ProductName;
			dataRow["Raw Material Code"] = uiCtrlProductCode.ProductCode;
			dataRow["Size"] = uiCtrlProductCode.SizeName;
			dataRow["Color"] = uiCtrlProductCode.CombinitionName;
			dataRow["Quantity"] = 1;
			dataRow["Unit Cost"] = uiCtrlProductCode.CostPrice;
			dataRow["Total Cost"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow["Quantity"], dataRow["Unit Cost"]);
			dataRow["Remarks"] = "";
			dataRow["Delete"] = "";
			string uOM = GetUOM(uiCtrlProductCode.ProductItemID);
			dataRow["UOM"] = uOM;
			dataTable.Rows.InsertAt(dataRow, 0);
			grdMaterial.DataSource = null;
			grdMaterial.DataSource = dataTable;
			ApplyGridSettings();
			DataTable result = default(DataTable);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetProduct()
	{
		try
		{
			txtProductName.Text = UiCtrlProductCode1.ProductName;
			txtProductName.Tag = UiCtrlProductCode1.ProductID;
			txtProductCode.Text = UiCtrlProductCode1.ProductCode;
			objDAL = new ProductCostSheetDAL();
			DataTable productColors = objDAL.GetProductColors(Conversions.ToInteger(txtProductName.Tag));
			DataRow dataRow = productColors.NewRow();
			dataRow["Color ID"] = 0;
			dataRow["Color Name"] = ModUtlVariables.gstrComboZeroIndexString;
			productColors.Rows.InsertAt(dataRow, 0);
			cmbColor.DisplayMember = "Color Name";
			cmbColor.ValueMember = "Color ID";
			cmbColor.DataSource = productColors;
			cmbColor.Enabled = true;
			DataTable result = default(DataTable);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetProduct();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbColor_Click(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow && !chkRefreshGrid.Checked)
			{
				ShowDetail();
				ApplyGridSettings();
				ApplyOperationGridSettings();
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

	private void TabCostSheet_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((pk_id == 0) & ((TabCostSheet.SelectedIndex == 1) | (TabCostSheet.SelectedIndex == 2)))
			{
				Application.DoEvents();
				txtMaterialCost.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdMaterial.GetTotal(grdMaterial.RootTable.Columns[9], AggregateFunction.Sum))), intValueRound));
				txtOpeationalCost.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdOperations.GetTotal(grdOperations.RootTable.Columns[4], AggregateFunction.Sum))), intValueRound));
				int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtMaterialCost.Text), 0, Conversion.Val(txtMaterialCost.Text.ToString())));
				int num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(txtOpeationalCost.Text), 0, Conversion.Val(txtOpeationalCost.Text.ToString())));
				txtTotalCost.Text = Conversions.ToString(checked(num + num2));
			}
			if (TabCostSheet.SelectedIndex == 1)
			{
				if (!chkRefreshGrid.Checked)
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
			}
			else if (grdMaterial.RowCount <= 0)
			{
				btnUpdate.Enabled = true;
				btnDelete.Enabled = true;
			}
			if (TabCostSheet.SelectedIndex == 0)
			{
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnDelete.Enabled = true;
				if (chkRefreshGrid.Checked)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				if (grdMaterial.RecordCount <= 0)
				{
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnNew.Enabled = false;
					btnSave.Enabled = true;
					btnCancel.Enabled = true;
				}
				btnPrint.Visible = true;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					ChkPrintCost.Visible = true;
				}
			}
			else if (TabCostSheet.SelectedIndex == 1)
			{
				DataTable jobTemplates = objDAL.GetJobTemplates(Conversions.ToInteger(cmbLineItems.SelectedValue));
				DataRow dataRow = jobTemplates.NewRow();
				dataRow["Template ID"] = 0;
				dataRow["Template Name"] = ModUtlVariables.gstrComboZeroIndexString;
				jobTemplates.Rows.InsertAt(dataRow, 0);
				cmbJobTemplate.DisplayMember = "Template Name";
				cmbJobTemplate.ValueMember = "Template ID";
				cmbJobTemplate.DataSource = jobTemplates;
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnPrint.Visible = false;
				ChkPrintCost.Visible = false;
			}
			else if (TabCostSheet.SelectedIndex == 2)
			{
				ShowDetail();
				grdAllRecords_SelectionChanged(null, null);
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnDelete.Enabled = true;
				btnCancel.Enabled = false;
				btnNew.Enabled = true;
				btnPrint.Visible = false;
				ChkPrintCost.Visible = false;
			}
			if (TabCostSheet.SelectedIndex == 2)
			{
				btnExport.Visible = true;
			}
			else
			{
				btnExport.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbDepts_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepts.SelectedIndex > 0)
			{
				DataTable deptJobs = objDAL.GetDeptJobs(Conversions.ToInteger(cmbDepts.SelectedValue));
				DataRow dataRow = deptJobs.NewRow();
				dataRow["Job ID"] = 0;
				dataRow["Job Name"] = ModUtlVariables.gstrComboZeroIndexString;
				deptJobs.Rows.InsertAt(dataRow, 0);
				cmbJobs.DisplayMember = "Job Name";
				cmbJobs.ValueMember = "Job ID";
				cmbJobs.DataSource = deptJobs;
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
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataRow data = objDAL.GetData(Conversions.ToInteger(cmbDepts.SelectedValue), Conversions.ToInteger(cmbJobs.SelectedValue));
			if ((grdOperations.DataSource != null) & (grdOperations.RowCount > 0))
			{
				dataTable2 = (DataTable)grdOperations.DataSource;
				DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Department ID] =  ", cmbDepts.SelectedValue), " and [Dept. Job ID] = "), cmbJobs.SelectedValue), " ")));
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Job already exists against the same dept. ");
					return;
				}
				dataTable2.ImportRow(data);
				dataTable2.AcceptChanges();
				grdOperations.DataSource = dataTable2;
			}
			else
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(decimal);
				dataColumn.ColumnName = "Department ID";
				dataTable2.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Department Name";
				dataTable2.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(decimal);
				dataColumn3.ColumnName = "Dept. Job ID";
				dataTable2.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				dataColumn4.ColumnName = "Dept. Job Name";
				dataTable2.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(decimal);
				dataColumn5.ColumnName = "Unit Cost";
				dataTable2.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(decimal);
				dataColumn6.ColumnName = "Standard Cost";
				dataTable2.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(decimal);
				dataColumn7.ColumnName = "Difference";
				dataTable2.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(string);
				dataColumn8.ColumnName = "Remarks";
				dataTable2.Columns.Add(dataColumn8);
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(string);
				dataColumn9.ColumnName = "Delete";
				dataTable2.Columns.Add(dataColumn9);
				dataTable2.ImportRow(data);
				dataTable2.AcceptChanges();
				grdOperations.DataSource = dataTable2;
				grdOperations.RetrieveStructure();
			}
			ApplyOperationGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnCostSheet_Click(object sender, EventArgs e)
	{
		try
		{
			PrintInvoice(pk_id, printDetailReport: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCostSheetDetail_Click(object sender, EventArgs e)
	{
		try
		{
			PrintInvoice(pk_id, printDetailReport: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public byte[] BMPToBytes(Image bmp)
	{
		checked
		{
			byte[] result = default(byte[]);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				bmp.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Bmp);
				byte[] array = new byte[(int)(memoryStream.Length - 1) + 1];
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				result = array;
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
	}

	private void btnExport_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Exporting Cost Sheet.");
			grdAllRecords.UpdateData();
			int num = 0;
			NoOfFilesFailedToExport = 0;
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Conversions.ToBoolean(gridEXRow.Cells[0].Value))
				{
					ProductName = Conversions.ToString(gridEXRow.Cells["Product Name"].Value);
					Color = Conversions.ToString(gridEXRow.Cells["Color"].Value);
					getInvoice(Conversions.ToInteger(gridEXRow.Cells["Cost Sheet ID"].Value), printDetailReport: true);
					num = checked(num + 1);
				}
			}
			if (num == 0)
			{
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one record.");
				return;
			}
			if (NoOfFilesFailedToExport == 0)
			{
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowInformationMessage("Records have been exported successfully.");
			}
			else if (num > 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Some records could not be exported successfully.");
				ModUtlGlobalFunctions.EndProgressBar();
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
