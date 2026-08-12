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
public class frmDefCustomerPrices : Form, IGeneral
{
	private enum EnumGridCustomerbasedPrices
	{
		CustomerBasedPriceID,
		CustomerID,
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
		Flate_Decreament
	}

	public enum EnumGridNested
	{
		CustomerTypeBasedNestedPriceID,
		CustomerID,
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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("TabShopPrices")]
	private TabControl _TabShopPrices;

	[AccessedThroughProperty("TabPgShopPrices")]
	private TabPage _TabPgShopPrices;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("grpProductinfo")]
	private GroupBox _grpProductinfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("btnLoadSelectedProduct")]
	private Button _btnLoadSelectedProduct;

	[AccessedThroughProperty("txtPrice")]
	private TextBox _txtPrice;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpProduct")]
	private GroupBox _grpProduct;

	[AccessedThroughProperty("lstCustomers")]
	private uiListControl _lstCustomers;

	[AccessedThroughProperty("grpProductSelection")]
	private GroupBox _grpProductSelection;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btnProductExecute")]
	private Button _btnProductExecute;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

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

	[AccessedThroughProperty("lblAction")]
	private Label _lblAction;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("TabNestedPrices")]
	private TabPage _TabNestedPrices;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnNestedGenerate")]
	private Button _btnNestedGenerate;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("chkHoldNested")]
	private CheckBox _chkHoldNested;

	[AccessedThroughProperty("btnClearNestedGrid")]
	private Button _btnClearNestedGrid;

	[AccessedThroughProperty("btnLoadSelectedNestedProduct")]
	private Button _btnLoadSelectedNestedProduct;

	[AccessedThroughProperty("txtNestedPrice")]
	private TextBox _txtNestedPrice;

	[AccessedThroughProperty("txtNestedProductCode")]
	private uiCtrlProductCode _txtNestedProductCode;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("btnGenerateNestedPrice")]
	private Button _btnGenerateNestedPrice;

	[AccessedThroughProperty("txtNestedValue")]
	private TextBox _txtNestedValue;

	[AccessedThroughProperty("cboNestedActions")]
	private ComboBox _cboNestedActions;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("gridNestedProducts")]
	private GridEX _gridNestedProducts;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("lstNestedCustomers")]
	private uiListControl _lstNestedCustomers;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("cmbFilterType1")]
	private ComboBox _cmbFilterType1;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("cmbFilterType")]
	private ComboBox _cmbFilterType;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("btnGenerateStructure")]
	private Button _btnGenerateStructure;

	[AccessedThroughProperty("btnGeneratedNestedBarcodeStructure")]
	private Button _btnGeneratedNestedBarcodeStructure;

	private NameValueCollection mobjControlList;

	private List<CustomerBasedProductPrice> mobjModel;

	private List<CustomerBasedNestedProductPrice> mobjModelNested;

	private int intPkId;

	private DataTable DTProducts;

	private bool chkHoldProduct;

	private List<int> PIDs;

	private string DeletedPIDs;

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

	internal virtual uiListControl lstCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCustomers = value;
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
			_cboActions = value;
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

	internal virtual Label lblAction
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAction = value;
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

	internal virtual TabPage TabNestedPrices
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabNestedPrices;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabNestedPrices = value;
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

	internal virtual Button btnNestedGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNestedGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNestedGenerate_Click;
			if (_btnNestedGenerate != null)
			{
				_btnNestedGenerate.Click -= value2;
			}
			_btnNestedGenerate = value;
			if (_btnNestedGenerate != null)
			{
				_btnNestedGenerate.Click += value2;
			}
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
			EventHandler value2 = chkHold_CheckedChanged;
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

	internal virtual Button btnClearNestedGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearNestedGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClear_Click;
			if (_btnClearNestedGrid != null)
			{
				_btnClearNestedGrid.Click -= value2;
			}
			_btnClearNestedGrid = value;
			if (_btnClearNestedGrid != null)
			{
				_btnClearNestedGrid.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadSelectedNestedProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadSelectedNestedProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadSelectedProduct_Click;
			if (_btnLoadSelectedNestedProduct != null)
			{
				_btnLoadSelectedNestedProduct.Click -= value2;
			}
			_btnLoadSelectedNestedProduct = value;
			if (_btnLoadSelectedNestedProduct != null)
			{
				_btnLoadSelectedNestedProduct.Click += value2;
			}
		}
	}

	internal virtual TextBox txtNestedPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNestedPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNestedPrice = value;
		}
	}

	internal virtual uiCtrlProductCode txtNestedProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNestedProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			if (_txtNestedProductCode != null)
			{
				_txtNestedProductCode.GetProduct -= obj;
			}
			_txtNestedProductCode = value;
			if (_txtNestedProductCode != null)
			{
				_txtNestedProductCode.GetProduct += obj;
			}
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

	internal virtual Button btnGenerateNestedPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateNestedPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateNestedPrice_Click;
			if (_btnGenerateNestedPrice != null)
			{
				_btnGenerateNestedPrice.Click -= value2;
			}
			_btnGenerateNestedPrice = value;
			if (_btnGenerateNestedPrice != null)
			{
				_btnGenerateNestedPrice.Click += value2;
			}
		}
	}

	internal virtual TextBox txtNestedValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNestedValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNestedValue = value;
		}
	}

	internal virtual ComboBox cboNestedActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboNestedActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboNestedActions = value;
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

	internal virtual GridEX gridNestedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridNestedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridNestedProducts = value;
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

	internal virtual uiListControl lstNestedCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstNestedCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstNestedCustomers = value;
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

	public frmDefCustomerPrices()
	{
		base.FormClosing += frmDefCustomerPrices_FormClosing;
		base.Load += frmDefCustomerBasedArticlesPrice_Load;
		base.Activated += frmDefCustomerBasedArticlesPrice_Activated;
		base.KeyDown += frmDefCustomerBasedArticlesPrice_KeyDown;
		__ENCAddToList(this);
		chkHoldProduct = false;
		PIDs = new List<int>();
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabShopPrices = new System.Windows.Forms.TabControl();
		this.TabPgShopPrices = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnGenerateStructure = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.cmbFilterType = new System.Windows.Forms.ComboBox();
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
		this.btnGeneratePrice = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.cboActions = new System.Windows.Forms.ComboBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.lblAction = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grpProduct = new System.Windows.Forms.GroupBox();
		this.lstCustomers = new Candela.uiListControl();
		this.TabNestedPrices = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkHoldNested = new System.Windows.Forms.CheckBox();
		this.btnClearNestedGrid = new System.Windows.Forms.Button();
		this.btnLoadSelectedNestedProduct = new System.Windows.Forms.Button();
		this.txtNestedPrice = new System.Windows.Forms.TextBox();
		this.txtNestedProductCode = new Candela.uiCtrlProductCode();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.btnGenerateNestedPrice = new System.Windows.Forms.Button();
		this.txtNestedValue = new System.Windows.Forms.TextBox();
		this.cboNestedActions = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.gridNestedProducts = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.btnGeneratedNestedBarcodeStructure = new System.Windows.Forms.Button();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.cmbFilterType1 = new System.Windows.Forms.ComboBox();
		this.btnNestedGenerate = new System.Windows.Forms.Button();
		this.lstNestedCustomers = new Candela.uiListControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel1.SuspendLayout();
		this.TabShopPrices.SuspendLayout();
		this.TabPgShopPrices.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpProductSelection.SuspendLayout();
		this.grpProductinfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpProduct.SuspendLayout();
		this.TabNestedPrices.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.gridNestedProducts).BeginInit();
		this.GroupBox11.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.SuspendLayout();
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
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(5, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(925, 7);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(27, 35);
		button2.Size = size;
		this.btnHelp.TabIndex = 12;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnLoadProducts;
		location = new System.Drawing.Point(831, 1);
		button3.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button4 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 48);
		button4.Size = size;
		this.btnLoadProducts.TabIndex = 11;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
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
		this.TabShopPrices.Controls.Add(this.TabPgShopPrices);
		this.TabShopPrices.Controls.Add(this.TabNestedPrices);
		System.Windows.Forms.TabControl tabShopPrices = this.TabShopPrices;
		location = new System.Drawing.Point(1, 1);
		tabShopPrices.Location = location;
		System.Windows.Forms.TabControl tabShopPrices2 = this.TabShopPrices;
		margin = new System.Windows.Forms.Padding(0);
		tabShopPrices2.Margin = margin;
		this.TabShopPrices.Name = "TabShopPrices";
		System.Windows.Forms.TabControl tabShopPrices3 = this.TabShopPrices;
		location = new System.Drawing.Point(0, 0);
		tabShopPrices3.Padding = location;
		this.TabShopPrices.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopPrices4 = this.TabShopPrices;
		size = new System.Drawing.Size(1028, 556);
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
		this.TabPgShopPrices.Text = "Customer's Types Based Prices";
		this.TabPgShopPrices.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox6);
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
		System.Windows.Forms.Button button25 = this.btnGenerateStructure;
		location = new System.Drawing.Point(247, 263);
		button25.Location = location;
		this.btnGenerateStructure.Name = "btnGenerateStructure";
		System.Windows.Forms.Button button26 = this.btnGenerateStructure;
		size = new System.Drawing.Size(81, 24);
		button26.Size = size;
		this.btnGenerateStructure.TabIndex = 43;
		this.btnGenerateStructure.Tag = "HideText";
		this.btnGenerateStructure.Text = "Load Grid";
		this.btnGenerateStructure.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.cmbFilterType);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(15, 459);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(221, 56);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 42;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Show Products";
		this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFilterType.FormattingEnabled = true;
		this.cmbFilterType.Items.AddRange(new object[2] { "All Products", "Show Active Products only" });
		System.Windows.Forms.ComboBox comboBox = this.cmbFilterType;
		location = new System.Drawing.Point(22, 21);
		comboBox.Location = location;
		this.cmbFilterType.Name = "cmbFilterType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbFilterType;
		size = new System.Drawing.Size(170, 21);
		comboBox2.Size = size;
		this.cmbFilterType.TabIndex = 10;
		this.cmbFilterType.Tag = "";
		this.grpProductSelection.BackColor = System.Drawing.Color.Gray;
		this.grpProductSelection.Controls.Add(this.ctrlProductSelection);
		this.grpProductSelection.Controls.Add(this.btnProductExecute);
		this.grpProductSelection.Controls.Add(this.btnProductCancel);
		System.Windows.Forms.GroupBox groupBox5 = this.grpProductSelection;
		location = new System.Drawing.Point(222, 126);
		groupBox5.Location = location;
		this.grpProductSelection.Name = "grpProductSelection";
		System.Windows.Forms.GroupBox groupBox6 = this.grpProductSelection;
		size = new System.Drawing.Size(772, 373);
		groupBox6.Size = size;
		this.grpProductSelection.TabIndex = 41;
		this.grpProductSelection.TabStop = false;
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
		System.Windows.Forms.Button button27 = this.btnProductExecute;
		location = new System.Drawing.Point(657, 15);
		button27.Location = location;
		this.btnProductExecute.Name = "btnProductExecute";
		System.Windows.Forms.Button button28 = this.btnProductExecute;
		size = new System.Drawing.Size(85, 22);
		button28.Size = size;
		this.btnProductExecute.TabIndex = 36;
		this.btnProductExecute.Tag = "HideText";
		this.btnProductExecute.Text = "Execute";
		this.btnProductExecute.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnProductCancel;
		location = new System.Drawing.Point(553, 15);
		button29.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button30 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 22);
		button30.Size = size;
		this.btnProductCancel.TabIndex = 37;
		this.btnProductCancel.Tag = "HideText";
		this.btnProductCancel.Text = "Cancel";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnGenerate;
		location = new System.Drawing.Point(247, 232);
		button31.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button32 = this.btnGenerate;
		size = new System.Drawing.Size(84, 25);
		button32.Size = size;
		this.btnGenerate.TabIndex = 2;
		this.btnGenerate.Tag = "HideText";
		this.btnGenerate.Text = "Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.grpProductinfo.Controls.Add(this.GroupBox3);
		this.grpProductinfo.Controls.Add(this.GroupBox2);
		System.Windows.Forms.GroupBox groupBox7 = this.grpProductinfo;
		location = new System.Drawing.Point(336, 11);
		groupBox7.Location = location;
		this.grpProductinfo.Name = "grpProductinfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpProductinfo;
		size = new System.Drawing.Size(671, 504);
		groupBox8.Size = size;
		this.grpProductinfo.TabIndex = 1;
		this.grpProductinfo.TabStop = false;
		this.grpProductinfo.Text = "Product info";
		this.GroupBox3.Controls.Add(this.chkHold);
		this.GroupBox3.Controls.Add(this.btnClear);
		this.GroupBox3.Controls.Add(this.btnLoadSelectedProduct);
		this.GroupBox3.Controls.Add(this.txtPrice);
		this.GroupBox3.Controls.Add(this.txtProductCode);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(6, 19);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(657, 40);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Product, Price Entry";
		this.chkHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHold;
		location = new System.Drawing.Point(415, 16);
		checkBox.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chkHold.TabIndex = 4;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnClear;
		location = new System.Drawing.Point(557, 12);
		button33.Location = location;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button34 = this.btnClear;
		size = new System.Drawing.Size(90, 23);
		button34.Size = size;
		this.btnClear.TabIndex = 3;
		this.btnClear.Tag = "HideText";
		this.btnClear.Text = "Clear Grid";
		this.btnClear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnLoadSelectedProduct;
		location = new System.Drawing.Point(463, 12);
		button35.Location = location;
		this.btnLoadSelectedProduct.Name = "btnLoadSelectedProduct";
		System.Windows.Forms.Button button36 = this.btnLoadSelectedProduct;
		size = new System.Drawing.Size(90, 23);
		button36.Size = size;
		this.btnLoadSelectedProduct.TabIndex = 2;
		this.btnLoadSelectedProduct.Tag = "";
		this.btnLoadSelectedProduct.Text = "Select Products";
		this.btnLoadSelectedProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPrice;
		location = new System.Drawing.Point(6, 13);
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
		location = new System.Drawing.Point(116, 13);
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
		size = new System.Drawing.Size(296, 20);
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
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(6, 60);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(659, 439);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox4.Controls.Add(this.btnGeneratePrice);
		this.GroupBox4.Controls.Add(this.txtValue);
		this.GroupBox4.Controls.Add(this.cboActions);
		this.GroupBox4.Controls.Add(this.lblValue);
		this.GroupBox4.Controls.Add(this.lblAction);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(6, 7);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(646, 77);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button37 = this.btnGeneratePrice;
		location = new System.Drawing.Point(541, 11);
		button37.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button38 = this.btnGeneratePrice;
		size = new System.Drawing.Size(99, 23);
		button38.Size = size;
		this.btnGeneratePrice.TabIndex = 4;
		this.btnGeneratePrice.Text = "Generate Price";
		this.btnGeneratePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtValue;
		location = new System.Drawing.Point(412, 12);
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
		System.Windows.Forms.ComboBox comboBox3 = this.cboActions;
		location = new System.Drawing.Point(66, 12);
		comboBox3.Location = location;
		this.cboActions.Name = "cboActions";
		System.Windows.Forms.ComboBox comboBox4 = this.cboActions;
		size = new System.Drawing.Size(278, 21);
		comboBox4.Size = size;
		this.cboActions.TabIndex = 1;
		this.cboActions.Tag = "";
		System.Windows.Forms.Label label = this.lblValue;
		location = new System.Drawing.Point(370, 15);
		label.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label2 = this.lblValue;
		size = new System.Drawing.Size(43, 15);
		label2.Size = size;
		this.lblValue.TabIndex = 2;
		this.lblValue.Text = "Value";
		System.Windows.Forms.Label label3 = this.lblAction;
		location = new System.Drawing.Point(7, 15);
		label3.Location = location;
		this.lblAction.Name = "lblAction";
		System.Windows.Forms.Label label4 = this.lblAction;
		size = new System.Drawing.Size(55, 15);
		label4.Size = size;
		this.lblAction.TabIndex = 0;
		this.lblAction.Text = "Action";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 122);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(650, 315);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 2;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 97);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(650, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.grpProduct.Controls.Add(this.lstCustomers);
		this.grpProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.grpProduct;
		location = new System.Drawing.Point(8, 11);
		groupBox15.Location = location;
		this.grpProduct.Name = "grpProduct";
		System.Windows.Forms.GroupBox groupBox16 = this.grpProduct;
		size = new System.Drawing.Size(234, 421);
		groupBox16.Size = size;
		this.grpProduct.TabIndex = 0;
		this.grpProduct.TabStop = false;
		this.lstCustomers.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCustomers.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCustomers.BackColor = System.Drawing.Color.Transparent;
		this.lstCustomers.disableWhenChecked = false;
		this.lstCustomers.FBREnabled = false;
		this.lstCustomers.HeadingLabelName = "lblHeading";
		this.lstCustomers.HeadingText = "Customers Types";
		Candela.uiListControl obj5 = this.lstCustomers;
		location = new System.Drawing.Point(7, 11);
		obj5.Location = location;
		this.lstCustomers.Name = "lstCustomers";
		this.lstCustomers.OnlyActiveShops = false;
		this.lstCustomers.OnlyReplicatedShops = false;
		this.lstCustomers.ShopOwnerID = null;
		this.lstCustomers.ShowAddNewButton = false;
		this.lstCustomers.ShowFilterButton = true;
		this.lstCustomers.ShowInverse = true;
		this.lstCustomers.ShowMagnifierButton = false;
		this.lstCustomers.ShowNoCheck = false;
		this.lstCustomers.ShowResetAllButton = false;
		this.lstCustomers.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCustomers;
		size = new System.Drawing.Size(221, 404);
		obj6.Size = size;
		this.lstCustomers.TabIndex = 0;
		this.lstCustomers.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabNestedPrices.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabNestedPrices = this.TabNestedPrices;
		location = new System.Drawing.Point(4, 22);
		tabNestedPrices.Location = location;
		this.TabNestedPrices.Name = "TabNestedPrices";
		System.Windows.Forms.TabPage tabNestedPrices2 = this.TabNestedPrices;
		margin = new System.Windows.Forms.Padding(3);
		tabNestedPrices2.Padding = margin;
		System.Windows.Forms.TabPage tabNestedPrices3 = this.TabNestedPrices;
		size = new System.Drawing.Size(1020, 530);
		tabNestedPrices3.Size = size;
		this.TabNestedPrices.TabIndex = 1;
		this.TabNestedPrices.Text = "Customer's Types Based Nested Product Prices";
		this.TabNestedPrices.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.GroupBox7);
		this.GroupBox5.Controls.Add(this.GroupBox11);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(5, 5);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 521);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox7.Controls.Add(this.GroupBox8);
		this.GroupBox7.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox7;
		location = new System.Drawing.Point(248, 11);
		groupBox19.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox7;
		size = new System.Drawing.Size(756, 504);
		groupBox20.Size = size;
		this.GroupBox7.TabIndex = 1;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Product info";
		this.GroupBox8.Controls.Add(this.chkHoldNested);
		this.GroupBox8.Controls.Add(this.btnClearNestedGrid);
		this.GroupBox8.Controls.Add(this.btnLoadSelectedNestedProduct);
		this.GroupBox8.Controls.Add(this.txtNestedPrice);
		this.GroupBox8.Controls.Add(this.txtNestedProductCode);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox8;
		location = new System.Drawing.Point(6, 19);
		groupBox21.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox8;
		size = new System.Drawing.Size(744, 40);
		groupBox22.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Product, Price Entry";
		this.chkHoldNested.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHoldNested;
		location = new System.Drawing.Point(415, 16);
		checkBox3.Location = location;
		this.chkHoldNested.Name = "chkHoldNested";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHoldNested;
		size = new System.Drawing.Size(48, 17);
		checkBox4.Size = size;
		this.chkHoldNested.TabIndex = 4;
		this.chkHoldNested.Text = "Hold";
		this.chkHoldNested.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnClearNestedGrid;
		location = new System.Drawing.Point(557, 12);
		button39.Location = location;
		this.btnClearNestedGrid.Name = "btnClearNestedGrid";
		System.Windows.Forms.Button button40 = this.btnClearNestedGrid;
		size = new System.Drawing.Size(90, 23);
		button40.Size = size;
		this.btnClearNestedGrid.TabIndex = 3;
		this.btnClearNestedGrid.Tag = "HideText";
		this.btnClearNestedGrid.Text = "Clear Grid";
		this.btnClearNestedGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button41 = this.btnLoadSelectedNestedProduct;
		location = new System.Drawing.Point(463, 12);
		button41.Location = location;
		this.btnLoadSelectedNestedProduct.Name = "btnLoadSelectedNestedProduct";
		System.Windows.Forms.Button button42 = this.btnLoadSelectedNestedProduct;
		size = new System.Drawing.Size(90, 23);
		button42.Size = size;
		this.btnLoadSelectedNestedProduct.TabIndex = 2;
		this.btnLoadSelectedNestedProduct.Tag = "";
		this.btnLoadSelectedNestedProduct.Text = "Select Products";
		this.btnLoadSelectedNestedProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtNestedPrice;
		location = new System.Drawing.Point(6, 13);
		textBox5.Location = location;
		this.txtNestedPrice.MaxLength = 8;
		this.txtNestedPrice.Name = "txtNestedPrice";
		System.Windows.Forms.TextBox textBox6 = this.txtNestedPrice;
		size = new System.Drawing.Size(102, 20);
		textBox6.Size = size;
		this.txtNestedPrice.TabIndex = 0;
		this.txtNestedProductCode.AllowHold = false;
		this.txtNestedProductCode.AllowiWeightBarCodeScanning = false;
		this.txtNestedProductCode.ApplyLineItemFilter = false;
		this.txtNestedProductCode.BarcodeType = "";
		this.txtNestedProductCode.batchNo = "";
		this.txtNestedProductCode.ClearAfterSelection = true;
		this.txtNestedProductCode.CombinitionCode = "";
		this.txtNestedProductCode.CombinitionID = 0;
		this.txtNestedProductCode.CombinitionName = "";
		this.txtNestedProductCode.CompleteLengthWhenEmpty = true;
		this.txtNestedProductCode.ConFactor = 1.0;
		this.txtNestedProductCode.CostPrice = 0.0;
		this.txtNestedProductCode.CustomerBarCodeEnabled = true;
		this.txtNestedProductCode.EditMask = null;
		this.txtNestedProductCode.EnableMissedSale = false;
		this.txtNestedProductCode.EnableProductCodeSecurity = false;
		this.txtNestedProductCode.FilterByLineItemCombo = null;
		this.txtNestedProductCode.HSCode = "";
		this.txtNestedProductCode.IsLoyaltyClubItem = false;
		this.txtNestedProductCode.IsNestedBarcode = false;
		this.txtNestedProductCode.IsNewRecord = false;
		this.txtNestedProductCode.IsOneLoadLineItem = false;
		this.txtNestedProductCode.IsWeightedBarcode = false;
		this.txtNestedProductCode.KeepFocus = true;
		this.txtNestedProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.LastSelectedLineItem = null;
		this.txtNestedProductCode.LineItemID = 0;
		this.txtNestedProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj7 = this.txtNestedProductCode;
		location = new System.Drawing.Point(116, 13);
		obj7.Location = location;
		this.txtNestedProductCode.Name = "txtNestedProductCode";
		this.txtNestedProductCode.NestedBarcodeID = 0L;
		this.txtNestedProductCode.NestedBarcodePackQty = 0.0;
		this.txtNestedProductCode.NewMode = false;
		this.txtNestedProductCode.NotForDiscount = false;
		this.txtNestedProductCode.Price = 0.0;
		this.txtNestedProductCode.ProdControl = null;
		this.txtNestedProductCode.ProductCode = "";
		this.txtNestedProductCode.ProductCombinitionID = 0;
		this.txtNestedProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.ProductID = 0;
		this.txtNestedProductCode.ProductItemID = 0;
		this.txtNestedProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.Remarks = "";
		this.txtNestedProductCode.RFIDProduct = false;
		this.txtNestedProductCode.RFIDScanned = true;
		this.txtNestedProductCode.RFIDWhere = false;
		this.txtNestedProductCode.RRP = 0.0;
		this.txtNestedProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtNestedProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj8 = this.txtNestedProductCode;
		size = new System.Drawing.Size(296, 20);
		obj8.Size = size;
		this.txtNestedProductCode.SizeCode = "";
		this.txtNestedProductCode.SizeID = 0;
		this.txtNestedProductCode.SizeName = "";
		this.txtNestedProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtNestedProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtNestedProductCode.Stock = 0.0;
		this.txtNestedProductCode.SupplierID = "";
		this.txtNestedProductCode.TabIndex = 1;
		this.txtNestedProductCode.Tag = "IsRequired";
		this.txtNestedProductCode.Tax_at_Retail_Price = false;
		this.txtNestedProductCode.Unit = "";
		this.txtNestedProductCode.UsingForSessions = false;
		this.txtNestedProductCode.VAT = 0.0;
		this.txtNestedProductCode.VatType = "";
		this.txtNestedProductCode.VatValue = 0.0;
		this.txtNestedProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox9.Controls.Add(this.GroupBox10);
		this.GroupBox9.Controls.Add(this.gridNestedProducts);
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox9;
		location = new System.Drawing.Point(6, 60);
		groupBox23.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox9;
		size = new System.Drawing.Size(744, 439);
		groupBox24.Size = size;
		this.GroupBox9.TabIndex = 1;
		this.GroupBox9.TabStop = false;
		this.GroupBox10.Controls.Add(this.btnGenerateNestedPrice);
		this.GroupBox10.Controls.Add(this.txtNestedValue);
		this.GroupBox10.Controls.Add(this.cboNestedActions);
		this.GroupBox10.Controls.Add(this.Label1);
		this.GroupBox10.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox10;
		location = new System.Drawing.Point(6, 7);
		groupBox25.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox10;
		size = new System.Drawing.Size(732, 56);
		groupBox26.Size = size;
		this.GroupBox10.TabIndex = 0;
		this.GroupBox10.TabStop = false;
		System.Windows.Forms.Button button43 = this.btnGenerateNestedPrice;
		location = new System.Drawing.Point(541, 11);
		button43.Location = location;
		this.btnGenerateNestedPrice.Name = "btnGenerateNestedPrice";
		System.Windows.Forms.Button button44 = this.btnGenerateNestedPrice;
		size = new System.Drawing.Size(99, 23);
		button44.Size = size;
		this.btnGenerateNestedPrice.TabIndex = 4;
		this.btnGenerateNestedPrice.Text = "Generate Price";
		this.btnGenerateNestedPrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox7 = this.txtNestedValue;
		location = new System.Drawing.Point(412, 12);
		textBox7.Location = location;
		this.txtNestedValue.MaxLength = 15;
		this.txtNestedValue.Name = "txtNestedValue";
		System.Windows.Forms.TextBox textBox8 = this.txtNestedValue;
		size = new System.Drawing.Size(101, 20);
		textBox8.Size = size;
		this.txtNestedValue.TabIndex = 3;
		this.txtNestedValue.TabStop = false;
		this.txtNestedValue.Tag = "";
		this.cboNestedActions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboNestedActions.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboNestedActions;
		location = new System.Drawing.Point(66, 12);
		comboBox5.Location = location;
		this.cboNestedActions.Name = "cboNestedActions";
		System.Windows.Forms.ComboBox comboBox6 = this.cboNestedActions;
		size = new System.Drawing.Size(278, 21);
		comboBox6.Size = size;
		this.cboNestedActions.TabIndex = 1;
		this.cboNestedActions.Tag = "";
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(370, 15);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(43, 15);
		label6.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Value";
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(7, 15);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(55, 15);
		label8.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Action";
		this.gridNestedProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.gridNestedProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.gridNestedProducts.EmptyRows = true;
		this.gridNestedProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.gridNestedProducts.GroupByBoxVisible = false;
		this.gridNestedProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.gridNestedProducts;
		location = new System.Drawing.Point(5, 98);
		gridEX3.Location = location;
		this.gridNestedProducts.Name = "gridNestedProducts";
		this.gridNestedProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.gridNestedProducts;
		size = new System.Drawing.Size(733, 339);
		gridEX4.Size = size;
		this.gridNestedProducts.TabIndex = 2;
		this.gridNestedProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(5, 67);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.gridNestedProducts;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(733, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox11.Controls.Add(this.btnGeneratedNestedBarcodeStructure);
		this.GroupBox11.Controls.Add(this.GroupBox12);
		this.GroupBox11.Controls.Add(this.btnNestedGenerate);
		this.GroupBox11.Controls.Add(this.lstNestedCustomers);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox11;
		location = new System.Drawing.Point(8, 11);
		groupBox27.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox11;
		size = new System.Drawing.Size(234, 502);
		groupBox28.Size = size;
		this.GroupBox11.TabIndex = 0;
		this.GroupBox11.TabStop = false;
		System.Windows.Forms.Button button45 = this.btnGeneratedNestedBarcodeStructure;
		location = new System.Drawing.Point(124, 454);
		button45.Location = location;
		this.btnGeneratedNestedBarcodeStructure.Name = "btnGeneratedNestedBarcodeStructure";
		System.Windows.Forms.Button button46 = this.btnGeneratedNestedBarcodeStructure;
		size = new System.Drawing.Size(96, 42);
		button46.Size = size;
		this.btnGeneratedNestedBarcodeStructure.TabIndex = 4;
		this.btnGeneratedNestedBarcodeStructure.Tag = "HideText";
		this.btnGeneratedNestedBarcodeStructure.Text = "Load Grid";
		this.btnGeneratedNestedBarcodeStructure.UseVisualStyleBackColor = true;
		this.GroupBox12.Controls.Add(this.cmbFilterType1);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox12;
		location = new System.Drawing.Point(9, 389);
		groupBox29.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox12;
		size = new System.Drawing.Size(211, 54);
		groupBox30.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Show Products";
		this.cmbFilterType1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFilterType1.FormattingEnabled = true;
		this.cmbFilterType1.Items.AddRange(new object[2] { "All Products", "Show Active Products only" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbFilterType1;
		location = new System.Drawing.Point(18, 19);
		comboBox7.Location = location;
		this.cmbFilterType1.Name = "cmbFilterType1";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbFilterType1;
		size = new System.Drawing.Size(177, 21);
		comboBox8.Size = size;
		this.cmbFilterType1.TabIndex = 9;
		this.cmbFilterType1.Tag = "";
		System.Windows.Forms.Button button47 = this.btnNestedGenerate;
		location = new System.Drawing.Point(6, 454);
		button47.Location = location;
		this.btnNestedGenerate.Name = "btnNestedGenerate";
		System.Windows.Forms.Button button48 = this.btnNestedGenerate;
		size = new System.Drawing.Size(95, 42);
		button48.Size = size;
		this.btnNestedGenerate.TabIndex = 2;
		this.btnNestedGenerate.Tag = "HideText";
		this.btnNestedGenerate.Text = "Generate";
		this.btnNestedGenerate.UseVisualStyleBackColor = true;
		this.lstNestedCustomers.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstNestedCustomers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstNestedCustomers.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstNestedCustomers.BackColor = System.Drawing.Color.Transparent;
		this.lstNestedCustomers.disableWhenChecked = false;
		this.lstNestedCustomers.FBREnabled = false;
		this.lstNestedCustomers.HeadingLabelName = "lblHeading";
		this.lstNestedCustomers.HeadingText = "Customers Types";
		Candela.uiListControl obj9 = this.lstNestedCustomers;
		location = new System.Drawing.Point(7, 11);
		obj9.Location = location;
		this.lstNestedCustomers.Name = "lstNestedCustomers";
		this.lstNestedCustomers.OnlyActiveShops = false;
		this.lstNestedCustomers.OnlyReplicatedShops = false;
		this.lstNestedCustomers.ShopOwnerID = null;
		this.lstNestedCustomers.ShowAddNewButton = false;
		this.lstNestedCustomers.ShowFilterButton = true;
		this.lstNestedCustomers.ShowInverse = true;
		this.lstNestedCustomers.ShowMagnifierButton = false;
		this.lstNestedCustomers.ShowNoCheck = false;
		this.lstNestedCustomers.ShowResetAllButton = false;
		this.lstNestedCustomers.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstNestedCustomers;
		size = new System.Drawing.Size(221, 370);
		obj10.Size = size;
		this.lstNestedCustomers.TabIndex = 0;
		this.lstNestedCustomers.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopPrices);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDefCustomerPrices";
		this.Text = "Customer's Types Based Product Prices";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabShopPrices.ResumeLayout(false);
		this.TabPgShopPrices.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.grpProductSelection.ResumeLayout(false);
		this.grpProductinfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpProduct.ResumeLayout(false);
		this.TabNestedPrices.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.gridNestedProducts).EndInit();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action Name] not in ('Percentage of Cost Price','Latest GRN Net Purchase price')");
			cboActions.ValueMember = "Action ID";
			cboActions.DisplayMember = "Action Name";
			cboActions.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action Name] not in ('Percentage of Cost Price','Latest GRN Net Purchase price')");
			cboNestedActions.ValueMember = "Action ID";
			cboNestedActions.DisplayMember = "Action Name";
			cboNestedActions.DataSource = filterDataFromDataTable2;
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
			cboNestedActions.SelectedIndex = 0;
			txtValue.Text = string.Empty;
			txtNestedValue.Text = string.Empty;
			txtPrice.Text = string.Empty;
			txtNestedPrice.Text = string.Empty;
			lstCustomers.ConfigureControl();
			lstCustomers.Refresh();
			lstNestedCustomers.ConfigureControl();
			lstNestedCustomers.Refresh();
			gridNestedProducts.DataSource = null;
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
			chkHoldNested.Checked = chkHoldProduct;
			btnLoadSelectedNestedProduct.BackColor = Color.Transparent;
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
					ModUtlGlobalFunctions.ShowInformationMessage("At least one Article's Price must be defined");
					txtProductCode.Focus();
					return false;
				}
				FillModel();
			}
			else
			{
				if (Mode == global::Utility.Utility.EnumDataMode.New && gridNestedProducts.RecordCount <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgArticlePriceValidation"));
					txtNestedProductCode.Focus();
					return false;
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
		checked
		{
			try
			{
				if (TabShopPrices.SelectedTab == TabPgShopPrices)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Ready for Save,Please Wait.......", this);
					mobjModel = new List<CustomerBasedProductPrice>();
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row in dataTable.Rows)
					{
						Application.DoEvents();
						int num = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
						int num2 = grdAllRecords.RootTable.Columns.Count - 1;
						int num3 = num;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							CustomerBasedProductPrice customerBasedProductPrice = new CustomerBasedProductPrice();
							DataColumn dataColumn = new DataColumn();
							dataColumn.Caption = grdAllRecords.RootTable.Columns[num3].Caption;
							CustomerBasedProductPrice customerBasedProductPrice2 = customerBasedProductPrice;
							customerBasedProductPrice2.CustomerID = GetCustomerID(grdAllRecords.RootTable.Columns[num3].Key.ToString());
							customerBasedProductPrice2.SKUItemID = Conversions.ToInteger(row[2]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn.Caption, "Delete", TextCompare: false) == 0)
							{
								customerBasedProductPrice2.Price = 0.0;
							}
							else
							{
								customerBasedProductPrice2.Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[num3].ToString(), string.Empty, TextCompare: false) == 0, 0, row[num3].ToString()));
							}
							customerBasedProductPrice2.LastUpdate = DateTime.Now;
							customerBasedProductPrice2.ActivityLog.ShopID = -1;
							customerBasedProductPrice2.ActivityLog.ScreenTitle = TabPgShopPrices.Text;
							customerBasedProductPrice2.ActivityLog.LogGroup = "Configuration -> Misc";
							customerBasedProductPrice2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
							customerBasedProductPrice2 = null;
							mobjModel.Add(customerBasedProductPrice);
							num3++;
						}
					}
					grdAllRecords.UpdateData();
					DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
					dataTable2.AcceptChanges();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						if (PIDs.Contains(Conversions.ToInteger(row2[2])))
						{
							PIDs.Remove(Conversions.ToInteger(row2[2]));
						}
					}
					DeletedPIDs = string.Join(",", PIDs);
				}
				else
				{
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
					Application.DoEvents();
					mobjModelNested = new List<CustomerBasedNestedProductPrice>();
					DataTable dataTable3 = (DataTable)gridNestedProducts.DataSource;
					DataTable changes = dataTable3.GetChanges(DataRowState.Modified);
					DataTable changes2 = dataTable3.GetChanges(DataRowState.Added);
					Application.DoEvents();
					CustomerBasedNestedProductPrice ObjModal = default(CustomerBasedNestedProductPrice);
					if ((changes != null && changes.Rows.Count != 0) ? true : false)
					{
						FillDetailNested(ref ObjModal, changes);
					}
					if ((changes2 != null && changes2.Rows.Count != 0) ? true : false)
					{
						FillDetailNested(ref ObjModal, changes2);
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
						ModUtlGlobalFunctions.ShowProgressBar("Saving Records,Please Wait.......", this);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						string text = string.Empty;
						foreach (object selectedItem in lstCustomers.ListItem.SelectedItems)
						{
							object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
							Application.DoEvents();
							DataRowView dataRowView = (DataRowView)objectValue;
							text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Customer Type ID"].ToString()) : (text + dataRowView["Customer Type ID"].ToString()));
						}
						if (new CustomerbasedPriceDAL().Add(mobjModel, DeletedPIDs, text))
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
					if (new CustomerbasedPriceDAL().AddNested(mobjModelNested))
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

	private void PoulateGrid()
	{
		string text = string.Empty;
		string strCondition = string.Empty;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstCustomers.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one Customer's Type from avaliable list of Customer's Types");
					lstCustomers.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("Loading Data,Please Wait.......", this);
				Application.DoEvents();
				DTProducts = new DataTable();
				DTProducts = new CustomerbasedPriceDAL().GetProducts();
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedCustomers();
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
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["CustomerName"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["CustomerName"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				dataColumn4.ColumnName = "Delete";
				dataColumn4.Caption = "Delete";
				dataColumn4.DefaultValue = "Delete";
				DTProducts.Columns.Add(dataColumn4);
				grdAllRecords.DataSource = DTProducts;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				Application.DoEvents();
				foreach (object selectedItem in lstCustomers.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					Application.DoEvents();
					DataRowView dataRowView = (DataRowView)objectValue;
					text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Customer Type ID"].ToString()) : (text + dataRowView["Customer Type ID"].ToString()));
				}
				if (text.Trim().Length > 0)
				{
					strCondition = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType.SelectedItem, "All Products", TextCompare: false)) ? ("  Where tblDefProducts.status=1 and dbo.tblDefProductPriceCustomerBased.Customer_Id in (" + text + ") AND (tblDefProductPrice.end_date IS NULL) ") : ("  Where dbo.tblDefProductPriceCustomerBased.Customer_Id in (" + text + ") AND (tblDefProductPrice.end_date IS NULL) "));
				}
				DataTable dataTable2 = new DataTable();
				Application.DoEvents();
				dataTable2 = new CustomerbasedPriceDAL().LoadExistingArticlesPrices(strCondition);
				Application.DoEvents();
				if (dataTable2.Rows.Count > 0)
				{
					int num5 = 0;
					int num6 = 0;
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
						DataTable dataTable3 = new DataTable();
						strCondition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE     (dbo.tblDefProductPriceCustomerBased.Item_id = ", row[2]), "  )"));
						dataTable3 = new CustomerbasedPriceDAL().LoadCustomerbasedPrices(strCondition);
						foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
						{
							foreach (DataRow row2 in dataTable3.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Member Code"].ToString(), column.Key.ToString(), TextCompare: false) == 0)
								{
									dataRow2[column.Index] = RuntimeHelpers.GetObjectValue(row2["Price"]);
								}
							}
						}
						num5 = Conversions.ToInteger(row[2].ToString());
						num6 = Conversions.ToInteger(row[1].ToString());
						DTProducts.Rows.Add(dataRow2);
					}
				}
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
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private DataTable ListOFSelectedCustomers()
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (dataTable.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("CustomerID", typeof(int));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("CustomerCode", typeof(string));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("CustomerName", typeof(string));
				dataTable.Columns.Add(column3);
			}
			UniqueConstraint constraint = new UniqueConstraint("CustomerName", dataTable.Columns["CustomerName"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			foreach (object selectedItem in lstCustomers.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				DataRow dataRow = dataTable.NewRow();
				DataRowView dataRowView = (DataRowView)objectValue;
				dataRow["CustomerID"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type ID"]);
				dataRow["CustomerName"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type Name"]);
				dataRow["CustomerCode"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type Code"]);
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

	private void PopulateCustomersList()
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()]).Copy(), "[Customer Type ID]<> 0");
			lstCustomers.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Customer Type Name"].ColumnName;
			lstCustomers.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Customer Type ID"].ColumnName;
			lstCustomers.ListItem.DataSource = filterDataFromDataTable;
			lstCustomers.ListItem.SelectedIndex = -1;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()]).Copy(), "[Customer Type ID]<> 0");
			lstNestedCustomers.ListItem.DisplayMember = filterDataFromDataTable.Table.Columns["Customer Type Name"].ColumnName;
			lstNestedCustomers.ListItem.ValueMember = filterDataFromDataTable.Table.Columns["Customer Type ID"].ColumnName;
			lstNestedCustomers.ListItem.DataSource = filterDataFromDataTable;
			lstNestedCustomers.ListItem.SelectedIndex = -1;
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
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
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
					int num = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
					if (column.Index >= num)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "Delete", TextCompare: false) == 0)
						{
							grdAllRecords.RootTable.Columns[column.Index].ButtonStyle = ButtonStyle.ButtonCell;
							grdAllRecords.RootTable.Columns[column.Index].HeaderAlignment = TextAlignment.Far;
							grdAllRecords.RootTable.Columns[column.Index].TextAlignment = TextAlignment.Center;
							grdAllRecords.RootTable.Columns[column.Index].Width = 70;
							grdAllRecords.RootTable.Columns["Delete"].ButtonText = "Delete";
							grdAllRecords.RootTable.Columns[column.Index].Selectable = true;
							grdAllRecords.RootTable.Columns[column.Index].ButtonDisplayMode = CellButtonDisplayMode.Always;
						}
						else
						{
							grdAllRecords.RootTable.Columns[column.Index].Width = 110;
							grdAllRecords.RootTable.Columns[column.Index].MaxLength = 8;
							grdAllRecords.RootTable.Columns[column.Index].TextAlignment = TextAlignment.Far;
							grdAllRecords.RootTable.Columns[column.Index].HeaderAlignment = TextAlignment.Far;
							grdAllRecords.RootTable.Columns[column.Index].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						}
					}
				}
				grdAllRecords.RootTable.SortKeys.Clear();
				grdAllRecords.RootTable.HeaderLines = 2;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				return;
			}
			gridNestedProducts.RootTable.Columns[8].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[9].EditType = EditType.NoEdit;
			gridNestedProducts.AllowEdit = InheritableBoolean.True;
			gridNestedProducts.RootTable.Columns[4].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[5].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[11].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[6].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[7].EditType = EditType.NoEdit;
			gridNestedProducts.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			gridNestedProducts.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			gridNestedProducts.RootTable.Columns[2].Visible = false;
			gridNestedProducts.RootTable.Columns[0].Visible = false;
			gridNestedProducts.RootTable.Columns[1].Visible = false;
			gridNestedProducts.RootTable.Columns[10].Visible = false;
			gridNestedProducts.RootTable.Columns[3].Visible = false;
			gridNestedProducts.RootTable.Columns[4].Width = 110;
			gridNestedProducts.RootTable.Columns[5].Width = 200;
			gridNestedProducts.RootTable.Columns[11].Width = 80;
			gridNestedProducts.RootTable.Columns[8].Width = 80;
			foreach (GridEXColumn column2 in gridNestedProducts.RootTable.Columns)
			{
				if (column2.Index >= 8)
				{
					gridNestedProducts.RootTable.Columns[column2.Index].Width = 110;
					gridNestedProducts.RootTable.Columns[column2.Index].MaxLength = 8;
					gridNestedProducts.RootTable.Columns[column2.Index].TextAlignment = TextAlignment.Far;
					gridNestedProducts.RootTable.Columns[column2.Index].HeaderAlignment = TextAlignment.Far;
					gridNestedProducts.RootTable.Columns[column2.Index].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
			}
			gridNestedProducts.RootTable.SortKeys.Clear();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, gridNestedProducts.Name, gridNestedProducts);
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
				ModUtlGlobalFunctions.ShowProgressBar("Loading Selecetd Products", this);
				Application.DoEvents();
				empty = ctrlProductSelection.WhereString;
				empty2 = "";
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					Application.DoEvents();
					empty2 = Conversions.ToString(Interaction.IIf(empty2.Length > 0, empty2 + "," + gridEXRow.Cells[2].Value.ToString(), gridEXRow.Cells[2].Value.ToString()));
				}
				if (empty2.Length > 0)
				{
					empty = empty + " AND dbo.tblProductItem.Product_Item_ID NOT IN (" + empty2 + ")";
				}
				DataTable dataTable = new DataTable();
				Application.DoEvents();
				dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				Application.DoEvents();
				DataTable dataTable2 = new CustomerbasedPriceDAL().LoadSelectedProducts(empty);
				int num = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
				int num2 = dataTable.Columns.Count - 1;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = dataTable.Columns[num3].DataType;
					dataColumn.Caption = dataTable.Columns[num3].Caption;
					dataColumn.ColumnName = dataTable.Columns[num3].ColumnName;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn.Caption, "Delete", TextCompare: false) == 0)
					{
						dataColumn.DefaultValue = "Delete";
					}
					else
					{
						dataColumn.DefaultValue = Conversion.Val(txtPrice.Text);
					}
					dataTable2.Columns.Add(dataColumn);
					num3++;
				}
				dataTable.Merge(dataTable2);
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.Refetch();
				ApplyGridSettings();
				Application.DoEvents();
				string text = string.Empty;
				string strCondition = string.Empty;
				foreach (object selectedItem in lstCustomers.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					Application.DoEvents();
					DataRowView dataRowView = (DataRowView)objectValue;
					text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Customer Type ID"].ToString()) : (text + dataRowView["Customer Type ID"].ToString()));
				}
				if (text.Trim().Length > 0)
				{
					strCondition = "  Where dbo.tblDefProductPriceCustomerBased.Customer_Id in (" + text + ") AND (tblDefProductPrice.end_date IS NULL) And " + empty;
				}
				DataTable dataTable3 = new CustomerbasedPriceDAL().LoadExistingArticlesPrices(strCondition);
				Application.DoEvents();
				if (dataTable3.Rows.Count > 0)
				{
					int num6 = 0;
					int num7 = 0;
					foreach (DataRow row in dataTable3.Rows)
					{
						Application.DoEvents();
						if (Conversions.ToDouble(row[2].ToString()) == (double)num6)
						{
							continue;
						}
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
						dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
						dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
						dataRow2[8] = RuntimeHelpers.GetObjectValue(row[8]);
						dataRow2[6] = RuntimeHelpers.GetObjectValue(row[6]);
						dataRow2[5] = RuntimeHelpers.GetObjectValue(row[5]);
						DataTable dataTable4 = new DataTable();
						strCondition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE     (dbo.tblDefProductPriceCustomerBased.Item_id = ", row[2]), "  )"));
						dataTable4 = new CustomerbasedPriceDAL().LoadCustomerbasedPrices(strCondition);
						foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
						{
							foreach (DataRow row2 in dataTable4.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Member Code"].ToString(), column.Key.ToString(), TextCompare: false) == 0)
								{
									dataRow2[column.Index] = RuntimeHelpers.GetObjectValue(row2["Price"]);
								}
							}
						}
						num6 = Conversions.ToInteger(row[2].ToString());
						num7 = Conversions.ToInteger(row[1].ToString());
						dataTable.Rows.Add(dataRow2);
					}
				}
				dataTable.AcceptChanges();
				grdAllRecords.Refetch();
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

	private int GetCustomerID(string CustomerDisplayName)
	{
		int result = default(int);
		try
		{
			foreach (object item in lstCustomers.ListItem.Items)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				DataRowView dataRowView = (DataRowView)objectValue;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowView[1].ToString(), CustomerDisplayName, TextCompare: false) == 0)
				{
					result = Conversions.ToInteger(dataRowView["Customer Type ID"]);
					return result;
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

	private void ApplyPrice()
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
					DataTable dataTable2 = (DataTable)grdAllRecords.DataSource;
					dataTable2.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row in dataTable2.Rows)
					{
						Application.DoEvents();
						int num6 = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
						int num7 = grdAllRecords.RootTable.Columns.Count - 1;
						int num3 = num6;
						while (true)
						{
							int num8 = num3;
							int num5 = num7;
							if (num8 > num5)
							{
								break;
							}
							DataColumn dataColumn2 = new DataColumn();
							dataColumn2.Caption = grdAllRecords.RootTable.Columns[num3].Caption;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn2.Caption, "Delete", TextCompare: false) == 0)
							{
								row[num3] = "Delete";
							}
							else
							{
								row[num3] = Math.Round(Conversions.ToDouble(row[6].ToString()) * Conversion.Val(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
							}
							num3++;
						}
					}
					dataTable2.AcceptChanges();
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				case 2:
				{
					DataTable dataTable3 = (DataTable)grdAllRecords.DataSource;
					dataTable3.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row2 in dataTable3.Rows)
					{
						Application.DoEvents();
						int num9 = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
						int num10 = grdAllRecords.RootTable.Columns.Count - 1;
						int num3 = num9;
						while (true)
						{
							int num11 = num3;
							int num5 = num10;
							if (num11 > num5)
							{
								break;
							}
							DataColumn dataColumn3 = new DataColumn();
							dataColumn3.Caption = grdAllRecords.RootTable.Columns[num3].Caption;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn3.Caption, "Delete", TextCompare: false) == 0)
							{
								row2[num3] = "Delete";
							}
							else
							{
								row2[num3] = Math.Round(Conversions.ToDouble(row2[6].ToString()) + Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
							}
							num3++;
						}
					}
					dataTable3.AcceptChanges();
					grdAllRecords.DataSource = dataTable3;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					break;
				}
				case 3:
				{
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					Application.DoEvents();
					foreach (DataRow row3 in dataTable.Rows)
					{
						Application.DoEvents();
						int num = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
						int num2 = grdAllRecords.RootTable.Columns.Count - 1;
						int num3 = num;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							DataColumn dataColumn = new DataColumn();
							dataColumn.Caption = grdAllRecords.RootTable.Columns[num3].Caption;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn.Caption, "Delete", TextCompare: false) == 0)
							{
								row3[num3] = "Delete";
							}
							else
							{
								row3[num3] = Math.Round(Conversions.ToDouble(row3[6].ToString()) - Conversion.Val(txtValue.Text), global::Utility.Utility.gintAmountRound);
							}
							num3++;
						}
					}
					dataTable.AcceptChanges();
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

	private void frmDefCustomerPrices_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCustomerBasedArticlesPrice_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			PopulateCustomersList();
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

	private void frmDefCustomerBasedArticlesPrice_Activated(object sender, EventArgs e)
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
			mobjModelNested = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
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

	private void frmDefCustomerBasedArticlesPrice_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Prices");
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
				gridNestedProducts.DataSource = null;
				gridNestedProducts.ClearStructure();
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

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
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
						ModUtlGlobalFunctions.ShowInformationMessage("Please first select Customer's Types and press Generate button");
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
							ModUtlGlobalFunctions.ShowInformationMessage("SKU Already exist,Duplicate Entry is not allowed");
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
					int num = Enum.GetNames(typeof(EnumGridCustomerbasedPrices)).Length;
					int num2 = dataRow2.Table.Columns.Count - 1;
					int num3 = num;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						DataColumn dataColumn = new DataColumn();
						dataColumn.Caption = grdAllRecords.RootTable.Columns[num3].Caption;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataColumn.Caption, "Delete", TextCompare: false) == 0)
						{
							dataRow2[num3] = "Delete";
						}
						else
						{
							dataRow2[num3] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtPrice.Text.Trim().Length <= 0, 0, txtPrice.Text));
						}
						num3++;
					}
					DTProducts.Rows.Add(dataRow2);
					grdAllRecords.DataSource = DTProducts;
					grdAllRecords.Refetch();
					ApplyGridSettings();
					return;
				}
				if (gridNestedProducts.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please first select Customer's Types and press Generate button");
					return;
				}
				DTProducts = (DataTable)gridNestedProducts.DataSource;
				DataRow[] array = default(DataRow[]);
				if (gridNestedProducts.RecordCount > 0)
				{
					DataTable dataTable2 = (DataTable)gridNestedProducts.DataSource;
					array = dataTable2.Select("[Item ID] = " + Conversions.ToString(txtNestedProductCode.ProductItemID));
				}
				DataTable productAlternateBarcodeNested = new ProductDAL().GetProductAlternateBarcodeNested(txtNestedProductCode.ProductItemID);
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
					dataRow4["Item ID"] = txtNestedProductCode.ProductItemID;
					dataRow4["Parent Product Code"] = txtNestedProductCode.ProductCode;
					dataRow4["Parent Product Name"] = txtNestedProductCode.ProductName;
					dataRow4["Last update"] = DateTime.Now;
					dataRow4["Nested ID"] = RuntimeHelpers.GetObjectValue(row["AlternateBarcode_ID"]);
					dataRow4["Nested P.Code"] = RuntimeHelpers.GetObjectValue(row["Barcode"]);
					dataRow4["Nested P.Name"] = RuntimeHelpers.GetObjectValue(row["Description"]);
					dataRow4["Nested RPrice"] = RuntimeHelpers.GetObjectValue(row["Price"]);
					dataRow4["Conv. Factor"] = RuntimeHelpers.GetObjectValue(row["Qty"]);
					int num6 = dataRow4.Table.Columns.Count - 1;
					int num7 = 12;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						dataRow4[num7] = RuntimeHelpers.GetObjectValue(Interaction.IIf(txtNestedPrice.Text.Trim().Length <= 0, 0, txtNestedPrice.Text));
						num7++;
					}
					DTProducts.Rows.Add(dataRow4);
				}
				gridNestedProducts.DataSource = DTProducts;
				gridNestedProducts.Refetch();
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
					ModUtlGlobalFunctions.ShowInformationMessage("Please first select Customer's Types and press Generate button");
					return;
				}
			}
			else
			{
				if (gridNestedProducts.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please first select Customer's Types and press Generate button");
					return;
				}
				btnLoadSelectedNestedProduct.BackColor = Color.Red;
				TabShopPrices.SelectedIndex = 0;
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
			if (!(btnLoadSelectedNestedProduct.BackColor == Color.Red))
			{
				grpProductSelection.Visible = false;
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
				{
					return;
				}
				DataTable dataSource = (DataTable)grdAllRecords.DataSource;
				grdAllRecords.DataSource = dataSource;
				AppendProductListToGrid();
			}
			else
			{
				grpProductSelection.Visible = false;
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) ? true : false)
				{
					return;
				}
				if (gridNestedProducts.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("SelectCustomerType"));
					return;
				}
				DataTable dataSource2 = (DataTable)gridNestedProducts.DataSource;
				gridNestedProducts.DataSource = dataSource2;
				AppendProductListToGridNested();
			}
			btnLoadSelectedNestedProduct.BackColor = Color.Transparent;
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

	private void btnGeneratePrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("SelectCustomerType"));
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
			else
			{
				ApplyPrice();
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

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHold.Checked;
			txtNestedProductCode.AllowHold = chkHoldNested.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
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
				stringBuilder2.AppendLine(" tblDefProducts.item_name as [Name] ");
				stringBuilder2.AppendLine(", tblProductItem.avg_cost_price as Cost ");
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
					if (!File.Exists(Application.StartupPath + "\\Customer_Based_Prices_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Customer_Based_Prices_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Customer_Based_Prices_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\Customer_Based_Prices_Products.txt");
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

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		if (TabShopPrices.SelectedTab == TabPgShopPrices)
		{
			if (grdAllRecords.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("SelectCustomerType"));
				return;
			}
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Loading....");
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
				{
					if (OpenFileDialog1.FileName.Contains(".txt"))
					{
						GetTextFileData();
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Please select text file.");
					}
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
		if (gridNestedProducts.DataSource == null)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("SelectCustomerType"));
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetNestedTextFileData();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select text file.");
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnNestedGenerate_Click(object sender, EventArgs e)
	{
		try
		{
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

	public void GetNestedTextFileData()
	{
		checked
		{
			try
			{
				ShopbasedPriceDAL shopbasedPriceDAL = new ShopbasedPriceDAL();
				DataTable dataTable = (DataTable)gridNestedProducts.DataSource;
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
									else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedPrice.Text, string.Empty, TextCompare: false) != 0)
									{
										filterDataFromDataTable2[0][num2] = txtNestedPrice.Text;
									}
									else
									{
										filterDataFromDataTable2[0][num2] = 0;
									}
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedPrice.Text, string.Empty, TextCompare: false) != 0)
								{
									filterDataFromDataTable2[0][num2] = txtNestedPrice.Text;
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
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedPrice.Text, string.Empty, TextCompare: false) != 0)
								{
									dataRow2[num6] = txtNestedPrice.Text;
								}
								else
								{
									dataRow2[num6] = 0;
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedPrice.Text, string.Empty, TextCompare: false) != 0)
							{
								dataRow2[num6] = txtNestedPrice.Text;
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
					if (!File.Exists(Application.StartupPath + "\\Customer_Based_Prices_Products.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Customer_Based_Prices_Products.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Customer_Based_Prices_Products.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					MessageBox.Show("Some products are not loaded.You san see log of products in " + Application.StartupPath + " \\Customer_Based_Prices_Products.txt");
				}
				gridNestedProducts.DataSource = null;
				gridNestedProducts.DataSource = dataTable;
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

	private void PoulateNestedGrid()
	{
		string text = string.Empty;
		string strCondition = string.Empty;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstNestedCustomers.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one Customer's Type from avaliable list of Customer's Types");
					lstNestedCustomers.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("Loading Data,Please Wait.......", this);
				Application.DoEvents();
				DTProducts = new DataTable();
				DTProducts = new CustomerbasedPriceDAL().GetNestedProducts();
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedNestedCustomers();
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
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["CustomerName"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["CustomerName"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				gridNestedProducts.DataSource = DTProducts;
				gridNestedProducts.RetrieveStructure();
				ApplyGridSettings();
				Application.DoEvents();
				foreach (object selectedItem in lstNestedCustomers.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					Application.DoEvents();
					DataRowView dataRowView = (DataRowView)objectValue;
					text = ((text.Trim().Length != 0) ? (text + "," + dataRowView["Customer Type ID"].ToString()) : (text + dataRowView["Customer Type ID"].ToString()));
				}
				if (text.Trim().Length > 0)
				{
					strCondition = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbFilterType1.SelectedItem, "All Products", TextCompare: false)) ? ("  Where tblDefProducts.status=1 and dbo.tblDefNestedProductPriceCustomerBased.Customer_Id in (" + text + ") ") : ("  Where dbo.tblDefNestedProductPriceCustomerBased.Customer_Id in (" + text + ") "));
				}
				DataTable dataTable2 = new DataTable();
				Application.DoEvents();
				dataTable2 = new CustomerbasedPriceDAL().LoadExistingNestedArticlesPrices(strCondition);
				Application.DoEvents();
				if (dataTable2.Rows.Count > 0)
				{
					int num5 = 0;
					int num6 = 0;
					DataTable dataTable3 = new DataTable();
					dataTable3 = new CustomerbasedPriceDAL().LoadCustomerbasedPricesNested();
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Member Code"].ToString(), column.Caption.ToString(), TextCompare: false) == 0)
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
				gridNestedProducts.DataSource = DTProducts;
				gridNestedProducts.RetrieveStructure();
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
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private DataTable ListOFSelectedNestedCustomers()
	{
		try
		{
			DataTable dataTable = new DataTable();
			if (dataTable.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("CustomerID", typeof(int));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("CustomerCode", typeof(string));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("CustomerName", typeof(string));
				dataTable.Columns.Add(column3);
			}
			UniqueConstraint constraint = new UniqueConstraint("CustomerName", dataTable.Columns["CustomerName"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
			foreach (object selectedItem in lstNestedCustomers.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				DataRow dataRow = dataTable.NewRow();
				DataRowView dataRowView = (DataRowView)objectValue;
				dataRow["CustomerID"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type ID"]);
				dataRow["CustomerName"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type Name"]);
				dataRow["CustomerCode"] = RuntimeHelpers.GetObjectValue(dataRowView["Customer Type Code"]);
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "AND tblDefproductAlternateBarcodePrice.end_date IS NULL", TextCompare: false) == 0)
				{
					empty = "tblDefproductAlternateBarcodePrice.end_date IS NULL";
				}
				empty2 = "";
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)gridNestedProducts.DataSource;
				Application.DoEvents();
				DataTable dataTable2 = new CustomerbasedPriceDAL().LoadSelectedProductsNested(empty);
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
					dataColumn.DefaultValue = Conversion.Val(txtNestedPrice.Text);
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
				gridNestedProducts.DataSource = dataTable;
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

	private void TabShopPrices_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabShopPrices.SelectedTab == TabNestedPrices)
			{
				btnLoadSelectedNestedProduct.BackColor = Color.Transparent;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ApplyPriceNested()
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgReadyForSaveInfo"), this);
				Application.DoEvents();
				switch (cboNestedActions.SelectedIndex)
				{
				case 1:
				{
					DataTable dataTable2 = (DataTable)gridNestedProducts.DataSource;
					Application.DoEvents();
					foreach (DataRow row in dataTable2.Rows)
					{
						Application.DoEvents();
						int num5 = gridNestedProducts.RootTable.Columns.Count - 1;
						int num2 = 12;
						while (true)
						{
							int num6 = num2;
							int num4 = num5;
							if (num6 > num4)
							{
								break;
							}
							row[num2] = Math.Round(Conversions.ToDouble(row[8]) * Conversion.Val(txtNestedValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					gridNestedProducts.DataSource = dataTable2;
					gridNestedProducts.Refetch();
					ApplyGridSettings();
					break;
				}
				case 2:
				{
					DataTable dataTable3 = (DataTable)gridNestedProducts.DataSource;
					Application.DoEvents();
					foreach (DataRow row2 in dataTable3.Rows)
					{
						Application.DoEvents();
						int num7 = gridNestedProducts.RootTable.Columns.Count - 1;
						int num2 = 12;
						while (true)
						{
							int num8 = num2;
							int num4 = num7;
							if (num8 > num4)
							{
								break;
							}
							row2[num2] = Math.Round(Conversions.ToDouble(row2[8]) + Conversion.Val(txtNestedValue.Text), global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					gridNestedProducts.DataSource = dataTable3;
					gridNestedProducts.Refetch();
					ApplyGridSettings();
					break;
				}
				case 3:
				{
					DataTable dataTable = (DataTable)gridNestedProducts.DataSource;
					Application.DoEvents();
					foreach (DataRow row3 in dataTable.Rows)
					{
						Application.DoEvents();
						int num = gridNestedProducts.RootTable.Columns.Count - 1;
						int num2 = 12;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							row3[num2] = Math.Round(Conversions.ToDouble(row3[8]) - Conversion.Val(txtNestedValue.Text), global::Utility.Utility.gintAmountRound);
							num2++;
						}
					}
					gridNestedProducts.DataSource = dataTable;
					gridNestedProducts.Refetch();
					ApplyGridSettings();
					break;
				}
				default:
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
					cboNestedActions.Focus();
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

	private void btnGenerateNestedPrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridNestedProducts.DataSource == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please first select Customer's Types and press Generate button");
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedValue.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNestedValue.Text.Trim(), string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				txtNestedValue.Focus();
			}
			else if (cboNestedActions.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboNestedActions.Focus();
			}
			else
			{
				ApplyPriceNested();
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

	public void FillDetailNested(ref CustomerBasedNestedProductPrice ObjModal, DataTable dtSet)
	{
		checked
		{
			try
			{
				foreach (DataRow row in dtSet.Rows)
				{
					Application.DoEvents();
					int num = gridNestedProducts.RootTable.Columns.Count - 1;
					int num2 = 12;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						ObjModal = new CustomerBasedNestedProductPrice();
						CustomerBasedNestedProductPrice customerBasedNestedProductPrice = ObjModal;
						customerBasedNestedProductPrice.CustomerID = GetCustomerID(gridNestedProducts.RootTable.Columns[num2].Key.ToString());
						customerBasedNestedProductPrice.ProductItemID = Conversions.ToInteger(row[2]);
						customerBasedNestedProductPrice.Price = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[num2].ToString(), string.Empty, TextCompare: false) == 0, 0, row[num2].ToString()));
						customerBasedNestedProductPrice.NestedItemID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[3])), 0, RuntimeHelpers.GetObjectValue(row[3])));
						customerBasedNestedProductPrice.Lastupdate = DateTime.Now;
						customerBasedNestedProductPrice.ActivityLog.ShopID = -1;
						customerBasedNestedProductPrice.ActivityLog.ScreenTitle = TabPgShopPrices.Text;
						customerBasedNestedProductPrice.ActivityLog.LogGroup = "Configuration -> Misc";
						customerBasedNestedProductPrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						customerBasedNestedProductPrice = null;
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gmsgShopBasedProductLoaderHelpText"));
			Button button = btnHelp;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelp.Location.X - 80), 600);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateStructure_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstCustomers.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one Customer's Type from avaliable list of Customer's Types");
					lstCustomers.Focus();
					return;
				}
				Application.DoEvents();
				DTProducts = new DataTable();
				DTProducts = new CustomerbasedPriceDAL().GetProducts();
				btnGenerateStructure.Enabled = false;
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedCustomers();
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
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["CustomerName"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["CustomerName"].ToString();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstNestedCustomers.SelectedIDs.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select at least one Customer's Type from avaliable list of Customer's Types");
					lstNestedCustomers.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("Loading Data,Please Wait.......", this);
				Application.DoEvents();
				DTProducts = new DataTable();
				DTProducts = new CustomerbasedPriceDAL().GetNestedProducts();
				Application.DoEvents();
				DataTable dataTable = ListOFSelectedNestedCustomers();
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
					if (!DTProducts.Columns.Contains(dataTable.Rows[num2]["CustomerName"].ToString()))
					{
						dataColumn2.ColumnName = dataTable.Rows[num2]["CustomerName"].ToString();
						dataColumn2.DefaultValue = "0";
						DTProducts.Columns.Add(dataColumn2);
					}
					num2++;
				}
				gridNestedProducts.DataSource = DTProducts;
				gridNestedProducts.RetrieveStructure();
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
				btnGeneratedNestedBarcodeStructure.Enabled = true;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}
}
