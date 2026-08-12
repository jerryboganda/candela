using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductCodeHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("pnlQty")]
	private Panel _pnlQty;

	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("txtProductCode")]
	private TextBox _txtProductCode;

	[AccessedThroughProperty("grdHelp")]
	private GridEX _grdHelp;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("btnAdjust")]
	private Button _btnAdjust;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("txtProductGender")]
	private TextBox _txtProductGender;

	[AccessedThroughProperty("btnClearDefaultTemplate")]
	private Button _btnClearDefaultTemplate;

	[AccessedThroughProperty("btnSaveLayout")]
	private Button _btnSaveLayout;

	[AccessedThroughProperty("tabpgAlternateProducts")]
	private TabPage _tabpgAlternateProducts;

	[AccessedThroughProperty("grdAlternateProducts")]
	private GridEX _grdAlternateProducts;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("btnExitHelp2")]
	private Button _btnExitHelp2;

	[AccessedThroughProperty("btnOSK2")]
	private Button _btnOSK2;

	[AccessedThroughProperty("chkImage")]
	private CheckBox _chkImage;

	private DataTable objDT;

	private Process OSK;

	private string currentfocusMainScreen;

	private bool ShopFlag;

	private bool ImageAlreadyPopulated;

	private bool _ApplyLineItemFilter;

	private ComboBox _FilterByLineItemCombo;

	private Keys _ProductHelpKey;

	private Keys _ProductHelpKeyWithAttributes;

	private Keys _SKUHelpKeyWithPackQty;

	private Keys _SKUHelpKey;

	private Keys _SKUShopWiseHelpKey;

	private Keys _SKUShopWiseHelpKeyWithQty;

	private Keys _WhichKeyPressed;

	private Keys _ShowQtyInput;

	private double _Qty;

	private long _LastSelectedSKUID;

	private string _WhereCriteria;

	private bool _RFIDWhere;

	private Keys _LastKeyPressed;

	private bool _SelectedLineItemChanged;

	private Keys _ProductHelpKeyWithAllLineItems;

	private Keys _SKUListWithNestedBarcodes;

	private string _Remarks;

	private bool _EnableMissedSale;

	private bool _RFIDScanned;

	private double _RRP;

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
			KeyEventHandler value3 = txtQty_KeyUp;
			EventHandler value4 = txtQty_GotFocus;
			if (_txtQty != null)
			{
				_txtQty.Enter -= value2;
				_txtQty.KeyDown -= value3;
				_txtQty.GotFocus -= value4;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.Enter += value2;
				_txtQty.KeyDown += value3;
				_txtQty.GotFocus += value4;
			}
		}
	}

	internal virtual Panel pnlQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlQty = value;
		}
	}

	internal virtual Label lblAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdjustment = value;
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
			TabControlCancelEventHandler value2 = TabControl1_Selecting;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting += value2;
			}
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
			EventHandler value2 = txtProductName_Enter;
			KeyEventHandler value3 = txtProductName_KeyUp;
			EventHandler value4 = txtProductName_GotFocus;
			KeyEventHandler value5 = txtProductName_KeyDown;
			if (_txtProductName != null)
			{
				_txtProductName.Enter -= value2;
				_txtProductName.KeyUp -= value3;
				_txtProductName.GotFocus -= value4;
				_txtProductName.KeyDown -= value5;
			}
			_txtProductName = value;
			if (_txtProductName != null)
			{
				_txtProductName.Enter += value2;
				_txtProductName.KeyUp += value3;
				_txtProductName.GotFocus += value4;
				_txtProductName.KeyDown += value5;
			}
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
			KeyEventHandler value2 = txtProductCode_KeyDown;
			KeyEventHandler value3 = txtProductCode_KeyUp;
			EventHandler value4 = txtProductCode_GotFocus;
			EventHandler value5 = txtProductCode_Enter;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyDown -= value2;
				_txtProductCode.KeyUp -= value3;
				_txtProductCode.GotFocus -= value4;
				_txtProductCode.Enter -= value5;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyDown += value2;
				_txtProductCode.KeyUp += value3;
				_txtProductCode.GotFocus += value4;
				_txtProductCode.Enter += value5;
			}
		}
	}

	public virtual GridEX grdHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdHelp_Enter;
			RowActionEventHandler value3 = grdHelp_RowDoubleClick;
			KeyEventHandler value4 = grdHelp_Keydown;
			EventHandler value5 = grdHelp_SelectionChanged;
			EventHandler value6 = grdHelp_SelectionChanged;
			ColumnActionEventHandler value7 = grdHelp_ColumnButtonClick;
			if (_grdHelp != null)
			{
				_grdHelp.Enter -= value2;
				_grdHelp.RowDoubleClick -= value3;
				_grdHelp.KeyDown -= value4;
				_grdHelp.SelectionChanged -= value5;
				_grdHelp.SelectionChanged -= value6;
				_grdHelp.ColumnButtonClick -= value7;
			}
			_grdHelp = value;
			if (_grdHelp != null)
			{
				_grdHelp.Enter += value2;
				_grdHelp.RowDoubleClick += value3;
				_grdHelp.KeyDown += value4;
				_grdHelp.SelectionChanged += value5;
				_grdHelp.SelectionChanged += value6;
				_grdHelp.ColumnButtonClick += value7;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Button btnAdjust
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdjust;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdjust_Click;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click -= value2;
			}
			_btnAdjust = value;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click += value2;
			}
		}
	}

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual TextBox txtProductGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtProductGender_Enter;
			KeyEventHandler value3 = txtProductGender_KeyUp;
			KeyEventHandler value4 = txtProductGender_KeyDown;
			EventHandler value5 = txtProductGender_GotFocus;
			if (_txtProductGender != null)
			{
				_txtProductGender.Enter -= value2;
				_txtProductGender.KeyUp -= value3;
				_txtProductGender.KeyDown -= value4;
				_txtProductGender.GotFocus -= value5;
			}
			_txtProductGender = value;
			if (_txtProductGender != null)
			{
				_txtProductGender.Enter += value2;
				_txtProductGender.KeyUp += value3;
				_txtProductGender.KeyDown += value4;
				_txtProductGender.GotFocus += value5;
			}
		}
	}

	internal virtual Button btnClearDefaultTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearDefaultTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearDefaultTemplate_Click;
			if (_btnClearDefaultTemplate != null)
			{
				_btnClearDefaultTemplate.Click -= value2;
			}
			_btnClearDefaultTemplate = value;
			if (_btnClearDefaultTemplate != null)
			{
				_btnClearDefaultTemplate.Click += value2;
			}
		}
	}

	internal virtual Button btnSaveLayout
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveLayout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSaveLayout != null)
			{
				_btnSaveLayout.Click -= value2;
			}
			_btnSaveLayout = value;
			if (_btnSaveLayout != null)
			{
				_btnSaveLayout.Click += value2;
			}
		}
	}

	internal virtual TabPage tabpgAlternateProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgAlternateProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgAlternateProducts = value;
		}
	}

	public virtual GridEX grdAlternateProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAlternateProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAlternateProducts = value;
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

	internal virtual Button btnExitHelp2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp2 != null)
			{
				_btnExitHelp2.Click -= value2;
			}
			_btnExitHelp2 = value;
			if (_btnExitHelp2 != null)
			{
				_btnExitHelp2.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK2 != null)
			{
				_btnOSK2.Click -= value2;
			}
			_btnOSK2 = value;
			if (_btnOSK2 != null)
			{
				_btnOSK2.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkImage_CheckedChanged;
			if (_chkImage != null)
			{
				_chkImage.CheckedChanged -= value2;
			}
			_chkImage = value;
			if (_chkImage != null)
			{
				_chkImage.CheckedChanged += value2;
			}
		}
	}

	public bool ApplyLineItemFilter
	{
		get
		{
			return _ApplyLineItemFilter;
		}
		set
		{
			_ApplyLineItemFilter = value;
		}
	}

	public ComboBox FilterByLineItemCombo
	{
		get
		{
			return _FilterByLineItemCombo;
		}
		set
		{
			_FilterByLineItemCombo = value;
		}
	}

	public Keys ProductHelpKey
	{
		get
		{
			return _ProductHelpKey;
		}
		set
		{
			_ProductHelpKey = value;
		}
	}

	public Keys ProductHelpKeyWithAttributes
	{
		get
		{
			return _ProductHelpKeyWithAttributes;
		}
		set
		{
			_ProductHelpKeyWithAttributes = value;
		}
	}

	public Keys SKUHelpKeyWithPackQty
	{
		get
		{
			return _SKUHelpKeyWithPackQty;
		}
		set
		{
			_SKUHelpKeyWithPackQty = value;
		}
	}

	public Keys SKUHelpKey
	{
		get
		{
			return _SKUHelpKey;
		}
		set
		{
			_SKUHelpKey = value;
		}
	}

	public Keys SKUShopWiseHelpKey
	{
		get
		{
			return _SKUShopWiseHelpKey;
		}
		set
		{
			_SKUShopWiseHelpKey = value;
		}
	}

	public Keys SKUShopWiseHelpKeyWithQty
	{
		get
		{
			return _SKUShopWiseHelpKeyWithQty;
		}
		set
		{
			_SKUShopWiseHelpKeyWithQty = value;
		}
	}

	public Keys WhichKeyPressed
	{
		get
		{
			return _WhichKeyPressed;
		}
		set
		{
			_WhichKeyPressed = value;
		}
	}

	public Keys ShowQtyInput
	{
		get
		{
			return _ShowQtyInput;
		}
		set
		{
			_ShowQtyInput = value;
		}
	}

	public double Qty => _Qty;

	public long LastSelectedSKUID
	{
		get
		{
			return _LastSelectedSKUID;
		}
		set
		{
			_LastSelectedSKUID = value;
		}
	}

	public string WhereCriteria
	{
		set
		{
			_WhereCriteria = value;
		}
	}

	public bool RFIDWhere
	{
		get
		{
			return _RFIDWhere;
		}
		set
		{
			_RFIDWhere = value;
		}
	}

	public Keys LastKeyPressed
	{
		get
		{
			return _LastKeyPressed;
		}
		set
		{
			_LastKeyPressed = value;
		}
	}

	public bool SelectedLineItemChanged
	{
		get
		{
			return _SelectedLineItemChanged;
		}
		set
		{
			_SelectedLineItemChanged = value;
		}
	}

	public Keys ProductHelpKeyWithAllLineItems
	{
		get
		{
			return _ProductHelpKeyWithAllLineItems;
		}
		set
		{
			_ProductHelpKeyWithAllLineItems = value;
		}
	}

	public Keys SKUListWithNestedBarcodes
	{
		get
		{
			return _SKUListWithNestedBarcodes;
		}
		set
		{
			_SKUListWithNestedBarcodes = value;
		}
	}

	public string Remarks => _Remarks;

	public bool EnableMissedSale
	{
		get
		{
			return _EnableMissedSale;
		}
		set
		{
			_EnableMissedSale = value;
		}
	}

	public bool RFIDScanned
	{
		get
		{
			return _RFIDScanned;
		}
		set
		{
			_RFIDScanned = value;
		}
	}

	public double RRP
	{
		get
		{
			return _RRP;
		}
		set
		{
			_RRP = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event EventHandler ProductSelected;

	[method: DebuggerNonUserCode]
	public event EventHandler MissedSaleProductSelected;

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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProductCodeHelp));
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.chkImage = new System.Windows.Forms.CheckBox();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.btnClearDefaultTemplate = new System.Windows.Forms.Button();
		this.btnSaveLayout = new System.Windows.Forms.Button();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.txtProductGender = new System.Windows.Forms.TextBox();
		this.pnlQty = new System.Windows.Forms.Panel();
		this.lblAdjustment = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnAdjust = new System.Windows.Forms.Button();
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.txtProductCode = new System.Windows.Forms.TextBox();
		this.grdHelp = new Janus.Windows.GridEX.GridEX();
		this.tabpgAlternateProducts = new System.Windows.Forms.TabPage();
		this.btnExitHelp2 = new System.Windows.Forms.Button();
		this.btnOSK2 = new System.Windows.Forms.Button();
		this.grdAlternateProducts = new Janus.Windows.GridEX.GridEX();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.pnlQty.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).BeginInit();
		this.tabpgAlternateProducts.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAlternateProducts).BeginInit();
		this.SuspendLayout();
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.tabpgAlternateProducts);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(957, 661);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabControl1.TabStop = false;
		this.TabPage1.Controls.Add(this.chkImage);
		this.TabPage1.Controls.Add(this.btnExitHelp);
		this.TabPage1.Controls.Add(this.btnOSK);
		this.TabPage1.Controls.Add(this.btnClearDefaultTemplate);
		this.TabPage1.Controls.Add(this.btnSaveLayout);
		this.TabPage1.Controls.Add(this.FlowLayoutPanel1);
		this.TabPage1.Controls.Add(this.btnRefresh);
		this.TabPage1.Controls.Add(this.btnAdjust);
		this.TabPage1.Controls.Add(this.txtProductName);
		this.TabPage1.Controls.Add(this.txtProductCode);
		this.TabPage1.Controls.Add(this.grdHelp);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(949, 635);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Product Code Help";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.chkImage.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkImage.BackColor = System.Drawing.Color.Gainsboro;
		this.chkImage.Image = Candela.My.Resources.Resources.Img;
		System.Windows.Forms.CheckBox checkBox = this.chkImage;
		location = new System.Drawing.Point(597, 8);
		checkBox.Location = location;
		this.chkImage.Name = "chkImage";
		System.Windows.Forms.CheckBox checkBox2 = this.chkImage;
		size = new System.Drawing.Size(38, 38);
		checkBox2.Size = size;
		this.chkImage.TabIndex = 12;
		this.chkImage.UseVisualStyleBackColor = false;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(903, 8);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 11;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(789, 8);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 10;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.btnClearDefaultTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnClearDefaultTemplate.Image = (System.Drawing.Image)resources.GetObject("btnClearDefaultTemplate.Image");
		System.Windows.Forms.Button button5 = this.btnClearDefaultTemplate;
		location = new System.Drawing.Point(635, 8);
		button5.Location = location;
		this.btnClearDefaultTemplate.Name = "btnClearDefaultTemplate";
		System.Windows.Forms.Button button6 = this.btnClearDefaultTemplate;
		size = new System.Drawing.Size(38, 38);
		button6.Size = size;
		this.btnClearDefaultTemplate.TabIndex = 9;
		this.btnClearDefaultTemplate.TabStop = false;
		this.btnClearDefaultTemplate.Tag = "HideText";
		this.btnClearDefaultTemplate.Text = " ";
		this.btnClearDefaultTemplate.UseVisualStyleBackColor = true;
		this.btnSaveLayout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSaveLayout.BackColor = System.Drawing.Color.Transparent;
		this.btnSaveLayout.Image = (System.Drawing.Image)resources.GetObject("btnSaveLayout.Image");
		System.Windows.Forms.Button button7 = this.btnSaveLayout;
		location = new System.Drawing.Point(673, 8);
		button7.Location = location;
		this.btnSaveLayout.Name = "btnSaveLayout";
		System.Windows.Forms.Button button8 = this.btnSaveLayout;
		size = new System.Drawing.Size(38, 38);
		button8.Size = size;
		this.btnSaveLayout.TabIndex = 8;
		this.btnSaveLayout.TabStop = false;
		this.btnSaveLayout.Tag = "HideText";
		this.btnSaveLayout.Text = " ";
		this.btnSaveLayout.UseVisualStyleBackColor = false;
		this.FlowLayoutPanel1.Controls.Add(this.txtProductGender);
		this.FlowLayoutPanel1.Controls.Add(this.pnlQty);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(311, 8);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(270, 38);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 7;
		System.Windows.Forms.TextBox textBox = this.txtProductGender;
		location = new System.Drawing.Point(3, 3);
		textBox.Location = location;
		this.txtProductGender.MaxLength = 50;
		this.txtProductGender.Name = "txtProductGender";
		System.Windows.Forms.TextBox textBox2 = this.txtProductGender;
		size = new System.Drawing.Size(155, 20);
		textBox2.Size = size;
		this.txtProductGender.TabIndex = 1;
		this.txtProductGender.Visible = false;
		this.pnlQty.Controls.Add(this.lblAdjustment);
		this.pnlQty.Controls.Add(this.txtQty);
		System.Windows.Forms.Panel panel = this.pnlQty;
		location = new System.Drawing.Point(164, 3);
		panel.Location = location;
		this.pnlQty.Name = "pnlQty";
		System.Windows.Forms.Panel panel2 = this.pnlQty;
		size = new System.Drawing.Size(103, 35);
		panel2.Size = size;
		this.pnlQty.TabIndex = 2;
		this.pnlQty.Visible = false;
		this.lblAdjustment.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblAdjustment;
		location = new System.Drawing.Point(2, 3);
		label.Location = location;
		this.lblAdjustment.Name = "lblAdjustment";
		System.Windows.Forms.Label label2 = this.lblAdjustment;
		size = new System.Drawing.Size(38, 25);
		label2.Size = size;
		this.lblAdjustment.TabIndex = 0;
		this.lblAdjustment.Text = "Qty";
		System.Windows.Forms.TextBox textBox3 = this.txtQty;
		location = new System.Drawing.Point(43, 1);
		textBox3.Location = location;
		this.txtQty.MaxLength = 50;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox4 = this.txtQty;
		size = new System.Drawing.Size(53, 20);
		textBox4.Size = size;
		this.txtQty.TabIndex = 1;
		this.txtQty.Text = "1";
		this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnRefresh.ImageIndex = 3;
		this.btnRefresh.ImageList = this.ImageList1;
		System.Windows.Forms.Button button9 = this.btnRefresh;
		location = new System.Drawing.Point(711, 8);
		button9.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button10 = this.btnRefresh;
		size = new System.Drawing.Size(38, 38);
		button10.Size = size;
		this.btnRefresh.TabIndex = 5;
		this.btnRefresh.TabStop = false;
		this.btnRefresh.Tag = "HideText";
		this.btnRefresh.Text = " ";
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "");
		this.ImageList1.Images.SetKeyName(1, "");
		this.ImageList1.Images.SetKeyName(2, "");
		this.ImageList1.Images.SetKeyName(3, "REFRESH.ICO");
		this.btnAdjust.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnAdjust.ImageIndex = 0;
		this.btnAdjust.ImageList = this.ImageList1;
		System.Windows.Forms.Button button11 = this.btnAdjust;
		location = new System.Drawing.Point(750, 8);
		button11.Location = location;
		this.btnAdjust.Name = "btnAdjust";
		System.Windows.Forms.Button button12 = this.btnAdjust;
		size = new System.Drawing.Size(38, 38);
		button12.Size = size;
		this.btnAdjust.TabIndex = 4;
		this.btnAdjust.TabStop = false;
		this.btnAdjust.Tag = "HideText";
		this.btnAdjust.Text = " ";
		this.btnAdjust.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtProductName;
		location = new System.Drawing.Point(142, 11);
		textBox5.Location = location;
		this.txtProductName.MaxLength = 50;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox6 = this.txtProductName;
		size = new System.Drawing.Size(167, 20);
		textBox6.Size = size;
		this.txtProductName.TabIndex = 1;
		System.Windows.Forms.TextBox textBox7 = this.txtProductCode;
		location = new System.Drawing.Point(4, 11);
		textBox7.Location = location;
		this.txtProductCode.MaxLength = 50;
		this.txtProductCode.Name = "txtProductCode";
		System.Windows.Forms.TextBox textBox8 = this.txtProductCode;
		size = new System.Drawing.Size(135, 20);
		textBox8.Size = size;
		this.txtProductCode.TabIndex = 0;
		this.grdHelp.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdHelp.AlternatingColors = true;
		this.grdHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdHelp.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdHelp.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdHelp.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdHelp.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHelp.GroupByBoxVisible = false;
		this.grdHelp.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdHelp;
		location = new System.Drawing.Point(4, 64);
		gridEX.Location = location;
		this.grdHelp.Name = "grdHelp";
		this.grdHelp.RecordNavigator = true;
		this.grdHelp.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdHelp;
		size = new System.Drawing.Size(936, 568);
		gridEX2.Size = size;
		this.grdHelp.TabIndex = 3;
		this.grdHelp.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHelp.TabStop = false;
		this.grdHelp.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.tabpgAlternateProducts.Controls.Add(this.btnExitHelp2);
		this.tabpgAlternateProducts.Controls.Add(this.btnOSK2);
		this.tabpgAlternateProducts.Controls.Add(this.grdAlternateProducts);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgAlternateProducts;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgAlternateProducts.Name = "tabpgAlternateProducts";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgAlternateProducts;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tabpgAlternateProducts;
		size = new System.Drawing.Size(949, 635);
		tabPage6.Size = size;
		this.tabpgAlternateProducts.TabIndex = 1;
		this.tabpgAlternateProducts.Text = "Alternate Products";
		this.tabpgAlternateProducts.UseVisualStyleBackColor = true;
		this.btnExitHelp2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnExitHelp2;
		location = new System.Drawing.Point(906, 5);
		button13.Location = location;
		this.btnExitHelp2.Name = "btnExitHelp2";
		System.Windows.Forms.Button button14 = this.btnExitHelp2;
		size = new System.Drawing.Size(40, 38);
		button14.Size = size;
		this.btnExitHelp2.TabIndex = 13;
		this.btnExitHelp2.UseVisualStyleBackColor = true;
		this.btnOSK2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnOSK2;
		location = new System.Drawing.Point(790, 5);
		button15.Location = location;
		this.btnOSK2.Name = "btnOSK2";
		System.Windows.Forms.Button button16 = this.btnOSK2;
		size = new System.Drawing.Size(111, 38);
		button16.Size = size;
		this.btnOSK2.TabIndex = 12;
		this.btnOSK2.UseVisualStyleBackColor = true;
		this.grdAlternateProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAlternateProducts.AlternatingColors = true;
		this.grdAlternateProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAlternateProducts.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdAlternateProducts.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAlternateProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAlternateProducts.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAlternateProducts.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAlternateProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAlternateProducts.GroupByBoxVisible = false;
		this.grdAlternateProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAlternateProducts;
		location = new System.Drawing.Point(6, 47);
		gridEX3.Location = location;
		this.grdAlternateProducts.Name = "grdAlternateProducts";
		this.grdAlternateProducts.RecordNavigator = true;
		this.grdAlternateProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAlternateProducts;
		size = new System.Drawing.Size(940, 585);
		gridEX4.Size = size;
		this.grdAlternateProducts.TabIndex = 4;
		this.grdAlternateProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAlternateProducts.TabStop = false;
		this.grdAlternateProducts.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		size = new System.Drawing.Size(957, 661);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductCodeHelp";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Product Code Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.pnlQty.ResumeLayout(false);
		this.pnlQty.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdHelp).EndInit();
		this.tabpgAlternateProducts.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAlternateProducts).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdHelp.RootTable.Columns.Contains("Record Missed Sale"))
			{
				grdHelp.RootTable.Columns.Remove("Record Missed Sale");
			}
			if (grdHelp.RootTable.Columns.Contains("Load"))
			{
				grdHelp.RootTable.Columns.Remove("Load");
			}
			bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"));
			bool flag2 = false;
			try
			{
				flag2 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("RRP_Steve"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				flag2 = false;
				ProjectData.ClearProjectError();
			}
			if (flag2)
			{
				grdHelp.RootTable.Columns[37].Visible = true;
			}
			else
			{
				grdHelp.RootTable.Columns[37].Visible = false;
			}
			grdHelp.RootTable.Columns[0].Visible = false;
			grdHelp.RootTable.Columns[1].Visible = false;
			grdHelp.RootTable.Columns[5].Visible = false;
			grdHelp.RootTable.Columns[2].Visible = false;
			grdHelp.RootTable.Columns[3].Visible = false;
			grdHelp.RootTable.Columns[9].Visible = false;
			grdHelp.RootTable.Columns[11].Visible = false;
			grdHelp.RootTable.Columns[10].Visible = false;
			grdHelp.RootTable.Columns[12].Visible = false;
			grdHelp.RootTable.Columns[14].Visible = false;
			grdHelp.RootTable.Columns[4].Visible = false;
			grdHelp.RootTable.Columns[13].Visible = false;
			grdHelp.RootTable.Columns[15].Visible = false;
			grdHelp.RootTable.Columns[8].Visible = false;
			grdHelp.RootTable.Columns[17].Visible = false;
			grdHelp.RootTable.Columns[18].Visible = false;
			grdHelp.RootTable.Columns[16].Visible = false;
			grdHelp.RootTable.Columns[23].Visible = false;
			grdHelp.RootTable.Columns[19].Visible = false;
			grdHelp.RootTable.Columns[20].Visible = false;
			grdHelp.RootTable.Columns[22].Visible = false;
			grdHelp.RootTable.Columns[21].Visible = false;
			grdHelp.RootTable.Columns[29].Visible = false;
			grdHelp.RootTable.Columns[30].Visible = false;
			grdHelp.RootTable.Columns[31].Visible = false;
			grdHelp.RootTable.Columns[32].Visible = false;
			grdHelp.RootTable.Columns[36].Visible = false;
			grdHelp.RootTable.Columns[24].Visible = false;
			grdHelp.RootTable.Columns[25].Visible = false;
			grdHelp.RootTable.Columns[6].Width = 125;
			grdHelp.RootTable.Columns[0].FormatString = "";
			grdHelp.RootTable.Columns[1].FormatString = "";
			grdHelp.RootTable.Columns[2].FormatString = "";
			grdHelp.RootTable.Columns[9].FormatString = "";
			grdHelp.RootTable.Columns[3].FormatString = "";
			grdHelp.RootTable.Columns[11].FormatString = "";
			grdHelp.RootTable.Columns[4].FormatString = "";
			grdHelp.RootTable.Columns[5].FormatString = "";
			grdHelp.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdHelp.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdHelp.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdHelp.RootTable.Columns[19].FormatString = "";
			grdHelp.RootTable.Columns[20].FormatString = "";
			grdHelp.RootTable.Columns[21].FormatString = "";
			grdHelp.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdHelp.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdHelp.RootTable.Columns[26].Visible = false;
			grdHelp.RootTable.Columns[28].Visible = false;
			grdHelp.RootTable.Columns[27].Visible = false;
			grdHelp.RootTable.Columns[34].Visible = false;
			grdHelp.RootTable.Columns[34].FormatString = "";
			grdHelp.RootTable.Columns[35].Visible = false;
			grdHelp.RootTable.Columns[35].FormatString = "";
			checked
			{
				int num = grdHelp.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (grdHelp.RootTable.Columns[num2].Visible)
					{
						grdHelp.RootTable.Columns[num2].FilterEditType = FilterEditType.Combo;
					}
					num2++;
				}
				grdHelp.RootTable.Columns[7].Width = 330;
				if (WhichKeyPressed == SKUHelpKey)
				{
					if (!flag)
					{
						grdHelp.RootTable.Columns[10].Visible = true;
						grdHelp.RootTable.Columns[12].Visible = true;
						grdHelp.RootTable.Columns[10].Width = 90;
						grdHelp.RootTable.Columns[12].Width = 90;
					}
					grdHelp.RootTable.Columns[7].Width = 330;
					grdHelp.RootTable.Columns[13].Visible = true;
					Application.DoEvents();
					int length = Enum.GetValues(typeof(global::Utility.Utility.EnumProductHelp)).Length;
					int num5 = grdHelp.RootTable.Columns.Count - 1;
					int num6 = length;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							grdHelp.RootTable.Columns[num6].Visible = false;
							num6++;
							continue;
						}
						break;
					}
				}
				else if ((WhichKeyPressed == SKUShopWiseHelpKey) | (WhichKeyPressed == SKUShopWiseHelpKeyWithQty))
				{
					if (!flag)
					{
						grdHelp.RootTable.Columns[10].Visible = true;
						grdHelp.RootTable.Columns[12].Visible = true;
						grdHelp.RootTable.Columns[9].Width = 90;
						grdHelp.RootTable.Columns[11].Width = 90;
					}
					grdHelp.RootTable.Columns[13].Visible = true;
					if (ModUtlVariables.gObjUserInfo.RestrictPOSCustomerEntry)
					{
						grdHelp.RootTable.Columns[15].Visible = false;
					}
					else
					{
						grdHelp.RootTable.Columns[15].Visible = true;
					}
					grdHelp.RootTable.Columns[7].Width = 230;
					int length2 = Enum.GetValues(typeof(global::Utility.Utility.EnumProductHelp)).Length;
					int num8 = grdHelp.RootTable.Columns.Count - 1;
					int num9 = length2;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 <= num4)
						{
							grdHelp.RootTable.Columns[num9].Visible = true;
							if (Operators.CompareString(grdHelp.RootTable.Columns[num9].Key, "Pack Price", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdHelp.RootTable.Columns[num9].CellStyle.BackColor = Color.Aqua;
							}
							if (Operators.CompareString(grdHelp.RootTable.Columns[num9].Key, "Pack Units", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdHelp.RootTable.Columns[num9].CellStyle.BackColor = Color.Pink;
							}
							if (Operators.CompareString(grdHelp.RootTable.Columns[num9].Key, "Pack Qty", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdHelp.RootTable.Columns[num9].CellStyle.BackColor = Color.Pink;
							}
							if (Operators.CompareString(grdHelp.RootTable.Columns[num9].Key, global::Utility.Utility.GetSystemConfigurationValue("Product Gender"), TextCompare: false) == 0)
							{
							}
							num9++;
							continue;
						}
						break;
					}
				}
				else if (WhichKeyPressed == SKUHelpKeyWithPackQty)
				{
					if (!flag)
					{
						grdHelp.RootTable.Columns[10].Visible = true;
						grdHelp.RootTable.Columns[12].Visible = true;
						grdHelp.RootTable.Columns[9].Width = 90;
						grdHelp.RootTable.Columns[11].Width = 90;
					}
					grdHelp.RootTable.Columns[13].Visible = true;
					if (ModUtlVariables.gObjUserInfo.RestrictPOSCustomerEntry)
					{
						grdHelp.RootTable.Columns[15].Visible = false;
					}
					else
					{
						grdHelp.RootTable.Columns[15].Visible = true;
					}
					grdHelp.RootTable.Columns[7].Width = 230;
					int length3 = Enum.GetValues(typeof(global::Utility.Utility.EnumProductHelp)).Length;
					int num11 = grdHelp.RootTable.Columns.Count - 1;
					int num12 = length3;
					while (true)
					{
						int num13 = num12;
						int num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						grdHelp.RootTable.Columns[num12].Visible = true;
						if (Operators.CompareString(grdHelp.RootTable.Columns[num12].Key, "Pack Price", TextCompare: false) == 0)
						{
							grdHelp.RootTable.Columns[num12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
							grdHelp.RootTable.Columns[num12].CellStyle.BackColor = Color.Aqua;
						}
						if (Operators.CompareString(grdHelp.RootTable.Columns[num12].Key, "Pack Units", TextCompare: false) == 0)
						{
							grdHelp.RootTable.Columns[num12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdHelp.RootTable.Columns[num12].CellStyle.BackColor = Color.Pink;
						}
						if (Operators.CompareString(grdHelp.RootTable.Columns[num12].Key, "Pack Qty", TextCompare: false) == 0)
						{
							grdHelp.RootTable.Columns[num12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdHelp.RootTable.Columns[num12].CellStyle.BackColor = Color.Pink;
						}
						num12++;
					}
					if (EnableMissedSale)
					{
						grdHelp.RootTable.Columns.Add("Record Missed Sale", ColumnType.Text);
						grdHelp.RootTable.Columns["Record Missed Sale"].Selectable = true;
						grdHelp.RootTable.Columns["Record Missed Sale"].ButtonStyle = ButtonStyle.ButtonCell;
						grdHelp.RootTable.Columns["Record Missed Sale"].ButtonDisplayMode = CellButtonDisplayMode.Always;
						grdHelp.RootTable.Columns["Record Missed Sale"].ButtonText = "Record Missed Sale";
						grdHelp.RootTable.Columns["Record Missed Sale"].Visible = true;
						grdHelp.RootTable.Columns["Record Missed Sale"].Width = 120;
					}
				}
				else if (WhichKeyPressed == ProductHelpKeyWithAttributes)
				{
					grdHelp.RootTable.Columns[7].Width = 230;
					int length4 = Enum.GetValues(typeof(global::Utility.Utility.EnumProductHelp)).Length;
					int num14 = grdHelp.RootTable.Columns.Count - 1;
					int num15 = length4;
					while (true)
					{
						int num16 = num15;
						int num4 = num14;
						if (num16 <= num4)
						{
							grdHelp.RootTable.Columns[num15].Visible = true;
							if (Operators.CompareString(grdHelp.RootTable.Columns[num15].Key, "Pack Price", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
								grdHelp.RootTable.Columns[num15].CellStyle.BackColor = Color.Aqua;
							}
							if (Operators.CompareString(grdHelp.RootTable.Columns[num15].Key, "Pack Units", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdHelp.RootTable.Columns[num15].CellStyle.BackColor = Color.Pink;
							}
							if (Operators.CompareString(grdHelp.RootTable.Columns[num15].Key, "Pack Qty", TextCompare: false) == 0)
							{
								grdHelp.RootTable.Columns[num15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
								grdHelp.RootTable.Columns[num15].CellStyle.BackColor = Color.Pink;
							}
							num15++;
							continue;
						}
						break;
					}
				}
				else if (WhichKeyPressed == _SKUListWithNestedBarcodes)
				{
					if (!flag)
					{
						grdHelp.RootTable.Columns[10].Visible = true;
						grdHelp.RootTable.Columns[12].Visible = true;
						grdHelp.RootTable.Columns[10].Width = 90;
						grdHelp.RootTable.Columns[12].Width = 90;
					}
					grdHelp.RootTable.Columns[7].Width = 330;
					grdHelp.RootTable.Columns[13].Visible = true;
					grdHelp.RootTable.Columns[26].Visible = true;
					int length5 = Enum.GetValues(typeof(global::Utility.Utility.EnumProductHelp)).Length;
					int num17 = grdHelp.RootTable.Columns.Count - 1;
					int num18 = length5;
					while (true)
					{
						int num19 = num18;
						int num4 = num17;
						if (num19 > num4)
						{
							break;
						}
						grdHelp.RootTable.Columns[num18].Visible = true;
						if (Operators.CompareString(grdHelp.RootTable.Columns[num18].Key, "Pack Qty", TextCompare: false) == 0)
						{
							grdHelp.RootTable.Columns[num18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
							grdHelp.RootTable.Columns[num18].CellStyle.BackColor = Color.Pink;
						}
						num18++;
					}
				}
				try
				{
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ProductAttributeSequence");
					if ((systemConfigurationValue.Contains("12") && ModUtlVariables.gObjUserInfo.IsCostUser) ? true : false)
					{
						grdHelp.RootTable.Columns[14].Visible = true;
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				grdHelp.RootTable.Columns[33].Visible = false;
				grdHelp.RootTable.Columns[33].FormatString = string.Empty;
				grdHelp.TotalRow = InheritableBoolean.True;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdHelp.Name, grdHelp, Conversions.ToString((int)WhichKeyPressed));
			bool flag3 = false;
			bool flag4 = false;
			foreach (GridEXFormatCondition formatCondition in grdHelp.RootTable.FormatConditions)
			{
				if (Operators.CompareString(formatCondition.Key, "BlockedProducts", TextCompare: false) == 0)
				{
					flag3 = true;
				}
				else if (Operators.CompareString(formatCondition.Key, "Narcotics", TextCompare: false) == 0)
				{
					flag4 = true;
				}
			}
			if (!flag4)
			{
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("BussinessType");
				string systemConfigurationValue3 = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
				if ((Operators.CompareString(systemConfigurationValue2.ToUpper(), "PHARMACY", TextCompare: false) == 0 && grdHelp.RootTable.Columns.Contains(systemConfigurationValue3)) ? true : false)
				{
					GridEXFormatCondition gridEXFormatCondition2 = new GridEXFormatCondition();
					gridEXFormatCondition2.Key = "Narcotics";
					gridEXFormatCondition2.Column = grdHelp.RootTable.Columns[systemConfigurationValue3];
					gridEXFormatCondition2.ConditionOperator = ConditionOperator.NotIsEmpty;
					gridEXFormatCondition2.FormatStyle.ForeColor = Color.DarkGreen;
					grdHelp.RootTable.FormatConditions.Add(gridEXFormatCondition2);
				}
			}
			if (!flag3)
			{
				GridEXFormatCondition gridEXFormatCondition3 = new GridEXFormatCondition();
				gridEXFormatCondition3.Key = "BlockedProducts";
				gridEXFormatCondition3.Column = grdHelp.RootTable.Columns[34];
				gridEXFormatCondition3.ConditionOperator = ConditionOperator.NotIsEmpty;
				gridEXFormatCondition3.FormatStyle.ForeColor = Color.Red;
				grdHelp.RootTable.FormatConditions.Add(gridEXFormatCondition3);
			}
			if (!grdHelp.RootTable.Columns.Contains("Load"))
			{
				grdHelp.RootTable.Columns.Add("Load", ColumnType.Text);
			}
			grdHelp.RootTable.Columns["Load"].Selectable = true;
			grdHelp.RootTable.Columns["Load"].ButtonStyle = ButtonStyle.ButtonCell;
			grdHelp.RootTable.Columns["Load"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdHelp.RootTable.Columns["Load"].ButtonText = "Load";
			grdHelp.RootTable.Columns["Load"].Visible = true;
			grdHelp.RootTable.Columns["Load"].Width = 120;
			grdHelp.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdHelp.RootTable.RowHeight = 40;
			grdHelp.HeaderFormatStyle.FontSize = 13f;
			grdHelp.RootTable.Columns[39].Visible = false;
			try
			{
				grdHelp.RootTable.Columns[40].Visible = false;
				if (chkImage.Checked)
				{
					grdHelp.RootTable.Columns["Pic"].Visible = true;
					grdHelp.RootTable.RowHeight = 90;
					Size boundImageSize = new Size(90, 90);
					grdHelp.RootTable.Columns["Pic"].BoundImageSize = boundImageSize;
				}
				else
				{
					grdHelp.RootTable.Columns["Pic"].Visible = false;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
	}

	private void frmProductCodeHelp_Activated(object sender, EventArgs e)
	{
		try
		{
			Visible = true;
			Application.DoEvents();
			txtQty.Text = Strings.Format(Math.Round(1m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0)
			{
				txtProductCode.Focus();
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) == 0)
			{
				txtProductName.Focus();
			}
			else
			{
				txtProductCode.Focus();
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

	private void frmProductCodeHelp_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
		Hide();
	}

	private void frmProductCodeHelp_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				if (OSK != null)
				{
					if (!OSK.HasExited)
					{
						OSK.Kill();
					}
					else
					{
						Tag = null;
						ProductSelected?.Invoke(null, null);
					}
				}
				else
				{
					Tag = null;
					ProductSelected?.Invoke(null, null);
				}
				Tag = null;
				_Qty = 0.0;
			}
			else if (e.Control & (e.KeyCode == Keys.R))
			{
				btnRefresh.PerformClick();
			}
			else
			{
				if (e.KeyCode != Keys.F4 || !grdHelp.RootTable.Columns.Contains("Record Missed Sale"))
				{
					return;
				}
				if (Operators.CompareString(TabControl1.SelectedTab.Name, tabpgAlternateProducts.Name, TextCompare: false) == 0)
				{
					if (grdAlternateProducts.RootTable.Columns["Record Missed Sale"].Visible)
					{
						MissedSalesPopup();
					}
				}
				else
				{
					MissedSalesPopup();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public frmProductCodeHelp()
	{
		base.Load += frmProductCodeHelp_Load;
		base.Activated += frmProductCodeHelp_Activated;
		base.FormClosing += frmProductCodeHelp_FormClosing;
		base.KeyDown += frmProductCodeHelp_KeyDown;
		base.Move += frmProductCodeHelp_Move;
		__ENCAddToList(this);
		objDT = null;
		currentfocusMainScreen = string.Empty;
		ShopFlag = false;
		ImageAlreadyPopulated = false;
		_ProductHelpKey = Keys.None;
		_ProductHelpKeyWithAttributes = Keys.None;
		_LastSelectedSKUID = 0L;
		_WhereCriteria = "";
		_RFIDWhere = false;
		_SelectedLineItemChanged = true;
		_ProductHelpKeyWithAllLineItems = Keys.None;
		_SKUListWithNestedBarcodes = Keys.None;
		_Remarks = string.Empty;
		_EnableMissedSale = false;
		_RFIDScanned = true;
		_RRP = 0.0;
		InitializeComponent();
	}

	private void frmProductCodeHelp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		txtProductCode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtProductName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtProductGender.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtQty.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblAdjustment.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
		btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
		btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
		btnExitHelp2.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
		btnOSK2.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
		btnOSK2.BackgroundImageLayout = ImageLayout.Stretch;
		pnlQty.Visible = false;
		txtProductGender.Visible = false;
		StartPosition = FormStartPosition.CenterScreen;
		if ((ModUtlVariables.gintProductHelpLeftLocation > 0) | (ModUtlVariables.gintProductHelpTopLocation > 0))
		{
			StartPosition = FormStartPosition.Manual;
			Left = ModUtlVariables.gintProductHelpLeftLocation;
			Top = ModUtlVariables.gintProductHelpTopLocation;
		}
		Tag = null;
		_Qty = 0.0;
		txtProductCode.SelectAll();
		txtProductName.SelectAll();
		TabControl1.TabPages.Remove(tabpgAlternateProducts);
		if ((WhichKeyPressed == SKUHelpKeyWithPackQty && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0) ? true : false)
		{
			TabControl1.TabPages.Add(tabpgAlternateProducts);
		}
		if (!_SelectedLineItemChanged)
		{
			if (_LastKeyPressed == _WhichKeyPressed)
			{
				if (WhichKeyPressed == SKUHelpKeyWithPackQty)
				{
					pnlQty.Visible = true;
				}
				else
				{
					pnlQty.Visible = false;
					txtProductGender.Visible = false;
				}
				if (WhichKeyPressed == SKUShopWiseHelpKeyWithQty)
				{
					pnlQty.Visible = true;
				}
				else if (WhichKeyPressed != SKUHelpKeyWithPackQty)
				{
					pnlQty.Visible = false;
				}
				try
				{
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableStockRefreshOnSales"), "True", TextCompare: false) == 0 && ((WhichKeyPressed == SKUHelpKeyWithPackQty) | (WhichKeyPressed == SKUShopWiseHelpKey) | (WhichKeyPressed == SKUShopWiseHelpKeyWithQty)))
					{
						if (ModUtlVariables.RefreshStockOnF5)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
							grdHelp.DataSource = objDT;
							ModUtlVariables.RefreshStockOnF5 = false;
						}
						else if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				ApplyGridSettings();
				frmProductCodeHelp_Activated(this, e);
				return;
			}
		}
		else
		{
			txtProductCode.Text = "";
			txtProductName.Text = "";
		}
		_SelectedLineItemChanged = false;
		string text = "";
		if (_ApplyLineItemFilter)
		{
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Line Item ID] ='", _FilterByLineItemCombo.SelectedValue), "'"));
		}
		if ((WhichKeyPressed == _ProductHelpKeyWithAllLineItems) | (WhichKeyPressed == _ProductHelpKeyWithAttributes))
		{
			text = string.Empty;
		}
		if (WhichKeyPressed == _ProductHelpKeyWithAttributes)
		{
			txtProductCode.Visible = false;
			txtProductName.Visible = false;
		}
		else
		{
			txtProductCode.Visible = true;
			txtProductName.Visible = true;
		}
		if (txtProductCode.Text.Trim().Length > 0)
		{
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Trim().Length > 0, " AND ", "")), " [Product Code] Like '"), txtProductCode.Text), "%'"));
		}
		if (txtProductName.Text.Trim().Length > 0)
		{
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Trim().Length > 0, " AND ", "")), " [Product Name] Like '"), txtProductName.Text), "%'"));
		}
		if (RFIDWhere)
		{
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Trim().Length > 0, " AND ", "")), " [RFIDProduct] = 1 "));
		}
		objDT = null;
		if ((WhichKeyPressed == ProductHelpKey) | (WhichKeyPressed == ProductHelpKeyWithAllLineItems))
		{
			objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
		}
		else if (WhichKeyPressed == ProductHelpKeyWithAttributes)
		{
			DateTime? dtDateForRetailPrice = default(DateTime?);
			if ((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "3", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) ? true : false)
			{
				string empty = string.Empty;
				empty = new GroupLineItemRightsDAL().LineItemIDs(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
				objDT = new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice, 0, "", empty);
			}
			else
			{
				objDT = new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice);
			}
		}
		else if (WhichKeyPressed == SKUHelpKey)
		{
			objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
		}
		else if (WhichKeyPressed == SKUShopWiseHelpKey)
		{
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableStockRefreshOnSales"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.RefreshStockOnF5)
					{
						if ((WhichKeyPressed == SKUHelpKeyWithPackQty) | (WhichKeyPressed == SKUShopWiseHelpKey) | (WhichKeyPressed == SKUShopWiseHelpKeyWithQty))
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
							if (objDT.Rows.Count == 0)
							{
								ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
								objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
							}
						}
						ModUtlVariables.RefreshStockOnF5 = false;
					}
					else
					{
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
				}
				else
				{
					objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					if (objDT.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
		else if (WhichKeyPressed == SKUShopWiseHelpKeyWithQty)
		{
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableStockRefreshOnSales"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.RefreshStockOnF5)
					{
						if ((WhichKeyPressed == SKUHelpKeyWithPackQty) | (WhichKeyPressed == SKUShopWiseHelpKey) | (WhichKeyPressed == SKUShopWiseHelpKeyWithQty))
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
						ModUtlVariables.RefreshStockOnF5 = false;
						if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
					else
					{
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
				}
				else
				{
					objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					if (objDT.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.AddSKUListToHashTable();
						ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					}
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
				if (objDT.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.AddSKUListToHashTable();
					ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
					objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
				}
				ProjectData.ClearProjectError();
			}
			pnlQty.Visible = true;
		}
		else if (WhichKeyPressed == SKUHelpKeyWithPackQty)
		{
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableStockRefreshOnSales"), "True", TextCompare: false) == 0)
				{
					if (ModUtlVariables.RefreshStockOnF5)
					{
						if ((WhichKeyPressed == SKUHelpKeyWithPackQty) | (WhichKeyPressed == SKUShopWiseHelpKey) | (WhichKeyPressed == SKUShopWiseHelpKeyWithQty))
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
						ModUtlVariables.RefreshStockOnF5 = false;
						if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
					else
					{
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						if (objDT.Rows.Count == 0)
						{
							ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
							objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
						}
					}
				}
				else
				{
					objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					if (objDT.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.AddSKUListToHashTable();
						ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
						objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
					}
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
				if (objDT.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.AddSKUListToHashTable();
					ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
					objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
				}
				ProjectData.ClearProjectError();
			}
			pnlQty.Visible = true;
		}
		else if (WhichKeyPressed == SKUListWithNestedBarcodes)
		{
			objDT = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()]).Copy();
		}
		text = ((text.Trim().Length <= 0) ? _WhereCriteria : Conversions.ToString(Operators.ConcatenateObject(text, Interaction.IIf(_WhereCriteria.Trim().Length == 0, "", " AND " + _WhereCriteria))));
		grdHelp.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(objDT, text);
		grdHelp.RetrieveStructure();
		ApplyGridSettings();
		txtQty.TextAlign = HorizontalAlignment.Right;
		txtQty.MaxLength = checked(6 + global::Utility.Utility.gintQtyRound);
		txtQty.Text = Strings.Format(Math.Round(1m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
		frmProductCodeHelp_Activated(this, e);
		Visible = true;
		string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
		DataRow dataRow = new DALReports().ReturnDataRow(strSql);
		if (dataRow != null)
		{
			ShopFlag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
		}
		chkImage.BackColor = Color.FromArgb(255, 201, 222, 250);
	}

	private void txtProductCode_GotFocus(object sender, EventArgs e)
	{
		txtProductCode.SelectAll();
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount < 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				if (((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && !RFIDWhere && ShopFlag && !RFIDScanned) ? true : false) && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdHelp.GetRow().Cells[35].Value)), false, RuntimeHelpers.GetObjectValue(grdHelp.GetRow().Cells[35].Value)), true, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowed"));
					return;
				}
				_Qty = Conversion.Val(txtQty.Text.Replace(",", ""));
				if (grdHelp.RowCount > 0)
				{
					if (ProductHelpKey != Keys.None)
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
					}
					else
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
					}
				}
				if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
				{
					txtQty.Focus();
					return;
				}
				ProductSelected?.Invoke(null, null);
				txtProductName.SelectAll();
				txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
			}
			else if (e.KeyCode == Keys.Up && grdHelp.Row > 0)
			{
				grdHelp.Row -= 1;
			}
		}
	}

	private void txtProductName_GotFocus(object sender, EventArgs e)
	{
		txtProductName.SelectAll();
	}

	private void txtProductName_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount < 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				if (((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && !RFIDWhere && ShopFlag && !RFIDScanned) ? true : false) && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdHelp.GetRow().Cells[35].Value)), false, RuntimeHelpers.GetObjectValue(grdHelp.GetRow().Cells[35].Value)), true, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowed"));
					return;
				}
				_Qty = Conversion.Val(txtQty.Text);
				if (grdHelp.RowCount > 0)
				{
					if (ProductHelpKey != Keys.None)
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
					}
					else
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
					}
				}
				if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
				{
					txtQty.Focus();
					return;
				}
				ProductSelected?.Invoke(null, null);
				txtProductName.SelectAll();
				txtProductCode.SelectAll();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
			}
			else if (e.KeyCode == Keys.Up && grdHelp.Row > 0)
			{
				grdHelp.Row -= 1;
			}
		}
	}

	private void txtProductCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return)))
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			string text = "";
			if (Information.IsNothing(_FilterByLineItemCombo))
			{
				text = "";
			}
			else if (_ApplyLineItemFilter)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue), " AND "));
			}
			if (WhichKeyPressed == _ProductHelpKeyWithAllLineItems)
			{
				text = string.Empty;
			}
			string text2 = "";
			if (RFIDWhere)
			{
				text2 = " RFIDProduct = 1 and ";
			}
			string text3;
			if (txtProductCode.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductCode.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text3 = ("%" + txtProductCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text3 = ("%" + text3.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text3 = (txtProductCode.Text.Trim().Substring(0, 1) + txtProductCode.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text3 = (txtProductCode.Text.Trim().Substring(0, 1) + text3.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text3 = txtProductCode.Text.Trim().Replace("'", "''");
			}
			bool expression = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"));
			if ((WhichKeyPressed == ProductHelpKey) | (WhichKeyPressed == _ProductHelpKeyWithAllLineItems))
			{
				DataView dataSource = (((text3.ToString().Trim().Length >= 1 || text.ToString().Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], text + "[Product ID] <> 0 AND [Product Code] like '" + text3 + "%'", "[Product Code]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == ProductHelpKeyWithAttributes)
			{
				DateTime? dtDateForRetailPrice = default(DateTime?);
				DataView dataSource = ((text3.Length >= 1) ? global::Utility.Utility.GetFilterDataFromDataTable(new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice), "[Product ID] <> 0 AND [Product Code] like '" + text3 + "%'", "[Product Code]") : new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUHelpKey)
			{
				DataView dataSource = ((text3.ToString().Trim().Length < 1) ? ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Strings.Replace(text2, "and", "")) : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Strings.Replace(text, "AND", ""))) : ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(text2 + "([Product ID] <> 0 AND [Product Code] like '", text3), "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text3 + "%')", ""))), "[Product Code]") : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(text + "([Product ID] <> 0 AND [Product Code] like '", text3), "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text3 + "%')", ""))), "[Product Code]")));
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUShopWiseHelpKey)
			{
				try
				{
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				DataView dataSource = ((text3.ToString().Trim().Length >= 1) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("([Product ID] <> 0 AND [Product Code] like '" + text3, "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text3 + "%')", ""))), "[Product Code]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
			{
				try
				{
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				DataView dataSource = ((text3.ToString().Trim().Length >= 1) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], "([Product ID] <> 0 AND [Product Code] like '" + text3 + "%')", "[Product Code]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUListWithNestedBarcodes)
			{
				DataView dataSource = ((text3.ToString().Trim().Length >= 1) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("([Product ID] <> 0 AND [Product Code] like '" + text3, "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text3 + "%')", ""))), "[Product Code]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			Interaction.MsgBox(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductName_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode == Keys.OemOpenBrackets) | (e.KeyCode == Keys.OemCloseBrackets)) || ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return)))
			{
				return;
			}
			string text = "";
			if (_ApplyLineItemFilter)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND [Line Item ID] ='", _FilterByLineItemCombo.SelectedValue), "'"));
			}
			if (WhichKeyPressed == _ProductHelpKeyWithAllLineItems)
			{
				text = string.Empty;
			}
			string text2 = "";
			if (RFIDWhere)
			{
				text2 = " RFIDProduct = 1 and ";
			}
			string text3;
			if (txtProductName.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductName.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text3 = "%" + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]");
					text3 = ("%" + text3.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text3 = txtProductName.Text.Trim().Substring(0, 1) + txtProductName.Text.Trim().Substring(1).Replace("*", "[*]");
					text3 = (txtProductName.Text.Trim().Substring(0, 1) + text3.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text3 = txtProductName.Text.Trim().Replace("'", "''");
			}
			if ((WhichKeyPressed == ProductHelpKey) | (WhichKeyPressed == _ProductHelpKeyWithAllLineItems))
			{
				DataView dataSource = (((text3.ToString().Trim().Length >= 1 || text.Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == ProductHelpKeyWithAttributes)
			{
				DateTime? dtDateForRetailPrice = default(DateTime?);
				DataView dataSource = ((text3.Trim().Length >= 1) ? global::Utility.Utility.GetFilterDataFromDataTable(new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice), "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%'", "[Product Name]") : new ProductDAL().GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes, dtDateForRetailPrice).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUHelpKey)
			{
				DataView dataSource = (((text3.ToString().Trim().Length < 1 && text.Length < 1) ? true : false) ? ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Strings.Replace(text2, "and", "")) : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).DefaultView) : ((Operators.CompareString(text2, "", TextCompare: false) != 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], text2 + "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]") : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]")));
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUShopWiseHelpKey)
			{
				try
				{
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				DataView dataSource = (((text3.ToString().Trim().Length >= 1 || text.Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
			{
				try
				{
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				DataView dataSource = (((text3.ToString().Trim().Length >= 1 || text.Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
			else if (WhichKeyPressed == SKUListWithNestedBarcodes)
			{
				DataView dataSource = (((text3.ToString().Trim().Length >= 1 || text.Length >= 1) && 0 == 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()], "[Product ID] <> 0 AND [Product Name] like '" + text3 + "%' " + text, "[Product Name]") : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()]).DefaultView);
				grdHelp.DataSource = dataSource;
				dataSource = null;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			Interaction.MsgBox(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdHelp_Keydown(object sender, KeyEventArgs e)
	{
		checked
		{
			if (e.KeyCode == Keys.Return)
			{
				if (grdHelp.RecordCount <= 0)
				{
					return;
				}
				if (grdHelp.GetRow().RowType == RowType.FilterRow)
				{
					grdHelp.Row = 0;
				}
				Tag = grdHelp.GetRow();
				if (((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && !RFIDWhere && ShopFlag && !RFIDScanned) ? true : false) && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(((GridEXRow)Tag).Cells[35].Text) | (Operators.CompareString(((GridEXRow)Tag).Cells[35].Text, string.Empty, TextCompare: false) == 0), false, ((GridEXRow)Tag).Cells[35].Text)))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowed"));
					return;
				}
				_Qty = Conversion.Val(txtQty.Text);
				if (grdHelp.RowCount > 0)
				{
					if (ProductHelpKey != Keys.None)
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
					}
					else
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
					}
				}
				if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
				{
					txtQty.Focus();
				}
				else
				{
					ProductSelected?.Invoke(null, null);
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Tag = null;
				_Qty = 0.0;
				ProductSelected?.Invoke(null, null);
			}
		}
	}

	private void frmProductCodeHelp_Move(object sender, EventArgs e)
	{
		try
		{
			ModUtlVariables.gintProductHelpLeftLocation = Left;
			ModUtlVariables.gintProductHelpTopLocation = Top;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtQty_GotFocus(object sender, EventArgs e)
	{
		txtQty.SelectAll();
	}

	private void txtQty_KeyUp(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.KeyCode != Keys.Return)
				{
					return;
				}
				txtQty.Text = Strings.Format(Math.Round(Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				Tag = grdHelp.GetRow();
				_Qty = Conversion.Val(txtQty.Text.Replace(",", ""));
				if (grdHelp.RowCount > 0)
				{
					if (ProductHelpKey != Keys.None)
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
					}
					else
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
					}
				}
				if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
				{
					if (Conversion.Val(txtQty.Text.Trim()) != 0.0)
					{
						ProductSelected?.Invoke(null, null);
					}
					else
					{
						txtQty.Focus();
					}
				}
				else
				{
					ProductSelected?.Invoke(null, null);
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

	private void grdHelp_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdHelp.RowCount > 0 && grdHelp.GetRow().RowType == RowType.TotalRow)
			{
				grdHelp.MoveLast();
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

	private void grdHelp_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		Tag = grdHelp.GetRow();
		if (((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && !RFIDWhere && ShopFlag && !RFIDScanned) ? true : false) && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(((GridEXRow)Tag).Cells[35].Text) | (Operators.CompareString(((GridEXRow)Tag).Cells[35].Text, string.Empty, TextCompare: false) == 0), false, ((GridEXRow)Tag).Cells[35].Text)))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowed"));
			return;
		}
		_Qty = Conversion.Val(txtQty.Text);
		checked
		{
			if (grdHelp.RowCount > 0)
			{
				if (ProductHelpKey != Keys.None)
				{
					_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
				}
				else
				{
					_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
				}
			}
			if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
			{
				txtQty.Focus();
			}
			else
			{
				ProductSelected?.Invoke(null, null);
			}
		}
	}

	private void btnAdjust_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, grdHelp.RootTable.Columns.Count, "Adjusting Columns...");
				int num = grdHelp.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Increment(1);
					Application.DoEvents();
					grdHelp.RootTable.Columns[num2].AutoSize();
					Application.DoEvents();
					num2++;
				}
				frmProgressBar_Dynamic2.Close();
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

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		try
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 15, "Refreshing product data...");
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			txtProductCode.Text = "";
			txtProductName.Text = "";
			txtProductGender.Text = string.Empty;
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			if (_ProductHelpKey != Keys.None)
			{
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				ModUtlGlobalFunctions.AddProductListToHashTable();
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
			}
			else
			{
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				ModUtlGlobalFunctions.AddSKUListToHashTable();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				ModUtlGlobalFunctions.AddSKUShopWiseListToHashTable();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				ModUtlGlobalFunctions.AddSKUListWithNestedBarcodesToHashTable();
			}
			_SelectedLineItemChanged = true;
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Increment(1);
			frmProductCodeHelp_Load(this, null);
			frmProgressBar_Dynamic2.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductGender_GotFocus(object sender, EventArgs e)
	{
		txtProductGender.SelectAll();
	}

	private void txtProductGender_KeyDown(object sender, KeyEventArgs e)
	{
		if (grdHelp.RowCount <= 1)
		{
			return;
		}
		checked
		{
			if (e.KeyCode == Keys.Return)
			{
				Tag = grdHelp.GetRow();
				_Qty = Conversion.Val(txtQty.Text);
				if (grdHelp.RowCount > 0)
				{
					if (ProductHelpKey != Keys.None)
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[2].Value)));
					}
					else
					{
						_LastSelectedSKUID = (long)Math.Round(Conversion.Val(Operators.ConcatenateObject("", grdHelp.GetRow().Cells[1].Value)));
					}
				}
				if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
				{
					txtQty.Focus();
				}
				else
				{
					ProductSelected?.Invoke(null, null);
				}
			}
			else if (e.KeyCode == Keys.Down)
			{
				if ((grdHelp.Row >= 0) & (grdHelp.Row < grdHelp.RowCount - 1))
				{
					grdHelp.Row += 1;
				}
			}
			else if (e.KeyCode == Keys.Up && grdHelp.Row > 0)
			{
				grdHelp.Row -= 1;
			}
		}
	}

	private void txtProductGender_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Down) | (e.KeyCode == Keys.Up) | (e.KeyCode == Keys.F1) | (e.KeyCode == Keys.F5) | (e.KeyCode == Keys.F6) | (e.KeyCode == Keys.F4) | (e.KeyCode == Keys.Return))
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			string text = "";
			if (Information.IsNothing(_FilterByLineItemCombo))
			{
				text = "";
			}
			else if (_ApplyLineItemFilter)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue), " AND "));
			}
			string text2;
			if (txtProductGender.Text.Trim().Length > 1)
			{
				if (Operators.CompareString(txtProductGender.Text.Trim().Substring(0, 1), "*", TextCompare: false) == 0)
				{
					text2 = ("%" + txtProductGender.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = ("%" + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
				else
				{
					text2 = (txtProductGender.Text.Trim().Substring(0, 1) + txtProductGender.Text.Trim().Substring(1).Replace("*", "[*]")).ToString().Replace("'", "''");
					text2 = (txtProductGender.Text.Trim().Substring(0, 1) + text2.ToString().Trim().Substring(1)
						.Replace("%", "[%]")).ToString().Replace("'", "''");
				}
			}
			else
			{
				text2 = txtProductGender.Text.Trim().Replace("'", "''");
			}
			bool expression = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"));
			if (WhichKeyPressed == ProductHelpKey)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], text + "[Product ID] <> 0 AND [Gender] like '" + text2 + "%'", "[Gender]");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
			else if (WhichKeyPressed == SKUHelpKey)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("([Product ID] <> 0 AND [Gender] like '" + text2, "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text2 + "%')", ""))), "[Gender]");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
			else if (WhichKeyPressed == SKUShopWiseHelpKey)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], Conversions.ToString(Operators.ConcatenateObject(string.Concat("([Product ID] <> 0 AND [Gender] like '" + text2, "%')"), Interaction.IIf(expression, " OR ([Customer SKU Code] like '" + text2 + "%')", ""))), "[Gender]");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
			else if ((WhichKeyPressed == SKUShopWiseHelpKeyWithQty) | (WhichKeyPressed == SKUHelpKeyWithPackQty))
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()], "([Product ID] <> 0 AND [Gender] like '" + text2 + "%')", "[Gender]");
				grdHelp.DataSource = filterDataFromDataTable;
				filterDataFromDataTable = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.saveGridTemplatete(grdHelp, Name, Conversions.ToString((int)WhichKeyPressed));
	}

	private void btnClearDefaultTemplate_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.deleteDefault(grdHelp.Name, Name, Conversions.ToString((int)WhichKeyPressed));
	}

	private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
	{
		checked
		{
			try
			{
				currentfocusMainScreen = "";
				if (e.TabPage != tabpgAlternateProducts)
				{
					return;
				}
				if (grdHelp.RecordCount == 0)
				{
					e.Cancel = true;
					return;
				}
				if (grdHelp.GetRow().RowType != RowType.Record)
				{
					e.Cancel = true;
					return;
				}
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 8, "Loading alternate products...");
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				string strSql = " select Product_id from tbldefProducts where tbldefProducts.Product_ID <> " + grdHelp.GetRow().Cells[2].Text + " and tbldefProducts.packaging_code_id = (select packaging_code_id from tbldefproducts where product_ID = " + grdHelp.GetRow().Cells[2].Text + ") ";
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				if (dataTable.Rows.Count == 0)
				{
					grdAlternateProducts.DataSource = ((DataView)grdHelp.DataSource).ToTable().Copy().Clone();
					grdAlternateProducts.LoadLayout(grdHelp.DesignTimeLayout);
					frmProgressBar_Dynamic2.Close();
					return;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				frmProgressBar_Dynamic2.PB.Maximum += dataTable.Rows.Count + 6;
				string text = string.Empty;
				foreach (DataRow row in dataTable.Rows)
				{
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Increment(1);
					text = ((text.Length != 0) ? Conversions.ToString(Operators.ConcatenateObject(text + ",", row[0])) : Conversions.ToString(row[0]));
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()]).Copy();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product ID] in (" + text + ")");
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				grdAlternateProducts.DataSource = filterDataFromDataTable;
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Increment(1);
				grdAlternateProducts.LoadLayout(grdHelp.DesignTimeLayout);
				grdAlternateProducts.RootTable.RemoveFilter();
				grdAlternateProducts.Row = 0;
				frmProgressBar_Dynamic2.Close();
				grdAlternateProducts.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdAlternateProducts.RootTable.RowHeight = 40;
				grdAlternateProducts.HeaderFormatStyle.FontSize = 13f;
				if (e.TabPage == tabpgAlternateProducts)
				{
					grdAlternateProducts.RootTable.Columns["Load"].Visible = false;
					grdAlternateProducts.RootTable.Columns["Record Missed Sale"].Visible = false;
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

	private void grdHelp_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Operators.CompareString(e.Column.ButtonText, "Record Missed Sale", TextCompare: false) == 0)
			{
				MissedSalesPopup();
			}
			else
			{
				grdHelp_RowDoubleClick(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void MissedSalesPopup()
	{
		if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("3") && !((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0) & ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("1"))))
		{
			return;
		}
		bool flag = false;
		string value = Conversions.ToString(1);
		string value2 = "";
		if (ShowInputDialog("Record Missed Sale", ref value, ref value2, Conversions.ToDecimal(grdHelp.GetRow().Cells[13].Value)) == DialogResult.OK)
		{
			if (string.IsNullOrEmpty(value.ToString()))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessagecheckvalidqty"));
			}
			else if (!Versioned.IsNumeric(value))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyNumericValidation"));
			}
			else if (Convert.ToDouble(value) <= 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
			}
			else if (value.Length > 14)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQuantityExceeded"));
			}
			else if (value2.Length > 150)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Maximum length of remarks exceeded.");
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			value2 = value2.Replace("'", "''");
			_Qty = Convert.ToDouble(value);
			_Remarks = value2;
			Tag = grdHelp.GetRow();
			MissedSaleProductSelected?.Invoke(null, null);
		}
	}

	public static DialogResult ShowInputDialog(string title, ref string value, ref string value2, decimal Price)
	{
		Form form = new Form();
		Label label = new Label();
		Label label2 = new Label();
		Label label3 = new Label();
		TextBox textBox = new TextBox();
		TextBox textBox2 = new TextBox();
		TextBox textValue = new TextBox();
		Button button = new Button();
		Button button2 = new Button();
		form.Name = "EnterMissedQuantity";
		form.Text = title;
		try
		{
			form.Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		label.Text = "Enter Missed Quantity:";
		label2.Text = "Enter Remarks:";
		label3.Text = "Value";
		textBox.Text = Strings.Format(Conversions.ToDouble(value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
		textBox2.Text = "";
		textValue.Text = Strings.Format(Math.Round(Conversions.ToDouble(value) * Convert.ToDouble(Price), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		textBox.MaxLength = 6;
		textBox2.MaxLength = 150;
		button.Text = "OK";
		button2.Text = "Cancel";
		button.DialogResult = DialogResult.OK;
		button2.DialogResult = DialogResult.Cancel;
		label.SetBounds(9, 20, 372, 13);
		textBox.SetBounds(12, 36, 183, 20);
		label3.SetBounds(200, 20, 186, 13);
		textValue.SetBounds(200, 36, 183, 20);
		textBox.TextChanged += [SpecialName] (object sender, EventArgs e) =>
		{
			txtMissedQty_TextChanged(textBox, ref textValue, Price);
		};
		textBox.LostFocus += [SpecialName] (object sender, EventArgs e) =>
		{
			txtMissedQty_LostFocus(ref textBox);
		};
		label3.BackColor = Color.Transparent;
		textValue.ReadOnly = true;
		label3.AutoSize = true;
		label.BackColor = Color.Transparent;
		label2.BackColor = Color.Transparent;
		label2.SetBounds(9, 60, 372, 27);
		textBox2.SetBounds(12, 73, 372, 40);
		button.SetBounds(228, 120, 75, 23);
		button2.SetBounds(309, 120, 75, 23);
		label.AutoSize = true;
		label2.AutoSize = true;
		textBox.Anchor |= AnchorStyles.Right;
		textBox2.Anchor = textBox.Anchor | AnchorStyles.Right;
		textBox2.Multiline = true;
		button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		Size clientSize = new Size(396, 150);
		form.ClientSize = clientSize;
		form.Controls.AddRange(new Control[8] { label, textBox, label3, textValue, label2, textBox2, button, button2 });
		form.FormBorderStyle = FormBorderStyle.FixedDialog;
		form.StartPosition = FormStartPosition.CenterScreen;
		form.MinimizeBox = false;
		form.MaximizeBox = false;
		form.AcceptButton = button;
		form.CancelButton = button2;
		ModUtlGlobalFunctions.ApplyStyleSheet(form, form.Name);
		DialogResult result = form.ShowDialog();
		value = textBox.Text;
		value2 = textBox2.Text;
		return result;
	}

	private static object txtMissedQty_TextChanged(TextBox txtQty, ref TextBox textValue, decimal Price)
	{
		try
		{
			textValue.Text = Conversions.ToString(Math.Round(decimal.Multiply(Conversions.ToDecimal(Interaction.IIf(Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(Interaction.IIf(Versioned.IsNumeric(txtQty.Text), txtQty.Text, 0)))), Price), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	private static object txtMissedQty_LostFocus(ref TextBox txtQty)
	{
		try
		{
			txtQty.Text = Strings.Format(Conversions.ToDouble(Interaction.IIf(Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(Interaction.IIf(Versioned.IsNumeric(txtQty.Text), txtQty.Text, 0)))), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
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
			if (Operators.CompareString(currentfocusMainScreen, "txtProductCode", TextCompare: false) == 0)
			{
				txtProductCode.Focus();
				return;
			}
			if (Operators.CompareString(currentfocusMainScreen, "txtProductName", TextCompare: false) == 0)
			{
				txtProductName.Focus();
				return;
			}
			if (Operators.CompareString(currentfocusMainScreen, "txtProductGender", TextCompare: false) == 0)
			{
				txtProductGender.Focus();
				return;
			}
			if (Operators.CompareString(currentfocusMainScreen, "txtQty", TextCompare: false) == 0)
			{
				txtQty.Focus();
				return;
			}
			grdHelp.Row = -2;
			grdHelp.Col = 6;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtProductCode";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductName_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtProductName";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductGender_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtProductGender";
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

	private void grdHelp_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "grdHelp";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkImage_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkImage.Checked)
			{
				if ((object)grdHelp.DataSource.GetType() == typeof(DataTable))
				{
					DataTable dt = (DataTable)grdHelp.DataSource;
					ShowImage(dt);
				}
				else
				{
					DataView dataView = (DataView)grdHelp.DataSource;
					ShowImage(dataView.ToTable());
				}
			}
			else
			{
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ShowImage(DataTable dt)
	{
		try
		{
			if (!dt.Columns.Contains("Pic"))
			{
				dt.Columns.Add(new DataColumn("Pic", typeof(Image)));
			}
			string text = ModUtlVariables.gstrReportPath + "\\..";
			foreach (DataRow row in dt.Rows)
			{
				Application.DoEvents();
				if (Operators.CompareString(row["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
				{
					try
					{
						row["Pic"] = Image.FromFile(text + "\\Images\\Products\\" + row["Product_pic"].ToString());
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
			}
			ImageAlreadyPopulated = true;
			grdHelp.DataSource = dt;
			grdHelp.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}
}
