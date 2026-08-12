using System;
using System.Collections;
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
public class frmShopAccountingTransaction : Form, IGeneral
{
	public enum EnumGridAccountTransaction
	{
		AccountRecordID,
		Dated,
		ChargeToID,
		ChargeTo,
		GST,
		Amount,
		TotalAmount,
		Comments,
		SaleID,
		ShopID,
		CreditFor,
		POSCode,
		CustomerId
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabAccountingTransaction")]
	private TabControl _TabAccountingTransaction;

	[AccessedThroughProperty("TabPgAcctTransaction")]
	private TabPage _TabPgAcctTransaction;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cboChargeToAccount")]
	private ComboBox _cboChargeToAccount;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[AccessedThroughProperty("lblChargeToAccount")]
	private Label _lblChargeToAccount;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("lblTransactionDate")]
	private Label _lblTransactionDate;

	[AccessedThroughProperty("txtOpeningBalance")]
	private TextBox _txtOpeningBalance;

	[AccessedThroughProperty("lblOpeningBal")]
	private Label _lblOpeningBal;

	[AccessedThroughProperty("btnCloseAccount")]
	private Button _btnCloseAccount;

	[AccessedThroughProperty("lblDisplaySearchFor")]
	private Label _lblDisplaySearchFor;

	[AccessedThroughProperty("dtSearchDate")]
	private DateTimePicker _dtSearchDate;

	[AccessedThroughProperty("grpBoxMain")]
	private GroupBox _grpBoxMain;

	[AccessedThroughProperty("dtTransactionDate")]
	private DateTimePicker _dtTransactionDate;

	[AccessedThroughProperty("lblQty")]
	private Label _lblQty;

	[AccessedThroughProperty("lblDailyQuantity")]
	private Label _lblDailyQuantity;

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

	[AccessedThroughProperty("txtCashDifference")]
	private TextBox _txtCashDifference;

	[AccessedThroughProperty("lblCashDifference")]
	private Label _lblCashDifference;

	[AccessedThroughProperty("txtPhysicalCash")]
	private TextBox _txtPhysicalCash;

	[AccessedThroughProperty("lblPhysicalCash")]
	private Label _lblPhysicalCash;

	[AccessedThroughProperty("txtSystemCash")]
	private TextBox _txtSystemCash;

	[AccessedThroughProperty("lblSystemCash")]
	private Label _lblSystemCash;

	[AccessedThroughProperty("txtCreditValue")]
	private TextBox _txtCreditValue;

	[AccessedThroughProperty("lblCreditValue")]
	private Label _lblCreditValue;

	[AccessedThroughProperty("txtOpeningAmount")]
	private TextBox _txtOpeningAmount;

	[AccessedThroughProperty("lblOpeningAmount")]
	private Label _lblOpeningAmount;

	[AccessedThroughProperty("lblPOSCode")]
	private Label _lblPOSCode;

	[AccessedThroughProperty("cboPOSCode")]
	private ComboBox _cboPOSCode;

	[AccessedThroughProperty("txtGST")]
	private TextBox _txtGST;

	[AccessedThroughProperty("lblGST")]
	private Label _lblGST;

	[AccessedThroughProperty("txtAmt")]
	private TextBox _txtAmt;

	[AccessedThroughProperty("lblAmt")]
	private Label _lblAmt;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnReportNew")]
	private Button _btnReportNew;

	private ShopAccountTransaction mobjModelShopAcctTransaction;

	private NameValueCollection mobjControlList;

	private SMSConfigurationDAL objdall;

	private DateTime FromDate;

	private ToolTip toolTip1;

