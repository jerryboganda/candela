using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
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
public class frmDiscountPopup : Form
{
	private enum EnumProductSearch
	{
		SINGLEPRODUCT,
		MULTIPLEPRODUCT
	}

	private enum EnumDiscountValue : short
	{
		Flat_Price,
		Flat_Discount,
		Percentage,
		Qty_Disc_Percentage,
		Value_Discount,
		Unit_Discount,
		Qty_Disc_Value,
		Buy_X_Get_Y_Free
	}

	private enum EnumGridProductList
	{
		LineItem,
		Checked,
		ProductID,
		ProductNumber,
		ProductName,
		Discount,
		DiscountType,
		SelectProductItemID,
		size,
		Combination,
		ProductItemId,
		Action,
		DiscountProductID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpProdCtrlContainer")]
	private GroupBox _grpProdCtrlContainer;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("btnProductExecuteX")]
	private Button _btnProductExecuteX;

	[AccessedThroughProperty("txtQtyOfX")]
	private TextBox _txtQtyOfX;

	[AccessedThroughProperty("lblXQty")]
	private Label _lblXQty;

	[AccessedThroughProperty("grpProdCtrlContainerY")]
	private GroupBox _grpProdCtrlContainerY;

	[AccessedThroughProperty("txtIntDiscPerOnY")]
	private TextBox _txtIntDiscPerOnY;

