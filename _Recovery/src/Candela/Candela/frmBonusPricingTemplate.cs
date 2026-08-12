using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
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
public class frmBonusPricingTemplate : Form, IGeneral
{
	private enum EnumAllRecords
	{
		id,
		ProductItemID,
		ProductCode,
		ProductName,
		TechnicalDetails,
		Price,
		MinQuantity,
		MaxQuantity,
		CostPriceExcludingGST,
		ConversionFactor,
		Sampling,
		Bonus,
		FOC,
		SupplierProductRefrenceCode,
		Delete
	}

	private enum EnumMasterRecords
	{
		Id,
		TemplateCode,
		TemplateName,
		SupplierId,
		StartDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("LblTempCode")]
	private Label _LblTempCode;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("LblprdCode")]
	private Label _LblprdCode;

	[AccessedThroughProperty("LblTempName")]
	private Label _LblTempName;

	[AccessedThroughProperty("LblStartdate")]
	private Label _LblStartdate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("TxtTempCode")]
	private TextBox _TxtTempCode;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("txtTemplateName")]
	private TextBox _txtTemplateName;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cboSupplier1")]
	private ComboBox _cboSupplier1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("txtP_Id")]
	private TextBox _txtP_Id;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

	private BonusPricingTemplate objMaster;

	private List<PricingTemplateDetail> objDetailList;

	private BonusPricingTemplateDAL objDAL;

	private DataTable dt;

	private string check;

	private global::Utility.Utility.EnumDataMode DataMode;

	internal virtual Label LblTempCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblTempCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblTempCode = value;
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

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
		}
	}

	internal virtual Label LblprdCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblprdCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblprdCode = value;
		}
	}

	internal virtual Label LblTempName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblTempName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblTempName = value;
		}
	}

	internal virtual Label LblStartdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblStartdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblStartdate = value;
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
			EventHandler value2 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.SelectedIndexChanged += value2;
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

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual TextBox TxtTempCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTempCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTempCode = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier = value;
		}
	}

	internal virtual TextBox txtTemplateName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTemplateName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTemplateName = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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
			uiCtrlProductCode.Product obj = [SpecialName] [DebuggerStepThrough] (uiCtrlProductCode a0) =>
			{
				txtProductCode_GetProduct(a0);
			};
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
			_btnCancel = value;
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
			EventHandler value2 = btnDelete_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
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

	internal virtual ComboBox cboSupplier1
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier1 = value;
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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = GridEX1_RowDoubleClick;
			if (_GridEX1 != null)
			{
				_GridEX1.RowDoubleClick -= value2;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.RowDoubleClick += value2;
			}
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

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
		}
	}

	internal virtual TextBox txtP_Id
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtP_Id;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtP_Id = value;
		}
	}

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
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

	public frmBonusPricingTemplate()
	{
		base.Load += frmBonusPricingTemplate_Load;
		base.KeyDown += frmBonusPricingTemplate_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		objMaster = new BonusPricingTemplate();
		objDetailList = new List<PricingTemplateDetail>();
		objDAL = new BonusPricingTemplateDAL();
		check = "False";
		DataMode = global::Utility.Utility.EnumDataMode.New;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBonusPricingTemplate));
		Model.ProductControl productControl = new Model.ProductControl();
		Model.ProductControl productControl2 = new Model.ProductControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.LblTempCode = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.LblprdCode = new System.Windows.Forms.Label();
		this.LblTempName = new System.Windows.Forms.Label();
		this.LblStartdate = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.txtP_Id = new System.Windows.Forms.TextBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.txtTemplateName = new System.Windows.Forms.TextBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.TxtTempCode = new System.Windows.Forms.TextBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.btnSearch = new System.Windows.Forms.Button();
		this.cboSupplier1 = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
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
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.GroupBox1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		this.LblTempCode.AutoSize = true;
		System.Windows.Forms.Label lblTempCode = this.LblTempCode;
		System.Drawing.Point location = new System.Drawing.Point(3, 28);
		lblTempCode.Location = location;
		this.LblTempCode.Name = "LblTempCode";
		System.Windows.Forms.Label lblTempCode2 = this.LblTempCode;
		System.Drawing.Size size = new System.Drawing.Size(79, 13);
		lblTempCode2.Size = size;
		this.LblTempCode.TabIndex = 0;
		this.LblTempCode.Text = "Template Code";
		this.lblSupplier.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSupplier;
		location = new System.Drawing.Point(351, 22);
		label.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label2 = this.lblSupplier;
		size = new System.Drawing.Size(45, 13);
		label2.Size = size;
		this.lblSupplier.TabIndex = 1;
		this.lblSupplier.Text = "Supplier";
		this.LblprdCode.AutoSize = true;
		System.Windows.Forms.Label lblprdCode = this.LblprdCode;
		location = new System.Drawing.Point(3, 81);
		lblprdCode.Location = location;
		this.LblprdCode.Name = "LblprdCode";
		System.Windows.Forms.Label lblprdCode2 = this.LblprdCode;
		size = new System.Drawing.Size(72, 13);
		lblprdCode2.Size = size;
		this.LblprdCode.TabIndex = 2;
		this.LblprdCode.Text = "Product Code";
		this.LblTempName.AutoSize = true;
		System.Windows.Forms.Label lblTempName = this.LblTempName;
		location = new System.Drawing.Point(3, 57);
		lblTempName.Location = location;
		this.LblTempName.Name = "LblTempName";
		System.Windows.Forms.Label lblTempName2 = this.LblTempName;
		size = new System.Drawing.Size(82, 13);
		lblTempName2.Size = size;
		this.LblTempName.TabIndex = 3;
		this.LblTempName.Text = "Template Name";
		this.LblStartdate.AutoSize = true;
		System.Windows.Forms.Label lblStartdate = this.LblStartdate;
		location = new System.Drawing.Point(351, 51);
		lblStartdate.Location = location;
		this.LblStartdate.Name = "LblStartdate";
		System.Windows.Forms.Label lblStartdate2 = this.LblStartdate;
		size = new System.Drawing.Size(55, 13);
		lblStartdate2.Size = size;
		this.LblStartdate.TabIndex = 4;
		this.LblStartdate.Text = "Start Date";
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.btnLoadFile);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.txtP_Id);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.txtProductCode);
		this.GroupBox1.Controls.Add(this.txtTemplateName);
		this.GroupBox1.Controls.Add(this.DateTimePicker1);
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.TxtTempCode);
		this.GroupBox1.Controls.Add(this.LblTempCode);
		this.GroupBox1.Controls.Add(this.LblStartdate);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.LblTempName);
		this.GroupBox1.Controls.Add(this.LblprdCode);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(802, 114);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(573, 79);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button2.Size = size;
		this.btnHelp.TabIndex = 37;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnLoadFile;
		location = new System.Drawing.Point(513, 79);
		button3.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button4 = this.btnLoadFile;
		size = new System.Drawing.Size(59, 23);
		button4.Size = size;
		this.btnLoadFile.TabIndex = 36;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button5 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(473, 72);
		button5.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button6 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button6.Size = size;
		this.btnCriteriaLoader.TabIndex = 34;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtP_Id;
		location = new System.Drawing.Point(721, 77);
		textBox.Location = location;
		this.txtP_Id.Name = "txtP_Id";
		System.Windows.Forms.TextBox textBox2 = this.txtP_Id;
		size = new System.Drawing.Size(48, 20);
		textBox2.Size = size;
		this.txtP_Id.TabIndex = 33;
		this.txtP_Id.Visible = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(354, 80);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 32;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtTemplateName;
		location = new System.Drawing.Point(128, 51);
		textBox3.Location = location;
		this.txtTemplateName.MaxLength = 50;
		this.txtTemplateName.Name = "txtTemplateName";
		System.Windows.Forms.TextBox textBox4 = this.txtTemplateName;
		size = new System.Drawing.Size(185, 20);
		textBox4.Size = size;
		this.txtTemplateName.TabIndex = 24;
		this.txtTemplateName.Tag = "IsRequired";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		location = new System.Drawing.Point(425, 48);
		dateTimePicker.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		size = new System.Drawing.Size(175, 20);
		dateTimePicker2.Size = size;
		this.DateTimePicker1.TabIndex = 23;
		this.DateTimePicker1.Tag = "IsRequired";
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(425, 19);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(368, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 21;
		this.cboSupplier.Tag = "IsRequired";
		System.Windows.Forms.TextBox txtTempCode = this.TxtTempCode;
		location = new System.Drawing.Point(128, 25);
		txtTempCode.Location = location;
		this.TxtTempCode.MaxLength = 50;
		this.TxtTempCode.Name = "TxtTempCode";
		System.Windows.Forms.TextBox txtTempCode2 = this.TxtTempCode;
		size = new System.Drawing.Size(185, 20);
		txtTempCode2.Size = size;
		this.TxtTempCode.TabIndex = 5;
		this.TxtTempCode.Tag = "IsRequired";
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(2, 2);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(819, 446);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 6;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(811, 420);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Bonus/Tier Pricing Template";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 126);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(799, 288);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 24;
		this.GroupBox2.TabStop = false;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox5 = this.grpSearchLoader;
		location = new System.Drawing.Point(22, 19);
		groupBox5.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 223);
		groupBox6.Size = size;
		this.grpSearchLoader.TabIndex = 31;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button7 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button7.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button8 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button9.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button10 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 56);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(787, 226);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 23;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPage2.Controls.Add(this.GroupBox4);
		this.TabPage2.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(811, 420);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Records";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox4.Controls.Add(this.GridEX1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(3, 97);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(799, 317);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 25;
		this.GroupBox4.TabStop = false;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(6, 56);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(787, 255);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 23;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.dtpStartDate);
		this.GroupBox3.Controls.Add(this.btnSearch);
		this.GroupBox3.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox3.Controls.Add(this.cboSupplier1);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(3, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(802, 85);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 6;
		this.GroupBox3.TabStop = false;
		this.dtpStartDate.CausesValidation = false;
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStartDate;
		location = new System.Drawing.Point(423, 20);
		dateTimePicker3.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		this.dtpStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStartDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker4.Size = size;
		this.dtpStartDate.TabIndex = 29;
		System.Windows.Forms.Button button11 = this.btnSearch;
		location = new System.Drawing.Point(344, 47);
		button11.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button12 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button12.Size = size;
		this.btnSearch.TabIndex = 28;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.cboSupplier1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSupplier1;
		location = new System.Drawing.Point(128, 19);
		comboBox3.Location = location;
		this.cboSupplier1.Name = "cboSupplier1";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSupplier1;
		size = new System.Drawing.Size(185, 21);
		comboBox4.Size = size;
		this.cboSupplier1.TabIndex = 21;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(341, 25);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(55, 13);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Start Date";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(3, 25);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Supplier";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(3, 57);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(72, 13);
		label8.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Product Code";
		this.Panel1.AllowDrop = true;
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
		location = new System.Drawing.Point(0, 448);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(821, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(764, 4);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button14.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button15 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button17.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button20.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button21 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button23.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button24 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button26.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button27 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button27.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button29.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button30 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button32.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button33 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button33.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button34 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button35.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button36 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button37 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button38.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button39 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button39.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button40 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button41.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button42 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 204);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(787, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 24;
		this.UiCtrlGridBar1.TabStop = false;
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = true;
		this.txtProductCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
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
		Candela.uiCtrlProductCode obj = this.txtProductCode;
		location = new System.Drawing.Point(128, 77);
		obj.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
		this.txtProductCode.Price = 0.0;
		productControl.AllowHold = false;
		productControl.AllowiWeightBarCodeScanning = false;
		productControl.ApplyLineItemFilter = false;
		productControl.BarcodeType = "";
		productControl.batchNo = "";
		productControl.ClearAfterSelection = true;
		productControl.CombinitionCode = "";
		productControl.CombinitionID = 0;
		productControl.CombinitionName = "";
		productControl.ConFactor = 1.0;
		productControl.CostPrice = 0.0;
		productControl.CustomerBarCodeEnabled = false;
		productControl.EditMask = "";
		productControl.IsLoyaltyClubItem = false;
		productControl.IsNestedBarcode = false;
		productControl.IsNewRecord = false;
		productControl.IsOneLoadLineItem = false;
		productControl.IsUserDefine = false;
		productControl.IsWeightedBarcode = false;
		productControl.KeepFocus = true;
		productControl.LastSelectedLineItem = null;
		productControl.LastSelectedSKUID = 0L;
		productControl.LineItemID = 0;
		productControl.LineItemName = "";
		productControl.NestedBarcodeID = 0L;
		productControl.NestedBarcodePackQty = 0.0;
		productControl.NewMode = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl.SessionQty = 0.0;
		productControl.SizeCode = "";
		productControl.SizeID = 0;
		productControl.SizeName = "";
		productControl.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl.Stock = 0.0;
		productControl.SupplierID = "";
		productControl.Tag = "";
		productControl.Text = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProdControl = productControl;
		this.txtProductCode.ProductCode = "";
		this.txtProductCode.ProductCombinitionID = 0;
		this.txtProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductID = 0;
		this.txtProductCode.ProductItemID = 0;
		this.txtProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.Remarks = "";
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProductCode;
		size = new System.Drawing.Size(185, 20);
		obj2.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 26;
		this.txtProductCode.Tag = "IsRequired";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(787, 27);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 24;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
		this.UiCtrlProductCode1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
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
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(128, 50);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		productControl2.AllowHold = false;
		productControl2.AllowiWeightBarCodeScanning = false;
		productControl2.ApplyLineItemFilter = false;
		productControl2.BarcodeType = "";
		productControl2.batchNo = "";
		productControl2.ClearAfterSelection = true;
		productControl2.CombinitionCode = "";
		productControl2.CombinitionID = 0;
		productControl2.CombinitionName = "";
		productControl2.ConFactor = 1.0;
		productControl2.CostPrice = 0.0;
		productControl2.CustomerBarCodeEnabled = false;
		productControl2.EditMask = "";
		productControl2.IsLoyaltyClubItem = false;
		productControl2.IsNestedBarcode = false;
		productControl2.IsNewRecord = false;
		productControl2.IsOneLoadLineItem = false;
		productControl2.IsUserDefine = false;
		productControl2.IsWeightedBarcode = false;
		productControl2.KeepFocus = true;
		productControl2.LastSelectedLineItem = null;
		productControl2.LastSelectedSKUID = 0L;
		productControl2.LineItemID = 0;
		productControl2.LineItemName = "";
		productControl2.NestedBarcodeID = 0L;
		productControl2.NestedBarcodePackQty = 0.0;
		productControl2.NewMode = false;
		productControl2.OtherCode = null;
		productControl2.Price = 0.0;
		productControl2.ProductCode = "";
		productControl2.ProductCombinitionID = 0;
		productControl2.ProductID = 0;
		productControl2.ProductItemID = 0;
		productControl2.ProductName = "";
		productControl2.Qty = 0.0;
		productControl2.Remarks = "";
		productControl2.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl2.SessionQty = 0.0;
		productControl2.SizeCode = "";
		productControl2.SizeID = 0;
		productControl2.SizeName = "";
		productControl2.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl2.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl2.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl2.Stock = 0.0;
		productControl2.SupplierID = "";
		productControl2.Tag = "";
		productControl2.Text = "";
		productControl2.UsingForSessions = false;
		productControl2.VAT = 0.0;
		productControl2.VatType = "";
		productControl2.VatValue = 0.0;
		productControl2.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProdControl = productControl2;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(185, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 27;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(821, 503);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmBonusPricingTemplate";
		this.Text = "frmBonusPricingTemplate";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[3].Width = 150;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].Caption = "Technical Details";
			grdAllRecords.RootTable.Columns[4].Width = 200;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].Caption = "Conversion Factor";
			grdAllRecords.RootTable.Columns[9].Width = 150;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].Caption = "Reference Code";
			grdAllRecords.RootTable.Columns[13].Width = 150;
			grdAllRecords.RootTable.Columns[13].MaxLength = 50;
			grdAllRecords.RootTable.Columns[5].Caption = "Price";
			grdAllRecords.RootTable.Columns[5].Width = 100;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].Width = 100;
			grdAllRecords.RootTable.Columns[6].MaxLength = 10;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].Width = 100;
			grdAllRecords.RootTable.Columns[7].MaxLength = 10;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].Width = 150;
			grdAllRecords.RootTable.Columns[8].MaxLength = 10;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].Width = 100;
			grdAllRecords.RootTable.Columns[10].MaxLength = 8;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].Width = 100;
			grdAllRecords.RootTable.Columns[11].MaxLength = 8;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[12].Width = 100;
			grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[14].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[14].Width = 70;
			grdAllRecords.RootTable.Columns[14].Selectable = true;
			grdAllRecords.RootTable.Columns[14].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.EmptyRows = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
					GridEX1.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (GridEX1.Row > 0)
					{
						GridEX1.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (GridEX1.Row >= 0)
					{
						GridEX1.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					GridEX1.Row = GridEX1.RowCount - 1;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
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

	public void ApplyGridSettingsforSearch(string Condition = "")
	{
		try
		{
			GridEX1.RootTable.Columns[0].Visible = false;
			GridEX1.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[1].FormatString = "";
			GridEX1.RootTable.Columns[1].Width = 100;
			GridEX1.RootTable.Columns[2].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[3].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[3].FormatString = "";
			GridEX1.RootTable.Columns[3].Width = 100;
			GridEX1.RootTable.Columns[4].EditType = EditType.NoEdit;
			GridEX1.RootTable.Columns[4].Width = 100;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar2.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar2.btnExport.Enabled = true;
			}
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			if (mobjControlList["btnDelete"] == null)
			{
				btnDelete.Enabled = false;
			}
			else
			{
				btnDelete.Enabled = true;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				btnSave.Enabled = false;
				btnNew.Enabled = true;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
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

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes)
			{
				objDAL.Delete(txtP_Id.Text);
				ResetControls();
				GridEXRow currentRow = GridEX1.CurrentRow;
				if ((currentRow != null && currentRow.RowType == RowType.Record) ? true : false)
				{
					currentRow.Delete();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		try
		{
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all.Copy();
			cboSupplier1.DisplayMember = "Supplier Name";
			cboSupplier1.ValueMember = "Supplier ID";
			cboSupplier1.DataSource = all.Copy();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			objMaster.TemplateCode = TxtTempCode.Text;
			objMaster.SupplierId = Conversions.ToInteger(cboSupplier.SelectedValue);
			objMaster.StartDate = DateTimePicker1.Value.Date;
			objMaster.TemplateName = txtTemplateName.Text;
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			objDetailList = new List<PricingTemplateDetail>();
			foreach (DataRow row in dataTable.Rows)
			{
				PricingTemplateDetail pricingTemplateDetail = new PricingTemplateDetail();
				pricingTemplateDetail.ProductItemId = Conversions.ToInteger(row["ProductItemId"]);
				pricingTemplateDetail.MinQuantity = Conversions.ToInteger(row["MinQuantity"]);
				pricingTemplateDetail.MaxQuantity = Conversions.ToInteger(row["MaxQuantity"]);
				pricingTemplateDetail.DiscountPrice = Conversions.ToDouble(row["Cost Price Excluding GST"]);
				pricingTemplateDetail.Scheme = Conversions.ToInteger(row["Bonus"]);
				pricingTemplateDetail.FOC = Conversions.ToInteger(row["FOC"]);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["SupplierProductRefrenceCode"])))
				{
					pricingTemplateDetail.VendorCode = Conversions.ToString(row["SupplierProductRefrenceCode"]);
				}
				objDetailList.Add(pricingTemplateDetail);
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillModelforUpdate(string Condition = "")
	{
		try
		{
			objMaster.TemplateId = Conversions.ToInteger(txtP_Id.Text);
			objMaster.TemplateCode = TxtTempCode.Text;
			objMaster.SupplierId = Conversions.ToInteger(cboSupplier.SelectedValue);
			objMaster.StartDate = DateTimePicker1.Value;
			objMaster.TemplateName = txtTemplateName.Text;
			dt = (DataTable)grdAllRecords.DataSource;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Show((IWin32Window)(object)ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		try
		{
			if (dtpStartDate.Checked)
			{
				text = "tblTemplate.StartDate = '" + dtpStartDate.Value.Date.ToString("yyyy-MM-dd") + "'";
			}
			if (cboSupplier1.SelectedIndex > 0)
			{
				if (dtpStartDate.Checked)
				{
					text += " and ";
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblTemplate.SupplierId = ", cboSupplier1.SelectedValue), " "));
			}
			DataTable dataSource = (DataTable)objDAL.Search(text, UiCtrlProductCode1.ProductItemID);
			GridEX1.DataSource = dataSource;
			GridEX1.RetrieveStructure();
			ApplyGridSettingsforSearch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtTempCode.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtTempCode.Text, "", TextCompare: false) == 0))
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("ValidTemplateCode"));
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTemplateName.Text, string.Empty, TextCompare: false) == 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("ValidTemplateName"));
					result = false;
					return result;
				}
				if (cboSupplier.SelectedIndex == 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					result = false;
					return result;
				}
				if (grdAllRecords.RecordCount == 0)
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("loadaAtLeastOneItem"));
					result = false;
					return result;
				}
				if (cboSupplier.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
					cboSupplier.Focus();
					result = false;
					return result;
				}
				string strSql = " Select * from tblTemplate where TemplateCode = '" + TxtTempCode.Text.Trim().Replace("'", "''") + "' and Id <> " + txtP_Id.Text + " ";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("DuplicateTemplateCode"));
					result = false;
					return result;
				}
				string strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select * from tblTemplate where SupplierId = ", cboSupplier.SelectedValue), " And StartDate = '"), DateTimePicker1.Value.ToString("yyyy-MM-dd")), "'  and Id <> "), txtP_Id.Text), " "));
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
				if (dataRow2 != null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("ValidateSupplier"));
					result = false;
					return result;
				}
				string strSql3 = "Select * from tblTemplate where TemplateName = ' " + txtTemplateName.Text.Trim().Replace("'", "''") + " ' and Id <> " + txtP_Id.Text + "  ";
				DataRow dataRow3 = new DALReports().ReturnDataRow(strSql3);
				if (dataRow3 != null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("DuplicateTemplateName"));
					result = false;
					return result;
				}
				dt = (DataTable)grdAllRecords.DataSource;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				dataTable = dt.GetChanges(DataRowState.Added);
				dataTable2 = dt.GetChanges(DataRowState.Modified);
				dataTable3 = dt.GetChanges(DataRowState.Deleted);
				if (dataTable != null)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["MinQuantity"], 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["MaxQuantity"], 0, TextCompare: false))))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Minimum or Maximum quantity of the following product code is zero : ", row["ProductCode"]), " ")));
							result = false;
							return result;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["MinQuantity"], row["MaxQuantity"], TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Minimum quantity of following product code is greater than maximum quantity : ", row["ProductCode"]), "  ")));
							result = false;
							return result;
						}
					}
				}
				if (dataTable2 != null)
				{
					foreach (DataRow row2 in dataTable2.Rows)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["MinQuantity"], 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["MaxQuantity"], 0, TextCompare: false))))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Minimum or Maximum quantity of the following product code is zero : ", row2["ProductCode"]), " ")));
							result = false;
							return result;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row2["MinQuantity"], row2["MaxQuantity"], TextCompare: false))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Minimum quantity of following product code is greater than maximum quantity : ", row2["ProductCode"]), "  ")));
							result = false;
							return result;
						}
					}
				}
				foreach (DataRow row3 in dt.Rows)
				{
					if (row3.RowState == DataRowState.Deleted)
					{
						continue;
					}
					int num = Conversions.ToInteger(row3["ProductItemId"]);
					DataRow[] source = dt.Select("ProductItemID=" + Conversions.ToString(num) + " ");
					DataTable dataTable4 = source.CopyToDataTable();
					if (dataTable4.Rows.Count > 1)
					{
						int num2 = dataTable4.Rows.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							int num6 = num3;
							while (num6 < dataTable4.Rows.Count - 1)
							{
								if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLess(dataTable4.Rows[num6]["MinQuantity"], dataTable4.Rows[num6 + 1]["MinQuantity"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLess(dataTable4.Rows[num6]["MaxQuantity"], dataTable4.Rows[num6 + 1]["MinQuantity"], TextCompare: false))))
								{
									num6++;
									continue;
								}
								if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(dataTable4.Rows[num6]["MinQuantity"], dataTable4.Rows[num6 + 1]["MinQuantity"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(dataTable4.Rows[num6]["MinQuantity"], dataTable4.Rows[num6 + 1]["MaxQuantity"], TextCompare: false))))
								{
									num6++;
									continue;
								}
								ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Minimum or maximum quantities of the following product code are overlapping :  ", dataTable4.Rows[num6]["ProductCode"]), "   ")));
								result = false;
								return result;
							}
							num3++;
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SupplierProductRefrenceCode"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						DataRow[] array = dt.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID<>", row3["ProductItemId"]), " AND SupplierProductRefrenceCode='"), row3["SupplierProductRefrenceCode"].ToString().Replace("'", "''")), "'")));
						if (array.Length > 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Reference Code [" + row3["SupplierProductRefrenceCode"].ToString() + "] cannot be used against multiple products.");
							result = false;
							return result;
						}
						string strSql4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" Select P_Id from tblDetailTemplate inner join tblTemplate on tblTemplate.Id = tblDetailTemplate.P_Id where Vendor_Code = '" + row3["SupplierProductRefrenceCode"].ToString().Replace("'", "''"), "' and SupplierId = "), cboSupplier.SelectedValue), " and ProductItemId<>"), row3["ProductItemID"]), " "));
						DataRow dataRow5 = new DALReports().ReturnDataRow(strSql4);
						if (dataRow5 != null)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Reference Code [" + row3["SupplierProductRefrenceCode"].ToString() + "] is already defined against another product.");
							result = false;
							return result;
						}
					}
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

	public void ResetControls(string Condition = "")
	{
		try
		{
			txtP_Id.Text = Conversions.ToString(0);
			DataMode = global::Utility.Utility.EnumDataMode.New;
			cboSupplier.Enabled = true;
			txtProductCode.Text = string.Empty;
			TxtTempCode.Text = string.Empty;
			txtTemplateName.Text = string.Empty;
			DateTimePicker1.Value = CBOCollectionDAL.GetServerDateTime().Date;
			cboSupplier.SelectedIndex = 0;
			grdAllRecords.DataSource = null;
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			btnNew.Enabled = true;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
			TxtTempCode.Focus();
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
		//ILSpy generated this explicit interface implementation from .override directive in ResetControls
		this.ResetControls(Condition);
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender, DataRow dr = null)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(check, "False", TextCompare: false) == 0)
			{
				GetProductHelp(dr);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetProductHelp1()
	{
		try
		{
			UiCtrlProductCode1.txtProductCode.Text = UiCtrlProductCode1.ProductCode;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductHelp(DataRow dr = null)
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.UpdateData();
				dtProductHelp = (DataTable)grdAllRecords.DataSource;
			}
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (dtProductHelp.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("Id", typeof(int));
				dtProductHelp.Columns.Add(column);
				DataColumn column2 = new DataColumn("ProductItemID", typeof(int));
				dtProductHelp.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ProductCode", typeof(string));
				dtProductHelp.Columns.Add(column3);
				DataColumn column4 = new DataColumn("ProductName", typeof(string));
				dtProductHelp.Columns.Add(column4);
				DataColumn column5 = new DataColumn("TechnicalDetails", typeof(string));
				dtProductHelp.Columns.Add(column5);
				DataColumn column6 = new DataColumn("Price", typeof(double));
				dtProductHelp.Columns.Add(column6);
				DataColumn column7 = new DataColumn("MinQuantity", typeof(double));
				dtProductHelp.Columns.Add(column7);
				DataColumn column8 = new DataColumn("MaxQuantity", typeof(double));
				dtProductHelp.Columns.Add(column8);
				DataColumn column9 = new DataColumn("Cost Price Excluding GST", typeof(double));
				dtProductHelp.Columns.Add(column9);
				DataColumn column10 = new DataColumn("ConversionFactor", typeof(double));
				dtProductHelp.Columns.Add(column10);
				DataColumn column11 = new DataColumn("Sampling", typeof(double));
				dtProductHelp.Columns.Add(column11);
				DataColumn column12 = new DataColumn("Bonus", typeof(double));
				dtProductHelp.Columns.Add(column12);
				DataColumn column13 = new DataColumn("FOC", typeof(double));
				dtProductHelp.Columns.Add(column13);
				DataColumn column14 = new DataColumn("SupplierProductRefrenceCode", typeof(string));
				dtProductHelp.Columns.Add(column14);
				DataColumn column15 = new DataColumn("Delete", typeof(string));
				dtProductHelp.Columns.Add(column15);
			}
			DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(txtProductCode.ProductItemID) + "");
			int count = dtProductHelp.Rows.Count;
			StringBuilder stringBuilder = new StringBuilder();
			DataRow productDetails = objDAL.getProductDetails(txtProductCode.ProductItemID);
			double num = Math.Round(0.0, global::Utility.Utility.gintQtyRound);
			DataRow dataRow = dtProductHelp.NewRow();
			dataRow["Id"] = 0;
			dataRow["ProductName"] = txtProductCode.ProductName;
			dataRow["TechnicalDetails"] = RuntimeHelpers.GetObjectValue(productDetails[0]);
			dataRow["ProductItemID"] = txtProductCode.ProductItemID;
			dataRow["ProductCode"] = txtProductCode.ProductCode;
			dataRow["Price"] = objDAL.getPrice(txtProductCode.ProductItemID);
			if (dr != null)
			{
				int num2 = 1;
				int num3;
				int num4;
				do
				{
					if (Information.IsDBNull(dr[num2].ToString().Trim()) | string.IsNullOrEmpty(dr[num2].ToString().Trim()))
					{
						dr[num2] = 0;
					}
					num2 = checked(num2 + 1);
					num3 = num2;
					num4 = 8;
				}
				while (num3 <= num4);
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dr[3])) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dr[4])) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dr[5])) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dr[7])) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(dr[8])))
				{
					if ((dr[3].ToString().Length < 11) & (dr[4].ToString().Length < 11) & (dr[5].ToString().Length < 11) & (dr[7].ToString().Length < 11) & (dr[8].ToString().Length < 11))
					{
						dataRow["MaxQuantity"] = RuntimeHelpers.GetObjectValue(dr[4]);
						dataRow["MinQuantity"] = RuntimeHelpers.GetObjectValue(dr[3]);
						dataRow["ConversionFactor"] = txtProductCode.ConFactor;
						dataRow["Cost Price Excluding GST"] = RuntimeHelpers.GetObjectValue(dr[5]);
						dataRow["Sampling"] = 0;
						dataRow["Bonus"] = RuntimeHelpers.GetObjectValue(dr[7]);
						dataRow["FOC"] = RuntimeHelpers.GetObjectValue(dr[8]);
						dataRow["SupplierProductRefrenceCode"] = dr[9].ToString();
						dtProductHelp.Rows.InsertAt(dataRow, 0);
					}
					else
					{
						stringBuilder.AppendLine(dr[0].ToString() + "   Quantity and cost can not be consist of more than 10 digits.");
					}
				}
				else
				{
					stringBuilder.AppendLine(dr[0].ToString() + "   Quantity and cost can only be consist of decimal values.");
				}
			}
			else if (dr == null)
			{
				dataRow["Cost Price Excluding GST"] = 0;
				dataRow["MaxQuantity"] = 0;
				dataRow["MinQuantity"] = 0;
				dataRow["ConversionFactor"] = txtProductCode.ConFactor;
				dataRow["Sampling"] = 0;
				dataRow["Bonus"] = 0;
				dataRow["FOC"] = 0;
				dataRow["SupplierProductRefrenceCode"] = txtProductCode.OtherCode;
				dtProductHelp.Rows.InsertAt(dataRow, 0);
			}
			if (dtProductHelp != null)
			{
				dtProductHelp.Columns[12].Expression = "([Bonus]+[Sampling])";
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
			{
				StreamWriter streamWriter;
				if (!File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
				}
				else
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
					streamWriter.Write("");
				}
				streamWriter.Write(stringBuilder.ToString());
				streamWriter.Flush();
				streamWriter.Close();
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
			dtProductHelp = null;
		}
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate())
			{
				FillModel();
				objDAL.Save(objMaster, objDetailList);
				ResetControls();
			}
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate())
			{
				FillModelforUpdate();
				objDAL.Update(objMaster, dt);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				ResetControls();
				dt = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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
			throw ex2;
		}
	}

	private void frmBonusPricingTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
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
			chkHoldProduct.Checked = result;
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			ResetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				Save();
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlProductCode1.txtProductCode.Text, "", TextCompare: false) == 0)
			{
				UiCtrlProductCode1.ProductItemID = 0;
			}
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

	private void GridEX1_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			TabControl1.SelectedIndex = 0;
			ResetControls();
			DataMode = global::Utility.Utility.EnumDataMode.Edit;
			cboSupplier.Enabled = false;
			txtP_Id.Text = GridEX1.GetRow().Cells[0].Text;
			TxtTempCode.Text = GridEX1.GetRow().Cells[1].Text;
			txtTemplateName.Text = GridEX1.GetRow().Cells[2].Text;
			cboSupplier.Text = GridEX1.GetRow().Cells[3].Text;
			DateTimePicker1.Value = Conversions.ToDate(GridEX1.GetRow().Cells[4].Text);
			int num = Conversions.ToInteger(GridEX1.GetRow().Cells[0].Text);
			string text = "Select id,ProductItemId,tbldefProducts.Product_code As ProductCode,tbldefProducts.item_name As ProductName,tbldefProducts.Technical_details AS TechnicalDetails,tblProductItem.Avg_Cost_Price As Price,MinQuantity,MaxQuantity, DiscountPrice As [Cost Price Excluding GST], case when (isnull(tblDefProducts.Pur_Con_factor,0)=0) then 1 else tblDefProducts.Pur_Con_factor end AS ConversionFactor,Sampling,Scheme As Bonus,FOC,Vendor_Code AS SupplierProductRefrenceCode,'' As [Delete]  from tblDetailTemplate inner join tblProductItem On tblProductItem.Product_Item_ID = tblDetailTemplate.ProductItemId  inner join tbldefProducts on   tblProductItem.product_id = tbldefProducts.product_Id where P_Id = " + Conversions.ToString(num) + " ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text.ToString());
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			if (dataTable != null)
			{
				dataTable.Columns[12].Expression = "([Bonus]+[Sampling])";
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabControl1.SelectedIndex == 0)
			{
				btnLast.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnNew.Enabled = true;
				ApplySecurity(DataMode);
			}
			else
			{
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
				btnNew.Enabled = false;
				btnLast.Enabled = true;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnFirst.Enabled = true;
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				Update();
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

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			Delete();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			string text = Conversions.ToString(UiCtrlProductCode1.ProductItemID);
			UiCtrlProductCode1.txtProductCode.Text = UiCtrlProductCode1.ProductCode;
			GetProductHelp1();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			ResetControls();
			ApplySecurity(DataMode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void IsValidProduct(DataTable dt)
	{
		checked
		{
			try
			{
				DataRow productDetails = objDAL.getProductDetails(txtProductCode.ProductItemID);
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if (dataTable == null)
				{
					dataTable = new DataTable();
					DataColumn column = new DataColumn("Id", typeof(int));
					dataTable.Columns.Add(column);
					DataColumn column2 = new DataColumn("ProductItemID", typeof(string));
					dataTable.Columns.Add(column2);
					DataColumn column3 = new DataColumn("ProductCode", typeof(string));
					dataTable.Columns.Add(column3);
					DataColumn column4 = new DataColumn("ProductName", typeof(string));
					dataTable.Columns.Add(column4);
					DataColumn column5 = new DataColumn("TechnicalDetails", typeof(string));
					dataTable.Columns.Add(column5);
					DataColumn column6 = new DataColumn("Price", typeof(double));
					dataTable.Columns.Add(column6);
					DataColumn column7 = new DataColumn("MinQuantity", typeof(double));
					dataTable.Columns.Add(column7);
					DataColumn column8 = new DataColumn("MaxQuantity", typeof(double));
					dataTable.Columns.Add(column8);
					DataColumn column9 = new DataColumn("Cost Price Excluding GST", typeof(double));
					dataTable.Columns.Add(column9);
					DataColumn column10 = new DataColumn("ConversionFactor", typeof(double));
					dataTable.Columns.Add(column10);
					DataColumn column11 = new DataColumn("Sampling", typeof(double));
					dataTable.Columns.Add(column11);
					DataColumn column12 = new DataColumn("Bonus", typeof(double));
					dataTable.Columns.Add(column12);
					DataColumn column13 = new DataColumn("FOC", typeof(double));
					dataTable.Columns.Add(column13);
					DataColumn column14 = new DataColumn("SupplierProductRefrenceCode", typeof(string));
					dataTable.Columns.Add(column14);
					DataColumn column15 = new DataColumn("Delete", typeof(string));
					dataTable.Columns.Add(column15);
				}
				int num = dt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["Id"] = 0;
					dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][2]);
					dataRow["TechnicalDetails"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][3]);
					dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][0]);
					dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][1]);
					dataRow["Price"] = 0;
					dataRow["Cost Price Excluding GST"] = 0;
					dataRow["MaxQuantity"] = 0;
					dataRow["MinQuantity"] = 0;
					dataRow["ConversionFactor"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][4]);
					dataRow["Sampling"] = 0;
					dataRow["Bonus"] = 0;
					dataRow["FOC"] = 0;
					dataRow["SupplierProductRefrenceCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num2][5]);
					dataTable.Rows.Add(dataRow);
					num2++;
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				if (dataTable != null)
				{
					dataTable.Columns[12].Expression = "([Bonus]+[Sampling])";
				}
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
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

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("Loading Products......", this);
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			string strSql = "SELECT     tblProductItem.product_item_id as productItemId,case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as ProductCode,tblDefProducts.item_name as ProductName,tblDefProducts.Technical_details,tblDefProducts.Pur_Con_factor,tblDefProducts.Other_Code,'' as [Delete]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFound"));
				return;
			}
			IsValidProduct(dataTable);
			UiCtrlGridBar1.txtGridTitle.Text = "";
			waitCursor = Cursors.Arrow;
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

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBonusPricingTemplate_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.PerformClick();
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
					ResetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			if (OpenFileDialog1.FileName.Contains(".txt"))
			{
				if (File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
				{
					File.Delete(Application.StartupPath + "\\BonusPricingTemplate.txt");
				}
				GetTextFileData();
			}
			else
			{
				proReadExcelFile();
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

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
			{
				return;
			}
			empty2 = OpenFileDialog1.FileName;
			empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
			oleDbConnection = new OleDbConnection(empty);
			oleDbConnection.Open();
			DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
			string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
			DataTable dataTable = new DataTable("Product");
			oleDbDataAdapter.Fill(dataTable);
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			txtProductCode.IsNewRecord = true;
			foreach (DataRow row in dataTable.Rows)
			{
				txtProductCode.txtProductCode.Text = row[0].ToString();
				check = "True";
				txtProductCode.txtProductCode_Validating(null, null);
				check = "False";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(row[0].ToString(), "'", "''") + "'  ");
				if (filterDataFromDataTable.Count > 0)
				{
					txtProductCode_GetProduct(txtProductCode, row);
				}
				else
				{
					stringBuilder.AppendLine(row[0].ToString() + "   Invalid Product Code.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			txtProductCode.IsNewRecord = false;
			txtProductCode.txtProductCode.Text = "";
			if (File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
			{
				string left = File.ReadAllText(Application.StartupPath + "\\BonusPricingTemplate.txt");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
				{
					MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\BonusPricingTemplate.txt");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdAllRecords.ClearStructure();
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet == null)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables["MyDataTable"];
			StringBuilder stringBuilder = new StringBuilder();
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			txtProductCode.IsNewRecord = true;
			foreach (DataRow row in dataTable.Rows)
			{
				txtProductCode.txtProductCode.Text = row[0].ToString();
				check = "True";
				txtProductCode.txtProductCode_Validating(null, null);
				check = "False";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[product code] = '" + Strings.Replace(row[0].ToString().Trim(), "'", "''") + "'  ");
				if (filterDataFromDataTable.Count > 0)
				{
					txtProductCode_GetProduct(txtProductCode, row);
				}
				else
				{
					stringBuilder.AppendLine(row[0].ToString() + "   Invalid Product Code.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\BonusPricingTemplate.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
			}
			txtProductCode.IsNewRecord = false;
			txtProductCode.txtProductCode.Text = "";
			if (File.Exists(Application.StartupPath + "\\BonusPricingTemplate.txt"))
			{
				string left = File.ReadAllText(Application.StartupPath + "\\BonusPricingTemplate.txt");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
				{
					MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\BonusPricingTemplate.txt");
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
			Cursor = Cursors.Arrow;
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Columns sequence for product loader file");
		stringBuilder.AppendLine("1.  Product Code       2.   Product Name            3.  Technical Details");
		stringBuilder.AppendLine("4.  Min Quantity            5.  Max Quantity 6.  Cost Price Excluding GST");
		stringBuilder.AppendLine("7.  Conversion Factor    8.   Bonus     9.  FOC   10.  Reference Code");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 250);
		Help.ShowPopup(button, caption, location);
	}
}
