using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefShopPrices : Form, IGeneral
{
	private enum EnumGridShopbasedPrice
	{
		ShopBasedPriceID,
		ShopID,
		ProductID,
		ProductCode,
		ProductName,
		CostPrice,
		RetailPrice,
		Price,
		Lastupdate
	}

	public enum EnumCboActions
	{
		SelectVal,
		Per_Of_RetailPrice,
		Flate_Increament,
		Flate_Decreament,
		Exch_Rate_base
	}

	public enum EnumGridNested
	{
		ShopBasedNestedPriceID,
		ShopID,
		ProductItemID,
		NestedItemID,
		ParentProductCode,
		ParentProductName,
		NestedCode,
		NestedName,
		NestedPrice,
		NestedFactor,
		Price,
		Lastupdate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabShopPrices")]
	private TabControl _TabShopPrices;

	[AccessedThroughProperty("TabPgShopPrices")]
	private TabPage _TabPgShopPrices;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpProduct")]
	private GroupBox _grpProduct;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("grpProductinfo")]
	private GroupBox _grpProductinfo;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("btnLoadSelectedProduct")]
	private Button _btnLoadSelectedProduct;

	[AccessedThroughProperty("txtPrice")]
	private TextBox _txtPrice;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("btnProductExecute")]
	private Button _btnProductExecute;

	[AccessedThroughProperty("grpProductSelection")]
	private GroupBox _grpProductSelection;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnGeneratePrice")]
	private Button _btnGeneratePrice;

	[AccessedThroughProperty("txtValue")]
	private TextBox _txtValue;

	[AccessedThroughProperty("cboActions")]
	private ComboBox _cboActions;

	[AccessedThroughProperty("lblValue")]
	private Label _lblValue;

	[AccessedThroughProperty("lblActions")]
	private Label _lblActions;

	[AccessedThroughProperty("rdoShopbase")]
	private RadioButton _rdoShopbase;

	[AccessedThroughProperty("rdoRetailPrice")]
	private RadioButton _rdoRetailPrice;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabpgNested")]
	private TabPage _TabpgNested;

	[AccessedThroughProperty("lstShopInfoNested")]
	private uiListControl _lstShopInfoNested;

	[AccessedThroughProperty("btnGenerateNested")]
	private Button _btnGenerateNested;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkHoldNested")]
	private CheckBox _chkHoldNested;

	[AccessedThroughProperty("btnClearNested")]
	private Button _btnClearNested;

	[AccessedThroughProperty("btnLoadSelectedProductNested")]
	private Button _btnLoadSelectedProductNested;

	[AccessedThroughProperty("txtPriceNested")]
	private TextBox _txtPriceNested;

	[AccessedThroughProperty("txtProductCodeNested")]
	private uiCtrlProductCode _txtProductCodeNested;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("rdoRetailPriceNested")]
	private RadioButton _rdoRetailPriceNested;

	[AccessedThroughProperty("rdoShopbaseNested")]
	private RadioButton _rdoShopbaseNested;

	[AccessedThroughProperty("btnGeneratePriceNested")]
	private Button _btnGeneratePriceNested;

	[AccessedThroughProperty("txtValueNested")]
	private TextBox _txtValueNested;

	[AccessedThroughProperty("cboActionsNested")]
	private ComboBox _cboActionsNested;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecordsNested")]
	private GridEX _grdAllRecordsNested;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("cmbFilterType")]
	private ComboBox _cmbFilterType;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("cmbFilterType1")]
	private ComboBox _cmbFilterType1;

	[AccessedThroughProperty("btnGenerateStructure")]
	private Button _btnGenerateStructure;

	[AccessedThroughProperty("btnGeneratedNestedBarcodeStructure")]
	private Button _btnGeneratedNestedBarcodeStructure;

	private NameValueCollection mobjControlList;

	private List<ShopBasedProductPrice> mobjModel;

	private List<ShopBasedNestedProductPrice> mobjModelNested;

	private int intPkId;

	private DataTable DTProducts;

	private double ShopBaseCurrency;

	private bool chkHoldProduct;

	private List<int> PIDs;

	private string DeletedPIDs;

	internal virtual TabControl TabShopPrices
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopPrices;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabShopPrices_SelectedIndexChanged;
			if (_TabShopPrices != null)
			{
				_TabShopPrices.SelectedIndexChanged -= value2;
			}
			_TabShopPrices = value;
			if (_TabShopPrices != null)
			{
				_TabShopPrices.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgShopPrices
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopPrices;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopPrices = value;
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
			}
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

	internal virtual GroupBox grpProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProduct = value;
		}
	}

	internal virtual uiCtrlProductCode txtProductCode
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
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual GroupBox grpProductinfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductinfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductinfo = value;
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadSelectedProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadSelectedProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadSelectedProduct_Click;
			if (_btnLoadSelectedProduct != null)
			{
				_btnLoadSelectedProduct.Click -= value2;
			}
			_btnLoadSelectedProduct = value;
			if (_btnLoadSelectedProduct != null)
			{
				_btnLoadSelectedProduct.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPrice_TextChanged;
			if (_txtPrice != null)
			{
				_txtPrice.TextChanged -= value2;
			}
			_txtPrice = value;
			if (_txtPrice != null)
			{
				_txtPrice.TextChanged += value2;
			}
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
			EventHandler value2 = btnProductCancel_Click_1;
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

	internal virtual Button btnProductExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductExecute_Click;
			if (_btnProductExecute != null)
			{
				_btnProductExecute.Click -= value2;
			}
			_btnProductExecute = value;
			if (_btnProductExecute != null)
			{
				_btnProductExecute.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductSelection = value;
		}
	}

	internal virtual Button btnClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.Click -= value2;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.Click += value2;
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

	internal virtual Button btnGeneratePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratePrice_Click;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click -= value2;
			}
			_btnGeneratePrice = value;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click += value2;
			}
		}
	}

	internal virtual TextBox txtValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtValue_TextChanged;
			if (_txtValue != null)
			{
				_txtValue.TextChanged -= value2;
			}
			_txtValue = value;
			if (_txtValue != null)
			{
				_txtValue.TextChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboActions_SelectedIndexChanged;
			if (_cboActions != null)
			{
				_cboActions.SelectedIndexChanged -= value2;
			}
			_cboActions = value;
			if (_cboActions != null)
			{
				_cboActions.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblValue = value;
		}
	}

	internal virtual Label lblActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblActions = value;
		}
	}

	internal virtual RadioButton rdoShopbase
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoShopbase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoShopbase_CheckedChanged;
			if (_rdoShopbase != null)
			{
				_rdoShopbase.CheckedChanged -= value2;
			}
			_rdoShopbase = value;
			if (_rdoShopbase != null)
			{
				_rdoShopbase.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoRetailPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoRetailPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoRetailPrice = value;
		}
	}

	internal virtual CheckBox chkHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHold_CheckedChanged;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged -= value2;
			}
			_chkHold = value;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged += value2;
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
			_OpenFileDialog1 = value;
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
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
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

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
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

	internal virtual TabPage TabpgNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgNested = value;
		}
	}

	internal virtual uiListControl lstShopInfoNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfoNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfoNested = value;
		}
	}

	internal virtual Button btnGenerateNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateNested_Click;
			if (_btnGenerateNested != null)
			{
				_btnGenerateNested.Click -= value2;
			}
			_btnGenerateNested = value;
			if (_btnGenerateNested != null)
			{
				_btnGenerateNested.Click += value2;
			}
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

	internal virtual CheckBox chkHoldNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldNested_CheckedChanged;
			if (_chkHoldNested != null)
			{
				_chkHoldNested.CheckedChanged -= value2;
			}
			_chkHoldNested = value;
			if (_chkHoldNested != null)
			{
				_chkHoldNested.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnClearNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClearNested != null)
			{
				_btnClearNested.Click -= value2;
			}
			_btnClearNested = value;
			if (_btnClearNested != null)
			{
				_btnClearNested.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadSelectedProductNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadSelectedProductNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadSelectedProductNested_Click;
			if (_btnLoadSelectedProductNested != null)
			{
				_btnLoadSelectedProductNested.Click -= value2;
			}
			_btnLoadSelectedProductNested = value;
			if (_btnLoadSelectedProductNested != null)
			{
				_btnLoadSelectedProductNested.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPriceNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPriceNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPrice_TextChanged;
			if (_txtPriceNested != null)
			{
				_txtPriceNested.TextChanged -= value2;
			}
			_txtPriceNested = value;
			if (_txtPriceNested != null)
			{
				_txtPriceNested.TextChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode txtProductCodeNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCodeNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			if (_txtProductCodeNested != null)
			{
				_txtProductCodeNested.GetProduct -= obj;
			}
			_txtProductCodeNested = value;
			if (_txtProductCodeNested != null)
			{
				_txtProductCodeNested.GetProduct += obj;
			}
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

	internal virtual RadioButton rdoRetailPriceNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoRetailPriceNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoRetailPriceNested = value;
		}
	}

	internal virtual RadioButton rdoShopbaseNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoShopbaseNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoShopbaseNested = value;
		}
	}

	internal virtual Button btnGeneratePriceNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratePriceNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratePriceNested_Click;
			if (_btnGeneratePriceNested != null)
			{
				_btnGeneratePriceNested.Click -= value2;
			}
			_btnGeneratePriceNested = value;
			if (_btnGeneratePriceNested != null)
			{
				_btnGeneratePriceNested.Click += value2;
			}
		}
	}

	internal virtual TextBox txtValueNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValueNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtValueNested = value;
		}
	}

	internal virtual ComboBox cboActionsNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboActionsNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboActionsNested_SelectedIndexChanged;
			if (_cboActionsNested != null)
			{
				_cboActionsNested.SelectedIndexChanged -= value2;
			}
			_cboActionsNested = value;
			if (_cboActionsNested != null)
			{
				_cboActionsNested.SelectedIndexChanged += value2;
			}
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

	internal virtual GridEX grdAllRecordsNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecordsNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecordsNested = value;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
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

	internal virtual ComboBox cmbFilterType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFilterType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbFilterType = value;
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

	internal virtual ComboBox cmbFilterType1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFilterType1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbFilterType1 = value;
		}
	}

	internal virtual Button btnGenerateStructure
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateStructure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateStructure_Click;
			if (_btnGenerateStructure != null)
			{
				_btnGenerateStructure.Click -= value2;
			}
			_btnGenerateStructure = value;
			if (_btnGenerateStructure != null)
			{
				_btnGenerateStructure.Click += value2;
			}
		}
	}

	internal virtual Button btnGeneratedNestedBarcodeStructure
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratedNestedBarcodeStructure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratedNestedBarcodeStructure_Click;
			if (_btnGeneratedNestedBarcodeStructure != null)
			{
				_btnGeneratedNestedBarcodeStructure.Click -= value2;
			}
			_btnGeneratedNestedBarcodeStructure = value;
			if (_btnGeneratedNestedBarcodeStructure != null)
			{
				_btnGeneratedNestedBarcodeStructure.Click += value2;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.TabShopPrices = new System.Windows.Forms.TabControl();
		this.TabPgShopPrices = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpProductSelection = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.btnProductExecute = new System.Windows.Forms.Button();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.grpProductinfo = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnLoadSelectedProduct = new System.Windows.Forms.Button();
		this.txtPrice = new System.Windows.Forms.TextBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rdoRetailPrice = new System.Windows.Forms.RadioButton();
		this.rdoShopbase = new System.Windows.Forms.RadioButton();
		this.btnGeneratePrice = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.cboActions = new System.Windows.Forms.ComboBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.lblActions = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grpProduct = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.cmbFilterType = new System.Windows.Forms.ComboBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnGenerateStructure = new System.Windows.Forms.Button();
		this.TabpgNested = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.cmbFilterType1 = new System.Windows.Forms.ComboBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecordsNested = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.rdoRetailPriceNested = new System.Windows.Forms.RadioButton();
		this.rdoShopbaseNested = new System.Windows.Forms.RadioButton();
		this.btnGeneratePriceNested = new System.Windows.Forms.Button();
		this.txtValueNested = new System.Windows.Forms.TextBox();
		this.cboActionsNested = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkHoldNested = new System.Windows.Forms.CheckBox();
		this.btnClearNested = new System.Windows.Forms.Button();
		this.btnLoadSelectedProductNested = new System.Windows.Forms.Button();
		this.txtPriceNested = new System.Windows.Forms.TextBox();
		this.txtProductCodeNested = new Candela.uiCtrlProductCode();
		this.btnGenerateNested = new System.Windows.Forms.Button();
		this.lstShopInfoNested = new Candela.uiListControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnGeneratedNestedBarcodeStructure = new System.Windows.Forms.Button();
		this.TabShopPrices.SuspendLayout();
		this.TabPgShopPrices.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpProductSelection.SuspendLayout();
		this.grpProductinfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpProduct.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.TabpgNested.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsNested).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabShopPrices.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabShopPrices.Controls.Add(this.TabPgShopPrices);
		this.TabShopPrices.Controls.Add(this.TabpgNested);
		System.Windows.Forms.TabControl tabShopPrices = this.TabShopPrices;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabShopPrices.Location = location;
		System.Windows.Forms.TabControl tabShopPrices2 = this.TabShopPrices;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopPrices2.Margin = margin;
		this.TabShopPrices.Name = "TabShopPrices";
		System.Windows.Forms.TabControl tabShopPrices3 = this.TabShopPrices;
		location = new System.Drawing.Point(0, 0);
		tabShopPrices3.Padding = location;
		this.TabShopPrices.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopPrices4 = this.TabShopPrices;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabShopPrices4.Size = size;
		this.TabShopPrices.TabIndex = 0;
		this.TabPgShopPrices.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgShopPrices = this.TabPgShopPrices;
		location = new System.Drawing.Point(4, 22);
		tabPgShopPrices.Location = location;
		System.Windows.Forms.TabPage tabPgShopPrices2 = this.TabPgShopPrices;
		margin = new System.Windows.Forms.Padding(0);
		tabPgShopPrices2.Margin = margin;
		this.TabPgShopPrices.Name = "TabPgShopPrices";
		System.Windows.Forms.TabPage tabPgShopPrices3 = this.TabPgShopPrices;
		size = new System.Drawing.Size(1020, 530);
		tabPgShopPrices3.Size = size;
		this.TabPgShopPrices.TabIndex = 0;
		this.TabPgShopPrices.Text = "Shop Based Prices";
		this.TabPgShopPrices.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.grpProductSelection);
		this.GroupBox1.Controls.Add(this.btnGenerate);
		this.GroupBox1.Controls.Add(this.grpProductinfo);
		this.GroupBox1.Controls.Add(this.grpProduct);
		this.GroupBox1.Controls.Add(this.btnGenerateStructure);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpProductSelection.BackColor = System.Drawing.Color.Gray;
		this.grpProductSelection.Controls.Add(this.ctrlProductSelection);
		this.grpProductSelection.Controls.Add(this.btnProductExecute);
		this.grpProductSelection.Controls.Add(this.btnProductCancel);
		System.Windows.Forms.GroupBox groupBox3 = this.grpProductSelection;
		location = new System.Drawing.Point(260, 192);
		groupBox3.Location = location;
		this.grpProductSelection.Name = "grpProductSelection";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProductSelection;
		size = new System.Drawing.Size(772, 373);
		groupBox4.Size = size;
		this.grpProductSelection.TabIndex = 1;
		this.grpProductSelection.TabStop = false;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(9, 42);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(765, 308);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 38;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button = this.btnProductExecute;
		location = new System.Drawing.Point(657, 15);
		button.Location = location;
		this.btnProductExecute.Name = "btnProductExecute";
		System.Windows.Forms.Button button2 = this.btnProductExecute;
		size = new System.Drawing.Size(85, 22);
		button2.Size = size;
		this.btnProductExecute.TabIndex = 1;
		this.btnProductExecute.Tag = "HideText";
		this.btnProductExecute.Text = "Execute";
		this.btnProductExecute.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnProductCancel;
		location = new System.Drawing.Point(553, 15);
		button3.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button4 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 22);
		button4.Size = size;
		this.btnProductCancel.TabIndex = 0;
		this.btnProductCancel.Tag = "HideText";
		this.btnProductCancel.Text = "Cancel";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnGenerate;
		location = new System.Drawing.Point(248, 232);
		button5.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button6 = this.btnGenerate;
		size = new System.Drawing.Size(81, 24);
		button6.Size = size;
		this.btnGenerate.TabIndex = 1;
		this.btnGenerate.Tag = "HideText";
		this.btnGenerate.Text = "Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.grpProductinfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpProductinfo.Controls.Add(this.GroupBox3);
		this.grpProductinfo.Controls.Add(this.GroupBox2);
		System.Windows.Forms.GroupBox groupBox5 = this.grpProductinfo;
		location = new System.Drawing.Point(335, 11);
		groupBox5.Location = location;
		this.grpProductinfo.Name = "grpProductinfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpProductinfo;
		size = new System.Drawing.Size(672, 504);
		groupBox6.Size = size;
		this.grpProductinfo.TabIndex = 2;
		this.grpProductinfo.TabStop = false;
		this.grpProductinfo.Text = "Product info";
		this.GroupBox3.Controls.Add(this.chkHold);
		this.GroupBox3.Controls.Add(this.btnClear);
		this.GroupBox3.Controls.Add(this.btnLoadSelectedProduct);
		this.GroupBox3.Controls.Add(this.txtPrice);
		this.GroupBox3.Controls.Add(this.txtProductCode);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(6, 16);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(660, 44);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Product, Price Entry";
		this.chkHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHold;
		location = new System.Drawing.Point(396, 19);
		checkBox.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chkHold.TabIndex = 4;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnClear;
		location = new System.Drawing.Point(544, 15);
		button7.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button8 = this.btnClear;
		size = new System.Drawing.Size(100, 23);
		button8.Size = size;
		this.btnClear.TabIndex = 3;
		this.btnClear.Tag = "HideText";
		this.btnClear.Text = "Clear Grid";
		this.btnClear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLoadSelectedProduct;
		location = new System.Drawing.Point(446, 15);
		button9.Location = location;
		this.btnLoadSelectedProduct.Name = "btnLoadSelectedProduct";
		System.Windows.Forms.Button button10 = this.btnLoadSelectedProduct;
		size = new System.Drawing.Size(94, 23);
		button10.Size = size;
		this.btnLoadSelectedProduct.TabIndex = 2;
		this.btnLoadSelectedProduct.Tag = "";
		this.btnLoadSelectedProduct.Text = "Select Products";
		this.btnLoadSelectedProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPrice;
		location = new System.Drawing.Point(6, 16);
		textBox.Location = location;
		this.txtPrice.MaxLength = 8;
		this.txtPrice.Name = "txtPrice";
		System.Windows.Forms.TextBox textBox2 = this.txtPrice;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtPrice.TabIndex = 0;
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = false;
		this.txtProductCode.ApplyLineItemFilter = false;
		this.txtProductCode.BarcodeType = "";
		this.txtProductCode.batchNo = "";
		this.txtProductCode.ClearAfterSelection = true;
		this.txtProductCode.CombinitionCode = "";
		this.txtProductCode.CombinitionID = 0;
		this.txtProductCode.CombinitionName = "";
		this.txtProductCode.CompleteLengthWhenEmpty = true;
		this.txtProductCode.ConFactor = 1.0;
		this.txtProductCode.CostPrice = 0.0;
		this.txtProductCode.CustomerBarCodeEnabled = true;
		this.txtProductCode.EditMask = null;
		this.txtProductCode.EnableMissedSale = false;
		this.txtProductCode.EnableProductCodeSecurity = false;
		this.txtProductCode.FilterByLineItemCombo = null;
		this.txtProductCode.HSCode = "";
		this.txtProductCode.IsLoyaltyClubItem = false;
		this.txtProductCode.IsNestedBarcode = false;
		this.txtProductCode.IsNewRecord = false;
		this.txtProductCode.IsOneLoadLineItem = false;
		this.txtProductCode.IsWeightedBarcode = false;
		this.txtProductCode.KeepFocus = true;
		this.txtProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.LastSelectedLineItem = null;
		this.txtProductCode.LineItemID = 0;
		this.txtProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtProductCode;
		location = new System.Drawing.Point(116, 16);
		obj3.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
		this.txtProductCode.NotForDiscount = false;
		this.txtProductCode.Price = 0.0;
		this.txtProductCode.ProdControl = null;
		this.txtProductCode.ProductCode = "";
		this.txtProductCode.ProductCombinitionID = 0;
		this.txtProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductID = 0;
		this.txtProductCode.ProductItemID = 0;
		this.txtProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.Remarks = "";
		this.txtProductCode.RFIDProduct = false;
		this.txtProductCode.RFIDScanned = true;
		this.txtProductCode.RFIDWhere = false;
		this.txtProductCode.RRP = 0.0;
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtProductCode;
		size = new System.Drawing.Size(278, 20);
		obj4.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 1;
		this.txtProductCode.Tag = "IsRequired";
		this.txtProductCode.Tax_at_Retail_Price = false;
		this.txtProductCode.Unit = "";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(6, 60);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(660, 439);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox4.Controls.Add(this.rdoRetailPrice);
		this.GroupBox4.Controls.Add(this.rdoShopbase);
		this.GroupBox4.Controls.Add(this.btnGeneratePrice);
		this.GroupBox4.Controls.Add(this.txtValue);
		this.GroupBox4.Controls.Add(this.cboActions);
		this.GroupBox4.Controls.Add(this.lblValue);
		this.GroupBox4.Controls.Add(this.lblActions);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(7, 7);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(647, 49);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.rdoRetailPrice.AutoSize = true;
		this.rdoRetailPrice.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoRetailPrice;
		location = new System.Drawing.Point(113, 15);
		radioButton.Location = location;
		this.rdoRetailPrice.Name = "rdoRetailPrice";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoRetailPrice;
		size = new System.Drawing.Size(79, 17);
		radioButton2.Size = size;
		this.rdoRetailPrice.TabIndex = 6;
		this.rdoRetailPrice.TabStop = true;
		this.rdoRetailPrice.Text = "Retail Price";
		this.rdoRetailPrice.UseVisualStyleBackColor = true;
		this.rdoShopbase.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoShopbase;
		location = new System.Drawing.Point(6, 16);
		radioButton3.Location = location;
		this.rdoShopbase.Name = "rdoShopbase";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoShopbase;
		size = new System.Drawing.Size(104, 17);
		radioButton4.Size = size;
		this.rdoShopbase.TabIndex = 5;
		this.rdoShopbase.Text = "Shop Base Price";
		this.rdoShopbase.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnGeneratePrice;
		location = new System.Drawing.Point(538, 11);
		button11.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button12 = this.btnGeneratePrice;
		size = new System.Drawing.Size(99, 23);
		button12.Size = size;
		this.btnGeneratePrice.TabIndex = 4;
		this.btnGeneratePrice.Text = "Generate Price";
		this.btnGeneratePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtValue;
		location = new System.Drawing.Point(431, 12);
		textBox3.Location = location;
		this.txtValue.MaxLength = 15;
		this.txtValue.Name = "txtValue";
		System.Windows.Forms.TextBox textBox4 = this.txtValue;
		size = new System.Drawing.Size(101, 20);
		textBox4.Size = size;
		this.txtValue.TabIndex = 3;
		this.txtValue.TabStop = false;
		this.txtValue.Tag = "";
		this.cboActions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboActions.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboActions;
		location = new System.Drawing.Point(244, 12);
		comboBox.Location = location;
		this.cboActions.Name = "cboActions";
		System.Windows.Forms.ComboBox comboBox2 = this.cboActions;
		size = new System.Drawing.Size(143, 21);
		comboBox2.Size = size;
		this.cboActions.TabIndex = 1;
		this.cboActions.Tag = "";
		System.Windows.Forms.Label label = this.lblValue;
		location = new System.Drawing.Point(389, 15);
		label.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label2 = this.lblValue;
		size = new System.Drawing.Size(43, 15);
		label2.Size = size;
		this.lblValue.TabIndex = 2;
		this.lblValue.Text = "Value";
		System.Windows.Forms.Label label3 = this.lblActions;
		location = new System.Drawing.Point(196, 16);
		label3.Location = location;
		this.lblActions.Name = "lblActions";
		System.Windows.Forms.Label label4 = this.lblActions;
		size = new System.Drawing.Size(46, 15);
		label4.Size = size;
		this.lblActions.TabIndex = 0;
		this.lblActions.Text = "Action";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 91);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(644, 347);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 60);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(649, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 2;
		this.UiCtrlGridBar1.TabStop = false;
		this.grpProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpProduct.Controls.Add(this.GroupBox8);
		this.grpProduct.Controls.Add(this.lstShopInfo);
		this.grpProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.grpProduct;
		location = new System.Drawing.Point(8, 11);
		groupBox13.Location = location;
		this.grpProduct.Name = "grpProduct";
		System.Windows.Forms.GroupBox groupBox14 = this.grpProduct;
		size = new System.Drawing.Size(234, 502);
		groupBox14.Size = size;
		this.grpProduct.TabIndex = 0;
		this.grpProduct.TabStop = false;
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox8.Controls.Add(this.cmbFilterType);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox8;
		location = new System.Drawing.Point(6, 445);
		groupBox15.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox8;
		size = new System.Drawing.Size(222, 45);
		groupBox16.Size = size;
		this.GroupBox8.TabIndex = 1;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Show Products";
		this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFilterType.FormattingEnabled = true;
		this.cmbFilterType.Items.AddRange(new object[2] { "All Products", "Show Active Products only" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbFilterType;
		location = new System.Drawing.Point(21, 17);
		comboBox3.Location = location;
		this.cmbFilterType.Name = "cmbFilterType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbFilterType;
		size = new System.Drawing.Size(179, 21);
		comboBox4.Size = size;
		this.cmbFilterType.TabIndex = 9;
		this.cmbFilterType.Tag = "";
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = "lblShops";
		this.lstShopInfo.HeadingText = "Shops";
		Candela.uiListControl obj5 = this.lstShopInfo;
		location = new System.Drawing.Point(5, 11);
		obj5.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 428);
		obj6.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button13 = this.btnGenerateStructure;
		location = new System.Drawing.Point(248, 262);
		button13.Location = location;
		this.btnGenerateStructure.Name = "btnGenerateStructure";
		System.Windows.Forms.Button button14 = this.btnGenerateStructure;
		size = new System.Drawing.Size(81, 24);
		button14.Size = size;
		this.btnGenerateStructure.TabIndex = 2;
		this.btnGenerateStructure.Tag = "HideText";
		this.btnGenerateStructure.Text = "Load Grid";
		this.btnGenerateStructure.UseVisualStyleBackColor = true;
		this.TabpgNested.Controls.Add(this.GroupBox9);
		this.TabpgNested.Controls.Add(this.GroupBox7);
		this.TabpgNested.Controls.Add(this.GroupBox6);
		this.TabpgNested.Controls.Add(this.GroupBox5);
		this.TabpgNested.Controls.Add(this.btnGenerateNested);
		this.TabpgNested.Controls.Add(this.lstShopInfoNested);
		System.Windows.Forms.TabPage tabpgNested = this.TabpgNested;
		location = new System.Drawing.Point(4, 22);
		tabpgNested.Location = location;
		this.TabpgNested.Name = "TabpgNested";
		System.Windows.Forms.TabPage tabpgNested2 = this.TabpgNested;
		margin = new System.Windows.Forms.Padding(3);
		tabpgNested2.Padding = margin;
		System.Windows.Forms.TabPage tabpgNested3 = this.TabpgNested;
		size = new System.Drawing.Size(1020, 530);
		tabpgNested3.Size = size;
		this.TabpgNested.TabIndex = 1;
		this.TabpgNested.Text = "Shop Based Nested Product Prices";
		this.TabpgNested.UseVisualStyleBackColor = true;
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox9.Controls.Add(this.cmbFilterType1);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox9;
		location = new System.Drawing.Point(8, 418);
		groupBox17.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox9;
		size = new System.Drawing.Size(252, 55);
		groupBox18.Size = size;
		this.GroupBox9.TabIndex = 15;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Show Products";
		this.cmbFilterType1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFilterType1.FormattingEnabled = true;
		this.cmbFilterType1.Items.AddRange(new object[2] { "All Products", "Show Active Products only" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbFilterType1;
		location = new System.Drawing.Point(24, 21);
		comboBox5.Location = location;
		this.cmbFilterType1.Name = "cmbFilterType1";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbFilterType1;
		size = new System.Drawing.Size(210, 21);
		comboBox6.Size = size;
		this.cmbFilterType1.TabIndex = 10;
		this.cmbFilterType1.Tag = "";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecordsNested);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox7;
		location = new System.Drawing.Point(291, 128);
		groupBox19.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox7;
		size = new System.Drawing.Size(721, 398);
		groupBox20.Size = size;
		this.GroupBox7.TabIndex = 14;
		this.GroupBox7.TabStop = false;
		this.grdAllRecordsNested.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecordsNested.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecordsNested.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsNested.EmptyRows = true;
		this.grdAllRecordsNested.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsNested.GroupByBoxVisible = false;
		this.grdAllRecordsNested.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecordsNested;
		location = new System.Drawing.Point(3, 47);
		gridEX3.Location = location;
		this.grdAllRecordsNested.Name = "grdAllRecordsNested";
		this.grdAllRecordsNested.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecordsNested;
		size = new System.Drawing.Size(715, 348);
		gridEX4.Size = size;
		this.grdAllRecordsNested.TabIndex = 3;
		this.grdAllRecordsNested.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.UiCtrlGridBar2.Dock = System.Windows.Forms.DockStyle.Top;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 16);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecordsNested;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(715, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 4;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox6.Controls.Add(this.rdoRetailPriceNested);
		this.GroupBox6.Controls.Add(this.rdoShopbaseNested);
		this.GroupBox6.Controls.Add(this.btnGeneratePriceNested);
		this.GroupBox6.Controls.Add(this.txtValueNested);
		this.GroupBox6.Controls.Add(this.cboActionsNested);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(291, 72);
		groupBox21.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		size = new System.Drawing.Size(721, 50);
		groupBox22.Size = size;
		this.GroupBox6.TabIndex = 13;
		this.GroupBox6.TabStop = false;
		this.rdoRetailPriceNested.AutoSize = true;
		this.rdoRetailPriceNested.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoRetailPriceNested;
		location = new System.Drawing.Point(113, 15);
		radioButton5.Location = location;
		this.rdoRetailPriceNested.Name = "rdoRetailPriceNested";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoRetailPriceNested;
		size = new System.Drawing.Size(79, 17);
		radioButton6.Size = size;
		this.rdoRetailPriceNested.TabIndex = 6;
		this.rdoRetailPriceNested.TabStop = true;
		this.rdoRetailPriceNested.Text = "Retail Price";
		this.rdoRetailPriceNested.UseVisualStyleBackColor = true;
		this.rdoShopbaseNested.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoShopbaseNested;
		location = new System.Drawing.Point(6, 15);
		radioButton7.Location = location;
		this.rdoShopbaseNested.Name = "rdoShopbaseNested";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoShopbaseNested;
		size = new System.Drawing.Size(104, 17);
		radioButton8.Size = size;
		this.rdoShopbaseNested.TabIndex = 5;
		this.rdoShopbaseNested.Text = "Shop Base Price";
		this.rdoShopbaseNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnGeneratePriceNested;
		location = new System.Drawing.Point(538, 11);
		button15.Location = location;
		this.btnGeneratePriceNested.Name = "btnGeneratePriceNested";
		System.Windows.Forms.Button button16 = this.btnGeneratePriceNested;
		size = new System.Drawing.Size(99, 23);
		button16.Size = size;
		this.btnGeneratePriceNested.TabIndex = 4;
		this.btnGeneratePriceNested.Text = "Generate Price";
		this.btnGeneratePriceNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtValueNested;
		location = new System.Drawing.Point(431, 12);
		textBox5.Location = location;
		this.txtValueNested.MaxLength = 15;
		this.txtValueNested.Name = "txtValueNested";
		System.Windows.Forms.TextBox textBox6 = this.txtValueNested;
		size = new System.Drawing.Size(101, 20);
		textBox6.Size = size;
		this.txtValueNested.TabIndex = 3;
		this.txtValueNested.TabStop = false;
		this.txtValueNested.Tag = "";
		this.cboActionsNested.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboActionsNested.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboActionsNested;
		location = new System.Drawing.Point(244, 12);
		comboBox7.Location = location;
		this.cboActionsNested.Name = "cboActionsNested";
		System.Windows.Forms.ComboBox comboBox8 = this.cboActionsNested;
		size = new System.Drawing.Size(143, 21);
		comboBox8.Size = size;
		this.cboActionsNested.TabIndex = 1;
		this.cboActionsNested.Tag = "";
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(389, 15);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(43, 15);
		label6.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Value";
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(196, 16);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(46, 15);
		label8.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Action";
		this.GroupBox5.Controls.Add(this.chkHoldNested);
		this.GroupBox5.Controls.Add(this.btnClearNested);
		this.GroupBox5.Controls.Add(this.btnLoadSelectedProductNested);
		this.GroupBox5.Controls.Add(this.txtPriceNested);
		this.GroupBox5.Controls.Add(this.txtProductCodeNested);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox5;
		location = new System.Drawing.Point(291, 22);
		groupBox23.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox5;
		size = new System.Drawing.Size(721, 44);
		groupBox24.Size = size;
		this.GroupBox5.TabIndex = 12;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Product, Price Entry";
		this.chkHoldNested.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHoldNested;
		location = new System.Drawing.Point(396, 19);
		checkBox3.Location = location;
		this.chkHoldNested.Name = "chkHoldNested";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHoldNested;
		size = new System.Drawing.Size(48, 17);
		checkBox4.Size = size;
		this.chkHoldNested.TabIndex = 4;
		this.chkHoldNested.Text = "Hold";
		this.chkHoldNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnClearNested;
		location = new System.Drawing.Point(544, 15);
		button17.Location = location;
		this.btnClearNested.Name = "btnClearNested";
		System.Windows.Forms.Button button18 = this.btnClearNested;
		size = new System.Drawing.Size(100, 23);
		button18.Size = size;
		this.btnClearNested.TabIndex = 3;
		this.btnClearNested.Tag = "HideText";
		this.btnClearNested.Text = "Clear Grid";
		this.btnClearNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLoadSelectedProductNested;
		location = new System.Drawing.Point(446, 15);
		button19.Location = location;
		this.btnLoadSelectedProductNested.Name = "btnLoadSelectedProductNested";
		System.Windows.Forms.Button button20 = this.btnLoadSelectedProductNested;
		size = new System.Drawing.Size(94, 23);
		button20.Size = size;
		this.btnLoadSelectedProductNested.TabIndex = 2;
		this.btnLoadSelectedProductNested.Tag = "";
		this.btnLoadSelectedProductNested.Text = "Select Products";
		this.btnLoadSelectedProductNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox7 = this.txtPriceNested;
		location = new System.Drawing.Point(6, 16);
		textBox7.Location = location;
		this.txtPriceNested.MaxLength = 8;
		this.txtPriceNested.Name = "txtPriceNested";
		System.Windows.Forms.TextBox textBox8 = this.txtPriceNested;
		size = new System.Drawing.Size(102, 20);
		textBox8.Size = size;
		this.txtPriceNested.TabIndex = 0;
		this.txtProductCodeNested.AllowHold = false;
		this.txtProductCodeNested.AllowiWeightBarCodeScanning = false;
		this.txtProductCodeNested.ApplyLineItemFilter = false;
		this.txtProductCodeNested.BarcodeType = "";
		this.txtProductCodeNested.batchNo = "";
		this.txtProductCodeNested.ClearAfterSelection = true;
		this.txtProductCodeNested.CombinitionCode = "";
		this.txtProductCodeNested.CombinitionID = 0;
		this.txtProductCodeNested.CombinitionName = "";
		this.txtProductCodeNested.CompleteLengthWhenEmpty = true;
		this.txtProductCodeNested.ConFactor = 1.0;
		this.txtProductCodeNested.CostPrice = 0.0;
		this.txtProductCodeNested.CustomerBarCodeEnabled = true;
		this.txtProductCodeNested.EditMask = null;
		this.txtProductCodeNested.EnableMissedSale = false;
		this.txtProductCodeNested.EnableProductCodeSecurity = false;
		this.txtProductCodeNested.FilterByLineItemCombo = null;
		this.txtProductCodeNested.HSCode = "";
		this.txtProductCodeNested.IsLoyaltyClubItem = false;
		this.txtProductCodeNested.IsNestedBarcode = false;
		this.txtProductCodeNested.IsNewRecord = false;
		this.txtProductCodeNested.IsOneLoadLineItem = false;
		this.txtProductCodeNested.IsWeightedBarcode = false;
		this.txtProductCodeNested.KeepFocus = true;
		this.txtProductCodeNested.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.LastSelectedLineItem = null;
		this.txtProductCodeNested.LineItemID = 0;
		this.txtProductCodeNested.LineItemName = "";
		Candela.uiCtrlProductCode obj7 = this.txtProductCodeNested;
		location = new System.Drawing.Point(116, 16);
		obj7.Location = location;
		this.txtProductCodeNested.Name = "txtProductCodeNested";
		this.txtProductCodeNested.NestedBarcodeID = 0L;
		this.txtProductCodeNested.NestedBarcodePackQty = 0.0;
		this.txtProductCodeNested.NewMode = false;
		this.txtProductCodeNested.NotForDiscount = false;
		this.txtProductCodeNested.Price = 0.0;
		this.txtProductCodeNested.ProdControl = null;
		this.txtProductCodeNested.ProductCode = "";
		this.txtProductCodeNested.ProductCombinitionID = 0;
		this.txtProductCodeNested.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.ProductID = 0;
		this.txtProductCodeNested.ProductItemID = 0;
		this.txtProductCodeNested.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.Remarks = "";
		this.txtProductCodeNested.RFIDProduct = false;
		this.txtProductCodeNested.RFIDScanned = true;
		this.txtProductCodeNested.RFIDWhere = false;
		this.txtProductCodeNested.RRP = 0.0;
		this.txtProductCodeNested.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCodeNested.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj8 = this.txtProductCodeNested;
		size = new System.Drawing.Size(278, 20);
		obj8.Size = size;
		this.txtProductCodeNested.SizeCode = "";
		this.txtProductCodeNested.SizeID = 0;
		this.txtProductCodeNested.SizeName = "";
		this.txtProductCodeNested.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCodeNested.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProductCodeNested.Stock = 0.0;
		this.txtProductCodeNested.SupplierID = "";
		this.txtProductCodeNested.TabIndex = 1;
		this.txtProductCodeNested.Tag = "IsRequired";
		this.txtProductCodeNested.Tax_at_Retail_Price = false;
		this.txtProductCodeNested.Unit = "";
		this.txtProductCodeNested.UsingForSessions = false;
		this.txtProductCodeNested.VAT = 0.0;
		this.txtProductCodeNested.VatType = "";
		this.txtProductCodeNested.VatValue = 0.0;
		this.txtProductCodeNested.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.btnGenerateNested.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button21 = this.btnGenerateNested;
		location = new System.Drawing.Point(6, 474);
		button21.Location = location;
		this.btnGenerateNested.Name = "btnGenerateNested";
		System.Windows.Forms.Button button22 = this.btnGenerateNested;
		size = new System.Drawing.Size(254, 27);
		button22.Size = size;
		this.btnGenerateNested.TabIndex = 11;
		this.btnGenerateNested.Tag = "HideText";
		this.btnGenerateNested.Text = "Generate";
		this.btnGenerateNested.UseVisualStyleBackColor = true;
		this.lstShopInfoNested.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfoNested.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstShopInfoNested.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfoNested.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfoNested.disableWhenChecked = false;
		this.lstShopInfoNested.FBREnabled = false;
		this.lstShopInfoNested.HeadingLabelName = "lblShops";
		this.lstShopInfoNested.HeadingText = "Shops";
		Candela.uiListControl obj9 = this.lstShopInfoNested;
		location = new System.Drawing.Point(8, 6);
		obj9.Location = location;
		this.lstShopInfoNested.Name = "lstShopInfoNested";
		this.lstShopInfoNested.OnlyActiveShops = false;
		this.lstShopInfoNested.OnlyReplicatedShops = false;
		this.lstShopInfoNested.ShopOwnerID = null;
		this.lstShopInfoNested.ShowAddNewButton = false;
		this.lstShopInfoNested.ShowFilterButton = true;
		this.lstShopInfoNested.ShowInverse = true;
		this.lstShopInfoNested.ShowMagnifierButton = false;
		this.lstShopInfoNested.ShowNoCheck = false;
		this.lstShopInfoNested.ShowResetAllButton = false;
		this.lstShopInfoNested.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstShopInfoNested;
		size = new System.Drawing.Size(277, 397);
		obj10.Size = size;
		this.lstShopInfoNested.TabIndex = 1;
		this.lstShopInfoNested.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button29.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button30 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button31.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button32 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button33.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button34 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button35.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button36 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button37.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button38 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button39.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button40 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button41 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button41.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button42 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnLoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button43 = this.btnLoadProducts;
		location = new System.Drawing.Point(819, -1);
		button43.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button44 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 48);
		button44.Size = size;
		this.btnLoadProducts.TabIndex = 10;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnLoadProducts);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button45 = this.btnHelp;
		location = new System.Drawing.Point(914, 5);
		button45.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button46 = this.btnHelp;
		size = new System.Drawing.Size(27, 35);
		button46.Size = size;
		this.btnHelp.TabIndex = 11;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.btnGeneratedNestedBarcodeStructure.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button47 = this.btnGeneratedNestedBarcodeStructure;
		location = new System.Drawing.Point(6, 501);
		button47.Location = location;
		this.btnGeneratedNestedBarcodeStructure.Name = "btnGeneratedNestedBarcodeStructure";
		System.Windows.Forms.Button button48 = this.btnGeneratedNestedBarcodeStructure;
		size = new System.Drawing.Size(254, 27);
		button48.Size = size;
		this.btnGeneratedNestedBarcodeStructure.TabIndex = 12;
		this.btnGeneratedNestedBarcodeStructure.Tag = "HideText";
		this.btnGeneratedNestedBarcodeStructure.Text = "Load Grid";
		this.btnGeneratedNestedBarcodeStructure.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopPrices);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDefShopPrices";
		this.Text = "Defination of Shop based prices";
		this.TabShopPrices.ResumeLayout(false);
		this.TabPgShopPrices.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpProductSelection.ResumeLayout(false);
		this.grpProductinfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpProduct.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.TabpgNested.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsNested).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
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
			if (cmbFilterType.Items.Count > 0)
			{
				cmbFilterType.SelectedIndex = 0;
			}
			if (cmbFilterType1.Items.Count > 0)
			{
				cmbFilterType1.SelectedIndex = 0;
			}
			DataView filterDataFromDataTable;
			DataView filterDataFromDataTable2;
			if (global::Utility.Utility.gblnMultiCurrencyON & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0))
			{
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action ID]<>2");
				filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action ID]<>2 and [Action ID]<>5");
			}
			else
			{
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action ID]<>2 and [Action ID]<>5");
				filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action ID]<>2 and [Action ID]<>5");
			}
			cboActions.ValueMember = "Action ID";
			cboActions.DisplayMember = "Action Name";
			cboActions.DataSource = filterDataFromDataTable;
			cboActionsNested.ValueMember = "Action ID";
			cboActionsNested.DisplayMember = "Action Name";
			cboActionsNested.DataSource = filterDataFromDataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			switch (mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			}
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
			intPkId = 0;
			cboActions.SelectedIndex = 0;
			txtValue.Text = string.Empty;
			txtPrice.Text = string.Empty;
			lstShopInfo.ConfigureControl();
			lstShopInfo.Refresh();
			grdAllRecords.DataSource = null;
			grpProductSelection.Visible = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out chkHoldProduct);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHold.Checked = chkHoldProduct;
			cboActionsNested.SelectedIndex = 0;
			txtValueNested.Text = string.Empty;
			txtPriceNested.Text = string.Empty;
			lstShopInfoNested.ConfigureControl();
			lstShopInfoNested.Refresh();
			grdAllRecordsNested.DataSource = null;
			chkHoldNested.Checked = chkHoldProduct;
			btnLoadSelectedProductNested.BackColor = Color.Transparent;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			rdoRetailPrice.Enabled = true;
			rdoShopbase.Enabled = true;
			rdoRetailPriceNested.Enabled = true;
			rdoShopbaseNested.Enabled = true;
			btnCancel.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnNew.Enabled = true;
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			grdAllRecords.Enabled = true;
			grdAllRecordsNested.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				if (Mode == global::Utility.Utility.EnumDataMode.New && grdAllRecords.RecordCount <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgArticlePriceValidation"));
					txtProductCode.Focus();
					return false;
				}
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					DataTable dataTable = new DataTable();
					object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfo.SelectedIDs + ")";
					dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
					if (dataTable.Rows.Count > 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return false;
					}
					if ((dataTable == null) | (dataTable.Rows.Count == 1))
					{
						dataTable = null;
						obj = string.Empty;
						obj = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfo.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfo.SelectedIDs + ") ";
						dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
						if (dataTable.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
							return false;
						}
					}
				}
				FillModel();
			}
			else
			{
				if (Mode == global::Utility.Utility.EnumDataMode.New && grdAllRecordsNested.RecordCount <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgArticlePriceValidation"));
					txtProductCodeNested.Focus();
					return false;
				}
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					DataTable dataTable2 = new DataTable();
					object obj2 = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfoNested.SelectedIDs + ")";
					dataTable2 = new DAL.DALReports().GetDataTable(Conversions.ToString(obj2));
					if (dataTable2.Rows.Count > 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return false;
					}
					if ((dataTable2 == null) | (dataTable2.Rows.Count == 1))
					{
						dataTable2 = null;
						obj2 = string.Empty;
						obj2 = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfoNested.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfoNested.SelectedIDs + ") ";
						dataTable2 = new DAL.DALReports().GetDataTable(Conversions.ToString(obj2));
						if (dataTable2.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
							return false;
						}
					}
				}
				FillModel();
			}
			return true;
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
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
				Application.DoEvents();
				mobjModel = new List<ShopBasedProductPrice>();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				DataTable changes = dataTable.GetChanges(DataRowState.Modified);
				DataTable changes2 = dataTable.GetChanges(DataRowState.Added);
				Application.DoEvents();
				ShopBasedProductPrice ObjModal = default(ShopBasedProductPrice);
				if ((changes != null && changes.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref ObjModal, changes);
				}
				if ((changes2 != null && changes2.Rows.Count != 0) ? true : false)
				{
					FillDetail(ref ObjModal, changes2);
				}
				Application.DoEvents();
				grdAllRecords.UpdateData();
				DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
				dataTable2.AcceptChanges();
				foreach (DataRow row in dataTable2.Rows)
				{
					if (PIDs.Contains(Conversions.ToInteger(row[2])))
					{
						PIDs.Remove(Conversions.ToInteger(row[2]));
					}
				}
				DeletedPIDs = string.Join(",", PIDs);
			}
			else
			{
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
				Application.DoEvents();
				mobjModelNested = new List<ShopBasedNestedProductPrice>();
				DataTable dataTable3 = (DataTable)grdAllRecordsNested.DataSource;
				DataTable changes3 = dataTable3.GetChanges(DataRowState.Modified);
				DataTable changes4 = dataTable3.GetChanges(DataRowState.Added);
				Application.DoEvents();
				ShopBasedNestedProductPrice ObjModal2 = default(ShopBasedNestedProductPrice);
				if ((changes3 != null && changes3.Rows.Count != 0) ? true : false)
				{
					FillDetailNested(ref ObjModal2, changes3);
				}
				if ((changes4 != null && changes4.Rows.Count != 0) ? true : false)
				{
					FillDetailNested(ref ObjModal2, changes4);
				}
				Application.DoEvents();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetailNested(ref ShopBasedNestedProductPrice ObjModal, DataTable dtSet)
	{
		checked
		{
			try
			{
				foreach (DataRow row in dtSet.Rows)
				{
					Application.DoEvents();
					int num = grdAllRecordsNested.RootTable.Columns.Count - 1;
					int num2 = 12;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						ObjModal = new ShopBasedNestedProductPrice();
						ShopBasedNestedProductPrice shopBasedNestedProductPrice = ObjModal;
						shopBasedNestedProductPrice.ShopID = GetShopID(grdAllRecordsNested.RootTable.Columns[num2].Caption.ToString());
						shopBasedNestedProductPrice.ProductItemID = Conversions.ToInteger(row[2]);
						shopBasedNestedProductPrice.Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[num2].ToString(), string.Empty, TextCompare: false) == 0, 0, row[num2].ToString()));
						shopBasedNestedProductPrice.NestedItemID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[3])), 0, RuntimeHelpers.GetObjectValue(row[3])));
						shopBasedNestedProductPrice.Lastupdate = DateTime.Now;
						shopBasedNestedProductPrice.ActivityLog.ShopID = -1;
						shopBasedNestedProductPrice.ActivityLog.ScreenTitle = TabPgShopPrices.Text;
						shopBasedNestedProductPrice.ActivityLog.LogGroup = "Configuration -> Misc";
						shopBasedNestedProductPrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						shopBasedNestedProductPrice = null;
						Application.DoEvents();
						mobjModelNested.Add(ObjModal);
						num2++;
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
	}

	public void FillDetail(ref ShopBasedProductPrice ObjModal, DataTable dtSet)
	{
		checked
		{
			try
			{
				foreach (DataRow row in dtSet.Rows)
				{
					Application.DoEvents();
					int num = grdAllRecords.RootTable.Columns.Count - 2;
					int num2 = 9;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						ObjModal = new ShopBasedProductPrice();
						ShopBasedProductPrice shopBasedProductPrice = ObjModal;
						shopBasedProductPrice.ShopID = GetShopID(grdAllRecords.RootTable.Columns[num2].Caption.ToString());
						shopBasedProductPrice.SKUItemID = Conversions.ToInteger(row[2]);
						shopBasedProductPrice.Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[num2].ToString(), string.Empty, TextCompare: false) == 0, 0, row[num2].ToString()));
						shopBasedProductPrice.LastUpdate = DateTime.Now;
						shopBasedProductPrice.ActivityLog.ShopID = -1;
						shopBasedProductPrice.ActivityLog.ScreenTitle = TabPgShopPrices.Text;
						shopBasedProductPrice.ActivityLog.LogGroup = "Configuration -> Misc";
						shopBasedProductPrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						shopBasedProductPrice = null;
						Application.DoEvents();
						mobjModel.Add(ObjModal);
						num2++;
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
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						if (new ShopbasedPriceDAL().Add(mobjModel, DeletedPIDs, lstShopInfo.SelectedIDs))
						{
							PIDs.Clear();
							DeletedPIDs = "";
							Application.DoEvents();
							ReSetControls();
							Application.DoEvents();
						}
					}
				}
			}
			else if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult2 = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult2 == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					if (new ShopbasedPriceDAL().AddNested(mobjModelNested))
					{
						Application.DoEvents();
						ReSetControls();
						Application.DoEvents();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void PoulateNestedGrid()
	{
		string text = string.Empty;
		string strCondition = string.Empty;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfoNested.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
					lstShopInfoNested.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgLoadingDataInfo"), this);
				btnGenerateNested.Enabled = false;
				DTProducts = new DataTable();
				Application.DoEvents();
				DTProducts = new ShopbasedPriceDAL().GetNestedProducts();
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedShopNested();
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
					Application.DoEvents();
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["ShopCode"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["ShopCode"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				DataTable dataSource = DTProducts.Clone();
				grdAllRecordsNested.DataSource = dataSource;
				grdAllRecordsNested.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				foreach (object selectedItem in lstShopInfoNested.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					Application.DoEvents();
					DataRowView dataRowView = (DataRowView)objectValue;
					text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Shop ID"].ToString()) : (text + dataRowView["Shop ID"].ToString()));
				}
				if (text.Trim().Length > 0)
				{
					strCondition = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType1.SelectedItem, "All Products", TextCompare: false)) ? ("  Where tblDefProducts.status=1 and dbo.tblDefNestedProductPriceShopBased.Shop_id in (" + text + ") ") : ("  Where dbo.tblDefNestedProductPriceShopBased.Shop_id in (" + text + ") "));
				}
				DataTable dataTable2 = new DataTable();
				Application.DoEvents();
				dataTable2 = new ShopbasedPriceDAL().LoadExistingArticlesPricesNested(strCondition);
				if (dataTable2.Rows.Count > 0)
				{
					int num5 = 0;
					int num6 = 0;
					DataTable dataTable3 = new DataTable();
					dataTable3 = new ShopbasedPriceDAL().LoadShopsbasedPricesNested();
					foreach (DataRow row in dataTable2.Rows)
					{
						Application.DoEvents();
						if (Conversions.ToDouble(row[3].ToString()) == (double)num5)
						{
							continue;
						}
						DataRow dataRow2 = DTProducts.NewRow();
						dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
						dataRow2[5] = RuntimeHelpers.GetObjectValue(row[5]);
						dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
						dataRow2[11] = RuntimeHelpers.GetObjectValue(row[11]);
						dataRow2[10] = RuntimeHelpers.GetObjectValue(row[10]);
						dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
						dataRow2[6] = RuntimeHelpers.GetObjectValue(row[6]);
						dataRow2[7] = RuntimeHelpers.GetObjectValue(row[7]);
						dataRow2[9] = RuntimeHelpers.GetObjectValue(row[9]);
						dataRow2[8] = RuntimeHelpers.GetObjectValue(row[8]);
						DataRow[] array = dataTable3.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Item ID] = ", row[2]), " AND [Nested ID] = "), row[3])));
						foreach (DataColumn column in DTProducts.Columns)
						{
							DataRow[] array2 = array;
							foreach (DataRow dataRow3 in array2)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Shop Code"].ToString(), column.Caption.ToString(), TextCompare: false) == 0)
								{
									dataRow2[column.Caption] = RuntimeHelpers.GetObjectValue(dataRow3["Price"]);
								}
							}
						}
						num5 = Conversions.ToInteger(row[3].ToString());
						num6 = Conversions.ToInteger(row[1].ToString());
						DTProducts.Rows.Add(dataRow2);
					}
				}
				DTProducts.AcceptChanges();
				grdAllRecordsNested.DataSource = DTProducts;
				grdAllRecordsNested.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				btnGenerateNested.Enabled = true;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void PoulateGrid()
	{
		string text = string.Empty;
		string strCondition = string.Empty;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfo.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
					lstShopInfo.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgLoadingDataInfo"), this);
				btnGenerate.Enabled = false;
				DTProducts = new DataTable();
				Application.DoEvents();
				DTProducts = new ShopbasedPriceDAL().GetProducts();
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedShop();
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
					Application.DoEvents();
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["ShopCode"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["ShopCode"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				DataColumn column = new DataColumn("Delete", typeof(string));
				DTProducts.Columns.Add(column);
				DataTable dataSource = DTProducts.Clone();
				grdAllRecords.DataSource = dataSource;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				foreach (object selectedItem in lstShopInfo.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					Application.DoEvents();
					DataRowView dataRowView = (DataRowView)objectValue;
					text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Shop ID"].ToString()) : (text + dataRowView["Shop ID"].ToString()));
				}
				if (text.Trim().Length > 0)
				{
					strCondition = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false)) ? ("  Where tblDefProducts.status=1 and dbo.tblDefProductPriceShopBased.Shop_id in (" + text + ") ") : ("  Where dbo.tblDefProductPriceShopBased.Shop_id in (" + text + ") "));
				}
				DataTable dataTable2 = new DataTable();
				Application.DoEvents();
				dataTable2 = new ShopbasedPriceDAL().LoadExistingArticlesPrices(strCondition);
				if (dataTable2.Rows.Count > 0)
				{
					int num5 = 0;
					int num6 = 0;
					DataTable dataTable3 = new DataTable();
					dataTable3 = new ShopbasedPriceDAL().LoadShopsbasedPrices();
					foreach (DataRow row in dataTable2.Rows)
					{
						Application.DoEvents();
						if (Conversions.ToDouble(row[2].ToString()) == (double)num5)
						{
							continue;
						}
						DataRow dataRow2 = DTProducts.NewRow();
						dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
						dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
						dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
						dataRow2[8] = RuntimeHelpers.GetObjectValue(row[8]);
						dataRow2[6] = RuntimeHelpers.GetObjectValue(row[6]);
						dataRow2[5] = RuntimeHelpers.GetObjectValue(row[5]);
						DataRow[] array = dataTable3.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Item ID] = ", row[2])));
						foreach (DataColumn column2 in DTProducts.Columns)
						{
							DataRow[] array2 = array;
							foreach (DataRow dataRow3 in array2)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Shop Code"].ToString(), column2.Caption.ToString(), TextCompare: false) == 0)
								{
									dataRow2[column2.Caption] = RuntimeHelpers.GetObjectValue(dataRow3["Price"]);
								}
							}
						}
						num5 = Conversions.ToInteger(row[2].ToString());
						num6 = Conversions.ToInteger(row[1].ToString());
						DTProducts.Rows.Add(dataRow2);
					}
				}
				DTProducts.AcceptChanges();
				grdAllRecords.DataSource = DTProducts;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				btnGenerate.Enabled = true;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void AppendProductListToGridNested(string WhereClause = "")
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgLoadingPrdInfo"), this);
				Application.DoEvents();
				empty = ctrlProductSelection.WhereString;
				empty = empty.Replace("tblDefProductPrice.end_date Is Null", "tblDefproductAlternateBarcodePrice.end_date IS NULL");
				empty2 = "";
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdAllRecordsNested.DataSource;
				Application.DoEvents();
				DataTable dataTable2 = new ShopbasedPriceDAL().LoadSelectedProductsNested(empty);
				DataTable dataTable3 = new DataTable();
				dataTable3 = dataTable2.Clone();
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row2 in dataTable2.Rows)
					{
						DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Item ID] = ", row2["Item ID"])));
						if (array.Length == 0)
						{
							dataTable3.ImportRow(row2);
						}
					}
				}
				else
				{
					foreach (DataRow row3 in dataTable2.Rows)
					{
						dataTable3.ImportRow(row3);
					}
				}
				int num = dataTable.Columns.Count - 1;
				int num2 = 12;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = dataTable.Columns[num2].DataType;
					dataColumn.Caption = dataTable.Columns[num2].Caption;
					dataColumn.ColumnName = dataTable.Columns[num2].ColumnName;
					dataColumn.DefaultValue = Conversion.Val(txtPriceNested.Text);
					dataTable3.Columns.Add(dataColumn);
					num2++;
				}
				foreach (DataRow row4 in dataTable3.Rows)
				{
					DataRow dataRow3 = dataTable.NewRow();
					int num5 = 0;
					int num6 = dataTable.Columns.Count - 1;
					int num7 = 2;
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (num7 != 10)
						{
							dataRow3[num7] = RuntimeHelpers.GetObjectValue(row4[num5]);
							num5++;
						}
						num7++;
					}
					dataTable.Rows.Add(dataRow3);
				}
				grdAllRecordsNested.DataSource = dataTable;
				Application.DoEvents();
				TabShopPrices.SelectedIndex = 1;
				ApplyGridSettings();
				Application.DoEvents();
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
	}

	private void AppendProductListToGrid(string WhereClause = "")
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgLoadingPrdInfo"), this);
				Application.DoEvents();
				empty = ctrlProductSelection.WhereString;
				empty2 = "";
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdAllRecords.DataSource;
				Application.DoEvents();
				DataTable dataTable2 = new ShopbasedPriceDAL().LoadSelectedProducts(empty);
				DataTable dataTable3 = new DataTable();
				dataTable3 = dataTable2.Clone();
				if (dataTable.Rows.Count != 0)
				{
					foreach (DataRow row2 in dataTable2.Rows)
					{
						DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Item ID] = ", row2["Item ID"])));
						if (array.Length == 0)
						{
							dataTable3.ImportRow(row2);
						}
					}
				}
				else
				{
					foreach (DataRow row3 in dataTable2.Rows)
					{
						dataTable3.ImportRow(row3);
					}
				}
				int num = dataTable.Columns.Count - 1;
				int num2 = 9;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = dataTable.Columns[num2].DataType;
					dataColumn.Caption = dataTable.Columns[num2].Caption;
					dataColumn.ColumnName = dataTable.Columns[num2].ColumnName;
					dataColumn.DefaultValue = Conversion.Val(txtPrice.Text);
					dataTable3.Columns.Add(dataColumn);
					num2++;
				}
				foreach (DataRow row4 in dataTable3.Rows)
				{
					DataRow dataRow3 = dataTable.NewRow();
					int num5 = 0;
					int num6 = dataTable.Columns.Count - 1;
					int num7 = 2;
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (num7 != 7)
						{
							dataRow3[num7] = RuntimeHelpers.GetObjectValue(row4[num5]);
							num5++;
						}
						num7++;
					}
					dataTable.Rows.Add(dataRow3);
				}
				grdAllRecords.DataSource = dataTable;
				Application.DoEvents();
				ApplyGridSettings();
				Application.DoEvents();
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
	}

	private int GetShopID(string ShopCode)
	{
		int result = default(int);
		try
		{
			if (TabShopPrices.SelectedTab != TabPgShopPrices)
			{
				foreach (object selectedItem in lstShopInfoNested.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					DataRowView dataRowView = (DataRowView)objectValue;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView[0].ToString(), ShopCode, TextCompare: false) == 0)
					{
						result = Conversions.ToInteger(dataRowView["Shop ID"]);
						return result;
					}
				}
			}
			else
			{
				foreach (object selectedItem2 in lstShopInfo.ListItem.SelectedItems)
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(selectedItem2);
					DataRowView dataRowView2 = (DataRowView)objectValue2;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView2[0].ToString(), ShopCode, TextCompare: false) == 0)
					{
						result = Conversions.ToInteger(dataRowView2["Shop ID"]);
						return result;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}

	private DataTable ListOFSelectedShop()
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (dataTable.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("ShopID", typeof(int));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("ShopCode", typeof(string));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ShopName", typeof(string));
				dataTable.Columns.Add(column3);
			}
			UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			foreach (object selectedItem in lstShopInfo.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				DataRow dataRow = dataTable.NewRow();
				DataRowView dataRowView = (DataRowView)objectValue;
				dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
				dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
				dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable ListOFSelectedShopNested()
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (dataTable.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("ShopID", typeof(int));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("ShopCode", typeof(string));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ShopName", typeof(string));
				dataTable.Columns.Add(column3);
			}
			UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			foreach (object selectedItem in lstShopInfoNested.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				DataRow dataRow = dataTable.NewRow();
				DataRowView dataRowView = (DataRowView)objectValue;
				dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
				dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
				dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PopulateShopList()
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " closing_date is null ");
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfoNested.ListItem.DataSource = null;
			lstShopInfoNested.ListItem.DisplayMember = "Shop";
			lstShopInfoNested.ListItem.ValueMember = "Shop ID";
			DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, " closing_date is null ");
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			lstShopInfo.ListItem.DataSource = filterDataFromDataTable2;
			lstShopInfoNested.ListItem.DataSource = filterDataFromDataTable;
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
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				grdAllRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
				grdAllRecords.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdAllRecords.RootTable.Columns["Delete"].ButtonText = "Delete";
				grdAllRecords.RootTable.Columns["Delete"].Selectable = true;
				grdAllRecords.RootTable.Columns["Delete"].ButtonText = "Delete";
				grdAllRecords.RootTable.Columns["Delete"].Width = 117;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[3].Width = 110;
				grdAllRecords.RootTable.Columns[4].Width = 200;
				grdAllRecords.RootTable.Columns[8].Width = 80;
				grdAllRecords.RootTable.Columns[6].Width = 80;
				grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[5].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
				}
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					if ((column.Index >= 9 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "Delete", TextCompare: false) != 0) ? true : false)
					{
						grdAllRecords.RootTable.Columns[column.Index].Width = 45;
						grdAllRecords.RootTable.Columns[column.Index].MaxLength = 8;
						grdAllRecords.RootTable.Columns[column.Index].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[column.Index].HeaderAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[column.Index].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[column.Index].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					}
				}
				grdAllRecords.RootTable.SortKeys.Clear();
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				return;
			}
			grdAllRecordsNested.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecordsNested.AllowEdit = InheritableBoolean.True;
			grdAllRecordsNested.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecordsNested.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecordsNested.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecordsNested.RootTable.Columns[2].Visible = false;
			grdAllRecordsNested.RootTable.Columns[0].Visible = false;
			grdAllRecordsNested.RootTable.Columns[1].Visible = false;
			grdAllRecordsNested.RootTable.Columns[10].Visible = false;
			grdAllRecordsNested.RootTable.Columns[3].Visible = false;
			grdAllRecordsNested.RootTable.Columns[4].Width = 110;
			grdAllRecordsNested.RootTable.Columns[5].Width = 200;
			grdAllRecordsNested.RootTable.Columns[11].Width = 80;
			grdAllRecordsNested.RootTable.Columns[8].Width = 80;
			foreach (GridEXColumn column2 in grdAllRecordsNested.RootTable.Columns)
			{
				if (column2.Index >= 12)
				{
					grdAllRecordsNested.RootTable.Columns[column2.Index].Width = 45;
					grdAllRecordsNested.RootTable.Columns[column2.Index].MaxLength = 8;
					grdAllRecordsNested.RootTable.Columns[column2.Index].TextAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[column2.Index].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[column2.Index].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[column2.Index].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
			}
			grdAllRecordsNested.RootTable.SortKeys.Clear();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecordsNested.Name, grdAllRecordsNested);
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

	private void ApplyPrice(bool Shopbase)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
				Application.DoEvents();
				switch (cboActions.SelectedIndex)
				{
				case 1:
				{
					DataTable dataTable4 = (DataTable)grdAllRecords.DataSource;
					Application.DoEvents();
					foreach (DataRow row in dataTable4.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num15 = grdAllRecords.RootTable.Columns.Count - 2;
							num2 = 9;
							while (true)
							{
								int num16 = num2;
								int num4 = num15;
								if (num16 <= num4)
								{
									row[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row[6], ShopBaseCurrency).ToString()) * Conversion.Val(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num17 = grdAllRecords.RootTable.Columns.Count - 2;
						num2 = 9;
						while (true)
						{
							int num18 = num2;
							int num4 = num17;
							if (num18 > num4)
							{
								break;
							}
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row[num2], "")) > 0.0)
							{
								row[num2] = Math.Round(Conversions.ToDouble(row[num2].ToString()) * Conversion.Val(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
							}
							num2++;
						}
					}
					grdAllRecords.DataSource = dataTable4;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				case 2:
				{
					DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
					Application.DoEvents();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num7 = grdAllRecords.RootTable.Columns.Count - 2;
							num2 = 9;
							while (true)
							{
								int num8 = num2;
								int num4 = num7;
								if (num8 <= num4)
								{
									row2[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2[6], ShopBaseCurrency).ToString()) + Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num9 = grdAllRecords.RootTable.Columns.Count - 2;
						num2 = 9;
						while (true)
						{
							int num10 = num2;
							int num4 = num9;
							if (num10 > num4)
							{
								break;
							}
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2[num2], "")) > 0.0)
							{
								row2[num2] = Math.Round(Conversions.ToDouble(row2[num2].ToString()) + Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
							}
							num2++;
						}
					}
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				case 3:
				{
					DataTable dataTable3 = (DataTable)grdAllRecords.DataSource;
					Application.DoEvents();
					foreach (DataRow row3 in dataTable3.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num11 = grdAllRecords.RootTable.Columns.Count - 2;
							num2 = 9;
							while (true)
							{
								int num12 = num2;
								int num4 = num11;
								if (num12 <= num4)
								{
									row3[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row3[6], ShopBaseCurrency).ToString()) - Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num13 = grdAllRecords.RootTable.Columns.Count - 2;
						num2 = 9;
						while (true)
						{
							int num14 = num2;
							int num4 = num13;
							if (num14 > num4)
							{
								break;
							}
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[num2], "")) > 0.0)
							{
								row3[num2] = Math.Round(Conversions.ToDouble(row3[num2].ToString()) - Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
							}
							num2++;
						}
					}
					grdAllRecords.DataSource = dataTable3;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				case 4:
				{
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row4 in dataTable.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num = grdAllRecords.RootTable.Columns.Count - 2;
							num2 = 9;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 <= num4)
								{
									row4[num2] = Math.Round(Conversions.ToDouble(row4[6].ToString()) / Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num5 = grdAllRecords.RootTable.Columns.Count - 2;
						num2 = 9;
						while (true)
						{
							int num6 = num2;
							int num4 = num5;
							if (num6 > num4)
							{
								break;
							}
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row4[num2], "")) > 0.0)
							{
								row4[num2] = Math.Round(Conversions.ToDouble(row4[num2].ToString()) / Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
							}
							num2++;
						}
					}
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				default:
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
					cboActions.Focus();
					break;
				}
				ApplyGridSettings("AllRecords");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void ApplyPriceNested(bool Shopbase)
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
				Application.DoEvents();
				switch (cboActionsNested.SelectedIndex)
				{
				case 1:
				{
					DataTable dataTable4 = (DataTable)grdAllRecordsNested.DataSource;
					Application.DoEvents();
					foreach (DataRow row in dataTable4.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num15 = grdAllRecordsNested.RootTable.Columns.Count - 1;
							num2 = 12;
							while (true)
							{
								int num16 = num2;
								int num4 = num15;
								if (num16 <= num4)
								{
									row[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row[8], ShopBaseCurrency).ToString()) * Conversion.Val(txtValueNested.Text) / 100.0, global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num17 = grdAllRecordsNested.RootTable.Columns.Count - 1;
						num2 = 12;
						while (true)
						{
							int num18 = num2;
							int num4 = num17;
							if (num18 > num4)
							{
								break;
							}
							row[num2] = Math.Round(Conversions.ToDouble(row[num2].ToString()) * Conversion.Val(txtValueNested.Text) / 100.0, global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					grdAllRecordsNested.DataSource = dataTable4;
					grdAllRecordsNested.Refetch();
					ApplyGridSettings();
					break;
				}
				case 2:
				{
					DataTable dataTable2 = (DataTable)grdAllRecordsNested.DataSource;
					Application.DoEvents();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num7 = grdAllRecordsNested.RootTable.Columns.Count - 1;
							num2 = 12;
							while (true)
							{
								int num8 = num2;
								int num4 = num7;
								if (num8 <= num4)
								{
									row2[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2[8], ShopBaseCurrency).ToString()) + Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num9 = grdAllRecordsNested.RootTable.Columns.Count - 1;
						num2 = 12;
						while (true)
						{
							int num10 = num2;
							int num4 = num9;
							if (num10 > num4)
							{
								break;
							}
							row2[num2] = Math.Round(Conversions.ToDouble(row2[num2].ToString()) + Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					grdAllRecordsNested.DataSource = dataTable2;
					grdAllRecordsNested.Refetch();
					ApplyGridSettings();
					break;
				}
				case 3:
				{
					DataTable dataTable3 = (DataTable)grdAllRecordsNested.DataSource;
					Application.DoEvents();
					foreach (DataRow row3 in dataTable3.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num11 = grdAllRecordsNested.RootTable.Columns.Count - 1;
							num2 = 12;
							while (true)
							{
								int num12 = num2;
								int num4 = num11;
								if (num12 <= num4)
								{
									row3[num2] = Math.Round(Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row3[8], ShopBaseCurrency).ToString()) - Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num13 = grdAllRecordsNested.RootTable.Columns.Count - 1;
						num2 = 12;
						while (true)
						{
							int num14 = num2;
							int num4 = num13;
							if (num14 > num4)
							{
								break;
							}
							row3[num2] = Math.Round(Conversions.ToDouble(row3[num2].ToString()) - Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					grdAllRecordsNested.DataSource = dataTable3;
					grdAllRecordsNested.Refetch();
					ApplyGridSettings();
					break;
				}
				case 4:
				{
					DataTable dataTable = (DataTable)grdAllRecordsNested.DataSource;
					dataTable.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row4 in dataTable.Rows)
					{
						Application.DoEvents();
						int num2;
						if (!Shopbase)
						{
							int num = grdAllRecordsNested.RootTable.Columns.Count - 1;
							num2 = 12;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 <= num4)
								{
									row4[num2] = Math.Round(Conversions.ToDouble(row4[8].ToString()) / Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
									num2++;
									continue;
								}
								break;
							}
							continue;
						}
						int num5 = grdAllRecordsNested.RootTable.Columns.Count - 1;
						num2 = 12;
						while (true)
						{
							int num6 = num2;
							int num4 = num5;
							if (num6 > num4)
							{
								break;
							}
							row4[num2] = Math.Round(Conversions.ToDouble(row4[num2].ToString()) / Conversion.Val(txtValueNested.Text), global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					grdAllRecordsNested.DataSource = dataTable;
					grdAllRecordsNested.Refetch();
					ApplyGridSettings();
					break;
				}
				default:
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
					cboActionsNested.Focus();
					break;
				}
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void frmDefShopPrices_FormClosed(object sender, FormClosedEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefShopPrices_HelpButtonClicked(object sender, CancelEventArgs e)
	{
	}

	private void frmDefShopBasedArticlesPrice_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			PopulateShopList();
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			ReSetControls();
			grpProductSelection.BackColor = Color.Gray;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefShopBasedArticlesPrice_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		finally
		{
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (TabShopPrices.SelectedTab == TabPgShopPrices)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						grdAllRecords.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (grdAllRecords.Row > 0)
						{
							grdAllRecords.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (grdAllRecords.Row >= 0)
						{
							grdAllRecords.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						grdAllRecords.Row = grdAllRecords.RowCount - 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecordsNested.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecordsNested.Row > 0)
					{
						grdAllRecordsNested.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecordsNested.Row >= 0)
					{
						grdAllRecordsNested.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecordsNested.Row = grdAllRecordsNested.RowCount - 1;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void frmDefShopBasedArticlesPrice_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Shop Prices");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPrice_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtPrice.Text.Trim()))
			{
				txtPrice.Text = "";
			}
			if (!Versioned.IsNumeric(txtPriceNested.Text.Trim()))
			{
				txtPriceNested.Text = "";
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

	private void btnProductCancel_Click_1(object sender, EventArgs e)
	{
		try
		{
			grpProductSelection.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Label1_Click(object sender, EventArgs e)
	{
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				grdAllRecords.DataSource = null;
				grdAllRecords.ClearStructure();
			}
			else
			{
				grdAllRecordsNested.DataSource = null;
				grdAllRecordsNested.ClearStructure();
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

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				if (TabShopPrices.SelectedTab == TabPgShopPrices)
				{
					if (grdAllRecords.DataSource == null)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
						return;
					}
					DTProducts = (DataTable)grdAllRecords.DataSource;
					if (grdAllRecords.RecordCount > 0)
					{
						DataTable dataTable = (DataTable)grdAllRecords.DataSource;
						if (!dataTable.Columns[2].Unique)
						{
							UniqueConstraint constraint = new UniqueConstraint("UK", dataTable.Columns[2], isPrimaryKey: true);
							dataTable.Constraints.Clear();
							dataTable.Constraints.Add(constraint);
						}
						DataRow dataRow = dataTable.Rows.Find(txtProductCode.ProductItemID);
						if (dataRow != null)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSKUAreadyExist"));
							return;
						}
					}
					DataRow dataRow2 = DTProducts.NewRow();
					dataRow2["Item ID"] = txtProductCode.ProductItemID;
					dataRow2["Product Code"] = txtProductCode.ProductCode;
					dataRow2["Product Name"] = txtProductCode.ProductName;
					dataRow2["Last update"] = DateTime.Now;
					ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
					dataRow2["RPrice"] = shopbasedPriceDAL.GetProductRetailPrice(Conversions.ToString(txtProductCode.ProductItemID));
					dataRow2["Cost"] = txtProductCode.CostPrice;
					int num = dataRow2.Table.Columns.Count - 1;
					int num2 = 9;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						dataRow2[num2] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtPrice.Text.Trim().Length <= 0, 0, txtPrice.Text));
						num2++;
					}
					DTProducts.Rows.Add(dataRow2);
					grdAllRecords.DataSource = DTProducts;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					return;
				}
				if (grdAllRecordsNested.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
					return;
				}
				DTProducts = (DataTable)grdAllRecordsNested.DataSource;
				DataRow[] array = default(DataRow[]);
				if (grdAllRecordsNested.RecordCount > 0)
				{
					DataTable dataTable2 = (DataTable)grdAllRecordsNested.DataSource;
					array = dataTable2.Select("[Item ID] = " + Conversions.ToString(txtProductCodeNested.ProductItemID));
				}
				DataTable productAlternateBarcodeNested = new ProductDAL().GetProductAlternateBarcodeNested(txtProductCodeNested.ProductItemID);
				if (productAlternateBarcodeNested.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No nested barcodes found against the product.");
					return;
				}
				if (array != null && array.Length == productAlternateBarcodeNested.Rows.Count)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSKUAreadyExist"));
					return;
				}
				foreach (DataRow row in productAlternateBarcodeNested.Rows)
				{
					if (array != null && array.Length != 0)
					{
						DataTable dataTable3 = array.CopyToDataTable();
						DataRow[] array2 = dataTable3.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Nested ID] =", row["AlternateBarcode_ID"])));
						if (array2.Length != 0)
						{
							continue;
						}
					}
					DataRow dataRow4 = DTProducts.NewRow();
					dataRow4["Item ID"] = txtProductCodeNested.ProductItemID;
					dataRow4["Parent Product Code"] = txtProductCodeNested.ProductCode;
					dataRow4["Parent Product Name"] = txtProductCodeNested.ProductName;
					dataRow4["Last update"] = DateTime.Now;
					dataRow4["Nested ID"] = RuntimeHelpers.GetObjectValue(row["AlternateBarcode_ID"]);
					dataRow4["Nested P.Code"] = RuntimeHelpers.GetObjectValue(row["Barcode"]);
					dataRow4["Nested P.Name"] = RuntimeHelpers.GetObjectValue(row["Description"]);
					dataRow4["Nested RPrice"] = RuntimeHelpers.GetObjectValue(row["Price"]);
					dataRow4["Conv. Factor"] = RuntimeHelpers.GetObjectValue(row["Qty"]);
					int num5 = dataRow4.Table.Columns.Count - 1;
					int num6 = 12;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						dataRow4[num6] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtPriceNested.Text.Trim().Length <= 0, 0, txtPriceNested.Text));
						num6++;
					}
					DTProducts.Rows.Add(dataRow4);
				}
				grdAllRecordsNested.DataSource = DTProducts;
				grdAllRecordsNested.Refetch();
				ApplyGridSettings();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnLoadSelectedProduct_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				if (grdAllRecords.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
					return;
				}
			}
			else if (grdAllRecordsNested.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
				return;
			}
			grpProductSelection.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnProductCancel_Click(object sender, EventArgs e)
	{
		try
		{
			grpProductSelection.Visible = false;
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
			grpProductSelection.Visible = false;
			if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
			{
				return;
			}
			if (!(btnLoadSelectedProductNested.BackColor == Color.Red))
			{
				DataTable dataSource = (DataTable)grdAllRecords.DataSource;
				if (grdAllRecords.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
					return;
				}
				grdAllRecords.DataSource = dataSource;
				AppendProductListToGrid();
			}
			else
			{
				if (grdAllRecordsNested.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
					return;
				}
				DataTable dataSource2 = (DataTable)grdAllRecordsNested.DataSource;
				grdAllRecordsNested.DataSource = dataSource2;
				AppendProductListToGridNested();
			}
			btnLoadSelectedProductNested.BackColor = Color.Transparent;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				DataTable dataTable = new DataTable();
				object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfo.SelectedIDs + ")";
				dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
				if (dataTable.Rows.Count > 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
					return;
				}
				if ((dataTable == null) | (dataTable.Rows.Count == 1))
				{
					dataTable = null;
					obj = string.Empty;
					obj = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfo.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfo.SelectedIDs + ") ";
					dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
					if (dataTable.Rows.Count > 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return;
					}
				}
				cboActions_SelectedIndexChanged(null, null);
			}
			PoulateGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGeneratePrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtValue.Focus();
			}
			else if (cboActions.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboActions.Focus();
			}
			else if (rdoShopbase.Checked)
			{
				ApplyPrice(Shopbase: true);
			}
			else
			{
				ApplyPrice(Shopbase: false);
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

	private void txtValue_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtValue.Text.Trim()))
		{
			txtValue.Text = "";
		}
	}

	private void cboActions_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ShopbasedPriceDAL().GetShopsExchangeRate(lstShopInfo.SelectedIDs);
			if (dataTable.Rows.Count > 0)
			{
				txtValue.Text = dataTable.Rows[0]["Exchange_Rate"].ToString();
				ShopBaseCurrency = Conversions.ToDouble(dataTable.Rows[0]["Base_to_Currency"]);
			}
			else
			{
				txtValue.Text = "1";
				ShopBaseCurrency = 1.0;
			}
			if (cboActions.SelectedIndex != 4)
			{
				txtValue.Text = string.Empty;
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

	private void rdoShopbase_CheckedChanged(object sender, EventArgs e)
	{
		if (rdoShopbase.Checked)
		{
			FillCombos("False");
		}
		else
		{
			FillCombos();
		}
	}

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHold.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		if (TabShopPrices.SelectedTab == TabPgShopPrices)
		{
			if (grdAllRecords.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
				return;
			}
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Loading....");
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
				return;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
		if (grdAllRecordsNested.DataSource == null)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetNestedTextFileData();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable2 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()];
				DataTable dataTable3 = dataSet.Tables["MyDataTable"];
				stringBuilder2.AppendLine("SELECT  tblDefProductPrice.product_Item_id,tblDefProductPrice.product_price, ");
				stringBuilder2.AppendLine("CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code] ,");
				stringBuilder2.AppendLine(" tblDefProducts.item_name as [Name], tblProductItem.avg_cost_price as Cost ");
				stringBuilder2.AppendLine("FROM         tblDefProductPrice INNER JOIN");
				stringBuilder2.AppendLine("   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN");
				stringBuilder2.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder2.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false))
				{
					stringBuilder2.AppendLine("Where tbldefProductPrice.end_date is null ");
				}
				else
				{
					stringBuilder2.AppendLine("Where tblDefProducts.status=1 and tbldefProductPrice.end_date is null ");
				}
				stringBuilder2.AppendLine(" Order by tblDefProductPrice.start_date ");
				dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				foreach (DataRow row in dataTable3.Rows)
				{
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row[1])))
					{
						continue;
					}
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Product code]='" + row[0].ToString().Trim() + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product Code]='" + row[0].ToString().Trim() + "'");
						if (filterDataFromDataTable2.Count > 0)
						{
							int num = dataTable.Columns.Count - 1;
							int num2 = 9;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (dataTable3.Columns.Count > 1)
								{
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
									{
										filterDataFromDataTable2[0][num2] = RuntimeHelpers.GetObjectValue(row[1]);
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrice.Text, string.Empty, TextCompare: false) != 0)
									{
										filterDataFromDataTable2[0][num2] = txtPrice.Text;
									}
									else
									{
										filterDataFromDataTable2[0][num2] = 0;
									}
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrice.Text, string.Empty, TextCompare: false) != 0)
								{
									filterDataFromDataTable2[0][num2] = txtPrice.Text;
								}
								else
								{
									filterDataFromDataTable2[0][num2] = 0;
								}
								num2++;
							}
							continue;
						}
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2[0] = DBNull.Value;
						dataRow2[1] = DBNull.Value;
						dataRow2[2] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product_item_id"]);
						dataRow2[3] = filterDataFromDataTable[0]["Product Code"].ToString().Trim();
						dataRow2[4] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Name"]);
						dataRow2[6] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["product_price"]);
						dataRow2[5] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Cost"]);
						dataRow2[7] = DBNull.Value;
						dataRow2[8] = DateTime.Now;
						int num5 = dataTable.Columns.Count - 1;
						int num6 = 9;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							if (dataTable3.Columns.Count > 1)
							{
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
								{
									dataRow2[num6] = RuntimeHelpers.GetObjectValue(row[1]);
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrice.Text, string.Empty, TextCompare: false) != 0)
								{
									dataRow2[num6] = txtPrice.Text;
								}
								else
								{
									dataRow2[num6] = 0;
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrice.Text, string.Empty, TextCompare: false) != 0)
							{
								dataRow2[num6] = txtPrice.Text;
							}
							else
							{
								dataRow2[num6] = 0;
							}
							num6++;
						}
						dataTable.Rows.Add(dataRow2);
					}
					else
					{
						stringBuilder.AppendLine(row[0].ToString() + "   Invalid product code.");
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Shop_Based_Prices_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Shop_Based_Prices_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Shop_Based_Prices_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You san see log of products in " + Application.StartupPath + " \\Shop_Based_Prices_Products.txt");
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				ApplyGridSettings();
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	public void GetNestedTextFileData()
	{
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				DataTable dataTable = (DataTable)grdAllRecordsNested.DataSource;
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
				if (dataSet == null)
				{
					return;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable2 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()];
				DataTable dataTable3 = dataSet.Tables["MyDataTable"];
				stringBuilder2.AppendLine(" Select tbldefProductAlternateBarcode.Product_Item_ID, tbldefProductAlternateBarcode.AlternateBarcode_ID [Nested ID],tbldefProductAlternateBarcodePrice.Price,   ");
				stringBuilder2.AppendLine("  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Parent Product Code], ");
				stringBuilder2.AppendLine(" tblDefProducts.item_name AS [Parent Product Name], tbldefProductAlternateBarcode.Qty as [Conv. Factor], ");
				stringBuilder2.AppendLine(" tbldefProductAlternateBarcode.Barcode As [Product Code], tbldefProductAlternateBarcode.Unit as [Name] ");
				stringBuilder2.AppendLine(" from tblDefproductAlternateBarcodePrice Inner Join tbldefProductAlternateBarcode ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tbldefProductAlternateBarcodePrice.AlternateBarcode_ID Inner Join");
				stringBuilder2.AppendLine(" tblProductItem ON tbldefProductAlternateBarcode.product_item_id = tblProductItem.Product_Item_ID ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  Inner Join");
				stringBuilder2.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder2.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType1.SelectedItem, "All Products", TextCompare: false))
				{
					stringBuilder2.AppendLine("Where tblDefproductAlternateBarcodePrice.end_date is null ");
				}
				else
				{
					stringBuilder2.AppendLine("Where tblDefProducts.status=1 and tblDefproductAlternateBarcodePrice.end_date is null ");
				}
				stringBuilder2.AppendLine(" Order by tblDefproductAlternateBarcodePrice.start_date ");
				dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				foreach (DataRow row in dataTable3.Rows)
				{
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row[1])))
					{
						continue;
					}
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Product code]='" + row[0].ToString().Trim() + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Nested P.Code]='" + row[0].ToString().Trim() + "'");
						if (filterDataFromDataTable2.Count > 0)
						{
							int num = dataTable.Columns.Count - 1;
							int num2 = 12;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if (dataTable3.Columns.Count > 1)
								{
									if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
									{
										filterDataFromDataTable2[0][num2] = RuntimeHelpers.GetObjectValue(row[1]);
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPriceNested.Text, string.Empty, TextCompare: false) != 0)
									{
										filterDataFromDataTable2[0][num2] = txtPriceNested.Text;
									}
									else
									{
										filterDataFromDataTable2[0][num2] = 0;
									}
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPriceNested.Text, string.Empty, TextCompare: false) != 0)
								{
									filterDataFromDataTable2[0][num2] = txtPriceNested.Text;
								}
								else
								{
									filterDataFromDataTable2[0][num2] = 0;
								}
								num2++;
							}
							continue;
						}
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2[0] = DBNull.Value;
						dataRow2[1] = DBNull.Value;
						dataRow2[2] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product_item_id"]);
						dataRow2[6] = filterDataFromDataTable[0]["Product Code"].ToString().Trim();
						dataRow2[7] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Name"]);
						dataRow2[8] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]);
						dataRow2[10] = DBNull.Value;
						dataRow2[11] = DateTime.Now;
						dataRow2[4] = filterDataFromDataTable[0]["Parent Product Code"].ToString().Trim();
						dataRow2[5] = filterDataFromDataTable[0]["Parent Product Name"].ToString().Trim();
						dataRow2[9] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Conv. Factor"]);
						dataRow2[3] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Nested ID"]);
						int num5 = dataTable.Columns.Count - 1;
						int num6 = 12;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							if (dataTable3.Columns.Count > 1)
							{
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[1])))
								{
									dataRow2[num6] = RuntimeHelpers.GetObjectValue(row[1]);
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPriceNested.Text, string.Empty, TextCompare: false) != 0)
								{
									dataRow2[num6] = txtPriceNested.Text;
								}
								else
								{
									dataRow2[num6] = 0;
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPriceNested.Text, string.Empty, TextCompare: false) != 0)
							{
								dataRow2[num6] = txtPriceNested.Text;
							}
							else
							{
								dataRow2[num6] = 0;
							}
							num6++;
						}
						dataTable.Rows.Add(dataRow2);
					}
					else
					{
						stringBuilder.AppendLine(row[0].ToString() + "   Invalid product code.");
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Shop_Based_Prices_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Shop_Based_Prices_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Shop_Based_Prices_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You san see log of products in " + Application.StartupPath + " \\Shop_Based_Prices_Products.txt");
				}
				grdAllRecordsNested.DataSource = null;
				grdAllRecordsNested.DataSource = dataTable;
				ApplyGridSettings();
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void btnGenerateNested_Click(object sender, EventArgs e)
	{
		try
		{
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				DataTable dataTable = new DataTable();
				object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfo.SelectedIDs + ")";
				dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
				if (dataTable.Rows.Count > 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
					return;
				}
				if ((dataTable == null) | (dataTable.Rows.Count == 1))
				{
					dataTable = null;
					obj = string.Empty;
					obj = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfo.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfo.SelectedIDs + ") ";
					dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
					if (dataTable.Rows.Count > 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return;
					}
				}
				cboActionsNested_SelectedIndexChanged(null, null);
			}
			PoulateNestedGrid();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboActionsNested_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ShopbasedPriceDAL().GetShopsExchangeRate(lstShopInfoNested.SelectedIDs);
			if (dataTable.Rows.Count > 0)
			{
				txtValueNested.Text = dataTable.Rows[0]["Exchange_Rate"].ToString();
				ShopBaseCurrency = Conversions.ToDouble(dataTable.Rows[0]["Base_to_Currency"]);
			}
			else
			{
				txtValue.Text = "1";
				ShopBaseCurrency = 1.0;
			}
			if (cboActionsNested.SelectedIndex != 4)
			{
				txtValueNested.Text = string.Empty;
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

	private void btnLoadSelectedProductNested_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabPgShopPrices)
			{
				if (grdAllRecords.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
					return;
				}
			}
			else if (grdAllRecordsNested.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
				return;
			}
			grpProductSelection.Visible = true;
			btnLoadSelectedProductNested.BackColor = Color.Red;
			TabShopPrices.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGeneratePriceNested_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecordsNested.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_B4Print"));
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValueNested.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValueNested.Text.Trim(), string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtValueNested.Focus();
			}
			else if (cboActionsNested.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboActionsNested.Focus();
			}
			else if (rdoShopbaseNested.Checked)
			{
				ApplyPriceNested(Shopbase: true);
			}
			else
			{
				ApplyPriceNested(Shopbase: false);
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

	private void TabShopPrices_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabpgNested)
			{
				btnLoadSelectedProductNested.BackColor = Color.Transparent;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkHoldNested_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCodeNested.AllowHold = chkHoldNested.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gmsgShopBasedProductLoaderHelpText"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X - 80), 600);
		Help.ShowPopup(button, caption, location);
	}

	public frmDefShopPrices()
	{
		base.FormClosed += frmDefShopPrices_FormClosed;
		base.HelpButtonClicked += frmDefShopPrices_HelpButtonClicked;
		base.Load += frmDefShopBasedArticlesPrice_Load;
		base.Activated += frmDefShopBasedArticlesPrice_Activated;
		base.KeyDown += frmDefShopBasedArticlesPrice_KeyDown;
		__ENCAddToList(this);
		ShopBaseCurrency = 1.0;
		chkHoldProduct = false;
		PIDs = new List<int>();
		InitializeComponent();
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			int num = 0;
			num = Conversions.ToInteger(grdAllRecords.GetRow().Cells[2].Value);
			PIDs.Add(num);
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			grdAllRecords.Delete();
			grdAllRecords.Update();
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateStructure_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					DataTable dataTable = new DataTable();
					object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfo.SelectedIDs + ")";
					dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
					if (dataTable.Rows.Count > 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return;
					}
					if ((dataTable == null) | (dataTable.Rows.Count == 1))
					{
						dataTable = null;
						obj = string.Empty;
						obj = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfo.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfo.SelectedIDs + ") ";
						dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
						if (dataTable.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
							return;
						}
					}
					cboActions_SelectedIndexChanged(null, null);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfo.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
					lstShopInfo.Focus();
					return;
				}
				btnGenerateStructure.Enabled = false;
				DTProducts = new DataTable();
				Application.DoEvents();
				DTProducts = new ShopbasedPriceDAL().GetProducts();
				Application.DoEvents();
				DataTable dataTable2 = ListOFSelectedShop();
				int num = dataTable2.Rows.Count - 1;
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
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					if (!DTProducts.Columns.Contains(dataTable2.Rows[num2]["ShopCode"].ToString()))
					{
						dataColumn2.ColumnName = dataTable2.Rows[num2]["ShopCode"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				DataColumn column = new DataColumn("Delete", typeof(string));
				DTProducts.Columns.Add(column);
				DataTable dataSource = DTProducts.Clone();
				grdAllRecords.DataSource = dataSource;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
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
				btnGenerateStructure.Enabled = true;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void btnGeneratedNestedBarcodeStructure_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					DataTable dataTable = new DataTable();
					object obj = "select distinct config_value from tblShopConfiguration where config_name like 'Shop_Default_Currency' and shop_id IN (" + lstShopInfo.SelectedIDs + ")";
					dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
					if (dataTable.Rows.Count > 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
						return;
					}
					if ((dataTable == null) | (dataTable.Rows.Count == 1))
					{
						dataTable = null;
						obj = string.Empty;
						obj = "SELECT shop_id from tblDefShops where shop_id in (" + lstShopInfo.SelectedIDs + ") EXCEPT SELECT shop_id from tblShopConfiguration where config_name = 'Shop_Default_Currency' and shop_id in (" + lstShopInfo.SelectedIDs + ") ";
						dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
						if (dataTable.Rows.Count > 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgshophasDiffCurrencies"));
							return;
						}
					}
					cboActionsNested_SelectedIndexChanged(null, null);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstShopInfoNested.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
					lstShopInfoNested.Focus();
					return;
				}
				btnGeneratedNestedBarcodeStructure.Enabled = false;
				DTProducts = new DataTable();
				Application.DoEvents();
				DTProducts = new ShopbasedPriceDAL().GetNestedProducts();
				Application.DoEvents();
				DataTable dataTable2 = ListOFSelectedShopNested();
				int num = dataTable2.Rows.Count - 1;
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
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(int);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					if (!DTProducts.Columns.Contains(dataTable2.Rows[num2]["ShopCode"].ToString()))
					{
						dataColumn2.ColumnName = dataTable2.Rows[num2]["ShopCode"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				DataTable dataSource = DTProducts.Clone();
				grdAllRecordsNested.DataSource = dataSource;
				grdAllRecordsNested.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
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
				btnGeneratedNestedBarcodeStructure.Enabled = true;
			}
		}
	}
}
