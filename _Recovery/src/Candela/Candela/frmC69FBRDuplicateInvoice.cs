using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmC69FBRDuplicateInvoice : Form, IGeneral, IReportsInterface
{
	private enum EnumGrid
	{
		POSID,
		FBRInvNo,
		USIN,
		DateTime,
		SaleValue,
		Quantity,
		TaxCharged,
		FurtherTax,
		Discount,
		TotalBalance,
		InvoiceType
	}

	private enum EnumGridEX
	{
		shop_code,
		POSID,
		Ccount,
		IMSINVCount,
		CTaxAmount,
		IMSTaxAmount,
		CTotalSales,
		IMSTotalSales
	}

	private enum EnumGridEX2
	{
		POSID,
		InvNo,
		FBRInvNo,
		DateTime,
		CSaleAmt,
		IMSSaleAmt,
		CTaxAmount,
		IMSTaxAmount
	}

	private enum EnumGridEXD
	{
		POSID,
		InvNo,
		FBRInvNo,
		DateTime,
		IMSSaleAmt,
		IMSTaxAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabC69FBRDuplicateInvoice")]
	private TabControl _TabC69FBRDuplicateInvoice;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grpStep1")]
	private GroupBox _grpStep1;

	[AccessedThroughProperty("chkStep1")]
	private CheckBox _chkStep1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("grpStep2")]
	private GroupBox _grpStep2;

	[AccessedThroughProperty("chkStep2")]
	private CheckBox _chkStep2;

	[AccessedThroughProperty("btnValidatefromCandela")]
	private Button _btnValidatefromCandela;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("lblStep1")]
	private Label _lblStep1;

	[AccessedThroughProperty("lblStep2")]
	private Label _lblStep2;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grpStep3")]
	private GroupBox _grpStep3;

	[AccessedThroughProperty("lblStep3")]
	private Label _lblStep3;

	[AccessedThroughProperty("chkStep3")]
	private CheckBox _chkStep3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("ddlSearch")]
	private ComboBox _ddlSearch;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GridEX2")]
	private GridEX _GridEX2;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("chkIgnoreDuplicates")]
	private CheckBox _chkIgnoreDuplicates;

	[AccessedThroughProperty("btnExport")]
	private Button _btnExport;

	[AccessedThroughProperty("GridEX3")]
	private GridEX _GridEX3;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblOffline")]
	private Label _lblOffline;

	private NameValueCollection mobjControlList;

	private DataTable myData;

	private DataTable dtFiltered;

	private bool isOfflineTill;

	private string ExcludeOfflineTillInvoices;

	private string IncludeOfflineTillInvoices;

	internal virtual TabControl TabC69FBRDuplicateInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabC69FBRDuplicateInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabC69FBRDuplicateInvoice = value;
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
			_btnUpdate = value;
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
			_btnSave = value;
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
			_grdAllRecords = value;
		}
	}

	internal virtual GroupBox grpStep1
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStep1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStep1 = value;
		}
	}

	internal virtual CheckBox chkStep1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStep1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkStep1_CheckedChanged;
			if (_chkStep1 != null)
			{
				_chkStep1.CheckedChanged -= value2;
			}
			_chkStep1 = value;
			if (_chkStep1 != null)
			{
				_chkStep1.CheckedChanged += value2;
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

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpStep2
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStep2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStep2 = value;
		}
	}

	internal virtual CheckBox chkStep2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStep2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkStep1_CheckedChanged;
			if (_chkStep2 != null)
			{
				_chkStep2.CheckedChanged -= value2;
			}
			_chkStep2 = value;
			if (_chkStep2 != null)
			{
				_chkStep2.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnValidatefromCandela
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnValidatefromCandela;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnValidatefromCandela_Click;
			if (_btnValidatefromCandela != null)
			{
				_btnValidatefromCandela.Click -= value2;
			}
			_btnValidatefromCandela = value;
			if (_btnValidatefromCandela != null)
			{
				_btnValidatefromCandela.Click += value2;
			}
		}
	}

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual Label lblStep1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStep1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStep1 = value;
		}
	}

	internal virtual Label lblStep2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStep2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStep2 = value;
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

	internal virtual GroupBox grpStep3
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStep3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStep3 = value;
		}
	}

	internal virtual Label lblStep3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStep3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStep3 = value;
		}
	}

	internal virtual CheckBox chkStep3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStep3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkStep3_CheckedChanged;
			if (_chkStep3 != null)
			{
				_chkStep3.CheckedChanged -= value2;
			}
			_chkStep3 = value;
			if (_chkStep3 != null)
			{
				_chkStep3.CheckedChanged += value2;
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

	internal virtual ComboBox ddlSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSearch_SelectedIndexChanged;
			if (_ddlSearch != null)
			{
				_ddlSearch.SelectedIndexChanged -= value2;
			}
			_ddlSearch = value;
			if (_ddlSearch != null)
			{
				_ddlSearch.SelectedIndexChanged += value2;
			}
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

	internal virtual GridEX GridEX2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX2 = value;
		}
	}

	internal virtual GroupBox grpDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateRange = value;
		}
	}

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual CheckBox chkIgnoreDuplicates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIgnoreDuplicates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIgnoreDuplicates = value;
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

	internal virtual GridEX GridEX3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX3 = value;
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

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop = value;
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

	internal virtual ComboBox cboPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPOS_SelectedIndexChanged;
			if (_cboPOS != null)
			{
				_cboPOS.SelectedIndexChanged -= value2;
			}
			_cboPOS = value;
			if (_cboPOS != null)
			{
				_cboPOS.SelectedIndexChanged += value2;
			}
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

	internal virtual Label lblOffline
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOffline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOffline = value;
		}
	}

	public frmC69FBRDuplicateInvoice()
	{
		base.LocationChanged += frmC69FBRDuplicateInvoice_LocationChanged;
		base.KeyDown += frmC69FBRDuplicateInvoice_KeyDown;
		base.Load += frmC69FBRDuplicateInvoice_Load;
		__ENCAddToList(this);
		myData = new DataTable();
		isOfflineTill = false;
		ExcludeOfflineTillInvoices = "  and isnull(OfflineTillSaleID,0) = 0 ";
		IncludeOfflineTillInvoices = "  and isnull(OfflineTillSaleID,0) <> 0 ";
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
		this.TabC69FBRDuplicateInvoice = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GridEX3 = new Janus.Windows.GridEX.GridEX();
		this.GridEX2 = new Janus.Windows.GridEX.GridEX();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpStep3 = new System.Windows.Forms.GroupBox();
		this.btnExport = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.ddlSearch = new System.Windows.Forms.ComboBox();
		this.lblStep3 = new System.Windows.Forms.Label();
		this.chkStep3 = new System.Windows.Forms.CheckBox();
		this.grpStep2 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.chkIgnoreDuplicates = new System.Windows.Forms.CheckBox();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblStep2 = new System.Windows.Forms.Label();
		this.btnValidatefromCandela = new System.Windows.Forms.Button();
		this.chkStep2 = new System.Windows.Forms.CheckBox();
		this.grpStep1 = new System.Windows.Forms.GroupBox();
		this.lblStep1 = new System.Windows.Forms.Label();
		this.chkStep1 = new System.Windows.Forms.CheckBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.lblOffline = new System.Windows.Forms.Label();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabC69FBRDuplicateInvoice.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpStep3.SuspendLayout();
		this.grpStep2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.grpStep1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabC69FBRDuplicateInvoice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabC69FBRDuplicateInvoice.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabC69FBRDuplicateInvoice = this.TabC69FBRDuplicateInvoice;
		System.Drawing.Point location = new System.Drawing.Point(5, 4);
		tabC69FBRDuplicateInvoice.Location = location;
		this.TabC69FBRDuplicateInvoice.Name = "TabC69FBRDuplicateInvoice";
		this.TabC69FBRDuplicateInvoice.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabC69FBRDuplicateInvoice2 = this.TabC69FBRDuplicateInvoice;
		System.Drawing.Size size = new System.Drawing.Size(956, 639);
		tabC69FBRDuplicateInvoice2.Size = size;
		this.TabC69FBRDuplicateInvoice.TabIndex = 24;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(948, 613);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "C-69 FBR Audit invoices";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.GridEX3);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox2.Controls.Add(this.GridEX2);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.GridEX1);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 173);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(942, 434);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.GridEX3.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX3.ColumnAutoResize = true;
		this.GridEX3.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX3.EmptyRows = true;
		this.GridEX3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX3.GroupByBoxVisible = false;
		this.GridEX3.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX3;
		location = new System.Drawing.Point(6, 54);
		gridEX.Location = location;
		this.GridEX3.Name = "GridEX3";
		this.GridEX3.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX3;
		size = new System.Drawing.Size(930, 375);
		gridEX2.Size = size;
		this.GridEX3.TabIndex = 29;
		this.GridEX3.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX3.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX2.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX2.ColumnAutoResize = true;
		this.GridEX2.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX2.EmptyRows = true;
		this.GridEX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX2.GroupByBoxVisible = false;
		this.GridEX2.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX2;
		location = new System.Drawing.Point(6, 54);
		gridEX3.Location = location;
		this.GridEX2.Name = "GridEX2";
		this.GridEX2.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX2;
		size = new System.Drawing.Size(930, 375);
		gridEX4.Size = size;
		this.GridEX2.TabIndex = 27;
		this.GridEX2.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX2.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.ColumnAutoResize = true;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX1;
		location = new System.Drawing.Point(6, 54);
		gridEX5.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX1;
		size = new System.Drawing.Size(930, 375);
		gridEX6.Size = size;
		this.GridEX1.TabIndex = 24;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX7.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdAllRecords;
		size = new System.Drawing.Size(930, 375);
		gridEX8.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.grpStep3);
		this.GroupBox1.Controls.Add(this.grpStep2);
		this.GroupBox1.Controls.Add(this.grpStep1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(942, 161);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 33;
		this.GroupBox1.TabStop = false;
		this.grpStep3.Controls.Add(this.btnExport);
		this.grpStep3.Controls.Add(this.btnSearch);
		this.grpStep3.Controls.Add(this.ddlSearch);
		this.grpStep3.Controls.Add(this.lblStep3);
		this.grpStep3.Controls.Add(this.chkStep3);
		this.grpStep3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.grpStep3;
		location = new System.Drawing.Point(681, 8);
		groupBox5.Location = location;
		this.grpStep3.Name = "grpStep3";
		System.Windows.Forms.GroupBox groupBox6 = this.grpStep3;
		size = new System.Drawing.Size(255, 121);
		groupBox6.Size = size;
		this.grpStep3.TabIndex = 43;
		this.grpStep3.TabStop = false;
		this.grpStep3.Text = "         ";
		this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnExport;
		location = new System.Drawing.Point(158, 70);
		button.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button2 = this.btnExport;
		size = new System.Drawing.Size(89, 24);
		button2.Size = size;
		this.btnExport.TabIndex = 45;
		this.btnExport.Tag = "HideText";
		this.btnExport.Text = "Export";
		this.btnExport.UseVisualStyleBackColor = true;
		this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSearch;
		location = new System.Drawing.Point(158, 28);
		button3.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button4 = this.btnSearch;
		size = new System.Drawing.Size(89, 34);
		button4.Size = size;
		this.btnSearch.TabIndex = 44;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.ddlSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSearch.FormattingEnabled = true;
		this.ddlSearch.Items.AddRange(new object[5] { "---Select---", "Mismatch Invoices", "Duplicate invoices in IMS", "Missing invoices in Candela", "Missing invoices in IMS" });
		System.Windows.Forms.ComboBox comboBox = this.ddlSearch;
		location = new System.Drawing.Point(7, 36);
		comboBox.Location = location;
		this.ddlSearch.Name = "ddlSearch";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlSearch;
		size = new System.Drawing.Size(145, 21);
		comboBox2.Size = size;
		this.ddlSearch.TabIndex = 26;
		this.ddlSearch.Tag = "IsRequired";
		this.lblStep3.AutoSize = true;
		System.Windows.Forms.Label label = this.lblStep3;
		location = new System.Drawing.Point(4, 1);
		label.Location = location;
		this.lblStep3.Name = "lblStep3";
		System.Windows.Forms.Label label2 = this.lblStep3;
		size = new System.Drawing.Size(44, 13);
		label2.Size = size;
		this.lblStep3.TabIndex = 43;
		this.lblStep3.Text = "Step 3";
		this.chkStep3.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkStep3;
		location = new System.Drawing.Point(53, 0);
		checkBox.Location = location;
		this.chkStep3.Name = "chkStep3";
		System.Windows.Forms.CheckBox checkBox2 = this.chkStep3;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkStep3.TabIndex = 37;
		this.chkStep3.UseVisualStyleBackColor = true;
		this.grpStep2.Controls.Add(this.GroupBox4);
		this.grpStep2.Controls.Add(this.GroupBox3);
		this.grpStep2.Controls.Add(this.chkIgnoreDuplicates);
		this.grpStep2.Controls.Add(this.grpDateRange);
		this.grpStep2.Controls.Add(this.lblStep2);
		this.grpStep2.Controls.Add(this.btnValidatefromCandela);
		this.grpStep2.Controls.Add(this.chkStep2);
		this.grpStep2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.grpStep2;
		location = new System.Drawing.Point(213, 9);
		groupBox7.Location = location;
		this.grpStep2.Name = "grpStep2";
		System.Windows.Forms.GroupBox groupBox8 = this.grpStep2;
		size = new System.Drawing.Size(436, 146);
		groupBox8.Size = size;
		this.grpStep2.TabIndex = 42;
		this.grpStep2.TabStop = false;
		this.grpStep2.Text = "         ";
		this.GroupBox4.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(8, 69);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(124, 49);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 50;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "POS";
		this.cboPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboPOS;
		location = new System.Drawing.Point(3, 16);
		comboBox3.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox4 = this.cboPOS;
		size = new System.Drawing.Size(112, 21);
		comboBox4.Size = size;
		this.cboPOS.TabIndex = 48;
		this.cboPOS.Tag = "IsRequired";
		this.GroupBox3.Controls.Add(this.cboShop);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(138, 69);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(132, 49);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 49;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Shop";
		this.cboShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboShop;
		location = new System.Drawing.Point(10, 16);
		comboBox5.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cboShop;
		size = new System.Drawing.Size(112, 21);
		comboBox6.Size = size;
		this.cboShop.TabIndex = 48;
		this.cboShop.Tag = "IsRequired";
		this.chkIgnoreDuplicates.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkIgnoreDuplicates;
		location = new System.Drawing.Point(8, 124);
		checkBox3.Location = location;
		this.chkIgnoreDuplicates.Name = "chkIgnoreDuplicates";
		System.Windows.Forms.CheckBox checkBox4 = this.chkIgnoreDuplicates;
		size = new System.Drawing.Size(211, 17);
		checkBox4.Size = size;
		this.chkIgnoreDuplicates.TabIndex = 46;
		this.chkIgnoreDuplicates.Text = "Ignore Duplicate invoices in IMS";
		this.chkIgnoreDuplicates.UseVisualStyleBackColor = true;
		this.grpDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpDateRange.Controls.Add(this.dtpToDate);
		this.grpDateRange.Controls.Add(this.Label1);
		this.grpDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox13 = this.grpDateRange;
		location = new System.Drawing.Point(8, 20);
		groupBox13.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox14 = this.grpDateRange;
		size = new System.Drawing.Size(262, 45);
		groupBox14.Size = size;
		this.grpDateRange.TabIndex = 45;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(140, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(121, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(14, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(3, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.lblStep2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblStep2;
		location = new System.Drawing.Point(5, 0);
		label5.Location = location;
		this.lblStep2.Name = "lblStep2";
		System.Windows.Forms.Label label6 = this.lblStep2;
		size = new System.Drawing.Size(44, 13);
		label6.Size = size;
		this.lblStep2.TabIndex = 44;
		this.lblStep2.Text = "Step 2";
		this.btnValidatefromCandela.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnValidatefromCandela;
		location = new System.Drawing.Point(276, 84);
		button5.Location = location;
		this.btnValidatefromCandela.Name = "btnValidatefromCandela";
		System.Windows.Forms.Button button6 = this.btnValidatefromCandela;
		size = new System.Drawing.Size(135, 34);
		button6.Size = size;
		this.btnValidatefromCandela.TabIndex = 41;
		this.btnValidatefromCandela.Tag = "HideText";
		this.btnValidatefromCandela.Text = "Validate from Candela";
		this.btnValidatefromCandela.UseVisualStyleBackColor = true;
		this.chkStep2.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkStep2;
		location = new System.Drawing.Point(53, 0);
		checkBox5.Location = location;
		this.chkStep2.Name = "chkStep2";
		System.Windows.Forms.CheckBox checkBox6 = this.chkStep2;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkStep2.TabIndex = 37;
		this.chkStep2.UseVisualStyleBackColor = true;
		this.grpStep1.Controls.Add(this.lblStep1);
		this.grpStep1.Controls.Add(this.chkStep1);
		this.grpStep1.Controls.Add(this.btnHelp);
		this.grpStep1.Controls.Add(this.btnLoadFile);
		this.grpStep1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox15 = this.grpStep1;
		location = new System.Drawing.Point(17, 9);
		groupBox15.Location = location;
		this.grpStep1.Name = "grpStep1";
		System.Windows.Forms.GroupBox groupBox16 = this.grpStep1;
		size = new System.Drawing.Size(168, 120);
		groupBox16.Size = size;
		this.grpStep1.TabIndex = 41;
		this.grpStep1.TabStop = false;
		this.grpStep1.Text = "         ";
		this.lblStep1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblStep1;
		location = new System.Drawing.Point(4, 1);
		label7.Location = location;
		this.lblStep1.Name = "lblStep1";
		System.Windows.Forms.Label label8 = this.lblStep1;
		size = new System.Drawing.Size(44, 13);
		label8.Size = size;
		this.lblStep1.TabIndex = 43;
		this.lblStep1.Text = "Step 1";
		this.chkStep1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkStep1;
		location = new System.Drawing.Point(53, 0);
		checkBox7.Location = location;
		this.chkStep1.Name = "chkStep1";
		System.Windows.Forms.CheckBox checkBox8 = this.chkStep1;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkStep1.TabIndex = 37;
		this.chkStep1.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button7 = this.btnHelp;
		location = new System.Drawing.Point(115, 37);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button8.Size = size;
		this.btnHelp.TabIndex = 36;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.btnLoadFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.btnLoadFile;
		location = new System.Drawing.Point(20, 31);
		button9.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button10 = this.btnLoadFile;
		size = new System.Drawing.Size(89, 34);
		button10.Size = size;
		this.btnLoadFile.TabIndex = 35;
		this.btnLoadFile.Tag = "HideText";
		this.btnLoadFile.Text = " Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel1.AllowDrop = true;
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
		location = new System.Drawing.Point(0, 646);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(962, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(905, 4);
		button11.Location = location;
		System.Windows.Forms.Button button12 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button12.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button13 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button14 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button14.Location = location;
		System.Windows.Forms.Button button15 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button15.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button16 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button17.Location = location;
		System.Windows.Forms.Button button18 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button18.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button19 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button20 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button20.Location = location;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button21.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button23.Location = location;
		System.Windows.Forms.Button button24 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button24.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button25 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button25.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button26 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button26.Location = location;
		System.Windows.Forms.Button button27 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button27.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button28 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button29.Location = location;
		System.Windows.Forms.Button button30 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button30.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button31 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button31.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button32 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button32.Location = location;
		System.Windows.Forms.Button button33 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button33.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button34 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button35 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button35.Location = location;
		System.Windows.Forms.Button button36 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button36.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button37 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button37.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button38 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button38.Location = location;
		System.Windows.Forms.Button button39 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button39.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button40 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.lblOffline.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblOffline.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblOffline.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label9 = this.lblOffline;
		location = new System.Drawing.Point(226, 8);
		label9.Location = location;
		this.lblOffline.Name = "lblOffline";
		System.Windows.Forms.Label label10 = this.lblOffline;
		size = new System.Drawing.Size(349, 13);
		label10.Size = size;
		this.lblOffline.TabIndex = 35;
		this.lblOffline.Text = "Offline till exist in this System so Generate Report POS Wise";
		this.lblOffline.Visible = false;
		this.UiCtrlGridBar4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(6, 21);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.GridEX3;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(930, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar4.TabIndex = 28;
		this.UiCtrlGridBar4.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 21);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.GridEX2;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(930, 27);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 26;
		this.UiCtrlGridBar3.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 20);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(930, 27);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar2.TabIndex = 25;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(930, 27);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar1.TabIndex = 23;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(962, 701);
		this.ClientSize = size;
		this.Controls.Add(this.lblOffline);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabC69FBRDuplicateInvoice);
		this.KeyPreview = true;
		this.Name = "frmC69FBRDuplicateInvoice";
		this.Text = "C-69 FBR Audit invoices";
		this.TabC69FBRDuplicateInvoice.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpStep3.ResumeLayout(false);
		this.grpStep3.PerformLayout();
		this.grpStep2.ResumeLayout(false);
		this.grpStep2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
		this.grpStep1.ResumeLayout(false);
		this.grpStep1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			dataTable.AsEnumerable().ElementAtOrDefault(0)["Shop Code"] = "---Select---";
			cboShop.DisplayMember = "Shop Code";
			cboShop.ValueMember = "Shop ID";
			cboShop.DataSource = dataTable;
			DataView dataView = new DataView(myData);
			DataTable dataTable2 = dataView.ToTable(true, "POS_ID");
			DataTable dataTable3 = dataTable2.Clone();
			dataTable3.Columns[0].DataType = typeof(string);
			dataTable3.Rows.Add("---Select---");
			foreach (DataRow row in dataTable2.Rows)
			{
				dataTable3.ImportRow(row);
			}
			cboPOS.DisplayMember = "POS_ID";
			cboPOS.ValueMember = "POS_ID";
			cboPOS.DataSource = dataTable3;
			cboPOS.SelectedValue = "---Select---";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (chkStep1.Checked | (lblStep1.ForeColor == Color.Green))
			{
				grdAllRecords.RootTable.Columns[1].Caption = "FBR Invoice No.";
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				return;
			}
			if (chkStep2.Checked | (lblStep2.ForeColor == Color.Green))
			{
				GridEX1.RootTable.Columns[0].Caption = "Shop Code";
				GridEX1.RootTable.Columns[4].Caption = "Candela Tax Amount";
				GridEX1.RootTable.Columns[3].Caption = "IMS Invoice Count";
				GridEX1.RootTable.Columns[2].Caption = "Candela Invoice Count";
				GridEX1.RootTable.Columns[5].Caption = "IMS Tax Amount";
				GridEX1.RootTable.Columns[6].Caption = "Candela Total Sales";
				GridEX1.RootTable.Columns[7].Caption = "IMS Total Sales";
				GridEX1.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[1].FormatString = "";
				GridEX1.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEX1.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				GridEX1.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				GridEX1.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				return;
			}
			if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(ddlSearch.SelectedItem, "Duplicate invoices in IMS", TextCompare: false), Operators.CompareObjectEqual(ddlSearch.SelectedItem, "Missing invoices in Candela", TextCompare: false))))
			{
				GridEX2.RootTable.Columns[0].Caption = "POSID";
				GridEX2.RootTable.Columns[1].Caption = "Invoice No";
				GridEX2.RootTable.Columns[2].Caption = "FBR Inv #";
				GridEX2.RootTable.Columns[3].Caption = "Date-Time";
				GridEX2.RootTable.Columns[4].Caption = "Sale Amt (IMS)";
				GridEX2.RootTable.Columns[5].Caption = "Tax (IMS)";
				GridEX2.RootTable.Columns[1].Caption = "Invoice No";
				GridEX2.RootTable.Columns[0].FormatString = "";
				GridEX2.RootTable.Columns[1].FormatString = "";
				GridEX2.RootTable.Columns[2].FormatString = "";
				GridEX2.RootTable.Columns[4].FormatString = "###,###,##0." + new string('0', 2);
				GridEX2.RootTable.Columns[5].FormatString = "###,###,##0." + new string('0', 2);
				GridEX2.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				GridEX2.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
				GridEX2.RootTable.Columns[4].TotalFormatString = "###,###,##0." + new string('0', 2);
				GridEX2.RootTable.Columns[5].TotalFormatString = "###,###,##0." + new string('0', 2);
				GridEX2.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				GridEX2.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				return;
			}
			GridEX2.RootTable.Columns[0].Caption = "POSID";
			GridEX2.RootTable.Columns[1].Caption = "Invoice No";
			GridEX2.RootTable.Columns[2].Caption = "FBR Inv #";
			GridEX2.RootTable.Columns[3].Caption = "Date-Time";
			GridEX2.RootTable.Columns[4].Caption = "Sale Amt (Candela)";
			GridEX2.RootTable.Columns[5].Caption = "Sale Amt (IMS)";
			GridEX2.RootTable.Columns[6].Caption = "Tax (Candela)";
			GridEX2.RootTable.Columns[7].Caption = "Tax (IMS)";
			GridEX2.RootTable.Columns[1].Caption = "Invoice No";
			GridEX2.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			GridEX2.RootTable.Columns[0].FormatString = "";
			GridEX2.RootTable.Columns[1].FormatString = "";
			GridEX2.RootTable.Columns[2].FormatString = "";
			GridEX2.RootTable.Columns[4].FormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[6].FormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[4].FormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[5].FormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[7].FormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			GridEX2.RootTable.Columns[6].TotalFormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[4].TotalFormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[5].TotalFormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[7].TotalFormatString = "###,###,##0." + new string('0', 2);
			GridEX2.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			GridEX2.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			GridEX2.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			GridEX2.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			if (Operators.ConditionalCompareObjectEqual(ddlSearch.SelectedItem, "Missing invoices in IMS", TextCompare: false))
			{
				GridEX2.RootTable.Columns[2].Visible = false;
			}
			else
			{
				GridEX2.RootTable.Columns[2].Visible = true;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			grdAllRecords.Enabled = true;
			GridEX1.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FunAddReportPramaters()
	{
		throw new NotImplementedException();
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void proReadExcelFile(string Condition = "Mobile")
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			GridEX2.DataSource = null;
			myData = new DataTable();
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if ((Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
			{
				return;
			}
			empty2 = OpenFileDialog1.FileName;
			empty = ((!File.Exists(empty2 + ".xlsx")) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\""));
			oleDbConnection = new OleDbConnection(empty);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
			string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT *  FROM [" + text + "]", oleDbConnection);
			oleDbDataAdapter.Fill(myData);
			if (myData.Columns.Contains("RowNumber"))
			{
				myData.Columns.Remove("RowNumber");
			}
			if (myData.Columns.Contains("ItemCode"))
			{
				myData.Columns.Remove("ItemCode");
			}
			if (myData.Columns.Contains("fbr"))
			{
				myData.Columns.Remove("fbr");
			}
			if (myData.Columns.Contains("ItemName"))
			{
				myData.Columns.Remove("ItemName");
			}
			if (myData.Columns.Contains("Item_PCT_Code"))
			{
				myData.Columns.Remove("Item_PCT_Code");
			}
			if (myData.Columns.Contains("Item_Quantity"))
			{
				myData.Columns.Remove("Item_Quantity");
			}
			if (myData.Columns.Contains("Item_TaxRate"))
			{
				myData.Columns.Remove("Item_TaxRate");
			}
			if (myData.Columns.Contains("Item_SaleValue"))
			{
				myData.Columns.Remove("Item_SaleValue");
			}
			if (myData.Columns.Contains("Item_TaxCharged"))
			{
				myData.Columns.Remove("Item_TaxCharged");
			}
			if (myData.Columns.Contains("Item_TotalAmount"))
			{
				myData.Columns.Remove("Item_TotalAmount");
			}
			if (myData.Columns.Contains("item_InvoiceType"))
			{
				myData.Columns.Remove("item_InvoiceType");
			}
			if (myData.Columns.Contains("Item_FurtherTax"))
			{
				myData.Columns.Remove("Item_FurtherTax");
			}
			if (myData.Columns.Contains("Item_Discount"))
			{
				myData.Columns.Remove("Item_Discount");
			}
			if (myData.Columns.Contains("BuyerNTN"))
			{
				myData.Columns.Remove("BuyerNTN");
			}
			if (myData.Columns.Contains("BuyerCNIC"))
			{
				myData.Columns.Remove("BuyerCNIC");
			}
			if (myData.Columns.Contains("PaymentMode"))
			{
				myData.Columns.Remove("PaymentMode");
			}
			myData.Columns["POS_ID"].SetOrdinal(0);
			myData.Columns["DateTime"].SetOrdinal(3);
			myData.Columns["Sale_Value"].SetOrdinal(4);
			myData.Columns["Quantity"].SetOrdinal(5);
			myData.Columns["Tax_Charged"].SetOrdinal(6);
			myData.Columns["FurtherTax"].SetOrdinal(7);
			myData.Columns["Discount"].SetOrdinal(8);
			myData.Columns["Total_Balance"].SetOrdinal(9);
			myData.Columns["InvoiceType"].SetOrdinal(10);
			myData.AcceptChanges();
			Application.DoEvents();
			myData = (from DataRow row in myData.Rows
				where !row.ItemArray.All([SpecialName] (object f) => f is DBNull)
				select row).CopyToDataTable();
			foreach (DataRow row in myData.Rows)
			{
				row["DateTime"] = Convert.ToDateTime(Strings.Format(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["DateTime"])), "yyyy-MM-dd"));
			}
			myData = myData.DefaultView.ToTable(true);
			myData.AcceptChanges();
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = myData;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			grpStep2.Visible = true;
			chkStep2.Checked = false;
			chkStep1.Enabled = true;
			chkStep2.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
			oleDbConnection.Close();
		}
	}

	public static DataSet ReadTextFile(string FileName, bool IsHeaderRequired = false)
	{
		if ((Operators.CompareString(FileName, "", TextCompare: false) == 0) | FileName.Contains("*"))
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
				if ((array.Length == 1) & (Operators.CompareString(array[0], "", TextCompare: false) == 0))
				{
					while ((array.Length == 1) & (Operators.CompareString(array[0], "", TextCompare: false) == 0))
					{
						array = streamReader.ReadLine().Split(',');
					}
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
				if ((Operators.CompareString(text4, "", TextCompare: false) != 0) & (Operators.CompareString(text4, " ", TextCompare: false) != 0))
				{
					string[] array3 = text4.Split('\r');
					int num2 = 1;
					string[] array4 = array3;
					foreach (string text5 in array4)
					{
						if ((Operators.CompareString(text5, "\n", TextCompare: false) == 0) | (Operators.CompareString(text5, "", TextCompare: false) == 0))
						{
							continue;
						}
						num2++;
						List<string> list = new List<string>();
						int startIndex = 0;
						int num3 = 0;
						bool flag2 = false;
						object left = 0;
						int num4 = text5.Length - 1;
						num3 = 0;
						while (true)
						{
							int num5 = num3;
							int num6 = num4;
							if (num5 > num6)
							{
								break;
							}
							left = Operators.AddObject(left, 1);
							if (text5[num3] == '"')
							{
								flag2 = !flag2;
							}
							else if ((text5[num3] == ',' && !flag2) ? true : false)
							{
								list.Add(text5.Substring(startIndex, Conversions.ToInteger(Operators.SubtractObject(left, 1))));
								startIndex = num3 + 1;
								left = 0;
							}
							num3++;
						}
						string text6 = text5.Substring(startIndex);
						if (text6.Equals(","))
						{
							list.Add("");
						}
						else
						{
							list.Add(text6);
						}
						string[] array5 = list.ToArray();
						if (array5.Length != 1 && array5.Length != array.Length)
						{
							throw new Exception("Number Of Data Columns are Not equal To the number Of Header Columns\r\nLine Number: " + num2);
						}
						dataSet.Tables["MyDataTable"].Rows.Add(array5);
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

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet == null)
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			myData = dataSet.Tables[0];
			if (myData.Columns.Contains("RowNumber"))
			{
				myData.Columns.Remove("RowNumber");
			}
			if (myData.Columns.Contains("ItemCode"))
			{
				myData.Columns.Remove("ItemCode");
			}
			if (myData.Columns.Contains("fbr"))
			{
				myData.Columns.Remove("fbr");
			}
			if (myData.Columns.Contains("ItemName"))
			{
				myData.Columns.Remove("ItemName");
			}
			if (myData.Columns.Contains("Item_PCT_Code"))
			{
				myData.Columns.Remove("Item_PCT_Code");
			}
			if (myData.Columns.Contains("Item_Quantity"))
			{
				myData.Columns.Remove("Item_Quantity");
			}
			if (myData.Columns.Contains("Item_TaxRate"))
			{
				myData.Columns.Remove("Item_TaxRate");
			}
			if (myData.Columns.Contains("Item_SaleValue"))
			{
				myData.Columns.Remove("Item_SaleValue");
			}
			if (myData.Columns.Contains("Item_TaxCharged"))
			{
				myData.Columns.Remove("Item_TaxCharged");
			}
			if (myData.Columns.Contains("Item_TotalAmount"))
			{
				myData.Columns.Remove("Item_TotalAmount");
			}
			if (myData.Columns.Contains("item_InvoiceType"))
			{
				myData.Columns.Remove("item_InvoiceType");
			}
			if (myData.Columns.Contains("Item_FurtherTax"))
			{
				myData.Columns.Remove("Item_FurtherTax");
			}
			if (myData.Columns.Contains("Item_Discount"))
			{
				myData.Columns.Remove("Item_Discount");
			}
			if (myData.Columns.Contains("BuyerNTN"))
			{
				myData.Columns.Remove("BuyerNTN");
			}
			if (myData.Columns.Contains("BuyerCNIC"))
			{
				myData.Columns.Remove("BuyerCNIC");
			}
			if (myData.Columns.Contains("PaymentMode"))
			{
				myData.Columns.Remove("PaymentMode");
			}
			DataTable dataTable = myData.Copy();
			Application.DoEvents();
			if (myData.Columns.Contains("DateTime"))
			{
				myData.Columns.Remove("DateTime");
			}
			myData.Columns.Add("DateTime", typeof(DateTime));
			myData.Columns["POS_ID"].SetOrdinal(0);
			myData.Columns["DateTime"].SetOrdinal(3);
			myData.Columns["Sale_Value"].SetOrdinal(4);
			myData.Columns["Quantity"].SetOrdinal(5);
			myData.Columns["Tax_Charged"].SetOrdinal(6);
			myData.Columns["FurtherTax"].SetOrdinal(7);
			myData.Columns["Discount"].SetOrdinal(8);
			myData.Columns["Total_Balance"].SetOrdinal(9);
			myData.Columns["InvoiceType"].SetOrdinal(10);
			myData.AcceptChanges();
			Application.DoEvents();
			myData = (from DataRow row in myData.Rows
				where !row.ItemArray.All([SpecialName] (object f) => f is DBNull)
				select row).CopyToDataTable();
			int num = 0;
			foreach (DataRow row in dataTable.Rows)
			{
				string[] array = (string[])NewLateBinding.LateGet(row["DateTime"], null, "Split", new object[1] { '/' }, null, null, null);
				DateTime dateTime = Convert.ToDateTime(array[2].Split(' ')[0] + "-" + array[0] + "-" + array[1]);
				myData.AsEnumerable().ElementAtOrDefault(num)["DateTime"] = dateTime;
				num = checked(num + 1);
			}
			myData = myData.DefaultView.ToTable(true);
			myData.AcceptChanges();
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = myData;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			grpStep2.Visible = true;
			chkStep2.Checked = false;
			chkStep1.Enabled = true;
			chkStep2.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt|CSV Files|*.csv";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.ToLower().Contains(".txt") | OpenFileDialog1.FileName.ToLower().Contains(".csv"))
				{
					GetTextFileData();
				}
				else
				{
					proReadExcelFile();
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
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

	public bool Save(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public string FunAddReportCriteria()
	{
		throw new NotImplementedException();
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public bool ApplyDataViewLimitation(DateTimePicker dtp, int DaysToAdd = 0)
	{
		bool result2 = default(bool);
		try
		{
			int result = 0;
			int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
			if (result > 0)
			{
				result2 = false;
				return result2;
			}
			result2 = false;
			return result2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	private void frmC69FBRDuplicateInvoice_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			chkStep1.Checked = true;
			chkStep1.Enabled = false;
			grpStep2.Visible = false;
			grpStep3.Visible = false;
			chkStep3.Checked = false;
			GridEX1.Visible = false;
			UiCtrlGridBar3.Visible = false;
			GridEX2.Visible = false;
			dtpFromDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddMonths(-24);
			dtpToDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddMonths(-24);
			lblStep1.Font = new Font(lblStep1.Font.FontFamily, 8f, FontStyle.Bold);
			lblStep2.Font = new Font(lblStep2.Font.FontFamily, 8f, FontStyle.Bold);
			lblStep3.Font = new Font(lblStep2.Font.FontFamily, 8f, FontStyle.Bold);
			btnExport.Visible = false;
			UiCtrlGridBar4.Visible = false;
			GridEX3.Visible = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			try
			{
				string empty = string.Empty;
				empty = " Select POSID from tblcomputerlist where isnull(IsOfflineTill,0) = 1 ";
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable(empty);
				if (dataTable.Rows.Count > 0)
				{
					lblOffline.Visible = true;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnValidatefromCandela_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			dtFiltered = myData.Clone();
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			GridEX1.DataSource = null;
			DataView dataView = new DataView(myData);
			DataTable dataTable = dataView.ToTable(true, "POS_ID");
			string text = "";
			if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
			{
				foreach (DataRow row in dataTable.Rows)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + ",", row["POS_ID"])) : Conversions.ToString(row["POS_ID"]));
				}
			}
			else
			{
				text = Conversions.ToString(cboPOS.SelectedValue);
			}
			try
			{
				if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
				{
					dtFiltered = myData.Select("DateTime <= '" + Conversions.ToString(Convert.ToDateTime(dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59"))) + "' and DateTime >= '" + Conversions.ToString(Convert.ToDateTime(dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00"))) + "' ").CopyToDataTable();
				}
				else
				{
					dtFiltered = myData.Select("DateTime <= '" + Conversions.ToString(Convert.ToDateTime(dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59"))) + "' and DateTime >= '" + Conversions.ToString(Convert.ToDateTime(dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00"))) + "' and POS_ID in ( " + text + ") ").CopyToDataTable();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Operators.CompareString(ex2.Message, "The source contains no DataRows.", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("No data found against selected criteria in grid.");
					grpStep3.Visible = false;
					ProjectData.ClearProjectError();
					return;
				}
				ProjectData.ClearProjectError();
			}
			DataView dataView2 = new DataView(dtFiltered);
			DataTable dataTable2 = dataView.ToTable(true, "POS_ID");
			text = "";
			if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
			{
				foreach (DataRow row2 in dataTable2.Rows)
				{
					text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + ",", row2["POS_ID"])) : Conversions.ToString(row2["POS_ID"]));
				}
			}
			else
			{
				text = Conversions.ToString(cboPOS.SelectedValue);
			}
			string text2 = "";
			if (Operators.ConditionalCompareObjectNotEqual(cboShop.SelectedValue, 0, TextCompare: false))
			{
				text2 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject("and tblFBRSales.shop_id = ", cboShop.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject("and tblSales.shop_id = ", cboShop.SelectedValue)));
			}
			DataTable dataTable3 = dtFiltered.Clone();
			if (chkIgnoreDuplicates.Checked)
			{
				DataRow[] array = default(DataRow[]);
				foreach (DataRow row3 in dtFiltered.Rows)
				{
					if (dataTable3.Rows.Count > 0)
					{
						array = dataTable3.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", row3["POS_ID"]), "' and USIN = '"), row3["USIN"]), "' ")));
					}
					if (array != null)
					{
						if (array.Length == 0)
						{
							dataTable3.Rows.Add(row3.ItemArray);
						}
					}
					else
					{
						dataTable3.Rows.Add(row3.ItemArray);
					}
				}
			}
			string strSql = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? ("select  Shop_Code,POSID,0 As Ccount,0 IMSINVCount, sum([Sale Tax]) CVat,0.0 IMSTaxAmount  ,sum([Net Value] + isnull([Sale Tax],0) ) as CTotal ,0.0 IMSTotalSales from ( select Shop_Code,POSID,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull ([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,POSID, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,tblFBRSales.POSID, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) >= 0 THEN (tblFBRSalesLineItems.Unit_price * isnull(abs(tblFBRSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) < 0 THEN (isnull(tblFBRSalesLineItems.qty, 0) * tblFBRSalesLineItems.unit_price) END AS ReturnAmount, isnull(tblFBRSalesLineItems.product_discount_amount, 0) * isnull(tblFBRSalesLineItems.qty, 0) AS Discount, case when(isnull(tblFBRSalesLineItems.CustomerDiscount,0)=0) then isnull(tblFBRSalesLineItems.mem_discount_amount,0) else isnull(tblFBRSalesLineItems.CustomerDiscount,0) end * isnull(tblFBRSalesLineItems.qty,0) AS Mem_Discount, (isnull(tblFBRSalesLineItems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblFBRSalesLineItems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblFBRSalesLineItems.vatchargedperunit,0)  *  (tblFBRSalesLineItems.qty / case isnull(tblFBRSalesLineItems.pro_weight,0) when 0 then 1 else tblFBRSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblFBRSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblFBRSales INNER JOIN tblFBRSalesLineItems ON tblFBRSales.sale_id = tblFBRSalesLineItems.sale_id AND tblFBRSales.shop_id = tblFBRSalesLineItems.shop_id AND  tblFBRSales.FBR_SaleID = tblFBRSalesLineItems.FBR_SaleID INNER JOIN tblDefShops ON tblFBRSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblFBRSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblFBRSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblFBRSales.POSID in ( " + text + ") " + text2 + " ) Sales Group by ShopCode,POSID,showtagprice  ) M group by Shop_Code,POSID) a group by  Shop_Code,POSID") : ("select  Shop_Code,POSID,0 As Ccount,0 IMSINVCount, sum([Sale Tax]) CVat,0.0 IMSTaxAmount  ,sum([Net Value] + isnull([Sale Tax],0) ) as CTotal ,0.0 IMSTotalSales from ( select Shop_Code,POSID,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,POSID, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,POSID, CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount,case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text + ") " + text2 + " )Sales Group by ShopCode,POSID,showtagprice  ) M group by Shop_Code,POSID) a group by  Shop_Code,POSID "));
			DataTable dataTable4 = new DALReports().GetDataTable(strSql);
			strSql = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? ("Select POSID,count(*) Ccount from tblFBRSales inner join tbldefShops on tbldefShops.shop_id = tblFBRSales.shop_id where tblFBRSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblFBRSales.POSID in ( " + text + ") " + text2 + " group by POSID ") : ("Select POSID,count(*) Ccount from tblSales inner join tbldefShops on tbldefShops.shop_id = tblSales.shop_id where tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text + ") " + text2 + " group by POSID "));
			DataTable dataTable5 = new DALReports().GetDataTable(strSql);
			if (dataTable4.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("No data found against selected criteria in candela.");
				grpStep3.Visible = false;
				return;
			}
			ddlSearch.Enabled = false;
			btnSearch.Enabled = false;
			DataTable dataTable6 = dtFiltered.Clone();
			dataTable6.Columns.Remove("FBRInvoiceNumber");
			dataTable6.Columns.Remove("USIN");
			dataTable6.Columns.Remove("DateTime");
			dataTable6.Columns.Remove("Quantity");
			dataTable6.Columns.Remove("FurtherTax");
			dataTable6.Columns.Remove("Discount");
			dataTable6.Columns.Remove("Total_Balance");
			dataTable6.Columns.Remove("InvoiceType");
			object obj = ((!chkIgnoreDuplicates.Checked) ? (from r in dtFiltered.AsEnumerable()
				group r by r[0]).ToList() : (from r in dataTable3.AsEnumerable()
				group r by r[0]).ToList());
			double num = 0.0;
			double num2 = 0.0;
			foreach (object item in (IEnumerable)obj)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				int num3 = ((!chkIgnoreDuplicates.Checked) ? dtFiltered.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", NewLateBinding.LateGet(objectValue, null, "Key", new object[0], null, null, null)), "'"))).Length : dataTable3.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", NewLateBinding.LateGet(objectValue, null, "Key", new object[0], null, null, null)), "' "))).Length);
				DataRow[] array2 = dataTable5.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("POSID = '", NewLateBinding.LateGet(objectValue, null, "Key", new object[0], null, null, null)), "'")));
				int num4 = ((array2.Length > 0) ? Conversions.ToInteger(array2[0]["Ccount"]) : 0);
				DataRow[] array3 = dataTable4.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("POSID = '", NewLateBinding.LateGet(objectValue, null, "Key", new object[0], null, null, null)), "'")));
				foreach (object item2 in (IEnumerable)objectValue)
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(item2);
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateIndexGet(objectValue2, new object[1] { "InvoiceType" }, null), "SALE", TextCompare: false))
					{
						num += Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(objectValue2, new object[1] { "Total_Balance" }, null))));
						num2 += Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(objectValue2, new object[1] { "Tax_Charged" }, null))));
					}
					else
					{
						num -= Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(objectValue2, new object[1] { "Total_Balance" }, null))));
						num2 -= Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(objectValue2, new object[1] { "Tax_Charged" }, null))));
					}
				}
				if (array3.Length > 0)
				{
					array3[0]["IMSINVCount"] = num3;
					array3[0]["IMSTaxAmount"] = num2;
					array3[0]["IMSTotalSales"] = num;
					array3[0]["Ccount"] = num4;
				}
			}
			if (dataTable4.Rows.Count > 0)
			{
				ddlSearch.SelectedIndex = 0;
				grpStep3.Visible = true;
			}
			else
			{
				grpStep3.Visible = false;
			}
			GridEX1.DataSource = dataTable4;
			GridEX1.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void chkStep1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "Name", new object[0], null, null, null), "chkStep1", TextCompare: false))
			{
				if (chkStep1.Checked)
				{
					chkStep2.Checked = false;
					chkStep3.Checked = false;
					GridEX1.Visible = false;
					grdAllRecords.Visible = true;
					lblStep1.ForeColor = Color.Green;
					lblStep2.ForeColor = Color.Black;
					btnLoadFile.Enabled = true;
					grpDateRange.Enabled = false;
					btnValidatefromCandela.Enabled = false;
					cboPOS.Enabled = false;
					cboShop.Enabled = false;
					chkStep2.Enabled = true;
					UiCtrlGridBar1.Visible = true;
					UiCtrlGridBar2.Visible = false;
					UiCtrlGridBar3.Visible = false;
					GridEX2.Visible = false;
				}
			}
			else if (chkStep2.Checked)
			{
				chkStep1.Checked = false;
				chkStep3.Checked = false;
				grdAllRecords.Visible = false;
				GridEX1.Visible = true;
				lblStep1.ForeColor = Color.Black;
				lblStep2.ForeColor = Color.Green;
				grpDateRange.Enabled = true;
				btnValidatefromCandela.Enabled = true;
				cboPOS.Enabled = true;
				cboShop.Enabled = true;
				btnLoadFile.Enabled = false;
				chkStep1.Enabled = true;
				UiCtrlGridBar1.Visible = false;
				UiCtrlGridBar2.Visible = true;
				UiCtrlGridBar3.Visible = false;
				GridEX2.Visible = false;
				FillCombos();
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

	private void frmC69FBRDuplicateInvoice_LocationChanged(object sender, EventArgs e)
	{
	}

	private void frmC69FBRDuplicateInvoice_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Load IMS fiscal report");
			Button button = btnHelp;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelp.Location.X + 120), 215);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			GridEX2.DataSource = null;
			if (Operators.ConditionalCompareObjectEqual(ddlSearch.SelectedItem, "Mismatch Invoices", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				DataView dataView = new DataView(dtFiltered);
				DataTable dataTable = dataView.ToTable(true, "POS_ID");
				string text = "";
				if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
				{
					foreach (DataRow row in dataTable.Rows)
					{
						text = ((Operators.CompareString(text, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + ",", row["POS_ID"])) : Conversions.ToString(row["POS_ID"]));
					}
				}
				else
				{
					text = Conversions.ToString(cboPOS.SelectedValue);
				}
				string text2 = "";
				if (Operators.ConditionalCompareObjectNotEqual(cboShop.SelectedValue, 0, TextCompare: false))
				{
					text2 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject("and tblFBRSales.shop_id = ", cboShop.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject("and tblSales.shop_id = ", cboShop.SelectedValue)));
				}
				string text3;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					text3 = "select  POSID,Sale_id,'' FBRInvNo,sale_date ,Round(sum([Net Value] + isnull([Sale Tax],0) ),2) as CTotal ,0.0 IMSTotalSales, Round(sum([Sale Tax]),2) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,POSID,tblSales.sale_id, CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount,case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' and tblSalesLineItems.Product_Item_ID not in (select top 1 Product_Item_ID from tblProductItem where Product_ID in (SELECT      case  when config_value='' then 0 Else isnull(config_value,0) end config_value FROM          tblRCMSConfiguration  WHERE  (config_name = 'FBRPOSServiceFeeItem')))  And tblSales.POSID in ( " + text + ") " + text2 + ExcludeOfflineTillInvoices + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
					if (isOfflineTill)
					{
						text3 += " Union ALL ";
						text3 = "select  POSID,Sale_id,'' FBRInvNo,sale_date ,Round(sum([Net Value] + isnull([Sale Tax],0) ),2) as CTotal ,0.0 IMSTotalSales, Round(sum([Sale Tax]),2) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,POSID,tblSales.offlinetillsaleid as sale_id, CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount,case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' and tblSalesLineItems.Product_Item_ID not in (select top 1 Product_Item_ID from tblProductItem where Product_ID in (SELECT      case  when config_value='' then 0 Else isnull(config_value,0) end config_value FROM          tblRCMSConfiguration  WHERE  (config_name = 'FBRPOSServiceFeeItem')))  And tblSales.POSID in ( " + text + ") " + text2 + IncludeOfflineTillInvoices + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
					}
				}
				else
				{
					text3 = "select  POSID,Sale_id,'' FBRInvNo,sale_date ,Round(sum([Net Value] + isnull([Sale Tax],0) ),2) as CTotal ,0.0 IMSTotalSales, Round(sum([Sale Tax]),2) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id, sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,tblFBRSales.POSID,tblFBRSales.sale_id, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) >= 0 THEN (tblFBRSalesLineItems.Unit_price * isnull(abs(tblFBRSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) < 0 THEN (isnull(tblFBRSalesLineItems.qty, 0) * tblFBRSalesLineItems.unit_price) END AS ReturnAmount, isnull(tblFBRSalesLineItems.product_discount_amount, 0) * isnull(tblFBRSalesLineItems.qty, 0) AS Discount,case when(isnull(tblFBRSalesLineItems.CustomerDiscount,0)=0) then isnull(tblFBRSalesLineItems.mem_discount_amount,0) else isnull(tblFBRSalesLineItems.CustomerDiscount,0) end * isnull(tblFBRSalesLineItems.qty,0) AS Mem_Discount , (isnull(tblFBRSalesLineItems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblFBRSalesLineItems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblFBRSalesLineItems.vatchargedperunit,0)  *  (tblFBRSalesLineItems.qty / case isnull(tblFBRSalesLineItems.pro_weight,0) when 0 then 1 else tblFBRSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblFBRSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblFBRSales INNER JOIN tblFBRSalesLineItems ON tblFBRSales.sale_id = tblFBRSalesLineItems.sale_id AND tblFBRSales.shop_id = tblFBRSalesLineItems.shop_id AND  tblFBRSales.FBR_SaleID = tblFBRSalesLineItems.FBR_SaleID INNER JOIN tblDefShops ON tblFBRSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblFBRSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblFBRSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' and tblSalesLineItems.Product_Item_ID not in (select top 1 Product_Item_ID from tblProductItem where Product_ID in (SELECT      case  when config_value='' then 0 Else isnull(config_value,0) end config_value FROM          tblRCMSConfiguration  WHERE  (config_name = 'FBRPOSServiceFeeItem')))  And tblFBRSales.POSID in ( " + text + ") " + text2 + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
				}
				DataTable dataTable2 = new DALReports().GetDataTable(text3);
				foreach (DataRow row2 in dataTable2.Rows)
				{
					DataRow[] array = dtFiltered.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", row2["POSID"]), "' and USIN = '"), row2["Sale_id"]), "' ")));
					if (array == null)
					{
						continue;
					}
					if (array.Length > 0)
					{
						if (Operators.ConditionalCompareObjectEqual(array[0]["InvoiceType"], "SALE", TextCompare: false))
						{
							row2["IMSTaxAmount"] = Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(array[0]["Tax_Charged"])));
							row2["IMSTotalSales"] = Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(array[0]["Total_Balance"])));
						}
						else
						{
							row2["IMSTaxAmount"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(array[0]["Tax_Charged"])));
							row2["IMSTotalSales"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(array[0]["Total_Balance"])));
						}
						row2["FBRInvNo"] = RuntimeHelpers.GetObjectValue(array[0]["FBRInvoiceNumber"]);
					}
					else
					{
						row2["IMSTaxAmount"] = RuntimeHelpers.GetObjectValue(row2["CVat"]);
						row2["IMSTotalSales"] = RuntimeHelpers.GetObjectValue(row2["CTotal"]);
					}
				}
				DataTable dataTable3 = dataTable2.Clone();
				dataTable3.Columns["IMSTotalSales"].DataType = typeof(double);
				dataTable3.Columns["IMSTaxAmount"].DataType = typeof(double);
				try
				{
					dataTable3 = dataTable2.Select("CVat <> IMSTaxAmount Or CTotal <> IMSTotalSales ").CopyToDataTable();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					GridEX2.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
					ProjectData.ClearProjectError();
					return;
				}
				if (dataTable3.Rows.Count > 0)
				{
					GridEX2.DataSource = dataTable3;
					GridEX2.RetrieveStructure();
					ApplyGridSettings();
				}
				else
				{
					GridEX2.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(ddlSearch.SelectedItem, "Duplicate invoices in IMS", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				DataTable dataTable4 = myData.Clone();
				DataTable dataTable5 = myData.Clone();
				dataTable5.Columns["Total_Balance"].DataType = typeof(double);
				dataTable5.Columns["Tax_Charged"].DataType = typeof(double);
				DataRow[] array2 = default(DataRow[]);
				foreach (DataRow row3 in dtFiltered.Rows)
				{
					if (dataTable4.Rows.Count > 0)
					{
						array2 = dataTable4.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", row3["POS_ID"]), "' and USIN = '"), row3["USIN"]), "' ")));
					}
					if (array2 != null)
					{
						if (array2.Length > 0)
						{
							if (Operators.ConditionalCompareObjectEqual(row3["InvoiceType"], "CREDIT", TextCompare: false))
							{
								row3["Total_Balance"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["Total_Balance"])));
								row3["Tax_Charged"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["Tax_Charged"])));
							}
							dataTable5.Rows.Add(row3.ItemArray);
						}
						else
						{
							if (Operators.ConditionalCompareObjectEqual(row3["InvoiceType"], "CREDIT", TextCompare: false))
							{
								row3["Total_Balance"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["Total_Balance"])));
								row3["Tax_Charged"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["Tax_Charged"])));
							}
							dataTable4.Rows.Add(row3.ItemArray);
						}
					}
					else
					{
						dataTable4.Rows.Add(row3.ItemArray);
					}
				}
				if (dataTable5.Rows.Count > 0)
				{
					if (dataTable5.Columns.Contains("Fbr invoice number"))
					{
						dataTable5.Columns.Remove("Fbr invoice number");
					}
					dataTable5.Columns.Remove("Quantity");
					dataTable5.Columns.Remove("Sale_value");
					dataTable5.Columns.Remove("FurtherTax");
					dataTable5.Columns.Remove("Discount");
					dataTable5.Columns.Remove("InvoiceType");
					dataTable5.Columns["POS_ID"].SetOrdinal(0);
					dataTable5.Columns["USIN"].SetOrdinal(1);
					dataTable5.Columns["FBRInvoiceNumber"].SetOrdinal(2);
					dataTable5.Columns["DateTime"].SetOrdinal(3);
					dataTable5.Columns["Total_Balance"].SetOrdinal(4);
					dataTable5.Columns["Tax_Charged"].SetOrdinal(5);
					GridEX2.DataSource = dataTable5;
					GridEX2.RetrieveStructure();
					ApplyGridSettings();
					btnExport.Visible = true;
				}
				else
				{
					GridEX2.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(ddlSearch.SelectedItem, "Missing invoices in Candela", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				DataView dataView2 = new DataView(dtFiltered);
				DataTable dataTable6 = dataView2.ToTable(true, "POS_ID");
				string text4 = "";
				if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
				{
					foreach (DataRow row4 in dataTable6.Rows)
					{
						text4 = ((Operators.CompareString(text4, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text4 + ",", row4["POS_ID"])) : Conversions.ToString(row4["POS_ID"]));
					}
				}
				else
				{
					text4 = Conversions.ToString(cboPOS.SelectedValue);
				}
				string text5 = "";
				if (Operators.ConditionalCompareObjectNotEqual(cboShop.SelectedValue, 0, TextCompare: false))
				{
					text5 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject("and tblFBRSales.shop_id = ", cboShop.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject("and tblSales.shop_id = ", cboShop.SelectedValue)));
				}
				DataTable dataTable7 = myData.Clone();
				dataTable7.Columns["Total_Balance"].DataType = typeof(double);
				dataTable7.Columns["Tax_Charged"].DataType = typeof(double);
				string text6;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					text6 = "Select POSID,Sale_id,vat CVat,0.0 IMSTaxAmount,NT_amount CTotal ,0.0 IMSTotalSales from tblSales inner join tbldefShops on tbldefShops.shop_id = tblSales.shop_id where  sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text4 + ") " + text5 + ExcludeOfflineTillInvoices + " ";
					if (isOfflineTill)
					{
						text6 = text6 + " Union ALL Select POSID,OfflineTillSaleID as Sale_id,vat CVat,0.0 IMSTaxAmount,NT_amount CTotal ,0.0 IMSTotalSales from tblSales inner join tbldefShops on tbldefShops.shop_id = tblSales.shop_id where  sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text4 + ") " + text5 + IncludeOfflineTillInvoices + " ";
					}
				}
				else
				{
					text6 = "Select POSID,Sale_id,vat CVat,0.0 IMSTaxAmount,NT_amount CTotal ,0.0 IMSTotalSales from tblFBRSales inner join tbldefShops on tbldefShops.shop_id = tblFBRSales.shop_id where  sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblFBRSales.POSID in ( " + text4 + ") " + text5 + "  ";
				}
				DataTable dataTable8 = new DALReports().GetDataTable(text6);
				foreach (DataRow row5 in dtFiltered.Rows)
				{
					DataRow[] array3 = dataTable8.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("POSID = '", row5["POS_ID"]), "' and Sale_id = '"), row5["USIN"]), "' ")));
					if (array3 == null)
					{
						if (Operators.ConditionalCompareObjectEqual(row5["InvoiceType"], "CREDIT", TextCompare: false))
						{
							row5["Total_Balance"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["Total_Balance"])));
							row5["Tax_Charged"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["Tax_Charged"])));
						}
						dataTable7.Rows.Add(row5.ItemArray);
					}
					else if (array3.Length == 0)
					{
						if (Operators.ConditionalCompareObjectEqual(row5["InvoiceType"], "CREDIT", TextCompare: false))
						{
							row5["Total_Balance"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["Total_Balance"])));
							row5["Tax_Charged"] = 0.0 - Math.Abs(Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["Tax_Charged"])));
						}
						dataTable7.Rows.Add(row5.ItemArray);
					}
				}
				if (dataTable7.Rows.Count > 0)
				{
					if (dataTable7.Columns.Contains("Fbr invoice number"))
					{
						dataTable7.Columns.Remove("Fbr invoice number");
					}
					dataTable7.Columns.Remove("Quantity");
					dataTable7.Columns.Remove("Sale_value");
					dataTable7.Columns.Remove("FurtherTax");
					dataTable7.Columns.Remove("Discount");
					dataTable7.Columns.Remove("InvoiceType");
					dataTable7.Columns["POS_ID"].SetOrdinal(0);
					dataTable7.Columns["USIN"].SetOrdinal(1);
					dataTable7.Columns["FBRInvoiceNumber"].SetOrdinal(2);
					dataTable7.Columns["DateTime"].SetOrdinal(3);
					dataTable7.Columns["Total_Balance"].SetOrdinal(4);
					dataTable7.Columns["Tax_Charged"].SetOrdinal(5);
					GridEX2.DataSource = dataTable7;
					GridEX2.RetrieveStructure();
					ApplyGridSettings();
				}
				else
				{
					GridEX2.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(ddlSearch.SelectedItem, "Missing invoices in IMS", TextCompare: false))
			{
				DataView dataView3 = new DataView(dtFiltered);
				DataTable dataTable9 = dataView3.ToTable(true, "POS_ID");
				string text7 = "";
				if (Operators.ConditionalCompareObjectEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
				{
					foreach (DataRow row6 in dataTable9.Rows)
					{
						text7 = ((Operators.CompareString(text7, "", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(text7 + ",", row6["POS_ID"])) : Conversions.ToString(row6["POS_ID"]));
					}
				}
				else
				{
					text7 = Conversions.ToString(cboPOS.SelectedValue);
				}
				string text8 = "";
				if (Operators.ConditionalCompareObjectNotEqual(cboShop.SelectedValue, 0, TextCompare: false))
				{
					text8 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject("and tblFBRSales.shop_id = ", cboShop.SelectedValue)) : Conversions.ToString(Operators.ConcatenateObject("and tblSales.shop_id = ", cboShop.SelectedValue)));
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				string text9;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					text9 = "select  POSID,Sale_id,'' FBRInvNo,sale_date ,sum([Net Value] + isnull([Sale Tax],0) ) as CTotal ,0.0 IMSTotalSales, sum([Sale Tax]) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,POSID,tblSales.sale_id, CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount,case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text7 + ") " + text8 + ExcludeOfflineTillInvoices + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
					if (isOfflineTill)
					{
						text9 = text9 + " Union ALL select  POSID,Sale_id,'' FBRInvNo,sale_date ,sum([Net Value] + isnull([Sale Tax],0) ) as CTotal ,0.0 IMSTotalSales, sum([Sale Tax]) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id,  sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,POSID,tblSales.offlinetillsaleid as sale_id, CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount,case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0) AS Mem_Discount, (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "' And tblSales.POSID in ( " + text7 + ") " + text8 + IncludeOfflineTillInvoices + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
					}
				}
				else
				{
					text9 = "select  POSID,Sale_id,'' FBRInvNo,sale_date ,Round(sum([Net Value] + isnull([Sale Tax],0) ),2) as CTotal ,0.0 IMSTotalSales, Round(sum([Sale Tax]),2) CVat,0.0 IMSTaxAmount from ( select Shop_Code,sale_date,POSID,Sale_id, sum(case when (ShowTagPrice = 1) then [Sales Value] + isnull([Return Value],0) - isnull([Sale Tax],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) Else [Sales Value] + isnull([Return Value],0) - (isnull([Product Discount],0) + isnull([Member Discount],0) + isnull([Invoice Discount],0) - isnull([Adj Discount],0)) End) As [Net Value], sum([Sale Tax]) As [Sale Tax] from ( SELECT DISTINCT  sales.ShopCode Shop_Code,sale_date,POSID,Sale_id, isnull(SUM(sales.salesamount), 0) AS [Sales Value], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount], SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Invoice Discount], SUM(sales.adjustment_amount) AS [Adj Discount], convert(numeric(10,5),0) as [Total Discount],convert(numeric(10,5),0) as [Net Value],Sum([Sale Tax]) as [Sale Tax], ShowTagPrice FROM         (SELECT      tblDefShops.shop_code AS ShopCode,sale_date,tblFBRSales.POSID,tblFBRSales.sale_id, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) >= 0 THEN (tblFBRSalesLineItems.Unit_price * isnull(abs(tblFBRSalesLineItems.qty), 0)) END AS SalesAmount, CASE WHEN isnull(tblFBRSalesLineItems.qty, 0) < 0 THEN (isnull(tblFBRSalesLineItems.qty, 0) * tblFBRSalesLineItems.unit_price) END AS ReturnAmount, isnull(tblFBRSalesLineItems.product_discount_amount, 0) * isnull(tblFBRSalesLineItems.qty, 0) AS Discount,case when(isnull(tblFBRSalesLineItems.CustomerDiscount,0)=0) then isnull(tblFBRSalesLineItems.mem_discount_amount,0) else isnull(tblFBRSalesLineItems.CustomerDiscount,0) end * isnull(tblFBRSalesLineItems.qty,0) AS Mem_Discount , (isnull(tblFBRSalesLineItems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblFBRSalesLineItems.product_adj_Discount, 0)) AS adjustment_amount ,isnull(tblFBRSalesLineItems.vatchargedperunit,0)  *  (tblFBRSalesLineItems.qty / case isnull(tblFBRSalesLineItems.pro_weight,0) when 0 then 1 else tblFBRSalesLineItems.pro_weight end ) As [Sale Tax] , isnull(tblFBRSales.ShowTagPrice,0) as ShowTagPrice FROM tblDefProducts INNER JOIN tblFBRSales INNER JOIN tblFBRSalesLineItems ON tblFBRSales.sale_id = tblFBRSalesLineItems.sale_id AND tblFBRSales.shop_id = tblFBRSalesLineItems.shop_id AND  tblFBRSales.FBR_SaleID = tblFBRSalesLineItems.FBR_SaleID INNER JOIN tblDefShops ON tblFBRSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblFBRSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID  And  tblFBRSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'  And tblFBRSales.POSID in ( " + text7 + ") " + text8 + " )Sales Group by ShopCode,POSID,showtagprice,sale_id,sale_date) M group by Shop_Code,POSID,sale_id,sale_date) a group by  Shop_Code,POSID,sale_id,sale_date ";
				}
				DataTable dataTable10 = new DALReports().GetDataTable(text9);
				DataTable dataTable11 = dataTable10.Clone();
				foreach (DataRow row7 in dataTable10.Rows)
				{
					DataRow[] array4 = dtFiltered.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", row7["POSID"]), "' and USIN = '"), row7["Sale_id"]), "' ")));
					if (array4 == null)
					{
						dataTable11.Rows.Add(row7.ItemArray);
					}
					else if (array4.Length == 0)
					{
						dataTable11.Rows.Add(row7.ItemArray);
					}
				}
				if (dataTable11.Rows.Count > 0)
				{
					GridEX2.DataSource = dataTable11;
					GridEX2.RetrieveStructure();
					ApplyGridSettings();
				}
				else
				{
					GridEX2.DataSource = null;
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid option");
				GridEX2.DataSource = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void chkStep3_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkStep3.Checked)
			{
				chkStep2.Checked = false;
				chkStep1.Checked = false;
				GridEX1.Visible = false;
				grdAllRecords.Visible = false;
				lblStep1.ForeColor = Color.Black;
				lblStep2.ForeColor = Color.Black;
				lblStep3.ForeColor = Color.Green;
				btnLoadFile.Enabled = false;
				grpDateRange.Enabled = false;
				btnValidatefromCandela.Enabled = false;
				cboPOS.Enabled = false;
				cboShop.Enabled = false;
				UiCtrlGridBar1.Visible = false;
				UiCtrlGridBar2.Visible = false;
				ddlSearch.Enabled = true;
				btnSearch.Enabled = true;
				UiCtrlGridBar3.Visible = true;
				GridEX2.Visible = true;
			}
			else
			{
				ddlSearch.Enabled = false;
				btnSearch.Enabled = false;
				lblStep3.ForeColor = Color.Black;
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

	private void btnExport_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			sqlConnection.Open();
			DataTable dataTable = (DataTable)GridEX2.DataSource;
			DataTable dataTable2 = dataTable.Copy();
			dataTable2.Columns.Remove("Total_Balance");
			dataTable2.Columns.Remove("Tax_Charged");
			dataTable2.Columns.Remove("DateTime");
			dataTable2.Columns.Remove("FBRInvoiceNumber");
			dataTable2.Columns.Add("Shop_Code", typeof(string));
			int num = 0;
			string text = "";
			string cmdText = default(string);
			foreach (DataRow row in dataTable2.Rows)
			{
				if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(num, row["POS_ID"], TextCompare: false), Operators.CompareString(text, "", TextCompare: false) != 0)))
				{
					row["Shop_Code"] = text;
					continue;
				}
				num = 0;
				text = "";
				DataRow[] array = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("POS_ID = '", row["POS_ID"]), "' And Shop_Code is not null")));
				if (array == null)
				{
					cmdText = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Select shop_code from tblFBRSales inner join tblDefShops on tblFBRSales.shop_id = tblDefShops.shop_id where sale_id = ", row["USIN"]), " and POSID = "), row["POS_ID"]), "")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Select shop_code from tblSales inner join tblDefShops on tblSales.shop_id =tblDefShops.shop_id where sale_id = ", row["USIN"]), " and POSID = "), row["POS_ID"]), "")));
				}
				else if (array.Length == 0)
				{
					cmdText = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching").ToString().ToUpper(), "FALSE", TextCompare: false) != 0) ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Select shop_code from tblFBRSales inner join tblDefShops on tblFBRSales.shop_id = tblDefShops.shop_id where sale_id = ", row["USIN"]), " and POSID = "), row["POS_ID"]), "")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Select shop_code from tblSales inner join tblDefShops on tblSales.shop_id =tblDefShops.shop_id where sale_id = ", row["USIN"]), " and POSID = "), row["POS_ID"]), "")));
				}
				else
				{
					text = Conversions.ToString(array[0]["Shop_Code"]);
					num = Conversions.ToInteger(array[0]["POS_ID"]);
				}
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
					text = (string)(row["Shop_Code"] = Conversions.ToString(sqlCommand.ExecuteScalar()));
				}
				else
				{
					row["Shop_Code"] = text;
				}
			}
			dataTable2.Columns["Shop_Code"].SetOrdinal(0);
			dataTable2.Columns["POS_ID"].SetOrdinal(1);
			dataTable2.Columns["USIN"].SetOrdinal(2);
			GridEX3.DataSource = dataTable2;
			GridEX3.RetrieveStructure();
			ModUtlGlobalFunctions.EndProgressBar(this);
			UiCtrlGridBar4.Visible = true;
			UiCtrlGridBar4.btnCSV.PerformClick();
			UiCtrlGridBar4.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void ddlSearch_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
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

	private void cboPOS_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectNotEqual(cboPOS.SelectedValue, "---Select---", TextCompare: false))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" Select isnull(isofflinetill,0) as isOfflineTill from tblcomputerlist where isnull(POSID,0) = '", cboPOS.SelectedValue), "'")));
				isOfflineTill = Conversions.ToBoolean(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null));
			}
			else
			{
				isOfflineTill = false;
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
