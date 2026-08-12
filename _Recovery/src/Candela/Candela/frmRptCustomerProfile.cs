using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptCustomerProfile : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ReportTab")]
	private TabControl _ReportTab;

	[AccessedThroughProperty("TpCustomerProfile")]
	private TabPage _TpCustomerProfile;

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

	[AccessedThroughProperty("grpSeacrhCriteria")]
	private GroupBox _grpSeacrhCriteria;

	[AccessedThroughProperty("txtSearchCustAdd")]
	private TextBox _txtSearchCustAdd;

	[AccessedThroughProperty("lblSearchCustAdd")]
	private Label _lblSearchCustAdd;

	[AccessedThroughProperty("grpdates")]
	private GroupBox _grpdates;

	[AccessedThroughProperty("chkDates")]
	private CheckBox _chkDates;

	[AccessedThroughProperty("dtpSearchStartDate")]
	private DateTimePicker _dtpSearchStartDate;

	[AccessedThroughProperty("lblSearchStartDate")]
	private Label _lblSearchStartDate;

	[AccessedThroughProperty("lblSearchEndDate")]
	private Label _lblSearchEndDate;

	[AccessedThroughProperty("dtpSearchEndDate")]
	private DateTimePicker _dtpSearchEndDate;

	[AccessedThroughProperty("txtSearchSpouseName")]
	private TextBox _txtSearchSpouseName;

	[AccessedThroughProperty("lblSearchSpouseName")]
	private Label _lblSearchSpouseName;

	[AccessedThroughProperty("btnPrintReport")]
	private Button _btnPrintReport;

	[AccessedThroughProperty("txtSearchMobilePhone")]
	private TextBox _txtSearchMobilePhone;

	[AccessedThroughProperty("lblSearchMobile")]
	private Label _lblSearchMobile;

	[AccessedThroughProperty("txtSearchPhoneOff")]
	private TextBox _txtSearchPhoneOff;

	[AccessedThroughProperty("lblSeacrhPhoneOff")]
	private Label _lblSeacrhPhoneOff;

	[AccessedThroughProperty("txtSearchPhoneRes")]
	private TextBox _txtSearchPhoneRes;

	[AccessedThroughProperty("lblSearchPhoneRes")]
	private Label _lblSearchPhoneRes;

	[AccessedThroughProperty("txtSearchCustomerName")]
	private TextBox _txtSearchCustomerName;

	[AccessedThroughProperty("lblCustomerSearchName")]
	private Label _lblCustomerSearchName;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private int intpbShopID;

	private string ShopCode;

	internal virtual TabControl ReportTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReportTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ReportTab = value;
		}
	}

	internal virtual TabPage TpCustomerProfile
	{
		[DebuggerNonUserCode]
		get
		{
			return _TpCustomerProfile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TpCustomerProfile_Click;
			if (_TpCustomerProfile != null)
			{
				_TpCustomerProfile.Click -= value2;
			}
			_TpCustomerProfile = value;
			if (_TpCustomerProfile != null)
			{
				_TpCustomerProfile.Click += value2;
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

	internal virtual GroupBox grpSeacrhCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSeacrhCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSeacrhCriteria = value;
		}
	}

	internal virtual TextBox txtSearchCustAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCustAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCustAdd = value;
		}
	}

	internal virtual Label lblSearchCustAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchCustAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchCustAdd = value;
		}
	}

	internal virtual GroupBox grpdates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpdates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpdates = value;
		}
	}

	internal virtual CheckBox chkDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDates_CheckedChanged;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged -= value2;
			}
			_chkDates = value;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpSearchStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchStartDate = value;
		}
	}

	internal virtual Label lblSearchStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchStartDate = value;
		}
	}

	internal virtual Label lblSearchEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpSearchEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchEndDate = value;
		}
	}

	internal virtual TextBox txtSearchSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchSpouseName = value;
		}
	}

	internal virtual Label lblSearchSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchSpouseName = value;
		}
	}

	internal virtual Button btnPrintReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintReport_Click;
			if (_btnPrintReport != null)
			{
				_btnPrintReport.Click -= value2;
			}
			_btnPrintReport = value;
			if (_btnPrintReport != null)
			{
				_btnPrintReport.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSearchMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchMobilePhone = value;
		}
	}

	internal virtual Label lblSearchMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchMobile = value;
		}
	}

	internal virtual TextBox txtSearchPhoneOff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhoneOff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchPhoneOff = value;
		}
	}

	internal virtual Label lblSeacrhPhoneOff
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeacrhPhoneOff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeacrhPhoneOff = value;
		}
	}

	internal virtual TextBox txtSearchPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchPhoneRes = value;
		}
	}

	internal virtual Label lblSearchPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchPhoneRes = value;
		}
	}

	internal virtual TextBox txtSearchCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCustomerName = value;
		}
	}

	internal virtual Label lblCustomerSearchName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerSearchName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerSearchName = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRptCustomerProfile()
	{
		base.Load += frmRptCustomerProfile_Load;
		base.KeyDown += frmRptCustomerProfile_KeyDown;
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
		this.ReportTab = new System.Windows.Forms.TabControl();
		this.TpCustomerProfile = new System.Windows.Forms.TabPage();
		this.grpSeacrhCriteria = new System.Windows.Forms.GroupBox();
		this.txtSearchCustAdd = new System.Windows.Forms.TextBox();
		this.lblSearchCustAdd = new System.Windows.Forms.Label();
		this.grpdates = new System.Windows.Forms.GroupBox();
		this.chkDates = new System.Windows.Forms.CheckBox();
		this.dtpSearchStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblSearchStartDate = new System.Windows.Forms.Label();
		this.lblSearchEndDate = new System.Windows.Forms.Label();
		this.dtpSearchEndDate = new System.Windows.Forms.DateTimePicker();
		this.txtSearchSpouseName = new System.Windows.Forms.TextBox();
		this.lblSearchSpouseName = new System.Windows.Forms.Label();
		this.btnPrintReport = new System.Windows.Forms.Button();
		this.txtSearchMobilePhone = new System.Windows.Forms.TextBox();
		this.lblSearchMobile = new System.Windows.Forms.Label();
		this.txtSearchPhoneOff = new System.Windows.Forms.TextBox();
		this.lblSeacrhPhoneOff = new System.Windows.Forms.Label();
		this.txtSearchPhoneRes = new System.Windows.Forms.TextBox();
		this.lblSearchPhoneRes = new System.Windows.Forms.Label();
		this.txtSearchCustomerName = new System.Windows.Forms.TextBox();
		this.lblCustomerSearchName = new System.Windows.Forms.Label();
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
		this.ReportTab.SuspendLayout();
		this.TpCustomerProfile.SuspendLayout();
		this.grpSeacrhCriteria.SuspendLayout();
		this.grpdates.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.ReportTab.Controls.Add(this.TpCustomerProfile);
		System.Windows.Forms.TabControl reportTab = this.ReportTab;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		reportTab.Location = location;
		this.ReportTab.Name = "ReportTab";
		this.ReportTab.SelectedIndex = 0;
		System.Windows.Forms.TabControl reportTab2 = this.ReportTab;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		reportTab2.Size = size;
		this.ReportTab.TabIndex = 0;
		this.TpCustomerProfile.BackColor = System.Drawing.SystemColors.Control;
		this.TpCustomerProfile.Controls.Add(this.grpSeacrhCriteria);
		System.Windows.Forms.TabPage tpCustomerProfile = this.TpCustomerProfile;
		location = new System.Drawing.Point(4, 22);
		tpCustomerProfile.Location = location;
		this.TpCustomerProfile.Name = "TpCustomerProfile";
		System.Windows.Forms.TabPage tpCustomerProfile2 = this.TpCustomerProfile;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tpCustomerProfile2.Padding = padding;
		System.Windows.Forms.TabPage tpCustomerProfile3 = this.TpCustomerProfile;
		size = new System.Drawing.Size(1020, 535);
		tpCustomerProfile3.Size = size;
		this.TpCustomerProfile.TabIndex = 0;
		this.TpCustomerProfile.Text = "Customer Profile Report";
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchCustAdd);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchCustAdd);
		this.grpSeacrhCriteria.Controls.Add(this.grpdates);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchSpouseName);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchSpouseName);
		this.grpSeacrhCriteria.Controls.Add(this.btnPrintReport);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchMobilePhone);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchMobile);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchPhoneOff);
		this.grpSeacrhCriteria.Controls.Add(this.lblSeacrhPhoneOff);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchPhoneRes);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchPhoneRes);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchCustomerName);
		this.grpSeacrhCriteria.Controls.Add(this.lblCustomerSearchName);
		System.Windows.Forms.GroupBox groupBox = this.grpSeacrhCriteria;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.grpSeacrhCriteria.Name = "grpSeacrhCriteria";
		System.Windows.Forms.GroupBox groupBox2 = this.grpSeacrhCriteria;
		size = new System.Drawing.Size(1008, 191);
		groupBox2.Size = size;
		this.grpSeacrhCriteria.TabIndex = 2;
		this.grpSeacrhCriteria.TabStop = false;
		this.grpSeacrhCriteria.Text = "Search Criteria";
		System.Windows.Forms.TextBox textBox = this.txtSearchCustAdd;
		location = new System.Drawing.Point(118, 45);
		textBox.Location = location;
		this.txtSearchCustAdd.MaxLength = 250;
		this.txtSearchCustAdd.Name = "txtSearchCustAdd";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchCustAdd;
		size = new System.Drawing.Size(396, 20);
		textBox2.Size = size;
		this.txtSearchCustAdd.TabIndex = 2;
		this.txtSearchCustAdd.Tag = "IsRequired";
		System.Windows.Forms.Label label = this.lblSearchCustAdd;
		location = new System.Drawing.Point(10, 48);
		label.Location = location;
		this.lblSearchCustAdd.Name = "lblSearchCustAdd";
		System.Windows.Forms.Label label2 = this.lblSearchCustAdd;
		size = new System.Drawing.Size(104, 15);
		label2.Size = size;
		this.lblSearchCustAdd.TabIndex = 12;
		this.lblSearchCustAdd.Text = "Customer Address";
		this.grpdates.Controls.Add(this.chkDates);
		this.grpdates.Controls.Add(this.dtpSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchEndDate);
		this.grpdates.Controls.Add(this.dtpSearchEndDate);
		System.Windows.Forms.GroupBox groupBox3 = this.grpdates;
		location = new System.Drawing.Point(304, 70);
		groupBox3.Location = location;
		this.grpdates.Name = "grpdates";
		System.Windows.Forms.GroupBox groupBox4 = this.grpdates;
		size = new System.Drawing.Size(210, 83);
		groupBox4.Size = size;
		this.grpdates.TabIndex = 10;
		this.grpdates.TabStop = false;
		this.chkDates.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkDates;
		location = new System.Drawing.Point(4, -1);
		checkBox.Location = location;
		this.chkDates.Name = "chkDates";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDates;
		size = new System.Drawing.Size(122, 17);
		checkBox2.Size = size;
		this.chkDates.TabIndex = 0;
		this.chkDates.Text = "Include Date Range";
		this.chkDates.UseVisualStyleBackColor = true;
		this.dtpSearchStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSearchStartDate;
		location = new System.Drawing.Point(99, 21);
		dateTimePicker.Location = location;
		this.dtpSearchStartDate.Name = "dtpSearchStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSearchStartDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtpSearchStartDate.TabIndex = 2;
		System.Windows.Forms.Label label3 = this.lblSearchStartDate;
		location = new System.Drawing.Point(26, 24);
		label3.Location = location;
		this.lblSearchStartDate.Name = "lblSearchStartDate";
		System.Windows.Forms.Label label4 = this.lblSearchStartDate;
		size = new System.Drawing.Size(67, 15);
		label4.Size = size;
		this.lblSearchStartDate.TabIndex = 1;
		this.lblSearchStartDate.Text = "Start Date";
		System.Windows.Forms.Label label5 = this.lblSearchEndDate;
		location = new System.Drawing.Point(26, 49);
		label5.Location = location;
		this.lblSearchEndDate.Name = "lblSearchEndDate";
		System.Windows.Forms.Label label6 = this.lblSearchEndDate;
		size = new System.Drawing.Size(68, 15);
		label6.Size = size;
		this.lblSearchEndDate.TabIndex = 3;
		this.lblSearchEndDate.Text = "End Date";
		this.dtpSearchEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpSearchEndDate;
		location = new System.Drawing.Point(99, 46);
		dateTimePicker3.Location = location;
		this.dtpSearchEndDate.Name = "dtpSearchEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpSearchEndDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker4.Size = size;
		this.dtpSearchEndDate.TabIndex = 4;
		System.Windows.Forms.TextBox textBox3 = this.txtSearchSpouseName;
		location = new System.Drawing.Point(118, 71);
		textBox3.Location = location;
		this.txtSearchSpouseName.MaxLength = 15;
		this.txtSearchSpouseName.Name = "txtSearchSpouseName";
		System.Windows.Forms.TextBox textBox4 = this.txtSearchSpouseName;
		size = new System.Drawing.Size(161, 20);
		textBox4.Size = size;
		this.txtSearchSpouseName.TabIndex = 3;
		this.txtSearchSpouseName.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblSearchSpouseName;
		location = new System.Drawing.Point(10, 74);
		label7.Location = location;
		this.lblSearchSpouseName.Name = "lblSearchSpouseName";
		System.Windows.Forms.Label label8 = this.lblSearchSpouseName;
		size = new System.Drawing.Size(104, 15);
		label8.Size = size;
		this.lblSearchSpouseName.TabIndex = 2;
		this.lblSearchSpouseName.Text = "Spouse Name";
		System.Windows.Forms.Button button = this.btnPrintReport;
		location = new System.Drawing.Point(402, 159);
		button.Location = location;
		this.btnPrintReport.Name = "btnPrintReport";
		System.Windows.Forms.Button button2 = this.btnPrintReport;
		size = new System.Drawing.Size(112, 26);
		button2.Size = size;
		this.btnPrintReport.TabIndex = 7;
		this.btnPrintReport.Tag = "HideText";
		this.btnPrintReport.Text = "Print Report";
		this.btnPrintReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtSearchMobilePhone;
		location = new System.Drawing.Point(118, 149);
		textBox5.Location = location;
		this.txtSearchMobilePhone.MaxLength = 15;
		this.txtSearchMobilePhone.Name = "txtSearchMobilePhone";
		System.Windows.Forms.TextBox textBox6 = this.txtSearchMobilePhone;
		size = new System.Drawing.Size(161, 20);
		textBox6.Size = size;
		this.txtSearchMobilePhone.TabIndex = 6;
		this.txtSearchMobilePhone.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblSearchMobile;
		location = new System.Drawing.Point(10, 152);
		label9.Location = location;
		this.lblSearchMobile.Name = "lblSearchMobile";
		System.Windows.Forms.Label label10 = this.lblSearchMobile;
		size = new System.Drawing.Size(73, 15);
		label10.Size = size;
		this.lblSearchMobile.TabIndex = 8;
		this.lblSearchMobile.Text = "Mobile";
		System.Windows.Forms.TextBox textBox7 = this.txtSearchPhoneOff;
		location = new System.Drawing.Point(118, 123);
		textBox7.Location = location;
		this.txtSearchPhoneOff.MaxLength = 15;
		this.txtSearchPhoneOff.Name = "txtSearchPhoneOff";
		System.Windows.Forms.TextBox textBox8 = this.txtSearchPhoneOff;
		size = new System.Drawing.Size(161, 20);
		textBox8.Size = size;
		this.txtSearchPhoneOff.TabIndex = 5;
		this.txtSearchPhoneOff.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblSeacrhPhoneOff;
		location = new System.Drawing.Point(10, 126);
		label11.Location = location;
		this.lblSeacrhPhoneOff.Name = "lblSeacrhPhoneOff";
		System.Windows.Forms.Label label12 = this.lblSeacrhPhoneOff;
		size = new System.Drawing.Size(82, 15);
		label12.Size = size;
		this.lblSeacrhPhoneOff.TabIndex = 6;
		this.lblSeacrhPhoneOff.Text = "Phone Office";
		System.Windows.Forms.TextBox textBox9 = this.txtSearchPhoneRes;
		location = new System.Drawing.Point(118, 97);
		textBox9.Location = location;
		this.txtSearchPhoneRes.MaxLength = 15;
		this.txtSearchPhoneRes.Name = "txtSearchPhoneRes";
		System.Windows.Forms.TextBox textBox10 = this.txtSearchPhoneRes;
		size = new System.Drawing.Size(161, 20);
		textBox10.Size = size;
		this.txtSearchPhoneRes.TabIndex = 4;
		this.txtSearchPhoneRes.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblSearchPhoneRes;
		location = new System.Drawing.Point(10, 100);
		label13.Location = location;
		this.lblSearchPhoneRes.Name = "lblSearchPhoneRes";
		System.Windows.Forms.Label label14 = this.lblSearchPhoneRes;
		size = new System.Drawing.Size(82, 15);
		label14.Size = size;
		this.lblSearchPhoneRes.TabIndex = 4;
		this.lblSearchPhoneRes.Text = "Phone Res.";
		System.Windows.Forms.TextBox textBox11 = this.txtSearchCustomerName;
		location = new System.Drawing.Point(118, 20);
		textBox11.Location = location;
		this.txtSearchCustomerName.MaxLength = 250;
		this.txtSearchCustomerName.Name = "txtSearchCustomerName";
		System.Windows.Forms.TextBox textBox12 = this.txtSearchCustomerName;
		size = new System.Drawing.Size(396, 20);
		textBox12.Size = size;
		this.txtSearchCustomerName.TabIndex = 1;
		this.txtSearchCustomerName.Tag = "IsRequired";
		System.Windows.Forms.Label label15 = this.lblCustomerSearchName;
		location = new System.Drawing.Point(10, 23);
		label15.Location = location;
		this.lblCustomerSearchName.Name = "lblCustomerSearchName";
		System.Windows.Forms.Label label16 = this.lblCustomerSearchName;
		size = new System.Drawing.Size(104, 15);
		label16.Size = size;
		this.lblCustomerSearchName.TabIndex = 0;
		this.lblCustomerSearchName.Text = "Customer Name";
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.ImageIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.ImageIndex = 6;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 12;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 2;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 10;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 13;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 3;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 9;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 9;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 14;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 1;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 7;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 15;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 0;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 7;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageIndex = 8;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 6;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.ReportTab);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRptCustomerProfile";
		this.Text = "Customer Profile Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.ReportTab.ResumeLayout(false);
		this.TpCustomerProfile.ResumeLayout(false);
		this.grpSeacrhCriteria.ResumeLayout(false);
		this.grpSeacrhCriteria.PerformLayout();
		this.grpdates.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void TpCustomerProfile_Click(object sender, EventArgs e)
	{
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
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
			Customer customer = mobjModel;
			customer.MemberName = funFilterReserveText(txtSearchCustomerName.Text);
			customer.CustAddress = funFilterReserveText(txtSearchCustAdd.Text);
			customer.SpouseName = funFilterReserveText(txtSearchSpouseName.Text);
			customer.PhoneOff = funFilterReserveText(txtSearchPhoneOff.Text);
			customer.PhoneRes = funFilterReserveText(txtSearchPhoneRes.Text);
			customer.PhoneMobile = funFilterReserveText(txtSearchMobilePhone.Text);
			customer.StartDate = Conversions.ToDate(Interaction.IIf(chkDates.Checked, dtpSearchStartDate.Value.ToString("yyyy-MM-dd"), DateTime.MinValue));
			customer.ExpiryDate = Conversions.ToDate(Interaction.IIf(chkDates.Checked, dtpSearchEndDate.Value.ToString("yyyy-MM-dd"), DateTime.MinValue));
			customer.ActivityLog.ShopID = -1;
			customer.ActivityLog.ScreenTitle = Text;
			customer.ActivityLog.LogGroup = "Customer Profile Report";
			customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customer = null;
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
		try
		{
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			mobjModel = new Customer();
			txtSearchCustomerName.Text = string.Empty;
			txtSearchCustAdd.Text = string.Empty;
			txtSearchSpouseName.Text = string.Empty;
			txtSearchPhoneOff.Text = string.Empty;
			txtSearchPhoneRes.Text = string.Empty;
			txtSearchMobilePhone.Text = string.Empty;
			dtpSearchStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpSearchEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			chkDates.Checked = true;
			ActiveControl = txtSearchCustomerName;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	private void frmRptCustomerProfile_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPrintReport_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			FillModel();
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void EnableDisableDates()
	{
		try
		{
			if (chkDates.Checked)
			{
				dtpSearchStartDate.Enabled = true;
				dtpSearchEndDate.Enabled = true;
			}
			else
			{
				dtpSearchStartDate.Enabled = false;
				dtpSearchEndDate.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkDates_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			EnableDisableDates();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Customer Reports\\rptCustomerProfile.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
			hashtable.Add("@member_name", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.MemberName == null, "", mobjModel.MemberName)));
			hashtable.Add("@cust_address", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.CustAddress == null, "", mobjModel.CustAddress)));
			hashtable.Add("@spouse_name", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.SpouseName == null, "", mobjModel.SpouseName)));
			hashtable.Add("@Phone_Res", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.PhoneRes == null, "", mobjModel.PhoneRes)));
			hashtable.Add("@Phone_Off", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.PhoneOff == null, "", mobjModel.PhoneOff)));
			hashtable.Add("@Phone_Mobile", RuntimeHelpers.GetObjectValue(Interaction.IIf(mobjModel.PhoneMobile == null, "", mobjModel.PhoneMobile)));
			hashtable.Add("@start_date", RuntimeHelpers.GetObjectValue(Interaction.IIf(DateTime.Compare(mobjModel.StartDate, DateTime.MinValue) == 0, "", mobjModel.StartDate.ToString("yyyy-MM-dd"))));
			hashtable.Add("@expiry_date", RuntimeHelpers.GetObjectValue(Interaction.IIf(DateTime.Compare(mobjModel.ExpiryDate, DateTime.MinValue) == 0, "", mobjModel.ExpiryDate.ToString("yyyy-MM-dd"))));
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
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

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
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

	private void frmRptCustomerProfile_KeyDown(object sender, KeyEventArgs e)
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
}
