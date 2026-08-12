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
public class frmOperatorPayables : Form, IGeneral
{
	private enum EnumgrdOperatorPayables
	{
		OperatorID,
		OperatorName,
		JobID,
		JobName,
		JobRate,
		Quantity,
		Payable,
		Comments,
		Delete
	}

	private enum EnumGrdAllRecords
	{
		pkID,
		WorkOrderID,
		WorkOrderNo,
		GTNID,
		GTNNO,
		GTNQty,
		CreatedDate,
		Comments,
		EnteredUser,
		EnteredDate,
		ModifiedUser,
		ModifiedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabOperatorPayables")]
	private TabControl _TabOperatorPayables;

	[AccessedThroughProperty("TabPgOperatorPayables")]
	private TabPage _TabPgOperatorPayables;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdOperatorPayables")]
	private GridEX _grdOperatorPayables;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("cmbWorkOrders")]
	private ComboBox _cmbWorkOrders;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbGtns")]
	private ComboBox _cmbGtns;

	[AccessedThroughProperty("GTN")]
	private Label _GTN;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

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

	[AccessedThroughProperty("cmbOperator")]
	private ComboBox _cmbOperator;

	[AccessedThroughProperty("cmbJob")]
	private ComboBox _cmbJob;

	[AccessedThroughProperty("lblGTNQty")]
	private Label _lblGTNQty;

