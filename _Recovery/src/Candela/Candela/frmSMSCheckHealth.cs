using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSMSCheckHealth : Form, IGeneral
{
	private enum EnumGridSMSHealth
	{
		CandelaHealth,
		Status
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabSMSUtility")]
	private TabControl _tabSMSUtility;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblCheck")]
	private Label _lblCheck;

	[AccessedThroughProperty("btnCheck")]
	private Button _btnCheck;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtSMS")]
	private TextBox _txtSMS;

	[AccessedThroughProperty("BtnCheckSMS")]
	private Button _BtnCheckSMS;

	[AccessedThroughProperty("BtnCheckCompany")]
	private Button _BtnCheckCompany;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtBrand")]
	private TextBox _txtBrand;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtPhoneNumber")]
	private TextBox _txtPhoneNumber;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("LblMessagededuction")]
	private Label _LblMessagededuction;

	private NameValueCollection mobjControlList;

	private int count;

	private SMSLogDAL obj;

	internal virtual TabControl tabSMSUtility
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabSMSUtility;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabSMSUtility = value;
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

	internal virtual Label lblCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCheck = value;
		}
	}

	internal virtual Button btnCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheck_Click;
			if (_btnCheck != null)
			{
				_btnCheck.Click -= value2;
			}
			_btnCheck = value;
			if (_btnCheck != null)
			{
				_btnCheck.Click += value2;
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

	internal virtual TextBox txtSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSMS = value;
		}
	}

	internal virtual Button BtnCheckSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCheckSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCheckSMS_Click;
			if (_BtnCheckSMS != null)
			{
				_BtnCheckSMS.Click -= value2;
			}
			_BtnCheckSMS = value;
			if (_BtnCheckSMS != null)
			{
				_BtnCheckSMS.Click += value2;
			}
		}
	}

	internal virtual Button BtnCheckCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCheckCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCheckCompany_Click;
			if (_BtnCheckCompany != null)
			{
				_BtnCheckCompany.Click -= value2;
			}
			_BtnCheckCompany = value;
			if (_BtnCheckCompany != null)
			{
				_BtnCheckCompany.Click += value2;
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

	internal virtual TextBox txtBrand
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBrand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBrand = value;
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

	internal virtual TextBox txtPhoneNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhoneNumber = value;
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

	internal virtual Label LblMessagededuction
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblMessagededuction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblMessagededuction = value;
		}
	}

	public frmSMSCheckHealth()
	{
		base.FormClosed += frmSMSCheckHealth_FormClosed;
		base.Load += frmSMSCheckHealth_Load;
		base.KeyDown += frmSMSCheckHealth_KeyDown;
		__ENCAddToList(this);
		count = 0;
		obj = new SMSLogDAL();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSMSCheckHealth));
		this.tabSMSUtility = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblCheck = new System.Windows.Forms.Label();
		this.btnCheck = new System.Windows.Forms.Button();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.LblMessagededuction = new System.Windows.Forms.Label();
		this.BtnCheckCompany = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtBrand = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtPhoneNumber = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.BtnCheckSMS = new System.Windows.Forms.Button();
		this.txtSMS = new System.Windows.Forms.TextBox();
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
		this.tabSMSUtility.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabSMSUtility.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabSMSUtility.Controls.Add(this.TabPage1);
		this.tabSMSUtility.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.tabSMSUtility;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabSMSUtility;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabSMSUtility.Name = "tabSMSUtility";
		System.Windows.Forms.TabControl tabControl3 = this.tabSMSUtility;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabSMSUtility.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabSMSUtility;
		System.Drawing.Size size = new System.Drawing.Size(1029, 561);
		tabControl4.Size = size;
		this.tabSMSUtility.TabIndex = 1;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1021, 535);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "SMS Check Health";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(6, 48);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1008, 480);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 42);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 432);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.lblCheck);
		this.GroupBox1.Controls.Add(this.btnCheck);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 0);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1008, 48);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.lblCheck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblCheck.AutoSize = true;
		System.Windows.Forms.Label label = this.lblCheck;
		location = new System.Drawing.Point(18, 24);
		label.Location = location;
		this.lblCheck.Name = "lblCheck";
		System.Windows.Forms.Label label2 = this.lblCheck;
		size = new System.Drawing.Size(80, 13);
		label2.Size = size;
		this.lblCheck.TabIndex = 1;
		this.lblCheck.Text = "Candela Health";
		System.Windows.Forms.Button button = this.btnCheck;
		location = new System.Drawing.Point(118, 17);
		button.Location = location;
		this.btnCheck.Name = "btnCheck";
		System.Windows.Forms.Button button2 = this.btnCheck;
		size = new System.Drawing.Size(127, 23);
		button2.Size = size;
		this.btnCheck.TabIndex = 0;
		this.btnCheck.Text = "Check";
		this.btnCheck.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1021, 535);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "SMS Check Health With One Message deduction";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox5.Controls.Add(this.LblMessagededuction);
		this.GroupBox5.Controls.Add(this.BtnCheckCompany);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.txtBrand);
		this.GroupBox5.Controls.Add(this.Label1);
		this.GroupBox5.Controls.Add(this.txtPhoneNumber);
		this.GroupBox5.Controls.Add(this.GroupBox3);
		this.GroupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(1013, 529);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 5;
		this.GroupBox5.TabStop = false;
		this.LblMessagededuction.AccessibleDescription = "Title";
		this.LblMessagededuction.AutoSize = true;
		this.LblMessagededuction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblMessagededuction = this.LblMessagededuction;
		location = new System.Drawing.Point(31, 25);
		lblMessagededuction.Location = location;
		this.LblMessagededuction.Name = "LblMessagededuction";
		System.Windows.Forms.Label lblMessagededuction2 = this.LblMessagededuction;
		size = new System.Drawing.Size(413, 24);
		lblMessagededuction2.Size = size;
		this.LblMessagededuction.TabIndex = 4;
		this.LblMessagededuction.Tag = "LblRptHeader";
		this.LblMessagededuction.Text = "One message will be deducted for each request";
		System.Windows.Forms.Button btnCheckCompany = this.BtnCheckCompany;
		location = new System.Drawing.Point(311, 143);
		btnCheckCompany.Location = location;
		this.BtnCheckCompany.Name = "BtnCheckCompany";
		System.Windows.Forms.Button btnCheckCompany2 = this.BtnCheckCompany;
		size = new System.Drawing.Size(96, 23);
		btnCheckCompany2.Size = size;
		this.BtnCheckCompany.TabIndex = 2;
		this.BtnCheckCompany.Text = "Validate Masking";
		this.BtnCheckCompany.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(33, 73);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(78, 13);
		label4.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Phone Number";
		System.Windows.Forms.TextBox textBox = this.txtBrand;
		location = new System.Drawing.Point(187, 117);
		textBox.Location = location;
		this.txtBrand.MaxLength = 100;
		this.txtBrand.Name = "txtBrand";
		System.Windows.Forms.TextBox textBox2 = this.txtBrand;
		size = new System.Drawing.Size(220, 20);
		textBox2.Size = size;
		this.txtBrand.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(33, 117);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(75, 13);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Enter Masking";
		System.Windows.Forms.TextBox textBox3 = this.txtPhoneNumber;
		location = new System.Drawing.Point(187, 66);
		textBox3.Location = location;
		this.txtPhoneNumber.MaxLength = 25;
		this.txtPhoneNumber.Name = "txtPhoneNumber";
		System.Windows.Forms.TextBox textBox4 = this.txtPhoneNumber;
		size = new System.Drawing.Size(220, 20);
		textBox4.Size = size;
		this.txtPhoneNumber.TabIndex = 0;
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.BtnCheckSMS);
		this.GroupBox3.Controls.Add(this.txtSMS);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(24, 187);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(583, 199);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 8;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Check SMS Text";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(9, 31);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(82, 13);
		label8.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "Enter SMS Text";
		System.Windows.Forms.Button btnCheckSMS = this.BtnCheckSMS;
		location = new System.Drawing.Point(450, 141);
		btnCheckSMS.Location = location;
		this.BtnCheckSMS.Name = "BtnCheckSMS";
		System.Windows.Forms.Button btnCheckSMS2 = this.BtnCheckSMS;
		size = new System.Drawing.Size(96, 23);
		btnCheckSMS2.Size = size;
		this.BtnCheckSMS.TabIndex = 4;
		this.BtnCheckSMS.Text = "Validate SMS Text";
		this.BtnCheckSMS.UseVisualStyleBackColor = true;
		this.txtSMS.AcceptsReturn = true;
		System.Windows.Forms.TextBox textBox5 = this.txtSMS;
		location = new System.Drawing.Point(163, 19);
		textBox5.Location = location;
		this.txtSMS.MaxLength = 160;
		this.txtSMS.Multiline = true;
		this.txtSMS.Name = "txtSMS";
		System.Windows.Forms.TextBox textBox6 = this.txtSMS;
		size = new System.Drawing.Size(383, 116);
		textBox6.Size = size;
		this.txtSMS.TabIndex = 3;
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
		location = new System.Drawing.Point(0, 561);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1029, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(972, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button4.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button7.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button10.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button11 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button13.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button16.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button17 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button19.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button22.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button23 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button25.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button28.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button29 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button30 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button31.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1029, 616);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabSMSUtility);
		this.KeyPreview = true;
		this.Name = "frmSMSCheckHealth";
		this.Text = "SMS Check Health";
		this.tabSMSUtility.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Width = 200;
			grdAllRecords.RootTable.Columns[1].Width = 100;
			GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Equal, "Ok");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Equal, "OFF");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Contains, "Problem Found");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Contains, "ON");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnUpdate.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	private void frmSMSCheckHealth_FormClosed(object sender, FormClosedEventArgs e)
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

	private void frmSMSCheckHealth_Load(object sender, EventArgs e)
	{
		try
		{
			LblMessagededuction.ForeColor = Color.Red;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSMSCheckHealth_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "SMS Check Health");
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
			ProjectData.ClearProjectError();
		}
	}

	private object checkMobileNumbers()
	{
		DataTable dataTable = new DALReports().GetDataTable("Select PhoneNumber from tblSMSConfiguration where Send_SMS = 1 And PhoneNumber <> '' ");
		checked
		{
			foreach (DataRow row in dataTable.Rows)
			{
				if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(row["PhoneNumber"], null, "Length", new object[0], null, null, null), 0, TextCompare: false))
				{
					string text = Conversions.ToString(row["PhoneNumber"]);
					if (text.Length >= 10)
					{
						string text2 = text.Substring(0, 2);
						string text3 = text.Trim().Replace("-", "").Replace(" ", "")
							.Replace(".", "");
						if (Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
						{
							text3 = text3.Substring(1, text3.Length - 1);
							if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
							{
								text3 = "92" + text3;
							}
						}
						if (Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
						{
							text3 = text3.Substring(1, text3.Length - 1);
							if (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
							{
								text3 = "92" + text3;
							}
						}
						if (Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
						{
							text3 = "92" + text3.Remove(0, 3);
						}
						if ((text3.Length == 11) & (Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
						{
							text3 = "92" + text3;
						}
						if ((text3.Length < 12) | (Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
						{
							count++;
						}
					}
					else
					{
						count++;
					}
				}
				else
				{
					count++;
				}
			}
			object result = default(object);
			return result;
		}
	}

	private void btnCheck_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (!MyProject.Computer.Network.IsAvailable)
				{
					MessageBox.Show("Please connect to the internet first. ", "Candela");
					return;
				}
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) != 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV1", TextCompare: false) != 0))
				{
					MessageBox.Show("Please configure valid service.", "Candela");
					return;
				}
				string text;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
				{
					string[] phoneNumbers = new string[1] { "923211234" };
					text = obj.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), phoneNumbers, "Test message", Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")));
				}
				else
				{
					text = obj.readHtmlPage(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), "Test message", "9232176826".Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), global::Utility.Utility.GetSystemConfigurationValue("BrandName"), "English");
				}
				if (text.Contains("One of the required parameters is missing."))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please configure your SMS account first.");
					return;
				}
				DataTable dataTable = new DataTable();
				DataColumn column = new DataColumn("Candela Health", typeof(string));
				DataColumn column2 = new DataColumn("Status", typeof(string));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Preparing to check SMS health");
				frmProgressBar_Dynamic2.PB.Maximum = 18;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for SMS service configuration";
				Application.DoEvents();
				if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS")))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "SMS service configured";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "SMS service configured";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for user validation";
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
				{
					if (text.Contains("Invalid Username or Password"))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "User is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "User is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for password validation";
					Application.DoEvents();
					if (text.Contains("Invalid Username or Password"))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Password is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Password is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for masking";
					Application.DoEvents();
					if (text.Contains("Invalid Short Code") | text.Contains("Failed To Send SMS"))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Masking is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Masking is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for account";
					Application.DoEvents();
					string text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f");
					string requestUriString = "http://api.bizsms.pk/api-balance-enquiry.aspx?username=" + global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName") + "&pass=" + global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f");
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
					string empty = string.Empty;
					HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
					{
						while (~streamReader.Read() != 0)
						{
							empty = streamReader.ReadLine();
							if (empty.Contains("lblMessage"))
							{
								DataRow dataRow;
								if (empty.Contains("Your Package Has Been Expire"))
								{
									dataRow = dataTable.NewRow();
									dataRow["Candela Health"] = "Account expired";
									dataRow["Status"] = "Problem Found";
									dataTable.Rows.Add(dataRow);
									break;
								}
								dataRow = dataTable.NewRow();
								dataRow["Candela Health"] = "Account expired";
								dataRow["Status"] = "Ok";
								dataTable.Rows.Add(dataRow);
							}
						}
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
				}
				else
				{
					if (text.Contains("Invalid API id/password for the customer."))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "User is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "User is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for password validation";
					Application.DoEvents();
					if (text.Contains("Invalid API id/password for the customer."))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Password is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Password is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for masking";
					Application.DoEvents();
					if (text.Contains("Invalid SMS masking for the customer."))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Masking is valid";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Masking is valid";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for account";
					Application.DoEvents();
					if (text.Contains("Customer account has expired."))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Account expired";
						dataRow["Status"] = "Problem Found";
						dataTable.Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Candela Health"] = "Account expired";
						dataRow["Status"] = "Ok";
						dataTable.Rows.Add(dataRow);
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "";
					Application.DoEvents();
				}
				frmSaleAndReturn frmSaleAndReturn2 = new frmSaleAndReturn();
				bool flag = frmSaleAndReturn2.CheckInternetConnectivity();
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for internet connection";
				Application.DoEvents();
				if (!flag)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Internet is working";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Internet is working";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "";
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for terminal";
				Application.DoEvents();
				if (string.Equals(ConfigurationManager.AppSettings["StrDBServerName"].Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "System is terminal";
					dataRow["Status"] = "OK";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "System is terminal";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "";
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for terminal";
				Application.DoEvents();
				checkMobileNumbers();
				if (count > 0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Recipient’s cell number is valid";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Recipient’s cell number is valid";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "";
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for terminal";
				Application.DoEvents();
				Type typeFromProgID = Type.GetTypeFromProgID("HNetCfg.FwMgr");
				object objectValue = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(typeFromProgID));
				if (Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "LocalPolicy", new object[0], null, null, null), null, "CurrentProfile", new object[0], null, null, null), null, "FirewallEnabled", new object[0], null, null, null))), "True", TextCompare: false) == 0)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Firewall status";
					dataRow["Status"] = "ON";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Firewall status";
					dataRow["Status"] = "OFF";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for send SMS on candela transactions";
				Application.DoEvents();
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("SendSMS")))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Send SMS on Candela transactions";
					dataRow["Status"] = "OK";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Send SMS on Candela transactions";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "";
				Application.DoEvents();
				frmProgressBar_Dynamic2.Close();
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BtnCheckSMS_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) != 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV1", TextCompare: false) != 0))
				{
					MessageBox.Show("Please configure valid service.", "Candela");
					return;
				}
				if (!MyProject.Computer.Network.IsAvailable)
				{
					MessageBox.Show("Please Connect to the Internet First . ", "Candela");
					return;
				}
				if (Operators.CompareString(txtSMS.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please Enter Text First.");
					txtSMS.Focus();
					return;
				}
				if (Operators.CompareString(txtPhoneNumber.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
					return;
				}
				string text = txtPhoneNumber.Text;
				if (text.Length < 9)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
					return;
				}
				if (Operators.CompareString(text.Substring(0, 1), "0", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if (Operators.CompareString(text.Substring(0, 2), "+9", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
				}
				if (!Versioned.IsNumeric(txtPhoneNumber.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
				}
				else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
				{
					string[] phoneNumbers = new string[1] { text.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", "") };
					string text2 = obj.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), phoneNumbers, txtSMS.Text, Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")));
					if (text2.Contains("SMS Sent Successfully"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("SMS validated successfully");
						return;
					}
					if (text2.Contains("Invalid Parameters"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Hash sign '#' is not allowed in SMS text.");
					}
					if (text2.Contains("Invalid Username or Password"))
					{
						MessageBox.Show("User name or password is invalid,please configure valid user name and password first.", "Candela");
						return;
					}
					if (text2.Contains("Invalid Numbers"))
					{
						MessageBox.Show("Please enter a valid phone number.", "Candela");
						txtPhoneNumber.Focus();
						return;
					}
					if (text2.Contains("Failed To Send SMS"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid text.");
					}
					if (text2.Contains("Invalid Short Code"))
					{
						MessageBox.Show("Masking is invalid,please configure valid Brand Name first.", "Candela");
					}
					else if (text2.Contains("Your Package Has Been Expire"))
					{
						MessageBox.Show("Your package has been expired plz recharge balance to validate SMS", "Candela");
					}
				}
				else
				{
					string text3 = obj.readHtmlPage(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), txtSMS.Text, text.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), global::Utility.Utility.GetSystemConfigurationValue("BrandName"), "English");
					if (text3.Contains("Success"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("SMS validated successfully.");
					}
					else if (text3.Contains("One of the required parameters is missing."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please configure your SMS account first.");
					}
					else if (text3.Contains("Invalid API id/password for the customer."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("User name or password is invalid,please configure valid user name and password first.");
					}
					else if (text3.Contains("Invalid SMS masking for the customer."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid text.");
					}
					else if (text3.Contains("Invalid Destination Number"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
						txtPhoneNumber.Focus();
					}
					else if (text3.Contains("Customer account has expired."))
					{
						MessageBox.Show("Your package has been expired plz recharge balance to validate SMS", "Candela");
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

	private void BtnCheckCompany_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) != 0) & (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV1", TextCompare: false) != 0))
				{
					MessageBox.Show("Please configure valid service.", "Candela");
					return;
				}
				if (!MyProject.Computer.Network.IsAvailable)
				{
					MessageBox.Show("Please Connect to the Internet First . ", "Candela");
					return;
				}
				if (Operators.CompareString(txtPhoneNumber.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
					return;
				}
				string text = txtPhoneNumber.Text;
				if (!Versioned.IsNumeric(txtPhoneNumber.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
					return;
				}
				if (text.Length < 9)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
					return;
				}
				if (Operators.CompareString(text.Substring(0, 1), "0", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if (Operators.CompareString(text.Substring(0, 2), "+9", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
				}
				if (!Versioned.IsNumeric(txtPhoneNumber.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
					txtPhoneNumber.Focus();
				}
				else if (Operators.CompareString(txtBrand.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please enter a Brand Name/Mask.");
					txtBrand.Focus();
				}
				else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
				{
					string[] phoneNumbers = new string[1] { text.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", "") };
					string text2 = obj.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), phoneNumbers, "Masking validation message.", Unicode: false, multiMessage: true, txtBrand.Text, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")));
					if (text2.Contains("SMS Sent Successfully."))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Masking validated successfully.");
					}
					else if (text2.Contains("Your Package Has Been Expire"))
					{
						MessageBox.Show("Your package has been expired plz recharge balance to validate masking", "Candela");
					}
					else if (text2.Contains("Invalid Username or Password"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("User name or password is invalid,please configure valid user name and password first.");
					}
					else if (text2.Contains("Invalid Numbers"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
						txtPhoneNumber.Focus();
					}
					else if (text2.Contains("Invalid Short Code"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Masking is invalid.");
						txtBrand.Focus();
					}
				}
				else
				{
					string text3 = obj.readHtmlPage(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), "Masking validation message.", text.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), txtBrand.Text, "English");
					if (text3.Contains("Success"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Masking validated successfully.");
					}
					else if (text3.Contains("One of the required parameters is missing."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please configure you SMS account first.");
					}
					else if (text3.Contains("Invalid API id/password for the customer."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("User name or password is invalid.");
					}
					else if (text3.Contains("Invalid Destination Number"))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid phone number.");
						txtPhoneNumber.Focus();
					}
					else if (text3.Contains("Invalid SMS masking for the customer."))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Masking is invalid.");
						txtBrand.Focus();
					}
					else if (text3.Contains("Customer account has expired"))
					{
						MessageBox.Show("Your package has been expired plz recharge balance to validate masking", "Candela");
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
}
