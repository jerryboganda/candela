using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerInfo : Form, IGeneral
{
	private enum EnumTabPages
	{
		pgCustomerDef,
		pgCustomerView
	}

	private enum EnumGridCustomer
	{
		CustomerID,
		CustomerNumber,
		CustomerNo,
		ShopCode,
		CustomerName,
		SpouseName,
		ShopId,
		CustomerRefNo,
		FeeExemption,
		CustomerTypeId,
		Startdate,
		ExpiryDate,
		CustomerOccupation,
		SpouseOccupation,
		HouseAddress,
		BlockAddress,
		StreetAddress,
		CityId,
		CityAreaId,
		country,
		CountryEmail,
		PhoneRes,
		PhoneOff,
		PhoneMobile,
		Status,
		MailingStatus,
		GroupId,
		CardDuplicateNo,
		Comments,
		CustomerDob,
		CustomerAnni,
		NICNo,
		Gender,
		EndDate,
		CustomerSecurityCode,
		CreditLimit,
		AllowCredit,
		CustAddress,
		CustomerRedemptionSopID,
		GLAccountNo,
		FamilyCode,
		AlternateCardNo,
		GST_Reg_NO,
		ThirdPartyIntg,
		CustomerTitle,
		MobileNetwork,
		DefaultBranch,
		MobileNetworkName,
		MaritalStatus,
		InvoiceNo,
		MaritalStatusId
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomer")]
	private TabControl _TabCustomer;

	[AccessedThroughProperty("TabPgCustomerInfo")]
	private TabPage _TabPgCustomerInfo;

	[AccessedThroughProperty("grpCustomerBasicInfo")]
	private GroupBox _grpCustomerBasicInfo;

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

	[AccessedThroughProperty("TabPgCustomerView")]
	private TabPage _TabPgCustomerView;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("dtpSearchStartDate")]
	private DateTimePicker _dtpSearchStartDate;

	[AccessedThroughProperty("grpSeacrhCriteria")]
	private GroupBox _grpSeacrhCriteria;

	[AccessedThroughProperty("txtSearchCustomerName")]
	private TextBox _txtSearchCustomerName;

	[AccessedThroughProperty("lblCustomerSearchName")]
	private Label _lblCustomerSearchName;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TextBox6")]
	private TextBox _TextBox6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TextBox7")]
	private TextBox _TextBox7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("TextBox11")]
	private TextBox _TextBox11;

	[AccessedThroughProperty("TextBox12")]
	private TextBox _TextBox12;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("dtpExpiryDate")]
	private DateTimePicker _dtpExpiryDate;

	[AccessedThroughProperty("lblExpiryDate")]
	private Label _lblExpiryDate;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[AccessedThroughProperty("cboCustomerGroup")]
	private ComboBox _cboCustomerGroup;

	[AccessedThroughProperty("lblCustomerGrp")]
	private Label _lblCustomerGrp;

	[AccessedThroughProperty("cboCustomerType")]
	private ComboBox _cboCustomerType;

	[AccessedThroughProperty("lblCustomerType")]
	private Label _lblCustomerType;

	[AccessedThroughProperty("lblCustomer")]
	private Label _lblCustomer;

	[AccessedThroughProperty("dtpDOB")]
	private DateTimePicker _dtpDOB;

	[AccessedThroughProperty("lblDOB")]
	private Label _lblDOB;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("txtStatus")]
	private TextBox _txtStatus;

	[AccessedThroughProperty("lblGLAcc")]
	private Label _lblGLAcc;

	[AccessedThroughProperty("grpCustomerContact1")]
	private GroupBox _grpCustomerContact1;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("cboCity")]
	private ComboBox _cboCity;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("cboArea")]
	private ComboBox _cboArea;

	[AccessedThroughProperty("lblArea")]
	private Label _lblArea;

	[AccessedThroughProperty("grpCustomerContact3")]
	private GroupBox _grpCustomerContact3;

	[AccessedThroughProperty("lblAnniversary")]
	private Label _lblAnniversary;

	[AccessedThroughProperty("grpCustomerContact2")]
	private GroupBox _grpCustomerContact2;

	[AccessedThroughProperty("lblFax")]
	private Label _lblFax;

	[AccessedThroughProperty("txtFax")]
	private TextBox _txtFax;

	[AccessedThroughProperty("lblPhoneOffice")]
	private Label _lblPhoneOffice;

	[AccessedThroughProperty("lblEmail")]
	private Label _lblEmail;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("lblMobilePhone")]
	private Label _lblMobilePhone;

	[AccessedThroughProperty("txtMobilePhone")]
	private TextBox _txtMobilePhone;

	[AccessedThroughProperty("lblPhoneRes")]
	private Label _lblPhoneRes;

	[AccessedThroughProperty("txtPhoneRes")]
	private TextBox _txtPhoneRes;

	[AccessedThroughProperty("ChkMailingStatus")]
	private CheckBox _ChkMailingStatus;

	[AccessedThroughProperty("grpDuplicate_Renewal")]
	private GroupBox _grpDuplicate_Renewal;

	[AccessedThroughProperty("optRenewCard")]
	private RadioButton _optRenewCard;

	[AccessedThroughProperty("optDuplicateCard")]
	private RadioButton _optDuplicateCard;

	[AccessedThroughProperty("optNone")]
	private RadioButton _optNone;

	[AccessedThroughProperty("grpMembershipFeePayment")]
	private GroupBox _grpMembershipFeePayment;

	[AccessedThroughProperty("optCreditPayment")]
	private RadioButton _optCreditPayment;

	[AccessedThroughProperty("optCashPayment")]
	private RadioButton _optCashPayment;

	[AccessedThroughProperty("grpCustomerInvoice")]
	private GroupBox _grpCustomerInvoice;

	[AccessedThroughProperty("lblTotalPayable")]
	private Label _lblTotalPayable;

	[AccessedThroughProperty("txtTotalPayable")]
	private TextBox _txtTotalPayable;

	[AccessedThroughProperty("lblShopDisc")]
	private Label _lblShopDisc;

	[AccessedThroughProperty("txtShopDisc")]
	private TextBox _txtShopDisc;

	[AccessedThroughProperty("lblMembershipFee")]
	private Label _lblMembershipFee;

	[AccessedThroughProperty("txtMembershipFee")]
	private TextBox _txtMembershipFee;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("lblCardType")]
	private Label _lblCardType;

	[AccessedThroughProperty("grpCustomerContact")]
	private GroupBox _grpCustomerContact;

	[AccessedThroughProperty("chkOnlyShopCustomer")]
	private CheckBox _chkOnlyShopCustomer;

	[AccessedThroughProperty("lblSearchStartDate")]
	private Label _lblSearchStartDate;

	[AccessedThroughProperty("txtSearchPhoneOff")]
	private TextBox _txtSearchPhoneOff;

	[AccessedThroughProperty("lblSeacrhPhoneOff")]
	private Label _lblSeacrhPhoneOff;

	[AccessedThroughProperty("txtSearchPhoneRes")]
	private TextBox _txtSearchPhoneRes;

	[AccessedThroughProperty("lblSearchPhoneRes")]
	private Label _lblSearchPhoneRes;

	[AccessedThroughProperty("lblSearchEndDate")]
	private Label _lblSearchEndDate;

	[AccessedThroughProperty("dtpSearchEndDate")]
	private DateTimePicker _dtpSearchEndDate;

	[AccessedThroughProperty("txtSearchMobilePhone")]
	private TextBox _txtSearchMobilePhone;

	[AccessedThroughProperty("lblSearchMobile")]
	private Label _lblSearchMobile;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("txtSearchSpouseName")]
	private TextBox _txtSearchSpouseName;

	[AccessedThroughProperty("lblSearchSpouseName")]
	private Label _lblSearchSpouseName;

	[AccessedThroughProperty("dtpAnniversary")]
	private DateTimePicker _dtpAnniversary;

	[AccessedThroughProperty("grpCustomerRef")]
	private GroupBox _grpCustomerRef;

	[AccessedThroughProperty("lblRefPhone")]
	private Label _lblRefPhone;

	[AccessedThroughProperty("txtRefPhone")]
	private TextBox _txtRefPhone;

	[AccessedThroughProperty("lblRefName")]
	private Label _lblRefName;

	[AccessedThroughProperty("txtRefName")]
	private TextBox _txtRefName;

	[AccessedThroughProperty("lblCustomerRefNo")]
	private Label _lblCustomerRefNo;

	[AccessedThroughProperty("txtCustomerRefNo")]
	private TextBox _txtCustomerRefNo;

	[AccessedThroughProperty("txtCustomerOccupation")]
	private TextBox _txtCustomerOccupation;

	[AccessedThroughProperty("lblCustomerDisc")]
	private Label _lblCustomerDisc;

	[AccessedThroughProperty("txtGLAccount")]
	private uiCtrlGLAccount _txtGLAccount;

	[AccessedThroughProperty("lblCustomerOccuptaion")]
	private Label _lblCustomerOccuptaion;

	[AccessedThroughProperty("txtCustomerNo")]
	private TextBox _txtCustomerNo;

	[AccessedThroughProperty("txtPhoneOffice")]
	private TextBox _txtPhoneOffice;

	[AccessedThroughProperty("txtCustomerDisc")]
	private TextBox _txtCustomerDisc;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblShopCode")]
	private TextBox _lblShopCode;

	[AccessedThroughProperty("grpdates")]
	private GroupBox _grpdates;

	[AccessedThroughProperty("chkDates")]
	private CheckBox _chkDates;

	[AccessedThroughProperty("grpCreditInfo")]
	private GroupBox _grpCreditInfo;

	[AccessedThroughProperty("grpOpeningBalance")]
	private GroupBox _grpOpeningBalance;

	[AccessedThroughProperty("lblOpeningDate")]
	private Label _lblOpeningDate;

	[AccessedThroughProperty("dtpOpening")]
	private DateTimePicker _dtpOpening;

	[AccessedThroughProperty("lblCustOpeningBalance")]
	private Label _lblCustOpeningBalance;

	[AccessedThroughProperty("txtCustOpeningBalance")]
	private TextBox _txtCustOpeningBalance;

	[AccessedThroughProperty("lblCreditLimit")]
	private Label _lblCreditLimit;

	[AccessedThroughProperty("txtCreditLimit")]
	private TextBox _txtCreditLimit;

	[AccessedThroughProperty("chkAllowCredit")]
	private CheckBox _chkAllowCredit;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtSearchCustAdd")]
	private TextBox _txtSearchCustAdd;

	[AccessedThroughProperty("lblSearchCustAdd")]
	private Label _lblSearchCustAdd;

	[AccessedThroughProperty("grpGenderInformation")]
	private GroupBox _grpGenderInformation;

	[AccessedThroughProperty("lblSpouseName")]
	private Label _lblSpouseName;

	[AccessedThroughProperty("txtSpouseName")]
	private TextBox _txtSpouseName;

	[AccessedThroughProperty("cboGender")]
	private ComboBox _cboGender;

	[AccessedThroughProperty("lblGender")]
	private Label _lblGender;

	[AccessedThroughProperty("chkRefreshColl")]
	private CheckBox _chkRefreshColl;

	[AccessedThroughProperty("lblAlternateCardNo")]
	private Label _lblAlternateCardNo;

	[AccessedThroughProperty("txtAlternateCardNo")]
	private TextBox _txtAlternateCardNo;

	[AccessedThroughProperty("MskCustomerNIC")]
	private MaskedTextBox _MskCustomerNIC;

	[AccessedThroughProperty("lblCustomerNIC")]
	private Label _lblCustomerNIC;

	[AccessedThroughProperty("txtfamilyCode")]
	private TextBox _txtfamilyCode;

	[AccessedThroughProperty("lblFamilyCode")]
	private Label _lblFamilyCode;

	[AccessedThroughProperty("btnRenewCard")]
	private Button _btnRenewCard;

	[AccessedThroughProperty("grpCardRenewalReason")]
	private GroupBox _grpCardRenewalReason;

	[AccessedThroughProperty("txtRenewRemarks")]
	private TextBox _txtRenewRemarks;

	[AccessedThroughProperty("dtpRenewDate")]
	private DateTimePicker _dtpRenewDate;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("cmbCardRenewReason")]
	private ComboBox _cmbCardRenewReason;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblEndDate")]
	private Label _lblEndDate;

	[AccessedThroughProperty("GridEXExporter1")]
	private GridEXExporter _GridEXExporter1;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("MaskedCNICSearch")]
	private MaskedTextBox _MaskedCNICSearch;

	[AccessedThroughProperty("txtAlterCardNo")]
	private TextBox _txtAlterCardNo;

	[AccessedThroughProperty("lblAlterCardNo")]
	private Label _lblAlterCardNo;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtGSTRegNo")]
	private TextBox _txtGSTRegNo;

	[AccessedThroughProperty("txtThirdPartyIntegration")]
	private TextBox _txtThirdPartyIntegration;

	[AccessedThroughProperty("lblThirdPartyIntegration")]
	private Label _lblThirdPartyIntegration;

	[AccessedThroughProperty("cmbCustTitle")]
	private ComboBox _cmbCustTitle;

	[AccessedThroughProperty("chkHomeDeliveryCustomer")]
	private CheckBox _chkHomeDeliveryCustomer;

	[AccessedThroughProperty("cboMobileNetwork")]
	private ComboBox _cboMobileNetwork;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("cboMaritalStatus")]
	private ComboBox _cboMaritalStatus;

	[AccessedThroughProperty("lblInvoiceNo")]
	private Label _lblInvoiceNo;

	[AccessedThroughProperty("lblMaritalStatus")]
	private Label _lblMaritalStatus;

	[AccessedThroughProperty("cmbCustomerTypeSearch")]
	private ComboBox _cmbCustomerTypeSearch;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerAccountOpening")]
	private ToolStripMenuItem _btnCustomerAccountOpening;

	[AccessedThroughProperty("btnCustomerReceipt")]
	private ToolStripMenuItem _btnCustomerReceipt;

	[AccessedThroughProperty("btnCustomerPayment")]
	private ToolStripMenuItem _btnCustomerPayment;

	[AccessedThroughProperty("btnSystemConfiguration")]
	private ToolStripMenuItem _btnSystemConfiguration;

	[AccessedThroughProperty("btnMembershipMailingLabelsPrinting")]
	private ToolStripMenuItem _btnMembershipMailingLabelsPrinting;

	[AccessedThroughProperty("btnCustomerGroupType")]
	private ToolStripMenuItem _btnCustomerGroupType;

	[AccessedThroughProperty("btnCustomerType")]
	private ToolStripMenuItem _btnCustomerType;

	[AccessedThroughProperty("btnMembershipCardsPrinting")]
	private ToolStripMenuItem _btnMembershipCardsPrinting;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private int intpbShopID;

	private bool blnMemberCodeChanged;

	private string ShopCode;

	private DateTime DBTransDate;

	private string strCustSecurityCode;

	private SMSConfigurationDAL objdall;

	private bool isAutoActivate;

	private bool isUniqueMobileNo;

	private frmDuplicateCardInfo objDupCard;

	private decimal dupPoints;

	private int Points;

	private int OldCustomerTypeID;

	private string checkEmptyCNIC;

	private string MaxisTokenKey;

	internal virtual TabControl TabCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlEventHandler value2 = TabCustomer_Selected;
			if (_TabCustomer != null)
			{
				_TabCustomer.Selected -= value2;
			}
			_TabCustomer = value;
			if (_TabCustomer != null)
			{
				_TabCustomer.Selected += value2;
			}
		}
	}

	internal virtual TabPage TabPgCustomerInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerInfo = value;
		}
	}

	internal virtual GroupBox grpCustomerBasicInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerBasicInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpCustomerBasicInfo_Enter;
			if (_grpCustomerBasicInfo != null)
			{
				_grpCustomerBasicInfo.Enter -= value2;
			}
			_grpCustomerBasicInfo = value;
			if (_grpCustomerBasicInfo != null)
			{
				_grpCustomerBasicInfo.Enter += value2;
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

	internal virtual TabPage TabPgCustomerView
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerView = value;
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
			RowLoadEventHandler value2 = grdAllRecords_FormattingRow;
			KeyEventHandler value3 = grdAllRecords_KeyDown;
			EventHandler value4 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow -= value2;
				_grdAllRecords.KeyDown -= value3;
				_grdAllRecords.DoubleClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.FormattingRow += value2;
				_grdAllRecords.KeyDown += value3;
				_grdAllRecords.DoubleClick += value4;
			}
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

	internal virtual DateTimePicker dtpSearchStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = dtpSearchStartDate_KeyPress;
			if (_dtpSearchStartDate != null)
			{
				_dtpSearchStartDate.KeyPress -= value2;
			}
			_dtpSearchStartDate = value;
			if (_dtpSearchStartDate != null)
			{
				_dtpSearchStartDate.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox grpSeacrhCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSeacrhCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSeacrhCriteria = value;
		}
	}

	internal virtual TextBox txtSearchCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchCustomerName_KeyPress;
			if (_txtSearchCustomerName != null)
			{
				_txtSearchCustomerName.KeyPress -= value2;
			}
			_txtSearchCustomerName = value;
			if (_txtSearchCustomerName != null)
			{
				_txtSearchCustomerName.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblCustomerSearchName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerSearchName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerSearchName = value;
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
			_GridEX1 = value;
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode1 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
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

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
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

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox4 = value;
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

	internal virtual TextBox TextBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox5 = value;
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

	internal virtual TextBox TextBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox6 = value;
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

	internal virtual TextBox TextBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox7 = value;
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

	internal virtual TextBox TextBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox8 = value;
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

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox9 = value;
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

	internal virtual TextBox TextBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox10 = value;
		}
	}

	internal virtual TextBox TextBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox11 = value;
		}
	}

	internal virtual TextBox TextBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox12 = value;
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

	internal virtual DateTimePicker dtpExpiryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpExpiryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpExpiryDate = value;
		}
	}

	internal virtual Label lblExpiryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExpiryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExpiryDate = value;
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

	internal virtual Label lblStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartDate = value;
		}
	}

	internal virtual ComboBox cboCustomerGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCustomerGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCustomerGroup = value;
		}
	}

	internal virtual Label lblCustomerGrp
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerGrp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerGrp = value;
		}
	}

	internal virtual ComboBox cboCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCustomerType = value;
		}
	}

	internal virtual Label lblCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerType = value;
		}
	}

	internal virtual Label lblCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomer = value;
		}
	}

	internal virtual DateTimePicker dtpDOB
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDOB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDOB = value;
		}
	}

	internal virtual Label lblDOB
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDOB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDOB = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual TextBox txtStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStatus = value;
		}
	}

	internal virtual Label lblGLAcc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLAcc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLAcc = value;
		}
	}

	internal virtual GroupBox grpCustomerContact1
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact1 = value;
		}
	}

	internal virtual Label lblAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAddress = value;
		}
	}

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
		}
	}

	internal virtual ComboBox cboCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboCity_SelectedIndexChanged;
			if (_cboCity != null)
			{
				_cboCity.SelectedIndexChanged -= value2;
			}
			_cboCity = value;
			if (_cboCity != null)
			{
				_cboCity.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCity = value;
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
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

	internal virtual ComboBox cboArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboArea = value;
		}
	}

	internal virtual Label lblArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblArea = value;
		}
	}

	internal virtual GroupBox grpCustomerContact3
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact3 = value;
		}
	}

	internal virtual Label lblAnniversary
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAnniversary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAnniversary = value;
		}
	}

	internal virtual GroupBox grpCustomerContact2
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact2 = value;
		}
	}

	internal virtual Label lblFax
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFax = value;
		}
	}

	internal virtual TextBox txtFax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFax = value;
		}
	}

	internal virtual Label lblPhoneOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneOffice = value;
		}
	}

	internal virtual Label lblEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmail = value;
		}
	}

	internal virtual TextBox txtEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmail = value;
		}
	}

	internal virtual Label lblMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobilePhone = value;
		}
	}

	internal virtual TextBox txtMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobilePhone = value;
		}
	}

	internal virtual Label lblPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneRes = value;
		}
	}

	internal virtual TextBox txtPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhoneRes = value;
		}
	}

	internal virtual CheckBox ChkMailingStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkMailingStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkMailingStatus = value;
		}
	}

	internal virtual GroupBox grpDuplicate_Renewal
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDuplicate_Renewal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDuplicate_Renewal = value;
		}
	}

	internal virtual RadioButton optRenewCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRenewCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optRenewCard_CheckedChanged;
			if (_optRenewCard != null)
			{
				_optRenewCard.CheckedChanged -= value2;
			}
			_optRenewCard = value;
			if (_optRenewCard != null)
			{
				_optRenewCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optDuplicateCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDuplicateCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDuplicateCard_CheckedChanged;
			if (_optDuplicateCard != null)
			{
				_optDuplicateCard.CheckedChanged -= value2;
			}
			_optDuplicateCard = value;
			if (_optDuplicateCard != null)
			{
				_optDuplicateCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optNone
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optNone_CheckedChanged;
			if (_optNone != null)
			{
				_optNone.CheckedChanged -= value2;
			}
			_optNone = value;
			if (_optNone != null)
			{
				_optNone.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpMembershipFeePayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMembershipFeePayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMembershipFeePayment = value;
		}
	}

	internal virtual RadioButton optCreditPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCreditPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCreditPayment_CheckedChanged;
			if (_optCreditPayment != null)
			{
				_optCreditPayment.CheckedChanged -= value2;
			}
			_optCreditPayment = value;
			if (_optCreditPayment != null)
			{
				_optCreditPayment.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCashPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCashPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCashPayment = value;
		}
	}

	internal virtual GroupBox grpCustomerInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerInvoice = value;
		}
	}

	internal virtual Label lblTotalPayable
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalPayable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalPayable = value;
		}
	}

	internal virtual TextBox txtTotalPayable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalPayable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotalPayable = value;
		}
	}

	internal virtual Label lblShopDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopDisc = value;
		}
	}

	internal virtual TextBox txtShopDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopDisc = value;
		}
	}

	internal virtual Label lblMembershipFee
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMembershipFee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMembershipFee = value;
		}
	}

	internal virtual TextBox txtMembershipFee
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMembershipFee;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMembershipFee_LostFocus;
			if (_txtMembershipFee != null)
			{
				_txtMembershipFee.LostFocus -= value2;
			}
			_txtMembershipFee = value;
			if (_txtMembershipFee != null)
			{
				_txtMembershipFee.LostFocus += value2;
			}
		}
	}

	internal virtual ComboBox cboCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCardType = value;
		}
	}

	internal virtual Label lblCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCardType = value;
		}
	}

	internal virtual GroupBox grpCustomerContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact = value;
		}
	}

	internal virtual CheckBox chkOnlyShopCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOnlyShopCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = chkOnlyShopCustomer_KeyPress;
			EventHandler value3 = chkOnlyShopCustomer_CheckedChanged;
			if (_chkOnlyShopCustomer != null)
			{
				_chkOnlyShopCustomer.KeyPress -= value2;
				_chkOnlyShopCustomer.CheckedChanged -= value3;
			}
			_chkOnlyShopCustomer = value;
			if (_chkOnlyShopCustomer != null)
			{
				_chkOnlyShopCustomer.KeyPress += value2;
				_chkOnlyShopCustomer.CheckedChanged += value3;
			}
		}
	}

	internal virtual Label lblSearchStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchStartDate = value;
		}
	}

	internal virtual TextBox txtSearchPhoneOff
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhoneOff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchPhoneOff_KeyPress;
			if (_txtSearchPhoneOff != null)
			{
				_txtSearchPhoneOff.KeyPress -= value2;
			}
			_txtSearchPhoneOff = value;
			if (_txtSearchPhoneOff != null)
			{
				_txtSearchPhoneOff.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblSeacrhPhoneOff
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeacrhPhoneOff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeacrhPhoneOff = value;
		}
	}

	internal virtual TextBox txtSearchPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchPhoneRes_KeyPress;
			if (_txtSearchPhoneRes != null)
			{
				_txtSearchPhoneRes.KeyPress -= value2;
			}
			_txtSearchPhoneRes = value;
			if (_txtSearchPhoneRes != null)
			{
				_txtSearchPhoneRes.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblSearchPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchPhoneRes = value;
		}
	}

	internal virtual Label lblSearchEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpSearchEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = dtpSearchEndDate_KeyPress;
			if (_dtpSearchEndDate != null)
			{
				_dtpSearchEndDate.KeyPress -= value2;
			}
			_dtpSearchEndDate = value;
			if (_dtpSearchEndDate != null)
			{
				_dtpSearchEndDate.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtSearchMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchMobilePhone_KeyPress;
			if (_txtSearchMobilePhone != null)
			{
				_txtSearchMobilePhone.KeyPress -= value2;
			}
			_txtSearchMobilePhone = value;
			if (_txtSearchMobilePhone != null)
			{
				_txtSearchMobilePhone.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblSearchMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchMobile = value;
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

	internal virtual GroupBox grpMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMain = value;
		}
	}

	internal virtual TextBox txtSearchSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSearchSpouseName_KeyPress;
			if (_txtSearchSpouseName != null)
			{
				_txtSearchSpouseName.KeyPress -= value2;
			}
			_txtSearchSpouseName = value;
			if (_txtSearchSpouseName != null)
			{
				_txtSearchSpouseName.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblSearchSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchSpouseName = value;
		}
	}

	internal virtual DateTimePicker dtpAnniversary
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAnniversary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAnniversary = value;
		}
	}

	internal virtual GroupBox grpCustomerRef
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerRef = value;
		}
	}

	internal virtual Label lblRefPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefPhone = value;
		}
	}

	internal virtual TextBox txtRefPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefPhone = value;
		}
	}

	internal virtual Label lblRefName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefName = value;
		}
	}

	internal virtual TextBox txtRefName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefName = value;
		}
	}

	internal virtual Label lblCustomerRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerRefNo = value;
		}
	}

	internal virtual TextBox txtCustomerRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerRefNo_Validated;
			if (_txtCustomerRefNo != null)
			{
				_txtCustomerRefNo.Validated -= value2;
			}
			_txtCustomerRefNo = value;
			if (_txtCustomerRefNo != null)
			{
				_txtCustomerRefNo.Validated += value2;
			}
		}
	}

	internal virtual TextBox txtCustomerOccupation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerOccupation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerOccupation = value;
		}
	}

	internal virtual Label lblCustomerDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerDisc = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLAccount = value;
		}
	}

	internal virtual Label lblCustomerOccuptaion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerOccuptaion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerOccuptaion = value;
		}
	}

	internal virtual TextBox txtCustomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerNo_Validated;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.Validated -= value2;
			}
			_txtCustomerNo = value;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.Validated += value2;
			}
		}
	}

	internal virtual TextBox txtPhoneOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhoneOffice = value;
		}
	}

	internal virtual TextBox txtCustomerDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustomerDisc_TextChanged;
			EventHandler value3 = txtCustomerDisc_Validated;
			if (_txtCustomerDisc != null)
			{
				_txtCustomerDisc.TextChanged -= value2;
				_txtCustomerDisc.Validated -= value3;
			}
			_txtCustomerDisc = value;
			if (_txtCustomerDisc != null)
			{
				_txtCustomerDisc.TextChanged += value2;
				_txtCustomerDisc.Validated += value3;
			}
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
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

	internal virtual TextBox lblShopCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopCode = value;
		}
	}

	internal virtual GroupBox grpdates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpdates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpdates = value;
		}
	}

	internal virtual CheckBox chkDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDates_CheckedChanged;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged -= value2;
			}
			_chkDates = value;
			if (_chkDates != null)
			{
				_chkDates.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpCreditInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCreditInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCreditInfo = value;
		}
	}

	internal virtual GroupBox grpOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOpeningBalance = value;
		}
	}

	internal virtual Label lblOpeningDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningDate = value;
		}
	}

	internal virtual DateTimePicker dtpOpening
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpOpening;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpOpening = value;
		}
	}

	internal virtual Label lblCustOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustOpeningBalance = value;
		}
	}

	internal virtual TextBox txtCustOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCustOpeningBalance_LostFocus;
			if (_txtCustOpeningBalance != null)
			{
				_txtCustOpeningBalance.LostFocus -= value2;
			}
			_txtCustOpeningBalance = value;
			if (_txtCustOpeningBalance != null)
			{
				_txtCustOpeningBalance.LostFocus += value2;
			}
		}
	}

	internal virtual Label lblCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditLimit = value;
		}
	}

	internal virtual TextBox txtCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCreditLimit_TextChanged;
			EventHandler value3 = txtCreditLimit_LostFocus;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.TextChanged -= value2;
				_txtCreditLimit.LostFocus -= value3;
			}
			_txtCreditLimit = value;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.TextChanged += value2;
				_txtCreditLimit.LostFocus += value3;
			}
		}
	}

	internal virtual CheckBox chkAllowCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllowCredit_CheckedChanged;
			if (_chkAllowCredit != null)
			{
				_chkAllowCredit.CheckedChanged -= value2;
			}
			_chkAllowCredit = value;
			if (_chkAllowCredit != null)
			{
				_chkAllowCredit.CheckedChanged += value2;
			}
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

	internal virtual TextBox txtSearchCustAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCustAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCustAdd = value;
		}
	}

	internal virtual Label lblSearchCustAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchCustAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchCustAdd = value;
		}
	}

	internal virtual GroupBox grpGenderInformation
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGenderInformation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGenderInformation = value;
		}
	}

	internal virtual Label lblSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSpouseName = value;
		}
	}

	internal virtual TextBox txtSpouseName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSpouseName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSpouseName = value;
		}
	}

	internal virtual ComboBox cboGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboGender = value;
		}
	}

	internal virtual Label lblGender
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGender = value;
		}
	}

	internal virtual CheckBox chkRefreshColl
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRefreshColl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRefreshColl = value;
		}
	}

	internal virtual Label lblAlternateCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAlternateCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAlternateCardNo = value;
		}
	}

	internal virtual TextBox txtAlternateCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlternateCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAlternateCardNo_TextChanged;
			if (_txtAlternateCardNo != null)
			{
				_txtAlternateCardNo.TextChanged -= value2;
			}
			_txtAlternateCardNo = value;
			if (_txtAlternateCardNo != null)
			{
				_txtAlternateCardNo.TextChanged += value2;
			}
		}
	}

	internal virtual MaskedTextBox MskCustomerNIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _MskCustomerNIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MskCustomerNIC = value;
		}
	}

	internal virtual Label lblCustomerNIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerNIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerNIC = value;
		}
	}

	internal virtual TextBox txtfamilyCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtfamilyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtfamilyCode_TextChanged;
			if (_txtfamilyCode != null)
			{
				_txtfamilyCode.TextChanged -= value2;
			}
			_txtfamilyCode = value;
			if (_txtfamilyCode != null)
			{
				_txtfamilyCode.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblFamilyCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFamilyCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFamilyCode = value;
		}
	}

	internal virtual Button btnRenewCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRenewCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnRenewCard != null)
			{
				_btnRenewCard.Click -= value2;
			}
			_btnRenewCard = value;
			if (_btnRenewCard != null)
			{
				_btnRenewCard.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpCardRenewalReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCardRenewalReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCardRenewalReason = value;
		}
	}

	internal virtual TextBox txtRenewRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRenewRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRenewRemarks = value;
		}
	}

	internal virtual DateTimePicker dtpRenewDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpRenewDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpRenewDate = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbCardRenewReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCardRenewReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCardRenewReason = value;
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

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual Label lblEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndDate = value;
		}
	}

	internal virtual GridEXExporter GridEXExporter1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEXExporter1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEXExporter1 = value;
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

	internal virtual MaskedTextBox MaskedCNICSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _MaskedCNICSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MaskedCNICSearch = value;
		}
	}

	internal virtual TextBox txtAlterCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAlterCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAlterCardNo = value;
		}
	}

	internal virtual Label lblAlterCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAlterCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAlterCardNo = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual TextBox txtGSTRegNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGSTRegNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGSTRegNo = value;
		}
	}

	internal virtual TextBox txtThirdPartyIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtThirdPartyIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtThirdPartyIntegration = value;
		}
	}

	internal virtual Label lblThirdPartyIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblThirdPartyIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblThirdPartyIntegration = value;
		}
	}

	internal virtual ComboBox cmbCustTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCustTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCustTitle = value;
		}
	}

	internal virtual CheckBox chkHomeDeliveryCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHomeDeliveryCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHomeDeliveryCustomer = value;
		}
	}

	internal virtual ComboBox cboMobileNetwork
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboMobileNetwork;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboMobileNetwork = value;
		}
	}

	internal virtual TextBox txtInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNo = value;
		}
	}

	internal virtual ComboBox cboMaritalStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboMaritalStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboMaritalStatus = value;
		}
	}

	internal virtual Label lblInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvoiceNo = value;
		}
	}

	internal virtual Label lblMaritalStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMaritalStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMaritalStatus = value;
		}
	}

	internal virtual ComboBox cmbCustomerTypeSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCustomerTypeSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCustomerTypeSearch = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnCustomerAccountOpening
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerAccountOpening;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerAccountOpening_Click;
			if (_btnCustomerAccountOpening != null)
			{
				_btnCustomerAccountOpening.Click -= value2;
			}
			_btnCustomerAccountOpening = value;
			if (_btnCustomerAccountOpening != null)
			{
				_btnCustomerAccountOpening.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerReceipt_Click;
			if (_btnCustomerReceipt != null)
			{
				_btnCustomerReceipt.Click -= value2;
			}
			_btnCustomerReceipt = value;
			if (_btnCustomerReceipt != null)
			{
				_btnCustomerReceipt.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerPayment_Click;
			if (_btnCustomerPayment != null)
			{
				_btnCustomerPayment.Click -= value2;
			}
			_btnCustomerPayment = value;
			if (_btnCustomerPayment != null)
			{
				_btnCustomerPayment.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSystemConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSystemConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSystemConfiguration_Click;
			if (_btnSystemConfiguration != null)
			{
				_btnSystemConfiguration.Click -= value2;
			}
			_btnSystemConfiguration = value;
			if (_btnSystemConfiguration != null)
			{
				_btnSystemConfiguration.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMembershipMailingLabelsPrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMembershipMailingLabelsPrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMembershipMailingLabelsPrinting_Click;
			if (_btnMembershipMailingLabelsPrinting != null)
			{
				_btnMembershipMailingLabelsPrinting.Click -= value2;
			}
			_btnMembershipMailingLabelsPrinting = value;
			if (_btnMembershipMailingLabelsPrinting != null)
			{
				_btnMembershipMailingLabelsPrinting.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerGroupType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerGroupType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerGroupType_Click;
			if (_btnCustomerGroupType != null)
			{
				_btnCustomerGroupType.Click -= value2;
			}
			_btnCustomerGroupType = value;
			if (_btnCustomerGroupType != null)
			{
				_btnCustomerGroupType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerType_Click;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click -= value2;
			}
			_btnCustomerType = value;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMembershipCardsPrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMembershipCardsPrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMembershipCardsPrinting_Click;
			if (_btnMembershipCardsPrinting != null)
			{
				_btnMembershipCardsPrinting.Click -= value2;
			}
			_btnMembershipCardsPrinting = value;
			if (_btnMembershipCardsPrinting != null)
			{
				_btnMembershipCardsPrinting.Click += value2;
			}
		}
	}

	public frmCustomerInfo()
	{
		base.Resize += frmCustomerPayment_Resize;
		base.Load += frmCustomerPayment_Load;
		base.Activated += frmCustomerPayment_Activated;
		base.KeyDown += frmCustomerPayment_KeyDown;
		base.FormClosing += frmCustomerInfo_FormClosing;
		__ENCAddToList(this);
		blnMemberCodeChanged = false;
		strCustSecurityCode = string.Empty;
		objdall = new SMSConfigurationDAL();
		isAutoActivate = false;
		isUniqueMobileNo = false;
		OldCustomerTypeID = 0;
		checkEmptyCNIC = string.Empty;
		MaxisTokenKey = string.Empty;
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
		this.components = new System.ComponentModel.Container();
		this.TabCustomer = new System.Windows.Forms.TabControl();
		this.TabPgCustomerInfo = new System.Windows.Forms.TabPage();
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.grpCustomerBasicInfo = new System.Windows.Forms.GroupBox();
		this.chkRefreshColl = new System.Windows.Forms.CheckBox();
		this.cmbCustTitle = new System.Windows.Forms.ComboBox();
		this.cboMaritalStatus = new System.Windows.Forms.ComboBox();
		this.lblShopCode = new System.Windows.Forms.TextBox();
		this.lblMaritalStatus = new System.Windows.Forms.Label();
		this.dtpAnniversary = new System.Windows.Forms.DateTimePicker();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.txtCustomerNo = new System.Windows.Forms.TextBox();
		this.lblAnniversary = new System.Windows.Forms.Label();
		this.grpCustomerRef = new System.Windows.Forms.GroupBox();
		this.lblRefPhone = new System.Windows.Forms.Label();
		this.txtRefPhone = new System.Windows.Forms.TextBox();
		this.lblRefName = new System.Windows.Forms.Label();
		this.txtRefName = new System.Windows.Forms.TextBox();
		this.lblCustomerRefNo = new System.Windows.Forms.Label();
		this.txtCustomerRefNo = new System.Windows.Forms.TextBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.txtStatus = new System.Windows.Forms.TextBox();
		this.lblExpiryDate = new System.Windows.Forms.Label();
		this.dtpDOB = new System.Windows.Forms.DateTimePicker();
		this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.lblDOB = new System.Windows.Forms.Label();
		this.cboCustomerGroup = new System.Windows.Forms.ComboBox();
		this.lblCustomerGrp = new System.Windows.Forms.Label();
		this.cboCustomerType = new System.Windows.Forms.ComboBox();
		this.lblCustomerType = new System.Windows.Forms.Label();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.grpCustomerContact = new System.Windows.Forms.GroupBox();
		this.grpGenderInformation = new System.Windows.Forms.GroupBox();
		this.lblSpouseName = new System.Windows.Forms.Label();
		this.txtSpouseName = new System.Windows.Forms.TextBox();
		this.cboGender = new System.Windows.Forms.ComboBox();
		this.lblGender = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblAlternateCardNo = new System.Windows.Forms.Label();
		this.txtAlternateCardNo = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.lblGLAcc = new System.Windows.Forms.Label();
		this.txtCustomerOccupation = new System.Windows.Forms.TextBox();
		this.lblCustomerOccuptaion = new System.Windows.Forms.Label();
		this.grpCustomerContact1 = new System.Windows.Forms.GroupBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.cboArea = new System.Windows.Forms.ComboBox();
		this.lblArea = new System.Windows.Forms.Label();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.cboCity = new System.Windows.Forms.ComboBox();
		this.lblCity = new System.Windows.Forms.Label();
		this.grpCustomerContact2 = new System.Windows.Forms.GroupBox();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.lblInvoiceNo = new System.Windows.Forms.Label();
		this.cboMobileNetwork = new System.Windows.Forms.ComboBox();
		this.txtThirdPartyIntegration = new System.Windows.Forms.TextBox();
		this.txtGSTRegNo = new System.Windows.Forms.TextBox();
		this.lblThirdPartyIntegration = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.lblFax = new System.Windows.Forms.Label();
		this.txtFax = new System.Windows.Forms.TextBox();
		this.lblPhoneOffice = new System.Windows.Forms.Label();
		this.txtPhoneOffice = new System.Windows.Forms.TextBox();
		this.lblEmail = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.lblMobilePhone = new System.Windows.Forms.Label();
		this.ChkMailingStatus = new System.Windows.Forms.CheckBox();
		this.txtMobilePhone = new System.Windows.Forms.TextBox();
		this.lblPhoneRes = new System.Windows.Forms.Label();
		this.txtPhoneRes = new System.Windows.Forms.TextBox();
		this.grpCustomerContact3 = new System.Windows.Forms.GroupBox();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.MskCustomerNIC = new System.Windows.Forms.MaskedTextBox();
		this.lblCustomerNIC = new System.Windows.Forms.Label();
		this.txtfamilyCode = new System.Windows.Forms.TextBox();
		this.lblFamilyCode = new System.Windows.Forms.Label();
		this.grpCreditInfo = new System.Windows.Forms.GroupBox();
		this.grpOpeningBalance = new System.Windows.Forms.GroupBox();
		this.lblOpeningDate = new System.Windows.Forms.Label();
		this.dtpOpening = new System.Windows.Forms.DateTimePicker();
		this.lblCustOpeningBalance = new System.Windows.Forms.Label();
		this.txtCustOpeningBalance = new System.Windows.Forms.TextBox();
		this.lblCreditLimit = new System.Windows.Forms.Label();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.chkAllowCredit = new System.Windows.Forms.CheckBox();
		this.grpDuplicate_Renewal = new System.Windows.Forms.GroupBox();
		this.btnRenewCard = new System.Windows.Forms.Button();
		this.optRenewCard = new System.Windows.Forms.RadioButton();
		this.optDuplicateCard = new System.Windows.Forms.RadioButton();
		this.optNone = new System.Windows.Forms.RadioButton();
		this.grpMembershipFeePayment = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.lblCardType = new System.Windows.Forms.Label();
		this.optCreditPayment = new System.Windows.Forms.RadioButton();
		this.optCashPayment = new System.Windows.Forms.RadioButton();
		this.grpCustomerInvoice = new System.Windows.Forms.GroupBox();
		this.lblCustomerDisc = new System.Windows.Forms.Label();
		this.txtCustomerDisc = new System.Windows.Forms.TextBox();
		this.lblTotalPayable = new System.Windows.Forms.Label();
		this.txtTotalPayable = new System.Windows.Forms.TextBox();
		this.lblShopDisc = new System.Windows.Forms.Label();
		this.txtShopDisc = new System.Windows.Forms.TextBox();
		this.lblMembershipFee = new System.Windows.Forms.Label();
		this.txtMembershipFee = new System.Windows.Forms.TextBox();
		this.grpCardRenewalReason = new System.Windows.Forms.GroupBox();
		this.txtRenewRemarks = new System.Windows.Forms.TextBox();
		this.dtpRenewDate = new System.Windows.Forms.DateTimePicker();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.cmbCardRenewReason = new System.Windows.Forms.ComboBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.TabPgCustomerView = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkHomeDeliveryCustomer = new System.Windows.Forms.CheckBox();
		this.chkOnlyShopCustomer = new System.Windows.Forms.CheckBox();
		this.grpSeacrhCriteria = new System.Windows.Forms.GroupBox();
		this.cmbCustomerTypeSearch = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.txtAlterCardNo = new System.Windows.Forms.TextBox();
		this.lblAlterCardNo = new System.Windows.Forms.Label();
		this.MaskedCNICSearch = new System.Windows.Forms.MaskedTextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtSearchCustAdd = new System.Windows.Forms.TextBox();
		this.lblSearchCustAdd = new System.Windows.Forms.Label();
		this.grpdates = new System.Windows.Forms.GroupBox();
		this.chkDates = new System.Windows.Forms.CheckBox();
		this.dtpSearchStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblSearchStartDate = new System.Windows.Forms.Label();
		this.lblSearchEndDate = new System.Windows.Forms.Label();
		this.dtpSearchEndDate = new System.Windows.Forms.DateTimePicker();
		this.txtSearchSpouseName = new System.Windows.Forms.TextBox();
		this.lblSearchSpouseName = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtSearchMobilePhone = new System.Windows.Forms.TextBox();
		this.lblSearchMobile = new System.Windows.Forms.Label();
		this.txtSearchPhoneOff = new System.Windows.Forms.TextBox();
		this.lblSeacrhPhoneOff = new System.Windows.Forms.Label();
		this.txtSearchPhoneRes = new System.Windows.Forms.TextBox();
		this.lblSearchPhoneRes = new System.Windows.Forms.Label();
		this.txtSearchCustomerName = new System.Windows.Forms.TextBox();
		this.lblCustomerSearchName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerAccountOpening = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerReceipt = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerPayment = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSystemConfiguration = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerGroupType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMembershipCardsPrinting = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMembershipMailingLabelsPrinting = new System.Windows.Forms.ToolStripMenuItem();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TextBox6 = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TextBox7 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TextBox8 = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.TextBox10 = new System.Windows.Forms.TextBox();
		this.TextBox11 = new System.Windows.Forms.TextBox();
		this.TextBox12 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.GridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter(this.components);
		this.txtGLAccount = new Candela.uiCtrlGLAccount();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.TabCustomer.SuspendLayout();
		this.TabPgCustomerInfo.SuspendLayout();
		this.grpMain.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.grpCustomerBasicInfo.SuspendLayout();
		this.grpCustomerRef.SuspendLayout();
		this.grpCustomerContact.SuspendLayout();
		this.grpGenderInformation.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpCustomerContact1.SuspendLayout();
		this.grpCustomerContact2.SuspendLayout();
		this.grpCustomerContact3.SuspendLayout();
		this.grpCreditInfo.SuspendLayout();
		this.grpOpeningBalance.SuspendLayout();
		this.grpDuplicate_Renewal.SuspendLayout();
		this.grpMembershipFeePayment.SuspendLayout();
		this.grpCustomerInvoice.SuspendLayout();
		this.grpCardRenewalReason.SuspendLayout();
		this.TabPgCustomerView.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.grpSeacrhCriteria.SuspendLayout();
		this.grpdates.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCustomer.Controls.Add(this.TabPgCustomerInfo);
		this.TabCustomer.Controls.Add(this.TabPgCustomerView);
		System.Windows.Forms.TabControl tabCustomer = this.TabCustomer;
		System.Drawing.Point location = new System.Drawing.Point(3, 1);
		tabCustomer.Location = location;
		System.Windows.Forms.TabControl tabCustomer2 = this.TabCustomer;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomer2.Margin = margin;
		this.TabCustomer.Name = "TabCustomer";
		System.Windows.Forms.TabControl tabCustomer3 = this.TabCustomer;
		location = new System.Drawing.Point(0, 0);
		tabCustomer3.Padding = location;
		this.TabCustomer.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomer4 = this.TabCustomer;
		System.Drawing.Size size = new System.Drawing.Size(1022, 558);
		tabCustomer4.Size = size;
		this.TabCustomer.TabIndex = 0;
		this.TabCustomer.TabStop = false;
		this.TabPgCustomerInfo.Controls.Add(this.grpMain);
		System.Windows.Forms.TabPage tabPgCustomerInfo = this.TabPgCustomerInfo;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerInfo.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerInfo2 = this.TabPgCustomerInfo;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerInfo2.Margin = margin;
		this.TabPgCustomerInfo.Name = "TabPgCustomerInfo";
		System.Windows.Forms.TabPage tabPgCustomerInfo3 = this.TabPgCustomerInfo;
		size = new System.Drawing.Size(1014, 532);
		tabPgCustomerInfo3.Size = size;
		this.TabPgCustomerInfo.TabIndex = 0;
		this.TabPgCustomerInfo.Text = "Customer Info";
		this.TabPgCustomerInfo.UseVisualStyleBackColor = true;
		this.grpMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpMain.Controls.Add(this.FlowLayoutPanel1);
		this.grpMain.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpMain;
		location = new System.Drawing.Point(5, 1);
		groupBox.Location = location;
		this.grpMain.Name = "grpMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpMain;
		size = new System.Drawing.Size(1013, 528);
		groupBox2.Size = size;
		this.grpMain.TabIndex = 0;
		this.grpMain.TabStop = false;
		this.FlowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.FlowLayoutPanel1.Controls.Add(this.grpCustomerBasicInfo);
		this.FlowLayoutPanel1.Controls.Add(this.grpCustomerContact);
		this.FlowLayoutPanel1.Controls.Add(this.grpCreditInfo);
		this.FlowLayoutPanel1.Controls.Add(this.grpDuplicate_Renewal);
		this.FlowLayoutPanel1.Controls.Add(this.grpMembershipFeePayment);
		this.FlowLayoutPanel1.Controls.Add(this.grpCustomerInvoice);
		this.FlowLayoutPanel1.Controls.Add(this.grpCardRenewalReason);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(3, 12);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(1010, 510);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 10;
		this.grpCustomerBasicInfo.Controls.Add(this.chkRefreshColl);
		this.grpCustomerBasicInfo.Controls.Add(this.cmbCustTitle);
		this.grpCustomerBasicInfo.Controls.Add(this.cboMaritalStatus);
		this.grpCustomerBasicInfo.Controls.Add(this.lblShopCode);
		this.grpCustomerBasicInfo.Controls.Add(this.lblMaritalStatus);
		this.grpCustomerBasicInfo.Controls.Add(this.dtpAnniversary);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCustomerName);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCustomerNo);
		this.grpCustomerBasicInfo.Controls.Add(this.lblAnniversary);
		this.grpCustomerBasicInfo.Controls.Add(this.grpCustomerRef);
		this.grpCustomerBasicInfo.Controls.Add(this.lblStatus);
		this.grpCustomerBasicInfo.Controls.Add(this.dtpStartDate);
		this.grpCustomerBasicInfo.Controls.Add(this.txtStatus);
		this.grpCustomerBasicInfo.Controls.Add(this.lblExpiryDate);
		this.grpCustomerBasicInfo.Controls.Add(this.dtpDOB);
		this.grpCustomerBasicInfo.Controls.Add(this.dtpExpiryDate);
		this.grpCustomerBasicInfo.Controls.Add(this.lblStartDate);
		this.grpCustomerBasicInfo.Controls.Add(this.lblDOB);
		this.grpCustomerBasicInfo.Controls.Add(this.cboCustomerGroup);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomerGrp);
		this.grpCustomerBasicInfo.Controls.Add(this.cboCustomerType);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomerType);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomer);
		this.grpCustomerBasicInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpCustomerBasicInfo;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.grpCustomerBasicInfo.Name = "grpCustomerBasicInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCustomerBasicInfo;
		size = new System.Drawing.Size(1001, 101);
		groupBox4.Size = size;
		this.grpCustomerBasicInfo.TabIndex = 0;
		this.grpCustomerBasicInfo.TabStop = false;
		this.grpCustomerBasicInfo.Text = "Customer Info";
		this.chkRefreshColl.AutoSize = true;
		this.chkRefreshColl.Checked = true;
		this.chkRefreshColl.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkRefreshColl;
		location = new System.Drawing.Point(910, -1);
		checkBox.Location = location;
		this.chkRefreshColl.Name = "chkRefreshColl";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRefreshColl;
		size = new System.Drawing.Size(63, 17);
		checkBox2.Size = size;
		this.chkRefreshColl.TabIndex = 6;
		this.chkRefreshColl.Text = "Refresh";
		this.chkRefreshColl.UseVisualStyleBackColor = true;
		this.cmbCustTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.cmbCustTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbCustTitle.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCustTitle;
		location = new System.Drawing.Point(222, 15);
		comboBox.Location = location;
		this.cmbCustTitle.Name = "cmbCustTitle";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCustTitle;
		size = new System.Drawing.Size(115, 21);
		comboBox2.Size = size;
		this.cmbCustTitle.TabIndex = 2;
		this.cboMaritalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboMaritalStatus.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboMaritalStatus;
		location = new System.Drawing.Point(633, 65);
		comboBox3.Location = location;
		this.cboMaritalStatus.Name = "cboMaritalStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cboMaritalStatus;
		size = new System.Drawing.Size(101, 21);
		comboBox4.Size = size;
		this.cboMaritalStatus.TabIndex = 4;
		this.cboMaritalStatus.Tag = "";
		System.Windows.Forms.TextBox textBox = this.lblShopCode;
		location = new System.Drawing.Point(94, 15);
		textBox.Location = location;
		this.lblShopCode.MaxLength = 15;
		this.lblShopCode.Name = "lblShopCode";
		this.lblShopCode.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.lblShopCode;
		size = new System.Drawing.Size(41, 20);
		textBox2.Size = size;
		this.lblShopCode.TabIndex = 998;
		this.lblShopCode.TabStop = false;
		this.lblShopCode.Tag = "IsRequired";
		this.lblMaritalStatus.AutoSize = true;
		System.Windows.Forms.Label label = this.lblMaritalStatus;
		location = new System.Drawing.Point(562, 69);
		label.Location = location;
		this.lblMaritalStatus.Name = "lblMaritalStatus";
		System.Windows.Forms.Label label2 = this.lblMaritalStatus;
		size = new System.Drawing.Size(71, 13);
		label2.Size = size;
		this.lblMaritalStatus.TabIndex = 0;
		this.lblMaritalStatus.Text = "Marital Status";
		this.dtpAnniversary.CustomFormat = "dd/MM/yyyy";
		this.dtpAnniversary.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpAnniversary;
		location = new System.Drawing.Point(284, 68);
		dateTimePicker.Location = location;
		this.dtpAnniversary.Name = "dtpAnniversary";
		this.dtpAnniversary.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpAnniversary;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker2.Size = size;
		this.dtpAnniversary.TabIndex = 16;
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerName;
		location = new System.Drawing.Point(345, 15);
		textBox3.Location = location;
		this.txtCustomerName.MaxLength = 500;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerName;
		size = new System.Drawing.Size(388, 20);
		textBox4.Size = size;
		this.txtCustomerName.TabIndex = 1;
		this.txtCustomerName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtCustomerNo;
		location = new System.Drawing.Point(141, 15);
		textBox5.Location = location;
		this.txtCustomerNo.MaxLength = 15;
		this.txtCustomerNo.Name = "txtCustomerNo";
		System.Windows.Forms.TextBox textBox6 = this.txtCustomerNo;
		size = new System.Drawing.Size(74, 20);
		textBox6.Size = size;
		this.txtCustomerNo.TabIndex = 1;
		this.txtCustomerNo.TabStop = false;
		this.txtCustomerNo.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblAnniversary;
		location = new System.Drawing.Point(222, 71);
		label3.Location = location;
		this.lblAnniversary.Name = "lblAnniversary";
		System.Windows.Forms.Label label4 = this.lblAnniversary;
		size = new System.Drawing.Size(69, 15);
		label4.Size = size;
		this.lblAnniversary.TabIndex = 15;
		this.lblAnniversary.Text = "Anniversary";
		this.grpCustomerRef.Controls.Add(this.lblRefPhone);
		this.grpCustomerRef.Controls.Add(this.txtRefPhone);
		this.grpCustomerRef.Controls.Add(this.lblRefName);
		this.grpCustomerRef.Controls.Add(this.txtRefName);
		this.grpCustomerRef.Controls.Add(this.lblCustomerRefNo);
		this.grpCustomerRef.Controls.Add(this.txtCustomerRefNo);
		this.grpCustomerRef.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpCustomerRef;
		location = new System.Drawing.Point(739, 7);
		groupBox5.Location = location;
		this.grpCustomerRef.Name = "grpCustomerRef";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCustomerRef;
		size = new System.Drawing.Size(255, 90);
		groupBox6.Size = size;
		this.grpCustomerRef.TabIndex = 4;
		this.grpCustomerRef.TabStop = false;
		this.grpCustomerRef.Text = "Customer Reference";
		System.Windows.Forms.Label label5 = this.lblRefPhone;
		location = new System.Drawing.Point(7, 70);
		label5.Location = location;
		this.lblRefPhone.Name = "lblRefPhone";
		System.Windows.Forms.Label label6 = this.lblRefPhone;
		size = new System.Drawing.Size(101, 17);
		label6.Size = size;
		this.lblRefPhone.TabIndex = 4;
		this.lblRefPhone.Text = "Phone";
		System.Windows.Forms.TextBox textBox7 = this.txtRefPhone;
		location = new System.Drawing.Point(114, 67);
		textBox7.Location = location;
		this.txtRefPhone.MaxLength = 15;
		this.txtRefPhone.Name = "txtRefPhone";
		this.txtRefPhone.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtRefPhone;
		size = new System.Drawing.Size(136, 20);
		textBox8.Size = size;
		this.txtRefPhone.TabIndex = 5;
		this.txtRefPhone.TabStop = false;
		this.txtRefPhone.Tag = "";
		System.Windows.Forms.Label label7 = this.lblRefName;
		location = new System.Drawing.Point(7, 44);
		label7.Location = location;
		this.lblRefName.Name = "lblRefName";
		System.Windows.Forms.Label label8 = this.lblRefName;
		size = new System.Drawing.Size(101, 17);
		label8.Size = size;
		this.lblRefName.TabIndex = 2;
		this.lblRefName.Text = "Name";
		System.Windows.Forms.TextBox textBox9 = this.txtRefName;
		location = new System.Drawing.Point(114, 41);
		textBox9.Location = location;
		this.txtRefName.MaxLength = 15;
		this.txtRefName.Name = "txtRefName";
		this.txtRefName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtRefName;
		size = new System.Drawing.Size(136, 20);
		textBox10.Size = size;
		this.txtRefName.TabIndex = 3;
		this.txtRefName.TabStop = false;
		this.txtRefName.Tag = "";
		System.Windows.Forms.Label label9 = this.lblCustomerRefNo;
		location = new System.Drawing.Point(7, 18);
		label9.Location = location;
		this.lblCustomerRefNo.Name = "lblCustomerRefNo";
		System.Windows.Forms.Label label10 = this.lblCustomerRefNo;
		size = new System.Drawing.Size(101, 17);
		label10.Size = size;
		this.lblCustomerRefNo.TabIndex = 0;
		this.lblCustomerRefNo.Text = "Customer Ref No";
		System.Windows.Forms.TextBox textBox11 = this.txtCustomerRefNo;
		location = new System.Drawing.Point(114, 15);
		textBox11.Location = location;
		this.txtCustomerRefNo.MaxLength = 15;
		this.txtCustomerRefNo.Name = "txtCustomerRefNo";
		System.Windows.Forms.TextBox textBox12 = this.txtCustomerRefNo;
		size = new System.Drawing.Size(136, 20);
		textBox12.Size = size;
		this.txtCustomerRefNo.TabIndex = 1;
		this.txtCustomerRefNo.Tag = "";
		System.Windows.Forms.Label label11 = this.lblStatus;
		location = new System.Drawing.Point(563, 44);
		label11.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label12 = this.lblStatus;
		size = new System.Drawing.Size(44, 15);
		label12.Size = size;
		this.lblStatus.TabIndex = 11;
		this.lblStatus.Text = "Status";
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStartDate;
		location = new System.Drawing.Point(284, 40);
		dateTimePicker3.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStartDate;
		size = new System.Drawing.Size(110, 20);
		dateTimePicker4.Size = size;
		this.dtpStartDate.TabIndex = 8;
		System.Windows.Forms.TextBox textBox13 = this.txtStatus;
		location = new System.Drawing.Point(633, 41);
		textBox13.Location = location;
		this.txtStatus.MaxLength = 25;
		this.txtStatus.Name = "txtStatus";
		this.txtStatus.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtStatus;
		size = new System.Drawing.Size(100, 20);
		textBox14.Size = size;
		this.txtStatus.TabIndex = 12;
		this.txtStatus.TabStop = false;
		this.txtStatus.Tag = "";
		System.Windows.Forms.Label label13 = this.lblExpiryDate;
		location = new System.Drawing.Point(394, 43);
		label13.Location = location;
		this.lblExpiryDate.Name = "lblExpiryDate";
		System.Windows.Forms.Label label14 = this.lblExpiryDate;
		size = new System.Drawing.Size(64, 17);
		label14.Size = size;
		this.lblExpiryDate.TabIndex = 9;
		this.lblExpiryDate.Text = "Expiry Date";
		this.dtpDOB.CustomFormat = "dd/MM/yyyy";
		this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDOB;
		location = new System.Drawing.Point(459, 66);
		dateTimePicker5.Location = location;
		this.dtpDOB.Name = "dtpDOB";
		this.dtpDOB.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDOB;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtpDOB.TabIndex = 18;
		this.dtpExpiryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpExpiryDate;
		location = new System.Drawing.Point(459, 41);
		dateTimePicker7.Location = location;
		this.dtpExpiryDate.Name = "dtpExpiryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpExpiryDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker8.Size = size;
		this.dtpExpiryDate.TabIndex = 10;
		System.Windows.Forms.Label label15 = this.lblStartDate;
		location = new System.Drawing.Point(221, 42);
		label15.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label16 = this.lblStartDate;
		size = new System.Drawing.Size(61, 17);
		label16.Size = size;
		this.lblStartDate.TabIndex = 7;
		this.lblStartDate.Text = "Start Date";
		System.Windows.Forms.Label label17 = this.lblDOB;
		location = new System.Drawing.Point(396, 69);
		label17.Location = location;
		this.lblDOB.Name = "lblDOB";
		System.Windows.Forms.Label label18 = this.lblDOB;
		size = new System.Drawing.Size(44, 17);
		label18.Size = size;
		this.lblDOB.TabIndex = 17;
		this.lblDOB.Text = "DOB";
		this.cboCustomerGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCustomerGroup;
		location = new System.Drawing.Point(94, 68);
		comboBox5.Location = location;
		this.cboCustomerGroup.Name = "cboCustomerGroup";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCustomerGroup;
		size = new System.Drawing.Size(121, 21);
		comboBox6.Size = size;
		this.cboCustomerGroup.TabIndex = 14;
		this.cboCustomerGroup.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblCustomerGrp;
		location = new System.Drawing.Point(6, 71);
		label19.Location = location;
		this.lblCustomerGrp.Name = "lblCustomerGrp";
		System.Windows.Forms.Label label20 = this.lblCustomerGrp;
		size = new System.Drawing.Size(92, 15);
		label20.Size = size;
		this.lblCustomerGrp.TabIndex = 13;
		this.lblCustomerGrp.Text = "Customer Group";
		this.cboCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboCustomerType;
		location = new System.Drawing.Point(93, 41);
		comboBox7.Location = location;
		this.cboCustomerType.Name = "cboCustomerType";
		System.Windows.Forms.ComboBox comboBox8 = this.cboCustomerType;
		size = new System.Drawing.Size(122, 21);
		comboBox8.Size = size;
		this.cboCustomerType.TabIndex = 6;
		this.cboCustomerType.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblCustomerType;
		location = new System.Drawing.Point(6, 44);
		label21.Location = location;
		this.lblCustomerType.Name = "lblCustomerType";
		System.Windows.Forms.Label label22 = this.lblCustomerType;
		size = new System.Drawing.Size(92, 15);
		label22.Size = size;
		this.lblCustomerType.TabIndex = 5;
		this.lblCustomerType.Text = "Customer Type";
		System.Windows.Forms.Label label23 = this.lblCustomer;
		location = new System.Drawing.Point(6, 18);
		label23.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label24 = this.lblCustomer;
		size = new System.Drawing.Size(92, 15);
		label24.Size = size;
		this.lblCustomer.TabIndex = 0;
		this.lblCustomer.Text = "Customer";
		this.grpCustomerContact.Controls.Add(this.grpGenderInformation);
		this.grpCustomerContact.Controls.Add(this.GroupBox1);
		this.grpCustomerContact.Controls.Add(this.grpCustomerContact1);
		this.grpCustomerContact.Controls.Add(this.grpCustomerContact2);
		this.grpCustomerContact.Controls.Add(this.grpCustomerContact3);
		this.grpCustomerContact.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpCustomerContact;
		location = new System.Drawing.Point(3, 110);
		groupBox7.Location = location;
		this.grpCustomerContact.Name = "grpCustomerContact";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCustomerContact;
		size = new System.Drawing.Size(997, 183);
		groupBox8.Size = size;
		this.grpCustomerContact.TabIndex = 1;
		this.grpCustomerContact.TabStop = false;
		this.grpCustomerContact.Text = "Customer Contact";
		this.grpGenderInformation.Controls.Add(this.lblSpouseName);
		this.grpGenderInformation.Controls.Add(this.txtSpouseName);
		this.grpGenderInformation.Controls.Add(this.cboGender);
		this.grpGenderInformation.Controls.Add(this.lblGender);
		this.grpGenderInformation.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.grpGenderInformation;
		location = new System.Drawing.Point(336, 115);
		groupBox9.Location = location;
		this.grpGenderInformation.Name = "grpGenderInformation";
		System.Windows.Forms.GroupBox groupBox10 = this.grpGenderInformation;
		size = new System.Drawing.Size(232, 65);
		groupBox10.Size = size;
		this.grpGenderInformation.TabIndex = 4;
		this.grpGenderInformation.TabStop = false;
		System.Windows.Forms.Label label25 = this.lblSpouseName;
		location = new System.Drawing.Point(6, 41);
		label25.Location = location;
		this.lblSpouseName.Name = "lblSpouseName";
		System.Windows.Forms.Label label26 = this.lblSpouseName;
		size = new System.Drawing.Size(75, 15);
		label26.Size = size;
		this.lblSpouseName.TabIndex = 6;
		this.lblSpouseName.Text = "Spouse Name";
		System.Windows.Forms.TextBox textBox15 = this.txtSpouseName;
		location = new System.Drawing.Point(81, 40);
		textBox15.Location = location;
		this.txtSpouseName.MaxLength = 50;
		this.txtSpouseName.Name = "txtSpouseName";
		System.Windows.Forms.TextBox textBox16 = this.txtSpouseName;
		size = new System.Drawing.Size(146, 20);
		textBox16.Size = size;
		this.txtSpouseName.TabIndex = 2;
		this.txtSpouseName.Tag = "";
		this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboGender.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboGender;
		location = new System.Drawing.Point(81, 14);
		comboBox9.Location = location;
		this.cboGender.Name = "cboGender";
		System.Windows.Forms.ComboBox comboBox10 = this.cboGender;
		size = new System.Drawing.Size(147, 21);
		comboBox10.Size = size;
		this.cboGender.TabIndex = 1;
		this.cboGender.Tag = "";
		System.Windows.Forms.Label label27 = this.lblGender;
		location = new System.Drawing.Point(11, 16);
		label27.Location = location;
		this.lblGender.Name = "lblGender";
		System.Windows.Forms.Label label28 = this.lblGender;
		size = new System.Drawing.Size(70, 15);
		label28.Size = size;
		this.lblGender.TabIndex = 0;
		this.lblGender.Text = "Gender";
		this.GroupBox1.Controls.Add(this.lblAlternateCardNo);
		this.GroupBox1.Controls.Add(this.txtAlternateCardNo);
		this.GroupBox1.Controls.Add(this.Label15);
		this.GroupBox1.Controls.Add(this.lblGLAcc);
		this.GroupBox1.Controls.Add(this.txtCustomerOccupation);
		this.GroupBox1.Controls.Add(this.txtGLAccount);
		this.GroupBox1.Controls.Add(this.lblCustomerOccuptaion);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(573, 115);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(421, 65);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label29 = this.lblAlternateCardNo;
		location = new System.Drawing.Point(209, 17);
		label29.Location = location;
		this.lblAlternateCardNo.Name = "lblAlternateCardNo";
		System.Windows.Forms.Label label30 = this.lblAlternateCardNo;
		size = new System.Drawing.Size(89, 19);
		label30.Size = size;
		this.lblAlternateCardNo.TabIndex = 2;
		this.lblAlternateCardNo.Text = "Alternate card #";
		System.Windows.Forms.TextBox textBox17 = this.txtAlternateCardNo;
		location = new System.Drawing.Point(301, 12);
		textBox17.Location = location;
		this.txtAlternateCardNo.MaxLength = 100;
		this.txtAlternateCardNo.Name = "txtAlternateCardNo";
		System.Windows.Forms.TextBox textBox18 = this.txtAlternateCardNo;
		size = new System.Drawing.Size(117, 20);
		textBox18.Size = size;
		this.txtAlternateCardNo.TabIndex = 3;
		this.txtAlternateCardNo.Tag = "";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label15;
		location = new System.Drawing.Point(242, 41);
		label31.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label32 = this.Label15;
		size = new System.Drawing.Size(0, 13);
		label32.Size = size;
		this.Label15.TabIndex = 6;
		System.Windows.Forms.Label label33 = this.lblGLAcc;
		location = new System.Drawing.Point(5, 39);
		label33.Location = location;
		this.lblGLAcc.Name = "lblGLAcc";
		System.Windows.Forms.Label label34 = this.lblGLAcc;
		size = new System.Drawing.Size(70, 15);
		label34.Size = size;
		this.lblGLAcc.TabIndex = 4;
		this.lblGLAcc.Text = "GL Account";
		System.Windows.Forms.TextBox textBox19 = this.txtCustomerOccupation;
		location = new System.Drawing.Point(79, 10);
		textBox19.Location = location;
		this.txtCustomerOccupation.MaxLength = 50;
		this.txtCustomerOccupation.Name = "txtCustomerOccupation";
		System.Windows.Forms.TextBox textBox20 = this.txtCustomerOccupation;
		size = new System.Drawing.Size(124, 20);
		textBox20.Size = size;
		this.txtCustomerOccupation.TabIndex = 1;
		this.txtCustomerOccupation.Tag = "";
		System.Windows.Forms.Label label35 = this.lblCustomerOccuptaion;
		location = new System.Drawing.Point(5, 16);
		label35.Location = location;
		this.lblCustomerOccuptaion.Name = "lblCustomerOccuptaion";
		System.Windows.Forms.Label label36 = this.lblCustomerOccuptaion;
		size = new System.Drawing.Size(72, 18);
		label36.Size = size;
		this.lblCustomerOccuptaion.TabIndex = 0;
		this.lblCustomerOccuptaion.Text = " Occupation";
		this.grpCustomerContact1.Controls.Add(this.lblComments);
		this.grpCustomerContact1.Controls.Add(this.txtComments);
		this.grpCustomerContact1.Controls.Add(this.cboArea);
		this.grpCustomerContact1.Controls.Add(this.lblArea);
		this.grpCustomerContact1.Controls.Add(this.lblAddress);
		this.grpCustomerContact1.Controls.Add(this.txtAddress);
		this.grpCustomerContact1.Controls.Add(this.cboCity);
		this.grpCustomerContact1.Controls.Add(this.lblCity);
		this.grpCustomerContact1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.grpCustomerContact1;
		location = new System.Drawing.Point(5, 11);
		groupBox13.Location = location;
		this.grpCustomerContact1.Name = "grpCustomerContact1";
		System.Windows.Forms.GroupBox groupBox14 = this.grpCustomerContact1;
		size = new System.Drawing.Size(411, 104);
		groupBox14.Size = size;
		this.grpCustomerContact1.TabIndex = 0;
		this.grpCustomerContact1.TabStop = false;
		System.Windows.Forms.Label label37 = this.lblComments;
		location = new System.Drawing.Point(231, 41);
		label37.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label38 = this.lblComments;
		size = new System.Drawing.Size(57, 21);
		label38.Size = size;
		this.lblComments.TabIndex = 6;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox21 = this.txtComments;
		location = new System.Drawing.Point(292, 41);
		textBox21.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox22 = this.txtComments;
		size = new System.Drawing.Size(116, 54);
		textBox22.Size = size;
		this.txtComments.TabIndex = 7;
		this.txtComments.Tag = "";
		this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboArea.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cboArea;
		location = new System.Drawing.Point(292, 14);
		comboBox11.Location = location;
		this.cboArea.Name = "cboArea";
		System.Windows.Forms.ComboBox comboBox12 = this.cboArea;
		size = new System.Drawing.Size(116, 21);
		comboBox12.Size = size;
		this.cboArea.TabIndex = 3;
		this.cboArea.Tag = "";
		System.Windows.Forms.Label label39 = this.lblArea;
		location = new System.Drawing.Point(231, 18);
		label39.Location = location;
		this.lblArea.Name = "lblArea";
		System.Windows.Forms.Label label40 = this.lblArea;
		size = new System.Drawing.Size(66, 15);
		label40.Size = size;
		this.lblArea.TabIndex = 2;
		this.lblArea.Text = "Area";
		System.Windows.Forms.Label label41 = this.lblAddress;
		location = new System.Drawing.Point(6, 41);
		label41.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label42 = this.lblAddress;
		size = new System.Drawing.Size(78, 21);
		label42.Size = size;
		this.lblAddress.TabIndex = 4;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.TextBox textBox23 = this.txtAddress;
		location = new System.Drawing.Point(86, 41);
		textBox23.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox24 = this.txtAddress;
		size = new System.Drawing.Size(125, 54);
		textBox24.Size = size;
		this.txtAddress.TabIndex = 5;
		this.txtAddress.Tag = "";
		this.cboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cboCity;
		location = new System.Drawing.Point(86, 14);
		comboBox13.Location = location;
		this.cboCity.Name = "cboCity";
		System.Windows.Forms.ComboBox comboBox14 = this.cboCity;
		size = new System.Drawing.Size(125, 21);
		comboBox14.Size = size;
		this.cboCity.TabIndex = 1;
		this.cboCity.Tag = "";
		System.Windows.Forms.Label label43 = this.lblCity;
		location = new System.Drawing.Point(6, 18);
		label43.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label44 = this.lblCity;
		size = new System.Drawing.Size(84, 15);
		label44.Size = size;
		this.lblCity.TabIndex = 0;
		this.lblCity.Text = "City";
		this.grpCustomerContact2.Controls.Add(this.txtInvoiceNo);
		this.grpCustomerContact2.Controls.Add(this.lblInvoiceNo);
		this.grpCustomerContact2.Controls.Add(this.cboMobileNetwork);
		this.grpCustomerContact2.Controls.Add(this.txtThirdPartyIntegration);
		this.grpCustomerContact2.Controls.Add(this.txtGSTRegNo);
		this.grpCustomerContact2.Controls.Add(this.lblThirdPartyIntegration);
		this.grpCustomerContact2.Controls.Add(this.Label20);
		this.grpCustomerContact2.Controls.Add(this.lblFax);
		this.grpCustomerContact2.Controls.Add(this.txtFax);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.lblEmail);
		this.grpCustomerContact2.Controls.Add(this.txtEmail);
		this.grpCustomerContact2.Controls.Add(this.lblMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.ChkMailingStatus);
		this.grpCustomerContact2.Controls.Add(this.txtMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneRes);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneRes);
		this.grpCustomerContact2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.grpCustomerContact2;
		location = new System.Drawing.Point(419, 10);
		groupBox15.Location = location;
		this.grpCustomerContact2.Name = "grpCustomerContact2";
		System.Windows.Forms.GroupBox groupBox16 = this.grpCustomerContact2;
		size = new System.Drawing.Size(577, 105);
		groupBox16.Size = size;
		this.grpCustomerContact2.TabIndex = 0;
		this.grpCustomerContact2.TabStop = false;
		System.Windows.Forms.TextBox textBox25 = this.txtInvoiceNo;
		location = new System.Drawing.Point(79, 81);
		textBox25.Location = location;
		this.txtInvoiceNo.MaxLength = 15;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		System.Windows.Forms.TextBox textBox26 = this.txtInvoiceNo;
		size = new System.Drawing.Size(141, 20);
		textBox26.Size = size;
		this.txtInvoiceNo.TabIndex = 7;
		this.txtInvoiceNo.Tag = "";
		this.lblInvoiceNo.AutoSize = true;
		System.Windows.Forms.Label label45 = this.lblInvoiceNo;
		location = new System.Drawing.Point(4, 84);
		label45.Location = location;
		this.lblInvoiceNo.Name = "lblInvoiceNo";
		System.Windows.Forms.Label label46 = this.lblInvoiceNo;
		size = new System.Drawing.Size(52, 13);
		label46.Size = size;
		this.lblInvoiceNo.TabIndex = 1;
		this.lblInvoiceNo.Text = "Invoice #";
		this.cboMobileNetwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboMobileNetwork.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.cboMobileNetwork;
		location = new System.Drawing.Point(223, 35);
		comboBox15.Location = location;
		this.cboMobileNetwork.Name = "cboMobileNetwork";
		System.Windows.Forms.ComboBox comboBox16 = this.cboMobileNetwork;
		size = new System.Drawing.Size(91, 21);
		comboBox16.Size = size;
		this.cboMobileNetwork.TabIndex = 3;
		this.cboMobileNetwork.Tag = "";
		System.Windows.Forms.TextBox textBox27 = this.txtThirdPartyIntegration;
		location = new System.Drawing.Point(438, 83);
		textBox27.Location = location;
		this.txtThirdPartyIntegration.MaxLength = 15;
		this.txtThirdPartyIntegration.Name = "txtThirdPartyIntegration";
		System.Windows.Forms.TextBox textBox28 = this.txtThirdPartyIntegration;
		size = new System.Drawing.Size(136, 20);
		textBox28.Size = size;
		this.txtThirdPartyIntegration.TabIndex = 14;
		this.txtThirdPartyIntegration.TabStop = false;
		this.txtThirdPartyIntegration.Tag = "IsRequired";
		this.txtThirdPartyIntegration.Visible = false;
		System.Windows.Forms.TextBox textBox29 = this.txtGSTRegNo;
		location = new System.Drawing.Point(439, 60);
		textBox29.Location = location;
		this.txtGSTRegNo.MaxLength = 100;
		this.txtGSTRegNo.Name = "txtGSTRegNo";
		System.Windows.Forms.TextBox textBox30 = this.txtGSTRegNo;
		size = new System.Drawing.Size(135, 20);
		textBox30.Size = size;
		this.txtGSTRegNo.TabIndex = 12;
		this.txtGSTRegNo.Tag = "";
		System.Windows.Forms.Label label47 = this.lblThirdPartyIntegration;
		location = new System.Drawing.Point(320, 86);
		label47.Location = location;
		this.lblThirdPartyIntegration.Name = "lblThirdPartyIntegration";
		System.Windows.Forms.Label label48 = this.lblThirdPartyIntegration;
		size = new System.Drawing.Size(119, 15);
		label48.Size = size;
		this.lblThirdPartyIntegration.TabIndex = 13;
		this.lblThirdPartyIntegration.Text = "Third party integration";
		this.lblThirdPartyIntegration.Visible = false;
		System.Windows.Forms.Label label49 = this.Label20;
		location = new System.Drawing.Point(323, 62);
		label49.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label50 = this.Label20;
		size = new System.Drawing.Size(83, 15);
		label50.Size = size;
		this.Label20.TabIndex = 11;
		this.Label20.Text = "GST Reg #";
		System.Windows.Forms.Label label51 = this.lblFax;
		location = new System.Drawing.Point(323, 39);
		label51.Location = location;
		this.lblFax.Name = "lblFax";
		System.Windows.Forms.Label label52 = this.lblFax;
		size = new System.Drawing.Size(83, 15);
		label52.Size = size;
		this.lblFax.TabIndex = 9;
		this.lblFax.Text = "Fax";
		System.Windows.Forms.TextBox textBox31 = this.txtFax;
		location = new System.Drawing.Point(438, 36);
		textBox31.Location = location;
		this.txtFax.MaxLength = 25;
		this.txtFax.Name = "txtFax";
		System.Windows.Forms.TextBox textBox32 = this.txtFax;
		size = new System.Drawing.Size(135, 20);
		textBox32.Size = size;
		this.txtFax.TabIndex = 10;
		this.txtFax.Tag = "";
		System.Windows.Forms.Label label53 = this.lblPhoneOffice;
		location = new System.Drawing.Point(323, 16);
		label53.Location = location;
		this.lblPhoneOffice.Name = "lblPhoneOffice";
		System.Windows.Forms.Label label54 = this.lblPhoneOffice;
		size = new System.Drawing.Size(83, 15);
		label54.Size = size;
		this.lblPhoneOffice.TabIndex = 7;
		this.lblPhoneOffice.Text = "Phone Office";
		System.Windows.Forms.TextBox textBox33 = this.txtPhoneOffice;
		location = new System.Drawing.Point(438, 13);
		textBox33.Location = location;
		this.txtPhoneOffice.MaxLength = 25;
		this.txtPhoneOffice.Name = "txtPhoneOffice";
		System.Windows.Forms.TextBox textBox34 = this.txtPhoneOffice;
		size = new System.Drawing.Size(135, 20);
		textBox34.Size = size;
		this.txtPhoneOffice.TabIndex = 8;
		this.txtPhoneOffice.Tag = "";
		System.Windows.Forms.Label label55 = this.lblEmail;
		location = new System.Drawing.Point(4, 62);
		label55.Location = location;
		this.lblEmail.Name = "lblEmail";
		System.Windows.Forms.Label label56 = this.lblEmail;
		size = new System.Drawing.Size(75, 15);
		label56.Size = size;
		this.lblEmail.TabIndex = 4;
		this.lblEmail.Text = "Email";
		System.Windows.Forms.TextBox textBox35 = this.txtEmail;
		location = new System.Drawing.Point(79, 58);
		textBox35.Location = location;
		this.txtEmail.MaxLength = 50;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox36 = this.txtEmail;
		size = new System.Drawing.Size(141, 20);
		textBox36.Size = size;
		this.txtEmail.TabIndex = 5;
		this.txtEmail.Tag = "";
		System.Windows.Forms.Label label57 = this.lblMobilePhone;
		location = new System.Drawing.Point(4, 39);
		label57.Location = location;
		this.lblMobilePhone.Name = "lblMobilePhone";
		System.Windows.Forms.Label label58 = this.lblMobilePhone;
		size = new System.Drawing.Size(75, 15);
		label58.Size = size;
		this.lblMobilePhone.TabIndex = 1;
		this.lblMobilePhone.Text = "Mobile Phone";
		this.ChkMailingStatus.AutoSize = true;
		System.Windows.Forms.CheckBox chkMailingStatus = this.ChkMailingStatus;
		location = new System.Drawing.Point(223, 62);
		chkMailingStatus.Location = location;
		this.ChkMailingStatus.Name = "ChkMailingStatus";
		System.Windows.Forms.CheckBox chkMailingStatus2 = this.ChkMailingStatus;
		size = new System.Drawing.Size(92, 17);
		chkMailingStatus2.Size = size;
		this.ChkMailingStatus.TabIndex = 6;
		this.ChkMailingStatus.Text = "Mailing Status";
		this.ChkMailingStatus.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox37 = this.txtMobilePhone;
		location = new System.Drawing.Point(79, 35);
		textBox37.Location = location;
		this.txtMobilePhone.MaxLength = 25;
		this.txtMobilePhone.Name = "txtMobilePhone";
		System.Windows.Forms.TextBox textBox38 = this.txtMobilePhone;
		size = new System.Drawing.Size(141, 20);
		textBox38.Size = size;
		this.txtMobilePhone.TabIndex = 2;
		this.txtMobilePhone.Tag = "";
		System.Windows.Forms.Label label59 = this.lblPhoneRes;
		location = new System.Drawing.Point(4, 16);
		label59.Location = location;
		this.lblPhoneRes.Name = "lblPhoneRes";
		System.Windows.Forms.Label label60 = this.lblPhoneRes;
		size = new System.Drawing.Size(75, 15);
		label60.Size = size;
		this.lblPhoneRes.TabIndex = 0;
		this.lblPhoneRes.Text = "Phone Res";
		System.Windows.Forms.TextBox textBox39 = this.txtPhoneRes;
		location = new System.Drawing.Point(79, 13);
		textBox39.Location = location;
		this.txtPhoneRes.MaxLength = 25;
		this.txtPhoneRes.Name = "txtPhoneRes";
		System.Windows.Forms.TextBox textBox40 = this.txtPhoneRes;
		size = new System.Drawing.Size(235, 20);
		textBox40.Size = size;
		this.txtPhoneRes.TabIndex = 0;
		this.txtPhoneRes.Tag = "";
		this.grpCustomerContact3.Controls.Add(this.dtpEndDate);
		this.grpCustomerContact3.Controls.Add(this.lblEndDate);
		this.grpCustomerContact3.Controls.Add(this.MskCustomerNIC);
		this.grpCustomerContact3.Controls.Add(this.lblCustomerNIC);
		this.grpCustomerContact3.Controls.Add(this.txtfamilyCode);
		this.grpCustomerContact3.Controls.Add(this.lblFamilyCode);
		this.grpCustomerContact3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpCustomerContact3;
		location = new System.Drawing.Point(5, 115);
		groupBox17.Location = location;
		this.grpCustomerContact3.Name = "grpCustomerContact3";
		System.Windows.Forms.GroupBox groupBox18 = this.grpCustomerContact3;
		size = new System.Drawing.Size(325, 65);
		groupBox18.Size = size;
		this.grpCustomerContact3.TabIndex = 2;
		this.grpCustomerContact3.TabStop = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpEndDate;
		location = new System.Drawing.Point(214, 37);
		dateTimePicker9.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		this.dtpEndDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpEndDate;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker10.Size = size;
		this.dtpEndDate.TabIndex = 2;
		System.Windows.Forms.Label label61 = this.lblEndDate;
		location = new System.Drawing.Point(160, 41);
		label61.Location = location;
		this.lblEndDate.Name = "lblEndDate";
		System.Windows.Forms.Label label62 = this.lblEndDate;
		size = new System.Drawing.Size(61, 15);
		label62.Size = size;
		this.lblEndDate.TabIndex = 14;
		this.lblEndDate.Text = "End Date";
		System.Windows.Forms.MaskedTextBox mskCustomerNIC = this.MskCustomerNIC;
		location = new System.Drawing.Point(89, 12);
		mskCustomerNIC.Location = location;
		this.MskCustomerNIC.Name = "MskCustomerNIC";
		System.Windows.Forms.MaskedTextBox mskCustomerNIC2 = this.MskCustomerNIC;
		size = new System.Drawing.Size(226, 20);
		mskCustomerNIC2.Size = size;
		this.MskCustomerNIC.TabIndex = 0;
		System.Windows.Forms.Label label63 = this.lblCustomerNIC;
		location = new System.Drawing.Point(6, 15);
		label63.Location = location;
		this.lblCustomerNIC.Name = "lblCustomerNIC";
		System.Windows.Forms.Label label64 = this.lblCustomerNIC;
		size = new System.Drawing.Size(84, 15);
		label64.Size = size;
		this.lblCustomerNIC.TabIndex = 12;
		this.lblCustomerNIC.Text = "Customer N.I.C";
		System.Windows.Forms.TextBox textBox41 = this.txtfamilyCode;
		location = new System.Drawing.Point(90, 37);
		textBox41.Location = location;
		this.txtfamilyCode.MaxLength = 10;
		this.txtfamilyCode.Name = "txtfamilyCode";
		System.Windows.Forms.TextBox textBox42 = this.txtfamilyCode;
		size = new System.Drawing.Size(64, 20);
		textBox42.Size = size;
		this.txtfamilyCode.TabIndex = 1;
		this.txtfamilyCode.Tag = "";
		System.Windows.Forms.Label label65 = this.lblFamilyCode;
		location = new System.Drawing.Point(6, 40);
		label65.Location = location;
		this.lblFamilyCode.Name = "lblFamilyCode";
		System.Windows.Forms.Label label66 = this.lblFamilyCode;
		size = new System.Drawing.Size(75, 15);
		label66.Size = size;
		this.lblFamilyCode.TabIndex = 10;
		this.lblFamilyCode.Text = "Family Code";
		this.grpCreditInfo.Controls.Add(this.grpOpeningBalance);
		this.grpCreditInfo.Controls.Add(this.lblCreditLimit);
		this.grpCreditInfo.Controls.Add(this.txtCreditLimit);
		this.grpCreditInfo.Controls.Add(this.chkAllowCredit);
		this.grpCreditInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.grpCreditInfo;
		location = new System.Drawing.Point(3, 299);
		groupBox19.Location = location;
		this.grpCreditInfo.Name = "grpCreditInfo";
		System.Windows.Forms.GroupBox groupBox20 = this.grpCreditInfo;
		size = new System.Drawing.Size(251, 116);
		groupBox20.Size = size;
		this.grpCreditInfo.TabIndex = 2;
		this.grpCreditInfo.TabStop = false;
		this.grpCreditInfo.Text = "Credit Info";
		this.grpOpeningBalance.Controls.Add(this.lblOpeningDate);
		this.grpOpeningBalance.Controls.Add(this.dtpOpening);
		this.grpOpeningBalance.Controls.Add(this.lblCustOpeningBalance);
		this.grpOpeningBalance.Controls.Add(this.txtCustOpeningBalance);
		this.grpOpeningBalance.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.grpOpeningBalance;
		location = new System.Drawing.Point(5, 42);
		groupBox21.Location = location;
		this.grpOpeningBalance.Name = "grpOpeningBalance";
		System.Windows.Forms.GroupBox groupBox22 = this.grpOpeningBalance;
		size = new System.Drawing.Size(242, 65);
		groupBox22.Size = size;
		this.grpOpeningBalance.TabIndex = 3;
		this.grpOpeningBalance.TabStop = false;
		this.grpOpeningBalance.Text = "Opening Balance";
		System.Windows.Forms.Label label67 = this.lblOpeningDate;
		location = new System.Drawing.Point(6, 42);
		label67.Location = location;
		this.lblOpeningDate.Name = "lblOpeningDate";
		System.Windows.Forms.Label label68 = this.lblOpeningDate;
		size = new System.Drawing.Size(75, 17);
		label68.Size = size;
		this.lblOpeningDate.TabIndex = 2;
		this.lblOpeningDate.Text = "Opening Date";
		this.dtpOpening.CustomFormat = "dd/MM/yyyy";
		this.dtpOpening.Enabled = false;
		this.dtpOpening.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpOpening;
		location = new System.Drawing.Point(100, 40);
		dateTimePicker11.Location = location;
		this.dtpOpening.Name = "dtpOpening";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpOpening;
		size = new System.Drawing.Size(136, 20);
		dateTimePicker12.Size = size;
		this.dtpOpening.TabIndex = 3;
		this.dtpOpening.Tag = "IsRequired";
		System.Windows.Forms.Label label69 = this.lblCustOpeningBalance;
		location = new System.Drawing.Point(6, 18);
		label69.Location = location;
		this.lblCustOpeningBalance.Name = "lblCustOpeningBalance";
		System.Windows.Forms.Label label70 = this.lblCustOpeningBalance;
		size = new System.Drawing.Size(93, 15);
		label70.Size = size;
		this.lblCustOpeningBalance.TabIndex = 0;
		this.lblCustOpeningBalance.Text = "Opening Balance";
		this.txtCustOpeningBalance.Enabled = false;
		System.Windows.Forms.TextBox textBox43 = this.txtCustOpeningBalance;
		location = new System.Drawing.Point(100, 15);
		textBox43.Location = location;
		this.txtCustOpeningBalance.MaxLength = 14;
		this.txtCustOpeningBalance.Name = "txtCustOpeningBalance";
		System.Windows.Forms.TextBox textBox44 = this.txtCustOpeningBalance;
		size = new System.Drawing.Size(136, 20);
		textBox44.Size = size;
		this.txtCustOpeningBalance.TabIndex = 1;
		this.txtCustOpeningBalance.Tag = "IsRequired";
		System.Windows.Forms.Label label71 = this.lblCreditLimit;
		location = new System.Drawing.Point(98, 19);
		label71.Location = location;
		this.lblCreditLimit.Name = "lblCreditLimit";
		System.Windows.Forms.Label label72 = this.lblCreditLimit;
		size = new System.Drawing.Size(59, 15);
		label72.Size = size;
		this.lblCreditLimit.TabIndex = 1;
		this.lblCreditLimit.Text = "Credit Limit";
		this.txtCreditLimit.Enabled = false;
		System.Windows.Forms.TextBox textBox45 = this.txtCreditLimit;
		location = new System.Drawing.Point(158, 16);
		textBox45.Location = location;
		this.txtCreditLimit.MaxLength = 15;
		this.txtCreditLimit.Name = "txtCreditLimit";
		System.Windows.Forms.TextBox textBox46 = this.txtCreditLimit;
		size = new System.Drawing.Size(84, 20);
		textBox46.Size = size;
		this.txtCreditLimit.TabIndex = 1;
		this.txtCreditLimit.Tag = "";
		this.chkAllowCredit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkAllowCredit;
		location = new System.Drawing.Point(8, 18);
		checkBox3.Location = location;
		this.chkAllowCredit.Name = "chkAllowCredit";
		System.Windows.Forms.CheckBox checkBox4 = this.chkAllowCredit;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.chkAllowCredit.TabIndex = 0;
		this.chkAllowCredit.Text = "Allow Credit";
		this.chkAllowCredit.UseVisualStyleBackColor = true;
		this.grpDuplicate_Renewal.Controls.Add(this.btnRenewCard);
		this.grpDuplicate_Renewal.Controls.Add(this.optRenewCard);
		this.grpDuplicate_Renewal.Controls.Add(this.optDuplicateCard);
		this.grpDuplicate_Renewal.Controls.Add(this.optNone);
		this.grpDuplicate_Renewal.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.grpDuplicate_Renewal;
		location = new System.Drawing.Point(260, 299);
		groupBox23.Location = location;
		this.grpDuplicate_Renewal.Name = "grpDuplicate_Renewal";
		System.Windows.Forms.GroupBox groupBox24 = this.grpDuplicate_Renewal;
		size = new System.Drawing.Size(159, 116);
		groupBox24.Size = size;
		this.grpDuplicate_Renewal.TabIndex = 3;
		this.grpDuplicate_Renewal.TabStop = false;
		this.grpDuplicate_Renewal.Text = "Duplication / Renewal";
		System.Windows.Forms.Button button = this.btnRenewCard;
		location = new System.Drawing.Point(107, 75);
		button.Location = location;
		this.btnRenewCard.Name = "btnRenewCard";
		System.Windows.Forms.Button button2 = this.btnRenewCard;
		size = new System.Drawing.Size(25, 19);
		button2.Size = size;
		this.btnRenewCard.TabIndex = 4;
		this.btnRenewCard.Text = "...";
		this.btnRenewCard.UseVisualStyleBackColor = true;
		this.optRenewCard.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optRenewCard;
		location = new System.Drawing.Point(17, 77);
		radioButton.Location = location;
		this.optRenewCard.Name = "optRenewCard";
		System.Windows.Forms.RadioButton radioButton2 = this.optRenewCard;
		size = new System.Drawing.Size(84, 17);
		radioButton2.Size = size;
		this.optRenewCard.TabIndex = 2;
		this.optRenewCard.TabStop = true;
		this.optRenewCard.Text = "Renew Card";
		this.optRenewCard.UseVisualStyleBackColor = true;
		this.optDuplicateCard.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDuplicateCard;
		location = new System.Drawing.Point(17, 52);
		radioButton3.Location = location;
		this.optDuplicateCard.Name = "optDuplicateCard";
		System.Windows.Forms.RadioButton radioButton4 = this.optDuplicateCard;
		size = new System.Drawing.Size(95, 17);
		radioButton4.Size = size;
		this.optDuplicateCard.TabIndex = 1;
		this.optDuplicateCard.TabStop = true;
		this.optDuplicateCard.Text = "Duplicate Card";
		this.optDuplicateCard.UseVisualStyleBackColor = true;
		this.optNone.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optNone;
		location = new System.Drawing.Point(18, 27);
		radioButton5.Location = location;
		this.optNone.Name = "optNone";
		System.Windows.Forms.RadioButton radioButton6 = this.optNone;
		size = new System.Drawing.Size(51, 17);
		radioButton6.Size = size;
		this.optNone.TabIndex = 0;
		this.optNone.TabStop = true;
		this.optNone.Text = "None";
		this.optNone.UseVisualStyleBackColor = true;
		this.grpMembershipFeePayment.Controls.Add(this.cboCardType);
		this.grpMembershipFeePayment.Controls.Add(this.lblCardType);
		this.grpMembershipFeePayment.Controls.Add(this.optCreditPayment);
		this.grpMembershipFeePayment.Controls.Add(this.optCashPayment);
		this.grpMembershipFeePayment.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.grpMembershipFeePayment;
		location = new System.Drawing.Point(425, 299);
		groupBox25.Location = location;
		this.grpMembershipFeePayment.Name = "grpMembershipFeePayment";
		System.Windows.Forms.GroupBox groupBox26 = this.grpMembershipFeePayment;
		size = new System.Drawing.Size(263, 116);
		groupBox26.Size = size;
		this.grpMembershipFeePayment.TabIndex = 4;
		this.grpMembershipFeePayment.TabStop = false;
		this.grpMembershipFeePayment.Text = "Membership Fee Payment";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.cboCardType;
		location = new System.Drawing.Point(108, 76);
		comboBox17.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox18 = this.cboCardType;
		size = new System.Drawing.Size(149, 21);
		comboBox18.Size = size;
		this.cboCardType.TabIndex = 3;
		this.cboCardType.Tag = "";
		System.Windows.Forms.Label label73 = this.lblCardType;
		location = new System.Drawing.Point(9, 80);
		label73.Location = location;
		this.lblCardType.Name = "lblCardType";
		System.Windows.Forms.Label label74 = this.lblCardType;
		size = new System.Drawing.Size(93, 15);
		label74.Size = size;
		this.lblCardType.TabIndex = 2;
		this.lblCardType.Text = "Select a card";
		this.optCreditPayment.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optCreditPayment;
		location = new System.Drawing.Point(6, 48);
		radioButton7.Location = location;
		this.optCreditPayment.Name = "optCreditPayment";
		System.Windows.Forms.RadioButton radioButton8 = this.optCreditPayment;
		size = new System.Drawing.Size(96, 17);
		radioButton8.Size = size;
		this.optCreditPayment.TabIndex = 1;
		this.optCreditPayment.TabStop = true;
		this.optCreditPayment.Text = "Credit Payment";
		this.optCreditPayment.UseVisualStyleBackColor = true;
		this.optCashPayment.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optCashPayment;
		location = new System.Drawing.Point(6, 21);
		radioButton9.Location = location;
		this.optCashPayment.Name = "optCashPayment";
		System.Windows.Forms.RadioButton radioButton10 = this.optCashPayment;
		size = new System.Drawing.Size(93, 17);
		radioButton10.Size = size;
		this.optCashPayment.TabIndex = 0;
		this.optCashPayment.TabStop = true;
		this.optCashPayment.Text = "Cash Payment";
		this.optCashPayment.UseVisualStyleBackColor = true;
		this.grpCustomerInvoice.Controls.Add(this.lblCustomerDisc);
		this.grpCustomerInvoice.Controls.Add(this.txtCustomerDisc);
		this.grpCustomerInvoice.Controls.Add(this.lblTotalPayable);
		this.grpCustomerInvoice.Controls.Add(this.txtTotalPayable);
		this.grpCustomerInvoice.Controls.Add(this.lblShopDisc);
		this.grpCustomerInvoice.Controls.Add(this.txtShopDisc);
		this.grpCustomerInvoice.Controls.Add(this.lblMembershipFee);
		this.grpCustomerInvoice.Controls.Add(this.txtMembershipFee);
		this.grpCustomerInvoice.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.grpCustomerInvoice;
		location = new System.Drawing.Point(694, 299);
		groupBox27.Location = location;
		this.grpCustomerInvoice.Name = "grpCustomerInvoice";
		System.Windows.Forms.GroupBox groupBox28 = this.grpCustomerInvoice;
		size = new System.Drawing.Size(297, 116);
		groupBox28.Size = size;
		this.grpCustomerInvoice.TabIndex = 5;
		this.grpCustomerInvoice.TabStop = false;
		this.grpCustomerInvoice.Text = "Customer Invoice";
		System.Windows.Forms.Label label75 = this.lblCustomerDisc;
		location = new System.Drawing.Point(12, 66);
		label75.Location = location;
		this.lblCustomerDisc.Name = "lblCustomerDisc";
		System.Windows.Forms.Label label76 = this.lblCustomerDisc;
		size = new System.Drawing.Size(113, 18);
		label76.Size = size;
		this.lblCustomerDisc.TabIndex = 4;
		this.lblCustomerDisc.Text = "Customer Discount";
		System.Windows.Forms.TextBox textBox47 = this.txtCustomerDisc;
		location = new System.Drawing.Point(147, 65);
		textBox47.Location = location;
		this.txtCustomerDisc.MaxLength = 15;
		this.txtCustomerDisc.Name = "txtCustomerDisc";
		System.Windows.Forms.TextBox textBox48 = this.txtCustomerDisc;
		size = new System.Drawing.Size(144, 20);
		textBox48.Size = size;
		this.txtCustomerDisc.TabIndex = 5;
		this.txtCustomerDisc.Tag = "";
		System.Windows.Forms.Label label77 = this.lblTotalPayable;
		location = new System.Drawing.Point(12, 92);
		label77.Location = location;
		this.lblTotalPayable.Name = "lblTotalPayable";
		System.Windows.Forms.Label label78 = this.lblTotalPayable;
		size = new System.Drawing.Size(92, 15);
		label78.Size = size;
		this.lblTotalPayable.TabIndex = 6;
		this.lblTotalPayable.Text = "Total Payable";
		System.Windows.Forms.TextBox textBox49 = this.txtTotalPayable;
		location = new System.Drawing.Point(147, 89);
		textBox49.Location = location;
		this.txtTotalPayable.MaxLength = 15;
		this.txtTotalPayable.Name = "txtTotalPayable";
		this.txtTotalPayable.ReadOnly = true;
		System.Windows.Forms.TextBox textBox50 = this.txtTotalPayable;
		size = new System.Drawing.Size(144, 20);
		textBox50.Size = size;
		this.txtTotalPayable.TabIndex = 7;
		this.txtTotalPayable.TabStop = false;
		this.txtTotalPayable.Tag = "";
		System.Windows.Forms.Label label79 = this.lblShopDisc;
		location = new System.Drawing.Point(12, 41);
		label79.Location = location;
		this.lblShopDisc.Name = "lblShopDisc";
		System.Windows.Forms.Label label80 = this.lblShopDisc;
		size = new System.Drawing.Size(113, 18);
		label80.Size = size;
		this.lblShopDisc.TabIndex = 2;
		this.lblShopDisc.Text = "Shop Discount";
		System.Windows.Forms.TextBox textBox51 = this.txtShopDisc;
		location = new System.Drawing.Point(147, 40);
		textBox51.Location = location;
		this.txtShopDisc.MaxLength = 15;
		this.txtShopDisc.Name = "txtShopDisc";
		this.txtShopDisc.ReadOnly = true;
		System.Windows.Forms.TextBox textBox52 = this.txtShopDisc;
		size = new System.Drawing.Size(144, 20);
		textBox52.Size = size;
		this.txtShopDisc.TabIndex = 3;
		this.txtShopDisc.TabStop = false;
		this.txtShopDisc.Tag = "";
		System.Windows.Forms.Label label81 = this.lblMembershipFee;
		location = new System.Drawing.Point(12, 18);
		label81.Location = location;
		this.lblMembershipFee.Name = "lblMembershipFee";
		System.Windows.Forms.Label label82 = this.lblMembershipFee;
		size = new System.Drawing.Size(92, 15);
		label82.Size = size;
		this.lblMembershipFee.TabIndex = 0;
		this.lblMembershipFee.Text = "Membership Fee";
		System.Windows.Forms.TextBox textBox53 = this.txtMembershipFee;
		location = new System.Drawing.Point(148, 15);
		textBox53.Location = location;
		this.txtMembershipFee.MaxLength = 15;
		this.txtMembershipFee.Name = "txtMembershipFee";
		this.txtMembershipFee.ReadOnly = true;
		System.Windows.Forms.TextBox textBox54 = this.txtMembershipFee;
		size = new System.Drawing.Size(144, 20);
		textBox54.Size = size;
		this.txtMembershipFee.TabIndex = 1;
		this.txtMembershipFee.TabStop = false;
		this.txtMembershipFee.Tag = "";
		this.grpCardRenewalReason.Controls.Add(this.txtRenewRemarks);
		this.grpCardRenewalReason.Controls.Add(this.dtpRenewDate);
		this.grpCardRenewalReason.Controls.Add(this.Label19);
		this.grpCardRenewalReason.Controls.Add(this.Label18);
		this.grpCardRenewalReason.Controls.Add(this.Button2);
		this.grpCardRenewalReason.Controls.Add(this.cmbCardRenewReason);
		this.grpCardRenewalReason.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox29 = this.grpCardRenewalReason;
		location = new System.Drawing.Point(3, 421);
		groupBox29.Location = location;
		this.grpCardRenewalReason.Name = "grpCardRenewalReason";
		System.Windows.Forms.GroupBox groupBox30 = this.grpCardRenewalReason;
		size = new System.Drawing.Size(450, 91);
		groupBox30.Size = size;
		this.grpCardRenewalReason.TabIndex = 8;
		this.grpCardRenewalReason.TabStop = false;
		this.grpCardRenewalReason.Text = "Card Renewal Reason";
		this.grpCardRenewalReason.Visible = false;
		System.Windows.Forms.TextBox textBox55 = this.txtRenewRemarks;
		location = new System.Drawing.Point(101, 44);
		textBox55.Location = location;
		this.txtRenewRemarks.Multiline = true;
		this.txtRenewRemarks.Name = "txtRenewRemarks";
		System.Windows.Forms.TextBox textBox56 = this.txtRenewRemarks;
		size = new System.Drawing.Size(343, 41);
		textBox56.Size = size;
		this.txtRenewRemarks.TabIndex = 5;
		this.dtpRenewDate.CustomFormat = "dd/MM/yyyy";
		this.dtpRenewDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpRenewDate;
		location = new System.Drawing.Point(281, 18);
		dateTimePicker13.Location = location;
		this.dtpRenewDate.Name = "dtpRenewDate";
		this.dtpRenewDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpRenewDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker14.Size = size;
		this.dtpRenewDate.TabIndex = 3;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label19;
		location = new System.Drawing.Point(232, 22);
		label83.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label84 = this.Label19;
		size = new System.Drawing.Size(30, 13);
		label84.Size = size;
		this.Label19.TabIndex = 2;
		this.Label19.Text = "Date";
		System.Windows.Forms.Label label85 = this.Label18;
		location = new System.Drawing.Point(11, 49);
		label85.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label86 = this.Label18;
		size = new System.Drawing.Size(75, 17);
		label86.Size = size;
		this.Label18.TabIndex = 3;
		this.Label18.Text = "Remarks";
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(390, 17);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(54, 23);
		button4.Size = size;
		this.Button2.TabIndex = 4;
		this.Button2.Text = "Close";
		this.Button2.UseVisualStyleBackColor = true;
		this.cmbCardRenewReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCardRenewReason.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox19 = this.cmbCardRenewReason;
		location = new System.Drawing.Point(102, 18);
		comboBox19.Location = location;
		this.cmbCardRenewReason.Name = "cmbCardRenewReason";
		System.Windows.Forms.ComboBox comboBox20 = this.cmbCardRenewReason;
		size = new System.Drawing.Size(113, 21);
		comboBox20.Size = size;
		this.cmbCardRenewReason.TabIndex = 1;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label17;
		location = new System.Drawing.Point(11, 22);
		label87.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label88 = this.Label17;
		size = new System.Drawing.Size(62, 13);
		label88.Size = size;
		this.Label17.TabIndex = 0;
		this.Label17.Text = "Card Status";
		this.TabPgCustomerView.Controls.Add(this.GroupBox7);
		this.TabPgCustomerView.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgCustomerView = this.TabPgCustomerView;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerView.Location = location;
		this.TabPgCustomerView.Name = "TabPgCustomerView";
		System.Windows.Forms.TabPage tabPgCustomerView2 = this.TabPgCustomerView;
		margin = new System.Windows.Forms.Padding(3);
		tabPgCustomerView2.Padding = margin;
		System.Windows.Forms.TabPage tabPgCustomerView3 = this.TabPgCustomerView;
		size = new System.Drawing.Size(1014, 532);
		tabPgCustomerView3.Size = size;
		this.TabPgCustomerView.TabIndex = 1;
		this.TabPgCustomerView.Text = "Customer View";
		this.TabPgCustomerView.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox7;
		location = new System.Drawing.Point(9, 253);
		groupBox31.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox7;
		size = new System.Drawing.Size(1001, 273);
		groupBox32.Size = size;
		this.GroupBox7.TabIndex = 3;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(994, 226);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.chkHomeDeliveryCustomer);
		this.GroupBox8.Controls.Add(this.chkOnlyShopCustomer);
		this.GroupBox8.Controls.Add(this.grpSeacrhCriteria);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox8;
		location = new System.Drawing.Point(9, 9);
		groupBox33.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox8;
		size = new System.Drawing.Size(1003, 238);
		groupBox34.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.chkHomeDeliveryCustomer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkHomeDeliveryCustomer;
		location = new System.Drawing.Point(168, 14);
		checkBox5.Location = location;
		this.chkHomeDeliveryCustomer.Name = "chkHomeDeliveryCustomer";
		System.Windows.Forms.CheckBox checkBox6 = this.chkHomeDeliveryCustomer;
		size = new System.Drawing.Size(177, 17);
		checkBox6.Size = size;
		this.chkHomeDeliveryCustomer.TabIndex = 2;
		this.chkHomeDeliveryCustomer.Text = "Show Home Delivery Customers";
		this.chkHomeDeliveryCustomer.UseVisualStyleBackColor = true;
		this.chkOnlyShopCustomer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkOnlyShopCustomer;
		location = new System.Drawing.Point(5, 14);
		checkBox7.Location = location;
		this.chkOnlyShopCustomer.Name = "chkOnlyShopCustomer";
		System.Windows.Forms.CheckBox checkBox8 = this.chkOnlyShopCustomer;
		size = new System.Drawing.Size(157, 17);
		checkBox8.Size = size;
		this.chkOnlyShopCustomer.TabIndex = 0;
		this.chkOnlyShopCustomer.Text = "Show Only Shop Customers";
		this.chkOnlyShopCustomer.UseVisualStyleBackColor = true;
		this.grpSeacrhCriteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpSeacrhCriteria.Controls.Add(this.cmbCustomerTypeSearch);
		this.grpSeacrhCriteria.Controls.Add(this.Label21);
		this.grpSeacrhCriteria.Controls.Add(this.txtAlterCardNo);
		this.grpSeacrhCriteria.Controls.Add(this.lblAlterCardNo);
		this.grpSeacrhCriteria.Controls.Add(this.MaskedCNICSearch);
		this.grpSeacrhCriteria.Controls.Add(this.Label16);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchCustAdd);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchCustAdd);
		this.grpSeacrhCriteria.Controls.Add(this.grpdates);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchSpouseName);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchSpouseName);
		this.grpSeacrhCriteria.Controls.Add(this.btnSearch);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchMobilePhone);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchMobile);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchPhoneOff);
		this.grpSeacrhCriteria.Controls.Add(this.lblSeacrhPhoneOff);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchPhoneRes);
		this.grpSeacrhCriteria.Controls.Add(this.lblSearchPhoneRes);
		this.grpSeacrhCriteria.Controls.Add(this.txtSearchCustomerName);
		this.grpSeacrhCriteria.Controls.Add(this.lblCustomerSearchName);
		System.Windows.Forms.GroupBox groupBox35 = this.grpSeacrhCriteria;
		location = new System.Drawing.Point(6, 37);
		groupBox35.Location = location;
		this.grpSeacrhCriteria.Name = "grpSeacrhCriteria";
		System.Windows.Forms.GroupBox groupBox36 = this.grpSeacrhCriteria;
		size = new System.Drawing.Size(991, 195);
		groupBox36.Size = size;
		this.grpSeacrhCriteria.TabIndex = 1;
		this.grpSeacrhCriteria.TabStop = false;
		this.grpSeacrhCriteria.Text = "Search Criteria";
		this.cmbCustomerTypeSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCustomerTypeSearch.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox21 = this.cmbCustomerTypeSearch;
		location = new System.Drawing.Point(118, 170);
		comboBox21.Location = location;
		this.cmbCustomerTypeSearch.Name = "cmbCustomerTypeSearch";
		System.Windows.Forms.ComboBox comboBox22 = this.cmbCustomerTypeSearch;
		size = new System.Drawing.Size(161, 21);
		comboBox22.Size = size;
		this.cmbCustomerTypeSearch.TabIndex = 19;
		this.cmbCustomerTypeSearch.Tag = "IsRequired";
		System.Windows.Forms.Label label89 = this.Label21;
		location = new System.Drawing.Point(10, 173);
		label89.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label90 = this.Label21;
		size = new System.Drawing.Size(92, 15);
		label90.Size = size;
		this.Label21.TabIndex = 18;
		this.Label21.Text = "Customer Type";
		System.Windows.Forms.TextBox textBox57 = this.txtAlterCardNo;
		location = new System.Drawing.Point(373, 92);
		textBox57.Location = location;
		this.txtAlterCardNo.MaxLength = 15;
		this.txtAlterCardNo.Name = "txtAlterCardNo";
		System.Windows.Forms.TextBox textBox58 = this.txtAlterCardNo;
		size = new System.Drawing.Size(141, 20);
		textBox58.Size = size;
		this.txtAlterCardNo.TabIndex = 17;
		this.txtAlterCardNo.Tag = "IsRequired";
		System.Windows.Forms.Label label91 = this.lblAlterCardNo;
		location = new System.Drawing.Point(285, 95);
		label91.Location = location;
		this.lblAlterCardNo.Name = "lblAlterCardNo";
		System.Windows.Forms.Label label92 = this.lblAlterCardNo;
		size = new System.Drawing.Size(90, 15);
		label92.Size = size;
		this.lblAlterCardNo.TabIndex = 16;
		this.lblAlterCardNo.Text = "Alternate Card #";
		System.Windows.Forms.MaskedTextBox maskedCNICSearch = this.MaskedCNICSearch;
		location = new System.Drawing.Point(373, 68);
		maskedCNICSearch.Location = location;
		this.MaskedCNICSearch.Name = "MaskedCNICSearch";
		System.Windows.Forms.MaskedTextBox maskedCNICSearch2 = this.MaskedCNICSearch;
		size = new System.Drawing.Size(141, 20);
		maskedCNICSearch2.Size = size;
		this.MaskedCNICSearch.TabIndex = 15;
		this.MaskedCNICSearch.Tag = "IsRequired";
		System.Windows.Forms.Label label93 = this.Label16;
		location = new System.Drawing.Point(285, 69);
		label93.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label94 = this.Label16;
		size = new System.Drawing.Size(86, 15);
		label94.Size = size;
		this.Label16.TabIndex = 14;
		this.Label16.Text = "Customer CNIC";
		System.Windows.Forms.TextBox textBox59 = this.txtSearchCustAdd;
		location = new System.Drawing.Point(118, 40);
		textBox59.Location = location;
		this.txtSearchCustAdd.MaxLength = 250;
		this.txtSearchCustAdd.Name = "txtSearchCustAdd";
		System.Windows.Forms.TextBox textBox60 = this.txtSearchCustAdd;
		size = new System.Drawing.Size(396, 20);
		textBox60.Size = size;
		this.txtSearchCustAdd.TabIndex = 13;
		this.txtSearchCustAdd.Tag = "IsRequired";
		System.Windows.Forms.Label label95 = this.lblSearchCustAdd;
		location = new System.Drawing.Point(10, 43);
		label95.Location = location;
		this.lblSearchCustAdd.Name = "lblSearchCustAdd";
		System.Windows.Forms.Label label96 = this.lblSearchCustAdd;
		size = new System.Drawing.Size(104, 15);
		label96.Size = size;
		this.lblSearchCustAdd.TabIndex = 12;
		this.lblSearchCustAdd.Text = "Customer Address";
		this.grpdates.Controls.Add(this.chkDates);
		this.grpdates.Controls.Add(this.dtpSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchEndDate);
		this.grpdates.Controls.Add(this.dtpSearchEndDate);
		System.Windows.Forms.GroupBox groupBox37 = this.grpdates;
		location = new System.Drawing.Point(288, 121);
		groupBox37.Location = location;
		this.grpdates.Name = "grpdates";
		System.Windows.Forms.GroupBox groupBox38 = this.grpdates;
		size = new System.Drawing.Size(226, 72);
		groupBox38.Size = size;
		this.grpdates.TabIndex = 10;
		this.grpdates.TabStop = false;
		this.chkDates.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkDates;
		location = new System.Drawing.Point(4, -1);
		checkBox9.Location = location;
		this.chkDates.Name = "chkDates";
		System.Windows.Forms.CheckBox checkBox10 = this.chkDates;
		size = new System.Drawing.Size(122, 17);
		checkBox10.Size = size;
		this.chkDates.TabIndex = 0;
		this.chkDates.Text = "Include Date Range";
		this.chkDates.UseVisualStyleBackColor = true;
		this.dtpSearchStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpSearchStartDate;
		location = new System.Drawing.Point(99, 21);
		dateTimePicker15.Location = location;
		this.dtpSearchStartDate.Name = "dtpSearchStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpSearchStartDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker16.Size = size;
		this.dtpSearchStartDate.TabIndex = 2;
		System.Windows.Forms.Label label97 = this.lblSearchStartDate;
		location = new System.Drawing.Point(26, 24);
		label97.Location = location;
		this.lblSearchStartDate.Name = "lblSearchStartDate";
		System.Windows.Forms.Label label98 = this.lblSearchStartDate;
		size = new System.Drawing.Size(67, 15);
		label98.Size = size;
		this.lblSearchStartDate.TabIndex = 1;
		this.lblSearchStartDate.Text = "Start Date";
		System.Windows.Forms.Label label99 = this.lblSearchEndDate;
		location = new System.Drawing.Point(26, 49);
		label99.Location = location;
		this.lblSearchEndDate.Name = "lblSearchEndDate";
		System.Windows.Forms.Label label100 = this.lblSearchEndDate;
		size = new System.Drawing.Size(68, 15);
		label100.Size = size;
		this.lblSearchEndDate.TabIndex = 3;
		this.lblSearchEndDate.Text = "End Date";
		this.dtpSearchEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker17 = this.dtpSearchEndDate;
		location = new System.Drawing.Point(99, 46);
		dateTimePicker17.Location = location;
		this.dtpSearchEndDate.Name = "dtpSearchEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker18 = this.dtpSearchEndDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker18.Size = size;
		this.dtpSearchEndDate.TabIndex = 4;
		System.Windows.Forms.TextBox textBox61 = this.txtSearchSpouseName;
		location = new System.Drawing.Point(118, 66);
		textBox61.Location = location;
		this.txtSearchSpouseName.MaxLength = 15;
		this.txtSearchSpouseName.Name = "txtSearchSpouseName";
		System.Windows.Forms.TextBox textBox62 = this.txtSearchSpouseName;
		size = new System.Drawing.Size(161, 20);
		textBox62.Size = size;
		this.txtSearchSpouseName.TabIndex = 3;
		this.txtSearchSpouseName.Tag = "IsRequired";
		System.Windows.Forms.Label label101 = this.lblSearchSpouseName;
		location = new System.Drawing.Point(10, 69);
		label101.Location = location;
		this.lblSearchSpouseName.Name = "lblSearchSpouseName";
		System.Windows.Forms.Label label102 = this.lblSearchSpouseName;
		size = new System.Drawing.Size(104, 15);
		label102.Size = size;
		this.lblSearchSpouseName.TabIndex = 2;
		this.lblSearchSpouseName.Text = "Spouse Name";
		this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(824, 159);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(161, 26);
		button6.Size = size;
		this.btnSearch.TabIndex = 11;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = " Search Customer";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox63 = this.txtSearchMobilePhone;
		location = new System.Drawing.Point(118, 144);
		textBox63.Location = location;
		this.txtSearchMobilePhone.MaxLength = 15;
		this.txtSearchMobilePhone.Name = "txtSearchMobilePhone";
		System.Windows.Forms.TextBox textBox64 = this.txtSearchMobilePhone;
		size = new System.Drawing.Size(161, 20);
		textBox64.Size = size;
		this.txtSearchMobilePhone.TabIndex = 9;
		this.txtSearchMobilePhone.Tag = "IsRequired";
		System.Windows.Forms.Label label103 = this.lblSearchMobile;
		location = new System.Drawing.Point(10, 147);
		label103.Location = location;
		this.lblSearchMobile.Name = "lblSearchMobile";
		System.Windows.Forms.Label label104 = this.lblSearchMobile;
		size = new System.Drawing.Size(73, 15);
		label104.Size = size;
		this.lblSearchMobile.TabIndex = 8;
		this.lblSearchMobile.Text = "Mobile";
		System.Windows.Forms.TextBox textBox65 = this.txtSearchPhoneOff;
		location = new System.Drawing.Point(118, 118);
		textBox65.Location = location;
		this.txtSearchPhoneOff.MaxLength = 15;
		this.txtSearchPhoneOff.Name = "txtSearchPhoneOff";
		System.Windows.Forms.TextBox textBox66 = this.txtSearchPhoneOff;
		size = new System.Drawing.Size(161, 20);
		textBox66.Size = size;
		this.txtSearchPhoneOff.TabIndex = 7;
		this.txtSearchPhoneOff.Tag = "IsRequired";
		System.Windows.Forms.Label label105 = this.lblSeacrhPhoneOff;
		location = new System.Drawing.Point(10, 121);
		label105.Location = location;
		this.lblSeacrhPhoneOff.Name = "lblSeacrhPhoneOff";
		System.Windows.Forms.Label label106 = this.lblSeacrhPhoneOff;
		size = new System.Drawing.Size(82, 15);
		label106.Size = size;
		this.lblSeacrhPhoneOff.TabIndex = 6;
		this.lblSeacrhPhoneOff.Text = "Phone Office";
		System.Windows.Forms.TextBox textBox67 = this.txtSearchPhoneRes;
		location = new System.Drawing.Point(118, 92);
		textBox67.Location = location;
		this.txtSearchPhoneRes.MaxLength = 15;
		this.txtSearchPhoneRes.Name = "txtSearchPhoneRes";
		System.Windows.Forms.TextBox textBox68 = this.txtSearchPhoneRes;
		size = new System.Drawing.Size(161, 20);
		textBox68.Size = size;
		this.txtSearchPhoneRes.TabIndex = 5;
		this.txtSearchPhoneRes.Tag = "IsRequired";
		System.Windows.Forms.Label label107 = this.lblSearchPhoneRes;
		location = new System.Drawing.Point(10, 95);
		label107.Location = location;
		this.lblSearchPhoneRes.Name = "lblSearchPhoneRes";
		System.Windows.Forms.Label label108 = this.lblSearchPhoneRes;
		size = new System.Drawing.Size(82, 15);
		label108.Size = size;
		this.lblSearchPhoneRes.TabIndex = 4;
		this.lblSearchPhoneRes.Text = "Phone Res.";
		System.Windows.Forms.TextBox textBox69 = this.txtSearchCustomerName;
		location = new System.Drawing.Point(118, 15);
		textBox69.Location = location;
		this.txtSearchCustomerName.MaxLength = 250;
		this.txtSearchCustomerName.Name = "txtSearchCustomerName";
		System.Windows.Forms.TextBox textBox70 = this.txtSearchCustomerName;
		size = new System.Drawing.Size(396, 20);
		textBox70.Size = size;
		this.txtSearchCustomerName.TabIndex = 1;
		this.txtSearchCustomerName.Tag = "IsRequired";
		System.Windows.Forms.Label label109 = this.lblCustomerSearchName;
		location = new System.Drawing.Point(10, 18);
		label109.Location = location;
		this.lblCustomerSearchName.Name = "lblCustomerSearchName";
		System.Windows.Forms.Label label110 = this.lblCustomerSearchName;
		size = new System.Drawing.Size(104, 15);
		label110.Size = size;
		this.lblCustomerSearchName.TabIndex = 0;
		this.lblCustomerSearchName.Text = "Customer Name";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		location = new System.Drawing.Point(3, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1018, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 2;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(644, 2);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.btnCustomerAccountOpening, this.btnCustomerReceipt, this.btnCustomerPayment, this.btnSystemConfiguration, this.btnCustomerType, this.btnCustomerGroupType, this.btnMembershipCardsPrinting, this.btnMembershipMailingLabelsPrinting });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerAccountOpening.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerAccountOpening.Name = "btnCustomerAccountOpening";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerAccountOpening;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerAccountOpening.Text = "Customer Account Opening";
		this.btnCustomerReceipt.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerReceipt.Name = "btnCustomerReceipt";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnCustomerReceipt;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem2.Size = size;
		this.btnCustomerReceipt.Text = "Customer Receipt";
		this.btnCustomerPayment.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerPayment.Name = "btnCustomerPayment";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnCustomerPayment;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem3.Size = size;
		this.btnCustomerPayment.Text = "Customer Payment";
		this.btnSystemConfiguration.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSystemConfiguration.Name = "btnSystemConfiguration";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnSystemConfiguration;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem4.Size = size;
		this.btnSystemConfiguration.Text = "System Configuration";
		this.btnCustomerType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerType.Name = "btnCustomerType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnCustomerType;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem5.Size = size;
		this.btnCustomerType.Text = "Customer Type";
		this.btnCustomerGroupType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerGroupType.Name = "btnCustomerGroupType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnCustomerGroupType;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem6.Size = size;
		this.btnCustomerGroupType.Text = "Customer Group types";
		this.btnMembershipCardsPrinting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMembershipCardsPrinting.Name = "btnMembershipCardsPrinting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnMembershipCardsPrinting;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem7.Size = size;
		this.btnMembershipCardsPrinting.Text = "Membership Cards Printing";
		this.btnMembershipMailingLabelsPrinting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMembershipMailingLabelsPrinting.Name = "btnMembershipMailingLabelsPrinting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnMembershipMailingLabelsPrinting;
		size = new System.Drawing.Size(265, 22);
		toolStripMenuItem8.Size = size;
		this.btnMembershipMailingLabelsPrinting.Text = "Membership Mailing Labels Printing";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.GridEX1);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox3;
		location = new System.Drawing.Point(9, 243);
		groupBox39.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox3;
		size = new System.Drawing.Size(1001, 279);
		groupBox40.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(3, 41);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(986, 232);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox4.Controls.Add(this.DateTimePicker1);
		this.GroupBox4.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox4.Controls.Add(this.TextBox1);
		this.GroupBox4.Controls.Add(this.ComboBox1);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.GroupBox5);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.TextBox4);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.GroupBox6);
		this.GroupBox4.Controls.Add(this.Label11);
		this.GroupBox4.Controls.Add(this.Label12);
		this.GroupBox4.Controls.Add(this.Label13);
		this.GroupBox4.Controls.Add(this.TextBox10);
		this.GroupBox4.Controls.Add(this.TextBox11);
		this.GroupBox4.Controls.Add(this.TextBox12);
		this.GroupBox4.Controls.Add(this.Label14);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox4;
		location = new System.Drawing.Point(9, 6);
		groupBox41.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox4;
		size = new System.Drawing.Size(1003, 234);
		groupBox42.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.DateTimePicker1.CustomFormat = "dd/MM/yyyy HH:MM:ss tt";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker19 = this.DateTimePicker1;
		location = new System.Drawing.Point(88, 89);
		dateTimePicker19.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker20 = this.DateTimePicker1;
		size = new System.Drawing.Size(149, 20);
		dateTimePicker20.Size = size;
		this.DateTimePicker1.TabIndex = 7;
		System.Windows.Forms.TextBox textBox71 = this.TextBox1;
		location = new System.Drawing.Point(262, 12);
		textBox71.Location = location;
		this.TextBox1.MaxLength = 50;
		this.TextBox1.Name = "TextBox1";
		this.TextBox1.ReadOnly = true;
		System.Windows.Forms.TextBox textBox72 = this.TextBox1;
		size = new System.Drawing.Size(167, 20);
		textBox72.Size = size;
		this.TextBox1.TabIndex = 18;
		this.TextBox1.TabStop = false;
		this.TextBox1.Tag = "";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox23 = this.ComboBox1;
		location = new System.Drawing.Point(88, 115);
		comboBox23.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox24 = this.ComboBox1;
		size = new System.Drawing.Size(149, 21);
		comboBox24.Size = size;
		this.ComboBox1.TabIndex = 9;
		this.ComboBox1.Tag = "IsRequired";
		System.Windows.Forms.Label label111 = this.Label1;
		location = new System.Drawing.Point(9, 119);
		label111.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label112 = this.Label1;
		size = new System.Drawing.Size(77, 15);
		label112.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "Payment Type";
		this.GroupBox5.Controls.Add(this.TextBox2);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.TextBox3);
		this.GroupBox5.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox5;
		location = new System.Drawing.Point(5, 164);
		groupBox43.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox5;
		size = new System.Drawing.Size(251, 63);
		groupBox44.Size = size;
		this.GroupBox5.TabIndex = 12;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Cheque Detail";
		System.Windows.Forms.TextBox textBox73 = this.TextBox2;
		location = new System.Drawing.Point(83, 39);
		textBox73.Location = location;
		this.TextBox2.MaxLength = 25;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox74 = this.TextBox2;
		size = new System.Drawing.Size(149, 20);
		textBox74.Size = size;
		this.TextBox2.TabIndex = 3;
		this.TextBox2.Tag = "";
		System.Windows.Forms.Label label113 = this.Label2;
		location = new System.Drawing.Point(9, 41);
		label113.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label114 = this.Label2;
		size = new System.Drawing.Size(79, 16);
		label114.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Number";
		System.Windows.Forms.TextBox textBox75 = this.TextBox3;
		location = new System.Drawing.Point(83, 15);
		textBox75.Location = location;
		this.TextBox3.MaxLength = 25;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox76 = this.TextBox3;
		size = new System.Drawing.Size(149, 20);
		textBox76.Size = size;
		this.TextBox3.TabIndex = 1;
		this.TextBox3.Tag = "";
		System.Windows.Forms.Label label115 = this.Label3;
		location = new System.Drawing.Point(9, 17);
		label115.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label116 = this.Label3;
		size = new System.Drawing.Size(79, 16);
		label116.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Bank Name";
		System.Windows.Forms.Label label117 = this.Label4;
		location = new System.Drawing.Point(9, 93);
		label117.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label118 = this.Label4;
		size = new System.Drawing.Size(73, 15);
		label118.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Payment Date";
		System.Windows.Forms.TextBox textBox77 = this.TextBox4;
		location = new System.Drawing.Point(88, 143);
		textBox77.Location = location;
		this.TextBox4.MaxLength = 50;
		this.TextBox4.Name = "TextBox4";
		this.TextBox4.ReadOnly = true;
		System.Windows.Forms.TextBox textBox78 = this.TextBox4;
		size = new System.Drawing.Size(149, 20);
		textBox78.Size = size;
		this.TextBox4.TabIndex = 11;
		this.TextBox4.TabStop = false;
		this.TextBox4.Tag = "";
		System.Windows.Forms.Label label119 = this.Label5;
		location = new System.Drawing.Point(10, 145);
		label119.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label120 = this.Label5;
		size = new System.Drawing.Size(73, 15);
		label120.Size = size;
		this.Label5.TabIndex = 10;
		this.Label5.Text = "Credit Limit";
		this.GroupBox6.Controls.Add(this.TextBox5);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.TextBox6);
		this.GroupBox6.Controls.Add(this.Label7);
		this.GroupBox6.Controls.Add(this.TextBox7);
		this.GroupBox6.Controls.Add(this.Label8);
		this.GroupBox6.Controls.Add(this.TextBox8);
		this.GroupBox6.Controls.Add(this.Label9);
		this.GroupBox6.Controls.Add(this.TextBox9);
		this.GroupBox6.Controls.Add(this.Label10);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox6;
		location = new System.Drawing.Point(435, 9);
		groupBox45.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox6;
		size = new System.Drawing.Size(355, 149);
		groupBox46.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Receipt Detail";
		System.Windows.Forms.TextBox textBox79 = this.TextBox5;
		location = new System.Drawing.Point(127, 119);
		textBox79.Location = location;
		this.TextBox5.MaxLength = 50;
		this.TextBox5.Name = "TextBox5";
		this.TextBox5.ReadOnly = true;
		System.Windows.Forms.TextBox textBox80 = this.TextBox5;
		size = new System.Drawing.Size(212, 20);
		textBox80.Size = size;
		this.TextBox5.TabIndex = 12;
		this.TextBox5.TabStop = false;
		this.TextBox5.Tag = "";
		System.Windows.Forms.Label label121 = this.Label6;
		location = new System.Drawing.Point(9, 121);
		label121.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label122 = this.Label6;
		size = new System.Drawing.Size(104, 16);
		label122.Size = size;
		this.Label6.TabIndex = 11;
		this.Label6.Text = "Balance Payable";
		System.Windows.Forms.TextBox textBox81 = this.TextBox6;
		location = new System.Drawing.Point(127, 94);
		textBox81.Location = location;
		this.TextBox6.MaxLength = 50;
		this.TextBox6.Name = "TextBox6";
		this.TextBox6.ReadOnly = true;
		System.Windows.Forms.TextBox textBox82 = this.TextBox6;
		size = new System.Drawing.Size(212, 20);
		textBox82.Size = size;
		this.TextBox6.TabIndex = 10;
		this.TextBox6.TabStop = false;
		this.TextBox6.Tag = "";
		System.Windows.Forms.Label label123 = this.Label7;
		location = new System.Drawing.Point(9, 96);
		label123.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label124 = this.Label7;
		size = new System.Drawing.Size(104, 16);
		label124.Size = size;
		this.Label7.TabIndex = 9;
		this.Label7.Text = "Paid Amount";
		System.Windows.Forms.TextBox textBox83 = this.TextBox7;
		location = new System.Drawing.Point(127, 69);
		textBox83.Location = location;
		this.TextBox7.MaxLength = 50;
		this.TextBox7.Name = "TextBox7";
		this.TextBox7.ReadOnly = true;
		System.Windows.Forms.TextBox textBox84 = this.TextBox7;
		size = new System.Drawing.Size(212, 20);
		textBox84.Size = size;
		this.TextBox7.TabIndex = 8;
		this.TextBox7.TabStop = false;
		this.TextBox7.Tag = "";
		System.Windows.Forms.Label label125 = this.Label8;
		location = new System.Drawing.Point(9, 71);
		label125.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label126 = this.Label8;
		size = new System.Drawing.Size(104, 16);
		label126.Size = size;
		this.Label8.TabIndex = 7;
		this.Label8.Text = "Received Amount";
		System.Windows.Forms.TextBox textBox85 = this.TextBox8;
		location = new System.Drawing.Point(127, 44);
		textBox85.Location = location;
		this.TextBox8.MaxLength = 50;
		this.TextBox8.Name = "TextBox8";
		this.TextBox8.ReadOnly = true;
		System.Windows.Forms.TextBox textBox86 = this.TextBox8;
		size = new System.Drawing.Size(212, 20);
		textBox86.Size = size;
		this.TextBox8.TabIndex = 6;
		this.TextBox8.TabStop = false;
		this.TextBox8.Tag = "";
		System.Windows.Forms.Label label127 = this.Label9;
		location = new System.Drawing.Point(9, 46);
		label127.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label128 = this.Label9;
		size = new System.Drawing.Size(104, 16);
		label128.Size = size;
		this.Label9.TabIndex = 5;
		this.Label9.Text = "Total Purchase";
		System.Windows.Forms.TextBox textBox87 = this.TextBox9;
		location = new System.Drawing.Point(127, 19);
		textBox87.Location = location;
		this.TextBox9.MaxLength = 50;
		this.TextBox9.Name = "TextBox9";
		this.TextBox9.ReadOnly = true;
		System.Windows.Forms.TextBox textBox88 = this.TextBox9;
		size = new System.Drawing.Size(212, 20);
		textBox88.Size = size;
		this.TextBox9.TabIndex = 4;
		this.TextBox9.TabStop = false;
		this.TextBox9.Tag = "";
		System.Windows.Forms.Label label129 = this.Label10;
		location = new System.Drawing.Point(9, 21);
		label129.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label130 = this.Label10;
		size = new System.Drawing.Size(104, 16);
		label130.Size = size;
		this.Label10.TabIndex = 3;
		this.Label10.Text = "Closing Balance";
		System.Windows.Forms.Label label131 = this.Label11;
		location = new System.Drawing.Point(444, 167);
		label131.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label132 = this.Label11;
		size = new System.Drawing.Size(72, 15);
		label132.Size = size;
		this.Label11.TabIndex = 13;
		this.Label11.Text = "Comments";
		System.Windows.Forms.Label label133 = this.Label12;
		location = new System.Drawing.Point(9, 67);
		label133.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label134 = this.Label12;
		size = new System.Drawing.Size(77, 15);
		label134.Size = size;
		this.Label12.TabIndex = 4;
		this.Label12.Text = "Payment Amount";
		System.Windows.Forms.Label label135 = this.Label13;
		location = new System.Drawing.Point(9, 41);
		label135.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label136 = this.Label13;
		size = new System.Drawing.Size(77, 15);
		label136.Size = size;
		this.Label13.TabIndex = 2;
		this.Label13.Text = "Payment No";
		System.Windows.Forms.TextBox textBox89 = this.TextBox10;
		location = new System.Drawing.Point(562, 164);
		textBox89.Location = location;
		this.TextBox10.MaxLength = 250;
		this.TextBox10.Multiline = true;
		this.TextBox10.Name = "TextBox10";
		System.Windows.Forms.TextBox textBox90 = this.TextBox10;
		size = new System.Drawing.Size(228, 63);
		textBox90.Size = size;
		this.TextBox10.TabIndex = 14;
		System.Windows.Forms.TextBox textBox91 = this.TextBox11;
		location = new System.Drawing.Point(88, 64);
		textBox91.Location = location;
		this.TextBox11.MaxLength = 9;
		this.TextBox11.Name = "TextBox11";
		System.Windows.Forms.TextBox textBox92 = this.TextBox11;
		size = new System.Drawing.Size(149, 20);
		textBox92.Size = size;
		this.TextBox11.TabIndex = 5;
		this.TextBox11.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox93 = this.TextBox12;
		location = new System.Drawing.Point(88, 38);
		textBox93.Location = location;
		this.TextBox12.MaxLength = 15;
		this.TextBox12.Name = "TextBox12";
		System.Windows.Forms.TextBox textBox94 = this.TextBox12;
		size = new System.Drawing.Size(149, 20);
		textBox94.Size = size;
		this.TextBox12.TabIndex = 3;
		this.TextBox12.Tag = "IsRequired";
		System.Windows.Forms.Label label137 = this.Label14;
		location = new System.Drawing.Point(9, 15);
		label137.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label138 = this.Label14;
		size = new System.Drawing.Size(77, 15);
		label138.Size = size;
		this.Label14.TabIndex = 0;
		this.Label14.Text = "Customer";
		this.GridEXExporter1.IncludeChildTables = true;
		this.txtGLAccount.AccountNameLabel = null;
		this.txtGLAccount.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj = this.txtGLAccount;
		location = new System.Drawing.Point(79, 36);
		obj.Location = location;
		this.txtGLAccount.Name = "txtGLAccount";
		this.txtGLAccount.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj2 = this.txtGLAccount;
		size = new System.Drawing.Size(143, 20);
		obj2.Size = size;
		this.txtGLAccount.TabIndex = 5;
		this.txtGLAccount.Tag = "IsRequired";
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = null;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlCustomerCode1.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode1.Alternate_Card_No = null;
		this.UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCtrlCustomerCode2.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Card_Status = false;
		this.UiCtrlCustomerCode1.CustomerAddress = null;
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.customerEmailAddress = null;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		System.DateTime expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode3.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsHomeDelivery = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(88, 12);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode1.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.Mobile_Network = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.NICNO = null;
		this.UiCtrlCustomerCode1.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Pin_Code = null;
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = false;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(168, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 1;
		this.UiCtrlCustomerCode1.Tag = "IsRequired";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomer);
		this.KeyPreview = true;
		this.Name = "frmCustomerInfo";
		this.Tag = "IsRequired";
		this.Text = "Customer Defination";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomer.ResumeLayout(false);
		this.TabPgCustomerInfo.ResumeLayout(false);
		this.grpMain.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.grpCustomerBasicInfo.ResumeLayout(false);
		this.grpCustomerBasicInfo.PerformLayout();
		this.grpCustomerRef.ResumeLayout(false);
		this.grpCustomerRef.PerformLayout();
		this.grpCustomerContact.ResumeLayout(false);
		this.grpGenderInformation.ResumeLayout(false);
		this.grpGenderInformation.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpCustomerContact1.ResumeLayout(false);
		this.grpCustomerContact1.PerformLayout();
		this.grpCustomerContact2.ResumeLayout(false);
		this.grpCustomerContact2.PerformLayout();
		this.grpCustomerContact3.ResumeLayout(false);
		this.grpCustomerContact3.PerformLayout();
		this.grpCreditInfo.ResumeLayout(false);
		this.grpCreditInfo.PerformLayout();
		this.grpOpeningBalance.ResumeLayout(false);
		this.grpOpeningBalance.PerformLayout();
		this.grpDuplicate_Renewal.ResumeLayout(false);
		this.grpDuplicate_Renewal.PerformLayout();
		this.grpMembershipFeePayment.ResumeLayout(false);
		this.grpMembershipFeePayment.PerformLayout();
		this.grpCustomerInvoice.ResumeLayout(false);
		this.grpCustomerInvoice.PerformLayout();
		this.grpCardRenewalReason.ResumeLayout(false);
		this.grpCardRenewalReason.PerformLayout();
		this.TabPgCustomerView.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.grpSeacrhCriteria.ResumeLayout(false);
		this.grpSeacrhCriteria.PerformLayout();
		this.grpdates.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				btnMembershipMailingLabelsPrinting.Visible = false;
				btnMembershipCardsPrinting.Visible = false;
				btnCustomerType.Visible = false;
				btnCustomerGroupType.Visible = false;
			}
			if (!mDIParent.mnuConfiguration.Visible)
			{
				btnSystemConfiguration.Visible = false;
				btnMembershipCardsPrinting.Visible = false;
				btnMembershipMailingLabelsPrinting.Visible = false;
				btnCustomerType.Visible = false;
				btnCustomerGroupType.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[17].FormatString = "";
			grdAllRecords.RootTable.Columns[18].FormatString = "";
			grdAllRecords.RootTable.Columns[26].FormatString = "";
			grdAllRecords.RootTable.Columns[18].FormatString = "";
			grdAllRecords.RootTable.Columns[35].FormatString = "";
			grdAllRecords.RootTable.Columns[36].FormatString = "";
			grdAllRecords.RootTable.Columns[38].FormatString = "";
			grdAllRecords.RootTable.Columns[39].FormatString = "";
			grdAllRecords.RootTable.Columns[32].FormatString = "";
			grdAllRecords.RootTable.Columns[42].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[26].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[35].Visible = true;
			grdAllRecords.RootTable.Columns[36].Visible = true;
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[39].Visible = false;
			grdAllRecords.RootTable.Columns[42].Visible = true;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[20].Caption = "Email";
			grdAllRecords.RootTable.Columns[20].Visible = true;
			grdAllRecords.RootTable.Columns[24].Visible = true;
			grdAllRecords.RootTable.Columns[25].FormatString = "";
			grdAllRecords.RootTable.Columns[25].Visible = true;
			grdAllRecords.RootTable.Columns[27].FormatString = "";
			grdAllRecords.RootTable.Columns[27].Visible = false;
			grdAllRecords.RootTable.Columns[28].Visible = true;
			grdAllRecords.RootTable.Columns[29].Visible = true;
			grdAllRecords.RootTable.Columns[30].Visible = true;
			grdAllRecords.RootTable.Columns[31].Visible = true;
			grdAllRecords.RootTable.Columns[32].Visible = true;
			grdAllRecords.RootTable.Columns[34].Visible = false;
			grdAllRecords.RootTable.Columns[35].Visible = true;
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[39].Visible = false;
			grdAllRecords.RootTable.Columns[33].Visible = true;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[2].Width = 110;
			grdAllRecords.RootTable.Columns[3].Width = 70;
			grdAllRecords.RootTable.Columns[37].Width = 140;
			grdAllRecords.RootTable.Columns[4].Width = 200;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMemberInfoNew"), "True", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[5].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[5].Width = 180;
			}
			grdAllRecords.RootTable.Columns[10].Width = 110;
			grdAllRecords.RootTable.Columns[33].Width = 110;
			grdAllRecords.RootTable.Columns[21].Width = 80;
			grdAllRecords.RootTable.Columns[22].Width = 80;
			grdAllRecords.RootTable.Columns[23].Width = 80;
			if (mobjControlList["Alternate Card No"] != null)
			{
				grdAllRecords.RootTable.Columns[41].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[41].Visible = true;
			}
			grdAllRecords.RootTable.Columns[40].Width = 100;
			grdAllRecords.RootTable.Columns[41].Width = 100;
			grdAllRecords.RootTable.Columns[46].Visible = false;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmMembershipInfo.ToString() + "' AND [Control Name] like 'grdAllRecords%'");
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
			string empty = string.Empty;
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				empty = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
			}
			grdAllRecords.FilterMode = FilterMode.Automatic;
			grdAllRecords.RootTable.Columns[32].FilterRowComparison = ConditionOperator.BeginsWith;
			grdAllRecords.RootTable.Columns[43].Visible = false;
			try
			{
				grdAllRecords.RootTable.Columns[43].Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			grdAllRecords.RootTable.Columns[44].Visible = true;
			grdAllRecords.RootTable.Columns[45].Visible = false;
			grdAllRecords.RootTable.Columns[48].Visible = true;
			grdAllRecords.RootTable.Columns[49].Visible = true;
			grdAllRecords.RootTable.Columns[49].Caption = "Invoice No.";
			grdAllRecords.RootTable.Columns[50].Visible = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					grpCustomerContact.Visible = true;
				}
				else if (Convert.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString()).ToString()))
				{
					grpCustomerContact.Visible = true;
				}
				else
				{
					grpCustomerContact.Visible = false;
				}
				optRenewCard.Enabled = false;
				txtThirdPartyIntegration.Text = string.Empty;
				txtThirdPartyIntegration.Visible = false;
				lblThirdPartyIntegration.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				txtThirdPartyIntegration.Text = string.Empty;
				txtThirdPartyIntegration.Visible = false;
				lblThirdPartyIntegration.Visible = false;
				btnNew.Enabled = false;
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					btnSave.Enabled = false;
				}
				else if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					grpCustomerContact.Visible = true;
				}
				else if (Convert.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString()).ToString()))
				{
					grpCustomerContact.Visible = true;
				}
				else
				{
					grpCustomerContact.Visible = false;
				}
				optRenewCard.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
				{
					if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
					{
						optRenewCard.Enabled = false;
						txtThirdPartyIntegration.Text = string.Empty;
						txtThirdPartyIntegration.Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
						lblThirdPartyIntegration.Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
					}
					else
					{
						optRenewCard.Enabled = true;
					}
				}
				else
				{
					optRenewCard.Enabled = true;
					txtThirdPartyIntegration.Text = string.Empty;
					txtThirdPartyIntegration.Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
					lblThirdPartyIntegration.Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
				}
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					grpCustomerContact.Visible = true;
				}
				else if (Convert.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString()).ToString()))
				{
					grpCustomerContact.Visible = true;
				}
				else
				{
					grpCustomerContact.Visible = false;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				txtThirdPartyIntegration.Text = string.Empty;
				txtThirdPartyIntegration.Visible = false;
				lblThirdPartyIntegration.Visible = false;
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					grpCustomerContact.Visible = true;
				}
				else if (Convert.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString()).ToString()))
				{
					grpCustomerContact.Visible = true;
				}
				else
				{
					grpCustomerContact.Visible = false;
				}
			}
			if (mobjControlList["btnUpdate"] != null && ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false))
			{
				btnUpdate.Enabled = true;
				btnNew.Enabled = false;
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar3.btnPrint.Enabled = false;
			}
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3 && !optRenewCard.Checked) ? true : false))
			{
				btnUpdate.Enabled = false;
			}
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					GLAccountNew();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					GLAccountUpdate();
				}
			}
			if (mobjControlList["grpAllowCredit"] == null)
			{
				grpCreditInfo.Enabled = false;
			}
			else
			{
				grpCreditInfo.Enabled = true;
			}
			if (mobjControlList["Expiry Date"] == null)
			{
				dtpExpiryDate.Enabled = false;
			}
			else
			{
				dtpExpiryDate.Enabled = true;
			}
			ApplyMembershipRights();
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

	private void EnableDisableDates()
	{
		try
		{
			if (chkDates.Checked)
			{
				dtpSearchStartDate.Enabled = true;
				dtpSearchEndDate.Enabled = true;
			}
			else
			{
				dtpSearchStartDate.Enabled = false;
				dtpSearchEndDate.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgDelNtAllowed"));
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
			bool result = default(bool);
			return result;
		}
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboCustomerType.ValueMember = "Customer Type ID";
			cboCustomerType.DisplayMember = "Customer Type Name";
			cboCustomerType.DataSource = filterDataFromDataTable;
			cmbCustomerTypeSearch.ValueMember = "Customer Type ID";
			cmbCustomerTypeSearch.DisplayMember = "Customer Type Name";
			cmbCustomerTypeSearch.DataSource = filterDataFromDataTable.ToTable().Copy();
			FillAreaDropDown();
			DataTable customerTitles = new CustomerDAL().GetCustomerTitles();
			DataRow dataRow = customerTitles.NewRow();
			dataRow["CustomerTitle"] = ModUtlVariables.gstrComboZeroIndexString;
			customerTitles.Rows.InsertAt(dataRow, 0);
			cmbCustTitle.DisplayMember = "CustomerTitle";
			cmbCustTitle.DataSource = customerTitles;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()], "");
			cboCity.ValueMember = "City ID";
			cboCity.DisplayMember = "City Name";
			cboCity.DataSource = filterDataFromDataTable2;
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString()], "");
			cboGender.ValueMember = "Gender ID";
			cboGender.DisplayMember = "Gender Title";
			cboGender.DataSource = filterDataFromDataTable3;
			DataView filterDataFromDataTable4 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
			cboCardType.ValueMember = "Credit Card ID";
			cboCardType.DisplayMember = "Credit Card Name";
			cboCardType.DataSource = filterDataFromDataTable4;
			DataView filterDataFromDataTable5 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			cboCustomerGroup.ValueMember = "Member Ship Group ID";
			cboCustomerGroup.DisplayMember = "Member Ship Group Name";
			cboCustomerGroup.DataSource = filterDataFromDataTable5;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				DataView filterDataFromDataTable6 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCardTypeList.ToString()], "");
				cmbCardRenewReason.ValueMember = "Card Type ID";
				cmbCardRenewReason.DisplayMember = "Card Type Name";
				cmbCardRenewReason.DataSource = filterDataFromDataTable6;
			}
			DataTable allNetworks = new CustomerDAL().GetAllNetworks();
			DataRow dataRow2 = allNetworks.NewRow();
			dataRow2["CboID"] = 0;
			dataRow2["ENGL_US"] = "---Network---";
			allNetworks.Rows.InsertAt(dataRow2, 0);
			cboMobileNetwork.DisplayMember = "ENGL_US";
			cboMobileNetwork.ValueMember = "CboID";
			cboMobileNetwork.DataSource = allNetworks;
			DataTable maritalStatuses = new CustomerDAL().GetMaritalStatuses();
			DataRow dataRow3 = maritalStatuses.NewRow();
			dataRow3["CboID"] = 0;
			dataRow3["ENGL_US"] = "---Select---";
			maritalStatuses.Rows.InsertAt(dataRow3, 0);
			cboMaritalStatus.DisplayMember = "ENGL_US";
			cboMaritalStatus.ValueMember = "CboID";
			cboMaritalStatus.DataSource = maritalStatuses;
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
		checked
		{
			try
			{
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				mobjModel = new Customer();
				txtTotalPayable.Text = Conversions.ToString(Conversion.Val(txtMembershipFee.Text) - (Conversion.Val(txtShopDisc.Text) + Conversion.Val(txtCustomerDisc.Text)));
				Customer customer = mobjModel;
				customer.MemberID = intPKID;
				customer.MemberNo = Conversions.ToInteger(txtCustomerNo.Text);
				if (Conversions.ToDouble(Condition) == 0.0)
				{
					customer.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					customer.EnteredDate = CBOCollectionDAL.GetServerDateTime();
				}
				if (Conversions.ToDouble(Condition) == 1.0)
				{
					customer.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					customer.EditedDate = CBOCollectionDAL.GetServerDateTime();
				}
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					customer.Shop.ShopID = intpbShopID;
				}
				else
				{
					customer.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
				customer.MemberRefNo = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerRefNo.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(txtCustomerRefNo.Text)));
				customer.FeeExemption = Conversions.ToInteger(txtMembershipFee.Text);
				customer.MemberTypeID = Conversions.ToInteger(cboCustomerType.SelectedValue);
				customer.StartDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpStartDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				customer.ExpiryDate = dtpExpiryDate.Value;
				customer.MemberName = funFilterReserveText(txtCustomerName.Text);
				customer.MemberOccupation = funFilterReserveText(txtCustomerOccupation.Text);
				customer.SpouseName = funFilterReserveText(txtSpouseName.Text);
				customer.SpouseOccupation = null;
				customer.HouseAddress = funFilterReserveText(txtAddress.Text);
				customer.BlockAddress = funFilterReserveText(txtFax.Text);
				customer.StreetAddress = funFilterReserveText(txtAddress.Text);
				customer.CityArea.CityAreaID = Conversions.ToInteger(cboArea.SelectedValue);
				customer.CityArea.CityID = Conversions.ToInteger(cboCity.SelectedValue);
				customer.country = "Pakistan";
				customer.Email = funFilterReserveText(txtEmail.Text);
				customer.GSTRegNo = funFilterReserveText(txtGSTRegNo.Text);
				customer.PhoneRes = funFilterReserveText(txtPhoneRes.Text);
				customer.PhoneOff = funFilterReserveText(txtPhoneOffice.Text);
				customer.PhoneMobile = funFilterReserveText(txtMobilePhone.Text);
				if (cmbCustTitle.Text.ToUpper().Equals("---SELECT---") | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbCustTitle.Text, "", TextCompare: false) == 0))
				{
					customer.CustomerTitle = string.Empty;
				}
				else
				{
					customer.CustomerTitle = funFilterReserveText(cmbCustTitle.Text);
				}
				isAutoActivate = new CustomerTypeDAL().IsAutoActivateType(cboCustomerType.Text);
				if (isAutoActivate)
				{
					customer.status = "Activate";
					customer.CardApproval = true;
					string nicNo = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(customer.MemberID) + Conversions.ToString(customer.Shop.ShopID)));
					customer.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
				}
				else
				{
					string customerStatus = new CustomerDAL().GetCustomerStatus(intPKID, customer.Shop.ShopID);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customerStatus, "", TextCompare: false) != 0)
					{
						customer.status = customerStatus;
					}
					else
					{
						customer.status = "Applied";
					}
				}
				customer.PosCode = ModUtlVariables.gObjUserInfo.POSCode;
				if (ChkMailingStatus.Checked)
				{
					customer.MailingStatus = 1;
				}
				else
				{
					customer.MailingStatus = 0;
				}
				customer.GroupID = Conversions.ToInteger(cboCustomerGroup.SelectedValue);
				if ((optDuplicateCard.Checked && Conversions.ToDouble(Condition) == 1.0) ? true : false)
				{
					customer.CardDuplicateNO = GetMembershipCardDuplicateNo() + 1;
					customer.status = "Applied";
					DateTime date = CBOCollectionDAL.GetServerDateTime().Date;
					customer.StartDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				}
				else
				{
					customer.CardDuplicateNO = GetMembershipCardDuplicateNo();
				}
				customer.Comments = txtComments.Text.Trim();
				if (dtpDOB.Checked)
				{
					customer.MemberDOB = dtpDOB.Value;
				}
				else
				{
					customer.MemberDOB = DateTime.MinValue;
				}
				if (dtpAnniversary.Checked)
				{
					customer.MemberAnni = dtpAnniversary.Value;
				}
				else
				{
					customer.MemberAnni = DateTime.MinValue;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, "     -       -", TextCompare: false) == 0))
				{
					customer.NICNo = string.Empty;
				}
				else
				{
					customer.NICNo = funFilterReserveText(MskCustomerNIC.Text);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboGender.SelectedValue, 0, TextCompare: false))
				{
					customer.Gender = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboGender.SelectedValue, 1, TextCompare: false), "Male", "Female"));
				}
				else
				{
					customer.Gender = null;
				}
				if (dtpEndDate.Checked)
				{
					customer.EndDate = dtpEndDate.Value;
				}
				else
				{
					customer.EndDate = DateTime.MinValue;
				}
				customer.AllowCredit = chkAllowCredit.Checked;
				customer.CreditCardID = Conversions.ToInteger(cboCardType.SelectedValue);
				if (Conversions.ToDouble(Condition) == 0.0)
				{
					customer.MemberSecurityCode = funNewMemberSecurityCode();
				}
				else if ((Conversions.ToDouble(Condition) == 1.0 && (optDuplicateCard.Checked | optRenewCard.Checked)) ? true : false)
				{
					customer.MemberSecurityCode = funNewMemberSecurityCode();
				}
				else
				{
					customer.MemberSecurityCode = strCustSecurityCode;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) == 0)
				{
					customer.CreditLimit = 0;
				}
				else
				{
					customer.CreditLimit = (int)Math.Round(Convert.ToDouble(txtCreditLimit.Text));
				}
				customer.CustAddress = txtAddress.Text.Trim();
				customer.MemberRedemptionShopID = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMembershipFee.Text, string.Empty, TextCompare: false) == 0)
				{
					customer.MmebershipFee = 0.0;
				}
				else
				{
					customer.MmebershipFee = Convert.ToDouble(txtMembershipFee.Text);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopDisc.Text, string.Empty, TextCompare: false) == 0)
				{
					customer.MemberDiscount = 0.0;
				}
				else
				{
					customer.MemberDiscount = Convert.ToDouble(txtShopDisc.Text);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustOpeningBalance.Text, string.Empty, TextCompare: false) == 0)
				{
					customer.OpeningBalance = 0.0;
				}
				else
				{
					customer.OpeningBalance = Convert.ToDouble(txtCustOpeningBalance.Text);
				}
				Customer customer2 = customer;
				DateTime openingDate = new DateTime(dtpOpening.Value.Year, dtpOpening.Value.Month, dtpOpening.Value.Day, 23, 59, 0);
				customer2.OpeningDate = openingDate;
				customer.TotalPayable = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTotalPayable.Text, string.Empty, TextCompare: false) == 0, 0, Convert.ToDouble(txtTotalPayable.Text)));
				customer.PaymentMode = Conversions.ToInteger(Interaction.IIf(optCashPayment.Checked, global::Utility.Utility.EnumPaymentMode.cashPayment, global::Utility.Utility.EnumPaymentMode.CreditPayment));
				customer.DuplicateCard = optDuplicateCard.Checked;
				customer.ReNewCard = optRenewCard.Checked;
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					customer.FamilyCode = funFilterReserveText(txtfamilyCode.Text);
					customer.CardRenewReason = Conversions.ToInteger(cmbCardRenewReason.SelectedValue);
					customer.RenewDate = Conversions.ToDate(Interaction.IIf(dtpRenewDate.Checked, dtpRenewDate.Value.Date.ToString("yyyy-MM-dd"), DateTime.MinValue));
					customer.RenewRemarks = funFilterReserveText(txtRenewRemarks.Text);
				}
				customer.AlternateCardNo = funFilterReserveText(txtAlternateCardNo.Text);
				if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
				{
					if (txtGLAccount.txtACCode.Text.Length > 0)
					{
						customer.GlAccNumber = txtGLAccount.GLAccountID;
					}
				}
				else
				{
					customer.GlAccNumber = 0;
				}
				customer.ThirdPartyInteg = funFilterReserveText(txtThirdPartyIntegration.Text);
				if (((global::Utility.Utility.blnIsLoyaltyClubOn && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false) && Conversions.ToDouble(Condition) == 1.0 && objDupCard != null && objDupCard.Reason > 0)
				{
					customer.ReasonOfDuplicatCard = objDupCard.Reason;
					customer.DescOfDuplicateCard = funFilterReserveText(objDupCard.Description);
					customer.DateOfDuplicateCard = objDupCard.DuplicateDate;
					customer.PointsForDup = dupPoints;
				}
				customer.MobileNetwork = Conversions.ToInteger(cboMobileNetwork.SelectedValue);
				customer.MaritalStatus = Conversions.ToInteger(cboMaritalStatus.SelectedValue);
				customer.InvoiceNo = funFilterReserveText(txtInvoiceNo.Text);
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					customer.ActivityLog.ShopID = -1;
				}
				else
				{
					customer.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
				customer.ActivityLog.ScreenTitle = TabPgCustomerInfo.Text;
				customer.ActivityLog.LogGroup = "Shop Activities";
				customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				customer.ActivityLog.Source = "Customer Definition";
				customer = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			string text = "";
			string subClause = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cmbCustomerTypeSearch.SelectedValue, 0, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " tblMemberInfo.member_type_id = ", cmbCustomerTypeSearch.SelectedValue));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " And tblMemberInfo.member_type_id = ", cmbCustomerTypeSearch.SelectedValue));
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchCustomerName.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + " tblMemberInfo.member_name like '%" + txtSearchCustomerName.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.member_name like '%" + txtSearchCustomerName.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchSpouseName.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.Spouse_name like '%" + txtSearchSpouseName.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.Spouse_name like '%" + txtSearchSpouseName.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchCustAdd.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.Cust_address like '%" + txtSearchCustAdd.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.Cust_address like '%" + txtSearchCustAdd.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchPhoneRes.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Res like '%" + txtSearchPhoneRes.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Res like '%" + txtSearchPhoneRes.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchPhoneOff.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Off like '%" + txtSearchPhoneOff.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Off like '%" + txtSearchPhoneOff.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchMobilePhone.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Mobile like '%" + txtSearchMobilePhone.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Mobile like '%" + txtSearchMobilePhone.Text + "%'";
				}
			}
			if (chkDates.Checked)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.start_date >='" + dtpSearchStartDate.Value.ToString("yyyy/MM/dd") + "' and tblMemberInfo.expiry_date<='" + Conversions.ToString(dtpSearchEndDate.Value) + "'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND (tblMemberInfo.start_date >='" + dtpSearchStartDate.Value.ToString("yyyy/MM/dd") + "' and tblMemberInfo.expiry_date<='" + Conversions.ToString(dtpSearchEndDate.Value) + "')";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MaskedCNICSearch.Text.ToString(), checkEmptyCNIC, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.nic_no like '%" + MaskedCNICSearch.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.nic_no like '%" + MaskedCNICSearch.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAlterCardNo.Text.ToString(), "", TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.alternate_card_no like '%" + txtAlterCardNo.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.alternate_card_no like '%" + txtAlterCardNo.Text + "%'";
				}
			}
			if ((chkOnlyShopCustomer.Enabled && chkOnlyShopCustomer.Checked) ? true : false)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) : (text + " tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			}
			if ((chkHomeDeliveryCustomer.Visible && chkHomeDeliveryCustomer.Checked) ? true : false)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.DefaultBranch > 0") : (text + " tblMemberInfo.DefaultBranch > 0"));
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) ? true : false)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) : (text + " tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			}
			if (text.Trim().Length > 0)
			{
				text = " where " + text;
			}
			if (text.Trim().Length < 1 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) ? true : false))
			{
				text = " Where tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			DataTable all = new CustomerDAL().GetAll(text, subClause, Condition);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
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
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool flag = false;
		CommonDAL commonDAL = new CommonDAL();
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCustomerNo.Focus();
					return false;
				}
				if (optCreditPayment.Checked && cboCardType.SelectedIndex < 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCreditCardValidation"));
					return false;
				}
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0 && !IsValidForIntegration())
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCustomerMappingReq"));
					btnExit.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtCustomerName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerRefNo.Text, string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtCustomerRefNo.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCustomerRefNo.Focus();
					return false;
				}
				if (cboCustomerType.SelectedIndex < 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerTypeValidation"));
					cboCustomerType.Focus();
					return false;
				}
				if (cboCustomerGroup.SelectedIndex < 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerGroupValidation"));
					cboCustomerGroup.Focus();
					return false;
				}
				if (DateTime.Compare(dtpExpiryDate.Value.Date, dtpStartDate.Value.Date) < 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("'Expiry Date' should not be less than 'Start Date'. Kindly also correct 'Customer Card Expiry' at 'System Configuration > Customer Club tab'");
					dtpStartDate.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtCreditLimit.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtCreditLimit.Focus();
					return false;
				}
				if (global::Utility.Utility.blnIsLoyaltyClubOn && optRenewCard.Checked && cmbCardRenewReason.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCardStatus"));
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpStartDate.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					dtpStartDate.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpEndDate.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					dtpEndDate.Focus();
					return false;
				}
				if ((DateTime.Compare(dtpEndDate.Value, dtpStartDate.Value) <= 0 && dtpEndDate.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndDateValidation"));
					dtpStartDate.Focus();
					return false;
				}
				if (DateTime.Compare(CBOCollectionDAL.GetServerDateTime(), dtpDOB.Value) <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDOBCntGrtThnCDt"));
					dtpStartDate.Focus();
					return false;
				}
				if (DateTime.Compare(CBOCollectionDAL.GetServerDateTime(), dtpAnniversary.Value) <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAnniversaryDateValidation"));
					dtpAnniversary.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmail.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Email field is required");
						txtEmail.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Mobile Phone field is required");
						txtMobilePhone.Focus();
						return false;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("chkEnforceCustMob").ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnforceCustMobile"));
					txtMobilePhone.Focus();
					return false;
				}
				if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.Tag, "IsRequired", TextCompare: false) == 0))
				{
					switch (Mode)
					{
					case global::Utility.Utility.EnumDataMode.Edit:
						if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1 && chkAllowCredit.Checked && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.txtACCode.Text.Trim(), string.Empty, TextCompare: false) == 0) | (txtGLAccount.GLAccountID == 0)))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLAccountValidation"));
							txtGLAccount.txtACCode.Focus();
							return false;
						}
						break;
					case global::Utility.Utility.EnumDataMode.New:
						if (txtGLAccount.txtACCode.Visible && !Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && chkAllowCredit.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.txtACCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLAccountValidation"));
							txtGLAccount.txtACCode.Focus();
							return false;
						}
						break;
					}
				}
				if (Mode == global::Utility.Utility.EnumDataMode.New)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) != 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) == 0)
							{
								return true;
							}
							if (!Regex.IsMatch(MskCustomerNIC.Text, systemConfigurationValue))
							{
								ModUtlGlobalFunctions.ShowErrorMessage("CNIC number is not in a proper format");
								return false;
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0 && !new CustomerDAL().IsValidNICNo(MskCustomerNIC.Text))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateNIC"));
							MskCustomerNIC.Focus();
							return false;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterCustomerCNIC"));
						MskCustomerNIC.Focus();
						return false;
					}
				}
				if (((global::Utility.Utility.blnIsLoyaltyClubOn && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false) && Mode == global::Utility.Utility.EnumDataMode.Edit && optDuplicateCard.Checked && objDupCard != null && objDupCard.Reason > 0)
				{
					DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select cardDuplicationPoints  from tblDefLoyaltyClubThershold where member_type_id=", cboCustomerType.SelectedValue), "")));
					if (dataRow != null)
					{
						dupPoints = Conversions.ToDecimal(dataRow["cardDuplicationPoints"]);
						frmPointRedemption frmPointRedemption2 = new frmPointRedemption();
						frmPointRedemption2.Member_Id = intPKID;
						if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
						{
							frmPointRedemption2.Member_Shop_Id = intpbShopID;
						}
						else
						{
							frmPointRedemption2.Member_Shop_Id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						}
						Points = Convert.ToInt32(new CustomerDAL().GetCustomerPoints(frmPointRedemption2.Member_Id, frmPointRedemption2.Member_Shop_Id));
					}
				}
				if (Conversion.Val(txtCreditLimit.Text) > 2147483646.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Maximum credit limit has been exceeded.");
					return false;
				}
				if (Mode == global::Utility.Utility.EnumDataMode.New)
				{
					FillModel(Conversions.ToString(0));
				}
				else
				{
					FillModel(Conversions.ToString(1));
				}
			}
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
			{
				new CustomerDAL().IsValidateForSave(mobjModel);
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpStartDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				if (!commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
				break;
			}
			case global::Utility.Utility.EnumDataMode.Edit:
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.AlternateCardNo, "", TextCompare: false) != 0)
				{
					new CustomerDAL().IsValidateForUpdate(mobjModel);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, "     -       -", TextCompare: false) == 0)
				{
					MskCustomerNIC.Text = string.Empty;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0)
				{
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue2, string.Empty, TextCompare: false) == 0)
					{
						return true;
					}
					if (!Regex.IsMatch(MskCustomerNIC.Text, systemConfigurationValue2))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("CNIC number is not in a proper format");
						return false;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0 && !new CustomerDAL().IsValidNICNo(MskCustomerNIC.Text, null, mobjModel))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateNIC"));
					MskCustomerNIC.Focus();
					return false;
				}
				break;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				string left = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9))), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(9).ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, cboCustomerType.SelectedValue.ToString(), TextCompare: false) != 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MemberClubPointSystemAvailable"), "True", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation"), "True", TextCompare: false) == 0)) && mobjControlList["AllowManualEditing"] == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateCustomerType"));
					cboCustomerType.Focus();
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message.ToString(), ModUtlGlobalFunctions.GetMessageString("gMsgCustJoinDtSmallThnShopClDt"), TextCompare: false) == 0)
			{
				dtpStartDate.Focus();
			}
			throw ex2;
		}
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
			mobjModel = new Customer();
			SecurityUser securityUser = new SecurityUser();
			txtStatus.Text = "Applied";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				chkOnlyShopCustomer.Enabled = true;
			}
			else
			{
				chkOnlyShopCustomer.Enabled = false;
			}
			if (!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)))
			{
				SET_DefaultCustomerType();
			}
			else
			{
				cboCustomerType.SelectedValue = 0;
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()], "");
			try
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable.Table.Rows[0]["Member Ship Card Expiry"])) && Information.IsDate(RuntimeHelpers.GetObjectValue(filterDataFromDataTable.Table.Rows[0]["Member Ship Card Expiry"])))
				{
					dtpExpiryDate.Value = Conversions.ToDate(filterDataFromDataTable.Table.Rows[0]["Member Ship Card Expiry"]);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dtpExpiryDate.Value = DateAndTime.Now;
				ProjectData.ClearProjectError();
			}
			txtMembershipFee.Text = Conversions.ToString(Math.Round(Conversion.Val(filterDataFromDataTable.Table.Rows[0]["MemberShip Fee"].ToString()), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound))));
			txtTotalPayable.Text = txtMembershipFee.Text;
			grpCustomerInvoice.Enabled = true;
			ApplyMembershipRights();
			grpMembershipFeePayment.Enabled = true;
			intPKID = 0;
			txtCustomerNo.Text = string.Empty;
			txtCustomerRefNo.Text = string.Empty;
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			txtCustomerName.Text = string.Empty;
			txtCustomerOccupation.Text = string.Empty;
			txtSpouseName.Text = string.Empty;
			txtSpouseName.Text = string.Empty;
			txtAddress.Text = string.Empty;
			cboArea.SelectedValue = 0;
			cboCity.SelectedValue = 0;
			txtEmail.Text = string.Empty;
			txtPhoneRes.Text = string.Empty;
			txtPhoneOffice.Text = string.Empty;
			txtMobilePhone.Text = string.Empty;
			txtStatus.Text = string.Empty;
			ChkMailingStatus.Checked = true;
			cboCustomerGroup.SelectedValue = 0;
			txtComments.Text = string.Empty;
			dtpDOB.Value = CBOCollectionDAL.GetServerDateTime();
			dtpAnniversary.Value = CBOCollectionDAL.GetServerDateTime();
			MskCustomerNIC.Text = string.Empty;
			cboGender.SelectedValue = 0;
			chkAllowCredit.Checked = false;
			cboCardType.SelectedValue = 0;
			txtCreditLimit.Text = string.Empty;
			txtAddress.Text = string.Empty;
			optCashPayment.Checked = true;
			optDuplicateCard.Checked = false;
			optRenewCard.Checked = false;
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime();
			optNone.Checked = true;
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && txtGLAccount.Text.Trim().Length > 0)
			{
				txtGLAccount.Text = string.Empty;
				Label15.Text = string.Empty;
			}
			txtCustOpeningBalance.Text = string.Empty;
			txtFax.Text = string.Empty;
			cboCardType.Enabled = false;
			chkDates.Checked = false;
			dtpEndDate.Checked = false;
			dtpAnniversary.Checked = false;
			dtpDOB.Checked = false;
			txtCustomerDisc.Enabled = true;
			EnableDisableDates();
			GetNextNo();
			txtCustomerName.Focus();
			dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
			dtpSearchStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpSearchEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				txtfamilyCode.Text = string.Empty;
				txtAlternateCardNo.Text = string.Empty;
				cmbCardRenewReason.SelectedIndex = 0;
				dtpRenewDate.Checked = false;
				dtpRenewDate.Value = DateTime.Now;
				txtRenewRemarks.Text = string.Empty;
			}
			txtAlterCardNo.Text = string.Empty;
			txtAlternateCardNo.Text = string.Empty;
			cmbCustTitle.SelectedIndex = 0;
			txtGSTRegNo.Text = string.Empty;
			if (chkHomeDeliveryCustomer.Visible)
			{
				chkHomeDeliveryCustomer.Checked = false;
			}
			cboMobileNetwork.SelectedValue = 0;
			cboMaritalStatus.SelectedValue = 0;
			txtInvoiceNo.Text = string.Empty;
			OldCustomerTypeID = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(0));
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

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				isAutoActivate = new CustomerTypeDAL().IsAutoActivateType(cboCustomerType.Text);
				if (isAutoActivate)
				{
					txtStatus.Text = "Activate";
				}
				else
				{
					txtStatus.Text = "Applied";
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					isUniqueMobileNo = new CustomerTypeDAL().isUniqueMobileNo(txtMobilePhone.Text);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text, "", TextCompare: false) != 0))
					{
						if (isUniqueMobileNo)
						{
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult == DialogResult.Yes && new CustomerDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo))
							{
								try
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
									{
										CreateCustomerMaxis();
									}
									ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
									Application.DoEvents();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
									{
										objdall.SendSMS("SMS-CD-001;SMS-CD-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.MemberName.ToString() + "", 0, "", "", "Customer Definition", txtMobilePhone.Text);
									}
									if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
									{
										ModUtlGlobalFunctions.AddGLAccountListToHashTable();
									}
									Application.DoEvents();
									if (chkRefreshColl.Checked)
									{
										ModUtlGlobalFunctions.AddCustomersListToHashTable();
										ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
								GetAllRecords("OnLoad");
								int num = grdAllRecords.RowCount - 1;
								int num2 = 0;
								while (true)
								{
									int num3 = num2;
									int num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[2].Value, mobjModel.MemberNo, TextCompare: false))
									{
										grdAllRecords.Row = num2;
										break;
									}
									num2++;
								}
								ViewSelectedRecord(null, null);
								ReSetControls();
							}
						}
						else
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateCustomerMobile"));
							txtMobilePhone.Focus();
						}
					}
					else
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult2 == DialogResult.Yes && new CustomerDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo))
						{
							try
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									CreateCustomerMaxis();
								}
								ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
								Application.DoEvents();
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									objdall.SendSMS("SMS-CD-001;SMS-CD-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.MemberName.ToString() + "", 0, "", "", "Customer Definition", txtMobilePhone.Text);
								}
								if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
								{
									ModUtlGlobalFunctions.AddGLAccountListToHashTable();
								}
								Application.DoEvents();
								if (chkRefreshColl.Checked)
								{
									ModUtlGlobalFunctions.AddCustomersListToHashTable();
									ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
							GetAllRecords("OnLoad");
							int num5 = grdAllRecords.RowCount - 1;
							int num6 = 0;
							while (true)
							{
								int num7 = num6;
								int num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[2].Value, mobjModel.MemberNo, TextCompare: false))
								{
									grdAllRecords.Row = num6;
									break;
								}
								num6++;
							}
							ViewSelectedRecord(null, null);
							ReSetControls();
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex6;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				txtGLAccount.Visible = true;
				lblGLAcc.Visible = true;
			}
			else
			{
				txtGLAccount.Visible = false;
				lblGLAcc.Visible = false;
			}
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
				{
					txtGLAccount.Enabled = false;
					lblGLAcc.Enabled = false;
				}
				else
				{
					txtGLAccount.Enabled = true;
					lblGLAcc.Enabled = true;
				}
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				grpCustomerContact.Visible = true;
			}
			else if (Convert.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString(), "", TextCompare: false) == 0, false, global::Utility.Utility.GetSystemConfigurationValue("VisibleCustomerPersonalInfo").ToString()).ToString()))
			{
				grpCustomerContact.Visible = true;
			}
			else
			{
				grpCustomerContact.Visible = false;
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsEnableCustomerModule").ToString()))
			{
				chkAllowCredit.Enabled = true;
				chkAllowCredit.Checked = false;
			}
			else
			{
				chkAllowCredit.Enabled = false;
				chkAllowCredit.Checked = false;
			}
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					optDuplicateCard.Enabled = true;
					optRenewCard.Enabled = false;
					dtpEndDate.Enabled = true;
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					optDuplicateCard.Enabled = false;
					optRenewCard.Enabled = true;
					dtpEndDate.Enabled = false;
				}
			}
			else
			{
				optDuplicateCard.Enabled = true;
				optRenewCard.Enabled = true;
				dtpEndDate.Enabled = true;
			}
			if (!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)))
			{
				SET_DefaultCustomerType();
			}
			if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) && Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				txtGLAccount.Enabled = false;
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
				{
					txtGLAccount.Enabled = true;
				}
				else
				{
					txtGLAccount.Enabled = false;
				}
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					isUniqueMobileNo = new CustomerTypeDAL().isUniqueMobileNo(txtMobilePhone.Text, mobjModel);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text, "", TextCompare: false) != 0))
					{
						if (isUniqueMobileNo)
						{
							DialogResult dialogResult = DialogResult.Yes;
							dialogResult = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) != 0) ? ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1) : ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf(decimal.Compare(new decimal(Points), dupPoints) < 0, ModUtlGlobalFunctions.GetMessageString("gMsgValidateAvailablePoints"), ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"))), MessageBoxDefaultButton.Button1));
							if (dialogResult == DialogResult.Yes)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									if (decimal.Compare(dupPoints, 0m) == 0)
									{
										mobjModel.ReasonOfDuplicatCard = 0;
									}
									else if (decimal.Compare(new decimal(Points), dupPoints) < 0)
									{
										mobjModel.PointsForDup = 0m;
									}
								}
								if (new CustomerDAL().Update(mobjModel, ModUtlVariables.gObjUserInfo))
								{
									if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
									{
										ModUtlGlobalFunctions.AddGLAccountListToHashTable();
									}
									try
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
										{
											UpdateCustomerMaxis();
										}
										ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
										Application.DoEvents();
										if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
										{
											ModUtlGlobalFunctions.AddGLAccountListToHashTable();
										}
										Application.DoEvents();
										if (chkRefreshColl.Checked)
										{
											ModUtlGlobalFunctions.AddCustomersListToHashTable();
											ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
									GetAllRecords();
									int num = grdAllRecords.RowCount - 1;
									int num2 = 0;
									while (true)
									{
										int num3 = num2;
										int num4 = num;
										if (num3 > num4)
										{
											break;
										}
										if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.MemberID, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[6].Value, mobjModel.Shop.ShopID, TextCompare: false)) ? true : false)
										{
											grdAllRecords.Row = num2;
											break;
										}
										num2++;
									}
									ViewSelectedRecord(null, null);
									if (ModUtlVariables.gblnShowAfterUpdateMessages)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									}
								}
							}
						}
						else
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateCustomerMobile"));
							txtMobilePhone.Focus();
						}
					}
					else
					{
						DialogResult dialogResult2 = DialogResult.Yes;
						dialogResult2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) != 0) ? ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1) : ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf(decimal.Compare(new decimal(Points), dupPoints) < 0, ModUtlGlobalFunctions.GetMessageString("gMsgValidateAvailablePoints"), ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"))), MessageBoxDefaultButton.Button1));
						if (dialogResult2 == DialogResult.Yes)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								if (decimal.Compare(dupPoints, 0m) == 0)
								{
									mobjModel.ReasonOfDuplicatCard = 0;
								}
								else if (decimal.Compare(new decimal(Points), dupPoints) < 0)
								{
									mobjModel.PointsForDup = 0m;
								}
							}
							if (new CustomerDAL().Update(mobjModel, ModUtlVariables.gObjUserInfo))
							{
								if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
								{
									ModUtlGlobalFunctions.AddGLAccountListToHashTable();
								}
								try
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
									{
										UpdateCustomerMaxis();
									}
									ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
									Application.DoEvents();
									if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
									{
										ModUtlGlobalFunctions.AddGLAccountListToHashTable();
									}
									Application.DoEvents();
									if (chkRefreshColl.Checked)
									{
										ModUtlGlobalFunctions.AddCustomersListToHashTable();
										ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
								GetAllRecords();
								int num5 = grdAllRecords.RowCount - 1;
								int num6 = 0;
								while (true)
								{
									int num7 = num6;
									int num4 = num5;
									if (num7 > num4)
									{
										break;
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[0].Value, mobjModel.MemberID, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num6).Cells[6].Value, mobjModel.Shop.ShopID, TextCompare: false)) ? true : false)
									{
										grdAllRecords.Row = num6;
										break;
									}
									num6++;
								}
								ViewSelectedRecord(null, null);
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						throw ex6;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void FillAreaDropDown(string WhereClause = "")
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()], WhereClause);
			cboArea.ValueMember = "Area ID";
			cboArea.DisplayMember = "Area Name";
			cboArea.DataSource = filterDataFromDataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool IsValidForIntegration()
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && ((global::Utility.Utility.GetSystemConfigurationValue("CustomerSubSubAccHead") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerSubSubAccHead"), "", TextCompare: false) == 0)))
			{
				return false;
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

	private void GLAccountNew()
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
				{
					txtGLAccount.Enabled = false;
				}
				else
				{
					txtGLAccount.Enabled = true;
				}
			}
			else
			{
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
				{
					return;
				}
				if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
				{
					if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
					{
						txtGLAccount.Enabled = false;
					}
					else
					{
						txtGLAccount.Enabled = true;
					}
				}
				else
				{
					txtGLAccount.Visible = false;
					lblGLAcc.Visible = false;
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

	private void GLAccountUpdate()
	{
		try
		{
			txtGLAccount.Visible = true;
			txtGLAccount.Enabled = true;
			lblGLAcc.Visible = true;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1 && ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				txtGLAccount.Enabled = false;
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

	private void frmCustomerInfo_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCustomerPayment_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerPayment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				lblFamilyCode.Visible = true;
				txtfamilyCode.Visible = true;
				if (optRenewCard.Checked)
				{
					if (global::Utility.Utility.blnIsLoyaltyClubOn)
					{
						btnRenewCard.Visible = true;
					}
				}
				else
				{
					btnRenewCard.Visible = false;
				}
			}
			else
			{
				lblFamilyCode.Visible = false;
				txtfamilyCode.Visible = false;
				btnRenewCard.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMemberInfoNew"), "True", TextCompare: false) == 0)
			{
				grpDuplicate_Renewal.Visible = false;
				grpMembershipFeePayment.Visible = false;
				grpCustomerInvoice.Visible = false;
			}
			txtGLAccount.AccountNameLabel = Label15;
			FillCombos();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				ShopCode = filterDataFromDataTable[0]["Shop Membership Code"].ToString();
			}
			lblShopCode.Text = ShopCode;
			GetNextNo();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			SetConfigurationBaseSetting();
			optRenewCard_CheckedChanged(RuntimeHelpers.GetObjectValue(sender), e);
			txtCustomerDisc.Enabled = true;
			grpMembershipFeePayment.Enabled = true;
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				grpCustomerInvoice.Enabled = true;
				ApplyMembershipRights();
				grpMembershipFeePayment.Enabled = true;
				GetAllRecords("OnLoad");
				TabCustomer.SelectTab(0);
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				ViewSelectedRecord(null, null);
			}
			grpCreditInfo.Text = string.Empty;
			grpCardRenewalReason.Visible = false;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				GetAllRecords("OnLoad");
			}
			try
			{
				chkRefreshColl.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("RefreshCustCollection"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			ApplyAlternateCustomerCardNoRights();
			bool flag = false;
			try
			{
				flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (ModUtlGlobalFunctions.HomeDeliveryModule())
			{
				chkHomeDeliveryCustomer.Visible = true;
			}
			else
			{
				chkHomeDeliveryCustomer.Visible = false;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerPayment_Activated(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
				if (TabCustomer.SelectedIndex == 1)
				{
					TabCustomer.SelectTab(0);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnRenewCard.Name, TextCompare: false) == 0)
			{
				grpCardRenewalReason.Visible = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1))
				{
					btnSearch_Click(null, null);
				}
				ViewSelectedRecord(null, null);
				grpMembershipFeePayment.Enabled = true;
				txtCustOpeningBalance.Enabled = false;
				dtpOpening.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) != 0 && optNone.Checked)
			{
				ApplyMembershipRights();
				txtShopDisc.Enabled = false;
				txtTotalPayable.Enabled = false;
				txtCustomerDisc.Enabled = true;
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
				ViewSelectedRecord(null, null);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void ViewSelectedRecord(object sender, EventArgs e)
	{
		try
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
			if (grdAllRecords.RecordCount == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.CurrentRow.RowType != RowType.Record)
				{
					return;
				}
				intPKID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(0))), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				intPKID = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
				lblShopCode.Text = grdAllRecords.GetValue(3).ToString();
				txtCustomerName.Text = grdAllRecords.GetValue(4).ToString();
				txtCustomerName.Text = grdAllRecords.GetValue(4).ToString();
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					intpbShopID = Conversions.ToInteger(grdAllRecords.GetValue(6).ToString());
				}
				txtCustomerOccupation.Text = grdAllRecords.GetValue(12).ToString();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "0", TextCompare: false) == 0)
				{
					txtCustomerRefNo.Text = string.Empty;
					txtRefName.Text = string.Empty;
					txtRefPhone.Text = string.Empty;
				}
				else
				{
					txtCustomerRefNo.Text = grdAllRecords.GetValue(7).ToString();
				}
				if ((txtCustomerRefNo.Text.Length > 0 && Versioned.IsNumeric(txtCustomerRefNo.Text) && Conversion.Val(txtCustomerRefNo.Text) != 0.0) ? true : false)
				{
					txtCustomerRefNo_Validated(null, null);
				}
				txtAddress.Text = grdAllRecords.GetValue(14).ToString();
				txtCustomerNo.Text = new string('0', checked(6 - grdAllRecords.GetValue(2).ToString().Length)) + grdAllRecords.GetValue(2).ToString();
				cboCustomerType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9))), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(9).ToString()));
				OldCustomerTypeID = Conversions.ToInteger(cboCustomerType.SelectedValue);
				cboCustomerGroup.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(26))), ModUtlVariables.gstrComboZeroIndexString, grdAllRecords.GetValue(26).ToString()));
				if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
				{
					txtGLAccount.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(39))), "", grdAllRecords.GetValue(39).ToString()));
				}
				if ((txtGLAccount.Visible && txtGLAccount.Text.Trim().Length > 0) ? true : false)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()], "[GL Account ID] = " + txtGLAccount.Text.Trim());
					if (filterDataFromDataTable != null)
					{
						if (filterDataFromDataTable.Count != 0)
						{
							txtGLAccount.Text = filterDataFromDataTable[0]["Account Code"].ToString();
							txtGLAccount.txtACName_Validating(null, null);
						}
					}
					else
					{
						Label15.Text = string.Empty;
					}
				}
				else
				{
					Label15.Text = string.Empty;
				}
				txtStatus.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))), "", grdAllRecords.GetValue(24).ToString()));
				MskCustomerNIC.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(31))), "", grdAllRecords.GetValue(31).ToString()));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))))
				{
					dtpStartDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
				}
				else
				{
					dtpStartDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(10).ToString());
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(11))))
				{
					dtpExpiryDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
				}
				else
				{
					dtpExpiryDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(11).ToString());
				}
				if (!Information.IsDate(grdAllRecords.GetValue(29).ToString()))
				{
					dtpDOB.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpDOB.Checked = false;
				}
				else
				{
					dtpDOB.Value = Conversions.ToDate(grdAllRecords.GetValue(29).ToString());
					dtpDOB.Checked = true;
				}
				if (!Information.IsDate(grdAllRecords.GetValue(30).ToString()))
				{
					dtpAnniversary.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpAnniversary.Checked = false;
				}
				else
				{
					dtpAnniversary.Value = Conversions.ToDate(grdAllRecords.GetValue(30).ToString());
					dtpAnniversary.Checked = true;
				}
				if (!Information.IsDate(grdAllRecords.GetValue(33).ToString()))
				{
					dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpEndDate.Checked = false;
				}
				else
				{
					dtpEndDate.Value = Conversions.ToDate(grdAllRecords.GetValue(33).ToString());
					dtpEndDate.Checked = true;
				}
				cboCity.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(17))), 0, grdAllRecords.GetValue(17).ToString()));
				cboArea.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))), 0, grdAllRecords.GetValue(18).ToString()));
				txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(37))), 0, grdAllRecords.GetValue(37).ToString()));
				txtPhoneOffice.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(22))), "", grdAllRecords.GetValue(22).ToString()));
				txtPhoneRes.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(21))), "", grdAllRecords.GetValue(21).ToString()));
				txtMobilePhone.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(23))), "", grdAllRecords.GetValue(23).ToString()));
				txtFax.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))), "", grdAllRecords.GetValue(15).ToString()));
				txtEmail.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))), "", grdAllRecords.GetValue(20).ToString()));
				txtGSTRegNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(42))), "", grdAllRecords.GetValue(42).ToString()));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(32))) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(32).ToString(), string.Empty, TextCompare: false) == 0))
				{
					cboGender.SelectedValue = 0;
				}
				else
				{
					cboGender.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(32).ToString(), "Male", TextCompare: false) == 0, 1, 2));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMemberInfoNew"), "False", TextCompare: false) == 0)
				{
					txtSpouseName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(5))), "", grdAllRecords.GetValue(5).ToString()));
				}
				ChkMailingStatus.Checked = Conversions.ToBoolean(Interaction.IIf(Conversion.Val(grdAllRecords.GetValue(25).ToString()) == 1.0, true, false));
				chkAllowCredit.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(36).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				double num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(35).ToString()), "", grdAllRecords.GetValue(35).ToString()))), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound)));
				txtCreditLimit.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				optNone.Checked = true;
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(28).ToString()), " ", grdAllRecords.GetValue(28).ToString()));
				double openingBalance = CustomerDAL.GetOpeningBalance(intPKID, Conversions.ToInteger(grdAllRecords.GetValue(6).ToString()));
				txtCustOpeningBalance.Text = Strings.Format(openingBalance, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				dtpOpening.Value = CustomerDAL.GetOpeningDate(intPKID, Conversions.ToInteger(grdAllRecords.GetValue(6).ToString()));
				strCustSecurityCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(34))), "", grdAllRecords.GetValue(34).ToString()));
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					txtfamilyCode.Text = grdAllRecords.GetValue(40).ToString();
				}
				txtAlternateCardNo.Text = grdAllRecords.GetValue(41).ToString();
				txtMembershipFee.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), "", grdAllRecords.GetValue(8).ToString()))), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound))));
				txtTotalPayable.Text = txtMembershipFee.Text;
				txtThirdPartyIntegration.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(43))), "", grdAllRecords.GetValue(43).ToString()));
				cmbCustTitle.Text = string.Empty;
				string text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(44))), "", grdAllRecords.GetValue(44).ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					cmbCustTitle.SelectedText = ModUtlVariables.gstrComboZeroIndexString;
				}
				else
				{
					cmbCustTitle.SelectedText = text;
				}
				cboMobileNetwork.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(45))), 0, grdAllRecords.GetValue(45).ToString()));
				cboMaritalStatus.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(50))), 0, grdAllRecords.GetValue(50).ToString()));
				txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(49))), 0, grdAllRecords.GetValue(49).ToString()));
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
			CustomerPayment customerPayment = null;
		}
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
	}

	private void frmCustomerPayment_KeyDown(object sender, KeyEventArgs e)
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
					ViewSelectedRecord(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Definition");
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

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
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
		finally
		{
			CustomerPayment customerPayment = null;
		}
	}

	private void cboPaymentType_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		GetAllRecords();
		ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
	}

	private void optRenewCard_CheckedChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			objDupCard = null;
			if (mobjModel != null && decimal.Compare(mobjModel.PointsForDup, 0m) > 0)
			{
				mobjModel.PointsForDup = 0m;
				mobjModel.ReasonOfDuplicatCard = 0;
			}
		}
		if (global::Utility.Utility.blnIsLoyaltyClubOn)
		{
			if (optRenewCard.Checked)
			{
				btnRenewCard.Visible = true;
			}
			else
			{
				btnRenewCard.Visible = false;
				grpCardRenewalReason.Visible = false;
			}
		}
		if (optRenewCard.Checked)
		{
			grpMembershipFeePayment.Enabled = true;
			grpCustomerInvoice.Enabled = true;
			ApplyMembershipRights();
		}
		try
		{
			if (optRenewCard.Checked)
			{
				FillModel(Conversions.ToString(1));
				grpCustomerInvoice.Enabled = true;
				ApplyMembershipRights();
				grpMembershipFeePayment.Enabled = true;
				txtCustomerNo.Text = Convert.ToString(Strings.Format(mobjModel.MemberNo, "000000"));
				dtpStartDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
				if (new CustomerDAL().GetMemberFeeInfo(mobjModel))
				{
					txtMembershipFee.Text = Conversions.ToString(mobjModel.RenewFee);
					txtTotalPayable.Text = txtMembershipFee.Text;
				}
				txtShopDisc.Text = Conversions.ToString(0);
				txtTotalPayable.Text = Conversions.ToString(Conversion.Val(txtMembershipFee.Text) - (Conversion.Val(txtShopDisc.Text) + Conversion.Val(txtCustomerDisc.Text)));
				txtStatus.Text = "Applied";
				blnMemberCodeChanged = true;
				txtCustomerDisc.Enabled = true;
				btnUpdate.Focus();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			else
			{
				ApplyMembershipRights();
				txtShopDisc.Enabled = false;
				txtCustomerDisc.Enabled = false;
				txtTotalPayable.Enabled = false;
				grpMembershipFeePayment.Enabled = false;
				txtShopDisc.Text = Conversions.ToString(0);
				blnMemberCodeChanged = false;
				if (btnSave.Enabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else if (btnUpdate.Enabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboCity.SelectedIndex > 0)
			{
				FillAreaDropDown(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [city id]=", cboCity.SelectedValue), " OR [Area id]=0")));
			}
			else
			{
				cboArea.SelectedIndex = 0;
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

	private void chkAllowCredit_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAllowCredit.Checked)
		{
			txtCreditLimit.Enabled = true;
			if (intPKID == 0)
			{
				txtCustOpeningBalance.Enabled = true;
				dtpOpening.Enabled = true;
			}
		}
		else
		{
			txtCreditLimit.Text = "";
			txtCustOpeningBalance.Text = "";
			dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
			txtCreditLimit.Enabled = false;
			txtCustOpeningBalance.Enabled = false;
			dtpOpening.Enabled = false;
		}
	}

	private void optCreditPayment_CheckedChanged(object sender, EventArgs e)
	{
		if (optCreditPayment.Checked)
		{
			cboCardType.Enabled = true;
		}
		else
		{
			cboCardType.Enabled = false;
		}
	}

	private void GetNextNo()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			int nextNo = customerDAL.GetNextNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			string text = Convert.ToString(Strings.Format(nextNo, "000000"));
			txtCustomerNo.Text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private int GetMembershipCardDuplicateNo()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				return customerDAL.GetDuplicateNo(intpbShopID, Conversions.ToInteger(txtCustomerNo.Text), intPKID);
			}
			return customerDAL.GetDuplicateNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtCustomerNo.Text), intPKID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string funNewMemberSecurityCode()
	{
		string text = "";
		VBMath.Randomize();
		int num = 1;
		checked
		{
			object right = default(object);
			int num4;
			int num5;
			do
			{
				int num2 = (int)Math.Round(Conversion.Int(2f * VBMath.Rnd() + 1f));
				int num3 = num2;
				if (num3 == Conversions.ToInteger("1"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(10f * VBMath.Rnd()) + 48f));
				}
				else if (num3 == Conversions.ToInteger("2"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(26f * VBMath.Rnd()) + 65f));
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, right));
				num++;
				num4 = num;
				num5 = 2;
			}
			while (num4 <= num5);
			return text;
		}
	}

	private int GETID_From_COA(string CustomerId)
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			return customerDAL.GetCOAID(Conversions.ToInteger(CustomerId));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SET_DefaultCustomerType()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			int defaultTypeID = customerDAL.GetDefaultTypeID();
			cboCustomerType.SelectedValue = defaultTypeID;
			cboCustomerType.Enabled = false;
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
		string text = "";
		text = Strings.Replace(Txt.ToString(), "'", "''");
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	private void txtCustomerDisc_Validated(object sender, EventArgs e)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerDisc.Text, string.Empty, TextCompare: false) != 0 && Versioned.IsNumeric(txtCustomerDisc.Text)) ? true : false)
		{
			txtTotalPayable.Text = Conversions.ToString(Conversions.ToDouble(txtMembershipFee.Text) - (Conversion.Val(txtShopDisc.Text) + Conversion.Val(txtCustomerDisc.Text)));
		}
	}

	private void optDuplicateCard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (optDuplicateCard.Checked)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					objDupCard = new frmDuplicateCardInfo();
					objDupCard.ShowDialog();
					if (objDupCard.Reason == 0)
					{
						objDupCard = null;
					}
				}
				else
				{
					ApplyMembershipRights();
					grpMembershipFeePayment.Enabled = false;
					FillModel(Conversions.ToString(1));
					txtCustomerNo.Text = Convert.ToString(Strings.Format(mobjModel.MemberNo, "000000"));
					txtStatus.Text = "Applied";
					blnMemberCodeChanged = true;
				}
			}
			else
			{
				blnMemberCodeChanged = false;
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

	private void chkOnlyShopCustomer_CheckedChanged(object sender, EventArgs e)
	{
		string text = "";
		if (chkOnlyShopCustomer.Checked)
		{
			GetAllRecords(" where tblMemberInfo.Shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
		}
		else
		{
			GetAllRecords("OnLoad");
		}
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabCustomer.SelectTab(0);
			ViewSelectedRecord(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerRefNo_Validated(object sender, EventArgs e)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerRefNo.Text, string.Empty, TextCompare: false) != 0 && Versioned.IsNumeric(txtCustomerRefNo.Text)) ? true : false)
			{
				mobjModel = new Customer();
				mobjModel.MemberRefNo = Conversions.ToInteger(txtCustomerRefNo.Text.Trim());
				if (new CustomerDAL().GetReferencesInfo(mobjModel))
				{
					txtRefName.Text = mobjModel.CustomerRefName;
					txtRefPhone.Text = mobjModel.RefPhoneRes;
					return;
				}
				txtCustomerRefNo.Text = string.Empty;
				txtRefName.Text = string.Empty;
				txtRefPhone.Text = string.Empty;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRefNotExisitsValidation"));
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

	private void chkDates_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			EnableDisableDates();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditLimit_LostFocus(object sender, EventArgs e)
	{
		try
		{
			txtCreditLimit.Text = Strings.Format(Convert.ToDouble(txtCreditLimit.Text), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditLimit_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCreditLimit.Text.Trim()))
			{
				txtCreditLimit.Text = "";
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

	private void txtCustomerDisc_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCustomerDisc.Text.Trim()))
			{
				txtCustomerDisc.Text = "";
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

	private void txtSearchCustomerName_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == '\r')
			{
				btnSearch_Click(e, e);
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

	private void txtSearchSpouseName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void txtSearchPhoneRes_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void txtSearchPhoneOff_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void txtSearchMobilePhone_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void chkOnlyShopCustomer_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void dtpSearchStartDate_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void dtpSearchEndDate_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			btnSearch_Click(e, e);
		}
	}

	private void optNone_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()], "");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				objDupCard = null;
				if (mobjModel != null && decimal.Compare(mobjModel.PointsForDup, 0m) > 0)
				{
					mobjModel.PointsForDup = 0m;
					mobjModel.ReasonOfDuplicatCard = 0;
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

	private void TabCustomer_Selected(object sender, TabControlEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
			}
			else
			{
				ReSetControls();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerNo_Validated(object sender, EventArgs e)
	{
		try
		{
			if (txtCustomerNo.Text.Trim().Length <= 0)
			{
				return;
			}
			int num = checked((int)Math.Round(Conversion.Val(txtCustomerNo.Text)));
			string text = Convert.ToString(Strings.Format(num, "000000"));
			txtCustomerNo.Text = text;
			string text2 = " tblMemberInfo.Member_no='" + txtCustomerNo.Text + "'";
			text2 = ((text2.Trim().Length <= 0) ? (text2 + " tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) : (text2 + " AND tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			if (text2.Trim().Length > 0)
			{
				text2 = " where " + text2;
			}
			GetAllRecords(text2);
			if (grdAllRecords.RecordCount == 1)
			{
				ViewSelectedRecord(null, null);
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				return;
			}
			GetAllRecords(text2);
			ReSetControls();
			if (TabCustomer.SelectedIndex == 1)
			{
				TabCustomer.SelectTab(0);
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

	private void grdAllRecords_FormattingRow(object sender, RowLoadEventArgs e)
	{
	}

	private void txtCustOpeningBalance_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCustOpeningBalance.Text.Trim()))
			{
				txtCustOpeningBalance.Text = "";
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

	private void grpCustomerBasicInfo_Enter(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		grpCardRenewalReason.Visible = false;
	}

	private void txtAlternateCardNo_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtfamilyCode_TextChanged(object sender, EventArgs e)
	{
	}

	protected virtual void Finalize()
	{
	}

	public void ApplyMembershipRights()
	{
		if (mobjControlList["MemberShip Fee"] == null)
		{
			txtMembershipFee.Enabled = false;
			txtMembershipFee.ReadOnly = true;
		}
		else
		{
			txtMembershipFee.Enabled = true;
			txtMembershipFee.ReadOnly = false;
		}
	}

	public void ApplyAlternateCustomerCardNoRights()
	{
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			TabCustomer.SelectTab(0);
			ViewSelectedRecord(null, null);
		}
	}

	private void txtMembershipFee_LostFocus(object sender, EventArgs e)
	{
		try
		{
			txtMembershipFee.Text = Conversions.ToString(Math.Round(Conversion.Val(txtMembershipFee.Text.ToString()), Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, 0, global::Utility.Utility.gintAmountRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtCustOpeningBalance_LostFocus(object sender, EventArgs e)
	{
		try
		{
			txtCustOpeningBalance.Text = Strings.Format(Convert.ToDouble(txtCustOpeningBalance.Text), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerReceipt_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerReceipt);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerPayment_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerPayment);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSystemConfiguration_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerAccountOpening_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerAccountClosing);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnMembershipCardsPrinting_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmMembershipCardPrinting);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnMembershipMailingLabelsPrinting_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmMembershipLetters);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerGroupType_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerGroupType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerType_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	public void CreateCustomerMaxis()
	{
		try
		{
			MaxisCustomer maxisCustomer = new MaxisCustomer();
			maxisCustomer.email = mobjModel.Email;
			maxisCustomer.firstname = mobjModel.MemberName;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt"), "1/1/0001 12:00:00 AM", TextCompare: false) == 0)
			{
				maxisCustomer.dob = DateTime.Now.ToString("M/d/yyyy h:mm:ss tt");
			}
			else
			{
				maxisCustomer.dob = mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.Gender, "Female", TextCompare: false) == 0)
			{
				maxisCustomer.gender = 2;
			}
			else
			{
				maxisCustomer.gender = 1;
			}
			maxisCustomer.created_at = mobjModel.EnteredDate.ToString("M/d/yyyy h:mm:ss tt");
			MaxisCustomAttribute maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "customer_mobile_no";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.PhoneMobile, "", TextCompare: false) == 0)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = mobjModel.PhoneMobile;
			}
			List<MaxisCustomAttribute> list = new List<MaxisCustomAttribute>();
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_customer_code";
			maxisCustomAttribute.value = lblShopCode.Text + "-" + txtCustomerNo.Text + "-0" + mobjModel.CardDuplicateNO;
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_country_id";
			if (mobjModel.CityArea.CityID < 1)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = Conversions.ToString(mobjModel.CityArea.CityID);
			}
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_shop_id";
			maxisCustomAttribute.value = Conversions.ToString(mobjModel.Shop.ShopID);
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_group_id";
			maxisCustomAttribute.value = Conversions.ToString(mobjModel.MemberTypeID);
			list.Add(maxisCustomAttribute);
			maxisCustomer.custom_attributes = list;
			MaxisRoot maxisRoot = new MaxisRoot();
			maxisRoot.customer = maxisCustomer;
			string text = JsonConvert.SerializeObject(maxisRoot);
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			int memberID = mobjModel.MemberID;
			int shopID = mobjModel.Shop.ShopID;
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("MaxisBaseURL");
			string text2 = systemConfigurationValue + "customers";
			Thread thread = new Thread([SpecialName] () =>
			{
				try
				{
					using HttpClient httpClient = new HttpClient();
					HttpContent content = new StringContent(text, Encoding.UTF8, "application/json");
					object obj = httpClient.PostAsync(text2, content).Result;
					object obj2 = obj.ToString();
					string redirectedURL = string.Empty;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(obj, null, "StatusCode", new object[0], null, null, null), (HttpStatusCode)308, TextCompare: false))
					{
						object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Headers", new object[0], null, null, null), null, "Location", new object[0], null, null, null));
						redirectedURL = objectValue.ToString();
						content = new StringContent(text, Encoding.UTF8, "application/json");
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(objectValue),
							content
						};
						bool[] array2 = new bool[2] { true, true };
						object instance = NewLateBinding.LateGet(httpClient, null, "PostAsync", array, null, null, array2);
						if (array2[0])
						{
							objectValue = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array2[1])
						{
							content = (HttpContent)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(HttpContent));
						}
						obj = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "Result", new object[0], null, null, null));
					}
					object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
					new CustomerDAL().MaxisCustomerAPICallsLog("Save", CBOCollectionDAL.GetServerDateTime(), text, Conversions.ToString(objectValue2), text2, redirectedURL, Conversions.ToString(obj2), "Customer Definition Screen");
					if (Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "IsSuccessStatusCode", new object[0], null, null, null)))
					{
						object obj3 = objectValue2.ToString().Split(',')[0].Split(':')[1];
						if (!new CustomerDAL().InsertAltCardNoFromMaxis((string)obj3, memberID, shopID))
						{
						}
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					throw ex4;
				}
			});
			thread.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UpdateCustomerMaxis()
	{
		try
		{
			MaxisCustomerUpdate maxisCustomerUpdate = new MaxisCustomerUpdate();
			maxisCustomerUpdate.email = mobjModel.Email;
			maxisCustomerUpdate.firstname = mobjModel.MemberName;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt"), "1/1/0001 12:00:00 AM", TextCompare: false) == 0)
			{
				maxisCustomerUpdate.dob = DateTime.Now.ToString("M/d/yyyy h:mm:ss tt");
			}
			else
			{
				maxisCustomerUpdate.dob = mobjModel.MemberDOB.ToString("M/d/yyyy h:mm:ss tt");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.Gender, "Female", TextCompare: false) == 0)
			{
				maxisCustomerUpdate.gender = 2;
			}
			else
			{
				maxisCustomerUpdate.gender = 1;
			}
			maxisCustomerUpdate.created_at = mobjModel.EditedDate.ToString("M/d/yyyy h:mm:ss tt");
			MaxisCustomAttribute maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "customer_mobile_no";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjModel.PhoneMobile, "", TextCompare: false) == 0)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = mobjModel.PhoneMobile;
			}
			List<MaxisCustomAttribute> list = new List<MaxisCustomAttribute>();
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_country_id";
			if (mobjModel.CityArea.CityID < 1)
			{
				maxisCustomAttribute.value = "null";
			}
			else
			{
				maxisCustomAttribute.value = Conversions.ToString(mobjModel.CityArea.CityID);
			}
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_shop_id";
			maxisCustomAttribute.value = Conversions.ToString(mobjModel.Shop.ShopID);
			list.Add(maxisCustomAttribute);
			maxisCustomAttribute = new MaxisCustomAttribute();
			maxisCustomAttribute.attribute_code = "candela_group_id";
			maxisCustomAttribute.value = Conversions.ToString(mobjModel.MemberTypeID);
			list.Add(maxisCustomAttribute);
			maxisCustomerUpdate.custom_attributes = list;
			MaxisRootUpdate maxisRootUpdate = new MaxisRootUpdate();
			maxisRootUpdate.customer = maxisCustomerUpdate;
			string text = JsonConvert.SerializeObject(maxisRootUpdate);
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			if (global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey") != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey"), "", TextCompare: false) != 0)
				{
					MaxisTokenKey = global::Utility.Utility.GetSystemConfigurationValue("MaxisTokenKey");
				}
				else
				{
					MaxisTokenKey = "h3047g8zkaif7c0ow58apen90eo2d144";
				}
			}
			else
			{
				MaxisTokenKey = "h3047g8zkaif7c0ow58apen90eo2d144";
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("MaxisBaseURL");
			string text2 = systemConfigurationValue + "customers/" + mobjModel.AlternateCardNo;
			Thread thread = new Thread([SpecialName] () =>
			{
				try
				{
					using HttpClient httpClient = new HttpClient();
					httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", MaxisTokenKey);
					HttpContent content = new StringContent(text, Encoding.UTF8, "application/json");
					object obj = httpClient.PutAsync(text2, content).Result;
					object obj2 = obj.ToString();
					string redirectedURL = string.Empty;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(obj, null, "StatusCode", new object[0], null, null, null), (HttpStatusCode)308, TextCompare: false))
					{
						object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Headers", new object[0], null, null, null), null, "Location", new object[0], null, null, null));
						redirectedURL = objectValue.ToString();
						content = new StringContent(text, Encoding.UTF8, "application/json");
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(objectValue),
							content
						};
						bool[] array2 = new bool[2] { true, true };
						object instance = NewLateBinding.LateGet(httpClient, null, "PutAsync", array, null, null, array2);
						if (array2[0])
						{
							objectValue = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array2[1])
						{
							content = (HttpContent)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(HttpContent));
						}
						obj = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "Result", new object[0], null, null, null));
					}
					object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
					new CustomerDAL().MaxisCustomerAPICallsLog("Update", CBOCollectionDAL.GetServerDateTime(), text, Conversions.ToString(objectValue2), text2, redirectedURL, Conversions.ToString(obj2), "Customer Defination Screen");
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					throw ex4;
				}
			});
			thread.Start();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
