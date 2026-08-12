using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Utility;

namespace Candela;

[DesignerGenerated]
internal class frmSyncTourGuide : Form, IGeneral
{
	private enum EnumAllRecords
	{
		shop_id,
		shop_code,
		TourCode,
		EnteredDate,
		TotalNetSalesInTour,
		TotalTAXInTour
	}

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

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

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("btnSync")]
	private Button _btnSync;

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

	private string shopId;

	private TourGuideModel mobjModel;

	private int intPkId;

	private string strQry;

	public string tokenkey;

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
			_TabControlMOQ = value;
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
			EventHandler value3 = grdAllRecords_SelectionChanged;
			ColumnActionEventHandler value4 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.ColumnButtonClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.ColumnButtonClick += value4;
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
			EventHandler value2 = btnExit_Click_1;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnDelete_Click;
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
			EventHandler value2 = btnSave_Click_1;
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

	internal virtual Button btnSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSync_Click;
			if (_btnSync != null)
			{
				_btnSync.Click -= value2;
			}
			_btnSync = value;
			if (_btnSync != null)
			{
				_btnSync.Click += value2;
			}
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

	public frmSyncTourGuide()
	{
		base.Load += frmSyncTourGuide_Load;
		base.KeyDown += frmDefLocation_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		strQry = string.Empty;
		tokenkey = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSyncTourGuide));
		this.TabControlMOQ = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnSync = new System.Windows.Forms.Button();
		this.btnLoad = new System.Windows.Forms.Button();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblSupplier = new System.Windows.Forms.Label();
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
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabControlMOQ.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControlMOQ.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControlMOQ.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControlMOQ = this.TabControlMOQ;
		System.Drawing.Point location = new System.Drawing.Point(2, 5);
		tabControlMOQ.Location = location;
		this.TabControlMOQ.Name = "TabControlMOQ";
		this.TabControlMOQ.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControlMOQ2 = this.TabControlMOQ;
		System.Drawing.Size size = new System.Drawing.Size(892, 560);
		tabControlMOQ2.Size = size;
		this.TabControlMOQ.TabIndex = 27;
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
		size = new System.Drawing.Size(884, 534);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Tour Guide LN Sync";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 134);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(872, 397);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HeaderFormatStyle.LineAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		this.grdAllRecords.HeaderFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 58);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(872, 333);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnSync);
		this.GroupBox1.Controls.Add(this.btnLoad);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(872, 122);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 33;
		this.GroupBox1.TabStop = false;
		this.btnSync.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnSync;
		location = new System.Drawing.Point(681, 27);
		button.Location = location;
		this.btnSync.Name = "btnSync";
		System.Windows.Forms.Button button2 = this.btnSync;
		size = new System.Drawing.Size(80, 29);
		button2.Size = size;
		this.btnSync.TabIndex = 28;
		this.btnSync.Text = "Sync Data";
		this.btnSync.UseVisualStyleBackColor = true;
		this.btnLoad.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnLoad;
		location = new System.Drawing.Point(595, 27);
		button3.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button4 = this.btnLoad;
		size = new System.Drawing.Size(80, 29);
		button4.Size = size;
		this.btnLoad.TabIndex = 27;
		this.btnLoad.Text = "Load >>>";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(198, 36);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(208, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 26;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		System.Windows.Forms.Label label = this.lblSupplier;
		location = new System.Drawing.Point(27, 41);
		label.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label2 = this.lblSupplier;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblSupplier.TabIndex = 20;
		this.lblSupplier.Text = "Transaction Date";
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
		location = new System.Drawing.Point(0, 568);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(895, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 28;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(838, 4);
		button5.Location = location;
		System.Windows.Forms.Button button6 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button6.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button7 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button7.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.ToolTip1.SetToolTip(this.btnExit, "Exit");
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button8 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button8.Location = location;
		System.Windows.Forms.Button button9 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button9.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button11.Location = location;
		System.Windows.Forms.Button button12 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button12.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button13 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.ToolTip1.SetToolTip(this.btnCancel, "Cancel");
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button14 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button14.Location = location;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button15.Margin = padding;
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
		location = new System.Drawing.Point(529, 4);
		button17.Location = location;
		System.Windows.Forms.Button button18 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button18.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button19 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.ToolTip1.SetToolTip(this.btnDelete, "Delete");
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button20 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button20.Location = location;
		System.Windows.Forms.Button button21 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button21.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button22 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button23.Location = location;
		System.Windows.Forms.Button button24 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button24.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button25 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button25.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.ToolTip1.SetToolTip(this.btnUpdate, "Update");
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button26 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button26.Location = location;
		System.Windows.Forms.Button button27 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button27.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button29 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button29.Location = location;
		System.Windows.Forms.Button button30 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button30.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button31 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button31.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.ToolTip1.SetToolTip(this.btnSave, "Save");
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button32 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button32.Location = location;
		System.Windows.Forms.Button button33 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button33.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.ToolTip1.SetToolTip(this.btnNew, "New");
		this.btnNew.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(872, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 23;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(895, 623);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControlMOQ);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.Name = "frmSyncTourGuide";
		this.Tag = "frmSyncTourGuide";
		this.Text = "Tour Guide LN Sync";
		this.TabControlMOQ.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].Caption = "Total Tax";
			grdAllRecords.RootTable.Columns[4].Caption = "Total Net Sales (Exclusive Tax)";
			grdAllRecords.RootTable.Columns[1].Width = 300;
			grdAllRecords.RootTable.Columns[2].Width = 318;
			grdAllRecords.RootTable.Columns[3].Width = 300;
			grdAllRecords.RootTable.Columns[4].Width = 200;
			grdAllRecords.RootTable.Columns[5].Width = 200;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), ";-"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))), "; "));
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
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
			btnSave.Enabled = false;
			btnNew.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void frmSyncTourGuide_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmDefLocation_KeyDown(object sender, KeyEventArgs e)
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

	private void btnExit_Click_1(object sender, EventArgs e)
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

	private void btnSave_Click_1(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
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

	private void btnDelete_Click(object sender, EventArgs e)
	{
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

	private void btnLoad_Click(object sender, EventArgs e)
	{
		try
		{
			strQry = "select tblDefShops.shop_id,tblDefShops.shop_code,tblTourMaster.TourCode,cast(tblTourMaster.EnteredDate as date) as EnteredDate,Sum(isnull(tblTourMaster.TotalNetSalesInTour,0)) as TotalNetSalesInTour,Sum(isnull(tblTourMaster.TotalTAXInTour,0)) as TotalTAXInTour from tblTourMaster Inner join tblDefShops on tbldefshops.shop_id= tblTourMaster.ShopID where cast(tblTourMaster.EnteredDate as date)='" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd 00:00:00") + "' and TotalNetSalesInTour>0 Group by tblDefShops.shop_id,tblDefShops.shop_code,cast(tblTourMaster.EnteredDate as date),tblTourMaster.TourCode ";
			DataTable dataTable = new DALReports().GetDataTable(strQry);
			grdAllRecords.DataSource = dataTable;
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordFound"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSync_Click(object sender, EventArgs e)
	{
		DALReports dALReports = new DALReports();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LNAuthUser"), "", TextCompare: false) != 0 || ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LNAuthPassword"), "", TextCompare: false) != 0) ? true : false))
				{
					grdAllRecords.UpdateData();
					object obj = (DataTable)grdAllRecords.DataSource;
					List<int> list = new List<int>();
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject((Conversions.ToBoolean(obj == null) || Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null), null, "count", new object[0], null, null, null), 0, TextCompare: false))) ? ((object)true) : ((object)false))))
					{
						foreach (DataRow item in (IEnumerable)NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null))
						{
							list.Add(Conversions.ToInteger(item["shop_id"]));
						}
						list = list.Distinct().ToList();
						int num = list.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							DataRow[] array = (DataRow[])NewLateBinding.LateGet(obj, null, "Select", new object[1] { "shop_id=" + Conversions.ToString(list[num2]) + "" }, null, null, null);
							List<TourGuideDetailModel> list2 = new List<TourGuideDetailModel>();
							mobjModel = new TourGuideModel();
							TourGuideModel tourGuideModel = mobjModel;
							tourGuideModel.SalesOffice = array[0]["shop_code"].ToString();
							tourGuideModel.TransactionEntryDate = Strings.Format(RuntimeHelpers.GetObjectValue(array[0]["EnteredDate"]), "yyyy/MM/dd");
							tourGuideModel.Company = Conversions.ToInteger(ShopDAL.GetShopConfigurationValue(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["shop_id"])), "LNCompanyCode"));
							tourGuideModel.Currency = ShopDAL.GetShopConfigurationValue(Convert.ToInt32(RuntimeHelpers.GetObjectValue(array[0]["shop_id"])), "LNCurrencyCode");
							tourGuideModel = null;
							int num5 = array.Length - 1;
							int num6 = 0;
							while (true)
							{
								int num7 = num6;
								num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								TourGuideDetailModel tourGuideDetailModel = new TourGuideDetailModel();
								tourGuideDetailModel.TransactionReference = array[num6]["TourCode"].ToString();
								tourGuideDetailModel.Amount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(array[num6]["TotalNetSalesInTour"]));
								tourGuideDetailModel.LineAction = "N";
								list2.Add(tourGuideDetailModel);
								num6++;
							}
							mobjModel.Lines = list2;
							string requestUri = global::Utility.Utility.GetSystemConfigurationValue("LNBaseURL") + "auth";
							Token token = new Token();
							token.Username = global::Utility.Utility.GetSystemConfigurationValue("LNAuthUser");
							token.Password = global::Utility.Utility.GetSystemConfigurationValue("LNAuthPassword");
							object obj2 = JsonConvert.SerializeObject(token);
							TokenResult tokenResult = new TokenResult();
							using (HttpClient httpClient = new HttpClient())
							{
								HttpContent content = new StringContent(Conversions.ToString(obj2), Encoding.UTF8, "application/json");
								object result = httpClient.PostAsync(requestUri, content).Result;
								object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(result, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
								object instance = new JavaScriptSerializer();
								object[] array2 = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
								object[] arguments = array2;
								Type[] typeArguments = new Type[1] { typeof(TokenResult) };
								bool[] array3 = new bool[1] { true };
								object obj3 = NewLateBinding.LateGet(instance, null, "Deserialize", arguments, null, typeArguments, array3);
								if (array3[0])
								{
									objectValue = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								tokenResult = (TokenResult)obj3;
								if (tokenResult != null)
								{
									tokenkey = tokenResult.Token;
								}
							}
							using (HttpClient httpClient2 = new HttpClient())
							{
								string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("LNBaseURL");
								string text = "";
								text = systemConfigurationValue + "api/getdata/616/TourGuide";
								object obj4 = JsonConvert.SerializeObject(mobjModel);
								string text2 = obj4.ToString();
								httpClient2.DefaultRequestHeaders.Add("CWS-Token", tokenkey);
								HttpContent content2 = new StringContent(Conversions.ToString(obj4), Encoding.UTF8, "application/json");
								object result2 = httpClient2.PostAsync(text, content2).Result;
								object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(result2, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
								if (!IsValidJson(objectValue2.ToString()))
								{
									string strSql = "insert into tblLNIntegrationErrorLog (documentname,shopid,documentid,message,requestData) values('tblTourMaster'," + Conversions.ToString(list[num2]) + "," + Conversions.ToString(0) + ",'" + objectValue2.ToString().Replace("'", "''") + "','" + text2 + "')";
									dALReports.ExecuteQuery(strSql);
									ModUtlGlobalFunctions.ShowErrorMessage(objectValue2.ToString());
									break;
								}
								int num8 = 1;
								string text3 = "";
								object instance2 = JToken.Parse(Conversions.ToString(objectValue2));
								if (NewLateBinding.LateIndexGet(instance2, new object[1] { "GetDataResponse" }, null) is JArray)
								{
									foreach (object item2 in (IEnumerable)NewLateBinding.LateIndexGet(instance2, new object[1] { "GetDataResponse" }, null))
									{
										object objectValue3 = RuntimeHelpers.GetObjectValue(item2);
										int num9 = 0;
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(NewLateBinding.LateIndexGet(objectValue3, new object[1] { "Updated" }, null)), "No", TextCompare: false) == 0)
										{
											num9++;
										}
										if (num9 > 0)
										{
											num8 = 0;
											break;
										}
									}
									string strSql2 = "insert into tblLNIntegrationLog (documentname,shopid,documentid,message,requestData,completeDataSynced) values('tblTourMaster'," + Conversions.ToString(list[num2]) + "," + Conversions.ToString(0) + ", '" + objectValue2.ToString().Replace("'", "''") + "', '" + text2 + "','" + Conversions.ToString(num8) + "')";
									dALReports.ExecuteQuery(strSql2);
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPDataushSuccess"));
								}
								else
								{
									string strSql3 = "insert into tblLNIntegrationErrorLog (documentname,shopid,documentid,message,requestData) values('tblTourMaster'," + Conversions.ToString(list[num2]) + "," + Conversions.ToString(0) + ", '" + objectValue2.ToString().Replace("'", "''") + "', '" + text2 + "')";
									dALReports.ExecuteQuery(strSql3);
									ModUtlGlobalFunctions.ShowErrorMessage(objectValue2.ToString().Replace("'", "''"));
								}
							}
							num2++;
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGridIsEmpty"));
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPLNConfigErr"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string strSql4 = "insert into tblLNIntegrationErrorLog (documentname,shopid,documentid,message,requestData) values('tblTourMaster',-1,-1,'Candela Exception: " + ex2.Message.Replace("'", "''") + "','')";
				dALReports.ExecuteQuery(strSql4);
				ModUtlGlobalFunctions.ShowErrorMessage("Candela Exception: " + ex2.Message.Replace("'", "''"));
				ProjectData.ClearProjectError();
			}
		}
	}

	public bool IsValidJson(string strInput)
	{
		bool result;
		try
		{
			if (string.IsNullOrWhiteSpace(strInput))
			{
				result = false;
			}
			else
			{
				strInput = strInput.Trim();
				if (((strInput.StartsWith("{") && strInput.EndsWith("}")) || (strInput.StartsWith("[") && strInput.EndsWith("]"))) ? true : false)
				{
					try
					{
						object obj = JToken.Parse(strInput);
						result = true;
					}
					catch (JsonReaderException ex)
					{
						ProjectData.SetProjectError(ex);
						JsonReaderException ex2 = ex;
						Console.WriteLine(ex2.Message);
						result = false;
						ProjectData.ClearProjectError();
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						Console.WriteLine(ex4.ToString());
						result = false;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					result = false;
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		return result;
	}
}
