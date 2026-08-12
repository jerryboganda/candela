using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMultiPaymentOptionsPOS : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PanelBillAmt")]
	private Panel _PanelBillAmt;

	[AccessedThroughProperty("txtBillAmount")]
	private TextBox _txtBillAmount;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PanelMulti")]
	private Panel _PanelMulti;

	[AccessedThroughProperty("txtCashPayment")]
	private TextBox _txtCashPayment;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCreditPayment")]
	private TextBox _txtCreditPayment;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grdCashTenders")]
	private DataGridView _grdCashTenders;

	[AccessedThroughProperty("PanelTotalPayment")]
	private Panel _PanelTotalPayment;

	[AccessedThroughProperty("txtBalance")]
	private TextBox _txtBalance;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtTotalPayment")]
	private TextBox _txtTotalPayment;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnTender")]
	private Button _btnTender;

	[AccessedThroughProperty("PanelMain")]
	private Panel _PanelMain;

	[AccessedThroughProperty("btnExitPopup")]
	private Button _btnExitPopup;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private Process OSK;

	private string currentfocus;

	private int x;

	private int y;

	private int _SaleId;

	[AccessedThroughProperty("txtNumeric")]
	private DataGridViewTextBoxEditingControl _txtNumeric;

	internal virtual Panel PanelBillAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelBillAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelBillAmt = value;
		}
	}

	internal virtual TextBox txtBillAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBillAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBillAmount = value;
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

	internal virtual Panel PanelMulti
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelMulti;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelMulti = value;
		}
	}

	internal virtual TextBox txtCashPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCashPayment_Enter;
			EventHandler value3 = txtCashPayment_Leave;
			KeyPressEventHandler value4 = txtCashPayment_KeyPress;
			if (_txtCashPayment != null)
			{
				_txtCashPayment.Enter -= value2;
				_txtCashPayment.Leave -= value3;
				_txtCashPayment.KeyPress -= value4;
			}
			_txtCashPayment = value;
			if (_txtCashPayment != null)
			{
				_txtCashPayment.Enter += value2;
				_txtCashPayment.Leave += value3;
				_txtCashPayment.KeyPress += value4;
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

	internal virtual TextBox txtCreditPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditPayment = value;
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

	internal virtual DataGridView grdCashTenders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCashTenders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DataGridViewCellEventHandler value2 = grdCashTenders_CellEnter;
			DataGridViewEditingControlShowingEventHandler value3 = grdCashTenders_EditingControlShowing;
			DataGridViewCellEventHandler value4 = grdCashTenders_CellValueChanged;
			DataGridViewCellValidatingEventHandler value5 = grdCashTenders_CellValidating;
			if (_grdCashTenders != null)
			{
				_grdCashTenders.CellEnter -= value2;
				_grdCashTenders.EditingControlShowing -= value3;
				_grdCashTenders.CellValueChanged -= value4;
				_grdCashTenders.CellValidating -= value5;
			}
			_grdCashTenders = value;
			if (_grdCashTenders != null)
			{
				_grdCashTenders.CellEnter += value2;
				_grdCashTenders.EditingControlShowing += value3;
				_grdCashTenders.CellValueChanged += value4;
				_grdCashTenders.CellValidating += value5;
			}
		}
	}

	internal virtual Panel PanelTotalPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelTotalPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelTotalPayment = value;
		}
	}

	internal virtual TextBox txtBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalance = value;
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

	internal virtual TextBox txtTotalPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalPayment = value;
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

	internal virtual Button btnTender
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTender_Click;
			if (_btnTender != null)
			{
				_btnTender.Click -= value2;
			}
			_btnTender = value;
			if (_btnTender != null)
			{
				_btnTender.Click += value2;
			}
		}
	}

	internal virtual Panel PanelMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelMain = value;
		}
	}

	internal virtual Button btnExitPopup
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitPopup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitPopup_Click;
			if (_btnExitPopup != null)
			{
				_btnExitPopup.Click -= value2;
			}
			_btnExitPopup = value;
			if (_btnExitPopup != null)
			{
				_btnExitPopup.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	public int SaleId
	{
		get
		{
			return _SaleId;
		}
		set
		{
			_SaleId = value;
		}
	}

	private DataGridViewTextBoxEditingControl txtNumeric
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNumeric;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtNumeric_Leave;
			KeyPressEventHandler value3 = txtNumeric_KeyPress;
			if (_txtNumeric != null)
			{
				_txtNumeric.Leave -= value2;
				_txtNumeric.KeyPress -= value3;
			}
			_txtNumeric = value;
			if (_txtNumeric != null)
			{
				_txtNumeric.Leave += value2;
				_txtNumeric.KeyPress += value3;
			}
		}
	}

	public frmMultiPaymentOptionsPOS()
	{
		base.KeyDown += frmMultiPaymentOptionsPOS_KeyDown;
		base.Load += frmMultiPaymentOptionsPOS_Load;
		__ENCAddToList(this);
		txtNumeric = new DataGridViewTextBoxEditingControl();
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
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.PanelBillAmt = new System.Windows.Forms.Panel();
		this.txtBillAmount = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.PanelMulti = new System.Windows.Forms.Panel();
		this.txtCreditPayment = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.grdCashTenders = new System.Windows.Forms.DataGridView();
		this.txtCashPayment = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.PanelTotalPayment = new System.Windows.Forms.Panel();
		this.txtBalance = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtTotalPayment = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnOSK = new System.Windows.Forms.Button();
		this.btnExitPopup = new System.Windows.Forms.Button();
		this.btnTender = new System.Windows.Forms.Button();
		this.PanelMain = new System.Windows.Forms.Panel();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.PanelBillAmt.SuspendLayout();
		this.PanelMulti.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCashTenders).BeginInit();
		this.PanelTotalPayment.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.PanelMain.SuspendLayout();
		this.SuspendLayout();
		this.PanelBillAmt.Controls.Add(this.txtBillAmount);
		this.PanelBillAmt.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panelBillAmt = this.PanelBillAmt;
		System.Drawing.Point location = new System.Drawing.Point(5, 3);
		panelBillAmt.Location = location;
		this.PanelBillAmt.Name = "PanelBillAmt";
		System.Windows.Forms.Panel panelBillAmt2 = this.PanelBillAmt;
		System.Drawing.Size size = new System.Drawing.Size(857, 48);
		panelBillAmt2.Size = size;
		this.PanelBillAmt.TabIndex = 0;
		this.txtBillAmount.Enabled = false;
		this.txtBillAmount.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtBillAmount;
		location = new System.Drawing.Point(214, 5);
		textBox.Location = location;
		this.txtBillAmount.Name = "txtBillAmount";
		System.Windows.Forms.TextBox textBox2 = this.txtBillAmount;
		size = new System.Drawing.Size(634, 37);
		textBox2.Size = size;
		this.txtBillAmount.TabIndex = 1;
		this.txtBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(9, 8);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(147, 30);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Bill Amount";
		this.PanelMulti.Controls.Add(this.txtCreditPayment);
		this.PanelMulti.Controls.Add(this.Label3);
		this.PanelMulti.Controls.Add(this.grdCashTenders);
		this.PanelMulti.Controls.Add(this.txtCashPayment);
		this.PanelMulti.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panelMulti = this.PanelMulti;
		location = new System.Drawing.Point(5, 54);
		panelMulti.Location = location;
		this.PanelMulti.Name = "PanelMulti";
		System.Windows.Forms.Panel panelMulti2 = this.PanelMulti;
		size = new System.Drawing.Size(857, 438);
		panelMulti2.Size = size;
		this.PanelMulti.TabIndex = 2;
		this.txtCreditPayment.Enabled = false;
		this.txtCreditPayment.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCreditPayment;
		location = new System.Drawing.Point(214, 396);
		textBox3.Location = location;
		this.txtCreditPayment.Name = "txtCreditPayment";
		System.Windows.Forms.TextBox textBox4 = this.txtCreditPayment;
		size = new System.Drawing.Size(634, 37);
		textBox4.Size = size;
		this.txtCreditPayment.TabIndex = 4;
		this.txtCreditPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(9, 399);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(199, 30);
		label4.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Credit Payment";
		this.grdCashTenders.AllowUserToAddRows = false;
		this.grdCashTenders.AllowUserToDeleteRows = false;
		this.grdCashTenders.AllowUserToResizeColumns = false;
		this.grdCashTenders.AllowUserToResizeRows = false;
		this.grdCashTenders.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.grdCashTenders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.ControlDarkDark;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.grdCashTenders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.grdCashTenders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.grdCashTenders.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dataGridView = this.grdCashTenders;
		location = new System.Drawing.Point(8, 50);
		dataGridView.Location = location;
		this.grdCashTenders.Name = "grdCashTenders";
		this.grdCashTenders.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.grdCashTenders.RowHeadersVisible = false;
		this.grdCashTenders.RowTemplate.Height = 40;
		this.grdCashTenders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dataGridView2 = this.grdCashTenders;
		size = new System.Drawing.Size(840, 340);
		dataGridView2.Size = size;
		this.grdCashTenders.TabIndex = 2;
		this.txtCashPayment.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtCashPayment;
		location = new System.Drawing.Point(214, 7);
		textBox5.Location = location;
		this.txtCashPayment.Name = "txtCashPayment";
		System.Windows.Forms.TextBox textBox6 = this.txtCashPayment;
		size = new System.Drawing.Size(634, 37);
		textBox6.Size = size;
		this.txtCashPayment.TabIndex = 1;
		this.txtCashPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(9, 10);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(187, 30);
		label6.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Cash Payment";
		this.PanelTotalPayment.Controls.Add(this.txtBalance);
		this.PanelTotalPayment.Controls.Add(this.Label5);
		this.PanelTotalPayment.Controls.Add(this.txtTotalPayment);
		this.PanelTotalPayment.Controls.Add(this.Label4);
		System.Windows.Forms.Panel panelTotalPayment = this.PanelTotalPayment;
		location = new System.Drawing.Point(5, 495);
		panelTotalPayment.Location = location;
		this.PanelTotalPayment.Name = "PanelTotalPayment";
		System.Windows.Forms.Panel panelTotalPayment2 = this.PanelTotalPayment;
		size = new System.Drawing.Size(857, 98);
		panelTotalPayment2.Size = size;
		this.PanelTotalPayment.TabIndex = 2;
		this.txtBalance.Enabled = false;
		this.txtBalance.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtBalance;
		location = new System.Drawing.Point(214, 52);
		textBox7.Location = location;
		this.txtBalance.Name = "txtBalance";
		System.Windows.Forms.TextBox textBox8 = this.txtBalance;
		size = new System.Drawing.Size(634, 37);
		textBox8.Size = size;
		this.txtBalance.TabIndex = 3;
		this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(9, 55);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(112, 30);
		label8.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Balance";
		this.txtTotalPayment.Enabled = false;
		this.txtTotalPayment.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtTotalPayment;
		location = new System.Drawing.Point(214, 8);
		textBox9.Location = location;
		this.txtTotalPayment.Name = "txtTotalPayment";
		System.Windows.Forms.TextBox textBox10 = this.txtTotalPayment;
		size = new System.Drawing.Size(634, 37);
		textBox10.Size = size;
		this.txtTotalPayment.TabIndex = 1;
		this.txtTotalPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Century Gothic", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(9, 11);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(183, 30);
		label10.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Total Payment";
		this.Panel1.Controls.Add(this.btnOSK);
		this.Panel1.Controls.Add(this.btnExitPopup);
		this.Panel1.Controls.Add(this.btnTender);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 596);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(865, 69);
		panel2.Size = size;
		this.Panel1.TabIndex = 4;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnOSK;
		location = new System.Drawing.Point(13, 14);
		button.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button2 = this.btnOSK;
		size = new System.Drawing.Size(46, 47);
		button2.Size = size;
		this.btnOSK.TabIndex = 23;
		this.ToolTip1.SetToolTip(this.btnOSK, "Display On-Screen Keyboard");
		this.btnOSK.UseVisualStyleBackColor = true;
		this.btnExitPopup.FlatAppearance.BorderSize = 0;
		this.btnExitPopup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnExitPopup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnExitPopup;
		location = new System.Drawing.Point(706, 14);
		button3.Location = location;
		this.btnExitPopup.Name = "btnExitPopup";
		System.Windows.Forms.Button button4 = this.btnExitPopup;
		size = new System.Drawing.Size(137, 41);
		button4.Size = size;
		this.btnExitPopup.TabIndex = 22;
		this.btnExitPopup.UseVisualStyleBackColor = true;
		this.btnTender.FlatAppearance.BorderSize = 0;
		this.btnTender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnTender.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnTender;
		location = new System.Drawing.Point(563, 14);
		button5.Location = location;
		this.btnTender.Name = "btnTender";
		System.Windows.Forms.Button button6 = this.btnTender;
		size = new System.Drawing.Size(137, 41);
		button6.Size = size;
		this.btnTender.TabIndex = 21;
		this.btnTender.UseVisualStyleBackColor = true;
		this.PanelMain.Controls.Add(this.PanelBillAmt);
		this.PanelMain.Controls.Add(this.Panel1);
		this.PanelMain.Controls.Add(this.PanelMulti);
		this.PanelMain.Controls.Add(this.PanelTotalPayment);
		this.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panelMain = this.PanelMain;
		location = new System.Drawing.Point(0, 0);
		panelMain.Location = location;
		this.PanelMain.Name = "PanelMain";
		System.Windows.Forms.Panel panelMain2 = this.PanelMain;
		size = new System.Drawing.Size(865, 665);
		panelMain2.Size = size;
		this.PanelMain.TabIndex = 5;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		size = new System.Drawing.Size(865, 665);
		this.ClientSize = size;
		this.Controls.Add(this.PanelMain);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(881, 704);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(881, 704);
		this.MinimumSize = size;
		this.Name = "frmMultiPaymentOptionsPOS";
		this.ShowInTaskbar = false;
		this.Text = "Payment Tender";
		this.PanelBillAmt.ResumeLayout(false);
		this.PanelBillAmt.PerformLayout();
		this.PanelMulti.ResumeLayout(false);
		this.PanelMulti.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCashTenders).EndInit();
		this.PanelTotalPayment.ResumeLayout(false);
		this.PanelTotalPayment.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.PanelMain.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmMultiPaymentOptionsPOS_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				OSK.Kill();
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMultiPaymentOptionsPOS_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			SetButtonImages();
			SetColors();
			GetAllRecords();
			txtCashPayment.Text = txtBillAmount.Text;
			txtCreditPayment.Text = Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			CalculateTotal();
			grdCashTenders.ClearSelection();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				PanelMain.BackColor = ColorTranslator.FromHtml("#FFFF99");
				PanelBillAmt.BackColor = ColorTranslator.FromHtml("#FFFF99");
				PanelMulti.BackColor = ColorTranslator.FromHtml("#FFFF99");
				PanelTotalPayment.BackColor = ColorTranslator.FromHtml("#FFFF99");
				Panel1.BackColor = ColorTranslator.FromHtml("#FFFF99");
				grdCashTenders.BackgroundColor = ColorTranslator.FromHtml("#ffffc1");
				grdCashTenders.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#ffffc1");
				grdCashTenders.DefaultCellStyle.ForeColor = Color.Black;
				Label1.ForeColor = Color.Black;
				Label2.ForeColor = Color.Black;
				Label3.ForeColor = Color.Black;
				Label4.ForeColor = Color.Black;
				Label5.ForeColor = Color.Black;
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

	public void SetButtonImages()
	{
		try
		{
			btnTender.Image = Image.FromFile(Application.StartupPath + "\\Images\\paynow.png");
			btnExitPopup.Image = Image.FromFile(Application.StartupPath + "\\Images\\exitMulti.png");
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetColors()
	{
		try
		{
			PanelMain.BackColor = Color.FromArgb(39, 43, 48);
			PanelBillAmt.BackColor = Color.FromArgb(47, 51, 57);
			PanelMulti.BackColor = Color.FromArgb(47, 51, 57);
			PanelTotalPayment.BackColor = Color.FromArgb(47, 51, 57);
			Panel1.BackColor = Color.FromArgb(47, 51, 57);
			grdCashTenders.BackgroundColor = Color.FromArgb(67, 74, 83);
			grdCashTenders.DefaultCellStyle.BackColor = Color.FromArgb(67, 74, 83);
			grdCashTenders.DefaultCellStyle.ForeColor = Color.White;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			txtBalance.Font = new Font(txtBalance.Font, FontStyle.Bold);
			grdCashTenders.Columns["CreditCardId"].Visible = false;
			grdCashTenders.Columns["Amount"].DefaultCellStyle.Format = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdCashTenders.Columns["Amount"].Width = 150;
			grdCashTenders.Columns["Ref No"].Width = 120;
			((DataGridViewTextBoxColumn)grdCashTenders.Columns["Ref No"]).MaxInputLength = 50;
			grdCashTenders.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			grdCashTenders.Columns["Credit Card"].ReadOnly = true;
			grdCashTenders.Columns["Credit Card"].Width = 250;
			grdCashTenders.Columns["Credit Card"].HeaderText = "Credit Card Bank";
			grdCashTenders.Columns["CardType"].DefaultCellStyle.Format = "";
			grdCashTenders.Columns["CardType"].Visible = false;
			grdCashTenders.Columns["CardType"].ReadOnly = true;
			grdCashTenders.Columns["CardNo"].Width = 150;
			grdCashTenders.Columns["CardHolderName"].DefaultCellStyle.Format = "";
			grdCashTenders.Columns["CardHolderName"].Width = 180;
			grdCashTenders.Columns["Ref No"].HeaderText = "Ref No.";
			grdCashTenders.Columns["CardNo"].HeaderText = "Card No.";
			grdCashTenders.Columns["CardHolderName"].HeaderText = "Swipe Card Here";
			grdCashTenders.Columns["Amount"].DefaultCellStyle.BackColor = Color.White;
			grdCashTenders.Columns["Ref No"].DefaultCellStyle.BackColor = Color.White;
			grdCashTenders.Columns["CardNo"].DefaultCellStyle.BackColor = Color.White;
			grdCashTenders.Columns["CardHolderName"].DefaultCellStyle.BackColor = Color.White;
			grdCashTenders.Columns["Amount"].DefaultCellStyle.ForeColor = Color.Black;
			grdCashTenders.Columns["Ref No"].DefaultCellStyle.ForeColor = Color.Black;
			grdCashTenders.Columns["CardNo"].DefaultCellStyle.ForeColor = Color.Black;
			grdCashTenders.Columns["CardHolderName"].DefaultCellStyle.ForeColor = Color.Black;
			grdCashTenders.CellBorderStyle = DataGridViewCellBorderStyle.Single;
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
		try
		{
			if (MyProject.Forms.frmPOS.dtTenderPaymentDetails == null)
			{
				grdCashTenders.DataSource = new CreditCardDAL().GetCreditCards("Save", 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
			}
			else
			{
				grdCashTenders.DataSource = MyProject.Forms.frmPOS.dtTenderPaymentDetails;
			}
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	public void SetButtonImages1()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages1
		this.SetButtonImages1();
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

	private void btnExitPopup_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult = DialogResult.Cancel;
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

	public void CalculateTotal()
	{
		try
		{
			grdCashTenders.Update();
			DataTable dataTable = (DataTable)grdCashTenders.DataSource;
			txtTotalPayment.Text = Strings.Format(Operators.AddObject(Operators.AddObject(Conversion.Val(txtCashPayment.Text.ToString().Replace(",", "")), dataTable.Compute("Sum(Amount)", "1=1")), Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", ""))), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtBalance.Text = Strings.Format(Conversion.Val(txtTotalPayment.Text.ToString().Replace(",", "")) - Conversion.Val(txtBillAmount.Text.ToString().Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTender_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)grdCashTenders.DataSource;
			double num = 0.0;
			num = Conversions.ToDouble(dataTable.Compute("Sum(Amount)", "1=1"));
			if ((Math.Abs(Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", ""))) + Math.Abs(Conversion.Val(num)) > 0.0 && Math.Abs(Conversion.Val(txtCreditPayment.Text.ToString().Replace(",", ""))) + Math.Abs(Conversion.Val(num)) > Math.Abs(Conversion.Val(txtBillAmount.Text.Replace(",", "").ToString()))) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Total of credit and credit card must be less then invoice total");
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if ((Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row["Amount"])) && Conversion.Val(RuntimeHelpers.GetObjectValue(row["Amount"])) != 0.0) ? true : false)
				{
					MyProject.Forms.frmPOS.dtTenderPaymentDetails = dataTable;
					break;
				}
			}
			DialogResult = DialogResult.OK;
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

	private void grdCashTenders_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
	{
		checked
		{
			try
			{
				if (e.ColumnIndex != 6 || !e.FormattedValue.ToString().Contains("^") || e.FormattedValue.ToString().Length < 94 || 1 == 0)
				{
					return;
				}
				string text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value)), "", RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value)));
				decimal num = 0m;
				int num2 = grdCashTenders.RowCount - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					num = decimal.Add(num, new decimal(Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[num3].Cells[2].Value))));
					num3++;
				}
				if ((Convert.ToInt32(num) == 0) & string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)))))
				{
					grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value = "";
					grdCashTenders.RefreshEdit();
				}
				else if (Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardType"].Value)), 0, RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardType"].Value)), 1, TextCompare: false))
				{
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["Amount"].Value, 0, TextCompare: false), string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)))))))
					{
						string[] array = e.FormattedValue.ToString().Split('^');
						if (array.Length > 1)
						{
							string text2 = array[0].Trim().Replace("%", "").Replace("B", "")
								.Trim();
							string text3 = text2.Substring(0, 6);
							text3 = text3.PadRight(12, 'X');
							string text4 = text2.Substring(12);
							grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[5].Value = text3 + text4;
							grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value = array[1].Trim().Replace("/", "");
							grdCashTenders.RefreshEdit();
						}
					}
					else if (string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)), "", RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardNo"].Value)))) | string.IsNullOrEmpty(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardHolderName"].Value)), "", RuntimeHelpers.GetObjectValue(grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells["CardHolderName"].Value)))))
					{
						grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[5].Value = "";
						grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value = "";
						grdCashTenders.RefreshEdit();
					}
				}
				else
				{
					grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[5].Value = "";
					grdCashTenders.Rows[grdCashTenders.CurrentCell.RowIndex].Cells[6].Value = "";
					grdCashTenders.RefreshEdit();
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

	private void grdCashTenders_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCashPayment_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsControl(e.KeyChar) & !char.IsDigit(e.KeyChar) & (Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) != 0) & (Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) != 0) & (e.KeyChar != Convert.ToChar(8)))
			{
				e.Handled = true;
			}
			else if ((Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) & (txtCashPayment.Text.Length > 0))
			{
				e.Handled = true;
			}
			else if ((Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) == 0) & (txtCashPayment.Text.IndexOf(".") > -1))
			{
				e.Handled = true;
			}
			if ((txtCashPayment.SelectionLength == txtCashPayment.Text.Length && Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) ? true : false)
			{
				e.Handled = false;
			}
			if (((Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtCashPayment.Text.Length == 0))
			{
				txtCashPayment.Text = "0.";
				txtCashPayment.Select(txtCashPayment.Text.Length, 0);
				e.Handled = true;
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

	private void txtCashPayment_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCashPayment.Text))
			{
				txtCashPayment.Text = Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdCashTenders_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		txtNumeric = (DataGridViewTextBoxEditingControl)e.Control;
	}

	private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (grdCashTenders.CurrentCell.ColumnIndex == grdCashTenders.Columns["Amount"].Index)
		{
			if (!char.IsControl(e.KeyChar) & !char.IsDigit(e.KeyChar) & (Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) != 0) & (Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) != 0) & (e.KeyChar != Convert.ToChar(8)))
			{
				e.Handled = true;
			}
			else if ((Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) & (txtNumeric.Text.Length > 0))
			{
				e.Handled = true;
			}
			else if ((Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) == 0) & (txtNumeric.Text.IndexOf(".") > -1))
			{
				e.Handled = true;
			}
			if ((txtNumeric.SelectionLength == txtNumeric.Text.Length && Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) ? true : false)
			{
				e.Handled = false;
			}
			if (((Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtNumeric.Text.Length == 0))
			{
				txtNumeric.Text = "0.";
				txtNumeric.Select(txtNumeric.Text.Length, 0);
				e.Handled = true;
			}
		}
	}

	private void txtNumeric_Leave(object sender, EventArgs e)
	{
		try
		{
			if (grdCashTenders.CurrentCell.ColumnIndex == grdCashTenders.Columns["Amount"].Index && !Versioned.IsNumeric(txtNumeric.Text))
			{
				txtNumeric.Text = Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			CalculateTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if (Operators.CompareString(currentfocus, "txtCashPayment", TextCompare: false) == 0)
			{
				txtCashPayment.Focus();
			}
			else if (Operators.CompareString(currentfocus, "grid", TextCompare: false) == 0)
			{
				grdCashTenders.Rows[x].Cells[y].Selected = true;
				grdCashTenders.BeginEdit(selectAll: true);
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

	private void txtCashPayment_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocus = "txtCashPayment";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdCashTenders_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			currentfocus = "grid";
			x = e.RowIndex;
			y = e.ColumnIndex;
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
