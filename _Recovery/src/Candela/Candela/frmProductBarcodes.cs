using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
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
public class frmProductBarcodes : Form, IGeneral
{
	public enum EnumDDLTemplateName
	{
		ID,
		TemplateName,
		Columns,
		Rows,
		LabelWidth,
		LabelHeight,
		LabelTopGap,
		LabelLeftGap,
		VerticalGap,
		HorizontalGap,
		BarWidth,
		BarHeight,
		SheetTopMargin,
		SheetLeftMargin,
		Scale,
		PrinterType
	}

	public enum EnumGridBarcodes
	{
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Price,
		PNumber,
		ProdATBS1,
		ProdATBS2,
		ProdATBS3,
		ProdATBS4,
		ProdATBS5,
		ProdATBS6,
		ManufacturingDate,
		ExpiryDate,
		Delete,
		VendorCode,
		Purchase_type,
		Discount,
		Previos_Price
	}

	public enum EnumGridProductData
	{
		productCode,
		productName,
		productPrice,
		productQty,
		size,
		colour,
		atbs1,
		atbs2,
		atbs3,
		atbs4,
		atbs5,
		atbs6,
		vendorCode,
		Purchase_Type
	}

	public enum EnumGridPriceChange
	{
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		productPrice,
		atbs1,
		atbs2,
		atbs3,
		atbs4,
		atbs5,
		atbs6,
		Delete,
		vendorCode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSelectedBarCodeGeneration")]
	private TabControl _TabSelectedBarCodeGeneration;

	[AccessedThroughProperty("TabPgSelectedBarCodeGeneration")]
	private TabPage _TabPgSelectedBarCodeGeneration;

	[AccessedThroughProperty("chkShowDetail")]
	private CheckBox _chkShowDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpBoxLineItems")]
	private GroupBox _grpBoxLineItems;

	[AccessedThroughProperty("grpBoxSizes")]
	private GroupBox _grpBoxSizes;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("grpBoxProductCode")]
	private GroupBox _grpBoxProductCode;

