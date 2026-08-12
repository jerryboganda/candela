using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class SalesPersonCommission : Form, IGeneral
{
	private enum EnumAllRecords
	{
		SPID,
		SalespersonName,
		CommissionPers,
		NetSaleValue,
		CommissionValue,
		Delete
	}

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

	[AccessedThroughProperty("netSalesValue")]
	private GroupBox _netSalesValue;

	[AccessedThroughProperty("commp")]
	private GroupBox _commp;

	[AccessedThroughProperty("Salesperson")]
	private GroupBox _Salesperson;

	[AccessedThroughProperty("cmbSupplier")]
	private ComboBox _cmbSupplier;

	[AccessedThroughProperty("TxtCommissionPercentage")]
	private TextBox _TxtCommissionPercentage;

	[AccessedThroughProperty("txtNetSaleValue")]
	private TextBox _txtNetSaleValue;

	[AccessedThroughProperty("CommissionValue")]
	private GroupBox _CommissionValue;

	[AccessedThroughProperty("txtCommissionValue")]
	private TextBox _txtCommissionValue;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	public double NetSaleAmount;

	public DataTable dtCommission;

	private DataTable dtEmployee;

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

	internal virtual GroupBox netSalesValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _netSalesValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_netSalesValue = value;
		}
	}

	internal virtual GroupBox commp
	{
		[DebuggerNonUserCode]
		get
		{
			return _commp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_commp = value;
		}
	}

	internal virtual GroupBox Salesperson
	{
		[DebuggerNonUserCode]
		get
		{
			return _Salesperson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Salesperson = value;
		}
	}

	internal virtual ComboBox cmbSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSupplier_SelectedIndexChanged;
			if (_cmbSupplier != null)
			{
				_cmbSupplier.SelectedIndexChanged -= value2;
			}
			_cmbSupplier = value;
			if (_cmbSupplier != null)
			{
				_cmbSupplier.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox TxtCommissionPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtCommissionPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TxtCommissionPercentage_TextChanged;
			if (_TxtCommissionPercentage != null)
			{
				_TxtCommissionPercentage.TextChanged -= value2;
			}
			_TxtCommissionPercentage = value;
			if (_TxtCommissionPercentage != null)
			{
				_TxtCommissionPercentage.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtNetSaleValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetSaleValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetSaleValue = value;
		}
	}

	internal virtual GroupBox CommissionValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _CommissionValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CommissionValue = value;
		}
	}

	internal virtual TextBox txtCommissionValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCommissionValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCommissionValue = value;
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
				_grdAllRecords.ColumnButtonClick += value3;
			}
		}
	}

	public SalesPersonCommission()
	{
		base.KeyDown += SalesPersonCommission_KeyDown;
		base.FormClosing += SalesPersonCommission_FormClosing;
		base.Load += SalesPersonCommission_Load;
		__ENCAddToList(this);
		dtCommission = new DataTable();
		dtEmployee = new DataTable();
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
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnAdd = new System.Windows.Forms.Button();
		this.CommissionValue = new System.Windows.Forms.GroupBox();
		this.txtCommissionValue = new System.Windows.Forms.TextBox();
		this.netSalesValue = new System.Windows.Forms.GroupBox();
		this.txtNetSaleValue = new System.Windows.Forms.TextBox();
		this.commp = new System.Windows.Forms.GroupBox();
		this.TxtCommissionPercentage = new System.Windows.Forms.TextBox();
		this.Salesperson = new System.Windows.Forms.GroupBox();
		this.cmbSupplier = new System.Windows.Forms.ComboBox();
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
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.CommissionValue.SuspendLayout();
		this.netSalesValue.SuspendLayout();
		this.commp.SuspendLayout();
		this.Salesperson.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(3, 4);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(701, 328);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.grdAllRecords);
		this.TabPage1.Controls.Add(this.btnAdd);
		this.TabPage1.Controls.Add(this.CommissionValue);
		this.TabPage1.Controls.Add(this.netSalesValue);
		this.TabPage1.Controls.Add(this.commp);
		this.TabPage1.Controls.Add(this.Salesperson);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(693, 302);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Salesperson Commission";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 58);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(682, 233);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 23;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(603, 20);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(84, 25);
		button2.Size = size;
		this.btnAdd.TabIndex = 7;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.CommissionValue.Controls.Add(this.txtCommissionValue);
		System.Windows.Forms.GroupBox commissionValue = this.CommissionValue;
		location = new System.Drawing.Point(457, 9);
		commissionValue.Location = location;
		this.CommissionValue.Name = "CommissionValue";
		System.Windows.Forms.GroupBox commissionValue2 = this.CommissionValue;
		size = new System.Drawing.Size(124, 42);
		commissionValue2.Size = size;
		this.CommissionValue.TabIndex = 6;
		this.CommissionValue.TabStop = false;
		this.CommissionValue.Text = "Commission Value";
		this.txtCommissionValue.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtCommissionValue;
		location = new System.Drawing.Point(6, 16);
		textBox.Location = location;
		this.txtCommissionValue.Name = "txtCommissionValue";
		System.Windows.Forms.TextBox textBox2 = this.txtCommissionValue;
		size = new System.Drawing.Size(111, 20);
		textBox2.Size = size;
		this.txtCommissionValue.TabIndex = 1;
		this.txtCommissionValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.netSalesValue.Controls.Add(this.txtNetSaleValue);
		System.Windows.Forms.GroupBox groupBox = this.netSalesValue;
		location = new System.Drawing.Point(338, 9);
		groupBox.Location = location;
		this.netSalesValue.Name = "netSalesValue";
		System.Windows.Forms.GroupBox groupBox2 = this.netSalesValue;
		size = new System.Drawing.Size(111, 42);
		groupBox2.Size = size;
		this.netSalesValue.TabIndex = 5;
		this.netSalesValue.TabStop = false;
		this.netSalesValue.Text = "Net Sales Value";
		this.txtNetSaleValue.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtNetSaleValue;
		location = new System.Drawing.Point(6, 16);
		textBox3.Location = location;
		this.txtNetSaleValue.Name = "txtNetSaleValue";
		System.Windows.Forms.TextBox textBox4 = this.txtNetSaleValue;
		size = new System.Drawing.Size(98, 20);
		textBox4.Size = size;
		this.txtNetSaleValue.TabIndex = 1;
		this.txtNetSaleValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.commp.Controls.Add(this.TxtCommissionPercentage);
		System.Windows.Forms.GroupBox groupBox3 = this.commp;
		location = new System.Drawing.Point(217, 9);
		groupBox3.Location = location;
		this.commp.Name = "commp";
		System.Windows.Forms.GroupBox groupBox4 = this.commp;
		size = new System.Drawing.Size(113, 42);
		groupBox4.Size = size;
		this.commp.TabIndex = 5;
		this.commp.TabStop = false;
		this.commp.Text = "Comission %";
		System.Windows.Forms.TextBox txtCommissionPercentage = this.TxtCommissionPercentage;
		location = new System.Drawing.Point(6, 16);
		txtCommissionPercentage.Location = location;
		this.TxtCommissionPercentage.MaxLength = 5;
		this.TxtCommissionPercentage.Name = "TxtCommissionPercentage";
		System.Windows.Forms.TextBox txtCommissionPercentage2 = this.TxtCommissionPercentage;
		size = new System.Drawing.Size(98, 20);
		txtCommissionPercentage2.Size = size;
		this.TxtCommissionPercentage.TabIndex = 0;
		this.TxtCommissionPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Salesperson.Controls.Add(this.cmbSupplier);
		System.Windows.Forms.GroupBox salesperson = this.Salesperson;
		location = new System.Drawing.Point(5, 9);
		salesperson.Location = location;
		this.Salesperson.Name = "Salesperson";
		System.Windows.Forms.GroupBox salesperson2 = this.Salesperson;
		size = new System.Drawing.Size(200, 42);
		salesperson2.Size = size;
		this.Salesperson.TabIndex = 4;
		this.Salesperson.TabStop = false;
		this.Salesperson.Text = "Salesperson";
		this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSupplier;
		location = new System.Drawing.Point(6, 15);
		comboBox.Location = location;
		this.cmbSupplier.Name = "cmbSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSupplier;
		size = new System.Drawing.Size(188, 21);
		comboBox2.Size = size;
		this.cmbSupplier.TabIndex = 10;
		this.cmbSupplier.Tag = "IsRequired";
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
		location = new System.Drawing.Point(0, 335);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(708, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(651, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button4.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button7.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button10.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button13.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button16.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button19.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button22.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button25.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button28.Margin = padding;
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
		padding = new System.Windows.Forms.Padding(2);
		button31.Margin = padding;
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
		size = new System.Drawing.Size(708, 390);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(724, 429);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(724, 429);
		this.MinimumSize = size;
		this.Name = "SalesPersonCommission";
		this.Text = "Salesperson Commission";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.CommissionValue.ResumeLayout(false);
		this.CommissionValue.PerformLayout();
		this.netSalesValue.ResumeLayout(false);
		this.netSalesValue.PerformLayout();
		this.commp.ResumeLayout(false);
		this.commp.PerformLayout();
		this.Salesperson.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Caption = "Salesperson Name";
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].Caption = "Commission %";
			grdAllRecords.RootTable.Columns[2].Width = 130;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[2].CellStyle.BackColor = Color.FromArgb(255, 255, 192);
			grdAllRecords.RootTable.Columns[3].Caption = "Sale Value";
			grdAllRecords.RootTable.Columns[3].Width = 130;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].Caption = "Commission Value";
			grdAllRecords.RootTable.Columns[4].Width = 130;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[5].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[5].Width = 70;
			grdAllRecords.RootTable.Columns[5].Selectable = true;
			grdAllRecords.RootTable.Columns[5].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			grdAllRecords.Delete();
			grdAllRecords.Update();
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		try
		{
			btnDelete.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnExit.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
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

	private void SalesPersonCommission_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
			dtCommission = (DataTable)grdAllRecords.DataSource;
			if (dtCommission != null)
			{
				dtCommission.AcceptChanges();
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

	private void SalesPersonCommission_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtNetSaleValue.Text = Strings.Format(Math.Round(Conversion.Val("" + Conversions.ToString(NetSaleAmount)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			DataTable all = new ShopEmployeeDAL().GetAll();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "[Shop ID] =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " AND [Is Sales Person]= '1'");
			dtEmployee = filterDataFromDataTable.ToTable().Copy();
			cmbSupplier.DisplayMember = "Shop Employee Name";
			cmbSupplier.ValueMember = "Shop Employee ID";
			cmbSupplier.DataSource = dtEmployee;
			ReSetControls();
			grdAllRecords.DataSource = dtCommission;
			grdAllRecords.RetrieveStructure();
			if (dtCommission != null)
			{
				dtCommission.Columns["SaleValue"].Expression = Conversions.ToString(NetSaleAmount);
				dtCommission.Columns["CommValue"].Expression = "(Comm / 100) * SaleValue";
				ApplyGridSettings();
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

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(cmbSupplier.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Salesperson must be selected.");
				return;
			}
			if (Operators.CompareString(TxtCommissionPercentage.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please add commission first.");
				return;
			}
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable == null || dataTable.Rows.Count == 0)
			{
				dataTable = new DataTable();
			}
			if (dataTable.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("SPID", typeof(string));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("SPName", typeof(string));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("Comm", typeof(double));
				dataTable.Columns.Add(column3);
				DataColumn column4 = new DataColumn("SaleValue", typeof(double));
				dataTable.Columns.Add(column4);
				DataColumn column5 = new DataColumn("CommValue", typeof(double));
				dataTable.Columns.Add(column5);
				DataColumn column6 = new DataColumn("Delete", typeof(string));
				dataTable.Columns.Add(column6);
			}
			DataRow[] array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SPID=", cmbSupplier.SelectedValue), "")));
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Salesperson already exists.");
				return;
			}
			try
			{
				if (Operators.ConditionalCompareObjectGreaterEqual(Operators.AddObject(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[2], AggregateFunction.Sum), Convert.ToDouble(TxtCommissionPercentage.Text)), 100, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Total commission must be less than 100.");
					return;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow["SPID"] = RuntimeHelpers.GetObjectValue(cmbSupplier.SelectedValue);
			dataRow["SPName"] = cmbSupplier.Text;
			dataRow["Comm"] = TxtCommissionPercentage.Text;
			dataRow["SaleValue"] = Convert.ToDouble(txtNetSaleValue.Text);
			dataRow["CommValue"] = Convert.ToDouble(txtCommissionValue.Text);
			dataTable.Rows.InsertAt(dataRow, 0);
			if (dataTable.Rows.Count == 1)
			{
				dataTable.Columns["CommValue"].Expression = "([Comm] / 100) * [SaleValue]";
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TxtCommissionPercentage_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(TxtCommissionPercentage.Text.Trim()))
			{
				TxtCommissionPercentage.Text = "";
				txtCommissionValue.Text = "";
			}
			else if (Conversions.ToDouble(TxtCommissionPercentage.Text) >= 100.0)
			{
				TxtCommissionPercentage.Text = "";
				txtCommissionValue.Text = "";
				ModUtlGlobalFunctions.ShowInformationMessage("Value must be smaller than 100");
			}
			else
			{
				double num = Conversions.ToDouble(TxtCommissionPercentage.Text) / 100.0 * NetSaleAmount;
				txtCommissionValue.Text = Strings.Format(Math.Round(Conversion.Val("" + Conversions.ToString(num)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void SalesPersonCommission_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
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

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(grdAllRecords.CurrentRow.Cells[2].Value)))
			{
				grdAllRecords.CurrentRow.Cells[2].Value = Strings.Format(Math.Round(Conversion.Val("" + Conversions.ToString(0)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (Operators.ConditionalCompareObjectGreaterEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[2], AggregateFunction.Sum), 100, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Total commission must be less than 100.");
				grdAllRecords.CurrentRow.Cells[2].Value = Strings.Format(Math.Round(Conversion.Val("" + Conversions.ToString(0)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataRow[] array = dtEmployee.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop Employee ID]=", cmbSupplier.SelectedValue), "")));
			if (array.Length > 0)
			{
				TxtCommissionPercentage.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", array[0]["SPCommission"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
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
