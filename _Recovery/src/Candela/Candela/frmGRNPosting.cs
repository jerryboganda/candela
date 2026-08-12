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
public class frmGRNPosting : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtPostingNo")]
	private TextBox _txtPostingNo;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("dtpPostingDate")]
	private DateTimePicker _dtpPostingDate;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("dtpTimeStamp")]
	private DateTimePicker _dtpTimeStamp;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtUser")]
	private TextBox _txtUser;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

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

	[AccessedThroughProperty("dtpLastPosting")]
	private DateTimePicker _dtpLastPosting;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("dtpMergeToDate")]
	private DateTimePicker _dtpMergeToDate;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("dtpMergeFromDate")]
	private DateTimePicker _dtpMergeFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnMerge")]
	private Button _btnMerge;

	[AccessedThroughProperty("optFranchise")]
	private RadioButton _optFranchise;

	[AccessedThroughProperty("optCompanyOwned")]
	private RadioButton _optCompanyOwned;

	private DataTable mobjDTGRN;

	private GRNPosting mobjModel;

	private NameValueCollection mobjControlList;

	private SMSConfigurationDAL objdall;

	internal virtual TextBox txtPostingNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPostingNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPostingNo = value;
		}
	}

	internal virtual Label lblRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefNo = value;
		}
	}

	internal virtual DateTimePicker dtpPostingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPostingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPostingDate = value;
		}
	}

	internal virtual Label lblIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIssueDate = value;
		}
	}

	internal virtual DateTimePicker dtpTimeStamp
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTimeStamp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTimeStamp = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox txtUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUser = value;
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

	internal virtual DateTimePicker dtpLastPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpLastPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpLastPosting = value;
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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged += value2;
			}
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

	internal virtual DateTimePicker dtpMergeToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpMergeToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpMergeToDate = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual DateTimePicker dtpMergeFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpMergeFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpMergeFromDate = value;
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

	internal virtual Button btnMerge
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMerge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMerge_Click;
			if (_btnMerge != null)
			{
				_btnMerge.Click -= value2;
			}
			_btnMerge = value;
			if (_btnMerge != null)
			{
				_btnMerge.Click += value2;
			}
		}
	}

	internal virtual RadioButton optFranchise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optFranchise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optFranchise_Click;
			if (_optFranchise != null)
			{
				_optFranchise.Click -= value2;
			}
			_optFranchise = value;
			if (_optFranchise != null)
			{
				_optFranchise.Click += value2;
			}
		}
	}

	internal virtual RadioButton optCompanyOwned
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCompanyOwned;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCompanyOwned_Click;
			if (_optCompanyOwned != null)
			{
				_optCompanyOwned.Click -= value2;
			}
			_optCompanyOwned = value;
			if (_optCompanyOwned != null)
			{
				_optCompanyOwned.Click += value2;
			}
		}
	}

	public frmGRNPosting()
	{
		base.Activated += frmGRNPosting_Activated;
		base.FormClosing += frmGRNPosting_FormClosing;
		base.KeyDown += frmGRNPosting_KeyDown;
		base.Load += frmGRNPosting_Load;
		__ENCAddToList(this);
		objdall = new SMSConfigurationDAL();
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
		this.txtPostingNo = new System.Windows.Forms.TextBox();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.dtpPostingDate = new System.Windows.Forms.DateTimePicker();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.dtpTimeStamp = new System.Windows.Forms.DateTimePicker();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtUser = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.dtpLastPosting = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.optFranchise = new System.Windows.Forms.RadioButton();
		this.optCompanyOwned = new System.Windows.Forms.RadioButton();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnMerge = new System.Windows.Forms.Button();
		this.dtpMergeToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpMergeFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtPostingNo;
		System.Drawing.Point location = new System.Drawing.Point(326, 8);
		textBox.Location = location;
		this.txtPostingNo.MaxLength = 50;
		this.txtPostingNo.Name = "txtPostingNo";
		System.Windows.Forms.TextBox textBox2 = this.txtPostingNo;
		System.Drawing.Size size = new System.Drawing.Size(131, 20);
		textBox2.Size = size;
		this.txtPostingNo.TabIndex = 11;
		this.txtPostingNo.Tag = "ReadOnly";
		this.txtPostingNo.Visible = false;
		System.Windows.Forms.Label label = this.lblRefNo;
		location = new System.Drawing.Point(255, 11);
		label.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label2 = this.lblRefNo;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.lblRefNo.TabIndex = 12;
		this.lblRefNo.Text = "Posting No";
		this.lblRefNo.Visible = false;
		this.dtpPostingDate.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpPostingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpPostingDate;
		location = new System.Drawing.Point(123, 68);
		dateTimePicker.Location = location;
		this.dtpPostingDate.Name = "dtpPostingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpPostingDate;
		size = new System.Drawing.Size(161, 20);
		dateTimePicker2.Size = size;
		this.dtpPostingDate.TabIndex = 1;
		System.Windows.Forms.Label label3 = this.lblIssueDate;
		location = new System.Drawing.Point(15, 68);
		label3.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label4 = this.lblIssueDate;
		size = new System.Drawing.Size(102, 18);
		label4.Size = size;
		this.lblIssueDate.TabIndex = 14;
		this.lblIssueDate.Text = "New Posting Date";
		this.dtpTimeStamp.Checked = false;
		this.dtpTimeStamp.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpTimeStamp.Enabled = false;
		this.dtpTimeStamp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTimeStamp;
		location = new System.Drawing.Point(452, 68);
		dateTimePicker3.Location = location;
		this.dtpTimeStamp.Name = "dtpTimeStamp";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTimeStamp;
		size = new System.Drawing.Size(173, 20);
		dateTimePicker4.Size = size;
		this.dtpTimeStamp.TabIndex = 19;
		System.Windows.Forms.Label label5 = this.Label13;
		location = new System.Drawing.Point(323, 72);
		label5.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label6 = this.Label13;
		size = new System.Drawing.Size(136, 13);
		label6.Size = size;
		this.Label13.TabIndex = 20;
		this.Label13.Text = "Transaction Timestamp";
		System.Windows.Forms.TextBox textBox3 = this.txtUser;
		location = new System.Drawing.Point(693, 37);
		textBox3.Location = location;
		this.txtUser.MaxLength = 50;
		this.txtUser.Name = "txtUser";
		System.Windows.Forms.TextBox textBox4 = this.txtUser;
		size = new System.Drawing.Size(131, 20);
		textBox4.Size = size;
		this.txtUser.TabIndex = 21;
		this.txtUser.Tag = "ReadOnly";
		this.txtUser.Visible = false;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(656, 44);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label8.Size = size;
		this.Label1.TabIndex = 22;
		this.Label1.Text = "User";
		this.Label1.Visible = false;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(6, 114);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(1007, 397);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 23;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(998, 351);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		location = new System.Drawing.Point(2, 546);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1023, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 24;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(966, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 6;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.dtpLastPosting.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpLastPosting.Enabled = false;
		this.dtpLastPosting.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpLastPosting;
		location = new System.Drawing.Point(123, 44);
		dateTimePicker5.Location = location;
		this.dtpLastPosting.Name = "dtpLastPosting";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpLastPosting;
		size = new System.Drawing.Size(161, 20);
		dateTimePicker6.Size = size;
		this.dtpLastPosting.TabIndex = 0;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(15, 44);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(81, 18);
		label10.Size = size;
		this.Label2.TabIndex = 26;
		this.Label2.Text = "Posting From";
		this.Label3.AccessibleDescription = "Title";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(14, 8);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(129, 24);
		label12.Size = size;
		this.Label3.TabIndex = 27;
		this.Label3.Tag = "";
		this.Label3.Text = "GRN Posting";
		this.Panel2.Controls.Add(this.optFranchise);
		this.Panel2.Controls.Add(this.optCompanyOwned);
		this.Panel2.Controls.Add(this.dtpLastPosting);
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Controls.Add(this.txtUser);
		this.Panel2.Controls.Add(this.Label2);
		this.Panel2.Controls.Add(this.dtpTimeStamp);
		this.Panel2.Controls.Add(this.lblIssueDate);
		this.Panel2.Controls.Add(this.txtPostingNo);
		this.Panel2.Controls.Add(this.Label13);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.dtpPostingDate);
		this.Panel2.Controls.Add(this.lblRefNo);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(6, 9);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1006, 99);
		panel5.Size = size;
		this.Panel2.TabIndex = 28;
		this.optFranchise.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optFranchise;
		location = new System.Drawing.Point(476, 37);
		radioButton.Location = location;
		this.optFranchise.Name = "optFranchise";
		System.Windows.Forms.RadioButton radioButton2 = this.optFranchise;
		size = new System.Drawing.Size(104, 17);
		radioButton2.Size = size;
		this.optFranchise.TabIndex = 29;
		this.optFranchise.TabStop = true;
		this.optFranchise.Text = "Franchise Shops";
		this.optFranchise.UseVisualStyleBackColor = true;
		this.optCompanyOwned.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCompanyOwned;
		location = new System.Drawing.Point(476, 11);
		radioButton3.Location = location;
		this.optCompanyOwned.Name = "optCompanyOwned";
		System.Windows.Forms.RadioButton radioButton4 = this.optCompanyOwned;
		size = new System.Drawing.Size(139, 17);
		radioButton4.Size = size;
		this.optCompanyOwned.TabIndex = 28;
		this.optCompanyOwned.TabStop = true;
		this.optCompanyOwned.Text = "Company Owned Shops";
		this.optCompanyOwned.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(2, 2);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1027, 541);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 29;
		this.TabPage1.Controls.Add(this.Panel2);
		this.TabPage1.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1019, 515);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "GRN Posting";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.Panel3);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(1019, 515);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Merge GRNs";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.GroupBox1);
		System.Windows.Forms.Panel panel6 = this.Panel3;
		location = new System.Drawing.Point(4, 6);
		panel6.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1012, 503);
		panel7.Size = size;
		this.Panel3.TabIndex = 29;
		this.GroupBox1.Controls.Add(this.btnMerge);
		this.GroupBox1.Controls.Add(this.dtpMergeToDate);
		this.GroupBox1.Controls.Add(this.dtpMergeFromDate);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 8);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(355, 75);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 29;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Merge GRNs";
		System.Windows.Forms.Button button21 = this.btnMerge;
		location = new System.Drawing.Point(257, 43);
		button21.Location = location;
		this.btnMerge.Name = "btnMerge";
		System.Windows.Forms.Button button22 = this.btnMerge;
		size = new System.Drawing.Size(77, 23);
		button22.Size = size;
		this.btnMerge.TabIndex = 29;
		this.btnMerge.Text = "Merge GRNs";
		this.btnMerge.UseVisualStyleBackColor = true;
		this.dtpMergeToDate.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpMergeToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpMergeToDate;
		location = new System.Drawing.Point(82, 44);
		dateTimePicker7.Location = location;
		this.dtpMergeToDate.Name = "dtpMergeToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpMergeToDate;
		size = new System.Drawing.Size(169, 20);
		dateTimePicker8.Size = size;
		this.dtpMergeToDate.TabIndex = 25;
		this.dtpMergeFromDate.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtpMergeFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpMergeFromDate;
		location = new System.Drawing.Point(82, 20);
		dateTimePicker9.Location = location;
		this.dtpMergeFromDate.Name = "dtpMergeFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpMergeFromDate;
		size = new System.Drawing.Size(169, 20);
		dateTimePicker10.Size = size;
		this.dtpMergeFromDate.TabIndex = 13;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(5, 20);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(83, 18);
		label14.Size = size;
		this.Label6.TabIndex = 14;
		this.Label6.Text = "From Date:";
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(6, 44);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(62, 18);
		label16.Size = size;
		this.Label5.TabIndex = 26;
		this.Label5.Text = "To Date:";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(852, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 601);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmGRNPosting";
		this.Text = "GRN Posting";
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "dd/MM/yyyy hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[3].FormatString = "dd/MM/yyyy hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].AutoSize();
			grdAllRecords.RootTable.Columns[3].AutoSize();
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
			string text = "False";
			try
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("ManageGRNPostingatShop");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				text = "False";
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if ((mobjControlList["btnSave"] != null && ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3) | ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: false) == 0)))) ? true : false)
				{
					btnSave.Enabled = true;
				}
				else
				{
					btnSave.Enabled = false;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & !global::Utility.Utility.gblnIsReplicatedShop)
				{
					btnSave.Enabled = false;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				if ((mobjControlList["btnDelete"] != null && ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3) | ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: false) == 0)))) ? true : false)
				{
					btnDelete.Enabled = true;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & !global::Utility.Utility.gblnIsReplicatedShop)
				{
					btnDelete.Enabled = false;
				}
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
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: false) == 0) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & !global::Utility.Utility.gblnIsReplicatedShop)
				{
					btnUpdate.Enabled = false;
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
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns["Posting No."], AggregateFunction.Max), grdAllRecords.GetRow().Cells["Posting No."].Value, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Only last record can be deleted");
					return false;
				}
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					FillModel(Condition);
					if (new GRNPostingDAL().Delete(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-GRNP-001", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName.Contains("Select"), "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?PostingID?="), mobjModel.GRN_CostPosting_ID.ToString()), ";?PostingDate?="), mobjModel.Posting_Date.ToString()), ";?User?="), txtUser.Text.Trim()), "")));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						ModUtlGlobalFunctions.ShowInformationMessage("Record deleted");
						GetAllRecords();
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Record not deleted");
					}
					ReSetControls("Delete");
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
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
		mobjModel = new GRNPosting();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: false) == 0)
			{
				mobjModel.Posting_Date = dtpPostingDate.Value;
				mobjModel.Posting_TimeStamp = dtpTimeStamp.Value;
				mobjModel.UserName = txtUser.Text;
				if (!dtpLastPosting.Enabled)
				{
					mobjModel.Last_Posting_Date = DateAndTime.DateAdd(DateInterval.Minute, 1.0, dtpLastPosting.Value);
				}
				else
				{
					mobjModel.Last_Posting_Date = dtpLastPosting.Value;
				}
				mobjModel.Shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			else
			{
				string value = Conversions.ToString(grdAllRecords.GetRow().Cells[0].Value);
				Convert.ToInt32(value);
				mobjModel.GRN_CostPosting_ID = Conversions.ToInteger(value);
				grdAllRecords.Row = 0;
				mobjModel.Posting_Date = Conversions.ToDate(grdAllRecords.GetRow(0).Cells[3].Value);
				if (grdAllRecords.RecordCount > 1)
				{
					mobjModel.Last_Posting_Date = Conversions.ToDate(grdAllRecords.GetRow(1).Cells[3].Value);
				}
				else
				{
					mobjModel.Last_Posting_Date = Conversions.ToDate("1900-01-01");
				}
			}
			mobjModel.CompanyOwned = Conversions.ToBoolean(Interaction.IIf(optCompanyOwned.Checked, true, false));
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
			DataTable allPostedGRNs = GRNPostingDAL.GetAllPostedGRNs(Conversions.ToBoolean(Interaction.IIf(optFranchise.Checked, false, true)));
			txtUser.Text = ModUtlVariables.gObjUserInfo.UserName;
			if (allPostedGRNs.Rows.Count < 1)
			{
				grdAllRecords.DataSource = null;
				dtpLastPosting.Value = DateAndTime.Now;
				btnDelete.Enabled = false;
				ReSetControls("GetAllRecords");
				return;
			}
			if ((mobjControlList["btnDelete"] != null && ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3))) ? true : false)
			{
				btnDelete.Enabled = true;
			}
			dtpLastPosting.Enabled = false;
			int num = checked(allPostedGRNs.Rows.Count - 1);
			dtpLastPosting.Text = allPostedGRNs.Rows[0]["Posting Date"].ToString();
			grdAllRecords.DataSource = allPostedGRNs;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			allPostedGRNs = null;
			DataTable dataTable = null;
			DataTable dataTable2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		DateTime t = Conversions.ToDate(Strings.Format(dtpLastPosting.Value, "dd-MMM-yyyy"));
		DateTime t2 = Conversions.ToDate(Strings.Format(dtpPostingDate.Value, "dd-MMM-yyyy"));
		if (!dtpLastPosting.Enabled)
		{
			if (DateTime.Compare(DateAndTime.DateAdd(DateInterval.Minute, 1.0, dtpLastPosting.Value), dtpPostingDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Posting date should be greater than last posting date ");
				dtpPostingDate.Focus();
				return false;
			}
		}
		else if (DateTime.Compare(t2, t) < 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Posting date should be greater than last posting date");
			dtpPostingDate.Focus();
			return false;
		}
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		if (grdAllRecords.RowCount == 0)
		{
			dtpLastPosting.Enabled = true;
			string lastPostingDate = GRNPostingDAL.GetLastPostingDate(Conversions.ToBoolean(Interaction.IIf(optFranchise.Checked, false, true)));
			DateTime dateTime = DateTime.Parse(lastPostingDate).AddDays(-1.0);
			dtpLastPosting.Text = dateTime.ToString();
		}
		else
		{
			dtpLastPosting.Enabled = false;
			dtpPostingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: false) == 0)
		{
			optCompanyOwned.Visible = true;
			optFranchise.Visible = true;
		}
		else
		{
			optCompanyOwned.Visible = false;
			optFranchise.Visible = false;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
		{
			optCompanyOwned.Checked = true;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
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
				if (dialogResult == DialogResult.Yes)
				{
					FillModel(Condition);
					btnSave.Enabled = false;
					btnDelete.Enabled = false;
					btnExit.Enabled = false;
					if (new GRNPostingDAL().Save(mobjModel))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Record Saved");
						GetAllRecords();
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Record not saved");
					}
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					btnExit.Enabled = true;
					ReSetControls("Save");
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
		btnFirst.Enabled = false;
		btnLast.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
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

	private void frmGRNPosting_Activated(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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

	private void frmGRNPosting_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmGRNPosting_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
					Save("Save");
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete("Delete");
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "GRN Posting");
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

	private void frmGRNPosting_Load(object sender, EventArgs e)
	{
		mobjControlList = GetFormSecurityControls(Name);
		SetButtonImages();
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		GetAllRecords();
		SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
		ReSetControls();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MergeGRNGRROnPosting").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			setLastMergedDate();
		}
		else
		{
			TabControl1.TabPages.Remove(TabPage2);
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount == 0)
		{
			return;
		}
		Button button = (Button)sender;
		checked
		{
			try
			{
				if (Information.IsNothing(button))
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row -= 1;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row = 0;
					}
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
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0 && grdAllRecords.Row >= 0)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save("Save");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete("Delete");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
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

	public NameValueCollection GetFormSecurityControls(string strFromName)
	{
		checked
		{
			try
			{
				NameValueCollection nameValueCollection = new NameValueCollection();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString()], "[Form Name] ='" + strFromName + "'");
				if (filterDataFromDataTable.Count > 0)
				{
					int num = filterDataFromDataTable.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						nameValueCollection.Add(filterDataFromDataTable[num2]["Control Name"].ToString(), filterDataFromDataTable[num2]["Control Caption"].ToString());
						num2++;
					}
					return nameValueCollection;
				}
				return nameValueCollection;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
	}

	private void btnMerge_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpMergeFromDate.Value, dtpMergeToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDateValidation"));
				dtpMergeFromDate.Focus();
				return;
			}
			string commandText = "Update tblMushroomcommon set membership_card_expiry='" + Conversions.ToString(dtpMergeFromDate.Value) + "'";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			mobjModel = new GRNPosting();
			mobjModel.Posting_Date = dtpMergeToDate.Value;
			mobjModel.Last_Posting_Date = dtpMergeFromDate.Value;
			mobjModel.Shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if (new GRNPostingDAL().MergeGRNAndGRRs(mobjModel))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Merging has been completed successfully.");
				commandText = "Update tblMushroomcommon set membership_card_expiry='" + Conversions.ToString(dtpMergeToDate.Value) + "'";
				SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				setLastMergedDate();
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

	private void setLastMergedDate()
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select membership_card_expiry from tblMushroomcommon");
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					dtpMergeFromDate.Value = CBOCollectionDAL.GetServerDateTime();
				}
				else
				{
					dtpMergeFromDate.Value = Conversions.ToDate(dataRow[0]);
				}
			}
			else
			{
				dtpMergeFromDate.Value = CBOCollectionDAL.GetServerDateTime();
			}
			dtpMergeToDate.Value = dtpMergeFromDate.Value.AddDays(15.0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabControl1.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void optCompanyOwned_Click(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void optFranchise_Click(object sender, EventArgs e)
	{
		GetAllRecords();
	}
}
