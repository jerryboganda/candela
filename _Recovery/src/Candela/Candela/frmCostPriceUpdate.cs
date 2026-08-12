using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCostPriceUpdate : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabcostPriceUpdate")]
	private TabControl _tabcostPriceUpdate;

	[AccessedThroughProperty("TabpgCostUpdate")]
	private TabPage _TabpgCostUpdate;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("btnUpdateSTRs")]
	private Button _btnUpdateSTRs;

	[AccessedThroughProperty("btnUpdateSales")]
	private Button _btnUpdateSales;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("RdoSales")]
	private RadioButton _RdoSales;

	[AccessedThroughProperty("rdoSTR")]
	private RadioButton _rdoSTR;

	[AccessedThroughProperty("btnPhysicalAudit")]
	private Button _btnPhysicalAudit;

	[AccessedThroughProperty("rdoPhysicalAudit")]
	private RadioButton _rdoPhysicalAudit;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	[AccessedThroughProperty("ProgressBarLbl")]
	private Label _ProgressBarLbl;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grpSale")]
	private GroupBox _grpSale;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromSale")]
	private DateTimePicker _dtpFromSale;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("dtpToSale")]
	private DateTimePicker _dtpToSale;

	[AccessedThroughProperty("btnUpdateSaleBase")]
	private Button _btnUpdateSaleBase;

	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[AccessedThroughProperty("lblIteration")]
	private Label _lblIteration;

	[AccessedThroughProperty("txtIterations")]
	private NumericUpDown _txtIterations;

	private UpdateCostDAL uDAL;

	private string UpdateScreen_;

	private DateTime frmDate_;

	private DateTime toDate_;

	private string ByDefaultRadioSelected;

	internal virtual TabControl tabcostPriceUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabcostPriceUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabcostPriceUpdate = value;
		}
	}

	internal virtual TabPage TabpgCostUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgCostUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgCostUpdate = value;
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
			_dtpTo = value;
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
			_dtpFrom = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Button btnUpdateSTRs
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateSTRs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdateSTRs != null)
			{
				_btnUpdateSTRs.Click -= value2;
			}
			_btnUpdateSTRs = value;
			if (_btnUpdateSTRs != null)
			{
				_btnUpdateSTRs.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdateSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdateSales != null)
			{
				_btnUpdateSales.Click -= value2;
			}
			_btnUpdateSales = value;
			if (_btnUpdateSales != null)
			{
				_btnUpdateSales.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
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

	internal virtual RadioButton RdoSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _RdoSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RdoSales_CheckedChanged;
			if (_RdoSales != null)
			{
				_RdoSales.CheckedChanged -= value2;
			}
			_RdoSales = value;
			if (_RdoSales != null)
			{
				_RdoSales.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoSTR_CheckedChanged;
			if (_rdoSTR != null)
			{
				_rdoSTR.CheckedChanged -= value2;
			}
			_rdoSTR = value;
			if (_rdoSTR != null)
			{
				_rdoSTR.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnPhysicalAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPhysicalAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnPhysicalAudit != null)
			{
				_btnPhysicalAudit.Click -= value2;
			}
			_btnPhysicalAudit = value;
			if (_btnPhysicalAudit != null)
			{
				_btnPhysicalAudit.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdoPhysicalAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoPhysicalAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoPhysicalAudit_CheckedChanged;
			if (_rdoPhysicalAudit != null)
			{
				_rdoPhysicalAudit.CheckedChanged -= value2;
			}
			_rdoPhysicalAudit = value;
			if (_rdoPhysicalAudit != null)
			{
				_rdoPhysicalAudit.CheckedChanged += value2;
			}
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorker1_DoWork;
			RunWorkerCompletedEventHandler value3 = BackgroundWorker1_RunWorkerCompleted;
			ProgressChangedEventHandler value4 = BackgroundWorker1_ProgressChanged;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.DoWork -= value2;
				_BackgroundWorker1.RunWorkerCompleted -= value3;
				_BackgroundWorker1.ProgressChanged -= value4;
			}
			_BackgroundWorker1 = value;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.DoWork += value2;
				_BackgroundWorker1.RunWorkerCompleted += value3;
				_BackgroundWorker1.ProgressChanged += value4;
			}
		}
	}

	internal virtual Label ProgressBarLbl
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBarLbl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBarLbl = value;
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

	internal virtual GroupBox grpSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSale = value;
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

	internal virtual DateTimePicker dtpFromSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromSale = value;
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

	internal virtual DateTimePicker dtpToSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToSale = value;
		}
	}

	internal virtual Button btnUpdateSaleBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateSaleBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateSaleBase_Click;
			if (_btnUpdateSaleBase != null)
			{
				_btnUpdateSaleBase.Click -= value2;
			}
			_btnUpdateSaleBase = value;
			if (_btnUpdateSaleBase != null)
			{
				_btnUpdateSaleBase.Click += value2;
			}
		}
	}

	internal virtual Label lblDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDate = value;
		}
	}

	internal virtual Label lblIteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIteration = value;
		}
	}

	internal virtual NumericUpDown txtIterations
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIterations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIterations = value;
		}
	}

	public frmCostPriceUpdate()
	{
		base.FormClosing += frmCostPriceUpdate_FormClosing;
		base.KeyDown += frmCostPriceUpdate_KeyDown;
		base.Load += frmCostPriceUpdate_Load;
		base.Resize += frmCostPriceUpdate_Resize;
		base.InputLanguageChanging += frmCostPriceUpdate_InputLanguageChanging;
		__ENCAddToList(this);
		uDAL = new UpdateCostDAL();
		frmDate_ = default(DateTime);
		toDate_ = default(DateTime);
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
		this.tabcostPriceUpdate = new System.Windows.Forms.TabControl();
		this.TabpgCostUpdate = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSale = new System.Windows.Forms.GroupBox();
		this.lblDate = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFromSale = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.dtpToSale = new System.Windows.Forms.DateTimePicker();
		this.btnUpdateSaleBase = new System.Windows.Forms.Button();
		this.txtIterations = new System.Windows.Forms.NumericUpDown();
		this.lblIteration = new System.Windows.Forms.Label();
		this.ProgressBarLbl = new System.Windows.Forms.Label();
		this.btnPhysicalAudit = new System.Windows.Forms.Button();
		this.rdoPhysicalAudit = new System.Windows.Forms.RadioButton();
		this.RdoSales = new System.Windows.Forms.RadioButton();
		this.rdoSTR = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.btnUpdateSales = new System.Windows.Forms.Button();
		this.btnUpdateSTRs = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.tabcostPriceUpdate.SuspendLayout();
		this.TabpgCostUpdate.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSale.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtIterations).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.tabcostPriceUpdate.Controls.Add(this.TabpgCostUpdate);
		System.Windows.Forms.TabControl tabControl = this.tabcostPriceUpdate;
		System.Drawing.Point location = new System.Drawing.Point(-7, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabcostPriceUpdate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabcostPriceUpdate.Name = "tabcostPriceUpdate";
		System.Windows.Forms.TabControl tabControl3 = this.tabcostPriceUpdate;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabcostPriceUpdate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabcostPriceUpdate;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabControl4.Size = size;
		this.tabcostPriceUpdate.TabIndex = 0;
		this.TabpgCostUpdate.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabpgCostUpdate = this.TabpgCostUpdate;
		location = new System.Drawing.Point(4, 22);
		tabpgCostUpdate.Location = location;
		this.TabpgCostUpdate.Name = "TabpgCostUpdate";
		System.Windows.Forms.TabPage tabpgCostUpdate2 = this.TabpgCostUpdate;
		margin = new System.Windows.Forms.Padding(3);
		tabpgCostUpdate2.Padding = margin;
		System.Windows.Forms.TabPage tabpgCostUpdate3 = this.TabpgCostUpdate;
		size = new System.Drawing.Size(1020, 535);
		tabpgCostUpdate3.Size = size;
		this.TabpgCostUpdate.TabIndex = 0;
		this.TabpgCostUpdate.Text = "Update Cost";
		this.TabpgCostUpdate.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.Label3);
		this.GroupBox5.Controls.Add(this.ProgressBar1);
		this.GroupBox5.Controls.Add(this.GroupBox2);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 518);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 476);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.Label3.TabIndex = 10;
		this.ProgressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(3, 492);
		progressBar.Location = location;
		this.ProgressBar1.Maximum = 1;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(1004, 23);
		progressBar2.Size = size;
		this.ProgressBar1.Step = 1;
		this.ProgressBar1.TabIndex = 9;
		this.GroupBox2.Controls.Add(this.grpSale);
		this.GroupBox2.Controls.Add(this.btnUpdateSaleBase);
		this.GroupBox2.Controls.Add(this.txtIterations);
		this.GroupBox2.Controls.Add(this.lblIteration);
		this.GroupBox2.Controls.Add(this.ProgressBarLbl);
		this.GroupBox2.Controls.Add(this.btnPhysicalAudit);
		this.GroupBox2.Controls.Add(this.rdoPhysicalAudit);
		this.GroupBox2.Controls.Add(this.RdoSales);
		this.GroupBox2.Controls.Add(this.rdoSTR);
		this.GroupBox2.Controls.Add(this.GroupBox1);
		this.GroupBox2.Controls.Add(this.btnUpdateSales);
		this.GroupBox2.Controls.Add(this.btnUpdateSTRs);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 15);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(995, 244);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.grpSale.Controls.Add(this.lblDate);
		this.grpSale.Controls.Add(this.Label4);
		this.grpSale.Controls.Add(this.dtpFromSale);
		this.grpSale.Controls.Add(this.Label5);
		this.grpSale.Controls.Add(this.dtpToSale);
		System.Windows.Forms.GroupBox groupBox5 = this.grpSale;
		location = new System.Drawing.Point(486, 50);
		groupBox5.Location = location;
		this.grpSale.Name = "grpSale";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSale;
		size = new System.Drawing.Size(497, 109);
		groupBox6.Size = size;
		this.grpSale.TabIndex = 4;
		this.grpSale.TabStop = false;
		this.grpSale.Text = "Select Date Range (Iterate w.r.t Sales)";
		this.lblDate.AutoSize = true;
		this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Label label3 = this.lblDate;
		location = new System.Drawing.Point(10, 21);
		label3.Location = location;
		this.lblDate.Name = "lblDate";
		System.Windows.Forms.Label label4 = this.lblDate;
		size = new System.Drawing.Size(63, 20);
		label4.Size = size;
		this.lblDate.TabIndex = 2;
		this.lblDate.Text = "Label6";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(51, 73);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "From";
		this.dtpFromSale.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromSale.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromSale;
		location = new System.Drawing.Point(87, 69);
		dateTimePicker.Location = location;
		this.dtpFromSale.Name = "dtpFromSale";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromSale;
		size = new System.Drawing.Size(181, 20);
		dateTimePicker2.Size = size;
		this.dtpFromSale.TabIndex = 0;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(274, 73);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(20, 13);
		label8.Size = size;
		this.Label5.TabIndex = 1;
		this.Label5.Text = "To";
		this.dtpToSale.CustomFormat = "dd/MMM/yyyy";
		this.dtpToSale.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToSale;
		location = new System.Drawing.Point(300, 69);
		dateTimePicker3.Location = location;
		this.dtpToSale.Name = "dtpToSale";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToSale;
		size = new System.Drawing.Size(141, 20);
		dateTimePicker4.Size = size;
		this.dtpToSale.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnUpdateSaleBase;
		location = new System.Drawing.Point(698, 165);
		button.Location = location;
		this.btnUpdateSaleBase.Name = "btnUpdateSaleBase";
		System.Windows.Forms.Button button2 = this.btnUpdateSaleBase;
		size = new System.Drawing.Size(82, 41);
		button2.Size = size;
		this.btnUpdateSaleBase.TabIndex = 11;
		this.btnUpdateSaleBase.Text = "Update Sales";
		this.btnUpdateSaleBase.UseVisualStyleBackColor = true;
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtIterations;
		location = new System.Drawing.Point(141, 172);
		numericUpDown.Location = location;
		this.txtIterations.Name = "txtIterations";
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtIterations;
		size = new System.Drawing.Size(48, 20);
		numericUpDown2.Size = size;
		this.txtIterations.TabIndex = 11;
		this.txtIterations.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblIteration.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblIteration;
		location = new System.Drawing.Point(58, 179);
		label9.Location = location;
		this.lblIteration.Name = "lblIteration";
		System.Windows.Forms.Label label10 = this.lblIteration;
		size = new System.Drawing.Size(85, 13);
		label10.Size = size;
		this.lblIteration.TabIndex = 2;
		this.lblIteration.Text = "No. of Iterations:";
		this.ProgressBarLbl.AutoSize = true;
		System.Windows.Forms.Label progressBarLbl = this.ProgressBarLbl;
		location = new System.Drawing.Point(22, 192);
		progressBarLbl.Location = location;
		this.ProgressBarLbl.Name = "ProgressBarLbl";
		System.Windows.Forms.Label progressBarLbl2 = this.ProgressBarLbl;
		size = new System.Drawing.Size(0, 13);
		progressBarLbl2.Size = size;
		this.ProgressBarLbl.TabIndex = 10;
		this.btnPhysicalAudit.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnPhysicalAudit;
		location = new System.Drawing.Point(376, 165);
		button3.Location = location;
		this.btnPhysicalAudit.Name = "btnPhysicalAudit";
		System.Windows.Forms.Button button4 = this.btnPhysicalAudit;
		size = new System.Drawing.Size(82, 41);
		button4.Size = size;
		this.btnPhysicalAudit.TabIndex = 8;
		this.btnPhysicalAudit.Text = "Update Physical Audit";
		this.btnPhysicalAudit.UseVisualStyleBackColor = true;
		this.rdoPhysicalAudit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoPhysicalAudit;
		location = new System.Drawing.Point(192, 20);
		radioButton.Location = location;
		this.rdoPhysicalAudit.Name = "rdoPhysicalAudit";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoPhysicalAudit;
		size = new System.Drawing.Size(91, 17);
		radioButton2.Size = size;
		this.rdoPhysicalAudit.TabIndex = 7;
		this.rdoPhysicalAudit.Text = "Physical Audit";
		this.rdoPhysicalAudit.UseVisualStyleBackColor = true;
		this.rdoPhysicalAudit.Visible = false;
		this.RdoSales.AutoSize = true;
		this.RdoSales.Checked = true;
		System.Windows.Forms.RadioButton rdoSales = this.RdoSales;
		location = new System.Drawing.Point(103, 20);
		rdoSales.Location = location;
		this.RdoSales.Name = "RdoSales";
		System.Windows.Forms.RadioButton rdoSales2 = this.RdoSales;
		size = new System.Drawing.Size(51, 17);
		rdoSales2.Size = size;
		this.RdoSales.TabIndex = 6;
		this.RdoSales.TabStop = true;
		this.RdoSales.Text = "Sales";
		this.RdoSales.UseVisualStyleBackColor = true;
		this.RdoSales.Visible = false;
		this.rdoSTR.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoSTR;
		location = new System.Drawing.Point(22, 20);
		radioButton3.Location = location;
		this.rdoSTR.Name = "rdoSTR";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoSTR;
		size = new System.Drawing.Size(47, 17);
		radioButton4.Size = size;
		this.rdoSTR.TabIndex = 6;
		this.rdoSTR.Text = "STR";
		this.rdoSTR.UseVisualStyleBackColor = true;
		this.rdoSTR.Visible = false;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.dtpTo);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(10, 50);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(470, 109);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Select Date Range (Iterate w.r.t GRNs)";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(13, 78);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label12.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "From";
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFrom;
		location = new System.Drawing.Point(49, 74);
		dateTimePicker5.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFrom;
		size = new System.Drawing.Size(181, 20);
		dateTimePicker6.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(236, 78);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label14.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "To";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpTo;
		location = new System.Drawing.Point(262, 74);
		dateTimePicker7.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpTo;
		size = new System.Drawing.Size(181, 20);
		dateTimePicker8.Size = size;
		this.dtpTo.TabIndex = 0;
		System.Windows.Forms.Button button5 = this.btnUpdateSales;
		location = new System.Drawing.Point(195, 164);
		button5.Location = location;
		this.btnUpdateSales.Name = "btnUpdateSales";
		System.Windows.Forms.Button button6 = this.btnUpdateSales;
		size = new System.Drawing.Size(82, 41);
		button6.Size = size;
		this.btnUpdateSales.TabIndex = 4;
		this.btnUpdateSales.Text = "Update Sales";
		this.btnUpdateSales.UseVisualStyleBackColor = true;
		this.btnUpdateSTRs.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnUpdateSTRs;
		location = new System.Drawing.Point(283, 165);
		button7.Location = location;
		this.btnUpdateSTRs.Name = "btnUpdateSTRs";
		System.Windows.Forms.Button button8 = this.btnUpdateSTRs;
		size = new System.Drawing.Size(82, 41);
		button8.Size = size;
		this.btnUpdateSTRs.TabIndex = 5;
		this.btnUpdateSTRs.Text = "Update STRs";
		this.btnUpdateSTRs.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(1, 562);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 10;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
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
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.BackgroundWorker1.WorkerReportsProgress = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1023, 614);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.tabcostPriceUpdate);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCostPriceUpdate";
		this.Text = "frmCostPriceUpdate";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabcostPriceUpdate.ResumeLayout(false);
		this.TabpgCostUpdate.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpSale.ResumeLayout(false);
		this.grpSale.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtIterations).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmCostPriceUpdate_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCostPriceUpdate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "GRN Based Cost Update");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCostPriceUpdate_Load(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmCostPriceUpdate_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void frmCostPriceUpdate_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				DateTime dateTime = default(DateTime);
				DateTime dateTime2 = default(DateTime);
				frmDate_ = dtpFrom.Value;
				toDate_ = Conversions.ToDate(Conversions.ToString(dtpTo.Value.Date) + " 23:59");
				ProgressBar1.Value = 0;
				Button button = (Button)sender;
				if (Operators.CompareString(button.Name, btnUpdateSales.Name, TextCompare: false) == 0)
				{
					UpdateScreen_ = "Sales";
					UpdateGRNBasedCost(frmDate_, toDate_, "Sales");
				}
				else if (Operators.CompareString(button.Name, btnUpdateSTRs.Name, TextCompare: false) == 0)
				{
					UpdateScreen_ = "STR";
					UpdateGRNBasedCost(frmDate_, toDate_, "STR");
				}
				else if (Operators.CompareString(button.Name, btnPhysicalAudit.Name, TextCompare: false) == 0)
				{
					UpdateScreen_ = "Physical";
					UpdateGRNBasedCost(frmDate_, toDate_, "Physical");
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

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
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
		try
		{
			if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFrom.Focus();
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public bool UpdateGRNBasedCost(DateTime FromDate, DateTime ToDate, string UpdateScreen)
	{
		double num = 0.0;
		double num2 = 0.0;
		try
		{
			string text = "";
			if (Operators.CompareString(UpdateScreen, "Sales", TextCompare: false) == 0)
			{
			}
			BackgroundWorker1.RunWorkerAsync();
			if (Operators.CompareString(UpdateScreen, "STR", TextCompare: false) == 0)
			{
				bool flag = true;
			}
			else
			{
				bool flag = false;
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

	public bool DisableAllFields()
	{
		try
		{
			GroupBox2.Enabled = false;
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool EnableAllFields()
	{
		try
		{
			GroupBox2.Enabled = true;
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataTable GetGRNDetails(DateTime FromDate, DateTime ToDate)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(" ");
			stringBuilder.AppendLine(" SELECT      batch_no , invoice_date , invoice_no, Shop_ID          ");
			stringBuilder.AppendLine(" FROM        tblSupplierInvoice     ");
			stringBuilder.AppendLine(" WHERE      (invoice_date between '" + FromDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and '" + ToDate.ToString("yyyy-MM-dd 23:59:59") + "') and Invoice_no <> 'ClosingINV' ");
			stringBuilder.AppendLine(" order by invoice_date");
			DataTable dataTable = new DataTable("GRNDetails");
			return new DAL.DALReports().GetDataTable(stringBuilder.ToString());
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnUpdateSales.Enabled = true;
			btnUpdateSTRs.Enabled = true;
			btnPhysicalAudit.Enabled = true;
			string maxGRNDateFromLog = uDAL.GetMaxGRNDateFromLog(Condition);
			if (!maxGRNDateFromLog.ToUpper().Trim().Equals(""))
			{
				dtpFrom.Value = Conversions.ToDate(Convert.ToDateTime(maxGRNDateFromLog.ToString()).ToString("yyyy-MM-dd hh:mm:ss tt"));
			}
			else
			{
				dtpFrom.Value = CBOCollectionDAL.GetServerDateTime();
			}
			lblDate.Visible = false;
			lblDate.Font = new Font(lblDate.Font.FontFamily, 9f, FontStyle.Bold);
			string strSql = "Select config_value from tblrcmsconfiguration where config_name = 'HO_Number'";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && dataRow[0].ToString().Length > 0 && Information.IsDate(dataRow[0].ToString()))
			{
				lblDate.Text = "Sales have been updated till '" + dataRow[0].ToString() + "' \r\n So this date should be selected as next starting date.";
				lblDate.Visible = true;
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

	private void rdoSTR_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoSTR.Checked)
			{
				btnUpdateSTRs.Enabled = true;
				btnUpdateSales.Enabled = false;
				btnPhysicalAudit.Enabled = false;
				ReSetControls("STR");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void RdoSales_CheckedChanged(object sender, EventArgs e)
	{
		if (RdoSales.Checked)
		{
			btnUpdateSTRs.Enabled = false;
			btnPhysicalAudit.Enabled = false;
			btnUpdateSales.Enabled = true;
			ReSetControls("Sales");
		}
	}

	private void rdoPhysicalAudit_CheckedChanged(object sender, EventArgs e)
	{
		if (rdoPhysicalAudit.Checked)
		{
			btnUpdateSTRs.Enabled = false;
			btnPhysicalAudit.Enabled = true;
			btnUpdateSales.Enabled = false;
		}
	}

	private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
	{
		checked
		{
			try
			{
				BackgroundWorker1.ReportProgress(0, "DisableFormFields");
				BackgroundWorker1.ReportProgress(0, "Fetching GRNs....");
				DataTable gRNDetails = GetGRNDetails(frmDate_, toDate_);
				if (gRNDetails.Rows.Count <= 0)
				{
					BackgroundWorker1.ReportProgress(0, "");
				}
				int num = 1;
				string updateScreen_ = UpdateScreen_;
				double num2 = 0.0;
				double num3 = 0.0;
				bool flag = Operators.CompareString(updateScreen_, "STR", TextCompare: false) == 0;
				foreach (DataRow row in gRNDetails.Rows)
				{
					BackgroundWorker1.ReportProgress(1, "Processing GRN " + num + " of " + gRNDetails.Rows.Count + " | GRN Invoice#: " + row[2].ToString().Trim() + " | Date: " + Strings.Format(RuntimeHelpers.GetObjectValue(row[1]), "dd MMM yyyy hh:mm:ss tt"));
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					string text = "";
					DateTime dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1]));
					switch (updateScreen_)
					{
					case "STR":
						text = "             UPDATE tblstritems       ";
						text += "    Set Cost_price = PInv.WeightedAvgCost        ";
						text += "    FROM         tblstritems INNER JOIN          ";
						text += "    tblstrs AS S ON tblstritems.str_id = S.str_id INNER JOIN     ";
						text += "    tblProductionInventory AS PInv ON tblstritems.Product_Item_ID = PInv.Product_Item_ID     ";
						text = text + "    WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + " ) and   (PInv.Batch_No = '" + row[0].ToString() + "') AND (S.issue_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd 00:00:00") + "')           ";
						break;
					case "Sales":
						text = "   UPDATE tblSalesLineItems     Set avg_Cost = PInv.WeightedAvgCost  , GRNDate = pinv.transaction_date , BatchNo = PInv.Batch_No    FROM         tblSalesLineItems INNER JOIN         tblSales AS S ON tblSalesLineItems.sale_id = S.sale_id AND tblSalesLineItems.shop_id = S.shop_id INNER JOIN       tblProductionInventory AS PInv ON tblSalesLineItems.Product_Item_ID = PInv.Product_Item_ID        WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + ")   and    (PInv.Batch_No = '" + row[0].ToString() + "') AND (S.sale_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd hh:mm:ss tt") + "') ";
						break;
					case "Physical":
						text = "   UPDATE tblphysicalinventoryitems     Set Cost_price = PInv.WeightedAvgCost       FROM         tblphysicalinventoryitems INNER JOIN         tblphysicalinventorychecks AS P ON tblphysicalinventoryitems.pcheck_id = P.pcheck_id AND tblphysicalinventoryitems.shop_id = P.shop_id INNER JOIN       tblProductionInventory AS PInv ON tblphysicalinventoryitems.Product_Item_ID = PInv.Product_Item_ID        WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + ") and    (PInv.Batch_No = '" + row[0].ToString() + "') AND (P.check_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd hh:mm:ss tt") + "')     ";
						break;
					}
					try
					{
						int num4 = 0;
						int num5 = (int)Convert.ToInt64(txtIterations.Value);
						long RecrodAffected;
						while ((num4 <= num5) | (num5 == 0))
						{
							try
							{
								string commandText = text.ToString();
								RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								try
								{
									using StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\CostPriceUpdate.txt");
									streamWriter.WriteLine("From Date:" + frmDate_.ToString("yyyy-MM-dd hh:mm:ss tt") + " To Date:" + toDate_.ToString("yyyy-MM-dd hh:mm:ss tt") + " Grn Date:" + dateTime.ToString("yyyy-MM-dd hh:mm:ss tt") + " Error:" + ex2.Message + "");
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									ProjectData.ClearProjectError();
								}
								if (num5 != 0)
								{
									num4++;
									if (num4 > num5)
									{
										throw ex2;
									}
								}
								ProjectData.ClearProjectError();
								continue;
							}
							break;
						}
						text = "insert into TblLogCost ( FromDate , ToDate , GRNDate , Difference , CurrentDate , IsStr ) Values (  '" + frmDate_.ToString("yyyy-MM-dd hh:mm:ss tt") + "' , '" + toDate_.ToString("yyyy-MM-dd hh:mm:ss tt") + "' , '" + dateTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' , " + Conversions.ToString(num3 - num2) + " , Getdate() , '" + Conversions.ToString(flag) + "' )  ";
						string commandText2 = text.ToString();
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						sqlTransaction.Commit();
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						sqlTransaction.Rollback();
						throw ex6;
					}
					finally
					{
						sqlConnection.Close();
					}
					num++;
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
		}
	}

	private void BackgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		if (Operators.CompareString(e.UserState.ToString(), "DisableFormFields", TextCompare: false) == 0)
		{
			DisableAllFields();
		}
		else if (Operators.CompareString(e.UserState.ToString(), "Fetching GRNs....", TextCompare: false) == 0)
		{
			ProgressBar1.Style = ProgressBarStyle.Marquee;
			ProgressBar1.MarqueeAnimationSpeed = 30;
			Label3.Text = Conversions.ToString(e.UserState);
		}
		else
		{
			Label3.Text = Conversions.ToString(e.UserState);
		}
	}

	private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Error != null)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(e.Error.Message);
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCostPriceUpdate"));
		}
		ProgressBar1.Style = ProgressBarStyle.Continuous;
		ProgressBar1.MarqueeAnimationSpeed = 0;
		ReSetControls();
		EnableAllFields();
	}

	private void btnUpdateSaleBase_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = "";
				text = "select distinct product_item_id,  convert(datetime,convert(nvarchar, s.sale_date,102)) as sale_date  from tblsales s inner join tblSalesLineItems sl on s.shop_id = sl.shop_id  and s.sale_id = sl.sale_id where s.sale_date >= '" + Strings.Format(dtpFromSale.Value, "yyyy-MM-dd") + " 00:00:00' and s.sale_date <= '" + Strings.Format(dtpToSale.Value, "yyyy-MM-dd") + " 23:59:59'  order by convert(datetime,convert(nvarchar, s.sale_date,102)), Product_Item_ID";
				ModUtlGlobalFunctions.ShowProgressBar("Fetching sales against given date range", this);
				DataTable dataTable = new DALReports().GetDataTable(text);
				ModUtlGlobalFunctions.EndProgressBar(this);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Processing  for " + Conversions.ToString(dataTable.Rows.Count) + " Records");
					ProgressBar1.Value = 0;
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
						SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection.Open();
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						frmProgressBar_Dynamic2.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat("Processing  " + Conversions.ToString(num2 + 1), " Records"), " of "), Conversions.ToString(dataTable.Rows.Count)), " Date: "), dataTable.Rows[num2]["sale_date"]), " and Item Id: "), dataTable.Rows[num2]["product_item_id"]));
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("update tblSalesLineItems set avg_Cost = costrate from tblSalesLineItems ss inner join tblsales se on ss.sale_id = se.sale_id  and ss.shop_id = se.shop_id inner join (select distinct tblProductItem.product_item_id,   Isnull(Cost ,tblProductItem.Avg_Cost_Price) as CostRate from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost   FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <= '" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["sale_date"]), "yyyy-MM-dd"), "' and tblProductionInventory.Product_Item_ID = "), dataTable.Rows[num2]["product_item_id"]), " "), " GROUP BY dbo.tblProductionInventory.Product_Item_ID) "), " ) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and "), " latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  "), " Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <= '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["sale_date"]), "yyyy-MM-dd")), "' and tblProductionInventory.Product_Item_ID = "), dataTable.Rows[num2]["product_item_id"]), " "), " GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost "), " ) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id "), " where tblproductItem.Product_item_id = "), dataTable.Rows[num2]["product_item_id"]), ") cc on ss.Product_Item_ID = cc.Product_Item_ID "), " where ss.Product_Item_ID = "), dataTable.Rows[num2]["product_item_id"]), " and convert(datetime,convert(nvarchar, se.sale_date,102)) = '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["sale_date"]), "yyyy-MM-dd")), "'"));
						try
						{
							string commandText = text.ToString();
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							text = "Update tblrcmsconfiguration set config_value = '" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["sale_date"]), "yyyy-MM-dd") + "' where config_name = 'HO_Number' ";
							string commandText2 = text.ToString();
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
							sqlTransaction.Commit();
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
						frmProgressBar_Dynamic2.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Item  ", dataTable.Rows[num2]["product_item_id"]), " has processed.  Row:  "), num2 + 1), "  Total: "), dataTable.Rows.Count), " Date: "), dataTable.Rows[num2]["sale_date"]), " "));
						num2++;
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "Process completed";
					frmProgressBar_Dynamic2.Dispose();
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCostPriceUpdate"));
				ReSetControls();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowInformationMessage(ex4.Message.ToString());
				ProjectData.ClearProjectError();
			}
			finally
			{
			}
		}
	}
}
