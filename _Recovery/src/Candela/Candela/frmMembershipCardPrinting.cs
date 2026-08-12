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
public class frmMembershipCardPrinting : Form, IGeneral
{
	private enum EnumGridMembershipCardsPrinting
	{
		MemberId,
		MemberNo,
		MemberName,
		ShopName,
		MemberNumberString,
		StartDate,
		ExpiryDate,
		FieldName,
		Status,
		Flag,
		ShopID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMemberCardsPrinting")]
	private TabControl _TabMemberCardsPrinting;

	[AccessedThroughProperty("TabPgCustomerCardPrint")]
	private TabPage _TabPgCustomerCardPrint;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkDisplayAllMembers")]
	private CheckBox _chkDisplayAllMembers;

	[AccessedThroughProperty("cmdSearch")]
	private Button _cmdSearch;

	[AccessedThroughProperty("cmdReset")]
	private Button _cmdReset;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("lblMemebershipNo")]
	private Label _lblMemebershipNo;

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

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("ChkSelectAll")]
	private CheckBox _ChkSelectAll;

	[AccessedThroughProperty("chkIncludeExpiredMembers")]
	private CheckBox _chkIncludeExpiredMembers;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnCardPrint")]
	private ToolStripMenuItem _btnCardPrint;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	internal virtual TabControl TabMemberCardsPrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemberCardsPrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMemberCardsPrinting = value;
		}
	}

	internal virtual TabPage TabPgCustomerCardPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerCardPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerCardPrint = value;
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

	internal virtual CheckBox chkDisplayAllMembers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDisplayAllMembers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDisplayAllMembers_CheckedChanged;
			if (_chkDisplayAllMembers != null)
			{
				_chkDisplayAllMembers.CheckedChanged -= value2;
			}
			_chkDisplayAllMembers = value;
			if (_chkDisplayAllMembers != null)
			{
				_chkDisplayAllMembers.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button cmdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdSearch_Click;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click -= value2;
			}
			_cmdSearch = value;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click += value2;
			}
		}
	}

	internal virtual Button cmdReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdReset_Click;
			if (_cmdReset != null)
			{
				_cmdReset.Click -= value2;
			}
			_cmdReset = value;
			if (_cmdReset != null)
			{
				_cmdReset.Click += value2;
			}
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode_GetCustomer;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode = value;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer += obj;
			}
		}
	}

	internal virtual Label lblMemebershipNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemebershipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemebershipNo = value;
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

	internal virtual CheckBox ChkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkSelectAll_CheckedChanged;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged -= value2;
			}
			_ChkSelectAll = value;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkIncludeExpiredMembers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeExpiredMembers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIncludeExpiredMembers_CheckedChanged;
			if (_chkIncludeExpiredMembers != null)
			{
				_chkIncludeExpiredMembers.CheckedChanged -= value2;
			}
			_chkIncludeExpiredMembers = value;
			if (_chkIncludeExpiredMembers != null)
			{
				_chkIncludeExpiredMembers.CheckedChanged += value2;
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
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCardPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCardPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rptPrint_Click1;
			if (_btnCardPrint != null)
			{
				_btnCardPrint.Click -= value2;
			}
			_btnCardPrint = value;
			if (_btnCardPrint != null)
			{
				_btnCardPrint.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMembershipCardPrinting()
	{
		base.Resize += frmEmployeeType_Resize;
		base.Load += frmCustomerReceipt_Load;
		base.Activated += frmCustomerReceipt_Activated;
		base.KeyDown += frmCustomerReceipt_KeyDown;
		base.FormClosing += frmMembershipCardPrinting_FormClosing;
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
		this.TabMemberCardsPrinting = new System.Windows.Forms.TabControl();
		this.TabPgCustomerCardPrint = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkSelectAll = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkIncludeExpiredMembers = new System.Windows.Forms.CheckBox();
		this.lblMemebershipNo = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.cmdReset = new System.Windows.Forms.Button();
		this.chkDisplayAllMembers = new System.Windows.Forms.CheckBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCardPrint = new System.Windows.Forms.ToolStripMenuItem();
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
		this.TabMemberCardsPrinting.SuspendLayout();
		this.TabPgCustomerCardPrint.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabMemberCardsPrinting.Controls.Add(this.TabPgCustomerCardPrint);
		System.Windows.Forms.TabControl tabMemberCardsPrinting = this.TabMemberCardsPrinting;
		System.Drawing.Point location = new System.Drawing.Point(1, -1);
		tabMemberCardsPrinting.Location = location;
		System.Windows.Forms.TabControl tabMemberCardsPrinting2 = this.TabMemberCardsPrinting;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMemberCardsPrinting2.Margin = margin;
		this.TabMemberCardsPrinting.Name = "TabMemberCardsPrinting";
		System.Windows.Forms.TabControl tabMemberCardsPrinting3 = this.TabMemberCardsPrinting;
		location = new System.Drawing.Point(0, 0);
		tabMemberCardsPrinting3.Padding = location;
		this.TabMemberCardsPrinting.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberCardsPrinting4 = this.TabMemberCardsPrinting;
		System.Drawing.Size size = new System.Drawing.Size(1021, 555);
		tabMemberCardsPrinting4.Size = size;
		this.TabMemberCardsPrinting.TabIndex = 0;
		this.TabPgCustomerCardPrint.Controls.Add(this.GroupBox2);
		this.TabPgCustomerCardPrint.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerCardPrint = this.TabPgCustomerCardPrint;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerCardPrint.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerCardPrint2 = this.TabPgCustomerCardPrint;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerCardPrint2.Margin = margin;
		this.TabPgCustomerCardPrint.Name = "TabPgCustomerCardPrint";
		System.Windows.Forms.TabPage tabPgCustomerCardPrint3 = this.TabPgCustomerCardPrint;
		size = new System.Drawing.Size(1013, 529);
		tabPgCustomerCardPrint3.Size = size;
		this.TabPgCustomerCardPrint.TabIndex = 0;
		this.TabPgCustomerCardPrint.Text = "Membership Cards Printing";
		this.TabPgCustomerCardPrint.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.ChkSelectAll);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 48);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 477);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox chkSelectAll = this.ChkSelectAll;
		location = new System.Drawing.Point(888, 16);
		chkSelectAll.Location = location;
		this.ChkSelectAll.Name = "ChkSelectAll";
		System.Windows.Forms.CheckBox chkSelectAll2 = this.ChkSelectAll;
		size = new System.Drawing.Size(110, 17);
		chkSelectAll2.Size = size;
		this.ChkSelectAll.TabIndex = 7;
		this.ChkSelectAll.Text = "Select All for Print";
		this.ChkSelectAll.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(10, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(990, 431);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(877, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.chkIncludeExpiredMembers);
		this.GroupBox1.Controls.Add(this.lblMemebershipNo);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox1.Controls.Add(this.cmdSearch);
		this.GroupBox1.Controls.Add(this.cmdReset);
		this.GroupBox1.Controls.Add(this.chkDisplayAllMembers);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 44);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkIncludeExpiredMembers;
		location = new System.Drawing.Point(810, 15);
		checkBox.Location = location;
		this.chkIncludeExpiredMembers.Name = "chkIncludeExpiredMembers";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIncludeExpiredMembers;
		size = new System.Drawing.Size(185, 17);
		checkBox2.Size = size;
		this.chkIncludeExpiredMembers.TabIndex = 5;
		this.chkIncludeExpiredMembers.Text = "Include expired membership";
		this.chkIncludeExpiredMembers.UseVisualStyleBackColor = true;
		this.lblMemebershipNo.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMemebershipNo;
		location = new System.Drawing.Point(8, 18);
		label.Location = location;
		this.lblMemebershipNo.Name = "lblMemebershipNo";
		System.Windows.Forms.Label label2 = this.lblMemebershipNo;
		size = new System.Drawing.Size(81, 13);
		label2.Size = size;
		this.lblMemebershipNo.TabIndex = 0;
		this.lblMemebershipNo.Text = "Membership No";
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(98, 14);
		obj2.Location = location;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(168, 20);
		obj3.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 1;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		System.Windows.Forms.Button button = this.cmdSearch;
		location = new System.Drawing.Point(306, 11);
		button.Location = location;
		this.cmdSearch.Name = "cmdSearch";
		System.Windows.Forms.Button button2 = this.cmdSearch;
		size = new System.Drawing.Size(72, 26);
		button2.Size = size;
		this.cmdSearch.TabIndex = 2;
		this.cmdSearch.Tag = "HideText";
		this.cmdSearch.Text = "Search";
		this.cmdSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.cmdReset;
		location = new System.Drawing.Point(388, 11);
		button3.Location = location;
		this.cmdReset.Name = "cmdReset";
		System.Windows.Forms.Button button4 = this.cmdReset;
		size = new System.Drawing.Size(72, 26);
		button4.Size = size;
		this.cmdReset.TabIndex = 3;
		this.cmdReset.Tag = "HideText";
		this.cmdReset.Text = "Reset";
		this.cmdReset.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDisplayAllMembers;
		location = new System.Drawing.Point(678, 15);
		checkBox3.Location = location;
		this.chkDisplayAllMembers.Name = "chkDisplayAllMembers";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDisplayAllMembers;
		size = new System.Drawing.Size(126, 17);
		checkBox4.Size = size;
		this.chkDisplayAllMembers.TabIndex = 4;
		this.chkDisplayAllMembers.Text = "Display All Members";
		this.chkDisplayAllMembers.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1022, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(616, 4);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnCardPrint });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Card Print With Bardcode";
		this.btnCardPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnCardPrint.Name = "btnCardPrint";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCardPrint;
		size = new System.Drawing.Size(207, 22);
		toolStripMenuItem.Size = size;
		this.btnCardPrint.Text = "Card Print Without BarCode";
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 6;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 3;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 0;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 1;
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
		this.btnNew.TabIndex = 2;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberCardsPrinting);
		this.KeyPreview = true;
		this.Name = "frmMembershipCardPrinting";
		this.Text = "Membership Card Printing";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabMemberCardsPrinting.ResumeLayout(false);
		this.TabPgCustomerCardPrint.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[3].Width = 160;
			grdAllRecords.RootTable.Columns[2].Width = 180;
			grdAllRecords.RootTable.Columns[5].Width = 120;
			grdAllRecords.RootTable.Columns[6].Width = 120;
			grdAllRecords.RootTable.Columns[8].Width = 120;
			grdAllRecords.RootTable.Columns[9].Width = 60;
			grdAllRecords.RootTable.Columns[1].Width = 120;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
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
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			if (mobjControlList["btnPrint"] != null)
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
		try
		{
			mobjModel = new Customer();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			mobjModel = new Customer();
			Customer customer = mobjModel;
			customer.Shop.ShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
			customer.MemberID = UiCtrlCustomerCode.CustomerID;
			customer.MemberNo = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(Strings.Mid(UiCtrlCustomerCode.Text, 5, 6))));
			customer.OnlyApplied = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), string.Empty, TextCompare: false) == 0, true, false));
			if (chkIncludeExpiredMembers.Checked)
			{
				customer.ShowExpired = true;
			}
			else
			{
				customer.ShowExpired = false;
			}
			customer = null;
			DataTable all = new CustomerDAL().GetAll(mobjModel);
			grdAllRecords.DataSource = all;
			grdAllRecords.ClearStructure();
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddEmployeeTypeListToHashTable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mobjModel = null;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool flag = false;
		try
		{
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			UiCtrlCustomerCode.Text = string.Empty;
			chkDisplayAllMembers.Checked = false;
			GetAllRecords();
			UiCtrlCustomerCode.Focus();
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				btnCardPrint.Visible = true;
			}
			else
			{
				btnCardPrint.Visible = false;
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
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
			if (dataTable == null)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoChangeInGridValidation"));
			}
			if (MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgMemberCardPrConfirm"), "Customer Card Printing", MessageBoxButtons.YesNo) == DialogResult.Yes && UpdateStatus())
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
			}
			if (chkDisplayAllMembers.Checked)
			{
				GetAllRecords("All Members");
			}
			else
			{
				GetAllRecords();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool UpdateStatus()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
				int count = dataTable.Rows.Count;
				ArrayList arrayList = new ArrayList();
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(dataTable.Rows[num2][9]))
					{
						arrayList.Add(dataTable.Rows[num2][0].ToString() + "&" + dataTable.Rows[num2][10].ToString());
					}
					num2++;
				}
				mobjModel = new Customer();
				Customer customer = mobjModel;
				customer.ActivityLog.ShopID = -1;
				customer.ActivityLog.ScreenTitle = Text;
				customer.ActivityLog.LogGroup = "Customer Club";
				customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				customer = null;
				if (!global::Utility.Utility.blnIsLoyaltyClubOn && new CustomerDAL().Update_CustomerCardPrint(mobjModel, arrayList))
				{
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
	}

	private void PrintReport(string condition = " ")
	{
		DALReports dALReports = new DALReports();
		try
		{
			if (grdAllRecords.RecordCount <= 0)
			{
				return;
			}
			string strSql = "Delete From tblTempSelection";
			dALReports.ExecuteQuery(strSql);
			string left = "";
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			int num = 0;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Conversions.ToBoolean(dataTable.Rows[num][9].ToString()))
				{
					long num2 = Conversions.ToLong(dataTable.Rows[num][0].ToString());
					string text = dataTable.Rows[num][1].ToString();
					int num3 = Conversions.ToInteger(dataTable.Rows[num][10].ToString());
					left = Conversions.ToString(num2) + text;
					strSql = "Insert into tblTempSelection values('" + text + "'," + Conversions.ToString(num2) + "," + Conversions.ToString(num3) + ")";
					dALReports.ExecuteQuery(strSql);
				}
				num = checked(num + 1);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMemberSelected"));
				return;
			}
			FunAddReportPramaters(condition);
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters(string condition = " ")
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "BarCode", TextCompare: false) == 0)
			{
				hashtable.Add("ReportPath", "\\Customer Reports\\rptMembershipCards.rpt");
			}
			else
			{
				hashtable.Add("ReportPath", "\\Loyalty Club Reports\\LCMemberCards.rpt");
			}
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
			throw ex2;
		}
	}

	private void frmMembershipCardPrinting_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmEmployeeType_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerReceipt_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerReceipt_Activated(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				grdAllRecords_SelectionChanged(null, null);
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
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
	}

	private void frmCustomerReceipt_KeyDown(object sender, KeyEventArgs e)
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
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if ((e.Control & (e.KeyCode == Keys.P)) || e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Membership Cards Printing");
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

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
	{
	}

	private void BtnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			PrintReport();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkDisplayAllMembers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlCustomerCode.Text = string.Empty;
			if (chkDisplayAllMembers.Checked)
			{
				GetAllRecords("All Members");
			}
			else
			{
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

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMemberProvidedForSearch"));
			}
			else
			{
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

	private void cmdReset_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkSelectAll.Checked)
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[9].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[9].Value = false;
					gridEXRow2.EndEdit();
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

	private void chkIncludeExpiredMembers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			chkDisplayAllMembers_CheckedChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		PrintReport("BarCode");
	}

	private void rptPrint_Click1(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			PrintReport();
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
