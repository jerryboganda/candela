using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSearchReceiptPopup : Form, IGeneral
{
	private enum EnumGrdAllRecords
	{
		SaleId,
		SaleDate,
		Amount,
		Qty
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("grdAllRecords")]
	private DataGridView _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnKeyboard")]
	private Button _btnKeyboard;

	[AccessedThroughProperty("BtnSearchSaleById")]
	private Button _BtnSearchSaleById;

	[AccessedThroughProperty("txtSaleId")]
	private TextBox _txtSaleId;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtboxToDate")]
	private TextBox _txtboxToDate;

	[AccessedThroughProperty("txtBoxFromDate")]
	private TextBox _txtBoxFromDate;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("lblFrmDate")]
	private Label _lblFrmDate;

	[AccessedThroughProperty("btnKeyboardDate")]
	private Button _btnKeyboardDate;

	private int _SaleId;

	private Process OSK;

	private DateTime FromTest;

	private DateTime toTest;

	private string fromTextboxFocus;

	public NameValueCollection mobjControlList;

	public string focusFromDate;

	public string focusToDate;

	public string focusTotxtSaleID;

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

	internal virtual DataGridView grdAllRecords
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
			KeyEventHandler value2 = grdAllRecords_KeyDown;
			EventHandler value3 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.DoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.DoubleClick += value3;
			}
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

	internal virtual Button btnKeyboard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnKeyboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnKeyboard_Click;
			if (_btnKeyboard != null)
			{
				_btnKeyboard.Click -= value2;
			}
			_btnKeyboard = value;
			if (_btnKeyboard != null)
			{
				_btnKeyboard.Click += value2;
			}
		}
	}

	internal virtual Button BtnSearchSaleById
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSearchSaleById;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnSearchSaleById_Click;
			if (_BtnSearchSaleById != null)
			{
				_BtnSearchSaleById.Click -= value2;
			}
			_BtnSearchSaleById = value;
			if (_BtnSearchSaleById != null)
			{
				_BtnSearchSaleById.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSaleId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSaleId_KeyPress;
			EventHandler value3 = txtSaleId_GotFocus;
			if (_txtSaleId != null)
			{
				_txtSaleId.KeyPress -= value2;
				_txtSaleId.GotFocus -= value3;
			}
			_txtSaleId = value;
			if (_txtSaleId != null)
			{
				_txtSaleId.KeyPress += value2;
				_txtSaleId.GotFocus += value3;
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

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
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

	internal virtual TextBox txtboxToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtboxToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtboxToDate_GotFocus;
			if (_txtboxToDate != null)
			{
				_txtboxToDate.GotFocus -= value2;
			}
			_txtboxToDate = value;
			if (_txtboxToDate != null)
			{
				_txtboxToDate.GotFocus += value2;
			}
		}
	}

	internal virtual TextBox txtBoxFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBoxFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtBoxFromDate_GotFocus;
			if (_txtBoxFromDate != null)
			{
				_txtBoxFromDate.GotFocus -= value2;
			}
			_txtBoxFromDate = value;
			if (_txtBoxFromDate != null)
			{
				_txtBoxFromDate.GotFocus += value2;
			}
		}
	}

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
		}
	}

	internal virtual Label lblFrmDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFrmDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFrmDate = value;
		}
	}

	internal virtual Button btnKeyboardDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnKeyboardDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnKeyboard_Click;
			if (_btnKeyboardDate != null)
			{
				_btnKeyboardDate.Click -= value2;
			}
			_btnKeyboardDate = value;
			if (_btnKeyboardDate != null)
			{
				_btnKeyboardDate.Click += value2;
			}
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

	public frmSearchReceiptPopup()
	{
		base.Load += frmSearchReceiptPopup_Load;
		base.KeyDown += frmSearchReceiptPopup_KeyDown;
		__ENCAddToList(this);
		_SaleId = 0;
		fromTextboxFocus = string.Empty;
		focusFromDate = string.Empty;
		focusToDate = string.Empty;
		focusTotxtSaleID = string.Empty;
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
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.btnKeyboard = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnKeyboardDate = new System.Windows.Forms.Button();
		this.grdAllRecords = new System.Windows.Forms.DataGridView();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.BtnSearchSaleById = new System.Windows.Forms.Button();
		this.txtSaleId = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtboxToDate = new System.Windows.Forms.TextBox();
		this.txtBoxFromDate = new System.Windows.Forms.TextBox();
		this.lblToDate = new System.Windows.Forms.Label();
		this.lblFrmDate = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.btnKeyboard.BackColor = System.Drawing.Color.Transparent;
		this.btnKeyboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnKeyboard;
		System.Drawing.Point location = new System.Drawing.Point(441, 19);
		button.Location = location;
		this.btnKeyboard.Name = "btnKeyboard";
		System.Windows.Forms.Button button2 = this.btnKeyboard;
		System.Drawing.Size size = new System.Drawing.Size(46, 52);
		button2.Size = size;
		this.btnKeyboard.TabIndex = 11;
		this.ToolTip1.SetToolTip(this.btnKeyboard, "Display On-Screen Keyboard");
		this.btnKeyboard.UseVisualStyleBackColor = true;
		this.btnClose.BackColor = System.Drawing.Color.Transparent;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button3 = this.btnClose;
		location = new System.Drawing.Point(460, 24);
		button3.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button4 = this.btnClose;
		size = new System.Drawing.Size(46, 46);
		button4.Size = size;
		this.btnClose.TabIndex = 12;
		this.ToolTip1.SetToolTip(this.btnClose, "Close");
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnClose.Visible = false;
		this.btnKeyboardDate.BackColor = System.Drawing.Color.Transparent;
		this.btnKeyboardDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button5 = this.btnKeyboardDate;
		location = new System.Drawing.Point(436, 24);
		button5.Location = location;
		this.btnKeyboardDate.Name = "btnKeyboardDate";
		System.Windows.Forms.Button button6 = this.btnKeyboardDate;
		size = new System.Drawing.Size(46, 52);
		button6.Size = size;
		this.btnKeyboardDate.TabIndex = 16;
		this.ToolTip1.SetToolTip(this.btnKeyboardDate, "Display On-Screen Keyboard");
		this.btnKeyboardDate.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowUserToAddRows = false;
		this.grdAllRecords.AllowUserToDeleteRows = false;
		this.grdAllRecords.AllowUserToResizeColumns = false;
		this.grdAllRecords.AllowUserToResizeRows = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.grdAllRecords.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.ControlDarkDark;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.grdAllRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.grdAllRecords.ColumnHeadersHeight = 44;
		this.grdAllRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		System.Windows.Forms.DataGridView dataGridView = this.grdAllRecords;
		location = new System.Drawing.Point(5, 115);
		dataGridView.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.ReadOnly = true;
		this.grdAllRecords.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.grdAllRecords.RowTemplate.Height = 41;
		this.grdAllRecords.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dataGridView2 = this.grdAllRecords;
		size = new System.Drawing.Size(488, 290);
		dataGridView2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.BtnSearchSaleById);
		this.GroupBox1.Controls.Add(this.txtSaleId);
		this.GroupBox1.Controls.Add(this.btnKeyboard);
		this.GroupBox1.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 12);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(499, 82);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search by Receipt No.";
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(17, 35);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(105, 23);
		label2.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "Receipt No.";
		System.Windows.Forms.Button btnSearchSaleById = this.BtnSearchSaleById;
		location = new System.Drawing.Point(380, 19);
		btnSearchSaleById.Location = location;
		this.BtnSearchSaleById.Name = "BtnSearchSaleById";
		System.Windows.Forms.Button btnSearchSaleById2 = this.BtnSearchSaleById;
		size = new System.Drawing.Size(50, 52);
		btnSearchSaleById2.Size = size;
		this.BtnSearchSaleById.TabIndex = 14;
		this.BtnSearchSaleById.UseVisualStyleBackColor = true;
		this.txtSaleId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSaleId;
		location = new System.Drawing.Point(128, 29);
		textBox.Location = location;
		this.txtSaleId.MaxLength = 9;
		this.txtSaleId.Name = "txtSaleId";
		System.Windows.Forms.TextBox textBox2 = this.txtSaleId;
		size = new System.Drawing.Size(221, 29);
		textBox2.Size = size;
		this.txtSaleId.TabIndex = 13;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.GroupBox2);
		this.GroupBox4.Controls.Add(this.grdAllRecords);
		this.GroupBox4.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(7, 124);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(499, 413);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 6;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Search by Date";
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.btnKeyboardDate);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.btnSearch);
		this.GroupBox2.Controls.Add(this.txtboxToDate);
		this.GroupBox2.Controls.Add(this.txtBoxFromDate);
		this.GroupBox2.Controls.Add(this.lblToDate);
		this.GroupBox2.Controls.Add(this.lblFrmDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(5, 29);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(488, 85);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 8;
		this.GroupBox2.TabStop = false;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(254, 20);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(85, 23);
		label4.Size = size;
		this.Label4.TabIndex = 15;
		this.Label4.Text = "(dd/mm/yyyy)";
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(87, 20);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(85, 23);
		label6.Size = size;
		this.Label3.TabIndex = 14;
		this.Label3.Text = "(dd/mm/yyyy)";
		System.Windows.Forms.Button button7 = this.btnSearch;
		location = new System.Drawing.Point(375, 24);
		button7.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button8 = this.btnSearch;
		size = new System.Drawing.Size(50, 52);
		button8.Size = size;
		this.btnSearch.TabIndex = 13;
		this.btnSearch.UseVisualStyleBackColor = true;
		this.txtboxToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtboxToDate;
		location = new System.Drawing.Point(197, 44);
		textBox3.Location = location;
		this.txtboxToDate.Name = "txtboxToDate";
		System.Windows.Forms.TextBox textBox4 = this.txtboxToDate;
		size = new System.Drawing.Size(147, 29);
		textBox4.Size = size;
		this.txtboxToDate.TabIndex = 12;
		this.txtBoxFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtBoxFromDate;
		location = new System.Drawing.Point(12, 44);
		textBox5.Location = location;
		this.txtBoxFromDate.Name = "txtBoxFromDate";
		System.Windows.Forms.TextBox textBox6 = this.txtBoxFromDate;
		size = new System.Drawing.Size(147, 29);
		textBox6.Size = size;
		this.txtBoxFromDate.TabIndex = 11;
		this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblToDate;
		location = new System.Drawing.Point(194, 18);
		label7.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label8 = this.lblToDate;
		size = new System.Drawing.Size(100, 23);
		label8.Size = size;
		this.lblToDate.TabIndex = 9;
		this.lblToDate.Text = "To Date";
		this.lblFrmDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblFrmDate;
		location = new System.Drawing.Point(12, 18);
		label9.Location = location;
		this.lblFrmDate.Name = "lblFrmDate";
		System.Windows.Forms.Label label10 = this.lblFrmDate;
		size = new System.Drawing.Size(81, 23);
		label10.Size = size;
		this.lblFrmDate.TabIndex = 8;
		this.lblFrmDate.Text = "From Date";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		size = new System.Drawing.Size(512, 542);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.GroupBox4);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSearchReceiptPopup";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Search Receipt";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void txtBoxFromDate_GotFocus(object sender, EventArgs e)
	{
		focusFromDate = "FromDate";
		focusToDate = string.Empty;
		focusTotxtSaleID = string.Empty;
	}

	private void txtboxToDate_GotFocus(object sender, EventArgs e)
	{
		focusToDate = "ToDate";
		focusFromDate = string.Empty;
		focusTotxtSaleID = string.Empty;
	}

	private void txtSaleId_GotFocus(object sender, EventArgs e)
	{
		focusTotxtSaleID = "txtSaleId";
		focusFromDate = string.Empty;
		focusToDate = string.Empty;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RowTemplate.Height = 44;
			grdAllRecords.Columns[1].DefaultCellStyle.Format = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.Columns[2].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			grdAllRecords.Columns[3].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			grdAllRecords.Columns[3].HeaderText = "Quantity";
			grdAllRecords.Columns[0].HeaderText = "Receipt No.";
			grdAllRecords.Columns[1].HeaderText = "Sale Date";
			grdAllRecords.Columns[2].HeaderText = "Net Amount";
			if (!Conversions.ToBoolean(Interaction.IIf(mobjControlList["HideAmountonSearch"] == null, false, true)))
			{
				grdAllRecords.Columns[0].Width = 80;
				grdAllRecords.Columns[1].Width = 215;
				grdAllRecords.Columns[2].Width = 100;
				grdAllRecords.Columns[2].Visible = true;
				grdAllRecords.Columns[3].Width = 80;
			}
			else
			{
				grdAllRecords.Columns[0].Width = 110;
				grdAllRecords.Columns[1].Width = 270;
				grdAllRecords.Columns[2].Visible = false;
				grdAllRecords.Columns[3].Width = 110;
			}
			grdAllRecords.CellBorderStyle = DataGridViewCellBorderStyle.Single;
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
			DateTime toDate = toTest.AddDays(1.0);
			DataTable pOSSales = GetPOSSales(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, FromTest, toDate);
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = pOSSales;
			ApplyGridSettings();
			grdAllRecords.ClearSelection();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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

	private void frmSearchReceiptPopup_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			btnKeyboard.FlatAppearance.BorderSize = 0;
			btnKeyboard.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
			btnSearch.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSsearch.png");
			BtnSearchSaleById.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSsearch.png");
			btnClose.Image = Image.FromFile(Application.StartupPath + "\\Images\\Cancel.png");
			btnKeyboardDate.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
			btnKeyboardDate.FlatAppearance.BorderSize = 0;
			SetColors();
			txtboxToDate.Text = Strings.Format(CBOCollectionDAL.GetServerDateTime().Date, "dd/MM/yyyy");
			txtBoxFromDate.Text = Strings.Format(CBOCollectionDAL.GetServerDateTime().Date, "dd/MM/yyyy");
			txtBoxFromDate_Leave(txtBoxFromDate, new EventArgs());
			txtBoxFromDate_Leave(txtboxToDate, new EventArgs());
			GetAllRecords();
			txtSaleId.Focus();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				BackColor = ColorTranslator.FromHtml("#FFFF99");
				grdAllRecords.BackgroundColor = ColorTranslator.FromHtml("#ffffc1");
				grdAllRecords.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#ffffc1");
				grdAllRecords.DefaultCellStyle.ForeColor = Color.Black;
				lblFrmDate.ForeColor = Color.Black;
				lblToDate.ForeColor = Color.Black;
			}
			txtSaleId.Select();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnKeyboard_Click(object sender, EventArgs e)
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
			if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "btnKeyboardDate", TextCompare: false), (object)focusFromDate != string.Empty), (object)focusToDate == string.Empty)))
			{
				txtBoxFromDate.Focus();
			}
			else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "btnKeyboardDate", TextCompare: false), (object)focusToDate != string.Empty), (object)focusFromDate == string.Empty)))
			{
				txtboxToDate.Focus();
			}
			else if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "btnKeyboardDate", TextCompare: false))))
			{
				txtSaleId.Focus();
			}
			else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "btnKeyboardDate", TextCompare: false))
			{
				txtBoxFromDate.Focus();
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

	private void txtBoxFromDate_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!DateTime.TryParseExact(txtBoxFromDate.Text, "dd/MM/yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out FromTest))
			{
			}
			if (!DateTime.TryParseExact(txtboxToDate.Text, "dd/MM/yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out toTest))
			{
			}
			if (DateTime.Compare(FromTest, toTest) <= 0)
			{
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

	private void frmSearchReceiptPopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
				Dispose();
			}
			if (e.KeyCode == Keys.Escape)
			{
				Process[] processesByName = Process.GetProcessesByName("osk");
				if (processesByName.Length >= 1)
				{
					processesByName[0].Kill();
					return;
				}
				Close();
				Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (!DateTime.TryParseExact(txtBoxFromDate.Text, "dd/MM/yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out FromTest))
			{
				MessageBox.Show("Enter From date format in dd/MM/yyyy");
				return;
			}
			if (!DateTime.TryParseExact(txtboxToDate.Text, "dd/MM/yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out toTest))
			{
				MessageBox.Show("Enter to date format in dd/MM/yyyy");
				return;
			}
			if (DateTime.Compare(FromTest, toTest) > 0)
			{
				txtBoxFromDate.Focus();
				GetAllRecords();
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				return;
			}
			focusFromDate = string.Empty;
			focusToDate = string.Empty;
			DateTime toDate = toTest.AddDays(1.0);
			DataTable pOSSales = GetPOSSales(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, FromTest, toDate);
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = pOSSales;
			ApplyGridSettings();
			grdAllRecords.ClearSelection();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable GetPOSSales(int intShopID, DateTime FromDate, DateTime ToDate)
	{
		try
		{
			string selectCommandText = "select tblsales.sale_id as [Sale_Id], tblsales.sale_date as [Sale_date],tblsales.NT_amount as [Net Total], sum(tblsalesLineItems.qty) as [Qty] FROM         tblsales inner join tblSalesLineItems on tblSalesLineItems.sale_id = tblsales.sale_id  WHERE tblSales.sale_date between '" + Conversions.ToString(FromDate) + "' and '" + Conversions.ToString(ToDate) + "' AND (tblSales.shop_ID = " + Conversions.ToString(intShopID) + ") group by  tblsales.sale_id,tblsales.sale_date,tblsales.NT_amount  order by tblsales.sale_date desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("POSSaleItems");
			sqlDataAdapter.Fill(dataTable);
			sqlDataAdapter.Dispose();
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount != 0)
			{
				SaleId = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(grdAllRecords.CurrentRow.Cells[0].Value)));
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

	private void SetColors()
	{
		try
		{
			BackColor = Color.FromArgb(47, 51, 57);
			lblFrmDate.ForeColor = Color.White;
			lblToDate.ForeColor = Color.White;
			grdAllRecords.BackgroundColor = Color.FromArgb(67, 74, 83);
			grdAllRecords.DefaultCellStyle.BackColor = Color.FromArgb(67, 74, 83);
			grdAllRecords.DefaultCellStyle.ForeColor = Color.White;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecords.RowCount != 0)
			{
				SaleId = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(grdAllRecords.CurrentRow.Cells[0].Value)));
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

	private void BtnSearchSaleById_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(txtSaleId.Text))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid receipt number.");
				return;
			}
			SaleId = checked((int)Convert.ToInt64(txtSaleId.Text));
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

	private void txtSaleId_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == Convert.ToChar(13))
		{
			BtnSearchSaleById.PerformClick();
		}
		if (!char.IsDigit(e.KeyChar) & (e.KeyChar != Convert.ToChar(8)))
		{
			e.Handled = true;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}
}
