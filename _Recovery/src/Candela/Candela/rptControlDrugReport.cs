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
using Candela.My;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptControlDrugReport : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("ChkViewAll")]
	private CheckBox _ChkViewAll;

	private NameValueCollection mobjControlList;

	public static decimal product_item_id = 0m;

	public static string product_code = "";

	public static string product_name = "";

	private string LstProducts;

	private DataTable dtProductItem;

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

	internal virtual TextBox txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProduct_KeyDown;
			if (_txtProduct != null)
			{
				_txtProduct.KeyDown -= value2;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.KeyDown += value2;
			}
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click_1;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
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

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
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

	internal virtual CheckBox ChkViewAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkViewAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkViewAll_CheckedChanged;
			if (_ChkViewAll != null)
			{
				_ChkViewAll.CheckedChanged -= value2;
			}
			_ChkViewAll = value;
			if (_ChkViewAll != null)
			{
				_ChkViewAll.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public rptControlDrugReport()
	{
		base.KeyDown += rptControlDrugReport_KeyDown;
		base.Load += rptControlDrugReport_Load;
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
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.ChkViewAll = new System.Windows.Forms.CheckBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		System.Drawing.Size size = new System.Drawing.Size(245, 24);
		label2.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "E-25 Control Drug Report";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(242, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 14;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(128, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(101, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(112, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(101, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 1;
		System.Windows.Forms.TextBox textBox = this.txtProduct;
		location = new System.Drawing.Point(70, 63);
		textBox.Location = location;
		this.txtProduct.Name = "txtProduct";
		System.Windows.Forms.TextBox textBox2 = this.txtProduct;
		size = new System.Drawing.Size(149, 20);
		textBox2.Size = size;
		this.txtProduct.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(3, 66);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(44, 13);
		label6.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Text = "Product";
		this.btnHelp.Image = Candela.My.Resources.Resources.Help;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(221, 61);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(25, 23);
		button2.Size = size;
		this.btnHelp.TabIndex = 4;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(764, 412);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(4, 536);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 25;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(4, 36);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1013, 506);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 26;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.ChkViewAll);
		this.TabPage1.Controls.Add(this.GroupBox4);
		this.TabPage1.Controls.Add(this.txtProduct);
		this.TabPage1.Controls.Add(this.btnGenerateReport);
		this.TabPage1.Controls.Add(this.Label2);
		this.TabPage1.Controls.Add(this.lstShopInfo);
		this.TabPage1.Controls.Add(this.btnHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1005, 480);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.ChkViewAll.AutoSize = true;
		System.Windows.Forms.CheckBox chkViewAll = this.ChkViewAll;
		location = new System.Drawing.Point(251, 66);
		chkViewAll.Location = location;
		this.ChkViewAll.Name = "ChkViewAll";
		System.Windows.Forms.CheckBox chkViewAll2 = this.ChkViewAll;
		size = new System.Drawing.Size(63, 17);
		chkViewAll2.Size = size;
		this.ChkViewAll.TabIndex = 19;
		this.ChkViewAll.Text = "View All";
		this.ChkViewAll.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.Label3);
		this.Panel2.Controls.Add(this.TabControl1);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(4, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1020, 532);
		panel5.Size = size;
		this.Panel2.TabIndex = 27;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(774, 6);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 5;
		this.lstShopInfo.Visible = false;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 620);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptControlDrugReport";
		this.Text = "E-25 Control Drug Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ShowResult()
	{
		ModUtlGlobalFunctions.ShowProgressBar("Generating....");
		try
		{
			string text = "";
			text = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[tblRptControlDrugs]') and OBJECTPROPERTY(id, N'IsTable') = 1)begin drop table tblRptControlDrugs end ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			text = " create table tblRptControlDrugs ([Product Code] nvarchar(500),[Product Name] nvarchar(500),Date datetime null, [Invoice No] char(100) null, Qty decimal(10,0) null, Comments char(250) null, [Invoice Type] char(15) null,Cust_name nvarchar(500) null,Manufacturer nvarchar(2000) null,StockIn numeric(12,4) Null,StockOut numeric(12,4) Null,Physical_audit numeric(10,4) Null,Product_item_id int Null,product_batch_no nvarchar(500) NULL ) delete from tblRptControlDrugs insert into tblRptControlDrugs select tbldefproducts.product_code,tbldefproducts.item_name,sale_date, invoice_no, sum(qty) Qty, adjustment_comments, 'Sale',tblsales.cust_name, cboProductGender.field_name AS Manufacturer,0 as [StockIN],0 as [Stock out],0 as physical_audit,tblproductItem.product_item_id,tblsaleslineitems.product_batch_no as [Batch No] from tblsales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id  where is_return_item = 0 and tblSalesLineItems.product_item_id in (" + LstProducts + ") and sale_date between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' and tblsales.shop_id=" + lstShopInfo.SelectedIDs + " group by tbldefproducts.product_code,tbldefproducts.item_name,invoice_no, sale_date, adjustment_comments,tblsales.cust_name, cboProductGender.field_name,tblproductItem.product_item_id,tblsaleslineitems.product_batch_no  insert into tblRptControlDrugs select tbldefproducts.product_code,tbldefproducts.item_name,sale_date, invoice_no, sum(qty) Qty, adjustment_comments, 'Sale Return',tblsales.cust_name, cboProductGender.field_name AS Manufacturer,0 as [StockIN],0 as [Stock out],0 as physical_audit,tblproductItem.product_item_id,tblsaleslineitems.product_batch_no as [Batch No]  from tblsales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id  where is_return_item = 1 and tblSalesLineItems.product_item_id in(" + LstProducts + ") and sale_date between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' and tblsales.shop_id=" + lstShopInfo.SelectedIDs + " group by tbldefproducts.product_code,tbldefproducts.item_name,invoice_no, sale_date, adjustment_comments,tblsales.cust_name, cboProductGender.field_name,tblproductItem.product_item_id,tblsaleslineitems.product_batch_no  insert into tblRptControlDrugs select tbldefproducts.product_code,tbldefproducts.item_name,transaction_date, invoice_no, sum(transfer_quantity) Qty, '' Comments, 'Purchase', '' AS Expr2, cboProductGender.field_name AS Manufacturer,0 as [StockIN],0 as [Stock out],0 as physical_audit,tblproductItem.product_item_id,tblproductioninventory.Product_batch_no AS [Batch No] from tblsupplierinvoice INNER JOIN tblProductionInventory ON tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND tblSupplierInvoice.shop_id = tblProductionInventory.shop_id INNER JOIN tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  Where tblproductioninventory.batch_type= 'Purchase' and tblProductionInventory.product_item_id in(" + LstProducts + ") and transaction_date between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' and tblproductioninventory.shop_id=" + lstShopInfo.SelectedIDs + " group by tbldefproducts.product_code,tbldefproducts.item_name,invoice_no,transaction_date,cboProductGender.field_name,tblproductItem.product_item_id,tblproductioninventory.Product_batch_no  insert into tblRptControlDrugs select tbldefproducts.product_code,tbldefproducts.item_name,return_date, return_no, sum(transfer_quantity) Qty, '' comments, 'Purchase Return', '' AS Expr2, cboProductGender.field_name AS Manufacturer,0 as [StockIN],0 as [Stock Out],0 as physical_audit,tblproductitem.product_item_id,'' as [Batch no] from tblsupppurchasereturn INNER JOIN tblProductionInventory ON tblSuppPurchaseReturn.return_batchno = tblProductionInventory.Batch_No AND tblSuppPurchaseReturn.shop_id = tblProductionInventory.shop_id INNER JOIN tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID Where batch_type= 'Return' and tblProductionInventory.product_item_id in(" + LstProducts + ") and return_date between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' and tblproductioninventory.shop_id=" + lstShopInfo.SelectedIDs + " group by tbldefproducts.product_code,tbldefproducts.item_name,return_no,return_date,cboProductGender.field_name,tblproductItem.product_item_id  insert into tblRptControlDrugs SELECT      tbldefproducts.product_code,tbldefproducts.item_name,tblStrs.receive_date,tblStrs.str_number,0 as Qty,   tblStrs.comments,'Stock In','' as Cust_name, cboProductGender.field_name  as Manufacturer ,SUM(tblStrItems.receive_quantity) AS STockIn,0 as [Stock out],0 as physical_audit,tblproductItem.product_item_id, tblstrItems.carton_no As [Batch No]  FROM         tblStrs INNER JOIN  tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  WHERE     (tblStrs.receive_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' AND '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' ) AND  (tblStrs.receive_status = 'Received') AND tblStrItems.Product_Item_ID in (" + LstProducts + " ) GROUP BY tbldefproducts.product_code,tbldefproducts.item_name,tblStrs.receive_shop_id, tblStrItems.Product_Item_ID, tblStrs.receive_date, tblStrs.str_number, tblStrs.comments , cboProductGender.field_name,tblproductItem.product_item_id, tblstrItems.carton_no   HAVING(tblStrs.receive_shop_id = " + lstShopInfo.SelectedIDs + ")  insert into tblRptControlDrugs  SELECT     tbldefproducts.product_code,tbldefproducts.item_name,tblStrs.dispatch_date, tblStrs.str_number,0 AS qty, tblStrs.comments,'Stock Out','' as cust_name,cboProductGender.field_name as manufacturer,0 as [Stock in], ISNULL(SUM(tblStrItems.Net_Dispatch_qty), 0) AS STockOut,0 as physical_audit,tblproductItem.product_item_id,tblstrItems.carton_no As [Batch No]  FROM         tblStrs INNER JOIN  tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.gender = cboProductGender.Product_Gender_ID  WHERE     (tblStrs.dispatch_status = 'Dispatched' OR  tblStrs.dispatch_status = 'Inventory Update' OR  tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM' AND  '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' ) AND (tblStrItems.Product_Item_ID in(" + LstProducts + "))  GROUP BY tbldefproducts.product_code,tbldefproducts.item_name,tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, tblStrs.dispatch_date, tblStrs.str_number, tblStrs.comments,cboProductGender.field_name,tblproductItem.product_item_id, tblstrItems.carton_no  HAVING(tblStrs.dispatch_shop_id = " + lstShopInfo.SelectedIDs + ")  insert into tblRptControlDrugs  SELECT     tbldefproducts.product_code,tbldefproducts.item_name,tblPhysicalInventoryChecks.check_date, '' AS invoice#, 0 AS Qty, '' AS Comments, 'Physical Audit' AS Expr1, '' AS Cust_name, cboProductGender.field_name AS Manufacturer,  0 AS [stock in], 0 AS [stock out], sum(tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity)  AS Physical_audit,tblproductItem.product_item_id,'' As [Batch No]  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND  tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id INNER JOIN tblProductItem ON tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id left outer join cboProductGender ON tblDefProducts.gender = cboProductGender.Product_Gender_ID  WHERE     (tblPhysicalInventoryItems.Product_Item_ID in (" + LstProducts + ")) and check_date between '" + Strings.Format(dtpFromDate.Value.Date, "yyyy-MM-dd") + " 00:00:00 AM'  and '" + Strings.Format(dtpToDate.Value.Date, "yyyy-MM-dd") + " 11:59:59 PM' AND tblPhysicalInventoryChecks.shop_id=" + lstShopInfo.SelectedIDs + " and tblphysicalinventorychecks.status='Close'  group by tbldefproducts.product_code,tbldefproducts.item_name,tblPhysicalInventoryChecks.check_date,tblPhysicalInventoryItems.System_Quantity,tblPhysicalInventoryItems.Physical_Quantity ,cboProductGender.field_name,tblproductItem.product_item_id having(tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity <> 0) ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (ChkViewAll.Checked)
			{
				text = "insert into tblRptControlDrugs SELECT   tbldefproducts.product_code,tbldefproducts.item_name,'' as date,'',0,'','','',cboProductGender.field_name AS Manufacturer,0,0,0,  tblProductItem.Product_Item_ID,'' AS [Batch No]  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID left outer join cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  WHERE     (tblProductItem.Product_Item_ID NOT IN  (SELECT DISTINCT Product_item_id  FROM          tblRptControlDrugs)) and cboProductLifeType.field_name in ('Norcotics','Drug')";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			}
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Label3.Text;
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void rptControlDrugReport_KeyDown(object sender, KeyEventArgs e)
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

	private void rptControlDrugReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			lstShopInfo.ConfigureControl();
			lstShopInfo.ListItem.SelectionMode = SelectionMode.One;
			rptControlDrugReport objCtrl = new rptControlDrugReport();
			ModUtlGlobalFunctions.ApplyStyleSheet(objCtrl, "rptControlDrugReport");
			SetButtonImages();
			dtpFromDate.Focus();
			txtProduct.ReadOnly = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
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
		Hashtable hashtable = new Hashtable();
		double num = 0.0;
		string text = "";
		hashtable.Add("ReportPath", "\\Movement Reports\\rptControlDrug.rpt");
		hashtable.Add("FromDate", dtpFromDate.Value.Date);
		hashtable.Add("ToDate", dtpToDate.Value.Date);
		hashtable.Add("ProductCode", product_code);
		hashtable.Add("ProductName", product_name);
		hashtable.Add("OpeningBalance", num);
		hashtable.Add("@dateCriteria", Strings.Format(Conversions.ToDate(Conversions.ToString(dtpFromDate.Value.Date.AddDays(-1.0)) + " 11:59:59 PM"), "yyyy-MM-dd hh:mm:ss tt"));
		hashtable.Add("@ShopID", lstShopInfo.SelectedIDs);
		hashtable.Add("@ProductCriteria", "tbldefproductprice.end_date is null and tblproductitem.product_item_id in( " + LstProducts + ")");
		hashtable.Add("Company_name", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0)
		{
			DataRow[] array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Select("[Shop id] = " + lstShopInfo.SelectedIDs + "");
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				hashtable.Add("Shop_name", RuntimeHelpers.GetObjectValue(dataRow[1]));
			}
		}
		else
		{
			hashtable.Add("Shop_name", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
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
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnHelp_Click_1(object sender, EventArgs e)
	{
		MyProject.Forms.frmHelp.ShowDialog();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			LstProducts = string.Empty;
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return;
			}
			if (!ChkViewAll.Checked && Operators.CompareString(txtProduct.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdFirst"));
				txtProduct.Focus();
				return;
			}
			if (ChkViewAll.Checked)
			{
				object obj = "Select tblProductItem.Product_Item_ID  FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID  Where cboProductLifeType.field_name in ('Narcotics','Drug','Narcotic', 'Norcotic', 'Norcotics')";
				dtProductItem = new DALReports().GetDataTable(Conversions.ToString(obj));
				foreach (DataRow row in dtProductItem.Rows)
				{
					if ((object)LstProducts == string.Empty)
					{
						LstProducts = Conversions.ToString(row[0]);
					}
					else
					{
						LstProducts = Conversions.ToString(Operators.ConcatenateObject(LstProducts + ",", row[0]));
					}
				}
			}
			else
			{
				LstProducts = Conversions.ToString(product_item_id);
			}
			if (Operators.CompareString(LstProducts, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgIsDrugItemExist"));
			}
			else
			{
				ShowResult();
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

	private void txtProduct_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F1)
		{
			MyProject.Forms.frmHelp.ShowDialog();
		}
	}

	private DataTable GetStockOpening()
	{
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		string strSql = default(string);
		return dALReports.GetDataTable(strSql);
	}

	private void ChkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkViewAll.Checked)
			{
				txtProduct.Text = string.Empty;
				txtProduct.Enabled = false;
				btnHelp.Enabled = false;
			}
			else
			{
				txtProduct.Enabled = true;
				btnHelp.Enabled = true;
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
