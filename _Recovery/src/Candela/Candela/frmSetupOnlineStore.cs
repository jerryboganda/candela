using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSetupOnlineStore : Form
{
	public enum GridColumns
	{
		ProductName,
		ProductCode,
		OnlineProductId,
		OnlineVariantId,
		ShopifyInventoryItemId
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("StoreSetupGroupBox")]
	private GroupBox _StoreSetupGroupBox;

	[AccessedThroughProperty("txtApiPass")]
	private TextBox _txtApiPass;

	[AccessedThroughProperty("txtApiKey")]
	private TextBox _txtApiKey;

	[AccessedThroughProperty("txtShopifyUrl")]
	private TextBox _txtShopifyUrl;

	[AccessedThroughProperty("chkEnableIntegration")]
	private CheckBox _chkEnableIntegration;

	[AccessedThroughProperty("StoreMappingGroupBox")]
	private GroupBox _StoreMappingGroupBox;

	[AccessedThroughProperty("CmbShopifyLocations")]
	private ComboBox _CmbShopifyLocations;

	[AccessedThroughProperty("CmbShops")]
	private ComboBox _CmbShops;

	[AccessedThroughProperty("SyncItemGroupBox")]
	private GroupBox _SyncItemGroupBox;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("BtnFirstStep")]
	private Button _BtnFirstStep;

	[AccessedThroughProperty("btnSecondStep")]
	private Button _btnSecondStep;

	[AccessedThroughProperty("btnThirdStep")]
	private Button _btnThirdStep;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnItemSyncHelp")]
	private Button _btnItemSyncHelp;

	[AccessedThroughProperty("btnUpdateFlag")]
	private Button _btnUpdateFlag;

	[AccessedThroughProperty("pbProductSync")]
	private ProgressBar _pbProductSync;

	[AccessedThroughProperty("lblvalidating")]
	private Label _lblvalidating;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblCount")]
	private Label _lblCount;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("SetupTab")]
	private TabPage _SetupTab;

	[AccessedThroughProperty("AttributeTab")]
	private TabPage _AttributeTab;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnValidateUrl")]
	private Button _btnValidateUrl;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("btnEconnectServiceInfo")]
	private Button _btnEconnectServiceInfo;

	[AccessedThroughProperty("txtBaseUrl")]
	private TextBox _txtBaseUrl;

	[AccessedThroughProperty("ShopifyAttrGroupBox")]
	private GroupBox _ShopifyAttrGroupBox;

	[AccessedThroughProperty("chkShopifyCollection")]
	private CheckBox _chkShopifyCollection;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CandelaAttrGroupBox")]
	private GroupBox _CandelaAttrGroupBox;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("LinkVendor")]
	private LinkLabel _LinkVendor;

	[AccessedThroughProperty("chkShopifyVendor")]
	private CheckBox _chkShopifyVendor;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("LinkProductType")]
	private LinkLabel _LinkProductType;

	[AccessedThroughProperty("chkShopifyProductType")]
	private CheckBox _chkShopifyProductType;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("LinkTags")]
	private LinkLabel _LinkTags;

	[AccessedThroughProperty("chkShopifyTags")]
	private CheckBox _chkShopifyTags;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("LinkCollection")]
	private LinkLabel _LinkCollection;

	[AccessedThroughProperty("TagsGroupBox")]
	private GroupBox _TagsGroupBox;

	[AccessedThroughProperty("CollectionGroupBox")]
	private GroupBox _CollectionGroupBox;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("chkTagsDepartments")]
	private CheckBox _chkTagsDepartments;

	[AccessedThroughProperty("CandelaCollectionGroupBox")]
	private GroupBox _CandelaCollectionGroupBox;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("chkCollectionDepartments")]
	private CheckBox _chkCollectionDepartments;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("chkTagsAttr5")]
	private CheckBox _chkTagsAttr5;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("chkTagsAttr4")]
	private CheckBox _chkTagsAttr4;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("chkTagsAttr2")]
	private CheckBox _chkTagsAttr2;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("chkTagsAttr1")]
	private CheckBox _chkTagsAttr1;

	[AccessedThroughProperty("lblProductVariable5")]
	private Label _lblProductVariable5;

	[AccessedThroughProperty("lblProductVariable4")]
	private Label _lblProductVariable4;

	[AccessedThroughProperty("lblAcquireType")]
	private Label _lblAcquireType;

	[AccessedThroughProperty("lblProductVariable2")]
	private Label _lblProductVariable2;

	[AccessedThroughProperty("lblProductVariable1")]
	private Label _lblProductVariable1;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("chkTagsSeason")]
	private CheckBox _chkTagsSeason;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("lblManufacturer")]
	private Label _lblManufacturer;

	[AccessedThroughProperty("chkTagsManufacturing")]
	private CheckBox _chkTagsManufacturing;

	[AccessedThroughProperty("GroupBox21")]
	private GroupBox _GroupBox21;

	[AccessedThroughProperty("lblProductVariable3")]
	private Label _lblProductVariable3;

	[AccessedThroughProperty("chkTagsAttr3")]
	private CheckBox _chkTagsAttr3;

	[AccessedThroughProperty("GroupBox222")]
	private GroupBox _GroupBox222;

	[AccessedThroughProperty("chkTagsPurchaseType")]
	private CheckBox _chkTagsPurchaseType;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("chkTagsAcquireType")]
	private CheckBox _chkTagsAcquireType;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("chkTagsSubCategory")]
	private CheckBox _chkTagsSubCategory;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("chkTagsCategory")]
	private CheckBox _chkTagsCategory;

	[AccessedThroughProperty("lblCalendarSeason")]
	private Label _lblCalendarSeason;

	[AccessedThroughProperty("lblCategory")]
	private Label _lblCategory;

	[AccessedThroughProperty("lblSubCategory")]
	private Label _lblSubCategory;

	[AccessedThroughProperty("rdbPtypeSubCategory")]
	private RadioButton _rdbPtypeSubCategory;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("rdbPtypeCategory")]
	private RadioButton _rdbPtypeCategory;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("rdbPtypeDepartments")]
	private RadioButton _rdbPtypeDepartments;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("ProductTypeGroupBox")]
	private GroupBox _ProductTypeGroupBox;

	[AccessedThroughProperty("VendorGroupBox")]
	private GroupBox _VendorGroupBox;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("chkVendorSupplier")]
	private CheckBox _chkVendorSupplier;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("chkRestrictPriceSync")]
	private CheckBox _chkRestrictPriceSync;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("NUDTimeDiffForOrderSync")]
	private NumericUpDown _NUDTimeDiffForOrderSync;

	[AccessedThroughProperty("LinkLabel2")]
	private LinkLabel _LinkLabel2;

	[AccessedThroughProperty("TabResync")]
	private TabPage _TabResync;

	[AccessedThroughProperty("btnResyncStock")]
	private Button _btnResyncStock;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkTestMode")]
	private CheckBox _chkTestMode;

	[AccessedThroughProperty("ConfigurationTab")]
	private TabPage _ConfigurationTab;

	[AccessedThroughProperty("chkSyncStock")]
	private CheckBox _chkSyncStock;

	[AccessedThroughProperty("GroupBox22")]
	private GroupBox _GroupBox22;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdWebItem")]
	private GridEX _grdWebItem;

	[AccessedThroughProperty("btnGenerateGrid")]
	private Button _btnGenerateGrid;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBoxForMultiShop")]
	private GroupBox _GroupBoxForMultiShop;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnIntegrationHealthCheck")]
	private Button _btnIntegrationHealthCheck;

	[AccessedThroughProperty("lblIntegrationHealthCheck")]
	private Label _lblIntegrationHealthCheck;

	[AccessedThroughProperty("lblLastSyncTime")]
	private Label _lblLastSyncTime;

	private NameValueCollection mobjControlList;

	private SystemConfigurationDAL ObjDal;

	private ProductDAL productDal;

	private int TotalIterations;

	private int IterationCompleted;

	private int TotalProductCount;

	private int BatchSize;

	private string BaseURL;

	private object IterationNo;

	private List<OnlineProductAttributeMapping> SavedAttributeMapping;

	internal virtual GroupBox StoreSetupGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _StoreSetupGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StoreSetupGroupBox = value;
		}
	}

	internal virtual TextBox txtApiPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtApiPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtApiPass = value;
		}
	}

	internal virtual TextBox txtApiKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtApiKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtApiKey = value;
		}
	}

	internal virtual TextBox txtShopifyUrl
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopifyUrl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopifyUrl = value;
		}
	}

	internal virtual CheckBox chkEnableIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkEnableIntegration_CheckedChanged;
			if (_chkEnableIntegration != null)
			{
				_chkEnableIntegration.CheckedChanged -= value2;
			}
			_chkEnableIntegration = value;
			if (_chkEnableIntegration != null)
			{
				_chkEnableIntegration.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox StoreMappingGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _StoreMappingGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_StoreMappingGroupBox = value;
		}
	}

	internal virtual ComboBox CmbShopifyLocations
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbShopifyLocations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbShopifyLocations = value;
		}
	}

	internal virtual ComboBox CmbShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbShops = value;
		}
	}

	internal virtual GroupBox SyncItemGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SyncItemGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SyncItemGroupBox = value;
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

	internal virtual Button BtnFirstStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnFirstStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnFirstStep_Click;
			if (_BtnFirstStep != null)
			{
				_BtnFirstStep.Click -= value2;
			}
			_BtnFirstStep = value;
			if (_BtnFirstStep != null)
			{
				_BtnFirstStep.Click += value2;
			}
		}
	}

	internal virtual Button btnSecondStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSecondStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSecondStep_Click;
			if (_btnSecondStep != null)
			{
				_btnSecondStep.Click -= value2;
			}
			_btnSecondStep = value;
			if (_btnSecondStep != null)
			{
				_btnSecondStep.Click += value2;
			}
		}
	}

	internal virtual Button btnThirdStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnThirdStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnThirdStep_Click;
			if (_btnThirdStep != null)
			{
				_btnThirdStep.Click -= value2;
			}
			_btnThirdStep = value;
			if (_btnThirdStep != null)
			{
				_btnThirdStep.Click += value2;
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

	internal virtual Button btnItemSyncHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnItemSyncHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnItemSyncHelp = value;
		}
	}

	internal virtual Button btnUpdateFlag
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateFlag;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateFlag_Click;
			if (_btnUpdateFlag != null)
			{
				_btnUpdateFlag.Click -= value2;
			}
			_btnUpdateFlag = value;
			if (_btnUpdateFlag != null)
			{
				_btnUpdateFlag.Click += value2;
			}
		}
	}

	internal virtual ProgressBar pbProductSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbProductSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbProductSync = value;
		}
	}

	internal virtual Label lblvalidating
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblvalidating;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblvalidating = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label lblCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCount = value;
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

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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
			EventHandler value2 = TabControl1_Click;
			if (_TabControl1 != null)
			{
				_TabControl1.Click -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Click += value2;
			}
		}
	}

	internal virtual TabPage SetupTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _SetupTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SetupTab = value;
		}
	}

	internal virtual TabPage AttributeTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _AttributeTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_AttributeTab = value;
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

	internal virtual Button btnValidateUrl
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnValidateUrl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnValidateUrl_Click;
			if (_btnValidateUrl != null)
			{
				_btnValidateUrl.Click -= value2;
			}
			_btnValidateUrl = value;
			if (_btnValidateUrl != null)
			{
				_btnValidateUrl.Click += value2;
			}
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Button btnEconnectServiceInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEconnectServiceInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnEconnectServiceInfo = value;
		}
	}

	internal virtual TextBox txtBaseUrl
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBaseUrl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBaseUrl = value;
		}
	}

	internal virtual GroupBox ShopifyAttrGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShopifyAttrGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ShopifyAttrGroupBox = value;
		}
	}

	internal virtual CheckBox chkShopifyCollection
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopifyCollection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShopifyCollection = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual GroupBox CandelaAttrGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _CandelaAttrGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CandelaAttrGroupBox = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual LinkLabel LinkVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkCollection_LinkClicked;
			if (_LinkVendor != null)
			{
				_LinkVendor.LinkClicked -= value2;
			}
			_LinkVendor = value;
			if (_LinkVendor != null)
			{
				_LinkVendor.LinkClicked += value2;
			}
		}
	}

	internal virtual CheckBox chkShopifyVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopifyVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShopifyVendor = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual LinkLabel LinkProductType
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkProductType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkCollection_LinkClicked;
			if (_LinkProductType != null)
			{
				_LinkProductType.LinkClicked -= value2;
			}
			_LinkProductType = value;
			if (_LinkProductType != null)
			{
				_LinkProductType.LinkClicked += value2;
			}
		}
	}

	internal virtual CheckBox chkShopifyProductType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopifyProductType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShopifyProductType = value;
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

	internal virtual LinkLabel LinkTags
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkCollection_LinkClicked;
			if (_LinkTags != null)
			{
				_LinkTags.LinkClicked -= value2;
			}
			_LinkTags = value;
			if (_LinkTags != null)
			{
				_LinkTags.LinkClicked += value2;
			}
		}
	}

	internal virtual CheckBox chkShopifyTags
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShopifyTags;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShopifyTags = value;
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

	internal virtual LinkLabel LinkCollection
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkCollection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkCollection_LinkClicked;
			if (_LinkCollection != null)
			{
				_LinkCollection.LinkClicked -= value2;
			}
			_LinkCollection = value;
			if (_LinkCollection != null)
			{
				_LinkCollection.LinkClicked += value2;
			}
		}
	}

	internal virtual GroupBox TagsGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _TagsGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TagsGroupBox = value;
		}
	}

	internal virtual GroupBox CollectionGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _CollectionGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CollectionGroupBox = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual CheckBox chkTagsDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsDepartments = value;
		}
	}

	internal virtual GroupBox CandelaCollectionGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _CandelaCollectionGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CandelaCollectionGroupBox = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual CheckBox chkCollectionDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCollectionDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCollectionDepartments = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual CheckBox chkTagsAttr5
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAttr5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAttr5 = value;
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual CheckBox chkTagsAttr4
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAttr4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAttr4 = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual CheckBox chkTagsAttr2
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAttr2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAttr2 = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual CheckBox chkTagsAttr1
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAttr1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAttr1 = value;
		}
	}

	internal virtual Label lblProductVariable5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable5 = value;
		}
	}

	internal virtual Label lblProductVariable4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable4 = value;
		}
	}

	internal virtual Label lblAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAcquireType = value;
		}
	}

	internal virtual Label lblProductVariable2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable2 = value;
		}
	}

	internal virtual Label lblProductVariable1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable1 = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual CheckBox chkTagsSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsSeason = value;
		}
	}

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
		}
	}

	internal virtual Label lblManufacturer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblManufacturer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblManufacturer = value;
		}
	}

	internal virtual CheckBox chkTagsManufacturing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsManufacturing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsManufacturing = value;
		}
	}

	internal virtual GroupBox GroupBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox21 = value;
		}
	}

	internal virtual Label lblProductVariable3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable3 = value;
		}
	}

	internal virtual CheckBox chkTagsAttr3
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAttr3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAttr3 = value;
		}
	}

	internal virtual GroupBox GroupBox222
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox222;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox222 = value;
		}
	}

	internal virtual CheckBox chkTagsPurchaseType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsPurchaseType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsPurchaseType = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual CheckBox chkTagsAcquireType
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsAcquireType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsAcquireType = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual CheckBox chkTagsSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsSubCategory = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual CheckBox chkTagsCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagsCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTagsCategory = value;
		}
	}

	internal virtual Label lblCalendarSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCalendarSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCalendarSeason = value;
		}
	}

	internal virtual Label lblCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCategory = value;
		}
	}

	internal virtual Label lblSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubCategory = value;
		}
	}

	internal virtual RadioButton rdbPtypeSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbPtypeSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbPtypeSubCategory = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual RadioButton rdbPtypeCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbPtypeCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbPtypeCategory = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual RadioButton rdbPtypeDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbPtypeDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbPtypeDepartments = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual GroupBox ProductTypeGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductTypeGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProductTypeGroupBox = value;
		}
	}

	internal virtual GroupBox VendorGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _VendorGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VendorGroupBox = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual CheckBox chkVendorSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkVendorSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkVendorSupplier = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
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
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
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

	internal virtual LinkLabel LinkLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LinkLabel1 = value;
		}
	}

	internal virtual CheckBox chkRestrictPriceSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRestrictPriceSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRestrictPriceSync = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual NumericUpDown NUDTimeDiffForOrderSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _NUDTimeDiffForOrderSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NUDTimeDiffForOrderSync = value;
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LinkLabel2 = value;
		}
	}

	internal virtual TabPage TabResync
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabResync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabResync = value;
		}
	}

	internal virtual Button btnResyncStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResyncStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResyncStock_Click;
			if (_btnResyncStock != null)
			{
				_btnResyncStock.Click -= value2;
			}
			_btnResyncStock = value;
			if (_btnResyncStock != null)
			{
				_btnResyncStock.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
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
			_grdAllRecords = value;
		}
	}

	internal virtual CheckBox chkTestMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTestMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTestMode = value;
		}
	}

	internal virtual TabPage ConfigurationTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _ConfigurationTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ConfigurationTab = value;
		}
	}

	internal virtual CheckBox chkSyncStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSyncStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSyncStock = value;
		}
	}

	internal virtual GroupBox GroupBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox22 = value;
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

	internal virtual GridEX grdWebItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWebItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdWebItem = value;
		}
	}

	internal virtual Button btnGenerateGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateGrid_Click;
			if (_btnGenerateGrid != null)
			{
				_btnGenerateGrid.Click -= value2;
			}
			_btnGenerateGrid = value;
			if (_btnGenerateGrid != null)
			{
				_btnGenerateGrid.Click += value2;
			}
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

	internal virtual GroupBox GroupBoxForMultiShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxForMultiShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxForMultiShop = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

	internal virtual Button btnIntegrationHealthCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnIntegrationHealthCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnIntegrationHealthCheck_Click;
			if (_btnIntegrationHealthCheck != null)
			{
				_btnIntegrationHealthCheck.Click -= value2;
			}
			_btnIntegrationHealthCheck = value;
			if (_btnIntegrationHealthCheck != null)
			{
				_btnIntegrationHealthCheck.Click += value2;
			}
		}
	}

	internal virtual Label lblIntegrationHealthCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIntegrationHealthCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIntegrationHealthCheck = value;
		}
	}

	internal virtual Label lblLastSyncTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLastSyncTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLastSyncTime = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSetupOnlineStore));
		this.StoreSetupGroupBox = new System.Windows.Forms.GroupBox();
		this.chkTestMode = new System.Windows.Forms.CheckBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblvalidating = new System.Windows.Forms.Label();
		this.btnUpdateFlag = new System.Windows.Forms.Button();
		this.BtnFirstStep = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtApiPass = new System.Windows.Forms.TextBox();
		this.txtApiKey = new System.Windows.Forms.TextBox();
		this.txtShopifyUrl = new System.Windows.Forms.TextBox();
		this.chkEnableIntegration = new System.Windows.Forms.CheckBox();
		this.lblIntegrationHealthCheck = new System.Windows.Forms.Label();
		this.btnIntegrationHealthCheck = new System.Windows.Forms.Button();
		this.StoreMappingGroupBox = new System.Windows.Forms.GroupBox();
		this.btnSecondStep = new System.Windows.Forms.Button();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.CmbShopifyLocations = new System.Windows.Forms.ComboBox();
		this.CmbShops = new System.Windows.Forms.ComboBox();
		this.SyncItemGroupBox = new System.Windows.Forms.GroupBox();
		this.pbProductSync = new System.Windows.Forms.ProgressBar();
		this.btnItemSyncHelp = new System.Windows.Forms.Button();
		this.lblCount = new System.Windows.Forms.Label();
		this.btnThirdStep = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.SetupTab = new System.Windows.Forms.TabPage();
		this.lblLastSyncTime = new System.Windows.Forms.Label();
		this.GroupBoxForMultiShop = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnValidateUrl = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnEconnectServiceInfo = new System.Windows.Forms.Button();
		this.txtBaseUrl = new System.Windows.Forms.TextBox();
		this.AttributeTab = new System.Windows.Forms.TabPage();
		this.Label16 = new System.Windows.Forms.Label();
		this.CandelaAttrGroupBox = new System.Windows.Forms.GroupBox();
		this.VendorGroupBox = new System.Windows.Forms.GroupBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.chkVendorSupplier = new System.Windows.Forms.CheckBox();
		this.ProductTypeGroupBox = new System.Windows.Forms.GroupBox();
		this.rdbPtypeDepartments = new System.Windows.Forms.RadioButton();
		this.rdbPtypeSubCategory = new System.Windows.Forms.RadioButton();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.rdbPtypeCategory = new System.Windows.Forms.RadioButton();
		this.TagsGroupBox = new System.Windows.Forms.GroupBox();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.lblSubCategory = new System.Windows.Forms.Label();
		this.chkTagsSubCategory = new System.Windows.Forms.CheckBox();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.lblCategory = new System.Windows.Forms.Label();
		this.chkTagsCategory = new System.Windows.Forms.CheckBox();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.GroupBox222 = new System.Windows.Forms.GroupBox();
		this.chkTagsPurchaseType = new System.Windows.Forms.CheckBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.lblCalendarSeason = new System.Windows.Forms.Label();
		this.chkTagsSeason = new System.Windows.Forms.CheckBox();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.lblManufacturer = new System.Windows.Forms.Label();
		this.chkTagsManufacturing = new System.Windows.Forms.CheckBox();
		this.GroupBox21 = new System.Windows.Forms.GroupBox();
		this.lblProductVariable3 = new System.Windows.Forms.Label();
		this.chkTagsAttr3 = new System.Windows.Forms.CheckBox();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.chkTagsAcquireType = new System.Windows.Forms.CheckBox();
		this.lblAcquireType = new System.Windows.Forms.Label();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.chkTagsAttr5 = new System.Windows.Forms.CheckBox();
		this.lblProductVariable5 = new System.Windows.Forms.Label();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.chkTagsAttr4 = new System.Windows.Forms.CheckBox();
		this.lblProductVariable4 = new System.Windows.Forms.Label();
		this.CollectionGroupBox = new System.Windows.Forms.GroupBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.chkTagsDepartments = new System.Windows.Forms.CheckBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.lblProductVariable2 = new System.Windows.Forms.Label();
		this.chkTagsAttr2 = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkTagsAttr1 = new System.Windows.Forms.CheckBox();
		this.lblProductVariable1 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.CandelaCollectionGroupBox = new System.Windows.Forms.GroupBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.chkCollectionDepartments = new System.Windows.Forms.CheckBox();
		this.ShopifyAttrGroupBox = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.NUDTimeDiffForOrderSync = new System.Windows.Forms.NumericUpDown();
		this.LinkLabel2 = new System.Windows.Forms.LinkLabel();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.chkRestrictPriceSync = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.LinkVendor = new System.Windows.Forms.LinkLabel();
		this.chkShopifyVendor = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.LinkProductType = new System.Windows.Forms.LinkLabel();
		this.chkShopifyProductType = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.LinkTags = new System.Windows.Forms.LinkLabel();
		this.chkShopifyTags = new System.Windows.Forms.CheckBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.LinkCollection = new System.Windows.Forms.LinkLabel();
		this.chkShopifyCollection = new System.Windows.Forms.CheckBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TabResync = new System.Windows.Forms.TabPage();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.btnResyncStock = new System.Windows.Forms.Button();
		this.ConfigurationTab = new System.Windows.Forms.TabPage();
		this.GroupBox22 = new System.Windows.Forms.GroupBox();
		this.chkSyncStock = new System.Windows.Forms.CheckBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdWebItem = new Janus.Windows.GridEX.GridEX();
		this.btnGenerateGrid = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.StoreSetupGroupBox.SuspendLayout();
		this.StoreMappingGroupBox.SuspendLayout();
		this.SyncItemGroupBox.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.SetupTab.SuspendLayout();
		this.GroupBoxForMultiShop.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.AttributeTab.SuspendLayout();
		this.CandelaAttrGroupBox.SuspendLayout();
		this.VendorGroupBox.SuspendLayout();
		this.ProductTypeGroupBox.SuspendLayout();
		this.TagsGroupBox.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox222.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		this.GroupBox21.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.CollectionGroupBox.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.CandelaCollectionGroupBox.SuspendLayout();
		this.ShopifyAttrGroupBox.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.NUDTimeDiffForOrderSync).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabResync.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox17.SuspendLayout();
		this.ConfigurationTab.SuspendLayout();
		this.GroupBox22.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWebItem).BeginInit();
		this.SuspendLayout();
		this.StoreSetupGroupBox.Controls.Add(this.chkTestMode);
		this.StoreSetupGroupBox.Controls.Add(this.Label6);
		this.StoreSetupGroupBox.Controls.Add(this.lblvalidating);
		this.StoreSetupGroupBox.Controls.Add(this.btnUpdateFlag);
		this.StoreSetupGroupBox.Controls.Add(this.BtnFirstStep);
		this.StoreSetupGroupBox.Controls.Add(this.Label3);
		this.StoreSetupGroupBox.Controls.Add(this.Label2);
		this.StoreSetupGroupBox.Controls.Add(this.Label1);
		this.StoreSetupGroupBox.Controls.Add(this.txtApiPass);
		this.StoreSetupGroupBox.Controls.Add(this.txtApiKey);
		this.StoreSetupGroupBox.Controls.Add(this.txtShopifyUrl);
		this.StoreSetupGroupBox.Controls.Add(this.chkEnableIntegration);
		System.Windows.Forms.GroupBox storeSetupGroupBox = this.StoreSetupGroupBox;
		System.Drawing.Point location = new System.Drawing.Point(16, 108);
		storeSetupGroupBox.Location = location;
		this.StoreSetupGroupBox.Name = "StoreSetupGroupBox";
		System.Windows.Forms.GroupBox storeSetupGroupBox2 = this.StoreSetupGroupBox;
		System.Drawing.Size size = new System.Drawing.Size(928, 125);
		storeSetupGroupBox2.Size = size;
		this.StoreSetupGroupBox.TabIndex = 0;
		this.StoreSetupGroupBox.TabStop = false;
		this.StoreSetupGroupBox.Text = "Configure Shopify Store";
		this.StoreSetupGroupBox.Visible = false;
		this.chkTestMode.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkTestMode;
		location = new System.Drawing.Point(19, 60);
		checkBox.Location = location;
		this.chkTestMode.Name = "chkTestMode";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTestMode;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkTestMode.TabIndex = 6;
		this.chkTestMode.Text = "Enable Test Mode";
		this.chkTestMode.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.ForeColor = System.Drawing.SystemColors.WindowFrame;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(183, 57);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(118, 13);
		label2.Size = size;
		this.Label6.TabIndex = 5;
		this.Label6.Text = "e.g  abc.myshopify.com";
		this.lblvalidating.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblvalidating;
		location = new System.Drawing.Point(652, 96);
		label3.Location = location;
		this.lblvalidating.Name = "lblvalidating";
		System.Windows.Forms.Label label4 = this.lblvalidating;
		size = new System.Drawing.Size(134, 13);
		label4.Size = size;
		this.lblvalidating.TabIndex = 4;
		this.lblvalidating.Text = "Validating Shopify Store ....";
		this.lblvalidating.Visible = false;
		System.Windows.Forms.Button button = this.btnUpdateFlag;
		location = new System.Drawing.Point(792, 91);
		button.Location = location;
		this.btnUpdateFlag.Name = "btnUpdateFlag";
		System.Windows.Forms.Button button2 = this.btnUpdateFlag;
		size = new System.Drawing.Size(98, 23);
		button2.Size = size;
		this.btnUpdateFlag.TabIndex = 3;
		this.btnUpdateFlag.Text = "Update";
		this.btnUpdateFlag.UseVisualStyleBackColor = true;
		this.btnUpdateFlag.Visible = false;
		System.Windows.Forms.Button btnFirstStep = this.BtnFirstStep;
		location = new System.Drawing.Point(792, 91);
		btnFirstStep.Location = location;
		this.BtnFirstStep.Name = "BtnFirstStep";
		System.Windows.Forms.Button btnFirstStep2 = this.BtnFirstStep;
		size = new System.Drawing.Size(98, 23);
		btnFirstStep2.Size = size;
		this.BtnFirstStep.TabIndex = 3;
		this.BtnFirstStep.Text = "Move Next";
		this.BtnFirstStep.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(667, 17);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(105, 13);
		label6.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Admin API Password";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(419, 18);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(77, 13);
		label8.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Admin API Key";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(183, 17);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(95, 13);
		label10.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Shopify Store URL";
		System.Windows.Forms.TextBox textBox = this.txtApiPass;
		location = new System.Drawing.Point(670, 34);
		textBox.Location = location;
		this.txtApiPass.Name = "txtApiPass";
		System.Windows.Forms.TextBox textBox2 = this.txtApiPass;
		size = new System.Drawing.Size(220, 20);
		textBox2.Size = size;
		this.txtApiPass.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtApiKey;
		location = new System.Drawing.Point(422, 34);
		textBox3.Location = location;
		this.txtApiKey.Name = "txtApiKey";
		System.Windows.Forms.TextBox textBox4 = this.txtApiKey;
		size = new System.Drawing.Size(228, 20);
		textBox4.Size = size;
		this.txtApiKey.TabIndex = 1;
		System.Windows.Forms.TextBox textBox5 = this.txtShopifyUrl;
		location = new System.Drawing.Point(186, 34);
		textBox5.Location = location;
		this.txtShopifyUrl.Name = "txtShopifyUrl";
		System.Windows.Forms.TextBox textBox6 = this.txtShopifyUrl;
		size = new System.Drawing.Size(213, 20);
		textBox6.Size = size;
		this.txtShopifyUrl.TabIndex = 1;
		this.chkEnableIntegration.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkEnableIntegration;
		location = new System.Drawing.Point(19, 37);
		checkBox3.Location = location;
		this.chkEnableIntegration.Name = "chkEnableIntegration";
		System.Windows.Forms.CheckBox checkBox4 = this.chkEnableIntegration;
		size = new System.Drawing.Size(150, 17);
		checkBox4.Size = size;
		this.chkEnableIntegration.TabIndex = 0;
		this.chkEnableIntegration.Text = "Enable Shopify Integration";
		this.chkEnableIntegration.UseVisualStyleBackColor = true;
		this.lblIntegrationHealthCheck.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblIntegrationHealthCheck;
		location = new System.Drawing.Point(569, 50);
		label11.Location = location;
		this.lblIntegrationHealthCheck.Name = "lblIntegrationHealthCheck";
		System.Windows.Forms.Label label12 = this.lblIntegrationHealthCheck;
		size = new System.Drawing.Size(124, 13);
		label12.Size = size;
		this.lblIntegrationHealthCheck.TabIndex = 8;
		this.lblIntegrationHealthCheck.Text = "Please wait. Checking....";
		this.lblIntegrationHealthCheck.Visible = false;
		System.Windows.Forms.Button button3 = this.btnIntegrationHealthCheck;
		location = new System.Drawing.Point(699, 19);
		button3.Location = location;
		this.btnIntegrationHealthCheck.Name = "btnIntegrationHealthCheck";
		System.Windows.Forms.Button button4 = this.btnIntegrationHealthCheck;
		size = new System.Drawing.Size(191, 48);
		button4.Size = size;
		this.btnIntegrationHealthCheck.TabIndex = 7;
		this.btnIntegrationHealthCheck.Text = "Integration Health Check";
		this.btnIntegrationHealthCheck.UseVisualStyleBackColor = true;
		this.StoreMappingGroupBox.Controls.Add(this.btnSecondStep);
		this.StoreMappingGroupBox.Controls.Add(this.Label5);
		this.StoreMappingGroupBox.Controls.Add(this.Label4);
		this.StoreMappingGroupBox.Controls.Add(this.CmbShopifyLocations);
		this.StoreMappingGroupBox.Controls.Add(this.CmbShops);
		System.Windows.Forms.GroupBox storeMappingGroupBox = this.StoreMappingGroupBox;
		location = new System.Drawing.Point(16, 247);
		storeMappingGroupBox.Location = location;
		this.StoreMappingGroupBox.Name = "StoreMappingGroupBox";
		System.Windows.Forms.GroupBox storeMappingGroupBox2 = this.StoreMappingGroupBox;
		size = new System.Drawing.Size(928, 78);
		storeMappingGroupBox2.Size = size;
		this.StoreMappingGroupBox.TabIndex = 0;
		this.StoreMappingGroupBox.TabStop = false;
		this.StoreMappingGroupBox.Text = "Map Candela Store to Shopify Store";
		this.StoreMappingGroupBox.Visible = false;
		System.Windows.Forms.Button button5 = this.btnSecondStep;
		location = new System.Drawing.Point(792, 40);
		button5.Location = location;
		this.btnSecondStep.Name = "btnSecondStep";
		System.Windows.Forms.Button button6 = this.btnSecondStep;
		size = new System.Drawing.Size(98, 23);
		button6.Size = size;
		this.btnSecondStep.TabIndex = 3;
		this.btnSecondStep.Text = "Move Next";
		this.btnSecondStep.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(19, 26);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(74, 13);
		label14.Size = size;
		this.Label5.TabIndex = 1;
		this.Label5.Text = "Candela Store";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(222, 26);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(86, 13);
		label16.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "Shopify Location";
		this.CmbShopifyLocations.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cmbShopifyLocations = this.CmbShopifyLocations;
		location = new System.Drawing.Point(225, 42);
		cmbShopifyLocations.Location = location;
		this.CmbShopifyLocations.Name = "CmbShopifyLocations";
		System.Windows.Forms.ComboBox cmbShopifyLocations2 = this.CmbShopifyLocations;
		size = new System.Drawing.Size(197, 21);
		cmbShopifyLocations2.Size = size;
		this.CmbShopifyLocations.TabIndex = 0;
		this.CmbShops.AllowDrop = true;
		this.CmbShops.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cmbShops = this.CmbShops;
		location = new System.Drawing.Point(19, 42);
		cmbShops.Location = location;
		this.CmbShops.Name = "CmbShops";
		System.Windows.Forms.ComboBox cmbShops2 = this.CmbShops;
		size = new System.Drawing.Size(173, 21);
		cmbShops2.Size = size;
		this.CmbShops.TabIndex = 0;
		this.SyncItemGroupBox.Controls.Add(this.pbProductSync);
		this.SyncItemGroupBox.Controls.Add(this.btnItemSyncHelp);
		this.SyncItemGroupBox.Controls.Add(this.lblCount);
		this.SyncItemGroupBox.Controls.Add(this.btnThirdStep);
		System.Windows.Forms.GroupBox syncItemGroupBox = this.SyncItemGroupBox;
		location = new System.Drawing.Point(16, 331);
		syncItemGroupBox.Location = location;
		this.SyncItemGroupBox.Name = "SyncItemGroupBox";
		System.Windows.Forms.GroupBox syncItemGroupBox2 = this.SyncItemGroupBox;
		size = new System.Drawing.Size(928, 157);
		syncItemGroupBox2.Size = size;
		this.SyncItemGroupBox.TabIndex = 0;
		this.SyncItemGroupBox.TabStop = false;
		this.SyncItemGroupBox.Text = "Sync Item and Stock";
		this.SyncItemGroupBox.Visible = false;
		System.Windows.Forms.ProgressBar progressBar = this.pbProductSync;
		location = new System.Drawing.Point(19, 59);
		progressBar.Location = location;
		this.pbProductSync.MarqueeAnimationSpeed = 30;
		this.pbProductSync.Name = "pbProductSync";
		System.Windows.Forms.ProgressBar progressBar2 = this.pbProductSync;
		size = new System.Drawing.Size(871, 23);
		progressBar2.Size = size;
		this.pbProductSync.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
		this.pbProductSync.TabIndex = 58;
		this.btnItemSyncHelp.Image = (System.Drawing.Image)resources.GetObject("btnItemSyncHelp.Image");
		System.Windows.Forms.Button button7 = this.btnItemSyncHelp;
		location = new System.Drawing.Point(110, 0);
		button7.Location = location;
		this.btnItemSyncHelp.Name = "btnItemSyncHelp";
		System.Windows.Forms.Button button8 = this.btnItemSyncHelp;
		size = new System.Drawing.Size(20, 20);
		button8.Size = size;
		this.btnItemSyncHelp.TabIndex = 57;
		this.btnItemSyncHelp.TabStop = false;
		this.btnItemSyncHelp.UseVisualStyleBackColor = true;
		this.lblCount.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblCount;
		location = new System.Drawing.Point(19, 94);
		label17.Location = location;
		this.lblCount.Name = "lblCount";
		System.Windows.Forms.Label label18 = this.lblCount;
		size = new System.Drawing.Size(59, 13);
		label18.Size = size;
		this.lblCount.TabIndex = 1;
		this.lblCount.Text = "Processing";
		this.lblCount.Visible = false;
		System.Windows.Forms.Button button9 = this.btnThirdStep;
		location = new System.Drawing.Point(792, 94);
		button9.Location = location;
		this.btnThirdStep.Name = "btnThirdStep";
		System.Windows.Forms.Button button10 = this.btnThirdStep;
		size = new System.Drawing.Size(98, 23);
		button10.Size = size;
		this.btnThirdStep.TabIndex = 3;
		this.btnThirdStep.Text = "Move Next";
		this.btnThirdStep.UseVisualStyleBackColor = true;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Controls.Add(this.TabControl1);
		this.Panel1.Controls.Add(this.lblTitle);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1220, 588);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(639, 535);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 58;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(585, 535);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 57;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(531, 535);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 56;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(477, 535);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 55;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(423, 535);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 54;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.SetupTab);
		this.TabControl1.Controls.Add(this.AttributeTab);
		this.TabControl1.Controls.Add(this.TabResync);
		this.TabControl1.Controls.Add(this.ConfigurationTab);
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(3, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1217, 530);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 53;
		this.SetupTab.BackColor = System.Drawing.Color.WhiteSmoke;
		this.SetupTab.Controls.Add(this.lblLastSyncTime);
		this.SetupTab.Controls.Add(this.GroupBoxForMultiShop);
		this.SetupTab.Controls.Add(this.GroupBox1);
		this.SetupTab.Controls.Add(this.StoreSetupGroupBox);
		this.SetupTab.Controls.Add(this.StoreMappingGroupBox);
		this.SetupTab.Controls.Add(this.SyncItemGroupBox);
		System.Windows.Forms.TabPage setupTab = this.SetupTab;
		location = new System.Drawing.Point(4, 22);
		setupTab.Location = location;
		this.SetupTab.Name = "SetupTab";
		System.Windows.Forms.TabPage setupTab2 = this.SetupTab;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		setupTab2.Padding = padding;
		System.Windows.Forms.TabPage setupTab3 = this.SetupTab;
		size = new System.Drawing.Size(1209, 504);
		setupTab3.Size = size;
		this.SetupTab.TabIndex = 0;
		this.SetupTab.Text = "Setup Store";
		this.lblLastSyncTime.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblLastSyncTime;
		location = new System.Drawing.Point(712, 3);
		label19.Location = location;
		this.lblLastSyncTime.Name = "lblLastSyncTime";
		System.Windows.Forms.Label label20 = this.lblLastSyncTime;
		size = new System.Drawing.Size(86, 13);
		label20.Size = size;
		this.lblLastSyncTime.TabIndex = 58;
		this.lblLastSyncTime.Text = "Last Sync Time: ";
		this.lblLastSyncTime.Visible = false;
		this.GroupBoxForMultiShop.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBoxForMultiShop = this.GroupBoxForMultiShop;
		location = new System.Drawing.Point(964, 19);
		groupBoxForMultiShop.Location = location;
		this.GroupBoxForMultiShop.Name = "GroupBoxForMultiShop";
		System.Windows.Forms.GroupBox groupBoxForMultiShop2 = this.GroupBoxForMultiShop;
		size = new System.Drawing.Size(222, 404);
		groupBoxForMultiShop2.Size = size;
		this.GroupBoxForMultiShop.TabIndex = 3;
		this.GroupBoxForMultiShop.TabStop = false;
		this.GroupBoxForMultiShop.Text = "Shopify Multiple Store Inventory";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(9, 30);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(207, 323);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 3;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox1.Controls.Add(this.lblIntegrationHealthCheck);
		this.GroupBox1.Controls.Add(this.btnValidateUrl);
		this.GroupBox1.Controls.Add(this.btnIntegrationHealthCheck);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.btnEconnectServiceInfo);
		this.GroupBox1.Controls.Add(this.txtBaseUrl);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(16, 19);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(928, 83);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Configure Service";
		System.Windows.Forms.Button button21 = this.btnValidateUrl;
		location = new System.Drawing.Point(273, 43);
		button21.Location = location;
		this.btnValidateUrl.Name = "btnValidateUrl";
		System.Windows.Forms.Button button22 = this.btnValidateUrl;
		size = new System.Drawing.Size(98, 23);
		button22.Size = size;
		this.btnValidateUrl.TabIndex = 3;
		this.btnValidateUrl.Text = "Validate";
		this.btnValidateUrl.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(19, 25);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(95, 13);
		label22.Size = size;
		this.Label9.TabIndex = 2;
		this.Label9.Text = "Service Base URL";
		this.btnEconnectServiceInfo.Image = (System.Drawing.Image)resources.GetObject("btnEconnectServiceInfo.Image");
		System.Windows.Forms.Button button23 = this.btnEconnectServiceInfo;
		location = new System.Drawing.Point(238, 45);
		button23.Location = location;
		this.btnEconnectServiceInfo.Name = "btnEconnectServiceInfo";
		System.Windows.Forms.Button button24 = this.btnEconnectServiceInfo;
		size = new System.Drawing.Size(21, 22);
		button24.Size = size;
		this.btnEconnectServiceInfo.TabIndex = 57;
		this.btnEconnectServiceInfo.TabStop = false;
		this.btnEconnectServiceInfo.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox7 = this.txtBaseUrl;
		location = new System.Drawing.Point(19, 45);
		textBox7.Location = location;
		this.txtBaseUrl.Name = "txtBaseUrl";
		System.Windows.Forms.TextBox textBox8 = this.txtBaseUrl;
		size = new System.Drawing.Size(213, 20);
		textBox8.Size = size;
		this.txtBaseUrl.TabIndex = 1;
		this.AttributeTab.BackColor = System.Drawing.Color.WhiteSmoke;
		this.AttributeTab.Controls.Add(this.Label16);
		this.AttributeTab.Controls.Add(this.CandelaAttrGroupBox);
		this.AttributeTab.Controls.Add(this.ShopifyAttrGroupBox);
		System.Windows.Forms.TabPage attributeTab = this.AttributeTab;
		location = new System.Drawing.Point(4, 22);
		attributeTab.Location = location;
		System.Windows.Forms.TabPage attributeTab2 = this.AttributeTab;
		padding = new System.Windows.Forms.Padding(0);
		attributeTab2.Margin = padding;
		this.AttributeTab.Name = "AttributeTab";
		System.Windows.Forms.TabPage attributeTab3 = this.AttributeTab;
		padding = new System.Windows.Forms.Padding(3);
		attributeTab3.Padding = padding;
		System.Windows.Forms.TabPage attributeTab4 = this.AttributeTab;
		size = new System.Drawing.Size(1209, 504);
		attributeTab4.Size = size;
		this.AttributeTab.TabIndex = 1;
		this.AttributeTab.Text = "Attribute Mapping";
		this.Label16.AutoSize = true;
		this.Label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label16;
		location = new System.Drawing.Point(16, 7);
		label23.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label24 = this.Label16;
		size = new System.Drawing.Size(309, 15);
		label24.Size = size;
		this.Label16.TabIndex = 2;
		this.Label16.Text = "Define Shopify and Candela Attributes Mapping";
		this.CandelaAttrGroupBox.Controls.Add(this.VendorGroupBox);
		this.CandelaAttrGroupBox.Controls.Add(this.ProductTypeGroupBox);
		this.CandelaAttrGroupBox.Controls.Add(this.TagsGroupBox);
		this.CandelaAttrGroupBox.Controls.Add(this.Label8);
		this.CandelaAttrGroupBox.Controls.Add(this.CandelaCollectionGroupBox);
		System.Windows.Forms.GroupBox candelaAttrGroupBox = this.CandelaAttrGroupBox;
		location = new System.Drawing.Point(286, 25);
		candelaAttrGroupBox.Location = location;
		this.CandelaAttrGroupBox.Name = "CandelaAttrGroupBox";
		System.Windows.Forms.GroupBox candelaAttrGroupBox2 = this.CandelaAttrGroupBox;
		size = new System.Drawing.Size(920, 473);
		candelaAttrGroupBox2.Size = size;
		this.CandelaAttrGroupBox.TabIndex = 1;
		this.CandelaAttrGroupBox.TabStop = false;
		this.VendorGroupBox.Controls.Add(this.Label17);
		this.VendorGroupBox.Controls.Add(this.chkVendorSupplier);
		System.Windows.Forms.GroupBox vendorGroupBox = this.VendorGroupBox;
		location = new System.Drawing.Point(442, 202);
		vendorGroupBox.Location = location;
		this.VendorGroupBox.Name = "VendorGroupBox";
		System.Windows.Forms.GroupBox vendorGroupBox2 = this.VendorGroupBox;
		size = new System.Drawing.Size(369, 30);
		vendorGroupBox2.Size = size;
		this.VendorGroupBox.TabIndex = 4;
		this.VendorGroupBox.TabStop = false;
		this.VendorGroupBox.Visible = false;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label17;
		location = new System.Drawing.Point(18, 10);
		label25.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label26 = this.Label17;
		size = new System.Drawing.Size(45, 13);
		label26.Size = size;
		this.Label17.TabIndex = 3;
		this.Label17.Text = "Supplier";
		this.chkVendorSupplier.Checked = true;
		this.chkVendorSupplier.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkVendorSupplier.Enabled = false;
		this.chkVendorSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.chkVendorSupplier;
		location = new System.Drawing.Point(319, 9);
		checkBox5.Location = location;
		this.chkVendorSupplier.Name = "chkVendorSupplier";
		this.chkVendorSupplier.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox6 = this.chkVendorSupplier;
		size = new System.Drawing.Size(14, 17);
		checkBox6.Size = size;
		this.chkVendorSupplier.TabIndex = 2;
		this.chkVendorSupplier.UseVisualStyleBackColor = true;
		this.ProductTypeGroupBox.Controls.Add(this.rdbPtypeDepartments);
		this.ProductTypeGroupBox.Controls.Add(this.rdbPtypeSubCategory);
		this.ProductTypeGroupBox.Controls.Add(this.Label15);
		this.ProductTypeGroupBox.Controls.Add(this.Label13);
		this.ProductTypeGroupBox.Controls.Add(this.Label14);
		this.ProductTypeGroupBox.Controls.Add(this.rdbPtypeCategory);
		System.Windows.Forms.GroupBox productTypeGroupBox = this.ProductTypeGroupBox;
		location = new System.Drawing.Point(442, 57);
		productTypeGroupBox.Location = location;
		this.ProductTypeGroupBox.Name = "ProductTypeGroupBox";
		System.Windows.Forms.GroupBox productTypeGroupBox2 = this.ProductTypeGroupBox;
		size = new System.Drawing.Size(369, 106);
		productTypeGroupBox2.Size = size;
		this.ProductTypeGroupBox.TabIndex = 3;
		this.ProductTypeGroupBox.TabStop = false;
		this.ProductTypeGroupBox.Visible = false;
		this.rdbPtypeDepartments.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbPtypeDepartments;
		location = new System.Drawing.Point(319, 26);
		radioButton.Location = location;
		this.rdbPtypeDepartments.Name = "rdbPtypeDepartments";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbPtypeDepartments;
		size = new System.Drawing.Size(14, 13);
		radioButton2.Size = size;
		this.rdbPtypeDepartments.TabIndex = 4;
		this.rdbPtypeDepartments.TabStop = true;
		this.rdbPtypeDepartments.UseVisualStyleBackColor = true;
		this.rdbPtypeSubCategory.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbPtypeSubCategory;
		location = new System.Drawing.Point(319, 79);
		radioButton3.Location = location;
		this.rdbPtypeSubCategory.Name = "rdbPtypeSubCategory";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbPtypeSubCategory;
		size = new System.Drawing.Size(14, 13);
		radioButton4.Size = size;
		this.rdbPtypeSubCategory.TabIndex = 5;
		this.rdbPtypeSubCategory.TabStop = true;
		this.rdbPtypeSubCategory.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label27 = this.Label15;
		location = new System.Drawing.Point(18, 50);
		label27.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label28 = this.Label15;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.Label15.TabIndex = 3;
		this.Label15.Text = "Category";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label13;
		location = new System.Drawing.Point(18, 26);
		label29.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label30 = this.Label13;
		size = new System.Drawing.Size(55, 13);
		label30.Size = size;
		this.Label13.TabIndex = 3;
		this.Label13.Text = "Line Items";
		System.Windows.Forms.Label label31 = this.Label14;
		location = new System.Drawing.Point(18, 79);
		label31.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label32 = this.Label14;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.Label14.TabIndex = 4;
		this.Label14.Text = "Sub Category";
		this.rdbPtypeCategory.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdbPtypeCategory;
		location = new System.Drawing.Point(319, 50);
		radioButton5.Location = location;
		this.rdbPtypeCategory.Name = "rdbPtypeCategory";
		System.Windows.Forms.RadioButton radioButton6 = this.rdbPtypeCategory;
		size = new System.Drawing.Size(14, 13);
		radioButton6.Size = size;
		this.rdbPtypeCategory.TabIndex = 5;
		this.rdbPtypeCategory.TabStop = true;
		this.rdbPtypeCategory.UseVisualStyleBackColor = true;
		this.TagsGroupBox.Controls.Add(this.GroupBox15);
		this.TagsGroupBox.Controls.Add(this.GroupBox16);
		this.TagsGroupBox.Controls.Add(this.GroupBox11);
		this.TagsGroupBox.Controls.Add(this.CollectionGroupBox);
		this.TagsGroupBox.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox tagsGroupBox = this.TagsGroupBox;
		location = new System.Drawing.Point(67, 41);
		tagsGroupBox.Location = location;
		this.TagsGroupBox.Name = "TagsGroupBox";
		System.Windows.Forms.GroupBox tagsGroupBox2 = this.TagsGroupBox;
		size = new System.Drawing.Size(369, 432);
		tagsGroupBox2.Size = size;
		this.TagsGroupBox.TabIndex = 1;
		this.TagsGroupBox.TabStop = false;
		this.TagsGroupBox.Visible = false;
		this.GroupBox15.Controls.Add(this.lblSubCategory);
		this.GroupBox15.Controls.Add(this.chkTagsSubCategory);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox15;
		location = new System.Drawing.Point(6, 396);
		groupBox3.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox15;
		size = new System.Drawing.Size(346, 30);
		groupBox4.Size = size;
		this.GroupBox15.TabIndex = 15;
		this.GroupBox15.TabStop = false;
		System.Windows.Forms.Label label33 = this.lblSubCategory;
		location = new System.Drawing.Point(12, 8);
		label33.Location = location;
		this.lblSubCategory.Name = "lblSubCategory";
		System.Windows.Forms.Label label34 = this.lblSubCategory;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.lblSubCategory.TabIndex = 4;
		this.lblSubCategory.Text = "Sub Category";
		this.chkTagsSubCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox7 = this.chkTagsSubCategory;
		location = new System.Drawing.Point(307, 12);
		checkBox7.Location = location;
		this.chkTagsSubCategory.Name = "chkTagsSubCategory";
		this.chkTagsSubCategory.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox8 = this.chkTagsSubCategory;
		size = new System.Drawing.Size(14, 15);
		checkBox8.Size = size;
		this.chkTagsSubCategory.TabIndex = 2;
		this.chkTagsSubCategory.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.lblCategory);
		this.GroupBox16.Controls.Add(this.chkTagsCategory);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox16;
		location = new System.Drawing.Point(6, 366);
		groupBox5.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox16;
		size = new System.Drawing.Size(346, 30);
		groupBox6.Size = size;
		this.GroupBox16.TabIndex = 14;
		this.GroupBox16.TabStop = false;
		System.Windows.Forms.Label label35 = this.lblCategory;
		location = new System.Drawing.Point(12, 12);
		label35.Location = location;
		this.lblCategory.Name = "lblCategory";
		System.Windows.Forms.Label label36 = this.lblCategory;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.lblCategory.TabIndex = 3;
		this.lblCategory.Text = "Category";
		this.chkTagsCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox9 = this.chkTagsCategory;
		location = new System.Drawing.Point(307, 12);
		checkBox9.Location = location;
		this.chkTagsCategory.Name = "chkTagsCategory";
		this.chkTagsCategory.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox10 = this.chkTagsCategory;
		size = new System.Drawing.Size(14, 15);
		checkBox10.Size = size;
		this.chkTagsCategory.TabIndex = 2;
		this.chkTagsCategory.UseVisualStyleBackColor = true;
		this.GroupBox11.Controls.Add(this.GroupBox222);
		this.GroupBox11.Controls.Add(this.GroupBox14);
		this.GroupBox11.Controls.Add(this.GroupBox20);
		this.GroupBox11.Controls.Add(this.GroupBox21);
		this.GroupBox11.Controls.Add(this.GroupBox19);
		this.GroupBox11.Controls.Add(this.GroupBox12);
		this.GroupBox11.Controls.Add(this.GroupBox13);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox11;
		location = new System.Drawing.Point(6, 135);
		groupBox7.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox11;
		size = new System.Drawing.Size(346, 228);
		groupBox8.Size = size;
		this.GroupBox11.TabIndex = 5;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Product Based Attributes";
		this.GroupBox222.Controls.Add(this.chkTagsPurchaseType);
		this.GroupBox222.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox222;
		location = new System.Drawing.Point(6, 132);
		groupBox9.Location = location;
		this.GroupBox222.Name = "GroupBox222";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox222;
		size = new System.Drawing.Size(328, 30);
		groupBox10.Size = size;
		this.GroupBox222.TabIndex = 8;
		this.GroupBox222.TabStop = false;
		this.chkTagsPurchaseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox11 = this.chkTagsPurchaseType;
		location = new System.Drawing.Point(301, 12);
		checkBox11.Location = location;
		this.chkTagsPurchaseType.Name = "chkTagsPurchaseType";
		this.chkTagsPurchaseType.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox12 = this.chkTagsPurchaseType;
		size = new System.Drawing.Size(14, 15);
		checkBox12.Size = size;
		this.chkTagsPurchaseType.TabIndex = 2;
		this.chkTagsPurchaseType.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label37 = this.Label12;
		location = new System.Drawing.Point(6, 12);
		label37.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label38 = this.Label12;
		size = new System.Drawing.Size(100, 15);
		label38.Size = size;
		this.Label12.TabIndex = 8;
		this.Label12.Text = "Purchase Type";
		this.GroupBox14.Controls.Add(this.lblCalendarSeason);
		this.GroupBox14.Controls.Add(this.chkTagsSeason);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox14;
		location = new System.Drawing.Point(6, 190);
		groupBox11.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox14;
		size = new System.Drawing.Size(328, 30);
		groupBox12.Size = size;
		this.GroupBox14.TabIndex = 13;
		this.GroupBox14.TabStop = false;
		System.Windows.Forms.Label label39 = this.lblCalendarSeason;
		location = new System.Drawing.Point(6, 12);
		label39.Location = location;
		this.lblCalendarSeason.Name = "lblCalendarSeason";
		System.Windows.Forms.Label label40 = this.lblCalendarSeason;
		size = new System.Drawing.Size(100, 15);
		label40.Size = size;
		this.lblCalendarSeason.TabIndex = 3;
		this.lblCalendarSeason.Text = "Cal. Season";
		this.chkTagsSeason.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox13 = this.chkTagsSeason;
		location = new System.Drawing.Point(301, 12);
		checkBox13.Location = location;
		this.chkTagsSeason.Name = "chkTagsSeason";
		this.chkTagsSeason.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox14 = this.chkTagsSeason;
		size = new System.Drawing.Size(14, 15);
		checkBox14.Size = size;
		this.chkTagsSeason.TabIndex = 2;
		this.chkTagsSeason.UseVisualStyleBackColor = true;
		this.GroupBox20.Controls.Add(this.lblManufacturer);
		this.GroupBox20.Controls.Add(this.chkTagsManufacturing);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox20;
		location = new System.Drawing.Point(6, 161);
		groupBox13.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox20;
		size = new System.Drawing.Size(328, 30);
		groupBox14.Size = size;
		this.GroupBox20.TabIndex = 12;
		this.GroupBox20.TabStop = false;
		System.Windows.Forms.Label label41 = this.lblManufacturer;
		location = new System.Drawing.Point(6, 12);
		label41.Location = location;
		this.lblManufacturer.Name = "lblManufacturer";
		System.Windows.Forms.Label label42 = this.lblManufacturer;
		size = new System.Drawing.Size(100, 15);
		label42.Size = size;
		this.lblManufacturer.TabIndex = 10;
		this.lblManufacturer.Text = "Additional Attribute";
		this.chkTagsManufacturing.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox15 = this.chkTagsManufacturing;
		location = new System.Drawing.Point(301, 12);
		checkBox15.Location = location;
		this.chkTagsManufacturing.Name = "chkTagsManufacturing";
		this.chkTagsManufacturing.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox16 = this.chkTagsManufacturing;
		size = new System.Drawing.Size(14, 15);
		checkBox16.Size = size;
		this.chkTagsManufacturing.TabIndex = 2;
		this.chkTagsManufacturing.UseVisualStyleBackColor = true;
		this.GroupBox21.Controls.Add(this.lblProductVariable3);
		this.GroupBox21.Controls.Add(this.chkTagsAttr3);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox21;
		location = new System.Drawing.Point(6, 73);
		groupBox15.Location = location;
		this.GroupBox21.Name = "GroupBox21";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox21;
		padding = new System.Windows.Forms.Padding(0);
		groupBox16.Padding = padding;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox21;
		size = new System.Drawing.Size(328, 30);
		groupBox17.Size = size;
		this.GroupBox21.TabIndex = 11;
		this.GroupBox21.TabStop = false;
		this.lblProductVariable3.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label43 = this.lblProductVariable3;
		location = new System.Drawing.Point(6, 9);
		label43.Location = location;
		this.lblProductVariable3.Name = "lblProductVariable3";
		System.Windows.Forms.Label label44 = this.lblProductVariable3;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblProductVariable3.TabIndex = 13;
		this.lblProductVariable3.Text = "Product Variable 3";
		this.chkTagsAttr3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox17 = this.chkTagsAttr3;
		location = new System.Drawing.Point(301, 9);
		checkBox17.Location = location;
		this.chkTagsAttr3.Name = "chkTagsAttr3";
		this.chkTagsAttr3.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox18 = this.chkTagsAttr3;
		size = new System.Drawing.Size(14, 19);
		checkBox18.Size = size;
		this.chkTagsAttr3.TabIndex = 2;
		this.chkTagsAttr3.UseVisualStyleBackColor = true;
		this.GroupBox19.Controls.Add(this.chkTagsAcquireType);
		this.GroupBox19.Controls.Add(this.lblAcquireType);
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox19;
		location = new System.Drawing.Point(6, 103);
		groupBox18.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox19;
		padding = new System.Windows.Forms.Padding(0);
		groupBox19.Padding = padding;
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox19;
		size = new System.Drawing.Size(328, 30);
		groupBox20.Size = size;
		this.GroupBox19.TabIndex = 9;
		this.GroupBox19.TabStop = false;
		this.chkTagsAcquireType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox19 = this.chkTagsAcquireType;
		location = new System.Drawing.Point(301, 9);
		checkBox19.Location = location;
		this.chkTagsAcquireType.Name = "chkTagsAcquireType";
		this.chkTagsAcquireType.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox20 = this.chkTagsAcquireType;
		size = new System.Drawing.Size(14, 19);
		checkBox20.Size = size;
		this.chkTagsAcquireType.TabIndex = 2;
		this.chkTagsAcquireType.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label45 = this.lblAcquireType;
		location = new System.Drawing.Point(6, 11);
		label45.Location = location;
		this.lblAcquireType.Name = "lblAcquireType";
		System.Windows.Forms.Label label46 = this.lblAcquireType;
		size = new System.Drawing.Size(100, 15);
		label46.Size = size;
		this.lblAcquireType.TabIndex = 7;
		this.lblAcquireType.Text = "Acquire Type";
		this.GroupBox12.Controls.Add(this.chkTagsAttr5);
		this.GroupBox12.Controls.Add(this.lblProductVariable5);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox12;
		location = new System.Drawing.Point(6, 43);
		groupBox21.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox12;
		size = new System.Drawing.Size(328, 30);
		groupBox22.Size = size;
		this.GroupBox12.TabIndex = 4;
		this.GroupBox12.TabStop = false;
		this.chkTagsAttr5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox21 = this.chkTagsAttr5;
		location = new System.Drawing.Point(301, 12);
		checkBox21.Location = location;
		this.chkTagsAttr5.Name = "chkTagsAttr5";
		this.chkTagsAttr5.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox22 = this.chkTagsAttr5;
		size = new System.Drawing.Size(14, 15);
		checkBox22.Size = size;
		this.chkTagsAttr5.TabIndex = 2;
		this.chkTagsAttr5.UseVisualStyleBackColor = true;
		this.lblProductVariable5.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label47 = this.lblProductVariable5;
		location = new System.Drawing.Point(6, 12);
		label47.Location = location;
		this.lblProductVariable5.Name = "lblProductVariable5";
		System.Windows.Forms.Label label48 = this.lblProductVariable5;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.lblProductVariable5.TabIndex = 11;
		this.lblProductVariable5.Text = "Product Variable 5";
		this.GroupBox13.Controls.Add(this.chkTagsAttr4);
		this.GroupBox13.Controls.Add(this.lblProductVariable4);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox13;
		location = new System.Drawing.Point(6, 14);
		groupBox23.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox13;
		padding = new System.Windows.Forms.Padding(0);
		groupBox24.Padding = padding;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox13;
		size = new System.Drawing.Size(328, 30);
		groupBox25.Size = size;
		this.GroupBox13.TabIndex = 3;
		this.GroupBox13.TabStop = false;
		this.chkTagsAttr4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox23 = this.chkTagsAttr4;
		location = new System.Drawing.Point(301, 9);
		checkBox23.Location = location;
		this.chkTagsAttr4.Name = "chkTagsAttr4";
		this.chkTagsAttr4.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox24 = this.chkTagsAttr4;
		size = new System.Drawing.Size(14, 19);
		checkBox24.Size = size;
		this.chkTagsAttr4.TabIndex = 2;
		this.chkTagsAttr4.UseVisualStyleBackColor = true;
		this.lblProductVariable4.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label49 = this.lblProductVariable4;
		location = new System.Drawing.Point(6, 11);
		label49.Location = location;
		this.lblProductVariable4.Name = "lblProductVariable4";
		System.Windows.Forms.Label label50 = this.lblProductVariable4;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblProductVariable4.TabIndex = 10;
		this.lblProductVariable4.Text = "Product Variable 4";
		this.CollectionGroupBox.Controls.Add(this.Label10);
		this.CollectionGroupBox.Controls.Add(this.chkTagsDepartments);
		System.Windows.Forms.GroupBox collectionGroupBox = this.CollectionGroupBox;
		location = new System.Drawing.Point(6, 7);
		collectionGroupBox.Location = location;
		this.CollectionGroupBox.Name = "CollectionGroupBox";
		System.Windows.Forms.GroupBox collectionGroupBox2 = this.CollectionGroupBox;
		size = new System.Drawing.Size(346, 30);
		collectionGroupBox2.Size = size;
		this.CollectionGroupBox.TabIndex = 1;
		this.CollectionGroupBox.TabStop = false;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label10;
		location = new System.Drawing.Point(12, 10);
		label51.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label52 = this.Label10;
		size = new System.Drawing.Size(55, 13);
		label52.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Line Items";
		this.chkTagsDepartments.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox25 = this.chkTagsDepartments;
		location = new System.Drawing.Point(307, 8);
		checkBox25.Location = location;
		this.chkTagsDepartments.Name = "chkTagsDepartments";
		this.chkTagsDepartments.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox26 = this.chkTagsDepartments;
		size = new System.Drawing.Size(21, 19);
		checkBox26.Size = size;
		this.chkTagsDepartments.TabIndex = 2;
		this.chkTagsDepartments.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.GroupBox10);
		this.GroupBox9.Controls.Add(this.GroupBox8);
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox9;
		location = new System.Drawing.Point(6, 43);
		groupBox26.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		size = new System.Drawing.Size(346, 86);
		groupBox27.Size = size;
		this.GroupBox9.TabIndex = 4;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Line Item Based Attributes";
		this.GroupBox10.Controls.Add(this.lblProductVariable2);
		this.GroupBox10.Controls.Add(this.chkTagsAttr2);
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox10;
		location = new System.Drawing.Point(6, 43);
		groupBox28.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox10;
		size = new System.Drawing.Size(328, 30);
		groupBox29.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
		this.lblProductVariable2.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label53 = this.lblProductVariable2;
		location = new System.Drawing.Point(6, 12);
		label53.Location = location;
		this.lblProductVariable2.Name = "lblProductVariable2";
		System.Windows.Forms.Label label54 = this.lblProductVariable2;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.lblProductVariable2.TabIndex = 14;
		this.lblProductVariable2.Text = "Product Variable 2";
		this.chkTagsAttr2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox27 = this.chkTagsAttr2;
		location = new System.Drawing.Point(301, 12);
		checkBox27.Location = location;
		this.chkTagsAttr2.Name = "chkTagsAttr2";
		this.chkTagsAttr2.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox28 = this.chkTagsAttr2;
		size = new System.Drawing.Size(14, 15);
		checkBox28.Size = size;
		this.chkTagsAttr2.TabIndex = 2;
		this.chkTagsAttr2.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.chkTagsAttr1);
		this.GroupBox8.Controls.Add(this.lblProductVariable1);
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox8;
		location = new System.Drawing.Point(6, 14);
		groupBox30.Location = location;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox8;
		padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
		groupBox31.Margin = padding;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox8;
		size = new System.Drawing.Size(328, 30);
		groupBox32.Size = size;
		this.GroupBox8.TabIndex = 3;
		this.GroupBox8.TabStop = false;
		this.chkTagsAttr1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox29 = this.chkTagsAttr1;
		location = new System.Drawing.Point(301, 9);
		checkBox29.Location = location;
		this.chkTagsAttr1.Name = "chkTagsAttr1";
		this.chkTagsAttr1.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox30 = this.chkTagsAttr1;
		size = new System.Drawing.Size(17, 19);
		checkBox30.Size = size;
		this.chkTagsAttr1.TabIndex = 2;
		this.chkTagsAttr1.UseVisualStyleBackColor = true;
		this.lblProductVariable1.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label55 = this.lblProductVariable1;
		location = new System.Drawing.Point(6, 11);
		label55.Location = location;
		this.lblProductVariable1.Name = "lblProductVariable1";
		System.Windows.Forms.Label label56 = this.lblProductVariable1;
		size = new System.Drawing.Size(100, 15);
		label56.Size = size;
		this.lblProductVariable1.TabIndex = 13;
		this.lblProductVariable1.Text = "Product Variable 1";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label8;
		location = new System.Drawing.Point(174, 16);
		label57.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label58 = this.Label8;
		size = new System.Drawing.Size(145, 18);
		label58.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Candela Attributes";
		this.CandelaCollectionGroupBox.Controls.Add(this.Label11);
		this.CandelaCollectionGroupBox.Controls.Add(this.chkCollectionDepartments);
		System.Windows.Forms.GroupBox candelaCollectionGroupBox = this.CandelaCollectionGroupBox;
		location = new System.Drawing.Point(67, 61);
		candelaCollectionGroupBox.Location = location;
		this.CandelaCollectionGroupBox.Name = "CandelaCollectionGroupBox";
		System.Windows.Forms.GroupBox candelaCollectionGroupBox2 = this.CandelaCollectionGroupBox;
		size = new System.Drawing.Size(369, 35);
		candelaCollectionGroupBox2.Size = size;
		this.CandelaCollectionGroupBox.TabIndex = 2;
		this.CandelaCollectionGroupBox.TabStop = false;
		this.CandelaCollectionGroupBox.Visible = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label11;
		location = new System.Drawing.Point(9, 13);
		label59.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label60 = this.Label11;
		size = new System.Drawing.Size(67, 13);
		label60.Size = size;
		this.Label11.TabIndex = 3;
		this.Label11.Text = "Departments";
		this.chkCollectionDepartments.Checked = true;
		this.chkCollectionDepartments.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkCollectionDepartments.Enabled = false;
		this.chkCollectionDepartments.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox31 = this.chkCollectionDepartments;
		location = new System.Drawing.Point(313, 9);
		checkBox31.Location = location;
		this.chkCollectionDepartments.Name = "chkCollectionDepartments";
		this.chkCollectionDepartments.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox32 = this.chkCollectionDepartments;
		size = new System.Drawing.Size(14, 22);
		checkBox32.Size = size;
		this.chkCollectionDepartments.TabIndex = 2;
		this.chkCollectionDepartments.UseVisualStyleBackColor = true;
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox7);
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox2);
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox5);
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox6);
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox4);
		this.ShopifyAttrGroupBox.Controls.Add(this.GroupBox3);
		this.ShopifyAttrGroupBox.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox shopifyAttrGroupBox = this.ShopifyAttrGroupBox;
		location = new System.Drawing.Point(16, 25);
		shopifyAttrGroupBox.Location = location;
		this.ShopifyAttrGroupBox.Name = "ShopifyAttrGroupBox";
		System.Windows.Forms.GroupBox shopifyAttrGroupBox2 = this.ShopifyAttrGroupBox;
		size = new System.Drawing.Size(274, 473);
		shopifyAttrGroupBox2.Size = size;
		this.ShopifyAttrGroupBox.TabIndex = 0;
		this.ShopifyAttrGroupBox.TabStop = false;
		this.GroupBox7.Controls.Add(this.NUDTimeDiffForOrderSync);
		this.GroupBox7.Controls.Add(this.LinkLabel2);
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox7;
		location = new System.Drawing.Point(6, 273);
		groupBox33.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox7;
		size = new System.Drawing.Size(258, 46);
		groupBox34.Size = size;
		this.GroupBox7.TabIndex = 6;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.NumericUpDown nUDTimeDiffForOrderSync = this.NUDTimeDiffForOrderSync;
		location = new System.Drawing.Point(207, 14);
		nUDTimeDiffForOrderSync.Location = location;
		System.Windows.Forms.NumericUpDown nUDTimeDiffForOrderSync2 = this.NUDTimeDiffForOrderSync;
		decimal maximum = new decimal(new int[4] { 0, 0, 0, 0 });
		nUDTimeDiffForOrderSync2.Maximum = maximum;
		maximum = (this.NUDTimeDiffForOrderSync.Minimum = new decimal(new int[4] { 24, 0, 0, -2147483648 }));
		this.NUDTimeDiffForOrderSync.Name = "NUDTimeDiffForOrderSync";
		System.Windows.Forms.NumericUpDown nUDTimeDiffForOrderSync3 = this.NUDTimeDiffForOrderSync;
		size = new System.Drawing.Size(38, 20);
		nUDTimeDiffForOrderSync3.Size = size;
		this.NUDTimeDiffForOrderSync.TabIndex = 3;
		this.LinkLabel2.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkLabel2.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel2;
		location = new System.Drawing.Point(10, 20);
		linkLabel.Location = location;
		this.LinkLabel2.Name = "LinkLabel2";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel2;
		size = new System.Drawing.Size(191, 20);
		linkLabel2.Size = size;
		this.LinkLabel2.TabIndex = 2;
		this.LinkLabel2.TabStop = true;
		this.LinkLabel2.Text = "Time Diffrence For Order Sync (hr)";
		this.GroupBox2.Controls.Add(this.LinkLabel1);
		this.GroupBox2.Controls.Add(this.chkRestrictPriceSync);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox2;
		location = new System.Drawing.Point(6, 227);
		groupBox35.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox2;
		size = new System.Drawing.Size(258, 46);
		groupBox36.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.LinkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkLabel1.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkLabel3 = this.LinkLabel1;
		location = new System.Drawing.Point(10, 20);
		linkLabel3.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel4 = this.LinkLabel1;
		size = new System.Drawing.Size(200, 20);
		linkLabel4.Size = size;
		this.LinkLabel1.TabIndex = 2;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "Restrict Price Sync";
		this.chkRestrictPriceSync.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox33 = this.chkRestrictPriceSync;
		location = new System.Drawing.Point(232, 14);
		checkBox33.Location = location;
		this.chkRestrictPriceSync.Name = "chkRestrictPriceSync";
		this.chkRestrictPriceSync.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox34 = this.chkRestrictPriceSync;
		size = new System.Drawing.Size(20, 26);
		checkBox34.Size = size;
		this.chkRestrictPriceSync.TabIndex = 1;
		this.chkRestrictPriceSync.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.LinkVendor);
		this.GroupBox5.Controls.Add(this.chkShopifyVendor);
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox5;
		location = new System.Drawing.Point(6, 179);
		groupBox37.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox5;
		size = new System.Drawing.Size(258, 46);
		groupBox38.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.LinkVendor.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkVendor.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkVendor = this.LinkVendor;
		location = new System.Drawing.Point(10, 20);
		linkVendor.Location = location;
		this.LinkVendor.Name = "LinkVendor";
		System.Windows.Forms.LinkLabel linkVendor2 = this.LinkVendor;
		size = new System.Drawing.Size(200, 20);
		linkVendor2.Size = size;
		this.LinkVendor.TabIndex = 2;
		this.LinkVendor.TabStop = true;
		this.LinkVendor.Text = "Vendor";
		this.chkShopifyVendor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox35 = this.chkShopifyVendor;
		location = new System.Drawing.Point(232, 14);
		checkBox35.Location = location;
		this.chkShopifyVendor.Name = "chkShopifyVendor";
		this.chkShopifyVendor.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox36 = this.chkShopifyVendor;
		size = new System.Drawing.Size(20, 26);
		checkBox36.Size = size;
		this.chkShopifyVendor.TabIndex = 1;
		this.chkShopifyVendor.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.LinkProductType);
		this.GroupBox6.Controls.Add(this.chkShopifyProductType);
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox6;
		location = new System.Drawing.Point(6, 133);
		groupBox39.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox6;
		size = new System.Drawing.Size(258, 46);
		groupBox40.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.LinkProductType.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkProductType.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkProductType = this.LinkProductType;
		location = new System.Drawing.Point(10, 20);
		linkProductType.Location = location;
		this.LinkProductType.Name = "LinkProductType";
		System.Windows.Forms.LinkLabel linkProductType2 = this.LinkProductType;
		size = new System.Drawing.Size(200, 20);
		linkProductType2.Size = size;
		this.LinkProductType.TabIndex = 2;
		this.LinkProductType.TabStop = true;
		this.LinkProductType.Text = "Product Type";
		this.chkShopifyProductType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox37 = this.chkShopifyProductType;
		location = new System.Drawing.Point(232, 14);
		checkBox37.Location = location;
		this.chkShopifyProductType.Name = "chkShopifyProductType";
		this.chkShopifyProductType.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox38 = this.chkShopifyProductType;
		size = new System.Drawing.Size(20, 26);
		checkBox38.Size = size;
		this.chkShopifyProductType.TabIndex = 1;
		this.chkShopifyProductType.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.LinkTags);
		this.GroupBox4.Controls.Add(this.chkShopifyTags);
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox4;
		location = new System.Drawing.Point(6, 87);
		groupBox41.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox4;
		size = new System.Drawing.Size(258, 46);
		groupBox42.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.LinkTags.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkTags.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkTags = this.LinkTags;
		location = new System.Drawing.Point(10, 20);
		linkTags.Location = location;
		this.LinkTags.Name = "LinkTags";
		System.Windows.Forms.LinkLabel linkTags2 = this.LinkTags;
		size = new System.Drawing.Size(200, 20);
		linkTags2.Size = size;
		this.LinkTags.TabIndex = 2;
		this.LinkTags.TabStop = true;
		this.LinkTags.Text = "Tags";
		this.chkShopifyTags.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox39 = this.chkShopifyTags;
		location = new System.Drawing.Point(232, 14);
		checkBox39.Location = location;
		this.chkShopifyTags.Name = "chkShopifyTags";
		this.chkShopifyTags.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox40 = this.chkShopifyTags;
		size = new System.Drawing.Size(20, 26);
		checkBox40.Size = size;
		this.chkShopifyTags.TabIndex = 1;
		this.chkShopifyTags.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this.LinkCollection);
		this.GroupBox3.Controls.Add(this.chkShopifyCollection);
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox3;
		location = new System.Drawing.Point(6, 41);
		groupBox43.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox3;
		size = new System.Drawing.Size(258, 46);
		groupBox44.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.LinkCollection.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
		this.LinkCollection.LinkColor = System.Drawing.Color.Black;
		System.Windows.Forms.LinkLabel linkCollection = this.LinkCollection;
		location = new System.Drawing.Point(10, 20);
		linkCollection.Location = location;
		this.LinkCollection.Name = "LinkCollection";
		System.Windows.Forms.LinkLabel linkCollection2 = this.LinkCollection;
		size = new System.Drawing.Size(200, 20);
		linkCollection2.Size = size;
		this.LinkCollection.TabIndex = 2;
		this.LinkCollection.TabStop = true;
		this.LinkCollection.Text = "Collections";
		this.chkShopifyCollection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox41 = this.chkShopifyCollection;
		location = new System.Drawing.Point(232, 14);
		checkBox41.Location = location;
		this.chkShopifyCollection.Name = "chkShopifyCollection";
		this.chkShopifyCollection.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.CheckBox checkBox42 = this.chkShopifyCollection;
		size = new System.Drawing.Size(20, 26);
		checkBox42.Size = size;
		this.chkShopifyCollection.TabIndex = 1;
		this.chkShopifyCollection.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label7;
		location = new System.Drawing.Point(67, 16);
		label61.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label62 = this.Label7;
		size = new System.Drawing.Size(140, 18);
		label62.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Shopify Attributes";
		this.TabResync.BackColor = System.Drawing.Color.WhiteSmoke;
		this.TabResync.Controls.Add(this.GroupBox18);
		this.TabResync.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabResync = this.TabResync;
		location = new System.Drawing.Point(4, 22);
		tabResync.Location = location;
		this.TabResync.Name = "TabResync";
		System.Windows.Forms.TabPage tabResync2 = this.TabResync;
		padding = new System.Windows.Forms.Padding(3);
		tabResync2.Padding = padding;
		System.Windows.Forms.TabPage tabResync3 = this.TabResync;
		size = new System.Drawing.Size(1209, 504);
		tabResync3.Size = size;
		this.TabResync.TabIndex = 2;
		this.TabResync.Text = "Resync Stock";
		this.GroupBox18.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox18.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox18;
		location = new System.Drawing.Point(7, 98);
		groupBox45.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox18;
		size = new System.Drawing.Size(1194, 400);
		groupBox46.Size = size;
		this.GroupBox18.TabIndex = 63;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Stock of following Products are Synced";
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 24);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1182, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 10;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(11, 54);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1173, 340);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox17.Controls.Add(this.btnResyncStock);
		System.Windows.Forms.GroupBox groupBox47 = this.GroupBox17;
		location = new System.Drawing.Point(7, 15);
		groupBox47.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox48 = this.GroupBox17;
		size = new System.Drawing.Size(1194, 77);
		groupBox48.Size = size;
		this.GroupBox17.TabIndex = 62;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "Resync Stock";
		this.btnResyncStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btnResyncStock;
		location = new System.Drawing.Point(15, 19);
		button25.Location = location;
		this.btnResyncStock.Name = "btnResyncStock";
		System.Windows.Forms.Button button26 = this.btnResyncStock;
		size = new System.Drawing.Size(176, 45);
		button26.Size = size;
		this.btnResyncStock.TabIndex = 61;
		this.btnResyncStock.Text = "Resync Stock";
		this.btnResyncStock.UseVisualStyleBackColor = true;
		this.ConfigurationTab.Controls.Add(this.GroupBox22);
		System.Windows.Forms.TabPage configurationTab = this.ConfigurationTab;
		location = new System.Drawing.Point(4, 22);
		configurationTab.Location = location;
		this.ConfigurationTab.Name = "ConfigurationTab";
		System.Windows.Forms.TabPage configurationTab2 = this.ConfigurationTab;
		padding = new System.Windows.Forms.Padding(3);
		configurationTab2.Padding = padding;
		System.Windows.Forms.TabPage configurationTab3 = this.ConfigurationTab;
		size = new System.Drawing.Size(1209, 504);
		configurationTab3.Size = size;
		this.ConfigurationTab.TabIndex = 3;
		this.ConfigurationTab.Text = "Configuration";
		this.ConfigurationTab.UseVisualStyleBackColor = true;
		this.GroupBox22.Controls.Add(this.chkSyncStock);
		System.Windows.Forms.GroupBox groupBox49 = this.GroupBox22;
		location = new System.Drawing.Point(39, 19);
		groupBox49.Location = location;
		this.GroupBox22.Name = "GroupBox22";
		System.Windows.Forms.GroupBox groupBox50 = this.GroupBox22;
		size = new System.Drawing.Size(200, 460);
		groupBox50.Size = size;
		this.GroupBox22.TabIndex = 2;
		this.GroupBox22.TabStop = false;
		this.GroupBox22.Text = "Shopify Configuration";
		this.chkSyncStock.AutoSize = true;
		this.chkSyncStock.Checked = true;
		this.chkSyncStock.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox43 = this.chkSyncStock;
		location = new System.Drawing.Point(23, 29);
		checkBox43.Location = location;
		this.chkSyncStock.Name = "chkSyncStock";
		this.chkSyncStock.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox44 = this.chkSyncStock;
		size = new System.Drawing.Size(81, 17);
		checkBox44.Size = size;
		this.chkSyncStock.TabIndex = 1;
		this.chkSyncStock.Text = "Sync Stock";
		this.chkSyncStock.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.UiCtrlGridBar2);
		this.TabPage1.Controls.Add(this.btnGenerateGrid);
		this.TabPage1.Controls.Add(this.grdWebItem);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1209, 504);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 4;
		this.TabPage1.Text = "Online Product Information";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(16, 64);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdWebItem;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1182, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 12;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdWebItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdWebItem.ColumnAutoResize = true;
		this.grdWebItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWebItem.GroupByBoxVisible = false;
		this.grdWebItem.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdWebItem;
		location = new System.Drawing.Point(8, 95);
		gridEX3.Location = location;
		this.grdWebItem.Name = "grdWebItem";
		this.grdWebItem.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdWebItem;
		size = new System.Drawing.Size(1195, 344);
		gridEX4.Size = size;
		this.grdWebItem.TabIndex = 10;
		this.grdWebItem.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWebItem.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button27 = this.btnGenerateGrid;
		location = new System.Drawing.Point(1077, 23);
		button27.Location = location;
		this.btnGenerateGrid.Name = "btnGenerateGrid";
		System.Windows.Forms.Button button28 = this.btnGenerateGrid;
		size = new System.Drawing.Size(96, 35);
		button28.Size = size;
		this.btnGenerateGrid.TabIndex = 11;
		this.btnGenerateGrid.Text = "Generate";
		this.btnGenerateGrid.UseVisualStyleBackColor = true;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label63 = this.lblTitle;
		location = new System.Drawing.Point(19, 120);
		label63.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label64 = this.lblTitle;
		size = new System.Drawing.Size(479, 24);
		label64.Size = size;
		this.lblTitle.TabIndex = 52;
		this.lblTitle.Text = "Setup Online Store";
		System.Windows.Forms.Button button29 = this.btnExit;
		location = new System.Drawing.Point(1160, 535);
		button29.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button30 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1220, 588);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmSetupOnlineStore";
		this.Text = "Setup Online Store";
		this.StoreSetupGroupBox.ResumeLayout(false);
		this.StoreSetupGroupBox.PerformLayout();
		this.StoreMappingGroupBox.ResumeLayout(false);
		this.StoreMappingGroupBox.PerformLayout();
		this.SyncItemGroupBox.ResumeLayout(false);
		this.SyncItemGroupBox.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.SetupTab.ResumeLayout(false);
		this.SetupTab.PerformLayout();
		this.GroupBoxForMultiShop.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.AttributeTab.ResumeLayout(false);
		this.AttributeTab.PerformLayout();
		this.CandelaAttrGroupBox.ResumeLayout(false);
		this.CandelaAttrGroupBox.PerformLayout();
		this.VendorGroupBox.ResumeLayout(false);
		this.VendorGroupBox.PerformLayout();
		this.ProductTypeGroupBox.ResumeLayout(false);
		this.ProductTypeGroupBox.PerformLayout();
		this.TagsGroupBox.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox222.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox20.ResumeLayout(false);
		this.GroupBox21.ResumeLayout(false);
		this.GroupBox19.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.CollectionGroupBox.ResumeLayout(false);
		this.CollectionGroupBox.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.CandelaCollectionGroupBox.ResumeLayout(false);
		this.CandelaCollectionGroupBox.PerformLayout();
		this.ShopifyAttrGroupBox.ResumeLayout(false);
		this.ShopifyAttrGroupBox.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.NUDTimeDiffForOrderSync).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabResync.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox17.ResumeLayout(false);
		this.ConfigurationTab.ResumeLayout(false);
		this.GroupBox22.ResumeLayout(false);
		this.GroupBox22.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWebItem).EndInit();
		this.ResumeLayout(false);
	}

	public frmSetupOnlineStore()
	{
		base.KeyDown += frmSetupOnlineStore_KeyDown;
		base.Load += frmSetupOnlineStore_Load;
		__ENCAddToList(this);
		BatchSize = 25;
		BaseURL = "";
		IterationNo = "first";
		InitializeComponent();
		ObjDal = new SystemConfigurationDAL();
		productDal = new ProductDAL();
	}

	private void frmSetupOnlineStore_Load(object sender, EventArgs e)
	{
		ToolTip toolTip = new ToolTip();
		toolTip.InitialDelay = 300;
		toolTip.ReshowDelay = 100;
		toolTip.IsBalloon = true;
		toolTip.ToolTipTitle = "Note";
		toolTip.SetToolTip(btnItemSyncHelp, "Only those products will be published which are marked as Web Item at 'Utilities > Product Utilities > Update Product Information'");
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSetupOnlineStore");
		lstShopInfo.ConfigureControl();
		lstShopInfo.SelectItemsByIDs(ObjDal.GetByKey("SelectedShopIdsForEconnect"));
		object byKey = ObjDal.GetByKey("ShopifyMultiStoreInv");
		if (Operators.ConditionalCompareObjectNotEqual(byKey, "99", TextCompare: false))
		{
			GroupBoxForMultiShop.Hide();
		}
		ToolTip toolTip2 = new ToolTip();
		toolTip2.InitialDelay = 300;
		toolTip2.ReshowDelay = 100;
		toolTip2.IsBalloon = true;
		toolTip2.ToolTipTitle = "Note";
		toolTip2.SetToolTip(btnEconnectServiceInfo, "Please enter base URL of E-Connect service e.g. 'http://localhost:250'");
		FillCombos();
		string byKey2 = ObjDal.GetByKey("ShopifyProductBatchSize");
		if (Operators.CompareString(byKey2, "", TextCompare: false) != 0)
		{
			BatchSize = Convert.ToInt32(byKey2);
		}
		switch (ObjDal.GetByKey("ShopifyIntegration"))
		{
		case "true":
			chkEnableIntegration.Checked = true;
			break;
		}
		chkSyncStock.Checked = Conversions.ToBoolean(ObjDal.GetByKey("SyncStock"));
		if (chkSyncStock.Checked)
		{
			btnResyncStock.Enabled = true;
		}
		else
		{
			btnResyncStock.Enabled = false;
		}
		txtShopifyUrl.Text = ObjDal.GetByKey("ShopifyStoreURL");
		txtApiKey.Text = ObjDal.GetByKey("ShopifyApiKey");
		txtApiPass.Text = ObjDal.GetByKey("ShopifyApiPassword");
		txtBaseUrl.Text = ObjDal.GetByKey("ShopifyCandelaServiceURL");
		BaseURL = txtBaseUrl.Text;
		if ((Operators.CompareString(txtApiKey.Text, "", TextCompare: false) != 0 && Operators.CompareString(txtShopifyUrl.Text, "", TextCompare: false) != 0) ? true : false)
		{
			BtnFirstStep.Visible = false;
			btnUpdateFlag.Visible = true;
			StoreSetupGroupBox.Visible = true;
		}
		lblProductVariable1.Text = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
		lblProductVariable2.Text = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
		lblProductVariable3.Text = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
		lblProductVariable4.Text = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
		lblProductVariable5.Text = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
		Label16.Font = new Font("Microsoft Sans Serif", 13f, FontStyle.Bold);
		Label7.Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Bold);
		Label8.Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Bold);
		RenderAttributes();
		chkTestMode.Visible = false;
		string commandText = "SELECT ISNULL(config_value, '') AS config_value FROM tblrcmsconfiguration WHERE config_name = 'ShopifyLastSyncTime'";
		string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			lblLastSyncTime.Text += text;
			lblLastSyncTime.Visible = true;
		}
		else
		{
			lblLastSyncTime.Visible = false;
		}
		TabControl1_Click(null, null);
	}

	public void FillCombos(string Condition = "")
	{
		CmbShops.DisplayMember = "Shop";
		CmbShops.ValueMember = "Shop ID";
		CmbShops.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
	}

	public void ReSetControls(string Condition = "")
	{
		throw new NotImplementedException();
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	private void BtnFirstStep_Click(object sender, EventArgs e)
	{
		object left = chkEnableIntegration.Checked;
		object left2 = true;
		object obj = "";
		if (Operators.ConditionalCompareObjectEqual(left, true, TextCompare: false))
		{
			object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ShopifyDate");
			systemConfigurationValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectNotEqual(systemConfigurationValue, "", TextCompare: false), global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(systemConfigurationValue), "f"), ""));
			object systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("ShopifyIntegration");
			string byKey = ObjDal.GetByKey("IsEnabledShopifyIntegration");
			if (Operators.CompareString(byKey, "", TextCompare: false) != 0)
			{
				byKey = global::Utility.Utility.SymmetricEncryption.Decrypt(byKey, "f");
				byKey = byKey.Split('-')[1];
				if (Operators.CompareString(byKey, "true", TextCompare: false) == 0)
				{
					if (Operators.ConditionalCompareObjectNotEqual(systemConfigurationValue, "", TextCompare: false))
					{
						if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(systemConfigurationValue)), DateTime.Now) < 0)
						{
							left2 = false;
							obj = "Your shopify integration license has expired.Please contact Lumensoft for more details";
						}
					}
					else
					{
						left2 = false;
						obj = "You don't have shopify integration license.Please contact Lumensoft for more details";
					}
				}
				else
				{
					left2 = false;
					obj = "You don't have shopify integration license.Please contact Lumensoft for more details";
				}
			}
			else
			{
				left2 = false;
				obj = "You don't have shopify integration license.Please contact Lumensoft for more details";
			}
		}
		if (Operators.ConditionalCompareObjectEqual(left2, false, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(obj));
			return;
		}
		object obj2 = txtShopifyUrl.Text;
		object obj3 = txtApiKey.Text;
		object obj4 = txtApiPass.Text;
		if (Operators.ConditionalCompareObjectNotEqual(left, true, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enable integration.");
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(obj2, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter shopify store URL.");
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(obj3, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter admin API key.");
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(obj4, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter admin API password.");
			return;
		}
		lblvalidating.Visible = true;
		BtnFirstStep.Enabled = false;
		HttpClient instance = new HttpClient();
		try
		{
			Task<HttpResponseMessage> task = (Task<HttpResponseMessage>)NewLateBinding.LateGet(instance, null, "GetAsync", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(BaseURL + "/api/Shopify/ValidateStore?StoreUrl=", obj2), "&ApiPass="), obj4) }, null, null, null);
			HttpResponseMessage result = task.Result;
			if (result.IsSuccessStatusCode)
			{
				Task<string> task2 = result.Content.ReadAsStringAsync();
				object result2 = task2.Result;
				responseClass responseClass2 = JsonConvert.DeserializeObject<responseClass>(Conversions.ToString(result2));
				if (responseClass2.IsError)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(responseClass2.message);
					lblvalidating.Visible = false;
					BtnFirstStep.Enabled = true;
					return;
				}
				if (!responseClass2.IsError)
				{
					CmbShopifyLocations.DisplayMember = "Name";
					CmbShopifyLocations.ValueMember = "Id";
					CmbShopifyLocations.DataSource = responseClass2.data;
					ObjDal.UpdateRCMSKey("ShopifyStoreURL", Conversions.ToString(obj2));
					ObjDal.UpdateRCMSKey("ShopifyApiKey", Conversions.ToString(obj3));
					ObjDal.UpdateRCMSKey("ShopifyApiPassword", Conversions.ToString(obj4));
					if (GroupBoxForMultiShop.Visible)
					{
						ObjDal.UpdateRCMSKey("SelectedShopIdsForEconnect", lstShopInfo.SelectedIDs);
					}
					string commandText = "select  count(conf.shop_id)  from tblShopConfiguration conf  where conf.config_name='isWebshop' and conf.config_value='True'";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					if (num == 1)
					{
						string commandText2 = "select  conf.shop_id  from tblShopConfiguration conf  where conf.config_name='isWebshop' and conf.config_value='True'";
						int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null));
						CmbShops.SelectedValue = num2;
					}
				}
			}
			else
			{
				lblvalidating.Visible = false;
				BtnFirstStep.Enabled = true;
				lblvalidating.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Invalid Store URL or Credentials.");
			lblvalidating.Visible = false;
			BtnFirstStep.Enabled = true;
			ProjectData.ClearProjectError();
			return;
		}
		object left3 = txtBaseUrl.Text;
		if (chkTestMode.Checked)
		{
			string strSql = "Select Product_code from tblDefProducts where iswebitem = 1";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 5)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("There should be less than 5 items in test mode.");
				BtnFirstStep.Enabled = true;
				lblvalidating.Visible = false;
			}
			else if (dataTable.Rows.Count < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("There should be atleast 1 web item to proceed with test mode");
				BtnFirstStep.Enabled = true;
				lblvalidating.Visible = false;
			}
			else
			{
				ObjDal.UpdateRCMSKey("ShopifyIntegration", "true");
				StoreMappingGroupBox.Visible = true;
				BtnFirstStep.Enabled = false;
				lblvalidating.Visible = false;
			}
			return;
		}
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopifyIntegration").ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to Validte Products?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
		{
			ObjDal.UpdateRCMSKey("ShopifyIntegration", "true");
			StoreMappingGroupBox.Visible = true;
			BtnFirstStep.Enabled = false;
			lblvalidating.Visible = false;
			return;
		}
		try
		{
			Task<HttpResponseMessage> task3 = (Task<HttpResponseMessage>)NewLateBinding.LateGet(instance, null, "GetAsync", new object[1] { Operators.ConcatenateObject(left3, "/api/Shopify/ValidateShopifyProducts") }, null, null, null);
			HttpResponseMessage result3 = task3.Result;
			if (result3.IsSuccessStatusCode)
			{
				Task<string> task4 = result3.Content.ReadAsStringAsync();
				object result4 = task4.Result;
				DataTable dataTable2 = JsonConvert.DeserializeObject<DataTable>(Conversions.ToString(result4));
				if (dataTable2.Rows.Count > 0)
				{
					chkEnableIntegration.Checked = false;
					frmShopifyDataValidation frmShopifyDataValidation2 = new frmShopifyDataValidation();
					lblvalidating.Visible = false;
					frmShopifyDataValidation2.ShowInTaskbar = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmShopifyDataValidation2, frmShopifyDataValidation2.Name);
					frmShopifyDataValidation2.StartPosition = FormStartPosition.CenterScreen;
					frmShopifyDataValidation2.dtData = dataTable2;
					frmShopifyDataValidation2.ShowDialog();
					BtnFirstStep.Visible = false;
					BtnFirstStep.Enabled = true;
					btnUpdateFlag.Visible = true;
				}
				else
				{
					ObjDal.UpdateRCMSKey("ShopifyIntegration", "true");
					StoreMappingGroupBox.Visible = true;
					BtnFirstStep.Enabled = false;
					lblvalidating.Visible = false;
				}
			}
			else
			{
				lblvalidating.Visible = false;
				BtnFirstStep.Enabled = true;
				lblvalidating.Visible = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			lblvalidating.Visible = false;
			BtnFirstStep.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnIntegrationHealthCheck_Click(object sender, EventArgs e)
	{
		object obj = txtShopifyUrl.Text;
		object left = txtApiKey.Text;
		object obj2 = txtApiPass.Text;
		if (Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter shopify store URL.");
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(left, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter admin API key.");
			return;
		}
		if (Operators.ConditionalCompareObjectEqual(obj2, "", TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please enter admin API password.");
			return;
		}
		lblIntegrationHealthCheck.Visible = true;
		HttpClient instance = new HttpClient();
		try
		{
			Task<HttpResponseMessage> task = (Task<HttpResponseMessage>)NewLateBinding.LateGet(instance, null, "GetAsync", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(BaseURL + "/api/Shopify/ValidateStore?StoreUrl=", obj), "&ApiPass="), obj2) }, null, null, null);
			HttpResponseMessage result = task.Result;
			if (result.IsSuccessStatusCode)
			{
				Task<string> task2 = result.Content.ReadAsStringAsync();
				object result2 = task2.Result;
				responseClass responseClass2 = JsonConvert.DeserializeObject<responseClass>(Conversions.ToString(result2));
				if (responseClass2.IsError)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(responseClass2.message);
					lblIntegrationHealthCheck.Visible = false;
					return;
				}
				if (!responseClass2.IsError)
				{
					CmbShopifyLocations.DisplayMember = "Name";
					CmbShopifyLocations.ValueMember = "Id";
					CmbShopifyLocations.DataSource = responseClass2.data;
					string commandText = "select  count(conf.shop_id)  from tblShopConfiguration conf  where conf.config_name='isWebshop' and conf.config_value='True'";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					if (num == 1)
					{
						string commandText2 = "select  conf.shop_id  from tblShopConfiguration conf  where conf.config_name='isWebshop' and conf.config_value='True'";
						int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null));
						CmbShops.SelectedValue = num2;
					}
				}
			}
			else
			{
				lblIntegrationHealthCheck.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Invalid Store URL or Credentials.");
			lblIntegrationHealthCheck.Visible = false;
			ProjectData.ClearProjectError();
			return;
		}
		object left2 = txtBaseUrl.Text;
		try
		{
			Task<HttpResponseMessage> task3 = (Task<HttpResponseMessage>)NewLateBinding.LateGet(instance, null, "GetAsync", new object[1] { Operators.ConcatenateObject(left2, "/api/Shopify/HealthCheck") }, null, null, null);
			HttpResponseMessage result3 = task3.Result;
			if (result3.IsSuccessStatusCode)
			{
				Task<string> task4 = result3.Content.ReadAsStringAsync();
				object result4 = task4.Result;
				DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(Conversions.ToString(result4));
				if (dataTable.Rows.Count > 0)
				{
					frmShopifyDataValidation frmShopifyDataValidation2 = new frmShopifyDataValidation();
					lblIntegrationHealthCheck.Visible = false;
					frmShopifyDataValidation2.ShowInTaskbar = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmShopifyDataValidation2, frmShopifyDataValidation2.Name);
					frmShopifyDataValidation2.StartPosition = FormStartPosition.CenterScreen;
					frmShopifyDataValidation2.dtData = dataTable;
					frmShopifyDataValidation2.ShowDialog();
				}
				else
				{
					lblIntegrationHealthCheck.Visible = false;
					ModUtlGlobalFunctions.ShowInformationMessage("All Products are valid.");
				}
			}
			else
			{
				lblIntegrationHealthCheck.Visible = false;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			lblIntegrationHealthCheck.Visible = false;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSecondStep_Click(object sender, EventArgs e)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(CmbShops.SelectedValue);
		object objectValue2 = RuntimeHelpers.GetObjectValue(CmbShopifyLocations.SelectedValue);
		if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectGreater(objectValue, 0, TextCompare: false), Operators.CompareObjectGreater(objectValue2, 0, TextCompare: false))))
		{
			ObjDal.UpdateRCMSKey("ShopifyLocationId", Conversions.ToString(objectValue2));
			ShopDAL.RemoveOnlineStoreMapp();
			ShopDAL.SetShopConfigurationValue(Conversions.ToLong(objectValue), "isWebShop", "True");
			SyncItemGroupBox.Visible = true;
			btnSecondStep.Enabled = false;
			pbProductSync.Minimum = 0;
			pbProductSync.Maximum = 100;
			pbProductSync.Value = 0;
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please select a Candela store and Shopify location to proceed.");
		}
	}

	private void btnUpdateFlag_Click(object sender, EventArgs e)
	{
		object byKey = ObjDal.GetByKey("ShopifyIntegration");
		object obj = chkEnableIntegration.Checked;
		if (Operators.ConditionalCompareObjectEqual(byKey, obj, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Nothing to update.");
		}
		else if (Operators.ConditionalCompareObjectEqual(obj, false, TextCompare: false))
		{
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
			if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(systemConfigurationValue, null, "Length", new object[0], null, null, null), 5, TextCompare: false))
			{
				systemConfigurationValue = Strings.Right(Conversions.ToString(systemConfigurationValue), 5);
			}
			systemConfigurationDAL.UpdateRCMSKey("ShopifyIntegration", "false");
			systemConfigurationDAL.UpdateRCMSKey("ShopifyLastSyncTime", "");
			ModUtlGlobalFunctions.ShowInformationMessage("Integration has been disabled.");
		}
	}

	private void chkEnableIntegration_CheckedChanged(object sender, EventArgs e)
	{
		object byKey = ObjDal.GetByKey("ShopifyIntegration");
		object left = chkEnableIntegration.Checked;
		if (Operators.ConditionalCompareObjectNotEqual(byKey, "", TextCompare: false) && ((Operators.ConditionalCompareObjectEqual(byKey, "false", TextCompare: false) && Operators.ConditionalCompareObjectEqual(left, true, TextCompare: false)) ? true : false))
		{
			btnUpdateFlag.Visible = false;
			BtnFirstStep.Visible = true;
			chkTestMode.Visible = true;
		}
	}

	private void frmSetupOnlineStore_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			Close();
		}
		else if (e.Control & (e.KeyCode == Keys.U))
		{
			btnUpdate.PerformClick();
		}
	}

	private void btnThirdStep_Click(object sender, EventArgs e)
	{
		bool syncStock = Conversions.ToBoolean(ObjDal.GetByKey("SyncStock"));
		btnThirdStep.Enabled = false;
		btnThirdStep.Text = "Precessing ...";
		SyncProducts(SelfCalling: false, syncStock);
		btnThirdStep.Text = "Move Next";
	}

	public bool SyncProducts(bool SelfCalling, bool SyncStock)
	{
		checked
		{
			if (!SelfCalling)
			{
				TotalProductCount = productDal.getPendingOnlineItemsCount();
				if (TotalProductCount == 0)
				{
					pbProductSync.Value = 100;
					lblCount.Visible = true;
					lblCount.Text = "Processing " + Conversions.ToString(TotalProductCount) + " Records of " + Conversions.ToString(TotalProductCount);
					ModUtlGlobalFunctions.ShowInformationMessage("Data has been synced successfully.");
					ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", DateTime.Now.ToString());
					return true;
				}
				ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", "");
				TotalIterations = (int)Math.Round(Math.Ceiling((double)TotalProductCount / (double)BatchSize));
				IterationCompleted = 0;
				lblCount.Text = "Processing 0 Records of " + Conversions.ToString(TotalProductCount);
				lblCount.Visible = true;
			}
			if (TotalIterations > 0)
			{
				if ((TotalIterations == 1 && IterationCompleted == 0) ? true : false)
				{
					IterationNo = "onlyone";
				}
				else if ((TotalIterations > 1 && IterationCompleted == 0) ? true : false)
				{
					IterationNo = "first";
				}
				else
				{
					IterationNo = RuntimeHelpers.GetObjectValue(Interaction.IIf(TotalIterations == 1, "last", " "));
				}
				HttpClient httpClient = new HttpClient();
				httpClient.Timeout = TimeSpan.FromMinutes(15.0);
				try
				{
					Task<HttpResponseMessage> task = (Task<HttpResponseMessage>)NewLateBinding.LateGet(httpClient, null, "GetAsync", new object[1] { Operators.ConcatenateObject(string.Concat(string.Concat(BaseURL + "/api/Shopify/SyncOnlineProducts?SyncStock=", Conversions.ToString(SyncStock)), "&IterationNo="), IterationNo) }, null, null, null);
					HttpResponseMessage result = task.Result;
					if (result.IsSuccessStatusCode)
					{
						TotalIterations--;
						IterationCompleted++;
						if (TotalIterations == 0)
						{
							pbProductSync.Value = 100;
							lblCount.Text = "Processing " + Conversions.ToString(TotalProductCount) + " Records of " + Conversions.ToString(TotalProductCount);
							ModUtlGlobalFunctions.ShowInformationMessage("Data has been synced successfully.");
							ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", DateTime.Now.ToString());
						}
						else
						{
							pbProductSync.Value = (int)Math.Round((double)(BatchSize * IterationCompleted) / (double)TotalProductCount * 100.0);
							lblCount.Text = "Processing " + Conversions.ToString(BatchSize * IterationCompleted) + " Records of " + Conversions.ToString(TotalProductCount);
						}
						SyncProducts(SelfCalling: true, SyncStock);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowInformationMessage("Service is not responding at this URL.");
					ProjectData.ClearProjectError();
				}
			}
			return true;
		}
	}

	private void btnValidateUrl_Click(object sender, EventArgs e)
	{
		object obj = txtBaseUrl.Text;
		if (Operators.ConditionalCompareObjectNotEqual(obj, "", TextCompare: false))
		{
			btnValidateUrl.Text = "Validating ....";
			HttpClient instance = new HttpClient();
			try
			{
				Task<HttpResponseMessage> task = (Task<HttpResponseMessage>)NewLateBinding.LateGet(instance, null, "GetAsync", new object[1] { Operators.ConcatenateObject(obj, "/api/Shopify/CheckConnectivity") }, null, null, null);
				HttpResponseMessage result = task.Result;
				if (result.IsSuccessStatusCode)
				{
					BaseURL = Conversions.ToString(obj);
					StoreSetupGroupBox.Visible = true;
					btnValidateUrl.Enabled = false;
					btnValidateUrl.Text = "Validate";
					ObjDal.UpdateRCMSKey("ShopifyCandelaServiceURL", obj.ToString());
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Service is not responding at this URL." + result.StatusCode);
					btnValidateUrl.Text = "Validate";
				}
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowInformationMessage("Service is not responding at this URL." + ex2.Message);
				btnValidateUrl.Text = "Validate";
				ProjectData.ClearProjectError();
				return;
			}
		}
		ModUtlGlobalFunctions.ShowInformationMessage("Please enter service URL to proceed.");
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LinkCollection_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		switch (((LinkLabel)sender).Name)
		{
		case "LinkCollection":
			if (chkShopifyCollection.Checked)
			{
				CandelaCollectionGroupBox.Visible = true;
				TagsGroupBox.Visible = false;
				ProductTypeGroupBox.Visible = false;
				VendorGroupBox.Visible = false;
			}
			break;
		case "LinkTags":
			if (chkShopifyTags.Checked)
			{
				TagsGroupBox.Visible = true;
				CandelaCollectionGroupBox.Visible = false;
				ProductTypeGroupBox.Visible = false;
				VendorGroupBox.Visible = false;
			}
			break;
		case "LinkProductType":
			if (chkShopifyProductType.Checked)
			{
				ProductTypeGroupBox.Visible = true;
				ProductTypeGroupBox.Location = TagsGroupBox.Location;
				TagsGroupBox.Visible = false;
				CandelaCollectionGroupBox.Visible = false;
				VendorGroupBox.Visible = false;
			}
			break;
		case "LinkVendor":
			if (chkShopifyVendor.Checked)
			{
				ProductTypeGroupBox.Visible = false;
				VendorGroupBox.Location = TagsGroupBox.Location;
				TagsGroupBox.Visible = false;
				CandelaCollectionGroupBox.Visible = false;
				VendorGroupBox.Visible = true;
			}
			break;
		}
	}

	private List<OnlineProductAttributeMapping> FillAttributeMappingModel()
	{
		List<OnlineProductAttributeMapping> list = new List<OnlineProductAttributeMapping>();
		if (chkShopifyCollection.Checked)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping.OnlineStoreAttribute = "Collection";
			onlineProductAttributeMapping.CandelaAttribute = "LineItems";
			list.Add(onlineProductAttributeMapping);
		}
		if (chkShopifyTags.Checked)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping2 = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping2.OnlineStoreAttribute = "Tags";
			onlineProductAttributeMapping2.CandelaAttribute = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(chkTagsDepartments.Checked, "LineItems", ""), ","), Interaction.IIf(chkTagsAttr1.Checked, "Attr1", "")), ","), Interaction.IIf(chkTagsAttr2.Checked, "Attr2", "")), ","), Interaction.IIf(chkTagsAttr3.Checked, "Attr3", "")), ","), Interaction.IIf(chkTagsAttr4.Checked, "Attr4", "")), ","), Interaction.IIf(chkTagsAttr5.Checked, "Attr5", "")), ","), Interaction.IIf(chkTagsAcquireType.Checked, "AcquireType", "")), ","), Interaction.IIf(chkTagsPurchaseType.Checked, "PurchaseType", "")), ","), Interaction.IIf(chkTagsManufacturing.Checked, "Manufacturing", "")), ","), Interaction.IIf(chkTagsSeason.Checked, "Season", "")), ","), Interaction.IIf(chkTagsCategory.Checked, "Category", "")), ","), Interaction.IIf(chkTagsSubCategory.Checked, "SubCategory", "")));
			list.Add(onlineProductAttributeMapping2);
		}
		if (chkShopifyProductType.Checked)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping3 = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping3.OnlineStoreAttribute = "ProductType";
			if (rdbPtypeDepartments.Checked)
			{
				onlineProductAttributeMapping3.CandelaAttribute = "LineItems";
			}
			else if (rdbPtypeCategory.Checked)
			{
				onlineProductAttributeMapping3.CandelaAttribute = "Category";
			}
			else if (rdbPtypeSubCategory.Checked)
			{
				onlineProductAttributeMapping3.CandelaAttribute = "SubCategory";
			}
			list.Add(onlineProductAttributeMapping3);
		}
		if (chkShopifyVendor.Checked)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping4 = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping4.OnlineStoreAttribute = "Vendor";
			onlineProductAttributeMapping4.CandelaAttribute = "Supplier";
			list.Add(onlineProductAttributeMapping4);
		}
		if (chkRestrictPriceSync.Checked)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping5 = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping5.OnlineStoreAttribute = "RestrictPriceSync";
			onlineProductAttributeMapping5.CandelaAttribute = "true";
			list.Add(onlineProductAttributeMapping5);
		}
		if (decimal.Compare(NUDTimeDiffForOrderSync.Value, 0m) != 0)
		{
			OnlineProductAttributeMapping onlineProductAttributeMapping6 = new OnlineProductAttributeMapping();
			onlineProductAttributeMapping6.OnlineStoreAttribute = "TimeDiffForOrderSync";
			onlineProductAttributeMapping6.CandelaAttribute = Conversions.ToString(NUDTimeDiffForOrderSync.Value);
			list.Add(onlineProductAttributeMapping6);
		}
		return list;
	}

	private void RenderAttributes()
	{
		DataTable attributeMapping = productDal.GetAttributeMapping();
		if (attributeMapping.Rows.Count > 0)
		{
			foreach (DataRow row in attributeMapping.Rows)
			{
				string left = Conversions.ToString(row["OnlineStoreAttribute"]);
				string text = Conversions.ToString(row["CandelaAttribute"]);
				if (Operators.CompareString(left, "Collection", TextCompare: false) == 0)
				{
					chkShopifyCollection.Checked = true;
				}
				if (Operators.CompareString(left, "ProductType", TextCompare: false) == 0)
				{
					chkShopifyProductType.Checked = true;
					switch (text)
					{
					case "LineItems":
						rdbPtypeDepartments.Checked = true;
						break;
					case "Category":
						rdbPtypeCategory.Checked = true;
						break;
					case "SubCategory":
						rdbPtypeSubCategory.Checked = true;
						break;
					}
				}
				if (Operators.CompareString(left, "Vendor", TextCompare: false) == 0)
				{
					chkShopifyVendor.Checked = true;
				}
				if (Operators.CompareString(left, "Tags", TextCompare: false) == 0)
				{
					chkShopifyTags.Checked = true;
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						List<string> source = text.Split(',').ToList();
						source = source.Where([SpecialName] (string x) => Operators.CompareString(x, "", TextCompare: false) != 0).ToList();
						foreach (string item in source)
						{
							switch (item)
							{
							case "LineItems":
								chkTagsDepartments.Checked = true;
								break;
							case "Attr1":
								chkTagsAttr1.Checked = true;
								break;
							case "Attr2":
								chkTagsAttr2.Checked = true;
								break;
							case "Attr3":
								chkTagsAttr3.Checked = true;
								break;
							case "Attr4":
								chkTagsAttr4.Checked = true;
								break;
							case "Attr5":
								chkTagsAttr5.Checked = true;
								break;
							case "AcquireType":
								chkTagsAcquireType.Checked = true;
								break;
							case "PurchaseType":
								chkTagsPurchaseType.Checked = true;
								break;
							case "Manufacturing":
								chkTagsManufacturing.Checked = true;
								break;
							case "Season":
								chkTagsSeason.Checked = true;
								break;
							case "Category":
								chkTagsCategory.Checked = true;
								break;
							case "SubCategory":
								chkTagsSubCategory.Checked = true;
								break;
							}
						}
					}
				}
				if (Operators.CompareString(left, "RestrictPriceSync", TextCompare: false) == 0)
				{
					chkRestrictPriceSync.Checked = true;
				}
				if (Operators.CompareString(left, "TimeDiffForOrderSync", TextCompare: false) == 0)
				{
					NUDTimeDiffForOrderSync.Value = Conversions.ToDecimal(Interaction.IIf(Operators.CompareString(text, "", TextCompare: false) != 0, text, 0));
				}
			}
		}
		SavedAttributeMapping = FillAttributeMappingModel();
	}

	private void btnAttrUpdate_Click(object sender, EventArgs e)
	{
		List<OnlineProductAttributeMapping> list = FillAttributeMappingModel();
		OnlineProductAttributeMapping onlineProductAttributeMapping = new OnlineProductAttributeMapping();
		if (list.Count > 0)
		{
			bool expression = true;
			string text = "delete from tblOnlineProductAttributeMapping insert into tblOnlineProductAttributeMapping (OnlineStoreAttribute,CandelaAttribute,EnteredDateTime) values";
			foreach (OnlineProductAttributeMapping item in list)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.AddObject(text, Interaction.IIf(expression, " ('", " ,('")), item.OnlineStoreAttribute), "','"), item.CandelaAttribute), "','"), DateTime.Now), "') "));
				expression = false;
			}
			productDal.SaveAttributeMapping(text);
			ModUtlGlobalFunctions.ShowInformationMessage("Mapping has been saved. Products will be synced at online store with latest attribute mapping shortly. It may take time depending on the number of online products.");
		}
		else
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Kindly Map at least one attribute.");
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TabControl1.SelectedTab.Name, "SetupTab", TextCompare: false) == 0)
			{
				if (GroupBoxForMultiShop.Visible && ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
				{
					ObjDal.UpdateRCMSKey("SelectedShopIdsForEconnect", lstShopInfo.SelectedIDs);
					ModUtlGlobalFunctions.ShowInformationMessage("Record has been updated successfully.");
				}
				return;
			}
			if (Operators.CompareString(TabControl1.SelectedTab.Name, "ConfigurationTab", TextCompare: false) == 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				object byKey = ObjDal.GetByKey("SyncStock");
				if (!Convert.ToBoolean(RuntimeHelpers.GetObjectValue(byKey)) & Convert.ToBoolean(chkSyncStock.Checked))
				{
					btnResyncStock.Enabled = false;
					string configValue = DateTime.Now.ToString();
					ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", "");
					HttpClient httpClient = new HttpClient();
					httpClient.Timeout = TimeSpan.FromMinutes(15.0);
					try
					{
						httpClient.GetAsync(BaseURL + "/api/Shopify/SyncOnlineProductsInventory");
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowInformationMessage("Service is not responding at this URL.");
						ProjectData.ClearProjectError();
					}
					ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", configValue);
					btnResyncStock.Enabled = true;
				}
				if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(byKey)) & !chkSyncStock.Checked)
				{
					btnResyncStock.Enabled = false;
				}
				ObjDal.UpdateRCMSKey("SyncStock", Conversions.ToString(Interaction.IIf(chkSyncStock.Checked, true, false)));
				ModUtlGlobalFunctions.ShowInformationMessage("Record has been updated successfully.");
			}
			if (Operators.CompareString(TabControl1.SelectedTab.Name, "AttributeTab", TextCompare: false) != 0 || ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to update?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			List<OnlineProductAttributeMapping> list = FillAttributeMappingModel();
			OnlineProductAttributeMapping onlineProductAttributeMapping = new OnlineProductAttributeMapping();
			string text = string.Empty;
			if (list.Count > 0)
			{
				foreach (OnlineProductAttributeMapping item in list)
				{
					onlineProductAttributeMapping = item;
					object instance = SavedAttributeMapping.FindAll([SpecialName] (OnlineProductAttributeMapping AttributeMapping) => (Operators.CompareString(AttributeMapping.OnlineStoreAttribute, onlineProductAttributeMapping.OnlineStoreAttribute, TextCompare: false) == 0 && Operators.CompareString(AttributeMapping.CandelaAttribute, onlineProductAttributeMapping.CandelaAttribute, TextCompare: false) == 0) ? true : false);
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "Count", new object[0], null, null, null), 0, TextCompare: false))
					{
						text = text + " delete from tblOnlineProductAttributeMapping where OnlineStoreAttribute = '" + onlineProductAttributeMapping.OnlineStoreAttribute + "' ";
						text = text + " insert into tblOnlineProductAttributeMapping (OnlineStoreAttribute,CandelaAttribute,EnteredDateTime) values('" + onlineProductAttributeMapping.OnlineStoreAttribute + "','" + onlineProductAttributeMapping.CandelaAttribute + "','" + Conversions.ToString(DateTime.Now) + "') ";
					}
					SavedAttributeMapping.RemoveAll([SpecialName] (OnlineProductAttributeMapping AttributeMapping) => Operators.CompareString(AttributeMapping.OnlineStoreAttribute, onlineProductAttributeMapping.OnlineStoreAttribute, TextCompare: false) == 0);
				}
			}
			if (SavedAttributeMapping.Count > 0)
			{
				foreach (OnlineProductAttributeMapping item2 in SavedAttributeMapping)
				{
					onlineProductAttributeMapping = item2;
					text = text + " delete from tblOnlineProductAttributeMapping where OnlineStoreAttribute = '" + onlineProductAttributeMapping.OnlineStoreAttribute + "' ";
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Nothing to update.");
			}
			else
			{
				productDal.SaveAttributeMapping(text);
				ModUtlGlobalFunctions.ShowInformationMessage("Mapping has been saved. Products will be synced at online store with latest attribute mapping shortly. It may take time depending on the number of online products.");
			}
			RenderAttributes();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnResyncStock_Click(object sender, EventArgs e)
	{
		try
		{
			btnResyncStock.Enabled = false;
			grdAllRecords.DataSource = null;
			ModUtlGlobalFunctions.ShowProgressBar("Syncing Stock of mismatched items...");
			string configValue = DateTime.Now.ToString();
			ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", "");
			HttpClient httpClient = new HttpClient();
			httpClient.Timeout = TimeSpan.FromMinutes(15.0);
			try
			{
				Task<HttpResponseMessage> async = httpClient.GetAsync(BaseURL + "/api/Shopify/SyncOnlineProductsInventory");
				HttpResponseMessage result = async.Result;
				if (result.IsSuccessStatusCode)
				{
					Task<string> task = result.Content.ReadAsStringAsync();
					object result2 = task.Result;
					responseInventoryClass responseInventoryClass2 = JsonConvert.DeserializeObject<responseInventoryClass>(Conversions.ToString(result2));
					List<ProductsListInventory> items = responseInventoryClass2.items;
					if (items != null)
					{
						if (items.Count > 0)
						{
							ModUtlGlobalFunctions.EndProgressBar();
							ModUtlGlobalFunctions.ShowInformationMessage("Inventory syncing for " + Conversions.ToString(responseInventoryClass2.items.Count) + " products completed successfully.");
							DataTable dataTable = new DataTable();
							dataTable.Columns.Add("Product Code", typeof(string));
							dataTable.Columns.Add("Product Name", typeof(string));
							foreach (ProductsListInventory item in items)
							{
								if (dataTable.Rows.Count > 0)
								{
									DataRow[] source = dataTable.Select("[Product Code]='" + item.Product_code.ToString() + "'");
									if (source.Count() > 0)
									{
										continue;
									}
								}
								DataRow dataRow = dataTable.NewRow();
								dataRow[0] = item.Product_code.ToString();
								dataRow[1] = item.item_name.ToString();
								dataTable.Rows.Add(dataRow);
							}
							dataTable.AcceptChanges();
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage("No mismatched stock of products found.");
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No mismatched stock of products found.");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowInformationMessage("Service is not responding at this URL.");
				ProjectData.ClearProjectError();
			}
			ObjDal.UpdateRCMSKey("ShopifyLastSyncTime", configValue);
			btnResyncStock.Enabled = true;
			ModUtlGlobalFunctions.EndProgressBar();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdWebItem.RootTable.Columns[2].FormatString = "";
		grdWebItem.RootTable.Columns[3].FormatString = "";
		grdWebItem.RootTable.Columns[4].FormatString = "";
		grdWebItem.AllowEdit = InheritableBoolean.False;
	}

	private void btnGenerateGrid_Click(object sender, EventArgs e)
	{
		string strSql = "select item_name as ProductName, case when tblDefLineItems.IsAssortmentEnabled=1 then tbldefproducts.Product_code+'-'+tbldefsizes.field_code+'-'+tbldefcombinitions.field_code  else tbldefproducts.Product_code end as ProductCode ,tblProductItem.OnlineProductId,OnlineVariantId,ShopifyInventoryItemId from tblProductItem  inner join tbldefproducts on tbldefproducts.product_id=tblProductItem.Product_ID  inner JOIN tbldefcombinitions on tblProductItem.Combinition_id=tbldefcombinitions.combinition_id inner join tbldefsizes on tblProductItem.Size_ID= tbldefsizes.size_id inner join tblDefLineItems on tbldefproducts.line_item_id=tblDefLineItems.line_item_id  WHERE isnull(iswebitem,0)=1 ";
		DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
		grdWebItem.DataSource = dataTable;
		grdWebItem.RetrieveStructure();
		ApplyGridSettings();
	}

	private void TabControl1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TabControl1.SelectedTab.Name, "SetupTab", TextCompare: false) == 0)
		{
			if (GroupBoxForMultiShop.Visible & (mobjControlList["btnUpdate"] != null))
			{
				btnUpdate.Enabled = true;
			}
			else
			{
				btnUpdate.Enabled = false;
			}
		}
		else if (mobjControlList["btnUpdate"] == null)
		{
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
		}
	}
}
