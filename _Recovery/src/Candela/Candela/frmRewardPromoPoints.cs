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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRewardPromoPoints : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ToDate")]
	private DateTimePicker _ToDate;

	[AccessedThroughProperty("FromDate")]
	private DateTimePicker _FromDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("cboEvent")]
	private ComboBox _cboEvent;

	[AccessedThroughProperty("Search")]
	private TabPage _Search;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("btnSearchCust")]
	private Button _btnSearchCust;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("cboEventSrch")]
	private ComboBox _cboEventSrch;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpToDateSrch")]
	private DateTimePicker _dtpToDateSrch;

	[AccessedThroughProperty("dtpFromDateSrch")]
	private DateTimePicker _dtpFromDateSrch;

	[AccessedThroughProperty("grdSearch")]
	private GridEX _grdSearch;

	[AccessedThroughProperty("chkSelectAll")]
	private CheckBox _chkSelectAll;

	[AccessedThroughProperty("chkSendSMS")]
	private CheckBox _chkSendSMS;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("txtPromoPoints")]
	private TextBox _txtPromoPoints;

	[AccessedThroughProperty("btnConPromoPoints")]
	private LinkLabel _btnConPromoPoints;

	private NameValueCollection mobjControlList;

	private List<RewardPromoPoints> mobjModel;

	private int intPkId;

	private decimal points;

	private string StrMobile;

	private int countCell;

	private int count;

	private string[] numbers;

	private string MessageText;

	private decimal onePointVal;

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

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCity_SelectedIndexChanged;
			if (_TabCity != null)
			{
				_TabCity.SelectedIndexChanged -= value2;
			}
			_TabCity = value;
			if (_TabCity != null)
			{
				_TabCity.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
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

	internal virtual ComboBox cboCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboCardType_SelectedIndexChanged;
			if (_cboCardType != null)
			{
				_cboCardType.SelectedIndexChanged -= value2;
			}
			_cboCardType = value;
			if (_cboCardType != null)
			{
				_cboCardType.SelectedIndexChanged += value2;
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

	internal virtual ComboBox cboEvent
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboEvent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboEvent_SelectedIndexChanged;
			if (_cboEvent != null)
			{
				_cboEvent.SelectedIndexChanged -= value2;
			}
			_cboEvent = value;
			if (_cboEvent != null)
			{
				_cboEvent.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage Search
	{
		[DebuggerNonUserCode]
		get
		{
			return _Search;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Search = value;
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

	internal virtual Button btnSearchCust
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchCust;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchCust_Click;
			if (_btnSearchCust != null)
			{
				_btnSearchCust.Click -= value2;
			}
			_btnSearchCust = value;
			if (_btnSearchCust != null)
			{
				_btnSearchCust.Click += value2;
			}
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

	internal virtual ComboBox cboEventSrch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboEventSrch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboEventSrch = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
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

	internal virtual DateTimePicker dtpToDateSrch
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDateSrch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDateSrch = value;
		}
	}

	internal virtual DateTimePicker dtpFromDateSrch
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDateSrch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDateSrch = value;
		}
	}

	internal virtual GridEX grdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearch = value;
		}
	}

	internal virtual CheckBox chkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAll_CheckedChanged;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged -= value2;
			}
			_chkSelectAll = value;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSendSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSendSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSendSMS = value;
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

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual TextBox txtPromoPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPromoPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPromoPoints = value;
		}
	}

	internal virtual LinkLabel btnConPromoPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConPromoPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = btnConPromoPoints_LinkClicked;
			if (_btnConPromoPoints != null)
			{
				_btnConPromoPoints.LinkClicked -= value2;
			}
			_btnConPromoPoints = value;
			if (_btnConPromoPoints != null)
			{
				_btnConPromoPoints.LinkClicked += value2;
			}
		}
	}

	public frmRewardPromoPoints()
	{
		base.KeyDown += frmRewardPromoPoints_KeyDown;
		base.Load += frmRewardPromoPoints_Load;
		__ENCAddToList(this);
		countCell = 0;
		count = 0;
		numbers = new string[0];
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnConPromoPoints = new System.Windows.Forms.LinkLabel();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.txtPromoPoints = new System.Windows.Forms.TextBox();
		this.chkSendSMS = new System.Windows.Forms.CheckBox();
		this.chkSelectAll = new System.Windows.Forms.CheckBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cboEvent = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ToDate = new System.Windows.Forms.DateTimePicker();
		this.FromDate = new System.Windows.Forms.DateTimePicker();
		this.Search = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdSearch = new Janus.Windows.GridEX.GridEX();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnSearchCust = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.cboEventSrch = new System.Windows.Forms.ComboBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpToDateSrch = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDateSrch = new System.Windows.Forms.DateTimePicker();
		this.Panel1.SuspendLayout();
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Search.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(4, 455);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1016, 43);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(949, 2);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button3 = this.btnExit;
		size = new System.Drawing.Size(54, 39);
		button3.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button4 = this.btnFirst;
		location = new System.Drawing.Point(6, 2);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button5.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(54, 39);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(625, 2);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button8.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(54, 39);
		button9.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(61, 2);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button11.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(54, 39);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(570, 2);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button14.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(54, 39);
		button15.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(115, 3);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button17.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(54, 39);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(516, 2);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button20.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button21 = this.btnUpdate;
		size = new System.Drawing.Size(54, 39);
		button21.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnLast;
		location = new System.Drawing.Point(170, 3);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button23.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(54, 39);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(462, 2);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button26.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button27 = this.btnSave;
		size = new System.Drawing.Size(54, 39);
		button27.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnNew;
		location = new System.Drawing.Point(409, 2);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button29.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(54, 39);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabCity.Controls.Add(this.TabPgCity);
		this.TabCity.Controls.Add(this.Search);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		location = new System.Drawing.Point(2, 5);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		size = new System.Drawing.Size(1019, 450);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 7;
		this.TabPgCity.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1011, 424);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Reward Promo Points";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.gboxProduct);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 2);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox2.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1006, 423);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 72);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 99);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(2);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 319);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.gboxProduct.Controls.Add(this.btnConPromoPoints);
		this.gboxProduct.Controls.Add(this.GroupBox8);
		this.gboxProduct.Controls.Add(this.chkSendSMS);
		this.gboxProduct.Controls.Add(this.chkSelectAll);
		this.gboxProduct.Controls.Add(this.btnSearch);
		this.gboxProduct.Controls.Add(this.GroupBox4);
		this.gboxProduct.Controls.Add(this.GroupBox3);
		this.gboxProduct.Controls.Add(this.GroupBox1);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.gboxProduct;
		location = new System.Drawing.Point(4, 1);
		groupBox5.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox6 = this.gboxProduct;
		size = new System.Drawing.Size(996, 65);
		groupBox6.Size = size;
		this.gboxProduct.TabIndex = 5;
		this.gboxProduct.TabStop = false;
		this.btnConPromoPoints.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.btnConPromoPoints;
		location = new System.Drawing.Point(825, 30);
		linkLabel.Location = location;
		this.btnConPromoPoints.Name = "btnConPromoPoints";
		System.Windows.Forms.LinkLabel linkLabel2 = this.btnConPromoPoints;
		size = new System.Drawing.Size(117, 13);
		linkLabel2.Size = size;
		this.btnConPromoPoints.TabIndex = 13;
		this.btnConPromoPoints.TabStop = true;
		this.btnConPromoPoints.Text = "Configure Promo Points";
		this.GroupBox8.Controls.Add(this.txtPromoPoints);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox8;
		location = new System.Drawing.Point(527, 16);
		groupBox7.Location = location;
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox8;
		margin = new System.Windows.Forms.Padding(2);
		groupBox8.Margin = margin;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox8;
		margin = new System.Windows.Forms.Padding(2);
		groupBox9.Padding = margin;
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox8;
		size = new System.Drawing.Size(143, 44);
		groupBox10.Size = size;
		this.GroupBox8.TabIndex = 12;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Promo Points";
		System.Windows.Forms.TextBox textBox = this.txtPromoPoints;
		location = new System.Drawing.Point(5, 17);
		textBox.Location = location;
		this.txtPromoPoints.Name = "txtPromoPoints";
		this.txtPromoPoints.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtPromoPoints;
		size = new System.Drawing.Size(114, 20);
		textBox2.Size = size;
		this.txtPromoPoints.TabIndex = 0;
		this.txtPromoPoints.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkSendSMS.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSendSMS;
		location = new System.Drawing.Point(750, 18);
		checkBox.Location = location;
		System.Windows.Forms.CheckBox checkBox2 = this.chkSendSMS;
		margin = new System.Windows.Forms.Padding(2);
		checkBox2.Margin = margin;
		this.chkSendSMS.Name = "chkSendSMS";
		System.Windows.Forms.CheckBox checkBox3 = this.chkSendSMS;
		size = new System.Drawing.Size(77, 17);
		checkBox3.Size = size;
		this.chkSendSMS.TabIndex = 11;
		this.chkSendSMS.Text = "Send SMS";
		this.chkSendSMS.UseVisualStyleBackColor = true;
		this.chkSelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox4 = this.chkSelectAll;
		location = new System.Drawing.Point(750, 39);
		checkBox4.Location = location;
		System.Windows.Forms.CheckBox checkBox5 = this.chkSelectAll;
		margin = new System.Windows.Forms.Padding(2);
		checkBox5.Margin = margin;
		this.chkSelectAll.Name = "chkSelectAll";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSelectAll;
		size = new System.Drawing.Size(70, 17);
		checkBox6.Size = size;
		this.chkSelectAll.TabIndex = 4;
		this.chkSelectAll.Text = "Select All";
		this.chkSelectAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnSearch;
		location = new System.Drawing.Point(683, 16);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btnSearch;
		margin = new System.Windows.Forms.Padding(2);
		button32.Margin = margin;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button33 = this.btnSearch;
		size = new System.Drawing.Size(56, 40);
		button33.Size = size;
		this.btnSearch.TabIndex = 3;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.cboEvent);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(146, 16);
		groupBox11.Location = location;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox12.Margin = margin;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox13.Padding = margin;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(140, 44);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Event";
		this.cboEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboEvent.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboEvent;
		location = new System.Drawing.Point(4, 17);
		comboBox.Location = location;
		System.Windows.Forms.ComboBox comboBox2 = this.cboEvent;
		margin = new System.Windows.Forms.Padding(2);
		comboBox2.Margin = margin;
		this.cboEvent.Name = "cboEvent";
		System.Windows.Forms.ComboBox comboBox3 = this.cboEvent;
		size = new System.Drawing.Size(131, 21);
		comboBox3.Size = size;
		this.cboEvent.TabIndex = 0;
		this.GroupBox3.Controls.Add(this.cboCardType);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(5, 16);
		groupBox15.Location = location;
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox16.Margin = margin;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox17.Padding = margin;
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox3;
		size = new System.Drawing.Size(138, 44);
		groupBox18.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Card Type";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox4 = this.cboCardType;
		location = new System.Drawing.Point(4, 17);
		comboBox4.Location = location;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCardType;
		margin = new System.Windows.Forms.Padding(2);
		comboBox5.Margin = margin;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCardType;
		size = new System.Drawing.Size(130, 21);
		comboBox6.Size = size;
		this.cboCardType.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.ToDate);
		this.GroupBox1.Controls.Add(this.FromDate);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox1;
		location = new System.Drawing.Point(289, 16);
		groupBox19.Location = location;
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox20.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox21.Padding = margin;
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox1;
		size = new System.Drawing.Size(234, 44);
		groupBox22.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(112, 20);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		size = new System.Drawing.Size(10, 13);
		label3.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "-";
		this.ToDate.Checked = false;
		this.ToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker toDate = this.ToDate;
		location = new System.Drawing.Point(124, 18);
		toDate.Location = location;
		System.Windows.Forms.DateTimePicker toDate2 = this.ToDate;
		margin = new System.Windows.Forms.Padding(2);
		toDate2.Margin = margin;
		this.ToDate.Name = "ToDate";
		System.Windows.Forms.DateTimePicker toDate3 = this.ToDate;
		size = new System.Drawing.Size(105, 20);
		toDate3.Size = size;
		this.ToDate.TabIndex = 1;
		this.FromDate.Checked = false;
		this.FromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker fromDate = this.FromDate;
		location = new System.Drawing.Point(4, 18);
		fromDate.Location = location;
		System.Windows.Forms.DateTimePicker fromDate2 = this.FromDate;
		margin = new System.Windows.Forms.Padding(2);
		fromDate2.Margin = margin;
		this.FromDate.Name = "FromDate";
		System.Windows.Forms.DateTimePicker fromDate3 = this.FromDate;
		size = new System.Drawing.Size(105, 20);
		fromDate3.Size = size;
		this.FromDate.TabIndex = 0;
		this.Search.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage search = this.Search;
		location = new System.Drawing.Point(4, 22);
		search.Location = location;
		System.Windows.Forms.TabPage search2 = this.Search;
		margin = new System.Windows.Forms.Padding(2);
		search2.Margin = margin;
		this.Search.Name = "Search";
		System.Windows.Forms.TabPage search3 = this.Search;
		size = new System.Drawing.Size(1011, 424);
		search3.Size = size;
		this.Search.TabIndex = 1;
		this.Search.Text = "Search";
		this.Search.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox5.Controls.Add(this.GroupBox6);
		this.GroupBox5.Controls.Add(this.grdSearch);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox5;
		location = new System.Drawing.Point(4, 2);
		groupBox23.Location = location;
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox24.Margin = margin;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox25.Padding = margin;
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox5;
		size = new System.Drawing.Size(1001, 422);
		groupBox26.Size = size;
		this.GroupBox5.TabIndex = 10;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(0, 63);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 8;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdSearch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearch.EmptyRows = true;
		this.grdSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearch.GroupByBoxVisible = false;
		this.grdSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSearch;
		location = new System.Drawing.Point(4, 93);
		gridEX4.Location = location;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdSearch;
		margin = new System.Windows.Forms.Padding(2);
		gridEX5.Margin = margin;
		this.grdSearch.Name = "grdSearch";
		this.grdSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdSearch;
		size = new System.Drawing.Size(992, 325);
		gridEX6.Size = size;
		this.grdSearch.TabIndex = 4;
		this.grdSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox6.Controls.Add(this.btnSearchCust);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox6;
		location = new System.Drawing.Point(4, 1);
		groupBox27.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox6;
		size = new System.Drawing.Size(991, 58);
		groupBox28.Size = size;
		this.GroupBox6.TabIndex = 5;
		this.GroupBox6.TabStop = false;
		System.Windows.Forms.Button button34 = this.btnSearchCust;
		location = new System.Drawing.Point(406, 23);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnSearchCust;
		margin = new System.Windows.Forms.Padding(2);
		button35.Margin = margin;
		this.btnSearchCust.Name = "btnSearchCust";
		System.Windows.Forms.Button button36 = this.btnSearchCust;
		size = new System.Drawing.Size(56, 30);
		button36.Size = size;
		this.btnSearchCust.TabIndex = 3;
		this.btnSearchCust.Text = "Search";
		this.btnSearchCust.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.cboEventSrch);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox7;
		location = new System.Drawing.Point(4, 11);
		groupBox29.Location = location;
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox7;
		margin = new System.Windows.Forms.Padding(2);
		groupBox30.Margin = margin;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox7;
		margin = new System.Windows.Forms.Padding(2);
		groupBox31.Padding = margin;
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox7;
		size = new System.Drawing.Size(140, 44);
		groupBox32.Size = size;
		this.GroupBox7.TabIndex = 2;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Event";
		this.cboEventSrch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboEventSrch.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboEventSrch;
		location = new System.Drawing.Point(4, 17);
		comboBox7.Location = location;
		System.Windows.Forms.ComboBox comboBox8 = this.cboEventSrch;
		margin = new System.Windows.Forms.Padding(2);
		comboBox8.Margin = margin;
		this.cboEventSrch.Name = "cboEventSrch";
		System.Windows.Forms.ComboBox comboBox9 = this.cboEventSrch;
		size = new System.Drawing.Size(131, 21);
		comboBox9.Size = size;
		this.cboEventSrch.TabIndex = 0;
		this.GroupBox9.Controls.Add(this.Label2);
		this.GroupBox9.Controls.Add(this.dtpToDateSrch);
		this.GroupBox9.Controls.Add(this.dtpFromDateSrch);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox9;
		location = new System.Drawing.Point(147, 11);
		groupBox33.Location = location;
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox9;
		margin = new System.Windows.Forms.Padding(2);
		groupBox34.Margin = margin;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox9;
		margin = new System.Windows.Forms.Padding(2);
		groupBox35.Padding = margin;
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox9;
		size = new System.Drawing.Size(255, 44);
		groupBox36.Size = size;
		this.GroupBox9.TabIndex = 0;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Date Range";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label4 = this.Label2;
		location = new System.Drawing.Point(122, 20);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label2;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Margin = margin;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(10, 13);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "-";
		this.dtpToDateSrch.Checked = false;
		this.dtpToDateSrch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDateSrch;
		location = new System.Drawing.Point(135, 18);
		dateTimePicker.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDateSrch;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker2.Margin = margin;
		this.dtpToDateSrch.Name = "dtpToDateSrch";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDateSrch;
		size = new System.Drawing.Size(115, 20);
		dateTimePicker3.Size = size;
		this.dtpToDateSrch.TabIndex = 1;
		this.dtpFromDateSrch.Checked = false;
		this.dtpFromDateSrch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDateSrch;
		location = new System.Drawing.Point(4, 18);
		dateTimePicker4.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDateSrch;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker5.Margin = margin;
		this.dtpFromDateSrch.Name = "dtpFromDateSrch";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDateSrch;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker6.Size = size;
		this.dtpFromDateSrch.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmRewardPromoPoints";
		this.Text = "Reward Promo Points";
		this.Panel1.ResumeLayout(false);
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Search.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.ResumeLayout(false);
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			DataTable all = new CustomerTypeDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Customer Type ID"] = 0;
			dataRow["Customer Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboCardType.DisplayMember = "Customer Type Name";
			cboCardType.ValueMember = "Customer Type ID";
			cboCardType.DataSource = all;
			DataTable allEvents = new RewardPromoPointsDAL().GetAllEvents();
			DataRow dataRow2 = allEvents.NewRow();
			dataRow2["CboID"] = 0;
			dataRow2["ENGL_US"] = ModUtlVariables.gstrComboZeroIndexString;
			allEvents.Rows.InsertAt(dataRow2, 0);
			cboEvent.DisplayMember = "ENGL_US";
			cboEvent.ValueMember = "CboID";
			cboEvent.DataSource = allEvents;
			DataTable allEvents2 = new RewardPromoPointsDAL().GetAllEvents();
			DataRow dataRow3 = allEvents2.NewRow();
			dataRow3["CboID"] = 0;
			dataRow3["ENGL_US"] = ModUtlVariables.gstrComboZeroIndexString;
			allEvents2.Rows.InsertAt(dataRow3, 0);
			cboEventSrch.DisplayMember = "ENGL_US";
			cboEventSrch.ValueMember = "CboID";
			cboEventSrch.DataSource = allEvents2;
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

	public void FillModel(string Condition = "")
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			mobjModel = new List<RewardPromoPoints>();
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], "True", TextCompare: false))
				{
					DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select one_point_equal from tbldefgrouppolicy where member_type_id=", row["member_type_id"]), "")));
					if (dataRow2 != null)
					{
						onePointVal = Conversions.ToDecimal(dataRow2["one_point_equal"]);
					}
					RewardPromoPoints rewardPromoPoints = new RewardPromoPoints();
					rewardPromoPoints.MemberID = Conversions.ToInteger(row["member_id"]);
					rewardPromoPoints.MemberShopID = Conversions.ToInteger(row["shop_id"]);
					rewardPromoPoints.promoPoints = Math.Round(points, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
					rewardPromoPoints.promoPointsValue = decimal.Multiply(rewardPromoPoints.promoPoints, onePointVal);
					rewardPromoPoints.EventID = Conversions.ToInteger(cboEvent.SelectedValue);
					mobjModel.Add(rewardPromoPoints);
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

	private void frmRewardPromoPoints_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.S))
		{
			if (btnSave.Enabled)
			{
				btnSave_Click(null, null);
			}
		}
		else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
		{
			Close();
		}
	}

	private void frmRewardPromoPoints_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (mobjControlList["btnConPromoPoints"] == null)
			{
				btnConPromoPoints.Hide();
			}
			else
			{
				btnConPromoPoints.Show();
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private void cboEvent_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboEvent.SelectedValue, 7, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboEvent.SelectedValue, 6, TextCompare: false))))
			{
				txtPromoPoints.Text = Conversions.ToString(new RewardPromoPointsDAL().SearchPromoPoints(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select HOPromoPoints from tblDefLoyaltyClubPromoPoints where EventId =", cboEvent.SelectedValue), " "))));
			}
			else
			{
				txtPromoPoints.Text = null;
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboEvent.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidEvent"));
				return;
			}
			if (DateTime.Compare(FromDate.Value.Date, ToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidPromoPointsDate"));
				grdAllRecords.DataSource = null;
				return;
			}
			DataTable dataSource = new RewardPromoPointsDAL().SearchCustomers(FromDate.Value, ToDate.Value, Conversions.ToInteger(cboEvent.SelectedValue), Conversions.ToInteger(cboCardType.SelectedValue));
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			if (grdAllRecords.RowCount <= 0)
			{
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable == null)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCust"));
				return;
			}
			DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
			dataTable2.AcceptChanges();
			foreach (DataRow row in dataTable2.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], "True", TextCompare: false))
				{
					DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select one_point_equal from tbldefgrouppolicy where member_type_id=", row["member_type_id"]), "")));
					if (dataRow2 == null)
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Group policy against the card type ", row["Member Type"]), " is not defined.Please define the policy first.")));
					}
				}
			}
			dataTable.AcceptChanges();
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Select"].ToString(), "True", TextCompare: false) == 0)
				{
					num = checked(num + 1);
				}
			}
			if (num == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCust"));
				return;
			}
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select HOPromoPoints as promopoints,SMS from tblDefLoyaltyClubPromoPoints where tblDefLoyaltyClubPromoPoints.eventID=", cboEvent.SelectedValue), ""));
			DataRow dataRow4 = new DALReports().ReturnDataRow(strSql);
			if (dataRow4 != null)
			{
				points = Conversions.ToDecimal(dataRow4["promopoints"]);
				if (decimal.Compare(points, 0m) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgPromoPointsConfigReq"));
					return;
				}
			}
			if (chkSendSMS.Checked)
			{
				MessageText = Conversions.ToString(dataRow4["SMS"]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MessageText, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgConfigSMS"));
					return;
				}
			}
			FillModel();
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult != DialogResult.Yes || !new RewardPromoPointsDAL().Save(mobjModel))
			{
				return;
			}
			if (chkSendSMS.Checked)
			{
				SendSMS();
				if (countCell > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvldCellNum"));
				}
			}
			btnSearch_Click(null, null);
			btnSearchCust_Click(null, null);
			chkSelectAll.Checked = false;
			chkSendSMS.Checked = false;
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearchCust_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDateSrch.Value.Date, dtpToDateSrch.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidPromoPointsDate"));
				grdAllRecords.DataSource = null;
				return;
			}
			DataTable dataSource = new RewardPromoPointsDAL().SearchSavedCustomers(dtpFromDateSrch.Value, dtpToDateSrch.Value, Conversions.ToInteger(cboEventSrch.SelectedValue));
			grdSearch.DataSource = dataSource;
			grdSearch.RetrieveStructure();
			grdSearch.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[5].Visible = false;
			grdSearch.RootTable.Columns[6].Visible = false;
			grdSearch.RootTable.Columns[7].Visible = false;
			grdSearch.RootTable.Columns[8].Visible = false;
			grdSearch.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSearch.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			if (grdSearch.RowCount <= 0)
			{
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

	public void BuildMobile()
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				StrMobile = string.Empty;
				countCell = 0;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				int num = default(int);
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], true, TextCompare: false))
					{
						continue;
					}
					num++;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(row["Contact #"], null, "Length", new object[0], null, null, null), 0, TextCompare: false))
					{
						string text = Conversions.ToString(row["Contact #"]);
						if (text.Length >= 10)
						{
							string text2 = text.Substring(0, 2);
							string text3 = text.Trim().Replace("-", "").Replace(" ", "")
								.Replace(".", "");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
							{
								text3 = "92" + text3.Remove(0, 3);
							}
							if ((text3.Length == 11) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
							{
								text3 = "92" + text3;
							}
							if ((text3.Length < 12) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
							{
								countCell++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(row["Customer Name"], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(row["Contact #"], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), "Invalid mobile number.");
							}
							else if (!StrMobile.Contains(text3))
							{
								StrMobile = StrMobile + text3 + ", ";
							}
						}
						else
						{
							countCell++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(row["Customer Name"], null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(row["Contact #"], null, "Trim", new object[0], null, null, null)), "Invalid mobile number.");
						}
					}
					else
					{
						countCell++;
						WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(row["Customer Name"], null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(row["Contact #"], null, "Trim", new object[0], null, null, null)), "Mobile number is not given.");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void WriteFile(string path, string CustName, string Moble, string reason)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt");
			streamWriter.WriteLine("Name = '" + CustName + "'     Number = '" + Moble + "'     Number = '" + reason + "'");
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CallToBizSMS()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobileForBizSMS();
			int num = 0;
			int num2 = 0;
			if (MyProject.Computer.Network.IsAvailable)
			{
				SMSLogDAL sMSLogDAL = new SMSLogDAL();
				string text = sMSLogDAL.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), numbers, MessageText.Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")));
				if (text.Contains("SMS Sent Successfully."))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(text.ToString());
					result = true;
					return result;
				}
				if (text.Contains("Invalid Number"))
				{
					throw new Exception("Cell number you entered is not Correct");
				}
				if (text.Contains("Insufficent Balance"))
				{
					throw new Exception("Insufficient Credit in account for this SMS.");
				}
				if (text.Contains("Your Package Has Been Expire"))
				{
					throw new Exception("Either your SMS package has been expired or you have provided invalid user name or password");
				}
				if (text.Contains("Invalid Short Code"))
				{
					throw new Exception(" Brand name is not correctly mentioned at System Configuration > SMS/Webstore tab. Kindly correct it and try again ");
				}
				throw new Exception(text.ToString());
			}
			MessageBox.Show("Please Connect to the Internet First . ", "Candela");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	public Array BuildMobileForBizSMS()
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				StrMobile = string.Empty;
				int num = 0;
				int num2 = 0;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], true, TextCompare: false))
					{
						continue;
					}
					if (num != 500)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(row["Contact #"], null, "Length", new object[0], null, null, null), 0, TextCompare: false))
						{
							string text = Conversions.ToString(row["Contact #"]);
							if (text.Length >= 10)
							{
								string text2 = text.Substring(0, 2);
								string text3 = text.Trim().Replace("-", "").Replace(" ", "")
									.Replace(".", "");
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
								{
									text3 = text3.Substring(1, text3.Length - 1);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
									{
										text3 = "92" + text3;
									}
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
								{
									text3 = text3.Substring(1, text3.Length - 1);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
									{
										text3 = "92" + text3;
									}
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
								{
									text3 = "92" + text3.Remove(0, 3);
								}
								if ((text3.Length == 11) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
								{
									text3 = "92" + text3;
								}
								if ((text3.Length < 12) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
								{
									countCell++;
									WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(row["Customer Name"], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(row["Contact #"], null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null)), "Invalid mobile number.");
								}
								else if (!StrMobile.Contains(text3))
								{
									num++;
									StrMobile = StrMobile + text3 + ", ";
								}
							}
							else
							{
								countCell++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(row["Customer Name"], null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(row["Contact #"], null, "Trim", new object[0], null, null, null)), "Invalid mobile number.");
							}
						}
						else
						{
							countCell++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOGForPromo.txt", Conversions.ToString(NewLateBinding.LateGet(row["Customer Name"], null, "Trim", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(row["Contact #"], null, "Trim", new object[0], null, null, null)), "Mobile number is not given.");
						}
					}
					else
					{
						numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
						numbers[num2] = StrMobile;
						StrMobile = "";
						num2++;
						num = 0;
					}
				}
				if (num < 500)
				{
					numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
					numbers[num2] = StrMobile;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			Array result = default(Array);
			return result;
		}
	}

	private bool CallToSMS4ConnectService()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobile();
			int num = 0;
			int num2 = 0;
			if (MyProject.Computer.Network.IsAvailable)
			{
				SMSLogDAL sMSLogDAL = new SMSLogDAL();
				if (StrMobile.Length > 0)
				{
					if (sMSLogDAL.SendSMSToRecipientsFromAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), StrMobile.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), MessageText.Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))))
					{
						string[] array = StrMobile.Split(',');
						if (array.Length > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgSentSuxfully"));
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgNotSentSuxfully"));
					}
				}
				result = true;
				return result;
			}
			MessageBox.Show("Please Connect to the Internet First . ", "Candela");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message.Trim().ToString(), "Insufficient Credit in account for this SMS.", TextCompare: false) == 0)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSMSInsufficientCredit"));
			}
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	public void SendSMS()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
			{
				CallToBizSMS();
			}
			else
			{
				CallToSMS4ConnectService();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message.Trim().ToString(), "Insufficient Credit in account for this SMS.", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSMSInsufficientCredit"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkSelectAll.Checked)
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[4].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[4].Value = false;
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

	private void TabCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabCity.SelectedIndex == 1)
			{
				btnSave.Enabled = false;
				chkSendSMS.Checked = false;
				chkSendSMS.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
				chkSendSMS.Enabled = true;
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

	private void cboCardType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select one_point_equal from tbldefGrouppolicy where member_type_id =", cboCardType.SelectedValue), "")));
			if (dataRow != null)
			{
				onePointVal = Conversions.ToDecimal(dataRow[0]);
			}
			else
			{
				onePointVal = 0m;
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

	private void btnConPromoPoints_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = new MDIParent1();
			frmPromoPoints frmPromoPoints2 = new frmPromoPoints();
			frmPromoPoints2.MdiParent = MdiParent;
			frmPromoPoints2.StartPosition = FormStartPosition.CenterParent;
			frmPromoPoints2.ShowInTaskbar = false;
			frmPromoPoints2.TabCity.SelectedIndex = 1;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmPromoPoints2, "frmPromoPoints");
			frmPromoPoints2.Show();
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
