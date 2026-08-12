using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInvoiceReports : Form, IGeneral, IReportsInterface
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

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateInvoice")]
	private Button _btnGenerateInvoice;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("btnGenerateChallan")]
	private Button _btnGenerateChallan;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grpInvoiceNo")]
	private GroupBox _grpInvoiceNo;

	[AccessedThroughProperty("txtPOSInvoiceNo")]
	private TextBox _txtPOSInvoiceNo;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DataTable dt;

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

	internal virtual TabControl TabDayWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDayWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDayWiseSalesReport = value;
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

	internal virtual Button btnGenerateInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateInvoice_Click;
			if (_btnGenerateInvoice != null)
			{
				_btnGenerateInvoice.Click -= value2;
			}
			_btnGenerateInvoice = value;
			if (_btnGenerateInvoice != null)
			{
				_btnGenerateInvoice.Click += value2;
			}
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

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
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

	internal virtual Button btnGenerateChallan
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateChallan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateChallan_Click;
			if (_btnGenerateChallan != null)
			{
				_btnGenerateChallan.Click -= value2;
			}
			_btnGenerateChallan = value;
			if (_btnGenerateChallan != null)
			{
				_btnGenerateChallan.Click += value2;
			}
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

	internal virtual GroupBox grpInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoiceNo = value;
		}
	}

	internal virtual TextBox txtPOSInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtPOSInvoiceNo_Validating;
			if (_txtPOSInvoiceNo != null)
			{
				_txtPOSInvoiceNo.Validating -= value2;
			}
			_txtPOSInvoiceNo = value;
			if (_txtPOSInvoiceNo != null)
			{
				_txtPOSInvoiceNo.Validating += value2;
			}
		}
	}

	public frmInvoiceReports()
	{
		base.KeyDown += frmInvoiceReports_KeyDown;
		base.Load += frmInvoiceReports_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		dt = new DataTable();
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
		this.Label2 = new System.Windows.Forms.Label();
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateChallan = new System.Windows.Forms.Button();
		this.btnGenerateInvoice = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpInvoiceNo = new System.Windows.Forms.GroupBox();
		this.txtPOSInvoiceNo = new System.Windows.Forms.TextBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.lstShopInfo = new Candela.uiListControl();
		this.Panel1.SuspendLayout();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpInvoiceNo.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.Panel2.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(2, 562);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 0;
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
		this.btnFirst.TabIndex = 8;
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
		this.btnCancel.TabIndex = 1;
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
		this.btnDelete.TabIndex = 2;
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
		this.btnNext.TabIndex = 6;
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
		this.btnUpdate.TabIndex = 3;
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
		this.btnLast.TabIndex = 5;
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
		this.btnSave.TabIndex = 4;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(3, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(448, 24);
		label2.Size = size;
		this.Label2.TabIndex = 16;
		this.Label2.Text = "C-65 Invoice Reports";
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(2, 37);
		tabDayWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabDayWiseSalesReport2 = this.TabDayWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabDayWiseSalesReport2.Margin = margin;
		this.TabDayWiseSalesReport.Name = "TabDayWiseSalesReport";
		System.Windows.Forms.TabControl tabDayWiseSalesReport3 = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabDayWiseSalesReport3.Padding = location;
		this.TabDayWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDayWiseSalesReport4 = this.TabDayWiseSalesReport;
		size = new System.Drawing.Size(1028, 519);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 17;
		this.TabPgCriteria.Controls.Add(this.btnGenerateChallan);
		this.TabPgCriteria.Controls.Add(this.btnGenerateInvoice);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 493);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnGenerateChallan.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnGenerateChallan;
		location = new System.Drawing.Point(749, 452);
		button21.Location = location;
		this.btnGenerateChallan.Name = "btnGenerateChallan";
		System.Windows.Forms.Button button22 = this.btnGenerateChallan;
		size = new System.Drawing.Size(128, 28);
		button22.Size = size;
		this.btnGenerateChallan.TabIndex = 0;
		this.btnGenerateChallan.Text = "Generate Challan";
		this.btnGenerateChallan.UseVisualStyleBackColor = true;
		this.btnGenerateInvoice.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.btnGenerateInvoice;
		location = new System.Drawing.Point(883, 451);
		button23.Location = location;
		this.btnGenerateInvoice.Name = "btnGenerateInvoice";
		System.Windows.Forms.Button button24 = this.btnGenerateInvoice;
		size = new System.Drawing.Size(128, 29);
		button24.Size = size;
		this.btnGenerateInvoice.TabIndex = 1;
		this.btnGenerateInvoice.Text = "Generate Invoice";
		this.btnGenerateInvoice.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.grpInvoiceNo);
		this.GroupBox3.Controls.Add(this.GroupBox9);
		this.GroupBox3.Controls.Add(this.lstShopInfo);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 443);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.grpInvoiceNo.Controls.Add(this.txtPOSInvoiceNo);
		this.grpInvoiceNo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpInvoiceNo;
		location = new System.Drawing.Point(500, 82);
		groupBox3.Location = location;
		this.grpInvoiceNo.Name = "grpInvoiceNo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpInvoiceNo;
		size = new System.Drawing.Size(139, 43);
		groupBox4.Size = size;
		this.grpInvoiceNo.TabIndex = 16;
		this.grpInvoiceNo.TabStop = false;
		this.grpInvoiceNo.Text = "Invoice No.";
		System.Windows.Forms.TextBox textBox = this.txtPOSInvoiceNo;
		location = new System.Drawing.Point(12, 17);
		textBox.Location = location;
		this.txtPOSInvoiceNo.MaxLength = 10;
		this.txtPOSInvoiceNo.Name = "txtPOSInvoiceNo";
		System.Windows.Forms.TextBox textBox2 = this.txtPOSInvoiceNo;
		size = new System.Drawing.Size(110, 20);
		textBox2.Size = size;
		this.txtPOSInvoiceNo.TabIndex = 16;
		this.txtPOSInvoiceNo.TabStop = false;
		this.txtPOSInvoiceNo.Tag = "";
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox9;
		location = new System.Drawing.Point(354, 82);
		groupBox5.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox9;
		size = new System.Drawing.Size(140, 43);
		groupBox6.Size = size;
		this.GroupBox9.TabIndex = 3;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		this.GroupBox5.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(354, 19);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(285, 57);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(16, 23);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(158, 23);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 1;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 5);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1028, 29);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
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
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj2.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		location = new System.Drawing.Point(16, 17);
		obj3.Location = location;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		size = new System.Drawing.Size(110, 20);
		obj4.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj5 = this.lstShopInfo;
		location = new System.Drawing.Point(39, 9);
		obj5.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstShopInfo;
		size = new System.Drawing.Size(295, 416);
		obj6.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmInvoiceReports";
		this.Text = "C-65 Invoice Reports";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpInvoiceNo.ResumeLayout(false);
		this.grpInvoiceNo.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
		lstShopInfo.ShowMagnifierButton = true;
		lstShopInfo.ShowResetAllButton = true;
		lstShopInfo.ConfigureControl();
		ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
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
		if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndDateValidation"));
			dtpFromDate.Focus();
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

	private void frmInvoiceReports_KeyDown(object sender, KeyEventArgs e)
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

	private void frmInvoiceReports_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
			string empty = string.Empty;
			empty = " SELECT tblDefProducts.item_name, tblSalesLineItems.qty, tblSalesLineItems.Unit_price, tblSales.sale_id, tblSales.sale_date, tblSales.shop_id,  tblDefProductValueAdditionBy.Field_Name, ISNULL(tblMemberInfo.member_name,'N.A') AS member_name, tblSales.member_id, tblSales.adjustment_comments,tblSales.invoice_no  FROM\ttblSales AS tblSales INNER JOIN  tblSalesLineItems AS tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND  tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo AS tblMemberInfo ON  tblSales.membershopID = tblMemberInfo.shop_id AND tblSales.member_id = tblMemberInfo.member_id  INNER JOIN  tblProductItem AS tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts AS tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  tblDefProductValueAdditionBy AS tblDefProductValueAdditionBy ON  tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID Where 1 = 1 ";
			empty = empty + " AND tblSales.sale_date Between '" + Strings.Format(dtpFromDate.Value, "yyyy/MM/dd 00:00:00") + "' AND  '" + Strings.Format(dtpToDate.Value, "yyyy/MM/dd 23:59:59") + "'";
			if (Operators.CompareString(txtPOSInvoiceNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				empty = empty + " AND tblSales.sale_id = " + txtPOSInvoiceNo.Text + " ";
			}
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Sales Reports\\rptInvoiceDetail.rpt");
			hashtable.Add("fromDate", Strings.Format(dtpFromDate.Value, "yyyy/MM/dd"));
			hashtable.Add("toDate", Strings.Format(dtpToDate.Value, "yyyy/MM/dd"));
			if (lstShopInfo.ListItem.SelectedIndex >= 0)
			{
				hashtable.Add("shopID", RuntimeHelpers.GetObjectValue(lstShopInfo.ListItem.SelectedValue));
				empty = empty + " AND tblSales.shop_id In (" + lstShopInfo.SelectedIDs + ")";
			}
			else
			{
				hashtable.Add("shopID", 0);
			}
			if (txtCustomerCode.CustomerID != 0)
			{
				empty = empty + " AND tblSales.member_id In (" + Conversions.ToString(txtCustomerCode.CustomerID) + ")";
			}
			dt = new DAL.DALReports().GetDataTable(empty);
			if (dt.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				hashtable.Clear();
				return;
			}
			ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
			string strCreateView = "Create VIEW vewInvoiceDetails AS  " + empty;
			string strDropView = " Drop VIEW vewInvoiceDetails ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
			hashtable.Add("memberID", txtCustomerCode.CustomerID);
			hashtable.Add("footer", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Footer_2"));
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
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

	public void FunAddReportPramaters2()
	{
		try
		{
			string empty = string.Empty;
			empty = " SELECT tblDefProducts.item_name, tblSalesLineItems.qty, tblSales.sale_id, tblSales.sale_date, tblSales.shop_id, tblDefProductValueAdditionBy.Field_Name,  ISNULL(tblMemberInfo.member_name,'N.A') AS member_name, tblSales.member_id, tblSales.adjustment_comments FROM tblSales AS tblSales INNER JOIN  tblSalesLineItems AS tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND  tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN  tblProductItem AS tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts AS tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  tblMemberInfo AS tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.shop_id = tblMemberInfo.shop_id LEFT OUTER JOIN  tblDefProductValueAdditionBy AS tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID WHERE 1 = 1 ";
			empty = empty + " AND tblSales.sale_date Between '" + Strings.Format(dtpFromDate.Value, "yyyy/MM/dd 00:00:00") + "' AND  '" + Strings.Format(dtpToDate.Value, "yyyy/MM/dd 23:59:59") + "'";
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Sales Reports\\rptChallanDelievery.rpt");
			if (lstShopInfo.ListItem.SelectedIndex >= 0)
			{
				empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + " AND tblSales.shop_id In (", lstShopInfo.ListItem.SelectedValue), ")"));
			}
			if (txtCustomerCode.CustomerID != 0)
			{
				empty = empty + " AND tblSales.member_id In (" + Conversions.ToString(txtCustomerCode.CustomerID) + ")";
			}
			if (Operators.CompareString(txtPOSInvoiceNo.Text.Trim(), "", TextCompare: false) != 0)
			{
				empty = empty + " AND tblSales.sale_id = " + txtPOSInvoiceNo.Text + " ";
			}
			dt = new DAL.DALReports().GetDataTable(empty);
			if (dt.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				hashtable.Clear();
				return;
			}
			ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
			string strCreateView = "Create VIEW vewDeliveryChallan AS  " + empty;
			string strDropView = " Drop VIEW vewDeliveryChallan ";
			shopDailyPOSClosing.CreateView(strCreateView, strDropView);
			hashtable.Add("footer", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Footer_2"));
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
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

	private void btnGenerateInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				FunAddReportPramaters();
				if (dt.Rows.Count <= 0)
				{
					dt.Clear();
					return;
				}
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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

	private void btnGenerateChallan_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				FunAddReportPramaters2();
				if (dt.Rows.Count <= 0)
				{
					dt.Clear();
					return;
				}
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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
		Close();
	}

	private void txtPOSInvoiceNo_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtPOSInvoiceNo.Text.Trim()))
			{
				txtPOSInvoiceNo.Text = "";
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
