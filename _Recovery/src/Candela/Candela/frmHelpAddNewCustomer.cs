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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmHelpAddNewCustomer : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpCustomerBasicInfo")]
	private GroupBox _grpCustomerBasicInfo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblShopCode")]
	private TextBox _lblShopCode;

	[AccessedThroughProperty("dtpAnniversary")]
	private DateTimePicker _dtpAnniversary;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("txtCustomerNo")]
	private TextBox _txtCustomerNo;

	[AccessedThroughProperty("lblAnniversary")]
	private Label _lblAnniversary;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblExpiryDate")]
	private Label _lblExpiryDate;

	[AccessedThroughProperty("dtpDOB")]
	private DateTimePicker _dtpDOB;

	[AccessedThroughProperty("dtpExpiryDate")]
	private DateTimePicker _dtpExpiryDate;

	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[AccessedThroughProperty("lblDOB")]
	private Label _lblDOB;

	[AccessedThroughProperty("cboCustomerType")]
	private ComboBox _cboCustomerType;

	[AccessedThroughProperty("lblCustomerType")]
	private Label _lblCustomerType;

	[AccessedThroughProperty("lblCustomer")]
	private Label _lblCustomer;

	[AccessedThroughProperty("grpCustomerContact1")]
	private GroupBox _grpCustomerContact1;

	[AccessedThroughProperty("cboArea")]
	private ComboBox _cboArea;

	[AccessedThroughProperty("lblArea")]
	private Label _lblArea;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("cboCity")]
	private ComboBox _cboCity;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("grpCustomerContact2")]
	private GroupBox _grpCustomerContact2;

	[AccessedThroughProperty("lblPhoneOffice")]
	private Label _lblPhoneOffice;

	[AccessedThroughProperty("txtPhoneOffice")]
	private TextBox _txtPhoneOffice;

	[AccessedThroughProperty("lblMobilePhone")]
	private Label _lblMobilePhone;

	[AccessedThroughProperty("txtMobilePhone")]
	private TextBox _txtMobilePhone;

	[AccessedThroughProperty("lblPhoneRes")]
	private Label _lblPhoneRes;

	[AccessedThroughProperty("txtPhoneRes")]
	private TextBox _txtPhoneRes;

	[AccessedThroughProperty("cboGender")]
	private ComboBox _cboGender;

	[AccessedThroughProperty("lblGender")]
	private Label _lblGender;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblEndDate")]
	private Label _lblEndDate;

	[AccessedThroughProperty("grpCustomerContact3")]
	private GroupBox _grpCustomerContact3;

	[AccessedThroughProperty("MskCustomerNIC")]
	private MaskedTextBox _MskCustomerNIC;

	[AccessedThroughProperty("lblCustomerNIC")]
	private Label _lblCustomerNIC;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("cboCustomerGroup")]
	private ComboBox _cboCustomerGroup;

	[AccessedThroughProperty("lblCustomerGrp")]
	private Label _lblCustomerGrp;

	[AccessedThroughProperty("grpCreditLimit")]
	private GroupBox _grpCreditLimit;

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

	[AccessedThroughProperty("ChkMailingStatus")]
	private CheckBox _ChkMailingStatus;

	[AccessedThroughProperty("LblEmail")]
	private Label _LblEmail;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("TxtAlternateCode")]
	private TextBox _TxtAlternateCode;

	[AccessedThroughProperty("FlowLayoutPanel2")]
	private FlowLayoutPanel _FlowLayoutPanel2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("PnlAlternateCard")]
	private Panel _PnlAlternateCard;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtHiddenPinCode")]
	private TextBox _txtHiddenPinCode;

	[AccessedThroughProperty("txtHiddenBlockAddress")]
	private TextBox _txtHiddenBlockAddress;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtRegNo")]
	private TextBox _txtRegNo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbCustTitle")]
	private ComboBox _cmbCustTitle;

	[AccessedThroughProperty("cboMobileNetwork")]
	private ComboBox _cboMobileNetwork;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtNTN")]
	private TextBox _txtNTN;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	private int _NewCustomerID;

	private int _SelectedCustomerId;

	private int _SelectedShopId;

	private string _Mode;

	private bool _ApplyVAlidations;

	private bool _CustomerUpdated;

	private bool _EnforceCustomerMobileNo;

	/// <summary>
	///  change by Farooq-H
	///  </summary>
	/// <remarks>CR#5608</remarks>
	private string strRedcardPostfix;

	private string _AlternateRedCardCustomerCode;

	private string customerCNIC;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private bool blnMemberCodeChanged;

	private string ShopCode;

	private SMSConfigurationDAL objdall;

	private string strWebURL;

	private string strRedCardUserId;

	private string strRedCardUserPassword;

	private string strRedCardNumber;

	private string checkEmptyCNIC;

	private bool isUniqueMobileNo;

	private Process OSK;

	private string currentfocusMainScreen;

	public const int DTM_FIRST = 4096;

	public const int DTM_GETMONTHCAL = 4104;

	private const int McmFirst = 4096;

	private const int McmGetminreqrect = 4105;

	private string ShopMembershipCode;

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
			_grpCustomerBasicInfo = value;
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
			EventHandler value2 = lblShopCode_Enter;
			if (_lblShopCode != null)
			{
				_lblShopCode.Enter -= value2;
			}
			_lblShopCode = value;
			if (_lblShopCode != null)
			{
				_lblShopCode.Enter += value2;
			}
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpAnniversary != null)
			{
				_dtpAnniversary.DropDown -= value2;
			}
			_dtpAnniversary = value;
			if (_dtpAnniversary != null)
			{
				_dtpAnniversary.DropDown += value2;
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
			EventHandler value2 = txtCustomerName_Enter;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.Enter -= value2;
			}
			_txtCustomerName = value;
			if (_txtCustomerName != null)
			{
				_txtCustomerName.Enter += value2;
			}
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
			EventHandler value2 = txtCustomerNo_Enter;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.Enter -= value2;
			}
			_txtCustomerNo = value;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.Enter += value2;
			}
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpStartDate != null)
			{
				_dtpStartDate.DropDown -= value2;
			}
			_dtpStartDate = value;
			if (_dtpStartDate != null)
			{
				_dtpStartDate.DropDown += value2;
			}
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpDOB != null)
			{
				_dtpDOB.DropDown -= value2;
			}
			_dtpDOB = value;
			if (_dtpDOB != null)
			{
				_dtpDOB.DropDown += value2;
			}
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpExpiryDate != null)
			{
				_dtpExpiryDate.DropDown -= value2;
			}
			_dtpExpiryDate = value;
			if (_dtpExpiryDate != null)
			{
				_dtpExpiryDate.DropDown += value2;
			}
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
			EventHandler value2 = txtAddress_Enter;
			if (_txtAddress != null)
			{
				_txtAddress.Enter -= value2;
			}
			_txtAddress = value;
			if (_txtAddress != null)
			{
				_txtAddress.Enter += value2;
			}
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
			EventHandler value2 = txtPhoneOffice_Enter;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.Enter -= value2;
			}
			_txtPhoneOffice = value;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.Enter += value2;
			}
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
			EventHandler value2 = txtMobilePhone_Enter;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.Enter -= value2;
			}
			_txtMobilePhone = value;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.Enter += value2;
			}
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
			EventHandler value2 = txtPhoneRes_Enter;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.Enter -= value2;
			}
			_txtPhoneRes = value;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.Enter += value2;
			}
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpEndDate != null)
			{
				_dtpEndDate.DropDown -= value2;
			}
			_dtpEndDate = value;
			if (_dtpEndDate != null)
			{
				_dtpEndDate.DropDown += value2;
			}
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
			EventHandler value2 = MskCustomerNIC_Enter;
			if (_MskCustomerNIC != null)
			{
				_MskCustomerNIC.Enter -= value2;
			}
			_MskCustomerNIC = value;
			if (_MskCustomerNIC != null)
			{
				_MskCustomerNIC.Enter += value2;
			}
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual GroupBox grpCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCreditLimit = value;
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
			EventHandler value2 = DateTimePicker1_DropDown;
			if (_dtpOpening != null)
			{
				_dtpOpening.DropDown -= value2;
			}
			_dtpOpening = value;
			if (_dtpOpening != null)
			{
				_dtpOpening.DropDown += value2;
			}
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
			EventHandler value2 = txtCustOpeningBalance_Enter;
			EventHandler value3 = txtCustOpeningBalance_LostFocus;
			if (_txtCustOpeningBalance != null)
			{
				_txtCustOpeningBalance.Enter -= value2;
				_txtCustOpeningBalance.LostFocus -= value3;
			}
			_txtCustOpeningBalance = value;
			if (_txtCustOpeningBalance != null)
			{
				_txtCustOpeningBalance.Enter += value2;
				_txtCustOpeningBalance.LostFocus += value3;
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
			EventHandler value2 = txtCreditLimit_Enter;
			EventHandler value3 = txtCreditLimit_LostFocus;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.Enter -= value2;
				_txtCreditLimit.LostFocus -= value3;
			}
			_txtCreditLimit = value;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.Enter += value2;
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
			EventHandler value2 = ChkMailingStatus_CheckedChanged;
			if (_ChkMailingStatus != null)
			{
				_ChkMailingStatus.CheckedChanged -= value2;
			}
			_ChkMailingStatus = value;
			if (_ChkMailingStatus != null)
			{
				_ChkMailingStatus.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label LblEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblEmail = value;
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
			EventHandler value2 = txtEmail_Enter;
			if (_txtEmail != null)
			{
				_txtEmail.Enter -= value2;
			}
			_txtEmail = value;
			if (_txtEmail != null)
			{
				_txtEmail.Enter += value2;
			}
		}
	}

	internal virtual TextBox TxtAlternateCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtAlternateCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TxtAlternateCode_Enter;
			if (_TxtAlternateCode != null)
			{
				_TxtAlternateCode.Enter -= value2;
			}
			_TxtAlternateCode = value;
			if (_TxtAlternateCode != null)
			{
				_TxtAlternateCode.Enter += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel2 = value;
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

	internal virtual Panel PnlAlternateCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _PnlAlternateCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PnlAlternateCard = value;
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

	internal virtual TextBox txtHiddenPinCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHiddenPinCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHiddenPinCode = value;
		}
	}

	internal virtual TextBox txtHiddenBlockAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHiddenBlockAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHiddenBlockAddress = value;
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

	internal virtual TextBox txtRegNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtRegNo_Enter;
			if (_txtRegNo != null)
			{
				_txtRegNo.Enter -= value2;
			}
			_txtRegNo = value;
			if (_txtRegNo != null)
			{
				_txtRegNo.Enter += value2;
			}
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

	internal virtual TextBox txtNTN
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNTN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNTN = value;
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

	public int NewCustomerID => _NewCustomerID;

	public int SelectedCustomerId
	{
		get
		{
			return _SelectedCustomerId;
		}
		set
		{
			_SelectedCustomerId = value;
		}
	}

	public int SelectedShopId
	{
		get
		{
			return _SelectedShopId;
		}
		set
		{
			_SelectedShopId = value;
		}
	}

	public string Mode
	{
		get
		{
			return _Mode;
		}
		set
		{
			_Mode = value;
		}
	}

	public bool ApplyVAlidations
	{
		get
		{
			return _ApplyVAlidations;
		}
		set
		{
			_ApplyVAlidations = value;
		}
	}

	public bool CustomerUpdated
	{
		get
		{
			return _CustomerUpdated;
		}
		set
		{
			_CustomerUpdated = value;
		}
	}

	public bool EnforceCustomerMobileNo
	{
		get
		{
			return _EnforceCustomerMobileNo;
		}
		set
		{
			_EnforceCustomerMobileNo = value;
		}
	}

	public string AlternateRedCardCustomerCode
	{
		set
		{
			_AlternateRedCardCustomerCode = value;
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
		this.grpCustomerBasicInfo = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtNTN = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cmbCustTitle = new System.Windows.Forms.ComboBox();
		this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
		this.dtpAnniversary = new System.Windows.Forms.DateTimePicker();
		this.lblExpiryDate = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblAnniversary = new System.Windows.Forms.Label();
		this.PnlAlternateCard = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.TxtAlternateCode = new System.Windows.Forms.TextBox();
		this.cboCustomerGroup = new System.Windows.Forms.ComboBox();
		this.lblCustomerGrp = new System.Windows.Forms.Label();
		this.lblShopCode = new System.Windows.Forms.TextBox();
		this.txtCustomerNo = new System.Windows.Forms.TextBox();
		this.cboCustomerType = new System.Windows.Forms.ComboBox();
		this.lblCustomerType = new System.Windows.Forms.Label();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.dtpDOB = new System.Windows.Forms.DateTimePicker();
		this.lblDOB = new System.Windows.Forms.Label();
		this.grpCustomerContact1 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtRegNo = new System.Windows.Forms.TextBox();
		this.txtHiddenBlockAddress = new System.Windows.Forms.TextBox();
		this.txtHiddenPinCode = new System.Windows.Forms.TextBox();
		this.LblEmail = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.cboArea = new System.Windows.Forms.ComboBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.lblArea = new System.Windows.Forms.Label();
		this.cboCity = new System.Windows.Forms.ComboBox();
		this.lblCity = new System.Windows.Forms.Label();
		this.grpCustomerContact2 = new System.Windows.Forms.GroupBox();
		this.cboMobileNetwork = new System.Windows.Forms.ComboBox();
		this.lblPhoneOffice = new System.Windows.Forms.Label();
		this.txtPhoneOffice = new System.Windows.Forms.TextBox();
		this.lblMobilePhone = new System.Windows.Forms.Label();
		this.txtMobilePhone = new System.Windows.Forms.TextBox();
		this.lblPhoneRes = new System.Windows.Forms.Label();
		this.txtPhoneRes = new System.Windows.Forms.TextBox();
		this.grpCustomerContact3 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.ChkMailingStatus = new System.Windows.Forms.CheckBox();
		this.MskCustomerNIC = new System.Windows.Forms.MaskedTextBox();
		this.cboGender = new System.Windows.Forms.ComboBox();
		this.lblGender = new System.Windows.Forms.Label();
		this.lblCustomerNIC = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.grpCreditLimit = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.grpOpeningBalance = new System.Windows.Forms.GroupBox();
		this.lblOpeningDate = new System.Windows.Forms.Label();
		this.dtpOpening = new System.Windows.Forms.DateTimePicker();
		this.lblCustOpeningBalance = new System.Windows.Forms.Label();
		this.txtCustOpeningBalance = new System.Windows.Forms.TextBox();
		this.lblCreditLimit = new System.Windows.Forms.Label();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.chkAllowCredit = new System.Windows.Forms.CheckBox();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.grpCustomerBasicInfo.SuspendLayout();
		this.FlowLayoutPanel2.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.PnlAlternateCard.SuspendLayout();
		this.grpCustomerContact1.SuspendLayout();
		this.grpCustomerContact2.SuspendLayout();
		this.grpCustomerContact3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.grpCreditLimit.SuspendLayout();
		this.grpOpeningBalance.SuspendLayout();
		this.SuspendLayout();
		this.grpCustomerBasicInfo.Controls.Add(this.Label7);
		this.grpCustomerBasicInfo.Controls.Add(this.txtNTN);
		this.grpCustomerBasicInfo.Controls.Add(this.Label4);
		this.grpCustomerBasicInfo.Controls.Add(this.cmbCustTitle);
		this.grpCustomerBasicInfo.Controls.Add(this.FlowLayoutPanel2);
		this.grpCustomerBasicInfo.Controls.Add(this.cboCustomerGroup);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomerGrp);
		this.grpCustomerBasicInfo.Controls.Add(this.lblShopCode);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCustomerNo);
		this.grpCustomerBasicInfo.Controls.Add(this.cboCustomerType);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomerType);
		this.grpCustomerBasicInfo.Controls.Add(this.lblCustomer);
		this.grpCustomerBasicInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpCustomerBasicInfo;
		System.Drawing.Point location = new System.Drawing.Point(3, 36);
		groupBox.Location = location;
		this.grpCustomerBasicInfo.Name = "grpCustomerBasicInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpCustomerBasicInfo;
		System.Drawing.Size size = new System.Drawing.Size(783, 214);
		groupBox2.Size = size;
		this.grpCustomerBasicInfo.TabIndex = 1;
		this.grpCustomerBasicInfo.TabStop = false;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(5, 173);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(40, 15);
		label2.Size = size;
		this.Label7.TabIndex = 19;
		this.Label7.Text = "NTN #";
		this.txtNTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtNTN;
		location = new System.Drawing.Point(68, 171);
		textBox.Location = location;
		this.txtNTN.MaxLength = 25;
		this.txtNTN.Name = "txtNTN";
		System.Windows.Forms.TextBox textBox2 = this.txtNTN;
		size = new System.Drawing.Size(202, 30);
		textBox2.Size = size;
		this.txtNTN.TabIndex = 18;
		this.txtNTN.Tag = "";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(8, 137);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(27, 13);
		label4.Size = size;
		this.Label4.TabIndex = 7;
		this.Label4.Text = "Title";
		this.cmbCustTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.cmbCustTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbCustTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCustTitle.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCustTitle;
		location = new System.Drawing.Point(68, 133);
		comboBox.Location = location;
		this.cmbCustTitle.Name = "cmbCustTitle";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCustTitle;
		size = new System.Drawing.Size(202, 33);
		comboBox2.Size = size;
		this.cmbCustTitle.TabIndex = 8;
		this.FlowLayoutPanel2.Controls.Add(this.Panel2);
		this.FlowLayoutPanel2.Controls.Add(this.PnlAlternateCard);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel2;
		location = new System.Drawing.Point(276, 10);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel2;
		size = new System.Drawing.Size(501, 191);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel2.TabIndex = 1;
		this.Panel2.Controls.Add(this.txtCustomerName);
		this.Panel2.Controls.Add(this.lblStartDate);
		this.Panel2.Controls.Add(this.dtpExpiryDate);
		this.Panel2.Controls.Add(this.dtpAnniversary);
		this.Panel2.Controls.Add(this.lblExpiryDate);
		this.Panel2.Controls.Add(this.dtpStartDate);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.lblEndDate);
		this.Panel2.Controls.Add(this.dtpEndDate);
		this.Panel2.Controls.Add(this.lblAnniversary);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(3, 3);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(498, 122);
		panel2.Size = size;
		this.Panel2.TabIndex = 1;
		this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerName;
		location = new System.Drawing.Point(70, 3);
		textBox3.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerName;
		size = new System.Drawing.Size(421, 30);
		textBox4.Size = size;
		this.txtCustomerName.TabIndex = 1;
		this.txtCustomerName.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblStartDate;
		location = new System.Drawing.Point(10, 45);
		label5.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label6 = this.lblStartDate;
		size = new System.Drawing.Size(60, 17);
		label6.Size = size;
		this.lblStartDate.TabIndex = 2;
		this.lblStartDate.Text = "Start Date";
		this.dtpExpiryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpExpiryDate.Enabled = false;
		this.dtpExpiryDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpExpiryDate;
		location = new System.Drawing.Point(70, 83);
		dateTimePicker.Location = location;
		this.dtpExpiryDate.Name = "dtpExpiryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpExpiryDate;
		size = new System.Drawing.Size(155, 30);
		dateTimePicker2.Size = size;
		this.dtpExpiryDate.TabIndex = 7;
		this.dtpExpiryDate.TabStop = false;
		this.dtpAnniversary.Checked = false;
		this.dtpAnniversary.CustomFormat = "dd/MM/yyyy";
		this.dtpAnniversary.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpAnniversary.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpAnniversary;
		location = new System.Drawing.Point(294, 82);
		dateTimePicker3.Location = location;
		this.dtpAnniversary.Name = "dtpAnniversary";
		this.dtpAnniversary.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpAnniversary;
		size = new System.Drawing.Size(197, 30);
		dateTimePicker4.Size = size;
		this.dtpAnniversary.TabIndex = 9;
		System.Windows.Forms.Label label7 = this.lblExpiryDate;
		location = new System.Drawing.Point(10, 85);
		label7.Location = location;
		this.lblExpiryDate.Name = "lblExpiryDate";
		System.Windows.Forms.Label label8 = this.lblExpiryDate;
		size = new System.Drawing.Size(67, 17);
		label8.Size = size;
		this.lblExpiryDate.TabIndex = 6;
		this.lblExpiryDate.Text = "Expiry Date";
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpStartDate;
		location = new System.Drawing.Point(70, 43);
		dateTimePicker5.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpStartDate;
		size = new System.Drawing.Size(155, 30);
		dateTimePicker6.Size = size;
		this.dtpStartDate.TabIndex = 3;
		this.dtpStartDate.TabStop = false;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(12, 6);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(49, 15);
		label10.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Name";
		System.Windows.Forms.Label label11 = this.lblEndDate;
		location = new System.Drawing.Point(231, 46);
		label11.Location = location;
		this.lblEndDate.Name = "lblEndDate";
		System.Windows.Forms.Label label12 = this.lblEndDate;
		size = new System.Drawing.Size(57, 15);
		label12.Size = size;
		this.lblEndDate.TabIndex = 4;
		this.lblEndDate.Text = "End Date";
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Enabled = false;
		this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpEndDate;
		location = new System.Drawing.Point(294, 43);
		dateTimePicker7.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		this.dtpEndDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpEndDate;
		size = new System.Drawing.Size(197, 30);
		dateTimePicker8.Size = size;
		this.dtpEndDate.TabIndex = 5;
		System.Windows.Forms.Label label13 = this.lblAnniversary;
		location = new System.Drawing.Point(231, 85);
		label13.Location = location;
		this.lblAnniversary.Name = "lblAnniversary";
		System.Windows.Forms.Label label14 = this.lblAnniversary;
		size = new System.Drawing.Size(76, 15);
		label14.Size = size;
		this.lblAnniversary.TabIndex = 8;
		this.lblAnniversary.Text = "Anniversary";
		this.PnlAlternateCard.Controls.Add(this.Label2);
		this.PnlAlternateCard.Controls.Add(this.TxtAlternateCode);
		System.Windows.Forms.Panel pnlAlternateCard = this.PnlAlternateCard;
		location = new System.Drawing.Point(3, 131);
		pnlAlternateCard.Location = location;
		this.PnlAlternateCard.Name = "PnlAlternateCard";
		System.Windows.Forms.Panel pnlAlternateCard2 = this.PnlAlternateCard;
		size = new System.Drawing.Size(498, 43);
		pnlAlternateCard2.Size = size;
		this.PnlAlternateCard.TabIndex = 230;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(9, 9);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(160, 15);
		label16.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Alternate Card #";
		this.TxtAlternateCode.BackColor = System.Drawing.SystemColors.Window;
		this.TxtAlternateCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox txtAlternateCode = this.TxtAlternateCode;
		location = new System.Drawing.Point(176, 6);
		txtAlternateCode.Location = location;
		this.TxtAlternateCode.MaxLength = 50;
		this.TxtAlternateCode.Name = "TxtAlternateCode";
		this.TxtAlternateCode.ReadOnly = true;
		this.TxtAlternateCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.TextBox txtAlternateCode2 = this.TxtAlternateCode;
		size = new System.Drawing.Size(315, 33);
		txtAlternateCode2.Size = size;
		this.TxtAlternateCode.TabIndex = 6;
		this.TxtAlternateCode.Tag = "IsRequired";
		this.cboCustomerGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboCustomerGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboCustomerGroup;
		location = new System.Drawing.Point(68, 94);
		comboBox3.Location = location;
		this.cboCustomerGroup.Name = "cboCustomerGroup";
		System.Windows.Forms.ComboBox comboBox4 = this.cboCustomerGroup;
		size = new System.Drawing.Size(202, 33);
		comboBox4.Size = size;
		this.cboCustomerGroup.TabIndex = 6;
		this.cboCustomerGroup.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblCustomerGrp;
		location = new System.Drawing.Point(8, 97);
		label17.Location = location;
		this.lblCustomerGrp.Name = "lblCustomerGrp";
		System.Windows.Forms.Label label18 = this.lblCustomerGrp;
		size = new System.Drawing.Size(37, 15);
		label18.Size = size;
		this.lblCustomerGrp.TabIndex = 5;
		this.lblCustomerGrp.Text = "Group";
		this.lblShopCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.lblShopCode;
		location = new System.Drawing.Point(69, 16);
		textBox5.Location = location;
		this.lblShopCode.MaxLength = 15;
		this.lblShopCode.Name = "lblShopCode";
		this.lblShopCode.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.lblShopCode;
		size = new System.Drawing.Size(60, 33);
		textBox6.Size = size;
		this.lblShopCode.TabIndex = 111;
		this.lblShopCode.TabStop = false;
		this.lblShopCode.Tag = "IsRequired";
		this.txtCustomerNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtCustomerNo;
		location = new System.Drawing.Point(132, 16);
		textBox7.Location = location;
		this.txtCustomerNo.MaxLength = 15;
		this.txtCustomerNo.Name = "txtCustomerNo";
		this.txtCustomerNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCustomerNo;
		size = new System.Drawing.Size(138, 33);
		textBox8.Size = size;
		this.txtCustomerNo.TabIndex = 112;
		this.txtCustomerNo.TabStop = false;
		this.txtCustomerNo.Tag = "IsRequired";
		this.cboCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCustomerType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboCustomerType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCustomerType;
		location = new System.Drawing.Point(68, 54);
		comboBox5.Location = location;
		this.cboCustomerType.Name = "cboCustomerType";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCustomerType;
		size = new System.Drawing.Size(202, 33);
		comboBox6.Size = size;
		this.cboCustomerType.TabIndex = 4;
		this.cboCustomerType.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblCustomerType;
		location = new System.Drawing.Point(8, 57);
		label19.Location = location;
		this.lblCustomerType.Name = "lblCustomerType";
		System.Windows.Forms.Label label20 = this.lblCustomerType;
		size = new System.Drawing.Size(54, 15);
		label20.Size = size;
		this.lblCustomerType.TabIndex = 3;
		this.lblCustomerType.Text = "Type";
		System.Windows.Forms.Label label21 = this.lblCustomer;
		location = new System.Drawing.Point(8, 19);
		label21.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label22 = this.lblCustomer;
		size = new System.Drawing.Size(44, 15);
		label22.Size = size;
		this.lblCustomer.TabIndex = 0;
		this.lblCustomer.Text = "No.";
		this.dtpDOB.Checked = false;
		this.dtpDOB.CustomFormat = "dd/MM/yyyy";
		this.dtpDOB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpDOB;
		location = new System.Drawing.Point(85, 12);
		dateTimePicker9.Location = location;
		this.dtpDOB.Name = "dtpDOB";
		this.dtpDOB.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpDOB;
		size = new System.Drawing.Size(186, 30);
		dateTimePicker10.Size = size;
		this.dtpDOB.TabIndex = 20;
		System.Windows.Forms.Label label23 = this.lblDOB;
		location = new System.Drawing.Point(6, 14);
		label23.Location = location;
		this.lblDOB.Name = "lblDOB";
		System.Windows.Forms.Label label24 = this.lblDOB;
		size = new System.Drawing.Size(63, 17);
		label24.Size = size;
		this.lblDOB.TabIndex = 0;
		this.lblDOB.Text = "DOB";
		this.grpCustomerContact1.Controls.Add(this.Label3);
		this.grpCustomerContact1.Controls.Add(this.txtRegNo);
		this.grpCustomerContact1.Controls.Add(this.txtHiddenBlockAddress);
		this.grpCustomerContact1.Controls.Add(this.txtHiddenPinCode);
		this.grpCustomerContact1.Controls.Add(this.LblEmail);
		this.grpCustomerContact1.Controls.Add(this.txtEmail);
		this.grpCustomerContact1.Controls.Add(this.cboArea);
		this.grpCustomerContact1.Controls.Add(this.lblAddress);
		this.grpCustomerContact1.Controls.Add(this.txtAddress);
		this.grpCustomerContact1.Controls.Add(this.lblArea);
		this.grpCustomerContact1.Controls.Add(this.cboCity);
		this.grpCustomerContact1.Controls.Add(this.lblCity);
		this.grpCustomerContact1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpCustomerContact1;
		location = new System.Drawing.Point(3, 253);
		groupBox3.Location = location;
		this.grpCustomerContact1.Name = "grpCustomerContact1";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCustomerContact1;
		size = new System.Drawing.Size(783, 133);
		groupBox4.Size = size;
		this.grpCustomerContact1.TabIndex = 1;
		this.grpCustomerContact1.TabStop = false;
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(6, 99);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(62, 15);
		label26.Size = size;
		this.Label3.TabIndex = 8;
		this.Label3.Text = "GST Reg #";
		this.txtRegNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtRegNo;
		location = new System.Drawing.Point(68, 93);
		textBox9.Location = location;
		this.txtRegNo.MaxLength = 100;
		this.txtRegNo.Name = "txtRegNo";
		System.Windows.Forms.TextBox textBox10 = this.txtRegNo;
		size = new System.Drawing.Size(202, 30);
		textBox10.Size = size;
		this.txtRegNo.TabIndex = 9;
		this.txtRegNo.Tag = "";
		this.txtHiddenBlockAddress.Enabled = false;
		this.txtHiddenBlockAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtHiddenBlockAddress;
		location = new System.Drawing.Point(327, 91);
		textBox11.Location = location;
		this.txtHiddenBlockAddress.MaxLength = 15;
		this.txtHiddenBlockAddress.Name = "txtHiddenBlockAddress";
		System.Windows.Forms.TextBox textBox12 = this.txtHiddenBlockAddress;
		size = new System.Drawing.Size(10, 30);
		textBox12.Size = size;
		this.txtHiddenBlockAddress.TabIndex = 10;
		this.txtHiddenBlockAddress.Tag = "";
		this.txtHiddenBlockAddress.Visible = false;
		this.txtHiddenPinCode.Enabled = false;
		this.txtHiddenPinCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtHiddenPinCode;
		location = new System.Drawing.Point(314, 91);
		textBox13.Location = location;
		this.txtHiddenPinCode.MaxLength = 15;
		this.txtHiddenPinCode.Name = "txtHiddenPinCode";
		System.Windows.Forms.TextBox textBox14 = this.txtHiddenPinCode;
		size = new System.Drawing.Size(10, 30);
		textBox14.Size = size;
		this.txtHiddenPinCode.TabIndex = 4;
		this.txtHiddenPinCode.Tag = "";
		this.txtHiddenPinCode.Visible = false;
		System.Windows.Forms.Label lblEmail = this.LblEmail;
		location = new System.Drawing.Point(280, 15);
		lblEmail.Location = location;
		this.LblEmail.Name = "LblEmail";
		System.Windows.Forms.Label lblEmail2 = this.LblEmail;
		size = new System.Drawing.Size(49, 21);
		lblEmail2.Size = size;
		this.LblEmail.TabIndex = 2;
		this.LblEmail.Text = "Email";
		this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtEmail;
		location = new System.Drawing.Point(349, 15);
		textBox15.Location = location;
		this.txtEmail.MaxLength = 100;
		this.txtEmail.Multiline = true;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox16 = this.txtEmail;
		size = new System.Drawing.Size(421, 35);
		textBox16.Size = size;
		this.txtEmail.TabIndex = 3;
		this.txtEmail.Tag = "";
		this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboArea.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboArea.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboArea;
		location = new System.Drawing.Point(69, 54);
		comboBox7.Location = location;
		this.cboArea.Name = "cboArea";
		System.Windows.Forms.ComboBox comboBox8 = this.cboArea;
		size = new System.Drawing.Size(201, 33);
		comboBox8.Size = size;
		this.cboArea.TabIndex = 5;
		this.cboArea.Tag = "IsRequired";
		System.Windows.Forms.Label label27 = this.lblAddress;
		location = new System.Drawing.Point(280, 58);
		label27.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label28 = this.lblAddress;
		size = new System.Drawing.Size(49, 13);
		label28.Size = size;
		this.lblAddress.TabIndex = 6;
		this.lblAddress.Text = "Address";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAddress;
		location = new System.Drawing.Point(349, 56);
		textBox17.Location = location;
		this.txtAddress.MaxLength = 250;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox18 = this.txtAddress;
		size = new System.Drawing.Size(421, 65);
		textBox18.Size = size;
		this.txtAddress.TabIndex = 7;
		this.txtAddress.Tag = "";
		System.Windows.Forms.Label label29 = this.lblArea;
		location = new System.Drawing.Point(9, 54);
		label29.Location = location;
		this.lblArea.Name = "lblArea";
		System.Windows.Forms.Label label30 = this.lblArea;
		size = new System.Drawing.Size(42, 15);
		label30.Size = size;
		this.lblArea.TabIndex = 4;
		this.lblArea.Text = "Area";
		this.cboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cboCity;
		location = new System.Drawing.Point(69, 15);
		comboBox9.Location = location;
		this.cboCity.Name = "cboCity";
		System.Windows.Forms.ComboBox comboBox10 = this.cboCity;
		size = new System.Drawing.Size(201, 33);
		comboBox10.Size = size;
		this.cboCity.TabIndex = 9;
		this.cboCity.Tag = "IsRequired";
		System.Windows.Forms.Label label31 = this.lblCity;
		location = new System.Drawing.Point(9, 14);
		label31.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label32 = this.lblCity;
		size = new System.Drawing.Size(48, 15);
		label32.Size = size;
		this.lblCity.TabIndex = 0;
		this.lblCity.Text = "City";
		this.grpCustomerContact2.Controls.Add(this.cboMobileNetwork);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.lblMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.txtMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneRes);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneRes);
		this.grpCustomerContact2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpCustomerContact2;
		location = new System.Drawing.Point(3, 388);
		groupBox5.Location = location;
		this.grpCustomerContact2.Name = "grpCustomerContact2";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCustomerContact2;
		size = new System.Drawing.Size(783, 53);
		groupBox6.Size = size;
		this.grpCustomerContact2.TabIndex = 2;
		this.grpCustomerContact2.TabStop = false;
		this.cboMobileNetwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboMobileNetwork.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboMobileNetwork.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cboMobileNetwork;
		location = new System.Drawing.Point(584, 11);
		comboBox11.Location = location;
		this.cboMobileNetwork.Name = "cboMobileNetwork";
		System.Windows.Forms.ComboBox comboBox12 = this.cboMobileNetwork;
		size = new System.Drawing.Size(186, 33);
		comboBox12.Size = size;
		this.cboMobileNetwork.TabIndex = 6;
		this.cboMobileNetwork.Tag = "";
		System.Windows.Forms.Label label33 = this.lblPhoneOffice;
		location = new System.Drawing.Point(224, 16);
		label33.Location = location;
		this.lblPhoneOffice.Name = "lblPhoneOffice";
		System.Windows.Forms.Label label34 = this.lblPhoneOffice;
		size = new System.Drawing.Size(40, 16);
		label34.Size = size;
		this.lblPhoneOffice.TabIndex = 2;
		this.lblPhoneOffice.Text = "Office";
		this.txtPhoneOffice.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtPhoneOffice;
		location = new System.Drawing.Point(267, 13);
		textBox19.Location = location;
		this.txtPhoneOffice.MaxLength = 25;
		this.txtPhoneOffice.Name = "txtPhoneOffice";
		System.Windows.Forms.TextBox textBox20 = this.txtPhoneOffice;
		size = new System.Drawing.Size(127, 30);
		textBox20.Size = size;
		this.txtPhoneOffice.TabIndex = 3;
		this.txtPhoneOffice.Tag = "";
		System.Windows.Forms.Label label35 = this.lblMobilePhone;
		location = new System.Drawing.Point(406, 15);
		label35.Location = location;
		this.lblMobilePhone.Name = "lblMobilePhone";
		System.Windows.Forms.Label label36 = this.lblMobilePhone;
		size = new System.Drawing.Size(45, 15);
		label36.Size = size;
		this.lblMobilePhone.TabIndex = 4;
		this.lblMobilePhone.Text = "Mobile";
		this.txtMobilePhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtMobilePhone;
		location = new System.Drawing.Point(453, 12);
		textBox21.Location = location;
		this.txtMobilePhone.MaxLength = 25;
		this.txtMobilePhone.Name = "txtMobilePhone";
		System.Windows.Forms.TextBox textBox22 = this.txtMobilePhone;
		size = new System.Drawing.Size(125, 30);
		textBox22.Size = size;
		this.txtMobilePhone.TabIndex = 5;
		this.txtMobilePhone.Tag = "";
		System.Windows.Forms.Label label37 = this.lblPhoneRes;
		location = new System.Drawing.Point(7, 16);
		label37.Location = location;
		this.lblPhoneRes.Name = "lblPhoneRes";
		System.Windows.Forms.Label label38 = this.lblPhoneRes;
		size = new System.Drawing.Size(58, 15);
		label38.Size = size;
		this.lblPhoneRes.TabIndex = 0;
		this.lblPhoneRes.Text = "Residence";
		this.txtPhoneRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtPhoneRes;
		location = new System.Drawing.Point(69, 13);
		textBox23.Location = location;
		this.txtPhoneRes.MaxLength = 25;
		this.txtPhoneRes.Name = "txtPhoneRes";
		System.Windows.Forms.TextBox textBox24 = this.txtPhoneRes;
		size = new System.Drawing.Size(146, 30);
		textBox24.Size = size;
		this.txtPhoneRes.TabIndex = 16;
		this.txtPhoneRes.Tag = "";
		this.grpCustomerContact3.Controls.Add(this.Label5);
		this.grpCustomerContact3.Controls.Add(this.ChkMailingStatus);
		this.grpCustomerContact3.Controls.Add(this.MskCustomerNIC);
		this.grpCustomerContact3.Controls.Add(this.cboGender);
		this.grpCustomerContact3.Controls.Add(this.lblGender);
		this.grpCustomerContact3.Controls.Add(this.lblCustomerNIC);
		this.grpCustomerContact3.Controls.Add(this.lblDOB);
		this.grpCustomerContact3.Controls.Add(this.dtpDOB);
		this.grpCustomerContact3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpCustomerContact3;
		location = new System.Drawing.Point(2, 443);
		groupBox7.Location = location;
		this.grpCustomerContact3.Name = "grpCustomerContact3";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCustomerContact3;
		size = new System.Drawing.Size(299, 165);
		groupBox8.Size = size;
		this.grpCustomerContact3.TabIndex = 3;
		this.grpCustomerContact3.TabStop = false;
		System.Windows.Forms.Label label39 = this.Label5;
		location = new System.Drawing.Point(130, 135);
		label39.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label40 = this.Label5;
		size = new System.Drawing.Size(106, 12);
		label40.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "Mailing Status";
		this.ChkMailingStatus.Appearance = System.Windows.Forms.Appearance.Button;
		System.Windows.Forms.CheckBox chkMailingStatus = this.ChkMailingStatus;
		location = new System.Drawing.Point(84, 124);
		chkMailingStatus.Location = location;
		this.ChkMailingStatus.Name = "ChkMailingStatus";
		System.Windows.Forms.CheckBox chkMailingStatus2 = this.ChkMailingStatus;
		size = new System.Drawing.Size(40, 35);
		chkMailingStatus2.Size = size;
		this.ChkMailingStatus.TabIndex = 6;
		this.ChkMailingStatus.UseVisualStyleBackColor = true;
		this.MskCustomerNIC.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox mskCustomerNIC = this.MskCustomerNIC;
		location = new System.Drawing.Point(84, 48);
		mskCustomerNIC.Location = location;
		this.MskCustomerNIC.Name = "MskCustomerNIC";
		System.Windows.Forms.MaskedTextBox mskCustomerNIC2 = this.MskCustomerNIC;
		size = new System.Drawing.Size(187, 30);
		mskCustomerNIC2.Size = size;
		this.MskCustomerNIC.TabIndex = 3;
		this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cboGender.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cboGender;
		location = new System.Drawing.Point(84, 85);
		comboBox13.Location = location;
		this.cboGender.Name = "cboGender";
		System.Windows.Forms.ComboBox comboBox14 = this.cboGender;
		size = new System.Drawing.Size(187, 33);
		comboBox14.Size = size;
		this.cboGender.TabIndex = 5;
		this.cboGender.Tag = "";
		System.Windows.Forms.Label label41 = this.lblGender;
		location = new System.Drawing.Point(6, 88);
		label41.Location = location;
		this.lblGender.Name = "lblGender";
		System.Windows.Forms.Label label42 = this.lblGender;
		size = new System.Drawing.Size(63, 15);
		label42.Size = size;
		this.lblGender.TabIndex = 4;
		this.lblGender.Text = "Gender";
		System.Windows.Forms.Label label43 = this.lblCustomerNIC;
		location = new System.Drawing.Point(6, 51);
		label43.Location = location;
		this.lblCustomerNIC.Name = "lblCustomerNIC";
		System.Windows.Forms.Label label44 = this.lblCustomerNIC;
		size = new System.Drawing.Size(84, 15);
		label44.Size = size;
		this.lblCustomerNIC.TabIndex = 2;
		this.lblCustomerNIC.Text = "Customer N.I.C";
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(3, 613);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(783, 51);
		panel5.Size = size;
		this.Panel1.TabIndex = 4;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(721, 1);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnUpdate.TabIndex = 3;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(559, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 30;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(667, 1);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 29;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnNew;
		location = new System.Drawing.Point(613, 1);
		button7.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button8 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnNew.TabIndex = 28;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.grpCreditLimit.Controls.Add(this.Label6);
		this.grpCreditLimit.Controls.Add(this.grpOpeningBalance);
		this.grpCreditLimit.Controls.Add(this.lblCreditLimit);
		this.grpCreditLimit.Controls.Add(this.txtCreditLimit);
		this.grpCreditLimit.Controls.Add(this.chkAllowCredit);
		this.grpCreditLimit.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.grpCreditLimit;
		location = new System.Drawing.Point(307, 443);
		groupBox9.Location = location;
		this.grpCreditLimit.Name = "grpCreditLimit";
		System.Windows.Forms.GroupBox groupBox10 = this.grpCreditLimit;
		size = new System.Drawing.Size(479, 165);
		groupBox10.Size = size;
		this.grpCreditLimit.TabIndex = 5;
		this.grpCreditLimit.TabStop = false;
		this.grpCreditLimit.Text = "Credit Info";
		System.Windows.Forms.Label label45 = this.Label6;
		location = new System.Drawing.Point(24, 25);
		label45.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label46 = this.Label6;
		size = new System.Drawing.Size(88, 12);
		label46.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Allow Credit";
		this.grpOpeningBalance.Controls.Add(this.lblOpeningDate);
		this.grpOpeningBalance.Controls.Add(this.dtpOpening);
		this.grpOpeningBalance.Controls.Add(this.lblCustOpeningBalance);
		this.grpOpeningBalance.Controls.Add(this.txtCustOpeningBalance);
		this.grpOpeningBalance.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.grpOpeningBalance;
		location = new System.Drawing.Point(8, 52);
		groupBox11.Location = location;
		this.grpOpeningBalance.Name = "grpOpeningBalance";
		System.Windows.Forms.GroupBox groupBox12 = this.grpOpeningBalance;
		size = new System.Drawing.Size(458, 100);
		groupBox12.Size = size;
		this.grpOpeningBalance.TabIndex = 250;
		this.grpOpeningBalance.TabStop = false;
		this.grpOpeningBalance.Text = "Opening Balance";
		System.Windows.Forms.Label label47 = this.lblOpeningDate;
		location = new System.Drawing.Point(15, 61);
		label47.Location = location;
		this.lblOpeningDate.Name = "lblOpeningDate";
		System.Windows.Forms.Label label48 = this.lblOpeningDate;
		size = new System.Drawing.Size(75, 17);
		label48.Size = size;
		this.lblOpeningDate.TabIndex = 2;
		this.lblOpeningDate.Text = "Opening Date";
		this.dtpOpening.CustomFormat = "dd/MM/yyyy";
		this.dtpOpening.Enabled = false;
		this.dtpOpening.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpOpening.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpOpening;
		location = new System.Drawing.Point(169, 55);
		dateTimePicker11.Location = location;
		this.dtpOpening.Name = "dtpOpening";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpOpening;
		size = new System.Drawing.Size(278, 30);
		dateTimePicker12.Size = size;
		this.dtpOpening.TabIndex = 3;
		this.dtpOpening.Tag = "IsRequired";
		System.Windows.Forms.Label label49 = this.lblCustOpeningBalance;
		location = new System.Drawing.Point(15, 30);
		label49.Location = location;
		this.lblCustOpeningBalance.Name = "lblCustOpeningBalance";
		System.Windows.Forms.Label label50 = this.lblCustOpeningBalance;
		size = new System.Drawing.Size(93, 15);
		label50.Size = size;
		this.lblCustOpeningBalance.TabIndex = 0;
		this.lblCustOpeningBalance.Text = "Opening Balance";
		this.txtCustOpeningBalance.Enabled = false;
		this.txtCustOpeningBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtCustOpeningBalance;
		location = new System.Drawing.Point(169, 15);
		textBox25.Location = location;
		this.txtCustOpeningBalance.MaxLength = 15;
		this.txtCustOpeningBalance.Name = "txtCustOpeningBalance";
		System.Windows.Forms.TextBox textBox26 = this.txtCustOpeningBalance;
		size = new System.Drawing.Size(278, 30);
		textBox26.Size = size;
		this.txtCustOpeningBalance.TabIndex = 26;
		this.txtCustOpeningBalance.Tag = "IsRequired";
		System.Windows.Forms.Label label51 = this.lblCreditLimit;
		location = new System.Drawing.Point(208, 19);
		label51.Location = location;
		this.lblCreditLimit.Name = "lblCreditLimit";
		System.Windows.Forms.Label label52 = this.lblCreditLimit;
		size = new System.Drawing.Size(59, 15);
		label52.Size = size;
		this.lblCreditLimit.TabIndex = 1;
		this.lblCreditLimit.Text = "Credit Limit";
		this.txtCreditLimit.Enabled = false;
		this.txtCreditLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox27 = this.txtCreditLimit;
		location = new System.Drawing.Point(268, 16);
		textBox27.Location = location;
		this.txtCreditLimit.MaxLength = 15;
		this.txtCreditLimit.Name = "txtCreditLimit";
		System.Windows.Forms.TextBox textBox28 = this.txtCreditLimit;
		size = new System.Drawing.Size(198, 30);
		textBox28.Size = size;
		this.txtCreditLimit.TabIndex = 2;
		this.txtCreditLimit.Tag = "";
		this.chkAllowCredit.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkAllowCredit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkAllowCredit;
		location = new System.Drawing.Point(118, 14);
		checkBox.Location = location;
		this.chkAllowCredit.Name = "chkAllowCredit";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllowCredit;
		size = new System.Drawing.Size(40, 35);
		checkBox2.Size = size;
		this.chkAllowCredit.TabIndex = 24;
		this.chkAllowCredit.UseVisualStyleBackColor = true;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnExitHelp;
		location = new System.Drawing.Point(746, 2);
		button9.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button10 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button10.Size = size;
		this.btnExitHelp.TabIndex = 17;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnOSK;
		location = new System.Drawing.Point(630, 2);
		button11.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button12 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button12.Size = size;
		this.btnOSK.TabIndex = 16;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.AcceptButton = this.btnSave;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(790, 668);
		this.ClientSize = size;
		this.Controls.Add(this.btnExitHelp);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.grpCreditLimit);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.grpCustomerBasicInfo);
		this.Controls.Add(this.grpCustomerContact1);
		this.Controls.Add(this.grpCustomerContact2);
		this.Controls.Add(this.grpCustomerContact3);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHelpAddNewCustomer";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add New Customer";
		this.grpCustomerBasicInfo.ResumeLayout(false);
		this.grpCustomerBasicInfo.PerformLayout();
		this.FlowLayoutPanel2.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.PnlAlternateCard.ResumeLayout(false);
		this.PnlAlternateCard.PerformLayout();
		this.grpCustomerContact1.ResumeLayout(false);
		this.grpCustomerContact1.PerformLayout();
		this.grpCustomerContact2.ResumeLayout(false);
		this.grpCustomerContact2.PerformLayout();
		this.grpCustomerContact3.ResumeLayout(false);
		this.grpCustomerContact3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.grpCreditLimit.ResumeLayout(false);
		this.grpCreditLimit.PerformLayout();
		this.grpOpeningBalance.ResumeLayout(false);
		this.grpOpeningBalance.PerformLayout();
		this.ResumeLayout(false);
	}

	[DllImport("Uxtheme.dll", SetLastError = true)]
	public static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	[DllImport("User32.dll", EntryPoint = "SendMessageW", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, IntPtr lParam);

	[DllImport("User32.dll")]
	private static extern int GetWindowLong(IntPtr handleToWindow, int offsetToValueToGet);

	[DllImport("User32.dll")]
	private static extern IntPtr GetParent(IntPtr h);

	[DllImport("User32.dll")]
	private static extern int SendMessage(IntPtr h, int msg, int param, ref Rectangle data);

	[DllImport("User32.dll")]
	private static extern int SetWindowLong(IntPtr h, int index, int value);

	[DllImport("User32.dll")]
	private static extern int MoveWindow(IntPtr h, int x, int y, int width, int height, bool repaint);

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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnCancel.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
			}
			if (mobjControlList["grpAllowCredit"] == null)
			{
				grpCreditLimit.Enabled = false;
			}
			else
			{
				grpCreditLimit.Enabled = true;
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
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboCustomerType.ValueMember = "Customer Type ID";
			cboCustomerType.DisplayMember = "Customer Type Name";
			cboCustomerType.DataSource = filterDataFromDataTable;
			if (cboCustomerType.Items.Count > 1)
			{
				CustomerDAL customerDAL = new CustomerDAL();
				int defaultTypeID = customerDAL.GetDefaultTypeID();
				cboCustomerType.SelectedValue = defaultTypeID;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0))
			{
				cboCustomerType.Enabled = true;
			}
			else
			{
				cboCustomerType.Enabled = false;
			}
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()], "");
			cboCity.ValueMember = "City ID";
			cboCity.DisplayMember = "City Name";
			cboCity.DataSource = filterDataFromDataTable2;
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString()], "");
			cboGender.ValueMember = "Gender ID";
			cboGender.DisplayMember = "Gender Title";
			cboGender.DataSource = filterDataFromDataTable3;
			DataView filterDataFromDataTable4 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			cboCustomerGroup.ValueMember = "Member Ship Group ID";
			cboCustomerGroup.DisplayMember = "Member Ship Group Name";
			cboCustomerGroup.DataSource = filterDataFromDataTable4;
			DataTable customerTitles = new CustomerDAL().GetCustomerTitles();
			DataRow dataRow = customerTitles.NewRow();
			dataRow["CustomerTitle"] = ModUtlVariables.gstrComboZeroIndexString;
			customerTitles.Rows.InsertAt(dataRow, 0);
			cmbCustTitle.DisplayMember = "CustomerTitle";
			cmbCustTitle.DataSource = customerTitles;
			DataTable allNetworks = new CustomerDAL().GetAllNetworks();
			DataRow dataRow2 = allNetworks.NewRow();
			dataRow2["CboID"] = 0;
			dataRow2["ENGL_US"] = "---Network---";
			allNetworks.Rows.InsertAt(dataRow2, 0);
			cboMobileNetwork.DisplayMember = "ENGL_US";
			cboMobileNetwork.ValueMember = "CboID";
			cboMobileNetwork.DataSource = allNetworks;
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
			mobjModel = new Customer();
			Customer customer = mobjModel;
			customer.MemberID = intPKID;
			customer.MemberNo = Conversions.ToInteger(txtCustomerNo.Text);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "New", TextCompare: false) == 0)
			{
				customer.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customer.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
				customer.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				customer.Shop.ShopID = SelectedShopId;
				customer.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
				customer.EditedDate = CBOCollectionDAL.GetServerDateTime();
			}
			customer.FeeExemption = 0;
			customer.MemberTypeID = Conversions.ToInteger(cboCustomerType.SelectedValue);
			customer.StartDate = dtpStartDate.Value;
			customer.ExpiryDate = dtpExpiryDate.Value;
			customer.MemberName = txtCustomerName.Text;
			customer.InvoiceNo = txtNTN.Text;
			customer.SpouseOccupation = null;
			customer.HouseAddress = txtAddress.Text.Trim().Replace("'", "''");
			customer.CityArea.CityAreaID = Conversions.ToInteger(cboArea.SelectedValue);
			customer.CityArea.CityID = Conversions.ToInteger(cboCity.SelectedValue);
			customer.country = "Pakistan";
			customer.PhoneRes = txtPhoneRes.Text.Trim().Replace("'", "''");
			customer.PhoneOff = txtPhoneOffice.Text.Trim().Replace("'", "''");
			customer.PhoneMobile = txtMobilePhone.Text.Trim().Replace("'", "''");
			if (cmbCustTitle.Text.ToUpper().Equals("---SELECT---") | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbCustTitle.Text, "", TextCompare: false) == 0))
			{
				customer.CustomerTitle = string.Empty;
			}
			else
			{
				customer.CustomerTitle = cmbCustTitle.Text.Trim().Replace("'", "''");
			}
			customer.CardDuplicateNO = GetMembershipCardDuplicateNo();
			customer.GroupID = Conversions.ToInteger(cboCustomerGroup.SelectedValue);
			customer.MemberDOB = Conversions.ToDate(Interaction.IIf(!dtpDOB.Checked, DateTime.MinValue, dtpDOB.Value));
			customer.MemberAnni = Conversions.ToDate(Interaction.IIf(!dtpAnniversary.Checked, DateTime.MinValue, dtpAnniversary.Value));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0)
			{
				customer.NICNo = string.Empty;
			}
			else
			{
				customer.NICNo = MskCustomerNIC.Text.Replace("'", "''");
			}
			bool flag = new CustomerTypeDAL().IsAutoActivateType(cboCustomerType.Text);
			if (_AlternateRedCardCustomerCode.ToString().Trim().ToUpper()
				.EndsWith(strRedcardPostfix))
			{
				customer.status = "Activate";
				customer.CardApproval = true;
				customer.CardPinCode = txtHiddenPinCode.Text;
			}
			else if (flag)
			{
				customer.status = "Activate";
				customer.CardApproval = true;
			}
			else
			{
				customer.status = "Applied";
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
			customer.CreditCardID = 0;
			customer.MemberSecurityCode = funNewMemberSecurityCode();
			customer.CustAddress = txtAddress.Text.Trim().Replace("'", "''");
			customer.MemberRedemptionShopID = 0;
			customer.Comments = string.Empty;
			new CustomerDAL().GetMemberFeeInfoForCustHelp(mobjModel);
			customer.MemberDiscount = 0.0;
			customer.TotalPayable = customer.MmebershipFee;
			customer.PaymentMode = 1;
			customer.DuplicateCard = false;
			customer.ReNewCard = false;
			customer.GlAccNumber = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) == 0)
			{
				customer.CreditLimit = 0;
			}
			else
			{
				customer.CreditLimit = checked((int)Math.Round(Convert.ToDouble(txtCreditLimit.Text)));
			}
			customer.AllowCredit = chkAllowCredit.Checked;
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
			if (ChkMailingStatus.Checked)
			{
				customer.MailingStatus = 1;
			}
			else
			{
				customer.MailingStatus = 0;
			}
			customer.Email = txtEmail.Text.ToString().Trim().Replace("'", "''");
			customer.GSTRegNo = txtRegNo.Text.ToString().Trim().Replace("'", "''");
			customer.AlternateCardNo = Conversions.ToString(Interaction.IIf(TxtAlternateCode.Text.ToString().Trim().ToUpper()
				.EndsWith(strRedcardPostfix), global::Utility.Utility.SymmetricEncryption.Encrypt(TxtAlternateCode.Text.ToString().Trim().ToUpper()
				.Replace(strRedcardPostfix, ""), "f") + strRedcardPostfix, TxtAlternateCode.Text.ToString().Trim()));
			customer.MobileNetwork = Conversions.ToInteger(cboMobileNetwork.SelectedValue);
			customer.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customer.ActivityLog.ScreenTitle = "Fast Customer Definition";
			customer.ActivityLog.LogGroup = "Definition";
			customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customer.ActivityLog.Source = "Quick Customer Def.";
			customer = null;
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
		bool flag = false;
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtCustomerNo.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtCustomerName.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				}
				if (cboCustomerType.SelectedIndex < 1)
				{
					cboCustomerType.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgComboSelectionRequired"));
				}
				if (cboCustomerGroup.SelectedIndex < 1)
				{
					cboCustomerGroup.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerGroupValidation"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpStartDate.Text, string.Empty, TextCompare: false) == 0)
				{
					dtpStartDate.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtpEndDate.Text, string.Empty, TextCompare: false) == 0)
				{
					dtpEndDate.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				}
				if ((DateTime.Compare(dtpEndDate.Value, dtpStartDate.Value) <= 0 && dtpEndDate.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
					dtpStartDate.Focus();
					return false;
				}
				if (DateTime.Compare(CBOCollectionDAL.GetServerDateTime(), dtpDOB.Value) <= 0)
				{
					dtpStartDate.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgDOBCntGrtThnCDt"));
				}
				if (DateTime.Compare(CBOCollectionDAL.GetServerDateTime(), dtpAnniversary.Value) <= 0)
				{
					dtpAnniversary.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgAnniversaryValidation"));
				}
				if (DateTime.Compare(dtpExpiryDate.Value.Date, dtpStartDate.Value.Date) < 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("'Expiry Date' should not be less than 'Start Date'. Kindly also correct 'Customer Card Expiry' at 'System Configuration > Customer Club tab'");
					dtpStartDate.Focus();
					return false;
				}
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
							ModUtlGlobalFunctions.ShowErrorMessage("CNIC number is not in a proper format.");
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
				if (EnforceCustomerMobileNo && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter mobile number");
					txtMobilePhone.Focus();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmail.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtEmail.Focus();
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgEmailRequired"));
					}
					if (cboCity.SelectedIndex < 1)
					{
						cboCity.Focus();
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgComboSelectionRequired"));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAddress.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtAddress.Focus();
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgAddressRequired"));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtMobilePhone.Focus();
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgMobileRequired"));
					}
					if (cboGender.SelectedIndex < 1)
					{
						cboGender.Focus();
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgGenderRequired"));
					}
				}
				if (ApplyVAlidations)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNTN.Text, string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please enter NTN No.");
						txtNTN.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAddress.Text, string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please enter customer's address");
						txtAddress.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterCustomerCNIC"));
						MskCustomerNIC.Focus();
						return false;
					}
				}
				if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & _AlternateRedCardCustomerCode.ToString().ToUpper().EndsWith(strRedcardPostfix)) && !IsReadCardCustomerExistOnline()) ? true : false)
				{
					CheckInternetConnectivity();
				}
				if (Conversion.Val(txtCreditLimit.Text) > 2147483646.0)
				{
					throw new Exception("Maximum credit limit has been exceeded.");
				}
				FillModel();
			}
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				new CustomerDAL().IsValidateForSave(mobjModel);
				break;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowDuplicateCustomers").ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterCustomerCNIC"));
				MskCustomerNIC.Focus();
				return false;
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

	public object setControls()
	{
		try
		{
			Text = "Modify Customer’s Information";
			if (ApplyVAlidations)
			{
				txtNTN.BackColor = Color.FromArgb(255, 255, 192);
			}
			btnUpdate.Visible = true;
			string text = "";
			string subClause = "";
			string condition = "";
			text = "where tblMemberInfo.member_id = " + Conversions.ToString(SelectedCustomerId) + " and tblMemberInfo.shop_id = " + Conversions.ToString(SelectedShopId);
			DataTable all = new CustomerDAL().GetAll(text, subClause, condition);
			if (all.Rows.Count > 0)
			{
				txtCustomerNo.Text = new string('0', checked(6 - all.Rows[0]["Member No"].ToString().Length)) + all.Rows[0]["Member No"].ToString();
				txtCustomerName.Text = all.Rows[0]["Member Name"].ToString();
				cboCustomerType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["Member Type ID"].ToString(), "", TextCompare: false) == 0, 0, all.Rows[0]["Member Type ID"].ToString()));
				cboCustomerGroup.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["Group Id"].ToString(), "", TextCompare: false) == 0, 0, all.Rows[0]["Group Id"].ToString()));
				cmbCustTitle.Text = all.Rows[0]["Customer Title"].ToString();
				txtNTN.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["Invoice No"].ToString(), "", TextCompare: false) == 0, "N/A", all.Rows[0]["Invoice No"].ToString()));
				cboCity.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["City ID"].ToString(), "", TextCompare: false) == 0, 0, all.Rows[0]["City ID"].ToString()));
				cboArea.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["City Area ID"].ToString(), "", TextCompare: false) == 0, 0, all.Rows[0]["City Area ID"].ToString()));
				txtRegNo.Text = all.Rows[0]["GST Reg No"].ToString();
				txtPhoneRes.Text = all.Rows[0]["Phone Res"].ToString();
				if (!Information.IsDate(all.Rows[0]["Member Dob"].ToString()))
				{
					dtpDOB.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpDOB.Checked = false;
				}
				else
				{
					dtpDOB.Value = Conversions.ToDate(all.Rows[0]["Member Dob"].ToString());
					dtpDOB.Checked = true;
				}
				MskCustomerNIC.Text = all.Rows[0]["NIC No"].ToString();
				customerCNIC = all.Rows[0]["NIC No"].ToString();
				cboGender.Text = all.Rows[0]["Gender"].ToString();
				ChkMailingStatus.Checked = true;
				txtPhoneOffice.Text = all.Rows[0]["Phone Off"].ToString();
				txtMobilePhone.Text = all.Rows[0]["Phone Mobile"].ToString();
				cboMobileNetwork.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["Mobile Net"].ToString(), "", TextCompare: false) == 0, 0, all.Rows[0]["Mobile Net"].ToString()));
				chkAllowCredit.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(all.Rows[0]["Allow Credit"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				txtCreditLimit.Text = all.Rows[0]["Credit Limit"].ToString();
				txtCustOpeningBalance.Text = Conversions.ToString(CustomerDAL.GetOpeningBalance(SelectedCustomerId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				dtpOpening.Value = CustomerDAL.GetOpeningDate(SelectedCustomerId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				txtAddress.Text = all.Rows[0]["Cust Address"].ToString();
				txtEmail.Text = all.Rows[0]["Country Email"].ToString();
				TxtAlternateCode.Text = all.Rows[0]["Alternate Card No"].ToString();
				dtpStartDate.Value = Conversions.ToDate(all.Rows[0]["Start date"].ToString());
				dtpExpiryDate.Value = Conversions.ToDate(all.Rows[0]["Expiry Date"].ToString());
				if (!Information.IsDate(all.Rows[0]["Member Anni"].ToString()))
				{
					dtpAnniversary.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpAnniversary.Checked = false;
				}
				else
				{
					dtpAnniversary.Value = Conversions.ToDate(all.Rows[0]["Member Anni"].ToString());
					dtpAnniversary.Checked = true;
				}
				if (!Information.IsDate(all.Rows[0]["End Date"].ToString()))
				{
					dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpEndDate.Checked = false;
				}
				else
				{
					dtpEndDate.Value = Conversions.ToDate(all.Rows[0]["End Date"].ToString());
					dtpEndDate.Checked = true;
				}
				txtCustomerName.Enabled = false;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0))
				{
					cboCustomerType.Enabled = true;
				}
				else
				{
					cboCustomerType.Enabled = false;
				}
				cboCustomerGroup.Enabled = false;
				cmbCustTitle.Enabled = false;
				cboCity.Enabled = true;
				cboArea.Enabled = true;
				txtRegNo.Enabled = false;
				txtPhoneRes.Enabled = true;
				dtpDOB.Enabled = true;
				cboGender.Enabled = false;
				ChkMailingStatus.Enabled = false;
				txtPhoneOffice.Enabled = true;
				if (EnforceCustomerMobileNo)
				{
					txtMobilePhone.BackColor = Color.FromArgb(255, 255, 192);
					txtMobilePhone.Enabled = true;
					cboMobileNetwork.Enabled = true;
				}
				else
				{
					txtMobilePhone.Enabled = true;
					cboMobileNetwork.Enabled = true;
				}
				chkAllowCredit.Enabled = false;
				txtCreditLimit.Enabled = false;
				txtCustOpeningBalance.Enabled = false;
				dtpOpening.Enabled = false;
				txtEmail.Enabled = true;
				TxtAlternateCode.Enabled = false;
				dtpStartDate.Enabled = false;
				dtpExpiryDate.Enabled = false;
				dtpAnniversary.Enabled = true;
				dtpEndDate.Enabled = false;
				btnSave.Enabled = false;
				btnNew.Enabled = false;
				txtAddress.Focus();
				if (ApplyVAlidations)
				{
					txtNTN.Enabled = true;
					txtAddress.Enabled = true;
					MskCustomerNIC.Enabled = true;
				}
				else
				{
					txtNTN.Enabled = false;
					txtAddress.Enabled = true;
					MskCustomerNIC.Enabled = true;
				}
			}
			if (!ApplyVAlidations & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text.ToString(), "", TextCompare: false) == 0))
			{
				txtMobilePhone.Focus();
			}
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnUpdate.Visible = false;
			_NewCustomerID = 0;
			mobjModel = new Customer();
			SecurityUser securityUser = new SecurityUser();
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
			CustomerDAL customerDAL = new CustomerDAL();
			intPKID = 0;
			txtCustomerNo.Text = string.Empty;
			if (cboCustomerType.Items.Count > 1)
			{
				int defaultTypeID = customerDAL.GetDefaultTypeID();
				cboCustomerType.SelectedValue = defaultTypeID;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Edit", TextCompare: false) == 0))
			{
				cboCustomerType.Enabled = true;
			}
			else
			{
				cboCustomerType.Enabled = false;
			}
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			txtCustomerName.Text = string.Empty;
			txtAddress.Text = string.Empty;
			cboArea.SelectedValue = 0;
			cboCity.SelectedValue = 0;
			txtPhoneRes.Text = string.Empty;
			txtPhoneOffice.Text = string.Empty;
			txtMobilePhone.Text = string.Empty;
			cboCustomerGroup.SelectedValue = 0;
			dtpDOB.Value = CBOCollectionDAL.GetServerDateTime();
			dtpAnniversary.Value = CBOCollectionDAL.GetServerDateTime();
			MskCustomerNIC.Text = string.Empty;
			cboGender.SelectedValue = 0;
			txtAddress.Text = string.Empty;
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEndDate.Checked = false;
			dtpAnniversary.Checked = false;
			dtpDOB.Checked = false;
			txtCustOpeningBalance.Text = string.Empty;
			chkAllowCredit.Checked = false;
			txtCreditLimit.Text = string.Empty;
			dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
			GetNextNo();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & _AlternateRedCardCustomerCode.ToString().ToUpper().EndsWith(strRedcardPostfix))
			{
				TxtAlternateCode.Text = _AlternateRedCardCustomerCode.ToString();
				txtCustomerName.Text = _AlternateRedCardCustomerCode.ToString();
				int defaultTypeID2 = customerDAL.GetDefaultTypeID(RedCard: true);
				cboCustomerType.SelectedValue = defaultTypeID2;
			}
			else
			{
				PnlAlternateCard.Visible = false;
			}
			if (ApplyVAlidations)
			{
				txtNTN.Text = "N/A";
			}
			else
			{
				txtNTN.Text = "";
			}
			txtCustomerName.Focus();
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
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				isUniqueMobileNo = new CustomerTypeDAL().isUniqueMobileNo(txtMobilePhone.Text);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UniqueCustomerMobile").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text, "", TextCompare: false) != 0))
				{
					if (isUniqueMobileNo)
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (dialogResult == DialogResult.Yes)
						{
							ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
							Application.DoEvents();
							if (new CustomerDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									CreateCustomerMaxis();
								}
								Application.DoEvents();
								Application.DoEvents();
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & _AlternateRedCardCustomerCode.ToString().ToUpper().EndsWith(strRedcardPostfix))
								{
									try
									{
										Application.DoEvents();
										Application.DoEvents();
										if (CheckInternetConnectivity())
										{
											Application.DoEvents();
											Application.DoEvents();
											if (!IsReadCardCustomerExistOnline())
											{
												Application.DoEvents();
												if (WriteOnline(mobjModel))
												{
													Application.DoEvents();
													if (new CustomerDAL().UpdateCustomerFromOnlineFetch(mobjModel))
													{
														Application.DoEvents();
													}
												}
												else
												{
													Application.DoEvents();
													DeleteCustomerFromLocalDB(mobjModel);
													Application.DoEvents();
													ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("MsgWhenOnlineWriteFailed"));
												}
											}
										}
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										DeleteCustomerFromLocalDB(mobjModel);
										ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
										ProjectData.ClearProjectError();
										goto end_IL_0002;
									}
								}
							}
							Application.DoEvents();
							_NewCustomerID = mobjModel.MemberID;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								objdall.SendSMS("SMS-CD-001;SMS-CD-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.MemberName.ToString() + "", 0, "", "", "Customer Definition", txtMobilePhone.Text);
							}
							DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
							CustomerDAL customerDAL = new CustomerDAL();
							DataTable dataTable2 = customerDAL.PopulateCustomerList(ModUtlVariables.gObjUserInfo, "tblmemberinfo.Member_ID =" + Conversions.ToString(mobjModel.MemberID) + " and tblmemberinfo.shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + "");
							if (dataTable2 != null && dataTable2.Rows.Count > 0)
							{
								dataTable.Merge(dataTable2, preserveChanges: false);
							}
							DataTable dataTable3 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
							DataTable dataTable4 = customerDAL.PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, "tblmemberinfo.Member_ID =" + Conversions.ToString(mobjModel.MemberID) + " and tblmemberinfo.shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + "");
							if (dataTable4 != null && dataTable4.Rows.Count > 0)
							{
								dataTable3.Merge(dataTable4, preserveChanges: false);
							}
							result = true;
							return result;
						}
						Application.DoEvents();
						ModUtlGlobalFunctions.EndProgressBar(this);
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
					if (dialogResult2 == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
						Application.DoEvents();
						if (new CustomerDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								CreateCustomerMaxis();
							}
							Application.DoEvents();
							Application.DoEvents();
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & _AlternateRedCardCustomerCode.ToString().ToUpper().EndsWith(strRedcardPostfix))
							{
								try
								{
									Application.DoEvents();
									Application.DoEvents();
									if (CheckInternetConnectivity())
									{
										Application.DoEvents();
										Application.DoEvents();
										if (!IsReadCardCustomerExistOnline())
										{
											Application.DoEvents();
											if (WriteOnline(mobjModel))
											{
												Application.DoEvents();
												if (new CustomerDAL().UpdateCustomerFromOnlineFetch(mobjModel))
												{
													Application.DoEvents();
												}
											}
											else
											{
												Application.DoEvents();
												DeleteCustomerFromLocalDB(mobjModel);
												Application.DoEvents();
												ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("MsgWhenOnlineWriteFailed"));
											}
										}
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									DeleteCustomerFromLocalDB(mobjModel);
									ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
									ProjectData.ClearProjectError();
									goto end_IL_0002;
								}
							}
						}
						Application.DoEvents();
						_NewCustomerID = mobjModel.MemberID;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMobileSMS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							objdall.SendSMS("SMS-CD-001;SMS-CD-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.MemberName.ToString() + "", 0, "", "", "Customer Definition", txtMobilePhone.Text);
						}
						DataTable dataTable5 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
						CustomerDAL customerDAL2 = new CustomerDAL();
						DataTable dataTable6 = customerDAL2.PopulateCustomerList(ModUtlVariables.gObjUserInfo, "tblmemberinfo.Member_ID =" + Conversions.ToString(mobjModel.MemberID) + " and tblmemberinfo.shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + "");
						if (dataTable6 != null && dataTable6.Rows.Count > 0)
						{
							dataTable5.Merge(dataTable6, preserveChanges: false);
						}
						DataTable dataTable7 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()];
						DataTable dataTable8 = customerDAL2.PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo, "tblmemberinfo.Member_ID =" + Conversions.ToString(mobjModel.MemberID) + " and tblmemberinfo.shop_id = " + Conversions.ToString(mobjModel.Shop.ShopID) + "");
						if (dataTable8 != null && dataTable8.Rows.Count > 0)
						{
							dataTable7.Merge(dataTable8, preserveChanges: false);
						}
						result = true;
						return result;
					}
					Application.DoEvents();
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
			}
			end_IL_0002:;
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	private void DeleteCustomerFromLocalDB(Customer objcustomer)
	{
		try
		{
			if (!new CustomerDAL().DeleteCustomerFromLocalDBWhenOnlineWriteFailed(mobjModel))
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void SetButtonImages()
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

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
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

	private int GetMembershipCardDuplicateNo()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			return customerDAL.GetDuplicateNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(txtCustomerNo.Text), 0);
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

	public frmHelpAddNewCustomer()
	{
		base.KeyDown += frmHelpAddNewCustomer_KeyDown;
		base.Load += frmHelpAddNewCustomer_Load;
		base.FormClosing += frmHelpAddNewCustomer_FormClosing;
		__ENCAddToList(this);
		_SelectedCustomerId = 0;
		_SelectedShopId = 0;
		_Mode = "New";
		_ApplyVAlidations = false;
		_CustomerUpdated = false;
		_EnforceCustomerMobileNo = false;
		strRedcardPostfix = "-R0E0D?";
		customerCNIC = "";
		blnMemberCodeChanged = false;
		objdall = new SMSConfigurationDAL();
		strWebURL = "http://www.chalo.pk/api/redCard.php";
		strRedCardUserId = "LumenSoft";
		strRedCardUserPassword = "RedCard";
		strRedCardNumber = string.Empty;
		checkEmptyCNIC = string.Empty;
		isUniqueMobileNo = false;
		currentfocusMainScreen = string.Empty;
		InitializeComponent();
	}

	private void frmHelpAddNewCustomer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnNew_Click(btnSave, e);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					btnNew_Click(btnNew, e);
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				if (OSK != null)
				{
					if (!OSK.HasExited)
					{
						OSK.Kill();
					}
					else
					{
						btnNew_Click(btnCancel, e);
					}
				}
				else
				{
					btnNew_Click(btnCancel, e);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.U)) && (btnUpdate.Enabled & btnUpdate.Visible))
			{
				btnUpdate_Click(null, null);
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

	private void frmHelpAddNewCustomer_Load(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("System is verifying card. Please wait", MyProject.Forms.frmSaleAndReturn);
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
			lblShopCode.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCustomerNo.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCustomerName.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboCustomerType.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpStartDate.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpEndDate.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboCustomerGroup.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpExpiryDate.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpAnniversary.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCustTitle.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			TxtAlternateCode.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboCity.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtEmail.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboArea.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAddress.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtRegNo.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtHiddenPinCode.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtHiddenBlockAddress.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtPhoneRes.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtPhoneOffice.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtMobilePhone.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboMobileNetwork.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpDOB.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			MskCustomerNIC.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCustOpeningBalance.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cboGender.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			dtpOpening.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCreditLimit.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNTN.Font = new Font("Microsoft Sans Serif", 15f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard_popups.jpg");
			chkAllowCredit.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
			ChkMailingStatus.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmCustomerInfo.Name.ToString());
			SetButtonImages();
			FillCombos();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "New", TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else
			{
				setControls();
			}
			DataView dataView = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "New", TextCompare: false) != 0) ? global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "[Shop ID] = " + Conversions.ToString(SelectedShopId)) : global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			if (dataView != null && dataView.Count != 0)
			{
				ShopCode = dataView[0][2].ToString();
				ShopMembershipCode = dataView[0]["Shop Membership Code"].ToString();
			}
			lblShopCode.Text = ShopCode;
			SetConfigurationBaseSetting();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("config_red_card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & _AlternateRedCardCustomerCode.ToString().ToUpper().EndsWith(strRedcardPostfix))
			{
				try
				{
					if (CheckInternetConnectivity())
					{
						if (IsReadCardCustomerExistOnline())
						{
							ReadCardOnline();
						}
					}
					else
					{
						Close();
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					Close();
					ProjectData.ClearProjectError();
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.EndProgressBar(MyProject.Forms.frmSaleAndReturn);
	}

	private void btnNew_Click(object sender, EventArgs e)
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
				if (Save())
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNewCustomerAdded"));
					Close();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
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

	private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillAreaDropDown(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Area ID] = 0 OR [City ID] = ", cboCity.SelectedValue)));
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
			txtCustOpeningBalance.Enabled = true;
			dtpOpening.Enabled = true;
			chkAllowCredit.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
		}
		else
		{
			txtCreditLimit.Text = "";
			txtCustOpeningBalance.Text = "";
			dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
			txtCreditLimit.Enabled = false;
			txtCustOpeningBalance.Enabled = false;
			dtpOpening.Enabled = false;
			chkAllowCredit.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
		}
	}

	private bool WriteOnline(Customer objCustomer)
	{
		checked
		{
			bool result = default(bool);
			try
			{
				WebRequest webRequest = WebRequest.Create(strWebURL);
				strRedCardNumber = TxtAlternateCode.Text.Substring(1, TxtAlternateCode.Text.Length - 2);
				webRequest.Method = "POST";
				string text = "UserName=" + strRedCardUserId + "&Password=" + strRedCardUserPassword + "";
				text = text + "&name=" + objCustomer.MemberName + "&gender=" + objCustomer.Gender + "&card=" + strRedCardNumber + "&city=" + cboCity.Text + "";
				text = text + "&address=" + objCustomer.HouseAddress + "&mobile=" + objCustomer.PhoneMobile + "&email=" + objCustomer.Email + "&group=Lumensoft&outlet=Garden Town&dob=" + Conversions.ToString(objCustomer.MemberDOB) + "&Type=writeBioData&CardPinCode=" + objCustomer.CardPinCode;
				ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
				byte[] bytes = aSCIIEncoding.GetBytes(text);
				webRequest.ContentType = "application/x-www-form-urlencoded";
				webRequest.ContentLength = bytes.Length;
				ServicePointManager.Expect100Continue = false;
				Stream requestStream = webRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				WebResponse response = webRequest.GetResponse();
				Console.WriteLine(((HttpWebResponse)response).StatusDescription);
				requestStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(requestStream);
				string text2 = streamReader.ReadToEnd();
				if (text2.Contains("Success"))
				{
					string[] array = text2.Substring(text2.IndexOf("responseExpiryDate"), text2.Length - text2.IndexOf("responseExpiryDate") - 1).Split(':');
					objCustomer.ExpiryDate = Conversions.ToDate(array[1].Replace("\"", ""));
				}
				result = true;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public void ReadCardOnline()
	{
		checked
		{
			try
			{
				WebRequest webRequest = WebRequest.Create(strWebURL);
				strRedCardNumber = TxtAlternateCode.Text.Substring(1, TxtAlternateCode.Text.Length - 2);
				webRequest.Method = "POST";
				string s = "cardNumber=" + strRedCardNumber + "&UserName=" + strRedCardUserId + "&Password=" + strRedCardUserPassword + "&Type=readBioData";
				ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
				byte[] bytes = aSCIIEncoding.GetBytes(s);
				webRequest.ContentType = "application/x-www-form-urlencoded";
				webRequest.ContentLength = bytes.Length;
				ServicePointManager.Expect100Continue = false;
				Stream requestStream = webRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				WebResponse response = webRequest.GetResponse();
				Console.WriteLine(((HttpWebResponse)response).StatusDescription);
				requestStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(requestStream);
				string text = streamReader.ReadToEnd();
				text = text.Trim().Substring(text.Trim().IndexOf(":{") + 2, text.Trim().IndexOf("responseMethod") - text.Trim().IndexOf(":{") + 2 - 7);
				string[] separator = new string[1] { "\"," };
				string[] array = text.Trim().Split(separator, StringSplitOptions.None);
				string empty = string.Empty;
				string empty2 = string.Empty;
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
					cboCustomerGroup.SelectedIndex = 1;
					if (array[num2].ToString().Split(':').Length == 1)
					{
						empty = array[num2 - 1].ToString().Split(':')[0].Replace("\"", "");
						empty2 = "," + array[num2].ToString().Split(':')[0].Replace("\"", "");
					}
					else
					{
						empty = array[num2].ToString().Split(':')[0].Replace("\"", "");
						empty2 = array[num2].ToString().Split(':')[1].Replace("\"", "");
					}
					switch (empty)
					{
					case "responseString":
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "Card number is invalid or inactive", TextCompare: false) == 0)
						{
							throw new Exception("Card number is invalid or inactive");
						}
						break;
					case "name":
						txtCustomerName.Text = empty2;
						break;
					case "address":
						txtAddress.Text = empty2;
						break;
					case "city":
						try
						{
							cboCity.Text = empty2;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							cboCity.SelectedIndex = 1;
							txtAddress.Text = txtAddress.Text + ", City was " + empty2;
							txtHiddenBlockAddress.Text = empty2;
							ProjectData.ClearProjectError();
						}
						break;
					case "mobile":
						txtMobilePhone.Text = empty2;
						break;
					case "gender":
						cboGender.Text = empty2;
						break;
					case "email":
						txtEmail.Text += empty2;
						break;
					case "dob":
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(empty2, 4), "0000", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.Substring(5, 2), "00", TextCompare: false) != 0) ? true : false)
						{
							DateTime value = new DateTime(Conversions.ToInteger(empty2.Split('-')[0]), Conversions.ToInteger(empty2.Split('-')[1]), Conversions.ToInteger(Strings.Left(empty2.Split('-')[2], 2)));
							dtpDOB.Value = value;
						}
						break;
					case "card_number":
						TxtAlternateCode.Text = "%" + empty2 + "?";
						break;
					case "CardPinCode":
						txtHiddenPinCode.Text = empty2;
						break;
					case "expiry_date":
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(empty2, 4), "0000", TextCompare: false) != 0)
						{
							dtpExpiryDate.Value = Conversions.ToDate(empty2);
						}
						break;
					}
					num2++;
				}
				Application.DoEvents();
				Application.DoEvents();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public bool IsReadCardCustomerExistOnline()
	{
		checked
		{
			try
			{
				WebRequest webRequest = WebRequest.Create(strWebURL);
				strRedCardNumber = TxtAlternateCode.Text.Substring(1, TxtAlternateCode.Text.Length - 2);
				webRequest.Method = "POST";
				string s = "cardNumber=" + strRedCardNumber + "&UserName=" + strRedCardUserId + "&Password=" + strRedCardUserPassword + "&Type=readBioData";
				ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
				byte[] bytes = aSCIIEncoding.GetBytes(s);
				webRequest.ContentType = "application/x-www-form-urlencoded";
				webRequest.ContentLength = bytes.Length;
				ServicePointManager.Expect100Continue = false;
				Stream requestStream = webRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				WebResponse response = webRequest.GetResponse();
				Console.WriteLine(((HttpWebResponse)response).StatusDescription);
				requestStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(requestStream);
				string text = streamReader.ReadToEnd();
				text = text.Trim().Substring(text.Trim().IndexOf(":{") + 2, text.Trim().IndexOf("responseMethod") - text.Trim().IndexOf(":{") + 2 - 7);
				string[] array = text.Trim().Split(',');
				string empty = string.Empty;
				string empty2 = string.Empty;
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
					cboCustomerGroup.SelectedIndex = 1;
					if (array[num2].ToString().Split(':').Length == 1)
					{
						empty = array[num2 - 1].ToString().Split(':')[0].Replace("\"", "");
						empty2 = "," + array[num2].ToString().Split(':')[0].Replace("\"", "");
					}
					else
					{
						empty = array[num2].ToString().Split(':')[0].Replace("\"", "");
						empty2 = array[num2].ToString().Split(':')[1].Replace("\"", "");
					}
					string left = empty;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "name", TextCompare: false) == 0 && empty2.Trim().Length == 0)
					{
						return false;
					}
					num2++;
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
	}

	public bool CheckInternetConnectivity()
	{
		try
		{
			Application.DoEvents();
			object obj = new WebClient();
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "OpenRead", new object[1] { "http://www.google.com" }, null, null, null));
				try
				{
					Application.DoEvents();
					return true;
				}
				finally
				{
					if (objectValue != null)
					{
						((IDisposable)objectValue).Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Internet connectivity problem, please check your internet connection and try again");
		}
	}

	private void frmHelpAddNewCustomer_FormClosing(object sender, FormClosingEventArgs e)
	{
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "lblShopCode", TextCompare: false) == 0)
			{
				lblShopCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCustomerNo", TextCompare: false) == 0)
			{
				txtCustomerNo.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCustomerName", TextCompare: false) == 0)
			{
				txtCustomerName.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "TxtAlternateCode", TextCompare: false) == 0)
			{
				TxtAlternateCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtEmail", TextCompare: false) == 0)
			{
				txtEmail.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtRegNo", TextCompare: false) == 0)
			{
				txtRegNo.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtAddress", TextCompare: false) == 0)
			{
				txtAddress.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtPhoneRes", TextCompare: false) == 0)
			{
				txtPhoneRes.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtPhoneOffice", TextCompare: false) == 0)
			{
				txtPhoneOffice.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtMobilePhone", TextCompare: false) == 0)
			{
				txtMobilePhone.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCreditLimit", TextCompare: false) == 0)
			{
				txtCreditLimit.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "MskCustomerNIC", TextCompare: false) == 0)
			{
				MskCustomerNIC.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtCustOpeningBalance", TextCompare: false) == 0)
			{
				txtCustOpeningBalance.Focus();
			}
			else
			{
				txtCustomerName.Focus();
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

	private void lblShopCode_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "lblShopCode";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerNo_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCustomerNo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerName_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCustomerName";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TxtAlternateCode_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "TxtAlternateCode";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtEmail_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtEmail";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtRegNo_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtRegNo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtAddress_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtAddress";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPhoneRes_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtPhoneRes";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPhoneOffice_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtPhoneOffice";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMobilePhone_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtMobilePhone";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditLimit_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCreditLimit";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void MskCustomerNIC_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "MskCustomerNIC";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustOpeningBalance_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtCustOpeningBalance";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void DateTimePicker1_DropDown(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DateTimePicker dateTimePicker = (DateTimePicker)sender;
				int value = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpStartDate.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpStartDate.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpEndDate.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpEndDate.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpExpiryDate.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpExpiryDate.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpAnniversary.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpAnniversary.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpDOB.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpDOB.Handle, 4104, 0, (IntPtr)0);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dateTimePicker.Name, dtpOpening.Name, TextCompare: false) == 0)
				{
					value = SendMessage(dtpOpening.Handle, 4104, 0, (IntPtr)0);
				}
				IntPtr intPtr = new IntPtr(value);
				SetWindowTheme(intPtr, "", "");
				int windowLong = GetWindowLong(intPtr, -16);
				SetWindowTheme(intPtr, "", "");
				Rectangle data = default(Rectangle);
				SendMessage(intPtr, 4105, 0, ref data);
				data.Width += 28;
				data.Height += 6;
				SetWindowLong(intPtr, -16, windowLong);
				MoveWindow(intPtr, 0, 0, data.Right, data.Bottom, repaint: true);
				object obj = GetParent(intPtr);
				IntPtr intPtr2 = default(IntPtr);
				MoveWindow((obj != null) ? ((IntPtr)obj) : intPtr2, 0, 0, data.Right, data.Bottom, repaint: true);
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

	private void ChkMailingStatus_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkMailingStatus.Checked)
			{
				ChkMailingStatus.Image = Image.FromFile(Application.StartupPath + "\\Images\\checked.jpg");
			}
			else
			{
				ChkMailingStatus.Image = Image.FromFile(Application.StartupPath + "\\Images\\unchecked.jpg");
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
		if (ApplyVAlidations)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNTN.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter NTN No.");
				txtNTN.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAddress.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter customer's address");
				txtAddress.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterCustomerCNIC"));
				MskCustomerNIC.Focus();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) != 0 && !Regex.IsMatch(MskCustomerNIC.Text, systemConfigurationValue))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("CNIC number is not in a proper format.");
					return;
				}
			}
		}
		if (EnforceCustomerMobileNo && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text, "", TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter mobile number");
			txtMobilePhone.Focus();
			return;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ApplyNICformatForCustomers").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("FormatOfCustomerNIC");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue2, string.Empty, TextCompare: false) != 0 && !Regex.IsMatch(MskCustomerNIC.Text, systemConfigurationValue2))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("CNIC number is not in a proper format.");
				return;
			}
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MskCustomerNIC.Text, checkEmptyCNIC, TextCompare: false) == 0) & !string.IsNullOrEmpty(customerCNIC))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterCustomerCNIC"));
			MskCustomerNIC.Focus();
			return;
		}
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
		if (dialogResult == DialogResult.Yes)
		{
			intPKID = SelectedCustomerId;
			FillModel();
			if (new CustomerDAL().UpdateCustomerInfo(mobjModel))
			{
				CustomerUpdated = true;
				Close();
			}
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
			maxisCustomAttribute.value = ShopMembershipCode + "-" + txtCustomerNo.Text + "-0" + mobjModel.CardDuplicateNO;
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
					new CustomerDAL().MaxisCustomerAPICallsLog("Save", CBOCollectionDAL.GetServerDateTime(), text, Conversions.ToString(objectValue2), text2, redirectedURL, Conversions.ToString(obj2), "Sale Quick Customer Screen");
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
}
