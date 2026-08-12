using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class NPaymentTill : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ToDate")]
	private DateTimePicker _ToDate;

	[AccessedThroughProperty("FromDate")]
	private DateTimePicker _FromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("lblLabelWidth")]
	private Label _lblLabelWidth;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("chkIsCanceled")]
	private CheckBox _chkIsCanceled;

	private DataTable mobjDTSales;

	private DataView dvForDeleteButon;

	private NameValueCollection mobjControlList;

	private bool blnShowNoRecordFoundMsg;

	private int mViewableInvoiceCount;

	private int mIntMoveOnRow;

	private DataView Temp;

	internal virtual DateTimePicker ToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToDate = value;
		}
	}

	internal virtual DateTimePicker FromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _FromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FromDate = value;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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
			EventHandler value2 = btnPrint_Click_1;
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

	internal virtual Label lblLabelWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLabelWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLabelWidth = value;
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

	internal virtual CheckBox chkIsCanceled
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsCanceled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsCanceled = value;
		}
	}

	public NPaymentTill()
	{
		base.KeyDown += NPaymentTill_KeyDown;
		base.Load += NPaymentTill_Load;
		__ENCAddToList(this);
		blnShowNoRecordFoundMsg = true;
		mViewableInvoiceCount = 0;
		mIntMoveOnRow = -1;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.NPaymentTill));
		this.ToDate = new System.Windows.Forms.DateTimePicker();
		this.FromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkIsCanceled = new System.Windows.Forms.CheckBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.lblLabelWidth = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.ToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker toDate = this.ToDate;
		System.Drawing.Point location = new System.Drawing.Point(228, 19);
		toDate.Location = location;
		this.ToDate.Name = "ToDate";
		System.Windows.Forms.DateTimePicker toDate2 = this.ToDate;
		System.Drawing.Size size = new System.Drawing.Size(100, 20);
		toDate2.Size = size;
		this.ToDate.TabIndex = 3;
		this.FromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker fromDate = this.FromDate;
		location = new System.Drawing.Point(69, 19);
		fromDate.Location = location;
		this.FromDate.Name = "FromDate";
		System.Windows.Forms.DateTimePicker fromDate2 = this.FromDate;
		size = new System.Drawing.Size(100, 20);
		fromDate2.Size = size;
		this.FromDate.TabIndex = 2;
		this.GroupBox1.Controls.Add(this.chkIsCanceled);
		this.GroupBox1.Controls.Add(this.btnSearch);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 31);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1016, 72);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.chkIsCanceled.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkIsCanceled;
		location = new System.Drawing.Point(354, 36);
		checkBox.Location = location;
		this.chkIsCanceled.Name = "chkIsCanceled";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsCanceled;
		size = new System.Drawing.Size(116, 17);
		checkBox2.Size = size;
		this.chkIsCanceled.TabIndex = 6;
		this.chkIsCanceled.Text = "Canceled Receipts";
		this.chkIsCanceled.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(473, 19);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(91, 43);
		button2.Size = size;
		this.btnSearch.TabIndex = 5;
		this.btnSearch.TabStop = false;
		this.btnSearch.Tag = "";
		this.btnSearch.Text = "Search In&voice";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Label16);
		this.GroupBox3.Controls.Add(this.lblLabelWidth);
		this.GroupBox3.Controls.Add(this.ToDate);
		this.GroupBox3.Controls.Add(this.FromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(12, 13);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(336, 50);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Select Date";
		System.Windows.Forms.Label label = this.Label16;
		location = new System.Drawing.Point(175, 23);
		label.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label2 = this.Label16;
		size = new System.Drawing.Size(47, 15);
		label2.Size = size;
		this.Label16.TabIndex = 6;
		this.Label16.Text = "To Date";
		System.Windows.Forms.Label label3 = this.lblLabelWidth;
		location = new System.Drawing.Point(6, 23);
		label3.Location = location;
		this.lblLabelWidth.Name = "lblLabelWidth";
		System.Windows.Forms.Label label4 = this.lblLabelWidth;
		size = new System.Drawing.Size(57, 15);
		label4.Size = size;
		this.lblLabelWidth.TabIndex = 5;
		this.lblLabelWidth.Text = "Date From";
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.lblTitle;
		location = new System.Drawing.Point(3, 2);
		label5.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label6 = this.lblTitle;
		size = new System.Drawing.Size(643, 24);
		label6.Size = size;
		this.lblTitle.TabIndex = 16;
		this.lblTitle.Text = "B-04 Unscanned NP Bills";
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.GridEX1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(7, 103);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1016, 444);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 14);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GridEX1;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GridEX1.DesignTimeLayout = gridEXLayout;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		location = new System.Drawing.Point(8, 48);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		size = new System.Drawing.Size(1001, 390);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 1;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TabStop = false;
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
		location = new System.Drawing.Point(3, 551);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1022, 53);
		panel2.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnPrint.Image = (System.Drawing.Image)resources.GetObject("btnPrint.Image");
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(911, 2);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrint.TabIndex = 63;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 2);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 58;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 2);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 59;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 2);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 56;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 2);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 60;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 2);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 55;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 2);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 61;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 2);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 54;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 2);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 62;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 2);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 18;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 2);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(1, 2);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(1022, 31);
		panel4.Size = size;
		this.Panel2.TabIndex = 17;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "NPaymentTill";
		this.Text = "NPaymentTill";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		GridEX1.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		GridEX1.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		GridEX1.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
		GridEX1.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
		GridEX1.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
		GridEX1.RootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "GridEX1", GridEX1);
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		switch (Mode)
		{
		case global::Utility.Utility.EnumDataMode.New:
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnFirst.Enabled = true;
			btnLast.Enabled = true;
			btnNew.Enabled = false;
			btnNext.Enabled = true;
			btnPrevious.Enabled = true;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			break;
		case global::Utility.Utility.EnumDataMode.Disabled:
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnNew.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			break;
		}
		if (mobjControlList["btnExport"] == null)
		{
			UiCtrlGridBar1.btnCSV.Enabled = false;
			UiCtrlGridBar1.btnExport.Enabled = false;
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
		try
		{
			switch (Condition)
			{
			case null:
			case "":
				mobjDTSales = NonPaymentTillDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, mViewableInvoiceCount);
				GridEX1.DataSource = mobjDTSales;
				GridEX1.RetrieveStructure();
				ApplyGridSettings();
				Application.DoEvents();
				if (mobjDTSales.Rows.Count > 0)
				{
					mobjDTSales.Constraints.Add(new UniqueConstraint("UK", mobjDTSales.Columns[0], isPrimaryKey: true));
				}
				break;
			case "Search":
				if (chkIsCanceled.Checked)
				{
					mobjDTSales = NonPaymentTillDAL.GetNonPaymentTillinvoices(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "", "", FromDate.Value, ToDate.Value, isCanceled: true);
				}
				else if (!chkIsCanceled.Checked)
				{
					mobjDTSales = NonPaymentTillDAL.GetNonPaymentTillinvoices(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "", "", FromDate.Value, ToDate.Value);
				}
				GridEX1.DataSource = mobjDTSales;
				GridEX1.RetrieveStructure();
				ApplyGridSettings();
				break;
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search", TextCompare: false) == 0)))
			{
				return;
			}
			foreach (GridEXColumn column in GridEX1.RootTable.Columns)
			{
				column.Visible = false;
			}
			GridEX1.RootTable.Columns[8].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			GridEX1.RootTable.Columns[31].Visible = true;
			GridEX1.RootTable.Columns[8].Visible = true;
			GridEX1.RootTable.Columns[8].Width = 150;
			GridEX1.RootTable.Columns[0].Visible = true;
			GridEX1.RootTable.Columns[13].Visible = true;
			GridEX1.RootTable.Columns[28].Visible = true;
			GridEX1.RootTable.Columns[13].FormatString = string.Empty;
			GridEX1.RootTable.Columns[28].FormatString = string.Empty;
			GridEX1.RootTable.Columns[0].FormatString = "";
			GridEX1.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search", TextCompare: false) == 0 && GridEX1.RowCount <= 0) ? true : false)
			{
				if (blnShowNoRecordFoundMsg)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
			else
			{
				double num = 0.0;
				num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[13], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
				GridEX1.GetTotalRow().Cells[13].Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			ApplyGridSettings();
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		GetAllRecords("Search");
		UiCtrlGridBar1.txtGridTitle.Text = string.Format("UnScanned NP Bills ( {0} To {1} )", FromDate.Value.ToString("dd/MMM/yyyy"), ToDate.Value.ToString("dd/MMM/yyyy"));
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		Temp = null;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void NPaymentTill_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.P))
		{
			if (btnPrint.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnPrint_Click_1(btnPrint, e2);
			}
		}
		else if (e.Control & (e.KeyCode == Keys.X))
		{
			Close();
		}
	}

	private void NPaymentTill_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		if (!Information.IsNothing(button))
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
			{
				GridEX1.MoveFirst();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
			{
				GridEX1.MovePrevious();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
			{
				GridEX1.MoveNext();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
			{
				GridEX1.MoveLast();
			}
		}
	}

	private void btnPrint_Click_1(object sender, EventArgs e)
	{
		if (GridEX1.RowCount == 0)
		{
			return;
		}
		bool blnCanExport = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnExport"] == null, false, true));
		bool blnCanPrint = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnPrint"] == null, false, true));
		if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnableSSInvoice")))
		{
			return;
		}
		SaleAndReturn saleAndReturn = new SaleAndReturn();
		int num = Conversions.ToInteger(GridEX1.GetRow().Cells[1].Value);
		saleAndReturn.SaleID = Conversions.ToInteger(GridEX1.GetRow().Cells[0].Value);
		saleAndReturn.Shop.ShopID = num;
		bool flag = true;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
		{
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.InvoiceId = Conversions.ToInteger(GridEX1.GetRow().Cells[0].Value);
			reportViewerFor.ShopId = num;
			reportViewerFor.InvoiceType = "NPBill";
			if (!flag)
			{
				reportViewerFor.Print = true;
			}
			reportViewerFor.ShowDialog();
			reportViewerFor.InvoiceType = "";
			reportViewerFor.Dispose();
		}
		else if (flag)
		{
			NonPaymentTillDAL.proPrintInvoiceNew(saleAndReturn, blnCanPrint, blnCanExport, PrintPreview: true);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
	}
}
