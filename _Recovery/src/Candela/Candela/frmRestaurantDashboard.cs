using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRestaurantDashboard : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("WelcomeToRestaurant")]
	private Label _WelcomeToRestaurant;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("C11PictureBox")]
	private PictureBox _C11PictureBox;

	[AccessedThroughProperty("RestaurantSalesReportPictureBox")]
	private PictureBox _RestaurantSalesReportPictureBox;

	[AccessedThroughProperty("SaleAndReturnPictureBox")]
	private PictureBox _SaleAndReturnPictureBox;

	[AccessedThroughProperty("lblrptShopSalesReport")]
	private LinkLabel _lblrptShopSalesReport;

	[AccessedThroughProperty("lblfrmSaleAndReturn")]
	private LinkLabel _lblfrmSaleAndReturn;

	[AccessedThroughProperty("lblfrmRestaurantSalesReport")]
	private LinkLabel _lblfrmRestaurantSalesReport;

	[AccessedThroughProperty("ShopUserPanel")]
	private Panel _ShopUserPanel;

	[AccessedThroughProperty("KitchenConPictureBox")]
	private PictureBox _KitchenConPictureBox;

	[AccessedThroughProperty("lblKitchenConfig")]
	private LinkLabel _lblKitchenConfig;

	[AccessedThroughProperty("MenuItemsPictureBox")]
	private PictureBox _MenuItemsPictureBox;

	[AccessedThroughProperty("lblMenuItems")]
	private LinkLabel _lblMenuItems;

	[AccessedThroughProperty("POSPictureBox")]
	private PictureBox _POSPictureBox;

	[AccessedThroughProperty("KitchenPictureBox")]
	private PictureBox _KitchenPictureBox;

	[AccessedThroughProperty("BlockItemPictureBox")]
	private PictureBox _BlockItemPictureBox;

	[AccessedThroughProperty("DailyPictureBox")]
	private PictureBox _DailyPictureBox;

	[AccessedThroughProperty("HallsPictureBox")]
	private PictureBox _HallsPictureBox;

	[AccessedThroughProperty("lblfrmShopDailyPOSClosing")]
	private LinkLabel _lblfrmShopDailyPOSClosing;

	[AccessedThroughProperty("lblKitchenConfigutaion")]
	private LinkLabel _lblKitchenConfigutaion;

	[AccessedThroughProperty("lblfrmPOSCashManagement")]
	private LinkLabel _lblfrmPOSCashManagement;

	[AccessedThroughProperty("lblfrmBlockItemsForSale")]
	private LinkLabel _lblfrmBlockItemsForSale;

	[AccessedThroughProperty("lblHalls")]
	private LinkLabel _lblHalls;

	[AccessedThroughProperty("AdministrativePanel")]
	private Panel _AdministrativePanel;

	[AccessedThroughProperty("KitchenConfigPictureBox")]
	private PictureBox _KitchenConfigPictureBox;

	[AccessedThroughProperty("lblKitchenConfiguration")]
	private LinkLabel _lblKitchenConfiguration;

	[AccessedThroughProperty("BookOrderPictureBox")]
	private PictureBox _BookOrderPictureBox;

	[AccessedThroughProperty("lblBookOrder")]
	private LinkLabel _lblBookOrder;

	[AccessedThroughProperty("DevicesPictureBox")]
	private PictureBox _DevicesPictureBox;

	[AccessedThroughProperty("ReceiptPageSetupPictureBox")]
	private PictureBox _ReceiptPageSetupPictureBox;

	[AccessedThroughProperty("DeliveryManPictureBox")]
	private PictureBox _DeliveryManPictureBox;

	[AccessedThroughProperty("WaitersPictureBox")]
	private PictureBox _WaitersPictureBox;

	[AccessedThroughProperty("KitchenConfigurationPictureBox")]
	private PictureBox _KitchenConfigurationPictureBox;

	[AccessedThroughProperty("MenuItemPictureBox")]
	private PictureBox _MenuItemPictureBox;

	[AccessedThroughProperty("ItemModifierPictureBox")]
	private PictureBox _ItemModifierPictureBox;

	[AccessedThroughProperty("lblfrmDefShop")]
	private LinkLabel _lblfrmDefShop;

	[AccessedThroughProperty("lblfrmTouchProduct")]
	private LinkLabel _lblfrmTouchProduct;

	[AccessedThroughProperty("ItemsPictureBox")]
	private PictureBox _ItemsPictureBox;

	[AccessedThroughProperty("lblfrmDefDeliveryMan")]
	private LinkLabel _lblfrmDefDeliveryMan;

	[AccessedThroughProperty("lblfrmDefItemModifiers")]
	private LinkLabel _lblfrmDefItemModifiers;

	[AccessedThroughProperty("lblfrmShopDeviceConfig")]
	private LinkLabel _lblfrmShopDeviceConfig;

	[AccessedThroughProperty("lblfrmDefProduct")]
	private LinkLabel _lblfrmDefProduct;

	[AccessedThroughProperty("lblfrmIvoicePageSettings")]
	private LinkLabel _lblfrmIvoicePageSettings;

	[AccessedThroughProperty("lblfrmRestaurantConfig")]
	private LinkLabel _lblfrmRestaurantConfig;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("RestaurnatOrderTrackingPictureBox")]
	private PictureBox _RestaurnatOrderTrackingPictureBox;

	[AccessedThroughProperty("lblRestaurantTracking")]
	private LinkLabel _lblRestaurantTracking;

	[AccessedThroughProperty("lblKitchenDisplay")]
	private LinkLabel _lblKitchenDisplay;

	[AccessedThroughProperty("KitchenDisplayPictureBox")]
	private PictureBox _KitchenDisplayPictureBox;

	[AccessedThroughProperty("lblMenuDesigner")]
	private LinkLabel _lblMenuDesigner;

	[AccessedThroughProperty("MenuDesignerPictureBox")]
	private PictureBox _MenuDesignerPictureBox;

	[AccessedThroughProperty("PictureBoxMenuDesignerShop")]
	private PictureBox _PictureBoxMenuDesignerShop;

	[AccessedThroughProperty("lblMenuDesignerShop")]
	private LinkLabel _lblMenuDesignerShop;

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

	internal virtual Label WelcomeToRestaurant
	{
		[DebuggerNonUserCode]
		get
		{
			return _WelcomeToRestaurant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_WelcomeToRestaurant = value;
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

	internal virtual PictureBox C11PictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _C11PictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_C11PictureBox = value;
		}
	}

	internal virtual PictureBox RestaurantSalesReportPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _RestaurantSalesReportPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RestaurantSalesReportPictureBox = value;
		}
	}

	internal virtual PictureBox SaleAndReturnPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaleAndReturnPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SaleAndReturnPictureBox = value;
		}
	}

	internal virtual LinkLabel lblrptShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblrptShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblrptShopSalesReport != null)
			{
				_lblrptShopSalesReport.PreviewKeyDown -= value2;
				_lblrptShopSalesReport.Click -= value3;
			}
			_lblrptShopSalesReport = value;
			if (_lblrptShopSalesReport != null)
			{
				_lblrptShopSalesReport.PreviewKeyDown += value2;
				_lblrptShopSalesReport.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmSaleAndReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmSaleAndReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmSaleAndReturn != null)
			{
				_lblfrmSaleAndReturn.PreviewKeyDown -= value2;
				_lblfrmSaleAndReturn.Click -= value3;
			}
			_lblfrmSaleAndReturn = value;
			if (_lblfrmSaleAndReturn != null)
			{
				_lblfrmSaleAndReturn.PreviewKeyDown += value2;
				_lblfrmSaleAndReturn.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmRestaurantSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmRestaurantSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmRestaurantSalesReport != null)
			{
				_lblfrmRestaurantSalesReport.PreviewKeyDown -= value2;
				_lblfrmRestaurantSalesReport.Click -= value3;
			}
			_lblfrmRestaurantSalesReport = value;
			if (_lblfrmRestaurantSalesReport != null)
			{
				_lblfrmRestaurantSalesReport.PreviewKeyDown += value2;
				_lblfrmRestaurantSalesReport.Click += value3;
			}
		}
	}

	internal virtual Panel ShopUserPanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShopUserPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ShopUserPanel = value;
		}
	}

	internal virtual PictureBox KitchenConPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenConPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenConPictureBox = value;
		}
	}

	internal virtual LinkLabel lblKitchenConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblKitchenConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblKitchenConfig != null)
			{
				_lblKitchenConfig.PreviewKeyDown -= value2;
				_lblKitchenConfig.Click -= value3;
			}
			_lblKitchenConfig = value;
			if (_lblKitchenConfig != null)
			{
				_lblKitchenConfig.PreviewKeyDown += value2;
				_lblKitchenConfig.Click += value3;
			}
		}
	}

	internal virtual PictureBox MenuItemsPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _MenuItemsPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MenuItemsPictureBox = value;
		}
	}

	internal virtual LinkLabel lblMenuItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMenuItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblMenuItems != null)
			{
				_lblMenuItems.PreviewKeyDown -= value2;
				_lblMenuItems.Click -= value3;
			}
			_lblMenuItems = value;
			if (_lblMenuItems != null)
			{
				_lblMenuItems.PreviewKeyDown += value2;
				_lblMenuItems.Click += value3;
			}
		}
	}

	internal virtual PictureBox POSPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _POSPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_POSPictureBox = value;
		}
	}

	internal virtual PictureBox KitchenPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenPictureBox = value;
		}
	}

	internal virtual PictureBox BlockItemPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _BlockItemPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BlockItemPictureBox = value;
		}
	}

	internal virtual PictureBox DailyPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _DailyPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DailyPictureBox = value;
		}
	}

	internal virtual PictureBox HallsPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _HallsPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HallsPictureBox = value;
		}
	}

	internal virtual LinkLabel lblfrmShopDailyPOSClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmShopDailyPOSClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmShopDailyPOSClosing != null)
			{
				_lblfrmShopDailyPOSClosing.PreviewKeyDown -= value2;
				_lblfrmShopDailyPOSClosing.Click -= value3;
			}
			_lblfrmShopDailyPOSClosing = value;
			if (_lblfrmShopDailyPOSClosing != null)
			{
				_lblfrmShopDailyPOSClosing.PreviewKeyDown += value2;
				_lblfrmShopDailyPOSClosing.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblKitchenConfigutaion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblKitchenConfigutaion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblKitchenConfigutaion != null)
			{
				_lblKitchenConfigutaion.PreviewKeyDown -= value2;
				_lblKitchenConfigutaion.Click -= value3;
			}
			_lblKitchenConfigutaion = value;
			if (_lblKitchenConfigutaion != null)
			{
				_lblKitchenConfigutaion.PreviewKeyDown += value2;
				_lblKitchenConfigutaion.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmPOSCashManagement
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmPOSCashManagement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmPOSCashManagement != null)
			{
				_lblfrmPOSCashManagement.PreviewKeyDown -= value2;
				_lblfrmPOSCashManagement.Click -= value3;
			}
			_lblfrmPOSCashManagement = value;
			if (_lblfrmPOSCashManagement != null)
			{
				_lblfrmPOSCashManagement.PreviewKeyDown += value2;
				_lblfrmPOSCashManagement.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmBlockItemsForSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmBlockItemsForSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmBlockItemsForSale != null)
			{
				_lblfrmBlockItemsForSale.PreviewKeyDown -= value2;
				_lblfrmBlockItemsForSale.Click -= value3;
			}
			_lblfrmBlockItemsForSale = value;
			if (_lblfrmBlockItemsForSale != null)
			{
				_lblfrmBlockItemsForSale.PreviewKeyDown += value2;
				_lblfrmBlockItemsForSale.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblHalls
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHalls;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblHalls != null)
			{
				_lblHalls.PreviewKeyDown -= value2;
				_lblHalls.Click -= value3;
			}
			_lblHalls = value;
			if (_lblHalls != null)
			{
				_lblHalls.PreviewKeyDown += value2;
				_lblHalls.Click += value3;
			}
		}
	}

	internal virtual Panel AdministrativePanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _AdministrativePanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_AdministrativePanel = value;
		}
	}

	internal virtual PictureBox KitchenConfigPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenConfigPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenConfigPictureBox = value;
		}
	}

	internal virtual LinkLabel lblKitchenConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblKitchenConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblKitchenConfiguration != null)
			{
				_lblKitchenConfiguration.PreviewKeyDown -= value2;
				_lblKitchenConfiguration.Click -= value3;
			}
			_lblKitchenConfiguration = value;
			if (_lblKitchenConfiguration != null)
			{
				_lblKitchenConfiguration.PreviewKeyDown += value2;
				_lblKitchenConfiguration.Click += value3;
			}
		}
	}

	internal virtual PictureBox BookOrderPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _BookOrderPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BookOrderPictureBox = value;
		}
	}

	internal virtual LinkLabel lblBookOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBookOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblBookOrder != null)
			{
				_lblBookOrder.PreviewKeyDown -= value2;
				_lblBookOrder.Click -= value3;
			}
			_lblBookOrder = value;
			if (_lblBookOrder != null)
			{
				_lblBookOrder.PreviewKeyDown += value2;
				_lblBookOrder.Click += value3;
			}
		}
	}

	internal virtual PictureBox DevicesPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _DevicesPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DevicesPictureBox = value;
		}
	}

	internal virtual PictureBox ReceiptPageSetupPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReceiptPageSetupPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ReceiptPageSetupPictureBox = value;
		}
	}

	internal virtual PictureBox DeliveryManPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeliveryManPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DeliveryManPictureBox = value;
		}
	}

	internal virtual PictureBox WaitersPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _WaitersPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_WaitersPictureBox = value;
		}
	}

	internal virtual PictureBox KitchenConfigurationPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenConfigurationPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenConfigurationPictureBox = value;
		}
	}

	internal virtual PictureBox MenuItemPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _MenuItemPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MenuItemPictureBox = value;
		}
	}

	internal virtual PictureBox ItemModifierPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ItemModifierPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ItemModifierPictureBox = value;
		}
	}

	internal virtual LinkLabel lblfrmDefShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmDefShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmDefShop != null)
			{
				_lblfrmDefShop.PreviewKeyDown -= value2;
				_lblfrmDefShop.Click -= value3;
			}
			_lblfrmDefShop = value;
			if (_lblfrmDefShop != null)
			{
				_lblfrmDefShop.PreviewKeyDown += value2;
				_lblfrmDefShop.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmTouchProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmTouchProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmTouchProduct != null)
			{
				_lblfrmTouchProduct.PreviewKeyDown -= value2;
				_lblfrmTouchProduct.Click -= value3;
			}
			_lblfrmTouchProduct = value;
			if (_lblfrmTouchProduct != null)
			{
				_lblfrmTouchProduct.PreviewKeyDown += value2;
				_lblfrmTouchProduct.Click += value3;
			}
		}
	}

	internal virtual PictureBox ItemsPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ItemsPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ItemsPictureBox = value;
		}
	}

	internal virtual LinkLabel lblfrmDefDeliveryMan
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmDefDeliveryMan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmDefDeliveryMan != null)
			{
				_lblfrmDefDeliveryMan.PreviewKeyDown -= value2;
				_lblfrmDefDeliveryMan.Click -= value3;
			}
			_lblfrmDefDeliveryMan = value;
			if (_lblfrmDefDeliveryMan != null)
			{
				_lblfrmDefDeliveryMan.PreviewKeyDown += value2;
				_lblfrmDefDeliveryMan.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmDefItemModifiers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmDefItemModifiers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmDefItemModifiers != null)
			{
				_lblfrmDefItemModifiers.PreviewKeyDown -= value2;
				_lblfrmDefItemModifiers.Click -= value3;
			}
			_lblfrmDefItemModifiers = value;
			if (_lblfrmDefItemModifiers != null)
			{
				_lblfrmDefItemModifiers.PreviewKeyDown += value2;
				_lblfrmDefItemModifiers.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmShopDeviceConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmShopDeviceConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmShopDeviceConfig != null)
			{
				_lblfrmShopDeviceConfig.PreviewKeyDown -= value2;
				_lblfrmShopDeviceConfig.Click -= value3;
			}
			_lblfrmShopDeviceConfig = value;
			if (_lblfrmShopDeviceConfig != null)
			{
				_lblfrmShopDeviceConfig.PreviewKeyDown += value2;
				_lblfrmShopDeviceConfig.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmDefProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmDefProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmDefProduct != null)
			{
				_lblfrmDefProduct.PreviewKeyDown -= value2;
				_lblfrmDefProduct.Click -= value3;
			}
			_lblfrmDefProduct = value;
			if (_lblfrmDefProduct != null)
			{
				_lblfrmDefProduct.PreviewKeyDown += value2;
				_lblfrmDefProduct.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmIvoicePageSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmIvoicePageSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmIvoicePageSettings != null)
			{
				_lblfrmIvoicePageSettings.PreviewKeyDown -= value2;
				_lblfrmIvoicePageSettings.Click -= value3;
			}
			_lblfrmIvoicePageSettings = value;
			if (_lblfrmIvoicePageSettings != null)
			{
				_lblfrmIvoicePageSettings.PreviewKeyDown += value2;
				_lblfrmIvoicePageSettings.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblfrmRestaurantConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblfrmRestaurantConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblfrmRestaurantConfig != null)
			{
				_lblfrmRestaurantConfig.PreviewKeyDown -= value2;
				_lblfrmRestaurantConfig.Click -= value3;
			}
			_lblfrmRestaurantConfig = value;
			if (_lblfrmRestaurantConfig != null)
			{
				_lblfrmRestaurantConfig.PreviewKeyDown += value2;
				_lblfrmRestaurantConfig.Click += value3;
			}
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
			_TabControl1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual PictureBox RestaurnatOrderTrackingPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _RestaurnatOrderTrackingPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RestaurnatOrderTrackingPictureBox = value;
		}
	}

	internal virtual LinkLabel lblRestaurantTracking
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRestaurantTracking;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblRestaurantTracking != null)
			{
				_lblRestaurantTracking.PreviewKeyDown -= value2;
				_lblRestaurantTracking.Click -= value3;
			}
			_lblRestaurantTracking = value;
			if (_lblRestaurantTracking != null)
			{
				_lblRestaurantTracking.PreviewKeyDown += value2;
				_lblRestaurantTracking.Click += value3;
			}
		}
	}

	internal virtual LinkLabel lblKitchenDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblKitchenDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblKitchenDisplay != null)
			{
				_lblKitchenDisplay.PreviewKeyDown -= value2;
				_lblKitchenDisplay.Click -= value3;
			}
			_lblKitchenDisplay = value;
			if (_lblKitchenDisplay != null)
			{
				_lblKitchenDisplay.PreviewKeyDown += value2;
				_lblKitchenDisplay.Click += value3;
			}
		}
	}

	internal virtual PictureBox KitchenDisplayPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenDisplayPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenDisplayPictureBox = value;
		}
	}

	internal virtual LinkLabel lblMenuDesigner
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMenuDesigner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblMenuDesigner != null)
			{
				_lblMenuDesigner.PreviewKeyDown -= value2;
				_lblMenuDesigner.Click -= value3;
			}
			_lblMenuDesigner = value;
			if (_lblMenuDesigner != null)
			{
				_lblMenuDesigner.PreviewKeyDown += value2;
				_lblMenuDesigner.Click += value3;
			}
		}
	}

	internal virtual PictureBox MenuDesignerPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _MenuDesignerPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MenuDesignerPictureBox = value;
		}
	}

	internal virtual PictureBox PictureBoxMenuDesignerShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBoxMenuDesignerShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBoxMenuDesignerShop = value;
		}
	}

	internal virtual LinkLabel lblMenuDesignerShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMenuDesignerShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = OpenFormKeyDown;
			EventHandler value3 = OpenForm;
			if (_lblMenuDesignerShop != null)
			{
				_lblMenuDesignerShop.PreviewKeyDown -= value2;
				_lblMenuDesignerShop.Click -= value3;
			}
			_lblMenuDesignerShop = value;
			if (_lblMenuDesignerShop != null)
			{
				_lblMenuDesignerShop.PreviewKeyDown += value2;
				_lblMenuDesignerShop.Click += value3;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmRestaurantDashboard()
	{
		base.Load += frmRestaurantDashboard_Load;
		base.KeyDown += frmRestaurantDashboard_KeyDown;
		__ENCAddToList(this);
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.WelcomeToRestaurant = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.C11PictureBox = new System.Windows.Forms.PictureBox();
		this.RestaurantSalesReportPictureBox = new System.Windows.Forms.PictureBox();
		this.SaleAndReturnPictureBox = new System.Windows.Forms.PictureBox();
		this.lblrptShopSalesReport = new System.Windows.Forms.LinkLabel();
		this.lblfrmSaleAndReturn = new System.Windows.Forms.LinkLabel();
		this.lblfrmRestaurantSalesReport = new System.Windows.Forms.LinkLabel();
		this.ShopUserPanel = new System.Windows.Forms.Panel();
		this.PictureBoxMenuDesignerShop = new System.Windows.Forms.PictureBox();
		this.lblMenuDesignerShop = new System.Windows.Forms.LinkLabel();
		this.RestaurnatOrderTrackingPictureBox = new System.Windows.Forms.PictureBox();
		this.lblRestaurantTracking = new System.Windows.Forms.LinkLabel();
		this.KitchenConPictureBox = new System.Windows.Forms.PictureBox();
		this.lblKitchenConfig = new System.Windows.Forms.LinkLabel();
		this.MenuItemsPictureBox = new System.Windows.Forms.PictureBox();
		this.lblMenuItems = new System.Windows.Forms.LinkLabel();
		this.POSPictureBox = new System.Windows.Forms.PictureBox();
		this.KitchenPictureBox = new System.Windows.Forms.PictureBox();
		this.BlockItemPictureBox = new System.Windows.Forms.PictureBox();
		this.DailyPictureBox = new System.Windows.Forms.PictureBox();
		this.HallsPictureBox = new System.Windows.Forms.PictureBox();
		this.lblfrmShopDailyPOSClosing = new System.Windows.Forms.LinkLabel();
		this.lblKitchenConfigutaion = new System.Windows.Forms.LinkLabel();
		this.lblfrmPOSCashManagement = new System.Windows.Forms.LinkLabel();
		this.lblfrmBlockItemsForSale = new System.Windows.Forms.LinkLabel();
		this.lblHalls = new System.Windows.Forms.LinkLabel();
		this.AdministrativePanel = new System.Windows.Forms.Panel();
		this.lblMenuDesigner = new System.Windows.Forms.LinkLabel();
		this.MenuDesignerPictureBox = new System.Windows.Forms.PictureBox();
		this.lblKitchenDisplay = new System.Windows.Forms.LinkLabel();
		this.KitchenDisplayPictureBox = new System.Windows.Forms.PictureBox();
		this.KitchenConfigPictureBox = new System.Windows.Forms.PictureBox();
		this.lblKitchenConfiguration = new System.Windows.Forms.LinkLabel();
		this.BookOrderPictureBox = new System.Windows.Forms.PictureBox();
		this.lblBookOrder = new System.Windows.Forms.LinkLabel();
		this.DevicesPictureBox = new System.Windows.Forms.PictureBox();
		this.ReceiptPageSetupPictureBox = new System.Windows.Forms.PictureBox();
		this.DeliveryManPictureBox = new System.Windows.Forms.PictureBox();
		this.WaitersPictureBox = new System.Windows.Forms.PictureBox();
		this.KitchenConfigurationPictureBox = new System.Windows.Forms.PictureBox();
		this.MenuItemPictureBox = new System.Windows.Forms.PictureBox();
		this.ItemModifierPictureBox = new System.Windows.Forms.PictureBox();
		this.lblfrmDefShop = new System.Windows.Forms.LinkLabel();
		this.lblfrmTouchProduct = new System.Windows.Forms.LinkLabel();
		this.ItemsPictureBox = new System.Windows.Forms.PictureBox();
		this.lblfrmDefDeliveryMan = new System.Windows.Forms.LinkLabel();
		this.lblfrmDefItemModifiers = new System.Windows.Forms.LinkLabel();
		this.lblfrmShopDeviceConfig = new System.Windows.Forms.LinkLabel();
		this.lblfrmDefProduct = new System.Windows.Forms.LinkLabel();
		this.lblfrmIvoicePageSettings = new System.Windows.Forms.LinkLabel();
		this.lblfrmRestaurantConfig = new System.Windows.Forms.LinkLabel();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.C11PictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RestaurantSalesReportPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SaleAndReturnPictureBox).BeginInit();
		this.ShopUserPanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxMenuDesignerShop).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.RestaurnatOrderTrackingPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.MenuItemsPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.POSPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BlockItemPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DailyPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.HallsPictureBox).BeginInit();
		this.AdministrativePanel.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.MenuDesignerPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenDisplayPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConfigPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BookOrderPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DevicesPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ReceiptPageSetupPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DeliveryManPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.WaitersPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConfigurationPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.MenuItemPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemModifierPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemsPictureBox).BeginInit();
		this.TabControl1.SuspendLayout();
		this.SuspendLayout();
		this.WelcomeToRestaurant.AutoSize = true;
		this.WelcomeToRestaurant.BackColor = System.Drawing.Color.Transparent;
		this.WelcomeToRestaurant.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label welcomeToRestaurant = this.WelcomeToRestaurant;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		welcomeToRestaurant.Location = location;
		this.WelcomeToRestaurant.Name = "WelcomeToRestaurant";
		System.Windows.Forms.Label welcomeToRestaurant2 = this.WelcomeToRestaurant;
		System.Drawing.Size size = new System.Drawing.Size(295, 20);
		welcomeToRestaurant2.Size = size;
		this.WelcomeToRestaurant.TabIndex = 20;
		this.WelcomeToRestaurant.Text = "Welcome To Restaurant Dashboard";
		this.TabPage1.BackColor = System.Drawing.Color.Transparent;
		this.TabPage1.Controls.Add(this.Panel2);
		this.TabPage1.Controls.Add(this.Panel1);
		this.TabPage1.Controls.Add(this.ShopUserPanel);
		this.TabPage1.Controls.Add(this.AdministrativePanel);
		this.TabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TabPage1.ForeColor = System.Drawing.SystemColors.HotTrack;
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1019, 717);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Restaurant Dashboard";
		this.Panel2.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(-3, 631);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel2;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel3 = this.Panel2;
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel2.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 1);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.C11PictureBox);
		this.Panel1.Controls.Add(this.RestaurantSalesReportPictureBox);
		this.Panel1.Controls.Add(this.SaleAndReturnPictureBox);
		this.Panel1.Controls.Add(this.lblrptShopSalesReport);
		this.Panel1.Controls.Add(this.lblfrmSaleAndReturn);
		this.Panel1.Controls.Add(this.lblfrmRestaurantSalesReport);
		System.Windows.Forms.Panel panel4 = this.Panel1;
		location = new System.Drawing.Point(10, 7);
		panel4.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1003, 39);
		panel5.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.PictureBox c11PictureBox = this.C11PictureBox;
		location = new System.Drawing.Point(687, 4);
		c11PictureBox.Location = location;
		this.C11PictureBox.Name = "C11PictureBox";
		System.Windows.Forms.PictureBox c11PictureBox2 = this.C11PictureBox;
		size = new System.Drawing.Size(28, 28);
		c11PictureBox2.Size = size;
		this.C11PictureBox.TabIndex = 45;
		this.C11PictureBox.TabStop = false;
		System.Windows.Forms.PictureBox restaurantSalesReportPictureBox = this.RestaurantSalesReportPictureBox;
		location = new System.Drawing.Point(319, 4);
		restaurantSalesReportPictureBox.Location = location;
		this.RestaurantSalesReportPictureBox.Name = "RestaurantSalesReportPictureBox";
		System.Windows.Forms.PictureBox restaurantSalesReportPictureBox2 = this.RestaurantSalesReportPictureBox;
		size = new System.Drawing.Size(28, 28);
		restaurantSalesReportPictureBox2.Size = size;
		this.RestaurantSalesReportPictureBox.TabIndex = 44;
		this.RestaurantSalesReportPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox saleAndReturnPictureBox = this.SaleAndReturnPictureBox;
		location = new System.Drawing.Point(4, 4);
		saleAndReturnPictureBox.Location = location;
		this.SaleAndReturnPictureBox.Name = "SaleAndReturnPictureBox";
		System.Windows.Forms.PictureBox saleAndReturnPictureBox2 = this.SaleAndReturnPictureBox;
		size = new System.Drawing.Size(28, 28);
		saleAndReturnPictureBox2.Size = size;
		this.SaleAndReturnPictureBox.TabIndex = 42;
		this.SaleAndReturnPictureBox.TabStop = false;
		this.lblrptShopSalesReport.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lblrptShopSalesReport;
		location = new System.Drawing.Point(721, 7);
		linkLabel.Location = location;
		this.lblrptShopSalesReport.Name = "lblrptShopSalesReport";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblrptShopSalesReport;
		size = new System.Drawing.Size(165, 17);
		linkLabel2.Size = size;
		this.lblrptShopSalesReport.TabIndex = 2;
		this.lblrptShopSalesReport.TabStop = true;
		this.lblrptShopSalesReport.Text = "C-11  Shop Sales Report";
		this.lblfrmSaleAndReturn.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lblfrmSaleAndReturn;
		location = new System.Drawing.Point(37, 7);
		linkLabel3.Location = location;
		this.lblfrmSaleAndReturn.Name = "lblfrmSaleAndReturn";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lblfrmSaleAndReturn;
		size = new System.Drawing.Size(111, 17);
		linkLabel4.Size = size;
		this.lblfrmSaleAndReturn.TabIndex = 0;
		this.lblfrmSaleAndReturn.TabStop = true;
		this.lblfrmSaleAndReturn.Text = "Sale and Return";
		this.lblfrmRestaurantSalesReport.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.lblfrmRestaurantSalesReport;
		location = new System.Drawing.Point(353, 7);
		linkLabel5.Location = location;
		this.lblfrmRestaurantSalesReport.Name = "lblfrmRestaurantSalesReport";
		System.Windows.Forms.LinkLabel linkLabel6 = this.lblfrmRestaurantSalesReport;
		size = new System.Drawing.Size(164, 17);
		linkLabel6.Size = size;
		this.lblfrmRestaurantSalesReport.TabIndex = 1;
		this.lblfrmRestaurantSalesReport.TabStop = true;
		this.lblfrmRestaurantSalesReport.Text = "Restaurant Sales Report";
		this.ShopUserPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ShopUserPanel.Controls.Add(this.PictureBoxMenuDesignerShop);
		this.ShopUserPanel.Controls.Add(this.lblMenuDesignerShop);
		this.ShopUserPanel.Controls.Add(this.RestaurnatOrderTrackingPictureBox);
		this.ShopUserPanel.Controls.Add(this.lblRestaurantTracking);
		this.ShopUserPanel.Controls.Add(this.KitchenConPictureBox);
		this.ShopUserPanel.Controls.Add(this.lblKitchenConfig);
		this.ShopUserPanel.Controls.Add(this.MenuItemsPictureBox);
		this.ShopUserPanel.Controls.Add(this.lblMenuItems);
		this.ShopUserPanel.Controls.Add(this.POSPictureBox);
		this.ShopUserPanel.Controls.Add(this.KitchenPictureBox);
		this.ShopUserPanel.Controls.Add(this.BlockItemPictureBox);
		this.ShopUserPanel.Controls.Add(this.DailyPictureBox);
		this.ShopUserPanel.Controls.Add(this.HallsPictureBox);
		this.ShopUserPanel.Controls.Add(this.lblfrmShopDailyPOSClosing);
		this.ShopUserPanel.Controls.Add(this.lblKitchenConfigutaion);
		this.ShopUserPanel.Controls.Add(this.lblfrmPOSCashManagement);
		this.ShopUserPanel.Controls.Add(this.lblfrmBlockItemsForSale);
		this.ShopUserPanel.Controls.Add(this.lblHalls);
		System.Windows.Forms.Panel shopUserPanel = this.ShopUserPanel;
		location = new System.Drawing.Point(9, 263);
		shopUserPanel.Location = location;
		this.ShopUserPanel.Name = "ShopUserPanel";
		System.Windows.Forms.Panel shopUserPanel2 = this.ShopUserPanel;
		size = new System.Drawing.Size(1004, 133);
		shopUserPanel2.Size = size;
		this.ShopUserPanel.TabIndex = 2;
		System.Windows.Forms.PictureBox pictureBoxMenuDesignerShop = this.PictureBoxMenuDesignerShop;
		location = new System.Drawing.Point(688, 95);
		pictureBoxMenuDesignerShop.Location = location;
		this.PictureBoxMenuDesignerShop.Name = "PictureBoxMenuDesignerShop";
		System.Windows.Forms.PictureBox pictureBoxMenuDesignerShop2 = this.PictureBoxMenuDesignerShop;
		size = new System.Drawing.Size(28, 28);
		pictureBoxMenuDesignerShop2.Size = size;
		this.PictureBoxMenuDesignerShop.TabIndex = 65;
		this.PictureBoxMenuDesignerShop.TabStop = false;
		this.lblMenuDesignerShop.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel7 = this.lblMenuDesignerShop;
		location = new System.Drawing.Point(722, 95);
		linkLabel7.Location = location;
		this.lblMenuDesignerShop.Name = "lblMenuDesignerShop";
		System.Windows.Forms.LinkLabel linkLabel8 = this.lblMenuDesignerShop;
		size = new System.Drawing.Size(104, 17);
		linkLabel8.Size = size;
		this.lblMenuDesignerShop.TabIndex = 64;
		this.lblMenuDesignerShop.TabStop = true;
		this.lblMenuDesignerShop.Text = "Menu Designer";
		System.Windows.Forms.PictureBox restaurnatOrderTrackingPictureBox = this.RestaurnatOrderTrackingPictureBox;
		location = new System.Drawing.Point(319, 95);
		restaurnatOrderTrackingPictureBox.Location = location;
		this.RestaurnatOrderTrackingPictureBox.Name = "RestaurnatOrderTrackingPictureBox";
		System.Windows.Forms.PictureBox restaurnatOrderTrackingPictureBox2 = this.RestaurnatOrderTrackingPictureBox;
		size = new System.Drawing.Size(28, 28);
		restaurnatOrderTrackingPictureBox2.Size = size;
		this.RestaurnatOrderTrackingPictureBox.TabIndex = 61;
		this.RestaurnatOrderTrackingPictureBox.TabStop = false;
		this.lblRestaurantTracking.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel9 = this.lblRestaurantTracking;
		location = new System.Drawing.Point(352, 98);
		linkLabel9.Location = location;
		this.lblRestaurantTracking.Name = "lblRestaurantTracking";
		System.Windows.Forms.LinkLabel linkLabel10 = this.lblRestaurantTracking;
		size = new System.Drawing.Size(178, 17);
		linkLabel10.Size = size;
		this.lblRestaurantTracking.TabIndex = 60;
		this.lblRestaurantTracking.TabStop = true;
		this.lblRestaurantTracking.Text = "Restaurant Order Tracking";
		System.Windows.Forms.PictureBox kitchenConPictureBox = this.KitchenConPictureBox;
		location = new System.Drawing.Point(5, 95);
		kitchenConPictureBox.Location = location;
		this.KitchenConPictureBox.Name = "KitchenConPictureBox";
		System.Windows.Forms.PictureBox kitchenConPictureBox2 = this.KitchenConPictureBox;
		size = new System.Drawing.Size(28, 28);
		kitchenConPictureBox2.Size = size;
		this.KitchenConPictureBox.TabIndex = 59;
		this.KitchenConPictureBox.TabStop = false;
		this.lblKitchenConfig.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel11 = this.lblKitchenConfig;
		location = new System.Drawing.Point(38, 98);
		linkLabel11.Location = location;
		this.lblKitchenConfig.Name = "lblKitchenConfig";
		System.Windows.Forms.LinkLabel linkLabel12 = this.lblKitchenConfig;
		size = new System.Drawing.Size(166, 17);
		linkLabel12.Size = size;
		this.lblKitchenConfig.TabIndex = 58;
		this.lblKitchenConfig.TabStop = true;
		this.lblKitchenConfig.Text = "Restaurant Configuration";
		System.Windows.Forms.PictureBox menuItemsPictureBox = this.MenuItemsPictureBox;
		location = new System.Drawing.Point(688, 51);
		menuItemsPictureBox.Location = location;
		this.MenuItemsPictureBox.Name = "MenuItemsPictureBox";
		System.Windows.Forms.PictureBox menuItemsPictureBox2 = this.MenuItemsPictureBox;
		size = new System.Drawing.Size(28, 28);
		menuItemsPictureBox2.Size = size;
		this.MenuItemsPictureBox.TabIndex = 56;
		this.MenuItemsPictureBox.TabStop = false;
		this.lblMenuItems.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel13 = this.lblMenuItems;
		location = new System.Drawing.Point(722, 55);
		linkLabel13.Location = location;
		this.lblMenuItems.Name = "lblMenuItems";
		System.Windows.Forms.LinkLabel linkLabel14 = this.lblMenuItems;
		size = new System.Drawing.Size(125, 17);
		linkLabel14.Size = size;
		this.lblMenuItems.TabIndex = 55;
		this.lblMenuItems.TabStop = true;
		this.lblMenuItems.Text = "Define Menu Items";
		System.Windows.Forms.PictureBox pOSPictureBox = this.POSPictureBox;
		location = new System.Drawing.Point(688, 7);
		pOSPictureBox.Location = location;
		this.POSPictureBox.Name = "POSPictureBox";
		System.Windows.Forms.PictureBox pOSPictureBox2 = this.POSPictureBox;
		size = new System.Drawing.Size(28, 28);
		pOSPictureBox2.Size = size;
		this.POSPictureBox.TabIndex = 44;
		this.POSPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox kitchenPictureBox = this.KitchenPictureBox;
		location = new System.Drawing.Point(320, 51);
		kitchenPictureBox.Location = location;
		this.KitchenPictureBox.Name = "KitchenPictureBox";
		System.Windows.Forms.PictureBox kitchenPictureBox2 = this.KitchenPictureBox;
		size = new System.Drawing.Size(28, 28);
		kitchenPictureBox2.Size = size;
		this.KitchenPictureBox.TabIndex = 47;
		this.KitchenPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox blockItemPictureBox = this.BlockItemPictureBox;
		location = new System.Drawing.Point(320, 7);
		blockItemPictureBox.Location = location;
		this.BlockItemPictureBox.Name = "BlockItemPictureBox";
		System.Windows.Forms.PictureBox blockItemPictureBox2 = this.BlockItemPictureBox;
		size = new System.Drawing.Size(28, 28);
		blockItemPictureBox2.Size = size;
		this.BlockItemPictureBox.TabIndex = 48;
		this.BlockItemPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox dailyPictureBox = this.DailyPictureBox;
		location = new System.Drawing.Point(5, 51);
		dailyPictureBox.Location = location;
		this.DailyPictureBox.Name = "DailyPictureBox";
		System.Windows.Forms.PictureBox dailyPictureBox2 = this.DailyPictureBox;
		size = new System.Drawing.Size(28, 28);
		dailyPictureBox2.Size = size;
		this.DailyPictureBox.TabIndex = 52;
		this.DailyPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox hallsPictureBox = this.HallsPictureBox;
		location = new System.Drawing.Point(5, 7);
		hallsPictureBox.Location = location;
		this.HallsPictureBox.Name = "HallsPictureBox";
		System.Windows.Forms.PictureBox hallsPictureBox2 = this.HallsPictureBox;
		size = new System.Drawing.Size(28, 28);
		hallsPictureBox2.Size = size;
		this.HallsPictureBox.TabIndex = 53;
		this.HallsPictureBox.TabStop = false;
		this.lblfrmShopDailyPOSClosing.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel15 = this.lblfrmShopDailyPOSClosing;
		location = new System.Drawing.Point(38, 55);
		linkLabel15.Location = location;
		this.lblfrmShopDailyPOSClosing.Name = "lblfrmShopDailyPOSClosing";
		System.Windows.Forms.LinkLabel linkLabel16 = this.lblfrmShopDailyPOSClosing;
		size = new System.Drawing.Size(107, 17);
		linkLabel16.Size = size;
		this.lblfrmShopDailyPOSClosing.TabIndex = 3;
		this.lblfrmShopDailyPOSClosing.TabStop = true;
		this.lblfrmShopDailyPOSClosing.Text = "Daily Cash Flow";
		this.lblKitchenConfigutaion.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel17 = this.lblKitchenConfigutaion;
		location = new System.Drawing.Point(354, 55);
		linkLabel17.Location = location;
		this.lblKitchenConfigutaion.Name = "lblKitchenConfigutaion";
		System.Windows.Forms.LinkLabel linkLabel18 = this.lblKitchenConfigutaion;
		size = new System.Drawing.Size(143, 17);
		linkLabel18.Size = size;
		this.lblKitchenConfigutaion.TabIndex = 4;
		this.lblKitchenConfigutaion.TabStop = true;
		this.lblKitchenConfigutaion.Text = "Kitchen Configuration";
		this.lblfrmPOSCashManagement.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel19 = this.lblfrmPOSCashManagement;
		location = new System.Drawing.Point(722, 12);
		linkLabel19.Location = location;
		this.lblfrmPOSCashManagement.Name = "lblfrmPOSCashManagement";
		System.Windows.Forms.LinkLabel linkLabel20 = this.lblfrmPOSCashManagement;
		size = new System.Drawing.Size(105, 17);
		linkLabel20.Size = size;
		this.lblfrmPOSCashManagement.TabIndex = 2;
		this.lblfrmPOSCashManagement.TabStop = true;
		this.lblfrmPOSCashManagement.Text = "POS Cash Flow";
		this.lblfrmBlockItemsForSale.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel21 = this.lblfrmBlockItemsForSale;
		location = new System.Drawing.Point(354, 12);
		linkLabel21.Location = location;
		this.lblfrmBlockItemsForSale.Name = "lblfrmBlockItemsForSale";
		System.Windows.Forms.LinkLabel linkLabel22 = this.lblfrmBlockItemsForSale;
		size = new System.Drawing.Size(175, 17);
		linkLabel22.Size = size;
		this.lblfrmBlockItemsForSale.TabIndex = 1;
		this.lblfrmBlockItemsForSale.TabStop = true;
		this.lblfrmBlockItemsForSale.Text = "Block Menu Items For Sale";
		this.lblHalls.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel23 = this.lblHalls;
		location = new System.Drawing.Point(38, 12);
		linkLabel23.Location = location;
		this.lblHalls.Name = "lblHalls";
		System.Windows.Forms.LinkLabel linkLabel24 = this.lblHalls;
		size = new System.Drawing.Size(159, 17);
		linkLabel24.Size = size;
		this.lblHalls.TabIndex = 0;
		this.lblHalls.TabStop = true;
		this.lblHalls.Text = "Define Halls and Tables";
		this.AdministrativePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.AdministrativePanel.Controls.Add(this.lblMenuDesigner);
		this.AdministrativePanel.Controls.Add(this.MenuDesignerPictureBox);
		this.AdministrativePanel.Controls.Add(this.lblKitchenDisplay);
		this.AdministrativePanel.Controls.Add(this.KitchenDisplayPictureBox);
		this.AdministrativePanel.Controls.Add(this.KitchenConfigPictureBox);
		this.AdministrativePanel.Controls.Add(this.lblKitchenConfiguration);
		this.AdministrativePanel.Controls.Add(this.BookOrderPictureBox);
		this.AdministrativePanel.Controls.Add(this.lblBookOrder);
		this.AdministrativePanel.Controls.Add(this.DevicesPictureBox);
		this.AdministrativePanel.Controls.Add(this.ReceiptPageSetupPictureBox);
		this.AdministrativePanel.Controls.Add(this.DeliveryManPictureBox);
		this.AdministrativePanel.Controls.Add(this.WaitersPictureBox);
		this.AdministrativePanel.Controls.Add(this.KitchenConfigurationPictureBox);
		this.AdministrativePanel.Controls.Add(this.MenuItemPictureBox);
		this.AdministrativePanel.Controls.Add(this.ItemModifierPictureBox);
		this.AdministrativePanel.Controls.Add(this.lblfrmDefShop);
		this.AdministrativePanel.Controls.Add(this.lblfrmTouchProduct);
		this.AdministrativePanel.Controls.Add(this.ItemsPictureBox);
		this.AdministrativePanel.Controls.Add(this.lblfrmDefDeliveryMan);
		this.AdministrativePanel.Controls.Add(this.lblfrmDefItemModifiers);
		this.AdministrativePanel.Controls.Add(this.lblfrmShopDeviceConfig);
		this.AdministrativePanel.Controls.Add(this.lblfrmDefProduct);
		this.AdministrativePanel.Controls.Add(this.lblfrmIvoicePageSettings);
		this.AdministrativePanel.Controls.Add(this.lblfrmRestaurantConfig);
		System.Windows.Forms.Panel administrativePanel = this.AdministrativePanel;
		location = new System.Drawing.Point(9, 64);
		administrativePanel.Location = location;
		this.AdministrativePanel.Name = "AdministrativePanel";
		System.Windows.Forms.Panel administrativePanel2 = this.AdministrativePanel;
		size = new System.Drawing.Size(1004, 181);
		administrativePanel2.Size = size;
		this.AdministrativePanel.TabIndex = 1;
		this.lblMenuDesigner.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel25 = this.lblMenuDesigner;
		location = new System.Drawing.Point(354, 105);
		linkLabel25.Location = location;
		this.lblMenuDesigner.Name = "lblMenuDesigner";
		System.Windows.Forms.LinkLabel linkLabel26 = this.lblMenuDesigner;
		size = new System.Drawing.Size(104, 17);
		linkLabel26.Size = size;
		this.lblMenuDesigner.TabIndex = 63;
		this.lblMenuDesigner.TabStop = true;
		this.lblMenuDesigner.Text = "Menu Designer";
		System.Windows.Forms.PictureBox menuDesignerPictureBox = this.MenuDesignerPictureBox;
		location = new System.Drawing.Point(320, 95);
		menuDesignerPictureBox.Location = location;
		this.MenuDesignerPictureBox.Name = "MenuDesignerPictureBox";
		System.Windows.Forms.PictureBox menuDesignerPictureBox2 = this.MenuDesignerPictureBox;
		size = new System.Drawing.Size(28, 28);
		menuDesignerPictureBox2.Size = size;
		this.MenuDesignerPictureBox.TabIndex = 62;
		this.MenuDesignerPictureBox.TabStop = false;
		this.lblKitchenDisplay.AutoSize = true;
		this.lblKitchenDisplay.ForeColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.LinkLabel linkLabel27 = this.lblKitchenDisplay;
		location = new System.Drawing.Point(354, 141);
		linkLabel27.Location = location;
		this.lblKitchenDisplay.Name = "lblKitchenDisplay";
		System.Windows.Forms.LinkLabel linkLabel28 = this.lblKitchenDisplay;
		size = new System.Drawing.Size(124, 17);
		linkLabel28.Size = size;
		this.lblKitchenDisplay.TabIndex = 61;
		this.lblKitchenDisplay.TabStop = true;
		this.lblKitchenDisplay.Text = "KDS Configuration";
		System.Windows.Forms.PictureBox kitchenDisplayPictureBox = this.KitchenDisplayPictureBox;
		location = new System.Drawing.Point(320, 135);
		kitchenDisplayPictureBox.Location = location;
		this.KitchenDisplayPictureBox.Name = "KitchenDisplayPictureBox";
		System.Windows.Forms.PictureBox kitchenDisplayPictureBox2 = this.KitchenDisplayPictureBox;
		size = new System.Drawing.Size(28, 28);
		kitchenDisplayPictureBox2.Size = size;
		this.KitchenDisplayPictureBox.TabIndex = 60;
		this.KitchenDisplayPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox kitchenConfigPictureBox = this.KitchenConfigPictureBox;
		location = new System.Drawing.Point(5, 141);
		kitchenConfigPictureBox.Location = location;
		this.KitchenConfigPictureBox.Name = "KitchenConfigPictureBox";
		System.Windows.Forms.PictureBox kitchenConfigPictureBox2 = this.KitchenConfigPictureBox;
		size = new System.Drawing.Size(28, 28);
		kitchenConfigPictureBox2.Size = size;
		this.KitchenConfigPictureBox.TabIndex = 59;
		this.KitchenConfigPictureBox.TabStop = false;
		this.lblKitchenConfiguration.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel29 = this.lblKitchenConfiguration;
		location = new System.Drawing.Point(38, 146);
		linkLabel29.Location = location;
		this.lblKitchenConfiguration.Name = "lblKitchenConfiguration";
		System.Windows.Forms.LinkLabel linkLabel30 = this.lblKitchenConfiguration;
		size = new System.Drawing.Size(166, 17);
		linkLabel30.Size = size;
		this.lblKitchenConfiguration.TabIndex = 58;
		this.lblKitchenConfiguration.TabStop = true;
		this.lblKitchenConfiguration.Text = "Restaurant Configuration";
		System.Windows.Forms.PictureBox bookOrderPictureBox = this.BookOrderPictureBox;
		location = new System.Drawing.Point(688, 94);
		bookOrderPictureBox.Location = location;
		this.BookOrderPictureBox.Name = "BookOrderPictureBox";
		System.Windows.Forms.PictureBox bookOrderPictureBox2 = this.BookOrderPictureBox;
		size = new System.Drawing.Size(28, 28);
		bookOrderPictureBox2.Size = size;
		this.BookOrderPictureBox.TabIndex = 57;
		this.BookOrderPictureBox.TabStop = false;
		this.lblBookOrder.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel31 = this.lblBookOrder;
		location = new System.Drawing.Point(722, 98);
		linkLabel31.Location = location;
		this.lblBookOrder.Name = "lblBookOrder";
		System.Windows.Forms.LinkLabel linkLabel32 = this.lblBookOrder;
		size = new System.Drawing.Size(81, 17);
		linkLabel32.Size = size;
		this.lblBookOrder.TabIndex = 8;
		this.lblBookOrder.TabStop = true;
		this.lblBookOrder.Text = "Book Order";
		System.Windows.Forms.PictureBox devicesPictureBox = this.DevicesPictureBox;
		location = new System.Drawing.Point(688, 53);
		devicesPictureBox.Location = location;
		this.DevicesPictureBox.Name = "DevicesPictureBox";
		System.Windows.Forms.PictureBox devicesPictureBox2 = this.DevicesPictureBox;
		size = new System.Drawing.Size(28, 28);
		devicesPictureBox2.Size = size;
		this.DevicesPictureBox.TabIndex = 45;
		this.DevicesPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox receiptPageSetupPictureBox = this.ReceiptPageSetupPictureBox;
		location = new System.Drawing.Point(688, 10);
		receiptPageSetupPictureBox.Location = location;
		this.ReceiptPageSetupPictureBox.Name = "ReceiptPageSetupPictureBox";
		System.Windows.Forms.PictureBox receiptPageSetupPictureBox2 = this.ReceiptPageSetupPictureBox;
		size = new System.Drawing.Size(28, 28);
		receiptPageSetupPictureBox2.Size = size;
		this.ReceiptPageSetupPictureBox.TabIndex = 46;
		this.ReceiptPageSetupPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox deliveryManPictureBox = this.DeliveryManPictureBox;
		location = new System.Drawing.Point(688, 135);
		deliveryManPictureBox.Location = location;
		this.DeliveryManPictureBox.Name = "DeliveryManPictureBox";
		System.Windows.Forms.PictureBox deliveryManPictureBox2 = this.DeliveryManPictureBox;
		size = new System.Drawing.Size(28, 28);
		deliveryManPictureBox2.Size = size;
		this.DeliveryManPictureBox.TabIndex = 49;
		this.DeliveryManPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox waitersPictureBox = this.WaitersPictureBox;
		location = new System.Drawing.Point(320, 53);
		waitersPictureBox.Location = location;
		this.WaitersPictureBox.Name = "WaitersPictureBox";
		System.Windows.Forms.PictureBox waitersPictureBox2 = this.WaitersPictureBox;
		size = new System.Drawing.Size(28, 28);
		waitersPictureBox2.Size = size;
		this.WaitersPictureBox.TabIndex = 50;
		this.WaitersPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox kitchenConfigurationPictureBox = this.KitchenConfigurationPictureBox;
		location = new System.Drawing.Point(320, 10);
		kitchenConfigurationPictureBox.Location = location;
		this.KitchenConfigurationPictureBox.Name = "KitchenConfigurationPictureBox";
		System.Windows.Forms.PictureBox kitchenConfigurationPictureBox2 = this.KitchenConfigurationPictureBox;
		size = new System.Drawing.Size(28, 28);
		kitchenConfigurationPictureBox2.Size = size;
		this.KitchenConfigurationPictureBox.TabIndex = 51;
		this.KitchenConfigurationPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox menuItemPictureBox = this.MenuItemPictureBox;
		location = new System.Drawing.Point(5, 94);
		menuItemPictureBox.Location = location;
		this.MenuItemPictureBox.Name = "MenuItemPictureBox";
		System.Windows.Forms.PictureBox menuItemPictureBox2 = this.MenuItemPictureBox;
		size = new System.Drawing.Size(28, 28);
		menuItemPictureBox2.Size = size;
		this.MenuItemPictureBox.TabIndex = 54;
		this.MenuItemPictureBox.TabStop = false;
		System.Windows.Forms.PictureBox itemModifierPictureBox = this.ItemModifierPictureBox;
		location = new System.Drawing.Point(5, 53);
		itemModifierPictureBox.Location = location;
		this.ItemModifierPictureBox.Name = "ItemModifierPictureBox";
		System.Windows.Forms.PictureBox itemModifierPictureBox2 = this.ItemModifierPictureBox;
		size = new System.Drawing.Size(28, 28);
		itemModifierPictureBox2.Size = size;
		this.ItemModifierPictureBox.TabIndex = 55;
		this.ItemModifierPictureBox.TabStop = false;
		this.lblfrmDefShop.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel33 = this.lblfrmDefShop;
		location = new System.Drawing.Point(354, 56);
		linkLabel33.Location = location;
		this.lblfrmDefShop.Name = "lblfrmDefShop";
		System.Windows.Forms.LinkLabel linkLabel34 = this.lblfrmDefShop;
		size = new System.Drawing.Size(101, 17);
		linkLabel34.Size = size;
		this.lblfrmDefShop.TabIndex = 4;
		this.lblfrmDefShop.TabStop = true;
		this.lblfrmDefShop.Text = "Define Waiters";
		this.lblfrmTouchProduct.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel35 = this.lblfrmTouchProduct;
		location = new System.Drawing.Point(38, 98);
		linkLabel35.Location = location;
		this.lblfrmTouchProduct.Name = "lblfrmTouchProduct";
		System.Windows.Forms.LinkLabel linkLabel36 = this.lblfrmTouchProduct;
		size = new System.Drawing.Size(125, 17);
		linkLabel36.Size = size;
		this.lblfrmTouchProduct.TabIndex = 6;
		this.lblfrmTouchProduct.TabStop = true;
		this.lblfrmTouchProduct.Text = "Define Menu Items";
		System.Windows.Forms.PictureBox itemsPictureBox = this.ItemsPictureBox;
		location = new System.Drawing.Point(5, 10);
		itemsPictureBox.Location = location;
		this.ItemsPictureBox.Name = "ItemsPictureBox";
		System.Windows.Forms.PictureBox itemsPictureBox2 = this.ItemsPictureBox;
		size = new System.Drawing.Size(28, 28);
		itemsPictureBox2.Size = size;
		this.ItemsPictureBox.TabIndex = 43;
		this.ItemsPictureBox.TabStop = false;
		this.lblfrmDefDeliveryMan.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel37 = this.lblfrmDefDeliveryMan;
		location = new System.Drawing.Point(722, 135);
		linkLabel37.Location = location;
		this.lblfrmDefDeliveryMan.Name = "lblfrmDefDeliveryMan";
		System.Windows.Forms.LinkLabel linkLabel38 = this.lblfrmDefDeliveryMan;
		size = new System.Drawing.Size(135, 17);
		linkLabel38.Size = size;
		this.lblfrmDefDeliveryMan.TabIndex = 7;
		this.lblfrmDefDeliveryMan.TabStop = true;
		this.lblfrmDefDeliveryMan.Text = "Define Delivery Man";
		this.lblfrmDefItemModifiers.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel39 = this.lblfrmDefItemModifiers;
		location = new System.Drawing.Point(38, 56);
		linkLabel39.Location = location;
		this.lblfrmDefItemModifiers.Name = "lblfrmDefItemModifiers";
		System.Windows.Forms.LinkLabel linkLabel40 = this.lblfrmDefItemModifiers;
		size = new System.Drawing.Size(118, 17);
		linkLabel40.Size = size;
		this.lblfrmDefItemModifiers.TabIndex = 3;
		this.lblfrmDefItemModifiers.TabStop = true;
		this.lblfrmDefItemModifiers.Text = "Product Modifiers";
		this.lblfrmShopDeviceConfig.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel41 = this.lblfrmShopDeviceConfig;
		location = new System.Drawing.Point(722, 56);
		linkLabel41.Location = location;
		this.lblfrmShopDeviceConfig.Name = "lblfrmShopDeviceConfig";
		System.Windows.Forms.LinkLabel linkLabel42 = this.lblfrmShopDeviceConfig;
		size = new System.Drawing.Size(179, 17);
		linkLabel42.Size = size;
		this.lblfrmShopDeviceConfig.TabIndex = 5;
		this.lblfrmShopDeviceConfig.TabStop = true;
		this.lblfrmShopDeviceConfig.Text = "POS Devices Configuration";
		this.lblfrmDefProduct.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel43 = this.lblfrmDefProduct;
		location = new System.Drawing.Point(38, 15);
		linkLabel43.Location = location;
		this.lblfrmDefProduct.Name = "lblfrmDefProduct";
		System.Windows.Forms.LinkLabel linkLabel44 = this.lblfrmDefProduct;
		size = new System.Drawing.Size(86, 17);
		linkLabel44.Size = size;
		this.lblfrmDefProduct.TabIndex = 0;
		this.lblfrmDefProduct.TabStop = true;
		this.lblfrmDefProduct.Text = "Define Items";
		this.lblfrmIvoicePageSettings.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel45 = this.lblfrmIvoicePageSettings;
		location = new System.Drawing.Point(722, 15);
		linkLabel45.Location = location;
		this.lblfrmIvoicePageSettings.Name = "lblfrmIvoicePageSettings";
		System.Windows.Forms.LinkLabel linkLabel46 = this.lblfrmIvoicePageSettings;
		size = new System.Drawing.Size(134, 17);
		linkLabel46.Size = size;
		this.lblfrmIvoicePageSettings.TabIndex = 2;
		this.lblfrmIvoicePageSettings.TabStop = true;
		this.lblfrmIvoicePageSettings.Text = "Receipt Page Setup";
		this.lblfrmRestaurantConfig.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel47 = this.lblfrmRestaurantConfig;
		location = new System.Drawing.Point(354, 15);
		linkLabel47.Location = location;
		this.lblfrmRestaurantConfig.Name = "lblfrmRestaurantConfig";
		System.Windows.Forms.LinkLabel linkLabel48 = this.lblfrmRestaurantConfig;
		size = new System.Drawing.Size(143, 17);
		linkLabel48.Size = size;
		this.lblfrmRestaurantConfig.TabIndex = 1;
		this.lblfrmRestaurantConfig.TabStop = true;
		this.lblfrmRestaurantConfig.Text = "Kitchen Configuration";
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 26);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1027, 743);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 1;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 741);
		this.ClientSize = size;
		this.Controls.Add(this.WelcomeToRestaurant);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmRestaurantDashboard";
		this.Text = "Restaurant Dashboard";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPage1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.C11PictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RestaurantSalesReportPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SaleAndReturnPictureBox).EndInit();
		this.ShopUserPanel.ResumeLayout(false);
		this.ShopUserPanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxMenuDesignerShop).EndInit();
		((System.ComponentModel.ISupportInitialize)this.RestaurnatOrderTrackingPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.MenuItemsPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.POSPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BlockItemPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DailyPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.HallsPictureBox).EndInit();
		this.AdministrativePanel.ResumeLayout(false);
		this.AdministrativePanel.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.MenuDesignerPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenDisplayPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConfigPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BookOrderPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DevicesPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ReceiptPageSetupPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DeliveryManPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.WaitersPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.KitchenConfigurationPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.MenuItemPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemModifierPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemsPictureBox).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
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

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			SaleAndReturnPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\SaleAndReturn.png");
			RestaurantSalesReportPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\RestaurantSaleReport.png");
			C11PictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\c11Report.png");
			ItemsPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\DefItems.png");
			KitchenConfigurationPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\KitchenConfiguration.png");
			ReceiptPageSetupPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\ReceiptPageSetup.png");
			ItemModifierPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\ItemModifier.png");
			WaitersPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\DefWaiters.png");
			DevicesPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\PosDevicesConfiguration.png");
			MenuItemPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\MenuItem.png");
			MenuItemsPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\MenuItem.png");
			PictureBoxMenuDesignerShop.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\MenuItem.png");
			DeliveryManPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\DeliveryMan.png");
			HallsPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\Halls.png");
			BlockItemPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\BlockMenu.png");
			POSPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\POSCashFlow.png");
			DailyPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\CashFlow.png");
			KitchenPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\KitchenConfiguration.png");
			KitchenConPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\KitchenConfiguration.png");
			KitchenConfigPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\KitchenConfiguration.png");
			BookOrderPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\BookOrder.png");
			RestaurnatOrderTrackingPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\c11Report.png");
			KitchenDisplayPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\KitchenConfiguration.png");
			MenuDesignerPictureBox.Image = Image.FromFile(Application.StartupPath + "\\Images\\Restaurant\\MenuItem.png");
			Label[] array = new Label[24]
			{
				lblfrmSaleAndReturn, lblfrmDefShop, lblfrmTouchProduct, lblfrmRestaurantSalesReport, lblfrmDefItemModifiers, lblfrmShopDeviceConfig, lblfrmDefProduct, lblfrmIvoicePageSettings, lblfrmRestaurantConfig, lblfrmDefDeliveryMan,
				lblHalls, lblKitchenConfigutaion, lblfrmBlockItemsForSale, lblfrmShopDailyPOSClosing, lblfrmPOSCashManagement, lblrptShopSalesReport, lblBookOrder, lblMenuItems, lblKitchenConfiguration, lblKitchenConfig,
				lblRestaurantTracking, lblKitchenDisplay, lblMenuDesigner, lblMenuDesignerShop
			};
			Label[] array2 = array;
			foreach (Label label in array2)
			{
				label.Font = new Font(label.Font.FontFamily, label.Font.Size + 5f);
			}
			Font font = WelcomeToRestaurant.Font;
			Font font2 = new Font(font.FontFamily, font.Size + 6f, FontStyle.Bold);
			WelcomeToRestaurant.Font = font2;
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Conversions.ToDouble(value) == 1.0)
			{
				lblKitchenConfigutaion.Visible = false;
				KitchenPictureBox.Visible = false;
				lblMenuItems.Visible = false;
				lblMenuDesigner.Visible = false;
				lblMenuDesignerShop.Visible = false;
				PictureBoxMenuDesignerShop.Visible = false;
				MenuItemsPictureBox.Visible = false;
				MenuDesignerPictureBox.Visible = false;
				lblKitchenConfig.Visible = false;
				KitchenConPictureBox.Visible = false;
				ShopUserPanel.Height = 95;
			}
			else if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				AdministrativePanel.Visible = true;
				ShopUserPanel.Visible = false;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				AdministrativePanel.Visible = false;
				ShopUserPanel.Visible = true;
				Panel shopUserPanel = ShopUserPanel;
				Point location = new Point(9, 64);
				shopUserPanel.Location = location;
			}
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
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

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmRestaurantDashboard_Load(object sender, EventArgs e)
	{
		ApplyGridSettings();
	}

	private void OpenForm(object sender, EventArgs e)
	{
		MDIParent1 mDIParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mDIParent = (MDIParent1)openForm;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmSaleAndReturn", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblSaleAndReturn", TextCompare: false) ? true : false))
		{
			MyProject.Forms.frmSaleAndReturn.IsTouchView = true;
			mDIParent.ShowFormIndividually(MyProject.Forms.frmSaleAndReturn, checkShopSelection: true);
			foreach (Form openForm2 in Application.OpenForms)
			{
				if (Operators.CompareString(openForm2.Name, "frmSaleAndReturn", TextCompare: false) == 0)
				{
					openForm2.BringToFront();
					mDIParent.GetLogIn -= MyProject.Forms.frmSaleAndReturn.UiCtrlScreenLock1_GetLogIn;
					mDIParent.GetLogIn += MyProject.Forms.frmSaleAndReturn.UiCtrlScreenLock1_GetLogIn;
					return;
				}
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmRestaurantConfig", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblKitchenConfigutaion", TextCompare: false) ? true : false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefKitchens);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmIvoicePageSettings", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmIvoicePageSettings);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmDefProduct", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmConfigTables", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblHalls", TextCompare: false) ? true : false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmConfigTables);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmShopDeviceConfig", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmShopDeviceConfig);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmDefItemModifiers", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefItemModifiers);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmDefDeliveryMan", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefDeliveryMan);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmRestaurantSalesReport", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblRestaurantSalesReport", TextCompare: false) ? true : false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmRestaurantSalesReport);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmTouchProduct", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblMenuItems", TextCompare: false) ? true : false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmTouchProduct);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmDefShop", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefShop);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmBlockItemsForSale", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmBlockMenuItemsForSale);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmShopDailyPOSClosing", TextCompare: false))
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmShopCashManagment.Name = MyProject.Forms.frmShopDailyPOSClosing.Name;
				mDIParent.ShowForm(MyProject.Forms.frmShopCashManagment, checkShopSelection: true);
			}
			else
			{
				mDIParent.ShowForm(MyProject.Forms.frmShopDailyPOSClosing);
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblfrmPOSCashManagement", TextCompare: false))
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmPOSCashManagement.Name = MyProject.Forms.frmPOSCashFlow.Name;
				mDIParent.ShowForm(MyProject.Forms.frmPOSCashManagement);
			}
			else
			{
				mDIParent.ShowForm(MyProject.Forms.frmPOSCashFlow);
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblrptShopSalesReport", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.rptShopSalesReport);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblBookOrder", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmBookOrder);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblKitchenConfiguration", TextCompare: false) || (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblKitchenConfig", TextCompare: false) ? true : false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmRestaurantConfig);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblRestaurantTracking", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmRestaurantOrderTracking);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblKitchenDisplay", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmDefKDS);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblMenuDesigner", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmMenu);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), "lblMenuDesignerShop", TextCompare: false))
		{
			mDIParent.ShowForm(MyProject.Forms.frmMenu);
		}
	}

	private void OpenFormKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			OpenForm(RuntimeHelpers.GetObjectValue(sender), null);
		}
	}

	private void frmRestaurantDashboard_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
