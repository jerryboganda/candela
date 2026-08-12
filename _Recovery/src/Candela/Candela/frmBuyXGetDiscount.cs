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
public class frmBuyXGetDiscount : Form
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
		Buy_X_Get_Y_Free,
		Buy_2_Get_1_Free,
		Quantity_Break_Discount,
		Discount_on_Quantity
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
		DiscountProductID,
		DiscountCategory,
		RetailPrice,
		isNegativePrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabDiscPopup")]
	private TabControl _tabDiscPopup;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("grpProdCtrlContainer")]
	private GroupBox _grpProdCtrlContainer;

	[AccessedThroughProperty("lblXQty")]
	private Label _lblXQty;

	[AccessedThroughProperty("btnProductExecuteX")]
	private Button _btnProductExecuteX;

	[AccessedThroughProperty("tbpgXData")]
	private TabPage _tbpgXData;

	[AccessedThroughProperty("chkSelectAllProdinGridX")]
	private CheckBox _chkSelectAllProdinGridX;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("grdProductsX")]
	private GridEX _grdProductsX;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("ctrlProductSelectionX")]
	private uiCtrlReportCriteria _ctrlProductSelectionX;

	[AccessedThroughProperty("lblBuy1")]
	private Label _lblBuy1;

	[AccessedThroughProperty("txtQty1")]
	private TextBox _txtQty1;

	[AccessedThroughProperty("lblDiscPerc3")]
	private Label _lblDiscPerc3;

	[AccessedThroughProperty("lblDiscPerc2")]
	private Label _lblDiscPerc2;

	[AccessedThroughProperty("lblDiscPerc1")]
	private Label _lblDiscPerc1;

	[AccessedThroughProperty("txtDisc3")]
	private TextBox _txtDisc3;

	[AccessedThroughProperty("txtDisc2")]
	private TextBox _txtDisc2;

	[AccessedThroughProperty("txtDisc1")]
	private TextBox _txtDisc1;

	[AccessedThroughProperty("lblQty3")]
	private Label _lblQty3;

	[AccessedThroughProperty("lblQty2")]
	private Label _lblQty2;

	[AccessedThroughProperty("lblQty1")]
	private Label _lblQty1;

	[AccessedThroughProperty("lblBuy3")]
	private Label _lblBuy3;

	[AccessedThroughProperty("txtQty3")]
	private TextBox _txtQty3;

	[AccessedThroughProperty("lblBuy2")]
	private Label _lblBuy2;

	[AccessedThroughProperty("txtQty2")]
	private TextBox _txtQty2;

	[AccessedThroughProperty("btnNextRow2")]
	private Button _btnNextRow2;

	[AccessedThroughProperty("btnNextRow1")]
	private Button _btnNextRow1;

	private ReportTemplate objModelX;

	private ReportTemplate objModelY;

	private ReportTemplate objModelReportTemp;

	private string _chargedTo;

	private string _QtyDiscountConfig;

	private int _intPKDiscountId;

	private bool _blnProductsRefershed;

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

	internal virtual Label lblBuy1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBuy1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBuy1 = value;
		}
	}

	internal virtual TextBox txtQty1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty1_KeyPress;
			EventHandler value3 = txtQty1_Leave;
			if (_txtQty1 != null)
			{
				_txtQty1.KeyPress -= value2;
				_txtQty1.Leave -= value3;
			}
			_txtQty1 = value;
			if (_txtQty1 != null)
			{
				_txtQty1.KeyPress += value2;
				_txtQty1.Leave += value3;
			}
		}
	}

	internal virtual Label lblDiscPerc3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscPerc3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscPerc3 = value;
		}
	}

	internal virtual Label lblDiscPerc2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscPerc2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscPerc2 = value;
		}
	}

	internal virtual Label lblDiscPerc1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscPerc1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscPerc1 = value;
		}
	}

	internal virtual TextBox txtDisc3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisc3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty1_KeyPress;
			EventHandler value3 = TextBox5_Leave;
			if (_txtDisc3 != null)
			{
				_txtDisc3.KeyPress -= value2;
				_txtDisc3.Leave -= value3;
			}
			_txtDisc3 = value;
			if (_txtDisc3 != null)
			{
				_txtDisc3.KeyPress += value2;
				_txtDisc3.Leave += value3;
			}
		}
	}

	internal virtual TextBox txtDisc2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisc2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty1_KeyPress;
			EventHandler value3 = TextBox5_Leave;
			if (_txtDisc2 != null)
			{
				_txtDisc2.KeyPress -= value2;
				_txtDisc2.Leave -= value3;
			}
			_txtDisc2 = value;
			if (_txtDisc2 != null)
			{
				_txtDisc2.KeyPress += value2;
				_txtDisc2.Leave += value3;
			}
		}
	}

	internal virtual TextBox txtDisc1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDisc1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtQty1_KeyPress;
			EventHandler value3 = TextBox5_Leave;
			if (_txtDisc1 != null)
			{
				_txtDisc1.KeyPress -= value2;
				_txtDisc1.Leave -= value3;
			}
			_txtDisc1 = value;
			if (_txtDisc1 != null)
			{
				_txtDisc1.KeyPress += value2;
				_txtDisc1.Leave += value3;
			}
		}
	}

	internal virtual Label lblQty3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty3 = value;
		}
	}

	internal virtual Label lblQty2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty2 = value;
		}
	}

	internal virtual Label lblQty1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty1 = value;
		}
	}

	internal virtual Label lblBuy3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBuy3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBuy3 = value;
		}
	}

	internal virtual TextBox txtQty3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LayoutEventHandler value2 = txtQty3_Layout;
			EventHandler value3 = txtQty3_Leave;
			if (_txtQty3 != null)
			{
				_txtQty3.Layout -= value2;
				_txtQty3.Leave -= value3;
			}
			_txtQty3 = value;
			if (_txtQty3 != null)
			{
				_txtQty3.Layout += value2;
				_txtQty3.Leave += value3;
			}
		}
	}

	internal virtual Label lblBuy2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBuy2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBuy2 = value;
		}
	}

	internal virtual TextBox txtQty2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtQty2_Leave;
			if (_txtQty2 != null)
			{
				_txtQty2.Leave -= value2;
			}
			_txtQty2 = value;
			if (_txtQty2 != null)
			{
				_txtQty2.Leave += value2;
			}
		}
	}

	internal virtual Button btnNextRow2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNextRow2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNextRow2_Click;
			if (_btnNextRow2 != null)
			{
				_btnNextRow2.Click -= value2;
			}
			_btnNextRow2 = value;
			if (_btnNextRow2 != null)
			{
				_btnNextRow2.Click += value2;
			}
		}
	}

	internal virtual Button btnNextRow1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNextRow1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNextRow1_Click;
			if (_btnNextRow1 != null)
			{
				_btnNextRow1.Click -= value2;
			}
			_btnNextRow1 = value;
			if (_btnNextRow1 != null)
			{
				_btnNextRow1.Click += value2;
			}
		}
	}

	public string ChargedTo
	{
		get
		{
			return _chargedTo;
		}
		set
		{
			_chargedTo = value;
		}
	}

	public string QtyDiscountConfig
	{
		get
		{
			return _QtyDiscountConfig;
		}
		set
		{
			_QtyDiscountConfig = value;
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

	public frmBuyXGetDiscount()
	{
		base.FormClosing += frmDiscountPopup_FormClosing;
		base.Load += frmDiscountPopup_Load;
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
		this.tabDiscPopup = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.grpProdCtrlContainer = new System.Windows.Forms.GroupBox();
		this.btnNextRow2 = new System.Windows.Forms.Button();
		this.btnNextRow1 = new System.Windows.Forms.Button();
		this.lblDiscPerc3 = new System.Windows.Forms.Label();
		this.lblDiscPerc2 = new System.Windows.Forms.Label();
		this.lblDiscPerc1 = new System.Windows.Forms.Label();
		this.txtDisc3 = new System.Windows.Forms.TextBox();
		this.txtDisc2 = new System.Windows.Forms.TextBox();
		this.txtDisc1 = new System.Windows.Forms.TextBox();
		this.lblQty3 = new System.Windows.Forms.Label();
		this.lblQty2 = new System.Windows.Forms.Label();
		this.lblQty1 = new System.Windows.Forms.Label();
		this.lblBuy3 = new System.Windows.Forms.Label();
		this.txtQty3 = new System.Windows.Forms.TextBox();
		this.lblBuy2 = new System.Windows.Forms.Label();
		this.txtQty2 = new System.Windows.Forms.TextBox();
		this.lblBuy1 = new System.Windows.Forms.Label();
		this.txtQty1 = new System.Windows.Forms.TextBox();
		this.btnProductExecuteX = new System.Windows.Forms.Button();
		this.tbpgXData = new System.Windows.Forms.TabPage();
		this.chkSelectAllProdinGridX = new System.Windows.Forms.CheckBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.grdProductsX = new Janus.Windows.GridEX.GridEX();
		this.ctrlProductSelectionX = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.tabDiscPopup.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.grpProdCtrlContainer.SuspendLayout();
		this.tbpgXData.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).BeginInit();
		this.SuspendLayout();
		this.tabDiscPopup.Controls.Add(this.TabPage1);
		this.tabDiscPopup.Controls.Add(this.tbpgXData);
		System.Windows.Forms.TabControl tabControl = this.tabDiscPopup;
		System.Drawing.Point location = new System.Drawing.Point(2, -1);
		tabControl.Location = location;
		this.tabDiscPopup.Name = "tabDiscPopup";
		this.tabDiscPopup.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabDiscPopup;
		System.Drawing.Size size = new System.Drawing.Size(830, 589);
		tabControl2.Size = size;
		this.tabDiscPopup.TabIndex = 1;
		this.TabPage1.Controls.Add(this.btnProductCancel);
		this.TabPage1.Controls.Add(this.grpProdCtrlContainer);
		this.TabPage1.Controls.Add(this.btnProductExecuteX);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(822, 563);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnProductCancel;
		location = new System.Drawing.Point(727, 533);
		button.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button2 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 24);
		button2.Size = size;
		this.btnProductCancel.TabIndex = 9;
		this.btnProductCancel.Tag = "";
		this.btnProductCancel.Text = "Close";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		this.grpProdCtrlContainer.Controls.Add(this.btnNextRow2);
		this.grpProdCtrlContainer.Controls.Add(this.btnNextRow1);
		this.grpProdCtrlContainer.Controls.Add(this.lblDiscPerc3);
		this.grpProdCtrlContainer.Controls.Add(this.lblDiscPerc2);
		this.grpProdCtrlContainer.Controls.Add(this.lblDiscPerc1);
		this.grpProdCtrlContainer.Controls.Add(this.txtDisc3);
		this.grpProdCtrlContainer.Controls.Add(this.txtDisc2);
		this.grpProdCtrlContainer.Controls.Add(this.txtDisc1);
		this.grpProdCtrlContainer.Controls.Add(this.lblQty3);
		this.grpProdCtrlContainer.Controls.Add(this.lblQty2);
		this.grpProdCtrlContainer.Controls.Add(this.lblQty1);
		this.grpProdCtrlContainer.Controls.Add(this.lblBuy3);
		this.grpProdCtrlContainer.Controls.Add(this.txtQty3);
		this.grpProdCtrlContainer.Controls.Add(this.lblBuy2);
		this.grpProdCtrlContainer.Controls.Add(this.txtQty2);
		this.grpProdCtrlContainer.Controls.Add(this.lblBuy1);
		this.grpProdCtrlContainer.Controls.Add(this.txtQty1);
		this.grpProdCtrlContainer.Controls.Add(this.ctrlProductSelectionX);
		System.Windows.Forms.GroupBox groupBox = this.grpProdCtrlContainer;
		location = new System.Drawing.Point(8, 5);
		groupBox.Location = location;
		this.grpProdCtrlContainer.Name = "grpProdCtrlContainer";
		System.Windows.Forms.GroupBox groupBox2 = this.grpProdCtrlContainer;
		size = new System.Drawing.Size(807, 521);
		groupBox2.Size = size;
		this.grpProdCtrlContainer.TabIndex = 0;
		this.grpProdCtrlContainer.TabStop = false;
		this.grpProdCtrlContainer.Text = "Discount Configuration";
		this.btnNextRow2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnNextRow2;
		location = new System.Drawing.Point(509, 48);
		button3.Location = location;
		this.btnNextRow2.Name = "btnNextRow2";
		System.Windows.Forms.Button button4 = this.btnNextRow2;
		size = new System.Drawing.Size(30, 22);
		button4.Size = size;
		this.btnNextRow2.TabIndex = 5;
		this.btnNextRow2.Tag = "HideText";
		this.btnNextRow2.Text = "+";
		this.btnNextRow2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnNextRow2.UseVisualStyleBackColor = true;
		this.btnNextRow2.Visible = false;
		this.btnNextRow1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnNextRow1;
		location = new System.Drawing.Point(509, 24);
		button5.Location = location;
		this.btnNextRow1.Name = "btnNextRow1";
		System.Windows.Forms.Button button6 = this.btnNextRow1;
		size = new System.Drawing.Size(30, 22);
		button6.Size = size;
		this.btnNextRow1.TabIndex = 3;
		this.btnNextRow1.Tag = "HideText";
		this.btnNextRow1.Text = "+";
		this.btnNextRow1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnNextRow1.UseVisualStyleBackColor = true;
		this.lblDiscPerc3.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDiscPerc3;
		location = new System.Drawing.Point(445, 75);
		label.Location = location;
		this.lblDiscPerc3.Name = "lblDiscPerc3";
		System.Windows.Forms.Label label2 = this.lblDiscPerc3;
		size = new System.Drawing.Size(60, 13);
		label2.Size = size;
		this.lblDiscPerc3.TabIndex = 50;
		this.lblDiscPerc3.Text = "% Discount";
		this.lblDiscPerc3.Visible = false;
		this.lblDiscPerc2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDiscPerc2;
		location = new System.Drawing.Point(445, 52);
		label3.Location = location;
		this.lblDiscPerc2.Name = "lblDiscPerc2";
		System.Windows.Forms.Label label4 = this.lblDiscPerc2;
		size = new System.Drawing.Size(60, 13);
		label4.Size = size;
		this.lblDiscPerc2.TabIndex = 49;
		this.lblDiscPerc2.Text = "% Discount";
		this.lblDiscPerc2.Visible = false;
		this.lblDiscPerc1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDiscPerc1;
		location = new System.Drawing.Point(445, 27);
		label5.Location = location;
		this.lblDiscPerc1.Name = "lblDiscPerc1";
		System.Windows.Forms.Label label6 = this.lblDiscPerc1;
		size = new System.Drawing.Size(60, 13);
		label6.Size = size;
		this.lblDiscPerc1.TabIndex = 48;
		this.lblDiscPerc1.Text = "% Discount";
		System.Windows.Forms.TextBox textBox = this.txtDisc3;
		location = new System.Drawing.Point(401, 72);
		textBox.Location = location;
		this.txtDisc3.MaxLength = 9;
		this.txtDisc3.Name = "txtDisc3";
		System.Windows.Forms.TextBox textBox2 = this.txtDisc3;
		size = new System.Drawing.Size(42, 20);
		textBox2.Size = size;
		this.txtDisc3.TabIndex = 6;
		this.txtDisc3.Text = "0";
		this.txtDisc3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDisc3.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtDisc2;
		location = new System.Drawing.Point(401, 48);
		textBox3.Location = location;
		this.txtDisc2.MaxLength = 9;
		this.txtDisc2.Name = "txtDisc2";
		System.Windows.Forms.TextBox textBox4 = this.txtDisc2;
		size = new System.Drawing.Size(42, 20);
		textBox4.Size = size;
		this.txtDisc2.TabIndex = 4;
		this.txtDisc2.Text = "0";
		this.txtDisc2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDisc2.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtDisc1;
		location = new System.Drawing.Point(401, 24);
		textBox5.Location = location;
		this.txtDisc1.MaxLength = 9;
		this.txtDisc1.Name = "txtDisc1";
		System.Windows.Forms.TextBox textBox6 = this.txtDisc1;
		size = new System.Drawing.Size(42, 20);
		textBox6.Size = size;
		this.txtDisc1.TabIndex = 1;
		this.txtDisc1.Text = "0";
		this.txtDisc1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblQty3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblQty3;
		location = new System.Drawing.Point(330, 75);
		label7.Location = location;
		this.lblQty3.Name = "lblQty3";
		System.Windows.Forms.Label label8 = this.lblQty3;
		size = new System.Drawing.Size(67, 13);
		label8.Size = size;
		this.lblQty3.TabIndex = 44;
		this.lblQty3.Text = "th product at";
		this.lblQty3.Visible = false;
		this.lblQty2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblQty2;
		location = new System.Drawing.Point(330, 52);
		label9.Location = location;
		this.lblQty2.Name = "lblQty2";
		System.Windows.Forms.Label label10 = this.lblQty2;
		size = new System.Drawing.Size(67, 13);
		label10.Size = size;
		this.lblQty2.TabIndex = 43;
		this.lblQty2.Text = "rd product at";
		this.lblQty2.Visible = false;
		this.lblQty1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblQty1;
		location = new System.Drawing.Point(330, 27);
		label11.Location = location;
		this.lblQty1.Name = "lblQty1";
		System.Windows.Forms.Label label12 = this.lblQty1;
		size = new System.Drawing.Size(70, 13);
		label12.Size = size;
		this.lblQty1.TabIndex = 42;
		this.lblQty1.Text = "nd product at";
		this.lblBuy3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblBuy3;
		location = new System.Drawing.Point(260, 75);
		label13.Location = location;
		this.lblBuy3.Name = "lblBuy3";
		System.Windows.Forms.Label label14 = this.lblBuy3;
		size = new System.Drawing.Size(25, 13);
		label14.Size = size;
		this.lblBuy3.TabIndex = 41;
		this.lblBuy3.Text = "Buy";
		this.lblBuy3.Visible = false;
		System.Windows.Forms.TextBox textBox7 = this.txtQty3;
		location = new System.Drawing.Point(286, 72);
		textBox7.Location = location;
		this.txtQty3.Name = "txtQty3";
		this.txtQty3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtQty3;
		size = new System.Drawing.Size(42, 20);
		textBox8.Size = size;
		this.txtQty3.TabIndex = 40;
		this.txtQty3.Text = "0";
		this.txtQty3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtQty3.Visible = false;
		this.lblBuy2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblBuy2;
		location = new System.Drawing.Point(260, 52);
		label15.Location = location;
		this.lblBuy2.Name = "lblBuy2";
		System.Windows.Forms.Label label16 = this.lblBuy2;
		size = new System.Drawing.Size(25, 13);
		label16.Size = size;
		this.lblBuy2.TabIndex = 39;
		this.lblBuy2.Text = "Buy";
		this.lblBuy2.Visible = false;
		System.Windows.Forms.TextBox textBox9 = this.txtQty2;
		location = new System.Drawing.Point(286, 48);
		textBox9.Location = location;
		this.txtQty2.Name = "txtQty2";
		this.txtQty2.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtQty2;
		size = new System.Drawing.Size(42, 20);
		textBox10.Size = size;
		this.txtQty2.TabIndex = 38;
		this.txtQty2.Text = "0";
		this.txtQty2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtQty2.Visible = false;
		this.lblBuy1.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblBuy1;
		location = new System.Drawing.Point(260, 27);
		label17.Location = location;
		this.lblBuy1.Name = "lblBuy1";
		System.Windows.Forms.Label label18 = this.lblBuy1;
		size = new System.Drawing.Size(25, 13);
		label18.Size = size;
		this.lblBuy1.TabIndex = 37;
		this.lblBuy1.Text = "Buy";
		System.Windows.Forms.TextBox textBox11 = this.txtQty1;
		location = new System.Drawing.Point(286, 24);
		textBox11.Location = location;
		this.txtQty1.MaxLength = 9;
		this.txtQty1.Name = "txtQty1";
		System.Windows.Forms.TextBox textBox12 = this.txtQty1;
		size = new System.Drawing.Size(42, 20);
		textBox12.Size = size;
		this.txtQty1.TabIndex = 0;
		this.txtQty1.Text = "0";
		this.txtQty1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button7 = this.btnProductExecuteX;
		location = new System.Drawing.Point(625, 532);
		button7.Location = location;
		this.btnProductExecuteX.Name = "btnProductExecuteX";
		System.Windows.Forms.Button button8 = this.btnProductExecuteX;
		size = new System.Drawing.Size(87, 24);
		button8.Size = size;
		this.btnProductExecuteX.TabIndex = 8;
		this.btnProductExecuteX.Tag = "";
		this.btnProductExecuteX.Text = "Execute";
		this.btnProductExecuteX.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(822, 563);
		tabPage6.Size = size;
		this.tbpgXData.TabIndex = 2;
		this.tbpgXData.Text = "Selected Products";
		this.tbpgXData.UseVisualStyleBackColor = true;
		this.chkSelectAllProdinGridX.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAllProdinGridX;
		location = new System.Drawing.Point(148, 50);
		checkBox.Location = location;
		this.chkSelectAllProdinGridX.Name = "chkSelectAllProdinGridX";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAllProdinGridX;
		size = new System.Drawing.Size(37, 17);
		checkBox2.Size = size;
		this.chkSelectAllProdinGridX.TabIndex = 41;
		this.chkSelectAllProdinGridX.Text = "All";
		this.chkSelectAllProdinGridX.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.Button1;
		location = new System.Drawing.Point(730, 493);
		button9.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button10 = this.Button1;
		size = new System.Drawing.Size(83, 24);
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
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductsX;
		location = new System.Drawing.Point(5, 69);
		gridEX.Location = location;
		this.grdProductsX.Name = "grdProductsX";
		this.grdProductsX.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductsX;
		size = new System.Drawing.Size(808, 417);
		gridEX2.Size = size;
		this.grdProductsX.TabIndex = 30;
		this.grdProductsX.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductsX.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.ctrlProductSelectionX.BackColor = System.Drawing.SystemColors.Control;
		this.ctrlProductSelectionX.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelectionX;
		location = new System.Drawing.Point(4, 98);
		obj.Location = location;
		this.ctrlProductSelectionX.Name = "ctrlProductSelectionX";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelectionX;
		size = new System.Drawing.Size(798, 422);
		obj2.Size = size;
		this.ctrlProductSelectionX.TabIndex = 7;
		this.ctrlProductSelectionX.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdProductsX;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(797, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(834, 587);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.tabDiscPopup);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBuyXGetDiscount";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Discount on Quantity";
		this.tabDiscPopup.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.grpProdCtrlContainer.ResumeLayout(false);
		this.grpProdCtrlContainer.PerformLayout();
		this.tbpgXData.ResumeLayout(false);
		this.tbpgXData.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductsX).EndInit();
		this.ResumeLayout(false);
	}

	private void frmDiscountPopup_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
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
			txtQty1.Focus();
			if (intPKDiscountId > 0 && QtyDiscountConfig.Length > 0)
			{
				string[] array = QtyDiscountConfig.Split(',');
				txtQty1.Text = array[0].Split('-')[0];
				txtDisc1.Text = array[0].Split('-')[1];
				if (array.Length > 1)
				{
					txtQty2.Text = array[1].Split('-')[0];
					txtDisc2.Text = array[1].Split('-')[1];
				}
				if (array.Length > 2)
				{
					txtQty3.Text = array[2].Split('-')[0];
					txtDisc3.Text = array[2].Split('-')[1];
				}
				if (Convert.ToInt32(txtQty2.Text) > 0)
				{
					lblBuy2.Visible = true;
					txtQty2.Visible = true;
					lblQty2.Visible = true;
					lblDiscPerc2.Visible = true;
					btnNextRow2.Visible = true;
					txtDisc2.Visible = true;
					txtDisc2.Tag = "1";
					btnNextRow1.Text = "-";
				}
				if (Convert.ToInt32(txtQty3.Text) > 0)
				{
					lblBuy3.Visible = true;
					txtQty3.Visible = true;
					lblQty3.Visible = true;
					lblDiscPerc3.Visible = true;
					txtDisc3.Visible = true;
					txtDisc3.Tag = "1";
					btnNextRow2.Text = "-";
				}
			}
			ctrlProductSelectionX.ConfigureControl();
			ctrlProductSelectionX.lblProductRange.Visible = false;
			ctrlProductSelectionX.txtProductTo.Visible = false;
			ctrlProductSelectionX.txtProductFrom.Visible = false;
			ctrlProductSelectionX.lblSeparator.Visible = false;
			ctrlProductSelectionX.BackColor = grpProdCtrlContainer.BackColor;
			Top = 2;
			Left = 280;
			LoadTemplateX();
			txtQty1.Focus();
			PoulateProducts();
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
			txtQty1.Focus();
		}
	}

	private void btnProductCancel_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProductsX.DataSource != null)
			{
				MyProject.Forms.frmDiscounts.DtProductsX = (DataTable)grdProductsX.DataSource;
			}
			if (MyProject.Forms.frmDiscounts.DtProductsX != null && MyProject.Forms.frmDiscounts.DtProductsX.Rows.Count == 0)
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXProdClosing"), MessageBoxDefaultButton.Button1) != DialogResult.No)
				{
					QtyDiscountConfig = "";
					Close();
				}
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text, "", TextCompare: false) == 0)
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscQty1"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text, "", TextCompare: false) == 0, "0", txtQty1.Text), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc1.Text, "", TextCompare: false) == 0, "0", txtDisc1.Text)));
					Close();
				}
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc1.Text, "", TextCompare: false) == 0)
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscPerc1"), MessageBoxDefaultButton.Button1) == DialogResult.No)
				{
					QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text, "", TextCompare: false) == 0, "0", txtQty1.Text), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc1.Text, "", TextCompare: false) == 0, "0", txtDisc1.Text)));
					Close();
				}
				return;
			}
			QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text, "", TextCompare: false) == 0, "0", txtQty1.Text), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc1.Text, "", TextCompare: false) == 0, "0", txtDisc1.Text)));
			if ((txtQty2.Text.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(txtDisc2.Tag, "1", TextCompare: false)) ? true : false)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc2.Text, "", TextCompare: false) == 0)
				{
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscPerc2"), MessageBoxDefaultButton.Button1) != DialogResult.No)
					{
						QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig + ",", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty2.Text, "", TextCompare: false) == 0, "0", txtQty2.Text)), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc2.Text, "", TextCompare: false) == 0, "0", txtDisc2.Text)));
						Close();
					}
					return;
				}
				QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig + ",", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty2.Text, "", TextCompare: false) == 0, "0", txtQty2.Text)), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc2.Text, "", TextCompare: false) == 0, "0", txtDisc2.Text)));
			}
			else
			{
				QtyDiscountConfig += ",0-0";
			}
			if ((txtQty3.Text.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(txtDisc3.Tag, "1", TextCompare: false)) ? true : false)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc3.Text, "", TextCompare: false) == 0)
				{
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroDiscPerc3"), MessageBoxDefaultButton.Button1) != DialogResult.No)
					{
						QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig + ",", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty3.Text, "", TextCompare: false) == 0, "0", txtQty3.Text)), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc3.Text, "", TextCompare: false) == 0, "0", txtDisc3.Text)));
						Close();
					}
					return;
				}
				QtyDiscountConfig = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(QtyDiscountConfig + ",", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty3.Text, "", TextCompare: false) == 0, "0", txtQty3.Text)), "-"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc3.Text, "", TextCompare: false) == 0, "0", txtDisc3.Text)));
			}
			else
			{
				QtyDiscountConfig += ",0-0";
			}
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

	private void btnProductExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text.Trim(), "", TextCompare: false) == 0) | (Convert.ToDouble(txtQty1.Text.Trim()) <= 0.0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please set configuration first.");
				return;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDisc1.Text.Trim(), "", TextCompare: false) == 0) | (Convert.ToDouble(txtDisc1.Text.Trim()) < 0.0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please set Discount % first.");
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgAddingSelectedProd"), this);
			if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelectionX.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNMissingXProd"));
				return;
			}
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
			tabDiscPopup.SelectTab(1);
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			btnProductCancel_Click(RuntimeHelpers.GetObjectValue(sender), e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
				string discType = Conversions.ToString(11);
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdProductsX.DataSource;
				long discValue = default(long);
				DataTable productListToAppend = new DiscountDAL().GetProductListToAppend(intPKDiscountId, discType, discValue, text);
				if (dataTable.Columns["Discount Category"] == null)
				{
					dataTable.Columns.Add("Discount Category", typeof(string));
				}
				if (dataTable.Columns["RetailPrice"] == null)
				{
					dataTable.Columns.Add("RetailPrice", typeof(double));
				}
				if (dataTable.Columns["IsNegativePrice"] == null)
				{
					dataTable.Columns.Add("IsNegativePrice", typeof(string));
				}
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
						dataRow["Discount"] = 100;
						dataRow["Discount Type"] = 11;
						dataRow["Select Product ItemID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Select Product ItemID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Select Product ItemID"])), 0, productListToAppend.Rows[num2]["Select Product ItemID"].ToString()));
						dataRow["size"] = productListToAppend.Rows[num2]["size"].ToString();
						dataRow["Combination"] = productListToAppend.Rows[num2]["Combination"].ToString();
						dataRow["Product Item Id"] = productListToAppend.Rows[num2]["Product Item Id"].ToString();
						dataRow["Action"] = productListToAppend.Rows[num2]["Action"].ToString();
						dataRow["Discount Product ID"] = RuntimeHelpers.GetObjectValue(Interaction.IIf((productListToAppend.Rows[num2]["Discount Product ID"].ToString().Length == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(productListToAppend.Rows[num2]["Discount Product ID"])), 0, productListToAppend.Rows[num2]["Discount Product ID"].ToString()));
						if (dataTable.Columns["Discount Category"] != null)
						{
							dataRow["Discount Category"] = "Q";
							dataRow["RetailPrice"] = productListToAppend.Rows[num2]["RetailPrice"].ToString();
							dataRow["IsNegativePrice"] = productListToAppend.Rows[num2]["IsNegativePrice"].ToString();
						}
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
				DataTable productList = new DiscountDAL().GetProductList(intPKDiscountId, funFilterReserveText(EnumDiscountValue.Discount_on_Quantity.ToString()).ToString(), 0L, whereClause, "Q");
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
						productList.Rows[num]["Discount"] = 100;
						productList.Rows[num]["SelectMe"] = true;
						productList.Rows[num]["Discount Type"] = 11;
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
			grdProductsX.RootTable.Columns[5].Visible = false;
			grdProductsX.RootTable.Columns[2].Visible = false;
			grdProductsX.RootTable.Columns[7].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[12].Visible = false;
			grdProductsX.RootTable.Columns[11].Visible = false;
			grdProductsX.RootTable.Columns[10].Visible = false;
			grdProductsX.RootTable.Columns[12].Visible = false;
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
			if (grdProductsX.RootTable.Columns.Count == 14)
			{
				grdProductsX.RootTable.Columns[13].Visible = false;
			}
			grdProductsX.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdProductsX.RootTable.Columns[6].HasValueList = true;
			grdProductsX.RootTable.Columns[6].EditType = EditType.NoEdit;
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
			if (intPKDiscountId == 0)
			{
				grdProductsX.RootTable.Columns[13].Visible = false;
				grdProductsX.RootTable.Columns[15].Visible = false;
				grdProductsX.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			}
			grdProductsX.RootTable.Columns[14].EditType = EditType.NoEdit;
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

	private void PoulateProducts()
	{
		try
		{
			grdProductsX.DataSource = null;
			DataTable dataTable = new DiscountDAL().ReadProductListBuyXgetDiscount(intPKDiscountId);
			if (grdProductsX.RecordCount < 1)
			{
				UniqueConstraint constraint = new UniqueConstraint("ProditemID", dataTable.Columns[10], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				grdProductsX.DataSource = dataTable;
				grdProductsX.RetrieveStructure();
				ApplyProductXGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkSelectAllProdinGridX_CheckedChanged(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		Application.DoEvents();
		ModUtlGlobalFunctions.ShowProgressBar("Please wait.....", this);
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
		}
	}

	private void txtQty1_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtQty1.Text.Trim()))
			{
				txtQty1.Text = "0";
				return;
			}
			object obj = txtQty1.Text.Trim();
			if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(obj)) < 0.0)
			{
				txtQty1.Text = "0";
			}
			txtQty2.Text = Conversions.ToString(Convert.ToDouble(txtQty1.Text) + 1.0);
			txtQty2_Leave(RuntimeHelpers.GetObjectValue(sender), e);
			txtQty3.Text = Conversions.ToString(Convert.ToDouble(txtQty2.Text) + 1.0);
			txtQty3_Leave(RuntimeHelpers.GetObjectValue(sender), e);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ChargedTo, "Invoice", TextCompare: false) == 0)
			{
				lblQty1.Text = "Products Get";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 1, TextCompare: false))
			{
				lblQty1.Text = "st Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 2, TextCompare: false))
			{
				lblQty1.Text = "nd Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 3, TextCompare: false))
			{
				lblQty1.Text = "rd Product at";
			}
			else
			{
				lblQty1.Text = "th Product at";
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

	private void txtQty2_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtQty2.Text.Trim()))
			{
				txtQty2.Text = "0";
				return;
			}
			object obj = txtQty2.Text.Trim();
			txtQty3.Text = Conversions.ToString(Convert.ToDouble(RuntimeHelpers.GetObjectValue(obj)) + 1.0);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ChargedTo, "Invoice", TextCompare: false) == 0)
			{
				lblQty2.Text = "products get";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 1, TextCompare: false))
			{
				lblQty2.Text = "st Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 2, TextCompare: false))
			{
				lblQty2.Text = "nd Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, 3, TextCompare: false))
			{
				lblQty2.Text = "rd Product at";
			}
			else
			{
				lblQty2.Text = "th Product at";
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

	private void txtQty3_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtQty3.Text.Trim()))
			{
				txtQty3.Text = "0";
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ChargedTo, "Invoice", TextCompare: false) == 0)
			{
				lblQty3.Text = "products get";
				return;
			}
			object left = txtQty3.Text.Trim();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, 1, TextCompare: false))
			{
				lblQty3.Text = "st Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, 2, TextCompare: false))
			{
				lblQty3.Text = "nd Product at";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, 3, TextCompare: false))
			{
				lblQty3.Text = "rd Product at";
			}
			else
			{
				lblQty3.Text = "th Product at";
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

	private void txtQty3_Layout(object sender, LayoutEventArgs e)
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

	private void TextBox5_Leave(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (!Versioned.IsNumeric(textBox.Text.Trim()))
			{
				textBox.Text = "0";
			}
			if (Convert.ToDouble(textBox.Text) < 0.0)
			{
				textBox.Text = "0";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnNextRow1_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnNextRow1.Text, "+", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty1.Text.Trim(), "", TextCompare: false) == 0)
				{
					txtQty1.Text = "0";
				}
				lblBuy2.Visible = true;
				txtQty2.Visible = true;
				txtQty2.Text = Conversions.ToString(Convert.ToDouble(txtQty1.Text.Trim()) + 1.0);
				txtQty2_Leave(RuntimeHelpers.GetObjectValue(sender), e);
				lblQty2.Visible = true;
				lblDiscPerc2.Visible = true;
				btnNextRow2.Visible = true;
				txtDisc2.Visible = true;
				txtDisc2.Tag = "1";
				btnNextRow1.Text = "-";
				txtDisc2.Focus();
			}
			else
			{
				lblBuy2.Visible = false;
				txtQty2.Visible = false;
				txtQty2.Text = "0";
				lblQty2.Visible = false;
				lblDiscPerc2.Visible = false;
				btnNextRow2.Visible = false;
				txtDisc2.Visible = false;
				txtDisc2.Tag = "0";
				txtDisc2.Text = "0";
				btnNextRow1.Text = "+";
				lblBuy3.Visible = false;
				txtQty3.Visible = false;
				txtQty3.Text = "0";
				lblQty3.Visible = false;
				lblDiscPerc3.Visible = false;
				txtDisc3.Visible = false;
				txtDisc3.Tag = "0";
				txtDisc3.Text = "0";
				btnNextRow2.Text = "+";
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

	private void btnNextRow2_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnNextRow2.Text, "+", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty2.Text.Trim(), "", TextCompare: false) == 0)
				{
					txtQty2.Text = "0";
				}
				lblBuy3.Visible = true;
				txtQty3.Visible = true;
				txtQty3.Text = Conversions.ToString(Convert.ToDouble(txtQty2.Text.Trim()) + 1.0);
				txtQty3_Leave(RuntimeHelpers.GetObjectValue(sender), e);
				lblQty3.Visible = true;
				lblDiscPerc3.Visible = true;
				txtDisc3.Visible = true;
				txtDisc3.Tag = "1";
				btnNextRow2.Text = "-";
				txtDisc3.Focus();
			}
			else
			{
				lblBuy3.Visible = false;
				txtQty3.Visible = false;
				lblQty3.Visible = false;
				lblDiscPerc3.Visible = false;
				txtDisc3.Visible = false;
				txtDisc3.Tag = "0";
				txtDisc3.Text = "0";
				btnNextRow2.Text = "+";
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

	private void txtQty1_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\\b", TextCompare: false) != 0) ? true : false)
			{
				e.Handled = true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), null, "IndexOf", new object[1] { "." }, null, null, null), -1, TextCompare: false)) ? true : false)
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
}