	internal virtual TabControl TabAccountingTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAccountingTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAccountingTransaction = value;
		}
	}

	internal virtual TabPage TabPgAcctTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAcctTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAcctTransaction = value;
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

	internal virtual ComboBox cboChargeToAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboChargeToAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboChargeToAccount_SelectedValueChanged;
			if (_cboChargeToAccount != null)
			{
				_cboChargeToAccount.SelectedValueChanged -= value2;
			}
			_cboChargeToAccount = value;
			if (_cboChargeToAccount != null)
			{
				_cboChargeToAccount.SelectedValueChanged += value2;
			}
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

	internal virtual Label lblAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAmount = value;
		}
	}

	internal virtual Label lblChargeToAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblChargeToAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblChargeToAccount = value;
		}
	}

	internal virtual TextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmount = value;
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

	internal virtual Label lblTransactionDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransactionDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransactionDate = value;
		}
	}

	internal virtual TextBox txtOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpeningBalance = value;
		}
	}

	internal virtual Label lblOpeningBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningBal = value;
		}
	}

	internal virtual Button btnCloseAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseAccount_Click;
			if (_btnCloseAccount != null)
			{
				_btnCloseAccount.Click -= value2;
			}
			_btnCloseAccount = value;
			if (_btnCloseAccount != null)
			{
				_btnCloseAccount.Click += value2;
			}
		}
	}

	internal virtual Label lblDisplaySearchFor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDisplaySearchFor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDisplaySearchFor = value;
		}
	}

	internal virtual DateTimePicker dtSearchDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSearchDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSearchDate = value;
		}
	}

	internal virtual GroupBox grpBoxMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxMain = value;
		}
	}

	internal virtual DateTimePicker dtTransactionDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtTransactionDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtTransactionDate = value;
		}
	}

	internal virtual Label lblQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty = value;
		}
	}

	internal virtual Label lblDailyQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDailyQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDailyQuantity = value;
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

	internal virtual TextBox txtCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashDifference = value;
		}
	}

	internal virtual Label lblCashDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashDifference = value;
		}
	}

	internal virtual TextBox txtPhysicalCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhysicalCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhysicalCash = value;
		}
	}

	internal virtual Label lblPhysicalCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhysicalCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhysicalCash = value;
		}
	}

	internal virtual TextBox txtSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSystemCash = value;
		}
	}

	internal virtual Label lblSystemCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSystemCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSystemCash = value;
		}
	}

	internal virtual TextBox txtCreditValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditValue = value;
		}
	}

	internal virtual Label lblCreditValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditValue = value;
		}
	}

	internal virtual TextBox txtOpeningAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOpeningAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOpeningAmount = value;
		}
	}

	internal virtual Label lblOpeningAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningAmount = value;
		}
	}

	internal virtual Label lblPOSCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPOSCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPOSCode = value;
		}
	}

	internal virtual ComboBox cboPOSCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPOSCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboPOSCode_SelectedIndexChanged;
			if (_cboPOSCode != null)
			{
				_cboPOSCode.SelectedIndexChanged -= value2;
			}
			_cboPOSCode = value;
			if (_cboPOSCode != null)
			{
				_cboPOSCode.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox txtGST
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGST;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAmt_LostFocus;
			if (_txtGST != null)
			{
				_txtGST.LostFocus -= value2;
			}
			_txtGST = value;
			if (_txtGST != null)
			{
				_txtGST.LostFocus += value2;
			}
		}
	}

	internal virtual Label lblGST
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGST;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGST = value;
		}
	}

	internal virtual TextBox txtAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAmt_LostFocus;
			if (_txtAmt != null)
			{
				_txtAmt.LostFocus -= value2;
			}
			_txtAmt = value;
			if (_txtAmt != null)
			{
				_txtAmt.LostFocus += value2;
			}
		}
	}

	internal virtual Label lblAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAmt = value;
		}
	}

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtFromDate = value;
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

	internal virtual Button btnReportNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReportNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReportNew_Click;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click -= value2;
			}
			_btnReportNew = value;
			if (_btnReportNew != null)
			{
				_btnReportNew.Click += value2;
			}
		}
	}

	public frmShopAccountingTransaction()
	{
		base.Activated += frmShopAccountingTransaction_Activated;
		base.FormClosing += frmShopAccountingTransaction_FormClosing;
		base.KeyDown += frmShopAccountingTransaction_KeyDown;
		base.Load += frmShopAccountingTransaction_Load;
		base.Resize += frmShopAccountingTransaction_Resize;
		base.Load += Form1_Load;
		__ENCAddToList(this);
		objdall = new SMSConfigurationDAL();
		FromDate = default(DateTime);
		toolTip1 = new ToolTip();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopAccountingTransaction));
		this.TabAccountingTransaction = new System.Windows.Forms.TabControl();
		this.TabPgAcctTransaction = new System.Windows.Forms.TabPage();
		this.txtCashDifference = new System.Windows.Forms.TextBox();
		this.lblCashDifference = new System.Windows.Forms.Label();
		this.txtPhysicalCash = new System.Windows.Forms.TextBox();
		this.lblPhysicalCash = new System.Windows.Forms.Label();
		this.txtSystemCash = new System.Windows.Forms.TextBox();
		this.lblSystemCash = new System.Windows.Forms.Label();
		this.txtCreditValue = new System.Windows.Forms.TextBox();
		this.lblCreditValue = new System.Windows.Forms.Label();
		this.txtOpeningAmount = new System.Windows.Forms.TextBox();
		this.lblOpeningAmount = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboPOSCode = new System.Windows.Forms.ComboBox();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblPOSCode = new System.Windows.Forms.Label();
		this.grpBoxMain = new System.Windows.Forms.GroupBox();
		this.txtGST = new System.Windows.Forms.TextBox();
		this.lblGST = new System.Windows.Forms.Label();
		this.txtAmt = new System.Windows.Forms.TextBox();
		this.lblAmt = new System.Windows.Forms.Label();
		this.lblQty = new System.Windows.Forms.Label();
		this.lblDailyQuantity = new System.Windows.Forms.Label();
		this.dtTransactionDate = new System.Windows.Forms.DateTimePicker();
		this.lblTransactionDate = new System.Windows.Forms.Label();
		this.lblChargeToAccount = new System.Windows.Forms.Label();
		this.cboChargeToAccount = new System.Windows.Forms.ComboBox();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.lblAmount = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtOpeningBalance = new System.Windows.Forms.TextBox();
		this.lblOpeningBal = new System.Windows.Forms.Label();
		this.btnCloseAccount = new System.Windows.Forms.Button();
		this.lblDisplaySearchFor = new System.Windows.Forms.Label();
		this.dtSearchDate = new System.Windows.Forms.DateTimePicker();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnReportNew = new System.Windows.Forms.Button();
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
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabAccountingTransaction.SuspendLayout();
		this.TabPgAcctTransaction.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpBoxMain.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabAccountingTransaction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabAccountingTransaction.Controls.Add(this.TabPgAcctTransaction);
		System.Windows.Forms.TabControl tabAccountingTransaction = this.TabAccountingTransaction;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabAccountingTransaction.Location = location;
		System.Windows.Forms.TabControl tabAccountingTransaction2 = this.TabAccountingTransaction;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabAccountingTransaction2.Margin = margin;
		this.TabAccountingTransaction.Name = "TabAccountingTransaction";
		System.Windows.Forms.TabControl tabAccountingTransaction3 = this.TabAccountingTransaction;
		location = new System.Drawing.Point(0, 0);
		tabAccountingTransaction3.Padding = location;
		this.TabAccountingTransaction.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAccountingTransaction4 = this.TabAccountingTransaction;
		System.Drawing.Size size = new System.Drawing.Size(1028, 555);
		tabAccountingTransaction4.Size = size;
		this.TabAccountingTransaction.TabIndex = 6;
		this.TabPgAcctTransaction.Controls.Add(this.txtCashDifference);
		this.TabPgAcctTransaction.Controls.Add(this.lblCashDifference);
		this.TabPgAcctTransaction.Controls.Add(this.txtPhysicalCash);
		this.TabPgAcctTransaction.Controls.Add(this.lblPhysicalCash);
		this.TabPgAcctTransaction.Controls.Add(this.txtSystemCash);
		this.TabPgAcctTransaction.Controls.Add(this.lblSystemCash);
		this.TabPgAcctTransaction.Controls.Add(this.txtCreditValue);
		this.TabPgAcctTransaction.Controls.Add(this.lblCreditValue);
		this.TabPgAcctTransaction.Controls.Add(this.txtOpeningAmount);
		this.TabPgAcctTransaction.Controls.Add(this.lblOpeningAmount);
		this.TabPgAcctTransaction.Controls.Add(this.GroupBox2);
		this.TabPgAcctTransaction.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgAcctTransaction = this.TabPgAcctTransaction;
		location = new System.Drawing.Point(4, 22);
		tabPgAcctTransaction.Location = location;
		System.Windows.Forms.TabPage tabPgAcctTransaction2 = this.TabPgAcctTransaction;
		margin = new System.Windows.Forms.Padding(0);
		tabPgAcctTransaction2.Margin = margin;
		this.TabPgAcctTransaction.Name = "TabPgAcctTransaction";
		System.Windows.Forms.TabPage tabPgAcctTransaction3 = this.TabPgAcctTransaction;
		size = new System.Drawing.Size(1020, 529);
		tabPgAcctTransaction3.Size = size;
		this.TabPgAcctTransaction.TabIndex = 0;
		this.TabPgAcctTransaction.Text = "Shop Accounting Transaction";
		this.TabPgAcctTransaction.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtCashDifference;
		location = new System.Drawing.Point(508, 500);
		textBox.Location = location;
		this.txtCashDifference.MaxLength = 5;
		this.txtCashDifference.Name = "txtCashDifference";
		System.Windows.Forms.TextBox textBox2 = this.txtCashDifference;
		size = new System.Drawing.Size(116, 20);
		textBox2.Size = size;
		this.txtCashDifference.TabIndex = 12;
		this.txtCashDifference.Tag = "ReadOnly";
		this.txtCashDifference.Visible = false;
		System.Windows.Forms.Label label = this.lblCashDifference;
		location = new System.Drawing.Point(508, 483);
		label.Location = location;
		this.lblCashDifference.Name = "lblCashDifference";
		System.Windows.Forms.Label label2 = this.lblCashDifference;
		size = new System.Drawing.Size(116, 15);
		label2.Size = size;
		this.lblCashDifference.TabIndex = 19;
		this.lblCashDifference.Text = "Cash Difference";
		this.lblCashDifference.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtPhysicalCash;
		location = new System.Drawing.Point(384, 500);
		textBox3.Location = location;
		this.txtPhysicalCash.MaxLength = 5;
		this.txtPhysicalCash.Name = "txtPhysicalCash";
		System.Windows.Forms.TextBox textBox4 = this.txtPhysicalCash;
		size = new System.Drawing.Size(116, 20);
		textBox4.Size = size;
		this.txtPhysicalCash.TabIndex = 11;
		this.txtPhysicalCash.Tag = "ReadOnly";
		this.txtPhysicalCash.Visible = false;
		System.Windows.Forms.Label label3 = this.lblPhysicalCash;
		location = new System.Drawing.Point(384, 483);
		label3.Location = location;
		this.lblPhysicalCash.Name = "lblPhysicalCash";
		System.Windows.Forms.Label label4 = this.lblPhysicalCash;
		size = new System.Drawing.Size(116, 15);
		label4.Size = size;
		this.lblPhysicalCash.TabIndex = 17;
		this.lblPhysicalCash.Text = "Physical Cash";
		this.lblPhysicalCash.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtSystemCash;
		location = new System.Drawing.Point(260, 500);
		textBox5.Location = location;
		this.txtSystemCash.MaxLength = 5;
		this.txtSystemCash.Name = "txtSystemCash";
		System.Windows.Forms.TextBox textBox6 = this.txtSystemCash;
		size = new System.Drawing.Size(116, 20);
		textBox6.Size = size;
		this.txtSystemCash.TabIndex = 10;
		this.txtSystemCash.Tag = "ReadOnly";
		this.txtSystemCash.Visible = false;
		System.Windows.Forms.Label label5 = this.lblSystemCash;
		location = new System.Drawing.Point(260, 483);
		label5.Location = location;
		this.lblSystemCash.Name = "lblSystemCash";
		System.Windows.Forms.Label label6 = this.lblSystemCash;
		size = new System.Drawing.Size(116, 15);
		label6.Size = size;
		this.lblSystemCash.TabIndex = 15;
		this.lblSystemCash.Text = "System Cash";
		this.lblSystemCash.Visible = false;
		System.Windows.Forms.TextBox textBox7 = this.txtCreditValue;
		location = new System.Drawing.Point(136, 500);
		textBox7.Location = location;
		this.txtCreditValue.MaxLength = 5;
		this.txtCreditValue.Name = "txtCreditValue";
		System.Windows.Forms.TextBox textBox8 = this.txtCreditValue;
		size = new System.Drawing.Size(116, 20);
		textBox8.Size = size;
		this.txtCreditValue.TabIndex = 9;
		this.txtCreditValue.Tag = "ReadOnly";
		this.txtCreditValue.Visible = false;
		System.Windows.Forms.Label label7 = this.lblCreditValue;
		location = new System.Drawing.Point(136, 483);
		label7.Location = location;
		this.lblCreditValue.Name = "lblCreditValue";
		System.Windows.Forms.Label label8 = this.lblCreditValue;
		size = new System.Drawing.Size(116, 15);
		label8.Size = size;
		this.lblCreditValue.TabIndex = 13;
		this.lblCreditValue.Text = "Credit Value";
		this.lblCreditValue.Visible = false;
		System.Windows.Forms.TextBox textBox9 = this.txtOpeningAmount;
		location = new System.Drawing.Point(12, 500);
		textBox9.Location = location;
		this.txtOpeningAmount.MaxLength = 5;
		this.txtOpeningAmount.Name = "txtOpeningAmount";
		System.Windows.Forms.TextBox textBox10 = this.txtOpeningAmount;
		size = new System.Drawing.Size(125, 20);
		textBox10.Size = size;
		this.txtOpeningAmount.TabIndex = 8;
		this.txtOpeningAmount.Tag = "ReadOnly";
		this.txtOpeningAmount.Visible = false;
		System.Windows.Forms.Label label9 = this.lblOpeningAmount;
		location = new System.Drawing.Point(12, 483);
		label9.Location = location;
		this.lblOpeningAmount.Name = "lblOpeningAmount";
		System.Windows.Forms.Label label10 = this.lblOpeningAmount;
		size = new System.Drawing.Size(124, 15);
		label10.Size = size;
		this.lblOpeningAmount.TabIndex = 11;
		this.lblOpeningAmount.Text = "Open+Day Transaction";
		this.lblOpeningAmount.Visible = false;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 124);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1008, 402);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(998, 356);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnSearch);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cboPOSCode);
		this.GroupBox1.Controls.Add(this.dtFromDate);
		this.GroupBox1.Controls.Add(this.lblPOSCode);
		this.GroupBox1.Controls.Add(this.grpBoxMain);
		this.GroupBox1.Controls.Add(this.txtOpeningBalance);
		this.GroupBox1.Controls.Add(this.lblOpeningBal);
		this.GroupBox1.Controls.Add(this.btnCloseAccount);
		this.GroupBox1.Controls.Add(this.lblDisplaySearchFor);
		this.GroupBox1.Controls.Add(this.dtSearchDate);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 115);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(811, 14);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(73, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 24;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(691, 21);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(12, 11);
		label12.Size = size;
		this.Label1.TabIndex = 22;
		this.Label1.Text = "-";
		this.cboPOSCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOSCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboPOSCode;
		location = new System.Drawing.Point(366, 14);
		comboBox.Location = location;
		this.cboPOSCode.Name = "cboPOSCode";
		System.Windows.Forms.ComboBox comboBox2 = this.cboPOSCode;
		size = new System.Drawing.Size(118, 21);
		comboBox2.Size = size;
		this.cboPOSCode.TabIndex = 18;
		this.dtFromDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtFromDate;
		location = new System.Drawing.Point(588, 15);
		dateTimePicker.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtFromDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtFromDate.TabIndex = 23;
		System.Windows.Forms.Label label13 = this.lblPOSCode;
		location = new System.Drawing.Point(302, 16);
		label13.Location = location;
		this.lblPOSCode.Name = "lblPOSCode";
		System.Windows.Forms.Label label14 = this.lblPOSCode;
		size = new System.Drawing.Size(100, 19);
		label14.Size = size;
		this.lblPOSCode.TabIndex = 17;
		this.lblPOSCode.Text = "POS Code";
		this.grpBoxMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpBoxMain.Controls.Add(this.txtGST);
		this.grpBoxMain.Controls.Add(this.lblGST);
		this.grpBoxMain.Controls.Add(this.txtAmt);
		this.grpBoxMain.Controls.Add(this.lblAmt);
		this.grpBoxMain.Controls.Add(this.lblQty);
		this.grpBoxMain.Controls.Add(this.lblDailyQuantity);
		this.grpBoxMain.Controls.Add(this.dtTransactionDate);
		this.grpBoxMain.Controls.Add(this.lblTransactionDate);
		this.grpBoxMain.Controls.Add(this.lblChargeToAccount);
		this.grpBoxMain.Controls.Add(this.cboChargeToAccount);
		this.grpBoxMain.Controls.Add(this.txtAmount);
		this.grpBoxMain.Controls.Add(this.lblAmount);
		this.grpBoxMain.Controls.Add(this.lblComments);
		this.grpBoxMain.Controls.Add(this.txtComments);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxMain;
		location = new System.Drawing.Point(9, 39);
		groupBox5.Location = location;
		this.grpBoxMain.Name = "grpBoxMain";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxMain;
		size = new System.Drawing.Size(980, 67);
		groupBox6.Size = size;
		this.grpBoxMain.TabIndex = 15;
		this.grpBoxMain.TabStop = false;
		System.Windows.Forms.TextBox textBox11 = this.txtGST;
		location = new System.Drawing.Point(412, 28);
		textBox11.Location = location;
		this.txtGST.MaxLength = 12;
		this.txtGST.Name = "txtGST";
		System.Windows.Forms.TextBox textBox12 = this.txtGST;
		size = new System.Drawing.Size(76, 20);
		textBox12.Size = size;
		this.txtGST.TabIndex = 20;
		this.txtGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtGST.Visible = false;
		System.Windows.Forms.Label label15 = this.lblGST;
		location = new System.Drawing.Point(421, 10);
		label15.Location = location;
		this.lblGST.Name = "lblGST";
		System.Windows.Forms.Label label16 = this.lblGST;
		size = new System.Drawing.Size(73, 15);
		label16.Size = size;
		this.lblGST.TabIndex = 21;
		this.lblGST.Text = "GST";
		this.lblGST.Visible = false;
		System.Windows.Forms.TextBox textBox13 = this.txtAmt;
		location = new System.Drawing.Point(306, 28);
		textBox13.Location = location;
		this.txtAmt.MaxLength = 12;
		this.txtAmt.Name = "txtAmt";
		System.Windows.Forms.TextBox textBox14 = this.txtAmt;
		size = new System.Drawing.Size(103, 20);
		textBox14.Size = size;
		this.txtAmt.TabIndex = 18;
		this.txtAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label17 = this.lblAmt;
		location = new System.Drawing.Point(315, 10);
		label17.Location = location;
		this.lblAmt.Name = "lblAmt";
		System.Windows.Forms.Label label18 = this.lblAmt;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblAmt.TabIndex = 19;
		this.lblAmt.Text = "Amount";
		this.lblQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblQty;
		location = new System.Drawing.Point(928, 31);
		label19.Location = location;
		this.lblQty.Name = "lblQty";
		System.Windows.Forms.Label label20 = this.lblQty;
		size = new System.Drawing.Size(32, 14);
		label20.Size = size;
		this.lblQty.TabIndex = 17;
		this.lblQty.Tag = "0";
		this.lblQty.Text = "0";
		this.lblQty.Visible = false;
		System.Windows.Forms.Label label21 = this.lblDailyQuantity;
		location = new System.Drawing.Point(887, 11);
		label21.Location = location;
		this.lblDailyQuantity.Name = "lblDailyQuantity";
		System.Windows.Forms.Label label22 = this.lblDailyQuantity;
		size = new System.Drawing.Size(79, 13);
		label22.Size = size;
		this.lblDailyQuantity.TabIndex = 16;
		this.lblDailyQuantity.Text = "Daily Quantity";
		this.lblDailyQuantity.Visible = false;
		this.dtTransactionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtTransactionDate;
		location = new System.Drawing.Point(4, 28);
		dateTimePicker3.Location = location;
		this.dtTransactionDate.Name = "dtTransactionDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtTransactionDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker4.Size = size;
		this.dtTransactionDate.TabIndex = 4;
		System.Windows.Forms.Label label23 = this.lblTransactionDate;
		location = new System.Drawing.Point(4, 10);
		label23.Location = location;
		this.lblTransactionDate.Name = "lblTransactionDate";
		System.Windows.Forms.Label label24 = this.lblTransactionDate;
		size = new System.Drawing.Size(80, 15);
		label24.Size = size;
		this.lblTransactionDate.TabIndex = 0;
		this.lblTransactionDate.Text = "Date";
		System.Windows.Forms.Label label25 = this.lblChargeToAccount;
		location = new System.Drawing.Point(124, 10);
		label25.Location = location;
		this.lblChargeToAccount.Name = "lblChargeToAccount";
		System.Windows.Forms.Label label26 = this.lblChargeToAccount;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblChargeToAccount.TabIndex = 6;
		this.lblChargeToAccount.Text = "Charge To Account";
		this.cboChargeToAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboChargeToAccount.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboChargeToAccount;
		location = new System.Drawing.Point(124, 28);
		comboBox3.Location = location;
		this.cboChargeToAccount.Name = "cboChargeToAccount";
		System.Windows.Forms.ComboBox comboBox4 = this.cboChargeToAccount;
		size = new System.Drawing.Size(179, 21);
		comboBox4.Size = size;
		this.cboChargeToAccount.TabIndex = 5;
		this.txtAmount.Enabled = false;
		System.Windows.Forms.TextBox textBox15 = this.txtAmount;
		location = new System.Drawing.Point(491, 28);
		textBox15.Location = location;
		this.txtAmount.MaxLength = 12;
		this.txtAmount.Name = "txtAmount";
		this.txtAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtAmount;
		size = new System.Drawing.Size(103, 20);
		textBox16.Size = size;
		this.txtAmount.TabIndex = 6;
		this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtAmount.Visible = false;
		System.Windows.Forms.Label label27 = this.lblAmount;
		location = new System.Drawing.Point(491, 10);
		label27.Location = location;
		this.lblAmount.Name = "lblAmount";
		System.Windows.Forms.Label label28 = this.lblAmount;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblAmount.TabIndex = 7;
		this.lblAmount.Text = "Total Amount";
		this.lblAmount.Visible = false;
		this.lblComments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label29 = this.lblComments;
		location = new System.Drawing.Point(628, 10);
		label29.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label30 = this.lblComments;
		size = new System.Drawing.Size(131, 14);
		label30.Size = size;
		this.lblComments.TabIndex = 9;
		this.lblComments.Text = "Transaction Comments";
		this.txtComments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtComments;
		location = new System.Drawing.Point(599, 28);
		textBox17.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox18 = this.txtComments;
		size = new System.Drawing.Size(277, 31);
		textBox18.Size = size;
		this.txtComments.TabIndex = 7;
		this.txtComments.Tag = "";
		System.Windows.Forms.TextBox textBox19 = this.txtOpeningBalance;
		location = new System.Drawing.Point(107, 15);
		textBox19.Location = location;
		this.txtOpeningBalance.MaxLength = 50;
		this.txtOpeningBalance.Name = "txtOpeningBalance";
		System.Windows.Forms.TextBox textBox20 = this.txtOpeningBalance;
		size = new System.Drawing.Size(191, 20);
		textBox20.Size = size;
		this.txtOpeningBalance.TabIndex = 1;
		this.txtOpeningBalance.Tag = "ReadOnly";
		this.txtOpeningBalance.Visible = false;
		System.Windows.Forms.Label label31 = this.lblOpeningBal;
		location = new System.Drawing.Point(10, 16);
		label31.Location = location;
		this.lblOpeningBal.Name = "lblOpeningBal";
		System.Windows.Forms.Label label32 = this.lblOpeningBal;
		size = new System.Drawing.Size(100, 19);
		label32.Size = size;
		this.lblOpeningBal.TabIndex = 13;
		this.lblOpeningBal.Text = "Opening Balance";
		this.lblOpeningBal.Visible = false;
		this.btnCloseAccount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnCloseAccount;
		location = new System.Drawing.Point(890, 14);
		button3.Location = location;
		this.btnCloseAccount.Name = "btnCloseAccount";
		System.Windows.Forms.Button button4 = this.btnCloseAccount;
		size = new System.Drawing.Size(99, 23);
		button4.Size = size;
		this.btnCloseAccount.TabIndex = 3;
		this.btnCloseAccount.Text = "Close Account";
		this.btnCloseAccount.UseVisualStyleBackColor = true;
		this.btnCloseAccount.Visible = false;
		this.lblDisplaySearchFor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label33 = this.lblDisplaySearchFor;
		location = new System.Drawing.Point(489, 18);
		label33.Location = location;
		this.lblDisplaySearchFor.Name = "lblDisplaySearchFor";
		System.Windows.Forms.Label label34 = this.lblDisplaySearchFor;
		size = new System.Drawing.Size(97, 15);
		label34.Size = size;
		this.lblDisplaySearchFor.TabIndex = 11;
		this.lblDisplaySearchFor.Text = "Display Search For";
		this.dtSearchDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.dtSearchDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtSearchDate;
		location = new System.Drawing.Point(703, 15);
		dateTimePicker5.Location = location;
		this.dtSearchDate.Name = "dtSearchDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtSearchDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtSearchDate.TabIndex = 2;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.btnReportNew);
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
		this.Panel1.TabIndex = 7;
		this.btnReportNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnReportNew.Image = (System.Drawing.Image)resources.GetObject("btnReportNew.Image");
		System.Windows.Forms.Button button5 = this.btnReportNew;
		location = new System.Drawing.Point(891, 0);
		button5.Location = location;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.Button button6 = this.btnReportNew;
		size = new System.Drawing.Size(58, 48);
		button6.Size = size;
		this.btnReportNew.TabIndex = 22;
		this.btnReportNew.TabStop = false;
		this.btnReportNew.Tag = "HideText";
		this.btnReportNew.Text = " ";
		this.btnReportNew.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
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
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 11);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAccountingTransaction);
		this.KeyPreview = true;
		this.Name = "frmShopAccountingTransaction";
		this.Text = "Shop Accounting Transaction";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabAccountingTransaction.ResumeLayout(false);
		this.TabPgAcctTransaction.ResumeLayout(false);
		this.TabPgAcctTransaction.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBoxMain.ResumeLayout(false);
		this.grpBoxMain.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
		grdAllRecords.RootTable.Columns[2].FormatString = "";
		grdAllRecords.RootTable.Columns[2].Visible = false;
		grdAllRecords.RootTable.Columns[8].FormatString = "";
		grdAllRecords.RootTable.Columns[8].Visible = false;
		grdAllRecords.RootTable.Columns[9].FormatString = "";
		grdAllRecords.RootTable.Columns[9].Visible = false;
		grdAllRecords.RootTable.Columns[12].Visible = false;
		grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		int num = Screen.PrimaryScreen.Bounds.Width;
		int num2 = Screen.PrimaryScreen.Bounds.Height;
		if (num > 1024)
		{
			grdAllRecords.RootTable.Columns[1].Width = 150;
			grdAllRecords.RootTable.Columns[3].Width = 200;
			grdAllRecords.RootTable.Columns[7].Width = 350;
			grdAllRecords.RootTable.Columns[10].Width = 200;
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
			dtTransactionDate.Enabled = true;
			cboChargeToAccount.Enabled = true;
			txtAmount.Enabled = true;
			txtAmt.Enabled = true;
			txtGST.Enabled = true;
			txtComments.Enabled = true;
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) != 0 && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
			{
				lblPOSCode.Visible = false;
				cboPOSCode.Visible = false;
				cboPOSCode.SelectedIndex = 0;
			}
			else
			{
				lblPOSCode.Visible = true;
				cboPOSCode.Visible = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				cboChargeToAccount.SelectedIndex = 0;
				txtAmount.Text = "";
				txtAmt.Text = "";
				txtGST.Text = "";
				txtComments.Text = "";
				lblQty.Text = Conversions.ToString(0);
				dtTransactionDate.Enabled = false;
				cboChargeToAccount.Enabled = false;
				txtAmount.Enabled = false;
				txtAmt.Enabled = false;
				txtGST.Enabled = false;
				txtComments.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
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
				btnCancel.Enabled = true;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new ShopAccountTransactionDAL().Deleted(mobjModelShopAcctTransaction))
					{
						try
						{
							objdall.SendSMS("SMS-AT-002", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Amount?=" + txtAmount.Text.Trim() + ";?ChargetoAccount?=" + cboChargeToAccount.Text + ";?Time?=" + dtTransactionDate.Text.Trim() + "");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						int num = grdAllRecords.Row;
						GetAllRecords();
						cboPOSCode_SelectedIndexChanged(cboPOSCode, null);
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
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
			DataTable dataTable = new DataTable();
			dataTable = new ShopAccountTransactionDAL().GetShopAccounts(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataRow dataRow = dataTable.NewRow();
			dataRow["account_id"] = 0;
			dataRow["Account_Name"] = ModUtlGlobalFunctions.GetMessageString("gstrComboZeroIndexString");
			dataTable.Rows.InsertAt(dataRow, 0);
			cboChargeToAccount.DataSource = dataTable;
			cboChargeToAccount.DisplayMember = "Account_Name";
			cboChargeToAccount.ValueMember = "account_id";
			DataTable dataTable2 = new DataTable();
			dataTable2 = new ShopAccountTransactionDAL().GetComputerList();
			dataRow = dataTable2.NewRow();
			dataRow["computer_id"] = 0;
			dataRow["POS_Code"] = ModUtlGlobalFunctions.GetMessageString("gstrComboZeroIndexString");
			dataTable2.Rows.InsertAt(dataRow, 0);
			cboPOSCode.DataSource = dataTable2;
			cboPOSCode.DisplayMember = "POS_Code";
			cboPOSCode.ValueMember = "computer_id";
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

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModelShopAcctTransaction = new ShopAccountTransaction();
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Account ID] = ", cboChargeToAccount.SelectedValue)));
			string accountType = new ShopAccountTransactionDAL().GetAccountType(Conversions.ToInteger(cboChargeToAccount.SelectedValue));
			filterDataFromDataTable = null;
			ShopAccountTransaction shopAccountTransaction = mobjModelShopAcctTransaction;
			shopAccountTransaction.AccountRecordID = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(0)))));
			shopAccountTransaction.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			shopAccountTransaction.TransactionDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtTransactionDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			shopAccountTransaction.TransactionTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtTransactionDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(accountType, "Expense", TextCompare: false) == 0)
			{
				shopAccountTransaction.Amount = Math.Abs(Conversion.Val(txtAmt.Text)) * -1.0 + Math.Abs(Conversion.Val(txtGST.Text)) * -1.0;
				shopAccountTransaction.GST = Math.Abs(Conversion.Val(txtGST.Text)) * -1.0;
			}
			else
			{
				shopAccountTransaction.Amount = Conversion.Val(txtAmt.Text) + Conversion.Val(txtGST.Text);
				shopAccountTransaction.GST = Conversion.Val(txtGST.Text);
			}
			shopAccountTransaction.AccountID = Conversions.ToInteger(cboChargeToAccount.SelectedValue);
			shopAccountTransaction.Comments = funFilterReserveText(txtComments.Text);
			shopAccountTransaction.PosCode = ModUtlVariables.gObjUserInfo.POSCode;
			shopAccountTransaction.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			shopAccountTransaction.ActivityLog.ScreenTitle = "Accounting Transaction";
			shopAccountTransaction.ActivityLog.LogGroup = "Shop Activities";
			shopAccountTransaction.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			shopAccountTransaction = null;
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
		try
		{
			ShopOpeningBalance shopOpeningBalance = new ShopOpeningBalance();
			bool flag = false;
			flag = mobjControlList["HideExternalEnteries"] != null;
			DataTable dataSource = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search", TextCompare: false) != 0) ? new ShopAccountTransactionDAL().GetCashTransDetails(dtTransactionDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, flag, IsSearch: false, Conversions.ToString(Interaction.IIf(cboPOSCode.SelectedIndex == 0, "", cboPOSCode.Text)), FromDate) : new ShopAccountTransactionDAL().GetCashTransDetails(dtSearchDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, flag, IsSearch: true, Conversions.ToString(Interaction.IIf(cboPOSCode.SelectedIndex == 0, "", cboPOSCode.Text)), dtFromDate.Value));
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			GetTotals();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			string accountType = new ShopAccountTransactionDAL().GetAccountType(Conversions.ToInteger(cboChargeToAccount.SelectedValue));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				new CommonDAL().IsTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, Conversions.ToDate(Strings.Format(Conversions.ToDate(grdAllRecords.GetValue(1).ToString()), "dd/MMM/yyyy hh:mm:ss tt")));
				if (Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(accountType, "Income", TextCompare: false) == 0 && !new ShopAccountTransactionDAL().IsValidForDeletion(Conversions.ToInteger(grdAllRecords.GetValue(0).ToString())))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MsgDependentRecordExist"));
					return false;
				}
			}
			else
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					if (cboChargeToAccount.SelectedIndex == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gMsgAccountValidation);
						cboChargeToAccount.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAmt.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAmountValidation"));
						txtAmt.Focus();
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAmt.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtAmt.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtAmt.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGST.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtGST.Text.Trim()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
						txtGST.Focus();
						return false;
					}
				}
				else
				{
					if ((Conversions.ToInteger(txtAmt.Text.Trim()) >= 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeToAccount.SelectedText, "Credit Card", TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNegativeAmtValidation"));
						txtAmt.Focus();
						return false;
					}
					if ((Conversions.ToInteger(txtAmt.Text.Trim()) <= 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboChargeToAccount.SelectedText, "Credit Card", TextCompare: false) != 0))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPositiveAmountValidation"));
						txtAmt.Focus();
						return false;
					}
				}
				txtAmount.Text = Conversions.ToString(Conversion.Val(txtAmt.Text) + Conversion.Val(txtGST.Text));
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(accountType, "Income", TextCompare: false) == 0) & (checked((int)Math.Round(Conversion.Val(txtAmount.Text.Trim()))) < 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MsgIncomeAcctAmtValidation"));
					txtAmount.Focus();
					return false;
				}
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					DateTime serverDateTime2 = CBOCollectionDAL.GetServerDateTime();
					new CommonDAL().IsTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtTransactionDate.Value.Date) + " " + Strings.Format(serverDateTime2, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")));
				}
				if (Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(accountType, "Income", TextCompare: false) == 0 && !new ShopAccountTransactionDAL().IsValidForDeletion(Conversions.ToInteger(grdAllRecords.GetValue(0).ToString())))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MsgDependentRecordExist"));
					return false;
				}
			}
			FillModel();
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

	public void ReSetControls(string Condition = "")
	{
		checked
		{
			try
			{
				int result = 0;
				int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
				if (result > 0)
				{
					NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
					if ((formSecurityControls["DataViewLimitation"] != null) & (DateTime.Compare(CBOCollectionDAL.GetServerDateTime().AddDays(result * -1), FromDate) > 0))
					{
						dtFromDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
						dtSearchDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
						dtFromDate.MinDate = dtFromDate.MinDate;
						dtSearchDate.MinDate = dtSearchDate.MinDate;
						FromDate = dtFromDate.Value;
					}
					else if (formSecurityControls["DataViewLimitation"] == null)
					{
						FromDate = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					}
					else
					{
						FromDate = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						dtFromDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
					}
				}
				if (result == 0)
				{
					dtFromDate.Value = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					dtSearchDate.Value = DateAndTime.Today;
				}
				dtTransactionDate.Value = DateAndTime.Today;
				cboChargeToAccount.SelectedIndex = 0;
				txtAmount.Text = string.Empty;
				txtAmt.Text = string.Empty;
				txtGST.Text = string.Empty;
				txtComments.Text = string.Empty;
				lblQty.Text = string.Empty;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ShopAccountTransactionDAL().Add(mobjModelShopAcctTransaction))
				{
					try
					{
						objdall.SendSMS("SMS-AT-001", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Amount?=" + txtAmount.Text.Trim() + ";?ChargeToAccount?=" + cboChargeToAccount.Text.ToString() + ";?Time?=" + dtTransactionDate.Text.Trim() + "");
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					GetAllRecords();
					cboPOSCode_SelectedIndexChanged(cboPOSCode, null);
					ReSetControls();
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new ShopAccountTransactionDAL().Update(mobjModelShopAcctTransaction))
					{
						try
						{
							objdall.SendSMS("SMS-AT-003", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?Amount?=" + txtAmount.Text.Trim() + ";?ChargeToAccount?=" + cboChargeToAccount.Text + ";?Time?=" + dtTransactionDate.Text.Trim() + "");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						cboPOSCode_SelectedIndexChanged(cboPOSCode, null);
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModelShopAcctTransaction.AccountRecordID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						grdAllRecords_SelectionChanged(null, null);
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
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

	public bool AccountExists()
	{
		bool result = default(bool);
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)cboChargeToAccount.DataSource;
			if (!dataTable.Constraints.Contains("PKAcctID"))
			{
				UniqueConstraint constraint = new UniqueConstraint("PKAcctID", dataTable.Columns["account_id"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			DataRow dataRow = default(DataRow);
			if (grdAllRecords.RecordCount > 0 && grdAllRecords.CurrentRow.RowType != RowType.FilterRow)
			{
				dataRow = dataTable.Rows.Find(grdAllRecords.GetValue(2).ToString());
			}
			if (dataRow == null)
			{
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

	private void GetTotals()
	{
		try
		{
			double num = 0.0;
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[3].Value, "Credit Card", TextCompare: false))
				{
					num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[5].Value)), 0, RuntimeHelpers.GetObjectValue(gridEXRow.Cells[5].Value))));
				}
			}
			ShopOpeningBalance shopOpeningBalance = new ShopOpeningBalance();
			shopOpeningBalance = new ShopAccountTransactionDAL().GetLastClosingBalance(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, DateTime.MinValue);
			txtOpeningBalance.Text = Conversions.ToString(shopOpeningBalance.OpeningBalance);
			txtOpeningAmount.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[5], AggregateFunction.Sum), shopOpeningBalance.OpeningBalance));
			txtCreditValue.Text = Conversions.ToString(num);
			txtSystemCash.Text = Conversions.ToString(Conversion.Val(txtOpeningAmount.Text) - num);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopAccountingTransaction_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmShopAccountingTransaction_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmShopAccountingTransaction_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
				return;
			}
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Account Transactions");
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
			if (e.Control & (e.KeyCode == Keys.P))
			{
				btnReportNew_Click(btnReportNew, new EventArgs());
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

	private void frmShopAccountingTransaction_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmShopAccountingTransaction.ToString());
		cboPOSCode.SelectedIndexChanged -= cboPOSCode_SelectedIndexChanged;
		FillCombos();
		cboPOSCode.Text = ModUtlVariables.gObjUserInfo.POSCode;
		dtFromDate.Value = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		FromDate = dtFromDate.Value;
		int result = 0;
		int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
		checked
		{
			if (result > 0)
			{
				NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
				if ((formSecurityControls["DataViewLimitation"] != null) & (DateTime.Compare(CBOCollectionDAL.GetServerDateTime().AddDays(result * -1), FromDate) > 0))
				{
					dtFromDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
					dtSearchDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
					dtFromDate.MinDate = dtFromDate.MinDate;
					dtSearchDate.MinDate = dtSearchDate.MinDate;
					FromDate = dtFromDate.Value;
				}
				else if (formSecurityControls["DataViewLimitation"] == null)
				{
					FromDate = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				else
				{
					FromDate = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					dtFromDate.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
				}
			}
			if (result == 0)
			{
				dtFromDate.Value = new ShopCashManagmentDAL().LastClosingDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				dtSearchDate.Value = DateAndTime.Today;
			}
			GetAllRecords();
			ReSetControls();
			cboPOSCode.SelectedIndexChanged += cboPOSCode_SelectedIndexChanged;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			}
			else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				if (!AccountExists())
				{
					ReSetControls();
				}
				else if ((Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value)) && Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value))) ? true : false)
				{
					dtTransactionDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), DateTime.Today, grdAllRecords.GetValue(1).ToString()));
					cboChargeToAccount.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), 0, grdAllRecords.GetValue(2).ToString()));
					txtAmt.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), 0, grdAllRecords.GetValue(5).ToString()))));
					txtGST.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, grdAllRecords.GetValue(4).ToString()))));
					double num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(Conversion.Val(txtAmt.Text)), 0, Conversion.Val(txtAmt.Text)));
					double num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(Conversion.Val(txtGST.Text)), 0, Conversion.Val(txtGST.Text)));
					txtAmount.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), 0, grdAllRecords.GetValue(6).ToString()))));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
					lblQty.Text = Conversions.ToString(new ShopAccountTransactionDAL().GetDailyQuantity(dtTransactionDate.Value, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				else
				{
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopAccountingTransaction_Resize(object sender, EventArgs e)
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
				if (AccountExists())
				{
					if ((Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[8].Value)) && Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[12].Value))) ? true : false)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						return;
					}
					txtAmount.Text = string.Empty;
					txtAmt.Text = string.Empty;
					txtGST.Text = string.Empty;
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				else
				{
					txtAmount.Text = string.Empty;
					txtAmt.Text = string.Empty;
					txtGST.Text = string.Empty;
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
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
			mobjModelShopAcctTransaction = null;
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
				throw ex2;
			}
		}
	}

	private void btnCloseAccount_Click(object sender, EventArgs e)
	{
		frmShopAccountClosing frmShopAccountClosing2 = new frmShopAccountClosing();
		try
		{
			MDIParent1 mdiParent = (MDIParent1)MdiParent;
			frmShopAccountClosing2.MdiParent = mdiParent;
			Application.DoEvents();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmShopAccountClosing2, Conversions.ToString(56));
			frmShopAccountClosing2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboPOSCode_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboPOSCode.Visible)
			{
				GetAllRecords();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboPOSCode.Text, ModUtlVariables.gObjUserInfo.POSCode, TextCompare: false) == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void txtAmt_LostFocus(object sender, EventArgs e)
	{
		try
		{
			txtAmount.Text = Conversions.ToString(Conversion.Val(txtAmt.Text) + Conversion.Val(txtGST.Text));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cboChargeToAccount_SelectedValueChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboChargeToAccount.SelectedIndex > 0)
			{
				int accountHeadId = Conversions.ToInteger(cboChargeToAccount.SelectedValue);
				string left = new ShopAccountTransactionDAL().AccountType(accountHeadId);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Expense", TextCompare: false) == 0)
				{
					txtAmount.Visible = true;
					txtGST.Visible = true;
					lblAmount.Visible = true;
					lblGST.Visible = true;
				}
				else
				{
					txtAmount.Visible = false;
					txtGST.Visible = false;
					txtGST.Text = "";
					lblAmount.Visible = false;
					lblGST.Visible = false;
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtFromDate.Value.Date, dtSearchDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtFromDate.Focus();
				return;
			}
			if (DateTime.Compare(dtFromDate.Value, DateTime.MinValue) != 0)
			{
				if (DateTime.Compare(dtFromDate.Value, dtSearchDate.Value) >= 0)
				{
					grpBoxMain.Enabled = false;
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				else
				{
					grpBoxMain.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else
			{
				grpBoxMain.Enabled = true;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			GetAllRecords("Search");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		toolTip1.AutoPopDelay = 5000;
		toolTip1.InitialDelay = 1000;
		toolTip1.ReshowDelay = 500;
		toolTip1.ShowAlways = true;
		toolTip1.SetToolTip(btnReportNew, "Print 3-inch report");
	}

	private void btnReportNew_Click(object sender, EventArgs e)
	{
		try
		{
			GetDataFromGridEX();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void GetDataFromGridEX(string condition = "")
	{
		Hashtable hashtable = new Hashtable();
		GridEXRow currentRow = grdAllRecords.CurrentRow;
		if (currentRow != null)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(currentRow.Cells["Transaction Date"].Value);
			object objectValue2 = RuntimeHelpers.GetObjectValue(currentRow.Cells["Charge To"].Value);
			object objectValue3 = RuntimeHelpers.GetObjectValue(currentRow.Cells["Total Amount"].Value);
			object objectValue4 = RuntimeHelpers.GetObjectValue(currentRow.Cells["Comments"].Value);
			object obj = currentRow.Cells["Pos Code"].Value.ToString();
			string value = "";
			if (objectValue is DateTime)
			{
				DateTime dateTime = (DateTime)objectValue;
				value = dateTime.ToString("dd/MMM/yyyy hh:mm:ss tt");
			}
			hashtable.Add("ReportPath", "\\Customer Reports\\AccountTransactionsReport.rdlc");
			hashtable.Add("CompanyNameCust", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("CompanyAddressCust", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("TransactionDate", value);
			hashtable.Add("ChargeTo", RuntimeHelpers.GetObjectValue(objectValue2));
			hashtable.Add("TotalAmount", RuntimeHelpers.GetObjectValue(objectValue3));
			hashtable.Add("Comments", RuntimeHelpers.GetObjectValue(objectValue4));
			hashtable.Add("PosCode", RuntimeHelpers.GetObjectValue(obj));
		}
		else
		{
			MessageBox.Show("No row is selected.");
		}
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.Print = false;
		reportViewerFor.paramlist = hashtable;
		reportViewerFor.InvoiceType = "AccountTransactionsReport";
		reportViewerFor.ShowDialog();
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
	}
}
