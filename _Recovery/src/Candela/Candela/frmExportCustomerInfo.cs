using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmExportCustomerInfo : Form, IGeneral
{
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
		AlternateCardNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("TabExportCustmr")]
	private TabControl _TabExportCustmr;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdAllRecord")]
	private GridEX _grdAllRecord;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("chkOnlyShopCustomer")]
	private CheckBox _chkOnlyShopCustomer;

	[AccessedThroughProperty("grpSeacrhCriteria")]
	private GroupBox _grpSeacrhCriteria;

	[AccessedThroughProperty("grpFilterCritaria")]
	private GroupBox _grpFilterCritaria;

	[AccessedThroughProperty("dtpPurchaseTo")]
	private DateTimePicker _dtpPurchaseTo;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("txtPurchaseTo")]
	private TextBox _txtPurchaseTo;

	[AccessedThroughProperty("dtpPurchaseFrom")]
	private DateTimePicker _dtpPurchaseFrom;

	[AccessedThroughProperty("txtPurchaseFrom")]
	private TextBox _txtPurchaseFrom;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("lblPurchasebetween")]
	private Label _lblPurchasebetween;

	[AccessedThroughProperty("txtSearchCustAdd")]
	private TextBox _txtSearchCustAdd;

	[AccessedThroughProperty("lblSearchCustAdd")]
	private Label _lblSearchCustAdd;

	[AccessedThroughProperty("grpdates")]
	private GroupBox _grpdates;

	[AccessedThroughProperty("chkDates")]
	private CheckBox _chkDates;

	[AccessedThroughProperty("dtpSearchStartDate")]
	private DateTimePicker _dtpSearchStartDate;

	[AccessedThroughProperty("lblSearchStartDate")]
	private Label _lblSearchStartDate;

	[AccessedThroughProperty("lblSearchEndDate")]
	private Label _lblSearchEndDate;

	[AccessedThroughProperty("dtpSearchEndDate")]
	private DateTimePicker _dtpSearchEndDate;

	[AccessedThroughProperty("txtSearchSpouseName")]
	private TextBox _txtSearchSpouseName;

	[AccessedThroughProperty("lblSearchSpouseName")]
	private Label _lblSearchSpouseName;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("txtSearchMobilePhone")]
	private TextBox _txtSearchMobilePhone;

	[AccessedThroughProperty("lblSearchMobile")]
	private Label _lblSearchMobile;

	[AccessedThroughProperty("txtSearchPhoneOff")]
	private TextBox _txtSearchPhoneOff;

	[AccessedThroughProperty("lblSeacrhPhoneOff")]
	private Label _lblSeacrhPhoneOff;

	[AccessedThroughProperty("txtSearchPhoneRes")]
	private TextBox _txtSearchPhoneRes;

	[AccessedThroughProperty("lblSearchPhoneRes")]
	private Label _lblSearchPhoneRes;

	[AccessedThroughProperty("txtSearchCustomerName")]
	private TextBox _txtSearchCustomerName;

	[AccessedThroughProperty("lblCustomerSearchName")]
	private Label _lblCustomerSearchName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExportEmails")]
	private Button _btnExportEmails;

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

	[AccessedThroughProperty("btnExportPhn")]
	private Button _btnExportPhn;

	[AccessedThroughProperty("GridEXExporter1")]
	private GridEXExporter _GridEXExporter1;

	private NameValueCollection mobjControlList;

	private int intPkId;

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCity = value;
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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
			_grdAllRecords = value;
		}
	}

	internal virtual TabControl TabExportCustmr
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabExportCustmr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabExportCustmr = value;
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

	internal virtual GridEX grdAllRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecord = value;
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
			EventHandler value2 = chkOnlyShopCustomer_CheckedChanged;
			if (_chkOnlyShopCustomer != null)
			{
				_chkOnlyShopCustomer.CheckedChanged -= value2;
			}
			_chkOnlyShopCustomer = value;
			if (_chkOnlyShopCustomer != null)
			{
				_chkOnlyShopCustomer.CheckedChanged += value2;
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

	internal virtual GroupBox grpFilterCritaria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFilterCritaria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFilterCritaria = value;
		}
	}

	internal virtual DateTimePicker dtpPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseTo = value;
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

	internal virtual TextBox txtPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchaseTo = value;
		}
	}

	internal virtual DateTimePicker dtpPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPurchaseFrom = value;
		}
	}

	internal virtual TextBox txtPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchaseFrom = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label lblPurchasebetween
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPurchasebetween;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPurchasebetween = value;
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
			_chkDates = value;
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
			_dtpSearchStartDate = value;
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
			_dtpSearchEndDate = value;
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
			_txtSearchSpouseName = value;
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
			_txtSearchMobilePhone = value;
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
			_txtSearchPhoneOff = value;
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
			_txtSearchPhoneRes = value;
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
			_txtSearchCustomerName = value;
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

	internal virtual Button btnExportEmails
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExportEmails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExportEmails_Click;
			if (_btnExportEmails != null)
			{
				_btnExportEmails.Click -= value2;
			}
			_btnExportEmails = value;
			if (_btnExportEmails != null)
			{
				_btnExportEmails.Click += value2;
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
			_btnUpdate = value;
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

	internal virtual Button btnExportPhn
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExportPhn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExportPhn_Click;
			if (_btnExportPhn != null)
			{
				_btnExportPhn.Click -= value2;
			}
			_btnExportPhn = value;
			if (_btnExportPhn != null)
			{
				_btnExportPhn.Click += value2;
			}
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

	[DebuggerNonUserCode]
	public frmExportCustomerInfo()
	{
		base.KeyDown += frmExportCustomerInfo_KeyDown;
		base.Load += frmExportCustomerInfo_Load;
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
		this.components = new System.ComponentModel.Container();
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabExportCustmr = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkOnlyShopCustomer = new System.Windows.Forms.CheckBox();
		this.grpSeacrhCriteria = new System.Windows.Forms.GroupBox();
		this.grpFilterCritaria = new System.Windows.Forms.GroupBox();
		this.dtpPurchaseTo = new System.Windows.Forms.DateTimePicker();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.txtPurchaseTo = new System.Windows.Forms.TextBox();
		this.dtpPurchaseFrom = new System.Windows.Forms.DateTimePicker();
		this.txtPurchaseFrom = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.lblPurchasebetween = new System.Windows.Forms.Label();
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExportPhn = new System.Windows.Forms.Button();
		this.btnExportEmails = new System.Windows.Forms.Button();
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
		this.GridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter(this.components);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabExportCustmr.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.grpSeacrhCriteria.SuspendLayout();
		this.grpFilterCritaria.SuspendLayout();
		this.grpdates.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCity.Location = location;
		this.TabCity.Name = "TabCity";
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(200, 100);
		tabCity2.Size = size;
		this.TabCity.TabIndex = 0;
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(0, 0);
		tabPgCity.Location = location;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		size = new System.Drawing.Size(200, 100);
		tabPgCity2.Size = size;
		this.TabPgCity.TabIndex = 0;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(200, 100);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(400, 376);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.TabExportCustmr.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabExportCustmr = this.TabExportCustmr;
		location = new System.Drawing.Point(0, 0);
		tabExportCustmr.Location = location;
		System.Windows.Forms.TabControl tabExportCustmr2 = this.TabExportCustmr;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabExportCustmr2.Margin = margin;
		this.TabExportCustmr.Name = "TabExportCustmr";
		System.Windows.Forms.TabControl tabExportCustmr3 = this.TabExportCustmr;
		location = new System.Drawing.Point(0, 0);
		tabExportCustmr3.Padding = location;
		this.TabExportCustmr.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabExportCustmr4 = this.TabExportCustmr;
		size = new System.Drawing.Size(1028, 543);
		tabExportCustmr4.Size = size;
		this.TabExportCustmr.TabIndex = 1;
		this.TabPage1.Controls.Add(this.GroupBox8);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 517);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Export Customer Info";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.chkOnlyShopCustomer);
		this.GroupBox8.Controls.Add(this.grpSeacrhCriteria);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox8;
		location = new System.Drawing.Point(4, 4);
		groupBox3.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox8;
		size = new System.Drawing.Size(1003, 234);
		groupBox4.Size = size;
		this.GroupBox8.TabIndex = 10;
		this.GroupBox8.TabStop = false;
		this.chkOnlyShopCustomer.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkOnlyShopCustomer;
		location = new System.Drawing.Point(5, 14);
		checkBox.Location = location;
		this.chkOnlyShopCustomer.Name = "chkOnlyShopCustomer";
		System.Windows.Forms.CheckBox checkBox2 = this.chkOnlyShopCustomer;
		size = new System.Drawing.Size(157, 17);
		checkBox2.Size = size;
		this.chkOnlyShopCustomer.TabIndex = 0;
		this.chkOnlyShopCustomer.Text = "Show Only Shop Customers";
		this.chkOnlyShopCustomer.UseVisualStyleBackColor = true;
		this.grpSeacrhCriteria.Controls.Add(this.grpFilterCritaria);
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
		System.Windows.Forms.GroupBox groupBox5 = this.grpSeacrhCriteria;
		location = new System.Drawing.Point(6, 37);
		groupBox5.Location = location;
		this.grpSeacrhCriteria.Name = "grpSeacrhCriteria";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSeacrhCriteria;
		size = new System.Drawing.Size(991, 191);
		groupBox6.Size = size;
		this.grpSeacrhCriteria.TabIndex = 1;
		this.grpSeacrhCriteria.TabStop = false;
		this.grpSeacrhCriteria.Text = "Search Criteria";
		this.grpFilterCritaria.Controls.Add(this.dtpPurchaseTo);
		this.grpFilterCritaria.Controls.Add(this.Label16);
		this.grpFilterCritaria.Controls.Add(this.Label20);
		this.grpFilterCritaria.Controls.Add(this.Label21);
		this.grpFilterCritaria.Controls.Add(this.txtPurchaseTo);
		this.grpFilterCritaria.Controls.Add(this.dtpPurchaseFrom);
		this.grpFilterCritaria.Controls.Add(this.txtPurchaseFrom);
		this.grpFilterCritaria.Controls.Add(this.Label22);
		this.grpFilterCritaria.Controls.Add(this.lblPurchasebetween);
		System.Windows.Forms.GroupBox groupBox7 = this.grpFilterCritaria;
		location = new System.Drawing.Point(521, 8);
		groupBox7.Location = location;
		this.grpFilterCritaria.Name = "grpFilterCritaria";
		System.Windows.Forms.GroupBox groupBox8 = this.grpFilterCritaria;
		size = new System.Drawing.Size(464, 177);
		groupBox8.Size = size;
		this.grpFilterCritaria.TabIndex = 14;
		this.grpFilterCritaria.TabStop = false;
		this.grpFilterCritaria.Text = "Filter Criteria";
		this.dtpPurchaseTo.Checked = false;
		this.dtpPurchaseTo.CustomFormat = "dd/MM/yyyy";
		this.dtpPurchaseTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpPurchaseTo;
		location = new System.Drawing.Point(302, 48);
		dateTimePicker.Location = location;
		this.dtpPurchaseTo.Name = "dtpPurchaseTo";
		this.dtpPurchaseTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpPurchaseTo;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker2.Size = size;
		this.dtpPurchaseTo.TabIndex = 14;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label = this.Label16;
		location = new System.Drawing.Point(266, 53);
		label.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label2 = this.Label16;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.Label16.TabIndex = 7;
		this.Label16.Text = "To";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label20;
		location = new System.Drawing.Point(94, 51);
		label3.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label4 = this.Label20;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label20.TabIndex = 6;
		this.Label20.Text = "From";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label21;
		location = new System.Drawing.Point(266, 27);
		label5.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label6 = this.Label21;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label21.TabIndex = 5;
		this.Label21.Text = "AND";
		System.Windows.Forms.TextBox textBox = this.txtPurchaseTo;
		location = new System.Drawing.Point(302, 20);
		textBox.Location = location;
		this.txtPurchaseTo.Name = "txtPurchaseTo";
		this.txtPurchaseTo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox2 = this.txtPurchaseTo;
		size = new System.Drawing.Size(134, 20);
		textBox2.Size = size;
		this.txtPurchaseTo.TabIndex = 12;
		this.dtpPurchaseFrom.Checked = false;
		this.dtpPurchaseFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpPurchaseFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpPurchaseFrom;
		location = new System.Drawing.Point(126, 46);
		dateTimePicker3.Location = location;
		this.dtpPurchaseFrom.Name = "dtpPurchaseFrom";
		this.dtpPurchaseFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpPurchaseFrom;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker4.Size = size;
		this.dtpPurchaseFrom.TabIndex = 13;
		System.Windows.Forms.TextBox textBox3 = this.txtPurchaseFrom;
		location = new System.Drawing.Point(126, 20);
		textBox3.Location = location;
		this.txtPurchaseFrom.Name = "txtPurchaseFrom";
		this.txtPurchaseFrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox4 = this.txtPurchaseFrom;
		size = new System.Drawing.Size(134, 20);
		textBox4.Size = size;
		this.txtPurchaseFrom.TabIndex = 11;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label22;
		location = new System.Drawing.Point(10, 51);
		label7.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label8 = this.Label22;
		size = new System.Drawing.Size(78, 13);
		label8.Size = size;
		this.Label22.TabIndex = 1;
		this.Label22.Text = "Purchase Date";
		this.lblPurchasebetween.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblPurchasebetween;
		location = new System.Drawing.Point(10, 27);
		label9.Location = location;
		this.lblPurchasebetween.Name = "lblPurchasebetween";
		System.Windows.Forms.Label label10 = this.lblPurchasebetween;
		size = new System.Drawing.Size(97, 13);
		label10.Size = size;
		this.lblPurchasebetween.TabIndex = 0;
		this.lblPurchasebetween.Text = "Purchase Between";
		System.Windows.Forms.TextBox textBox5 = this.txtSearchCustAdd;
		location = new System.Drawing.Point(118, 45);
		textBox5.Location = location;
		this.txtSearchCustAdd.MaxLength = 250;
		this.txtSearchCustAdd.Name = "txtSearchCustAdd";
		System.Windows.Forms.TextBox textBox6 = this.txtSearchCustAdd;
		size = new System.Drawing.Size(396, 20);
		textBox6.Size = size;
		this.txtSearchCustAdd.TabIndex = 2;
		this.txtSearchCustAdd.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblSearchCustAdd;
		location = new System.Drawing.Point(10, 48);
		label11.Location = location;
		this.lblSearchCustAdd.Name = "lblSearchCustAdd";
		System.Windows.Forms.Label label12 = this.lblSearchCustAdd;
		size = new System.Drawing.Size(104, 15);
		label12.Size = size;
		this.lblSearchCustAdd.TabIndex = 12;
		this.lblSearchCustAdd.Text = "Customer Address";
		this.grpdates.Controls.Add(this.chkDates);
		this.grpdates.Controls.Add(this.dtpSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchStartDate);
		this.grpdates.Controls.Add(this.lblSearchEndDate);
		this.grpdates.Controls.Add(this.dtpSearchEndDate);
		System.Windows.Forms.GroupBox groupBox9 = this.grpdates;
		location = new System.Drawing.Point(304, 70);
		groupBox9.Location = location;
		this.grpdates.Name = "grpdates";
		System.Windows.Forms.GroupBox groupBox10 = this.grpdates;
		size = new System.Drawing.Size(210, 83);
		groupBox10.Size = size;
		this.grpdates.TabIndex = 10;
		this.grpdates.TabStop = false;
		this.chkDates.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDates;
		location = new System.Drawing.Point(4, -1);
		checkBox3.Location = location;
		this.chkDates.Name = "chkDates";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDates;
		size = new System.Drawing.Size(122, 17);
		checkBox4.Size = size;
		this.chkDates.TabIndex = 7;
		this.chkDates.Text = "Include Date Range";
		this.chkDates.UseVisualStyleBackColor = true;
		this.dtpSearchStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpSearchStartDate;
		location = new System.Drawing.Point(99, 21);
		dateTimePicker5.Location = location;
		this.dtpSearchStartDate.Name = "dtpSearchStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpSearchStartDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtpSearchStartDate.TabIndex = 8;
		System.Windows.Forms.Label label13 = this.lblSearchStartDate;
		location = new System.Drawing.Point(26, 24);
		label13.Location = location;
		this.lblSearchStartDate.Name = "lblSearchStartDate";
		System.Windows.Forms.Label label14 = this.lblSearchStartDate;
		size = new System.Drawing.Size(67, 15);
		label14.Size = size;
		this.lblSearchStartDate.TabIndex = 1;
		this.lblSearchStartDate.Text = "Start Date";
		System.Windows.Forms.Label label15 = this.lblSearchEndDate;
		location = new System.Drawing.Point(26, 49);
		label15.Location = location;
		this.lblSearchEndDate.Name = "lblSearchEndDate";
		System.Windows.Forms.Label label16 = this.lblSearchEndDate;
		size = new System.Drawing.Size(68, 15);
		label16.Size = size;
		this.lblSearchEndDate.TabIndex = 3;
		this.lblSearchEndDate.Text = "End Date";
		this.dtpSearchEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpSearchEndDate;
		location = new System.Drawing.Point(99, 46);
		dateTimePicker7.Location = location;
		this.dtpSearchEndDate.Name = "dtpSearchEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpSearchEndDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker8.Size = size;
		this.dtpSearchEndDate.TabIndex = 9;
		System.Windows.Forms.TextBox textBox7 = this.txtSearchSpouseName;
		location = new System.Drawing.Point(118, 71);
		textBox7.Location = location;
		this.txtSearchSpouseName.MaxLength = 15;
		this.txtSearchSpouseName.Name = "txtSearchSpouseName";
		System.Windows.Forms.TextBox textBox8 = this.txtSearchSpouseName;
		size = new System.Drawing.Size(161, 20);
		textBox8.Size = size;
		this.txtSearchSpouseName.TabIndex = 3;
		this.txtSearchSpouseName.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblSearchSpouseName;
		location = new System.Drawing.Point(10, 74);
		label17.Location = location;
		this.lblSearchSpouseName.Name = "lblSearchSpouseName";
		System.Windows.Forms.Label label18 = this.lblSearchSpouseName;
		size = new System.Drawing.Size(104, 15);
		label18.Size = size;
		this.lblSearchSpouseName.TabIndex = 2;
		this.lblSearchSpouseName.Text = "Spouse Name";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(402, 159);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(112, 26);
		button2.Size = size;
		this.btnSearch.TabIndex = 10;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = " Search Customer";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox9 = this.txtSearchMobilePhone;
		location = new System.Drawing.Point(118, 149);
		textBox9.Location = location;
		this.txtSearchMobilePhone.MaxLength = 15;
		this.txtSearchMobilePhone.Name = "txtSearchMobilePhone";
		System.Windows.Forms.TextBox textBox10 = this.txtSearchMobilePhone;
		size = new System.Drawing.Size(161, 20);
		textBox10.Size = size;
		this.txtSearchMobilePhone.TabIndex = 6;
		this.txtSearchMobilePhone.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.lblSearchMobile;
		location = new System.Drawing.Point(10, 152);
		label19.Location = location;
		this.lblSearchMobile.Name = "lblSearchMobile";
		System.Windows.Forms.Label label20 = this.lblSearchMobile;
		size = new System.Drawing.Size(73, 15);
		label20.Size = size;
		this.lblSearchMobile.TabIndex = 8;
		this.lblSearchMobile.Text = "Mobile";
		System.Windows.Forms.TextBox textBox11 = this.txtSearchPhoneOff;
		location = new System.Drawing.Point(118, 123);
		textBox11.Location = location;
		this.txtSearchPhoneOff.MaxLength = 15;
		this.txtSearchPhoneOff.Name = "txtSearchPhoneOff";
		System.Windows.Forms.TextBox textBox12 = this.txtSearchPhoneOff;
		size = new System.Drawing.Size(161, 20);
		textBox12.Size = size;
		this.txtSearchPhoneOff.TabIndex = 5;
		this.txtSearchPhoneOff.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblSeacrhPhoneOff;
		location = new System.Drawing.Point(10, 126);
		label21.Location = location;
		this.lblSeacrhPhoneOff.Name = "lblSeacrhPhoneOff";
		System.Windows.Forms.Label label22 = this.lblSeacrhPhoneOff;
		size = new System.Drawing.Size(82, 15);
		label22.Size = size;
		this.lblSeacrhPhoneOff.TabIndex = 6;
		this.lblSeacrhPhoneOff.Text = "Phone Office";
		System.Windows.Forms.TextBox textBox13 = this.txtSearchPhoneRes;
		location = new System.Drawing.Point(118, 97);
		textBox13.Location = location;
		this.txtSearchPhoneRes.MaxLength = 15;
		this.txtSearchPhoneRes.Name = "txtSearchPhoneRes";
		System.Windows.Forms.TextBox textBox14 = this.txtSearchPhoneRes;
		size = new System.Drawing.Size(161, 20);
		textBox14.Size = size;
		this.txtSearchPhoneRes.TabIndex = 4;
		this.txtSearchPhoneRes.Tag = "IsRequired";
		System.Windows.Forms.Label label23 = this.lblSearchPhoneRes;
		location = new System.Drawing.Point(10, 100);
		label23.Location = location;
		this.lblSearchPhoneRes.Name = "lblSearchPhoneRes";
		System.Windows.Forms.Label label24 = this.lblSearchPhoneRes;
		size = new System.Drawing.Size(82, 15);
		label24.Size = size;
		this.lblSearchPhoneRes.TabIndex = 4;
		this.lblSearchPhoneRes.Text = "Phone Res.";
		System.Windows.Forms.TextBox textBox15 = this.txtSearchCustomerName;
		location = new System.Drawing.Point(118, 20);
		textBox15.Location = location;
		this.txtSearchCustomerName.MaxLength = 250;
		this.txtSearchCustomerName.Name = "txtSearchCustomerName";
		System.Windows.Forms.TextBox textBox16 = this.txtSearchCustomerName;
		size = new System.Drawing.Size(396, 20);
		textBox16.Size = size;
		this.txtSearchCustomerName.TabIndex = 1;
		this.txtSearchCustomerName.Tag = "IsRequired";
		System.Windows.Forms.Label label25 = this.lblCustomerSearchName;
		location = new System.Drawing.Point(10, 23);
		label25.Location = location;
		this.lblCustomerSearchName.Name = "lblCustomerSearchName";
		System.Windows.Forms.Label label26 = this.lblCustomerSearchName;
		size = new System.Drawing.Size(104, 15);
		label26.Size = size;
		this.lblCustomerSearchName.TabIndex = 0;
		this.lblCustomerSearchName.Text = "Customer Name";
		this.GroupBox1.Controls.Add(this.grdAllRecord);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(4, 243);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(1011, 281);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 9;
		this.GroupBox1.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecord.EmptyRows = true;
		this.grdAllRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecord.GroupByBoxVisible = false;
		this.grdAllRecord.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecord;
		location = new System.Drawing.Point(0, 43);
		gridEX3.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		this.grdAllRecord.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecord;
		size = new System.Drawing.Size(999, 237);
		gridEX4.Size = size;
		this.grdAllRecord.TabIndex = 4;
		this.grdAllRecord.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecord.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecord;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.Panel1.Controls.Add(this.btnExportPhn);
		this.Panel1.Controls.Add(this.btnExportEmails);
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
		location = new System.Drawing.Point(4, 544);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button3 = this.btnExportPhn;
		location = new System.Drawing.Point(729, 2);
		button3.Location = location;
		this.btnExportPhn.Name = "btnExportPhn";
		System.Windows.Forms.Button button4 = this.btnExportPhn;
		size = new System.Drawing.Size(112, 44);
		button4.Size = size;
		this.btnExportPhn.TabIndex = 14;
		this.btnExportPhn.Tag = "HideText";
		this.btnExportPhn.Text = "Export Mobile Number";
		this.btnExportPhn.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExportEmails;
		location = new System.Drawing.Point(847, 2);
		button5.Location = location;
		this.btnExportEmails.Name = "btnExportEmails";
		System.Windows.Forms.Button button6 = this.btnExportEmails;
		size = new System.Drawing.Size(112, 44);
		button6.Size = size;
		this.btnExportEmails.TabIndex = 13;
		this.btnExportEmails.Tag = "HideText";
		this.btnExportEmails.Text = "Export Emails";
		this.btnExportEmails.UseVisualStyleBackColor = true;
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
		this.GridEXExporter1.IncludeChildTables = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabExportCustmr);
		this.KeyPreview = true;
		this.Name = "frmExportCustomerInfo";
		this.Text = "Export Customer Info";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabExportCustmr.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.grpSeacrhCriteria.ResumeLayout(false);
		this.grpSeacrhCriteria.PerformLayout();
		this.grpFilterCritaria.ResumeLayout(false);
		this.grpFilterCritaria.PerformLayout();
		this.grpdates.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecord.TotalRow = InheritableBoolean.False;
			grdAllRecord.RootTable.Columns[0].FormatString = "";
			grdAllRecord.RootTable.Columns[6].FormatString = "";
			grdAllRecord.RootTable.Columns[2].FormatString = "";
			grdAllRecord.RootTable.Columns[7].FormatString = "";
			grdAllRecord.RootTable.Columns[8].FormatString = "";
			grdAllRecord.RootTable.Columns[9].FormatString = "";
			grdAllRecord.RootTable.Columns[17].FormatString = "";
			grdAllRecord.RootTable.Columns[18].FormatString = "";
			grdAllRecord.RootTable.Columns[26].FormatString = "";
			grdAllRecord.RootTable.Columns[18].FormatString = "";
			grdAllRecord.RootTable.Columns[35].FormatString = "";
			grdAllRecord.RootTable.Columns[36].FormatString = "";
			grdAllRecord.RootTable.Columns[38].FormatString = "";
			grdAllRecord.RootTable.Columns[39].FormatString = "";
			grdAllRecord.RootTable.Columns[0].Visible = false;
			grdAllRecord.RootTable.Columns[6].Visible = false;
			grdAllRecord.RootTable.Columns[2].Visible = true;
			grdAllRecord.RootTable.Columns[2].TextAlignment = TextAlignment.Center;
			grdAllRecord.RootTable.Columns[1].Visible = false;
			grdAllRecord.RootTable.Columns[7].Visible = false;
			grdAllRecord.RootTable.Columns[8].Visible = false;
			grdAllRecord.RootTable.Columns[9].Visible = false;
			grdAllRecord.RootTable.Columns[17].Visible = false;
			grdAllRecord.RootTable.Columns[18].Visible = false;
			grdAllRecord.RootTable.Columns[26].Visible = false;
			grdAllRecord.RootTable.Columns[18].Visible = false;
			grdAllRecord.RootTable.Columns[35].Visible = false;
			grdAllRecord.RootTable.Columns[36].Visible = false;
			grdAllRecord.RootTable.Columns[38].Visible = false;
			grdAllRecord.RootTable.Columns[39].Visible = false;
			grdAllRecord.RootTable.Columns[12].Visible = false;
			grdAllRecord.RootTable.Columns[14].Visible = false;
			grdAllRecord.RootTable.Columns[15].Visible = false;
			grdAllRecord.RootTable.Columns[15].Visible = false;
			grdAllRecord.RootTable.Columns[16].Visible = false;
			grdAllRecord.RootTable.Columns[19].Visible = false;
			grdAllRecord.RootTable.Columns[20].Visible = false;
			grdAllRecord.RootTable.Columns[24].Visible = false;
			grdAllRecord.RootTable.Columns[25].Visible = false;
			grdAllRecord.RootTable.Columns[27].Visible = false;
			grdAllRecord.RootTable.Columns[28].Visible = false;
			grdAllRecord.RootTable.Columns[29].Visible = false;
			grdAllRecord.RootTable.Columns[30].Visible = false;
			grdAllRecord.RootTable.Columns[31].Visible = false;
			grdAllRecord.RootTable.Columns[32].Visible = false;
			grdAllRecord.RootTable.Columns[34].Visible = false;
			grdAllRecord.RootTable.Columns[35].Visible = false;
			grdAllRecord.RootTable.Columns[38].Visible = false;
			grdAllRecord.RootTable.Columns[39].Visible = false;
			grdAllRecord.RootTable.Columns[33].Visible = false;
			grdAllRecord.RootTable.Columns[13].Visible = false;
			grdAllRecord.RootTable.Columns[2].Width = 110;
			grdAllRecord.RootTable.Columns[3].Width = 70;
			grdAllRecord.RootTable.Columns[37].Width = 140;
			grdAllRecord.RootTable.Columns[4].Width = 200;
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableMemberInfoNew"), "True", TextCompare: false) == 0)
			{
				grdAllRecord.RootTable.Columns[5].Visible = false;
			}
			else
			{
				grdAllRecord.RootTable.Columns[5].Width = 180;
			}
			grdAllRecord.RootTable.Columns[10].Width = 110;
			grdAllRecord.RootTable.Columns[33].Width = 110;
			grdAllRecord.RootTable.Columns[21].Width = 80;
			grdAllRecord.RootTable.Columns[22].Width = 80;
			grdAllRecord.RootTable.Columns[23].Width = 80;
			grdAllRecord.RootTable.Columns[40].Width = 100;
			grdAllRecord.RootTable.Columns[41].Width = 100;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmMembershipInfo.ToString() + "' AND [Control Name] like 'grdAllRecord%'");
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecord.Name, grdAllRecord);
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
			string empty = string.Empty;
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				empty = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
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
				grdAllRecords.Enabled = false;
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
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
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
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
		try
		{
			string text = "";
			string text2 = "";
			if (dtpPurchaseFrom.Checked & !dtpPurchaseTo.Checked)
			{
				if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null AND dbo.tblSales.sale_date >= '" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "' Group By dbo.tblSales.member_id , dbo.tblSales.shop_id ";
				}
			}
			else if (dtpPurchaseTo.Checked & !dtpPurchaseFrom.Checked)
			{
				if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null AND dbo.tblSales.sale_date >= '" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "' Group By dbo.tblSales.member_id , dbo.tblSales.shop_id  ";
				}
			}
			else if ((dtpPurchaseFrom.Checked & dtpPurchaseTo.Checked) && Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
			{
				text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null AND dbo.tblSales.sale_date BETWEEN '" + dtpPurchaseFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpPurchaseTo.Value.ToString("yyyy-MM-dd") + "' Group By dbo.tblSales.member_id , dbo.tblSales.shop_id ";
			}
			if (Operators.CompareString(Strings.Trim(txtPurchaseFrom.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null Group By dbo.tblSales.member_id , dbo.tblSales.shop_id Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) >= " + txtPurchaseFrom.Text + "";
				}
				else if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = text2 + " Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) >= " + txtPurchaseFrom.Text + "";
				}
			}
			else if (Operators.CompareString(Strings.Trim(txtPurchaseTo.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null Group By dbo.tblSales.member_id , dbo.tblSales.shop_id Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) <= " + txtPurchaseTo.Text + "";
				}
				else if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = text2 + " Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) <= " + txtPurchaseTo.Text + "";
				}
			}
			else if ((Operators.CompareString(Strings.Trim(txtPurchaseFrom.Text).ToString(), string.Empty, TextCompare: false) != 0) & (Operators.CompareString(Strings.Trim(txtPurchaseTo.Text).ToString(), string.Empty, TextCompare: false) != 0))
			{
				if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "inner join ( SELECT     dbo.tblSales.member_id , dbo.tblSales.shop_id, SUM(dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price) AS amount FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id WHERE member_id is not Null Group By dbo.tblSales.member_id , dbo.tblSales.shop_id Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) BETWEEN " + txtPurchaseFrom.Text + " AND " + txtPurchaseTo.Text + "";
				}
				else if (Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = text2 + " Having SUM(tblSalesLineItems.Unit_price * tblSalesLineItems.qty) BETWEEN " + txtPurchaseFrom.Text + " AND " + txtPurchaseTo.Text + "";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchCustomerName.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + " tblMemberInfo.member_name like '%" + txtSearchCustomerName.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.member_name like '%" + txtSearchCustomerName.Text + "%'";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchSpouseName.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.Spouse_name like '%" + txtSearchSpouseName.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.Spouse_name like '%" + txtSearchSpouseName.Text + "%'";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchCustAdd.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.Cust_address like '%" + txtSearchCustAdd.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.Cust_address like '%" + txtSearchCustAdd.Text + "%'";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchPhoneRes.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Res like '%" + txtSearchPhoneRes.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Res like '%" + txtSearchPhoneRes.Text + "%'";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchPhoneOff.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Off like '%" + txtSearchPhoneOff.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Off like '%" + txtSearchPhoneOff.Text + "%'";
				}
			}
			if (Operators.CompareString(Strings.Trim(txtSearchMobilePhone.Text).ToString(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.phone_Mobile like '%" + txtSearchMobilePhone.Text + "%'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + " AND tblMemberInfo.phone_Mobile like '%" + txtSearchMobilePhone.Text + "%'";
				}
			}
			if (chkDates.Checked)
			{
				if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
				{
					text = text + "tblMemberInfo.start_date >='" + dtpSearchStartDate.Value.ToString("yyyy/MM/dd") + "' and tblMemberInfo.expiry_date<='" + Conversions.ToString(dtpSearchEndDate.Value) + "'";
				}
				else if (Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
				{
					text = text + "AND (tblMemberInfo.start_date >='" + dtpSearchStartDate.Value.ToString("yyyy/MM/dd") + "' and tblMemberInfo.expiry_date<='" + Conversions.ToString(dtpSearchEndDate.Value) + "')";
				}
			}
			if ((chkOnlyShopCustomer.Enabled && chkOnlyShopCustomer.Checked) ? true : false)
			{
				text = ((Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) : (text + " tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) ? true : false)
			{
				text = ((Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0) ? (text + " and tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) : (text + " tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)));
			}
			if (text.Trim().Length > 0)
			{
				text = " where " + text;
			}
			if (text.Trim().Length < 1 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) ? true : false))
			{
				text = " Where tblMemberInfo.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			DataTable allCustomerToExport = new CustomerDAL().GetAllCustomerToExport(text, text2);
			grdAllRecord.DataSource = allCustomerToExport;
			grdAllRecord.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddCustomersListToHashTable();
			ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
		try
		{
			ActiveControl = txtSearchCustomerName;
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnFirst.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExportEmails_Click(object sender, EventArgs e)
	{
		try
		{
			GridEX gridEX = new GridEX();
			gridEX.DataSource = null;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = (DataTable)grdAllRecord.DataSource;
			dataTable.Columns.Add(dataTable2.Columns[20].ColumnName, typeof(string));
			dataTable.Merge(dataTable2, preserveChanges: true, MissingSchemaAction.Ignore);
			gridEX.DataSource = dataTable;
			gridEX.RetrieveStructure();
			int recordCount = gridEX.RecordCount;
			if (gridEX.RowCount <= 0)
			{
				Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.AddExtension = true;
			saveFileDialog.DefaultExt = ".xls";
			saveFileDialog.Filter = "Excel Files|*.xls";
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			string fileName = saveFileDialog.FileName;
			if (fileName.Length <= 0)
			{
				return;
			}
			FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);
			try
			{
				Cursor = Cursors.WaitCursor;
				GridEXExporter1.GridEX = gridEX;
				GridEXExporter1.Export(fileStream);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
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
				GridEXExporter1.Dispose();
				fileStream.Flush();
				fileStream.Close();
				Cursor = Cursors.Default;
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

	private void btnExportPhn_Click(object sender, EventArgs e)
	{
		try
		{
			GridEX gridEX = new GridEX();
			gridEX.DataSource = null;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = (DataTable)grdAllRecord.DataSource;
			dataTable.Columns.Add(dataTable2.Columns[23].ColumnName, typeof(string));
			dataTable.Merge(dataTable2, preserveChanges: true, MissingSchemaAction.Ignore);
			gridEX.DataSource = dataTable;
			gridEX.RetrieveStructure();
			int recordCount = gridEX.RecordCount;
			if (gridEX.RowCount <= 0)
			{
				Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.AddExtension = true;
			saveFileDialog.DefaultExt = ".xls";
			saveFileDialog.Filter = "Excel Files|*.xls";
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			string fileName = saveFileDialog.FileName;
			if (fileName.Length <= 0)
			{
				return;
			}
			FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);
			try
			{
				Cursor = Cursors.WaitCursor;
				GridEXExporter1.GridEX = gridEX;
				GridEXExporter1.Export(fileStream);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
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
				GridEXExporter1.Dispose();
				fileStream.Flush();
				fileStream.Close();
				Cursor = Cursors.Default;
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

	private void frmExportCustomerInfo_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmExportCustomerInfo_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			ReSetControls();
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
			btnSearch_Click(null, null);
		}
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
