using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLocationMapping : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControlMOQ")]
	private TabControl _TabControlMOQ;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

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

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("LblProduct")]
	private Label _LblProduct;

	[AccessedThroughProperty("ddShop")]
	private ComboBox _ddShop;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("optLoadAll")]
	private RadioButton _optLoadAll;

	[AccessedThroughProperty("optLoadMapped")]
	private RadioButton _optLoadMapped;

	[AccessedThroughProperty("optLoadUnmapped")]
	private RadioButton _optLoadUnmapped;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("LblDate")]
	private Label _LblDate;

	[AccessedThroughProperty("LblNo")]
	private Label _LblNo;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnDefLocation")]
	private ToolStripMenuItem _btnDefLocation;

	[AccessedThroughProperty("btnD36Report")]
	private ToolStripMenuItem _btnD36Report;

	private string shopId;

	private string RackID;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

	private DataView dvForDeleteButon;

	private LocationMapping mObj;

	private DataTable dtGridData;

	private DataTable newdt;

	private object loadedviaFile;

	internal virtual TabControl TabControlMOQ
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControlMOQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabControlMOQ_SelectedIndexChanged;
			if (_TabControlMOQ != null)
			{
				_TabControlMOQ.SelectedIndexChanged -= value2;
			}
			_TabControlMOQ = value;
			if (_TabControlMOQ != null)
			{
				_TabControlMOQ.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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
			RowLoadEventHandler value2 = grdAllRecords_FormattingRow;
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			CurrentCellChangingEventHandler value4 = grdAllRecords_CurrentCellChanging;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
				_grdAllRecords.CurrentCellChanging -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow += value2;
				_grdAllRecords.ColumnButtonClick += value3;
				_grdAllRecords.CurrentCellChanging += value4;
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
			EventHandler value2 = btnExit_Click;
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
			_btnFirst = value;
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
			_btnCancel = value;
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
			_btnPrevious = value;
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
			_btnDelete = value;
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
			_btnNext = value;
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
			EventHandler value2 = btnUpdate_Click;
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
			_btnLast = value;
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
			_btnNew = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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

	internal virtual Label LblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblProduct = value;
		}
	}

	internal virtual ComboBox ddShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddShop_SelectedIndexChanged;
			if (_ddShop != null)
			{
				_ddShop.SelectedIndexChanged -= value2;
			}
			_ddShop = value;
			if (_ddShop != null)
			{
				_ddShop.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode txtProductCode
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
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			EventHandler value2 = txtProductCode_Load;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
				_txtProductCode.Load -= value2;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
				_txtProductCode.Load += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
		}
	}

	internal virtual RadioButton optLoadAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLoadAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optLoadAll_CheckedChanged;
			if (_optLoadAll != null)
			{
				_optLoadAll.CheckedChanged -= value2;
			}
			_optLoadAll = value;
			if (_optLoadAll != null)
			{
				_optLoadAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optLoadMapped
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLoadMapped;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optLoadMapped_CheckedChanged;
			if (_optLoadMapped != null)
			{
				_optLoadMapped.CheckedChanged -= value2;
			}
			_optLoadMapped = value;
			if (_optLoadMapped != null)
			{
				_optLoadMapped.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optLoadUnmapped
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLoadUnmapped;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optLoadUnmapped_CheckedChanged;
			if (_optLoadUnmapped != null)
			{
				_optLoadUnmapped.CheckedChanged -= value2;
			}
			_optLoadUnmapped = value;
			if (_optLoadUnmapped != null)
			{
				_optLoadUnmapped.CheckedChanged += value2;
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

	internal virtual Label LblDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblDate = value;
		}
	}

	internal virtual Label LblNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblNo = value;
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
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

	internal virtual ToolStripMenuItem btnDefLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefLocation_Click;
			if (_btnDefLocation != null)
			{
				_btnDefLocation.Click -= value2;
			}
			_btnDefLocation = value;
			if (_btnDefLocation != null)
			{
				_btnDefLocation.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnD36Report
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnD36Report;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnD36Report_Click;
			if (_btnD36Report != null)
			{
				_btnD36Report.Click -= value2;
			}
			_btnD36Report = value;
			if (_btnD36Report != null)
			{
				_btnD36Report.Click += value2;
			}
		}
	}

	public string updatedLocations
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int ChangeFlag
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string DisplayUpdates
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public DataTable GetDataTable
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string GRNNumber
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string GRNDate
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int Shop_ID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int GRNFlag
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public frmLocationMapping()
	{
		base.Load += frmLocationMapping_Load;
		base.KeyDown += frmLocationMapping_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		loadedviaFile = "False";
		int gRNFlag = 0;
		GRNFlag = gRNFlag;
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
		this.components = new System.ComponentModel.Container();
		Model.ProductControl productControl = new Model.ProductControl();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmLocationMapping));
		this.TabControlMOQ = new System.Windows.Forms.TabControl();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.LblDate = new System.Windows.Forms.Label();
		this.LblNo = new System.Windows.Forms.Label();
		this.optLoadUnmapped = new System.Windows.Forms.RadioButton();
		this.optLoadMapped = new System.Windows.Forms.RadioButton();
		this.optLoadAll = new System.Windows.Forms.RadioButton();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.LblProduct = new System.Windows.Forms.Label();
		this.ddShop = new System.Windows.Forms.ComboBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnDefLocation = new System.Windows.Forms.ToolStripMenuItem();
		this.btnD36Report = new System.Windows.Forms.ToolStripMenuItem();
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
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabControlMOQ.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabControlMOQ.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControlMOQ.Controls.Add(this.TabPage2);
		this.TabControlMOQ.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControlMOQ = this.TabControlMOQ;
		System.Drawing.Point location = new System.Drawing.Point(-2, 0);
		tabControlMOQ.Location = location;
		this.TabControlMOQ.Name = "TabControlMOQ";
		this.TabControlMOQ.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControlMOQ2 = this.TabControlMOQ;
		System.Drawing.Size size = new System.Drawing.Size(1016, 545);
		tabControlMOQ2.Size = size;
		this.TabControlMOQ.TabIndex = 24;
		this.TabPage2.Controls.Add(this.GroupBox4);
		this.TabPage2.Controls.Add(this.GroupBox3);
		this.TabPage2.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPage = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage2;
		size = new System.Drawing.Size(1008, 519);
		tabPage2.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Selection Criteria";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(808, 8);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(200, 389);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 67);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(178, 360);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 2;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(11, 5);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(790, 511);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 7;
		this.GroupBox3.TabStop = false;
		this.UiCtrlReportCriteria1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(768, 472);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 1;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(814, 465);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(185, 31);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage3.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage4 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage4.Padding = padding;
		System.Windows.Forms.TabPage tabPage5 = this.TabPage1;
		size = new System.Drawing.Size(1008, 519);
		tabPage5.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Location Mapping";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 94);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 419);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(990, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 23;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 52);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(990, 367);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.chkHold);
		this.GroupBox1.Controls.Add(this.LblDate);
		this.GroupBox1.Controls.Add(this.LblNo);
		this.GroupBox1.Controls.Add(this.optLoadUnmapped);
		this.GroupBox1.Controls.Add(this.optLoadMapped);
		this.GroupBox1.Controls.Add(this.optLoadAll);
		this.GroupBox1.Controls.Add(this.btnLoadProducts);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.LblProduct);
		this.GroupBox1.Controls.Add(this.ddShop);
		this.GroupBox1.Controls.Add(this.txtProductCode);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 82);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 33;
		this.GroupBox1.TabStop = false;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button3 = this.btnHelp;
		location = new System.Drawing.Point(522, 43);
		button3.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button4 = this.btnHelp;
		size = new System.Drawing.Size(22, 23);
		button4.Size = size;
		this.btnHelp.TabIndex = 40;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHold;
		location = new System.Drawing.Point(355, 47);
		checkBox.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chkHold.TabIndex = 39;
		this.chkHold.TabStop = false;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label lblDate = this.LblDate;
		location = new System.Drawing.Point(844, 11);
		lblDate.Location = location;
		this.LblDate.Name = "LblDate";
		System.Windows.Forms.Label lblDate2 = this.LblDate;
		size = new System.Drawing.Size(140, 30);
		lblDate2.Size = size;
		this.LblDate.TabIndex = 38;
		System.Windows.Forms.Label lblNo = this.LblNo;
		location = new System.Drawing.Point(645, 14);
		lblNo.Location = location;
		this.LblNo.Name = "LblNo";
		System.Windows.Forms.Label lblNo2 = this.LblNo;
		size = new System.Drawing.Size(100, 23);
		lblNo2.Size = size;
		this.LblNo.TabIndex = 37;
		System.Windows.Forms.RadioButton radioButton = this.optLoadUnmapped;
		location = new System.Drawing.Point(844, 42);
		radioButton.Location = location;
		this.optLoadUnmapped.Name = "optLoadUnmapped";
		System.Windows.Forms.RadioButton radioButton2 = this.optLoadUnmapped;
		size = new System.Drawing.Size(89, 24);
		radioButton2.Size = size;
		this.optLoadUnmapped.TabIndex = 36;
		this.optLoadUnmapped.Text = "Un-Mapped";
		this.optLoadUnmapped.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optLoadMapped;
		location = new System.Drawing.Point(743, 42);
		radioButton3.Location = location;
		this.optLoadMapped.Name = "optLoadMapped";
		System.Windows.Forms.RadioButton radioButton4 = this.optLoadMapped;
		size = new System.Drawing.Size(95, 24);
		radioButton4.Size = size;
		this.optLoadMapped.TabIndex = 35;
		this.optLoadMapped.Text = "Mapped";
		this.optLoadMapped.UseVisualStyleBackColor = true;
		this.optLoadAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optLoadAll;
		location = new System.Drawing.Point(648, 45);
		radioButton5.Location = location;
		this.optLoadAll.Name = "optLoadAll";
		System.Windows.Forms.RadioButton radioButton6 = this.optLoadAll;
		size = new System.Drawing.Size(89, 18);
		radioButton6.Size = size;
		this.optLoadAll.TabIndex = 34;
		this.optLoadAll.TabStop = true;
		this.optLoadAll.Text = "ALL";
		this.optLoadAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLoadProducts;
		location = new System.Drawing.Point(427, 43);
		button5.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button6 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 23);
		button6.Size = size;
		this.btnLoadProducts.TabIndex = 33;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load File";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblSupplier;
		location = new System.Drawing.Point(22, 16);
		label.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label2 = this.lblSupplier;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblSupplier.TabIndex = 20;
		this.lblSupplier.Text = "Shop/Warehouse";
		System.Windows.Forms.Label lblProduct = this.LblProduct;
		location = new System.Drawing.Point(22, 45);
		lblProduct.Location = location;
		this.LblProduct.Name = "LblProduct";
		System.Windows.Forms.Label lblProduct2 = this.LblProduct;
		size = new System.Drawing.Size(90, 15);
		lblProduct2.Size = size;
		this.LblProduct.TabIndex = 21;
		this.LblProduct.Text = "Item Search";
		this.ddShop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.ddShop.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddShop;
		location = new System.Drawing.Point(127, 11);
		comboBox.Location = location;
		this.ddShop.Name = "ddShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddShop;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.ddShop.TabIndex = 17;
		this.ddShop.Tag = "IsRequired";
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = true;
		this.txtProductCode.ApplyLineItemFilter = false;
		this.txtProductCode.BarcodeType = "";
		this.txtProductCode.batchNo = "";
		this.txtProductCode.ClearAfterSelection = true;
		this.txtProductCode.CombinitionCode = "";
		this.txtProductCode.CombinitionID = 0;
		this.txtProductCode.CombinitionName = "";
		this.txtProductCode.CompleteLengthWhenEmpty = true;
		this.txtProductCode.ConFactor = 1.0;
		this.txtProductCode.CostPrice = 0.0;
		this.txtProductCode.CustomerBarCodeEnabled = true;
		this.txtProductCode.EditMask = null;
		this.txtProductCode.EnableMissedSale = false;
		this.txtProductCode.EnableProductCodeSecurity = false;
		this.txtProductCode.FilterByLineItemCombo = null;
		this.txtProductCode.HSCode = "";
		this.txtProductCode.IsLoyaltyClubItem = false;
		this.txtProductCode.IsNestedBarcode = false;
		this.txtProductCode.IsNewRecord = false;
		this.txtProductCode.IsOneLoadLineItem = false;
		this.txtProductCode.IsWeightedBarcode = false;
		this.txtProductCode.KeepFocus = true;
		this.txtProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.LastSelectedLineItem = null;
		this.txtProductCode.LineItemID = 0;
		this.txtProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtProductCode;
		location = new System.Drawing.Point(127, 46);
		obj3.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
		this.txtProductCode.NotForDiscount = false;
		this.txtProductCode.Price = 0.0;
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
		productControl.HSCode = "";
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
		productControl.NotForDiscount = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.RFIDProduct = false;
		productControl.RRP = 0.0;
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
		productControl.Tax_at_Retail_Price = false;
		productControl.Text = "";
		productControl.Unit = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProdControl = productControl;
		this.txtProductCode.ProductCode = "";
		this.txtProductCode.ProductCombinitionID = 0;
		this.txtProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductID = 0;
		this.txtProductCode.ProductItemID = 0;
		this.txtProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.Remarks = "";
		this.txtProductCode.RFIDProduct = false;
		this.txtProductCode.RFIDScanned = true;
		this.txtProductCode.RFIDWhere = false;
		this.txtProductCode.RRP = 0.0;
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtProductCode;
		size = new System.Drawing.Size(212, 20);
		obj4.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 14;
		this.txtProductCode.Tag = "IsRequired";
		this.txtProductCode.Tax_at_Retail_Price = false;
		this.txtProductCode.Unit = "";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.Panel1.AllowDrop = true;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1020, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(690, 9);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 57;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnDefLocation, this.btnD36Report });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnDefLocation.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefLocation.Name = "btnDefLocation";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnDefLocation;
		size = new System.Drawing.Size(295, 22);
		toolStripMenuItem.Size = size;
		this.btnDefLocation.Text = "Location Definition";
		this.btnD36Report.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnD36Report.Name = "btnD36Report";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnD36Report;
		size = new System.Drawing.Size(295, 22);
		toolStripMenuItem2.Size = size;
		this.btnD36Report.Text = "D-36 Inventory Report with Rack/Location";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(963, 4);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button8.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button9 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.ToolTip1.SetToolTip(this.btnExit, "Exit");
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button11.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button14.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button15 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.ToolTip1.SetToolTip(this.btnCancel, "Cancel");
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button17.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button20.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button21 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.ToolTip1.SetToolTip(this.btnDelete, "Delete");
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button23.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button24 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button26.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button27 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button27.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.ToolTip1.SetToolTip(this.btnUpdate, "Update");
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button29.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button32.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button33 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button33.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.ToolTip1.SetToolTip(this.btnSave, "Save");
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button34 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button35.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button36 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.ToolTip1.SetToolTip(this.btnNew, "New");
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControlMOQ);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.Name = "frmLocationMapping";
		this.Text = "Location Mapping";
		this.TabControlMOQ.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void ddShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.DataSource = null;
			shopId = ddShop.SelectedValue.ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddShop.SelectedValue, 0, TextCompare: false))
			{
				GetAllRecords(shopId);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns["ProductCode"].FilterEditType = FilterEditType.TextBox;
		grdAllRecords.RootTable.Columns["ProductName"].FilterEditType = FilterEditType.TextBox;
		grdAllRecords.RootTable.Columns["MappedLocations"].FilterEditType = FilterEditType.TextBox;
		grdAllRecords.RootTable.Columns["UpdatedLocations"].FilterEditType = FilterEditType.TextBox;
		grdAllRecords.RootTable.Columns["ProductItemID"].Visible = false;
		grdAllRecords.RootTable.Columns["HiddenChanges"].Visible = false;
		grdAllRecords.RootTable.Columns["ProductCode"].Width = 300;
		grdAllRecords.RootTable.Columns["ProductName"].Width = 300;
		grdAllRecords.RootTable.Columns["MappedLocations"].Width = 300;
		grdAllRecords.RootTable.Columns["UpdatedLocations"].Width = 300;
		grdAllRecords.RootTable.Columns["ProductCode"].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns["ProductName"].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns["MappedLocations"].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns["UpdatedLocations"].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns["Modify"].Selectable = true;
		grdAllRecords.RootTable.Columns["Modify"].ButtonStyle = ButtonStyle.ButtonCell;
		grdAllRecords.RootTable.Columns["Modify"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		grdAllRecords.RootTable.Columns["Modify"].ButtonText = "Modify";
		grdAllRecords.RootTable.Columns["Modify"].Visible = true;
		grdAllRecords.RootTable.Columns["Modify"].Width = 180;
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
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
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
			ddShop.DisplayMember = "Shop";
			ddShop.ValueMember = "Shop ID";
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " isreplecatedshop = False and closing_date is null ");
			ddShop.DataSource = filterDataFromDataTable;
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
		mObj = new LocationMapping();
		LocationMapping locationMapping = mObj;
		locationMapping.ShopID = shopId;
		locationMapping.EnteredBy = ModUtlVariables.gObjUserInfo.UserID.ToString();
		locationMapping = null;
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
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
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			btnSave.Enabled = true;
			btnNew.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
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
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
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

	private void frmLocationMapping_Load(object sender, EventArgs e)
	{
		try
		{
			if (GRNFlag == 1)
			{
				txtProductCode.Enabled = false;
				ddShop.Enabled = false;
				TabControlMOQ.TabPages.Remove(TabPage2);
				FillCombos();
				ddShop.SelectedValue = Shop_ID;
				dtProductHelp = GetDataTable;
				grdAllRecords.DataSource = GetDataTable;
				grdAllRecords.RetrieveStructure();
				LblNo.Text = "GRN/STR No:  " + GRNNumber;
				LblDate.Text = "Date:  " + GRNDate;
				ApplyGridSettings();
			}
			else
			{
				lstShopInfo.ConfigureControl();
				DataTable objDataTable = (DataTable)lstShopInfo.ListItem.DataSource;
				UiCtrlReportCriteria1.ConfigureControl();
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "isreplecatedshop=" + Conversions.ToString(Value: false) + "");
					lstShopInfo.ListItem.DataSource = filterDataFromDataTable.ToTable();
					lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
					FillCombos();
				}
				else
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " closing_date is null ");
					lstShopInfo.ListItem.DataSource = filterDataFromDataTable.ToTable();
					lstShopInfo.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
					shopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString();
					ddShop.Text = lstShopInfo.SelectedItems;
					ddShop.Enabled = false;
				}
			}
			ReSetControls();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue.ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkHold.Checked = true;
			}
			else
			{
				chkHold.Checked = false;
			}
			if (TabControlMOQ.SelectedTab == TabPage2)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmLocationMapping_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetProductHelp()
	{
		checked
		{
			try
			{
				grdAllRecords.UpdateData();
				dtProductHelp = (DataTable)grdAllRecords.DataSource;
				if (dtProductHelp == null)
				{
					dtProductHelp = new DataTable();
				}
				if (dtProductHelp.Columns.Count <= 0)
				{
					DataColumn column = new DataColumn("ProductItemID", typeof(string));
					dtProductHelp.Columns.Add(column);
					DataColumn column2 = new DataColumn("ProductCode", typeof(string));
					dtProductHelp.Columns.Add(column2);
					DataColumn column3 = new DataColumn("ProductName", typeof(string));
					dtProductHelp.Columns.Add(column3);
					DataColumn column4 = new DataColumn("MappedLocations", typeof(string));
					dtProductHelp.Columns.Add(column4);
					DataColumn column5 = new DataColumn("UpdatedLocations", typeof(string));
					dtProductHelp.Columns.Add(column5);
					DataColumn column6 = new DataColumn("Modify", typeof(string));
					dtProductHelp.Columns.Add(column6);
					DataColumn column7 = new DataColumn("HiddenChanges", typeof(string));
					dtProductHelp.Columns.Add(column7);
				}
				DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(txtProductCode.ProductItemID) + "");
				int count = dtProductHelp.Rows.Count;
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductisAlreadyLoaded"));
					return;
				}
				DataRow dataRow = dtProductHelp.NewRow();
				dataRow["ProductName"] = txtProductCode.ProductName;
				dataRow["ProductItemID"] = txtProductCode.ProductItemID;
				dataRow["ProductCode"] = txtProductCode.ProductCode;
				DataTable dataTable = new LocationMappingDal().ReturnDataRow("Select isnull(tblRackAllocation.Rack_id,'') As LocationID,tblDefRacks.Rack_name  from tblRackAllocation INNER JOIN tblDefRacks ON tblDefRacks.Rack_id = tblRackAllocation.Rack_id where tblRackAllocation.ShopID = " + shopId + " and tblRackAllocation.ProductItemID = " + Conversions.ToString(txtProductCode.ProductItemID) + "");
				if (dataTable != null)
				{
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					string text = default(string);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (num2 == dataTable.Rows.Count - 1)
						{
							text += dataTable.Rows[num2]["Rack_name"].ToString();
						}
						else
						{
							text += dataTable.Rows[num2]["Rack_name"].ToString();
							text += ",";
						}
						num2++;
					}
					dataRow["MappedLocations"] = text;
				}
				else
				{
					dataRow["MappedLocations"] = "";
				}
				dtProductHelp.Rows.InsertAt(dataRow, 0);
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dtProductHelp;
				grdAllRecords.RetrieveStructure();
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

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (optLoadMapped.Checked)
			{
				optLoadAll.Checked = true;
				optLoadAll_CheckedChanged(null, null);
			}
			else if (optLoadUnmapped.Checked)
			{
				optLoadAll.Checked = true;
				optLoadAll_CheckedChanged(null, null);
			}
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ddShop.SelectedValue, 0, TextCompare: false), (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
			}
			else
			{
				GetProductHelp();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		int num = Conversions.ToInteger(grdAllRecords.GetRow().Cells["ProductItemID"].Value);
		string itemName = Conversions.ToString(grdAllRecords.GetRow().Cells["ProductName"].Value);
		string productCode = Conversions.ToString(grdAllRecords.GetRow().Cells["ProductCode"].Value);
		frmLocationMappingPopup frmLocationMappingPopup2 = new frmLocationMappingPopup();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmLocationMappingPopup2, frmLocationMappingPopup2.Name);
		frmLocationMappingPopup2.ShowInTaskbar = false;
		frmLocationMappingPopup2.ShopID = shopId;
		frmLocationMappingPopup2.ItemName = itemName;
		frmLocationMappingPopup2.ProductCode = productCode;
		RackID = grdAllRecords.GetRow().Cells["HiddenChanges"].Value.ToString();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(RackID, "D", TextCompare: false) == 0)
		{
			RackID = "0";
		}
		frmLocationMappingPopup2.RackID = RackID;
		frmLocationMappingPopup2.ProductID = Conversions.ToString(grdAllRecords.GetRow().Cells["ProductItemID"].Value);
		frmLocationMappingPopup2.ShowDialog();
		if (ChangeFlag == 0)
		{
			return;
		}
		DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(num) + "");
		if (array.Length > 0)
		{
			array[0]["HiddenChanges"] = updatedLocations;
			array[0]["UpdatedLocations"] = DisplayUpdates;
			if (optLoadMapped.Checked)
			{
				optLoadMapped_CheckedChanged(null, null);
			}
			else if (optLoadAll.Checked)
			{
				optLoadAll_CheckedChanged(null, null);
			}
			else if (optLoadUnmapped.Checked)
			{
				optLoadUnmapped_CheckedChanged(null, null);
			}
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount > 0)
		{
			FillModel();
			string commandText = "select IsReplecatedShop from tblDefShops where shop_id = " + shopId + "";
			object left = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(loadedviaFile, "True", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, 1, TextCompare: false))))
			{
				DataTable racks = new LocationMappingDal().GetRacks(shopId);
				IEnumerable<string> enumerable = (from row in dtProductHelp.AsEnumerable()
					select row.Field<string>(4) into item
					where !string.IsNullOrWhiteSpace(item)
					select item).Distinct();
				object obj = enumerable.ToList();
				IEnumerable<string> second = from row in racks.AsEnumerable()
					select row.Field<string>("rack_name");
				List<string> list = enumerable.Except(second).ToList();
				if (list.Count != 0)
				{
					string message = "Following racks are not defined for this store. Kindly define them at 'Head office' then try:" + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, list);
					ModUtlGlobalFunctions.ShowInformationMessage(message);
					return;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(loadedviaFile, "True", TextCompare: false))
			{
				bool flag = new LocationMappingDal().SaveNewLocation(newdt, mObj);
			}
			loadedviaFile = "False";
			if (!dtProductHelp.Columns.Contains("MappedLocations"))
			{
				return;
			}
			DataRow[] datarow = dtProductHelp.Select("NOT HiddenChanges='' And HiddenChanges IS NOT NULL");
			if (new LocationMappingDal().Save(datarow, mObj))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				if (GRNFlag == 1)
				{
					Close();
					return;
				}
				dtProductHelp = null;
				grdAllRecords.DataSource = dtProductHelp;
				TabControlMOQ.SelectedTab = TabPage2;
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecodNotSaved"));
			}
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyGrid"));
		}
	}

	private void txtProductCode_Load(object sender, EventArgs e)
	{
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (UiCtrlReportCriteria1.lstLineItems.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				UiCtrlReportCriteria1.lstLineItems.Focus();
				return;
			}
			if (lstShopInfo.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShopInfo.Focus();
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			Application.DoEvents();
			string whereString = UiCtrlReportCriteria1.WhereString;
			dtProductHelp = null;
			dtProductHelp = new LocationMappingDal().CriteriaBasedData(lstShopInfo.SelectedIDs, whereString);
			ddShop.SelectedValue = lstShopInfo.SelectedIDs;
			ddShop.Enabled = false;
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			TabControlMOQ.SelectedTab = TabPage1;
			optLoadAll.Checked = true;
			ApplyGridSettings();
			ModUtlGlobalFunctions.EndProgressBar();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optLoadAll_CheckedChanged(object sender, EventArgs e)
	{
		if (optLoadAll.Checked)
		{
			grdAllRecords.DataSource = dtProductHelp;
		}
	}

	private void optLoadMapped_CheckedChanged(object sender, EventArgs e)
	{
		if (dtProductHelp != null && dtProductHelp.Columns.Contains("MappedLocations") && optLoadMapped.Checked)
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtProductHelp, "MappedLocations <> ''");
			grdAllRecords.DataSource = filterDataFromDataTable.ToTable();
		}
	}

	private void optLoadUnmapped_CheckedChanged(object sender, EventArgs e)
	{
		if (dtProductHelp != null && dtProductHelp.Columns.Contains("MappedLocations") && optLoadUnmapped.Checked)
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtProductHelp, "MappedLocations IS NULL OR MappedLocations=''");
			grdAllRecords.DataSource = filterDataFromDataTable.ToTable();
		}
	}

	private void TabControlMOQ_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabControlMOQ.SelectedTab == TabPage2)
		{
			btnSave.Enabled = false;
		}
		else
		{
			btnSave.Enabled = true;
		}
	}

	private void grdAllRecords_CurrentCellChanging(object sender, CurrentCellChangingEventArgs e)
	{
	}

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHold.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		if (Conversions.ToDouble(shopId) == 0.0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select text file.");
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
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				dataTable.Columns[0].ColumnName = "ProductCode";
				dataTable.Columns[1].ColumnName = "UpdatedLocations";
				newdt = dataTable;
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
					DataRow dataRow = dataTable.Rows[num2];
					dataRow[0] = dataRow[0].ToString().Replace("\r", "").Replace("\n", "");
					num2++;
				}
				dataTable = dataTable.DefaultView.ToTable(true, "ProductCode");
				string text = null;
				DataTable dataTable2 = new LocationMappingDal().CriteriaBasedData(shopId, "1=1");
				dtGridData = dataTable2.Clone();
				object obj = 0;
				foreach (DataRow row in dataTable.Rows)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[ProductCode]='" + row[0].ToString().Trim() + "'");
					object filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(newdt, "[ProductCode]='" + row[0].ToString().Trim() + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						DataTable dataTable3 = filterDataFromDataTable.ToTable();
						DataRow dataRow3 = dataTable3.Rows[0];
						DataTable dataTable4 = (DataTable)NewLateBinding.LateGet(filterDataFromDataTable2, null, "Table", new object[0], null, null, null);
						object objectValue = RuntimeHelpers.GetObjectValue(dataTable4.Rows[Conversions.ToInteger(obj)][1]);
						obj = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(obj, 1);
						dtGridData.ImportRow(dataTable3.Rows[0]);
						dtGridData.Rows[dtGridData.Rows.Count - 1]["UpdatedLocations"] = RuntimeHelpers.GetObjectValue(objectValue);
					}
					else
					{
						newdt.Rows.RemoveAt(Conversions.ToInteger(obj));
					}
				}
				if (optLoadMapped.Checked)
				{
					optLoadAll.Checked = true;
					optLoadAll_CheckedChanged(null, null);
				}
				else if (optLoadUnmapped.Checked)
				{
					optLoadAll.Checked = true;
					optLoadAll_CheckedChanged(null, null);
				}
				dtProductHelp = dtGridData;
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dtProductHelp;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				loadedviaFile = "True";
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

	public DataSet ReadTextFile(string FileName, bool IsHeaderRequired = false)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FileName, "", TextCompare: false) == 0) | FileName.Contains("*"))
		{
			throw new Exception("Incorrect File Name");
		}
		StreamReader streamReader = new StreamReader(FileName);
		checked
		{
			try
			{
				bool flag = false;
				DataSet dataSet = new DataSet();
				string[] array = streamReader.ReadLine().Split(',');
				if (array.Length == 1)
				{
					array = (string[])Utils.CopyArray(array, new string[2]);
					array[1] = "";
				}
				dataSet.Tables.Add("MyDataTable");
				string[] array2 = array;
				foreach (string text in array2)
				{
					flag = false;
					string text2 = "";
					int num = 0;
					while (!flag)
					{
						string text3 = text + text2;
						text3 = text3.Replace("*", "");
						text3 = text3.Replace("'", "");
						text3 = text3.Replace("&", "");
						if (!dataSet.Tables["MyDataTable"].Columns.Contains(text3))
						{
							dataSet.Tables["MyDataTable"].Columns.Add(text3);
							flag = true;
						}
						else
						{
							num++;
							text2 = "_" + num;
						}
					}
				}
				if (!IsHeaderRequired)
				{
					dataSet.Tables["MyDataTable"].Rows.Add(array);
				}
				string text4 = streamReader.ReadToEnd();
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, " ", TextCompare: false) != 0))
				{
					string[] array3 = text4.Split('\r');
					int num2 = 1;
					string[] array4 = array3;
					foreach (string text5 in array4)
					{
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "\n", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "", TextCompare: false) == 0)))
						{
							num2++;
							string[] array5 = text5.Split(',');
							if (array5.Length == 1)
							{
								array5 = (string[])Utils.CopyArray(array5, new string[2]);
								array5[1] = "";
							}
							if (array5.Length != array.Length)
							{
								throw new Exception("Number of Data Columns are not equal to the number of Header Columns\r\nLine Number: " + num2);
							}
							dataSet.Tables["MyDataTable"].Rows.Add(array5);
						}
					}
				}
				return dataSet;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				streamReader.Close();
			}
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgLocationProductLoader"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void btnDefLocation_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefLocation);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnD36Report_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmInventoryMappingReport);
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
