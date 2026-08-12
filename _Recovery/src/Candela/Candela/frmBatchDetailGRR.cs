using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBatchDetailGRR : Form, IGeneral
{
	private enum enumgridBatchDetails
	{
		ProductItemId,
		Batch,
		Expiry,
		PackQty,
		Factor,
		UnitQty,
		AvailQty,
		TotalQty,
		Delete,
		TransDetailID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblQty")]
	private Label _lblQty;

	[AccessedThroughProperty("lblBatchNo")]
	private Label _lblBatchNo;

	[AccessedThroughProperty("lblExpiry")]
	private Label _lblExpiry;

	[AccessedThroughProperty("lblTotalQty")]
	private Label _lblTotalQty;

	[AccessedThroughProperty("lblFactor")]
	private Label _lblFactor;

	[AccessedThroughProperty("lblPackQty")]
	private Label _lblPackQty;

	[AccessedThroughProperty("lblUnitQty")]
	private Label _lblUnitQty;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("grdBatchDetails")]
	private GridEX _grdBatchDetails;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("txtExpiryDate")]
	private TextBox _txtExpiryDate;

	[AccessedThroughProperty("txtTotalQty")]
	private TextBox _txtTotalQty;

	[AccessedThroughProperty("txtFactor")]
	private TextBox _txtFactor;

	[AccessedThroughProperty("txtPack")]
	private TextBox _txtPack;

	[AccessedThroughProperty("txtUnitQty")]
	private TextBox _txtUnitQty;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("lblAvlQty")]
	private Label _lblAvlQty;

	[AccessedThroughProperty("txtAvailQty")]
	private TextBox _txtAvailQty;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("lblProductItemId")]
	private Label _lblProductItemId;

	[AccessedThroughProperty("dtpExpDate")]
	private DateTimePicker _dtpExpDate;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	public DateTime ExpiryDate;

	public string BatchNo;

	public bool IsReturn;

	public int TransDetailID;

	private Process OSK;

	private string currentfocusMainScreen;

	private BatchProductDetail objData;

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

	internal virtual Label lblQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty = value;
		}
	}

	internal virtual Label lblBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBatchNo = value;
		}
	}

	internal virtual Label lblExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExpiry = value;
		}
	}

	internal virtual Label lblTotalQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalQty = value;
		}
	}

	internal virtual Label lblFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFactor = value;
		}
	}

	internal virtual Label lblPackQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPackQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPackQty = value;
		}
	}

	internal virtual Label lblUnitQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUnitQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUnitQty = value;
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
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

	internal virtual GridEX grdBatchDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBatchDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdBatchDetails_ColumnButtonClick;
			UpdatingCellEventHandler value3 = grdBatchDetails_UpdatingCell;
			ColumnActionEventHandler value4 = grdBatchDetails_CellUpdated;
			if (_grdBatchDetails != null)
			{
				_grdBatchDetails.ColumnButtonClick -= value2;
				_grdBatchDetails.UpdatingCell -= value3;
				_grdBatchDetails.CellUpdated -= value4;
			}
			_grdBatchDetails = value;
			if (_grdBatchDetails != null)
			{
				_grdBatchDetails.ColumnButtonClick += value2;
				_grdBatchDetails.UpdatingCell += value3;
				_grdBatchDetails.CellUpdated += value4;
			}
		}
	}

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtQty_Enter;
			KeyPressEventHandler value3 = txtQty_KeyPress;
			if (_txtQty != null)
			{
				_txtQty.Enter -= value2;
				_txtQty.KeyPress -= value3;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.Enter += value2;
				_txtQty.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtExpiryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtExpiryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtExpiryDate = value;
		}
	}

	internal virtual TextBox txtTotalQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalQty = value;
		}
	}

	internal virtual TextBox txtFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFactor = value;
		}
	}

	internal virtual TextBox txtPack
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPack = value;
		}
	}

	internal virtual TextBox txtUnitQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUnitQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUnitQty = value;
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
			_txtProduct = value;
		}
	}

	internal virtual Label lblAvlQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAvlQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAvlQty = value;
		}
	}

	internal virtual TextBox txtAvailQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAvailQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAvailQty = value;
		}
	}

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtBatchNo_Enter;
			EventHandler value3 = txtBatchNo_Leave;
			if (_txtBatchNo != null)
			{
				_txtBatchNo.Enter -= value2;
				_txtBatchNo.Leave -= value3;
			}
			_txtBatchNo = value;
			if (_txtBatchNo != null)
			{
				_txtBatchNo.Enter += value2;
				_txtBatchNo.Leave += value3;
			}
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual Label lblProductItemId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductItemId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductItemId = value;
		}
	}

	internal virtual DateTimePicker dtpExpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpExpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpExpDate = value;
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBatchDetailGRR));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.dtpExpDate = new System.Windows.Forms.DateTimePicker();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.lblProductItemId = new System.Windows.Forms.Label();
		this.txtAvailQty = new System.Windows.Forms.TextBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.lblAvlQty = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.txtExpiryDate = new System.Windows.Forms.TextBox();
		this.txtTotalQty = new System.Windows.Forms.TextBox();
		this.txtFactor = new System.Windows.Forms.TextBox();
		this.txtPack = new System.Windows.Forms.TextBox();
		this.txtUnitQty = new System.Windows.Forms.TextBox();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.grdBatchDetails = new Janus.Windows.GridEX.GridEX();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lblQty = new System.Windows.Forms.Label();
		this.lblBatchNo = new System.Windows.Forms.Label();
		this.lblExpiry = new System.Windows.Forms.Label();
		this.lblTotalQty = new System.Windows.Forms.Label();
		this.lblFactor = new System.Windows.Forms.Label();
		this.lblPackQty = new System.Windows.Forms.Label();
		this.lblUnitQty = new System.Windows.Forms.Label();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBatchDetails).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.btnExitHelp);
		this.GroupBox1.Controls.Add(this.btnOSK);
		this.GroupBox1.Controls.Add(this.dtpExpDate);
		this.GroupBox1.Controls.Add(this.lblProductCode);
		this.GroupBox1.Controls.Add(this.lblProductItemId);
		this.GroupBox1.Controls.Add(this.txtAvailQty);
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.lblAvlQty);
		this.GroupBox1.Controls.Add(this.txtQty);
		this.GroupBox1.Controls.Add(this.txtExpiryDate);
		this.GroupBox1.Controls.Add(this.txtTotalQty);
		this.GroupBox1.Controls.Add(this.txtFactor);
		this.GroupBox1.Controls.Add(this.txtPack);
		this.GroupBox1.Controls.Add(this.txtUnitQty);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.Controls.Add(this.grdBatchDetails);
		this.GroupBox1.Controls.Add(this.btnAdd);
		this.GroupBox1.Controls.Add(this.lblQty);
		this.GroupBox1.Controls.Add(this.lblBatchNo);
		this.GroupBox1.Controls.Add(this.lblExpiry);
		this.GroupBox1.Controls.Add(this.lblTotalQty);
		this.GroupBox1.Controls.Add(this.lblFactor);
		this.GroupBox1.Controls.Add(this.lblPackQty);
		this.GroupBox1.Controls.Add(this.lblUnitQty);
		this.GroupBox1.Controls.Add(this.lblProduct);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(772, 539);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(724, 11);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 28;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(608, 11);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 27;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.dtpExpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpExpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpExpDate;
		location = new System.Drawing.Point(274, 135);
		dateTimePicker.Location = location;
		this.dtpExpDate.Name = "dtpExpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpExpDate;
		size = new System.Drawing.Size(183, 33);
		dateTimePicker2.Size = size;
		this.dtpExpDate.TabIndex = 24;
		this.dtpExpDate.Visible = false;
		this.lblProductCode.AutoSize = true;
		System.Windows.Forms.Label label = this.lblProductCode;
		location = new System.Drawing.Point(558, 188);
		label.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label2 = this.lblProductCode;
		size = new System.Drawing.Size(69, 13);
		label2.Size = size;
		this.lblProductCode.TabIndex = 23;
		this.lblProductCode.Text = "ProductCode";
		this.lblProductCode.Visible = false;
		this.lblProductItemId.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblProductItemId;
		location = new System.Drawing.Point(479, 188);
		label3.Location = location;
		this.lblProductItemId.Name = "lblProductItemId";
		System.Windows.Forms.Label label4 = this.lblProductItemId;
		size = new System.Drawing.Size(73, 13);
		label4.Size = size;
		this.lblProductItemId.TabIndex = 22;
		this.lblProductItemId.Text = "ProductItemId";
		this.lblProductItemId.Visible = false;
		this.txtAvailQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtAvailQty;
		location = new System.Drawing.Point(552, 134);
		textBox.Location = location;
		this.txtAvailQty.Name = "txtAvailQty";
		this.txtAvailQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtAvailQty;
		size = new System.Drawing.Size(212, 33);
		textBox2.Size = size;
		this.txtAvailQty.TabIndex = 21;
		this.txtAvailQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtBatchNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtBatchNo;
		location = new System.Drawing.Point(61, 134);
		textBox3.Location = location;
		this.txtBatchNo.Name = "txtBatchNo";
		System.Windows.Forms.TextBox textBox4 = this.txtBatchNo;
		size = new System.Drawing.Size(163, 33);
		textBox4.Size = size;
		this.txtBatchNo.TabIndex = 0;
		this.lblAvlQty.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblAvlQty;
		location = new System.Drawing.Point(480, 138);
		label5.Location = location;
		this.lblAvlQty.Name = "lblAvlQty";
		System.Windows.Forms.Label label6 = this.lblAvlQty;
		size = new System.Drawing.Size(72, 13);
		label6.Size = size;
		this.lblAvlQty.TabIndex = 19;
		this.lblAvlQty.Text = "Available Qty:";
		this.txtQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtQty;
		location = new System.Drawing.Point(61, 175);
		textBox5.Location = location;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox6 = this.txtQty;
		size = new System.Drawing.Size(163, 33);
		textBox6.Size = size;
		this.txtQty.TabIndex = 1;
		this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtExpiryDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtExpiryDate;
		location = new System.Drawing.Point(274, 135);
		textBox7.Location = location;
		this.txtExpiryDate.Name = "txtExpiryDate";
		this.txtExpiryDate.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtExpiryDate;
		size = new System.Drawing.Size(183, 33);
		textBox8.Size = size;
		this.txtExpiryDate.TabIndex = 16;
		this.txtTotalQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtTotalQty;
		location = new System.Drawing.Point(552, 92);
		textBox9.Location = location;
		this.txtTotalQty.Name = "txtTotalQty";
		this.txtTotalQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtTotalQty;
		size = new System.Drawing.Size(212, 33);
		textBox10.Size = size;
		this.txtTotalQty.TabIndex = 15;
		this.txtTotalQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtFactor.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtFactor;
		location = new System.Drawing.Point(274, 94);
		textBox11.Location = location;
		this.txtFactor.Name = "txtFactor";
		this.txtFactor.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtFactor;
		size = new System.Drawing.Size(183, 33);
		textBox12.Size = size;
		this.txtFactor.TabIndex = 14;
		this.txtFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtPack.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtPack;
		location = new System.Drawing.Point(61, 92);
		textBox13.Location = location;
		this.txtPack.Name = "txtPack";
		this.txtPack.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtPack;
		size = new System.Drawing.Size(163, 33);
		textBox14.Size = size;
		this.txtPack.TabIndex = 13;
		this.txtPack.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtUnitQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtUnitQty;
		location = new System.Drawing.Point(552, 53);
		textBox15.Location = location;
		this.txtUnitQty.Name = "txtUnitQty";
		this.txtUnitQty.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtUnitQty;
		size = new System.Drawing.Size(212, 33);
		textBox16.Size = size;
		this.txtUnitQty.TabIndex = 12;
		this.txtUnitQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtProduct;
		location = new System.Drawing.Point(61, 52);
		textBox17.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtProduct;
		size = new System.Drawing.Size(396, 33);
		textBox18.Size = size;
		this.txtProduct.TabIndex = 11;
		this.grdBatchDetails.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdBatchDetails.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdBatchDetails.EmptyRows = true;
		this.grdBatchDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdBatchDetails.GroupByBoxVisible = false;
		this.grdBatchDetails.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdBatchDetails;
		location = new System.Drawing.Point(2, 216);
		gridEX.Location = location;
		this.grdBatchDetails.Name = "grdBatchDetails";
		this.grdBatchDetails.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdBatchDetails;
		size = new System.Drawing.Size(770, 320);
		gridEX2.Size = size;
		this.grdBatchDetails.TabIndex = 10;
		this.grdBatchDetails.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdBatchDetails.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button5 = this.btnAdd;
		location = new System.Drawing.Point(274, 177);
		button5.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button6 = this.btnAdd;
		size = new System.Drawing.Size(183, 31);
		button6.Size = size;
		this.btnAdd.TabIndex = 2;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.lblQty.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblQty;
		location = new System.Drawing.Point(9, 177);
		label7.Location = location;
		this.lblQty.Name = "lblQty";
		System.Windows.Forms.Label label8 = this.lblQty;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.lblQty.TabIndex = 8;
		this.lblQty.Text = "Quantity:";
		this.lblBatchNo.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblBatchNo;
		location = new System.Drawing.Point(8, 137);
		label9.Location = location;
		this.lblBatchNo.Name = "lblBatchNo";
		System.Windows.Forms.Label label10 = this.lblBatchNo;
		size = new System.Drawing.Size(55, 13);
		label10.Size = size;
		this.lblBatchNo.TabIndex = 7;
		this.lblBatchNo.Text = "Batch No:";
		this.lblExpiry.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblExpiry;
		location = new System.Drawing.Point(230, 137);
		label11.Location = location;
		this.lblExpiry.Name = "lblExpiry";
		System.Windows.Forms.Label label12 = this.lblExpiry;
		size = new System.Drawing.Size(38, 13);
		label12.Size = size;
		this.lblExpiry.TabIndex = 6;
		this.lblExpiry.Text = "Expiry:";
		this.lblTotalQty.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblTotalQty;
		location = new System.Drawing.Point(479, 95);
		label13.Location = location;
		this.lblTotalQty.Name = "lblTotalQty";
		System.Windows.Forms.Label label14 = this.lblTotalQty;
		size = new System.Drawing.Size(53, 13);
		label14.Size = size;
		this.lblTotalQty.TabIndex = 5;
		this.lblTotalQty.Text = "Total Qty:";
		this.lblFactor.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblFactor;
		location = new System.Drawing.Point(230, 96);
		label15.Location = location;
		this.lblFactor.Name = "lblFactor";
		System.Windows.Forms.Label label16 = this.lblFactor;
		size = new System.Drawing.Size(40, 13);
		label16.Size = size;
		this.lblFactor.TabIndex = 4;
		this.lblFactor.Text = "Factor:";
		this.lblPackQty.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblPackQty;
		location = new System.Drawing.Point(8, 95);
		label17.Location = location;
		this.lblPackQty.Name = "lblPackQty";
		System.Windows.Forms.Label label18 = this.lblPackQty;
		size = new System.Drawing.Size(54, 13);
		label18.Size = size;
		this.lblPackQty.TabIndex = 3;
		this.lblPackQty.Text = "Pack Qty:";
		this.lblUnitQty.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblUnitQty;
		location = new System.Drawing.Point(479, 56);
		label19.Location = location;
		this.lblUnitQty.Name = "lblUnitQty";
		System.Windows.Forms.Label label20 = this.lblUnitQty;
		size = new System.Drawing.Size(48, 13);
		label20.Size = size;
		this.lblUnitQty.TabIndex = 2;
		this.lblUnitQty.Text = "Unit Qty:";
		this.lblProduct.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblProduct;
		location = new System.Drawing.Point(8, 56);
		label21.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label22 = this.lblProduct;
		size = new System.Drawing.Size(47, 13);
		label22.Size = size;
		this.lblProduct.TabIndex = 1;
		this.lblProduct.Text = "Product:";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(772, 539);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBatchDetailGRR";
		this.Text = "Batch Details";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBatchDetails).EndInit();
		this.ResumeLayout(false);
	}

	public frmBatchDetailGRR(BatchProductDetail obj)
	{
		base.KeyDown += frmBatchDetailGRR_KeyDown;
		base.Load += frmBatchDetailGRR_Load;
		base.FormClosing += frmBatchDetailGRR_FormClosing;
		__ENCAddToList(this);
		BatchNo = string.Empty;
		IsReturn = false;
		TransDetailID = 0;
		currentfocusMainScreen = string.Empty;
		try
		{
			InitializeComponent();
			objData = obj;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBatchDetailGRR_KeyDown(object sender, KeyEventArgs e)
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBatchDetailGRR_Load(object sender, EventArgs e)
	{
		try
		{
			SetData();
			FillCombos();
			LoadGrids();
			txtProduct.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtUnitQty.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtPack.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtFactor.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTotalQty.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtBatchNo.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtExpiryDate.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAvailQty.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtQty.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard_popups.jpg");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void SetData()
	{
		try
		{
			lblProductItemId.Text = Conversions.ToString(objData.productItemId);
			lblProductCode.Text = objData.productCode;
			txtProduct.Text = objData.productName;
			txtFactor.Text = Conversions.ToString(objData.factor);
			txtUnitQty.Text = Conversions.ToString(objData.unitQty);
			txtPack.Text = Conversions.ToString(objData.packQty);
			txtTotalQty.Text = Conversions.ToString(objData.totalQty);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdBatchDetails", TextCompare: false) != 0)
			{
				return;
			}
			foreach (GridEXColumn column in grdBatchDetails.RootTable.Columns)
			{
				if (column.Index != 5)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			grdBatchDetails.RootTable.Columns[0].Visible = false;
			grdBatchDetails.RootTable.Columns[4].Visible = false;
			grdBatchDetails.RootTable.Columns[1].Width = 130;
			grdBatchDetails.RootTable.Columns[5].Width = 100;
			grdBatchDetails.RootTable.Columns[3].Width = 100;
			grdBatchDetails.RootTable.Columns[6].Width = 125;
			grdBatchDetails.RootTable.Columns[7].Width = 100;
			grdBatchDetails.RootTable.Columns[2].Width = 120;
			grdBatchDetails.RootTable.Columns[8].Width = 75;
			grdBatchDetails.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[3].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[5].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[6].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[3].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[7].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdBatchDetails.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdBatchDetails.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdBatchDetails.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdBatchDetails.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdBatchDetails.RootTable.Columns[7].Caption = "Total Qty";
			grdBatchDetails.RootTable.Columns[5].EditType = EditType.TextBox;
			grdBatchDetails.RootTable.Columns[5].MaxLength = checked(8 + global::Utility.Utility.gintQtyRound);
			grdBatchDetails.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdBatchDetails.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdBatchDetails.RootTable.Columns[8].ButtonText = "Delete";
			grdBatchDetails.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
			grdBatchDetails.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			if (!objData.isPack)
			{
				grdBatchDetails.RootTable.Columns[5].EditType = EditType.TextBox;
				grdBatchDetails.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdBatchDetails.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			else
			{
				grdBatchDetails.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdBatchDetails.RootTable.Columns[3].EditType = EditType.TextBox;
				grdBatchDetails.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0)
			{
				grdBatchDetails.RootTable.Columns[1].EditType = EditType.TextBox;
				grdBatchDetails.RootTable.Columns[2].Visible = true;
				grdBatchDetails.RootTable.Columns[2].Selectable = true;
				grdBatchDetails.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdBatchDetails.RootTable.Columns[2].EditType = EditType.CalendarCombo;
				grdBatchDetails.RootTable.Columns[2].FormatString = "dd/MMM/yyyy";
			}
			grdBatchDetails.RootTable.Columns[9].Visible = false;
			grdBatchDetails.EmptyRows = false;
			grdBatchDetails.FilterMode = FilterMode.None;
			grdBatchDetails.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdBatchDetails", grdBatchDetails);
			grdBatchDetails.RootTable.RowHeight = 50;
			grdBatchDetails.HeaderFormatStyle.FontSize = 13f;
			grdBatchDetails.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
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
		checked
		{
			try
			{
				string strSql = ((!objData.transactionType.Contains("STRRecv")) ? "Select Batchno + '-' + convert(nvarchar(12),expirydate) as BatchNo from tblbatchdetail order by expirydate asc" : "Select Batchno + '-' + convert(nvarchar(12),expirydate) as BatchNo from tblstrbatch order by expirydate asc");
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				if (dataTable == null)
				{
					return;
				}
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					autoCompleteStringCollection.AddRange(new string[1] { Conversions.ToString(dataTable.Rows[num2]["BatchNo"]) });
					num2++;
				}
				TextBox textBox = txtBatchNo;
				textBox.AutoCompleteCustomSource = autoCompleteStringCollection;
				textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
				textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
				textBox = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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

	private void txtBatchNo_Leave(object sender, EventArgs e)
	{
		try
		{
			txtExpiryDate.Text = "";
			txtAvailQty.Text = "";
			if (txtBatchNo.Text.Length <= 0)
			{
				return;
			}
			if (txtBatchNo.Text.Trim().Contains("-"))
			{
				string text = txtBatchNo.Text.Trim().Substring(0, txtBatchNo.Text.Trim().LastIndexOf("-"));
				string text2 = checked(txtBatchNo.Text.Trim().Substring(txtBatchNo.Text.Trim().LastIndexOf("-") + 1, txtBatchNo.Text.Trim().Length - txtBatchNo.Text.Trim().LastIndexOf("-") - 1));
				string strSql = ((!objData.isPack) ? ("select convert(nvarchar(12),expirydate) as [Expiry Date], Sum(Quantity) as [Quantity], batchNo from tblBatchDetail where batchNo = '" + text.Trim().Replace("'", "''") + "' and productItemId = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " and convert(nvarchar(12),expirydate) = '" + text2 + "' group by batchNo, expirydate ") : ("select convert(nvarchar(12),expirydate) as [Expiry Date], Sum(Quantity)/conversionfactor as [Quantity], batchNo from tblBatchDetail where batchNo = '" + text.Trim().Replace("'", "''") + "' and productItemId = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " and convert(nvarchar(12),expirydate) = '" + text2 + "' group by batchNo, expirydate, conversionfactor "));
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					txtExpiryDate.Text = dataTable.Rows[0][0].ToString();
					TextBox textBox = txtAvailQty;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow = dataTable.Rows[0];
					int columnIndex = 1;
					array[0] = RuntimeHelpers.GetObjectValue(dataRow[columnIndex]);
					array[1] = global::Utility.Utility.gintQtyRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					textBox.Text = obj.ToString();
				}
				else
				{
					txtExpiryDate.Text = "";
					txtAvailQty.Text = "";
					txtAvailQty.Text = "0";
				}
			}
			if (objData.transactionType.Contains("STRRecv") | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0))
			{
				if (txtExpiryDate.Text.Trim().Length > 1)
				{
					dtpExpDate.Visible = false;
					return;
				}
				dtpExpDate.Visible = true;
				txtAvailQty.Text = "0";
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

	private void btnAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (txtQty.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter quantity.");
					return;
				}
				if (((!objData.transactionType.Contains("STRRecv") && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) != 0) ? true : false) && txtExpiryDate.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter valid batch number.");
					return;
				}
				if (((!objData.transactionType.Contains("STRRecv") && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) != 0) ? true : false) && ((Convert.ToDouble(txtQty.Text) > Convert.ToDouble(txtAvailQty.Text) && !IsReturn) ? true : false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Quantity must be less than available quantity.");
					return;
				}
				DataTable dataTable = (DataTable)grdBatchDetails.DataSource;
				int num = dataTable.Rows.Count;
				if (num > 0)
				{
					int num2 = num - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3][1], txtBatchNo.Text, TextCompare: false))
						{
							num = num3;
							break;
						}
						num3++;
					}
				}
				double num6 = Conversions.ToDouble(txtAvailQty.Text.Trim());
				if (num == dataTable.Rows.Count)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = Convert.ToInt32(lblProductItemId.Text);
					if (!dtpExpDate.Visible)
					{
						dataRow[1] = txtBatchNo.Text.Trim().Substring(0, txtBatchNo.Text.Trim().LastIndexOf("-"));
					}
					else
					{
						dataRow[1] = txtBatchNo.Text.Trim();
					}
					if ((objData.transactionType.Contains("STRRecv") && txtExpiryDate.Text.Trim().Length <= 1) ? true : false)
					{
						dataRow[2] = dtpExpDate.Value.Date.ToString("MMM  d yyyy ");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0)
					{
						dataRow[2] = dtpExpDate.Value.Date.ToString("dd/MMM/yyyy");
					}
					else
					{
						dataRow[2] = txtExpiryDate.Text.Trim();
					}
					dataRow[3] = RuntimeHelpers.GetObjectValue(Interaction.IIf(objData.isPack, txtQty.Text.Trim(), 0));
					dataRow[5] = RuntimeHelpers.GetObjectValue(Interaction.IIf(!objData.isPack, txtQty.Text.Trim(), 0));
					dataRow[6] = txtAvailQty.Text.Trim();
					dataRow[7] = RuntimeHelpers.GetObjectValue(Interaction.IIf(objData.isPack, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[3], objData.factor), RuntimeHelpers.GetObjectValue(dataRow[5])));
					dataRow[4] = txtFactor.Text.Trim();
					dataRow[9] = TransDetailID;
					dataTable.Rows.InsertAt(dataRow, num);
				}
				else
				{
					int num7 = dataTable.Rows.Count - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						if (num8 == num)
						{
							num6 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(5))) + Convert.ToDouble(txtQty.Text.Trim());
							if ((num6 <= Convert.ToDouble(txtAvailQty.Text)) | IsReturn | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0))
							{
								grdBatchDetails.SetValue(5, num6);
								grdBatchDetails.SetValue(7, Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(5))) * Convert.ToDouble(txtFactor.Text));
								grdBatchDetails.UpdateData();
								break;
							}
							ModUtlGlobalFunctions.ShowValidationMessage("Quantity must be less than available quantity.");
							return;
						}
						grdBatchDetails.MoveNext();
						num8++;
					}
				}
				txtBatchNo.Text = string.Empty;
				txtExpiryDate.Text = string.Empty;
				txtQty.Text = string.Empty;
				txtAvailQty.Text = string.Empty;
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

	public void LoadGrids()
	{
		try
		{
			if (objData.transactionRefId > 0)
			{
				if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, "STRRecv", TextCompare: false) != 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(" select a.ProductItemID, a.Batch as BatchNo, a.Expiry as [ExpiryDate], [Pack Qty], a.Factor,[Unit Qty],case when [Pack Qty] = 0 Then b.Qty + [Unit Qty] else B.Qty + [Pack Qty] end as [Available Qty], [Total Qty] as [Quantity], [Delete] , a.TransactionDetailID from ( ");
						stringBuilder.AppendLine(" select ProductItemID, BatchNo as Batch, convert(nvarchar(12),expirydate) as Expiry,");
						stringBuilder.AppendLine(" 0.00 as [Pack Qty], ");
						stringBuilder.AppendLine(" ConversionFactor as Factor, ");
						stringBuilder.AppendLine(" abs(Quantity) as [Unit Qty],");
						stringBuilder.AppendLine(" abs(Quantity) as [Total Qty], 'Delete' as [Delete], transactionRefno, transactionType,isnull(TransactionDetailID,0) as TransactionDetailID from tblBatchDetail ) a inner join ( ");
						stringBuilder.AppendLine(" select sum(Quantity) as Qty, batchNo as Batch,productitemid, convert(nvarchar(12),expirydate) as Expiry from tblBatchDetail ");
						stringBuilder.AppendLine(" group by batchNo,productitemid,expirydate ) b on a.batch = b.batch and a.productitemid = b.productitemid and a.Expiry = b.Expiry");
						stringBuilder.AppendLine(" where a.transactionRefno = '" + Conversions.ToString(objData.transactionRefId) + "' and a.transactionType = '" + objData.transactionType + "'   ");
						MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = new DALReports().GetDataTable(stringBuilder.ToString());
					}
					else
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.AppendLine(" select a.ProductItemID, a.Batch as BatchNo, a.Expiry as [ExpiryDate], [Pack Qty], a.Factor,[Unit Qty],case when [Pack Qty] = 0 Then ");
						stringBuilder2.AppendLine(" b.Qty + [Unit Qty] else B.Qty + [Pack Qty] end as [Available Qty], [Total Qty] as [Quantity], [Delete] , a.TransactionDetailID from  ");
						stringBuilder2.AppendLine(" ( select Product_Item_ID as ProductItemID, BatchNo as Batch, convert(nvarchar(12),expirydate) as Expiry, 0.00 as [Pack Qty],1 as  ");
						stringBuilder2.AppendLine(" Factor, abs(Quantity) as [Unit Qty],abs(Quantity) as [Total Qty], 'Delete' as [Delete],0 as TransactionDetailID from tblstrbatch where str_id = " + Conversions.ToString(objData.transactionRefId) + ")  ");
						stringBuilder2.AppendLine(" a inner join ( select sum(Quantity) as Qty, batchNo as Batch,product_item_id as productitemid, convert(nvarchar(12),expirydate) as Expiry from  ");
						stringBuilder2.AppendLine(" tblstrbatch group by batchNo,product_item_id,expirydate ) b on a.batch = b.batch and a.productitemid = b.productitemid and a.Expiry = b.Expiry  ");
						MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = new DALReports().GetDataTable(stringBuilder2.ToString());
					}
				}
				DataRow[] array = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.Sales.ToString(), TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.SalesReturn.ToString(), TextCompare: false) == 0) && 0 == 0) ? MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemId =" + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " AND TransactionDetailID=" + Conversions.ToString(TransDetailID) + "") : MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemId =" + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + ""));
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					if ((objData.isPack && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow[5], 0, TextCompare: false)) ? true : false)
					{
						double num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[5], dataRow[4]));
						dataRow[3] = num;
						dataRow[5] = Math.Round(0m, global::Utility.Utility.gintQtyRound);
					}
				}
				if (array.Length > 0)
				{
					grdBatchDetails.DataSource = array.CopyToDataTable();
				}
				else
				{
					grdBatchDetails.DataSource = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Clone();
				}
				grdBatchDetails.RetrieveStructure();
				ApplyGridSettings("grdBatchDetails");
				return;
			}
			DataTable dataTable = new DataTable();
			int rowCount = grdBatchDetails.RowCount;
			if (rowCount <= 0)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "ProductItemId";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "BatchNo";
				dataTable.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0)
				{
					dataColumn3.DataType = typeof(DateTime);
				}
				else
				{
					dataColumn3.DataType = typeof(string);
				}
				dataColumn3.ColumnName = "ExpiryDate";
				dataTable.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				dataColumn4.ColumnName = "Pack Qty";
				dataTable.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn5.ColumnName = "Factor";
				dataTable.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(double);
				dataColumn6.ColumnName = "Unit Qty";
				dataTable.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Available Qty";
				dataTable.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(double);
				dataColumn8.ColumnName = "Quantity";
				dataTable.Columns.Add(dataColumn8);
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(string);
				dataColumn9.ColumnName = "Delete";
				dataTable.Columns.Add(dataColumn9);
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(int);
				dataColumn10.ColumnName = "TransactionDetailID";
				dataTable.Columns.Add(dataColumn10);
				grdBatchDetails.DataSource = dataTable;
				grdBatchDetails.RetrieveStructure();
				ApplyGridSettings("grdBatchDetails");
				if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
				{
					MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = dataTable.Copy();
					return;
				}
				DataView dataView = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.SalesReturn.ToString(), TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.Sales.ToString(), TextCompare: false) == 0) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable(MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail, "[ProductItemID] = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " AND TransactionDetailID=" + Conversions.ToString(TransDetailID) + "") : global::Utility.Utility.GetFilterDataFromDataTable(MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail, "[ProductItemID] = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " "));
				grdBatchDetails.DataSource = dataView.ToTable();
				grdBatchDetails.RetrieveStructure();
				ApplyGridSettings("grdBatchDetails");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdBatchDetails_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdBatchDetails.Refresh();
			grdBatchDetails.SetValue(7, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdBatchDetails.GetValue(3), objData.factor), grdBatchDetails.GetValue(5)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdBatchDetails_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			double num = 0.0;
			double num2 = 0.0;
			if (objData.isPack)
			{
				num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(3))), 0, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdBatchDetails.GetValue(3), grdBatchDetails.GetValue(4))));
				num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(6))), 0, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdBatchDetails.GetValue(6), grdBatchDetails.GetValue(4))));
			}
			else
			{
				num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(5))), 0, RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(5))));
				num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(6))), 0, RuntimeHelpers.GetObjectValue(grdBatchDetails.GetValue(6))));
			}
			if (objData.transactionType.Contains("STRRecv") | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0))
			{
				grdBatchDetails.SetValue(7, num);
			}
			else if ((num <= num2) | IsReturn)
			{
				grdBatchDetails.SetValue(7, num);
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Quantity must be less than available quantity.");
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			grdBatchDetails.Refresh();
			grdBatchDetails.Update();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBatchDetailGRR_FormClosing(object sender, FormClosingEventArgs e)
	{
		checked
		{
			try
			{
				grdBatchDetails.Refresh();
				grdBatchDetails.Update();
				if (grdBatchDetails.RowCount > 0 && Conversion.Val(RuntimeHelpers.GetObjectValue(grdBatchDetails.GetTotal(grdBatchDetails.RootTable.Columns[7], AggregateFunction.Sum))) != Convert.ToDouble(txtTotalQty.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Sum of batch quantities must be equal to total quantity.");
					e.Cancel = true;
					return;
				}
				DataTable dataTable = (DataTable)grdBatchDetails.DataSource;
				dataTable.AcceptChanges();
				DataRow[] array = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.SalesReturn.ToString(), TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType, global::Utility.Utility.EnumBatchType.Sales.ToString(), TextCompare: false) == 0) && 0 == 0) ? MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemId = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " AND TransactionDetailID=" + Conversions.ToString(TransDetailID) + "") : MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemId = " + Conversions.ToString(Convert.ToInt32(lblProductItemId.Text)) + " "));
				if (array.Length > 0)
				{
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						array[num2].Delete();
						num2++;
					}
				}
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow dataRow2 = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.NewRow();
					if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[7], 0, TextCompare: false))
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objData.transactionType.ToString(), global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[1], string.Empty, TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdBatchNoReq"));
							grdBatchDetails.MoveLast();
							grdBatchDetails.Focus();
							grdBatchDetails.Col = 1;
							e.Cancel = true;
							return;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[2].ToString(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdExpryDateReq"));
							grdBatchDetails.MoveLast();
							grdBatchDetails.Focus();
							grdBatchDetails.Col = 2;
							e.Cancel = true;
							return;
						}
					}
					dataRow2[0] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[0]));
					dataRow2[1] = RuntimeHelpers.GetObjectValue(row[1]);
					dataRow2[6] = RuntimeHelpers.GetObjectValue(row[6]);
					dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
					dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
					dataRow2[7] = RuntimeHelpers.GetObjectValue(row[7]);
					dataRow2[5] = RuntimeHelpers.GetObjectValue(row[5]);
					dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
					dataRow2[9] = RuntimeHelpers.GetObjectValue(row[9]);
					MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Rows.Add(dataRow2);
				}
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
				if (dataTable.Rows.Count > 0)
				{
					BatchNo = Conversions.ToString(dataTable.Rows[0][1]);
					ExpiryDate = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])), DateTime.MinValue, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][2])));
				}
				else
				{
					BatchNo = "";
					ExpiryDate = DateTime.MinValue;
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

	private void grdBatchDetails_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdBatchDetails.AllowDelete = InheritableBoolean.True;
			if (grdBatchDetails.RecordCount == 1)
			{
				DataTable dataTable = (DataTable)grdBatchDetails.DataSource;
				dataTable.Rows.Clear();
				grdBatchDetails.DataSource = dataTable;
				return;
			}
			grdBatchDetails.Delete();
			grdBatchDetails.Update();
			grdBatchDetails.Refetch();
			DataTable dataTable2 = (DataTable)grdBatchDetails.DataSource;
			dataTable2.AcceptChanges();
			grdBatchDetails.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0) | char.IsControl(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0))
			{
				e.Handled = false;
			}
			else
			{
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

	private void btnExitHelp_Click(object sender, EventArgs e)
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtBatchNo", TextCompare: false) == 0)
			{
				txtBatchNo.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtQty", TextCompare: false) == 0)
			{
				txtQty.Focus();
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

	private void txtBatchNo_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtBatchNo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtQty_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtQty";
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