	[AccessedThroughProperty("lblDiscPerOnY")]
	private Label _lblDiscPerOnY;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("tabDiscPopup")]
	private TabControl _tabDiscPopup;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TbPgDataViewY")]
	private TabPage _TbPgDataViewY;

	[AccessedThroughProperty("grdProductsY")]
	private GridEX _grdProductsY;

	[AccessedThroughProperty("tbpgXData")]
	private TabPage _tbpgXData;

	[AccessedThroughProperty("grdProductsX")]
	private GridEX _grdProductsX;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnProductYOK")]
	private Button _btnProductYOK;

	[AccessedThroughProperty("ctrlProductSelectionX")]
	private uiCtrlReportCriteria _ctrlProductSelectionX;

	[AccessedThroughProperty("ctrlProductSelectionY")]
	private uiCtrlReportCriteria _ctrlProductSelectionY;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnProductExecuteY")]
	private Button _btnProductExecuteY;

	[AccessedThroughProperty("chkSelectAllProdinGridY")]
	private CheckBox _chkSelectAllProdinGridY;

	[AccessedThroughProperty("chkSelectAllProdinGridX")]
	private CheckBox _chkSelectAllProdinGridX;

	private ReportTemplate objModelX;

	private ReportTemplate objModelY;

	private ReportTemplate objModelReportTemp;

	private int _intPKDiscountId;

	private bool _blnProductsRefershed;

	internal virtual GroupBox grpProdCtrlContainer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProdCtrlContainer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProdCtrlContainer = value;
		}
	}

	internal virtual Button btnProductCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductCancel_Click;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click -= value2;
			}
			_btnProductCancel = value;
			if (_btnProductCancel != null)
			{
				_btnProductCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnProductExecuteX
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductExecuteX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductExecute_Click;
			if (_btnProductExecuteX != null)
			{
				_btnProductExecuteX.Click -= value2;
			}
			_btnProductExecuteX = value;
			if (_btnProductExecuteX != null)
			{
				_btnProductExecuteX.Click += value2;
			}
		}
	}

	internal virtual TextBox txtQtyOfX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQtyOfX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtQtyOfX = value;
		}
	}

	internal virtual Label lblXQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblXQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblXQty = value;
		}
	}

	internal virtual GroupBox grpProdCtrlContainerY
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProdCtrlContainerY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProdCtrlContainerY = value;
		}
	}

	internal virtual TextBox txtIntDiscPerOnY
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntDiscPerOnY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIntDiscPerOnY = value;
		}
	}

	internal virtual Label lblDiscPerOnY
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscPerOnY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscPerOnY = value;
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

	internal virtual TabControl tabDiscPopup
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabDiscPopup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabDiscPopup = value;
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

	internal virtual TabPage TbPgDataViewY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPgDataViewY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPgDataViewY = value;
		}
	}

	internal virtual GridEX grdProductsY
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductsY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductsY = value;
		}
	}

	internal virtual TabPage tbpgXData
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpgXData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpgXData = value;
		}
	}

	internal virtual GridEX grdProductsX
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductsX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductsX = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual Button btnProductYOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductYOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductYOK_Click;
			if (_btnProductYOK != null)
			{
				_btnProductYOK.Click -= value2;
			}
			_btnProductYOK = value;
			if (_btnProductYOK != null)
			{
				_btnProductYOK.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelectionX
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelectionX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelectionX = value;
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelectionY
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelectionY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelectionY = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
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
			_grdAllRecords = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual Button btnProductExecuteY
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductExecuteY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnProductExecuteY != null)
			{
				_btnProductExecuteY.Click -= value2;
			}
			_btnProductExecuteY = value;
			if (_btnProductExecuteY != null)
			{
				_btnProductExecuteY.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkSelectAllProdinGridY
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllProdinGridY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllProdinGridY_CheckedChanged;
			if (_chkSelectAllProdinGridY != null)
			{
				_chkSelectAllProdinGridY.CheckedChanged -= value2;
			}
			_chkSelectAllProdinGridY = value;
			if (_chkSelectAllProdinGridY != null)
			{
				_chkSelectAllProdinGridY.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSelectAllProdinGridX
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllProdinGridX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllProdinGridX_CheckedChanged;
			if (_chkSelectAllProdinGridX != null)
			{
				_chkSelectAllProdinGridX.CheckedChanged -= value2;
			}
			_chkSelectAllProdinGridX = value;
			if (_chkSelectAllProdinGridX != null)
			{
				_chkSelectAllProdinGridX.CheckedChanged += value2;
			}
		}
	}

	public int intPKDiscountId
	{
		get
		{
			return _intPKDiscountId;
		}
		set
		{
			_intPKDiscountId = value;
		}
	}

	public bool blnProductsRefershed
	{
		get
		{
			return _blnProductsRefershed;
		}
		set
		{
			_blnProductsRefershed = value;
		}
	}

	public frmDiscountPopup()
	{
		base.Load += frmDiscountPopup_Load;
		base.FormClosing += frmDiscountPopup_FormClosing;
		__ENCAddToList(this);
		_intPKDiscountId = 0;
		_blnProductsRefershed = false;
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
		this.btnProductExecuteY = new System.Windows.Forms.Button();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.grpProdCtrlContainerY = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtIntDiscPerOnY = new System.Windows.Forms.TextBox();
		this.lblDiscPerOnY = new System.Windows.Forms.Label();
		this.btnProductExecuteX = new System.Windows.Forms.Button();
		this.grpProdCtrlContainer = new System.Windows.Forms.GroupBox();
		this.txtQtyOfX = new System.Windows.Forms.TextBox();
		this.lblXQty = new System.Windows.Forms.Label();
		this.tabDiscPopup = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TbPgDataViewY = new System.Windows.Forms.TabPage();
		this.chkSelectAllProdinGridY = new System.Windows.Forms.CheckBox();
		this.btnProductYOK = new System.Windows.Forms.Button();
		this.grdProductsY = new Janus.Windows.GridEX.GridEX();
		this.tbpgXData = new System.Windows.Forms.TabPage();
		this.chkSelectAllProdinGridX = new System.Windows.Forms.CheckBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.grdProductsX = new Janus.Windows.GridEX.GridEX();
		this.ctrlProductSelectionX = new Candela.uiCtrlReportCriteria();
		this.ctrlProductSelectionY = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grpProdCtrlContainerY.SuspendLayout();
		this.grpProdCtrlContainer.SuspendLayout();
		this.tabDiscPopup.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TbPgDataViewY.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsY).BeginInit();
		this.tbpgXData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnProductExecuteY;
		System.Drawing.Point location = new System.Drawing.Point(622, 327);
		button.Location = location;
		this.btnProductExecuteY.Name = "btnProductExecuteY";
		System.Windows.Forms.Button button2 = this.btnProductExecuteY;
		System.Drawing.Size size = new System.Drawing.Size(90, 24);
		button2.Size = size;
		this.btnProductExecuteY.TabIndex = 2;
		this.btnProductExecuteY.Tag = "";
		this.btnProductExecuteY.Text = "Execute Y";
		this.btnProductExecuteY.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnProductCancel;
		location = new System.Drawing.Point(718, 327);
		button3.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button4 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 24);
		button4.Size = size;
		this.btnProductCancel.TabIndex = 3;
		this.btnProductCancel.Tag = "";
		this.btnProductCancel.Text = "Close";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		this.grpProdCtrlContainerY.Controls.Add(this.btnProductCancel);
		this.grpProdCtrlContainerY.Controls.Add(this.btnProductExecuteY);
		this.grpProdCtrlContainerY.Controls.Add(this.Label2);
		this.grpProdCtrlContainerY.Controls.Add(this.txtIntDiscPerOnY);
		this.grpProdCtrlContainerY.Controls.Add(this.lblDiscPerOnY);
		this.grpProdCtrlContainerY.Controls.Add(this.btnProductExecuteX);
		this.grpProdCtrlContainerY.Controls.Add(this.ctrlProductSelectionY);
		System.Windows.Forms.GroupBox groupBox = this.grpProdCtrlContainerY;
		location = new System.Drawing.Point(7, 327);
		groupBox.Location = location;
		this.grpProdCtrlContainerY.Name = "grpProdCtrlContainerY";
		System.Windows.Forms.GroupBox groupBox2 = this.grpProdCtrlContainerY;
		size = new System.Drawing.Size(805, 366);
		groupBox2.Size = size;
		this.grpProdCtrlContainerY.TabIndex = 39;
		this.grpProdCtrlContainerY.TabStop = false;
		this.grpProdCtrlContainerY.Text = "Discount Configuration for Y Category";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(642, 22);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(117, 13);
		label2.Size = size;
		this.Label2.TabIndex = 36;
		this.Label2.Text = "(100 % for free product)";
		System.Windows.Forms.TextBox textBox = this.txtIntDiscPerOnY;
		location = new System.Drawing.Point(555, 19);
		textBox.Location = location;
		this.txtIntDiscPerOnY.Name = "txtIntDiscPerOnY";
		System.Windows.Forms.TextBox textBox2 = this.txtIntDiscPerOnY;
		size = new System.Drawing.Size(84, 20);
		textBox2.Size = size;
		this.txtIntDiscPerOnY.TabIndex = 35;
		this.txtIntDiscPerOnY.Text = "100";
		this.lblDiscPerOnY.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDiscPerOnY;
		location = new System.Drawing.Point(454, 23);
		label3.Location = location;
		this.lblDiscPerOnY.Name = "lblDiscPerOnY";
		System.Windows.Forms.Label label4 = this.lblDiscPerOnY;
		size = new System.Drawing.Size(99, 13);
		label4.Size = size;
		this.lblDiscPerOnY.TabIndex = 34;
		this.lblDiscPerOnY.Text = "Discount on Y in %:";
		System.Windows.Forms.Button button5 = this.btnProductExecuteX;
		location = new System.Drawing.Point(517, 327);
		button5.Location = location;
		this.btnProductExecuteX.Name = "btnProductExecuteX";
		System.Windows.Forms.Button button6 = this.btnProductExecuteX;
		size = new System.Drawing.Size(90, 24);
		button6.Size = size;
		this.btnProductExecuteX.TabIndex = 1;
		this.btnProductExecuteX.Tag = "";
		this.btnProductExecuteX.Text = "Execute X";
		this.btnProductExecuteX.UseVisualStyleBackColor = true;
		this.grpProdCtrlContainer.Controls.Add(this.txtQtyOfX);
		this.grpProdCtrlContainer.Controls.Add(this.lblXQty);
		this.grpProdCtrlContainer.Controls.Add(this.ctrlProductSelectionX);
		System.Windows.Forms.GroupBox groupBox3 = this.grpProdCtrlContainer;
		location = new System.Drawing.Point(6, 1);
		groupBox3.Location = location;
		this.grpProdCtrlContainer.Name = "grpProdCtrlContainer";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProdCtrlContainer;
		size = new System.Drawing.Size(807, 324);
		groupBox4.Size = size;
		this.grpProdCtrlContainer.TabIndex = 0;
		this.grpProdCtrlContainer.TabStop = false;
		this.grpProdCtrlContainer.Text = "Discount Configuration for X Category";
		System.Windows.Forms.TextBox textBox3 = this.txtQtyOfX;
		location = new System.Drawing.Point(675, 18);
		textBox3.Location = location;
		this.txtQtyOfX.Name = "txtQtyOfX";
		System.Windows.Forms.TextBox textBox4 = this.txtQtyOfX;
		size = new System.Drawing.Size(84, 20);
		textBox4.Size = size;
		this.txtQtyOfX.TabIndex = 35;
		this.lblXQty.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblXQty;
		location = new System.Drawing.Point(600, 21);
		label5.Location = location;
		this.lblXQty.Name = "lblXQty";
		System.Windows.Forms.Label label6 = this.lblXQty;
		size = new System.Drawing.Size(71, 13);
		label6.Size = size;
		this.lblXQty.TabIndex = 34;
		this.lblXQty.Text = "Quantity of X:";
		this.tabDiscPopup.Controls.Add(this.TabPage1);
		this.tabDiscPopup.Controls.Add(this.TbPgDataViewY);
		this.tabDiscPopup.Controls.Add(this.tbpgXData);
		System.Windows.Forms.TabControl tabControl = this.tabDiscPopup;
		location = new System.Drawing.Point(3, -1);
		tabControl.Location = location;
		this.tabDiscPopup.Name = "tabDiscPopup";
		this.tabDiscPopup.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabDiscPopup;
		size = new System.Drawing.Size(827, 715);
		tabControl2.Size = size;
		this.tabDiscPopup.TabIndex = 0;
		this.TabPage1.Controls.Add(this.grpProdCtrlContainer);
		this.TabPage1.Controls.Add(this.grpProdCtrlContainerY);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(819, 689);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TbPgDataViewY.Controls.Add(this.chkSelectAllProdinGridY);
		this.TbPgDataViewY.Controls.Add(this.btnProductYOK);
		this.TbPgDataViewY.Controls.Add(this.grdProductsY);
		this.TbPgDataViewY.Controls.Add(this.UiCtrlGridBar4);
		System.Windows.Forms.TabPage tbPgDataViewY = this.TbPgDataViewY;
		location = new System.Drawing.Point(4, 22);
		tbPgDataViewY.Location = location;
		this.TbPgDataViewY.Name = "TbPgDataViewY";
		System.Windows.Forms.TabPage tbPgDataViewY2 = this.TbPgDataViewY;
		padding = new System.Windows.Forms.Padding(3);
		tbPgDataViewY2.Padding = padding;
		System.Windows.Forms.TabPage tbPgDataViewY3 = this.TbPgDataViewY;
		size = new System.Drawing.Size(819, 689);
		tbPgDataViewY3.Size = size;
		this.TbPgDataViewY.TabIndex = 1;
		this.TbPgDataViewY.Text = "Products of Y Criteria";
		this.TbPgDataViewY.UseVisualStyleBackColor = true;
		this.chkSelectAllProdinGridY.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAllProdinGridY;
		location = new System.Drawing.Point(144, 46);
		checkBox.Location = location;
		this.chkSelectAllProdinGridY.Name = "chkSelectAllProdinGridY";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAllProdinGridY;
		size = new System.Drawing.Size(37, 17);
		checkBox2.Size = size;
		this.chkSelectAllProdinGridY.TabIndex = 40;
		this.chkSelectAllProdinGridY.Text = "All";
		this.chkSelectAllProdinGridY.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnProductYOK;
		location = new System.Drawing.Point(723, 644);
		button7.Location = location;
		this.btnProductYOK.Name = "btnProductYOK";
		System.Windows.Forms.Button button8 = this.btnProductYOK;
		size = new System.Drawing.Size(78, 24);
		button8.Size = size;
		this.btnProductYOK.TabIndex = 36;
		this.btnProductYOK.Tag = "";
		this.btnProductYOK.Text = "Close";
		this.btnProductYOK.UseVisualStyleBackColor = true;
		this.grdProductsY.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductsY.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductsY.EmptyRows = true;
		this.grdProductsY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductsY.GroupByBoxVisible = false;
		this.grdProductsY.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductsY;
		location = new System.Drawing.Point(6, 70);
		gridEX.Location = location;
		this.grdProductsY.Name = "grdProductsY";
		this.grdProductsY.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductsY;
		size = new System.Drawing.Size(795, 569);
		gridEX2.Size = size;
		this.grdProductsY.TabIndex = 29;
		this.grdProductsY.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductsY.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.tbpgXData.Controls.Add(this.chkSelectAllProdinGridX);
		this.tbpgXData.Controls.Add(this.Button1);
		this.tbpgXData.Controls.Add(this.grdProductsX);
		this.tbpgXData.Controls.Add(this.UiCtrlGridBar3);
		System.Windows.Forms.TabPage tabPage4 = this.tbpgXData;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tbpgXData.Name = "tbpgXData";
		System.Windows.Forms.TabPage tabPage5 = this.tbpgXData;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tbpgXData;
		size = new System.Drawing.Size(819, 689);
		tabPage6.Size = size;
		this.tbpgXData.TabIndex = 2;
		this.tbpgXData.Text = "Products of X Criteria";
		this.tbpgXData.UseVisualStyleBackColor = true;
		this.chkSelectAllProdinGridX.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkSelectAllProdinGridX;
		location = new System.Drawing.Point(148, 50);
		checkBox3.Location = location;
		this.chkSelectAllProdinGridX.Name = "chkSelectAllProdinGridX";
		System.Windows.Forms.CheckBox checkBox4 = this.chkSelectAllProdinGridX;
		size = new System.Drawing.Size(37, 17);
		checkBox4.Size = size;
		this.chkSelectAllProdinGridX.TabIndex = 41;
		this.chkSelectAllProdinGridX.Text = "All";
		this.chkSelectAllProdinGridX.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.Button1;
		location = new System.Drawing.Point(724, 642);
		button9.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button10 = this.Button1;
		size = new System.Drawing.Size(78, 24);
		button10.Size = size;
		this.Button1.TabIndex = 37;
		this.Button1.Tag = "";
		this.Button1.Text = "Close";
		this.Button1.UseVisualStyleBackColor = true;
		this.grdProductsX.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductsX.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductsX.EmptyRows = true;
		this.grdProductsX.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductsX.GroupByBoxVisible = false;
		this.grdProductsX.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdProductsX;
		location = new System.Drawing.Point(5, 69);
		gridEX3.Location = location;
		this.grdProductsX.Name = "grdProductsX";
		this.grdProductsX.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdProductsX;
		size = new System.Drawing.Size(797, 566);
		gridEX4.Size = size;
		this.grdProductsX.TabIndex = 30;
		this.grdProductsX.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductsX.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.ctrlProductSelectionX.BackColor = System.Drawing.SystemColors.Control;
		this.ctrlProductSelectionX.EnableSizeAndColor = true;
		this.ctrlProductSelectionX.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelectionX;
		location = new System.Drawing.Point(4, 14);
		obj.Location = location;
		this.ctrlProductSelectionX.Name = "ctrlProductSelectionX";
		this.ctrlProductSelectionX.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelectionX;
		size = new System.Drawing.Size(798, 304);
		obj2.Size = size;
		this.ctrlProductSelectionX.TabIndex = 0;
		this.ctrlProductSelectionX.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.ctrlProductSelectionY.BackColor = System.Drawing.SystemColors.Control;
		this.ctrlProductSelectionY.EnableSizeAndColor = true;
		this.ctrlProductSelectionY.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelectionY;
		location = new System.Drawing.Point(5, 14);
		obj3.Location = location;
		this.ctrlProductSelectionY.Name = "ctrlProductSelectionY";
		this.ctrlProductSelectionY.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelectionY;
		size = new System.Drawing.Size(794, 307);
		obj4.Size = size;
		this.ctrlProductSelectionY.TabIndex = 0;
		this.ctrlProductSelectionY.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(7, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdProductsY;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(794, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar4.TabIndex = 6;
		this.UiCtrlGridBar4.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdProductsX;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(797, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.Color.AliceBlue;
		size = new System.Drawing.Size(831, 711);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.tabDiscPopup);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDiscountPopup";
		this.ShowInTaskbar = false;
		this.Text = "Buy X Get Y Free";
		this.grpProdCtrlContainerY.ResumeLayout(false);
		this.grpProdCtrlContainerY.PerformLayout();
		this.grpProdCtrlContainer.ResumeLayout(false);
		this.grpProdCtrlContainer.PerformLayout();
		this.tabDiscPopup.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TbPgDataViewY.ResumeLayout(false);
		this.TbPgDataViewY.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsY).EndInit();
		this.tbpgXData.ResumeLayout(false);
		this.tbpgXData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).EndInit();
		this.ResumeLayout(false);
	}

	private void frmDiscountPopup_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (grdProductsX.DataSource != null)
			{
				MyProject.Forms.frmDiscounts.DtProductsX = (DataTable)grdProductsX.DataSource;
			}
			if (grdProductsY.DataSource != null)
			{
				MyProject.Forms.frmDiscounts.DtProductsY = (DataTable)grdProductsY.DataSource;
			}
			if (MyProject.Forms.frmDiscounts.DtProductsX != null && MyProject.Forms.frmDiscounts.DtProductsX.Rows.Count == 0)
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingXProdClosing"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					e.Cancel = true;
				}
			}
			else if (MyProject.Forms.frmDiscounts.DtProductsY != null && MyProject.Forms.frmDiscounts.DtProductsY.Rows.Count == 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgXYMissingYProdClosing"), MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				e.Cancel = true;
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

	private void frmDiscountPopup_Load(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Please wait loading....", this);
			ctrlProductSelectionX.ConfigureControl();
			ctrlProductSelectionY.ConfigureControl();
			ctrlProductSelectionX.lblProductRange.Visible = false;
			ctrlProductSelectionX.txtProductTo.Visible = false;
			ctrlProductSelectionX.txtProductFrom.Visible = false;
			ctrlProductSelectionX.lblSeparator.Visible = false;
			ctrlProductSelectionY.lblProductRange.Visible = false;
			ctrlProductSelectionY.txtProductTo.Visible = false;
			ctrlProductSelectionY.txtProductFrom.Visible = false;
			ctrlProductSelectionY.lblSeparator.Visible = false;
			ctrlProductSelectionX.BackColor = grpProdCtrlContainer.BackColor;
			ctrlProductSelectionY.BackColor = grpProdCtrlContainerY.BackColor;
			Top = 2;
			Left = 280;
			LoadTemplateX();
			LoadTemplateY();
			PoulateProducts();
			txtQtyOfX.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnProductCancel_Click(object sender, EventArgs e)
	{
		if (Conversions.ToBoolean(ValidateItems()))
		{
			Close();
		}
	}

	private void btnProductExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtQtyOfX.Text.Trim().Length == 0)
			{
				MessageBox.Show("Please enter Quantity of X");
				return;
			}
			if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
			{
				MessageBox.Show("Please select valid products for X Category");
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingSelectedProd"), this);
			Application.DoEvents();
			if (grdProductsX.RecordCount > 0)
			{
				AppendProductXListToGrid(EnumProductSearch.MULTIPLEPRODUCT);
			}
			else
			{
				GetProductXList(EnumProductSearch.MULTIPLEPRODUCT);
			}
			Application.DoEvents();
			blnProductsRefershed = true;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void btnProductYOK_Click(object sender, EventArgs e)
	{
		if (Conversions.ToBoolean(ValidateItems()))
		{
			Close();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (Conversions.ToBoolean(ValidateItems()))
		{
			Close();
		}
	}

	public Hashtable ManageTemplate(Control FormName, Hashtable HT)
	{
		try
		{
			foreach (Control control in FormName.Controls)
			{
				if (control is uiCtrlReportCriteria || control is uiCtrlReportTemplate || control is uiCtrlGridBar || 1 == 0)
				{
					continue;
				}
				if (control.HasChildren)
				{
					ManageTemplate(control, HT);
				}
				if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					if (!HT.Contains(radioButton.Name))
					{
						HT.Add(radioButton.Name, radioButton.Checked);
					}
				}
				if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					if (!HT.ContainsKey(checkBox.Name))
					{
						HT.Add(checkBox.Name, checkBox.Checked);
					}
				}
				if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					if (!HT.Contains(comboBox.Name))
					{
						HT.Add(control.Name, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.AccessibleDescription, "Text", TextCompare: false) == 0, comboBox.Text, RuntimeHelpers.GetObjectValue(comboBox.SelectedValue))));
					}
				}
				if (((control is TextBox) | (control is MaskedTextBox)) && !HT.Contains(control.Name))
				{
					HT.Add(control.Name, control.Text.Trim());
				}
				if (control is uiListControl)
				{
					uiListControl uiListControl2 = (uiListControl)control;
					if (!HT.Contains(uiListControl2.Name))
					{
						HT.Add(control.Name, uiListControl2.SelectedIDs);
					}
				}
				if (control is uiCtrlProductCode)
				{
					uiCtrlProductCode uiCtrlProductCode2 = (uiCtrlProductCode)control;
					if (!HT.ContainsKey(uiCtrlProductCode2.Name))
					{
						HT.Add(control.Name, uiCtrlProductCode2.ProductCode);
					}
				}
				if (control is uiCtrlCustomerCode)
				{
					uiCtrlCustomerCode uiCtrlCustomerCode2 = (uiCtrlCustomerCode)control;
					if (!HT.ContainsKey(uiCtrlCustomerCode2.Name))
					{
						HT.Add(control.Name, uiCtrlCustomerCode2.txtCustomerCode.Text);
					}
				}
				if (control is uiCtrlInvoiceCode)
				{
					uiCtrlInvoiceCode uiCtrlInvoiceCode2 = (uiCtrlInvoiceCode)control;
					if (!HT.ContainsKey(uiCtrlInvoiceCode2.Name))
					{
						HT.Add(control.Name, uiCtrlInvoiceCode2.txtInvoiceCode.Text);
					}
				}
				if (control is uiCtrlEmployeeCode)
				{
					uiCtrlEmployeeCode uiCtrlEmployeeCode2 = (uiCtrlEmployeeCode)control;
					if (!HT.ContainsKey(uiCtrlEmployeeCode2.Name))
					{
						HT.Add(control.Name, uiCtrlEmployeeCode2.txtEmployeeCode.Text);
					}
				}
				if (control is uiCtrlGLAccount)
				{
					uiCtrlGLAccount uiCtrlGLAccount2 = (uiCtrlGLAccount)control;
					if (!HT.ContainsKey(uiCtrlGLAccount2.Name))
					{
						HT.Add(control.Name, uiCtrlGLAccount2.txtACCode.Text);
					}
				}
				if (control is DateTimePicker)
				{
					DateTimePicker dateTimePicker = (DateTimePicker)control;
					if (!HT.Contains(dateTimePicker.Name))
					{
						HT.Add(dateTimePicker.Name, dateTimePicker.Value);
					}
				}
				if (control is ListBox)
				{
					ListBox listBox = (ListBox)control;
					if (!HT.Contains(listBox.Name))
					{
						HT.Add(listBox.Name, GetSelectedIDs(listBox));
					}
				}
			}
			return HT;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void AppendProductXListToGrid(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string empty = string.Empty;
		checked
		{
			try
			{
				string text = default(string);
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					text = " Where " + WhereClause;
					text += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					text = " Where " + ctrlProductSelectionX.WhereString;
					text += " AND tblDefProducts.status = 1";
					break;
				}
				string discType = Conversions.ToString(8);
				long discValue = (long)Math.Round(Conversion.Val(txtIntDiscPerOnY.Text));
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProductsX.DataSource;
				DataTable productListToAppend = new DiscountDAL().GetProductListToAppend(intPKDiscountId, discType, discValue, text);
				int num = productListToAppend.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(productListToAppend.Rows[num2]["Product Item Id"].ToString());
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["Line Item"] = productListToAppend.Rows[num2]["Line Item"].ToString();
						dataRow["SelectMe"] = true;
						dataRow["Product ID"] = productListToAppend.Rows[num2]["Product ID"].ToString();
						dataRow["Product Number"] = productListToAppend.Rows[num2]["Product Number"].ToString();
						dataRow["Product Name"] = productListToAppend.Rows[num2]["Product Name"].ToString();
						dataRow["Discount"] = Conversion.Val(txtIntDiscPerOnY.Text);
						dataRow["Discount Type"] = 8;
						dataRow["Select Product ItemID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Select Product ItemID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Select Product ItemID"])), 0, productListToAppend.Rows[num2]["Select Product ItemID"].ToString()));
						dataRow["size"] = productListToAppend.Rows[num2]["size"].ToString();
						dataRow["Combination"] = productListToAppend.Rows[num2]["Combination"].ToString();
						dataRow["Product Item Id"] = productListToAppend.Rows[num2]["Product Item Id"].ToString();
						dataRow["Action"] = productListToAppend.Rows[num2]["Action"].ToString();
						dataRow["Discount Product ID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Discount Product ID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Discount Product ID"])), 0, productListToAppend.Rows[num2]["Discount Product ID"].ToString()));
						dataTable.Rows.Add(dataRow);
					}
					num2++;
				}
				grdProductsX.Refetch();
				ApplyProductXGridSettings();
				Application.DoEvents();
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

	private void GetProductXList(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string whereClause = string.Empty;
		checked
		{
			try
			{
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					whereClause = WhereClause;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					whereClause = ctrlProductSelectionX.WhereString;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				}
				DataTable productList = new DiscountDAL().GetProductList(intPKDiscountId, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), (long)Math.Round(Conversion.Val(txtIntDiscPerOnY.Text)), whereClause, "X");
				if (productList.Rows.Count > 0)
				{
					int num = 0;
					int num2 = productList.Rows.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						productList.Rows[num]["SelectMe"] = true;
						productList.Rows[num]["Discount"] = Conversion.Val(txtIntDiscPerOnY.Text);
						productList.Rows[num]["Discount Type"] = 8;
						num++;
					}
				}
				if (productList.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ProditemID", productList.Columns[10], isPrimaryKey: true);
					productList.Constraints.Add(constraint);
				}
				grdProductsX.DataSource = productList;
				grdProductsX.RetrieveStructure();
				Application.DoEvents();
				ApplyProductXGridSettings();
				foreach (GridEXColumn column in grdProductsX.RootTable.Columns)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "Discount Category", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "RetailPrice", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "IsNegativePrice", TextCompare: false) == 0) ? true : false)
					{
						column.EditType = EditType.NoEdit;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "IsNegativePrice", TextCompare: false) == 0)
					{
						column.Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "RetailPrice", TextCompare: false) == 0)
					{
						column.FormatString = "0";
					}
				}
				Application.DoEvents();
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

	public void ApplyProductXGridSettings()
	{
		try
		{
			grdProductsX.RootTable.Columns[5].FormatString = "";
			grdProductsX.RootTable.Columns[10].FormatString = "";
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdProductsX.RootTable.Columns[8].Visible = false;
				grdProductsX.RootTable.Columns[9].Visible = false;
			}
			grdProductsX.RootTable.Columns[2].Visible = false;
			grdProductsX.RootTable.Columns[7].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[12].Visible = false;
			grdProductsX.RootTable.Columns[11].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[0].Width = 100;
			grdProductsX.RootTable.Columns[4].Width = 200;
			grdProductsX.RootTable.Columns[1].Width = 40;
			grdProductsX.RootTable.Columns[3].Width = 100;
			grdProductsX.RootTable.Columns[5].Width = 60;
			grdProductsX.RootTable.Columns[6].Width = 110;
			grdProductsX.RootTable.Columns[8].Width = 60;
			grdProductsX.RootTable.Columns[9].Width = 80;
			grdProductsX.RootTable.Columns[1].Caption = "";
			grdProductsX.AllowEdit = InheritableBoolean.True;
			grdProductsX.RootTable.Columns[1].EditType = EditType.CheckBox;
			grdProductsX.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdProductsX.RootTable.Columns[6].HasValueList = true;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()], "");
			grdProductsX.RootTable.Columns[6].ValueList.PopulateValueList(filterDataFromDataTable, "Discount Type ID", "Discount Type Name");
			grdProductsX.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdProductsX.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdProductsX.RootTable.Columns[1].FilterEditType = FilterEditType.NoEdit;
			grdProductsX.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdProductsX.RootTable.Columns[5].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdProductsX.Name, grdProductsX);
			grdProductsX.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void AppendProductYListToGrid(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string empty = string.Empty;
		checked
		{
			try
			{
				string text = default(string);
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					text = " Where " + WhereClause;
					text += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					text = " Where " + ctrlProductSelectionY.WhereString;
					text += " AND tblDefProducts.status = 1";
					break;
				}
				string discType = Conversions.ToString(8);
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProductsY.DataSource;
				long discValue = default(long);
				DataTable productListToAppend = new DiscountDAL().GetProductListToAppend(intPKDiscountId, discType, discValue, text);
				int num = productListToAppend.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(productListToAppend.Rows[num2]["Product Item Id"].ToString());
					if (dataRow == null)
					{
						dataRow = dataTable.NewRow();
						dataRow["Line Item"] = productListToAppend.Rows[num2]["Line Item"].ToString();
						dataRow["SelectMe"] = true;
						dataRow["Product ID"] = productListToAppend.Rows[num2]["Product ID"].ToString();
						dataRow["Product Number"] = productListToAppend.Rows[num2]["Product Number"].ToString();
						dataRow["Product Name"] = productListToAppend.Rows[num2]["Product Name"].ToString();
						dataRow["Discount"] = txtIntDiscPerOnY.Text;
						dataRow["Discount Type"] = 8;
						dataRow["Select Product ItemID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Select Product ItemID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Select Product ItemID"])), 0, productListToAppend.Rows[num2]["Select Product ItemID"].ToString()));
						dataRow["size"] = productListToAppend.Rows[num2]["size"].ToString();
						dataRow["Combination"] = productListToAppend.Rows[num2]["Combination"].ToString();
						dataRow["Product Item Id"] = productListToAppend.Rows[num2]["Product Item Id"].ToString();
						dataRow["Action"] = productListToAppend.Rows[num2]["Action"].ToString();
						dataRow["Discount Product ID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Discount Product ID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Discount Product ID"])), 0, productListToAppend.Rows[num2]["Discount Product ID"].ToString()));
						dataTable.Rows.Add(dataRow);
					}
					num2++;
				}
				grdProductsY.Refetch();
				ApplyProductYGridSettings();
				Application.DoEvents();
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

	private void GetProductYList(EnumProductSearch ProductSearch, string WhereClause = "")
	{
		string whereClause = string.Empty;
		checked
		{
			try
			{
				switch (ProductSearch)
				{
				case EnumProductSearch.SINGLEPRODUCT:
					whereClause = WhereClause;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				case EnumProductSearch.MULTIPLEPRODUCT:
					whereClause = ctrlProductSelectionY.WhereString;
					whereClause += " AND tblDefProducts.status = 1";
					break;
				}
				DataTable productList = new DiscountDAL().GetProductList(intPKDiscountId, funFilterReserveText(EnumDiscountValue.Buy_X_Get_Y_Free.ToString()).ToString(), (long)Math.Round(Conversion.Val(txtIntDiscPerOnY.Text)), whereClause, "Y");
				if (productList.Rows.Count > 0)
				{
					int num = 0;
					int num2 = productList.Rows.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						productList.Rows[num]["SelectMe"] = true;
						productList.Rows[num]["Discount"] = Conversion.Val(txtIntDiscPerOnY.Text);
						productList.Rows[num]["Discount Type"] = 8;
						num++;
					}
				}
				if (productList.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ProditemID", productList.Columns[10], isPrimaryKey: true);
					productList.Constraints.Add(constraint);
				}
				grdProductsY.DataSource = productList;
				grdProductsY.RetrieveStructure();
				Application.DoEvents();
				ApplyProductYGridSettings();
				foreach (GridEXColumn column in grdProductsY.RootTable.Columns)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "Discount Category", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "RetailPrice", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "IsNegativePrice", TextCompare: false) == 0) ? true : false)
					{
						column.EditType = EditType.NoEdit;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "IsNegativePrice", TextCompare: false) == 0)
					{
						column.Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "RetailPrice", TextCompare: false) == 0)
					{
						column.FormatString = "0";
					}
				}
				Application.DoEvents();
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

	public void ApplyProductYGridSettings()
	{
		try
		{
			grdProductsY.RootTable.Columns[5].FormatString = "";
			grdProductsY.RootTable.Columns[10].FormatString = "";
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdProductsY.RootTable.Columns[8].Visible = false;
				grdProductsY.RootTable.Columns[9].Visible = false;
			}
			grdProductsY.RootTable.Columns[2].Visible = false;
			grdProductsY.RootTable.Columns[7].Visible = false;
			grdProductsY.RootTable.Columns[10].Visible = false;
			grdProductsY.RootTable.Columns[12].Visible = false;
			grdProductsY.RootTable.Columns[11].Visible = false;
			grdProductsY.RootTable.Columns[10].Visible = false;
			grdProductsY.RootTable.Columns[0].Width = 100;
			grdProductsY.RootTable.Columns[4].Width = 200;
			grdProductsY.RootTable.Columns[1].Width = 40;
			grdProductsY.RootTable.Columns[3].Width = 100;
			grdProductsY.RootTable.Columns[5].Width = 60;
			grdProductsY.RootTable.Columns[6].Width = 130;
			grdProductsY.RootTable.Columns[8].Width = 60;
			grdProductsY.RootTable.Columns[9].Width = 80;
			grdProductsY.RootTable.Columns[1].Caption = "";
			grdProductsY.AllowEdit = InheritableBoolean.True;
			grdProductsY.RootTable.Columns[1].EditType = EditType.CheckBox;
			grdProductsY.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdProductsY.RootTable.Columns[6].HasValueList = true;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()], "");
			grdProductsY.RootTable.Columns[6].ValueList.PopulateValueList(filterDataFromDataTable, "Discount Type ID", "Discount Type Name");
			grdProductsY.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdProductsY.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdProductsY.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdProductsY.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdProductsY.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdProductsY.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdProductsY.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdProductsY.RootTable.Columns[1].FilterEditType = FilterEditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdProductsY.Name, grdProductsY);
			grdProductsY.TotalRow = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string funFilterReserveText(string Txt)
	{
		string text = default(string);
		try
		{
			text = Strings.Replace(Txt, "_", " ", 1, -1, CompareMethod.Text);
			text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return text;
	}

	private void FillModal()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetSelectedIDs(ListBox lst)
	{
		try
		{
			string text = string.Empty;
			foreach (object selectedItem in lst.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), dataRowView.Row[dataRowView.Row.Table.Columns[lst.ValueMember].ColumnName]));
				}
				else if (objectValue is string)
				{
					string right = Conversions.ToString(objectValue);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), right));
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object ValidateItems()
	{
		try
		{
			if ((grdProductsY.RowCount > 0) & (grdProductsX.RowCount > 0))
			{
				bool flag = true;
				int row = 0;
				bool flag2 = false;
				DataRow[] array;
				DataTable dataTable;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(NewLateBinding.LateGet(grdProductsY.DataSource, null, "Select", new object[1] { "SelectMe='True'" }, null, null, null), null, "length", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(grdProductsX.DataSource, null, "Select", new object[1] { "SelectMe='True'" }, null, null, null), null, "length", new object[0], null, null, null), TextCompare: false))
				{
					array = (DataRow[])NewLateBinding.LateGet(grdProductsY.DataSource, null, "Select", new object[1] { "SelectMe='True'" }, null, null, null);
					dataTable = (DataTable)grdProductsX.DataSource;
				}
				else
				{
					array = (DataRow[])NewLateBinding.LateGet(grdProductsX.DataSource, null, "Select", new object[1] { "SelectMe='True'" }, null, null, null);
					dataTable = (DataTable)grdProductsY.DataSource;
					flag = false;
				}
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					DataRow[] array3 = dataTable.Select("SelectMe='True' and [Product Item Id]=" + dataRow[10].ToString());
					if (array3.Length > 0)
					{
						row = dataTable.Rows.IndexOf(array3[0]);
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					if (flag)
					{
						grdProductsX.Row = row;
						tabDiscPopup.SelectedIndex = 2;
					}
					else
					{
						grdProductsY.Row = row;
						tabDiscPopup.SelectedIndex = 1;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("Some Items exists in both X and Y section, Please review Items");
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return true;
	}

	private void LoadTemplateX()
	{
		try
		{
			if (intPKDiscountId == 0)
			{
				return;
			}
			string empty = string.Empty;
			empty = "Select * From tblDiscountTemplateMain Where discount_id = " + Conversions.ToString(intPKDiscountId) + " and Report_Reference='X'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if ((ctrlProductSelectionX != null && dataTable.Rows.Count != 0) ? true : false)
			{
				ctrlProductSelectionX.lstLineItems.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["LINE_ITEM"]));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 0, TextCompare: false))
				{
					ctrlProductSelectionX.lstCategory.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["CATEGORY"]));
					ctrlProductSelectionX.lstProductGroup.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["GROUPS"]));
					ctrlProductSelectionX.lstProductVar4.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_1"]));
					ctrlProductSelectionX.lstProductVar1.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_2"]));
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.TabPgBasic;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 1, TextCompare: false))
				{
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.TabPgAdvance;
					ctrlProductSelectionX.txtComments.Text = Conversions.ToString(dataTable.Rows[0]["ADVANCE_COMMENTS"]);
					ctrlProductSelectionX.WhereString = Conversions.ToString(dataTable.Rows[0]["ADVANCE_QUERY"]);
				}
				else
				{
					ctrlProductSelectionX.tbProductAttributes.SelectedTab = ctrlProductSelectionX.tabpgSelectedProducts;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LoadTemplateY()
	{
		try
		{
			if (intPKDiscountId == 0)
			{
				return;
			}
			string empty = string.Empty;
			empty = "Select * From tblDiscountTemplateMain Where discount_id = " + Conversions.ToString(intPKDiscountId) + " and Report_Reference='Y'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if ((ctrlProductSelectionY != null && dataTable.Rows.Count != 0) ? true : false)
			{
				ctrlProductSelectionY.lstLineItems.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["LINE_ITEM"]));
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 0, TextCompare: false))
				{
					ctrlProductSelectionY.lstCategory.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["CATEGORY"]));
					ctrlProductSelectionY.lstProductGroup.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["GROUPS"]));
					ctrlProductSelectionY.lstProductVar4.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_1"]));
					ctrlProductSelectionY.lstProductVar1.SelectItemsByIDs(Conversions.ToString(dataTable.Rows[0]["PRODUCT_BASE_ATTRIBUTE_2"]));
					ctrlProductSelectionY.tbProductAttributes.SelectedTab = ctrlProductSelectionY.TabPgBasic;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["BASIC_ADVANCE_QUERY_TYPE_FLAG"], 1, TextCompare: false))
				{
					ctrlProductSelectionY.tbProductAttributes.SelectedTab = ctrlProductSelectionY.TabPgAdvance;
					ctrlProductSelectionY.txtComments.Text = Conversions.ToString(dataTable.Rows[0]["ADVANCE_COMMENTS"]);
					ctrlProductSelectionY.WhereString = Conversions.ToString(dataTable.Rows[0]["ADVANCE_QUERY"]);
				}
				else
				{
					ctrlProductSelectionY.tbProductAttributes.SelectedTab = ctrlProductSelectionY.tabpgSelectedProducts;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PoulateProducts()
	{
		try
		{
			grdProductsX.DataSource = null;
			DataTable dataTable = new DiscountDAL().ReadProductListForXandY(intPKDiscountId);
			if (grdProductsX.RecordCount < 1)
			{
				UniqueConstraint constraint = new UniqueConstraint("ProditemID", dataTable.Columns[10], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				grdProductsX.DataSource = dataTable;
				grdProductsX.RetrieveStructure();
				ApplyProductXGridSettings();
			}
			grdProductsY.DataSource = null;
			DataTable dataTable2 = new DiscountDAL().ReadProductListForXandY(intPKDiscountId, "Y");
			if (grdProductsY.RecordCount < 1)
			{
				UniqueConstraint constraint2 = new UniqueConstraint("ProditemID", dataTable2.Columns[10], isPrimaryKey: true);
				dataTable2.Constraints.Add(constraint2);
				grdProductsY.DataSource = dataTable2;
				grdProductsY.RetrieveStructure();
				ApplyProductYGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtIntDiscPerOnY.Text.Trim().Length == 0)
			{
				MessageBox.Show("Please enter Percentage of Y");
				return;
			}
			if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionY.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
			{
				MessageBox.Show("Please select valid products for Y Category");
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingSelectedProd"), this);
			Application.DoEvents();
			Application.DoEvents();
			if (grdProductsY.RecordCount > 0)
			{
				AppendProductYListToGrid(EnumProductSearch.MULTIPLEPRODUCT);
			}
			else
			{
				GetProductYList(EnumProductSearch.MULTIPLEPRODUCT);
			}
			blnProductsRefershed = true;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void chkSelectAllProdinGridY_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProductsY.RowCount == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProductsY.DataSource;
			if (!chkSelectAllProdinGridY.Checked)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					row["SelectMe"] = false;
				}
			}
			else
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["SelectMe"] = true;
				}
			}
			grdProductsY.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkSelectAllProdinGridX_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProductsX.RowCount == 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProductsX.DataSource;
			if (!chkSelectAllProdinGridX.Checked)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					row["SelectMe"] = false;
				}
			}
			else
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["SelectMe"] = true;
				}
			}
			grdProductsX.Refetch();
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
