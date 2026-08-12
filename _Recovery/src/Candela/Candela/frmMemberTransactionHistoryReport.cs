using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMemberTransactionHistoryReport : Form, IGeneral, IReportsInterface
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

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("txtInvoiceTo")]
	private TextBox _txtInvoiceTo;

	[AccessedThroughProperty("txtInvoiceFrom")]
	private TextBox _txtInvoiceFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grpCriteria")]
	private GroupBox _grpCriteria;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("LblCustomer")]
	private Label _LblCustomer;

	[AccessedThroughProperty("LblDateRange")]
	private Label _LblDateRange;

	[AccessedThroughProperty("LblInvoiceRange")]
	private Label _LblInvoiceRange;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	private NameValueCollection mobjControlList;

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

	internal virtual TabControl TabShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopSalesReport = value;
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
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

	internal virtual uiCtrlCustomerCode txtCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerCode = value;
		}
	}

	internal virtual TextBox txtInvoiceTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceTo = value;
		}
	}

	internal virtual TextBox txtInvoiceFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceFrom = value;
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

	internal virtual GroupBox grpCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCriteria = value;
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

	internal virtual Label LblCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblCustomer = value;
		}
	}

	internal virtual Label LblDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblDateRange = value;
		}
	}

	internal virtual Label LblInvoiceRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblInvoiceRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblInvoiceRange = value;
		}
	}

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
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

	[DebuggerNonUserCode]
	public frmMemberTransactionHistoryReport()
	{
		base.KeyDown += frmMemberTransactionHistoryReport_KeyDown;
		base.Load += frmMemberTransactionHistoryReport_Load;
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
		this.btnprint = new System.Windows.Forms.Button();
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
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpCriteria = new System.Windows.Forms.GroupBox();
		this.LblInvoiceRange = new System.Windows.Forms.Label();
		this.LblDateRange = new System.Windows.Forms.Label();
		this.LblCustomer = new System.Windows.Forms.Label();
		this.txtInvoiceTo = new System.Windows.Forms.TextBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpCriteria.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnprint);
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
		System.Drawing.Point location = new System.Drawing.Point(5, 559);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 17;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button = this.btnprint;
		location = new System.Drawing.Point(917, 0);
		button.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button2 = this.btnprint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnprint.TabIndex = 11;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(971, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(1, 34);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 18;
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.grpCriteria);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1012, 490);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.grpCriteria.BackColor = System.Drawing.SystemColors.Control;
		this.grpCriteria.Controls.Add(this.LblInvoiceRange);
		this.grpCriteria.Controls.Add(this.LblDateRange);
		this.grpCriteria.Controls.Add(this.LblCustomer);
		this.grpCriteria.Controls.Add(this.txtInvoiceTo);
		this.grpCriteria.Controls.Add(this.txtCustomerCode);
		this.grpCriteria.Controls.Add(this.txtInvoiceFrom);
		this.grpCriteria.Controls.Add(this.Label2);
		this.grpCriteria.Controls.Add(this.dtpToDate);
		this.grpCriteria.Controls.Add(this.Label3);
		this.grpCriteria.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.grpCriteria;
		location = new System.Drawing.Point(9, 12);
		groupBox3.Location = location;
		this.grpCriteria.Name = "grpCriteria";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCriteria;
		size = new System.Drawing.Size(301, 106);
		groupBox4.Size = size;
		this.grpCriteria.TabIndex = 0;
		this.grpCriteria.TabStop = false;
		this.LblInvoiceRange.AutoSize = true;
		System.Windows.Forms.Label lblInvoiceRange = this.LblInvoiceRange;
		location = new System.Drawing.Point(6, 80);
		lblInvoiceRange.Location = location;
		this.LblInvoiceRange.Name = "LblInvoiceRange";
		System.Windows.Forms.Label lblInvoiceRange2 = this.LblInvoiceRange;
		size = new System.Drawing.Size(77, 13);
		lblInvoiceRange2.Size = size;
		this.LblInvoiceRange.TabIndex = 2;
		this.LblInvoiceRange.Text = "Invoice Range";
		this.LblDateRange.AutoSize = true;
		System.Windows.Forms.Label lblDateRange = this.LblDateRange;
		location = new System.Drawing.Point(6, 50);
		lblDateRange.Location = location;
		this.LblDateRange.Name = "LblDateRange";
		System.Windows.Forms.Label lblDateRange2 = this.LblDateRange;
		size = new System.Drawing.Size(65, 13);
		lblDateRange2.Size = size;
		this.LblDateRange.TabIndex = 2;
		this.LblDateRange.Text = "Date Range";
		this.LblCustomer.AutoSize = true;
		System.Windows.Forms.Label lblCustomer = this.LblCustomer;
		location = new System.Drawing.Point(6, 16);
		lblCustomer.Location = location;
		this.LblCustomer.Name = "LblCustomer";
		System.Windows.Forms.Label lblCustomer2 = this.LblCustomer;
		size = new System.Drawing.Size(68, 13);
		lblCustomer2.Size = size;
		this.LblCustomer.TabIndex = 1;
		this.LblCustomer.Text = "Customer No";
		System.Windows.Forms.TextBox textBox = this.txtInvoiceTo;
		location = new System.Drawing.Point(201, 73);
		textBox.Location = location;
		this.txtInvoiceTo.Name = "txtInvoiceTo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceTo;
		size = new System.Drawing.Size(91, 20);
		textBox2.Size = size;
		this.txtInvoiceTo.TabIndex = 1;
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.txtCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Card_Status = false;
		this.txtCustomerCode.CustomerAddress = null;
		this.txtCustomerCode.CustomerCreditLimit = 0L;
		this.txtCustomerCode.CustomerID = 0;
		this.txtCustomerCode.CustomerName = null;
		this.txtCustomerCode.CustomerTypeID = 0;
		this.txtCustomerCode.DiscountPercentage = 0.0;
		this.txtCustomerCode.EnableCustomerCardSecurity = false;
		this.txtCustomerCode.EnableSecurity = false;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomerCode;
		location = new System.Drawing.Point(92, 14);
		obj2.Location = location;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		size = new System.Drawing.Size(201, 20);
		obj3.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		System.Windows.Forms.TextBox textBox3 = this.txtInvoiceFrom;
		location = new System.Drawing.Point(91, 73);
		textBox3.Location = location;
		this.txtInvoiceFrom.Name = "txtInvoiceFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtInvoiceFrom;
		size = new System.Drawing.Size(91, 20);
		textBox4.Size = size;
		this.txtInvoiceFrom.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(185, 73);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(201, 44);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(185, 43);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(91, 44);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(3, 6);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(558, 24);
		label6.Size = size;
		this.Label1.TabIndex = 19;
		this.Label1.Text = "N-11 Member Transaction Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.TabShopSalesReport);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmMemberTransactionHistoryReport";
		this.Text = "N-11 Member Transaction Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpCriteria.ResumeLayout(false);
		this.grpCriteria.PerformLayout();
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

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Loyalty Club Reports\\rptCustomerTransactionHistory.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (txtCustomerCode.Text.Length > 0)
			{
				hashtable.Add("@Customerid", txtCustomerCode.CustomerID.ToString());
				hashtable.Add("@ShopId", txtCustomerCode.SelectedCustomerShopID.ToString());
			}
			else
			{
				hashtable.Add("@Customerid", Convert.ToString(0));
				hashtable.Add("@ShopId", Convert.ToString(0));
			}
			if (dtpFromDate.Checked)
			{
				hashtable.Add("@FromDate", dtpFromDate.Value.ToString("yyyy-MM-dd"));
			}
			else
			{
				hashtable.Add("@FromDate", "");
			}
			if (dtpToDate.Checked)
			{
				hashtable.Add("@ToDate", dtpToDate.Value.ToString("yyyy-MM-dd"));
			}
			else
			{
				hashtable.Add("@ToDate", "");
			}
			if (Operators.CompareString(txtInvoiceFrom.Text, string.Empty, TextCompare: false) != 0)
			{
				hashtable.Add("@FromInvoiceNo", txtInvoiceFrom.Text);
			}
			else
			{
				hashtable.Add("@FromInvoiceNo", "");
			}
			if (Operators.CompareString(txtInvoiceTo.Text, string.Empty, TextCompare: false) != 0)
			{
				hashtable.Add("@ToInvoiceNo", txtInvoiceTo.Text);
			}
			else
			{
				hashtable.Add("@ToInvoiceNo", "");
			}
			hashtable.Add("@AmountRounding", global::Utility.Utility.gintAmountRound);
			hashtable.Add("@QtyRounding", global::Utility.Utility.gintQtyRound);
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

	private void frmMemberTransactionHistoryReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmMemberTransactionHistoryReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtCustomerCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerSelect"));
				return;
			}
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
	}
}
