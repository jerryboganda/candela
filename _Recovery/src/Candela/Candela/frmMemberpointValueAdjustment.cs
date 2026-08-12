using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class frmMemberpointValueAdjustment : Form, IGeneral
{
	private enum EnumMemberPoints
	{
		ID,
		CustomerID,
		CustomerShopID,
		CustomerCode,
		CustomerName,
		ShopName,
		Earnedpoints,
		EarnedPointValue,
		Earning_Datetime,
		Remarks
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabMemberPointsAdjustments")]
	private TabControl _tabMemberPointsAdjustments;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txt1PointPrice")]
	private TextBox _txt1PointPrice;

	[AccessedThroughProperty("lbl1PointPrice")]
	private Label _lbl1PointPrice;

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

	[AccessedThroughProperty("txtValue")]
	private TextBox _txtValue;

	[AccessedThroughProperty("lblValue")]
	private Label _lblValue;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("txtPoints")]
	private TextBox _txtPoints;

	[AccessedThroughProperty("lblPoints")]
	private Label _lblPoints;

	[AccessedThroughProperty("lblGroupPolicy")]
	private Label _lblGroupPolicy;

	[AccessedThroughProperty("CboGroupPolicy")]
	private ComboBox _CboGroupPolicy;

	[AccessedThroughProperty("dtpDateTime")]
	private DateTimePicker _dtpDateTime;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	private NameValueCollection mobjControlList;

	private MemberPointsCustomers mobjModel;

	private int intPkId;

	private int shopID;

	private int customerID;

	internal virtual TabControl tabMemberPointsAdjustments
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabMemberPointsAdjustments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabMemberPointsAdjustments = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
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

	internal virtual TextBox txt1PointPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt1PointPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPoints_KeyPress;
			EventHandler value3 = txtPoints_LostFocus;
			if (_txt1PointPrice != null)
			{
				_txt1PointPrice.KeyPress -= value2;
				_txt1PointPrice.LostFocus -= value3;
			}
			_txt1PointPrice = value;
			if (_txt1PointPrice != null)
			{
				_txt1PointPrice.KeyPress += value2;
				_txt1PointPrice.LostFocus += value3;
			}
		}
	}

	internal virtual Label lbl1PointPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl1PointPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl1PointPrice = value;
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

	internal virtual TextBox txtValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPoints_KeyPress;
			EventHandler value3 = txtValue_LostFocus;
			if (_txtValue != null)
			{
				_txtValue.KeyPress -= value2;
				_txtValue.LostFocus -= value3;
			}
			_txtValue = value;
			if (_txtValue != null)
			{
				_txtValue.KeyPress += value2;
				_txtValue.LostFocus += value3;
			}
		}
	}

	internal virtual Label lblValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblValue = value;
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

	internal virtual TextBox txtPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPoints_LostFocus;
			KeyPressEventHandler value3 = txtPoints_KeyPress1;
			if (_txtPoints != null)
			{
				_txtPoints.LostFocus -= value2;
				_txtPoints.KeyPress -= value3;
			}
			_txtPoints = value;
			if (_txtPoints != null)
			{
				_txtPoints.LostFocus += value2;
				_txtPoints.KeyPress += value3;
			}
		}
	}

	internal virtual Label lblPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPoints = value;
		}
	}

	internal virtual Label lblGroupPolicy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupPolicy = value;
		}
	}

	internal virtual ComboBox CboGroupPolicy
	{
		[DebuggerNonUserCode]
		get
		{
			return _CboGroupPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CboGroupPolicy_SelectedIndexChanged;
			if (_CboGroupPolicy != null)
			{
				_CboGroupPolicy.SelectedIndexChanged -= value2;
			}
			_CboGroupPolicy = value;
			if (_CboGroupPolicy != null)
			{
				_CboGroupPolicy.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDateTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDateTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDateTime = value;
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

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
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

	[DebuggerNonUserCode]
	public frmMemberpointValueAdjustment()
	{
		base.FormClosing += frmMemberpointValueAdjustment_FormClosing;
		base.Resize += frmMemberpointValueAdjustment_Resize;
		base.Load += frmMemberpointValueAdjustment_Load;
		base.Activated += frmMemberpointValueAdjustment_Activated;
		base.KeyDown += frmMemberpointValueAdjustment_KeyDown;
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
		this.tabMemberPointsAdjustments = new System.Windows.Forms.TabControl();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.dtpDateTime = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblGroupPolicy = new System.Windows.Forms.Label();
		this.CboGroupPolicy = new System.Windows.Forms.ComboBox();
		this.lblPoints = new System.Windows.Forms.Label();
		this.txtPoints = new System.Windows.Forms.TextBox();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txt1PointPrice = new System.Windows.Forms.TextBox();
		this.lbl1PointPrice = new System.Windows.Forms.Label();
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
		this.tabMemberPointsAdjustments.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabMemberPointsAdjustments.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.tabMemberPointsAdjustments;
		System.Drawing.Point location = new System.Drawing.Point(-2, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabMemberPointsAdjustments;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabMemberPointsAdjustments.Name = "tabMemberPointsAdjustments";
		System.Windows.Forms.TabControl tabControl3 = this.tabMemberPointsAdjustments;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabMemberPointsAdjustments.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabMemberPointsAdjustments;
		System.Drawing.Size size = new System.Drawing.Size(1028, 545);
		tabControl4.Size = size;
		this.tabMemberPointsAdjustments.TabIndex = 0;
		this.TabPage2.BackColor = System.Drawing.Color.Transparent;
		this.TabPage2.Controls.Add(this.GroupBox7);
		this.TabPage2.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage2;
		size = new System.Drawing.Size(1020, 519);
		tabPage2.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Member Points Adjustment";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(3, 180);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(1016, 336);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1014, 310);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(996, 25);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 6;
		this.UiCtrlGridBar.TabStop = false;
		this.GroupBox6.Controls.Add(this.GroupBox1);
		this.GroupBox6.Controls.Add(this.dtpDateTime);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.lblGroupPolicy);
		this.GroupBox6.Controls.Add(this.CboGroupPolicy);
		this.GroupBox6.Controls.Add(this.lblPoints);
		this.GroupBox6.Controls.Add(this.txtPoints);
		this.GroupBox6.Controls.Add(this.txtValue);
		this.GroupBox6.Controls.Add(this.lblValue);
		this.GroupBox6.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox6.Controls.Add(this.txtCustomerName);
		this.GroupBox6.Controls.Add(this.Label3);
		this.GroupBox6.Controls.Add(this.txt1PointPrice);
		this.GroupBox6.Controls.Add(this.lbl1PointPrice);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 180);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox1.Controls.Add(this.txtRemarks);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(247, 43);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(267, 132);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 99;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Remarks";
		this.txtRemarks.BackColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(6, 16);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(255, 109);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 98;
		this.dtpDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDateTime;
		location = new System.Drawing.Point(114, 154);
		dateTimePicker.Location = location;
		this.dtpDateTime.Name = "dtpDateTime";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDateTime;
		size = new System.Drawing.Size(128, 20);
		dateTimePicker2.Size = size;
		this.dtpDateTime.TabIndex = 96;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(13, 154);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label1.TabIndex = 95;
		this.Label1.Text = "Date";
		this.lblGroupPolicy.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblGroupPolicy;
		location = new System.Drawing.Point(8, 51);
		label3.Location = location;
		this.lblGroupPolicy.Name = "lblGroupPolicy";
		System.Windows.Forms.Label label4 = this.lblGroupPolicy;
		size = new System.Drawing.Size(67, 13);
		label4.Size = size;
		this.lblGroupPolicy.TabIndex = 44;
		this.lblGroupPolicy.Text = "Group Policy";
		this.CboGroupPolicy.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cboGroupPolicy = this.CboGroupPolicy;
		location = new System.Drawing.Point(114, 44);
		cboGroupPolicy.Location = location;
		this.CboGroupPolicy.Name = "CboGroupPolicy";
		System.Windows.Forms.ComboBox cboGroupPolicy2 = this.CboGroupPolicy;
		size = new System.Drawing.Size(128, 21);
		cboGroupPolicy2.Size = size;
		this.CboGroupPolicy.TabIndex = 91;
		this.lblPoints.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblPoints;
		location = new System.Drawing.Point(11, 76);
		label5.Location = location;
		this.lblPoints.Name = "lblPoints";
		System.Windows.Forms.Label label6 = this.lblPoints;
		size = new System.Drawing.Size(36, 13);
		label6.Size = size;
		this.lblPoints.TabIndex = 42;
		this.lblPoints.Text = "Points";
		this.txtPoints.BackColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.TextBox textBox3 = this.txtPoints;
		location = new System.Drawing.Point(114, 73);
		textBox3.Location = location;
		this.txtPoints.Name = "txtPoints";
		System.Windows.Forms.TextBox textBox4 = this.txtPoints;
		size = new System.Drawing.Size(128, 20);
		textBox4.Size = size;
		this.txtPoints.TabIndex = 92;
		this.txtPoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtValue.BackColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.TextBox textBox5 = this.txtValue;
		location = new System.Drawing.Point(114, 128);
		textBox5.Location = location;
		this.txtValue.Name = "txtValue";
		System.Windows.Forms.TextBox textBox6 = this.txtValue;
		size = new System.Drawing.Size(128, 20);
		textBox6.Size = size;
		this.txtValue.TabIndex = 94;
		this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblValue.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblValue;
		location = new System.Drawing.Point(11, 128);
		label7.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label8 = this.lblValue;
		size = new System.Drawing.Size(34, 13);
		label8.Size = size;
		this.lblValue.TabIndex = 40;
		this.lblValue.Text = "Value";
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj3.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj4 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(114, 17);
		obj4.Location = location;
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
		Candela.uiCtrlCustomerCode obj5 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(131, 20);
		obj5.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 90;
		this.UiCtrlCustomerCode.Tag = null;
		this.UiCtrlCustomerCode.ValidateByIds = false;
		this.txtCustomerName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox7 = this.txtCustomerName;
		location = new System.Drawing.Point(252, 17);
		textBox7.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCustomerName;
		size = new System.Drawing.Size(261, 20);
		textBox8.Size = size;
		this.txtCustomerName.TabIndex = 0;
		this.txtCustomerName.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(8, 23);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(68, 13);
		label10.Size = size;
		this.Label3.TabIndex = 38;
		this.Label3.Text = "Customer No";
		this.txt1PointPrice.BackColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.TextBox textBox9 = this.txt1PointPrice;
		location = new System.Drawing.Point(114, 102);
		textBox9.Location = location;
		this.txt1PointPrice.Name = "txt1PointPrice";
		System.Windows.Forms.TextBox textBox10 = this.txt1PointPrice;
		size = new System.Drawing.Size(128, 20);
		textBox10.Size = size;
		this.txt1PointPrice.TabIndex = 93;
		this.txt1PointPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lbl1PointPrice.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lbl1PointPrice;
		location = new System.Drawing.Point(10, 102);
		label11.Location = location;
		this.lbl1PointPrice.Name = "lbl1PointPrice";
		System.Windows.Forms.Label label12 = this.lbl1PointPrice;
		size = new System.Drawing.Size(67, 13);
		label12.Size = size;
		this.lbl1PointPrice.TabIndex = 34;
		this.lbl1PointPrice.Text = "1 Point Price";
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
		location = new System.Drawing.Point(1, 540);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		this.btnExit.ImageIndex = 4;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.ImageIndex = 5;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 1;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 9;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 2;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 8;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 3;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 6;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 10;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageIndex = 7;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 589);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabMemberPointsAdjustments);
		this.KeyPreview = true;
		this.Name = "frmMemberpointValueAdjustment";
		this.Text = "Member Points Adjustment";
		this.tabMemberPointsAdjustments.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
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
			DataTable groupPolicy = new MemberPointsDAL().GetGroupPolicy();
			CboGroupPolicy.DisplayMember = "Policy_Name";
			CboGroupPolicy.ValueMember = "One_point_equal";
			DataRow dataRow = groupPolicy.NewRow();
			dataRow["Policy_Name"] = "---Select---";
			dataRow["One_point_equal"] = 0.0;
			groupPolicy.Rows.InsertAt(dataRow, 0);
			CboGroupPolicy.DataSource = groupPolicy;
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
		try
		{
			DataTable dataSource = new MemberPointsDAL().ReadCustomersAdjustments();
			grdAllRecords.DataSource = dataSource;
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[5].Width = 150;
			grdAllRecords.RootTable.Columns[7].Width = 125;
			grdAllRecords.RootTable.Columns[6].Width = 125;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			ActiveControl = UiCtrlCustomerCode.txtCustomerCode;
			intPkId = 0;
			UiCtrlCustomerCode.Text = string.Empty;
			txtValue.Text = string.Empty;
			txtPoints.Text = string.Empty;
			CboGroupPolicy.SelectedIndex = 0;
			txt1PointPrice.Text = string.Empty;
			txtCustomerName.Text = string.Empty;
			UiCtrlCustomerCode.CustomerID = 0;
			UiCtrlCustomerCode.CustomerName = string.Empty;
			UiCtrlCustomerCode.FilterByShopID = 0;
			UiCtrlCustomerCode.Text = string.Empty;
			txtRemarks.Text = string.Empty;
			dtpDateTime.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
				grdAllRecords.Enabled = true;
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
				grdAllRecords.Enabled = false;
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
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | ((Mode == global::Utility.Utility.EnumDataMode.Edit) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0)))
			{
				if (!Versioned.IsNumeric(txtPoints.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgPointsRequired"));
					txtPoints.Focus();
					return false;
				}
				if (!Versioned.IsNumeric(txtValue.Text.Trim()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgValueRequired"));
					txtValue.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerNum"));
					UiCtrlCustomerCode.Focus();
					return false;
				}
			}
			FillModel();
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			mobjModel = new MemberPointsCustomers();
			MemberPointsCustomers memberPointsCustomers = mobjModel;
			memberPointsCustomers.Id = intPkId;
			memberPointsCustomers.MemberID = UiCtrlCustomerCode.CustomerID;
			memberPointsCustomers.MemberShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
			memberPointsCustomers.earnedPoints = Conversions.ToString(Conversions.ToDouble(txtPoints.Text.ToString().Trim()));
			memberPointsCustomers.Pointsvalue = Conversions.ToString(Conversions.ToDouble(txtValue.Text.ToString().Trim()));
			memberPointsCustomers.OnePointPrice = Conversions.ToDouble(Interaction.IIf(!Versioned.IsNumeric(txt1PointPrice.Text.ToString().Trim()), 0.0, txt1PointPrice.Text.ToString().Trim()));
			memberPointsCustomers.Datee = dtpDateTime.Value;
			memberPointsCustomers.remarks = funFilterReserveText(txtRemarks.Text);
			memberPointsCustomers = null;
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

	public bool Save(string Condition = "")
	{
		checked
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
					if (dialogResult == DialogResult.Yes && new MemberPointsDAL().InsertAdjustedData(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.Id, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						ReSetControls();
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new MemberPointsDAL().UpdateAdjustedData(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.Id, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new MemberPointsDAL().AdjustmentDeleted(mobjModel, ""))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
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

	private void frmMemberpointValueAdjustment_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmMemberpointValueAdjustment_Resize(object sender, EventArgs e)
	{
	}

	private void frmMemberpointValueAdjustment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			GetAllRecords();
			FillCombos();
			ReSetControls();
			UiCtrlCustomerCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMemberpointValueAdjustment_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow() != null)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtPoints.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					txtValue.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
					txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, grdAllRecords.GetValue(4).ToString()));
					UiCtrlCustomerCode.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					UiCtrlCustomerCode.CustomerName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
					UiCtrlCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
					UiCtrlCustomerCode.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					dtpDateTime.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8))), CBOCollectionDAL.GetServerDateTime().Date, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8))));
					txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmMemberpointValueAdjustment_KeyDown(object sender, KeyEventArgs e)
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
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Member Points Adjustment");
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
		try
		{
			txtCustomerName.Text = string.Empty;
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, string.Empty, TextCompare: false) == 0)
			{
				txtCustomerName.Text = UiCtrlCustomerCode.CustomerName;
				shopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				customerID = UiCtrlCustomerCode.CustomerID;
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

	private void txtPoints_KeyPress1(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
				return;
			}
			if (!Versioned.IsNumeric(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '.')
			{
				e.Handled = true;
			}
			else
			{
				if (e.KeyChar != '-')
				{
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPoints.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					if (txtPoints.Text.StartsWith("-"))
					{
						e.Handled = true;
					}
					else
					{
						e.Handled = false;
					}
				}
				else
				{
					e.Handled = false;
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

	private void txtPoints_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(txtPoints.Text) & Versioned.IsNumeric(txt1PointPrice.Text.ToString().Trim()))
			{
				txtValue.Text = Conversions.ToString(Conversions.ToDouble(txtPoints.Text.Trim()) * Conversions.ToDouble(txt1PointPrice.Text.Trim()));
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

	private void txtValue_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(txtValue.Text) & Versioned.IsNumeric(txt1PointPrice.Text))
			{
				txtPoints.Text = Conversions.ToString(Interaction.IIf(Conversions.ToDouble(txt1PointPrice.Text.Trim()) == 0.0, 0.0, Conversions.ToDouble(txtValue.Text.Trim()) / Conversions.ToDouble(txt1PointPrice.Text.Trim())));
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

	private void CboGroupPolicy_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txt1PointPrice.Text = Conversions.ToString(CboGroupPolicy.SelectedValue);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPoints.Text.Trim(), "", TextCompare: false) != 0)
			{
				txtPoints_LostFocus(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), "", TextCompare: false) != 0)
			{
				txtValue_LostFocus(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void txtPoints_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
				return;
			}
			if (!Versioned.IsNumeric(e.KeyChar))
			{
				e.Handled = true;
			}
			string text = textBox.Text;
			if (e.KeyChar == '.' && !text.Contains("."))
			{
				e.Handled = false;
			}
			else if (e.KeyChar == '-')
			{
				e.Handled = true;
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}
}
