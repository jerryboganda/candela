using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
public class frmExportDataToThrdParty : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("btnExportData")]
	private Button _btnExportData;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtBrowsPath")]
	private TextBox _txtBrowsPath;

	[AccessedThroughProperty("brwsPath")]
	private FolderBrowserDialog _brwsPath;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtFileName")]
	private TextBox _txtFileName;

	private int seq_num;

	private double _drAmount;

	private double _crAmount;

	private NameValueCollection mobjControlList;

	private string CashInHand_Acc;

	private string Sale_Acc;

	private string CreditCard_Acc;

	private string ShopExpense_Acc;

	private string Vat_Acc;

	private string ExpenseAcc;

	private string RevenueAcc;

	private string Purchase_acc;

	private string purchase_Tax_Acc;

	private DataTable dtData;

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
			_TabControl1 = value;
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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual Button btnExportData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExportData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExportData_Click;
			if (_btnExportData != null)
			{
				_btnExportData.Click -= value2;
			}
			_btnExportData = value;
			if (_btnExportData != null)
			{
				_btnExportData.Click += value2;
			}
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

	internal virtual TextBox txtBrowsPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBrowsPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBrowsPath = value;
		}
	}

	internal virtual FolderBrowserDialog brwsPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _brwsPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_brwsPath = value;
		}
	}

	internal virtual Button btnBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click -= value2;
			}
			_btnBrowse = value;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click += value2;
			}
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

	internal virtual TextBox txtFileName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFileName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFileName = value;
		}
	}

	public double dr_Amount
	{
		get
		{
			return _drAmount;
		}
		set
		{
			_drAmount = value;
		}
	}

	public double cr_Amount
	{
		get
		{
			return _crAmount;
		}
		set
		{
			_crAmount = value;
		}
	}

	public frmExportDataToThrdParty()
	{
		base.KeyDown += frmExportDataToThrdParty_KeyDown;
		base.Load += frmExportDataToThrdParty_Load;
		__ENCAddToList(this);
		seq_num = 0;
		CashInHand_Acc = string.Empty;
		Sale_Acc = string.Empty;
		CreditCard_Acc = string.Empty;
		ShopExpense_Acc = string.Empty;
		Vat_Acc = string.Empty;
		ExpenseAcc = string.Empty;
		RevenueAcc = string.Empty;
		Purchase_acc = string.Empty;
		purchase_Tax_Acc = string.Empty;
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtBrowsPath = new System.Windows.Forms.TextBox();
		this.btnExportData = new System.Windows.Forms.Button();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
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
		this.brwsPath = new System.Windows.Forms.FolderBrowserDialog();
		this.txtFileName = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(1, 4);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(1026, 559);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1018, 533);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Export Data";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(2, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 524);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.txtFileName);
		this.GroupBox2.Controls.Add(this.btnBrowse);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.txtBrowsPath);
		this.GroupBox2.Controls.Add(this.btnExportData);
		this.GroupBox2.Controls.Add(this.dtpToDate);
		this.GroupBox2.Controls.Add(this.dtpFromDate);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(5, 9);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(365, 129);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Criteria";
		System.Windows.Forms.Button button = this.btnBrowse;
		location = new System.Drawing.Point(325, 48);
		button.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button2 = this.btnBrowse;
		size = new System.Drawing.Size(34, 20);
		button2.Size = size;
		this.btnBrowse.TabIndex = 11;
		this.btnBrowse.Text = "...";
		this.btnBrowse.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 48);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(32, 13);
		label2.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "Path:";
		System.Windows.Forms.TextBox textBox = this.txtBrowsPath;
		location = new System.Drawing.Point(72, 45);
		textBox.Location = location;
		this.txtBrowsPath.Name = "txtBrowsPath";
		System.Windows.Forms.TextBox textBox2 = this.txtBrowsPath;
		size = new System.Drawing.Size(253, 20);
		textBox2.Size = size;
		this.txtBrowsPath.TabIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExportData;
		location = new System.Drawing.Point(251, 98);
		button3.Location = location;
		this.btnExportData.Name = "btnExportData";
		System.Windows.Forms.Button button4 = this.btnExportData;
		size = new System.Drawing.Size(108, 23);
		button4.Size = size;
		this.btnExportData.TabIndex = 4;
		this.btnExportData.Text = "Export Data";
		this.btnExportData.UseVisualStyleBackColor = true;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(250, 14);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 3;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(72, 14);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 2;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(186, 20);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(49, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "To Date:";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(7, 20);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label6.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "From Date:";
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
		location = new System.Drawing.Point(1, 566);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(974, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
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
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtFileName;
		location = new System.Drawing.Point(72, 72);
		textBox3.Location = location;
		this.txtFileName.Name = "txtFileName";
		System.Windows.Forms.TextBox textBox4 = this.txtFileName;
		size = new System.Drawing.Size(286, 20);
		textBox4.Size = size;
		this.txtFileName.TabIndex = 12;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(7, 72);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(57, 13);
		label8.Size = size;
		this.Label4.TabIndex = 13;
		this.Label4.Text = "File Name:";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmExportDataToThrdParty";
		this.Text = "Export Data";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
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

	private void btnExportData_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrDateRangechk"));
				return;
			}
			if (Operators.CompareString(txtBrowsPath.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid path.");
				return;
			}
			if (Operators.CompareString(txtFileName.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please enter valid file name.");
				return;
			}
			dtData = null;
			funBuildDtToExport();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			CashInHand_Acc = global::Utility.Utility.GetSystemConfigurationValue("3rdPartyCashAccount");
			Sale_Acc = global::Utility.Utility.GetSystemConfigurationValue("3rdPartySalesAccount");
			ShopExpense_Acc = global::Utility.Utility.GetSystemConfigurationValue("");
			Vat_Acc = global::Utility.Utility.GetSystemConfigurationValue("3rdPartyOutputTaxAccount");
			Purchase_acc = global::Utility.Utility.GetSystemConfigurationValue("3rdPartyPurchaseAccount ");
			purchase_Tax_Acc = global::Utility.Utility.GetSystemConfigurationValue("3rdPartyInputTaxAccount");
			ExpenseAcc = global::Utility.Utility.GetSystemConfigurationValue("Expense_Account");
			RevenueAcc = global::Utility.Utility.GetSystemConfigurationValue("Revenue_Account");
			ExportCashSale(sqlTransaction);
			ExportCreditSale(sqlTransaction);
			ExportCashSaleReturn(sqlTransaction);
			ExportCreditSaleReturn(sqlTransaction);
			ExportCashPurchase(sqlTransaction);
			ExportCreditPurchase(sqlTransaction);
			ExportPurchaseReturn(sqlTransaction);
			ExportCustomerReceipt(sqlTransaction);
			ExportVendorPayments(sqlTransaction);
			ExportAccountTransactions(sqlTransaction);
			string text = txtFileName.Text;
			string empty = string.Empty;
			empty = txtBrowsPath.Text;
			char c = Conversions.ToChar(empty.Substring(checked(empty.Length - 1), 1));
			empty = ((Operators.CompareString(Conversions.ToString(c), "\\", TextCompare: false) == 0) ? (empty + text) : (empty + "\\" + text));
			if (!text.ToString().ToUpper().Contains(".CSV"))
			{
				empty += ".csv";
			}
			DataTable2CSV(dtData, empty);
			sqlTransaction.Commit();
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDataExportedSuccesfly"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("Could not find a part of the path") | ex2.Message.Contains("device is not ready"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please select a valid path.");
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
	}

	private void frmExportDataToThrdParty_KeyDown(object sender, KeyEventArgs e)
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

	private void frmExportDataToThrdParty_Load(object sender, EventArgs e)
	{
		try
		{
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			funBuildDtToExport();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void funBuildDtToExport()
	{
		try
		{
			dtData = new DataTable();
			dtData.Columns.Add("accno", typeof(string));
			dtData.Columns.Add("doc_type", typeof(string));
			dtData.Columns.Add("doc_no", typeof(int));
			dtData.Columns.Add("seq", typeof(int));
			dtData.Columns.Add("doc_date", typeof(string));
			dtData.Columns.Add("refno", typeof(string));
			dtData.Columns.Add("refno2", typeof(int));
			dtData.Columns.Add("refno3", typeof(string));
			dtData.Columns.Add("desp", typeof(string));
			dtData.Columns.Add("desp2", typeof(string));
			dtData.Columns.Add("desp3", typeof(string));
			dtData.Columns.Add("desp4", typeof(string));
			dtData.Columns.Add("amount", typeof(double));
			dtData.Columns.Add("debit", typeof(double));
			dtData.Columns.Add("credit", typeof(double));
			dtData.Columns.Add("fx_amount", typeof(double));
			dtData.Columns.Add("fx_debit", typeof(double));
			dtData.Columns.Add("fx_credit", typeof(double));
			dtData.Columns.Add("fx_rate", typeof(double));
			dtData.Columns.Add("curr_code", typeof(string));
			dtData.Columns.Add("taxcode", typeof(string));
			dtData.Columns.Add("taxable", typeof(double));
			dtData.Columns.Add("fx_taxable", typeof(double));
			dtData.Columns.Add("link_seq", typeof(double));
			dtData.Columns.Add("billtype", typeof(string));
			dtData.Columns.Add("remark1", typeof(string));
			dtData.Columns.Add("remark2", typeof(string));
			dtData.Columns.Add("batchno", typeof(int));
			dtData.Columns.Add("projcode", typeof(string));
			dtData.Columns.Add("deptcode", typeof(string));
			dtData.Columns.Add("accmgr_id", typeof(int));
			dtData.Columns.Add("cheque_no", typeof(int));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void DataTable2CSV(DataTable table, string filename)
	{
		DataTable2CSV(table, filename, "\t");
	}

	public void DataTable2CSV(DataTable table, string filename, string sepChar)
	{
		checked
		{
			StreamWriter streamWriter = default(StreamWriter);
			try
			{
				streamWriter = new StreamWriter(filename);
				string text = "";
				StringBuilder stringBuilder = new StringBuilder();
				int num = table.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					stringBuilder.Append(table.Columns[num2].ColumnName + ",");
					num2++;
				}
				stringBuilder.Append("\r\n");
				int num5 = table.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					int num8 = table.Columns.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						stringBuilder.Append(table.Rows[num6][num9].ToString().Replace(",", ";") + ",");
						num9++;
					}
					stringBuilder.Append("\r\n");
					num6++;
				}
				streamWriter.WriteLine(stringBuilder.ToString());
			}
			finally
			{
				streamWriter?.Close();
			}
		}
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		try
		{
			brwsPath.ShowDialog();
			txtBrowsPath.Text = brwsPath.SelectedPath;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void AddRow(string accNo, int doc_no, int seq_no, string doc_date, string ref_no, string desp, double amount, string taxCode, double taxable, double cr_amount, double dr_amount, int batchNo, string Type, string refNO3 = "", string remarks = "", string ProjCode = "")
	{
		checked
		{
			try
			{
				if (seq_no == 0)
				{
					seq_num = 1;
				}
				else
				{
					seq_num++;
				}
				DataRow dataRow = dtData.NewRow();
				dataRow["accno"] = accNo;
				dataRow["doc_type"] = "GL";
				dataRow["doc_no"] = doc_no;
				dataRow["seq"] = seq_num;
				dataRow["doc_date"] = doc_date;
				dataRow["refno"] = ref_no;
				dataRow["desp"] = desp;
				dataRow["amount"] = amount;
				dataRow["debit"] = dr_amount;
				dataRow["credit"] = cr_amount;
				dataRow["fx_amount"] = amount;
				dataRow["fx_debit"] = dr_amount;
				dataRow["fx_credit"] = cr_amount;
				dataRow["fx_rate"] = 1;
				dataRow["curr_code"] = "MYR";
				dataRow["billtype"] = Type;
				dataRow["batchno"] = batchNo;
				dataRow["taxcode"] = taxCode;
				dataRow["taxable"] = taxable;
				dataRow["refno3"] = refNO3;
				dataRow["remark1"] = remarks;
				dataRow["ProjCode"] = ProjCode;
				dtData.Rows.Add(dataRow);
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

	public bool ExportCashSale(SqlTransaction Trans)
	{
		try
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			int num7 = 0;
			string empty = string.Empty;
			empty = " SELECT  isnull(SUM(tblSales.Cash_amt),0) AS CashAmount, isnull(SUM(tblSales.Card_amt),0) AS CreditCardAmount, isnull(SUM(tblSales.NT_amount),0) AS NetAmount,tbldefshops.shop_code +'-'+ cast(tblSales.sale_id as nvarchar(20)) as sale_id ,tblsales.shop_id ,convert(datetime,CONVERT(VARCHAR(10),tblsales.sale_date ,111) )+ '00:00:00' as sale_date,isnull(tblsales.member_id,0) as member_id,isnull(tblsales.credit_card_id,0) as credit_card_id,isnull(tblmemberinfo.member_name,'') as [member name],tbldefshops.shop_code  FROM  tblSales LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id inner join tbldefshops on tblsales.shop_id=tbldefshops.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' and (tblsales.nt_amount > 0) and isnull(tblsales.iscreditsale,0)=0 ) Group by tblsales.sale_id,tblsales.shop_id ,tblsales.sale_date,tblsales.member_id,tblsales.credit_card_id ,tblMemberInfo.member_name,tbldefshops.shop_code";
			DataTable dataTable = GetDataTable(Trans, empty);
			if (dataTable.Rows.Count != 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					int num8 = 2;
					num5 = Conversion.Val(row["CashAmount"].ToString());
					num6 = Conversion.Val(row["CreditCardAmount"].ToString());
					num3 = Conversion.Val(row["NetAmount"].ToString());
					if (num3 == 0.0)
					{
						break;
					}
					DataTable dataTable2 = new DataTable();
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT ISNULL(SUM(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty), 0) AS VatAmount  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ")"));
					dataTable2 = GetDataTable(Trans, empty);
					if (dataTable2.Rows.Count > 0)
					{
						num4 = Conversions.ToDouble(dataTable2.Rows[0][0]);
						num3 -= num4;
					}
					if (num3 > 0.0)
					{
						cr_Amount = num3;
						dr_Amount = 0.0;
					}
					AddRow(Sale_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), RuntimeHelpers.GetObjectValue(row["member name"]), "CASH IN HAND")), num3 * -1.0, "", 0.0, num3, 0.0, 10, "H", "", "", Conversions.ToString(row["shop_code"]));
					if (num4 != 0.0)
					{
						empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty) AS VatAmount ,isnull(code,'') as code,defaultValue,sum(tblsaleslineitems.unit_price * tblsaleslineitems.qty) as Price  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id left outer join  tbldeftaxcodes on TaxCodeID=ID  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ") Group by Code,defaultValue"));
						DataTable dataTable3 = GetDataTable(Trans, empty);
						if (dataTable3.Rows.Count > 0)
						{
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["code"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["code"], "", TextCompare: false))))
								{
									AddRow(Vat_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), RuntimeHelpers.GetObjectValue(row["member name"]), "CASH IN HAND")), Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), Conversions.ToString(row2["Code"]), Conversions.ToDouble(Operators.MultiplyObject(row2["Price"], -1)), Conversions.ToDouble(row2["VatAmount"]), 0.0, 10, "H", "", "", Conversions.ToString(row["Shop_code"]));
								}
							}
						}
					}
					if (num5 > 0.0)
					{
						AddRow(CashInHand_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), "SALES", "CASH SALES")), num5, "", 0.0, 0.0, num5, 10, "H", "", "", Conversions.ToString(row["shop_Code"]));
					}
					if (num6 > 0.0)
					{
						empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select isnull(ThirdPartyAccount,'') as ThirdPartyAccount  from tblDefCreditCards where credit_card_id=", row["credit_card_id"]), ""));
						DataRow dataRow3 = new DALReports().ReturnDataRow(empty);
						AddRow(Conversions.ToString(dataRow3[0]), Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), "SALES", "CASH SALES")), num6, "", 0.0, 0.0, num6, 10, "H", "", "", Conversions.ToString(row["shop_code"]));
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

	public object ExportCreditSale(SqlTransaction Trans)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			string empty = string.Empty;
			string empty2 = string.Empty;
			double num3 = 0.0;
			double num4 = 0.0;
			int num5 = 2;
			empty2 = " SELECT     tbldefshops.shop_code +'-'+ cast(tblSales.sale_id as nvarchar(50)) as sale_id, tblSales.member_id, isnull(tblMemberInfo.ThirdPrtyIntg,'') as ThirdPrtyIntg, SUM(tblSales.Cash_amt) as cash_amount,tblsales.shop_id ,convert(datetime,CONVERT(VARCHAR(10),tblsales.sale_Date,111) )+ '00:00:00'  AS Sale_Date, SUM(tblSales.NT_amount) AS NetAmount ,isnull(tblmemberinfo.member_name,'') as [Member Name],tbldefshops.shop_code  FROM tblSales INNER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id inner join tbldefshops on tblsales.shop_id=tbldefshops.shop_id WHERE     (ISNULL(tblSales.member_id, 0) > 0) and  tblMemberInfo.allow_credit=1  AND (tblSales.sale_date  BETWEEN  '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' ) and  isnull(tblsales.ismixsale  ,0)=0 and isnull(tblSales.isCreditSale,0) =1 and tblsales.nt_amount > 0  GROUP BY tblSales.shop_id, tblSales.sale_id, tblSales.member_id, tblMemberInfo.gl_acc_member, tblSales.credit_card_id,tblMemberInfo.ThirdPrtyIntg,tblsales.sale_date,tblmemberinfo.member_name,tbldefshops.shop_code ";
			DataTable dataTable = GetDataTable(Trans, empty2);
			if (dataTable.Rows.Count != 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					empty = Conversions.ToString(row["ThirdPrtyIntg"]);
					num = Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]);
					num2 = Conversions.ToInteger(row["shop_id"]);
					num3 = Conversion.Val(row["NetAmount"].ToString());
					if (num3 == 0.0)
					{
						break;
					}
					DataTable dataTable2 = new DataTable();
					empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT ISNULL(SUM(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty), 0) AS VatAmount  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=1))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ")"));
					dataTable2 = GetDataTable(Trans, empty2);
					if (dataTable2.Rows.Count > 0)
					{
						num4 = Conversions.ToDouble(dataTable2.Rows[0][0]);
						num3 -= num4;
					}
					AddRow(Sale_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(row["Member Name"]), num3 * -1.0, "", 0.0, num3, 0.0, 10, "I", "", "", Conversions.ToString(row["shop_code"]));
					if (num4 != 0.0)
					{
						empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty) AS VatAmount ,isnull(code,'') as code,defaultValue,sum(tblsaleslineitems.unit_price * tblsaleslineitems.qty) as Price  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id left outer join  tbldeftaxcodes on TaxCodeID=ID  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=1))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ") Group by Code,defaultValue"));
						DataTable dataTable3 = GetDataTable(Trans, empty2);
						if (dataTable3.Rows.Count > 0)
						{
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["code"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["code"], "", TextCompare: false))))
								{
									AddRow(Vat_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(row["Member Name"]), Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), Conversions.ToString(row2["Code"]), Conversions.ToDouble(Operators.MultiplyObject(row2["Price"], -1)), Conversions.ToDouble(row2["VatAmount"]), 0.0, 10, "I", "", "", Conversions.ToString(row["shop_code"]));
								}
							}
						}
					}
					AddRow(empty, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), "Sales", num3 + num4, "", 0.0, 0.0, num3 + num4, 10, "I", "", "", Conversions.ToString(row["shop_code"]));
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
		object result = default(object);
		return result;
	}

	public DataTable GetDataTable(SqlTransaction trans, string strsql)
	{
		DataTable result = default(DataTable);
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			sqlCommand.CommandText = strsql;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ExportCashSaleReturn(SqlTransaction Trans)
	{
		checked
		{
			try
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				int num7 = 0;
				string empty = string.Empty;
				empty = " SELECT  isnull(SUM(tblSales.Cash_amt),0) AS CashAmount, isnull(SUM(tblSales.Card_amt),0) AS CreditCardAmount, isnull(SUM(tblSales.NT_amount),0) AS NetAmount,tbldefshops.shop_code + '-' + cast(tblsales.sale_id as nvarchar(50)) as sale_id,tblsales.shop_id ,convert(datetime,CONVERT(VARCHAR(10),tblsales.sale_date ,111) )+ '00:00:00' as sale_date,isnull(tblsales.member_id,0) as member_id,isnull(tblsales.credit_card_id,0) as credit_card_id ,isnull(tblMemberInfo.member_name ,'') as [Member Name],isnull(tblsales.adjustment_comments,'') as [Comments],tbldefshops.shop_code,tbldefshops.shop_code + '-' + cast(tblsales.saleReturningNo as nvarchar(50)) as Return_sale_id  FROM  tblSales LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id inner join tbldefshops on tblsales.shop_id=tbldefshops.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' and tblsales.nt_amount < 0 and isnull(tblsales.iscreditsale,0)=0) Group by tblsales.sale_id,tblsales.shop_id ,tblsales.sale_date,tblsales.member_id,tblsales.credit_card_id,tblMemberInfo.member_name,tblsales.adjustment_comments,tbldefshops.shop_code,tblsales.saleReturningNo ";
				DataTable dataTable = GetDataTable(Trans, empty);
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						int num8 = 2;
						num5 = Conversion.Val(row["CashAmount"].ToString());
						num6 = Conversion.Val(row["CreditCardAmount"].ToString());
						num3 = Conversion.Val(row["NetAmount"].ToString());
						if (num3 == 0.0)
						{
							break;
						}
						DataTable dataTable2 = new DataTable();
						empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT ISNULL(SUM(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty), 0) AS VatAmount  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ") "));
						dataTable2 = GetDataTable(Trans, empty);
						if (dataTable2.Rows.Count > 0)
						{
							num4 = Conversions.ToDouble(dataTable2.Rows[0][0]);
							num3 -= num4;
						}
						if (num3 * -1.0 > 0.0)
						{
							cr_Amount = num3;
							dr_Amount = 0.0;
						}
						AddRow(Sale_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), RuntimeHelpers.GetObjectValue(row["member name"]), "CASH IN HAND")), num3 * -1.0, "", 0.0, 0.0, num3 * -1.0, 50, "C", "", "", Conversions.ToString(row["Shop_code"]));
						if (num4 != 0.0)
						{
							empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty) AS VatAmount ,isnull(code,'') as code,defaultValue,sum(tblsaleslineitems.unit_price * tblsaleslineitems.qty) as Price  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id left outer join  tbldeftaxcodes on TaxCodeID=ID  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 ))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ") Group by Code,defaultValue"));
							DataTable dataTable3 = GetDataTable(Trans, empty);
							if (dataTable3.Rows.Count > 0)
							{
								foreach (DataRow row2 in dataTable3.Rows)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["code"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["code"], "", TextCompare: false))))
									{
										AddRow(Vat_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), RuntimeHelpers.GetObjectValue(row["member name"]), "CASH IN HAND")), Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), Conversions.ToString(row2["Code"]), Conversions.ToDouble(Operators.MultiplyObject(row2["Price"], -1)), 0.0, Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), 50, "C", "", "", Conversions.ToString(row["Shop_code"]));
									}
									else
									{
										num8--;
									}
									num8++;
								}
							}
						}
						if (num5 * -1.0 > 0.0)
						{
							AddRow(CashInHand_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), "SALES", "CASH SALES")), num5, "", 0.0, num5 * -1.0, 0.0, 50, "C", Conversions.ToString(row["Return_sale_id"]), Conversions.ToString(row["Comments"]), Conversions.ToString(row["shop_code"]));
						}
						else
						{
							num8--;
						}
						if (num6 * -1.0 > 0.0)
						{
							empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select isnull(ThirdPartyAccount,'') as ThirdPartyAccount from tblDefCreditCards where credit_card_id=", row["credit_card_id"]), ""));
							DataRow dataRow3 = new DALReports().ReturnDataRow(empty);
							AddRow(Conversions.ToString(dataRow3[0]), Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(Interaction.IIf(Operators.ConditionalCompareObjectGreater(row["member_id"], 0, TextCompare: false), "SALES", "CASH SALES")), num6, "", 0.0, num6 * -1.0, 0.0, 50, "C", Conversions.ToString(row["Return_sale_id"]), Conversions.ToString(row["Comments"]), Conversions.ToString(row["shop_code"]));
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

	public object ExportCreditSaleReturn(SqlTransaction Trans)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				string empty = string.Empty;
				string empty2 = string.Empty;
				double num3 = 0.0;
				double num4 = 0.0;
				int num5 = 2;
				empty2 = " SELECT     tbldefshops.shop_code + '-' + cast(tblSales.sale_id as nvarchar(50)) as sale_id, tblSales.member_id, isnull(tblMemberInfo.ThirdPrtyIntg,'') as ThirdPrtyIntg, SUM(tblSales.Cash_amt) as cash_amount,tblsales.shop_id ,convert(datetime,CONVERT(VARCHAR(10),tblsales.sale_date,111) )+ '00:00:00'  AS Sale_Date, SUM(tblSales.NT_amount) AS NetAmount,isnull(tblmemberinfo.member_name,'') as [member name],isnull(tblsales.adjustment_comments,'') as [Comments],tbldefshops.shop_code,tbldefshops.shop_code + '-' + cast(tblsales.saleReturningNo as nvarchar(50)) as Return_sale_id  FROM tblSales INNER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id inner join tbldefshops on tblsales.shop_id=tbldefshops.shop_id  WHERE     (ISNULL(tblSales.member_id, 0) > 0) and  tblMemberInfo.allow_credit=1  AND (tblSales.sale_date   BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59' ) and  isnull(tblsales.ismixsale  ,0)=0 and isnull(tblSales.isCreditSale,0) =1 and (tblsales.nt_amount < 0)  GROUP BY tblSales.shop_id, tblSales.sale_id, tblSales.member_id, tblMemberInfo.gl_acc_member, tblSales.credit_card_id,tblMemberInfo.ThirdPrtyIntg,tblsales.sale_date,tblmemberinfo.member_name,tblsales.adjustment_comments,tbldefshops.shop_code,tblsales.saleReturningNo ";
				DataTable dataTable = GetDataTable(Trans, empty2);
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						empty = Conversions.ToString(row["ThirdPrtyIntg"]);
						num2 = Conversions.ToInteger(row["shop_id"]);
						num3 = Conversion.Val(row["NetAmount"].ToString());
						if (num3 == 0.0)
						{
							break;
						}
						DataTable dataTable2 = new DataTable();
						empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT ISNULL(SUM(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty), 0) AS VatAmount  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=1))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ")"));
						dataTable2 = GetDataTable(Trans, empty2);
						if (dataTable2.Rows.Count > 0)
						{
							num4 = Conversions.ToDouble(dataTable2.Rows[0][0]);
							num3 -= num4;
						}
						AddRow(Sale_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(row["member name"]), num3 * -1.0, "", 0.0, 0.0, num3 * -1.0, 50, "C", "", "", Conversions.ToString(row["shop_code"]));
						if (num4 != 0.0)
						{
							empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(tblSalesLineItems.vatchargedperunit * tblSalesLineItems.qty) AS VatAmount ,isnull(code,'') as Code,isnull(defaultValue,0) as defaultValue,sum(tblsaleslineitems.unit_price * tblsaleslineitems.qty) as Price  FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id left outer join  tbldeftaxcodes on TaxCodeID=ID  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=1))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), "  23:59:59') AND  (tblSales.shop_id = "), row["Shop_id"]), ") and (tblsales.sale_id="), row["Sale_id"].ToString().Split('-')[1]), ") Group by Code,defaultValue"));
							DataTable dataTable3 = GetDataTable(Trans, empty2);
							if (dataTable3.Rows.Count > 0)
							{
								foreach (DataRow row2 in dataTable3.Rows)
								{
									if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["code"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["code"], "", TextCompare: false))))
									{
										AddRow(Vat_Acc, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), Conversions.ToString(row["member name"]), Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), Conversions.ToString(row2["Code"]), Conversions.ToDouble(Operators.MultiplyObject(row2["Price"], -1)), 0.0, Conversions.ToDouble(Operators.MultiplyObject(row2["VatAmount"], -1)), 50, "C", "", "", Conversions.ToString(row["shop_code"]));
									}
									else
									{
										num5--;
									}
									num5++;
								}
							}
						}
						AddRow(empty, Conversions.ToInteger(row["sale_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["sale_id"]), "CREDIT NOTE", num3 + num4, "", 0.0, (num3 + num4) * -1.0, 0.0, 50, "C", Conversions.ToString(row["Return_sale_id"]), Conversions.ToString(row["Comments"]), Conversions.ToString(row["shop_code"]));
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
			object result = default(object);
			return result;
		}
	}

	public object ExportCashPurchase(SqlTransaction Trans)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				int num = 0;
				double num2 = 0.0;
				empty2 = "select distinct invoice_amount as inv_amnt,convert(datetime,CONVERT(VARCHAR(10),s.invoice_date,111) )+ '00:00:00' as invoice_date,tbldefshops.shop_code + '-' + cast(s.batch_no as nvarchar(50)) as batch_no,s.shop_id,sp.field_name as [supplier name],payment_mode,isnull(ThirdPrtyIntg,'') as ThirdPrtyIntg,tbldefshops.shop_code from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id inner join tbldefshops on p.shop_id=tbldefshops.shop_id  where invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59'  and payment_mode='Cash' and batch_type = 'Purchase'";
				DataTable dataTable = GetDataTable(Trans, empty2);
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						int num3 = 2;
						int num4 = Conversions.ToInteger(row["shop_id"]);
						num = Conversions.ToInteger(row["inv_amnt"]);
						empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59'  and payment_mode='Cash' and s.batch_no="), row["batch_no"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), ""));
						DataTable dataTable2 = GetDataTable(Trans, empty2);
						if (dataTable2.Rows.Count > 0)
						{
							num2 = Conversions.ToDouble(dataTable2.Rows[0][0]);
							num = (int)Math.Round((double)num - num2);
						}
						AddRow(Purchase_acc, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), Conversions.ToString(row["supplier name"]), num, "", 0.0, 0.0, num, 20, "H", "", "", Conversions.ToString(row["shop_code"]));
						if (num2 > 0.0)
						{
							empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) as TaxAmount,isnull(TaxCode,'') as TaxCode,case when tax_at_retail_price=1 then Sum(Price * Purchase_qty) else sum(Gross_unit_price * Purchase_qty ) end as Price from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59'  and payment_mode='Cash' and s.batch_no="), row["batch_no"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), " "), " Group by taxcode,tax_at_retail_price"));
							DataTable dataTable3 = GetDataTable(Trans, empty2);
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["TaxCode"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["TaxCode"], "", TextCompare: false))))
								{
									AddRow(purchase_Tax_Acc, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), Conversions.ToString(row["Supplier Name"]), Conversions.ToDouble(row2["TaxAmount"]), Conversions.ToString(row2["TaxCode"]), Conversions.ToDouble(row2["Price"]), 0.0, Conversions.ToDouble(row2["TaxAmount"]), 20, "H", "", "", Conversions.ToString(row["shop_code"]));
								}
								else
								{
									num3--;
								}
								num3++;
							}
						}
						AddRow(CashInHand_Acc, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), "PURCHASES", ((double)num + num2) * -1.0, "", 0.0, (double)num + num2, 0.0, 20, "H", "", "", Conversions.ToString(row["shop_code"]));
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
			object result = default(object);
			return result;
		}
	}

	public object ExportCreditPurchase(SqlTransaction Trans)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				int num = 0;
				double num2 = 0.0;
				empty2 = "select distinct invoice_amount as inv_amnt,convert(datetime,CONVERT(VARCHAR(10),s.invoice_date,111) )+ '00:00:00' as invoice_date,tbldefshops.shop_code + '-' + cast(s.batch_no as nvarchar(50)) as batch_no,s.shop_id,sp.field_name as [supplier name],payment_mode,isnull(ThirdPrtyIntg,'') as ThirdPrtyIntg,tbldefshops.shop_code from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id inner join tbldefshops on p.shop_id=tbldefshops.shop_id  where invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "  00:00:01' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 23:59:59'  and payment_mode='Credit' ";
				DataTable dataTable = GetDataTable(Trans, empty2);
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						int num3 = 2;
						int num4 = Conversions.ToInteger(row["shop_id"]);
						num = Conversions.ToInteger(row["inv_amnt"]);
						empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59'  and payment_mode='Credit' and s.batch_no="), row["batch_no"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), ""));
						DataTable dataTable2 = GetDataTable(Trans, empty2);
						if (dataTable2.Rows.Count > 0)
						{
							num2 = Conversions.ToDouble(dataTable2.Rows[0][0]);
							num = (int)Math.Round((double)num - num2);
						}
						AddRow(Purchase_acc, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), Conversions.ToString(row["supplier name"]), num, "", 0.0, 0.0, num, 20, "I", "", "", Conversions.ToString(row["shop_Code"]));
						if (num2 > 0.0)
						{
							empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) as TaxAmount,isnull(TaxCode,'') as TaxCode,case when tax_at_retail_price=1 then Sum(Price * Purchase_qty) else sum(Gross_unit_price * Purchase_qty) end as Price from tblsupplierinvoice s  inner join tblproductioninventory p on s.batch_no=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  invoice_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59'  and payment_mode='Credit' and s.batch_no="), row["batch_no"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), " "), " Group by taxcode,tax_at_retail_price"));
							DataTable dataTable3 = GetDataTable(Trans, empty2);
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["TaxCode"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["TaxCode"], "", TextCompare: false))))
								{
									AddRow(purchase_Tax_Acc, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), Conversions.ToString(row["Supplier Name"]), Conversions.ToDouble(row2["TaxAmount"]), Conversions.ToString(row2["TaxCode"]), Conversions.ToDouble(row2["Price"]), 0.0, Conversions.ToDouble(row2["TaxAmount"]), 20, "I", "", "", Conversions.ToString(row["shop_code"]));
								}
								else
								{
									num3--;
								}
								num3++;
							}
						}
						empty = Conversions.ToString(row["ThirdPrtyIntg"]);
						AddRow(empty, Conversions.ToInteger(row["batch_no"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["invoice_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["batch_no"]), "PURCHASES", ((double)num + num2) * -1.0, "", 0.0, (double)num + num2, 0.0, 20, "I", "", "", Conversions.ToString(row["shop_code"]));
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
			object result = default(object);
			return result;
		}
	}

	public object ExportPurchaseReturn(SqlTransaction Trans)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				int num = 0;
				double num2 = 0.0;
				empty2 = " SELECT     tblSupplierAccounts.amount AS inv_amnt,convert(datetime,CONVERT(VARCHAR(10),tblSuppPurchaseReturn.return_date,111) )+ '00:00:00' AS [return_date],tbldefshops.shop_code + '-' + cast(tblSuppPurchaseReturn.return_batchno as nvarchar(50)) AS [return_batchno],  tblSuppPurchaseReturn.shop_id,tbldefsuppliers.field_name as [supplier name],isnull(ThirdPrtyIntg,'') as ThirdPrtyIntg,tblSuppPurchaseReturn.comments,tbldefshops.shop_code,tbldefshops.shop_code + '-' + cast(tblsuppPurchaseReturn.invoice_id as nvarchar(50)) as [Return_id]  FROM         tblDefSuppliers INNER JOIN  tblSuppPurchaseReturn INNER JOIN  tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id AND tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id ON   tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id LEFT OUTER JOIN  tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id AND  tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id inner join tbldefshops on tblSuppPurchaseReturn.shop_id=tbldefshops.shop_id LEFT OUTER JOIN  (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS ReturnQty  FROM tblProductionInventory  WHERE      (batch_type = 'Return')  GROUP BY shop_id, Batch_No) AS RetQty ON tblSuppPurchaseReturn.return_batchno = RetQty.Batch_No AND  tblSuppPurchaseReturn.shop_id = RetQty.shop_id  WHERE      (tblSupplierAccounts.transaction_type = 'Return') AND (CONVERT(datetime, CONVERT(varchar, LEFT(tblSuppPurchaseReturn.return_date, 11), 102), 102) BETWEEN'" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
				DataTable dataTable = GetDataTable(Trans, empty2);
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						int num3 = 2;
						int num4 = Conversions.ToInteger(row["shop_id"]);
						num = Conversions.ToInteger(row["inv_amnt"]);
						empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) from tblSuppPurchaseReturn s  inner join tblproductioninventory p on s.return_batchno=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  return_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59' and s.return_batchno="), row["return_batchno"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), " and batch_type='Return'"));
						DataTable dataTable2 = GetDataTable(Trans, empty2);
						if (dataTable2.Rows.Count > 0)
						{
							num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][0])));
							num = (int)Math.Round((double)(num * -1) - num2);
							num *= -1;
						}
						AddRow(Purchase_acc, Conversions.ToInteger(row["return_batchno"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["return_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["return_batchno"]), Conversions.ToString(row["supplier name"]), num * -1, "", 0.0, 0.0, num * -1, 50, "D", "", "", Conversions.ToString(row["shop_code"]));
						if (num2 > 0.0)
						{
							empty2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select sum(sale_tax_amount * Purchase_qty) as TaxAmount,isnull(TaxCode,'') as TaxCode,case when tax_at_retail_price=1 then Sum(Price * Purchase_qty) else sum(Gross_unit_price * Purchase_qty) end as Price from tblSuppPurchaseReturn s  inner join tblproductioninventory p on s.return_batchno=p.batch_no and s.shop_id=p.shop_id  inner join tbldefsuppliers sp on s.supplier_id=sp.supplier_id  where  return_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd"), "  00:00:01' AND '"), Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd")), " 23:59:59'  and s.return_batchno="), row["return_batchno"].ToString().Split('-')[1]), " and s.shop_id= "), row["shop_id"]), " and batch_type='Return' "), " Group by taxcode,tax_at_retail_price"));
							DataTable dataTable3 = GetDataTable(Trans, empty2);
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(row2["TaxCode"], string.Empty, TextCompare: false), Operators.CompareObjectNotEqual(row2["TaxCode"], "", TextCompare: false))))
								{
									AddRow(purchase_Tax_Acc, Conversions.ToInteger(row["return_batchno"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["return_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["return_batchno"]), Conversions.ToString(row["Supplier Name"]), Conversions.ToDouble(row2["TaxAmount"]), Conversions.ToString(row2["TaxCode"]), Conversions.ToDouble(row2["Price"]), 0.0, Conversions.ToDouble(row2["TaxAmount"]), 50, "D", "", "", Conversions.ToString(row["shop_code"]));
								}
								else
								{
									num3--;
								}
								num3++;
							}
						}
						AddRow(CashInHand_Acc, Conversions.ToInteger(row["return_batchno"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["return_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["return_batchno"]), "Debit Note", ((double)(num * -1) + num2) * -1.0, "", 0.0, (double)(num * -1) + num2, 0.0, 50, "D", Conversions.ToString(row["return_id"]), Conversions.ToString(row["Comments"]), Conversions.ToString(row["shop_code"]));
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
			object result = default(object);
			return result;
		}
	}

	public object ExportCustomerReceipt(SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			empty2 = " select amount,convert(datetime,CONVERT(VARCHAR(10),transaction_date,111) )+ '00:00:00' as transaction_date,tbldefshops.shop_code + '-' + cast(member_receipt_id as nvarchar(50)) as member_receipt_id,mr.shop_id,m.member_name,isnull(thirdPrtyIntg,'') as ThirdPrtyIntg,payment_type_id,tbldefshops.shop_code from tblMemberReceipts mr  inner join tblmemberinfo m on mr.member_id=m.member_id and mr.shop_id=m.shop_id inner join tbldefshops on mr.shop_id=tbldefshops.shop_id  where (CONVERT(datetime, CONVERT(varchar, LEFT(transaction_date, 11), 102), 102) BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' ) ";
			DataTable dataTable = GetDataTable(trans, empty2);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					empty = Conversions.ToString(row["ThirdPrtyIntg"]);
					int batchNo = ((!Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(row["payment_type_id"], 1, TextCompare: false), Operators.CompareObjectEqual(row["payment_type_id"], 2, TextCompare: false)))) ? 30 : 40);
					AddRow(CashInHand_Acc, Conversions.ToInteger(row["member_receipt_id"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["transaction_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["member_receipt_id"]), Conversions.ToString(row["member_name"]), Conversions.ToDouble(row["amount"]), "", 0.0, 0.0, Conversions.ToDouble(row["amount"]), batchNo, "P", "", "", Conversions.ToString(row["shop_code"]));
					AddRow(empty, Conversions.ToInteger(row["member_receipt_id"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["transaction_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["member_receipt_id"]), "Cash In Hand", Conversions.ToDouble(Operators.MultiplyObject(row["amount"], -1)), "", 0.0, Conversions.ToDouble(row["amount"]), 0.0, batchNo, "P", "", "", Conversions.ToString(row["shop_code"]));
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
		object result = default(object);
		return result;
	}

	public object ExportVendorPayments(SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			empty = "select amount,convert(datetime,CONVERT(VARCHAR(10),tranaction_date,111) )+ '00:00:00' as tranaction_date ,supp_account_id,sa.shop_id,s.field_name,isnull(ThirdPrtyIntg,'') as ThirdPrtyIntg,payment_type_id from tblSupplierPayments as sp  inner join tblsupplieraccounts as sa  on sp.supplier_id=sa.supplier_id and sp.shop_id=sa.shop_id  and sp.supplier_payment_id=sa.transaction_id  inner join tbldefsuppliers s on sa.supplier_id=s.supplier_id  where transaction_type='Payment' and (CONVERT(datetime, CONVERT(varchar, LEFT(tranaction_date, 11), 102), 102) BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "' )  ";
			DataTable dataTable = GetDataTable(trans, empty);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					int batchNo = ((!Operators.ConditionalCompareObjectEqual(row["payment_type_id"], 1, TextCompare: false)) ? 30 : 40);
					AddRow(Conversions.ToString(row["ThirdPrtyIntg"]), Conversions.ToInteger(row["supp_account_id"]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["tranaction_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["supp_account_id"]), "Cash In Hand", Conversions.ToDouble(row["amount"]), "", 0.0, 0.0, Conversions.ToDouble(row["amount"]), batchNo, "P");
					AddRow(CashInHand_Acc, Conversions.ToInteger(row["supp_account_id"]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["tranaction_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["supp_account_id"]), Conversions.ToString(row["field_name"]), Conversions.ToDouble(Operators.MultiplyObject(row["amount"], -1)), "", 0.0, Conversions.ToDouble(Operators.MultiplyObject(row["amount"], -1)), 0.0, batchNo, "P");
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
		object result = default(object);
		return result;
	}

	public void ExportAccountTransactions(SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "select convert(datetime,CONVERT(VARCHAR(10),transaction_date ,111) )+ '00:00:00' as trans_date,  tbldefshops.shop_code + '-' + cast(account_record_id as nvarchar(10)) as [account Record ID],amount,GST,tbldefshops.shop_code,tblDefAccountHeads.account_type,tblaccounttransactions.comments from tblaccounttransactions inner join tbldefshops on tblaccounttransactions.shop_id=tbldefshops.shop_id inner join tbldefaccountHeads on tblaccounttransactions.account_id=tbldefaccountHeads.account_id  where CONVERT(datetime, CONVERT(varchar, LEFT(transaction_date, 11), 102), 102) between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + "' and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + "'  and sale_id is null and member_id is NULL and erf_id is null and entity_id is null ";
			DataTable dataTable = GetDataTable(trans, empty);
			if (dataTable.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if (Operators.CompareString(row["account_type"].ToString().ToUpper(), "EXPENSE", TextCompare: false) == 0)
				{
					AddRow(CashInHand_Acc, Conversions.ToInteger(row["account Record ID"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["trans_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["account Record ID"]), Conversions.ToString(row["comments"]), Conversions.ToDouble(row["amount"]), "", 0.0, Conversions.ToDouble(Operators.MultiplyObject(row["amount"], -1)), 0.0, 40, "P", "", "", Conversions.ToString(row["shop_code"]));
					AddRow(ExpenseAcc, Conversions.ToInteger(row["account Record ID"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["trans_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["account Record ID"]), "Cash", Conversions.ToDouble(Operators.SubtractObject(Operators.MultiplyObject(row["amount"], -1), Operators.MultiplyObject(row["GST"], -1))), "", 0.0, 0.0, Conversions.ToDouble(Operators.SubtractObject(Operators.MultiplyObject(row["amount"], -1), Operators.MultiplyObject(row["GST"], -1))), 40, "P", "", "", Conversions.ToString(row["shop_code"]));
					if (Operators.ConditionalCompareObjectLess(row["GST"], 0, TextCompare: false))
					{
						AddRow(purchase_Tax_Acc, Conversions.ToInteger(row["account Record ID"].ToString().Split('-')[1]), 2, Strings.Format(RuntimeHelpers.GetObjectValue(row["trans_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["account Record ID"]), "Cash", Conversions.ToDouble(Operators.MultiplyObject(row["GST"], -1)), "", Conversions.ToDouble(Operators.SubtractObject(Operators.MultiplyObject(row["amount"], -1), Operators.MultiplyObject(row["GST"], -1))), 0.0, Conversions.ToDouble(Operators.MultiplyObject(row["GST"], -1)), 40, "P", "", "", Conversions.ToString(row["shop_code"]));
					}
				}
				else if (Operators.CompareString(row["account_type"].ToString().ToUpper(), "INCOME", TextCompare: false) == 0)
				{
					AddRow(CashInHand_Acc, Conversions.ToInteger(row["account Record ID"].ToString().Split('-')[1]), 0, Strings.Format(RuntimeHelpers.GetObjectValue(row["trans_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["account Record ID"]), Conversions.ToString(row["comments"]), Conversions.ToDouble(row["amount"]), "", 0.0, 0.0, Conversions.ToDouble(row["amount"]), 40, "P", "", "", Conversions.ToString(row["shop_code"]));
					AddRow(RevenueAcc, Conversions.ToInteger(row["account Record ID"].ToString().Split('-')[1]), 1, Strings.Format(RuntimeHelpers.GetObjectValue(row["trans_date"]), "dd/MM/yyyy hh:mm:ss tt"), Conversions.ToString(row["account Record ID"]), "Cash", Conversions.ToDouble(Operators.MultiplyObject(row["amount"], -1)), "", 0.0, Conversions.ToDouble(row["amount"]), 0.0, 40, "P", "", "", Conversions.ToString(row["shop_code"]));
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
}
