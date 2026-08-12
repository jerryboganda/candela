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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlReportCriteria : UserControl
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("tbProductAttributes")]
	private TabControl _tbProductAttributes;

	[AccessedThroughProperty("TabPgBasic")]
	private TabPage _TabPgBasic;

	[AccessedThroughProperty("TabPgAdvance")]
	private TabPage _TabPgAdvance;

	[AccessedThroughProperty("lstCategory")]
	private uiListControl _lstCategory;

	[AccessedThroughProperty("lstProductGroup")]
	private uiListControl _lstProductGroup;

	[AccessedThroughProperty("lstProductVar1")]
	private uiListControl _lstProductVar1;

	[AccessedThroughProperty("lstProductVar4")]
	private uiListControl _lstProductVar4;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtProductFrom")]
	private uiCtrlProductCode _txtProductFrom;

	[AccessedThroughProperty("txtProductTo")]
	private uiCtrlProductCode _txtProductTo;

	[AccessedThroughProperty("lblProductRange")]
	private Label _lblProductRange;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("btnAdvanceHelp")]
	private Button _btnAdvanceHelp;

	[AccessedThroughProperty("CancelButton")]
	private Button _CancelButton;

	[AccessedThroughProperty("tabpgSelectedProducts")]
	private TabPage _tabpgSelectedProducts;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("lstProductList")]
	private uiListControl _lstProductList;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("btnLoadFromFileProducts")]
	private Button _btnLoadFromFileProducts;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private string _CategoryIDs;

	private string _SubCategoryIDs;

	private string _ProductGroupIDs;

	private string _ProductVar1IDs;

	private string _ProductVar2IDs;

	private string _ProductVar3IDs;

	private string _ProductVar4IDs;

	private string _ProductVar5IDs;

	private string _PurchaseTypeIDs;

	private string _SupplierIDs;

	private string _AcquireTypeIDs;

	private string _ManufacturerIDs;

	private string _DesignIDs;

	private string _CalSeasonIDs;

	private string _CreationDateFrom;

	private string _ProductStatus;

	private string _Pieces;

	private string _PriceFrom;

	private string _PriceTo;

	private string _CreationDateTo;

	private string _SearchCriteria;

	private string _CategoryNotIn;

	private string _SubCategoryNotIn;

	private string _CalSeasonNotIn;

	private string _SelectedDesignsNotIn;

	private string _ManufacturerNotIn;

	private string _AcquireTypeNotIn;

	private string _SupplierNotIn;

	private string _PurchaseTypeNotIn;

	private string _ProductVar5NotIn;

	private string _ProductVar4NotIn;

	private string _ProductVar3NotIn;

	private string _ProductVar2NotIn;

	private string _ProductVar1NotIn;

	private string _ProductGroupNotIn;

	private string _BasicCategoryIDs;

	private string _BasicProductGroupIDs;

	private string _BasicProductVar1IDs;

	private string _BasicProductVar4IDs;

	private string _BasicLineItemIDs;

	private string _WhereString;

	private string _SelectedProductTab;

	private string _CombinitionIDs;

	private bool _IsServiceLineItem;

	private string _SizeIDs;

	private bool _EnableSizeAndColor;

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual TabControl tbProductAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbProductAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tbProductAttributes_SelectedIndexChanged;
			if (_tbProductAttributes != null)
			{
				_tbProductAttributes.SelectedIndexChanged -= value2;
			}
			_tbProductAttributes = value;
			if (_tbProductAttributes != null)
			{
				_tbProductAttributes.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgBasic
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBasic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBasic = value;
		}
	}

	internal virtual TabPage TabPgAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgAdvance_Click;
			if (_TabPgAdvance != null)
			{
				_TabPgAdvance.Click -= value2;
			}
			_TabPgAdvance = value;
			if (_TabPgAdvance != null)
			{
				_TabPgAdvance.Click += value2;
			}
		}
	}

	internal virtual uiListControl lstCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstCategory != null)
			{
				_lstCategory.SelectedIndexChaned -= obj;
			}
			_lstCategory = value;
			if (_lstCategory != null)
			{
				_lstCategory.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstProductGroup != null)
			{
				_lstProductGroup.SelectedIndexChaned -= obj;
			}
			_lstProductGroup = value;
			if (_lstProductGroup != null)
			{
				_lstProductGroup.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstProductVar1 != null)
			{
				_lstProductVar1.SelectedIndexChaned -= obj;
			}
			_lstProductVar1 = value;
			if (_lstProductVar1 != null)
			{
				_lstProductVar1.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstProductVar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductVar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstProductVar4 != null)
			{
				_lstProductVar4.SelectedIndexChaned -= obj;
			}
			_lstProductVar4 = value;
			if (_lstProductVar4 != null)
			{
				_lstProductVar4.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual uiCtrlProductCode txtProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductFrom_GetProduct;
			if (_txtProductFrom != null)
			{
				_txtProductFrom.GetProduct -= obj;
			}
			_txtProductFrom = value;
			if (_txtProductFrom != null)
			{
				_txtProductFrom.GetProduct += obj;
			}
		}
	}

	internal virtual uiCtrlProductCode txtProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductTo_GetProduct;
			if (_txtProductTo != null)
			{
				_txtProductTo.GetProduct -= obj;
			}
			_txtProductTo = value;
			if (_txtProductTo != null)
			{
				_txtProductTo.GetProduct += obj;
			}
		}
	}

	internal virtual Label lblProductRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductRange = value;
		}
	}

	internal virtual Label lblSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeparator = value;
		}
	}

	internal virtual Button btnAdvanceHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdvanceHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnAdvanceHelp != null)
			{
				_btnAdvanceHelp.Click -= value2;
			}
			_btnAdvanceHelp = value;
			if (_btnAdvanceHelp != null)
			{
				_btnAdvanceHelp.Click += value2;
			}
		}
	}

	internal virtual Button CancelButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _CancelButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_CancelButton != null)
			{
				_CancelButton.Click -= value2;
			}
			_CancelButton = value;
			if (_CancelButton != null)
			{
				_CancelButton.Click += value2;
			}
		}
	}

	internal virtual TabPage tabpgSelectedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgSelectedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgSelectedProducts = value;
		}
	}

	internal virtual uiCtrlProductCode txtProduct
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
			uiCtrlProductCode.Product obj = txtProduct_GetProduct;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
			}
		}
	}

	internal virtual uiListControl lstProductList
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstProductList = value;
		}
	}

	internal virtual Button btnRemove
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRemove_Click;
			if (_btnRemove != null)
			{
				_btnRemove.Click -= value2;
			}
			_btnRemove = value;
			if (_btnRemove != null)
			{
				_btnRemove.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFromFileProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFromFileProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFromFileProducts_Click;
			if (_btnLoadFromFileProducts != null)
			{
				_btnLoadFromFileProducts.Click -= value2;
			}
			_btnLoadFromFileProducts = value;
			if (_btnLoadFromFileProducts != null)
			{
				_btnLoadFromFileProducts.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = OpenFileDialog1_FileOk;
			if (_OpenFileDialog1 != null)
			{
				_OpenFileDialog1.FileOk -= value2;
			}
			_OpenFileDialog1 = value;
			if (_OpenFileDialog1 != null)
			{
				_OpenFileDialog1.FileOk += value2;
			}
		}
	}

	public string CombinitionIDs => _CombinitionIDs;

	public string SizeIDs => _SizeIDs;

	public bool EnableSizeAndColor
	{
		get
		{
			return _EnableSizeAndColor;
		}
		set
		{
			_EnableSizeAndColor = value;
		}
	}

	public string BasicLineItemIDs => _BasicLineItemIDs;

	public string BasicProductVar4IDs => _BasicProductVar4IDs;

	public string BasicProductVar1IDs => _BasicProductVar1IDs;

	public string BasicProductGroupIDs => _BasicProductGroupIDs;

	public string BasicCategoryIDs => _BasicCategoryIDs;

	public string ProductGroupNotIn => _ProductGroupNotIn;

	public string ProductVar5NotIn => _ProductVar5NotIn;

	public string ProductVar4NotIn => _ProductVar4NotIn;

	public string ProductVar3NotIn => _ProductVar3NotIn;

	public string ProductVar2NotIn => _ProductVar2NotIn;

	public string ProductVar1NotIn => _ProductVar1NotIn;

	public string PurchaseTypeNotIn => _PurchaseTypeNotIn;

	public string SupplierNotIn => _SupplierNotIn;

	public string AcquireTypeNotIn => _AcquireTypeNotIn;

	public string ManufacturerNotIn => _ManufacturerNotIn;

	public string SelectedDesignNotIn => _SelectedDesignsNotIn;

	public string CalSeasonNotIn => _CalSeasonNotIn;

	public string SubCategoryNotIn => _SubCategoryNotIn;

	public string CategoryNotIn => _CategoryNotIn;

	public string SearchCriteria => _SearchCriteria;

	public object CreationDateTo => _CreationDateTo;

	public string PriceTo => _PriceTo;

	public string PriceFrom => _PriceFrom;

	public string Pieces => _Pieces;

	public string ProductStatus => _ProductStatus;

	public string CreationDateFrom => _CreationDateFrom;

	public string CalSeasonIDs => _CalSeasonIDs;

	public string DesignIDs => _DesignIDs;

	public string ManufacturerIDs => _ManufacturerIDs;

	public string AcquireTypeIDs => _AcquireTypeIDs;

	public string SupplierIDs => _SupplierIDs;

	public string PurchaseTypeIDs => _PurchaseTypeIDs;

	public string ProductVar5IDs => _ProductVar5IDs;

	public string ProductVar4IDs => _ProductVar4IDs;

	public string ProductVar3IDs => _ProductVar3IDs;

	public string ProductVar2IDs => _ProductVar2IDs;

	public string ProductVar1IDs => _ProductVar1IDs;

	public string ProductGroupIDs => _ProductGroupIDs;

	public string SubCategoryIDs => _SubCategoryIDs;

	public string CategoryIDs => _CategoryIDs;

	public string WhereString
	{
		get
		{
			return _WhereString;
		}
		set
		{
			_WhereString = value;
		}
	}

	public string SelectedProduct
	{
		get
		{
			return _SelectedProductTab;
		}
		set
		{
			_SelectedProductTab = value;
		}
	}

	public bool IsServiceLineItem
	{
		get
		{
			return _IsServiceLineItem;
		}
		set
		{
			_IsServiceLineItem = value;
		}
	}

	public uiCtrlReportCriteria()
	{
		__ENCAddToList(this);
		_CategoryIDs = string.Empty;
		_SubCategoryIDs = string.Empty;
		_ProductGroupIDs = string.Empty;
		_ProductVar1IDs = string.Empty;
		_ProductVar2IDs = string.Empty;
		_ProductVar3IDs = string.Empty;
		_ProductVar4IDs = string.Empty;
		_ProductVar5IDs = string.Empty;
		_PurchaseTypeIDs = string.Empty;
		_SupplierIDs = string.Empty;
		_AcquireTypeIDs = string.Empty;
		_ManufacturerIDs = string.Empty;
		_DesignIDs = string.Empty;
		_CalSeasonIDs = string.Empty;
		_CreationDateFrom = string.Empty;
		_ProductStatus = string.Empty;
		_Pieces = string.Empty;
		_PriceFrom = string.Empty;
		_PriceTo = string.Empty;
		_CreationDateTo = string.Empty;
		_SearchCriteria = string.Empty;
		_CategoryNotIn = string.Empty;
		_SubCategoryNotIn = string.Empty;
		_CalSeasonNotIn = string.Empty;
		_SelectedDesignsNotIn = string.Empty;
		_ManufacturerNotIn = string.Empty;
		_AcquireTypeNotIn = string.Empty;
		_SupplierNotIn = string.Empty;
		_PurchaseTypeNotIn = string.Empty;
		_ProductVar5NotIn = string.Empty;
		_ProductVar4NotIn = string.Empty;
		_ProductVar3NotIn = string.Empty;
		_ProductVar2NotIn = string.Empty;
		_ProductVar1NotIn = string.Empty;
		_ProductGroupNotIn = string.Empty;
		_BasicCategoryIDs = string.Empty;
		_BasicProductGroupIDs = string.Empty;
		_BasicProductVar1IDs = string.Empty;
		_BasicProductVar4IDs = string.Empty;
		_BasicLineItemIDs = string.Empty;
		_WhereString = string.Empty;
		_SelectedProductTab = string.Empty;
		_CombinitionIDs = string.Empty;
		_IsServiceLineItem = false;
		_SizeIDs = string.Empty;
		_EnableSizeAndColor = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlReportCriteria));
		this.tbProductAttributes = new System.Windows.Forms.TabControl();
		this.TabPgBasic = new System.Windows.Forms.TabPage();
		this.lstProductVar4 = new Candela.uiListControl();
		this.lstProductVar1 = new Candela.uiListControl();
		this.lstProductGroup = new Candela.uiListControl();
		this.lstCategory = new Candela.uiListControl();
		this.TabPgAdvance = new System.Windows.Forms.TabPage();
		this.CancelButton = new System.Windows.Forms.Button();
		this.btnAdvanceHelp = new System.Windows.Forms.Button();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.tabpgSelectedProducts = new System.Windows.Forms.TabPage();
		this.btnRemove = new System.Windows.Forms.Button();
		this.lstProductList = new Candela.uiListControl();
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.lblProductRange = new System.Windows.Forms.Label();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.txtProductTo = new Candela.uiCtrlProductCode();
		this.txtProductFrom = new Candela.uiCtrlProductCode();
		this.lstLineItems = new Candela.uiListControl();
		this.btnLoadFromFileProducts = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.tbProductAttributes.SuspendLayout();
		this.TabPgBasic.SuspendLayout();
		this.TabPgAdvance.SuspendLayout();
		this.tabpgSelectedProducts.SuspendLayout();
		this.SuspendLayout();
		this.tbProductAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.tbProductAttributes.Controls.Add(this.TabPgBasic);
		this.tbProductAttributes.Controls.Add(this.TabPgAdvance);
		this.tbProductAttributes.Controls.Add(this.tabpgSelectedProducts);
		System.Windows.Forms.TabControl tabControl = this.tbProductAttributes;
		System.Drawing.Point location = new System.Drawing.Point(151, 30);
		tabControl.Location = location;
		this.tbProductAttributes.Name = "tbProductAttributes";
		this.tbProductAttributes.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tbProductAttributes;
		System.Drawing.Size size = new System.Drawing.Size(602, 277);
		tabControl2.Size = size;
		this.tbProductAttributes.TabIndex = 71;
		this.TabPgBasic.Controls.Add(this.lstProductVar4);
		this.TabPgBasic.Controls.Add(this.lstProductVar1);
		this.TabPgBasic.Controls.Add(this.lstProductGroup);
		this.TabPgBasic.Controls.Add(this.lstCategory);
		System.Windows.Forms.TabPage tabPgBasic = this.TabPgBasic;
		location = new System.Drawing.Point(4, 22);
		tabPgBasic.Location = location;
		this.TabPgBasic.Name = "TabPgBasic";
		System.Windows.Forms.TabPage tabPgBasic2 = this.TabPgBasic;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPgBasic2.Padding = padding;
		System.Windows.Forms.TabPage tabPgBasic3 = this.TabPgBasic;
		size = new System.Drawing.Size(594, 251);
		tabPgBasic3.Size = size;
		this.TabPgBasic.TabIndex = 0;
		this.TabPgBasic.Text = "Basic";
		this.TabPgBasic.UseVisualStyleBackColor = true;
		this.lstProductVar4.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstProductVar4.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar4.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar4.disableWhenChecked = false;
		this.lstProductVar4.HeadingLabelName = null;
		this.lstProductVar4.HeadingText = "Product Var 4";
		Candela.uiListControl obj = this.lstProductVar4;
		location = new System.Drawing.Point(451, 6);
		obj.Location = location;
		this.lstProductVar4.Name = "lstProductVar4";
		this.lstProductVar4.ShopOwnerID = null;
		this.lstProductVar4.ShowAddNewButton = false;
		this.lstProductVar4.ShowInverse = true;
		this.lstProductVar4.ShowMagnifierButton = false;
		this.lstProductVar4.ShowNoCheck = false;
		this.lstProductVar4.ShowResetAllButton = false;
		this.lstProductVar4.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstProductVar4;
		size = new System.Drawing.Size(145, 229);
		obj2.Size = size;
		this.lstProductVar4.TabIndex = 75;
		this.lstProductVar4.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductVar1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductVar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstProductVar1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductVar1.BackColor = System.Drawing.Color.Transparent;
		this.lstProductVar1.disableWhenChecked = false;
		this.lstProductVar1.HeadingLabelName = null;
		this.lstProductVar1.HeadingText = "Product Var 1";
		Candela.uiListControl obj3 = this.lstProductVar1;
		location = new System.Drawing.Point(304, 6);
		obj3.Location = location;
		this.lstProductVar1.Name = "lstProductVar1";
		this.lstProductVar1.ShopOwnerID = null;
		this.lstProductVar1.ShowAddNewButton = false;
		this.lstProductVar1.ShowInverse = true;
		this.lstProductVar1.ShowMagnifierButton = false;
		this.lstProductVar1.ShowNoCheck = false;
		this.lstProductVar1.ShowResetAllButton = false;
		this.lstProductVar1.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstProductVar1;
		size = new System.Drawing.Size(145, 229);
		obj4.Size = size;
		this.lstProductVar1.TabIndex = 74;
		this.lstProductVar1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProductGroup.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstProductGroup.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductGroup.BackColor = System.Drawing.Color.Transparent;
		this.lstProductGroup.disableWhenChecked = false;
		this.lstProductGroup.HeadingLabelName = "lblHeading";
		this.lstProductGroup.HeadingText = "Product Group";
		Candela.uiListControl obj5 = this.lstProductGroup;
		location = new System.Drawing.Point(155, 6);
		obj5.Location = location;
		this.lstProductGroup.Name = "lstProductGroup";
		this.lstProductGroup.ShopOwnerID = null;
		this.lstProductGroup.ShowAddNewButton = false;
		this.lstProductGroup.ShowInverse = true;
		this.lstProductGroup.ShowMagnifierButton = false;
		this.lstProductGroup.ShowNoCheck = false;
		this.lstProductGroup.ShowResetAllButton = false;
		this.lstProductGroup.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstProductGroup;
		size = new System.Drawing.Size(145, 229);
		obj6.Size = size;
		this.lstProductGroup.TabIndex = 73;
		this.lstProductGroup.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCategory.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCategory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCategory.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCategory.BackColor = System.Drawing.Color.Transparent;
		this.lstCategory.disableWhenChecked = false;
		this.lstCategory.HeadingLabelName = "lblHeading";
		this.lstCategory.HeadingText = "Category";
		Candela.uiListControl obj7 = this.lstCategory;
		location = new System.Drawing.Point(4, 6);
		obj7.Location = location;
		this.lstCategory.Name = "lstCategory";
		this.lstCategory.ShopOwnerID = null;
		this.lstCategory.ShowAddNewButton = false;
		this.lstCategory.ShowInverse = true;
		this.lstCategory.ShowMagnifierButton = false;
		this.lstCategory.ShowNoCheck = false;
		this.lstCategory.ShowResetAllButton = false;
		this.lstCategory.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCategory;
		size = new System.Drawing.Size(145, 229);
		obj8.Size = size;
		this.lstCategory.TabIndex = 72;
		this.lstCategory.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgAdvance.Controls.Add(this.CancelButton);
		this.TabPgAdvance.Controls.Add(this.btnAdvanceHelp);
		this.TabPgAdvance.Controls.Add(this.txtComments);
		System.Windows.Forms.TabPage tabPgAdvance = this.TabPgAdvance;
		location = new System.Drawing.Point(4, 22);
		tabPgAdvance.Location = location;
		this.TabPgAdvance.Name = "TabPgAdvance";
		System.Windows.Forms.TabPage tabPgAdvance2 = this.TabPgAdvance;
		padding = new System.Windows.Forms.Padding(3);
		tabPgAdvance2.Padding = padding;
		System.Windows.Forms.TabPage tabPgAdvance3 = this.TabPgAdvance;
		size = new System.Drawing.Size(594, 251);
		tabPgAdvance3.Size = size;
		this.TabPgAdvance.TabIndex = 1;
		this.TabPgAdvance.Text = "Advance";
		this.TabPgAdvance.UseVisualStyleBackColor = true;
		this.CancelButton.Image = (System.Drawing.Image)resources.GetObject("CancelButton.Image");
		System.Windows.Forms.Button cancelButton = this.CancelButton;
		location = new System.Drawing.Point(556, 44);
		cancelButton.Location = location;
		this.CancelButton.Name = "CancelButton";
		System.Windows.Forms.Button cancelButton2 = this.CancelButton;
		size = new System.Drawing.Size(32, 32);
		cancelButton2.Size = size;
		this.CancelButton.TabIndex = 24;
		this.CancelButton.Tag = "Hide Text";
		this.CancelButton.UseVisualStyleBackColor = true;
		this.btnAdvanceHelp.Image = (System.Drawing.Image)resources.GetObject("btnAdvanceHelp.Image");
		System.Windows.Forms.Button button = this.btnAdvanceHelp;
		location = new System.Drawing.Point(556, 6);
		button.Location = location;
		this.btnAdvanceHelp.Name = "btnAdvanceHelp";
		System.Windows.Forms.Button button2 = this.btnAdvanceHelp;
		size = new System.Drawing.Size(32, 32);
		button2.Size = size;
		this.btnAdvanceHelp.TabIndex = 23;
		this.btnAdvanceHelp.Tag = "Hide Text";
		this.btnAdvanceHelp.UseVisualStyleBackColor = true;
		this.txtComments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(3, 6);
		textBox.Location = location;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(547, 239);
		textBox2.Size = size;
		this.txtComments.TabIndex = 22;
		this.tabpgSelectedProducts.Controls.Add(this.btnLoadFromFileProducts);
		this.tabpgSelectedProducts.Controls.Add(this.btnRemove);
		this.tabpgSelectedProducts.Controls.Add(this.lstProductList);
		this.tabpgSelectedProducts.Controls.Add(this.txtProduct);
		System.Windows.Forms.TabPage tabPage = this.tabpgSelectedProducts;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgSelectedProducts.Name = "tabpgSelectedProducts";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgSelectedProducts;
		padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgSelectedProducts;
		size = new System.Drawing.Size(594, 251);
		tabPage3.Size = size;
		this.tabpgSelectedProducts.TabIndex = 2;
		this.tabpgSelectedProducts.Text = "Selected Products";
		this.tabpgSelectedProducts.UseVisualStyleBackColor = true;
		this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnRemove;
		location = new System.Drawing.Point(473, 219);
		button3.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button4 = this.btnRemove;
		size = new System.Drawing.Size(87, 23);
		button4.Size = size;
		this.btnRemove.TabIndex = 4;
		this.btnRemove.Text = "Remove\r\n";
		this.btnRemove.UseVisualStyleBackColor = true;
		this.lstProductList.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductList.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductList.BackColor = System.Drawing.Color.Transparent;
		this.lstProductList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lstProductList.disableWhenChecked = false;
		this.lstProductList.HeadingLabelName = null;
		this.lstProductList.HeadingText = null;
		Candela.uiListControl obj9 = this.lstProductList;
		location = new System.Drawing.Point(222, 3);
		obj9.Location = location;
		this.lstProductList.Name = "lstProductList";
		this.lstProductList.ShopOwnerID = null;
		this.lstProductList.ShowAddNewButton = false;
		this.lstProductList.ShowInverse = true;
		this.lstProductList.ShowMagnifierButton = false;
		this.lstProductList.ShowNoCheck = false;
		this.lstProductList.ShowResetAllButton = false;
		this.lstProductList.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstProductList;
		size = new System.Drawing.Size(366, 242);
		obj10.Size = size;
		this.lstProductList.TabIndex = 3;
		this.lstProductList.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.txtProduct.AllowHold = true;
		this.txtProduct.AllowiWeightBarCodeScanning = false;
		this.txtProduct.ApplyLineItemFilter = false;
		this.txtProduct.ClearAfterSelection = true;
		this.txtProduct.CombinitionCode = "";
		this.txtProduct.CombinitionID = 0;
		this.txtProduct.CombinitionName = "";
		this.txtProduct.CostPrice = 0.0;
		this.txtProduct.CustomerBarCodeEnabled = false;
		this.txtProduct.EditMask = "";
		this.txtProduct.FilterByLineItemCombo = null;
		this.txtProduct.IsLoyaltyClubItem = false;
		this.txtProduct.IsNewRecord = false;
		this.txtProduct.KeepFocus = true;
		this.txtProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProduct.LastSelectedLineItem = null;
		this.txtProduct.LineItemID = 0;
		this.txtProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj11 = this.txtProduct;
		location = new System.Drawing.Point(6, 99);
		obj11.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.NewMode = false;
		this.txtProduct.Price = 0.0;
		this.txtProduct.ProductCode = "";
		this.txtProduct.ProductCombinitionID = 0;
		this.txtProduct.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductID = 0;
		this.txtProduct.ProductItemID = 0;
		this.txtProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj12 = this.txtProduct;
		size = new System.Drawing.Size(210, 20);
		obj12.Size = size;
		this.txtProduct.SizeCode = "";
		this.txtProduct.SizeID = 0;
		this.txtProduct.SizeName = "";
		this.txtProduct.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProduct.Stock = 0.0;
		this.txtProduct.TabIndex = 2;
		this.txtProduct.Tag = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lblProductRange.AutoSize = true;
		System.Windows.Forms.Label label = this.lblProductRange;
		location = new System.Drawing.Point(3, 6);
		label.Location = location;
		this.lblProductRange.Name = "lblProductRange";
		System.Windows.Forms.Label label2 = this.lblProductRange;
		size = new System.Drawing.Size(79, 13);
		label2.Size = size;
		this.lblProductRange.TabIndex = 76;
		this.lblProductRange.Text = "Product Range";
		this.lblSeparator.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSeparator;
		location = new System.Drawing.Point(262, 2);
		label3.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label4 = this.lblSeparator;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.lblSeparator.TabIndex = 77;
		this.lblSeparator.Text = "_";
		this.txtProductTo.AllowHold = false;
		this.txtProductTo.AllowiWeightBarCodeScanning = false;
		this.txtProductTo.ApplyLineItemFilter = false;
		this.txtProductTo.ClearAfterSelection = false;
		this.txtProductTo.CombinitionCode = "";
		this.txtProductTo.CombinitionID = 0;
		this.txtProductTo.CombinitionName = "";
		this.txtProductTo.CostPrice = 0.0;
		this.txtProductTo.CustomerBarCodeEnabled = false;
		this.txtProductTo.EditMask = null;
		this.txtProductTo.FilterByLineItemCombo = null;
		this.txtProductTo.IsLoyaltyClubItem = false;
		this.txtProductTo.IsNewRecord = true;
		this.txtProductTo.KeepFocus = false;
		this.txtProductTo.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductTo.LastSelectedLineItem = null;
		this.txtProductTo.LineItemID = 0;
		this.txtProductTo.LineItemName = "";
		Candela.uiCtrlProductCode obj13 = this.txtProductTo;
		location = new System.Drawing.Point(281, 4);
		obj13.Location = location;
		this.txtProductTo.Name = "txtProductTo";
		this.txtProductTo.NewMode = true;
		this.txtProductTo.Price = 0.0;
		this.txtProductTo.ProductCode = "";
		this.txtProductTo.ProductCombinitionID = 0;
		this.txtProductTo.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductTo.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductTo.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductTo.ProductID = 0;
		this.txtProductTo.ProductItemID = 0;
		this.txtProductTo.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductTo.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj14 = this.txtProductTo;
		size = new System.Drawing.Size(163, 20);
		obj14.Size = size;
		this.txtProductTo.SizeCode = "";
		this.txtProductTo.SizeID = 0;
		this.txtProductTo.SizeName = "";
		this.txtProductTo.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductTo.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductTo.Stock = 0.0;
		this.txtProductTo.TabIndex = 73;
		this.txtProductTo.Tag = null;
		this.txtProductTo.UsingForSessions = false;
		this.txtProductTo.VAT = 0.0;
		this.txtProductTo.VatType = "";
		this.txtProductTo.VatValue = 0.0;
		this.txtProductTo.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductFrom.AllowHold = false;
		this.txtProductFrom.AllowiWeightBarCodeScanning = false;
		this.txtProductFrom.ApplyLineItemFilter = false;
		this.txtProductFrom.ClearAfterSelection = false;
		this.txtProductFrom.CombinitionCode = "";
		this.txtProductFrom.CombinitionID = 0;
		this.txtProductFrom.CombinitionName = "";
		this.txtProductFrom.CostPrice = 0.0;
		this.txtProductFrom.CustomerBarCodeEnabled = false;
		this.txtProductFrom.EditMask = null;
		this.txtProductFrom.FilterByLineItemCombo = null;
		this.txtProductFrom.IsLoyaltyClubItem = false;
		this.txtProductFrom.IsNewRecord = true;
		this.txtProductFrom.KeepFocus = false;
		this.txtProductFrom.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductFrom.LastSelectedLineItem = null;
		this.txtProductFrom.LineItemID = 0;
		this.txtProductFrom.LineItemName = "";
		Candela.uiCtrlProductCode obj15 = this.txtProductFrom;
		location = new System.Drawing.Point(93, 4);
		obj15.Location = location;
		this.txtProductFrom.Name = "txtProductFrom";
		this.txtProductFrom.NewMode = true;
		this.txtProductFrom.Price = 0.0;
		this.txtProductFrom.ProductCode = "";
		this.txtProductFrom.ProductCombinitionID = 0;
		this.txtProductFrom.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductFrom.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductFrom.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductFrom.ProductID = 0;
		this.txtProductFrom.ProductItemID = 0;
		this.txtProductFrom.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductFrom.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductFrom.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj16 = this.txtProductFrom;
		size = new System.Drawing.Size(163, 20);
		obj16.Size = size;
		this.txtProductFrom.SizeCode = "";
		this.txtProductFrom.SizeID = 0;
		this.txtProductFrom.SizeName = "";
		this.txtProductFrom.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductFrom.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductFrom.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductFrom.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductFrom.Stock = 0.0;
		this.txtProductFrom.TabIndex = 72;
		this.txtProductFrom.Tag = null;
		this.txtProductFrom.UsingForSessions = false;
		this.txtProductFrom.VAT = 0.0;
		this.txtProductFrom.VatType = "";
		this.txtProductFrom.VatValue = 0.0;
		this.txtProductFrom.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = "lblHeading";
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj17 = this.lstLineItems;
		location = new System.Drawing.Point(0, 58);
		obj17.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj18 = this.lstLineItems;
		size = new System.Drawing.Size(145, 229);
		obj18.Size = size;
		this.lstLineItems.TabIndex = 70;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.btnLoadFromFileProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnLoadFromFileProducts;
		location = new System.Drawing.Point(6, 125);
		button5.Location = location;
		this.btnLoadFromFileProducts.Name = "btnLoadFromFileProducts";
		System.Windows.Forms.Button button6 = this.btnLoadFromFileProducts;
		size = new System.Drawing.Size(210, 23);
		button6.Size = size;
		this.btnLoadFromFileProducts.TabIndex = 5;
		this.btnLoadFromFileProducts.Text = "Load from File";
		this.btnLoadFromFileProducts.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Text Files|*.txt";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		this.Controls.Add(this.lblSeparator);
		this.Controls.Add(this.lblProductRange);
		this.Controls.Add(this.txtProductTo);
		this.Controls.Add(this.txtProductFrom);
		this.Controls.Add(this.tbProductAttributes);
		this.Controls.Add(this.lstLineItems);
		this.Name = "uiCtrlReportCriteria";
		size = new System.Drawing.Size(756, 307);
		this.Size = size;
		this.tbProductAttributes.ResumeLayout(false);
		this.TabPgBasic.ResumeLayout(false);
		this.TabPgAdvance.ResumeLayout(false);
		this.TabPgAdvance.PerformLayout();
		this.tabpgSelectedProducts.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			if (_BasicLineItemIDs.Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				return;
			}
			frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(BasicLineItemIDs, EnableSizeAndColor);
			frmAttributeSelectionHelp2.EnableSizeAndColor = EnableSizeAndColor;
			Cursor = Cursors.WaitCursor;
			frmAttributeSelectionHelp2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, frmAttributeSelectionHelp2.Name);
			if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
			{
				txtComments.Text = frmAttributeSelectionHelp2.SearchCriteria;
			}
			else
			{
				ClearCriteriaTextBox();
			}
			_CategoryIDs = frmAttributeSelectionHelp2.CategoryIDs;
			_SubCategoryIDs = frmAttributeSelectionHelp2.SubCategoryIDs;
			_ProductGroupIDs = frmAttributeSelectionHelp2.ProductGroupIDs;
			_ProductVar1IDs = frmAttributeSelectionHelp2.ProductVar1IDs;
			_ProductVar2IDs = frmAttributeSelectionHelp2.ProductVar2IDs;
			_ProductVar3IDs = frmAttributeSelectionHelp2.ProductVar3IDs;
			_ProductVar4IDs = frmAttributeSelectionHelp2.ProductVar4IDs;
			_ProductVar5IDs = frmAttributeSelectionHelp2.ProductVar5IDs;
			_PurchaseTypeIDs = frmAttributeSelectionHelp2.PurchaseTypeIDs;
			_SupplierIDs = frmAttributeSelectionHelp2.SupplierIDs;
			_AcquireTypeIDs = frmAttributeSelectionHelp2.AcquireTypeIDs;
			_ManufacturerIDs = frmAttributeSelectionHelp2.ManufacturerIDs;
			_DesignIDs = frmAttributeSelectionHelp2.DesignIDs;
			_CalSeasonIDs = frmAttributeSelectionHelp2.CalSeasonIDs;
			_CreationDateFrom = frmAttributeSelectionHelp2.CreationDateFrom;
			_ProductStatus = frmAttributeSelectionHelp2.ProductStatus;
			_Pieces = frmAttributeSelectionHelp2.Pieces;
			_PriceFrom = frmAttributeSelectionHelp2.PriceFrom;
			_PriceTo = frmAttributeSelectionHelp2.PriceTo;
			_CreationDateTo = Conversions.ToString(frmAttributeSelectionHelp2.CreationDateTo);
			_CategoryNotIn = frmAttributeSelectionHelp2.CategoryNotIn;
			_SubCategoryNotIn = frmAttributeSelectionHelp2.SubCategoryNotIn;
			_CalSeasonNotIn = frmAttributeSelectionHelp2.CalSeasonNotIn;
			_SelectedDesignsNotIn = frmAttributeSelectionHelp2.SelectedDesignNotIn;
			_ManufacturerNotIn = frmAttributeSelectionHelp2.ManufacturerNotIn;
			_AcquireTypeNotIn = frmAttributeSelectionHelp2.AcquireTypeNotIn;
			_SupplierNotIn = frmAttributeSelectionHelp2.SupplierNotIn;
			_PurchaseTypeNotIn = frmAttributeSelectionHelp2.PurchaseTypeNotIn;
			_ProductVar5NotIn = frmAttributeSelectionHelp2.ProductVar5NotIn;
			_ProductVar4NotIn = frmAttributeSelectionHelp2.ProductVar4NotIn;
			_ProductVar3NotIn = frmAttributeSelectionHelp2.ProductVar3NotIn;
			_ProductVar2NotIn = frmAttributeSelectionHelp2.ProductVar2NotIn;
			_ProductVar1NotIn = frmAttributeSelectionHelp2.ProductVar1NotIn;
			_ProductGroupNotIn = frmAttributeSelectionHelp2.ProductGroupNotIn;
			_CombinitionIDs = frmAttributeSelectionHelp2.CombinitionIDs;
			_SizeIDs = frmAttributeSelectionHelp2.SizeIDs;
			BuildWhereString();
			Cursor = Cursors.Arrow;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstLineItems.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedIndex >= 0)
				{
					DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()]).Copy();
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Category Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
					{
						dataTable.Rows.RemoveAt(0);
					}
					lstCategory.ListItem.DataSource = null;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + e.IDs + ")");
					if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
					{
						lstCategory.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Category Name"].ColumnName;
						lstCategory.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Category ID"].ColumnName;
						lstCategory.ListItem.DataSource = filterDataFromDataTable;
						lstCategory.ListItem.SelectedIndex = -1;
					}
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()]).Copy();
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Product Group Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
					{
						dataTable.Rows.RemoveAt(0);
					}
					lstProductGroup.ListItem.DataSource = null;
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + e.IDs + ")");
					if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
					{
						lstProductGroup.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Product Group Name"].ColumnName;
						lstProductGroup.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Product Group ID"].ColumnName;
						lstProductGroup.ListItem.DataSource = filterDataFromDataTable;
						lstProductGroup.ListItem.SelectedIndex = -1;
					}
					dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()]).Copy();
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
					{
						dataTable.Rows.RemoveAt(0);
					}
					lstProductVar1.ListItem.DataSource = null;
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [Line Item ID] in (" + e.IDs + ")");
					if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
					{
						lstProductVar1.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"].ColumnName;
						lstProductVar1.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["ProductVariable1 ID"].ColumnName;
						lstProductVar1.ListItem.DataSource = filterDataFromDataTable;
						lstProductVar1.ListItem.SelectedIndex = -1;
					}
				}
				else
				{
					lstProductVar1.ListItem.DataSource = null;
					lstProductGroup.ListItem.DataSource = null;
					lstCategory.ListItem.DataSource = null;
				}
				_BasicLineItemIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstCategory.Name, TextCompare: false) == 0)
			{
				_BasicCategoryIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductGroup.Name, TextCompare: false) == 0)
			{
				_BasicProductGroupIDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar1.Name, TextCompare: false) == 0)
			{
				_BasicProductVar1IDs = e.IDs;
			}
			else if (Operators.CompareString(name, lstProductVar4.Name, TextCompare: false) == 0)
			{
				_BasicProductVar4IDs = e.IDs;
			}
			BuildWhereString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		ClearCriteriaTextBox();
		BuildWhereString();
	}

	private void TabPgAdvance_Click(object sender, EventArgs e)
	{
		ClearCriteriaTextBox();
		BuildWhereString();
	}

	public void ConfigureControl()
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			DataView dataView = ((!IsServiceLineItem) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [IsServiceLineItem] = 0 Or [IsServiceLineItem] is null ") : dataTable.DefaultView);
			dataView.Sort = "[Sort Order], Name";
			lstLineItems.ListItem.DisplayMember = dataTable.Columns["Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			lstLineItems.ListItem.DataSource = dataView;
			lstLineItems.ListItem.SelectedIndex = -1;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()]).Copy();
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstProductVar4.ListItem.DataSource = null;
			lstProductVar4.ListItem.DisplayMember = dataTable.Columns[global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"].ColumnName;
			lstProductVar4.ListItem.ValueMember = dataTable.Columns["ProductVariable4 ID"].ColumnName;
			lstProductVar4.ListItem.DataSource = dataTable;
			lstProductVar4.ListItem.SelectedIndex = -1;
			lstProductVar1.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
			lstProductVar4.HeadingText = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
			bool blnGetProductCodeOnly = false;
			txtProductTo.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(blnGetProductCodeOnly);
			txtProductFrom.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(blnGetProductCodeOnly);
			SetButtonImages();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ClearCriteriaTextBox()
	{
		txtComments.Text = "No Selected Criteria";
		BuildWhereString();
	}

	private void tbProductAttributes_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (tbProductAttributes.SelectedTab == TabPgAdvance)
			{
				ClearCriteriaTextBox();
			}
			BuildWhereString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void BuildWhereString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (Operators.CompareString(BasicLineItemIDs, "", TextCompare: false) != 0)
		{
			stringBuilder.AppendLine(" tblDefProducts.line_item_id IN (" + BasicLineItemIDs + ")");
		}
		if (tbProductAttributes.SelectedTab == TabPgBasic)
		{
			if (lstCategory.ListItem.SelectedItems.Count > 0)
			{
				stringBuilder.AppendLine("AND tblDefProducts.category_ID IN (" + BasicCategoryIDs + ")");
			}
			if (lstProductVar4.ListItem.SelectedItems.Count > 0)
			{
				stringBuilder.AppendLine("AND tblDefProducts.Gender IN (" + BasicProductVar4IDs + ")");
			}
			if (lstProductGroup.ListItem.SelectedItems.Count > 0)
			{
				stringBuilder.AppendLine("AND tblDefProducts.product_group_id IN (" + BasicProductGroupIDs + ")");
			}
			if (lstProductVar1.ListItem.SelectedItems.Count > 0)
			{
				stringBuilder.AppendLine("AND tblDefProducts.age_groups_id IN (" + BasicProductVar1IDs + ")");
			}
		}
		else if (tbProductAttributes.SelectedTab == TabPgAdvance)
		{
			if (Operators.CompareString(CategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.category_ID IN (" + CategoryIDs.Trim() + ")");
			}
			if (Operators.CompareString(CombinitionIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblproductitem.combinition_id IN (" + CombinitionIDs.Trim() + ")");
			}
			if (Operators.CompareString(SizeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblproductitem.size_id IN (" + SizeIDs.Trim() + ")");
			}
			if (Operators.CompareString(SubCategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND  tblDefProducts.subcategory_id IN (" + SubCategoryIDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductVar4IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Gender IN (" + ProductVar4IDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductVar3IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.product_life_type IN (" + ProductVar3IDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductGroupIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.product_group_id IN (" + ProductGroupIDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductVar1IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.age_groups_id IN (" + ProductVar1IDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductVar5IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Value_Addition_By_ID IN (" + ProductVar5IDs.Trim() + ")");
			}
			if (Operators.CompareString(ProductVar2IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Packaging_code_id IN (" + ProductVar2IDs.Trim() + ")");
			}
			if (Operators.CompareString(CalSeasonIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.calendar_season_id IN (" + CalSeasonIDs.Trim() + ")");
			}
			if (Operators.CompareString(SupplierIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.supplier_id IN (" + SupplierIDs.Trim() + ")");
			}
			if (Operators.CompareString(DesignIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Basic_designed IN (" + DesignIDs.Trim() + ")");
			}
			if (Operators.CompareString(AcquireTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.acquire_type IN (" + AcquireTypeIDs.Trim() + ")");
			}
			if (Operators.CompareString(PurchaseTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Purchase_type IN (" + PurchaseTypeIDs.Trim() + ")");
			}
			if (Operators.CompareString(ManufacturerIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Manufacture_type IN (" + ManufacturerIDs.Trim() + ")");
			}
			if (Operators.CompareString(CreationDateFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Creation_date >= ' " + CreationDateFrom.Trim() + "'");
			}
			if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(CreationDateTo, null, "Trim", new object[0], null, null, null), string.Empty, TextCompare: false))
			{
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND tblDefProducts.Creation_date <= ' ", NewLateBinding.LateGet(CreationDateTo, null, "Trim", new object[0], null, null, null)), "'")));
			}
			if (Operators.CompareString(Pieces.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProducts.Number_of_Pieces =  " + Pieces.Trim() + "");
			}
			int num = 0;
			if (Operators.CompareString(PriceFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProductPrice.product_price  >=  '" + PriceFrom.Trim() + "'");
				num = 1;
			}
			if (Operators.CompareString(PriceTo.Trim(), string.Empty, TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblDefProductPrice.product_price  <=  '" + PriceTo.Trim() + "'");
				num = 1;
			}
			if (num == 1)
			{
			}
			if (Operators.CompareString(ProductStatus.Trim(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(ProductStatus, "Activated", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" AND tblDefProducts.status  <> 0 ");
				}
				else if (Operators.CompareString(ProductStatus, "Deactivated", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" AND tblDefProducts.status  = 0 ");
				}
			}
		}
		if (Operators.CompareString(txtProductFrom.txtProductCode.Text.Trim(), string.Empty, TextCompare: false) != 0)
		{
			string[] array = txtProductFrom.txtProductCode.Text.Trim().Split('=');
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine("tblDefProducts.Product_number >=  '" + array[0].ToString().Trim() + "'");
			}
			else
			{
				stringBuilder.AppendLine(" AND  tblDefProducts.Product_number >=  '" + array[0].ToString().Trim() + "'");
			}
		}
		if (Operators.CompareString(txtProductTo.txtProductCode.Text.Trim(), string.Empty, TextCompare: false) != 0)
		{
			string[] array2 = txtProductTo.txtProductCode.Text.Trim().Split('=');
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine("tblDefProducts.Product_number <=  '" + array2[0].ToString().Trim() + "'");
			}
			else
			{
				stringBuilder.AppendLine(" AND  tblDefProducts.Product_number <=  '" + array2[0].ToString().Trim() + "'");
			}
		}
		stringBuilder.AppendLine(" AND tblDefProductPrice.end_date Is Null");
		if (tbProductAttributes.SelectedTab == tabpgSelectedProducts)
		{
			stringBuilder = new StringBuilder();
			if (Operators.CompareString(BasicLineItemIDs, "", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" tblDefProducts.line_item_id IN (" + BasicLineItemIDs + ")");
			}
			if (lstProductList.ListItem.Items.Count > 0)
			{
				string text = string.Empty;
				foreach (object item in lstProductList.ListItem.Items)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(item);
					string right = Conversions.ToString(objectValue).Split(' ')[0];
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",'", "'")), right), "'"));
				}
				stringBuilder.AppendLine(" and tblDefProducts.Product_Code in(" + text + ")");
				_SelectedProductTab = text;
			}
			stringBuilder.AppendLine(" AND tblDefProductPrice.end_date Is Null");
		}
		_WhereString = stringBuilder.ToString();
	}

	private void SetButtonImages()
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

	private void txtProductFrom_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			txtProductTo.ProductID = sender.ProductID;
			txtProductTo.ProductItemID = sender.ProductItemID;
			txtProductTo.txtProductCode.Text = sender.txtProductCode.Text;
			txtProductTo.Text = sender.txtProductCode.Text;
			BuildWhereString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductTo_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			BuildWhereString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSpecificProducts_Click(object sender, EventArgs e)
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

	/// <summary>
	///  CR # 3745
	///  </summary>
	/// <param name="sender"></param>
	/// <remarks></remarks>
	private void btnRemove_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				short num = (short)(lstProductList.ListItem.SelectedItems.Count - 1);
				short num2 = 0;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					lstProductList.ListItem.Items.Remove(RuntimeHelpers.GetObjectValue(lstProductList.ListItem.SelectedItems[0]));
					num2 = (short)unchecked(num2 + 1);
				}
				BuildWhereString();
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

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			string text = sender.ProductCode + "    " + sender.ProductName;
			if (!lstProductList.ListItem.Items.Contains(text))
			{
				lstProductList.ListItem.Items.Add(text);
				BuildWhereString();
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

	/// <summary>
	///  CR # 4504
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void btnLoadFromFileProducts_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog1.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void OpenFileDialog1_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			string[] array = File.ReadAllLines(OpenFileDialog1.FileName);
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (!string.IsNullOrEmpty(value))
				{
					txtProduct.txtProductCode.Text = value;
					txtProduct.txtProductCode.Focus();
					txtProduct.txtProductCode_Validating(txtProduct.txtProductCode, null);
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
}
