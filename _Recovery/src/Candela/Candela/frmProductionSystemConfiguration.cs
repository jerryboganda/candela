using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductionSystemConfiguration : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSystemConfiguration")]
	private TabControl _TabSystemConfiguration;

	[AccessedThroughProperty("TabPgProcessExpenses")]
	private TabPage _TabPgProcessExpenses;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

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

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbDecimalPointsInQty")]
	private ComboBox _cmbDecimalPointsInQty;

	[AccessedThroughProperty("cmbDecimalPointsInValue")]
	private ComboBox _cmbDecimalPointsInValue;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkMaterialIssueVariance")]
	private CheckBox _chkMaterialIssueVariance;

	[AccessedThroughProperty("chkPartialIssuance")]
	private CheckBox _chkPartialIssuance;

	[AccessedThroughProperty("chkPartialTransfer")]
	private CheckBox _chkPartialTransfer;

	[AccessedThroughProperty("chkAutoReceiveGTN")]
	private CheckBox _chkAutoReceiveGTN;

	[AccessedThroughProperty("chkMIBeforeGTNReceive")]
	private CheckBox _chkMIBeforeGTNReceive;

	[AccessedThroughProperty("chkMultipleDeptSelectionOnMI")]
	private CheckBox _chkMultipleDeptSelectionOnMI;

	[AccessedThroughProperty("cmbSuppliers")]
	private ComboBox _cmbSuppliers;

	[AccessedThroughProperty("lblSuppliers")]
	private Label _lblSuppliers;

	[AccessedThroughProperty("chkAllowDecimalWOQty")]
	private CheckBox _chkAllowDecimalWOQty;

	[AccessedThroughProperty("showUOM")]
	private CheckBox _showUOM;

	[AccessedThroughProperty("applyRoundingOnMI")]
	private CheckBox _applyRoundingOnMI;

	[AccessedThroughProperty("LblWarehouse")]
	private Label _LblWarehouse;

	[AccessedThroughProperty("cmbWarehouse")]
	private ComboBox _cmbWarehouse;

	[AccessedThroughProperty("grpWarehouse")]
	private GroupBox _grpWarehouse;

	[AccessedThroughProperty("optRestrictwarehouse")]
	private RadioButton _optRestrictwarehouse;

	[AccessedThroughProperty("optDefaultWarehouse")]
	private RadioButton _optDefaultWarehouse;

	[AccessedThroughProperty("grpSupplierConfiguration")]
	private GroupBox _grpSupplierConfiguration;

	[AccessedThroughProperty("optRestrictSupplier")]
	private RadioButton _optRestrictSupplier;

	[AccessedThroughProperty("optDefaultSupplier")]
	private RadioButton _optDefaultSupplier;

	[AccessedThroughProperty("lblProductionSupp")]
	private Label _lblProductionSupp;

	[AccessedThroughProperty("cmbSupp")]
	private ComboBox _cmbSupp;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("ChkShowRetailPriceOnSTR")]
	private CheckBox _ChkShowRetailPriceOnSTR;

	[AccessedThroughProperty("chkShowColorColumnOnRecordTab")]
	private CheckBox _chkShowColorColumnOnRecordTab;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("chkboxShowWorkOrderOnAnalysisReport")]
	private CheckBox _chkboxShowWorkOrderOnAnalysisReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lstDepartments")]
	private uiListControl _lstDepartments;

	[AccessedThroughProperty("GroupBox46")]
	private GroupBox _GroupBox46;

	[AccessedThroughProperty("btnBrowseReportExportPath")]
	private Button _btnBrowseReportExportPath;

	[AccessedThroughProperty("txtReportExportPath")]
	private TextBox _txtReportExportPath;

	[AccessedThroughProperty("dlgBrowseReportExportPath")]
	private FolderBrowserDialog _dlgBrowseReportExportPath;

	[AccessedThroughProperty("lstDeptForGMR")]
	private uiListControl _lstDeptForGMR;

	[AccessedThroughProperty("ChkShowPaymentModeonGTN")]
	private CheckBox _ChkShowPaymentModeonGTN;

	private NameValueCollection mobjControlList;

	private ProductionConfiguration objProdConfg;

	private ProductionConfigurationDAL objDAL;

	private ArrayList objModelArray;

	internal virtual TabControl TabSystemConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSystemConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSystemConfiguration = value;
		}
	}

	internal virtual TabPage TabPgProcessExpenses
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProcessExpenses;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProcessExpenses = value;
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

	internal virtual ComboBox cmbDecimalPointsInQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDecimalPointsInQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDecimalPointsInQty = value;
		}
	}

	internal virtual ComboBox cmbDecimalPointsInValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDecimalPointsInValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDecimalPointsInValue = value;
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

	internal virtual CheckBox chkMaterialIssueVariance
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMaterialIssueVariance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMaterialIssueVariance = value;
		}
	}

	internal virtual CheckBox chkPartialIssuance
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPartialIssuance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPartialIssuance = value;
		}
	}

	internal virtual CheckBox chkPartialTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPartialTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPartialTransfer = value;
		}
	}

	internal virtual CheckBox chkAutoReceiveGTN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAutoReceiveGTN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAutoReceiveGTN = value;
		}
	}

	internal virtual CheckBox chkMIBeforeGTNReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMIBeforeGTNReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMIBeforeGTNReceive = value;
		}
	}

	internal virtual CheckBox chkMultipleDeptSelectionOnMI
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMultipleDeptSelectionOnMI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMultipleDeptSelectionOnMI = value;
		}
	}

	internal virtual ComboBox cmbSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSuppliers = value;
		}
	}

	internal virtual Label lblSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSuppliers = value;
		}
	}

	internal virtual CheckBox chkAllowDecimalWOQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowDecimalWOQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowDecimalWOQty = value;
		}
	}

	internal virtual CheckBox showUOM
	{
		[DebuggerNonUserCode]
		get
		{
			return _showUOM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_showUOM = value;
		}
	}

	internal virtual CheckBox applyRoundingOnMI
	{
		[DebuggerNonUserCode]
		get
		{
			return _applyRoundingOnMI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_applyRoundingOnMI = value;
		}
	}

	internal virtual Label LblWarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblWarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblWarehouse = value;
		}
	}

	internal virtual ComboBox cmbWarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWarehouse = value;
		}
	}

	internal virtual GroupBox grpWarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWarehouse = value;
		}
	}

	internal virtual RadioButton optRestrictwarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRestrictwarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRestrictwarehouse = value;
		}
	}

	internal virtual RadioButton optDefaultWarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDefaultWarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDefaultWarehouse = value;
		}
	}

	internal virtual GroupBox grpSupplierConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSupplierConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSupplierConfiguration = value;
		}
	}

	internal virtual RadioButton optRestrictSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRestrictSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRestrictSupplier = value;
		}
	}

	internal virtual RadioButton optDefaultSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDefaultSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDefaultSupplier = value;
		}
	}

	internal virtual Label lblProductionSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductionSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductionSupp = value;
		}
	}

	internal virtual ComboBox cmbSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSupp = value;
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

	internal virtual CheckBox ChkShowRetailPriceOnSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkShowRetailPriceOnSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkShowRetailPriceOnSTR = value;
		}
	}

	internal virtual CheckBox chkShowColorColumnOnRecordTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowColorColumnOnRecordTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowColorColumnOnRecordTab = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual CheckBox chkboxShowWorkOrderOnAnalysisReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkboxShowWorkOrderOnAnalysisReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkboxShowWorkOrderOnAnalysisReport = value;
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

	internal virtual uiListControl lstDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDepartments = value;
		}
	}

	internal virtual GroupBox GroupBox46
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox46 = value;
		}
	}

	internal virtual Button btnBrowseReportExportPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowseReportExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowseReportExportPath_Click;
			if (_btnBrowseReportExportPath != null)
			{
				_btnBrowseReportExportPath.Click -= value2;
			}
			_btnBrowseReportExportPath = value;
			if (_btnBrowseReportExportPath != null)
			{
				_btnBrowseReportExportPath.Click += value2;
			}
		}
	}

	internal virtual TextBox txtReportExportPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReportExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReportExportPath = value;
		}
	}

	internal virtual FolderBrowserDialog dlgBrowseReportExportPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgBrowseReportExportPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlgBrowseReportExportPath = value;
		}
	}

	internal virtual uiListControl lstDeptForGMR
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDeptForGMR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDeptForGMR = value;
		}
	}

	internal virtual CheckBox ChkShowPaymentModeonGTN
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkShowPaymentModeonGTN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkShowPaymentModeonGTN = value;
		}
	}

	public frmProductionSystemConfiguration()
	{
		base.Load += frmProductionSystemConfiguration_Load;
		base.KeyDown += frmProductionSystemConfiguration_KeyDown;
		__ENCAddToList(this);
		objProdConfg = new ProductionConfiguration();
		objDAL = new ProductionConfigurationDAL();
		objModelArray = new ArrayList();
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
		this.TabSystemConfiguration = new System.Windows.Forms.TabControl();
		this.TabPgProcessExpenses = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ChkShowPaymentModeonGTN = new System.Windows.Forms.CheckBox();
		this.GroupBox46 = new System.Windows.Forms.GroupBox();
		this.btnBrowseReportExportPath = new System.Windows.Forms.Button();
		this.txtReportExportPath = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lstDeptForGMR = new Candela.uiListControl();
		this.lstDepartments = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ChkShowRetailPriceOnSTR = new System.Windows.Forms.CheckBox();
		this.grpSupplierConfiguration = new System.Windows.Forms.GroupBox();
		this.lblProductionSupp = new System.Windows.Forms.Label();
		this.cmbSupp = new System.Windows.Forms.ComboBox();
		this.optRestrictSupplier = new System.Windows.Forms.RadioButton();
		this.optDefaultSupplier = new System.Windows.Forms.RadioButton();
		this.grpWarehouse = new System.Windows.Forms.GroupBox();
		this.optRestrictwarehouse = new System.Windows.Forms.RadioButton();
		this.cmbWarehouse = new System.Windows.Forms.ComboBox();
		this.LblWarehouse = new System.Windows.Forms.Label();
		this.optDefaultWarehouse = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkboxShowWorkOrderOnAnalysisReport = new System.Windows.Forms.CheckBox();
		this.chkShowColorColumnOnRecordTab = new System.Windows.Forms.CheckBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.applyRoundingOnMI = new System.Windows.Forms.CheckBox();
		this.showUOM = new System.Windows.Forms.CheckBox();
		this.chkAllowDecimalWOQty = new System.Windows.Forms.CheckBox();
		this.cmbSuppliers = new System.Windows.Forms.ComboBox();
		this.lblSuppliers = new System.Windows.Forms.Label();
		this.chkMultipleDeptSelectionOnMI = new System.Windows.Forms.CheckBox();
		this.chkMIBeforeGTNReceive = new System.Windows.Forms.CheckBox();
		this.chkPartialIssuance = new System.Windows.Forms.CheckBox();
		this.chkPartialTransfer = new System.Windows.Forms.CheckBox();
		this.chkAutoReceiveGTN = new System.Windows.Forms.CheckBox();
		this.chkMaterialIssueVariance = new System.Windows.Forms.CheckBox();
		this.cmbDecimalPointsInQty = new System.Windows.Forms.ComboBox();
		this.cmbDecimalPointsInValue = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.dlgBrowseReportExportPath = new System.Windows.Forms.FolderBrowserDialog();
		this.TabSystemConfiguration.SuspendLayout();
		this.TabPgProcessExpenses.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox46.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpSupplierConfiguration.SuspendLayout();
		this.grpWarehouse.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSystemConfiguration.Controls.Add(this.TabPgProcessExpenses);
		System.Windows.Forms.TabControl tabSystemConfiguration = this.TabSystemConfiguration;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSystemConfiguration.Location = location;
		System.Windows.Forms.TabControl tabSystemConfiguration2 = this.TabSystemConfiguration;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSystemConfiguration2.Margin = margin;
		this.TabSystemConfiguration.Name = "TabSystemConfiguration";
		System.Windows.Forms.TabControl tabSystemConfiguration3 = this.TabSystemConfiguration;
		location = new System.Drawing.Point(0, 0);
		tabSystemConfiguration3.Padding = location;
		this.TabSystemConfiguration.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSystemConfiguration4 = this.TabSystemConfiguration;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabSystemConfiguration4.Size = size;
		this.TabSystemConfiguration.TabIndex = 0;
		this.TabPgProcessExpenses.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgProcessExpenses = this.TabPgProcessExpenses;
		location = new System.Drawing.Point(4, 22);
		tabPgProcessExpenses.Location = location;
		System.Windows.Forms.TabPage tabPgProcessExpenses2 = this.TabPgProcessExpenses;
		margin = new System.Windows.Forms.Padding(0);
		tabPgProcessExpenses2.Margin = margin;
		this.TabPgProcessExpenses.Name = "TabPgProcessExpenses";
		System.Windows.Forms.TabPage tabPgProcessExpenses3 = this.TabPgProcessExpenses;
		size = new System.Drawing.Size(1020, 530);
		tabPgProcessExpenses3.Size = size;
		this.TabPgProcessExpenses.TabIndex = 0;
		this.TabPgProcessExpenses.Text = "Production Configuration";
		this.TabPgProcessExpenses.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.ChkShowPaymentModeonGTN);
		this.GroupBox1.Controls.Add(this.GroupBox46);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.grpSupplierConfiguration);
		this.GroupBox1.Controls.Add(this.grpWarehouse);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.ChkShowPaymentModeonGTN.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkShowPaymentModeonGTN = this.ChkShowPaymentModeonGTN;
		location = new System.Drawing.Point(692, 80);
		chkShowPaymentModeonGTN.Location = location;
		this.ChkShowPaymentModeonGTN.Name = "ChkShowPaymentModeonGTN";
		System.Windows.Forms.CheckBox chkShowPaymentModeonGTN2 = this.ChkShowPaymentModeonGTN;
		size = new System.Drawing.Size(227, 27);
		chkShowPaymentModeonGTN2.Size = size;
		this.ChkShowPaymentModeonGTN.TabIndex = 109;
		this.ChkShowPaymentModeonGTN.Tag = "ShowPaymentModeonGTN";
		this.ChkShowPaymentModeonGTN.Text = "Show Payment Mode on GTN";
		this.ChkShowPaymentModeonGTN.UseVisualStyleBackColor = true;
		this.GroupBox46.Controls.Add(this.btnBrowseReportExportPath);
		this.GroupBox46.Controls.Add(this.txtReportExportPath);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox46;
		location = new System.Drawing.Point(692, 21);
		groupBox3.Location = location;
		this.GroupBox46.Name = "GroupBox46";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox46;
		size = new System.Drawing.Size(306, 51);
		groupBox4.Size = size;
		this.GroupBox46.TabIndex = 107;
		this.GroupBox46.TabStop = false;
		this.GroupBox46.Text = "Report Export Path";
		System.Windows.Forms.Button button = this.btnBrowseReportExportPath;
		location = new System.Drawing.Point(237, 19);
		button.Location = location;
		this.btnBrowseReportExportPath.Name = "btnBrowseReportExportPath";
		System.Windows.Forms.Button button2 = this.btnBrowseReportExportPath;
		size = new System.Drawing.Size(65, 23);
		button2.Size = size;
		this.btnBrowseReportExportPath.TabIndex = 1;
		this.btnBrowseReportExportPath.Text = "Browse";
		this.btnBrowseReportExportPath.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtReportExportPath;
		location = new System.Drawing.Point(5, 21);
		textBox.Location = location;
		this.txtReportExportPath.Name = "txtReportExportPath";
		this.txtReportExportPath.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtReportExportPath;
		size = new System.Drawing.Size(222, 20);
		textBox2.Size = size;
		this.txtReportExportPath.TabIndex = 0;
		this.txtReportExportPath.Tag = "ReportExportPath";
		this.GroupBox4.Controls.Add(this.lstDeptForGMR);
		this.GroupBox4.Controls.Add(this.lstDepartments);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(428, 273);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(491, 242);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 36;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Department Configurations";
		this.lstDeptForGMR.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDeptForGMR.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDeptForGMR.BackColor = System.Drawing.Color.Transparent;
		this.lstDeptForGMR.disableWhenChecked = false;
		this.lstDeptForGMR.HeadingLabelName = null;
		this.lstDeptForGMR.HeadingText = "Departmetns For GMR (P-13)";
		Candela.uiListControl obj = this.lstDeptForGMR;
		location = new System.Drawing.Point(10, 19);
		obj.Location = location;
		this.lstDeptForGMR.Name = "lstDeptForGMR";
		this.lstDeptForGMR.ShopOwnerID = null;
		this.lstDeptForGMR.ShowAddNewButton = false;
		this.lstDeptForGMR.ShowFilterButton = true;
		this.lstDeptForGMR.ShowInverse = true;
		this.lstDeptForGMR.ShowMagnifierButton = false;
		this.lstDeptForGMR.ShowNoCheck = false;
		this.lstDeptForGMR.ShowResetAllButton = false;
		this.lstDeptForGMR.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstDeptForGMR;
		size = new System.Drawing.Size(232, 211);
		obj2.Size = size;
		this.lstDeptForGMR.TabIndex = 36;
		this.lstDeptForGMR.Tag = "ConfiguredDepartmentsGMR";
		this.lstDeptForGMR.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstDepartments.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDepartments.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDepartments.BackColor = System.Drawing.Color.Transparent;
		this.lstDepartments.disableWhenChecked = false;
		this.lstDepartments.HeadingLabelName = null;
		this.lstDepartments.HeadingText = "Departmetns For DPR (P-14)";
		Candela.uiListControl obj3 = this.lstDepartments;
		location = new System.Drawing.Point(248, 19);
		obj3.Location = location;
		this.lstDepartments.Name = "lstDepartments";
		this.lstDepartments.ShopOwnerID = null;
		this.lstDepartments.ShowAddNewButton = false;
		this.lstDepartments.ShowFilterButton = true;
		this.lstDepartments.ShowInverse = true;
		this.lstDepartments.ShowMagnifierButton = false;
		this.lstDepartments.ShowNoCheck = false;
		this.lstDepartments.ShowResetAllButton = false;
		this.lstDepartments.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstDepartments;
		size = new System.Drawing.Size(232, 211);
		obj4.Size = size;
		this.lstDepartments.TabIndex = 35;
		this.lstDepartments.Tag = "ConfiguredDepartments";
		this.lstDepartments.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox3.Controls.Add(this.ChkShowRetailPriceOnSTR);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(428, 202);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(249, 64);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 34;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "STR Configurations";
		this.ChkShowRetailPriceOnSTR.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkShowRetailPriceOnSTR = this.ChkShowRetailPriceOnSTR;
		location = new System.Drawing.Point(10, 17);
		chkShowRetailPriceOnSTR.Location = location;
		this.ChkShowRetailPriceOnSTR.Name = "ChkShowRetailPriceOnSTR";
		System.Windows.Forms.CheckBox chkShowRetailPriceOnSTR2 = this.ChkShowRetailPriceOnSTR;
		size = new System.Drawing.Size(212, 33);
		chkShowRetailPriceOnSTR2.Size = size;
		this.ChkShowRetailPriceOnSTR.TabIndex = 35;
		this.ChkShowRetailPriceOnSTR.Tag = "ShowRetailPriceOnSTR";
		this.ChkShowRetailPriceOnSTR.Text = "Show Retail Price On STR";
		this.ChkShowRetailPriceOnSTR.UseVisualStyleBackColor = true;
		this.grpSupplierConfiguration.BackColor = System.Drawing.SystemColors.Control;
		this.grpSupplierConfiguration.Controls.Add(this.lblProductionSupp);
		this.grpSupplierConfiguration.Controls.Add(this.cmbSupp);
		this.grpSupplierConfiguration.Controls.Add(this.optRestrictSupplier);
		this.grpSupplierConfiguration.Controls.Add(this.optDefaultSupplier);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSupplierConfiguration;
		location = new System.Drawing.Point(428, 110);
		groupBox9.Location = location;
		this.grpSupplierConfiguration.Name = "grpSupplierConfiguration";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSupplierConfiguration;
		size = new System.Drawing.Size(249, 86);
		groupBox10.Size = size;
		this.grpSupplierConfiguration.TabIndex = 31;
		this.grpSupplierConfiguration.TabStop = false;
		this.grpSupplierConfiguration.Text = "Supplier Configuration";
		this.lblProductionSupp.AutoSize = true;
		System.Windows.Forms.Label label = this.lblProductionSupp;
		location = new System.Drawing.Point(12, 25);
		label.Location = location;
		this.lblProductionSupp.Name = "lblProductionSupp";
		System.Windows.Forms.Label label2 = this.lblProductionSupp;
		size = new System.Drawing.Size(45, 13);
		label2.Size = size;
		this.lblProductionSupp.TabIndex = 29;
		this.lblProductionSupp.Text = "Supplier";
		this.cmbSupp.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSupp;
		location = new System.Drawing.Point(101, 22);
		comboBox.Location = location;
		this.cmbSupp.Name = "cmbSupp";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSupp;
		size = new System.Drawing.Size(121, 21);
		comboBox2.Size = size;
		this.cmbSupp.TabIndex = 28;
		this.cmbSupp.Tag = "ConfiguredSupplier";
		System.Windows.Forms.RadioButton radioButton = this.optRestrictSupplier;
		location = new System.Drawing.Point(136, 53);
		radioButton.Location = location;
		this.optRestrictSupplier.Name = "optRestrictSupplier";
		System.Windows.Forms.RadioButton radioButton2 = this.optRestrictSupplier;
		size = new System.Drawing.Size(107, 24);
		radioButton2.Size = size;
		this.optRestrictSupplier.TabIndex = 1;
		this.optRestrictSupplier.Tag = "SupplierLimitationType";
		this.optRestrictSupplier.Text = "Restrict";
		this.optRestrictSupplier.UseVisualStyleBackColor = true;
		this.optDefaultSupplier.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDefaultSupplier;
		location = new System.Drawing.Point(26, 57);
		radioButton3.Location = location;
		this.optDefaultSupplier.Name = "optDefaultSupplier";
		System.Windows.Forms.RadioButton radioButton4 = this.optDefaultSupplier;
		size = new System.Drawing.Size(83, 18);
		radioButton4.Size = size;
		this.optDefaultSupplier.TabIndex = 0;
		this.optDefaultSupplier.TabStop = true;
		this.optDefaultSupplier.Tag = "SupplierLimitationType";
		this.optDefaultSupplier.Text = "Default";
		this.optDefaultSupplier.UseVisualStyleBackColor = true;
		this.grpWarehouse.BackColor = System.Drawing.SystemColors.Control;
		this.grpWarehouse.Controls.Add(this.optRestrictwarehouse);
		this.grpWarehouse.Controls.Add(this.cmbWarehouse);
		this.grpWarehouse.Controls.Add(this.LblWarehouse);
		this.grpWarehouse.Controls.Add(this.optDefaultWarehouse);
		System.Windows.Forms.GroupBox groupBox11 = this.grpWarehouse;
		location = new System.Drawing.Point(428, 21);
		groupBox11.Location = location;
		this.grpWarehouse.Name = "grpWarehouse";
		System.Windows.Forms.GroupBox groupBox12 = this.grpWarehouse;
		size = new System.Drawing.Size(249, 86);
		groupBox12.Size = size;
		this.grpWarehouse.TabIndex = 30;
		this.grpWarehouse.TabStop = false;
		this.grpWarehouse.Text = "Warehouse Configuration";
		System.Windows.Forms.RadioButton radioButton5 = this.optRestrictwarehouse;
		location = new System.Drawing.Point(136, 53);
		radioButton5.Location = location;
		this.optRestrictwarehouse.Name = "optRestrictwarehouse";
		System.Windows.Forms.RadioButton radioButton6 = this.optRestrictwarehouse;
		size = new System.Drawing.Size(107, 24);
		radioButton6.Size = size;
		this.optRestrictwarehouse.TabIndex = 1;
		this.optRestrictwarehouse.Tag = "WarehouseLimitationType";
		this.optRestrictwarehouse.Text = "Restrict";
		this.optRestrictwarehouse.UseVisualStyleBackColor = true;
		this.cmbWarehouse.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbWarehouse;
		location = new System.Drawing.Point(101, 22);
		comboBox3.Location = location;
		this.cmbWarehouse.Name = "cmbWarehouse";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbWarehouse;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbWarehouse.TabIndex = 28;
		this.cmbWarehouse.Tag = "ConfiguredWarehouse";
		this.LblWarehouse.AutoSize = true;
		System.Windows.Forms.Label lblWarehouse = this.LblWarehouse;
		location = new System.Drawing.Point(12, 25);
		lblWarehouse.Location = location;
		this.LblWarehouse.Name = "LblWarehouse";
		System.Windows.Forms.Label lblWarehouse2 = this.LblWarehouse;
		size = new System.Drawing.Size(62, 13);
		lblWarehouse2.Size = size;
		this.LblWarehouse.TabIndex = 29;
		this.LblWarehouse.Text = "Warehouse";
		this.optDefaultWarehouse.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optDefaultWarehouse;
		location = new System.Drawing.Point(26, 57);
		radioButton7.Location = location;
		this.optDefaultWarehouse.Name = "optDefaultWarehouse";
		System.Windows.Forms.RadioButton radioButton8 = this.optDefaultWarehouse;
		size = new System.Drawing.Size(83, 18);
		radioButton8.Size = size;
		this.optDefaultWarehouse.TabIndex = 0;
		this.optDefaultWarehouse.TabStop = true;
		this.optDefaultWarehouse.Tag = "WarehouseLimitationType";
		this.optDefaultWarehouse.Text = "Default";
		this.optDefaultWarehouse.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkboxShowWorkOrderOnAnalysisReport);
		this.GroupBox2.Controls.Add(this.chkShowColorColumnOnRecordTab);
		this.GroupBox2.Controls.Add(this.CheckBox1);
		this.GroupBox2.Controls.Add(this.applyRoundingOnMI);
		this.GroupBox2.Controls.Add(this.showUOM);
		this.GroupBox2.Controls.Add(this.chkAllowDecimalWOQty);
		this.GroupBox2.Controls.Add(this.cmbSuppliers);
		this.GroupBox2.Controls.Add(this.lblSuppliers);
		this.GroupBox2.Controls.Add(this.chkMultipleDeptSelectionOnMI);
		this.GroupBox2.Controls.Add(this.chkMIBeforeGTNReceive);
		this.GroupBox2.Controls.Add(this.chkPartialIssuance);
		this.GroupBox2.Controls.Add(this.chkPartialTransfer);
		this.GroupBox2.Controls.Add(this.chkAutoReceiveGTN);
		this.GroupBox2.Controls.Add(this.chkMaterialIssueVariance);
		this.GroupBox2.Controls.Add(this.cmbDecimalPointsInQty);
		this.GroupBox2.Controls.Add(this.cmbDecimalPointsInValue);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		location = new System.Drawing.Point(18, 21);
		groupBox13.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(396, 494);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Manufacturing Configurations";
		this.chkboxShowWorkOrderOnAnalysisReport.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkboxShowWorkOrderOnAnalysisReport;
		location = new System.Drawing.Point(20, 459);
		checkBox.Location = location;
		this.chkboxShowWorkOrderOnAnalysisReport.Name = "chkboxShowWorkOrderOnAnalysisReport";
		System.Windows.Forms.CheckBox checkBox2 = this.chkboxShowWorkOrderOnAnalysisReport;
		size = new System.Drawing.Size(236, 24);
		checkBox2.Size = size;
		this.chkboxShowWorkOrderOnAnalysisReport.TabIndex = 28;
		this.chkboxShowWorkOrderOnAnalysisReport.Tag = "ShowWorkOrderOnOrderAnalysisReport";
		this.chkboxShowWorkOrderOnAnalysisReport.Text = "Show Work Order on Order Analysis Report";
		this.chkboxShowWorkOrderOnAnalysisReport.UseVisualStyleBackColor = true;
		this.chkShowColorColumnOnRecordTab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowColorColumnOnRecordTab;
		location = new System.Drawing.Point(21, 430);
		checkBox3.Location = location;
		this.chkShowColorColumnOnRecordTab.Name = "chkShowColorColumnOnRecordTab";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowColorColumnOnRecordTab;
		size = new System.Drawing.Size(235, 23);
		checkBox4.Size = size;
		this.chkShowColorColumnOnRecordTab.TabIndex = 27;
		this.chkShowColorColumnOnRecordTab.Tag = "ShowColorColumnOnRecordTab";
		this.chkShowColorColumnOnRecordTab.Text = "Show Color Column on Records Tab";
		this.chkShowColorColumnOnRecordTab.UseVisualStyleBackColor = true;
		this.CheckBox1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox1;
		location = new System.Drawing.Point(20, 228);
		checkBox5.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox1;
		size = new System.Drawing.Size(236, 22);
		checkBox6.Size = size;
		this.CheckBox1.TabIndex = 27;
		this.CheckBox1.Tag = "ApplyRoundingOnMI";
		this.CheckBox1.Text = "Apply Rounding on MI ";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.applyRoundingOnMI.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.applyRoundingOnMI;
		location = new System.Drawing.Point(21, 404);
		checkBox7.Location = location;
		this.applyRoundingOnMI.Name = "applyRoundingOnMI";
		System.Windows.Forms.CheckBox checkBox8 = this.applyRoundingOnMI;
		size = new System.Drawing.Size(235, 18);
		checkBox8.Size = size;
		this.applyRoundingOnMI.TabIndex = 25;
		this.applyRoundingOnMI.Tag = "ApplyRoundingOnMI";
		this.applyRoundingOnMI.Text = "Apply Rounding on MI ";
		this.applyRoundingOnMI.UseVisualStyleBackColor = true;
		this.showUOM.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.showUOM.Checked = true;
		this.showUOM.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox9 = this.showUOM;
		location = new System.Drawing.Point(21, 371);
		checkBox9.Location = location;
		this.showUOM.Name = "showUOM";
		System.Windows.Forms.CheckBox checkBox10 = this.showUOM;
		size = new System.Drawing.Size(235, 27);
		checkBox10.Size = size;
		this.showUOM.TabIndex = 23;
		this.showUOM.Tag = "ShowUOMonD26";
		this.showUOM.Text = "Show UOM on Report";
		this.showUOM.UseVisualStyleBackColor = true;
		this.chkAllowDecimalWOQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox11 = this.chkAllowDecimalWOQty;
		location = new System.Drawing.Point(21, 341);
		checkBox11.Location = location;
		this.chkAllowDecimalWOQty.Name = "chkAllowDecimalWOQty";
		System.Windows.Forms.CheckBox checkBox12 = this.chkAllowDecimalWOQty;
		size = new System.Drawing.Size(235, 28);
		checkBox12.Size = size;
		this.chkAllowDecimalWOQty.TabIndex = 20;
		this.chkAllowDecimalWOQty.Tag = "AllowDecimalPointinWOQTY";
		this.chkAllowDecimalWOQty.Text = "Allow Decimal Point In WO Qty";
		this.chkAllowDecimalWOQty.UseVisualStyleBackColor = true;
		this.cmbSuppliers.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbSuppliers;
		location = new System.Drawing.Point(221, 99);
		comboBox5.Location = location;
		this.cmbSuppliers.Name = "cmbSuppliers";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbSuppliers;
		size = new System.Drawing.Size(121, 21);
		comboBox6.Size = size;
		this.cmbSuppliers.TabIndex = 19;
		this.cmbSuppliers.Tag = "ProductionSupplier";
		this.lblSuppliers.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblSuppliers;
		location = new System.Drawing.Point(26, 103);
		label3.Location = location;
		this.lblSuppliers.Name = "lblSuppliers";
		System.Windows.Forms.Label label4 = this.lblSuppliers;
		size = new System.Drawing.Size(99, 13);
		label4.Size = size;
		this.lblSuppliers.TabIndex = 18;
		this.lblSuppliers.Text = "Production Supplier";
		this.chkMultipleDeptSelectionOnMI.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox13 = this.chkMultipleDeptSelectionOnMI;
		location = new System.Drawing.Point(21, 312);
		checkBox13.Location = location;
		this.chkMultipleDeptSelectionOnMI.Name = "chkMultipleDeptSelectionOnMI";
		System.Windows.Forms.CheckBox checkBox14 = this.chkMultipleDeptSelectionOnMI;
		size = new System.Drawing.Size(235, 27);
		checkBox14.Size = size;
		this.chkMultipleDeptSelectionOnMI.TabIndex = 16;
		this.chkMultipleDeptSelectionOnMI.Tag = "MultipleDeptSelectionOnMI";
		this.chkMultipleDeptSelectionOnMI.Text = "Allow Multiple Dept. Selection on MI";
		this.chkMultipleDeptSelectionOnMI.UseVisualStyleBackColor = true;
		this.chkMIBeforeGTNReceive.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox15 = this.chkMIBeforeGTNReceive;
		location = new System.Drawing.Point(21, 283);
		checkBox15.Location = location;
		this.chkMIBeforeGTNReceive.Name = "chkMIBeforeGTNReceive";
		System.Windows.Forms.CheckBox checkBox16 = this.chkMIBeforeGTNReceive;
		size = new System.Drawing.Size(235, 23);
		checkBox16.Size = size;
		this.chkMIBeforeGTNReceive.TabIndex = 14;
		this.chkMIBeforeGTNReceive.Tag = "MIBeforeGTNReceive";
		this.chkMIBeforeGTNReceive.Text = "Allow MI before GTN Receive";
		this.chkMIBeforeGTNReceive.UseVisualStyleBackColor = true;
		this.chkPartialIssuance.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox17 = this.chkPartialIssuance;
		location = new System.Drawing.Point(22, 202);
		checkBox17.Location = location;
		this.chkPartialIssuance.Name = "chkPartialIssuance";
		System.Windows.Forms.CheckBox checkBox18 = this.chkPartialIssuance;
		size = new System.Drawing.Size(234, 20);
		checkBox18.Size = size;
		this.chkPartialIssuance.TabIndex = 12;
		this.chkPartialIssuance.Tag = "PartialIssuance";
		this.chkPartialIssuance.Text = "Allow Partial Issuance";
		this.chkPartialIssuance.UseVisualStyleBackColor = true;
		this.chkPartialTransfer.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox19 = this.chkPartialTransfer;
		location = new System.Drawing.Point(20, 252);
		checkBox19.Location = location;
		this.chkPartialTransfer.Name = "chkPartialTransfer";
		System.Windows.Forms.CheckBox checkBox20 = this.chkPartialTransfer;
		size = new System.Drawing.Size(236, 29);
		checkBox20.Size = size;
		this.chkPartialTransfer.TabIndex = 10;
		this.chkPartialTransfer.Tag = "PartialTransfer";
		this.chkPartialTransfer.Text = "Allow Partial Transfer";
		this.chkPartialTransfer.UseVisualStyleBackColor = true;
		this.chkAutoReceiveGTN.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox21 = this.chkAutoReceiveGTN;
		location = new System.Drawing.Point(22, 172);
		checkBox21.Location = location;
		this.chkAutoReceiveGTN.Name = "chkAutoReceiveGTN";
		System.Windows.Forms.CheckBox checkBox22 = this.chkAutoReceiveGTN;
		size = new System.Drawing.Size(234, 23);
		checkBox22.Size = size;
		this.chkAutoReceiveGTN.TabIndex = 8;
		this.chkAutoReceiveGTN.Tag = "AutoReceiveGTN";
		this.chkAutoReceiveGTN.Text = "Auto Receive GTN";
		this.chkAutoReceiveGTN.UseVisualStyleBackColor = true;
		this.chkMaterialIssueVariance.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox23 = this.chkMaterialIssueVariance;
		location = new System.Drawing.Point(22, 145);
		checkBox23.Location = location;
		this.chkMaterialIssueVariance.Name = "chkMaterialIssueVariance";
		System.Windows.Forms.CheckBox checkBox24 = this.chkMaterialIssueVariance;
		size = new System.Drawing.Size(234, 21);
		checkBox24.Size = size;
		this.chkMaterialIssueVariance.TabIndex = 6;
		this.chkMaterialIssueVariance.Tag = "MaterialIssueVariance";
		this.chkMaterialIssueVariance.Text = "Allow Material Issue Variance";
		this.chkMaterialIssueVariance.UseVisualStyleBackColor = true;
		this.cmbDecimalPointsInQty.FormattingEnabled = true;
		this.cmbDecimalPointsInQty.Items.AddRange(new object[5] { "0", "1", "2", "3", "4" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbDecimalPointsInQty;
		location = new System.Drawing.Point(221, 65);
		comboBox7.Location = location;
		this.cmbDecimalPointsInQty.Name = "cmbDecimalPointsInQty";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbDecimalPointsInQty;
		size = new System.Drawing.Size(121, 21);
		comboBox8.Size = size;
		this.cmbDecimalPointsInQty.TabIndex = 5;
		this.cmbDecimalPointsInQty.Tag = "DecimalPointsInQty";
		this.cmbDecimalPointsInValue.FormattingEnabled = true;
		this.cmbDecimalPointsInValue.Items.AddRange(new object[5] { "0", "1", "2", "3", "4" });
		System.Windows.Forms.ComboBox comboBox9 = this.cmbDecimalPointsInValue;
		location = new System.Drawing.Point(221, 32);
		comboBox9.Location = location;
		this.cmbDecimalPointsInValue.Name = "cmbDecimalPointsInValue";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbDecimalPointsInValue;
		size = new System.Drawing.Size(121, 21);
		comboBox10.Size = size;
		this.cmbDecimalPointsInValue.TabIndex = 4;
		this.cmbDecimalPointsInValue.Tag = "DecimalPointsInValue";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(24, 69);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(130, 13);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Decimal Points in Quantity";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(24, 35);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(118, 13);
		label8.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Decimal Points in Value";
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button7.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button8 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button13.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button14 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSystemConfiguration);
		this.KeyPreview = true;
		this.Name = "frmProductionSystemConfiguration";
		this.Tag = "frmProductionSystemConfiguration";
		this.Text = "Production Configuration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSystemConfiguration.ResumeLayout(false);
		this.TabPgProcessExpenses.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox46.ResumeLayout(false);
		this.GroupBox46.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpSupplierConfiguration.ResumeLayout(false);
		this.grpSupplierConfiguration.PerformLayout();
		this.grpWarehouse.ResumeLayout(false);
		this.grpWarehouse.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
		try
		{
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbSuppliers.DisplayMember = "Supplier Name";
			cmbSuppliers.ValueMember = "Supplier ID";
			cmbSuppliers.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cmbSuppliers.AutoCompleteCustomSource = autoCompleteStringCollection;
			DataTable all2 = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow3 = all2.NewRow();
			dataRow3["Supplier ID"] = 0;
			dataRow3["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow3, 0);
			cmbSupp.DisplayMember = "Supplier Name";
			cmbSupp.ValueMember = "Supplier ID";
			cmbSupp.DataSource = all2;
			DataTable wareHouses = new MaterialIssuanceDAL().GetWareHouses();
			DataRow dataRow4 = wareHouses.NewRow();
			dataRow4["Shop ID"] = 0;
			dataRow4["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
			wareHouses.Rows.InsertAt(dataRow4, 0);
			cmbWarehouse.DisplayMember = "Shop";
			cmbWarehouse.ValueMember = "Shop ID";
			cmbWarehouse.DataSource = wareHouses;
			DataTable all3 = new UserRightsDAL().GetAll(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID, ModUtlVariables.gObjUserInfo.UserID);
			foreach (DataRow row2 in all3.Rows)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["User Id"])))
				{
					row2.Delete();
				}
			}
			all3.AcceptChanges();
			lstDepartments.ListItem.DisplayMember = "Dept Name";
			lstDepartments.ListItem.ValueMember = "Dept ID";
			lstDepartments.ListItem.DataSource = all3;
			lstDeptForGMR.ListItem.DisplayMember = "Dept Name";
			lstDeptForGMR.ListItem.ValueMember = "Dept ID";
			lstDeptForGMR.ListItem.DataSource = all3.Copy();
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (optRestrictSupplier.Checked && cmbSupp.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select supplier.");
				result = false;
				return result;
			}
			if (optRestrictwarehouse.Checked && cmbWarehouse.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select warehouse.");
				result = false;
				return result;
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnFirst.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnNew.Enabled = false;
			btnCancel.Enabled = false;
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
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
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		objProdConfg = new ProductionConfiguration();
		objModelArray.Clear();
		try
		{
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					FillModelLocal(TabSystemConfiguration);
					if (objDAL.Update(objProdConfg))
					{
						DisplayRecord();
					}
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void DisplayRecord()
	{
		try
		{
			cmbDecimalPointsInValue.SelectedIndex = Conversions.ToInteger(objDAL.GetProductionConfigurationValue("DecimalPointsInValue"));
			cmbDecimalPointsInQty.SelectedIndex = Conversions.ToInteger(objDAL.GetProductionConfigurationValue("DecimalPointsInQty"));
			cmbSuppliers.SelectedValue = Conversion.Val(objDAL.GetProductionConfigurationValue("ProductionSupplier"));
			chkMaterialIssueVariance.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("MaterialIssueVariance"), "False", TextCompare: false) == 0, 0, 1));
			chkAutoReceiveGTN.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("AutoReceiveGTN"), "False", TextCompare: false) == 0, 0, 1));
			chkPartialIssuance.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("PartialIssuance"), "False", TextCompare: false) == 0, 0, 1));
			chkPartialTransfer.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("PartialTransfer"), "False", TextCompare: false) == 0, 0, 1));
			chkMIBeforeGTNReceive.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("MIBeforeGTNReceive"), "False", TextCompare: false) == 0, 0, 1));
			chkMultipleDeptSelectionOnMI.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("MultipleDeptSelectionOnMI"), "False", TextCompare: false) == 0, 0, 1));
			chkAllowDecimalWOQty.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("AllowDecimalPointinWOQTY"), "False", TextCompare: false) == 0, 0, 1));
			showUOM.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ShowUOMonD26"), "False", TextCompare: false) == 0, 0, 1));
			applyRoundingOnMI.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ApplyRoundingOnMI"), "False", TextCompare: false) == 0, 0, 1));
			optDefaultWarehouse.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("WarehouseLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0, 0, 1));
			optRestrictwarehouse.Checked = !optDefaultWarehouse.Checked;
			optDefaultSupplier.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("SupplierLimitationType").ToUpper(), "RESTRICT", TextCompare: false) == 0, 0, 1));
			optRestrictSupplier.Checked = !optDefaultSupplier.Checked;
			cmbSupp.SelectedValue = Conversion.Val(objDAL.GetProductionConfigurationValue("ConfiguredSupplier"));
			cmbWarehouse.SelectedValue = Conversion.Val(objDAL.GetProductionConfigurationValue("ConfiguredWarehouse"));
			ChkShowRetailPriceOnSTR.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ShowRetailPriceOnSTR"), "False", TextCompare: false) == 0, 0, 1));
			chkShowColorColumnOnRecordTab.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ShowColorColumnOnRecordTab"), "False", TextCompare: false) == 0, 0, 1));
			chkboxShowWorkOrderOnAnalysisReport.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ShowWorkOrderOnOrderAnalysisReport"), "False", TextCompare: false) == 0, 0, 1));
			string productionConfigurationValue = objDAL.GetProductionConfigurationValue("ConfiguredDepartments");
			if (!((productionConfigurationValue == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productionConfigurationValue, string.Empty, TextCompare: false) == 0)))
			{
				lstDepartments.SelectItemsByIDs(productionConfigurationValue);
			}
			else
			{
				lstDepartments.SelectItemsByIDs(Conversions.ToString(0));
			}
			string productionConfigurationValue2 = objDAL.GetProductionConfigurationValue("ConfiguredDepartmentsGMR");
			if (!((productionConfigurationValue2 == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(productionConfigurationValue2, string.Empty, TextCompare: false) == 0)))
			{
				lstDeptForGMR.SelectItemsByIDs(productionConfigurationValue2);
			}
			else
			{
				lstDeptForGMR.SelectItemsByIDs(Conversions.ToString(0));
			}
			txtReportExportPath.Text = objDAL.GetProductionConfigurationValue("ReportExportPath");
			ChkShowPaymentModeonGTN.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDAL.GetProductionConfigurationValue("ShowPaymentModeonGTN"), "False", TextCompare: false) == 0, 0, 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmProductionSystemConfiguration_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			DisplayRecord();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmProductionSystemConfiguration_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				DisplayRecord();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
			objProdConfg = null;
		}
	}

	private void FillModelLocal(Control obj)
	{
		try
		{
			int num = 0;
			foreach (Control control in obj.Controls)
			{
				if (control.HasChildren)
				{
					FillModelLocal(control);
				}
				num = checked(num + 1);
				objProdConfg = new ProductionConfiguration();
				if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					objProdConfg.Config_Name = Conversions.ToString(checkBox.Tag);
					objProdConfg.Config_Value = Conversions.ToString(checkBox.Checked);
					objModelArray.Add(objProdConfg);
				}
				else if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					objProdConfg.Config_Name = Conversions.ToString(comboBox.Tag);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProdConfg.Config_Name, "ProductionSupplier", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProdConfg.Config_Name, "ConfiguredWarehouse", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProdConfg.Config_Name, "ConfiguredSupplier", TextCompare: false) == 0))
					{
						objProdConfg.Config_Value = Conversions.ToString(comboBox.SelectedValue);
					}
					else
					{
						objProdConfg.Config_Value = Conversions.ToString(comboBox.SelectedIndex);
					}
					objModelArray.Add(objProdConfg);
				}
				else if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					if (radioButton.Checked)
					{
						objProdConfg.Config_Name = Conversions.ToString(radioButton.Tag);
						objProdConfg.Config_Value = radioButton.Text;
					}
					objModelArray.Add(objProdConfg);
				}
				else if (control is uiListControl)
				{
					uiListControl uiListControl2 = (uiListControl)control;
					objProdConfg.Config_Name = Conversions.ToString(uiListControl2.Tag);
					objProdConfg.Config_Value = uiListControl2.SelectedIDs;
					objModelArray.Add(objProdConfg);
				}
				else if (control is TextBox)
				{
					objProdConfg.Config_Name = Conversions.ToString(control.Tag);
					objProdConfg.Config_Value = Strings.Replace(control.Text, "'", "''");
					objModelArray.Add(objProdConfg);
				}
			}
			objProdConfg.SELECTEDRECORD_ARRAYLIST = objModelArray;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnBrowseReportExportPath_Click(object sender, EventArgs e)
	{
		try
		{
			if (dlgBrowseReportExportPath.ShowDialog() == DialogResult.OK)
			{
				string text = dlgBrowseReportExportPath.SelectedPath;
				if (!text.EndsWith("\\"))
				{
					text += "\\";
				}
				txtReportExportPath.Text = text;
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
