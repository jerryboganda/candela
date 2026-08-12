using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmUpdateHomeDeliveryCustomers : Form, IGeneral
{
	private enum EnumGridAllRecords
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
		DefaultBranch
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

	[AccessedThroughProperty("TabPgCustomerInfo")]
	private TabPage _TabPgCustomerInfo;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpCustomerContact1")]
	private GroupBox _grpCustomerContact1;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboBranches")]
	private ComboBox _cboBranches;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboArea")]
	private ComboBox _cboArea;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("lblArea")]
	private Label _lblArea;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtSearchAddress")]
	private TextBox _txtSearchAddress;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnSearchCustomer")]
	private Button _btnSearchCustomer;

	[AccessedThroughProperty("txtSearchPhoneOfc")]
	private TextBox _txtSearchPhoneOfc;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtSearchMobile")]
	private TextBox _txtSearchMobile;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtSearchPhoneRes")]
	private TextBox _txtSearchPhoneRes;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSearchName")]
	private TextBox _txtSearchName;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TabCustomer")]
	private TabControl _TabCustomer;

	[AccessedThroughProperty("txtCustomerNo")]
	private TextBox _txtCustomerNo;

	private NameValueCollection mobjControlList;

	private int intPKID;

	private int intpbShopID;

	private Customer mobjModel;

	private string strCustSecurityCode;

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
			EventHandler value2 = btnUpdate_Click;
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
			EventHandler value2 = btnUpdate_Click;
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
			_btnDelete = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			RowActionEventHandler value3 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.RowDoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.RowDoubleClick += value3;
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

	internal virtual ComboBox cboBranches
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboBranches;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboBranches = value;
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
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.KeyPress -= value2;
			}
			_txtPhoneOffice = value;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.KeyPress += value2;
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
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress -= value2;
			}
			_txtMobilePhone = value;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress += value2;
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
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.KeyPress -= value2;
			}
			_txtPhoneRes = value;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.KeyPress += value2;
			}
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

	internal virtual TextBox txtSearchAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchAddress = value;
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

	internal virtual Button btnSearchCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchCustomer_Click;
			if (_btnSearchCustomer != null)
			{
				_btnSearchCustomer.Click -= value2;
			}
			_btnSearchCustomer = value;
			if (_btnSearchCustomer != null)
			{
				_btnSearchCustomer.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSearchPhoneOfc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhoneOfc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
			if (_txtSearchPhoneOfc != null)
			{
				_txtSearchPhoneOfc.KeyPress -= value2;
			}
			_txtSearchPhoneOfc = value;
			if (_txtSearchPhoneOfc != null)
			{
				_txtSearchPhoneOfc.KeyPress += value2;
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

	internal virtual TextBox txtSearchMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
			if (_txtSearchMobile != null)
			{
				_txtSearchMobile.KeyPress -= value2;
			}
			_txtSearchMobile = value;
			if (_txtSearchMobile != null)
			{
				_txtSearchMobile.KeyPress += value2;
			}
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
			KeyPressEventHandler value2 = txtPhoneRes_KeyPress;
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

	internal virtual TextBox txtSearchName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchName = value;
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
			_TabCustomer = value;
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
			_txtCustomerNo = value;
		}
	}

	public frmUpdateHomeDeliveryCustomers()
	{
		base.KeyDown += frmUpdateHomeDeliveryCustomers_KeyDown;
		base.Load += frmUpdateHomeDeliveryCustomers_Load;
		__ENCAddToList(this);
		strCustSecurityCode = string.Empty;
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
		this.TabPgCustomerInfo = new System.Windows.Forms.TabPage();
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grpCustomerContact1 = new System.Windows.Forms.GroupBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboBranches = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboArea = new System.Windows.Forms.ComboBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.lblArea = new System.Windows.Forms.Label();
		this.cboCity = new System.Windows.Forms.ComboBox();
		this.lblCity = new System.Windows.Forms.Label();
		this.grpCustomerContact2 = new System.Windows.Forms.GroupBox();
		this.lblPhoneOffice = new System.Windows.Forms.Label();
		this.txtPhoneOffice = new System.Windows.Forms.TextBox();
		this.lblMobilePhone = new System.Windows.Forms.Label();
		this.txtMobilePhone = new System.Windows.Forms.TextBox();
		this.lblPhoneRes = new System.Windows.Forms.Label();
		this.txtPhoneRes = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtSearchAddress = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnSearchCustomer = new System.Windows.Forms.Button();
		this.txtSearchPhoneOfc = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtSearchMobile = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtSearchPhoneRes = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtSearchName = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TabCustomer = new System.Windows.Forms.TabControl();
		this.txtCustomerNo = new System.Windows.Forms.TextBox();
		this.Panel1.SuspendLayout();
		this.TabPgCustomerInfo.SuspendLayout();
		this.grpMain.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpCustomerContact1.SuspendLayout();
		this.grpCustomerContact2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabCustomer.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(3, 553);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1018, 54);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 9;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabPgCustomerInfo.Controls.Add(this.grpMain);
		System.Windows.Forms.TabPage tabPgCustomerInfo = this.TabPgCustomerInfo;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerInfo.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerInfo2 = this.TabPgCustomerInfo;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerInfo2.Margin = margin;
		this.TabPgCustomerInfo.Name = "TabPgCustomerInfo";
		System.Windows.Forms.TabPage tabPgCustomerInfo3 = this.TabPgCustomerInfo;
		size = new System.Drawing.Size(1014, 525);
		tabPgCustomerInfo3.Size = size;
		this.TabPgCustomerInfo.TabIndex = 0;
		this.TabPgCustomerInfo.Text = "Customer Info";
		this.TabPgCustomerInfo.UseVisualStyleBackColor = true;
		this.grpMain.Controls.Add(this.GroupBox2);
		this.grpMain.Controls.Add(this.grpCustomerContact1);
		this.grpMain.Controls.Add(this.grpCustomerContact2);
		this.grpMain.Controls.Add(this.GroupBox1);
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
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(4, 219);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 302);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(994, 244);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 17);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.grpCustomerContact1.Controls.Add(this.txtCustomerNo);
		this.grpCustomerContact1.Controls.Add(this.txtCustomerName);
		this.grpCustomerContact1.Controls.Add(this.Label1);
		this.grpCustomerContact1.Controls.Add(this.cboBranches);
		this.grpCustomerContact1.Controls.Add(this.Label2);
		this.grpCustomerContact1.Controls.Add(this.cboArea);
		this.grpCustomerContact1.Controls.Add(this.lblAddress);
		this.grpCustomerContact1.Controls.Add(this.txtAddress);
		this.grpCustomerContact1.Controls.Add(this.lblArea);
		this.grpCustomerContact1.Controls.Add(this.cboCity);
		this.grpCustomerContact1.Controls.Add(this.lblCity);
		this.grpCustomerContact1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpCustomerContact1;
		location = new System.Drawing.Point(7, 18);
		groupBox5.Location = location;
		this.grpCustomerContact1.Name = "grpCustomerContact1";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCustomerContact1;
		size = new System.Drawing.Size(565, 144);
		groupBox6.Size = size;
		this.grpCustomerContact1.TabIndex = 6;
		this.grpCustomerContact1.TabStop = false;
		this.grpCustomerContact1.Text = "Customer Info";
		System.Windows.Forms.TextBox textBox = this.txtCustomerName;
		location = new System.Drawing.Point(69, 19);
		textBox.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox2 = this.txtCustomerName;
		size = new System.Drawing.Size(405, 20);
		textBox2.Size = size;
		this.txtCustomerName.TabIndex = 0;
		this.txtCustomerName.Tag = "IsRequired";
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(2, 22);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(49, 15);
		label2.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "Name";
		this.cboBranches.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboBranches;
		location = new System.Drawing.Point(69, 96);
		comboBox.Location = location;
		this.cboBranches.Name = "cboBranches";
		System.Windows.Forms.ComboBox comboBox2 = this.cboBranches;
		size = new System.Drawing.Size(137, 21);
		comboBox2.Size = size;
		this.cboBranches.TabIndex = 4;
		this.cboBranches.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(9, 101);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(42, 15);
		label4.Size = size;
		this.Label2.TabIndex = 6;
		this.Label2.Text = "Branch";
		this.cboArea.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboArea;
		location = new System.Drawing.Point(69, 71);
		comboBox3.Location = location;
		this.cboArea.Name = "cboArea";
		System.Windows.Forms.ComboBox comboBox4 = this.cboArea;
		size = new System.Drawing.Size(137, 21);
		comboBox4.Size = size;
		this.cboArea.TabIndex = 3;
		this.cboArea.Tag = "";
		System.Windows.Forms.Label label5 = this.lblAddress;
		location = new System.Drawing.Point(219, 48);
		label5.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label6 = this.lblAddress;
		size = new System.Drawing.Size(49, 21);
		label6.Size = size;
		this.lblAddress.TabIndex = 0;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.TextBox textBox3 = this.txtAddress;
		location = new System.Drawing.Point(274, 45);
		textBox3.Location = location;
		this.txtAddress.MaxLength = 250;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox4 = this.txtAddress;
		size = new System.Drawing.Size(200, 71);
		textBox4.Size = size;
		this.txtAddress.TabIndex = 5;
		this.txtAddress.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblArea;
		location = new System.Drawing.Point(9, 75);
		label7.Location = location;
		this.lblArea.Name = "lblArea";
		System.Windows.Forms.Label label8 = this.lblArea;
		size = new System.Drawing.Size(42, 15);
		label8.Size = size;
		this.lblArea.TabIndex = 4;
		this.lblArea.Text = "Area";
		this.cboCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCity;
		location = new System.Drawing.Point(69, 45);
		comboBox5.Location = location;
		this.cboCity.Name = "cboCity";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCity;
		size = new System.Drawing.Size(137, 21);
		comboBox6.Size = size;
		this.cboCity.TabIndex = 2;
		this.cboCity.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblCity;
		location = new System.Drawing.Point(9, 48);
		label9.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label10 = this.lblCity;
		size = new System.Drawing.Size(48, 15);
		label10.Size = size;
		this.lblCity.TabIndex = 2;
		this.lblCity.Text = "City";
		this.grpCustomerContact2.Controls.Add(this.lblPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.lblMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.txtMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneRes);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneRes);
		this.grpCustomerContact2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpCustomerContact2;
		location = new System.Drawing.Point(6, 169);
		groupBox7.Location = location;
		this.grpCustomerContact2.Name = "grpCustomerContact2";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCustomerContact2;
		size = new System.Drawing.Size(565, 59);
		groupBox8.Size = size;
		this.grpCustomerContact2.TabIndex = 7;
		this.grpCustomerContact2.TabStop = false;
		this.grpCustomerContact2.Text = "Contact Numbers";
		System.Windows.Forms.Label label11 = this.lblPhoneOffice;
		location = new System.Drawing.Point(379, 27);
		label11.Location = location;
		this.lblPhoneOffice.Name = "lblPhoneOffice";
		System.Windows.Forms.Label label12 = this.lblPhoneOffice;
		size = new System.Drawing.Size(48, 15);
		label12.Size = size;
		this.lblPhoneOffice.TabIndex = 2;
		this.lblPhoneOffice.Text = "Mobile 2";
		System.Windows.Forms.TextBox textBox5 = this.txtPhoneOffice;
		location = new System.Drawing.Point(433, 24);
		textBox5.Location = location;
		this.txtPhoneOffice.MaxLength = 25;
		this.txtPhoneOffice.Name = "txtPhoneOffice";
		System.Windows.Forms.TextBox textBox6 = this.txtPhoneOffice;
		size = new System.Drawing.Size(110, 20);
		textBox6.Size = size;
		this.txtPhoneOffice.TabIndex = 8;
		this.txtPhoneOffice.Tag = "";
		System.Windows.Forms.Label label13 = this.lblMobilePhone;
		location = new System.Drawing.Point(198, 25);
		label13.Location = location;
		this.lblMobilePhone.Name = "lblMobilePhone";
		System.Windows.Forms.Label label14 = this.lblMobilePhone;
		size = new System.Drawing.Size(53, 15);
		label14.Size = size;
		this.lblMobilePhone.TabIndex = 4;
		this.lblMobilePhone.Text = "Mobile 1";
		System.Windows.Forms.TextBox textBox7 = this.txtMobilePhone;
		location = new System.Drawing.Point(257, 24);
		textBox7.Location = location;
		this.txtMobilePhone.MaxLength = 25;
		this.txtMobilePhone.Name = "txtMobilePhone";
		System.Windows.Forms.TextBox textBox8 = this.txtMobilePhone;
		size = new System.Drawing.Size(114, 20);
		textBox8.Size = size;
		this.txtMobilePhone.TabIndex = 7;
		this.txtMobilePhone.Tag = "IsRequired";
		System.Windows.Forms.Label label15 = this.lblPhoneRes;
		location = new System.Drawing.Point(7, 25);
		label15.Location = location;
		this.lblPhoneRes.Name = "lblPhoneRes";
		System.Windows.Forms.Label label16 = this.lblPhoneRes;
		size = new System.Drawing.Size(58, 15);
		label16.Size = size;
		this.lblPhoneRes.TabIndex = 0;
		this.lblPhoneRes.Text = "Residence";
		System.Windows.Forms.TextBox textBox9 = this.txtPhoneRes;
		location = new System.Drawing.Point(69, 22);
		textBox9.Location = location;
		this.txtPhoneRes.MaxLength = 25;
		this.txtPhoneRes.Name = "txtPhoneRes";
		System.Windows.Forms.TextBox textBox10 = this.txtPhoneRes;
		size = new System.Drawing.Size(119, 20);
		textBox10.Size = size;
		this.txtPhoneRes.TabIndex = 6;
		this.txtPhoneRes.Tag = "";
		this.GroupBox1.Controls.Add(this.txtSearchAddress);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.btnSearchCustomer);
		this.GroupBox1.Controls.Add(this.txtSearchPhoneOfc);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.txtSearchMobile);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtSearchPhoneRes);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.txtSearchName);
		this.GroupBox1.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(578, 18);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(422, 210);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Search Criteria";
		System.Windows.Forms.TextBox textBox11 = this.txtSearchAddress;
		location = new System.Drawing.Point(118, 45);
		textBox11.Location = location;
		this.txtSearchAddress.MaxLength = 250;
		this.txtSearchAddress.Name = "txtSearchAddress";
		System.Windows.Forms.TextBox textBox12 = this.txtSearchAddress;
		size = new System.Drawing.Size(241, 20);
		textBox12.Size = size;
		this.txtSearchAddress.TabIndex = 11;
		this.txtSearchAddress.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(10, 48);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(104, 15);
		label18.Size = size;
		this.Label3.TabIndex = 12;
		this.Label3.Text = "Customer Address";
		System.Windows.Forms.Button button21 = this.btnSearchCustomer;
		location = new System.Drawing.Point(118, 151);
		button21.Location = location;
		this.btnSearchCustomer.Name = "btnSearchCustomer";
		System.Windows.Forms.Button button22 = this.btnSearchCustomer;
		size = new System.Drawing.Size(161, 26);
		button22.Size = size;
		this.btnSearchCustomer.TabIndex = 15;
		this.btnSearchCustomer.Tag = "HideText";
		this.btnSearchCustomer.Text = " Search Customer";
		this.btnSearchCustomer.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox13 = this.txtSearchPhoneOfc;
		location = new System.Drawing.Point(118, 124);
		textBox13.Location = location;
		this.txtSearchPhoneOfc.MaxLength = 15;
		this.txtSearchPhoneOfc.Name = "txtSearchPhoneOfc";
		System.Windows.Forms.TextBox textBox14 = this.txtSearchPhoneOfc;
		size = new System.Drawing.Size(161, 20);
		textBox14.Size = size;
		this.txtSearchPhoneOfc.TabIndex = 14;
		this.txtSearchPhoneOfc.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.Label4;
		location = new System.Drawing.Point(10, 127);
		label19.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label20 = this.Label4;
		size = new System.Drawing.Size(102, 15);
		label20.Size = size;
		this.Label4.TabIndex = 8;
		this.Label4.Text = "Mobile 2 (Office)";
		System.Windows.Forms.TextBox textBox15 = this.txtSearchMobile;
		location = new System.Drawing.Point(118, 96);
		textBox15.Location = location;
		this.txtSearchMobile.MaxLength = 15;
		this.txtSearchMobile.Name = "txtSearchMobile";
		System.Windows.Forms.TextBox textBox16 = this.txtSearchMobile;
		size = new System.Drawing.Size(161, 20);
		textBox16.Size = size;
		this.txtSearchMobile.TabIndex = 13;
		this.txtSearchMobile.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.Label5;
		location = new System.Drawing.Point(10, 99);
		label21.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label22 = this.Label5;
		size = new System.Drawing.Size(82, 15);
		label22.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Mobile 1";
		System.Windows.Forms.TextBox textBox17 = this.txtSearchPhoneRes;
		location = new System.Drawing.Point(118, 70);
		textBox17.Location = location;
		this.txtSearchPhoneRes.MaxLength = 15;
		this.txtSearchPhoneRes.Name = "txtSearchPhoneRes";
		System.Windows.Forms.TextBox textBox18 = this.txtSearchPhoneRes;
		size = new System.Drawing.Size(161, 20);
		textBox18.Size = size;
		this.txtSearchPhoneRes.TabIndex = 12;
		this.txtSearchPhoneRes.Tag = "IsRequired";
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(10, 75);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(82, 15);
		label24.Size = size;
		this.Label6.TabIndex = 4;
		this.Label6.Text = "Phone Res.";
		System.Windows.Forms.TextBox textBox19 = this.txtSearchName;
		location = new System.Drawing.Point(118, 20);
		textBox19.Location = location;
		this.txtSearchName.MaxLength = 250;
		this.txtSearchName.Name = "txtSearchName";
		System.Windows.Forms.TextBox textBox20 = this.txtSearchName;
		size = new System.Drawing.Size(241, 20);
		textBox20.Size = size;
		this.txtSearchName.TabIndex = 10;
		this.txtSearchName.Tag = "IsRequired";
		System.Windows.Forms.Label label25 = this.Label7;
		location = new System.Drawing.Point(10, 23);
		label25.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label26 = this.Label7;
		size = new System.Drawing.Size(104, 15);
		label26.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Customer Name";
		this.TabCustomer.Controls.Add(this.TabPgCustomerInfo);
		System.Windows.Forms.TabControl tabCustomer = this.TabCustomer;
		location = new System.Drawing.Point(-1, -1);
		tabCustomer.Location = location;
		System.Windows.Forms.TabControl tabCustomer2 = this.TabCustomer;
		margin = new System.Windows.Forms.Padding(0);
		tabCustomer2.Margin = margin;
		this.TabCustomer.Name = "TabCustomer";
		System.Windows.Forms.TabControl tabCustomer3 = this.TabCustomer;
		location = new System.Drawing.Point(0, 0);
		tabCustomer3.Padding = location;
		this.TabCustomer.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomer4 = this.TabCustomer;
		size = new System.Drawing.Size(1022, 551);
		tabCustomer4.Size = size;
		this.TabCustomer.TabIndex = 1;
		this.TabCustomer.TabStop = false;
		System.Windows.Forms.TextBox textBox21 = this.txtCustomerNo;
		location = new System.Drawing.Point(512, 61);
		textBox21.Location = location;
		this.txtCustomerNo.MaxLength = 15;
		this.txtCustomerNo.Name = "txtCustomerNo";
		this.txtCustomerNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtCustomerNo;
		size = new System.Drawing.Size(13, 20);
		textBox22.Size = size;
		this.txtCustomerNo.TabIndex = 9;
		this.txtCustomerNo.TabStop = false;
		this.txtCustomerNo.Tag = "IsRequired";
		this.txtCustomerNo.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomer);
		this.KeyPreview = true;
		this.Name = "frmUpdateHomeDeliveryCustomers";
		this.Tag = "IsRequired";
		this.Text = "Update Home Delivery Customers";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgCustomerInfo.ResumeLayout(false);
		this.grpMain.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpCustomerContact1.ResumeLayout(false);
		this.grpCustomerContact1.PerformLayout();
		this.grpCustomerContact2.ResumeLayout(false);
		this.grpCustomerContact2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabCustomer.ResumeLayout(false);
		this.ResumeLayout(false);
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
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[26].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[35].Visible = false;
			grdAllRecords.RootTable.Columns[36].Visible = false;
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[39].Visible = false;
			grdAllRecords.RootTable.Columns[42].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[20].Visible = false;
			grdAllRecords.RootTable.Columns[24].Visible = false;
			grdAllRecords.RootTable.Columns[25].Visible = false;
			grdAllRecords.RootTable.Columns[27].Visible = false;
			grdAllRecords.RootTable.Columns[28].Visible = false;
			grdAllRecords.RootTable.Columns[29].Visible = false;
			grdAllRecords.RootTable.Columns[30].Visible = false;
			grdAllRecords.RootTable.Columns[31].Visible = false;
			grdAllRecords.RootTable.Columns[32].Visible = true;
			grdAllRecords.RootTable.Columns[34].Visible = false;
			grdAllRecords.RootTable.Columns[35].Visible = false;
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[39].Visible = false;
			grdAllRecords.RootTable.Columns[33].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[40].Visible = false;
			grdAllRecords.RootTable.Columns[32].Visible = false;
			grdAllRecords.RootTable.Columns[2].Width = 110;
			grdAllRecords.RootTable.Columns[3].Width = 70;
			grdAllRecords.RootTable.Columns[37].Width = 140;
			grdAllRecords.RootTable.Columns[4].Width = 200;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMemberInfoNew"), "True", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[5].Visible = false;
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
				grdAllRecords.RootTable.Columns[41].Visible = false;
			}
			grdAllRecords.RootTable.Columns[40].Width = 100;
			grdAllRecords.RootTable.Columns[41].Width = 100;
			grdAllRecords.RootTable.Columns[46].Visible = false;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmMembershipInfo.ToString() + "' AND [Control Name] like 'grdAllRecords%'");
			ModUtlGlobalFunctions.ApplyGridCaptions("frmCustomerInfo", grdAllRecords.Name, grdAllRecords);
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
			grdAllRecords.RootTable.Columns[44].Visible = false;
			grdAllRecords.RootTable.Columns[45].Visible = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()], "");
			cboCity.ValueMember = "City ID";
			cboCity.DisplayMember = "City Name";
			cboCity.DataSource = filterDataFromDataTable;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			cboBranches.DisplayMember = "Shop Name";
			cboBranches.ValueMember = "Shop ID";
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " closing_date is null ");
			cboBranches.DataSource = filterDataFromDataTable2;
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
			customer.Shop.ShopID = intpbShopID;
			customer.FeeExemption = 0;
			customer.MemberTypeID = new CustomerDAL().GetDefaultMemberType();
			customer.StartDate = CBOCollectionDAL.GetServerDateTime();
			customer.ExpiryDate = Conversions.ToDate("2020-12-31 00:00:00.000");
			customer.MemberName = txtCustomerName.Text.Trim().Replace("'", "''");
			customer.Defaultbranch = Conversions.ToInteger(cboBranches.SelectedValue);
			customer.SpouseOccupation = null;
			customer.HouseAddress = txtAddress.Text.Trim().Replace("'", "''");
			customer.CityArea.CityAreaID = Conversions.ToInteger(cboArea.SelectedValue);
			customer.CityArea.CityID = Conversions.ToInteger(cboCity.SelectedValue);
			customer.country = "Pakistan";
			customer.PhoneRes = txtPhoneRes.Text.Trim().Replace("'", "''");
			customer.PhoneOff = txtPhoneOffice.Text.Trim().Replace("'", "''");
			customer.PhoneMobile = txtMobilePhone.Text.Trim().Replace("'", "''");
			customer.CustomerTitle = string.Empty;
			customer.CardDuplicateNO = 0;
			customer.GroupID = 1;
			customer.MemberDOB = DateTime.MinValue;
			customer.MemberAnni = DateTime.MinValue;
			customer.NICNo = string.Empty;
			customer.status = "Activate";
			customer.CardApproval = true;
			customer.CardPinCode = string.Empty;
			customer.Gender = null;
			customer.EndDate = DateTime.MinValue;
			customer.CreditCardID = 0;
			customer.MemberSecurityCode = strCustSecurityCode;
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
			customer.CreditLimit = 0;
			customer.AllowCredit = false;
			customer.OpeningBalance = 0.0;
			customer.OpeningDate = DateTime.MinValue;
			customer.MailingStatus = 0;
			customer.Email = string.Empty;
			customer.GSTRegNo = string.Empty;
			customer.AlternateCardNo = string.Empty;
			customer.ActivityLog.ShopID = -1;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		bool result = default(bool);
		try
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
			if (cboBranches.SelectedIndex < 1)
			{
				cboBranches.Focus();
				throw new Exception("Please select branch.");
			}
			if (cboCity.SelectedIndex < 1)
			{
				cboCity.Focus();
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoCitySelected"));
			}
			FillModel();
			if (!new CustomerDAL().ValidateCustomerPhoneNoForUpdate(txtMobilePhone.Text.ToString(), txtPhoneOffice.Text.ToString(), txtPhoneRes.Text.ToString(), intPKID, intpbShopID))
			{
				throw new Exception("Phone no already exists for another customer.");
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
			txtCustomerName.Text = string.Empty;
			cboCity.SelectedIndex = 0;
			cboArea.DataSource = null;
			cboBranches.SelectedIndex = 0;
			txtPhoneRes.Text = string.Empty;
			txtPhoneOffice.Text = string.Empty;
			txtMobilePhone.Text = string.Empty;
			txtAddress.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	public bool Update1(string Condition = "")
	{
		checked
		{
			bool result = default(bool);
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgUpdatingRecInfo"), this);
						Application.DoEvents();
						if (new CustomerDAL().Update(mobjModel, ModUtlVariables.gObjUserInfo))
						{
							Application.DoEvents();
							Application.DoEvents();
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
							btnSearchCustomer_Click(null, null);
							short num = (short)(grdAllRecords.RowCount - 1);
							short num2 = 0;
							while (true)
							{
								short num3 = num2;
								short num4 = num;
								if (num3 > num4)
								{
									break;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.MemberID, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[6].Value, mobjModel.Shop.ShopID, TextCompare: false)) ? true : false)
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
						}
						Application.DoEvents();
						result = true;
						return result;
					}
					Application.DoEvents();
					ModUtlGlobalFunctions.EndProgressBar(this);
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
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmUpdateHomeDeliveryCustomers_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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

	private void frmUpdateHomeDeliveryCustomers_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ReSetControls();
			TabPgCustomerInfo.Text = "Update Home Delivery Customers";
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			btnNew.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPhoneRes_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void btnSearchCustomer_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchName.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + " tblMemberInfo.member_name like '%" + txtSearchName.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.member_name like '%" + txtSearchName.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchAddress.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.Cust_address like '%" + txtSearchAddress.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.Cust_address like '%" + txtSearchAddress.Text + "%'";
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchPhoneOfc.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Off like '%" + txtSearchPhoneOfc.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Off like '%" + txtSearchPhoneOfc.Text + "%'";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtSearchMobile.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Mobile like '%" + txtSearchMobile.Text + "%'";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Mobile like '%" + txtSearchMobile.Text + "%'";
				}
			}
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.DefaultBranch > 0") : (text + " tblMemberInfo.DefaultBranch > 0"));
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
			DataTable all = new CustomerDAL().GetAll(text);
			grdAllRecords.DataSource = all;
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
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
	}

	private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [city id]=", cboCity.SelectedValue), " OR [Area id]=0 ")));
			cboArea.ValueMember = "Area ID";
			cboArea.DisplayMember = "Area Name";
			cboArea.DataSource = filterDataFromDataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.CurrentRow.RowType == RowType.Record)
			{
				intPKID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(0))), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				intPKID = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
				txtCustomerName.Text = grdAllRecords.GetValue(4).ToString();
				txtCustomerNo.Text = new string('0', checked(6 - grdAllRecords.GetValue(2).ToString().Length)) + grdAllRecords.GetValue(2).ToString();
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					intpbShopID = Conversions.ToInteger(grdAllRecords.GetValue(6).ToString());
				}
				txtAddress.Text = grdAllRecords.GetValue(14).ToString();
				cboCity.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(17))), 0, grdAllRecords.GetValue(17).ToString()));
				cboArea.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))), 0, grdAllRecords.GetValue(18).ToString()));
				txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(37))), 0, grdAllRecords.GetValue(37).ToString()));
				txtPhoneOffice.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(22))), "", grdAllRecords.GetValue(22).ToString()));
				txtPhoneRes.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(21))), "", grdAllRecords.GetValue(21).ToString()));
				txtMobilePhone.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(23))), "", grdAllRecords.GetValue(23).ToString()));
				bool flag = Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(46)));
				int num = 0;
				if (!flag)
				{
					num = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(grdAllRecords.GetValue(46), 0, TextCompare: false), 0, grdAllRecords.GetValue(46).ToString()));
				}
				strCustSecurityCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(34))), "", grdAllRecords.GetValue(34).ToString()));
				cboBranches.SelectedValue = num;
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
