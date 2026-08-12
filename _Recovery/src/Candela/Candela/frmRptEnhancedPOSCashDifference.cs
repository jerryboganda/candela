using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptEnhancedPOSCashDifference : Form, IGeneral
{
	private enum EnumGrid
	{
		Shop,
		POS,
		POSDateTime,
		System_Cash,
		Physical_Cash,
		Cash_Difference,
		Submitted_Cash,
		OpeningTime,
		ShiftUser
	}

	private enum EnumShopClosing
	{
		Shop,
		Shop_Closing_date,
		Shop_Opening_Date,
		POS_System_cash,
		POS_physical_cash,
		POS_difference,
		Shop_system_cash,
		Shop_physical_cash,
		Shop_difference,
		Total_difference
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("chkHidePOSDetail")]
	private CheckBox _chkHidePOSDetail;

	[AccessedThroughProperty("chkHidePOSSummary")]
	private CheckBox _chkHidePOSSummary;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rdShopClosing")]
	private RadioButton _rdShopClosing;

	[AccessedThroughProperty("rdPOSClosing")]
	private RadioButton _rdPOSClosing;

	[AccessedThroughProperty("chkHideDetail")]
	private CheckBox _chkHideDetail;

	[AccessedThroughProperty("chkNotClosed")]
	private CheckBox _chkNotClosed;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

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

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual CheckBox chkHidePOSDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHidePOSDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHidePOSDetail_CheckedChanged;
			if (_chkHidePOSDetail != null)
			{
				_chkHidePOSDetail.CheckedChanged -= value2;
			}
			_chkHidePOSDetail = value;
			if (_chkHidePOSDetail != null)
			{
				_chkHidePOSDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHidePOSSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHidePOSSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHidePOSSummary_CheckedChanged;
			if (_chkHidePOSSummary != null)
			{
				_chkHidePOSSummary.CheckedChanged -= value2;
			}
			_chkHidePOSSummary = value;
			if (_chkHidePOSSummary != null)
			{
				_chkHidePOSSummary.CheckedChanged += value2;
			}
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual RadioButton rdShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdPOSClosing_CheckedChanged;
			if (_rdShopClosing != null)
			{
				_rdShopClosing.CheckedChanged -= value2;
			}
			_rdShopClosing = value;
			if (_rdShopClosing != null)
			{
				_rdShopClosing.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdPOSClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdPOSClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdPOSClosing_CheckedChanged;
			if (_rdPOSClosing != null)
			{
				_rdPOSClosing.CheckedChanged -= value2;
			}
			_rdPOSClosing = value;
			if (_rdPOSClosing != null)
			{
				_rdPOSClosing.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHideDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideDetail_CheckedChanged;
			if (_chkHideDetail != null)
			{
				_chkHideDetail.CheckedChanged -= value2;
			}
			_chkHideDetail = value;
			if (_chkHideDetail != null)
			{
				_chkHideDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkNotClosed
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNotClosed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNotClosed = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRptEnhancedPOSCashDifference()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.Resize += frmShopSalesReport_Resize;
		__ENCAddToList(this);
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
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkHideDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rdShopClosing = new System.Windows.Forms.RadioButton();
		this.rdPOSClosing = new System.Windows.Forms.RadioButton();
		this.chkHidePOSSummary = new System.Windows.Forms.CheckBox();
		this.chkHidePOSDetail = new System.Windows.Forms.CheckBox();
		this.lstShops = new Candela.uiListControl();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.chkNotClosed = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.SuspendLayout();
		this.dtpFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFrom;
		System.Drawing.Point location = new System.Drawing.Point(39, 19);
		dateTimePicker.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFrom;
		System.Drawing.Size size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpFrom.TabIndex = 29;
		this.dtpTo.CustomFormat = "dd/MM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTo;
		location = new System.Drawing.Point(166, 19);
		dateTimePicker3.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker4.Size = size;
		this.dtpTo.TabIndex = 30;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 37);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(687, 476);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(147, 18);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "_";
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpTo);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(306, 45);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		System.Windows.Forms.Button button = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button2 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnGenerateReport;
		location = new System.Drawing.Point(793, 0);
		button9.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button10 = this.btnGenerateReport;
		size = new System.Drawing.Size(166, 48);
		button10.Size = size;
		this.btnGenerateReport.TabIndex = 10;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.btnGenerateReport);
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
		location = new System.Drawing.Point(0, 550);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 32;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.chkNotClosed);
		this.Panel1.Controls.Add(this.chkHideDetail);
		this.Panel1.Controls.Add(this.GroupBox2);
		this.Panel1.Controls.Add(this.chkHidePOSSummary);
		this.Panel1.Controls.Add(this.chkHidePOSDetail);
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.lstShops);
		System.Windows.Forms.Panel panel4 = this.Panel1;
		location = new System.Drawing.Point(6, 30);
		panel4.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(315, 511);
		panel5.Size = size;
		this.Panel1.TabIndex = 30;
		this.chkHideDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHideDetail;
		location = new System.Drawing.Point(6, 437);
		checkBox.Location = location;
		this.chkHideDetail.Name = "chkHideDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHideDetail;
		size = new System.Drawing.Size(156, 17);
		checkBox2.Size = size;
		this.chkHideDetail.TabIndex = 10;
		this.chkHideDetail.Text = "Show Cash Difference Only";
		this.chkHideDetail.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.rdShopClosing);
		this.GroupBox2.Controls.Add(this.rdPOSClosing);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 450);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(298, 42);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.rdShopClosing.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdShopClosing;
		location = new System.Drawing.Point(3, 14);
		radioButton.Location = location;
		this.rdShopClosing.Name = "rdShopClosing";
		System.Windows.Forms.RadioButton radioButton2 = this.rdShopClosing;
		size = new System.Drawing.Size(147, 17);
		radioButton2.Size = size;
		this.rdShopClosing.TabIndex = 1;
		this.rdShopClosing.Text = "Cash Difference Summary";
		this.rdShopClosing.UseVisualStyleBackColor = true;
		this.rdPOSClosing.AutoSize = true;
		this.rdPOSClosing.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdPOSClosing;
		location = new System.Drawing.Point(156, 15);
		radioButton3.Location = location;
		this.rdPOSClosing.Name = "rdPOSClosing";
		System.Windows.Forms.RadioButton radioButton4 = this.rdPOSClosing;
		size = new System.Drawing.Size(131, 17);
		radioButton4.Size = size;
		this.rdPOSClosing.TabIndex = 0;
		this.rdPOSClosing.TabStop = true;
		this.rdPOSClosing.Text = "Cash Difference Detail";
		this.rdPOSClosing.UseVisualStyleBackColor = true;
		this.chkHidePOSSummary.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHidePOSSummary;
		location = new System.Drawing.Point(6, 416);
		checkBox3.Location = location;
		this.chkHidePOSSummary.Name = "chkHidePOSSummary";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHidePOSSummary;
		size = new System.Drawing.Size(119, 17);
		checkBox4.Size = size;
		this.chkHidePOSSummary.TabIndex = 8;
		this.chkHidePOSSummary.Text = "Hide POS Summary";
		this.chkHidePOSSummary.UseVisualStyleBackColor = true;
		this.chkHidePOSDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHidePOSDetail;
		location = new System.Drawing.Point(6, 393);
		checkBox5.Location = location;
		this.chkHidePOSDetail.Name = "chkHidePOSDetail";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHidePOSDetail;
		size = new System.Drawing.Size(103, 17);
		checkBox6.Size = size;
		this.chkHidePOSDetail.TabIndex = 7;
		this.chkHidePOSDetail.Text = "Hide POS Detail";
		this.chkHidePOSDetail.UseVisualStyleBackColor = true;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(3, 52);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.OnlyActiveShops = false;
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = true;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = true;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(306, 332);
		obj2.Size = size;
		this.lstShops.TabIndex = 3;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(2, 3);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(598, 24);
		label4.Size = size;
		this.Label2.TabIndex = 29;
		this.Label2.Text = "J-02 POS Cash Flow Difference Report";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel6 = this.Panel2;
		location = new System.Drawing.Point(325, 30);
		panel6.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel7 = this.Panel2;
		size = new System.Drawing.Size(694, 518);
		panel7.Size = size;
		this.Panel2.TabIndex = 31;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(690, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
		this.Panel4.Controls.Add(this.Panel2);
		this.Panel4.Controls.Add(this.Panel1);
		this.Panel4.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel8 = this.Panel4;
		location = new System.Drawing.Point(0, 3);
		panel8.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel9 = this.Panel4;
		size = new System.Drawing.Size(1030, 545);
		panel9.Size = size;
		this.Panel4.TabIndex = 33;
		this.chkNotClosed.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkNotClosed;
		location = new System.Drawing.Point(187, 437);
		checkBox7.Location = location;
		this.chkNotClosed.Name = "chkNotClosed";
		System.Windows.Forms.CheckBox checkBox8 = this.chkNotClosed;
		size = new System.Drawing.Size(78, 17);
		checkBox8.Size = size;
		this.chkNotClosed.TabIndex = 11;
		this.chkNotClosed.Text = "Not Closed";
		this.chkNotClosed.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 603);
		this.ClientSize = size;
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Panel3);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmRptEnhancedPOSCashDifference";
		this.Text = "J-02 POS Cash Difference Report";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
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
			lstShops.ConfigureControl();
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

	public void GetAllRecords(string Condition = "")
	{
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
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[2].FormatString = "dd/MMM/yyyy hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].FormatString = "dd/MMM/yyyy hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			grdAllRecords.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
			GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
			gridEXGroup2.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
			grdAllRecords.RootTable.Columns[1].HideWhenGrouped = InheritableBoolean.True;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				lstShops.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFrom.Value, dtpTo.Value) >= 0)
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			Application.DoEvents();
			if (!chkNotClosed.Checked)
			{
				stringBuilder.AppendLine(" SELECT     tblDefShops.shop_code+'-'+tblDefShops.shop_name as [Shop], tblPOSCashManagement.POSCode as [POS], tblPOSCashManagement.POSDate as [Dated],   ");
				stringBuilder.AppendLine("  isnull (tblPOSCashManagement.NetSales , 0 ) + isnull ( tblPOSCashManagement.opening  , 0)  + isnull( tblPOSCashManagement.CashReceived , 0  ) -  isnull( tblPOSCashManagement.CashSkimmed , 0  )  as [System Cash],    ");
				stringBuilder.AppendLine("   tblPOSCashManagement.CashCounted as [Physical Cash], tblPOSCashManagement.CashDifference as [Cash Difference], tblPOSCashManagement.CashSubmitted as [Cash Submitted] ");
				stringBuilder.AppendLine(" , tblPOSCashManagement.OpeningTime as [Opening Time] ,U.User_name [Shift User] ");
				stringBuilder.AppendLine(" FROM         tblPOSCashManagement INNER JOIN  tblDefShops ON tblPOSCashManagement.ShopID = tblDefShops.shop_id  ");
				stringBuilder.AppendLine(" Inner join tblSecurityUser U on tblPOSCashManagement.UserId = U.User_Id ");
				stringBuilder.AppendLine(" WHERE  ");
				stringBuilder.AppendLine("  CONVERT(datetime, LEFT(tblPOSCashManagement.POSDate, 11)) between CONVERT(DATETIME, '" + dtpFrom.Value.ToString("yyyy/MM/dd") + "', 102) AND CONVERT(DATETIME, '" + dtpTo.Value.ToString("yyyy/MM/dd") + "', 102)  ");
				if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" AND (tblDefShops.shop_id IN (" + lstShops.SelectedIDs + ")) ");
				}
				stringBuilder.AppendLine(" ORDER BY dbo.tblDefShops.shop_code ");
			}
			else
			{
				stringBuilder.AppendLine("SELECT     tbldefshops.shop_code+'-'+tblDefShops.shop_name as [Shop], Null as [POS], Null AS [Dated], Null as [System Cash], Null as [Physical Cash], Null as [Cash Difference], ");
				stringBuilder.AppendLine(" Null AS [Shop System Cash], Null AS [Shop Physical Cash], ");
				stringBuilder.AppendLine(" Null AS [Cash Submitted], Null as [Opening Time], Null as [Shift User] ");
				stringBuilder.AppendLine(" FROM  tblDefShops   WHERE 1=1 ");
				stringBuilder.AppendLine(" And Shop_ID not in (Select shopid from tblPOSCashManagement where (CONVERT(datetime, LEFT(tblPOSCashManagement.POSDate, 11)) BETWEEN CONVERT(DATETIME, '" + dtpFrom.Value.ToString("yyyy/MM/dd") + "', 102) AND CONVERT(DATETIME, '" + dtpTo.Value.ToString("yyyy/MM/dd") + "', 102)) )");
				if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" AND (tblDefShops.shop_id IN (" + lstShops.SelectedIDs + ")) ");
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			records.Columns["Cash Difference"].Expression = "isnull([Physical Cash],0) - isnull([System Cash],0)";
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			if (records.Rows.Count > 0)
			{
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			Application.DoEvents();
			UiCtrlGridBar1.txtGridTitle.Text = "POS Cash Difference Report Dated (" + dtpFrom.Value.ToString("dd/MMM/yyyy") + " to " + dtpTo.Value.ToString("dd/MMM/yyyy") + " )";
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom, 30))
			{
				dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
			}
			dtpTo.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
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
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (rdShopClosing.Checked)
			{
				ShowShopClosingReult();
				ApplyShopClosingGridSettings();
			}
			else
			{
				ShowResult();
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

	private void chkHidePOSSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount > 0 && grdAllRecords.RootTable.Groups.Count > 0 && grdAllRecords.RootTable.Groups[0].Column.Index == 0)
		{
			if (chkHidePOSSummary.Checked)
			{
				grdAllRecords.RootTable.Groups[0].Collapse();
			}
			else
			{
				grdAllRecords.RootTable.Groups[0].Expand();
			}
		}
	}

	private void chkHidePOSDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount > 0 && grdAllRecords.RootTable.Groups.Count > 1 && grdAllRecords.RootTable.Groups[1].Column.Index == 1)
		{
			if (chkHidePOSDetail.Checked)
			{
				grdAllRecords.RootTable.Groups[1].Collapse();
				return;
			}
			chkHidePOSSummary.Checked = false;
			grdAllRecords.RootTable.Groups[1].Expand();
		}
	}

	public void ShowShopClosingReult()
	{
		try
		{
			string empty = string.Empty;
			if (!chkNotClosed.Checked)
			{
				empty = "SELECT     tbldefshops.shop_code+'-'+tblDefShops.shop_name as [Shop],tblShopCashManagement.Start_Time as [Shop Opening Date], tblShopCashManagement.End_time AS [Shop Closing Date], tblposclosing.[POS System Cash],tblposclosing.[POS Physical Cash],tblposclosing.[POS Difference],  tblShopCashManagement.System_cash AS [Shop System Cash], tblShopCashManagement.Physical_cash AS [Shop Physical Cash],  tblShopCashManagement.Difference AS [Shop Difference],tblposclosing.[POS Difference]+tblShopCashManagement.Difference as [Total Difference]  FROM         tblShopCashManagement INNER JOIN  tblDefShops ON tblShopCashManagement.shopid = tblDefShops.shop_id  inner join (SELECT    SUM(ISNULL(tblPOSCashManagement.NetSales, 0) + ISNULL(tblPOSCashManagement.Opening, 0) + ISNULL(tblPOSCashManagement.CashReceived,  0) - ISNULL(tblPOSCashManagement.CashSkimmed, 0)) AS [POS System Cash], SUM(tblPOSCashManagement.CashCounted) AS [POS Physical Cash],  SUM(tblPOSCashManagement.CashDifference) AS [POS Difference], tblPOSCashManagement.ShopID,  tblPOSCashManagement.ShopClosingID  FROM tblPOSCashManagement WHERE 1=1 ";
				if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0)
				{
					empty = empty + " AND (tblPOSCashManagement.shopid IN (" + lstShops.SelectedIDs + ")) ";
				}
				empty = empty + " GROUP BY tblPOSCashManagement.ShopID, tblPOSCashManagement.ShopClosingID) as tblposclosing  on tblShopCashManagement.shopid=tblposclosing.ShopID and tblShopCashManagement.Shopcashid=tblposclosing.ShopClosingID  WHERE     (CONVERT(datetime, LEFT(tblShopCashManagement.End_time, 11)) BETWEEN CONVERT(DATETIME, '" + dtpFrom.Value.ToString("yyyy/MM/dd") + "', 102) AND CONVERT(DATETIME, '" + dtpTo.Value.ToString("yyyy/MM/dd") + "', 102)) AND (tblShopCashManagement.Close_status = 'True') ";
				if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0)
				{
					empty = empty + " AND (tbldefshops.shop_id IN (" + lstShops.SelectedIDs + ")) ";
				}
			}
			else
			{
				empty = "SELECT     tbldefshops.shop_code+'-'+tblDefShops.shop_name as [Shop], Null as [Shop Opening Date], Null AS [Shop Closing Date], Null as [POS System Cash], Null as [POS Physical Cash], Null as [POS Difference],  Null AS [Shop System Cash], Null AS [Shop Physical Cash],  Null AS [Shop Difference], Null as [POS Difference], Null as [Total Difference]  FROM   tblDefShops   WHERE 1=1 ";
				empty = empty + " And Shop_ID not in (Select shopid from tblShopCashManagement where (CONVERT(datetime, LEFT(tblShopCashManagement.End_time, 11)) BETWEEN CONVERT(DATETIME, '" + dtpFrom.Value.ToString("yyyy/MM/dd") + "', 102) AND CONVERT(DATETIME, '" + dtpTo.Value.ToString("yyyy/MM/dd") + "', 102)) AND (tblShopCashManagement.Close_status = 'True') )";
				if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0)
				{
					empty = empty + " AND (tblDefShops.shop_id IN (" + lstShops.SelectedIDs + ")) ";
				}
			}
			DataTable records = new ShopSalesReportDAL().GetRecords(empty);
			records.Columns["POS Difference"].Expression = "isnull([POS Physical Cash],0)- isnull([POS System Cash],0)";
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			if (records.Rows.Count > 0)
			{
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	public void ApplyShopClosingGridSettings()
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdallrecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			grdAllRecords.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
			chkHideDetail_CheckedChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdPOSClosing_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdShopClosing.Checked)
			{
				chkHidePOSDetail.Enabled = false;
				chkHidePOSSummary.Enabled = false;
				chkHideDetail.Enabled = true;
			}
			else if (rdPOSClosing.Checked)
			{
				chkHidePOSSummary.Enabled = true;
				chkHidePOSDetail.Enabled = true;
				chkHideDetail.Enabled = false;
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

	private void chkHideDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource != null)
			{
				if (chkHideDetail.Checked)
				{
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
					grdAllRecords.RootTable.Columns[6].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[4].Visible = true;
					grdAllRecords.RootTable.Columns[3].Visible = true;
					grdAllRecords.RootTable.Columns[7].Visible = true;
					grdAllRecords.RootTable.Columns[6].Visible = true;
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
