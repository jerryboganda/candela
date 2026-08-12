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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmGftCardTransactionDetail : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopName,
		SaleDate,
		ConsumedShop,
		ConsumedDate,
		InvoiceNo,
		CardNo,
		CardValue,
		SalesValue,
		Card_Avalbl_Blnc,
		Consumed_Value,
		Trans_Date,
		Consumption_Status,
		Comments
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("TabShopIncome")]
	private TabControl _TabShopIncome;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpLedger")]
	private GroupBox _grpLedger;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtCardNo")]
	private TextBox _txtCardNo;

	[AccessedThroughProperty("rdoAlternateCardNO")]
	private RadioButton _rdoAlternateCardNO;

	[AccessedThroughProperty("rdoCardNo")]
	private RadioButton _rdoCardNo;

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
			_cboCardType = value;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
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

	internal virtual TabControl TabShopIncome
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopIncome;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopIncome = value;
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

	internal virtual GroupBox grpLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLedger = value;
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

	internal virtual TextBox txtCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCardNo_KeyPress;
			if (_txtCardNo != null)
			{
				_txtCardNo.KeyPress -= value2;
			}
			_txtCardNo = value;
			if (_txtCardNo != null)
			{
				_txtCardNo.KeyPress += value2;
			}
		}
	}

	internal virtual RadioButton rdoAlternateCardNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAlternateCardNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCardNo_CheckedChanged;
			if (_rdoAlternateCardNO != null)
			{
				_rdoAlternateCardNO.CheckedChanged -= value2;
			}
			_rdoAlternateCardNO = value;
			if (_rdoAlternateCardNO != null)
			{
				_rdoAlternateCardNO.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCardNo_CheckedChanged;
			if (_rdoCardNo != null)
			{
				_rdoCardNo.CheckedChanged -= value2;
			}
			_rdoCardNo = value;
			if (_rdoCardNo != null)
			{
				_rdoCardNo.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmGftCardTransactionDetail()
	{
		base.KeyDown += frmGftCardTransactionDetail_KeyDown;
		base.Load += frmGftCardTransactionDetail_Load;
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
		this.rdoAlternateCardNO = new System.Windows.Forms.RadioButton();
		this.rdoCardNo = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtCardNo = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.lstShops = new Candela.uiListControl();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.TabShopIncome = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpLedger = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.TabShopIncome.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpLedger.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.rdoAlternateCardNO);
		this.Panel1.Controls.Add(this.rdoCardNo);
		this.Panel1.Controls.Add(this.GroupBox3);
		this.Panel1.Controls.Add(this.GroupBox2);
		this.Panel1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(3, 8);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(253, 189);
		panel2.Size = size;
		this.Panel1.TabIndex = 36;
		this.rdoAlternateCardNO.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoAlternateCardNO;
		location = new System.Drawing.Point(80, 63);
		radioButton.Location = location;
		this.rdoAlternateCardNO.Name = "rdoAlternateCardNO";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoAlternateCardNO;
		size = new System.Drawing.Size(112, 17);
		radioButton2.Size = size;
		this.rdoAlternateCardNO.TabIndex = 8;
		this.rdoAlternateCardNO.TabStop = true;
		this.rdoAlternateCardNO.Text = "Alternate Card No.";
		this.rdoAlternateCardNO.UseVisualStyleBackColor = true;
		this.rdoCardNo.AutoSize = true;
		this.rdoCardNo.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoCardNo;
		location = new System.Drawing.Point(11, 63);
		radioButton3.Location = location;
		this.rdoCardNo.Name = "rdoCardNo";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoCardNo;
		size = new System.Drawing.Size(67, 17);
		radioButton4.Size = size;
		this.rdoCardNo.TabIndex = 1;
		this.rdoCardNo.TabStop = true;
		this.rdoCardNo.Text = "Card No.";
		this.rdoCardNo.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.txtCardNo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(6, 72);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(237, 55);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 7;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtCardNo;
		location = new System.Drawing.Point(6, 20);
		textBox.Location = location;
		this.txtCardNo.Name = "txtCardNo";
		System.Windows.Forms.TextBox textBox2 = this.txtCardNo;
		size = new System.Drawing.Size(226, 20);
		textBox2.Size = size;
		this.txtCardNo.TabIndex = 0;
		this.GroupBox2.Controls.Add(this.cboCardType);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(6, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(240, 55);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Transaction Type";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		this.cboCardType.Items.AddRange(new object[3] { "All", "Gift Card Sale", "Gift Card Redemption" });
		System.Windows.Forms.ComboBox comboBox = this.cboCardType;
		location = new System.Drawing.Point(5, 20);
		comboBox.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox2 = this.cboCardType;
		size = new System.Drawing.Size(228, 21);
		comboBox2.Size = size;
		this.cboCardType.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpTo);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(5, 128);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(241, 46);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(118, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "_";
		this.dtpTo.CustomFormat = "dd/MM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(133, 17);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 30;
		this.dtpFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(8, 17);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 29;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(773, 10);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = true;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = true;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(232, 514);
		obj2.Size = size;
		this.lstShops.TabIndex = 3;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(0, 642);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel5 = this.Panel3;
		size = new System.Drawing.Size(1028, 50);
		panel5.Size = size;
		this.Panel3.TabIndex = 38;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(980, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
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
		this.Label2.BackColor = System.Drawing.SystemColors.Control;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(1, 8);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(659, 24);
		label4.Size = size;
		this.Label2.TabIndex = 39;
		this.Label2.Text = "Q-03 Gift Card Transaction Detail Report";
		this.TabShopIncome.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabShopIncome.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabShopIncome = this.TabShopIncome;
		location = new System.Drawing.Point(4, 32);
		tabShopIncome.Location = location;
		System.Windows.Forms.TabControl tabShopIncome2 = this.TabShopIncome;
		margin = new System.Windows.Forms.Padding(0);
		tabShopIncome2.Margin = margin;
		this.TabShopIncome.Name = "TabShopIncome";
		System.Windows.Forms.TabControl tabShopIncome3 = this.TabShopIncome;
		location = new System.Drawing.Point(0, 0);
		tabShopIncome3.Padding = location;
		this.TabShopIncome.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopIncome4 = this.TabShopIncome;
		size = new System.Drawing.Size(1024, 607);
		tabShopIncome4.Size = size;
		this.TabShopIncome.TabIndex = 40;
		this.TabPgCriteria.Controls.Add(this.grpLedger);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 581);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grpLedger.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpLedger.BackColor = System.Drawing.SystemColors.Control;
		this.grpLedger.Controls.Add(this.btnGenerateReport);
		this.grpLedger.Controls.Add(this.lstShops);
		this.grpLedger.Controls.Add(this.Panel1);
		System.Windows.Forms.GroupBox groupBox7 = this.grpLedger;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.grpLedger.Name = "grpLedger";
		System.Windows.Forms.GroupBox groupBox8 = this.grpLedger;
		size = new System.Drawing.Size(1008, 575);
		groupBox8.Size = size;
		this.grpLedger.TabIndex = 0;
		this.grpLedger.TabStop = false;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(773, 530);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 692);
		this.ClientSize = size;
		this.Controls.Add(this.TabShopIncome);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.Name = "frmGftCardTransactionDetail";
		this.Text = "Q-03 Gift Card Transaction Detail";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.TabShopIncome.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpLedger.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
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

	private void frmGftCardTransactionDetail_KeyDown(object sender, KeyEventArgs e)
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

	private void frmGftCardTransactionDetail_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShops.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom, 30))
			{
				dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			cboCardType.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFrom.Focus();
				return;
			}
			if (lstShops.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShops.Focus();
				return;
			}
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			hashtable.Add("ReportPath", "\\Gift Card Reports\\rpGftCardTransDetail.rpt");
			hashtable.Add("@FromDate", dtpFrom.Value.Date.ToString("yyyy-MM-dd"));
			hashtable.Add("@ToDate", dtpTo.Value.Date.ToString("yyyy-MM-dd"));
			hashtable.Add("@cboType", cboCardType.SelectedIndex);
			hashtable.Add("@IsCardNo", rdoCardNo.Checked);
			if (txtCardNo.Text.Length > 0)
			{
				hashtable.Add("@CardNo", txtCardNo.Text.Replace("'", "''"));
			}
			else
			{
				hashtable.Add("@CardNo", "");
			}
			hashtable.Add("@CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("@CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("@ShopIDs", lstShops.SelectedIDs);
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

	private void txtCardNo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (rdoCardNo.Checked)
			{
				TextBox textBox = (TextBox)sender;
				if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-'))
				{
					e.Handled = true;
				}
				if (e.KeyChar == '\b')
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

	private void rdoCardNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtCardNo.Text = string.Empty;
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