	[AccessedThroughProperty("txtGTNQty")]
	private TextBox _txtGTNQty;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpCreated")]
	private DateTimePicker _dtpCreated;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("cmbDepts")]
	private ComboBox _cmbDepts;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtGTNDept")]
	private TextBox _txtGTNDept;

	[AccessedThroughProperty("txtQtyLeft")]
	private TextBox _txtQtyLeft;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	private NameValueCollection mobjControlList;

	private OperatorPayable objModel;

	private OperatorPayableDetail objDetailModel;

	private OperatorPayablesDAL objDAL;

	private int pk_id;

	private int shop_id;

	private int batch_no;

	private int WOID;

	private int GTNID;

	private double initialValue;

	private int intValueRound;

	private int intQtyRound;

	private string[] colorsArray;

	internal virtual TabControl TabOperatorPayables
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabOperatorPayables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabOperatorPayables_SelectedIndexChanged;
			if (_TabOperatorPayables != null)
			{
				_TabOperatorPayables.SelectedIndexChanged -= value2;
			}
			_TabOperatorPayables = value;
			if (_TabOperatorPayables != null)
			{
				_TabOperatorPayables.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgOperatorPayables
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgOperatorPayables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgOperatorPayables = value;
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

	internal virtual GridEX grdOperatorPayables
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOperatorPayables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdOperatorPayables_UpdatingCell;
			EventHandler value3 = grdOperatorPayables_SelectionChanged;
			ColumnActionEventHandler value4 = grdOperatorPayables_ColumnButtonClick;
			ColumnActionEventHandler value5 = grdOperatorPayables_CellUpdated;
			if (_grdOperatorPayables != null)
			{
				_grdOperatorPayables.UpdatingCell -= value2;
				_grdOperatorPayables.SelectionChanged -= value3;
				_grdOperatorPayables.ColumnButtonClick -= value4;
				_grdOperatorPayables.CellUpdated -= value5;
			}
			_grdOperatorPayables = value;
			if (_grdOperatorPayables != null)
			{
				_grdOperatorPayables.UpdatingCell += value2;
				_grdOperatorPayables.SelectionChanged += value3;
				_grdOperatorPayables.ColumnButtonClick += value4;
				_grdOperatorPayables.CellUpdated += value5;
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

	internal virtual ComboBox cmbWorkOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWorkOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbWorkOrders_SelectedIndexChanged;
			if (_cmbWorkOrders != null)
			{
				_cmbWorkOrders.SelectedIndexChanged -= value2;
			}
			_cmbWorkOrders = value;
			if (_cmbWorkOrders != null)
			{
				_cmbWorkOrders.SelectedIndexChanged += value2;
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

	internal virtual ComboBox cmbGtns
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGtns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbGtns_SelectedIndexChanged;
			if (_cmbGtns != null)
			{
				_cmbGtns.SelectedIndexChanged -= value2;
			}
			_cmbGtns = value;
			if (_cmbGtns != null)
			{
				_cmbGtns.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label GTN
	{
		[DebuggerNonUserCode]
		get
		{
			return _GTN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GTN = value;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual ComboBox cmbOperator
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbOperator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbOperator = value;
		}
	}

	internal virtual ComboBox cmbJob
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbJob;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbJob_SelectedIndexChanged;
			if (_cmbJob != null)
			{
				_cmbJob.SelectedIndexChanged -= value2;
			}
			_cmbJob = value;
			if (_cmbJob != null)
			{
				_cmbJob.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblGTNQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGTNQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGTNQty = value;
		}
	}

	internal virtual TextBox txtGTNQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGTNQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGTNQty = value;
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
			KeyPressEventHandler value3 = txtQty_KeyPress;
			if (_txtQty != null)
			{
				_txtQty.KeyDown -= value2;
				_txtQty.KeyPress -= value3;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.KeyDown += value2;
				_txtQty.KeyPress += value3;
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

	internal virtual TextBox txtGTNDept
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGTNDept;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtGTNDept_TextChanged;
			if (_txtGTNDept != null)
			{
				_txtGTNDept.TextChanged -= value2;
			}
			_txtGTNDept = value;
			if (_txtGTNDept != null)
			{
				_txtGTNDept.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtQtyLeft
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQtyLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtQtyLeft = value;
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

	public frmOperatorPayables()
	{
		base.KeyDown += frmOperatorPayables_KeyDown;
		base.Load += frmOperatorPayables_Load;
		__ENCAddToList(this);
		objModel = new OperatorPayable();
		objDetailModel = new OperatorPayableDetail();
		objDAL = new OperatorPayablesDAL();
		pk_id = 0;
		shop_id = 0;
		batch_no = 0;
		WOID = 0;
		GTNID = 0;
		initialValue = 0.0;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmOperatorPayables));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabOperatorPayables = new System.Windows.Forms.TabControl();
		this.TabPgOperatorPayables = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdOperatorPayables = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtGTNDept = new System.Windows.Forms.TextBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpCreated = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtQtyLeft = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.cmbDepts = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.cmbOperator = new System.Windows.Forms.ComboBox();
		this.cmbJob = new System.Windows.Forms.ComboBox();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblGTNQty = new System.Windows.Forms.Label();
		this.txtGTNQty = new System.Windows.Forms.TextBox();
		this.cmbWorkOrders = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbGtns = new System.Windows.Forms.ComboBox();
		this.GTN = new System.Windows.Forms.Label();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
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
		this.TabOperatorPayables.SuspendLayout();
		this.TabPgOperatorPayables.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOperatorPayables).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabOperatorPayables.Controls.Add(this.TabPgOperatorPayables);
		this.TabOperatorPayables.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabOperatorPayables = this.TabOperatorPayables;
		System.Drawing.Point location = new System.Drawing.Point(-4, 1);
		tabOperatorPayables.Location = location;
		System.Windows.Forms.TabControl tabOperatorPayables2 = this.TabOperatorPayables;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabOperatorPayables2.Margin = margin;
		this.TabOperatorPayables.Name = "TabOperatorPayables";
		System.Windows.Forms.TabControl tabOperatorPayables3 = this.TabOperatorPayables;
		location = new System.Drawing.Point(0, 0);
		tabOperatorPayables3.Padding = location;
		this.TabOperatorPayables.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabOperatorPayables4 = this.TabOperatorPayables;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabOperatorPayables4.Size = size;
		this.TabOperatorPayables.TabIndex = 0;
		this.TabPgOperatorPayables.Controls.Add(this.GroupBox2);
		this.TabPgOperatorPayables.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgOperatorPayables = this.TabPgOperatorPayables;
		location = new System.Drawing.Point(4, 22);
		tabPgOperatorPayables.Location = location;
		System.Windows.Forms.TabPage tabPgOperatorPayables2 = this.TabPgOperatorPayables;
		margin = new System.Windows.Forms.Padding(0);
		tabPgOperatorPayables2.Margin = margin;
		this.TabPgOperatorPayables.Name = "TabPgOperatorPayables";
		System.Windows.Forms.TabPage tabPgOperatorPayables3 = this.TabPgOperatorPayables;
		size = new System.Drawing.Size(1020, 530);
		tabPgOperatorPayables3.Size = size;
		this.TabPgOperatorPayables.TabIndex = 0;
		this.TabPgOperatorPayables.Text = "Operator Payables";
		this.TabPgOperatorPayables.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.grdOperatorPayables);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 182);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 343);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 15);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdOperatorPayables;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdOperatorPayables.AutoEdit = true;
		gridEXLayout.LayoutString = resources.GetString("grdOperatorPayables_DesignTimeLayout.LayoutString");
		this.grdOperatorPayables.DesignTimeLayout = gridEXLayout;
		this.grdOperatorPayables.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdOperatorPayables.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdOperatorPayables.GroupByBoxVisible = false;
		this.grdOperatorPayables.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdOperatorPayables;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdOperatorPayables.Name = "grdOperatorPayables";
		this.grdOperatorPayables.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdOperatorPayables;
		size = new System.Drawing.Size(999, 290);
		gridEX2.Size = size;
		this.grdOperatorPayables.TabIndex = 0;
		this.grdOperatorPayables.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOperatorPayables.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.txtGTNDept);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.dtpCreated);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.lblGTNQty);
		this.GroupBox1.Controls.Add(this.txtGTNQty);
		this.GroupBox1.Controls.Add(this.cmbWorkOrders);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cmbGtns);
		this.GroupBox1.Controls.Add(this.GTN);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 170);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(348, 46);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(57, 16);
		label2.Size = size;
		this.Label7.TabIndex = 46;
		this.Label7.Text = "GTN Dept";
		this.txtGTNDept.Enabled = false;
		this.txtGTNDept.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtGTNDept;
		location = new System.Drawing.Point(411, 43);
		textBox.Location = location;
		this.txtGTNDept.Name = "txtGTNDept";
		this.txtGTNDept.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtGTNDept;
		size = new System.Drawing.Size(94, 20);
		textBox2.Size = size;
		this.txtGTNDept.TabIndex = 0;
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(643, 50);
		textBox3.Location = location;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(180, 105);
		textBox4.Size = size;
		this.txtComments.TabIndex = 4;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(565, 53);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(64, 15);
		label4.Size = size;
		this.Label4.TabIndex = 43;
		this.Label4.Text = "Comments";
		this.dtpCreated.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpCreated;
		location = new System.Drawing.Point(643, 20);
		dateTimePicker.Location = location;
		this.dtpCreated.Name = "dtpCreated";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpCreated;
		size = new System.Drawing.Size(180, 20);
		dateTimePicker2.Size = size;
		this.dtpCreated.TabIndex = 3;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(565, 22);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(72, 15);
		label6.Size = size;
		this.Label2.TabIndex = 42;
		this.Label2.Text = "Date";
		this.GroupBox3.Controls.Add(this.txtQtyLeft);
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.cmbDepts);
		this.GroupBox3.Controls.Add(this.Label8);
		this.GroupBox3.Controls.Add(this.lblSortOrder);
		this.GroupBox3.Controls.Add(this.txtQty);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.cmbOperator);
		this.GroupBox3.Controls.Add(this.cmbJob);
		this.GroupBox3.Controls.Add(this.btnAdd);
		this.GroupBox3.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(8, 63);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(526, 101);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.txtQtyLeft.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtQtyLeft;
		location = new System.Drawing.Point(402, 16);
		textBox5.Location = location;
		this.txtQtyLeft.Name = "txtQtyLeft";
		this.txtQtyLeft.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtQtyLeft;
		size = new System.Drawing.Size(94, 20);
		textBox6.Size = size;
		this.txtQtyLeft.TabIndex = 0;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(12, 21);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(70, 15);
		label8.Size = size;
		this.Label6.TabIndex = 40;
		this.Label6.Text = "Department";
		this.cmbDepts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDepts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDepts;
		location = new System.Drawing.Point(88, 18);
		comboBox.Location = location;
		this.cmbDepts.Name = "cmbDepts";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDepts;
		size = new System.Drawing.Size(235, 21);
		comboBox2.Size = size;
		this.cmbDepts.TabIndex = 0;
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(343, 16);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(50, 15);
		label10.Size = size;
		this.Label8.TabIndex = 42;
		this.Label8.Text = "Qty Left";
		System.Windows.Forms.Label label11 = this.lblSortOrder;
		location = new System.Drawing.Point(12, 46);
		label11.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label12 = this.lblSortOrder;
		size = new System.Drawing.Size(59, 15);
		label12.Size = size;
		this.lblSortOrder.TabIndex = 6;
		this.lblSortOrder.Text = "Operator";
		System.Windows.Forms.TextBox textBox7 = this.txtQty;
		location = new System.Drawing.Point(402, 43);
		textBox7.Location = location;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox8 = this.txtQty;
		size = new System.Drawing.Size(94, 20);
		textBox8.Size = size;
		this.txtQty.TabIndex = 3;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(12, 69);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(61, 15);
		label14.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "Job";
		this.cmbOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbOperator.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbOperator;
		location = new System.Drawing.Point(88, 45);
		comboBox3.Location = location;
		this.cmbOperator.Name = "cmbOperator";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbOperator;
		size = new System.Drawing.Size(235, 21);
		comboBox4.Size = size;
		this.cmbOperator.TabIndex = 1;
		this.cmbJob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbJob.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbJob;
		location = new System.Drawing.Point(88, 71);
		comboBox5.Location = location;
		this.cmbJob.Name = "cmbJob";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbJob;
		size = new System.Drawing.Size(235, 21);
		comboBox6.Size = size;
		this.cmbJob.TabIndex = 2;
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(402, 69);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(94, 23);
		button2.Size = size;
		this.btnAdd.TabIndex = 4;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(343, 40);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(32, 15);
		label16.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "Qty";
		this.lblGTNQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.lblGTNQty;
		location = new System.Drawing.Point(352, 20);
		label17.Location = location;
		this.lblGTNQty.Name = "lblGTNQty";
		System.Windows.Forms.Label label18 = this.lblGTNQty;
		size = new System.Drawing.Size(50, 16);
		label18.Size = size;
		this.lblGTNQty.TabIndex = 36;
		this.lblGTNQty.Text = "GTN Qty";
		this.txtGTNQty.Enabled = false;
		this.txtGTNQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtGTNQty;
		location = new System.Drawing.Point(411, 17);
		textBox9.Location = location;
		this.txtGTNQty.Name = "txtGTNQty";
		this.txtGTNQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtGTNQty;
		size = new System.Drawing.Size(94, 20);
		textBox10.Size = size;
		this.txtGTNQty.TabIndex = 0;
		this.cmbWorkOrders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbWorkOrders.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbWorkOrders;
		location = new System.Drawing.Point(98, 15);
		comboBox7.Location = location;
		this.cmbWorkOrders.Name = "cmbWorkOrders";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbWorkOrders;
		size = new System.Drawing.Size(234, 21);
		comboBox8.Size = size;
		this.cmbWorkOrders.TabIndex = 0;
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(20, 17);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(72, 15);
		label20.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Work Order";
		this.cmbGtns.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGtns.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbGtns;
		location = new System.Drawing.Point(98, 42);
		comboBox9.Location = location;
		this.cmbGtns.Name = "cmbGtns";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbGtns;
		size = new System.Drawing.Size(234, 21);
		comboBox10.Size = size;
		this.cmbGtns.TabIndex = 1;
		System.Windows.Forms.Label gTN = this.GTN;
		location = new System.Drawing.Point(20, 45);
		gTN.Location = location;
		this.GTN.Name = "GTN";
		System.Windows.Forms.Label gTN2 = this.GTN;
		size = new System.Drawing.Size(72, 15);
		gTN2.Size = size;
		this.GTN.TabIndex = 3;
		this.GTN.Text = "GTN";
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
		this.TabPgRecords.TabIndex = 2;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(5, 5);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 16);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 5;
		this.UiCtrlGridBar3.TabStop = false;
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
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(907, 0);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabOperatorPayables);
		this.KeyPreview = true;
		this.Name = "frmOperatorPayables";
		this.Tag = "frmOperatorPayables";
		this.Text = "Operator Payables";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabOperatorPayables.ResumeLayout(false);
		this.TabPgOperatorPayables.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdOperatorPayables).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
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

	public void ApplyOperatorsPayableGridSettings(string Condition = "")
	{
		try
		{
			grdOperatorPayables.RootTable.Columns[0].Visible = false;
			grdOperatorPayables.RootTable.Columns[2].Visible = false;
			grdOperatorPayables.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdOperatorPayables.RootTable.Columns[1].Width = 130;
			grdOperatorPayables.RootTable.Columns[3].Width = 140;
			grdOperatorPayables.RootTable.Columns[7].Width = 270;
			grdOperatorPayables.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdOperatorPayables.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdOperatorPayables.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdOperatorPayables.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdOperatorPayables.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdOperatorPayables.RootTable.Columns[2].FormatString = "";
			grdOperatorPayables.RootTable.Columns[0].FormatString = "";
			grdOperatorPayables.RootTable.Columns[4].FormatString = "";
			grdOperatorPayables.RootTable.Columns[6].FormatString = "";
			grdOperatorPayables.RootTable.Columns[5].FormatString = "";
			grdOperatorPayables.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdOperatorPayables.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdOperatorPayables.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdOperatorPayables.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdOperatorPayables.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdOperatorPayables.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdOperatorPayables.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdOperatorPayables.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperatorPayables.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperatorPayables.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdOperatorPayables.RootTable.Columns[6].TotalFormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
			grdOperatorPayables.RootTable.Columns[5].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			grdOperatorPayables.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdOperatorPayables.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdOperatorPayables.RootTable.Columns[8].ButtonText = "Delete";
			grdOperatorPayables.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdOperatorPayables", grdOperatorPayables);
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
				grdOperatorPayables.Enabled = true;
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
				SetNavigationButtons(Mode);
				dtpCreated.Enabled = true;
				cmbWorkOrders.Enabled = true;
				cmbGtns.Enabled = true;
				btnPrint.Enabled = false;
				cmbOperator.Enabled = true;
				cmbJob.Enabled = true;
				cmbDepts.Enabled = true;
				txtQty.Enabled = true;
				txtComments.Enabled = true;
				dtpCreated.Enabled = true;
				btnUpdate.Enabled = false;
				grdOperatorPayables.AllowEdit = InheritableBoolean.True;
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
				dtpCreated.Enabled = false;
				SetNavigationButtons(Mode);
				grdOperatorPayables.Focus();
				dtpCreated.Enabled = false;
				btnUpdate.Enabled = true;
				cmbWorkOrders.Enabled = true;
				cmbGtns.Enabled = true;
				btnPrint.Enabled = true;
				cmbOperator.Enabled = true;
				cmbJob.Enabled = true;
				cmbDepts.Enabled = true;
				txtQty.Enabled = true;
				txtComments.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdOperatorPayables.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "delete"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes && objDAL.Delete(pk_id))
				{
					objDAL.UpdateWOStatus(WOID, "delete");
					FillCombos();
					GetAllRecords();
					ReSetControls();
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "update"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && objDAL.Update(objModel, pk_id))
					{
						DataTable gTNs = objDAL.GetGTNs(objModel.WorkOrderID);
						if ((gTNs.Rows.Count == 0) | (gTNs == null))
						{
							objDAL.UpdateWOStatus(objModel.WorkOrderID, "update");
							FillCombos();
						}
						else
						{
							objDAL.UpdateWOStatus(objModel.WorkOrderID, "update1");
							FillCombos();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, objModel.PayableID, TextCompare: false))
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
			cmbWorkOrders.DisplayMember = "Work Order Name";
			cmbWorkOrders.ValueMember = "Work Order ID";
			cmbWorkOrders.DataSource = dataTable;
			DataTable dataTable2 = new DataTable();
			dataTable2 = new DepartmentsDAL().GetAll();
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["DeptId"] = 0;
			dataRow2["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cmbDepts.DisplayMember = "Department Name";
			cmbDepts.ValueMember = "DeptId";
			cmbDepts.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
				objModel = new OperatorPayable();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "save", TextCompare: false) != 0)
				{
					objModel.WorkOrderID = WOID;
					objModel.GTNID = GTNID;
				}
				else
				{
					objModel.WorkOrderID = Conversions.ToInteger(cmbWorkOrders.SelectedValue);
					objModel.GTNID = Conversions.ToInteger(cmbGtns.SelectedValue);
				}
				objModel.GTNQty = Conversions.ToDouble(txtGTNQty.Text);
				objModel.Comments = txtComments.Text;
				objModel.CreatedDate = dtpCreated.Value;
				objModel.EnteredUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EnteredDate = DateTime.Now;
				objModel.EditedUserID = ModUtlVariables.gObjUserInfo.UserID;
				objModel.EditedDate = DateTime.Now;
				DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
				if (dataTable.Rows.Count > 0)
				{
					dataTable.AcceptChanges();
				}
				if (dataTable == null)
				{
					dataTable = new DataTable();
				}
				List<OperatorPayableDetail> list = new List<OperatorPayableDetail>();
				foreach (DataRow row in dataTable.Rows)
				{
					objDetailModel = new OperatorPayableDetail();
					OperatorPayableDetail operatorPayableDetail = objDetailModel;
					operatorPayableDetail.OperatorID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])));
					operatorPayableDetail.JobID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])));
					operatorPayableDetail.Qty = Conversion.Val(RuntimeHelpers.GetObjectValue(row[5]));
					operatorPayableDetail.Rate = Conversion.Val(RuntimeHelpers.GetObjectValue(row[4]));
					operatorPayableDetail.Comments = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[7])), string.Empty, RuntimeHelpers.GetObjectValue(row[7])));
					operatorPayableDetail = null;
					list.Add(objDetailModel);
				}
				objModel.ListOfOperatorPayableDetail = list;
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
			objDAL = new OperatorPayablesDAL();
			DataTable dataTable = new DataTable();
			dataTable = objDAL.GetAll();
			grdAllRecords.DataSource = dataTable;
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
		checked
		{
			bool result = default(bool);
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "save", TextCompare: false) == 0)
				{
					if (cmbWorkOrders.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Select Work Order.");
						cmbWorkOrders.Focus();
						result = false;
						return result;
					}
					if (cmbGtns.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Select GTN.");
						cmbGtns.Focus();
						result = false;
						return result;
					}
				}
				if ((grdOperatorPayables.RowCount == 0) | (grdOperatorPayables.DataSource == null))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "save", TextCompare: false) != 0)
				{
					DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
					foreach (DataRow row in dataTable.Rows)
					{
						int num = Conversions.ToInteger(row[2]);
						double operatorPayableQty = objDAL.GetOperatorPayableQty(GTNID, num, pk_id);
						DataRow[] array = dataTable.Select("[Job ID] = " + Conversions.ToString(num));
						double num2 = 0.0;
						int num3 = array.Length - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, array[num4][5]));
							num4++;
						}
						if (operatorPayableQty + num2 > Conversion.Val(txtGTNQty.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Excess Qty Entered againast Job ", row[3])));
							result = false;
							return result;
						}
					}
				}
				FillModel(Condition);
				result = true;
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
			cmbGtns.DataSource = null;
			txtGTNQty.Text = string.Empty;
			cmbOperator.SelectedIndex = 0;
			cmbDepts.SelectedIndex = 0;
			cmbJob.DataSource = null;
			txtQty.Text = string.Empty;
			txtComments.Text = string.Empty;
			dtpCreated.Value = DateTime.Now;
			txtGTNDept.Text = string.Empty;
			txtGTNDept.Tag = 0;
			cmbJob.DataSource = null;
			grdOperatorPayables.DataSource = null;
			txtQtyLeft.Text = string.Empty;
			cmbGtns.Text = string.Empty;
			cmbWorkOrders.SelectedIndex = 0;
			cmbWorkOrders.Text = ModUtlVariables.gstrComboZeroIndexString;
			TabOperatorPayables.SelectTab(0);
			pk_id = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
					ApplyOperatorsPayableGridSettings();
				}
				else
				{
					ReSetControls(Conversions.ToString(0));
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrint.Name, TextCompare: false) == 0)
			{
				PrintGTNPayment();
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

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New, "save"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && objDAL.Add(objModel))
					{
						DataTable gTNs = objDAL.GetGTNs(objModel.WorkOrderID);
						if ((gTNs.Rows.Count == 0) | (gTNs == null))
						{
							objDAL.UpdateWOStatus(objModel.WorkOrderID, "Save");
							FillCombos();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, objModel.PayableID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						ReSetControls(Conversions.ToString(0));
						FillCombos();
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

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					WOID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
					cmbWorkOrders.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
					int gTNID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), "", grdAllRecords.GetValue(3).ToString()));
					DataRow gTNData = objDAL.GetGTNData(gTNID);
					GTNID = Conversions.ToInteger(gTNData[0]);
					cmbGtns.Text = Conversions.ToString(gTNData[1]);
					txtGTNQty.Text = Conversions.ToString(Math.Round(objDAL.GetGtnQty(Conversions.ToInteger(gTNData[0])), intQtyRound));
					DataRow gtnDept = objDAL.GetGtnDept(Conversions.ToInteger(gTNData[0]));
					txtGTNDept.Tag = RuntimeHelpers.GetObjectValue(gtnDept[0]);
					txtGTNDept.Text = Conversions.ToString(gtnDept[1]);
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
					dtpCreated.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
					pk_id = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, grdAllRecords.GetValue(0).ToString()));
					DataTable dataSource = objDAL.RetrieveRecord(pk_id);
					grdOperatorPayables.DataSource = dataSource;
					grdOperatorPayables.RetrieveStructure();
					ApplyOperatorsPayableGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					ApplyGridSettings();
					ApplyOperatorsPayableGridSettings();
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

	private void frmOperatorPayables_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			ApplyGridSettings();
			ApplyOperatorsPayableGridSettings();
			txtGTNDept.Text = string.Empty;
			txtQtyLeft.Text = string.Empty;
			cmbGtns.DataSource = null;
			cmbGtns.Text = string.Empty;
			cmbWorkOrders.SelectedIndex = 0;
			cmbWorkOrders.Text = ModUtlVariables.gstrComboZeroIndexString;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbWorkOrders_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbWorkOrders.SelectedIndex > 0)
			{
				cmbGtns.DataSource = null;
				txtGTNQty.Text = string.Empty;
				txtGTNDept.Text = string.Empty;
				txtQtyLeft.Text = string.Empty;
				txtQty.Text = string.Empty;
				cmbJob.DataSource = null;
				cmbDepts.SelectedIndex = 0;
				cmbOperator.SelectedIndex = 0;
				grdOperatorPayables.DataSource = null;
				DataTable dataTable = new DataTable();
				dataTable = objDAL.GetGTNs(Conversions.ToInteger(cmbWorkOrders.SelectedValue));
				DataRow dataRow = dataTable.NewRow();
				dataRow["GTN ID"] = 0;
				dataRow["GTN Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbGtns.DisplayMember = "GTN Name";
				cmbGtns.ValueMember = "GTN ID";
				cmbGtns.DataSource = dataTable;
			}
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
		checked
		{
			try
			{
				if (cmbOperator.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Operator.");
					cmbOperator.Focus();
					return;
				}
				if (cmbJob.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Job.");
					cmbJob.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Quantity.");
					txtQty.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, "0", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter Quantity greater then 0");
					txtQty.Text = string.Empty;
					txtQty.Focus();
					return;
				}
				if (Conversion.Val(txtQty.Text) > Conversions.ToDouble(txtQtyLeft.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
					txtQty.Text = string.Empty;
					txtQty.Focus();
					return;
				}
				double gtnQty = objDAL.GetGtnQty(Conversions.ToInteger(cmbGtns.SelectedValue));
				double num = Conversions.ToDouble(txtQty.Text);
				if (num > gtnQty)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
					txtQty.Focus();
					return;
				}
				double operatorWorkedQty = objDAL.GetOperatorWorkedQty(Conversions.ToInteger(cmbGtns.SelectedValue), Conversions.ToInteger(cmbJob.SelectedValue));
				if (num + operatorWorkedQty > gtnQty)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
					txtQty.Focus();
					return;
				}
				if (grdOperatorPayables.DataSource != null)
				{
					DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
					double num2 = 0.0;
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Job ID] = ", cmbJob.SelectedValue)));
					if (array.Length > 0)
					{
						int num3 = array.Length - 1;
						int num4 = 0;
						while (true)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, array[num4][5]));
							num4++;
						}
					}
					if (num > gtnQty - num2)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
						txtQty.Focus();
						return;
					}
				}
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				DataRow data = objDAL.GetData(Conversions.ToInteger(txtGTNDept.Tag), Conversions.ToInteger(cmbJob.SelectedValue), cmbOperator.Text, Conversions.ToInteger(cmbOperator.SelectedValue), Conversions.ToInteger(txtQty.Text));
				if ((grdOperatorPayables.DataSource != null) & (grdOperatorPayables.RowCount > 0))
				{
					dataTable3 = (DataTable)grdOperatorPayables.DataSource;
					DataRow[] array2 = dataTable3.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Operator ID] =  ", cmbOperator.SelectedValue), " and [Job ID] = "), cmbJob.SelectedValue), " ")));
					if (array2.Length > 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Job against the same operator Already exist");
						return;
					}
					dataTable3.ImportRow(data);
					dataTable3.AcceptChanges();
					grdOperatorPayables.DataSource = dataTable3;
					grdOperatorPayables.RetrieveStructure();
				}
				else
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(decimal);
					dataColumn.ColumnName = "Operator ID";
					dataTable3.Columns.Add(dataColumn);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(string);
					dataColumn2.ColumnName = "Operator Name";
					dataTable3.Columns.Add(dataColumn2);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(decimal);
					dataColumn3.ColumnName = "Job ID";
					dataTable3.Columns.Add(dataColumn3);
					DataColumn dataColumn4 = new DataColumn();
					dataColumn4.DataType = typeof(string);
					dataColumn4.ColumnName = "Job";
					dataTable3.Columns.Add(dataColumn4);
					DataColumn dataColumn5 = new DataColumn();
					dataColumn5.DataType = typeof(decimal);
					dataColumn5.ColumnName = "Job Rate";
					dataTable3.Columns.Add(dataColumn5);
					DataColumn dataColumn6 = new DataColumn();
					dataColumn6.DataType = typeof(decimal);
					dataColumn6.ColumnName = "Quantity";
					dataTable3.Columns.Add(dataColumn6);
					DataColumn dataColumn7 = new DataColumn();
					dataColumn7.DataType = typeof(decimal);
					dataColumn7.ColumnName = "Payable";
					dataTable3.Columns.Add(dataColumn7);
					DataColumn dataColumn8 = new DataColumn();
					dataColumn8.DataType = typeof(string);
					dataColumn8.ColumnName = "Comments";
					dataTable3.Columns.Add(dataColumn8);
					DataColumn dataColumn9 = new DataColumn();
					dataColumn9.DataType = typeof(string);
					dataColumn9.ColumnName = "Delete";
					dataTable3.Columns.Add(dataColumn9);
					dataTable3.ImportRow(data);
					dataTable3.AcceptChanges();
					grdOperatorPayables.DataSource = dataTable3;
					grdOperatorPayables.RetrieveStructure();
				}
				ApplyOperatorsPayableGridSettings();
				cmbDepts.SelectedIndex = 0;
				cmbOperator.SelectedIndex = 0;
				cmbJob.SelectedIndex = 0;
				txtQtyLeft.Text = string.Empty;
				txtQty.Text = string.Empty;
				cmbDepts.Focus();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void cmbGtns_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if ((cmbGtns.SelectedIndex > 0) & (cmbWorkOrders.SelectedIndex > 0))
			{
				txtQtyLeft.Text = string.Empty;
				txtQty.Text = string.Empty;
				cmbJob.DataSource = null;
				cmbDepts.SelectedIndex = 0;
				cmbOperator.SelectedIndex = 0;
				grdOperatorPayables.DataSource = null;
				txtGTNQty.Text = Conversions.ToString(Math.Round(objDAL.GetGtnQty(Conversions.ToInteger(cmbGtns.SelectedValue)), intQtyRound));
				DataRow gtnDept = objDAL.GetGtnDept(Conversions.ToInteger(cmbGtns.SelectedValue));
				txtGTNDept.Tag = RuntimeHelpers.GetObjectValue(gtnDept[0]);
				txtGTNDept.Text = Conversions.ToString(gtnDept[1]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdOperatorPayables_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				GridEXRow currentRow = grdOperatorPayables.CurrentRow;
				if (e.Column.Caption.Equals("Quantity"))
				{
					currentRow.Cells["Payable"].Value = Conversion.Val(currentRow.Cells["Quantity"].Value.ToString()) * Conversion.Val(currentRow.Cells["Job Rate"].Value.ToString());
					grdOperatorPayables.UpdateData();
				}
				if (grdOperatorPayables.DataSource == null)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
				double num = 0.0;
				GridEXRow currentRow2 = grdOperatorPayables.CurrentRow;
				if (currentRow2.RowType == RowType.FilterRow)
				{
					return;
				}
				DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Job ID] = ", currentRow2.Cells[2].Value)));
				if (array.Length > 0)
				{
					int num2 = array.Length - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, array[num3][5]));
						num3++;
					}
				}
				if (Conversion.Val(txtGTNQty.Text) < num)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
					currentRow2.Cells["Quantity"].Value = initialValue;
					currentRow2.Cells["Payable"].Value = Conversion.Val(currentRow2.Cells["Quantity"].Value.ToString()) * Conversion.Val(currentRow2.Cells["Job Rate"].Value.ToString());
					grdOperatorPayables.UpdateData();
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

	private void grdOperatorPayables_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdOperatorPayables.AllowDelete = InheritableBoolean.True;
			grdOperatorPayables.Delete();
			DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
			dataTable.AcceptChanges();
			if (dataTable.Rows.Count == 0)
			{
				grdOperatorPayables.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdOperatorPayables_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdOperatorPayables.DataSource == null)
				{
					return;
				}
				GridEXRow currentRow = grdOperatorPayables.CurrentRow;
				if (currentRow == null || currentRow.RowType == RowType.TotalRow)
				{
					return;
				}
				DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
				double num = 0.0;
				if (currentRow == null || ((currentRow != null) & (currentRow.RowType == RowType.FilterRow)))
				{
					return;
				}
				DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Job ID] = ", currentRow.Cells[2].Value)));
				if (array.Length > 0)
				{
					int num2 = array.Length - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, array[num3][5]));
						num3++;
					}
				}
				if (Conversion.Val(txtGTNQty.Text) < num)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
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

	private void grdOperatorPayables_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index != 5)
		{
			return;
		}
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
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQtyLeft.Text, string.Empty, TextCompare: false) != 0) & (Conversion.Val(txtQtyLeft.Text) != 0.0))
		{
			if (pk_id != 0)
			{
			}
		}
		else
		{
			GridEXRow currentRow = grdOperatorPayables.CurrentRow;
			if (currentRow.RowType != RowType.FilterRow)
			{
				double operatorWorkedQty = objDAL.GetOperatorWorkedQty(Conversions.ToInteger(cmbGtns.SelectedValue), Conversions.ToInteger(currentRow.Cells[2].Value));
				double gtnQty = objDAL.GetGtnQty(Conversions.ToInteger(cmbGtns.SelectedValue));
				double otherQty = objDAL.GetOtherQty(Conversions.ToInteger(cmbGtns.SelectedValue), Conversions.ToInteger(currentRow.Cells[2].Value), pk_id);
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(e.Value, gtnQty, TextCompare: false))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					ModUtlGlobalFunctions.ShowValidationMessage("Operator's worked Quantity cannot be greater than total GTN's Quantity.");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(e.Value, otherQty), gtnQty, TextCompare: false))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					ModUtlGlobalFunctions.ShowValidationMessage("Some qty of GTN is already paid.");
				}
			}
		}
		initialValue = Conversions.ToDouble(e.InitialValue);
		grdOperatorPayables.SetValue(6, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdOperatorPayables.GetValue(5), grdOperatorPayables.GetValue(4)));
		ApplyOperatorsPayableGridSettings();
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabOperatorPayables.SelectedIndex = 0;
				ShowDetail();
				ApplyOperatorsPayableGridSettings();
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				ShowDetail();
				ApplyOperatorsPayableGridSettings();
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

	private void frmOperatorPayables_KeyDown(object sender, KeyEventArgs e)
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
				grdOperatorPayables.Focus();
				grdOperatorPayables.Col = 5;
				grdOperatorPayables.MoveFirst();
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

	private void TabOperatorPayables_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabOperatorPayables.SelectedIndex == 1)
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
				btnPrint.Visible = false;
				btnUpdate.Enabled = false;
			}
			if (TabOperatorPayables.SelectedIndex == 0)
			{
				if (grdOperatorPayables.RowCount > 0)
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
				btnPrint.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private void txtGTNDept_TextChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable departmentJobs = objDAL.GetDepartmentJobs(Conversions.ToInteger(txtGTNDept.Tag), Conversions.ToInteger(cmbWorkOrders.SelectedValue));
			DataRow dataRow = departmentJobs.NewRow();
			dataRow["Job ID"] = 0;
			dataRow["Job Name"] = ModUtlVariables.gstrComboZeroIndexString;
			departmentJobs.Rows.InsertAt(dataRow, 0);
			cmbJob.DisplayMember = "Job Name";
			cmbJob.ValueMember = "Job ID";
			cmbJob.DataSource = departmentJobs;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbDepts_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepts.SelectedIndex > 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = objDAL.GetOperators(Conversions.ToInteger(cmbDepts.SelectedValue));
				DataRow dataRow = dataTable.NewRow();
				dataRow["Operator ID"] = 0;
				dataRow["Operator Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbOperator.DisplayMember = "Operator Name";
				cmbOperator.ValueMember = "Operator ID";
				cmbOperator.DataSource = dataTable;
			}
			else
			{
				DataTable dataTable2 = new DataTable();
				dataTable2 = objDAL.GetOperators();
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["Operator ID"] = 0;
				dataRow2["Operator Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable2.Rows.InsertAt(dataRow2, 0);
				cmbOperator.DisplayMember = "Operator Name";
				cmbOperator.ValueMember = "Operator ID";
				cmbOperator.DataSource = dataTable2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbJob_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (!((cmbJob.SelectedIndex > 0) | (GTNID > 0)))
				{
					return;
				}
				grdOperatorPayables.UpdateData();
				double num = 0.0;
				if (cmbJob.SelectedIndex == 0)
				{
					num = objDAL.GetOperatorWorkedQty(GTNID, Conversions.ToInteger(cmbJob.SelectedValue));
				}
				else
				{
					num = objDAL.GetOperatorWorkedQty(Conversions.ToInteger(cmbGtns.SelectedValue), Conversions.ToInteger(cmbJob.SelectedValue));
					txtQtyLeft.Text = Conversions.ToString(Conversion.Val(txtGTNQty.Text) - num);
					if (Conversion.Val(txtQtyLeft.Text) == 0.0)
					{
						btnAdd.Enabled = false;
						txtQty.Enabled = false;
						return;
					}
					if (grdOperatorPayables.DataSource != null)
					{
						if (pk_id == 0)
						{
							DataTable dataTable = (DataTable)grdOperatorPayables.DataSource;
							DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Job ID] = ", cmbJob.SelectedValue)));
							double num2 = 0.0;
							if (array.Length > 0)
							{
								int num3 = array.Length - 1;
								int num4 = 0;
								while (true)
								{
									int num5 = num4;
									int num6 = num3;
									if (num5 > num6)
									{
										break;
									}
									num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, array[num4][5]));
									num4++;
								}
								if (num2 == num)
								{
									txtQtyLeft.Text = Conversions.ToString(Conversion.Val(txtGTNQty.Text) - num2);
								}
								else
								{
									txtQtyLeft.Text = Conversions.ToString(Conversion.Val(txtGTNQty.Text) - num2 - num);
								}
								if (Conversion.Val(txtQtyLeft.Text) < 0.0)
								{
									txtQtyLeft.Text = Conversions.ToString(0);
								}
							}
							else
							{
								txtQtyLeft.Text = Conversions.ToString(Conversion.Val(txtGTNQty.Text) - num);
							}
						}
						else if (pk_id != 0)
						{
							double operatorWorkedQty = objDAL.GetOperatorWorkedQty(Conversions.ToInteger(cmbGtns.SelectedValue), Conversions.ToInteger(cmbJob.SelectedValue));
							txtQtyLeft.Text = Conversions.ToString(Conversion.Val(txtGTNQty.Text) - operatorWorkedQty);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQtyLeft.Text, "0", TextCompare: false) == 0)
				{
					btnAdd.Enabled = false;
					txtQty.Enabled = false;
				}
				else
				{
					btnAdd.Enabled = true;
					txtQty.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) & !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
			ModUtlGlobalFunctions.ShowValidationMessage("Enter quantity in numbers.");
			txtQty.Text = string.Empty;
		}
	}

	private void PrintGTNPayment()
	{
		try
		{
			if (grdOperatorPayables.RowCount <= 0)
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
			hashtable.Add("ReportPath", "\\Production\\rptGTNPaymentReport.rpt");
			hashtable.Add("@PayableId", pk_id);
			hashtable.Add("blnEnablePointInQty", intQtyRound);
			hashtable.Add("blnEnablePointInValue", intValueRound);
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
}
