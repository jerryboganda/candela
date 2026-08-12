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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerClaims : Form, IGeneral
{
	private enum EnumGridMain
	{
		ERF_ID,
		Member_ID,
		Shop_ID,
		Shop_Name,
		CCF_NO,
		Member_Code,
		Member_Name,
		CCF_Issue_Date,
		Comments
	}

	private enum EnumProductCols
	{
		Product_Code,
		Product_Name,
		Comments,
		Product_ID,
		ERF_ITEM_ID
	}

	private enum EnumNewProducts
	{
		Product_code,
		Product_name,
		Comments,
		Product_id,
		Delete
	}

	private enum EnumSearchProducts
	{
		erf_item_id,
		Product_item_id,
		Product_name,
		Product_code,
		Cust_comments,
		Pay_at_shop,
		disp_to_HO,
		Rec_at_ho,
		Decided_at_ho,
		sent_to_shop,
		Recv_at_shop,
		close_at_shop,
		Time_bareed,
		Vaerified_at_ho
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerClaims")]
	private TabControl _TabCustomerClaims;

	[AccessedThroughProperty("TabPageNewCustomerClaims")]
	private TabPage _TabPageNewCustomerClaims;

	[AccessedThroughProperty("uictrlButtonPanels")]
	private Panel _uictrlButtonPanels;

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

	[AccessedThroughProperty("grdResult")]
	private GroupBox _grdResult;

	[AccessedThroughProperty("Ui_grdNewERF")]
	private GridEX _Ui_grdNewERF;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Ui_txtNewErfIssueDate")]
	private DateTimePicker _Ui_txtNewErfIssueDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblCCFNo")]
	private Label _lblCCFNo;

	[AccessedThroughProperty("Ui_txtNewErfNo")]
	private TextBox _Ui_txtNewErfNo;

	[AccessedThroughProperty("Ui_txtNewErfInvoiceNo")]
	private TextBox _Ui_txtNewErfInvoiceNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Ui_txtNewErfMemberName")]
	private TextBox _Ui_txtNewErfMemberName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Ui_txtErfComments")]
	private TextBox _Ui_txtErfComments;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TabPageCCFSearch")]
	private TabPage _TabPageCCFSearch;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Ui_txtERFNoSearchTo")]
	private TextBox _Ui_txtERFNoSearchTo;

	[AccessedThroughProperty("Ui_txtERFNoSarchFrom")]
	private TextBox _Ui_txtERFNoSarchFrom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Ui_txtFromDateSearch")]
	private DateTimePicker _Ui_txtFromDateSearch;

	[AccessedThroughProperty("Ui_txtToDateSearch")]
	private DateTimePicker _Ui_txtToDateSearch;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Ui_txtMemberNoSearch")]
	private uiCtrlCustomerCode _Ui_txtMemberNoSearch;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Ui_chkAllSearch")]
	private CheckBox _Ui_chkAllSearch;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Ui_optPendingCCF")]
	private RadioButton _Ui_optPendingCCF;

	[AccessedThroughProperty("Ui_optSelectedCCF")]
	private RadioButton _Ui_optSelectedCCF;

	[AccessedThroughProperty("Ui_lstSelectedCCF")]
	private uiListControl _Ui_lstSelectedCCF;

	[AccessedThroughProperty("Ui_cmdDetailSearch")]
	private Button _Ui_cmdDetailSearch;

	[AccessedThroughProperty("Ui_cmdReset")]
	private Button _Ui_cmdReset;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("ui_lstShops")]
	private uiListControl _ui_lstShops;

	[AccessedThroughProperty("TabSearchResults")]
	private TabPage _TabSearchResults;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Ui_grdErfProducts")]
	private GridEX _Ui_grdErfProducts;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Ui_grdERF")]
	private GridEX _Ui_grdERF;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabCCFProcessing")]
	private TabPage _TabCCFProcessing;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("Ui_cmdDispatchToHO")]
	private Button _Ui_cmdDispatchToHO;

	[AccessedThroughProperty("Ui_cmdPayAtShop")]
	private Button _Ui_cmdPayAtShop;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("Ui_cmdVerify")]
	private Button _Ui_cmdVerify;

	[AccessedThroughProperty("Ui_cmdSendToShop")]
	private Button _Ui_cmdSendToShop;

	[AccessedThroughProperty("Ui_cmdDecidedAtHO")]
	private Button _Ui_cmdDecidedAtHO;

	[AccessedThroughProperty("Ui_cmdReceiveAtHO")]
	private Button _Ui_cmdReceiveAtHO;

	[AccessedThroughProperty("Ui_cmdTimeBarred")]
	private Button _Ui_cmdTimeBarred;

	[AccessedThroughProperty("Ui_cmdCloseERF")]
	private Button _Ui_cmdCloseERF;

	[AccessedThroughProperty("Ui_cmdReceiveFromHO")]
	private Button _Ui_cmdReceiveFromHO;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Ui_txtShopComm")]
	private TextBox _Ui_txtShopComm;

	[AccessedThroughProperty("Ui_txtProductCode")]
	private TextBox _Ui_txtProductCode;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Ui_txtCustomerComm")]
	private TextBox _Ui_txtCustomerComm;

	[AccessedThroughProperty("Ui_txtProductName")]
	private TextBox _Ui_txtProductName;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Ui_lblMemberPhone")]
	private TextBox _Ui_lblMemberPhone;

	[AccessedThroughProperty("Ui_lblMemberAddress")]
	private TextBox _Ui_lblMemberAddress;

	[AccessedThroughProperty("Ui_lblMemberName")]
	private TextBox _Ui_lblMemberName;

	[AccessedThroughProperty("Ui_lblMemberCode")]
	private TextBox _Ui_lblMemberCode;

	[AccessedThroughProperty("Ui_lblStatus")]
	private TextBox _Ui_lblStatus;

	[AccessedThroughProperty("Ui_lblIssueDate")]
	private TextBox _Ui_lblIssueDate;

	[AccessedThroughProperty("Ui_lblErfNo")]
	private TextBox _Ui_lblErfNo;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Ui_txtHoVerifyDate")]
	private TextBox _Ui_txtHoVerifyDate;

	[AccessedThroughProperty("Ui_txtHoVerifyComm")]
	private TextBox _Ui_txtHoVerifyComm;

	[AccessedThroughProperty("Ui_txtHoDecisionComm")]
	private TextBox _Ui_txtHoDecisionComm;

	[AccessedThroughProperty("Ui_txtHoSendBkToShopDate")]
	private TextBox _Ui_txtHoSendBkToShopDate;

	[AccessedThroughProperty("Ui_txtHoDecisionDate")]
	private TextBox _Ui_txtHoDecisionDate;

	[AccessedThroughProperty("Ui_txtHoReceiveDate")]
	private TextBox _Ui_txtHoReceiveDate;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Ui_txtCloseErfComm")]
	private TextBox _Ui_txtCloseErfComm;

	[AccessedThroughProperty("Ui_txtCloseErfDate")]
	private TextBox _Ui_txtCloseErfDate;

	[AccessedThroughProperty("Ui_txtDispatchToHoDate")]
	private TextBox _Ui_txtDispatchToHoDate;

	[AccessedThroughProperty("Ui_txtTimeBarredComm")]
	private TextBox _Ui_txtTimeBarredComm;

	[AccessedThroughProperty("Ui_txtTimeBarredDate")]
	private TextBox _Ui_txtTimeBarredDate;

	[AccessedThroughProperty("Ui_txtReceiveFromHoDate")]
	private TextBox _Ui_txtReceiveFromHoDate;

	[AccessedThroughProperty("Ui_txtPayAtShopComm")]
	private TextBox _Ui_txtPayAtShopComm;

	[AccessedThroughProperty("Ui_txtPayAtShopDate")]
	private TextBox _Ui_txtPayAtShopDate;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Ui_txtMemberPercent")]
	private TextBox _Ui_txtMemberPercent;

	[AccessedThroughProperty("Ui_txtDiscount")]
	private TextBox _Ui_txtDiscount;

	[AccessedThroughProperty("Ui_txtCurrentPrice")]
	private TextBox _Ui_txtCurrentPrice;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("Ui_txtComments")]
	private TextBox _Ui_txtComments;

	[AccessedThroughProperty("Ui_txtDate")]
	private DateTimePicker _Ui_txtDate;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("Ui_txtNetPrice")]
	private TextBox _Ui_txtNetPrice;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("Ui_optRejectedByHO")]
	private RadioButton _Ui_optRejectedByHO;

	[AccessedThroughProperty("Ui_optAcceptedByHOPayBack")]
	private RadioButton _Ui_optAcceptedByHOPayBack;

	[AccessedThroughProperty("Ui_optAcceptedByHOAlter")]
	private RadioButton _Ui_optAcceptedByHOAlter;

	[AccessedThroughProperty("Ui_optAcceptedByShop")]
	private RadioButton _Ui_optAcceptedByShop;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("Ui_txtMember")]
	private uiCtrlCustomerCode _Ui_txtMember;

	[AccessedThroughProperty("Ui_txtNewErfMemberID")]
	private TextBox _Ui_txtNewErfMemberID;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Ui_txtNewErfMemberPhone")]
	private TextBox _Ui_txtNewErfMemberPhone;

	private NameValueCollection mobjControlList;

	private string strSelectedCCF;

	private string strShops;

	private CustomerClaimsModel mobjModel;

	private DataTable mobjDTProducts;

	private ActivityLog mobjAct;

	private SMSConfigurationDAL objdall;

	internal virtual TabControl TabCustomerClaims
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerClaims;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabCustomerClaims_Selecting;
			EventHandler value3 = TabCCFProcessing_Click;
			if (_TabCustomerClaims != null)
			{
				_TabCustomerClaims.Selecting -= value2;
				_TabCustomerClaims.Click -= value3;
			}
			_TabCustomerClaims = value;
			if (_TabCustomerClaims != null)
			{
				_TabCustomerClaims.Selecting += value2;
				_TabCustomerClaims.Click += value3;
			}
		}
	}

	internal virtual TabPage TabPageNewCustomerClaims
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageNewCustomerClaims;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageNewCustomerClaims = value;
		}
	}

	internal virtual Panel uictrlButtonPanels
	{
		[DebuggerNonUserCode]
		get
		{
			return _uictrlButtonPanels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uictrlButtonPanels = value;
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
			_btnNew = value;
		}
	}

	internal virtual GroupBox grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
		}
	}

	internal virtual GridEX Ui_grdNewERF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_grdNewERF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = Ui_grdNewERF_ColumnButtonClick;
			if (_Ui_grdNewERF != null)
			{
				_Ui_grdNewERF.ColumnButtonClick -= value2;
			}
			_Ui_grdNewERF = value;
			if (_Ui_grdNewERF != null)
			{
				_Ui_grdNewERF.ColumnButtonClick += value2;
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

	internal virtual DateTimePicker Ui_txtNewErfIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfIssueDate = value;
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

	internal virtual Label lblCCFNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCCFNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCCFNo = value;
		}
	}

	internal virtual TextBox Ui_txtNewErfNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfNo = value;
		}
	}

	internal virtual TextBox Ui_txtNewErfInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfInvoiceNo = value;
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

	internal virtual TextBox Ui_txtNewErfMemberName
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfMemberName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfMemberName = value;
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

	internal virtual TextBox Ui_txtErfComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtErfComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtErfComments = value;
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

	internal virtual TabPage TabPageCCFSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageCCFSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageCCFSearch = value;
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

	internal virtual TextBox Ui_txtERFNoSearchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtERFNoSearchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_txtERFNoSearchTo_LostFocus;
			if (_Ui_txtERFNoSearchTo != null)
			{
				_Ui_txtERFNoSearchTo.LostFocus -= value2;
			}
			_Ui_txtERFNoSearchTo = value;
			if (_Ui_txtERFNoSearchTo != null)
			{
				_Ui_txtERFNoSearchTo.LostFocus += value2;
			}
		}
	}

	internal virtual TextBox Ui_txtERFNoSarchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtERFNoSarchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_txtERFNoSarchFrom_LostFocus;
			if (_Ui_txtERFNoSarchFrom != null)
			{
				_Ui_txtERFNoSarchFrom.LostFocus -= value2;
			}
			_Ui_txtERFNoSarchFrom = value;
			if (_Ui_txtERFNoSarchFrom != null)
			{
				_Ui_txtERFNoSarchFrom.LostFocus += value2;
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

	internal virtual DateTimePicker Ui_txtFromDateSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtFromDateSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtFromDateSearch = value;
		}
	}

	internal virtual DateTimePicker Ui_txtToDateSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtToDateSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtToDateSearch = value;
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

	internal virtual uiCtrlCustomerCode Ui_txtMemberNoSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtMemberNoSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtMemberNoSearch = value;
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

	internal virtual CheckBox Ui_chkAllSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_chkAllSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_chkAllSearch_CheckedChanged;
			if (_Ui_chkAllSearch != null)
			{
				_Ui_chkAllSearch.CheckedChanged -= value2;
			}
			_Ui_chkAllSearch = value;
			if (_Ui_chkAllSearch != null)
			{
				_Ui_chkAllSearch.CheckedChanged += value2;
			}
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

	internal virtual RadioButton Ui_optPendingCCF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optPendingCCF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_optPendingCCF_CheckedChanged;
			if (_Ui_optPendingCCF != null)
			{
				_Ui_optPendingCCF.CheckedChanged -= value2;
			}
			_Ui_optPendingCCF = value;
			if (_Ui_optPendingCCF != null)
			{
				_Ui_optPendingCCF.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton Ui_optSelectedCCF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optSelectedCCF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_optSelectedCCF_CheckedChanged;
			if (_Ui_optSelectedCCF != null)
			{
				_Ui_optSelectedCCF.CheckedChanged -= value2;
			}
			_Ui_optSelectedCCF = value;
			if (_Ui_optSelectedCCF != null)
			{
				_Ui_optSelectedCCF.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiListControl Ui_lstSelectedCCF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lstSelectedCCF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = Ui_lstSelectedCCF_SelectedIndexChaned;
			EventHandler value2 = Ui_lstSelectedCCF_Click;
			if (_Ui_lstSelectedCCF != null)
			{
				_Ui_lstSelectedCCF.SelectedIndexChaned -= obj;
				_Ui_lstSelectedCCF.Click -= value2;
			}
			_Ui_lstSelectedCCF = value;
			if (_Ui_lstSelectedCCF != null)
			{
				_Ui_lstSelectedCCF.SelectedIndexChaned += obj;
				_Ui_lstSelectedCCF.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdDetailSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdDetailSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdDetailSearch_Click;
			if (_Ui_cmdDetailSearch != null)
			{
				_Ui_cmdDetailSearch.Click -= value2;
			}
			_Ui_cmdDetailSearch = value;
			if (_Ui_cmdDetailSearch != null)
			{
				_Ui_cmdDetailSearch.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_cmdReset = value;
		}
	}

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
		}
	}

	internal virtual uiListControl ui_lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _ui_lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = ui_lstShops_SelectedIndexChaned;
			if (_ui_lstShops != null)
			{
				_ui_lstShops.SelectedIndexChaned -= obj;
			}
			_ui_lstShops = value;
			if (_ui_lstShops != null)
			{
				_ui_lstShops.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual TabPage TabSearchResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSearchResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSearchResults = value;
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

	internal virtual GridEX Ui_grdErfProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_grdErfProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = Ui_grdErfProducts_LoadingRow;
			if (_Ui_grdErfProducts != null)
			{
				_Ui_grdErfProducts.LoadingRow -= value2;
			}
			_Ui_grdErfProducts = value;
			if (_Ui_grdErfProducts != null)
			{
				_Ui_grdErfProducts.LoadingRow += value2;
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

	internal virtual GridEX Ui_grdERF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_grdERF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_grdERF_SelectionChanged;
			RowLoadEventHandler value3 = Ui_grdERF_LoadingRow;
			if (_Ui_grdERF != null)
			{
				_Ui_grdERF.SelectionChanged -= value2;
				_Ui_grdERF.LoadingRow -= value3;
			}
			_Ui_grdERF = value;
			if (_Ui_grdERF != null)
			{
				_Ui_grdERF.SelectionChanged += value2;
				_Ui_grdERF.LoadingRow += value3;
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

	internal virtual TabPage TabCCFProcessing
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCCFProcessing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCCFProcessing = value;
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

	internal virtual Button Ui_cmdDispatchToHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdDispatchToHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdDispatchToHO != null)
			{
				_Ui_cmdDispatchToHO.Click -= value2;
			}
			_Ui_cmdDispatchToHO = value;
			if (_Ui_cmdDispatchToHO != null)
			{
				_Ui_cmdDispatchToHO.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdPayAtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdPayAtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdPayAtShop != null)
			{
				_Ui_cmdPayAtShop.Click -= value2;
			}
			_Ui_cmdPayAtShop = value;
			if (_Ui_cmdPayAtShop != null)
			{
				_Ui_cmdPayAtShop.Click += value2;
			}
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

	internal virtual Button Ui_cmdVerify
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdVerify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdVerify != null)
			{
				_Ui_cmdVerify.Click -= value2;
			}
			_Ui_cmdVerify = value;
			if (_Ui_cmdVerify != null)
			{
				_Ui_cmdVerify.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdSendToShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdSendToShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdSendToShop != null)
			{
				_Ui_cmdSendToShop.Click -= value2;
			}
			_Ui_cmdSendToShop = value;
			if (_Ui_cmdSendToShop != null)
			{
				_Ui_cmdSendToShop.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdDecidedAtHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdDecidedAtHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdDecidedAtHO != null)
			{
				_Ui_cmdDecidedAtHO.Click -= value2;
			}
			_Ui_cmdDecidedAtHO = value;
			if (_Ui_cmdDecidedAtHO != null)
			{
				_Ui_cmdDecidedAtHO.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdReceiveAtHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdReceiveAtHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdReceiveAtHO != null)
			{
				_Ui_cmdReceiveAtHO.Click -= value2;
			}
			_Ui_cmdReceiveAtHO = value;
			if (_Ui_cmdReceiveAtHO != null)
			{
				_Ui_cmdReceiveAtHO.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdTimeBarred
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdTimeBarred;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdTimeBarred != null)
			{
				_Ui_cmdTimeBarred.Click -= value2;
			}
			_Ui_cmdTimeBarred = value;
			if (_Ui_cmdTimeBarred != null)
			{
				_Ui_cmdTimeBarred.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdCloseERF
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdCloseERF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdCloseERF != null)
			{
				_Ui_cmdCloseERF.Click -= value2;
			}
			_Ui_cmdCloseERF = value;
			if (_Ui_cmdCloseERF != null)
			{
				_Ui_cmdCloseERF.Click += value2;
			}
		}
	}

	internal virtual Button Ui_cmdReceiveFromHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_cmdReceiveFromHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Ui_cmdPayAtShop_Click;
			if (_Ui_cmdReceiveFromHO != null)
			{
				_Ui_cmdReceiveFromHO.Click -= value2;
			}
			_Ui_cmdReceiveFromHO = value;
			if (_Ui_cmdReceiveFromHO != null)
			{
				_Ui_cmdReceiveFromHO.Click += value2;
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

	internal virtual TextBox Ui_txtShopComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtShopComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtShopComm = value;
		}
	}

	internal virtual TextBox Ui_txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtProductCode = value;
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

	internal virtual TextBox Ui_txtCustomerComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtCustomerComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtCustomerComm = value;
		}
	}

	internal virtual TextBox Ui_txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtProductName = value;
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

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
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

	internal virtual TextBox Ui_lblMemberPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblMemberPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblMemberPhone = value;
		}
	}

	internal virtual TextBox Ui_lblMemberAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblMemberAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblMemberAddress = value;
		}
	}

	internal virtual TextBox Ui_lblMemberName
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblMemberName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblMemberName = value;
		}
	}

	internal virtual TextBox Ui_lblMemberCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblMemberCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblMemberCode = value;
		}
	}

	internal virtual TextBox Ui_lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblStatus = value;
		}
	}

	internal virtual TextBox Ui_lblIssueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblIssueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblIssueDate = value;
		}
	}

	internal virtual TextBox Ui_lblErfNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_lblErfNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_lblErfNo = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual TextBox Ui_txtHoVerifyDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoVerifyDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoVerifyDate = value;
		}
	}

	internal virtual TextBox Ui_txtHoVerifyComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoVerifyComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoVerifyComm = value;
		}
	}

	internal virtual TextBox Ui_txtHoDecisionComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoDecisionComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoDecisionComm = value;
		}
	}

	internal virtual TextBox Ui_txtHoSendBkToShopDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoSendBkToShopDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoSendBkToShopDate = value;
		}
	}

	internal virtual TextBox Ui_txtHoDecisionDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoDecisionDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoDecisionDate = value;
		}
	}

	internal virtual TextBox Ui_txtHoReceiveDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtHoReceiveDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtHoReceiveDate = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual TextBox Ui_txtCloseErfComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtCloseErfComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtCloseErfComm = value;
		}
	}

	internal virtual TextBox Ui_txtCloseErfDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtCloseErfDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtCloseErfDate = value;
		}
	}

	internal virtual TextBox Ui_txtDispatchToHoDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtDispatchToHoDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtDispatchToHoDate = value;
		}
	}

	internal virtual TextBox Ui_txtTimeBarredComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtTimeBarredComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtTimeBarredComm = value;
		}
	}

	internal virtual TextBox Ui_txtTimeBarredDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtTimeBarredDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtTimeBarredDate = value;
		}
	}

	internal virtual TextBox Ui_txtReceiveFromHoDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtReceiveFromHoDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtReceiveFromHoDate = value;
		}
	}

	internal virtual TextBox Ui_txtPayAtShopComm
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtPayAtShopComm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtPayAtShopComm = value;
		}
	}

	internal virtual TextBox Ui_txtPayAtShopDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtPayAtShopDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtPayAtShopDate = value;
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual TextBox Ui_txtMemberPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtMemberPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtMemberPercent = value;
		}
	}

	internal virtual TextBox Ui_txtDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtDiscount = value;
		}
	}

	internal virtual TextBox Ui_txtCurrentPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtCurrentPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtCurrentPrice = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual TextBox Ui_txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtComments = value;
		}
	}

	internal virtual DateTimePicker Ui_txtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtDate = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	internal virtual TextBox Ui_txtNetPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNetPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNetPrice = value;
		}
	}

	internal virtual Label Label47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label47 = value;
		}
	}

	internal virtual Label Label46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label46 = value;
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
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

	internal virtual RadioButton Ui_optRejectedByHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optRejectedByHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_optRejectedByHO = value;
		}
	}

	internal virtual RadioButton Ui_optAcceptedByHOPayBack
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optAcceptedByHOPayBack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_optAcceptedByHOPayBack = value;
		}
	}

	internal virtual RadioButton Ui_optAcceptedByHOAlter
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optAcceptedByHOAlter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_optAcceptedByHOAlter = value;
		}
	}

	internal virtual RadioButton Ui_optAcceptedByShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_optAcceptedByShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_optAcceptedByShop = value;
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

	internal virtual uiCtrlCustomerCode Ui_txtMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = Ui_txtMember_GetCustomer;
			if (_Ui_txtMember != null)
			{
				_Ui_txtMember.GetCustomer -= obj;
			}
			_Ui_txtMember = value;
			if (_Ui_txtMember != null)
			{
				_Ui_txtMember.GetCustomer += obj;
			}
		}
	}

	internal virtual TextBox Ui_txtNewErfMemberID
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfMemberID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfMemberID = value;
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

	internal virtual TextBox Ui_txtNewErfMemberPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _Ui_txtNewErfMemberPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Ui_txtNewErfMemberPhone = value;
		}
	}

	public frmCustomerClaims()
	{
		base.Activated += frmCustomerClaims_Activated;
		base.FormClosing += frmCustomerClaims_FormClosing;
		base.KeyDown += frmCustomerClaims_KeyDown;
		base.Load += frmCustomerClaims_Load;
		base.Resize += frmCustomerClaims_Resize;
		__ENCAddToList(this);
		mobjDTProducts = new DataTable();
		objdall = new SMSConfigurationDAL();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomerClaims));
		this.TabCustomerClaims = new System.Windows.Forms.TabControl();
		this.TabPageNewCustomerClaims = new System.Windows.Forms.TabPage();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.Label6 = new System.Windows.Forms.Label();
		this.Ui_grdNewERF = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Ui_txtNewErfMemberPhone = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Ui_txtMember = new Candela.uiCtrlCustomerCode();
		this.Ui_txtErfComments = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Ui_txtNewErfMemberName = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Ui_txtNewErfIssueDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.Ui_txtNewErfInvoiceNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Ui_txtNewErfNo = new System.Windows.Forms.TextBox();
		this.lblCCFNo = new System.Windows.Forms.Label();
		this.Ui_txtNewErfMemberID = new System.Windows.Forms.TextBox();
		this.TabPageCCFSearch = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.ui_lstShops = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Ui_cmdDetailSearch = new System.Windows.Forms.Button();
		this.Ui_optSelectedCCF = new System.Windows.Forms.RadioButton();
		this.Ui_cmdReset = new System.Windows.Forms.Button();
		this.Ui_optPendingCCF = new System.Windows.Forms.RadioButton();
		this.Ui_lstSelectedCCF = new Candela.uiListControl();
		this.Ui_txtMemberNoSearch = new Candela.uiCtrlCustomerCode();
		this.Label11 = new System.Windows.Forms.Label();
		this.Ui_chkAllSearch = new System.Windows.Forms.CheckBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Ui_txtFromDateSearch = new System.Windows.Forms.DateTimePicker();
		this.Ui_txtToDateSearch = new System.Windows.Forms.DateTimePicker();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Ui_txtERFNoSearchTo = new System.Windows.Forms.TextBox();
		this.Ui_txtERFNoSarchFrom = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TabSearchResults = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Ui_grdErfProducts = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Ui_grdERF = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabCCFProcessing = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.Ui_optRejectedByHO = new System.Windows.Forms.RadioButton();
		this.Ui_optAcceptedByHOPayBack = new System.Windows.Forms.RadioButton();
		this.Ui_optAcceptedByHOAlter = new System.Windows.Forms.RadioButton();
		this.Ui_optAcceptedByShop = new System.Windows.Forms.RadioButton();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.Label47 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this.Label45 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.Ui_txtNetPrice = new System.Windows.Forms.TextBox();
		this.Ui_txtMemberPercent = new System.Windows.Forms.TextBox();
		this.Ui_txtDiscount = new System.Windows.Forms.TextBox();
		this.Ui_txtCurrentPrice = new System.Windows.Forms.TextBox();
		this.Label43 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.Ui_txtComments = new System.Windows.Forms.TextBox();
		this.Ui_txtDate = new System.Windows.Forms.DateTimePicker();
		this.Label40 = new System.Windows.Forms.Label();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Ui_txtCloseErfComm = new System.Windows.Forms.TextBox();
		this.Ui_txtCloseErfDate = new System.Windows.Forms.TextBox();
		this.Ui_txtDispatchToHoDate = new System.Windows.Forms.TextBox();
		this.Ui_txtTimeBarredComm = new System.Windows.Forms.TextBox();
		this.Ui_txtTimeBarredDate = new System.Windows.Forms.TextBox();
		this.Ui_txtReceiveFromHoDate = new System.Windows.Forms.TextBox();
		this.Ui_txtPayAtShopComm = new System.Windows.Forms.TextBox();
		this.Ui_txtPayAtShopDate = new System.Windows.Forms.TextBox();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.Ui_txtHoVerifyDate = new System.Windows.Forms.TextBox();
		this.Ui_txtHoVerifyComm = new System.Windows.Forms.TextBox();
		this.Ui_txtHoDecisionComm = new System.Windows.Forms.TextBox();
		this.Ui_txtHoSendBkToShopDate = new System.Windows.Forms.TextBox();
		this.Ui_txtHoDecisionDate = new System.Windows.Forms.TextBox();
		this.Ui_txtHoReceiveDate = new System.Windows.Forms.TextBox();
		this.Ui_lblStatus = new System.Windows.Forms.TextBox();
		this.Ui_lblIssueDate = new System.Windows.Forms.TextBox();
		this.Ui_lblErfNo = new System.Windows.Forms.TextBox();
		this.Ui_lblMemberPhone = new System.Windows.Forms.TextBox();
		this.Ui_lblMemberAddress = new System.Windows.Forms.TextBox();
		this.Ui_lblMemberName = new System.Windows.Forms.TextBox();
		this.Ui_lblMemberCode = new System.Windows.Forms.TextBox();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Ui_txtCustomerComm = new System.Windows.Forms.TextBox();
		this.Ui_txtProductName = new System.Windows.Forms.TextBox();
		this.Ui_txtShopComm = new System.Windows.Forms.TextBox();
		this.Ui_txtProductCode = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label41 = new System.Windows.Forms.Label();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Ui_cmdVerify = new System.Windows.Forms.Button();
		this.Ui_cmdSendToShop = new System.Windows.Forms.Button();
		this.Ui_cmdDecidedAtHO = new System.Windows.Forms.Button();
		this.Ui_cmdReceiveAtHO = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.Ui_cmdTimeBarred = new System.Windows.Forms.Button();
		this.Ui_cmdCloseERF = new System.Windows.Forms.Button();
		this.Ui_cmdReceiveFromHO = new System.Windows.Forms.Button();
		this.Ui_cmdDispatchToHO = new System.Windows.Forms.Button();
		this.Ui_cmdPayAtShop = new System.Windows.Forms.Button();
		this.uictrlButtonPanels = new System.Windows.Forms.Panel();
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
		this.TabCustomerClaims.SuspendLayout();
		this.TabPageNewCustomerClaims.SuspendLayout();
		this.grdResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Ui_grdNewERF).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPageCCFSearch.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabSearchResults.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Ui_grdErfProducts).BeginInit();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Ui_grdERF).BeginInit();
		this.TabCCFProcessing.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.uictrlButtonPanels.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerClaims.Controls.Add(this.TabPageNewCustomerClaims);
		this.TabCustomerClaims.Controls.Add(this.TabPageCCFSearch);
		this.TabCustomerClaims.Controls.Add(this.TabSearchResults);
		this.TabCustomerClaims.Controls.Add(this.TabCCFProcessing);
		this.TabCustomerClaims.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCustomerClaims = this.TabCustomerClaims;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		tabCustomerClaims.Location = location;
		System.Windows.Forms.TabControl tabCustomerClaims2 = this.TabCustomerClaims;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerClaims2.Margin = margin;
		this.TabCustomerClaims.Name = "TabCustomerClaims";
		System.Windows.Forms.TabControl tabCustomerClaims3 = this.TabCustomerClaims;
		location = new System.Drawing.Point(0, 0);
		tabCustomerClaims3.Padding = location;
		this.TabCustomerClaims.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerClaims4 = this.TabCustomerClaims;
		System.Drawing.Size size = new System.Drawing.Size(1028, 553);
		tabCustomerClaims4.Size = size;
		this.TabCustomerClaims.TabIndex = 0;
		this.TabPageNewCustomerClaims.Controls.Add(this.grdResult);
		this.TabPageNewCustomerClaims.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPageNewCustomerClaims = this.TabPageNewCustomerClaims;
		location = new System.Drawing.Point(4, 23);
		tabPageNewCustomerClaims.Location = location;
		System.Windows.Forms.TabPage tabPageNewCustomerClaims2 = this.TabPageNewCustomerClaims;
		margin = new System.Windows.Forms.Padding(0);
		tabPageNewCustomerClaims2.Margin = margin;
		this.TabPageNewCustomerClaims.Name = "TabPageNewCustomerClaims";
		System.Windows.Forms.TabPage tabPageNewCustomerClaims3 = this.TabPageNewCustomerClaims;
		size = new System.Drawing.Size(1020, 526);
		tabPageNewCustomerClaims3.Size = size;
		this.TabPageNewCustomerClaims.TabIndex = 0;
		this.TabPageNewCustomerClaims.Text = "New Customer Claims";
		this.TabPageNewCustomerClaims.UseVisualStyleBackColor = true;
		this.grdResult.Controls.Add(this.txtProductCode);
		this.grdResult.Controls.Add(this.Label6);
		this.grdResult.Controls.Add(this.Ui_grdNewERF);
		this.grdResult.Controls.Add(this.UiCtrlGridBar2);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grdResult;
		location = new System.Drawing.Point(7, 217);
		groupBox.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox2 = this.grdResult;
		size = new System.Drawing.Size(1002, 307);
		groupBox2.Size = size;
		this.grdResult.TabIndex = 6;
		this.grdResult.TabStop = false;
		this.grdResult.Text = "CCF Products";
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
		this.txtProductCode.CustomerBarCodeEnabled = false;
		this.txtProductCode.EditMask = "";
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
		location = new System.Drawing.Point(121, 22);
		obj.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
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
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProductCode;
		size = new System.Drawing.Size(227, 22);
		obj2.Size = size;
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
		this.txtProductCode.TabIndex = 28;
		this.txtProductCode.Tag = "";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label = this.Label6;
		location = new System.Drawing.Point(11, 28);
		label.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label2 = this.Label6;
		size = new System.Drawing.Size(96, 14);
		label2.Size = size;
		this.Label6.TabIndex = 27;
		this.Label6.Text = "Scan Products";
		this.Ui_grdNewERF.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.Ui_grdNewERF.DesignTimeLayout = gridEXLayout;
		this.Ui_grdNewERF.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.Ui_grdNewERF.EmptyRows = true;
		this.Ui_grdNewERF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.Ui_grdNewERF.GroupByBoxVisible = false;
		this.Ui_grdNewERF.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX ui_grdNewERF = this.Ui_grdNewERF;
		location = new System.Drawing.Point(14, 85);
		ui_grdNewERF.Location = location;
		Janus.Windows.GridEX.GridEX ui_grdNewERF2 = this.Ui_grdNewERF;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_grdNewERF2.Margin = margin;
		this.Ui_grdNewERF.Name = "Ui_grdNewERF";
		this.Ui_grdNewERF.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX ui_grdNewERF3 = this.Ui_grdNewERF;
		size = new System.Drawing.Size(969, 218);
		ui_grdNewERF3.Size = size;
		this.Ui_grdNewERF.TabIndex = 1;
		this.Ui_grdNewERF.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Ui_grdNewERF.Tag = "NotSearchScreen";
		this.Ui_grdNewERF.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(14, 56);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.Ui_grdNewERF;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(969, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfMemberPhone);
		this.GroupBox1.Controls.Add(this.Label12);
		this.GroupBox1.Controls.Add(this.Ui_txtMember);
		this.GroupBox1.Controls.Add(this.Ui_txtErfComments);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfMemberName);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfIssueDate);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfInvoiceNo);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfNo);
		this.GroupBox1.Controls.Add(this.lblCCFNo);
		this.GroupBox1.Controls.Add(this.Ui_txtNewErfMemberID);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(7, 3);
		groupBox3.Location = location;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox4.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox5.Padding = margin;
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 208);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox ui_txtNewErfMemberPhone = this.Ui_txtNewErfMemberPhone;
		location = new System.Drawing.Point(121, 102);
		ui_txtNewErfMemberPhone.Location = location;
		this.Ui_txtNewErfMemberPhone.Name = "Ui_txtNewErfMemberPhone";
		System.Windows.Forms.TextBox ui_txtNewErfMemberPhone2 = this.Ui_txtNewErfMemberPhone;
		size = new System.Drawing.Size(595, 22);
		ui_txtNewErfMemberPhone2.Size = size;
		this.Ui_txtNewErfMemberPhone.TabIndex = 31;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label12;
		location = new System.Drawing.Point(11, 78);
		label3.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label4 = this.Label12;
		size = new System.Drawing.Size(97, 14);
		label4.Size = size;
		this.Label12.TabIndex = 29;
		this.Label12.Text = "Member Name";
		this.Ui_txtMember.Allow_CreditSale_On_AllShops = "False";
		this.Ui_txtMember.Alternate_Card_No = null;
		this.Ui_txtMember.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode ui_txtMember = this.Ui_txtMember;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		ui_txtMember.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.Ui_txtMember.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.Ui_txtMember.Card_Status = false;
		this.Ui_txtMember.CustomerAddress = null;
		this.Ui_txtMember.CustomerCreditLimit = 0L;
		this.Ui_txtMember.CustomerID = 0;
		this.Ui_txtMember.CustomerName = null;
		this.Ui_txtMember.CustomerTypeID = 0;
		this.Ui_txtMember.DiscountPercentage = 0.0;
		this.Ui_txtMember.EnableCustomerCardSecurity = false;
		this.Ui_txtMember.EnableSecurity = false;
		Candela.uiCtrlCustomerCode ui_txtMember2 = this.Ui_txtMember;
		System.DateTime expiryDate = new System.DateTime(0L);
		ui_txtMember2.ExpiryDate = expiryDate;
		this.Ui_txtMember.FilterByShopID = 0;
		this.Ui_txtMember.HaveEndDate = false;
		this.Ui_txtMember.HelpKeyPressed = false;
		this.Ui_txtMember.isCreditAllow = false;
		this.Ui_txtMember.IsHomeDelivery = false;
		this.Ui_txtMember.IsShopUser = false;
		Candela.uiCtrlCustomerCode ui_txtMember3 = this.Ui_txtMember;
		location = new System.Drawing.Point(121, 54);
		ui_txtMember3.Location = location;
		Candela.uiCtrlCustomerCode ui_txtMember4 = this.Ui_txtMember;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_txtMember4.Margin = margin;
		this.Ui_txtMember.Min_PointFor_Redemption = 0;
		this.Ui_txtMember.Mobile_Network = 0;
		this.Ui_txtMember.MobilePhone = null;
		this.Ui_txtMember.Name = "Ui_txtMember";
		card_Cash_Discount = (this.Ui_txtMember.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.Ui_txtMember.Pin_Code = null;
		this.Ui_txtMember.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.Ui_txtMember.SelectedCustomerShopID = 0;
		this.Ui_txtMember.ShowAddCustomer = false;
		this.Ui_txtMember.ShowOnlyCreditCustomers = false;
		this.Ui_txtMember.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode ui_txtMember5 = this.Ui_txtMember;
		size = new System.Drawing.Size(175, 22);
		ui_txtMember5.Size = size;
		this.Ui_txtMember.TabIndex = 27;
		this.Ui_txtMember.Tag = null;
		this.Ui_txtMember.ValidateByIds = false;
		this.Ui_txtErfComments.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox ui_txtErfComments = this.Ui_txtErfComments;
		location = new System.Drawing.Point(121, 126);
		ui_txtErfComments.Location = location;
		this.Ui_txtErfComments.MaxLength = 250;
		this.Ui_txtErfComments.Multiline = true;
		this.Ui_txtErfComments.Name = "Ui_txtErfComments";
		System.Windows.Forms.TextBox ui_txtErfComments2 = this.Ui_txtErfComments;
		size = new System.Drawing.Size(595, 76);
		ui_txtErfComments2.Size = size;
		this.Ui_txtErfComments.TabIndex = 6;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(11, 126);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(74, 14);
		label6.Size = size;
		this.Label5.TabIndex = 26;
		this.Label5.Text = "Comments";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(11, 102);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(61, 14);
		label8.Size = size;
		this.Label1.TabIndex = 24;
		this.Label1.Text = "Phone #";
		this.Ui_txtNewErfMemberName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtNewErfMemberName = this.Ui_txtNewErfMemberName;
		location = new System.Drawing.Point(121, 78);
		ui_txtNewErfMemberName.Location = location;
		this.Ui_txtNewErfMemberName.Name = "Ui_txtNewErfMemberName";
		System.Windows.Forms.TextBox ui_txtNewErfMemberName2 = this.Ui_txtNewErfMemberName;
		size = new System.Drawing.Size(595, 22);
		ui_txtNewErfMemberName2.Size = size;
		this.Ui_txtNewErfMemberName.TabIndex = 4;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(11, 54);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(71, 14);
		label10.Size = size;
		this.Label4.TabIndex = 21;
		this.Label4.Text = "Member #";
		this.Ui_txtNewErfIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker ui_txtNewErfIssueDate = this.Ui_txtNewErfIssueDate;
		location = new System.Drawing.Point(606, 30);
		ui_txtNewErfIssueDate.Location = location;
		this.Ui_txtNewErfIssueDate.Name = "Ui_txtNewErfIssueDate";
		System.Windows.Forms.DateTimePicker ui_txtNewErfIssueDate2 = this.Ui_txtNewErfIssueDate;
		size = new System.Drawing.Size(110, 22);
		ui_txtNewErfIssueDate2.Size = size;
		this.Ui_txtNewErfIssueDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(508, 30);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(76, 14);
		label12.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Issue Date";
		System.Windows.Forms.TextBox ui_txtNewErfInvoiceNo = this.Ui_txtNewErfInvoiceNo;
		location = new System.Drawing.Point(392, 30);
		ui_txtNewErfInvoiceNo.Location = location;
		this.Ui_txtNewErfInvoiceNo.MaxLength = 10;
		this.Ui_txtNewErfInvoiceNo.Name = "Ui_txtNewErfInvoiceNo";
		System.Windows.Forms.TextBox ui_txtNewErfInvoiceNo2 = this.Ui_txtNewErfInvoiceNo;
		size = new System.Drawing.Size(100, 22);
		ui_txtNewErfInvoiceNo2.Size = size;
		this.Ui_txtNewErfInvoiceNo.TabIndex = 1;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(302, 30);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(66, 14);
		label14.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Invoice #";
		this.Ui_txtNewErfNo.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtNewErfNo = this.Ui_txtNewErfNo;
		location = new System.Drawing.Point(121, 30);
		ui_txtNewErfNo.Location = location;
		this.Ui_txtNewErfNo.Name = "Ui_txtNewErfNo";
		this.Ui_txtNewErfNo.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtNewErfNo2 = this.Ui_txtNewErfNo;
		size = new System.Drawing.Size(175, 22);
		ui_txtNewErfNo2.Size = size;
		this.Ui_txtNewErfNo.TabIndex = 0;
		this.lblCCFNo.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblCCFNo;
		location = new System.Drawing.Point(11, 30);
		label15.Location = location;
		this.lblCCFNo.Name = "lblCCFNo";
		System.Windows.Forms.Label label16 = this.lblCCFNo;
		size = new System.Drawing.Size(44, 14);
		label16.Size = size;
		this.lblCCFNo.TabIndex = 15;
		this.lblCCFNo.Text = "CFF #";
		System.Windows.Forms.TextBox ui_txtNewErfMemberID = this.Ui_txtNewErfMemberID;
		location = new System.Drawing.Point(685, 150);
		ui_txtNewErfMemberID.Location = location;
		this.Ui_txtNewErfMemberID.Name = "Ui_txtNewErfMemberID";
		System.Windows.Forms.TextBox ui_txtNewErfMemberID2 = this.Ui_txtNewErfMemberID;
		size = new System.Drawing.Size(18, 22);
		ui_txtNewErfMemberID2.Size = size;
		this.Ui_txtNewErfMemberID.TabIndex = 28;
		this.Ui_txtNewErfMemberID.Visible = false;
		this.TabPageCCFSearch.Controls.Add(this.grpShopInfo);
		this.TabPageCCFSearch.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPageCCFSearch = this.TabPageCCFSearch;
		location = new System.Drawing.Point(4, 23);
		tabPageCCFSearch.Location = location;
		this.TabPageCCFSearch.Name = "TabPageCCFSearch";
		System.Windows.Forms.TabPage tabPageCCFSearch2 = this.TabPageCCFSearch;
		margin = new System.Windows.Forms.Padding(3);
		tabPageCCFSearch2.Padding = margin;
		System.Windows.Forms.TabPage tabPageCCFSearch3 = this.TabPageCCFSearch;
		size = new System.Drawing.Size(1020, 526);
		tabPageCCFSearch3.Size = size;
		this.TabPageCCFSearch.TabIndex = 1;
		this.TabPageCCFSearch.Text = "CCF Search";
		this.TabPageCCFSearch.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.ui_lstShops);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(714, 6);
		groupBox7.Location = location;
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox8.Margin = margin;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox9 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox9.Padding = margin;
		System.Windows.Forms.GroupBox groupBox10 = this.grpShopInfo;
		size = new System.Drawing.Size(297, 522);
		groupBox10.Size = size;
		this.grpShopInfo.TabIndex = 4;
		this.grpShopInfo.TabStop = false;
		this.ui_lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.ui_lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.ui_lstShops.BackColor = System.Drawing.Color.Transparent;
		this.ui_lstShops.disableWhenChecked = false;
		this.ui_lstShops.HeadingLabelName = null;
		this.ui_lstShops.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.ui_lstShops;
		location = new System.Drawing.Point(14, 10);
		obj3.Location = location;
		Candela.uiListControl obj4 = this.ui_lstShops;
		margin = new System.Windows.Forms.Padding(9, 3, 9, 3);
		obj4.Margin = margin;
		this.ui_lstShops.Name = "ui_lstShops";
		this.ui_lstShops.OnlyActiveShops = true;
		this.ui_lstShops.ShopOwnerID = null;
		this.ui_lstShops.ShowAddNewButton = false;
		this.ui_lstShops.ShowFilterButton = true;
		this.ui_lstShops.ShowInverse = true;
		this.ui_lstShops.ShowMagnifierButton = false;
		this.ui_lstShops.ShowNoCheck = false;
		this.ui_lstShops.ShowResetAllButton = false;
		this.ui_lstShops.ShowSelectall = true;
		Candela.uiListControl obj5 = this.ui_lstShops;
		size = new System.Drawing.Size(278, 495);
		obj5.Size = size;
		this.ui_lstShops.TabIndex = 0;
		this.ui_lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.Controls.Add(this.Ui_txtMemberNoSearch);
		this.GroupBox2.Controls.Add(this.Label11);
		this.GroupBox2.Controls.Add(this.Ui_chkAllSearch);
		this.GroupBox2.Controls.Add(this.Label10);
		this.GroupBox2.Controls.Add(this.Ui_txtFromDateSearch);
		this.GroupBox2.Controls.Add(this.Ui_txtToDateSearch);
		this.GroupBox2.Controls.Add(this.Label9);
		this.GroupBox2.Controls.Add(this.Label8);
		this.GroupBox2.Controls.Add(this.Ui_txtERFNoSearchTo);
		this.GroupBox2.Controls.Add(this.Ui_txtERFNoSarchFrom);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(4, 6);
		groupBox11.Location = location;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox12.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox13.Padding = margin;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(704, 522);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.GroupBox3.Controls.Add(this.Ui_cmdDetailSearch);
		this.GroupBox3.Controls.Add(this.Ui_optSelectedCCF);
		this.GroupBox3.Controls.Add(this.Ui_cmdReset);
		this.GroupBox3.Controls.Add(this.Ui_optPendingCCF);
		this.GroupBox3.Controls.Add(this.Ui_lstSelectedCCF);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(14, 107);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(395, 409);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 27;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "CCF Status";
		System.Windows.Forms.Button ui_cmdDetailSearch = this.Ui_cmdDetailSearch;
		location = new System.Drawing.Point(99, 372);
		ui_cmdDetailSearch.Location = location;
		System.Windows.Forms.Button ui_cmdDetailSearch2 = this.Ui_cmdDetailSearch;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdDetailSearch2.Margin = margin;
		this.Ui_cmdDetailSearch.Name = "Ui_cmdDetailSearch";
		System.Windows.Forms.Button ui_cmdDetailSearch3 = this.Ui_cmdDetailSearch;
		size = new System.Drawing.Size(130, 31);
		ui_cmdDetailSearch3.Size = size;
		this.Ui_cmdDetailSearch.TabIndex = 29;
		this.Ui_cmdDetailSearch.Text = "Search";
		this.Ui_cmdDetailSearch.UseVisualStyleBackColor = true;
		this.Ui_optSelectedCCF.AutoSize = true;
		System.Windows.Forms.RadioButton ui_optSelectedCCF = this.Ui_optSelectedCCF;
		location = new System.Drawing.Point(26, 41);
		ui_optSelectedCCF.Location = location;
		this.Ui_optSelectedCCF.Name = "Ui_optSelectedCCF";
		System.Windows.Forms.RadioButton ui_optSelectedCCF2 = this.Ui_optSelectedCCF;
		size = new System.Drawing.Size(79, 18);
		ui_optSelectedCCF2.Size = size;
		this.Ui_optSelectedCCF.TabIndex = 2;
		this.Ui_optSelectedCCF.Text = "Selected";
		this.Ui_optSelectedCCF.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button ui_cmdReset = this.Ui_cmdReset;
		location = new System.Drawing.Point(237, 372);
		ui_cmdReset.Location = location;
		System.Windows.Forms.Button ui_cmdReset2 = this.Ui_cmdReset;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdReset2.Margin = margin;
		this.Ui_cmdReset.Name = "Ui_cmdReset";
		System.Windows.Forms.Button ui_cmdReset3 = this.Ui_cmdReset;
		size = new System.Drawing.Size(130, 31);
		ui_cmdReset3.Size = size;
		this.Ui_cmdReset.TabIndex = 28;
		this.Ui_cmdReset.Text = "Reset";
		this.Ui_cmdReset.UseVisualStyleBackColor = true;
		this.Ui_optPendingCCF.AutoSize = true;
		this.Ui_optPendingCCF.Checked = true;
		System.Windows.Forms.RadioButton ui_optPendingCCF = this.Ui_optPendingCCF;
		location = new System.Drawing.Point(26, 21);
		ui_optPendingCCF.Location = location;
		this.Ui_optPendingCCF.Name = "Ui_optPendingCCF";
		System.Windows.Forms.RadioButton ui_optPendingCCF2 = this.Ui_optPendingCCF;
		size = new System.Drawing.Size(105, 18);
		ui_optPendingCCF2.Size = size;
		this.Ui_optPendingCCF.TabIndex = 1;
		this.Ui_optPendingCCF.TabStop = true;
		this.Ui_optPendingCCF.Text = "Pending CCF";
		this.Ui_optPendingCCF.UseVisualStyleBackColor = true;
		this.Ui_lstSelectedCCF.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.Ui_lstSelectedCCF.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.Ui_lstSelectedCCF.BackColor = System.Drawing.Color.Transparent;
		this.Ui_lstSelectedCCF.disableWhenChecked = false;
		this.Ui_lstSelectedCCF.HeadingLabelName = null;
		this.Ui_lstSelectedCCF.HeadingText = "";
		Candela.uiListControl ui_lstSelectedCCF = this.Ui_lstSelectedCCF;
		location = new System.Drawing.Point(26, 45);
		ui_lstSelectedCCF.Location = location;
		Candela.uiListControl ui_lstSelectedCCF2 = this.Ui_lstSelectedCCF;
		margin = new System.Windows.Forms.Padding(12, 3, 12, 3);
		ui_lstSelectedCCF2.Margin = margin;
		this.Ui_lstSelectedCCF.Name = "Ui_lstSelectedCCF";
		this.Ui_lstSelectedCCF.OnlyActiveShops = false;
		this.Ui_lstSelectedCCF.ShopOwnerID = null;
		this.Ui_lstSelectedCCF.ShowAddNewButton = false;
		this.Ui_lstSelectedCCF.ShowFilterButton = true;
		this.Ui_lstSelectedCCF.ShowInverse = true;
		this.Ui_lstSelectedCCF.ShowMagnifierButton = false;
		this.Ui_lstSelectedCCF.ShowNoCheck = false;
		this.Ui_lstSelectedCCF.ShowResetAllButton = false;
		this.Ui_lstSelectedCCF.ShowSelectall = true;
		Candela.uiListControl ui_lstSelectedCCF3 = this.Ui_lstSelectedCCF;
		size = new System.Drawing.Size(365, 321);
		ui_lstSelectedCCF3.Size = size;
		this.Ui_lstSelectedCCF.TabIndex = 3;
		this.Ui_lstSelectedCCF.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.Ui_txtMemberNoSearch.Allow_CreditSale_On_AllShops = "False";
		this.Ui_txtMemberNoSearch.Alternate_Card_No = null;
		this.Ui_txtMemberNoSearch.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.Ui_txtMemberNoSearch.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
		card_Cash_Discount = (this.Ui_txtMemberNoSearch.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.Ui_txtMemberNoSearch.Card_Status = false;
		this.Ui_txtMemberNoSearch.CustomerAddress = null;
		this.Ui_txtMemberNoSearch.CustomerCreditLimit = 0L;
		this.Ui_txtMemberNoSearch.CustomerID = 0;
		this.Ui_txtMemberNoSearch.CustomerName = null;
		this.Ui_txtMemberNoSearch.CustomerTypeID = 0;
		this.Ui_txtMemberNoSearch.DiscountPercentage = 0.0;
		this.Ui_txtMemberNoSearch.EnableCustomerCardSecurity = false;
		this.Ui_txtMemberNoSearch.EnableSecurity = false;
		Candela.uiCtrlCustomerCode ui_txtMemberNoSearch = this.Ui_txtMemberNoSearch;
		expiryDate = new System.DateTime(0L);
		ui_txtMemberNoSearch.ExpiryDate = expiryDate;
		this.Ui_txtMemberNoSearch.FilterByShopID = 0;
		this.Ui_txtMemberNoSearch.HaveEndDate = false;
		this.Ui_txtMemberNoSearch.HelpKeyPressed = false;
		this.Ui_txtMemberNoSearch.isCreditAllow = false;
		this.Ui_txtMemberNoSearch.IsHomeDelivery = false;
		this.Ui_txtMemberNoSearch.IsShopUser = false;
		Candela.uiCtrlCustomerCode ui_txtMemberNoSearch2 = this.Ui_txtMemberNoSearch;
		location = new System.Drawing.Point(108, 79);
		ui_txtMemberNoSearch2.Location = location;
		Candela.uiCtrlCustomerCode ui_txtMemberNoSearch3 = this.Ui_txtMemberNoSearch;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_txtMemberNoSearch3.Margin = margin;
		this.Ui_txtMemberNoSearch.Min_PointFor_Redemption = 0;
		this.Ui_txtMemberNoSearch.Mobile_Network = 0;
		this.Ui_txtMemberNoSearch.MobilePhone = null;
		this.Ui_txtMemberNoSearch.Name = "Ui_txtMemberNoSearch";
		card_Cash_Discount = (this.Ui_txtMemberNoSearch.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.Ui_txtMemberNoSearch.Pin_Code = null;
		this.Ui_txtMemberNoSearch.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.Ui_txtMemberNoSearch.SelectedCustomerShopID = 0;
		this.Ui_txtMemberNoSearch.ShowAddCustomer = false;
		this.Ui_txtMemberNoSearch.ShowOnlyCreditCustomers = false;
		this.Ui_txtMemberNoSearch.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode ui_txtMemberNoSearch4 = this.Ui_txtMemberNoSearch;
		size = new System.Drawing.Size(168, 22);
		ui_txtMemberNoSearch4.Size = size;
		this.Ui_txtMemberNoSearch.TabIndex = 26;
		this.Ui_txtMemberNoSearch.Tag = null;
		this.Ui_txtMemberNoSearch.ValidateByIds = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label11;
		location = new System.Drawing.Point(11, 79);
		label17.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label18 = this.Label11;
		size = new System.Drawing.Size(71, 14);
		label18.Size = size;
		this.Label11.TabIndex = 25;
		this.Label11.Text = "Member #";
		this.Ui_chkAllSearch.AutoSize = true;
		System.Windows.Forms.CheckBox ui_chkAllSearch = this.Ui_chkAllSearch;
		location = new System.Drawing.Point(369, 53);
		ui_chkAllSearch.Location = location;
		this.Ui_chkAllSearch.Name = "Ui_chkAllSearch";
		System.Windows.Forms.CheckBox ui_chkAllSearch2 = this.Ui_chkAllSearch;
		size = new System.Drawing.Size(40, 18);
		ui_chkAllSearch2.Size = size;
		this.Ui_chkAllSearch.TabIndex = 24;
		this.Ui_chkAllSearch.Text = "All";
		this.Ui_chkAllSearch.UseVisualStyleBackColor = true;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(227, 53);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(12, 14);
		label20.Size = size;
		this.Label10.TabIndex = 23;
		this.Label10.Text = "-";
		this.Ui_txtFromDateSearch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker ui_txtFromDateSearch = this.Ui_txtFromDateSearch;
		location = new System.Drawing.Point(108, 53);
		ui_txtFromDateSearch.Location = location;
		this.Ui_txtFromDateSearch.Name = "Ui_txtFromDateSearch";
		System.Windows.Forms.DateTimePicker ui_txtFromDateSearch2 = this.Ui_txtFromDateSearch;
		size = new System.Drawing.Size(110, 22);
		ui_txtFromDateSearch2.Size = size;
		this.Ui_txtFromDateSearch.TabIndex = 22;
		this.Ui_txtToDateSearch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker ui_txtToDateSearch = this.Ui_txtToDateSearch;
		location = new System.Drawing.Point(251, 53);
		ui_txtToDateSearch.Location = location;
		this.Ui_txtToDateSearch.Name = "Ui_txtToDateSearch";
		System.Windows.Forms.DateTimePicker ui_txtToDateSearch2 = this.Ui_txtToDateSearch;
		size = new System.Drawing.Size(110, 22);
		ui_txtToDateSearch2.Size = size;
		this.Ui_txtToDateSearch.TabIndex = 21;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(11, 53);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(81, 14);
		label22.Size = size;
		this.Label9.TabIndex = 20;
		this.Label9.Text = "Date Range";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(227, 25);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(12, 14);
		label24.Size = size;
		this.Label8.TabIndex = 19;
		this.Label8.Text = "-";
		System.Windows.Forms.TextBox ui_txtERFNoSearchTo = this.Ui_txtERFNoSearchTo;
		location = new System.Drawing.Point(251, 25);
		ui_txtERFNoSearchTo.Location = location;
		this.Ui_txtERFNoSearchTo.Name = "Ui_txtERFNoSearchTo";
		System.Windows.Forms.TextBox ui_txtERFNoSearchTo2 = this.Ui_txtERFNoSearchTo;
		size = new System.Drawing.Size(110, 22);
		ui_txtERFNoSearchTo2.Size = size;
		this.Ui_txtERFNoSearchTo.TabIndex = 18;
		System.Windows.Forms.TextBox ui_txtERFNoSarchFrom = this.Ui_txtERFNoSarchFrom;
		location = new System.Drawing.Point(108, 25);
		ui_txtERFNoSarchFrom.Location = location;
		this.Ui_txtERFNoSarchFrom.Name = "Ui_txtERFNoSarchFrom";
		System.Windows.Forms.TextBox ui_txtERFNoSarchFrom2 = this.Ui_txtERFNoSarchFrom;
		size = new System.Drawing.Size(110, 22);
		ui_txtERFNoSarchFrom2.Size = size;
		this.Ui_txtERFNoSarchFrom.TabIndex = 17;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label7;
		location = new System.Drawing.Point(11, 28);
		label25.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label26 = this.Label7;
		size = new System.Drawing.Size(46, 14);
		label26.Size = size;
		this.Label7.TabIndex = 16;
		this.Label7.Text = "CCF #";
		this.TabSearchResults.Controls.Add(this.GroupBox5);
		this.TabSearchResults.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabSearchResults = this.TabSearchResults;
		location = new System.Drawing.Point(4, 23);
		tabSearchResults.Location = location;
		this.TabSearchResults.Name = "TabSearchResults";
		System.Windows.Forms.TabPage tabSearchResults2 = this.TabSearchResults;
		margin = new System.Windows.Forms.Padding(3);
		tabSearchResults2.Padding = margin;
		System.Windows.Forms.TabPage tabSearchResults3 = this.TabSearchResults;
		size = new System.Drawing.Size(1020, 526);
		tabSearchResults3.Size = size;
		this.TabSearchResults.TabIndex = 2;
		this.TabSearchResults.Text = "Search Results";
		this.TabSearchResults.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.Ui_grdErfProducts);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(6, 275);
		groupBox17.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		size = new System.Drawing.Size(1004, 263);
		groupBox18.Size = size;
		this.GroupBox5.TabIndex = 29;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Products";
		this.Ui_grdErfProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.Ui_grdErfProducts.DesignTimeLayout = gridEXLayout2;
		this.Ui_grdErfProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.Ui_grdErfProducts.EmptyRows = true;
		this.Ui_grdErfProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.Ui_grdErfProducts.GroupByBoxVisible = false;
		this.Ui_grdErfProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX ui_grdErfProducts = this.Ui_grdErfProducts;
		location = new System.Drawing.Point(2, 45);
		ui_grdErfProducts.Location = location;
		Janus.Windows.GridEX.GridEX ui_grdErfProducts2 = this.Ui_grdErfProducts;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_grdErfProducts2.Margin = margin;
		this.Ui_grdErfProducts.Name = "Ui_grdErfProducts";
		this.Ui_grdErfProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX ui_grdErfProducts3 = this.Ui_grdErfProducts;
		size = new System.Drawing.Size(996, 205);
		ui_grdErfProducts3.Size = size;
		this.Ui_grdErfProducts.TabIndex = 7;
		this.Ui_grdErfProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Ui_grdErfProducts.Tag = "NotSearchScreen";
		this.Ui_grdErfProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(7, 14);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.Ui_grdErfProducts;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.GroupBox4.Controls.Add(this.Ui_grdERF);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(5, 6);
		groupBox19.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		size = new System.Drawing.Size(1004, 263);
		groupBox20.Size = size;
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "CCF's";
		this.Ui_grdERF.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout3.LayoutString = resources.GetString("Ui_grdERF_DesignTimeLayout.LayoutString");
		this.Ui_grdERF.DesignTimeLayout = gridEXLayout3;
		this.Ui_grdERF.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.Ui_grdERF.EmptyRows = true;
		this.Ui_grdERF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.Ui_grdERF.GroupByBoxVisible = false;
		this.Ui_grdERF.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX ui_grdERF = this.Ui_grdERF;
		location = new System.Drawing.Point(2, 48);
		ui_grdERF.Location = location;
		Janus.Windows.GridEX.GridEX ui_grdERF2 = this.Ui_grdERF;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_grdERF2.Margin = margin;
		this.Ui_grdERF.Name = "Ui_grdERF";
		this.Ui_grdERF.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX ui_grdERF3 = this.Ui_grdERF;
		size = new System.Drawing.Size(996, 209);
		ui_grdERF3.Size = size;
		this.Ui_grdERF.TabIndex = 7;
		this.Ui_grdERF.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.Ui_grdERF.Tag = "NotSearchScreen";
		this.Ui_grdERF.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 17);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.Ui_grdERF;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabCCFProcessing.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabCCFProcessing = this.TabCCFProcessing;
		location = new System.Drawing.Point(4, 23);
		tabCCFProcessing.Location = location;
		this.TabCCFProcessing.Name = "TabCCFProcessing";
		System.Windows.Forms.TabPage tabCCFProcessing2 = this.TabCCFProcessing;
		margin = new System.Windows.Forms.Padding(3);
		tabCCFProcessing2.Padding = margin;
		System.Windows.Forms.TabPage tabCCFProcessing3 = this.TabCCFProcessing;
		size = new System.Drawing.Size(1020, 526);
		tabCCFProcessing3.Size = size;
		this.TabCCFProcessing.TabIndex = 3;
		this.TabCCFProcessing.Text = "CCF Processing";
		this.TabCCFProcessing.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.GroupBox10);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox6;
		location = new System.Drawing.Point(4, 6);
		groupBox21.Location = location;
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox22.Margin = margin;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox23.Padding = margin;
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox6;
		size = new System.Drawing.Size(1012, 522);
		groupBox24.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.GroupBox10.Controls.Add(this.Ui_optRejectedByHO);
		this.GroupBox10.Controls.Add(this.Ui_optAcceptedByHOPayBack);
		this.GroupBox10.Controls.Add(this.Ui_optAcceptedByHOAlter);
		this.GroupBox10.Controls.Add(this.Ui_optAcceptedByShop);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox10;
		location = new System.Drawing.Point(7, 369);
		groupBox25.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox10;
		size = new System.Drawing.Size(174, 144);
		groupBox26.Size = size;
		this.GroupBox10.TabIndex = 34;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Decision";
		this.Ui_optRejectedByHO.AutoSize = true;
		this.Ui_optRejectedByHO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton ui_optRejectedByHO = this.Ui_optRejectedByHO;
		location = new System.Drawing.Point(10, 93);
		ui_optRejectedByHO.Location = location;
		this.Ui_optRejectedByHO.Name = "Ui_optRejectedByHO";
		System.Windows.Forms.RadioButton ui_optRejectedByHO2 = this.Ui_optRejectedByHO;
		size = new System.Drawing.Size(115, 17);
		ui_optRejectedByHO2.Size = size;
		this.Ui_optRejectedByHO.TabIndex = 5;
		this.Ui_optRejectedByHO.Text = "Rejected By HO";
		this.Ui_optRejectedByHO.UseVisualStyleBackColor = true;
		this.Ui_optAcceptedByHOPayBack.AutoSize = true;
		this.Ui_optAcceptedByHOPayBack.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton ui_optAcceptedByHOPayBack = this.Ui_optAcceptedByHOPayBack;
		location = new System.Drawing.Point(10, 69);
		ui_optAcceptedByHOPayBack.Location = location;
		this.Ui_optAcceptedByHOPayBack.Name = "Ui_optAcceptedByHOPayBack";
		System.Windows.Forms.RadioButton ui_optAcceptedByHOPayBack2 = this.Ui_optAcceptedByHOPayBack;
		size = new System.Drawing.Size(165, 17);
		ui_optAcceptedByHOPayBack2.Size = size;
		this.Ui_optAcceptedByHOPayBack.TabIndex = 4;
		this.Ui_optAcceptedByHOPayBack.Text = "Accepted HO (Pay Back)";
		this.Ui_optAcceptedByHOPayBack.UseVisualStyleBackColor = true;
		this.Ui_optAcceptedByHOAlter.AutoSize = true;
		this.Ui_optAcceptedByHOAlter.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton ui_optAcceptedByHOAlter = this.Ui_optAcceptedByHOAlter;
		location = new System.Drawing.Point(10, 45);
		ui_optAcceptedByHOAlter.Location = location;
		this.Ui_optAcceptedByHOAlter.Name = "Ui_optAcceptedByHOAlter";
		System.Windows.Forms.RadioButton ui_optAcceptedByHOAlter2 = this.Ui_optAcceptedByHOAlter;
		size = new System.Drawing.Size(158, 17);
		ui_optAcceptedByHOAlter2.Size = size;
		this.Ui_optAcceptedByHOAlter.TabIndex = 3;
		this.Ui_optAcceptedByHOAlter.Text = "Accepted By HO (Alter)";
		this.Ui_optAcceptedByHOAlter.UseVisualStyleBackColor = true;
		this.Ui_optAcceptedByShop.AutoSize = true;
		this.Ui_optAcceptedByShop.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton ui_optAcceptedByShop = this.Ui_optAcceptedByShop;
		location = new System.Drawing.Point(10, 21);
		ui_optAcceptedByShop.Location = location;
		this.Ui_optAcceptedByShop.Name = "Ui_optAcceptedByShop";
		System.Windows.Forms.RadioButton ui_optAcceptedByShop2 = this.Ui_optAcceptedByShop;
		size = new System.Drawing.Size(129, 17);
		ui_optAcceptedByShop2.Size = size;
		this.Ui_optAcceptedByShop.TabIndex = 2;
		this.Ui_optAcceptedByShop.Text = "Accepted By Shop";
		this.Ui_optAcceptedByShop.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.Label47);
		this.GroupBox9.Controls.Add(this.Label46);
		this.GroupBox9.Controls.Add(this.Label45);
		this.GroupBox9.Controls.Add(this.Label44);
		this.GroupBox9.Controls.Add(this.Ui_txtNetPrice);
		this.GroupBox9.Controls.Add(this.Ui_txtMemberPercent);
		this.GroupBox9.Controls.Add(this.Ui_txtDiscount);
		this.GroupBox9.Controls.Add(this.Ui_txtCurrentPrice);
		this.GroupBox9.Controls.Add(this.Label43);
		this.GroupBox9.Controls.Add(this.Label42);
		this.GroupBox9.Controls.Add(this.Ui_txtComments);
		this.GroupBox9.Controls.Add(this.Ui_txtDate);
		this.GroupBox9.Controls.Add(this.Label40);
		this.GroupBox9.Controls.Add(this.Label39);
		this.GroupBox9.Controls.Add(this.Label38);
		this.GroupBox9.Controls.Add(this.Label37);
		this.GroupBox9.Controls.Add(this.Label36);
		this.GroupBox9.Controls.Add(this.Label35);
		this.GroupBox9.Controls.Add(this.Label34);
		this.GroupBox9.Controls.Add(this.Label33);
		this.GroupBox9.Controls.Add(this.Ui_txtCloseErfComm);
		this.GroupBox9.Controls.Add(this.Ui_txtCloseErfDate);
		this.GroupBox9.Controls.Add(this.Ui_txtDispatchToHoDate);
		this.GroupBox9.Controls.Add(this.Ui_txtTimeBarredComm);
		this.GroupBox9.Controls.Add(this.Ui_txtTimeBarredDate);
		this.GroupBox9.Controls.Add(this.Ui_txtReceiveFromHoDate);
		this.GroupBox9.Controls.Add(this.Ui_txtPayAtShopComm);
		this.GroupBox9.Controls.Add(this.Ui_txtPayAtShopDate);
		this.GroupBox9.Controls.Add(this.Label32);
		this.GroupBox9.Controls.Add(this.Label31);
		this.GroupBox9.Controls.Add(this.Label30);
		this.GroupBox9.Controls.Add(this.Label29);
		this.GroupBox9.Controls.Add(this.Label28);
		this.GroupBox9.Controls.Add(this.Label27);
		this.GroupBox9.Controls.Add(this.Ui_txtHoVerifyDate);
		this.GroupBox9.Controls.Add(this.Ui_txtHoVerifyComm);
		this.GroupBox9.Controls.Add(this.Ui_txtHoDecisionComm);
		this.GroupBox9.Controls.Add(this.Ui_txtHoSendBkToShopDate);
		this.GroupBox9.Controls.Add(this.Ui_txtHoDecisionDate);
		this.GroupBox9.Controls.Add(this.Ui_txtHoReceiveDate);
		this.GroupBox9.Controls.Add(this.Ui_lblStatus);
		this.GroupBox9.Controls.Add(this.Ui_lblIssueDate);
		this.GroupBox9.Controls.Add(this.Ui_lblErfNo);
		this.GroupBox9.Controls.Add(this.Ui_lblMemberPhone);
		this.GroupBox9.Controls.Add(this.Ui_lblMemberAddress);
		this.GroupBox9.Controls.Add(this.Ui_lblMemberName);
		this.GroupBox9.Controls.Add(this.Ui_lblMemberCode);
		this.GroupBox9.Controls.Add(this.Label25);
		this.GroupBox9.Controls.Add(this.Label24);
		this.GroupBox9.Controls.Add(this.Label23);
		this.GroupBox9.Controls.Add(this.Label22);
		this.GroupBox9.Controls.Add(this.Label21);
		this.GroupBox9.Controls.Add(this.Label20);
		this.GroupBox9.Controls.Add(this.Label19);
		this.GroupBox9.Controls.Add(this.Ui_txtCustomerComm);
		this.GroupBox9.Controls.Add(this.Ui_txtProductName);
		this.GroupBox9.Controls.Add(this.Ui_txtShopComm);
		this.GroupBox9.Controls.Add(this.Ui_txtProductCode);
		this.GroupBox9.Controls.Add(this.Label17);
		this.GroupBox9.Controls.Add(this.Label16);
		this.GroupBox9.Controls.Add(this.Label15);
		this.GroupBox9.Controls.Add(this.Label14);
		this.GroupBox9.Controls.Add(this.Label18);
		this.GroupBox9.Controls.Add(this.Label26);
		this.GroupBox9.Controls.Add(this.Label41);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		location = new System.Drawing.Point(187, 8);
		groupBox27.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox9;
		size = new System.Drawing.Size(818, 505);
		groupBox28.Size = size;
		this.GroupBox9.TabIndex = 33;
		this.GroupBox9.TabStop = false;
		this.Label47.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label47;
		location = new System.Drawing.Point(387, 472);
		label27.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label28 = this.Label47;
		size = new System.Drawing.Size(29, 14);
		label28.Size = size;
		this.Label47.TabIndex = 93;
		this.Label47.Text = "Net";
		this.Label46.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label46;
		location = new System.Drawing.Point(387, 445);
		label29.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label30 = this.Label46;
		size = new System.Drawing.Size(74, 14);
		label30.Size = size;
		this.Label46.TabIndex = 92;
		this.Label46.Text = "Member %";
		this.Label45.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label45;
		location = new System.Drawing.Point(387, 419);
		label31.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label32 = this.Label45;
		size = new System.Drawing.Size(68, 14);
		label32.Size = size;
		this.Label45.TabIndex = 91;
		this.Label45.Text = "Discounts";
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label44;
		location = new System.Drawing.Point(387, 393);
		label33.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label34 = this.Label44;
		size = new System.Drawing.Size(84, 14);
		label34.Size = size;
		this.Label44.TabIndex = 90;
		this.Label44.Text = "Curent Price";
		this.Ui_txtNetPrice.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtNetPrice = this.Ui_txtNetPrice;
		location = new System.Drawing.Point(561, 472);
		ui_txtNetPrice.Location = location;
		this.Ui_txtNetPrice.Name = "Ui_txtNetPrice";
		this.Ui_txtNetPrice.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtNetPrice2 = this.Ui_txtNetPrice;
		size = new System.Drawing.Size(149, 22);
		ui_txtNetPrice2.Size = size;
		this.Ui_txtNetPrice.TabIndex = 89;
		this.Ui_txtMemberPercent.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtMemberPercent = this.Ui_txtMemberPercent;
		location = new System.Drawing.Point(561, 445);
		ui_txtMemberPercent.Location = location;
		this.Ui_txtMemberPercent.Name = "Ui_txtMemberPercent";
		this.Ui_txtMemberPercent.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtMemberPercent2 = this.Ui_txtMemberPercent;
		size = new System.Drawing.Size(149, 22);
		ui_txtMemberPercent2.Size = size;
		this.Ui_txtMemberPercent.TabIndex = 87;
		this.Ui_txtDiscount.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtDiscount = this.Ui_txtDiscount;
		location = new System.Drawing.Point(561, 419);
		ui_txtDiscount.Location = location;
		this.Ui_txtDiscount.Name = "Ui_txtDiscount";
		this.Ui_txtDiscount.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtDiscount2 = this.Ui_txtDiscount;
		size = new System.Drawing.Size(149, 22);
		ui_txtDiscount2.Size = size;
		this.Ui_txtDiscount.TabIndex = 86;
		this.Ui_txtCurrentPrice.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtCurrentPrice = this.Ui_txtCurrentPrice;
		location = new System.Drawing.Point(561, 393);
		ui_txtCurrentPrice.Location = location;
		this.Ui_txtCurrentPrice.Name = "Ui_txtCurrentPrice";
		this.Ui_txtCurrentPrice.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtCurrentPrice2 = this.Ui_txtCurrentPrice;
		size = new System.Drawing.Size(149, 22);
		ui_txtCurrentPrice2.Size = size;
		this.Ui_txtCurrentPrice.TabIndex = 85;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label43;
		location = new System.Drawing.Point(20, 420);
		label35.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label36 = this.Label43;
		size = new System.Drawing.Size(74, 14);
		label36.Size = size;
		this.Label43.TabIndex = 84;
		this.Label43.Text = "Comments";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label42;
		location = new System.Drawing.Point(20, 393);
		label37.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label38 = this.Label42;
		size = new System.Drawing.Size(37, 14);
		label38.Size = size;
		this.Label42.TabIndex = 83;
		this.Label42.Text = "Date";
		System.Windows.Forms.TextBox ui_txtComments = this.Ui_txtComments;
		location = new System.Drawing.Point(205, 420);
		ui_txtComments.Location = location;
		this.Ui_txtComments.Multiline = true;
		this.Ui_txtComments.Name = "Ui_txtComments";
		System.Windows.Forms.TextBox ui_txtComments2 = this.Ui_txtComments;
		size = new System.Drawing.Size(149, 74);
		ui_txtComments2.Size = size;
		this.Ui_txtComments.TabIndex = 82;
		this.Ui_txtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker ui_txtDate = this.Ui_txtDate;
		location = new System.Drawing.Point(205, 393);
		ui_txtDate.Location = location;
		this.Ui_txtDate.Name = "Ui_txtDate";
		System.Windows.Forms.DateTimePicker ui_txtDate2 = this.Ui_txtDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtDate2.Size = size;
		this.Ui_txtDate.TabIndex = 81;
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label40;
		location = new System.Drawing.Point(387, 359);
		label39.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label40 = this.Label40;
		size = new System.Drawing.Size(153, 14);
		label40.Size = size;
		this.Label40.TabIndex = 79;
		this.Label40.Text = "Time Barred Comments";
		this.Label39.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label39;
		location = new System.Drawing.Point(387, 333);
		label41.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label42 = this.Label39;
		size = new System.Drawing.Size(116, 14);
		label42.Size = size;
		this.Label39.TabIndex = 78;
		this.Label39.Text = "Time Barred Date";
		this.Label38.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label38;
		location = new System.Drawing.Point(387, 308);
		label43.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label44 = this.Label38;
		size = new System.Drawing.Size(142, 14);
		label44.Size = size;
		this.Label38.TabIndex = 77;
		this.Label38.Text = "Close CCF Comments";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label37;
		location = new System.Drawing.Point(387, 233);
		label45.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label46 = this.Label37;
		size = new System.Drawing.Size(128, 14);
		label46.Size = size;
		this.Label37.TabIndex = 76;
		this.Label37.Text = "Dipatch to HO Date";
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label36;
		location = new System.Drawing.Point(387, 258);
		label47.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label48 = this.Label36;
		size = new System.Drawing.Size(144, 14);
		label48.Size = size;
		this.Label36.TabIndex = 75;
		this.Label36.Text = "Receive from HO Date";
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label35;
		location = new System.Drawing.Point(387, 283);
		label49.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label50 = this.Label35;
		size = new System.Drawing.Size(105, 14);
		label50.Size = size;
		this.Label35.TabIndex = 74;
		this.Label35.Text = "Close CCF Date";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label34;
		location = new System.Drawing.Point(387, 208);
		label51.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label52 = this.Label34;
		size = new System.Drawing.Size(154, 14);
		label52.Size = size;
		this.Label34.TabIndex = 73;
		this.Label34.Text = "Pay at Shop Comments";
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label33;
		location = new System.Drawing.Point(387, 183);
		label53.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label54 = this.Label33;
		size = new System.Drawing.Size(117, 14);
		label54.Size = size;
		this.Label33.TabIndex = 72;
		this.Label33.Text = "Pay at Shop Date";
		this.Ui_txtCloseErfComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtCloseErfComm = this.Ui_txtCloseErfComm;
		location = new System.Drawing.Point(561, 308);
		ui_txtCloseErfComm.Location = location;
		this.Ui_txtCloseErfComm.Name = "Ui_txtCloseErfComm";
		this.Ui_txtCloseErfComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtCloseErfComm2 = this.Ui_txtCloseErfComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtCloseErfComm2.Size = size;
		this.Ui_txtCloseErfComm.TabIndex = 71;
		this.Ui_txtCloseErfDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtCloseErfDate = this.Ui_txtCloseErfDate;
		location = new System.Drawing.Point(561, 283);
		ui_txtCloseErfDate.Location = location;
		this.Ui_txtCloseErfDate.Name = "Ui_txtCloseErfDate";
		this.Ui_txtCloseErfDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtCloseErfDate2 = this.Ui_txtCloseErfDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtCloseErfDate2.Size = size;
		this.Ui_txtCloseErfDate.TabIndex = 70;
		this.Ui_txtDispatchToHoDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtDispatchToHoDate = this.Ui_txtDispatchToHoDate;
		location = new System.Drawing.Point(561, 233);
		ui_txtDispatchToHoDate.Location = location;
		this.Ui_txtDispatchToHoDate.Name = "Ui_txtDispatchToHoDate";
		this.Ui_txtDispatchToHoDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtDispatchToHoDate2 = this.Ui_txtDispatchToHoDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtDispatchToHoDate2.Size = size;
		this.Ui_txtDispatchToHoDate.TabIndex = 69;
		this.Ui_txtTimeBarredComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtTimeBarredComm = this.Ui_txtTimeBarredComm;
		location = new System.Drawing.Point(561, 359);
		ui_txtTimeBarredComm.Location = location;
		this.Ui_txtTimeBarredComm.Name = "Ui_txtTimeBarredComm";
		this.Ui_txtTimeBarredComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtTimeBarredComm2 = this.Ui_txtTimeBarredComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtTimeBarredComm2.Size = size;
		this.Ui_txtTimeBarredComm.TabIndex = 68;
		this.Ui_txtTimeBarredDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtTimeBarredDate = this.Ui_txtTimeBarredDate;
		location = new System.Drawing.Point(561, 333);
		ui_txtTimeBarredDate.Location = location;
		this.Ui_txtTimeBarredDate.Name = "Ui_txtTimeBarredDate";
		this.Ui_txtTimeBarredDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtTimeBarredDate2 = this.Ui_txtTimeBarredDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtTimeBarredDate2.Size = size;
		this.Ui_txtTimeBarredDate.TabIndex = 67;
		this.Ui_txtReceiveFromHoDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtReceiveFromHoDate = this.Ui_txtReceiveFromHoDate;
		location = new System.Drawing.Point(561, 258);
		ui_txtReceiveFromHoDate.Location = location;
		this.Ui_txtReceiveFromHoDate.Name = "Ui_txtReceiveFromHoDate";
		this.Ui_txtReceiveFromHoDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtReceiveFromHoDate2 = this.Ui_txtReceiveFromHoDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtReceiveFromHoDate2.Size = size;
		this.Ui_txtReceiveFromHoDate.TabIndex = 66;
		this.Ui_txtPayAtShopComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtPayAtShopComm = this.Ui_txtPayAtShopComm;
		location = new System.Drawing.Point(561, 208);
		ui_txtPayAtShopComm.Location = location;
		this.Ui_txtPayAtShopComm.Name = "Ui_txtPayAtShopComm";
		this.Ui_txtPayAtShopComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtPayAtShopComm2 = this.Ui_txtPayAtShopComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtPayAtShopComm2.Size = size;
		this.Ui_txtPayAtShopComm.TabIndex = 65;
		this.Ui_txtPayAtShopDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtPayAtShopDate = this.Ui_txtPayAtShopDate;
		location = new System.Drawing.Point(561, 183);
		ui_txtPayAtShopDate.Location = location;
		this.Ui_txtPayAtShopDate.Name = "Ui_txtPayAtShopDate";
		this.Ui_txtPayAtShopDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtPayAtShopDate2 = this.Ui_txtPayAtShopDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtPayAtShopDate2.Size = size;
		this.Ui_txtPayAtShopDate.TabIndex = 64;
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label32;
		location = new System.Drawing.Point(20, 308);
		label55.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label56 = this.Label32;
		size = new System.Drawing.Size(131, 14);
		label56.Size = size;
		this.Label32.TabIndex = 63;
		this.Label32.Text = "Verifying Comments";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label31;
		location = new System.Drawing.Point(20, 283);
		label57.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label58 = this.Label31;
		size = new System.Drawing.Size(109, 14);
		label58.Size = size;
		this.Label31.TabIndex = 62;
		this.Label31.Text = "Verification Date";
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label30;
		location = new System.Drawing.Point(20, 258);
		label59.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label60 = this.Label30;
		size = new System.Drawing.Size(148, 14);
		label60.Size = size;
		this.Label30.TabIndex = 61;
		this.Label30.Text = "Back To Shop From HO";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label61 = this.Label29;
		location = new System.Drawing.Point(20, 233);
		label61.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label62 = this.Label29;
		size = new System.Drawing.Size(130, 14);
		label62.Size = size;
		this.Label29.TabIndex = 60;
		this.Label29.Text = "Decision Comments";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label63 = this.Label28;
		location = new System.Drawing.Point(20, 208);
		label63.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label64 = this.Label28;
		size = new System.Drawing.Size(93, 14);
		label64.Size = size;
		this.Label28.TabIndex = 59;
		this.Label28.Text = "Decision Date";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label27;
		location = new System.Drawing.Point(20, 183);
		label65.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label66 = this.Label27;
		size = new System.Drawing.Size(97, 14);
		label66.Size = size;
		this.Label27.TabIndex = 58;
		this.Label27.Text = "Receving Date";
		this.Ui_txtHoVerifyDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoVerifyDate = this.Ui_txtHoVerifyDate;
		location = new System.Drawing.Point(205, 283);
		ui_txtHoVerifyDate.Location = location;
		this.Ui_txtHoVerifyDate.Name = "Ui_txtHoVerifyDate";
		this.Ui_txtHoVerifyDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoVerifyDate2 = this.Ui_txtHoVerifyDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtHoVerifyDate2.Size = size;
		this.Ui_txtHoVerifyDate.TabIndex = 57;
		this.Ui_txtHoVerifyComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoVerifyComm = this.Ui_txtHoVerifyComm;
		location = new System.Drawing.Point(205, 308);
		ui_txtHoVerifyComm.Location = location;
		this.Ui_txtHoVerifyComm.Multiline = true;
		this.Ui_txtHoVerifyComm.Name = "Ui_txtHoVerifyComm";
		this.Ui_txtHoVerifyComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoVerifyComm2 = this.Ui_txtHoVerifyComm;
		size = new System.Drawing.Size(149, 73);
		ui_txtHoVerifyComm2.Size = size;
		this.Ui_txtHoVerifyComm.TabIndex = 56;
		this.Ui_txtHoDecisionComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoDecisionComm = this.Ui_txtHoDecisionComm;
		location = new System.Drawing.Point(205, 233);
		ui_txtHoDecisionComm.Location = location;
		this.Ui_txtHoDecisionComm.Name = "Ui_txtHoDecisionComm";
		this.Ui_txtHoDecisionComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoDecisionComm2 = this.Ui_txtHoDecisionComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtHoDecisionComm2.Size = size;
		this.Ui_txtHoDecisionComm.TabIndex = 55;
		this.Ui_txtHoSendBkToShopDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoSendBkToShopDate = this.Ui_txtHoSendBkToShopDate;
		location = new System.Drawing.Point(205, 258);
		ui_txtHoSendBkToShopDate.Location = location;
		this.Ui_txtHoSendBkToShopDate.Name = "Ui_txtHoSendBkToShopDate";
		this.Ui_txtHoSendBkToShopDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoSendBkToShopDate2 = this.Ui_txtHoSendBkToShopDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtHoSendBkToShopDate2.Size = size;
		this.Ui_txtHoSendBkToShopDate.TabIndex = 54;
		this.Ui_txtHoDecisionDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoDecisionDate = this.Ui_txtHoDecisionDate;
		location = new System.Drawing.Point(205, 208);
		ui_txtHoDecisionDate.Location = location;
		this.Ui_txtHoDecisionDate.Name = "Ui_txtHoDecisionDate";
		this.Ui_txtHoDecisionDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoDecisionDate2 = this.Ui_txtHoDecisionDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtHoDecisionDate2.Size = size;
		this.Ui_txtHoDecisionDate.TabIndex = 53;
		this.Ui_txtHoReceiveDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtHoReceiveDate = this.Ui_txtHoReceiveDate;
		location = new System.Drawing.Point(205, 183);
		ui_txtHoReceiveDate.Location = location;
		this.Ui_txtHoReceiveDate.Name = "Ui_txtHoReceiveDate";
		this.Ui_txtHoReceiveDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtHoReceiveDate2 = this.Ui_txtHoReceiveDate;
		size = new System.Drawing.Size(149, 22);
		ui_txtHoReceiveDate2.Size = size;
		this.Ui_txtHoReceiveDate.TabIndex = 52;
		this.Ui_lblStatus.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblStatus = this.Ui_lblStatus;
		location = new System.Drawing.Point(205, 125);
		ui_lblStatus.Location = location;
		this.Ui_lblStatus.Name = "Ui_lblStatus";
		this.Ui_lblStatus.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblStatus2 = this.Ui_lblStatus;
		size = new System.Drawing.Size(149, 22);
		ui_lblStatus2.Size = size;
		this.Ui_lblStatus.TabIndex = 50;
		this.Ui_lblIssueDate.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblIssueDate = this.Ui_lblIssueDate;
		location = new System.Drawing.Point(205, 100);
		ui_lblIssueDate.Location = location;
		this.Ui_lblIssueDate.Name = "Ui_lblIssueDate";
		this.Ui_lblIssueDate.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblIssueDate2 = this.Ui_lblIssueDate;
		size = new System.Drawing.Size(149, 22);
		ui_lblIssueDate2.Size = size;
		this.Ui_lblIssueDate.TabIndex = 49;
		this.Ui_lblErfNo.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblErfNo = this.Ui_lblErfNo;
		location = new System.Drawing.Point(205, 75);
		ui_lblErfNo.Location = location;
		this.Ui_lblErfNo.Name = "Ui_lblErfNo";
		this.Ui_lblErfNo.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblErfNo2 = this.Ui_lblErfNo;
		size = new System.Drawing.Size(149, 22);
		ui_lblErfNo2.Size = size;
		this.Ui_lblErfNo.TabIndex = 48;
		this.Ui_lblMemberPhone.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblMemberPhone = this.Ui_lblMemberPhone;
		location = new System.Drawing.Point(561, 150);
		ui_lblMemberPhone.Location = location;
		this.Ui_lblMemberPhone.Name = "Ui_lblMemberPhone";
		this.Ui_lblMemberPhone.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblMemberPhone2 = this.Ui_lblMemberPhone;
		size = new System.Drawing.Size(149, 22);
		ui_lblMemberPhone2.Size = size;
		this.Ui_lblMemberPhone.TabIndex = 47;
		this.Ui_lblMemberAddress.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblMemberAddress = this.Ui_lblMemberAddress;
		location = new System.Drawing.Point(561, 125);
		ui_lblMemberAddress.Location = location;
		this.Ui_lblMemberAddress.Name = "Ui_lblMemberAddress";
		this.Ui_lblMemberAddress.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblMemberAddress2 = this.Ui_lblMemberAddress;
		size = new System.Drawing.Size(149, 22);
		ui_lblMemberAddress2.Size = size;
		this.Ui_lblMemberAddress.TabIndex = 46;
		this.Ui_lblMemberName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblMemberName = this.Ui_lblMemberName;
		location = new System.Drawing.Point(561, 100);
		ui_lblMemberName.Location = location;
		this.Ui_lblMemberName.Name = "Ui_lblMemberName";
		this.Ui_lblMemberName.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblMemberName2 = this.Ui_lblMemberName;
		size = new System.Drawing.Size(149, 22);
		ui_lblMemberName2.Size = size;
		this.Ui_lblMemberName.TabIndex = 45;
		this.Ui_lblMemberCode.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_lblMemberCode = this.Ui_lblMemberCode;
		location = new System.Drawing.Point(561, 75);
		ui_lblMemberCode.Location = location;
		this.Ui_lblMemberCode.Name = "Ui_lblMemberCode";
		this.Ui_lblMemberCode.ReadOnly = true;
		System.Windows.Forms.TextBox ui_lblMemberCode2 = this.Ui_lblMemberCode;
		size = new System.Drawing.Size(149, 22);
		ui_lblMemberCode2.Size = size;
		this.Ui_lblMemberCode.TabIndex = 44;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label25;
		location = new System.Drawing.Point(387, 150);
		label67.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label68 = this.Label25;
		size = new System.Drawing.Size(47, 14);
		label68.Size = size;
		this.Label25.TabIndex = 43;
		this.Label25.Text = "Phone";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label24;
		location = new System.Drawing.Point(387, 125);
		label69.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label70 = this.Label24;
		size = new System.Drawing.Size(58, 14);
		label70.Size = size;
		this.Label24.TabIndex = 42;
		this.Label24.Text = "Address";
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label23;
		location = new System.Drawing.Point(387, 100);
		label71.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label72 = this.Label23;
		size = new System.Drawing.Size(97, 14);
		label72.Size = size;
		this.Label23.TabIndex = 41;
		this.Label23.Text = "Member Name";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label73 = this.Label22;
		location = new System.Drawing.Point(387, 75);
		label73.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label74 = this.Label22;
		size = new System.Drawing.Size(94, 14);
		label74.Size = size;
		this.Label22.TabIndex = 40;
		this.Label22.Text = "Member Code";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label75 = this.Label21;
		location = new System.Drawing.Point(20, 125);
		label75.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label76 = this.Label21;
		size = new System.Drawing.Size(48, 14);
		label76.Size = size;
		this.Label21.TabIndex = 39;
		this.Label21.Text = "Status";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label77 = this.Label20;
		location = new System.Drawing.Point(20, 100);
		label77.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label78 = this.Label20;
		size = new System.Drawing.Size(76, 14);
		label78.Size = size;
		this.Label20.TabIndex = 38;
		this.Label20.Text = "Issue Date";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label79 = this.Label19;
		location = new System.Drawing.Point(20, 75);
		label79.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label80 = this.Label19;
		size = new System.Drawing.Size(46, 14);
		label80.Size = size;
		this.Label19.TabIndex = 37;
		this.Label19.Text = "CCF #";
		this.Ui_txtCustomerComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtCustomerComm = this.Ui_txtCustomerComm;
		location = new System.Drawing.Point(561, 41);
		ui_txtCustomerComm.Location = location;
		this.Ui_txtCustomerComm.Name = "Ui_txtCustomerComm";
		this.Ui_txtCustomerComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtCustomerComm2 = this.Ui_txtCustomerComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtCustomerComm2.Size = size;
		this.Ui_txtCustomerComm.TabIndex = 35;
		this.Ui_txtProductName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtProductName = this.Ui_txtProductName;
		location = new System.Drawing.Point(561, 16);
		ui_txtProductName.Location = location;
		this.Ui_txtProductName.Name = "Ui_txtProductName";
		this.Ui_txtProductName.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtProductName2 = this.Ui_txtProductName;
		size = new System.Drawing.Size(149, 22);
		ui_txtProductName2.Size = size;
		this.Ui_txtProductName.TabIndex = 34;
		this.Ui_txtShopComm.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtShopComm = this.Ui_txtShopComm;
		location = new System.Drawing.Point(205, 41);
		ui_txtShopComm.Location = location;
		this.Ui_txtShopComm.Name = "Ui_txtShopComm";
		this.Ui_txtShopComm.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtShopComm2 = this.Ui_txtShopComm;
		size = new System.Drawing.Size(149, 22);
		ui_txtShopComm2.Size = size;
		this.Ui_txtShopComm.TabIndex = 33;
		this.Ui_txtProductCode.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox ui_txtProductCode = this.Ui_txtProductCode;
		location = new System.Drawing.Point(205, 16);
		ui_txtProductCode.Location = location;
		this.Ui_txtProductCode.Name = "Ui_txtProductCode";
		this.Ui_txtProductCode.ReadOnly = true;
		System.Windows.Forms.TextBox ui_txtProductCode2 = this.Ui_txtProductCode;
		size = new System.Drawing.Size(149, 22);
		ui_txtProductCode2.Size = size;
		this.Ui_txtProductCode.TabIndex = 32;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label81 = this.Label17;
		location = new System.Drawing.Point(387, 41);
		label81.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label82 = this.Label17;
		size = new System.Drawing.Size(139, 14);
		label82.Size = size;
		this.Label17.TabIndex = 31;
		this.Label17.Text = "Customer Comments";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label83 = this.Label16;
		location = new System.Drawing.Point(387, 16);
		label83.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label84 = this.Label16;
		size = new System.Drawing.Size(95, 14);
		label84.Size = size;
		this.Label16.TabIndex = 30;
		this.Label16.Text = "Product Name";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label85 = this.Label15;
		location = new System.Drawing.Point(20, 41);
		label85.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label86 = this.Label15;
		size = new System.Drawing.Size(154, 14);
		label86.Size = size;
		this.Label15.TabIndex = 29;
		this.Label15.Text = "Shopkeeper Comments";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label14;
		location = new System.Drawing.Point(20, 16);
		label87.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label88 = this.Label14;
		size = new System.Drawing.Size(92, 14);
		label88.Size = size;
		this.Label14.TabIndex = 28;
		this.Label14.Text = "Product Code";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label89 = this.Label18;
		location = new System.Drawing.Point(20, 60);
		label89.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label90 = this.Label18;
		size = new System.Drawing.Size(722, 14);
		label90.Size = size;
		this.Label18.TabIndex = 36;
		this.Label18.Text = "-----------------------------------------------------------------------------------------------------------------------------------------------";
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label91 = this.Label26;
		location = new System.Drawing.Point(20, 169);
		label91.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label92 = this.Label26;
		size = new System.Drawing.Size(722, 14);
		label92.Size = size;
		this.Label26.TabIndex = 51;
		this.Label26.Text = "-----------------------------------------------------------------------------------------------------------------------------------------------";
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label93 = this.Label41;
		location = new System.Drawing.Point(20, 378);
		label93.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label94 = this.Label41;
		size = new System.Drawing.Size(722, 14);
		label94.Size = size;
		this.Label41.TabIndex = 80;
		this.Label41.Text = "-----------------------------------------------------------------------------------------------------------------------------------------------";
		this.GroupBox8.Controls.Add(this.Ui_cmdVerify);
		this.GroupBox8.Controls.Add(this.Ui_cmdSendToShop);
		this.GroupBox8.Controls.Add(this.Ui_cmdDecidedAtHO);
		this.GroupBox8.Controls.Add(this.Ui_cmdReceiveAtHO);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox8;
		location = new System.Drawing.Point(8, 206);
		groupBox29.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox8;
		size = new System.Drawing.Size(174, 157);
		groupBox30.Size = size;
		this.GroupBox8.TabIndex = 33;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "HO Proccess";
		this.Ui_cmdVerify.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdVerify = this.Ui_cmdVerify;
		location = new System.Drawing.Point(16, 116);
		ui_cmdVerify.Location = location;
		System.Windows.Forms.Button ui_cmdVerify2 = this.Ui_cmdVerify;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdVerify2.Margin = margin;
		this.Ui_cmdVerify.Name = "Ui_cmdVerify";
		System.Windows.Forms.Button ui_cmdVerify3 = this.Ui_cmdVerify;
		size = new System.Drawing.Size(146, 34);
		ui_cmdVerify3.Size = size;
		this.Ui_cmdVerify.TabIndex = 31;
		this.Ui_cmdVerify.Text = "Verify CCF";
		this.Ui_cmdVerify.UseVisualStyleBackColor = true;
		this.Ui_cmdSendToShop.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdSendToShop = this.Ui_cmdSendToShop;
		location = new System.Drawing.Point(16, 83);
		ui_cmdSendToShop.Location = location;
		System.Windows.Forms.Button ui_cmdSendToShop2 = this.Ui_cmdSendToShop;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdSendToShop2.Margin = margin;
		this.Ui_cmdSendToShop.Name = "Ui_cmdSendToShop";
		System.Windows.Forms.Button ui_cmdSendToShop3 = this.Ui_cmdSendToShop;
		size = new System.Drawing.Size(146, 34);
		ui_cmdSendToShop3.Size = size;
		this.Ui_cmdSendToShop.TabIndex = 30;
		this.Ui_cmdSendToShop.Text = "Sent to Shop";
		this.Ui_cmdSendToShop.UseVisualStyleBackColor = true;
		this.Ui_cmdDecidedAtHO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdDecidedAtHO = this.Ui_cmdDecidedAtHO;
		location = new System.Drawing.Point(16, 50);
		ui_cmdDecidedAtHO.Location = location;
		System.Windows.Forms.Button ui_cmdDecidedAtHO2 = this.Ui_cmdDecidedAtHO;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdDecidedAtHO2.Margin = margin;
		this.Ui_cmdDecidedAtHO.Name = "Ui_cmdDecidedAtHO";
		System.Windows.Forms.Button ui_cmdDecidedAtHO3 = this.Ui_cmdDecidedAtHO;
		size = new System.Drawing.Size(146, 34);
		ui_cmdDecidedAtHO3.Size = size;
		this.Ui_cmdDecidedAtHO.TabIndex = 28;
		this.Ui_cmdDecidedAtHO.Text = "Decided @ HO";
		this.Ui_cmdDecidedAtHO.UseVisualStyleBackColor = true;
		this.Ui_cmdReceiveAtHO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdReceiveAtHO = this.Ui_cmdReceiveAtHO;
		location = new System.Drawing.Point(16, 17);
		ui_cmdReceiveAtHO.Location = location;
		System.Windows.Forms.Button ui_cmdReceiveAtHO2 = this.Ui_cmdReceiveAtHO;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdReceiveAtHO2.Margin = margin;
		this.Ui_cmdReceiveAtHO.Name = "Ui_cmdReceiveAtHO";
		System.Windows.Forms.Button ui_cmdReceiveAtHO3 = this.Ui_cmdReceiveAtHO;
		size = new System.Drawing.Size(146, 34);
		ui_cmdReceiveAtHO3.Size = size;
		this.Ui_cmdReceiveAtHO.TabIndex = 29;
		this.Ui_cmdReceiveAtHO.Text = "Received @ HO";
		this.Ui_cmdReceiveAtHO.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.Ui_cmdTimeBarred);
		this.GroupBox7.Controls.Add(this.Ui_cmdCloseERF);
		this.GroupBox7.Controls.Add(this.Ui_cmdReceiveFromHO);
		this.GroupBox7.Controls.Add(this.Ui_cmdDispatchToHO);
		this.GroupBox7.Controls.Add(this.Ui_cmdPayAtShop);
		this.GroupBox7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox7;
		location = new System.Drawing.Point(7, 12);
		groupBox31.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox7;
		size = new System.Drawing.Size(174, 193);
		groupBox32.Size = size;
		this.GroupBox7.TabIndex = 27;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Shop Proccess";
		this.Ui_cmdTimeBarred.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdTimeBarred = this.Ui_cmdTimeBarred;
		location = new System.Drawing.Point(16, 151);
		ui_cmdTimeBarred.Location = location;
		System.Windows.Forms.Button ui_cmdTimeBarred2 = this.Ui_cmdTimeBarred;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdTimeBarred2.Margin = margin;
		this.Ui_cmdTimeBarred.Name = "Ui_cmdTimeBarred";
		System.Windows.Forms.Button ui_cmdTimeBarred3 = this.Ui_cmdTimeBarred;
		size = new System.Drawing.Size(146, 34);
		ui_cmdTimeBarred3.Size = size;
		this.Ui_cmdTimeBarred.TabIndex = 32;
		this.Ui_cmdTimeBarred.Text = "Time Barred";
		this.Ui_cmdTimeBarred.UseVisualStyleBackColor = true;
		this.Ui_cmdCloseERF.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdCloseERF = this.Ui_cmdCloseERF;
		location = new System.Drawing.Point(16, 118);
		ui_cmdCloseERF.Location = location;
		System.Windows.Forms.Button ui_cmdCloseERF2 = this.Ui_cmdCloseERF;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdCloseERF2.Margin = margin;
		this.Ui_cmdCloseERF.Name = "Ui_cmdCloseERF";
		System.Windows.Forms.Button ui_cmdCloseERF3 = this.Ui_cmdCloseERF;
		size = new System.Drawing.Size(146, 34);
		ui_cmdCloseERF3.Size = size;
		this.Ui_cmdCloseERF.TabIndex = 31;
		this.Ui_cmdCloseERF.Text = "Close CCF";
		this.Ui_cmdCloseERF.UseVisualStyleBackColor = true;
		this.Ui_cmdReceiveFromHO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdReceiveFromHO = this.Ui_cmdReceiveFromHO;
		location = new System.Drawing.Point(16, 85);
		ui_cmdReceiveFromHO.Location = location;
		System.Windows.Forms.Button ui_cmdReceiveFromHO2 = this.Ui_cmdReceiveFromHO;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdReceiveFromHO2.Margin = margin;
		this.Ui_cmdReceiveFromHO.Name = "Ui_cmdReceiveFromHO";
		System.Windows.Forms.Button ui_cmdReceiveFromHO3 = this.Ui_cmdReceiveFromHO;
		size = new System.Drawing.Size(146, 34);
		ui_cmdReceiveFromHO3.Size = size;
		this.Ui_cmdReceiveFromHO.TabIndex = 30;
		this.Ui_cmdReceiveFromHO.Text = "Receive From HO";
		this.Ui_cmdReceiveFromHO.UseVisualStyleBackColor = true;
		this.Ui_cmdDispatchToHO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdDispatchToHO = this.Ui_cmdDispatchToHO;
		location = new System.Drawing.Point(16, 52);
		ui_cmdDispatchToHO.Location = location;
		System.Windows.Forms.Button ui_cmdDispatchToHO2 = this.Ui_cmdDispatchToHO;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdDispatchToHO2.Margin = margin;
		this.Ui_cmdDispatchToHO.Name = "Ui_cmdDispatchToHO";
		System.Windows.Forms.Button ui_cmdDispatchToHO3 = this.Ui_cmdDispatchToHO;
		size = new System.Drawing.Size(146, 34);
		ui_cmdDispatchToHO3.Size = size;
		this.Ui_cmdDispatchToHO.TabIndex = 28;
		this.Ui_cmdDispatchToHO.Text = "Dispatch to HO";
		this.Ui_cmdDispatchToHO.UseVisualStyleBackColor = true;
		this.Ui_cmdPayAtShop.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button ui_cmdPayAtShop = this.Ui_cmdPayAtShop;
		location = new System.Drawing.Point(16, 19);
		ui_cmdPayAtShop.Location = location;
		System.Windows.Forms.Button ui_cmdPayAtShop2 = this.Ui_cmdPayAtShop;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		ui_cmdPayAtShop2.Margin = margin;
		this.Ui_cmdPayAtShop.Name = "Ui_cmdPayAtShop";
		System.Windows.Forms.Button ui_cmdPayAtShop3 = this.Ui_cmdPayAtShop;
		size = new System.Drawing.Size(146, 34);
		ui_cmdPayAtShop3.Size = size;
		this.Ui_cmdPayAtShop.TabIndex = 29;
		this.Ui_cmdPayAtShop.Text = "Pay to Customer @ Shop";
		this.Ui_cmdPayAtShop.UseVisualStyleBackColor = true;
		this.uictrlButtonPanels.Controls.Add(this.btnExit);
		this.uictrlButtonPanels.Controls.Add(this.btnFirst);
		this.uictrlButtonPanels.Controls.Add(this.btnCancel);
		this.uictrlButtonPanels.Controls.Add(this.btnPrevious);
		this.uictrlButtonPanels.Controls.Add(this.btnDelete);
		this.uictrlButtonPanels.Controls.Add(this.btnNext);
		this.uictrlButtonPanels.Controls.Add(this.btnUpdate);
		this.uictrlButtonPanels.Controls.Add(this.btnLast);
		this.uictrlButtonPanels.Controls.Add(this.btnSave);
		this.uictrlButtonPanels.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.uictrlButtonPanels;
		location = new System.Drawing.Point(2, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.uictrlButtonPanels;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.uictrlButtonPanels.Name = "uictrlButtonPanels";
		System.Windows.Forms.Panel panel3 = this.uictrlButtonPanels;
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.uictrlButtonPanels.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(950, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 604);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.uictrlButtonPanels);
		this.Controls.Add(this.TabCustomerClaims);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerClaims";
		this.Text = "Customer Claims";
		this.TabCustomerClaims.ResumeLayout(false);
		this.TabPageNewCustomerClaims.ResumeLayout(false);
		this.grdResult.ResumeLayout(false);
		this.grdResult.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Ui_grdNewERF).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPageCCFSearch.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabSearchResults.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Ui_grdErfProducts).EndInit();
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Ui_grdERF).EndInit();
		this.TabCCFProcessing.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.uictrlButtonPanels.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "GridSaveProducts", TextCompare: false) == 0)
			{
				Ui_grdNewERF.AllowEdit = InheritableBoolean.True;
				Ui_grdNewERF.RootTable.Columns[3].FormatString = "";
				Ui_grdNewERF.RootTable.Columns[3].Visible = false;
				Ui_grdNewERF.RootTable.Columns[2].EditType = EditType.TextBox;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "GridSearchProducts", TextCompare: false) == 0)
			{
				Ui_grdErfProducts.RootTable.Columns[0].FormatString = "";
				Ui_grdErfProducts.RootTable.Columns[0].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[1].FormatString = "";
				Ui_grdErfProducts.RootTable.Columns[1].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[5].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[6].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[7].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[8].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[9].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[10].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[11].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[12].Visible = false;
				Ui_grdErfProducts.RootTable.Columns[13].Visible = false;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
		ui_lstShops.ListItem.DataSource = null;
		ui_lstShops.ListItem.DisplayMember = "Shop";
		ui_lstShops.ListItem.ValueMember = "Shop ID";
		ui_lstShops.ListItem.DataSource = new AtsInventorySnapshotDal().GetShops(ModUtlVariables.gObjUserInfo);
		Ui_lstSelectedCCF.ListItem.Items.Clear();
		Ui_lstSelectedCCF.ListItem.Items.Add("Select Any Value .. ");
		Ui_lstSelectedCCF.ListItem.Items.Add("Dispatched at HO");
		Ui_lstSelectedCCF.ListItem.Items.Add("Received at HO");
		Ui_lstSelectedCCF.ListItem.Items.Add("Decided at HO");
		Ui_lstSelectedCCF.ListItem.Items.Add("Sent back to Shop");
		Ui_lstSelectedCCF.ListItem.Items.Add("Received back at Shop");
		Ui_lstSelectedCCF.ListItem.Items.Add("Verified at HO");
		Ui_lstSelectedCCF.ListItem.Items.Add("Closed CCF");
		Ui_lstSelectedCCF.ListItem.Items.Add("Time Barred CCF");
		Ui_lstSelectedCCF.ListItem.SelectedIndex = 0;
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
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		mobjModel = new CustomerClaimsModel();
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
		{
			mobjModel.ShopIDs = strShops;
		}
		else
		{
			mobjModel.ShopIDs = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		Ui_txtNewErfNo.Text = new CustomerClaimsDAL().GetLatestERFNo(mobjModel).Rows[0][0].ToString();
		Ui_txtNewErfInvoiceNo.Text = "";
		Ui_txtNewErfIssueDate.Value = Conversions.ToDate(Strings.FormatDateTime(CBOCollectionDAL.GetServerDateTime(), DateFormat.ShortDate));
		Ui_txtMember.Text = "";
		Ui_txtNewErfMemberName.Text = "";
		Ui_txtNewErfMemberPhone.Text = "";
		Ui_txtNewErfMemberID.Text = "";
		Ui_txtErfComments.Text = "";
		Ui_txtFromDateSearch.Value = CBOCollectionDAL.GetServerDateTime();
		Ui_txtToDateSearch.Value = CBOCollectionDAL.GetServerDateTime();
		Ui_txtDate.Value = CBOCollectionDAL.GetServerDateTime();
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (Ui_grdNewERF.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterPrdCdInGrdCnt"));
				Ui_txtProductCode.Focus();
			}
			else
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					mobjModel = new CustomerClaimsModel();
					GridEXRow[] rows = Ui_grdNewERF.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						Product product = new Product();
						Product product2 = product;
						product2.ItemName = Conversions.ToString(gridEXRow.Cells[1].Value);
						product2.ProductCode = Conversions.ToString(gridEXRow.Cells[0].Value);
						product2.ProductID = Conversions.ToInteger(gridEXRow.Cells[3].Value);
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[2].Value)))
						{
							product2.Comments = string.Empty;
						}
						else
						{
							product2.Comments = Conversions.ToString(gridEXRow.Cells[2].Value);
						}
						mobjModel.ProductInfo.Add(product);
						product2 = null;
					}
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						mobjModel.ShopIDs = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					}
					else
					{
						mobjModel.ShopIDs = strShops;
					}
					mobjModel.Member.MemberID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtNewErfMemberID.Text, "", TextCompare: false) == 0, 0, Ui_txtNewErfMemberID.Text));
					mobjModel.ERFID = Conversions.ToInteger(Ui_txtNewErfNo.Text);
					mobjModel.ERFNO = Ui_txtNewErfInvoiceNo.Text;
					mobjModel.IssueDate = Ui_txtNewErfIssueDate.Value;
					mobjModel.Comments = Ui_txtErfComments.Text;
					mobjModel.Customer_name = Ui_txtNewErfMemberName.Text;
					mobjModel.mem_Shop_ID = Ui_txtMember.SelectedCustomerShopID;
					mobjModel.ActivityLog.FormAction = "Save";
					mobjModel.ActivityLog.ScreenTitle = "Costomer Claims";
					mobjModel.ActivityLog.LogDate = DateTime.Now;
					mobjModel.ActivityLog.LogGroup = "Shop Activities";
					mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					if (new CustomerClaimsDAL().AddRcords(mobjModel))
					{
						try
						{
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCClaimPosted") + "[ " + Ui_txtNewErfNo.Text.Trim() + "  ]" + ModUtlGlobalFunctions.GetMessageString("gMsgCClaimHasPosted"));
						ReSetControls();
						mobjDTProducts.Clear();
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
		if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3"))
		{
			Ui_txtMemberNoSearch.IsShopUser = true;
			Ui_txtMember.IsShopUser = true;
		}
		else
		{
			Ui_txtMemberNoSearch.IsShopUser = false;
			Ui_txtMember.IsShopUser = false;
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

	private void frmCustomerClaims_Activated(object sender, EventArgs e)
	{
	}

	private void frmCustomerClaims_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmCustomerClaims_KeyDown(object sender, KeyEventArgs e)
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Customer Claims");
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

	private void frmCustomerClaims_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				ui_lstShops.Visible = false;
				Ui_txtMember.FilterByShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				TabCustomerClaims.SelectedTab = TabPageNewCustomerClaims;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				ReSetControls();
			}
			else
			{
				TabCustomerClaims.SelectedTab = TabPageCCFSearch;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			mobjDTProducts = null;
			mobjDTProducts = new DataTable();
			mobjDTProducts.Columns.Add("Product_Code", Type.GetType("System.String"), "");
			mobjDTProducts.Columns.Add("Product_Name", Type.GetType("System.String"), "");
			mobjDTProducts.Columns.Add("Comments", Type.GetType("System.String"), "");
			mobjDTProducts.Columns.Add("Product_ID", Type.GetType("System.Int64"), "");
			mobjDTProducts.Columns.Add("btnRowDelete", Type.GetType("System.String"), "");
			Ui_grdNewERF.DataSource = mobjDTProducts;
			Ui_grdNewERF.RetrieveStructure();
			Ui_grdNewERF.RootTable.Columns[3].Visible = true;
			Ui_grdNewERF.RootTable.Columns["btnRowDelete"].ButtonStyle = ButtonStyle.ButtonCell;
			Ui_grdNewERF.RootTable.Columns["btnRowDelete"].ButtonText = "Delete";
			Ui_grdNewERF.RootTable.Columns["btnRowDelete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			Ui_grdNewERF.RootTable.Columns["btnRowDelete"].Caption = "Delete";
			Ui_grdNewERF.EmptyRows = false;
			ApplyGridSettings("GridSaveProducts");
			Ui_lstSelectedCCF.btnInverse.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Ui_cmdDetailSearch_Click(object sender, EventArgs e)
	{
		mobjModel = new CustomerClaimsModel();
		CustomerClaimsModel customerClaimsModel = mobjModel;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtERFNoSarchFrom.Text.Trim(), "", TextCompare: false) != 0)
		{
			customerClaimsModel.CCFNoSearchFrom = Ui_txtERFNoSarchFrom.Text.Trim();
			customerClaimsModel.CCFNoSearchTo = Ui_txtERFNoSearchTo.Text.Trim();
		}
		customerClaimsModel.FromDateSearch = Conversions.ToDate(Ui_txtFromDateSearch.Text);
		customerClaimsModel.ToDateSearch = Conversions.ToDate(Ui_txtToDateSearch.Text);
		if (Ui_txtMemberNoSearch.txtCustomerCode.Text.Length != 0)
		{
			customerClaimsModel.MemberID = Conversions.ToString(Ui_txtMemberNoSearch.CustomerID);
			customerClaimsModel.mem_Shop_ID = Ui_txtMemberNoSearch.SelectedCustomerShopID;
		}
		else
		{
			customerClaimsModel.MemberID = Conversions.ToString(0);
			customerClaimsModel.mem_Shop_ID = 0;
		}
		if (Ui_chkAllSearch.Checked)
		{
			customerClaimsModel.DateFlag = 0;
		}
		else
		{
			customerClaimsModel.DateFlag = 1;
		}
		if (Ui_optPendingCCF.Checked)
		{
			customerClaimsModel.CCFStatus = "Pending";
			customerClaimsModel.SelectedCCF = "";
		}
		else
		{
			customerClaimsModel.CCFStatus = "Selected";
			customerClaimsModel.SelectedCCF = Ui_lstSelectedCCF.SelectedItems;
		}
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
		{
			customerClaimsModel.ShopIDs = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		else
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strShops, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				ui_lstShops.Focus();
				return;
			}
			customerClaimsModel.ShopIDs = strShops;
		}
		customerClaimsModel.User = ModUtlVariables.gObjUserInfo;
		customerClaimsModel = null;
		object obj = new CustomerClaimsDAL().SearchRecords(mobjModel);
		Ui_grdERF.DataSource = RuntimeHelpers.GetObjectValue(obj);
		if (Ui_grdERF.RowCount > 0)
		{
			Ui_grdERF.RootTable.Columns[7].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
		}
		TabCustomerClaims.SelectedTab = TabSearchResults;
		Ui_grdERF.RootTable.TotalRow = InheritableBoolean.False;
		if (Ui_grdERF.RowCount == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Record Not Found");
		}
	}

	private void ui_lstShops_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		strShops = e.IDs;
	}

	private void Ui_lstSelectedCCF_Click(object sender, EventArgs e)
	{
	}

	private void Ui_lstSelectedCCF_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		strSelectedCCF = e.IDs;
	}

	private void Ui_grdERF_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
				string text = string.Empty;
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
				}
				e.Row.Cells[3].Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " (", Ui_grdERF.GetTotal(Ui_grdERF.RootTable.Columns[3], AggregateFunction.Count)), ") "));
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

	private void Ui_grdERF_SelectionChanged(object sender, EventArgs e)
	{
		if (Ui_grdERF.RowCount == 0)
		{
			return;
		}
		checked
		{
			if (Ui_grdERF.GetRow().RowType == RowType.TotalRow)
			{
				Ui_grdERF.Row -= 1;
			}
			else
			{
				if (Ui_grdERF.RowCount <= 0)
				{
					return;
				}
				mobjModel = new CustomerClaimsModel();
				CustomerClaimsModel customerClaimsModel = mobjModel;
				customerClaimsModel.ERFID = Conversions.ToInteger(Ui_grdERF.GetRow().Cells[0].Text);
				customerClaimsModel.ShopIDs = Ui_grdERF.GetRow().Cells[2].Text;
				if (Ui_optPendingCCF.Checked)
				{
					customerClaimsModel.CCFStatus = "Pending";
					customerClaimsModel.SelectedCCF = "";
				}
				else
				{
					customerClaimsModel.CCFStatus = "Selected";
					customerClaimsModel.SelectedCCF = Ui_lstSelectedCCF.SelectedItems;
				}
				customerClaimsModel = null;
				DataTable dataTable = new CustomerClaimsDAL().SearchRecordsDetail(mobjModel);
				object obj = new DataColumn("Status", typeof(string));
				DataColumnCollection columns = dataTable.Columns;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
				bool[] array2 = new bool[1] { true };
				NewLateBinding.LateCall(columns, null, "Add", array, null, null, array2, IgnoreReturn: true);
				if (array2[0])
				{
					obj = RuntimeHelpers.GetObjectValue(array[0]);
				}
				dataTable.AcceptChanges();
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
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Pay at shop"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Pay At Shop";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Time Barred"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Time Barred";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Close At Shop"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Close At Shop";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Verified At Ho"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Verified At Ho";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Received At Shop"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Received  At Shop";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Sent to Shop"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Sent to Shop";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Decided At HO"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Decided At HO";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Received At HO"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Received At HO";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2]["Dispatched to HO"], 1, TextCompare: false))
					{
						dataTable.Rows[num2]["Status"] = "Dispatched to HO";
					}
					else
					{
						dataTable.Rows[num2]["Status"] = "Pending";
					}
					num2++;
				}
				Ui_grdErfProducts.DataSource = dataTable;
				Ui_grdErfProducts.RetrieveStructure();
				ApplyGridSettings("GridSearchProducts");
				Ui_grdErfProducts.RootTable.TotalRow = InheritableBoolean.False;
			}
		}
	}

	private void TabCCFProcessing_Click(object sender, EventArgs e)
	{
		if (TabCustomerClaims.SelectedIndex != 0)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		else
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		if (TabCustomerClaims.SelectedIndex == 1)
		{
			Ui_optSelectedCCF.Checked = true;
		}
		if (TabCustomerClaims.SelectedIndex == 3)
		{
			ProcessTabPage();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				int num = 1;
				if (mobjDTProducts.Rows.Count > 0)
				{
					int num2 = mobjDTProducts.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Conversions.ToDouble(mobjDTProducts.Rows[num3][3].ToString()) == (double)txtProductCode.ProductItemID)
						{
							num = 0;
							break;
						}
						num3++;
					}
					if (num == 0)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProdExistsInGridValidation"));
						return;
					}
				}
				DataRow dataRow = mobjDTProducts.NewRow();
				dataRow["Product_Code"] = txtProductCode.ProductCode;
				dataRow["Product_Name"] = txtProductCode.ProductName;
				dataRow["Product_ID"] = txtProductCode.ProductItemID;
				mobjDTProducts.Rows.Add(dataRow);
				Ui_grdNewERF.DataSource = mobjDTProducts;
				Ui_grdNewERF.Refetch();
				ApplyGridSettings();
				Ui_grdNewERF.MoveLast();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Ui_txtMember_GetCustomer(uiCtrlCustomerCode sender)
	{
		Ui_txtNewErfMemberID.Text = Conversions.ToString(Ui_txtMember.CustomerID);
		Ui_txtNewErfMemberName.Text = Ui_txtMember.CustomerName;
		Ui_txtNewErfMemberPhone.Text = Ui_txtMember.MobilePhone;
		Ui_txtComments.Focus();
	}

	private void Ui_cmdPayAtShop_Click(object sender, EventArgs e)
	{
		mobjModel = new CustomerClaimsModel();
		CustomerClaimsModel customerClaimsModel = mobjModel;
		customerClaimsModel.Comments = Ui_txtComments.Text;
		customerClaimsModel.ToDate = Ui_txtDate.Value;
		customerClaimsModel.CurrentPrice = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtCurrentPrice.Text, "", TextCompare: false) == 0, 0, Ui_txtCurrentPrice.Text));
		customerClaimsModel.Discount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtDiscount.Text, "", TextCompare: false) == 0, 0, Ui_txtDiscount.Text));
		customerClaimsModel.MemberPercentage = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtMemberPercent.Text, "", TextCompare: false) == 0, 0, Ui_txtMemberPercent.Text));
		customerClaimsModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
		if (Ui_optAcceptedByHOAlter.Checked)
		{
			customerClaimsModel.HODecision = 1.0;
		}
		else if (Ui_optAcceptedByHOPayBack.Checked)
		{
			customerClaimsModel.HODecision = 2.0;
		}
		else if (Ui_optRejectedByHO.Checked)
		{
			customerClaimsModel.HODecision = 3.0;
		}
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
		{
			mobjModel.ShopIDs = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		else
		{
			mobjModel.ShopIDs = Ui_grdERF.GetRow().Cells[2].Text;
		}
		customerClaimsModel.Erf_Item_ID = Conversions.ToInteger(Ui_grdErfProducts.GetRow().Cells[0].Value);
		customerClaimsModel = null;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdPayAtShop.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_Pay_At_Shop(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdDispatchToHO.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_DispatchToHO(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdReceiveFromHO.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_ReceiveFromHO(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdCloseERF.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_CloseERF(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdTimeBarred.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_TimeBarred(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdReceiveAtHO.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_ReceiveAtHO(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdDecidedAtHO.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_DecidedAtHO(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdSendToShop.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_SendToShop(mobjModel) ? 1 : 0);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, Ui_cmdVerify.Name, TextCompare: false) == 0)
		{
			int num = 0 - (new CustomerClaimsDAL().UpdateStatus_Verify(mobjModel) ? 1 : 0);
		}
		ProcessTabPage();
	}

	private void frmCustomerClaims_Resize(object sender, EventArgs e)
	{
	}

	private void TabCustomerClaims_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.TabPage.Name, TabPageNewCustomerClaims.Name, TextCompare: false) == 0)
		{
			e.Cancel = true;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.TabPage.Name, TabSearchResults.Name, TextCompare: false) == 0 && Ui_grdERF.RowCount <= 0)
		{
			e.Cancel = true;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.TabPage.Name, TabCCFProcessing.Name, TextCompare: false) == 0 && Ui_grdErfProducts.SelectedItems.Count <= 0)
		{
			e.Cancel = true;
		}
	}

	private void Ui_optPendingCCF_CheckedChanged(object sender, EventArgs e)
	{
		if (Ui_optPendingCCF.Checked)
		{
			Ui_lstSelectedCCF.Enabled = false;
		}
	}

	private void Ui_optSelectedCCF_CheckedChanged(object sender, EventArgs e)
	{
		if (Ui_optSelectedCCF.Checked)
		{
			Ui_lstSelectedCCF.Enabled = true;
			Ui_lstSelectedCCF.ListItem.SelectedIndex = 0;
		}
	}

	private void Ui_chkAllSearch_CheckedChanged(object sender, EventArgs e)
	{
		if (Ui_chkAllSearch.Checked)
		{
			Ui_txtFromDateSearch.Enabled = false;
			Ui_txtToDateSearch.Enabled = false;
		}
		else
		{
			Ui_txtToDateSearch.Enabled = true;
			Ui_txtFromDateSearch.Enabled = true;
		}
	}

	private void Ui_txtERFNoSarchFrom_LostFocus(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtERFNoSarchFrom.Text, "", TextCompare: false) != 0)
		{
			Ui_txtERFNoSearchTo.Text = Ui_txtERFNoSarchFrom.Text;
		}
	}

	private void Ui_txtERFNoSearchTo_LostFocus(object sender, EventArgs e)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtERFNoSearchTo.Text.Trim(), "", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Ui_txtERFNoSarchFrom.Text.Trim(), "", TextCompare: false) != 0) ? true : false)
		{
			Ui_txtERFNoSearchTo.Text = Ui_txtERFNoSarchFrom.Text;
		}
	}

	public void ProcessTabPage()
	{
		Ui_cmdPayAtShop.Enabled = false;
		Ui_cmdDispatchToHO.Enabled = false;
		Ui_cmdReceiveFromHO.Enabled = false;
		Ui_cmdCloseERF.Enabled = false;
		Ui_cmdTimeBarred.Enabled = false;
		Ui_cmdReceiveAtHO.Enabled = false;
		Ui_cmdDecidedAtHO.Enabled = false;
		Ui_cmdSendToShop.Enabled = false;
		Ui_cmdVerify.Enabled = false;
		Ui_optAcceptedByShop.Enabled = false;
		Ui_optAcceptedByShop.Checked = false;
		Ui_optAcceptedByHOAlter.Enabled = false;
		Ui_optAcceptedByHOAlter.Checked = false;
		Ui_optAcceptedByHOPayBack.Enabled = false;
		Ui_optAcceptedByHOPayBack.Checked = false;
		Ui_optRejectedByHO.Enabled = false;
		Ui_optRejectedByHO.Checked = false;
		mobjModel = new CustomerClaimsModel();
		CustomerClaimsModel customerClaimsModel = mobjModel;
		customerClaimsModel.ERFID = Conversions.ToInteger(Ui_grdErfProducts.GetRow().Cells[0].Text);
		customerClaimsModel.ShopIDs = Ui_grdERF.GetRow().Cells[2].Text;
		customerClaimsModel = null;
		DataTable customerClaims = new CustomerClaimsDAL().GetCustomerClaims(mobjModel);
		DataTable dataTable = customerClaims;
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Current_Price"])))
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] ='" + Ui_grdErfProducts.GetRow().Cells[1].Text + "'");
			Ui_txtCurrentPrice.Text = filterDataFromDataTable[0]["Cost Price"].ToString();
			if ((Conversions.ToDouble(Ui_grdERF.GetRow().Cells[1].Text) != 0.0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))) ? true : false)
			{
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], "[Customer ID] ='" + Ui_grdERF.GetRow().Cells[1].Text + "'");
				Ui_txtMemberPercent.Text = filterDataFromDataTable[0]["Discount Percentage"].ToString();
			}
			else
			{
				Ui_txtMemberPercent.Text = Conversions.ToString(0);
			}
			TextBox ui_txtDiscount = Ui_txtDiscount;
			int shopID = Conversions.ToInteger(Ui_grdERF.GetRow().Cells[2].Text);
			int productItemID = Conversions.ToInteger(Ui_grdErfProducts.GetRow().Cells[1].Text);
			DateTime saleDateTime = Conversions.ToDate(Ui_grdERF.GetRow().Cells[7].Text);
			double dblItemPrice = Conversion.Val(Ui_txtCurrentPrice.Text);
			int QtyofX = 0;
			bool IsBuyXGetYFreeDisc = false;
			int DiscountType = 0;
			int _DiscountID = default(int);
			ui_txtDiscount.Text = Conversions.ToString(SaleAndReturnDAL.GetSKUDiscountValue(shopID, productItemID, saleDateTime, dblItemPrice, 1.0, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType));
			int num = checked((int)Math.Round((Conversion.Val(Ui_txtCurrentPrice.Text) - Conversion.Val(Ui_txtDiscount.Text)) * Conversion.Val(Ui_txtMemberPercent.Text) / 100.0));
			Ui_txtNetPrice.Text = Conversions.ToString(Conversion.Val(Ui_txtCurrentPrice.Text) - Conversion.Val(Ui_txtDiscount.Text) - (double)num);
		}
		else
		{
			Ui_txtCurrentPrice.Text = dataTable.Rows[0]["Current_Price"].ToString();
			Ui_txtDiscount.Text = dataTable.Rows[0]["Discount"].ToString();
			Ui_txtMemberPercent.Text = dataTable.Rows[0]["Member_Percentage"].ToString();
		}
		if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ho_decision"])))
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["ho_decision"], "0", TextCompare: false))
			{
				Ui_optAcceptedByShop.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["ho_decision"], "1", TextCompare: false))
			{
				Ui_optAcceptedByHOAlter.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["ho_decision"], "2", TextCompare: false))
			{
				Ui_optAcceptedByHOPayBack.Checked = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["ho_decision"], "3", TextCompare: false))
			{
				Ui_optRejectedByHO.Checked = true;
			}
		}
		if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ho_decision"])))
		{
			Ui_lblStatus.Text = "Verified";
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Close_at_shop_date"])) | Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["time_barred_date"])))
		{
			if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Close_at_shop_date"])))
			{
				Ui_lblStatus.Text = "Closed: To be Verify";
			}
			else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["time_barred_date"])))
			{
				Ui_lblStatus.Text = "Time Barred: To be Verify";
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				Ui_cmdVerify.Enabled = true;
				Ui_txtComments.Enabled = true;
				Ui_txtComments.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["recv_at_shop_from_ho_date"])))
		{
			Ui_lblStatus.Text = "Waiting for customer";
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				Ui_cmdCloseERF.Enabled = true;
				Ui_cmdTimeBarred.Enabled = true;
				if (Ui_optAcceptedByHOPayBack.Checked)
				{
					Ui_txtMemberPercent.ReadOnly = false;
					Ui_txtMemberPercent.BackColor = Color.White;
					Ui_txtNetPrice.ReadOnly = false;
					Ui_txtNetPrice.BackColor = Color.White;
				}
				else
				{
					Ui_txtMemberPercent.Text = Conversions.ToString(0);
					Ui_txtNetPrice.Text = Conversions.ToString(0);
					Ui_txtMemberPercent.ReadOnly = true;
					Ui_txtMemberPercent.BackColor = Color.Cyan;
					Ui_txtNetPrice.ReadOnly = true;
					Ui_txtNetPrice.BackColor = Color.Cyan;
				}
				Ui_txtComments.Enabled = true;
				Ui_txtComments.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["send_to_shop_date"])))
		{
			Ui_lblStatus.Text = "Comming from HO";
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				Ui_cmdReceiveFromHO.Enabled = true;
				Ui_txtDate.Enabled = true;
				Ui_txtDate.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["decision_at_ho_date"])))
		{
			Ui_lblStatus.Text = "Decided at HO";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				Ui_cmdSendToShop.Enabled = true;
				Ui_txtDate.Enabled = true;
				Ui_txtDate.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["recv_at_ho_date"])))
		{
			Ui_lblStatus.Text = "Under HO consideration";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				Ui_cmdDecidedAtHO.Enabled = true;
				Ui_optAcceptedByShop.Enabled = false;
				Ui_optAcceptedByHOAlter.Enabled = true;
				Ui_optAcceptedByHOPayBack.Enabled = true;
				Ui_optRejectedByHO.Enabled = true;
				Ui_txtDate.Enabled = true;
				Ui_txtDate.BackColor = Color.White;
				Ui_txtComments.Enabled = true;
				Ui_txtComments.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Pay_AT_shop_date"])))
		{
			Ui_lblStatus.Text = "Paid at Shop";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				Ui_cmdVerify.Enabled = true;
				Ui_txtDate.Enabled = true;
				Ui_txtDate.BackColor = Color.White;
				Ui_txtComments.Enabled = true;
				Ui_txtComments.BackColor = Color.White;
			}
		}
		else if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["disp_to_ho_date"])))
		{
			Ui_lblStatus.Text = "Going to HO";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				Ui_cmdReceiveAtHO.Enabled = true;
				Ui_txtDate.Enabled = true;
				Ui_txtDate.BackColor = Color.White;
			}
		}
		else
		{
			Ui_lblStatus.Text = "Received from Customer";
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				Ui_cmdPayAtShop.Enabled = true;
				Ui_cmdDispatchToHO.Enabled = true;
				Ui_optAcceptedByShop.Enabled = true;
				Ui_optAcceptedByHOAlter.Enabled = false;
				Ui_optAcceptedByHOPayBack.Enabled = false;
				Ui_optRejectedByHO.Enabled = false;
				Ui_txtMemberPercent.ReadOnly = false;
				Ui_txtMemberPercent.BackColor = Color.White;
				Ui_txtNetPrice.ReadOnly = false;
				Ui_txtNetPrice.BackColor = Color.White;
				Ui_txtComments.Enabled = true;
				Ui_txtComments.BackColor = Color.White;
			}
		}
		Ui_txtProductCode.Text = Ui_grdErfProducts.GetRow().Cells[3].Text;
		Ui_txtProductName.Text = Ui_grdErfProducts.GetRow().Cells[2].Text;
		Ui_txtCustomerComm.Text = Ui_grdErfProducts.GetRow().Cells[4].Text;
		Ui_txtShopComm.Text = Ui_grdERF.GetRow().Cells[8].Text;
		Ui_lblErfNo.Text = Ui_grdERF.GetRow().Cells[4].Text;
		Ui_lblIssueDate.Text = Ui_grdERF.GetRow().Cells[7].Text;
		Ui_lblMemberCode.Text = Ui_grdERF.GetRow().Cells[5].Text;
		Ui_lblMemberName.Text = Ui_grdERF.GetRow().Cells[6].Text;
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["MemberAddress"])))
		{
			Ui_lblMemberAddress.Text = "";
		}
		else
		{
			Ui_lblMemberAddress.Text = dataTable.Rows[0]["MemberAddress"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["MemberPhone"])))
		{
			Ui_lblMemberPhone.Text = "";
		}
		else
		{
			Ui_lblMemberPhone.Text = dataTable.Rows[0]["MemberPhone"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["recv_at_ho_date"])))
		{
			Ui_txtHoReceiveDate.Text = "";
		}
		else
		{
			Ui_txtHoReceiveDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["recv_at_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["decision_at_ho_date"])))
		{
			Ui_txtHoDecisionDate.Text = "";
		}
		else
		{
			Ui_txtHoDecisionDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["decision_at_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["decision_at_ho_date"])))
		{
			Ui_txtHoDecisionDate.Text = "";
		}
		else
		{
			Ui_txtHoDecisionDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["decision_at_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["decision_at_ho_comm"])))
		{
			Ui_txtHoDecisionComm.Text = "";
		}
		else
		{
			Ui_txtHoDecisionComm.Text = dataTable.Rows[0]["decision_at_ho_comm"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["send_to_shop_date"])))
		{
			Ui_txtHoSendBkToShopDate.Text = "";
		}
		else
		{
			Ui_txtHoSendBkToShopDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["send_to_shop_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["verify_at_ho_date"])))
		{
			Ui_txtHoVerifyDate.Text = "";
		}
		else
		{
			Ui_txtHoVerifyDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["verify_at_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["verify_at_ho_comm"])))
		{
			Ui_txtHoVerifyComm.Text = "";
		}
		else
		{
			Ui_txtHoVerifyComm.Text = dataTable.Rows[0]["verify_at_ho_comm"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Pay_AT_shop_date"])))
		{
			Ui_txtPayAtShopDate.Text = "";
		}
		else
		{
			Ui_txtPayAtShopDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["Pay_AT_shop_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["pay_at_shop_comm"])))
		{
			Ui_txtPayAtShopComm.Text = "";
		}
		else
		{
			Ui_txtPayAtShopComm.Text = dataTable.Rows[0]["pay_at_shop_comm"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["disp_to_ho_date"])))
		{
			Ui_txtDispatchToHoDate.Text = "";
		}
		else
		{
			Ui_txtDispatchToHoDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["disp_to_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["recv_at_shop_from_ho_date"])))
		{
			Ui_txtReceiveFromHoDate.Text = "";
		}
		else
		{
			Ui_txtReceiveFromHoDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["recv_at_shop_from_ho_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Close_at_shop_date"])))
		{
			Ui_txtCloseErfDate.Text = "";
		}
		else
		{
			Ui_txtCloseErfDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["Close_at_shop_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Close_at_shop_comm"])))
		{
			Ui_txtCloseErfComm.Text = "";
		}
		else
		{
			Ui_txtCloseErfComm.Text = dataTable.Rows[0]["Close_at_shop_comm"].ToString();
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["time_barred_date"])))
		{
			Ui_txtTimeBarredDate.Text = "";
		}
		else
		{
			Ui_txtTimeBarredDate.Text = Strings.FormatDateTime(Conversions.ToDate(dataTable.Rows[0]["time_barred_date"]), DateFormat.ShortDate);
		}
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["time_barred_comm"])))
		{
			Ui_txtTimeBarredComm.Text = "";
		}
		else
		{
			Ui_txtTimeBarredComm.Text = dataTable.Rows[0]["time_barred_comm"].ToString();
		}
		if (Information.IsDate(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Pay_AT_shop_date"])))
		{
			Ui_optAcceptedByShop.Checked = true;
			Ui_optAcceptedByShop.Enabled = false;
			Ui_optAcceptedByHOAlter.Enabled = false;
			Ui_optAcceptedByHOPayBack.Enabled = false;
			Ui_optRejectedByHO.Enabled = false;
		}
		else if (Ui_cmdDecidedAtHO.Enabled)
		{
			Ui_optAcceptedByShop.Enabled = false;
			Ui_optAcceptedByHOAlter.Enabled = true;
			Ui_optAcceptedByHOPayBack.Enabled = true;
			Ui_optRejectedByHO.Enabled = true;
		}
		Ui_txtDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime());
		Ui_txtComments.Text = "";
		dataTable = null;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Ui_grdErfProducts_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
				string text = string.Empty;
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
				}
				e.Row.Cells[3].Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " (", Ui_grdErfProducts.GetTotal(Ui_grdErfProducts.RootTable.Columns[3], AggregateFunction.Count)), ") "));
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

	private void Ui_grdNewERF_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		Ui_grdNewERF.AllowDelete = InheritableBoolean.True;
		mobjDTProducts.Rows[Ui_grdNewERF.Row].Delete();
		Ui_grdNewERF.DataSource = mobjDTProducts;
		Ui_grdNewERF.Refetch();
	}

	private void Ui_txtNewErfMemberPhone_TextChanged(object sender, EventArgs e)
	{
	}
}