	[AccessedThroughProperty("lstProductCode")]
	private uiListControl _lstProductCode;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("grpBoxCombinations")]
	private GroupBox _grpBoxCombinations;

	[AccessedThroughProperty("lstCombinations")]
	private uiListControl _lstCombinations;

	[AccessedThroughProperty("cboShops")]
	private ComboBox _cboShops;

	[AccessedThroughProperty("cboSortOn")]
	private ComboBox _cboSortOn;

	[AccessedThroughProperty("lblSortOn")]
	private Label _lblSortOn;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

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

	[AccessedThroughProperty("btnGenerateBarcode")]
	private Button _btnGenerateBarcode;

	[AccessedThroughProperty("chkBarcodePrintPreview")]
	private CheckBox _chkBarcodePrintPreview;

	[AccessedThroughProperty("ddlbarcodes")]
	private ComboBox _ddlbarcodes;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("UiCtrlProductCode2")]
	private uiCtrlProductCode _UiCtrlProductCode2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnProductsMultiProd")]
	private Button _btnProductsMultiProd;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grpProdCtrlContainer")]
	private GroupBox _grpProdCtrlContainer;

	[AccessedThroughProperty("btnProductCancel")]
	private Button _btnProductCancel;

	[AccessedThroughProperty("btnProductExecute")]
	private Button _btnProductExecute;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("chkSequence")]
	private CheckBox _chkSequence;

	[AccessedThroughProperty("btnClearGrid")]
	private Button _btnClearGrid;

	[AccessedThroughProperty("chkLatestPrint")]
	private CheckBox _chkLatestPrint;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("lblBarCodeTemplate1")]
	private Label _lblBarCodeTemplate1;

	[AccessedThroughProperty("ddlbarcodes1")]
	private ComboBox _ddlbarcodes1;

	[AccessedThroughProperty("btnManualGenerateBarcode")]
	private Button _btnManualGenerateBarcode;

	[AccessedThroughProperty("chkManualBarcodePrintPreview")]
	private CheckBox _chkManualBarcodePrintPreview;

	[AccessedThroughProperty("grdProductData")]
	private GridEX _grdProductData;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("rdoCustomTemplate")]
	private RadioButton _rdoCustomTemplate;

	[AccessedThroughProperty("rdoStandard")]
	private RadioButton _rdoStandard;

	[AccessedThroughProperty("prntdcmntCustomTemplate")]
	private PrintDocument _prntdcmntCustomTemplate;

	[AccessedThroughProperty("PrintPreviewDialogCustomTemp")]
	private PrintPreviewDialog _PrintPreviewDialogCustomTemp;

	[AccessedThroughProperty("rdoCustomManual")]
	private RadioButton _rdoCustomManual;

	[AccessedThroughProperty("rdoStandardManual")]
	private RadioButton _rdoStandardManual;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("grpPriceChange")]
	private GroupBox _grpPriceChange;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnLoadProductsWithPrice")]
	private Button _btnLoadProductsWithPrice;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("chkPriceChange")]
	private CheckBox _chkPriceChange;

	[AccessedThroughProperty("chkNestedBarcode")]
	private CheckBox _chkNestedBarcode;

	private NameValueCollection mobjControlList;

	private frmSelectShopDialogBox objDialogBOx;

	private DataTable dt;

	private DataTable dtTemplates;

	private BarcodeTemplateDesigner mNDBCtemplate;

	private int count;

	private int rowPrinting;

	private string strProductItemIds;

	private List<int> lstQty;

	private BarcodePrinting BP;

	private string MyVersion;

	internal virtual TabControl TabSelectedBarCodeGeneration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSelectedBarCodeGeneration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabSelectedBarCodeGeneration_SelectedIndexChanged;
			if (_TabSelectedBarCodeGeneration != null)
			{
				_TabSelectedBarCodeGeneration.SelectedIndexChanged -= value2;
			}
			_TabSelectedBarCodeGeneration = value;
			if (_TabSelectedBarCodeGeneration != null)
			{
				_TabSelectedBarCodeGeneration.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgSelectedBarCodeGeneration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSelectedBarCodeGeneration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSelectedBarCodeGeneration = value;
		}
	}

	internal virtual CheckBox chkShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDetail_CheckedChanged;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged -= value2;
			}
			_chkShowDetail = value;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged += value2;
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

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxLineItems = value;
		}
	}

	internal virtual GroupBox grpBoxSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSizes = value;
		}
	}

	internal virtual uiListControl lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
		}
	}

	internal virtual GroupBox grpBoxProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxProductCode = value;
		}
	}

	internal virtual uiListControl lstProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstProductCode_SelectedIndexChaned;
			uiListControl.MagnifireEventHandler obj2 = lstProductCode_Magnifire;
			if (_lstProductCode != null)
			{
				_lstProductCode.SelectedIndexChaned -= obj;
				_lstProductCode.Magnifire -= obj2;
			}
			_lstProductCode = value;
			if (_lstProductCode != null)
			{
				_lstProductCode.SelectedIndexChaned += obj;
				_lstProductCode.Magnifire += obj2;
			}
		}
	}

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

	internal virtual GroupBox grpBoxCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxCombinations = value;
		}
	}

	internal virtual uiListControl lstCombinations
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombinations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCombinations = value;
		}
	}

	internal virtual ComboBox cboShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShops = value;
		}
	}

	internal virtual ComboBox cboSortOn
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSortOn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSortOn_SelectedIndexChanged;
			if (_cboSortOn != null)
			{
				_cboSortOn.SelectedIndexChanged -= value2;
			}
			_cboSortOn = value;
			if (_cboSortOn != null)
			{
				_cboSortOn.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblSortOn
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOn = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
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
			_btnFirst = value;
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
			EventHandler value3 = btnProductCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
				_btnCancel.Click -= value3;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
				_btnCancel.Click += value3;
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
			_btnPrevious = value;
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
			_btnNext = value;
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
			_btnLast = value;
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

	internal virtual Button btnGenerateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateBarcode_Click;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click -= value2;
			}
			_btnGenerateBarcode = value;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkBarcodePrintPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBarcodePrintPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBarcodePrintPreview = value;
		}
	}

	internal virtual ComboBox ddlbarcodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlbarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlbarcodes = value;
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode2_GetProduct;
			if (_UiCtrlProductCode2 != null)
			{
				_UiCtrlProductCode2.GetProduct -= obj;
			}
			_UiCtrlProductCode2 = value;
			if (_UiCtrlProductCode2 != null)
			{
				_UiCtrlProductCode2.GetProduct += obj;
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

	internal virtual Button btnProductsMultiProd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductsMultiProd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductsQriteria_Click;
			if (_btnProductsMultiProd != null)
			{
				_btnProductsMultiProd.Click -= value2;
			}
			_btnProductsMultiProd = value;
			if (_btnProductsMultiProd != null)
			{
				_btnProductsMultiProd.Click += value2;
			}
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
			CancelEventHandler value3 = grdAllRecords_DeletingRecords;
			CancelEventHandler value4 = grdAllRecords_AddingRecord;
			ColumnActionEventHandler value5 = grdAllRecords_CellUpdated;
			UpdatingCellEventHandler value6 = grdAllRecords_UpdatingCell;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.DeletingRecords -= value3;
				_grdAllRecords.AddingRecord -= value4;
				_grdAllRecords.CellUpdated -= value5;
				_grdAllRecords.UpdatingCell -= value6;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.DeletingRecords += value3;
				_grdAllRecords.AddingRecord += value4;
				_grdAllRecords.CellUpdated += value5;
				_grdAllRecords.UpdatingCell += value6;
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

	internal virtual CheckBox chkSequence
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSequence;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSequence = value;
		}
	}

	internal virtual Button btnClearGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearGrid_Click;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click -= value2;
			}
			_btnClearGrid = value;
			if (_btnClearGrid != null)
			{
				_btnClearGrid.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkLatestPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLatestPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkLatestPrint = value;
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
			EventHandler value2 = TabPage1_Click;
			if (_TabPage1 != null)
			{
				_TabPage1.Click -= value2;
			}
			_TabPage1 = value;
			if (_TabPage1 != null)
			{
				_TabPage1.Click += value2;
			}
		}
	}

	internal virtual Label lblBarCodeTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarCodeTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBarCodeTemplate1 = value;
		}
	}

	internal virtual ComboBox ddlbarcodes1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlbarcodes1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlbarcodes1 = value;
		}
	}

	internal virtual Button btnManualGenerateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnManualGenerateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateBarcode1_Click;
			if (_btnManualGenerateBarcode != null)
			{
				_btnManualGenerateBarcode.Click -= value2;
			}
			_btnManualGenerateBarcode = value;
			if (_btnManualGenerateBarcode != null)
			{
				_btnManualGenerateBarcode.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkManualBarcodePrintPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkManualBarcodePrintPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkManualBarcodePrintPreview = value;
		}
	}

	internal virtual GridEX grdProductData
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdProductData_RowCountChanged;
			CancelEventHandler value3 = grdProductData_AddingRecord;
			if (_grdProductData != null)
			{
				_grdProductData.RowCountChanged -= value2;
				_grdProductData.AddingRecord -= value3;
			}
			_grdProductData = value;
			if (_grdProductData != null)
			{
				_grdProductData.RowCountChanged += value2;
				_grdProductData.AddingRecord += value3;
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

	internal virtual RadioButton rdoCustomTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCustomTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCustomTemplate_CheckedChanged;
			if (_rdoCustomTemplate != null)
			{
				_rdoCustomTemplate.CheckedChanged -= value2;
			}
			_rdoCustomTemplate = value;
			if (_rdoCustomTemplate != null)
			{
				_rdoCustomTemplate.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoStandard
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoStandard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoStandard = value;
		}
	}

	internal virtual PrintDocument prntdcmntCustomTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _prntdcmntCustomTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PrintPageEventHandler value2 = PrintDocumentCustomTemplate_PrintPage;
			if (_prntdcmntCustomTemplate != null)
			{
				_prntdcmntCustomTemplate.PrintPage -= value2;
			}
			_prntdcmntCustomTemplate = value;
			if (_prntdcmntCustomTemplate != null)
			{
				_prntdcmntCustomTemplate.PrintPage += value2;
			}
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialogCustomTemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialogCustomTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialogCustomTemp = value;
		}
	}

	internal virtual RadioButton rdoCustomManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCustomManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCustomManual_CheckedChanged;
			if (_rdoCustomManual != null)
			{
				_rdoCustomManual.CheckedChanged -= value2;
			}
			_rdoCustomManual = value;
			if (_rdoCustomManual != null)
			{
				_rdoCustomManual.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoStandardManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoStandardManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoStandardManual_CheckedChanged;
			if (_rdoStandardManual != null)
			{
				_rdoStandardManual.CheckedChanged -= value2;
			}
			_rdoStandardManual = value;
			if (_rdoStandardManual != null)
			{
				_rdoStandardManual.CheckedChanged += value2;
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

	internal virtual GroupBox grpPriceChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPriceChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPriceChange = value;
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

	internal virtual Button btnLoadProductsWithPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProductsWithPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProductsWithPrice_Click;
			if (_btnLoadProductsWithPrice != null)
			{
				_btnLoadProductsWithPrice.Click -= value2;
			}
			_btnLoadProductsWithPrice = value;
			if (_btnLoadProductsWithPrice != null)
			{
				_btnLoadProductsWithPrice.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
		}
	}

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual CheckBox chkPriceChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPriceChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPriceChange_CheckedChanged;
			if (_chkPriceChange != null)
			{
				_chkPriceChange.CheckedChanged -= value2;
			}
			_chkPriceChange = value;
			if (_chkPriceChange != null)
			{
				_chkPriceChange.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkNestedBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNestedBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNestedBarcode = value;
		}
	}

	public frmProductBarcodes()
	{
		base.Activated += frmProductBarcodes_Activated;
		base.FormClosing += frmProductBarcodes_FormClosing;
		base.KeyDown += frmProductBarcodes_KeyDown;
		base.Load += frmProductBarcodes_Load;
		base.Resize += frmProductBarcodes_Resize;
		__ENCAddToList(this);
		objDialogBOx = new frmSelectShopDialogBox();
		dt = new DataTable();
		count = 0;
		rowPrinting = 0;
		strProductItemIds = "";
		lstQty = new List<int>();
		BP = new BarcodePrinting();
		MyVersion = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProductBarcodes));
		this.TabSelectedBarCodeGeneration = new System.Windows.Forms.TabControl();
		this.TabPgSelectedBarCodeGeneration = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.grpProdCtrlContainer = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.btnProductCancel = new System.Windows.Forms.Button();
		this.btnProductExecute = new System.Windows.Forms.Button();
		this.chkNestedBarcode = new System.Windows.Forms.CheckBox();
		this.grpPriceChange = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnLoadProductsWithPrice = new System.Windows.Forms.Button();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.chkPriceChange = new System.Windows.Forms.CheckBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.rdoCustomTemplate = new System.Windows.Forms.RadioButton();
		this.rdoStandard = new System.Windows.Forms.RadioButton();
		this.chkSequence = new System.Windows.Forms.CheckBox();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnClearGrid = new System.Windows.Forms.Button();
		this.btnProductsMultiProd = new System.Windows.Forms.Button();
		this.UiCtrlProductCode2 = new Candela.uiCtrlProductCode();
		this.cboSortOn = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblSortOn = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.ddlbarcodes = new System.Windows.Forms.ComboBox();
		this.chkBarcodePrintPreview = new System.Windows.Forms.CheckBox();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkShowDetail = new System.Windows.Forms.CheckBox();
		this.cboShops = new System.Windows.Forms.ComboBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.grpBoxCombinations = new System.Windows.Forms.GroupBox();
		this.lstCombinations = new Candela.uiListControl();
		this.grpBoxSizes = new System.Windows.Forms.GroupBox();
		this.lstSizes = new Candela.uiListControl();
		this.grpBoxProductCode = new System.Windows.Forms.GroupBox();
		this.lstProductCode = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpBoxLineItems = new System.Windows.Forms.GroupBox();
		this.lstLineItems = new Candela.uiListControl();
		this.chkLatestPrint = new System.Windows.Forms.CheckBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.rdoCustomManual = new System.Windows.Forms.RadioButton();
		this.rdoStandardManual = new System.Windows.Forms.RadioButton();
		this.grdProductData = new Janus.Windows.GridEX.GridEX();
		this.btnManualGenerateBarcode = new System.Windows.Forms.Button();
		this.chkManualBarcodePrintPreview = new System.Windows.Forms.CheckBox();
		this.lblBarCodeTemplate1 = new System.Windows.Forms.Label();
		this.ddlbarcodes1 = new System.Windows.Forms.ComboBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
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
		this.prntdcmntCustomTemplate = new System.Drawing.Printing.PrintDocument();
		this.PrintPreviewDialogCustomTemp = new System.Windows.Forms.PrintPreviewDialog();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabSelectedBarCodeGeneration.SuspendLayout();
		this.TabPgSelectedBarCodeGeneration.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.grpProdCtrlContainer.SuspendLayout();
		this.grpPriceChange.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpBoxCombinations.SuspendLayout();
		this.grpBoxSizes.SuspendLayout();
		this.grpBoxProductCode.SuspendLayout();
		this.grpBoxLineItems.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductData).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSelectedBarCodeGeneration.Controls.Add(this.TabPgSelectedBarCodeGeneration);
		this.TabSelectedBarCodeGeneration.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabSelectedBarCodeGeneration = this.TabSelectedBarCodeGeneration;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSelectedBarCodeGeneration.Location = location;
		System.Windows.Forms.TabControl tabSelectedBarCodeGeneration2 = this.TabSelectedBarCodeGeneration;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSelectedBarCodeGeneration2.Margin = margin;
		this.TabSelectedBarCodeGeneration.Name = "TabSelectedBarCodeGeneration";
		System.Windows.Forms.TabControl tabSelectedBarCodeGeneration3 = this.TabSelectedBarCodeGeneration;
		location = new System.Drawing.Point(0, 0);
		tabSelectedBarCodeGeneration3.Padding = location;
		this.TabSelectedBarCodeGeneration.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSelectedBarCodeGeneration4 = this.TabSelectedBarCodeGeneration;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabSelectedBarCodeGeneration4.Size = size;
		this.TabSelectedBarCodeGeneration.TabIndex = 3;
		this.TabPgSelectedBarCodeGeneration.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSelectedBarCodeGeneration = this.TabPgSelectedBarCodeGeneration;
		location = new System.Drawing.Point(4, 22);
		tabPgSelectedBarCodeGeneration.Location = location;
		System.Windows.Forms.TabPage tabPgSelectedBarCodeGeneration2 = this.TabPgSelectedBarCodeGeneration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSelectedBarCodeGeneration2.Margin = margin;
		this.TabPgSelectedBarCodeGeneration.Name = "TabPgSelectedBarCodeGeneration";
		System.Windows.Forms.TabPage tabPgSelectedBarCodeGeneration3 = this.TabPgSelectedBarCodeGeneration;
		size = new System.Drawing.Size(1020, 530);
		tabPgSelectedBarCodeGeneration3.Size = size;
		this.TabPgSelectedBarCodeGeneration.TabIndex = 0;
		this.TabPgSelectedBarCodeGeneration.Text = "Selected Barcode Generation";
		this.TabPgSelectedBarCodeGeneration.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(996, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpBoxSearchCriteria.Controls.Add(this.grpProdCtrlContainer);
		this.grpBoxSearchCriteria.Controls.Add(this.chkNestedBarcode);
		this.grpBoxSearchCriteria.Controls.Add(this.grpPriceChange);
		this.grpBoxSearchCriteria.Controls.Add(this.chkPriceChange);
		this.grpBoxSearchCriteria.Controls.Add(this.btnHelp);
		this.grpBoxSearchCriteria.Controls.Add(this.btnLoadProducts);
		this.grpBoxSearchCriteria.Controls.Add(this.rdoCustomTemplate);
		this.grpBoxSearchCriteria.Controls.Add(this.rdoStandard);
		this.grpBoxSearchCriteria.Controls.Add(this.chkSequence);
		this.grpBoxSearchCriteria.Controls.Add(this.chkHold);
		this.grpBoxSearchCriteria.Controls.Add(this.grdAllRecords);
		this.grpBoxSearchCriteria.Controls.Add(this.btnClearGrid);
		this.grpBoxSearchCriteria.Controls.Add(this.btnProductsMultiProd);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlProductCode2);
		this.grpBoxSearchCriteria.Controls.Add(this.cboSortOn);
		this.grpBoxSearchCriteria.Controls.Add(this.Label1);
		this.grpBoxSearchCriteria.Controls.Add(this.lblSortOn);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlProductCode1);
		this.grpBoxSearchCriteria.Controls.Add(this.lblProductCode);
		this.grpBoxSearchCriteria.Controls.Add(this.ddlbarcodes);
		this.grpBoxSearchCriteria.Controls.Add(this.chkBarcodePrintPreview);
		this.grpBoxSearchCriteria.Controls.Add(this.btnGenerateBarcode);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxSearchCriteria.Controls.Add(this.chkShowDetail);
		this.grpBoxSearchCriteria.Controls.Add(this.cboShops);
		this.grpBoxSearchCriteria.Controls.Add(this.lblShop);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxCombinations);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxSizes);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxProductCode);
		this.grpBoxSearchCriteria.Controls.Add(this.btnGenerateReport);
		this.grpBoxSearchCriteria.Controls.Add(this.grpBoxLineItems);
		this.grpBoxSearchCriteria.Controls.Add(this.chkLatestPrint);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 7);
		groupBox3.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(984, 508);
		groupBox4.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.grpProdCtrlContainer.Controls.Add(this.ctrlProductSelection);
		this.grpProdCtrlContainer.Controls.Add(this.btnProductCancel);
		this.grpProdCtrlContainer.Controls.Add(this.btnProductExecute);
		System.Windows.Forms.GroupBox groupBox5 = this.grpProdCtrlContainer;
		location = new System.Drawing.Point(73, 196);
		groupBox5.Location = location;
		this.grpProdCtrlContainer.Name = "grpProdCtrlContainer";
		System.Windows.Forms.GroupBox groupBox6 = this.grpProdCtrlContainer;
		size = new System.Drawing.Size(799, 302);
		groupBox6.Size = size;
		this.grpProdCtrlContainer.TabIndex = 43;
		this.grpProdCtrlContainer.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(9, 49);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(786, 285);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 38;
		this.ctrlProductSelection.Visible = false;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button = this.btnProductCancel;
		location = new System.Drawing.Point(578, 22);
		button.Location = location;
		this.btnProductCancel.Name = "btnProductCancel";
		System.Windows.Forms.Button button2 = this.btnProductCancel;
		size = new System.Drawing.Size(85, 22);
		button2.Size = size;
		this.btnProductCancel.TabIndex = 40;
		this.btnProductCancel.Tag = "";
		this.btnProductCancel.Text = "Cancel";
		this.btnProductCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnProductExecute;
		location = new System.Drawing.Point(669, 22);
		button3.Location = location;
		this.btnProductExecute.Name = "btnProductExecute";
		System.Windows.Forms.Button button4 = this.btnProductExecute;
		size = new System.Drawing.Size(85, 22);
		button4.Size = size;
		this.btnProductExecute.TabIndex = 39;
		this.btnProductExecute.Tag = "";
		this.btnProductExecute.Text = "Execute";
		this.btnProductExecute.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkNestedBarcode;
		location = new System.Drawing.Point(708, 21);
		checkBox.Location = location;
		this.chkNestedBarcode.Name = "chkNestedBarcode";
		System.Windows.Forms.CheckBox checkBox2 = this.chkNestedBarcode;
		size = new System.Drawing.Size(108, 20);
		checkBox2.Size = size;
		this.chkNestedBarcode.TabIndex = 58;
		this.chkNestedBarcode.Text = "Nested Barcode";
		this.chkNestedBarcode.UseVisualStyleBackColor = true;
		this.grpPriceChange.Controls.Add(this.Label2);
		this.grpPriceChange.Controls.Add(this.btnLoadProductsWithPrice);
		this.grpPriceChange.Controls.Add(this.dtpToDate);
		this.grpPriceChange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.grpPriceChange;
		location = new System.Drawing.Point(293, 8);
		groupBox7.Location = location;
		this.grpPriceChange.Name = "grpPriceChange";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPriceChange;
		size = new System.Drawing.Size(398, 39);
		groupBox8.Size = size;
		this.grpPriceChange.TabIndex = 57;
		this.grpPriceChange.TabStop = false;
		this.grpPriceChange.Text = "Date Range";
		this.grpPriceChange.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(142, 18);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(10, 13);
		label2.Size = size;
		this.Label2.TabIndex = 56;
		this.Label2.Text = "-";
		System.Windows.Forms.Button button5 = this.btnLoadProductsWithPrice;
		location = new System.Drawing.Point(298, 13);
		button5.Location = location;
		this.btnLoadProductsWithPrice.Name = "btnLoadProductsWithPrice";
		System.Windows.Forms.Button button6 = this.btnLoadProductsWithPrice;
		size = new System.Drawing.Size(92, 21);
		button6.Size = size;
		this.btnLoadProductsWithPrice.TabIndex = 56;
		this.btnLoadProductsWithPrice.Text = "Load Products";
		this.btnLoadProductsWithPrice.UseVisualStyleBackColor = true;
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(155, 14);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(127, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 4;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(10, 14);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(128, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 3;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPriceChange;
		location = new System.Drawing.Point(833, 19);
		checkBox3.Location = location;
		this.chkPriceChange.Name = "chkPriceChange";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPriceChange;
		size = new System.Drawing.Size(92, 20);
		checkBox4.Size = size;
		this.chkPriceChange.TabIndex = 56;
		this.chkPriceChange.Text = "Price Change";
		this.chkPriceChange.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button7 = this.btnHelp;
		location = new System.Drawing.Point(824, 280);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button8.Size = size;
		this.btnHelp.TabIndex = 50;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLoadProducts;
		location = new System.Drawing.Point(724, 278);
		button9.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button10 = this.btnLoadProducts;
		size = new System.Drawing.Size(92, 23);
		button10.Size = size;
		this.btnLoadProducts.TabIndex = 49;
		this.btnLoadProducts.Text = "Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		this.rdoCustomTemplate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoCustomTemplate;
		location = new System.Drawing.Point(814, 159);
		radioButton.Location = location;
		this.rdoCustomTemplate.Name = "rdoCustomTemplate";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoCustomTemplate;
		size = new System.Drawing.Size(112, 17);
		radioButton2.Size = size;
		this.rdoCustomTemplate.TabIndex = 48;
		this.rdoCustomTemplate.Text = "Custom Templates";
		this.rdoCustomTemplate.UseVisualStyleBackColor = true;
		this.rdoStandard.AutoSize = true;
		this.rdoStandard.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoStandard;
		location = new System.Drawing.Point(708, 159);
		radioButton3.Location = location;
		this.rdoStandard.Name = "rdoStandard";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoStandard;
		size = new System.Drawing.Size(68, 17);
		radioButton4.Size = size;
		this.rdoStandard.TabIndex = 47;
		this.rdoStandard.TabStop = true;
		this.rdoStandard.Text = "Standard";
		this.rdoStandard.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkSequence;
		location = new System.Drawing.Point(585, 282);
		checkBox5.Location = location;
		this.chkSequence.Name = "chkSequence";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSequence;
		size = new System.Drawing.Size(110, 17);
		checkBox6.Size = size;
		this.chkSequence.TabIndex = 45;
		this.chkSequence.Text = "Print in Sequence ";
		this.chkSequence.UseVisualStyleBackColor = true;
		this.chkHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHold;
		location = new System.Drawing.Point(250, 281);
		checkBox7.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox8.Size = size;
		this.chkHold.TabIndex = 44;
		this.chkHold.TabStop = false;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 306);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(970, 196);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 42;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button11 = this.btnClearGrid;
		location = new System.Drawing.Point(886, 278);
		button11.Location = location;
		this.btnClearGrid.Name = "btnClearGrid";
		System.Windows.Forms.Button button12 = this.btnClearGrid;
		size = new System.Drawing.Size(90, 22);
		button12.Size = size;
		this.btnClearGrid.TabIndex = 39;
		this.btnClearGrid.Tag = "";
		this.btnClearGrid.Text = "Clear Grid";
		this.btnClearGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnProductsMultiProd;
		location = new System.Drawing.Point(303, 278);
		button13.Location = location;
		this.btnProductsMultiProd.Name = "btnProductsMultiProd";
		System.Windows.Forms.Button button14 = this.btnProductsMultiProd;
		size = new System.Drawing.Size(90, 22);
		button14.Size = size;
		this.btnProductsMultiProd.TabIndex = 39;
		this.btnProductsMultiProd.Tag = "";
		this.btnProductsMultiProd.Text = "Select Products";
		this.btnProductsMultiProd.UseVisualStyleBackColor = true;
		this.UiCtrlProductCode2.AllowHold = false;
		this.UiCtrlProductCode2.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode2.ApplyLineItemFilter = false;
		this.UiCtrlProductCode2.BarcodeType = "";
		this.UiCtrlProductCode2.batchNo = "";
		this.UiCtrlProductCode2.ClearAfterSelection = true;
		this.UiCtrlProductCode2.CombinitionCode = "";
		this.UiCtrlProductCode2.CombinitionID = 0;
		this.UiCtrlProductCode2.CombinitionName = "";
		this.UiCtrlProductCode2.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode2.ConFactor = 1.0;
		this.UiCtrlProductCode2.CostPrice = 0.0;
		this.UiCtrlProductCode2.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode2.EditMask = "";
		this.UiCtrlProductCode2.EnableMissedSale = false;
		this.UiCtrlProductCode2.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode2.FilterByLineItemCombo = null;
		this.UiCtrlProductCode2.HSCode = "";
		this.UiCtrlProductCode2.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode2.IsNestedBarcode = false;
		this.UiCtrlProductCode2.IsNewRecord = false;
		this.UiCtrlProductCode2.IsOneLoadLineItem = false;
		this.UiCtrlProductCode2.IsWeightedBarcode = false;
		this.UiCtrlProductCode2.KeepFocus = true;
		this.UiCtrlProductCode2.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.LastSelectedLineItem = null;
		this.UiCtrlProductCode2.LineItemID = 0;
		this.UiCtrlProductCode2.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode2;
		location = new System.Drawing.Point(103, 11);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode2.Name = "UiCtrlProductCode2";
		this.UiCtrlProductCode2.NestedBarcodeID = 0L;
		this.UiCtrlProductCode2.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode2.NewMode = false;
		this.UiCtrlProductCode2.NotForDiscount = false;
		this.UiCtrlProductCode2.Price = 0.0;
		this.UiCtrlProductCode2.ProdControl = null;
		this.UiCtrlProductCode2.ProductCode = "";
		this.UiCtrlProductCode2.ProductCombinitionID = 0;
		this.UiCtrlProductCode2.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.ProductID = 0;
		this.UiCtrlProductCode2.ProductItemID = 0;
		this.UiCtrlProductCode2.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Remarks = "";
		this.UiCtrlProductCode2.RFIDProduct = false;
		this.UiCtrlProductCode2.RFIDScanned = true;
		this.UiCtrlProductCode2.RFIDWhere = false;
		this.UiCtrlProductCode2.RRP = 0.0;
		this.UiCtrlProductCode2.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode2.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode2;
		size = new System.Drawing.Size(178, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode2.SizeCode = "";
		this.UiCtrlProductCode2.SizeID = 0;
		this.UiCtrlProductCode2.SizeName = "";
		this.UiCtrlProductCode2.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode2.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode2.Stock = 0.0;
		this.UiCtrlProductCode2.SupplierID = "";
		this.UiCtrlProductCode2.TabIndex = 41;
		this.UiCtrlProductCode2.Tag = "";
		this.UiCtrlProductCode2.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode2.Unit = "";
		this.UiCtrlProductCode2.UsingForSessions = false;
		this.UiCtrlProductCode2.VAT = 0.0;
		this.UiCtrlProductCode2.VatType = "";
		this.UiCtrlProductCode2.VatValue = 0.0;
		this.UiCtrlProductCode2.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cboSortOn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSortOn.FormattingEnabled = true;
		this.cboSortOn.Items.AddRange(new object[3] { "---Select---", "Size", "Combinations" });
		System.Windows.Forms.ComboBox comboBox = this.cboSortOn;
		location = new System.Drawing.Point(460, 280);
		comboBox.Location = location;
		this.cboSortOn.Name = "cboSortOn";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSortOn;
		size = new System.Drawing.Size(99, 21);
		comboBox2.Size = size;
		this.cboSortOn.TabIndex = 34;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(13, 15);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(77, 15);
		label4.Size = size;
		this.Label1.TabIndex = 40;
		this.Label1.Text = "Select Product";
		System.Windows.Forms.Label label5 = this.lblSortOn;
		location = new System.Drawing.Point(414, 282);
		label5.Location = location;
		this.lblSortOn.Name = "lblSortOn";
		System.Windows.Forms.Label label6 = this.lblSortOn;
		size = new System.Drawing.Size(43, 15);
		label6.Size = size;
		this.lblSortOn.TabIndex = 33;
		this.lblSortOn.Text = "Sort On";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode4 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(82, 279);
		uiCtrlProductCode4.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode5 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(163, 20);
		uiCtrlProductCode5.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 32;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label7 = this.lblProductCode;
		location = new System.Drawing.Point(6, 282);
		label7.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label8 = this.lblProductCode;
		size = new System.Drawing.Size(84, 15);
		label8.Size = size;
		this.lblProductCode.TabIndex = 31;
		this.lblProductCode.Text = "Scan Product";
		this.ddlbarcodes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlbarcodes.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlbarcodes;
		location = new System.Drawing.Point(708, 181);
		comboBox3.Location = location;
		this.ddlbarcodes.Name = "ddlbarcodes";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlbarcodes;
		size = new System.Drawing.Size(218, 21);
		comboBox4.Size = size;
		this.ddlbarcodes.TabIndex = 38;
		System.Windows.Forms.CheckBox checkBox9 = this.chkBarcodePrintPreview;
		location = new System.Drawing.Point(857, 207);
		checkBox9.Location = location;
		this.chkBarcodePrintPreview.Name = "chkBarcodePrintPreview";
		System.Windows.Forms.CheckBox checkBox10 = this.chkBarcodePrintPreview;
		size = new System.Drawing.Size(92, 17);
		checkBox10.Size = size;
		this.chkBarcodePrintPreview.TabIndex = 37;
		this.chkBarcodePrintPreview.Text = "Print Preview";
		this.chkBarcodePrintPreview.UseVisualStyleBackColor = true;
		this.btnGenerateBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.btnGenerateBarcode;
		location = new System.Drawing.Point(708, 208);
		button15.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button16 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(143, 23);
		button16.Size = size;
		this.btnGenerateBarcode.TabIndex = 31;
		this.btnGenerateBarcode.Text = "Generate Barcode >>>";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 249);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(970, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.chkShowDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkShowDetail;
		location = new System.Drawing.Point(833, 45);
		checkBox11.Location = location;
		this.chkShowDetail.Name = "chkShowDetail";
		System.Windows.Forms.CheckBox checkBox12 = this.chkShowDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox12.Size = size;
		this.chkShowDetail.TabIndex = 30;
		this.chkShowDetail.Text = "Product Detail";
		this.chkShowDetail.UseVisualStyleBackColor = true;
		this.cboShops.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShops.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboShops;
		location = new System.Drawing.Point(708, 65);
		comboBox5.Location = location;
		this.cboShops.Name = "cboShops";
		System.Windows.Forms.ComboBox comboBox6 = this.cboShops;
		size = new System.Drawing.Size(218, 21);
		comboBox6.Size = size;
		this.cboShops.TabIndex = 13;
		System.Windows.Forms.Label label9 = this.lblShop;
		location = new System.Drawing.Point(705, 45);
		label9.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label10 = this.lblShop;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblShop.TabIndex = 12;
		this.lblShop.Text = "Shop";
		this.grpBoxCombinations.Controls.Add(this.lstCombinations);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxCombinations;
		location = new System.Drawing.Point(505, 49);
		groupBox9.Location = location;
		this.grpBoxCombinations.Name = "grpBoxCombinations";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxCombinations;
		size = new System.Drawing.Size(186, 196);
		groupBox10.Size = size;
		this.grpBoxCombinations.TabIndex = 11;
		this.grpBoxCombinations.TabStop = false;
		this.grpBoxCombinations.Text = "Combinations";
		this.lstCombinations.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinations.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinations.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinations.disableWhenChecked = false;
		this.lstCombinations.FBREnabled = false;
		this.lstCombinations.HeadingLabelName = null;
		this.lstCombinations.HeadingText = null;
		Candela.uiListControl obj3 = this.lstCombinations;
		location = new System.Drawing.Point(7, 20);
		obj3.Location = location;
		this.lstCombinations.Name = "lstCombinations";
		this.lstCombinations.OnlyActiveShops = false;
		this.lstCombinations.OnlyReplicatedShops = false;
		this.lstCombinations.ShopOwnerID = null;
		this.lstCombinations.ShowAddNewButton = false;
		this.lstCombinations.ShowFilterButton = true;
		this.lstCombinations.ShowInverse = true;
		this.lstCombinations.ShowMagnifierButton = false;
		this.lstCombinations.ShowNoCheck = false;
		this.lstCombinations.ShowResetAllButton = false;
		this.lstCombinations.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstCombinations;
		size = new System.Drawing.Size(173, 170);
		obj4.Size = size;
		this.lstCombinations.TabIndex = 0;
		this.lstCombinations.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpBoxSizes.Controls.Add(this.lstSizes);
		System.Windows.Forms.GroupBox groupBox11 = this.grpBoxSizes;
		location = new System.Drawing.Point(341, 48);
		groupBox11.Location = location;
		this.grpBoxSizes.Name = "grpBoxSizes";
		System.Windows.Forms.GroupBox groupBox12 = this.grpBoxSizes;
		size = new System.Drawing.Size(158, 196);
		groupBox12.Size = size;
		this.grpBoxSizes.TabIndex = 10;
		this.grpBoxSizes.TabStop = false;
		this.grpBoxSizes.Text = "Sizes";
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.FBREnabled = false;
		this.lstSizes.HeadingLabelName = null;
		this.lstSizes.HeadingText = null;
		Candela.uiListControl obj5 = this.lstSizes;
		location = new System.Drawing.Point(7, 20);
		obj5.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.OnlyActiveShops = false;
		this.lstSizes.OnlyReplicatedShops = false;
		this.lstSizes.ShopOwnerID = null;
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowFilterButton = true;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSizes;
		size = new System.Drawing.Size(144, 170);
		obj6.Size = size;
		this.lstSizes.TabIndex = 0;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpBoxProductCode.Controls.Add(this.lstProductCode);
		System.Windows.Forms.GroupBox groupBox13 = this.grpBoxProductCode;
		location = new System.Drawing.Point(172, 48);
		groupBox13.Location = location;
		this.grpBoxProductCode.Name = "grpBoxProductCode";
		System.Windows.Forms.GroupBox groupBox14 = this.grpBoxProductCode;
		size = new System.Drawing.Size(164, 196);
		groupBox14.Size = size;
		this.grpBoxProductCode.TabIndex = 9;
		this.grpBoxProductCode.TabStop = false;
		this.grpBoxProductCode.Text = "Product Codes";
		this.lstProductCode.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProductCode.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProductCode.BackColor = System.Drawing.Color.Transparent;
		this.lstProductCode.disableWhenChecked = false;
		this.lstProductCode.FBREnabled = false;
		this.lstProductCode.HeadingLabelName = null;
		this.lstProductCode.HeadingText = null;
		Candela.uiListControl obj7 = this.lstProductCode;
		location = new System.Drawing.Point(7, 20);
		obj7.Location = location;
		this.lstProductCode.Name = "lstProductCode";
		this.lstProductCode.OnlyActiveShops = false;
		this.lstProductCode.OnlyReplicatedShops = false;
		this.lstProductCode.ShopOwnerID = null;
		this.lstProductCode.ShowAddNewButton = false;
		this.lstProductCode.ShowFilterButton = true;
		this.lstProductCode.ShowInverse = true;
		this.lstProductCode.ShowMagnifierButton = true;
		this.lstProductCode.ShowNoCheck = false;
		this.lstProductCode.ShowResetAllButton = false;
		this.lstProductCode.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstProductCode;
		size = new System.Drawing.Size(149, 170);
		obj8.Size = size;
		this.lstProductCode.TabIndex = 0;
		this.lstProductCode.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.btnGenerateReport;
		location = new System.Drawing.Point(708, 92);
		button17.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button18 = this.btnGenerateReport;
		size = new System.Drawing.Size(136, 23);
		button18.Size = size;
		this.btnGenerateReport.TabIndex = 8;
		this.btnGenerateReport.Text = "Generate Report >>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpBoxLineItems.Controls.Add(this.lstLineItems);
		System.Windows.Forms.GroupBox groupBox15 = this.grpBoxLineItems;
		location = new System.Drawing.Point(9, 47);
		groupBox15.Location = location;
		this.grpBoxLineItems.Name = "grpBoxLineItems";
		System.Windows.Forms.GroupBox groupBox16 = this.grpBoxLineItems;
		size = new System.Drawing.Size(156, 196);
		groupBox16.Size = size;
		this.grpBoxLineItems.TabIndex = 6;
		this.grpBoxLineItems.TabStop = false;
		this.grpBoxLineItems.Text = "Line Items";
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.FBREnabled = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = null;
		Candela.uiListControl obj9 = this.lstLineItems;
		location = new System.Drawing.Point(7, 20);
		obj9.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.OnlyActiveShops = false;
		this.lstLineItems.OnlyReplicatedShops = false;
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstLineItems;
		size = new System.Drawing.Size(143, 170);
		obj10.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.chkLatestPrint.Checked = true;
		this.chkLatestPrint.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkLatestPrint;
		location = new System.Drawing.Point(708, 136);
		checkBox13.Location = location;
		this.chkLatestPrint.Name = "chkLatestPrint";
		System.Windows.Forms.CheckBox checkBox14 = this.chkLatestPrint;
		size = new System.Drawing.Size(193, 17);
		checkBox14.Size = size;
		this.chkLatestPrint.TabIndex = 46;
		this.chkLatestPrint.Text = "Print using latest pattern";
		this.chkLatestPrint.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.rdoCustomManual);
		this.TabPage1.Controls.Add(this.rdoStandardManual);
		this.TabPage1.Controls.Add(this.grdProductData);
		this.TabPage1.Controls.Add(this.btnManualGenerateBarcode);
		this.TabPage1.Controls.Add(this.chkManualBarcodePrintPreview);
		this.TabPage1.Controls.Add(this.lblBarCodeTemplate1);
		this.TabPage1.Controls.Add(this.ddlbarcodes1);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 530);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Manual Barcode Generation";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.rdoCustomManual.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoCustomManual;
		location = new System.Drawing.Point(892, 11);
		radioButton5.Location = location;
		this.rdoCustomManual.Name = "rdoCustomManual";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoCustomManual;
		size = new System.Drawing.Size(112, 17);
		radioButton6.Size = size;
		this.rdoCustomManual.TabIndex = 53;
		this.rdoCustomManual.Text = "Custom Templates";
		this.rdoCustomManual.UseVisualStyleBackColor = true;
		this.rdoStandardManual.AutoSize = true;
		this.rdoStandardManual.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoStandardManual;
		location = new System.Drawing.Point(786, 11);
		radioButton7.Location = location;
		this.rdoStandardManual.Name = "rdoStandardManual";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoStandardManual;
		size = new System.Drawing.Size(68, 17);
		radioButton8.Size = size;
		this.rdoStandardManual.TabIndex = 52;
		this.rdoStandardManual.TabStop = true;
		this.rdoStandardManual.Text = "Standard";
		this.rdoStandardManual.UseVisualStyleBackColor = true;
		this.grdProductData.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdProductData.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdProductData.DesignTimeLayout = gridEXLayout;
		this.grdProductData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductData.GroupByBoxVisible = false;
		this.grdProductData.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdProductData;
		location = new System.Drawing.Point(12, 79);
		gridEX3.Location = location;
		this.grdProductData.Name = "grdProductData";
		this.grdProductData.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdProductData;
		size = new System.Drawing.Size(996, 416);
		gridEX4.Size = size;
		this.grdProductData.TabIndex = 50;
		this.grdProductData.Tag = "NotSearchScreen";
		this.grdProductData.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.btnManualGenerateBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btnManualGenerateBarcode;
		location = new System.Drawing.Point(865, 501);
		button19.Location = location;
		this.btnManualGenerateBarcode.Name = "btnManualGenerateBarcode";
		System.Windows.Forms.Button button20 = this.btnManualGenerateBarcode;
		size = new System.Drawing.Size(143, 23);
		button20.Size = size;
		this.btnManualGenerateBarcode.TabIndex = 49;
		this.btnManualGenerateBarcode.Text = "Generate Barcode >>>";
		this.btnManualGenerateBarcode.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkManualBarcodePrintPreview;
		location = new System.Drawing.Point(788, 57);
		checkBox15.Location = location;
		this.chkManualBarcodePrintPreview.Name = "chkManualBarcodePrintPreview";
		System.Windows.Forms.CheckBox checkBox16 = this.chkManualBarcodePrintPreview;
		size = new System.Drawing.Size(117, 20);
		checkBox16.Size = size;
		this.chkManualBarcodePrintPreview.TabIndex = 48;
		this.chkManualBarcodePrintPreview.Text = "Print Preview";
		this.chkManualBarcodePrintPreview.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label11 = this.lblBarCodeTemplate1;
		location = new System.Drawing.Point(653, 52);
		label11.Location = location;
		this.lblBarCodeTemplate1.Name = "lblBarCodeTemplate1";
		System.Windows.Forms.Label label12 = this.lblBarCodeTemplate1;
		size = new System.Drawing.Size(127, 17);
		label12.Size = size;
		this.lblBarCodeTemplate1.TabIndex = 47;
		this.lblBarCodeTemplate1.Text = "Barcode Templates";
		this.ddlbarcodes1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlbarcodes1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ddlbarcodes1;
		location = new System.Drawing.Point(786, 34);
		comboBox7.Location = location;
		this.ddlbarcodes1.Name = "ddlbarcodes1";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlbarcodes1;
		size = new System.Drawing.Size(218, 21);
		comboBox8.Size = size;
		this.ddlbarcodes1.TabIndex = 45;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(12, 44);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdProductData;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(547, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 51;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button21 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button21.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button22 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button23.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button24 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button25.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button26 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button27.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button28 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button29.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button30 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button33 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button33.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button34 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button35.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button36 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button37.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button38 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button39.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button40 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp.AutoScrollMargin = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp2 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialogCustomTemp2.AutoScrollMinSize = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialogCustomTemp3 = this.PrintPreviewDialogCustomTemp;
		size = new System.Drawing.Size(400, 300);
		printPreviewDialogCustomTemp3.ClientSize = size;
		this.PrintPreviewDialogCustomTemp.Enabled = true;
		this.PrintPreviewDialogCustomTemp.Icon = (System.Drawing.Icon)resources.GetObject("PrintPreviewDialogCustomTemp.Icon");
		this.PrintPreviewDialogCustomTemp.Name = "PrintPreviewDialogCustomTemp";
		this.PrintPreviewDialogCustomTemp.Visible = false;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSelectedBarCodeGeneration);
		this.KeyPreview = true;
		this.Name = "frmProductBarcodes";
		this.Text = "Product Barcodes";
		this.TabSelectedBarCodeGeneration.ResumeLayout(false);
		this.TabPgSelectedBarCodeGeneration.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxSearchCriteria.PerformLayout();
		this.grpProdCtrlContainer.ResumeLayout(false);
		this.grpPriceChange.ResumeLayout(false);
		this.grpPriceChange.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpBoxCombinations.ResumeLayout(false);
		this.grpBoxSizes.ResumeLayout(false);
		this.grpBoxProductCode.ResumeLayout(false);
		this.grpBoxLineItems.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductData).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[5].FormatString = "###,###,##0";
		grdAllRecords.RootTable.Columns[5].TotalFormatString = "###,###,##0";
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[1].FormatString = "";
		grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[2].FormatString = "";
		grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[3].FormatString = "";
		grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[4].FormatString = "";
		grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[5].EditType = EditType.TextBox;
		grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
		grdAllRecords.RootTable.Columns[6].Visible = true;
		grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[6].Caption = "Product Price";
		grdAllRecords.RootTable.Columns[7].FormatString = "";
		grdAllRecords.RootTable.Columns[7].Visible = false;
		grdAllRecords.RootTable.Columns[8].FormatString = "";
		grdAllRecords.RootTable.Columns[8].Visible = false;
		grdAllRecords.RootTable.Columns[9].FormatString = "";
		grdAllRecords.RootTable.Columns[9].Visible = false;
		grdAllRecords.RootTable.Columns[10].FormatString = "";
		grdAllRecords.RootTable.Columns[10].Visible = false;
		grdAllRecords.RootTable.Columns[11].FormatString = "";
		grdAllRecords.RootTable.Columns[11].Visible = false;
		grdAllRecords.RootTable.Columns[12].FormatString = "";
		grdAllRecords.RootTable.Columns[12].Visible = false;
		grdAllRecords.RootTable.Columns[13].FormatString = "";
		grdAllRecords.RootTable.Columns[13].Visible = false;
		grdAllRecords.RootTable.Columns[17].FormatString = "";
		grdAllRecords.RootTable.Columns[17].Visible = false;
		grdAllRecords.RootTable.Columns[14].Selectable = true;
		grdAllRecords.RootTable.Columns[14].EditType = EditType.CalendarCombo;
		grdAllRecords.RootTable.Columns[15].Selectable = true;
		grdAllRecords.RootTable.Columns[15].EditType = EditType.CalendarCombo;
		grdAllRecords.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdAllRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.RootTable.Columns[16].Caption, "Delete", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[16].ButtonText = "Delete";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(grdAllRecords.DataSource, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
					grdAllRecords.RootTable.Columns[16].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[16].Selectable = true;
				grdAllRecords.RootTable.Columns[16].ButtonStyle = ButtonStyle.ButtonCell;
				grdAllRecords.RootTable.Columns[16].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdAllRecords.RootTable.Columns[16].Width = 75;
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[19].Position = grdAllRecords.RootTable.Columns[16].Position - 1;
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[20].Visible = false;
			}
			else
			{
				GridEXColumn gridEXColumn = new GridEXColumn();
				gridEXColumn.Caption = "Delete";
				gridEXColumn.Selectable = true;
				gridEXColumn.ButtonStyle = ButtonStyle.ButtonCell;
				gridEXColumn.ButtonDisplayMode = CellButtonDisplayMode.Always;
				gridEXColumn.ButtonText = "Delete";
				gridEXColumn.Width = 75;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].Caption, "Delete", TextCompare: false) != 0)
				{
					grdAllRecords.RootTable.Columns.Add(gridEXColumn);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(grdAllRecords.DataSource, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
						gridEXColumn.Caption = filterDataFromDataTable2[0][global::Utility.Utility.gstrSystemLanguage].ToString();
						gridEXColumn.ButtonText = filterDataFromDataTable2[0][global::Utility.Utility.gstrSystemLanguage].ToString();
					}
				}
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].Visible = false;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")) | chkNestedBarcode.Checked)
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
			}
			grdAllRecords.RootTable.Columns[18].Caption = "Purchase Type";
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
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
		DataTable dataTable = new DataTable();
		try
		{
			DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable2.Rows.RemoveAt(0);
			lstLineItems.ListItem.DisplayMember = "Line Item Name";
			lstLineItems.ListItem.ValueMember = "Line Item ID";
			lstLineItems.ListItem.DataSource = dataTable2;
			cboSortOn.SelectedIndexChanged -= cboSortOn_SelectedIndexChanged;
			cboSortOn.SelectedIndex = 0;
			cboSortOn.SelectedIndexChanged += cboSortOn_SelectedIndexChanged;
			lstLineItems.ListItem.SelectedIndex = -1;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [closing date] is null ");
				cboShops.DisplayMember = "Shop Name";
				cboShops.ValueMember = "Shop ID";
				cboShops.DataSource = filterDataFromDataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] in (" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ", 0) and [Closing date] is null");
				cboShops.DisplayMember = "Shop Name";
				cboShops.ValueMember = "Shop ID";
				cboShops.DataSource = filterDataFromDataTable2;
				if (ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
				{
					cboShops.SelectedValue = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
			}
			string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode where barcode_name not in('Product code with supplier','40/Sheet with GRN Number') order by  is_active desc";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsStandardTemplate").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				rdoStandard.Checked = true;
				rdoStandardManual.Checked = true;
			}
			else
			{
				rdoCustomTemplate.Checked = true;
				rdoCustomManual.Checked = true;
			}
			if (rdoStandard.Checked)
			{
				DataTable dataTable3 = new DAL.DALReports().GetDataTable(strSql);
				ddlbarcodes.DisplayMember = "barcode_name";
				ddlbarcodes.ValueMember = "barcode_name";
				ddlbarcodes.DataSource = dataTable3;
				ddlbarcodes1.DisplayMember = "barcode_name";
				ddlbarcodes1.ValueMember = "barcode_name";
				ddlbarcodes1.DataSource = dataTable3;
			}
			else if (rdoCustomTemplate.Checked)
			{
				dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
				if (dtTemplates.Rows.Count > 0)
				{
					ddlbarcodes.DataSource = dtTemplates;
					ddlbarcodes.ValueMember = "nd_id";
					ddlbarcodes.DisplayMember = "nd_templateName";
					ddlbarcodes1.DataSource = dtTemplates;
					ddlbarcodes1.ValueMember = "nd_id";
					ddlbarcodes1.DisplayMember = "nd_templateName";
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
		finally
		{
			DataTable dataTable2 = null;
			dataTable = null;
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
		DataTable dataTable = new DataTable();
		ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
		dataTable = ((lstProductCode.SelectedIDs.Length <= 0) ? productBarcodesDAL.GenerateReport("", "0", Conversions.ToString(Interaction.IIf(lstSizes.SelectedIDs.Length > 0, lstSizes.SelectedIDs, "0")), Conversions.ToString(Interaction.IIf(lstCombinations.SelectedIDs.Length > 0, lstCombinations.SelectedIDs, "0")), "", -1) : productBarcodesDAL.GenerateReport("", lstProductCode.SelectedIDs, Conversions.ToString(Interaction.IIf(lstSizes.SelectedIDs.Length > 0, lstSizes.SelectedIDs, "0")), Conversions.ToString(Interaction.IIf(lstCombinations.SelectedIDs.Length > 0, lstCombinations.SelectedIDs, "0")), "", -1));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && dataTable.Rows.Count > 0)
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			foreach (DataRow row in dataTable.Rows)
			{
				row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				Application.DoEvents();
			}
		}
		grdAllRecords.DataSource = dataTable;
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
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
		try
		{
			chkShowDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grpBoxSizes.Visible = false;
				lstSizes.Visible = false;
				grpBoxCombinations.Visible = false;
				lstCombinations.Visible = false;
			}
			else
			{
				grpBoxSizes.Visible = true;
				lstSizes.Visible = true;
				grpBoxCombinations.Visible = true;
				lstCombinations.Visible = true;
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

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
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

	private void frmProductBarcodes_Activated(object sender, EventArgs e)
	{
	}

	private void btnProductCancel_Click_1(object sender, EventArgs e)
	{
		try
		{
			grpProdCtrlContainer.Visible = false;
			ctrlProductSelection.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductBarcodes_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductBarcodes_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Selected Barcode Generator");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductBarcodes_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ctrlProductSelection.ConfigureControl();
			UiCtrlProductCode2.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlProductCode1.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			grpProdCtrlContainer.Visible = false;
			GetAllRecords();
			ManualBarCodeFillDataTable();
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHold.Checked = result;
			chkNestedBarcode.Visible = true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductBarcodes_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (lstLineItems.SelectedIDs.Length > 0)
			{
				ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
				Cursor = Cursors.WaitCursor;
				DataTable productsByLineItemIds = productBarcodesDAL.GetProductsByLineItemIds(lstLineItems.SelectedIDs);
				lstProductCode.ListItem.DisplayMember = "Product_number";
				lstProductCode.ListItem.ValueMember = "product_id";
				lstProductCode.ListItem.DataSource = productsByLineItemIds;
				lstProductCode.ListItem.SelectedIndex = -1;
				DataTable sizesByLineItemIds = productBarcodesDAL.GetSizesByLineItemIds(lstLineItems.SelectedIDs);
				lstSizes.ListItem.DisplayMember = "Sizes";
				lstSizes.ListItem.ValueMember = "size_id";
				lstSizes.ListItem.DataSource = sizesByLineItemIds;
				lstSizes.ListItem.SelectedIndex = -1;
				Cursor = Cursors.Arrow;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void lstProductCode_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count > 0)
			{
				Cursor = Cursors.WaitCursor;
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(lstLineItems.ListItem.SelectedValue));
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
				Cursor = Cursors.Arrow;
				if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
				{
					string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id" + frmAttributeSelectionHelp2.WhereClause + " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstProductCode.ListItem.DisplayMember = "Product_number";
					lstProductCode.ListItem.ValueMember = "product_id";
					lstProductCode.ListItem.DataSource = dataTable;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void lstProductCode_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		if (lstProductCode.ListItem.SelectedIndex == -1)
		{
			return;
		}
		try
		{
			ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
			Cursor = Cursors.WaitCursor;
			DataTable combinationsByProductIds = productBarcodesDAL.GetCombinationsByProductIds(lstProductCode.SelectedIDs);
			lstCombinations.ListItem.DisplayMember = "Comb";
			lstCombinations.ListItem.ValueMember = "combinition_id";
			lstCombinations.ListItem.DataSource = combinationsByProductIds;
			lstCombinations.ListItem.SelectedIndex = -1;
			Cursor = Cursors.Arrow;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.SelectedIDs.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				lstLineItems.Focus();
				return;
			}
			if (lstProductCode.SelectedIDs.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdValidation"));
				lstProductCode.Focus();
				return;
			}
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")) && lstSizes.SelectedIDs.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeReqValidation"));
				lstSizes.Focus();
				return;
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				objDialogBOx.ShowDialog();
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (grdAllRecords.RecordCount > 0 && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReFillGrd"), MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
			ProductBarcode productBarcode = new ProductBarcode();
			bool flag = false;
			bool previous_Price = false;
			if (rdoStandard.Checked)
			{
				productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes.SelectedItem);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0))
				{
					flag = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptZebraLabel_Khadi.rpt", TextCompare: false) == 0)
				{
					previous_Price = true;
				}
				else
				{
					flag = false;
				}
			}
			Cursor = Cursors.WaitCursor;
			if (chkNestedBarcode.Checked)
			{
				dataTable = productBarcodesDAL.GenerateReportNestedBarcode(lstProductCode.SelectedIDs, Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), 0)));
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("No nested barcodes found against the product.");
					return;
				}
			}
			else
			{
				dataTable = productBarcodesDAL.GenerateReport(lstLineItems.SelectedIDs, lstProductCode.SelectedIDs, lstSizes.SelectedIDs, lstCombinations.SelectedIDs, "", Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), 0)), flag, previous_Price, objDialogBOx.ShopBaseCurrency, objDialogBOx.Shop_ID);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && dataTable.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in dataTable.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
					Application.DoEvents();
				}
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (flag)
			{
				grdAllRecords.RootTable.Columns[19].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[19].Visible = false;
			}
			chkShowDetail_CheckedChanged(chkShowDetail, null);
			Cursor = Cursors.Arrow;
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundForBarcode"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void btnGenerateBarcode_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGenerateReportValidation"));
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[5], AggregateFunction.Sum), 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterQtyValidation"));
				return;
			}
			Cursor = Cursors.WaitCursor;
			ProductBarcode productBarcode = new ProductBarcode();
			if (rdoStandard.Checked)
			{
				productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes.SelectedItem);
			}
			dt = null;
			dt = ((DataTable)grdAllRecords.DataSource).Copy();
			if (rdoCustomTemplate.Checked)
			{
				if (ddlbarcodes.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					ddlbarcodes.Focus();
					return;
				}
				dt.AcceptChanges();
				strProductItemIds = string.Empty;
				lstQty.Clear();
				foreach (DataRow row in dt.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Qty"], 0, TextCompare: false))
					{
						row.Delete();
						continue;
					}
					strProductItemIds = strProductItemIds + "," + Convert.ToString(RuntimeHelpers.GetObjectValue(row[0]));
					lstQty.Add(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[5])));
				}
				if (dt.Columns.Count != 15)
				{
					dt.Columns.Remove("Product_number");
					dt.Columns.Remove("Delete");
					dt.Columns.Remove("PrePrice");
				}
				dt.Columns.Remove("Atbs1");
				dt.Columns.Remove("Atbs2");
				dt.Columns.Remove("Atbs3");
				dt.Columns.Remove("Atbs4");
				dt.Columns.Remove("Atbs5");
				dt.Columns.Remove("Atbs6");
				dt.Columns.Remove("Vendor_Code");
				dt.AcceptChanges();
				dtTemplates = null;
				dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates(Conversions.ToInteger(ddlbarcodes.SelectedValue));
				BP.count = 0;
				if (dtTemplates.Rows.Count > 0)
				{
					string text = dtTemplates.Rows[0]["bpPrinterPort"].ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Default Printer", TextCompare: false) != 0)
					{
						prntdcmntCustomTemplate.PrinterSettings.PrinterName = text;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["nd_laserPrinter"].ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						prntdcmntCustomTemplate.DefaultPageSettings.PaperSize = checked(new PaperSize("Custom", (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaWidth"])) * 0.03937 * 100.0), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaHeight"])) * 0.03937 * 100.0)));
					}
					else
					{
						prntdcmntCustomTemplate.DefaultPageSettings = null;
					}
					FillModelBarcode();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["PrintRFID"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						PrintPreviewDialogCustomTemp.ShowIcon = false;
						PrintPreviewDialogCustomTemp.Document = prntdcmntCustomTemplate;
						PrintPreviewDialogCustomTemp.ShowDialog();
					}
					else if (chkBarcodePrintPreview.Checked)
					{
						PrintPreviewDialogCustomTemp.ShowIcon = false;
						PrintPreviewDialogCustomTemp.Document = prntdcmntCustomTemplate;
						PrintPreviewDialogCustomTemp.ShowDialog();
					}
					else
					{
						prntdcmntCustomTemplate.Print();
					}
				}
				return;
			}
			bool isdiscountenable = false;
			bool previosPriceCheck = false;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0))
			{
				isdiscountenable = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptZebraLabel_Khadi.rpt", TextCompare: false) == 0)
			{
				previosPriceCheck = true;
			}
			else
			{
				isdiscountenable = false;
			}
			ProductBarcodesDAL.FillBarcodeData(dt, productBarcode, isdiscountenable, previosPriceCheck, objDialogBOx.ShopCurrencySymbol);
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			if (!Versioned.IsNumeric(productBarcode.RptFileName))
			{
				hashtable.Add("ReportPath", "\\Purchase\\" + productBarcode.RptFileName);
				if (mobjControlList["btnPrint"] == null)
				{
					hashtable.Add("PrintRights", "False");
				}
				else
				{
					hashtable.Add("PrintRights", "True");
				}
				if (mobjControlList["btnExport"] == null)
				{
					hashtable.Add("ExportRights", "False");
				}
				else
				{
					hashtable.Add("ExportRights", "True");
				}
				if (!chkBarcodePrintPreview.Checked)
				{
					hashtable2.Add("Print Option", "P");
				}
				hashtable2.Add("Left Margin", productBarcode.LeftMargin);
				hashtable2.Add("Right Margin", productBarcode.DefaultRightMargin);
				hashtable2.Add("Top Margin", productBarcode.TopMargin);
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
				hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
				Cursor = Cursors.Arrow;
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				BarcodePrinting barcodePrinting = new BarcodePrinting();
				barcodePrinting.PrintBarcode(Conversions.ToInteger(productBarcode.RptFileName), chkLatestPrint.Checked);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			prntdcmntCustomTemplate.Dispose();
			PrintPreviewDialogCustomTemp.Dispose();
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				if ((grdAllRecords.RecordCount > 0) & (grdAllRecords.RootTable.Columns.Count == 15))
				{
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReFillGrd"), MessageBoxDefaultButton.Button1) != DialogResult.Yes)
					{
						return;
					}
					grdAllRecords.DataSource = null;
					GetAllRecords();
				}
				int num = 1;
				DataTable dataTable = new DataTable();
				ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
				Cursor = Cursors.WaitCursor;
				ProductBarcode productBarcode = new ProductBarcode();
				bool flag = false;
				if (!rdoCustomTemplate.Checked)
				{
					productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes.SelectedItem);
					flag = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0)) ? true : false);
				}
				Cursor = Cursors.WaitCursor;
				if (chkNestedBarcode.Checked)
				{
					dataTable = productBarcodesDAL.GenerateReportNestedBarcode(UiCtrlProductCode1.ProductID.ToString());
					if (dataTable.Rows.Count == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("No nested barcodes found against the product.");
						return;
					}
				}
				else
				{
					dataTable = productBarcodesDAL.GenerateReport(UiCtrlProductCode1.LineItemID.ToString(), UiCtrlProductCode1.ProductID.ToString(), UiCtrlProductCode1.SizeID.ToString(), UiCtrlProductCode1.CombinitionID.ToString(), "", Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), 0)), flag, Previous_Price: false, objDialogBOx.ShopBaseCurrency, objDialogBOx.Shop_ID);
				}
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundForBarcode"));
					return;
				}
				DataTable dataTable2;
				if (grdAllRecords.DataSource == null)
				{
					dataTable2 = new DataTable();
					dataTable2.Columns.Add(new DataColumn("Product_Item_ID"));
					dataTable2.Columns.Add(new DataColumn("Product Code"));
					dataTable2.Columns.Add(new DataColumn("Product Name"));
					dataTable2.Columns.Add(new DataColumn("Size"));
					dataTable2.Columns.Add(new DataColumn("Colour"));
					dataTable2.Columns.Add(new DataColumn("Qty", typeof(long)));
					dataTable2.Columns.Add(new DataColumn("product_price"));
					dataTable2.Columns.Add(new DataColumn("Product_number"));
					dataTable2.Columns.Add(new DataColumn("Atbs1"));
					dataTable2.Columns.Add(new DataColumn("Atbs2"));
					dataTable2.Columns.Add(new DataColumn("Atbs3"));
					dataTable2.Columns.Add(new DataColumn("Atbs4"));
					dataTable2.Columns.Add(new DataColumn("Atbs5"));
					dataTable2.Columns.Add(new DataColumn("Atbs6"));
					dataTable2.Columns.Add(new DataColumn("ManufacturingDate"));
					dataTable2.Columns.Add(new DataColumn("Expiry Date"));
					dataTable2.Columns.Add(new DataColumn("Delete"));
					dataTable2.Columns.Add(new DataColumn("Vendor_Code"));
					dataTable2.Columns.Add(new DataColumn("Purchase_type"));
					dataTable2.Columns.Add(new DataColumn("Discount"));
					dataTable2.Columns.Add(new DataColumn("PrePrice"));
				}
				else
				{
					dataTable2 = ((DataTable)grdAllRecords.DataSource).Copy();
				}
				if (grdAllRecords.RecordCount > 0)
				{
					GridEXRow[] rows = grdAllRecords.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[0].Value, dataTable.Rows[0]["Product_Item_Id"], TextCompare: false))
						{
							gridEXRow.BeginEdit();
							gridEXRow.Cells[5].Value = Conversions.ToInteger(gridEXRow.Cells[5].Value) + 1;
							gridEXRow.EndEdit();
							return;
						}
					}
				}
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					DataRow dataRow = dataTable2.NewRow();
					dataRow[0] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][0]);
					dataRow[1] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][1]);
					dataRow[2] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][2]);
					dataRow[3] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][3]);
					dataRow[4] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][4]);
					if (chkNestedBarcode.Checked)
					{
						dataRow[5] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][5]);
					}
					else
					{
						dataRow[5] = num;
					}
					dataRow[6] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][6]);
					dataRow[7] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][7]);
					dataRow[8] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][8]);
					dataRow[9] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][9]);
					dataRow[10] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][10]);
					dataRow[11] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][11]);
					dataRow[12] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][12]);
					dataRow[13] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][13]);
					dataRow[17] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][17]);
					dataRow[19] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][19]);
					dataRow[20] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][20]);
					dataRow[18] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][18]);
					dataTable2.Rows.Add(dataRow);
					num3++;
				}
				dataTable2.AcceptChanges();
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				grdAllRecords.UpdateData();
				if (flag)
				{
					grdAllRecords.RootTable.Columns[19].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[19].Visible = false;
				}
				Cursor = Cursors.Arrow;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Cursor = Cursors.Arrow;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void chkShowDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				grdAllRecords.RootTable.Columns[2].Visible = chkShowDetail.Checked;
				if (!(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")) | chkNestedBarcode.Checked))
				{
					grdAllRecords.RootTable.Columns[3].Visible = chkShowDetail.Checked;
					grdAllRecords.RootTable.Columns[4].Visible = chkShowDetail.Checked;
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

	private void grdAllRecords_AddingRecord(object sender, CancelEventArgs e)
	{
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			if (grdAllRecords.RecordCount == 1)
			{
				grdAllRecords.DataSource = null;
				return;
			}
			grdAllRecords.DeletingRecords -= grdAllRecords_DeletingRecords;
			grdAllRecords.Delete();
			grdAllRecords.Update();
			grdAllRecords.Refetch();
			grdAllRecords.DeletingRecords += grdAllRecords_DeletingRecords;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			grdAllRecords_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
			e.Cancel = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (!((e.Column.Index == 15) | (e.Column.Index == 14)) && Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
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

	private void cboSortOn_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboSortOn.SelectedIndex > 0)
			{
				Cursor = Cursors.WaitCursor;
				grdAllRecords.RootTable.SortKeys.Clear();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSortOn.SelectedItem, "Size", TextCompare: false))
				{
					grdAllRecords.RootTable.SortKeys.Add(new GridEXSortKey(grdAllRecords.RootTable.Columns[3]));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSortOn.SelectedItem, "Combinations", TextCompare: false))
				{
					grdAllRecords.RootTable.SortKeys.Add(new GridEXSortKey(grdAllRecords.RootTable.Columns[4]));
				}
				Cursor = Cursors.Arrow;
			}
			else
			{
				grdAllRecords.RootTable.SortKeys.Clear();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void UiCtrlProductCode2_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			lstLineItems.DeSelect();
			lstProductCode.DeSelect();
			lstSizes.DeSelect();
			lstCombinations.DeSelect();
			lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstProductCode.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombinations.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstLineItems.ListItem.SelectedValue = UiCtrlProductCode2.LineItemID;
			lstProductCode.ListItem.SelectedValue = UiCtrlProductCode2.ProductID;
			lstSizes.ListItem.SelectedValue = UiCtrlProductCode2.SizeID;
			lstCombinations.ListItem.SelectedValue = UiCtrlProductCode2.CombinitionID;
			lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
			lstProductCode.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
			lstCombinations.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
			Cursor = Cursors.Arrow;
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

	private void btnProductsQriteria_Click(object sender, EventArgs e)
	{
		try
		{
			grpProdCtrlContainer.Visible = true;
			ctrlProductSelection.Visible = true;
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
			grpProdCtrlContainer.Visible = false;
			ctrlProductSelection.Visible = false;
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
			if (!grpProdCtrlContainer.Visible)
			{
				return;
			}
			grpProdCtrlContainer.Visible = false;
			ctrlProductSelection.Visible = false;
			if ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstCategory.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductGroup.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar1.SelectedItems.Trim(), "", TextCompare: false) == 0)) || !((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstProductVar4.SelectedItems.Trim(), "", TextCompare: false) == 0))) && 0 == 0)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Loading Selected Products,please wait", this);
				Application.DoEvents();
				if (grdAllRecords.RecordCount > 0)
				{
					AppendMultipleProducts();
				}
				if (grdAllRecords.RecordCount == 0)
				{
					AddMultipleProducts();
				}
				Application.DoEvents();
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void rdoCustomManual_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoCustomManual.Checked)
			{
				DataTable allNDBCTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
				if (allNDBCTemplates.Rows.Count <= 0)
				{
					ddlbarcodes1.DataSource = null;
					return;
				}
				ddlbarcodes1.DataSource = allNDBCTemplates;
				ddlbarcodes1.ValueMember = "nd_id";
				ddlbarcodes1.DisplayMember = "nd_templateName";
			}
			else if (rdoStandardManual.Checked)
			{
				ddlbarcodes1.DataSource = null;
				string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode where barcode_name not in('Product code with supplier','40/Sheet with GRN Number','40/Sheet with GRN Expiry Date') order by  is_active desc";
				DataTable allNDBCTemplates = new DAL.DALReports().GetDataTable(strSql);
				ddlbarcodes1.DisplayMember = "barcode_name";
				ddlbarcodes1.ValueMember = "barcode_name";
				ddlbarcodes1.DataSource = allNDBCTemplates;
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

	private void rdoStandardManual_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			rdoCustomManual_CheckedChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void AppendMultipleProducts()
	{
		string empty = string.Empty;
		bool flag = false;
		checked
		{
			try
			{
				string strWhere = " Where " + ctrlProductSelection.WhereString;
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
				ProductBarcode productBarcode = new ProductBarcode();
				bool flag2 = false;
				bool flag3 = false;
				productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes.SelectedItem);
				flag2 = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0)) ? true : false);
				DataTable productList = productBarcodesDAL.GetProductList(Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), 0)), strWhere, flag2);
				int num = productList.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (grdAllRecords.RecordCount > 0)
					{
						flag = false;
						foreach (DataRow row in dataTable.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[0].ToString(), productList.Rows[num2]["Product_Item_Id"].ToString(), TextCompare: false) == 0)
							{
								row[5] = Conversions.ToInteger(row[5]) + 1;
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						Application.DoEvents();
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2["Product_Item_ID"] = productList.Rows[num2]["Product_Item_ID"].ToString();
						dataRow2["Product Code"] = productList.Rows[num2]["Product Code"].ToString();
						dataRow2["Product Name"] = productList.Rows[num2]["Product Name"].ToString();
						dataRow2["Size"] = productList.Rows[num2]["Size"].ToString();
						dataRow2["Colour"] = productList.Rows[num2]["Colour"].ToString();
						dataRow2["Qty"] = 1;
						dataRow2["product_price"] = productList.Rows[num2]["product_price"].ToString();
						dataRow2["Product_number"] = productList.Rows[num2]["Product_number"].ToString();
						dataRow2["Atbs1"] = productList.Rows[num2]["Atbs1"].ToString();
						dataRow2["Atbs2"] = productList.Rows[num2]["Atbs2"].ToString();
						dataRow2["Atbs3"] = productList.Rows[num2]["Atbs3"].ToString();
						dataRow2["Atbs4"] = productList.Rows[num2]["Atbs4"].ToString();
						dataRow2["Atbs5"] = productList.Rows[num2]["Atbs5"].ToString();
						dataRow2["Atbs6"] = productList.Rows[num2]["Atbs6"].ToString();
						dataRow2["Vendor_Code"] = productList.Rows[num2]["Vendor_Code"].ToString();
						dataRow2["discount"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productList.Rows[num2]["discount"].ToString(), "", TextCompare: false) == 0, 0.0, productList.Rows[num2]["discount"].ToString()));
						dataRow2["PrePrice"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productList.Rows[num2]["PrePrice"].ToString(), "", TextCompare: false) == 0, 0.0, productList.Rows[num2]["PrePrice"].ToString()));
						dataRow2["Purchase_type"] = productList.Rows[num2]["Purchase_type"].ToString();
						dataTable.Rows.Add(dataRow2);
					}
					num2++;
				}
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.Refetch();
				ApplyGridSettings();
				if (flag2)
				{
					grdAllRecords.RootTable.Columns[19].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[19].Visible = false;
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

	private void AddMultipleProducts()
	{
		string empty = string.Empty;
		ProductBarcodesDAL productBarcodesDAL = new ProductBarcodesDAL();
		ProductBarcode productBarcode = new ProductBarcode();
		bool flag = false;
		productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes.SelectedItem);
		flag = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0)) ? true : false);
		checked
		{
			try
			{
				if (grdAllRecords.RecordCount > 0)
				{
					return;
				}
				empty = " Where " + ctrlProductSelection.WhereString;
				DataTable productList = productBarcodesDAL.GetProductList(Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), 0)), empty, flag);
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
						Application.DoEvents();
						productList.Rows[num][5] = 1;
						num++;
					}
				}
				productList.AcceptChanges();
				grdAllRecords.DataSource = productList;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				if (flag)
				{
					grdAllRecords.RootTable.Columns[19].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[19].Visible = false;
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

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.AllowHold = chkHold.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClearGrid_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.DataSource = null;
			lstLineItems.ListItem.SelectedIndex = -1;
			lstProductCode.ListItem.SelectedIndex = -1;
			lstSizes.ListItem.SelectedIndex = -1;
			lstCombinations.ListItem.SelectedIndex = -1;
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

	private void TabPage1_Click(object sender, EventArgs e)
	{
	}

	private void grdProductData_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void btnGenerateBarcode1_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProductData.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataInGrid"));
				return;
			}
			GridEXRow[] rows = grdProductData.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[0].Value)), "", RuntimeHelpers.GetObjectValue(gridEXRow.Cells[0].Value)), "", TextCompare: false))
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductCode"));
				}
			}
			Cursor = Cursors.WaitCursor;
			ProductBarcode productBarcode = new ProductBarcode();
			if (rdoStandardManual.Checked)
			{
				productBarcode = new ProductDAL().GetProductBarcode((DataRowView)ddlbarcodes1.SelectedItem);
			}
			dt = (DataTable)grdProductData.DataSource;
			if (rdoCustomManual.Checked)
			{
				if (ddlbarcodes1.DataSource == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					ddlbarcodes1.Focus();
					return;
				}
				dt.AcceptChanges();
				strProductItemIds = "Manual";
				lstQty.Clear();
				foreach (DataRow row in dt.Rows)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Qty"])))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject("Enter valid Quantity for Product Code ", row["Product Code"]), "")));
						return;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Product_Price"])))
					{
						row["Product_Price"] = 0;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Qty"], 0, TextCompare: false))
					{
						row.Delete();
					}
					else
					{
						lstQty.Add(Convert.ToInt32(row["Qty"].ToString()));
					}
				}
				if (dt.Columns["Product_Item_ID"] == null)
				{
					dt.Columns.Add("Product_Item_ID");
				}
				dt.AcceptChanges();
				dtTemplates = null;
				dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates(Conversions.ToInteger(ddlbarcodes1.SelectedValue));
				BP.count = 0;
				if (dtTemplates.Rows.Count > 0)
				{
					string text = dtTemplates.Rows[0]["bpPrinterPort"].ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "Default Printer", TextCompare: false) != 0)
					{
						prntdcmntCustomTemplate.PrinterSettings.PrinterName = text;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["nd_laserPrinter"].ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						prntdcmntCustomTemplate.DefaultPageSettings.PaperSize = checked(new PaperSize("Custom", (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaWidth"])) * 0.03937 * 100.0), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpPrintAreaHeight"])) * 0.03937 * 100.0)));
					}
					else
					{
						prntdcmntCustomTemplate.DefaultPageSettings = null;
					}
					FillModelBarcode();
					if (chkManualBarcodePrintPreview.Checked)
					{
						PrintPreviewDialogCustomTemp.ShowIcon = false;
						PrintPreviewDialogCustomTemp.Document = prntdcmntCustomTemplate;
						PrintPreviewDialogCustomTemp.ShowDialog();
					}
					else
					{
						prntdcmntCustomTemplate.Print();
					}
				}
				return;
			}
			if (dt.Columns["Purchase_type"] == null)
			{
				dt.Columns.Add("Purchase_type");
			}
			bool isdiscountenable = false;
			bool previosPriceCheck = false;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptBarcodewithDiscount.rpt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptTSCWithVendorCode.rpt", TextCompare: false) == 0))
			{
				isdiscountenable = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productBarcode.RptFileName, "rptZebraLabel_Khadi.rpt", TextCompare: false) == 0)
			{
				previosPriceCheck = true;
			}
			else
			{
				isdiscountenable = false;
			}
			ProductBarcodesDAL.FillBarcodeData(dt, productBarcode, isdiscountenable, previosPriceCheck, objDialogBOx.ShopCurrencySymbol);
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			if (!Versioned.IsNumeric(productBarcode.RptFileName))
			{
				hashtable.Add("ReportPath", "\\Purchase\\" + productBarcode.RptFileName);
				if (mobjControlList["btnPrint"] == null)
				{
					hashtable.Add("PrintRights", "False");
				}
				else
				{
					hashtable.Add("PrintRights", "True");
				}
				if (mobjControlList["btnExport"] == null)
				{
					hashtable.Add("ExportRights", "False");
				}
				else
				{
					hashtable.Add("ExportRights", "True");
				}
				if (!chkManualBarcodePrintPreview.Checked)
				{
					hashtable2.Add("Print Option", "P");
				}
				hashtable2.Add("Left Margin", productBarcode.LeftMargin);
				hashtable2.Add("Right Margin", productBarcode.DefaultRightMargin);
				hashtable2.Add("Top Margin", productBarcode.TopMargin);
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
				hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
				Cursor = Cursors.Arrow;
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				BarcodePrinting barcodePrinting = new BarcodePrinting();
				barcodePrinting.PrintBarcode(Conversions.ToInteger(productBarcode.RptFileName), chkLatestPrint.Checked);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void ManualBarCodeFillDataTable()
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("Product Code", Type.GetType("System.String"));
			DataColumn column2 = new DataColumn("Product Name", Type.GetType("System.String"));
			DataColumn column3 = new DataColumn("product_price", Type.GetType("System.Double"));
			DataColumn column4 = new DataColumn("Qty", Type.GetType("System.Int64"));
			DataColumn column5 = new DataColumn("Size", Type.GetType("System.String"));
			DataColumn column6 = new DataColumn("Colour", Type.GetType("System.String"));
			DataColumn column7 = new DataColumn("Atbs1", Type.GetType("System.String"));
			DataColumn column8 = new DataColumn("Atbs2", Type.GetType("System.String"));
			DataColumn column9 = new DataColumn("Atbs3", Type.GetType("System.String"));
			DataColumn column10 = new DataColumn("Atbs4", Type.GetType("System.String"));
			DataColumn column11 = new DataColumn("Atbs5", Type.GetType("System.String"));
			DataColumn column12 = new DataColumn("Atbs6", Type.GetType("System.String"));
			DataColumn column13 = new DataColumn("Vendor_Code", Type.GetType("System.String"));
			DataColumn column14 = new DataColumn("Purchase_Type", Type.GetType("System.String"));
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			dataTable.Columns.Add(column3);
			dataTable.Columns.Add(column4);
			dataTable.Columns.Add(column5);
			dataTable.Columns.Add(column6);
			dataTable.Columns.Add(column7);
			dataTable.Columns.Add(column8);
			dataTable.Columns.Add(column9);
			dataTable.Columns.Add(column10);
			dataTable.Columns.Add(column11);
			dataTable.Columns.Add(column12);
			dataTable.Columns.Add(column13);
			dataTable.Columns.Add(column14);
			grdProductData.DataSource = dataTable;
			grdProductData.RetrieveStructure();
			grdProductData.RootTable.Columns[4].Visible = false;
			grdProductData.RootTable.Columns[5].Visible = false;
			grdProductData.RootTable.Columns[6].Visible = false;
			grdProductData.RootTable.Columns[7].Visible = false;
			grdProductData.RootTable.Columns[8].Visible = false;
			grdProductData.RootTable.Columns[9].Visible = false;
			grdProductData.RootTable.Columns[10].Visible = false;
			grdProductData.RootTable.Columns[11].Visible = false;
			grdProductData.RootTable.Columns[12].Visible = false;
			grdProductData.RootTable.Columns[13].Visible = false;
			grdProductData.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdProductData.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabSelectedBarCodeGeneration_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void grdProductData_AddingRecord(object sender, CancelEventArgs e)
	{
	}

	private void grdProductData_RowCountChanged(object sender, EventArgs e)
	{
		grdProductData.Focus();
		grdProductData.Col = 0;
		grdProductData.Row = -1;
	}

	private void rdoCustomTemplate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoCustomTemplate.Checked)
			{
				dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
				if (dtTemplates.Rows.Count <= 0)
				{
					ddlbarcodes.DataSource = null;
					return;
				}
				ddlbarcodes.DataSource = dtTemplates;
				ddlbarcodes.ValueMember = "nd_id";
				ddlbarcodes.DisplayMember = "nd_templateName";
			}
			else if (rdoStandard.Checked)
			{
				ddlbarcodes.DataSource = null;
				string strSql = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,left_margin, top_margin, max_product_code, default_left_margin, default_right_margin From tblTemplateProductBarcode where barcode_name not in('Product code with supplier','40/Sheet with GRN Number') order by  is_active desc";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				ddlbarcodes.DisplayMember = "barcode_name";
				ddlbarcodes.ValueMember = "barcode_name";
				ddlbarcodes.DataSource = dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void FillModelBarcode()
	{
		try
		{
			mNDBCtemplate = new BarcodeTemplateDesigner();
			int index = 0;
			mNDBCtemplate.TemplateName = dtTemplates.Rows[index][1].ToString();
			mNDBCtemplate.SheetTopMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][12]));
			mNDBCtemplate.SheetLeftMargin = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][13]));
			mNDBCtemplate.VerticalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][8]));
			mNDBCtemplate.HorizontalGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][9]));
			mNDBCtemplate.Columns = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][2]));
			mNDBCtemplate.Rows = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][3]));
			mNDBCtemplate.LabelTopGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][6]));
			mNDBCtemplate.LabelLeftGap = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][7]));
			mNDBCtemplate.LabelWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][4]));
			mNDBCtemplate.LabelHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][5]));
			mNDBCtemplate.BarWidth = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][10]));
			mNDBCtemplate.BarHeight = Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[index][11]));
			mNDBCtemplate.Scale = dtTemplates.Rows[index][14].ToString();
			if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "", TextCompare: false) == 0, "True", Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[index][15].ToString(), "True", TextCompare: false) == 0)))
			{
				mNDBCtemplate.PrinterType = true;
			}
			else
			{
				mNDBCtemplate.PrinterType = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void PrintDocumentCustomTemplate_PrintPage(object sender, PrintPageEventArgs e)
	{
		try
		{
			BP.PrintGenericBarcode(strProductItemIds, lstQty, mNDBCtemplate, dtTemplates, e, dt, Conversions.ToInteger(Interaction.IIf(cboShops.SelectedIndex > 0, RuntimeHelpers.GetObjectValue(cboShops.SelectedValue), RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyVersion, "1", TextCompare: false) == 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, 0)))), 0, null, Conversions.ToBoolean(Interaction.IIf(chkNestedBarcode.Checked, true, false)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public double getPageSize()
	{
		return mNDBCtemplate.SheetLeftMargin * 2.0 + mNDBCtemplate.Columns * mNDBCtemplate.LabelWidth + (mNDBCtemplate.Columns - 1.0) * mNDBCtemplate.HorizontalGap;
	}

	public int getSumQtyWithRows()
	{
		int num = 0;
		dt.AcceptChanges();
		int num2 = rowPrinting;
		int num3 = 0;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num = (int)Math.Round((double)num + Conversion.Val(dt.Rows[num3]["Qty"].ToString()));
				num3++;
			}
			return num;
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK && OpenFileDialog1.FileName.Contains(".txt"))
			{
				GetTextFileData();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable();
				StreamReader streamReader = new StreamReader(OpenFileDialog1.FileName);
				string[] array = streamReader.ReadLine().Split(',');
				if ((array.Length == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], "", TextCompare: false) == 0))
				{
					while ((array.Length == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], "", TextCompare: false) == 0))
					{
						array = streamReader.ReadLine().Split(',');
					}
				}
				if (array.Length != 2)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidNoOfColumns") + "(Product Template Columns: " + Conversions.ToString(grdAllRecords.RootTable.Columns.Count) + ", Excel File Columns: 2)");
					grdAllRecords.DataSource = null;
					return;
				}
				array = File.ReadAllLines(OpenFileDialog1.FileName);
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = null;
				GetAllRecords();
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
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2], "", TextCompare: false) != 0)
					{
						string[] array2 = array[num2].Split(',');
						if (Versioned.IsNumeric(array2[1]))
						{
							string text = array2[0];
							UiCtrlProductCode1.Text = string.Empty;
							UiCtrlProductCode1.txtProductCode.Text = text;
							UiCtrlProductCode1.txtProductCode_Validating(null, null);
							dataTable = (DataTable)grdAllRecords.DataSource;
							foreach (DataRow row in dataTable.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Product Code"].ToString().ToUpper(), text.ToUpper(), TextCompare: false) == 0)
								{
									row["Qty"] = array2[1];
								}
							}
						}
					}
					num2++;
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(" Columns sequence for Product Loader file ");
		stringBuilder.AppendLine(" Product Code,Qty ");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 60), 360);
		Help.ShowPopup(button, caption, location);
	}

	private void chkPriceChange_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkPriceChange.Checked)
			{
				grpPriceChange.Visible = true;
				UiCtrlProductCode2.Enabled = false;
				btnGenerateReport.Enabled = false;
				UiCtrlProductCode1.Enabled = false;
				btnLoadProducts.Enabled = false;
				btnProductsMultiProd.Enabled = false;
				cboShops.Enabled = false;
			}
			else
			{
				grpPriceChange.Visible = false;
				UiCtrlProductCode2.Enabled = true;
				btnGenerateReport.Enabled = true;
				UiCtrlProductCode1.Enabled = true;
				btnLoadProducts.Enabled = true;
				btnProductsMultiProd.Enabled = true;
				cboShops.Enabled = true;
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

	private void btnLoadProductsWithPrice_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				empty = ((lstLineItems.SelectedIDs.Trim().Length > 0) ? (" AND (tblDefLineitems.line_item_id in (" + lstLineItems.SelectedIDs.ToString() + ")) ") : "");
				if (grdAllRecords.RecordCount <= 0 || ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgReFillGrd"), MessageBoxDefaultButton.Button1) == DialogResult.Yes)
				{
					StringBuilder stringBuilder = new StringBuilder();
					Application.DoEvents();
					stringBuilder.AppendLine(" SELECT Distinct prev_price.Product_Item_ID , prev_price.product_code [Product Code], prev_price.product_name [Product Name], prev_price.product_size [Size], prev_price.product_color [Colour], 1 as Qty, tblDefProductPrice.product_price as Product_Price,prev_price.Product_number  ");
					stringBuilder.AppendLine(" ,prev_price.Atbs1,prev_price.Atbs2,prev_price.Atbs3,prev_price.Atbs4,prev_price.Atbs5,prev_price.Atbs6,prev_price.DeleteProduct as [Delete],prev_price.Vendor_Code,cboProductPurchaseType.field_name as [Purchase_type] ");
					stringBuilder.AppendLine(" FROM (SELECT    tblProductItem.product_item_id, ");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" tblDefProducts.Product_number AS product_code, tblDefProducts.item_name AS product_name, tblDefSizes.field_name AS product_size,");
					}
					else
					{
						stringBuilder.AppendLine(" case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS product_code, tblDefProducts.item_name AS product_name, tblDefSizes.field_name AS product_size,");
					}
					stringBuilder.AppendLine(" tblDefCombinitions.field_name AS product_color,tblDefProductPrice.Product_Price,tblDefProducts.Product_number ,tblDefProducts.Manufacture_type ,tblDefProducts.Purchase_type");
					stringBuilder.AppendLine(" ,ISNULL(tblDefProductGroups.field_name, '') AS Atbs1, ISNULL(tblDefCategory.field_name, '') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT config_value FROM tblRCMSConfiguration ");
					stringBuilder.AppendLine(" WHERE      (config_no = 70)) AS Atbs4, ISNULL(tblDefPackagingCodes.field_name, '') AS Atbs5, ISNULL(tblDefCalendarSeasons.field_name, '') AS Atbs6,'Delete' as [DeleteProduct],tbldefproducts.other_code AS Vendor_Code");
					stringBuilder.AppendLine(" FROM tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN");
					stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
					stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id");
					stringBuilder.AppendLine(" Left Outer join  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN ");
					stringBuilder.AppendLine(" tblDefPackagingCodes ON tblDefPackagingCodes.packaging_code_id = tblDefProducts.Packaging_code_id LEFT OUTER JOIN ");
					stringBuilder.AppendLine(" tblDefCalendarSeasons ON tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id LEFT OUTER JOIN ");
					stringBuilder.AppendLine(" tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id  LEFT OUTER JOIN ");
					stringBuilder.AppendLine(" tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id ");
					stringBuilder.AppendLine(" WHERE (tblDefProducts.status <> 0) AND (tblDefProducts.Barcode_Print <> 1) AND (tblDefProductPrice.end_date IS NOT NULL) " + empty + " AND ( ( tblDefProductPrice.end_date  BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59') OR (( tblDefProductPrice.start_date  BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59')))) prev_price LEFT OUTER JOIN tblDefProductPrice ON prev_price.product_item_id = tblDefProductPrice.product_item_id LEFT OUTER JOIN cboProductPurchaseType  ON prev_price.Purchase_type = cboProductPurchaseType.Product_Purchase_Type_ID ");
					stringBuilder.AppendLine(" Where (tblDefProductPrice.end_date Is Null)");
					DataTable dataTable = new DataTable();
					dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
					DataColumn dataColumn = new DataColumn();
					dataColumn.ColumnName = "Discount";
					dataColumn.DataType = typeof(double);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.ColumnName = "PrePrice";
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.ColumnName = "ManufacturingDate";
					dataColumn3.DataType = typeof(DateTime);
					DataColumn dataColumn4 = new DataColumn();
					dataColumn4.ColumnName = "Expiry Date";
					dataColumn4.DataType = typeof(DateTime);
					dataTable.Columns.Add(dataColumn);
					dataTable.Columns.Add(dataColumn2);
					dataTable.Columns.Add(dataColumn3);
					dataTable.Columns.Add(dataColumn4);
					dataTable.Columns["ManufacturingDate"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 1);
					dataTable.Columns["Expiry Date"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 2);
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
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

	public void ApplyGridSetting(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "###,###,##0";
			grdAllRecords.RootTable.Columns[5].TotalFormatString = "###,###,##0";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[14].FormatString = "";
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[13].Caption = "Delete";
			grdAllRecords.RootTable.Columns[13].Visible = true;
			grdAllRecords.RootTable.Columns[13].Selectable = true;
			grdAllRecords.RootTable.Columns[13].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[13].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[13].Width = 75;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
			}
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
