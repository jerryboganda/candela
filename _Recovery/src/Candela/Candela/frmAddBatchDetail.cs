using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAddBatchDetail : Form, IGeneral
{
	private enum EnumProductBatchDetail
	{
		ProductItemId,
		BatchNO,
		ExpiryDate,
		PackQty,
		UnitQty,
		TotalQty,
		Add,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBatch")]
	private TabControl _TabBatch;

	[AccessedThroughProperty("TabPageAdd")]
	private TabPage _TabPageAdd;

	[AccessedThroughProperty("GrpDetail")]
	private GroupBox _GrpDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("lblProductName")]
	private Label _lblProductName;

	[AccessedThroughProperty("txtUnitQty")]
	private TextBox _txtUnitQty;

	[AccessedThroughProperty("lblUnitQty")]
	private Label _lblUnitQty;

	[AccessedThroughProperty("txtPackQty")]
	private TextBox _txtPackQty;

	[AccessedThroughProperty("lblPackQty")]
	private Label _lblPackQty;

	[AccessedThroughProperty("txtTotalQty")]
	private TextBox _txtTotalQty;

	[AccessedThroughProperty("lblTotalQty")]
	private Label _lblTotalQty;

	private NameValueCollection mobjControlList;

	public int Mode;

	public string _ProductCode;

	public string _ProductName;

	public string _BatchNo;

	public DateTime _ExpiryDate;

	public decimal _TotalUnitQty;

	public double _ConvFactor;

	public int _ProductItemID;

	public int _RefNO;

	public int _ShopID;

	public DataTable dtProductBatchDetail;

	public DataTable dtBatchDetails;

	internal virtual TabControl TabBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBatch = value;
		}
	}

	internal virtual TabPage TabPageAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageAdd = value;
		}
	}

	internal virtual GroupBox GrpDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDetail = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			ColumnActionEventHandler value3 = grdAllRecords_CellUpdated;
			UpdatingCellEventHandler value4 = grdAllRecords_UpdatingCell;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.CellUpdated -= value3;
				_grdAllRecords.UpdatingCell -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.CellUpdated += value3;
				_grdAllRecords.UpdatingCell += value4;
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

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual TextBox txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductCode = value;
		}
	}

	internal virtual TextBox txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductName = value;
		}
	}

	internal virtual Label lblProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductName = value;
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

	internal virtual TextBox txtPackQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPackQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPackQty = value;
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

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
		}
	}

	public new string ProductName
	{
		get
		{
			return _ProductName;
		}
		set
		{
			_ProductName = value;
		}
	}

	public string BatchNo
	{
		get
		{
			return _BatchNo;
		}
		set
		{
			_BatchNo = value;
		}
	}

	public DateTime ExpiryDate
	{
		get
		{
			return _ExpiryDate;
		}
		set
		{
			_ExpiryDate = value;
		}
	}

	public decimal TotalUnitQty
	{
		get
		{
			return _TotalUnitQty;
		}
		set
		{
			_TotalUnitQty = value;
		}
	}

	public double ConvFactor
	{
		get
		{
			return _ConvFactor;
		}
		set
		{
			_ConvFactor = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public int RefNO
	{
		get
		{
			return _RefNO;
		}
		set
		{
			_RefNO = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public frmAddBatchDetail()
	{
		base.Load += frmAddBatchDetail_Load;
		base.KeyDown += frmAddBatchDetail_KeyDown;
		__ENCAddToList(this);
		_ProductCode = string.Empty;
		_ProductName = string.Empty;
		_BatchNo = string.Empty;
		_ExpiryDate = DateTime.MinValue;
		_TotalUnitQty = 0m;
		_ConvFactor = 0.0;
		_ProductItemID = 0;
		_RefNO = 0;
		_ShopID = 0;
		dtProductBatchDetail = null;
		dtBatchDetails = null;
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
		this.TabBatch = new System.Windows.Forms.TabControl();
		this.TabPageAdd = new System.Windows.Forms.TabPage();
		this.GrpDetail = new System.Windows.Forms.GroupBox();
		this.txtTotalQty = new System.Windows.Forms.TextBox();
		this.lblTotalQty = new System.Windows.Forms.Label();
		this.txtUnitQty = new System.Windows.Forms.TextBox();
		this.lblUnitQty = new System.Windows.Forms.Label();
		this.txtPackQty = new System.Windows.Forms.TextBox();
		this.lblPackQty = new System.Windows.Forms.Label();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.lblProductName = new System.Windows.Forms.Label();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.lblCode = new System.Windows.Forms.Label();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.TabBatch.SuspendLayout();
		this.TabPageAdd.SuspendLayout();
		this.GrpDetail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabBatch.Controls.Add(this.TabPageAdd);
		System.Windows.Forms.TabControl tabBatch = this.TabBatch;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		tabBatch.Location = location;
		this.TabBatch.Name = "TabBatch";
		this.TabBatch.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBatch2 = this.TabBatch;
		System.Drawing.Size size = new System.Drawing.Size(745, 440);
		tabBatch2.Size = size;
		this.TabBatch.TabIndex = 11;
		this.TabPageAdd.Controls.Add(this.GrpDetail);
		this.TabPageAdd.Controls.Add(this.UiCtrlGridBar1);
		this.TabPageAdd.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.TabPage tabPageAdd = this.TabPageAdd;
		location = new System.Drawing.Point(4, 22);
		tabPageAdd.Location = location;
		this.TabPageAdd.Name = "TabPageAdd";
		System.Windows.Forms.TabPage tabPageAdd2 = this.TabPageAdd;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPageAdd2.Padding = padding;
		System.Windows.Forms.TabPage tabPageAdd3 = this.TabPageAdd;
		size = new System.Drawing.Size(737, 414);
		tabPageAdd3.Size = size;
		this.TabPageAdd.TabIndex = 0;
		this.TabPageAdd.Text = "Add Extra Batches";
		this.TabPageAdd.UseVisualStyleBackColor = true;
		this.GrpDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrpDetail.Controls.Add(this.txtTotalQty);
		this.GrpDetail.Controls.Add(this.lblTotalQty);
		this.GrpDetail.Controls.Add(this.txtUnitQty);
		this.GrpDetail.Controls.Add(this.lblUnitQty);
		this.GrpDetail.Controls.Add(this.txtPackQty);
		this.GrpDetail.Controls.Add(this.lblPackQty);
		this.GrpDetail.Controls.Add(this.txtProductName);
		this.GrpDetail.Controls.Add(this.lblProductName);
		this.GrpDetail.Controls.Add(this.txtProductCode);
		this.GrpDetail.Controls.Add(this.lblCode);
		this.GrpDetail.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox grpDetail = this.GrpDetail;
		location = new System.Drawing.Point(5, 6);
		grpDetail.Location = location;
		this.GrpDetail.Name = "GrpDetail";
		System.Windows.Forms.GroupBox grpDetail2 = this.GrpDetail;
		size = new System.Drawing.Size(727, 77);
		grpDetail2.Size = size;
		this.GrpDetail.TabIndex = 2;
		this.GrpDetail.TabStop = false;
		this.txtTotalQty.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtTotalQty;
		location = new System.Drawing.Point(546, 14);
		textBox.Location = location;
		this.txtTotalQty.Name = "txtTotalQty";
		System.Windows.Forms.TextBox textBox2 = this.txtTotalQty;
		size = new System.Drawing.Size(64, 20);
		textBox2.Size = size;
		this.txtTotalQty.TabIndex = 9;
		this.lblTotalQty.AutoSize = true;
		System.Windows.Forms.Label label = this.lblTotalQty;
		location = new System.Drawing.Point(469, 21);
		label.Location = location;
		this.lblTotalQty.Name = "lblTotalQty";
		System.Windows.Forms.Label label2 = this.lblTotalQty;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.lblTotalQty.TabIndex = 8;
		this.lblTotalQty.Text = "Total Qty";
		this.txtUnitQty.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtUnitQty;
		location = new System.Drawing.Point(386, 44);
		textBox3.Location = location;
		this.txtUnitQty.Name = "txtUnitQty";
		System.Windows.Forms.TextBox textBox4 = this.txtUnitQty;
		size = new System.Drawing.Size(64, 20);
		textBox4.Size = size;
		this.txtUnitQty.TabIndex = 7;
		this.lblUnitQty.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblUnitQty;
		location = new System.Drawing.Point(304, 51);
		label3.Location = location;
		this.lblUnitQty.Name = "lblUnitQty";
		System.Windows.Forms.Label label4 = this.lblUnitQty;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.lblUnitQty.TabIndex = 6;
		this.lblUnitQty.Text = "Unit Qty";
		this.txtPackQty.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtPackQty;
		location = new System.Drawing.Point(386, 14);
		textBox5.Location = location;
		this.txtPackQty.Name = "txtPackQty";
		System.Windows.Forms.TextBox textBox6 = this.txtPackQty;
		size = new System.Drawing.Size(64, 20);
		textBox6.Size = size;
		this.txtPackQty.TabIndex = 5;
		this.lblPackQty.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblPackQty;
		location = new System.Drawing.Point(304, 21);
		label5.Location = location;
		this.lblPackQty.Name = "lblPackQty";
		System.Windows.Forms.Label label6 = this.lblPackQty;
		size = new System.Drawing.Size(51, 13);
		label6.Size = size;
		this.lblPackQty.TabIndex = 4;
		this.lblPackQty.Text = "Pack Qty";
		this.txtProductName.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtProductName;
		location = new System.Drawing.Point(107, 44);
		textBox7.Location = location;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox8 = this.txtProductName;
		size = new System.Drawing.Size(187, 20);
		textBox8.Size = size;
		this.txtProductName.TabIndex = 3;
		this.lblProductName.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblProductName;
		location = new System.Drawing.Point(9, 51);
		label7.Location = location;
		this.lblProductName.Name = "lblProductName";
		System.Windows.Forms.Label label8 = this.lblProductName;
		size = new System.Drawing.Size(75, 13);
		label8.Size = size;
		this.lblProductName.TabIndex = 2;
		this.lblProductName.Text = "Product Name";
		this.txtProductCode.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtProductCode;
		location = new System.Drawing.Point(107, 14);
		textBox9.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		System.Windows.Forms.TextBox textBox10 = this.txtProductCode;
		size = new System.Drawing.Size(187, 20);
		textBox10.Size = size;
		this.txtProductCode.TabIndex = 1;
		this.lblCode.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblCode;
		location = new System.Drawing.Point(9, 21);
		label9.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label10 = this.lblCode;
		size = new System.Drawing.Size(72, 13);
		label10.Size = size;
		this.lblCode.TabIndex = 0;
		this.lblCode.Text = "Product Code";
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 88);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(736, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.AutoEdit = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 113);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(727, 295);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 446);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(741, 60);
		panel3.Size = size;
		this.Panel1.TabIndex = 10;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(681, 4);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(358, 4);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(741, 506);
		this.ClientSize = size;
		this.Controls.Add(this.TabBatch);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(757, 545);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(757, 545);
		this.MinimumSize = size;
		this.Name = "frmAddBatchDetail";
		this.ShowInTaskbar = false;
		this.Text = "Add Extra Batches";
		this.TabBatch.ResumeLayout(false);
		this.TabPageAdd.ResumeLayout(false);
		this.GrpDetail.ResumeLayout(false);
		this.GrpDetail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[7].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[7].Selectable = true;
			grdAllRecords.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[6].ButtonText = "Add";
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].Selectable = true;
			grdAllRecords.RootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[2].Selectable = true;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.CalendarCombo;
			grdAllRecords.RootTable.Columns[2].FormatString = "dd/MM/yyyy";
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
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
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				if (dtBatchDetails != null)
				{
					DataRow[] array = dtBatchDetails.Select("ProductItemId = " + Conversions.ToString(ProductItemID) + "");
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
					dtBatchDetails.AcceptChanges();
				}
				else
				{
					dtBatchDetails = dataTable.Clone();
				}
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow dataRow2 = dtBatchDetails.NewRow();
					if (Operators.ConditionalCompareObjectNotEqual(row[5], 0, TextCompare: false))
					{
						dataRow2[0] = ProductItemID;
						dataRow2[1] = row[1].ToString();
						dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
						dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
						dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
						dataRow2[5] = RuntimeHelpers.GetObjectValue(row[5]);
						dtBatchDetails.Rows.Add(dataRow2);
					}
				}
				BatchNo = Conversions.ToString(dataTable.Rows[0][1]);
				ExpiryDate = Conversions.ToDate(dataTable.Rows[0][2]);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("ProductItemID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("Batch No", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("Expiry Date", typeof(DateTime));
			dataTable.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Pack Qty", typeof(double));
			dataTable.Columns.Add(column4);
			DataColumn column5 = new DataColumn("Unit Qty", typeof(double));
			dataTable.Columns.Add(column5);
			DataColumn column6 = new DataColumn("Total Unit Qty", typeof(double));
			dataTable.Columns.Add(column6);
			DataColumn column7 = new DataColumn("Add", typeof(string));
			dataTable.Columns.Add(column7);
			DataColumn column8 = new DataColumn("Delete", typeof(string));
			dataTable.Columns.Add(column8);
			if (Mode == 1)
			{
				if (dtBatchDetails == null)
				{
					string empty = string.Empty;
					empty = " Select ProductItemID, BatchNo [Batch No], ExpiryDate [Expiry Date], Floor((Quantity / case when isnull(ConversionFactor,0) = 0 then 1 else ConversionFactor end)) as [Pack Qty]  , (Quantity % case when isnull(ConversionFactor,0) = 0 then 1 else ConversionFactor end) as [Unit Qty],  Quantity as [Total Unit Qty], 'Add' as [Add], 'Delete' as [Delete]  from tblBatchDetail where TransactionType='" + global::Utility.Utility.EnumBatchType.GRN.ToString() + "' AND TransactionRefNo='" + Conversions.ToString(RefNO) + "' AND ShopID=" + Conversions.ToString(ShopID) + " ";
					dtBatchDetails = new DALReports().GetDataTable(empty);
				}
				DataRow[] array = dtBatchDetails.Select("ProductItemId =" + Conversions.ToString(ProductItemID) + "");
				if (array.Length > 0)
				{
					grdAllRecords.DataSource = array.CopyToDataTable();
				}
				else
				{
					if (ProductItemID != 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["ProductItemID"] = ProductItemID;
						dataRow["Batch No"] = BatchNo.ToString();
						if (DateTime.Compare(ExpiryDate, DateTime.MinValue) != 0)
						{
							dataRow["Expiry Date"] = ExpiryDate;
						}
						dataRow["Pack Qty"] = Convert.ToDecimal(Conversion.Val(txtPackQty.Text + ""));
						dataRow["Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtUnitQty.Text + ""));
						dataRow["Total Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtTotalQty.Text + ""));
						dataRow["Add"] = "Add";
						dataRow["Delete"] = "Delete";
						dataTable.Rows.Add(dataRow);
					}
					grdAllRecords.DataSource = dataTable;
				}
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				return;
			}
			int num = 0;
			if (dtBatchDetails != null)
			{
				num = dtBatchDetails.Rows.Count;
			}
			if (num == 0)
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["ProductItemID"] = ProductItemID;
				dataRow2["Batch No"] = BatchNo.ToString();
				if (DateTime.Compare(ExpiryDate, DateTime.MinValue) != 0)
				{
					dataRow2["Expiry Date"] = ExpiryDate;
				}
				dataRow2["Pack Qty"] = Convert.ToDecimal(Conversion.Val(txtPackQty.Text + ""));
				dataRow2["Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtUnitQty.Text + ""));
				dataRow2["Total Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtTotalQty.Text + ""));
				dataRow2["Add"] = "Add";
				dataRow2["Delete"] = "Delete";
				dataTable.Rows.Add(dataRow2);
				grdAllRecords.DataSource = dataTable;
			}
			else if (dtBatchDetails != null)
			{
				DataRow[] array2 = dtBatchDetails.Select("ProductItemId =" + Conversions.ToString(ProductItemID) + "");
				if (array2.Length > 0)
				{
					grdAllRecords.DataSource = array2.CopyToDataTable();
				}
				else
				{
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3["ProductItemID"] = ProductItemID;
					dataRow3["Batch No"] = BatchNo.ToString();
					if (DateTime.Compare(ExpiryDate, DateTime.MinValue) != 0)
					{
						dataRow3["Expiry Date"] = ExpiryDate;
					}
					dataRow3["Pack Qty"] = Convert.ToDecimal(Conversion.Val(txtPackQty.Text + ""));
					dataRow3["Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtUnitQty.Text + ""));
					dataRow3["Total Unit Qty"] = Convert.ToDecimal(Conversion.Val(txtTotalQty.Text + ""));
					dataRow3["Add"] = "Add";
					dataRow3["Delete"] = "Delete";
					dataTable.Rows.Add(dataRow3);
					grdAllRecords.DataSource = dataTable;
				}
			}
			grdAllRecords.RetrieveStructure();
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
		checked
		{
			bool result = default(bool);
			try
			{
				decimal d = Conversions.ToDecimal(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[5], AggregateFunction.Sum));
				if (decimal.Compare(TotalUnitQty, 0m) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateZeroGRNQty"));
					result = false;
					return result;
				}
				if (decimal.Compare(d, TotalUnitQty) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateGRNQtyMismatch"));
					result = false;
					return result;
				}
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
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
					if (dataTable.Rows[num2].RowState != DataRowState.Deleted)
					{
						if (Operators.CompareString(dataTable.Rows[num2][1].ToString(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdBatchNoReq"));
							grdAllRecords.MoveLast();
							grdAllRecords.Focus();
							grdAllRecords.Col = 1;
							result = false;
							return result;
						}
						if (Operators.CompareString(dataTable.Rows[num2][2].ToString(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdExpryDateReq"));
							grdAllRecords.MoveLast();
							grdAllRecords.Focus();
							grdAllRecords.Col = 2;
							result = false;
							return result;
						}
						int num5 = dataTable.Select("[Batch No]='" + dataTable.Rows[num2][1].ToString().Replace("'", "''") + "'").Length;
						if (num5 > 1)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateDuplicateBatchNo"));
							result = false;
							return result;
						}
					}
					num2++;
				}
				result = true;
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
			ProductCode = string.Empty;
			ProductName = string.Empty;
			ExpiryDate = DateTime.MinValue;
			BatchNo = string.Empty;
			ConvFactor = 0.0;
			TotalUnitQty = 0m;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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

	private void frmAddBatchDetail_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtProductCode.Text = ProductCode;
			txtProductName.Text = ProductName;
			txtTotalQty.Text = Strings.Format(TotalUnitQty, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			txtUnitQty.Text = Strings.Format(Convert.ToDouble(TotalUnitQty) % ConvFactor, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			txtPackQty.Text = Conversions.ToString(Math.Floor(Convert.ToDouble(TotalUnitQty) / ConvFactor));
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.SetValue(5, Operators.AddObject(Operators.MultiplyObject(grdAllRecords.GetValue(3), ConvFactor), grdAllRecords.GetValue(4)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 6)
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = ProductItemID;
				dataRow[3] = 0;
				dataRow[4] = 0;
				dataRow[5] = 0;
				dataRow[6] = "Add";
				dataRow[7] = "Delete";
				dataTable.Rows.Add(dataRow);
				grdAllRecords.DataSource = dataTable;
				ApplyGridSettings();
			}
			else if (e.Column.Index == 7)
			{
				grdAllRecords.AllowDelete = InheritableBoolean.True;
				grdAllRecords.Delete();
				grdAllRecords.Update();
				grdAllRecords.Refetch();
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (((e.Column.Index == 3) | (e.Column.Index == 4)) && !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				FillModel();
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

	private void frmAddBatchDetail_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.Escape)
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
