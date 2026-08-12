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
using Candela.My;
using Candela.My.Resources;
using DAL;
using DAL.HOWebService;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSupplierPayments : Form, IGeneral, IReportsInterface
{
	private enum EnumGrid
	{
		ID,
		TransDate,
		Amount,
		InvoiceNo,
		InvoiceAmount,
		PaymentType,
		ChequeNo,
		BankName,
		ChequeBounce,
		InvoiceID,
		Comments,
		shopName,
		ShopID,
		AdjustmentAmount,
		SuppAcID,
		CashAmount
	}

	private enum EnumGridTenderPaymentDetails
	{
		CreditCardId,
		CreditCard,
		Amount,
		RefNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgSupplierPayments")]
	private TabPage _TabPgSupplierPayments;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grpInvoice")]
	private GroupBox _grpInvoice;

	[AccessedThroughProperty("txtInvoiceAmount")]
	private TextBox _txtInvoiceAmount;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtNetPayables")]
	private TextBox _txtNetPayables;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtPaidAmount")]
	private TextBox _txtPaidAmount;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtReturns")]
	private TextBox _txtReturns;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtPurchases")]
	private TextBox _txtPurchases;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtOpeningBalance")]
	private TextBox _txtOpeningBalance;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkShowPaymentsAfterLastClosing")]
	private CheckBox _chkShowPaymentsAfterLastClosing;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpCheque")]
	private GroupBox _grpCheque;

	[AccessedThroughProperty("txtBankName")]
	private TextBox _txtBankName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtNumber")]
	private TextBox _txtNumber;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbPaymentMode")]
	private ComboBox _cmbPaymentMode;

	[AccessedThroughProperty("dtpPaymentDate")]
	private DateTimePicker _dtpPaymentDate;

	[AccessedThroughProperty("cmbSupplierName")]
	private ComboBox _cmbSupplierName;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtPaymentAmount")]
	private TextBox _txtPaymentAmount;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("chkCheckBounce")]
	private CheckBox _chkCheckBounce;

	[AccessedThroughProperty("txtAdjustmentAmount")]
	private TextBox _txtAdjustmentAmount;

	[AccessedThroughProperty("txtInvoiceNo")]
	private uiCtrlInvoiceCode _txtInvoiceNo;

	[AccessedThroughProperty("btnPaymDetails")]
	private Button _btnPaymDetails;

	[AccessedThroughProperty("MultiPaymentsgrp")]
	private GroupBox _MultiPaymentsgrp;

	[AccessedThroughProperty("Service1")]
	private Service _Service1;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("rpt3inchReport")]
	private ToolStripMenuItem _rpt3inchReport;

	public DataTable dtTenderPaymentDetails;

	public bool isMultiPaymentSaveClick;

	private double cashAmt;

	private NameValueCollection mobjControlList;

	private SupplierPayments mobjModel;

	private int intPkId;

	private int InvoiceID;

	private DateTime DBTransDate;

	private SMSConfigurationDAL objdall;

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

	internal virtual TabPage TabPgSupplierPayments
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSupplierPayments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSupplierPayments = value;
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

	internal virtual GroupBox grpInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoice = value;
		}
	}

	internal virtual TextBox txtInvoiceAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceAmount = value;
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

	internal virtual TextBox txtNetPayables
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetPayables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetPayables = value;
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

	internal virtual TextBox txtPaidAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaidAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaidAmount = value;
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

	internal virtual TextBox txtReturns
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReturns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReturns = value;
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

	internal virtual TextBox txtPurchases
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchases;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPurchases = value;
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

	internal virtual CheckBox chkShowPaymentsAfterLastClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPaymentsAfterLastClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowPaymentsAfterLastClosing_CheckedChanged;
			if (_chkShowPaymentsAfterLastClosing != null)
			{
				_chkShowPaymentsAfterLastClosing.CheckedChanged -= value2;
			}
			_chkShowPaymentsAfterLastClosing = value;
			if (_chkShowPaymentsAfterLastClosing != null)
			{
				_chkShowPaymentsAfterLastClosing.CheckedChanged += value2;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual GroupBox grpCheque
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCheque;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCheque = value;
		}
	}

	internal virtual TextBox txtBankName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBankName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBankName = value;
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

	internal virtual TextBox txtNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNumber = value;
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

	internal virtual ComboBox cmbPaymentMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPaymentMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbPaymentMode_SelectedIndexChanged;
			if (_cmbPaymentMode != null)
			{
				_cmbPaymentMode.SelectedIndexChanged -= value2;
			}
			_cmbPaymentMode = value;
			if (_cmbPaymentMode != null)
			{
				_cmbPaymentMode.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpPaymentDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpPaymentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpPaymentDate = value;
		}
	}

	internal virtual ComboBox cmbSupplierName
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSupplierName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboCities_SelectedIndexChanged;
			if (_cmbSupplierName != null)
			{
				_cmbSupplierName.SelectedIndexChanged -= value2;
			}
			_cmbSupplierName = value;
			if (_cmbSupplierName != null)
			{
				_cmbSupplierName.SelectedIndexChanged += value2;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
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

	internal virtual TextBox txtPaymentAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaymentAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaymentAmount = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual CheckBox chkCheckBounce
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCheckBounce;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCheckBounce = value;
		}
	}

	internal virtual TextBox txtAdjustmentAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustmentAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjustmentAmount = value;
		}
	}

	internal virtual uiCtrlInvoiceCode txtInvoiceNo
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
			uiCtrlInvoiceCode.Invoice obj = txtInvoiceNo_GetInvoice;
			if (_txtInvoiceNo != null)
			{
				_txtInvoiceNo.GetInvoice -= obj;
			}
			_txtInvoiceNo = value;
			if (_txtInvoiceNo != null)
			{
				_txtInvoiceNo.GetInvoice += obj;
			}
		}
	}

	internal virtual Button btnPaymDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPaymDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPaymDetails_Click;
			if (_btnPaymDetails != null)
			{
				_btnPaymDetails.Click -= value2;
			}
			_btnPaymDetails = value;
			if (_btnPaymDetails != null)
			{
				_btnPaymDetails.Click += value2;
			}
		}
	}

	internal virtual GroupBox MultiPaymentsgrp
	{
		[DebuggerNonUserCode]
		get
		{
			return _MultiPaymentsgrp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MultiPaymentsgrp = value;
		}
	}

	internal virtual Service Service1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Service1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Service1 = value;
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
			_btnOSK = value;
		}
	}

	internal virtual ToolStrip ToolStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip1 = value;
		}
	}

	internal virtual ToolStripSplitButton btnReports
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReports;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReports_ButtonClick;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick -= value2;
			}
			_btnReports = value;
			if (_btnReports != null)
			{
				_btnReports.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem rpt3inchReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rpt3inchReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rpt3inchReport_Click;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click -= value2;
			}
			_rpt3inchReport = value;
			if (_rpt3inchReport != null)
			{
				_rpt3inchReport.Click += value2;
			}
		}
	}

	public frmSupplierPayments()
	{
		base.Activated += frmDefArea_Activated;
		base.Resize += frmDefArea_Resize;
		base.FormClosing += frmSupplierPayments_FormClosing;
		base.Load += frmDefArea_Load;
		base.KeyDown += frmDefArea_KeyDown;
		__ENCAddToList(this);
		isMultiPaymentSaveClick = false;
		cashAmt = 0.0;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgSupplierPayments = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grpInvoice = new System.Windows.Forms.GroupBox();
		this.txtInvoiceAmount = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtNetPayables = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtPaidAmount = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtReturns = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtPurchases = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtOpeningBalance = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.MultiPaymentsgrp = new System.Windows.Forms.GroupBox();
		this.btnPaymDetails = new System.Windows.Forms.Button();
		this.txtAdjustmentAmount = new System.Windows.Forms.TextBox();
		this.chkCheckBounce = new System.Windows.Forms.CheckBox();
		this.grpCheque = new System.Windows.Forms.GroupBox();
		this.txtBankName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtNumber = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
		this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
		this.cmbSupplierName = new System.Windows.Forms.ComboBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtPaymentAmount = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkShowPaymentsAfterLastClosing = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnOSK = new System.Windows.Forms.Button();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.rpt3inchReport = new System.Windows.Forms.ToolStripMenuItem();
		this.Service1 = new DAL.HOWebService.Service();
		this.txtInvoiceNo = new Candela.uiCtrlInvoiceCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabCity.SuspendLayout();
		this.TabPgSupplierPayments.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.grpInvoice.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.MultiPaymentsgrp.SuspendLayout();
		this.grpCheque.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabCity.Controls.Add(this.TabPgSupplierPayments);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 0;
		this.TabPgSupplierPayments.Controls.Add(this.GroupBox4);
		this.TabPgSupplierPayments.Controls.Add(this.GroupBox1);
		this.TabPgSupplierPayments.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgSupplierPayments = this.TabPgSupplierPayments;
		location = new System.Drawing.Point(4, 22);
		tabPgSupplierPayments.Location = location;
		System.Windows.Forms.TabPage tabPgSupplierPayments2 = this.TabPgSupplierPayments;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSupplierPayments2.Margin = margin;
		this.TabPgSupplierPayments.Name = "TabPgSupplierPayments";
		System.Windows.Forms.TabPage tabPgSupplierPayments3 = this.TabPgSupplierPayments;
		size = new System.Drawing.Size(1020, 530);
		tabPgSupplierPayments3.Size = size;
		this.TabPgSupplierPayments.TabIndex = 0;
		this.TabPgSupplierPayments.Text = "Supplier Payments";
		this.TabPgSupplierPayments.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.grpInvoice);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.txtNetPayables);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.txtPaidAmount);
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.txtReturns);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.txtPurchases);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.txtOpeningBalance);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(6, 144);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(993, 115);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 20;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Payment Detail";
		this.grpInvoice.Controls.Add(this.txtInvoiceNo);
		this.grpInvoice.Controls.Add(this.txtInvoiceAmount);
		this.grpInvoice.Controls.Add(this.Label10);
		this.grpInvoice.Controls.Add(this.Label9);
		System.Windows.Forms.GroupBox groupBox3 = this.grpInvoice;
		location = new System.Drawing.Point(661, 11);
		groupBox3.Location = location;
		this.grpInvoice.Name = "grpInvoice";
		System.Windows.Forms.GroupBox groupBox4 = this.grpInvoice;
		size = new System.Drawing.Size(230, 97);
		groupBox4.Size = size;
		this.grpInvoice.TabIndex = 1;
		this.grpInvoice.TabStop = false;
		this.grpInvoice.Text = "GRN Invoice Reference";
		this.txtInvoiceAmount.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtInvoiceAmount;
		location = new System.Drawing.Point(8, 71);
		textBox.Location = location;
		this.txtInvoiceAmount.MaxLength = 5;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		this.txtInvoiceAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(194, 20);
		textBox2.Size = size;
		this.txtInvoiceAmount.TabIndex = 27;
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label = this.Label10;
		location = new System.Drawing.Point(6, 55);
		label.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label2 = this.Label10;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label10.TabIndex = 26;
		this.Label10.Text = "Total Amount";
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(6, 16);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Invoice No";
		System.Windows.Forms.Label label5 = this.Label8;
		location = new System.Drawing.Point(314, 46);
		label5.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label6 = this.Label8;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.Label8.TabIndex = 23;
		this.Label8.Text = "Net Payable";
		System.Windows.Forms.TextBox textBox3 = this.txtNetPayables;
		location = new System.Drawing.Point(435, 44);
		textBox3.Location = location;
		this.txtNetPayables.MaxLength = 5;
		this.txtNetPayables.Name = "txtNetPayables";
		this.txtNetPayables.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtNetPayables;
		size = new System.Drawing.Size(192, 20);
		textBox4.Size = size;
		this.txtNetPayables.TabIndex = 22;
		this.txtNetPayables.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(314, 20);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label7.TabIndex = 21;
		this.Label7.Text = "Paid Amount";
		System.Windows.Forms.TextBox textBox5 = this.txtPaidAmount;
		location = new System.Drawing.Point(435, 16);
		textBox5.Location = location;
		this.txtPaidAmount.MaxLength = 5;
		this.txtPaidAmount.Name = "txtPaidAmount";
		this.txtPaidAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtPaidAmount;
		size = new System.Drawing.Size(192, 20);
		textBox6.Size = size;
		this.txtPaidAmount.TabIndex = 20;
		this.txtPaidAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(5, 73);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label6.TabIndex = 19;
		this.Label6.Text = "Total Returns";
		System.Windows.Forms.TextBox textBox7 = this.txtReturns;
		location = new System.Drawing.Point(110, 71);
		textBox7.Location = location;
		this.txtReturns.MaxLength = 5;
		this.txtReturns.Name = "txtReturns";
		this.txtReturns.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtReturns;
		size = new System.Drawing.Size(169, 20);
		textBox8.Size = size;
		this.txtReturns.TabIndex = 18;
		this.txtReturns.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(5, 47);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label5.TabIndex = 17;
		this.Label5.Text = "Total Purchases";
		System.Windows.Forms.TextBox textBox9 = this.txtPurchases;
		location = new System.Drawing.Point(110, 45);
		textBox9.Location = location;
		this.txtPurchases.MaxLength = 5;
		this.txtPurchases.Name = "txtPurchases";
		this.txtPurchases.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtPurchases;
		size = new System.Drawing.Size(169, 20);
		textBox10.Size = size;
		this.txtPurchases.TabIndex = 16;
		this.txtPurchases.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(5, 21);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.Label4.TabIndex = 15;
		this.Label4.Text = "Openinig  Balance";
		System.Windows.Forms.TextBox textBox11 = this.txtOpeningBalance;
		location = new System.Drawing.Point(110, 19);
		textBox11.Location = location;
		this.txtOpeningBalance.MaxLength = 5;
		this.txtOpeningBalance.Name = "txtOpeningBalance";
		this.txtOpeningBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtOpeningBalance;
		size = new System.Drawing.Size(169, 20);
		textBox12.Size = size;
		this.txtOpeningBalance.TabIndex = 14;
		this.txtOpeningBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.MultiPaymentsgrp);
		this.GroupBox1.Controls.Add(this.txtAdjustmentAmount);
		this.GroupBox1.Controls.Add(this.chkCheckBounce);
		this.GroupBox1.Controls.Add(this.grpCheque);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cmbPaymentMode);
		this.GroupBox1.Controls.Add(this.dtpPaymentDate);
		this.GroupBox1.Controls.Add(this.cmbSupplierName);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtPaymentAmount);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(996, 135);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.MultiPaymentsgrp.Controls.Add(this.btnPaymDetails);
		System.Windows.Forms.GroupBox multiPaymentsgrp = this.MultiPaymentsgrp;
		location = new System.Drawing.Point(438, 62);
		multiPaymentsgrp.Location = location;
		this.MultiPaymentsgrp.Name = "MultiPaymentsgrp";
		System.Windows.Forms.GroupBox multiPaymentsgrp2 = this.MultiPaymentsgrp;
		size = new System.Drawing.Size(192, 63);
		multiPaymentsgrp2.Size = size;
		this.MultiPaymentsgrp.TabIndex = 4;
		this.MultiPaymentsgrp.TabStop = false;
		System.Windows.Forms.Button button = this.btnPaymDetails;
		location = new System.Drawing.Point(6, 14);
		button.Location = location;
		this.btnPaymDetails.Name = "btnPaymDetails";
		System.Windows.Forms.Button button2 = this.btnPaymDetails;
		size = new System.Drawing.Size(180, 37);
		button2.Size = size;
		this.btnPaymDetails.TabIndex = 19;
		this.btnPaymDetails.Text = "Multi Payments";
		this.btnPaymDetails.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox13 = this.txtAdjustmentAmount;
		location = new System.Drawing.Point(672, 40);
		textBox13.Location = location;
		this.txtAdjustmentAmount.MaxLength = 50;
		this.txtAdjustmentAmount.Name = "txtAdjustmentAmount";
		System.Windows.Forms.TextBox textBox14 = this.txtAdjustmentAmount;
		size = new System.Drawing.Size(194, 20);
		textBox14.Size = size;
		this.txtAdjustmentAmount.TabIndex = 17;
		this.txtAdjustmentAmount.Tag = "";
		this.txtAdjustmentAmount.Visible = false;
		this.chkCheckBounce.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCheckBounce;
		location = new System.Drawing.Point(672, 14);
		checkBox.Location = location;
		this.chkCheckBounce.Name = "chkCheckBounce";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCheckBounce;
		size = new System.Drawing.Size(108, 17);
		checkBox2.Size = size;
		this.chkCheckBounce.TabIndex = 6;
		this.chkCheckBounce.Text = "Is Check Bounce";
		this.chkCheckBounce.UseVisualStyleBackColor = true;
		this.chkCheckBounce.Visible = false;
		this.grpCheque.Controls.Add(this.txtBankName);
		this.grpCheque.Controls.Add(this.Label3);
		this.grpCheque.Controls.Add(this.Label2);
		this.grpCheque.Controls.Add(this.txtNumber);
		System.Windows.Forms.GroupBox groupBox7 = this.grpCheque;
		location = new System.Drawing.Point(321, 66);
		groupBox7.Location = location;
		this.grpCheque.Name = "grpCheque";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCheque;
		size = new System.Drawing.Size(309, 62);
		groupBox8.Size = size;
		this.grpCheque.TabIndex = 10;
		this.grpCheque.TabStop = false;
		this.grpCheque.Text = "Cheque Detail";
		System.Windows.Forms.TextBox textBox15 = this.txtBankName;
		location = new System.Drawing.Point(117, 36);
		textBox15.Location = location;
		this.txtBankName.MaxLength = 25;
		this.txtBankName.Name = "txtBankName";
		System.Windows.Forms.TextBox textBox16 = this.txtBankName;
		size = new System.Drawing.Size(192, 20);
		textBox16.Size = size;
		this.txtBankName.TabIndex = 3;
		this.txtBankName.Tag = "";
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(12, 38);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Bank Name";
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(12, 16);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Number";
		System.Windows.Forms.TextBox textBox17 = this.txtNumber;
		location = new System.Drawing.Point(117, 13);
		textBox17.Location = location;
		this.txtNumber.MaxLength = 25;
		this.txtNumber.Name = "txtNumber";
		System.Windows.Forms.TextBox textBox18 = this.txtNumber;
		size = new System.Drawing.Size(192, 20);
		textBox18.Size = size;
		this.txtNumber.TabIndex = 1;
		this.txtNumber.Tag = "";
		System.Windows.Forms.Label label19 = this.Label1;
		location = new System.Drawing.Point(323, 30);
		label19.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label20 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "Comments";
		this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPaymentMode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPaymentMode;
		location = new System.Drawing.Point(115, 93);
		comboBox.Location = location;
		this.cmbPaymentMode.Name = "cmbPaymentMode";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPaymentMode;
		size = new System.Drawing.Size(168, 21);
		comboBox2.Size = size;
		this.cmbPaymentMode.TabIndex = 7;
		this.cmbPaymentMode.Tag = "IsRequired";
		this.dtpPaymentDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpPaymentDate;
		location = new System.Drawing.Point(115, 41);
		dateTimePicker.Location = location;
		this.dtpPaymentDate.Name = "dtpPaymentDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpPaymentDate;
		size = new System.Drawing.Size(167, 20);
		dateTimePicker2.Size = size;
		this.dtpPaymentDate.TabIndex = 3;
		this.cmbSupplierName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbSupplierName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbSupplierName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbSupplierName;
		location = new System.Drawing.Point(114, 14);
		comboBox3.Location = location;
		this.cmbSupplierName.Name = "cmbSupplierName";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbSupplierName;
		size = new System.Drawing.Size(168, 21);
		comboBox4.Size = size;
		this.cmbSupplierName.TabIndex = 1;
		this.cmbSupplierName.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblComments;
		location = new System.Drawing.Point(8, 96);
		label21.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label22 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblComments.TabIndex = 6;
		this.lblComments.Text = "Payment Mode";
		System.Windows.Forms.Label label23 = this.lblSortOrder;
		location = new System.Drawing.Point(8, 69);
		label23.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label24 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblSortOrder.TabIndex = 4;
		this.lblSortOrder.Text = "Payment Amount";
		System.Windows.Forms.Label label25 = this.lblCode;
		location = new System.Drawing.Point(8, 45);
		label25.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label26 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Payment Date";
		System.Windows.Forms.TextBox textBox19 = this.txtComments;
		location = new System.Drawing.Point(438, 17);
		textBox19.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox20 = this.txtComments;
		size = new System.Drawing.Size(192, 47);
		textBox20.Size = size;
		this.txtComments.TabIndex = 9;
		System.Windows.Forms.TextBox textBox21 = this.txtPaymentAmount;
		location = new System.Drawing.Point(115, 67);
		textBox21.Location = location;
		this.txtPaymentAmount.MaxLength = 10;
		this.txtPaymentAmount.Name = "txtPaymentAmount";
		System.Windows.Forms.TextBox textBox22 = this.txtPaymentAmount;
		size = new System.Drawing.Size(168, 20);
		textBox22.Size = size;
		this.txtPaymentAmount.TabIndex = 5;
		this.txtPaymentAmount.Tag = "IsRequired";
		this.txtPaymentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label27 = this.lblName;
		location = new System.Drawing.Point(7, 17);
		label27.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label28 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Supplier Name";
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.chkShowPaymentsAfterLastClosing);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 265);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(996, 262);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Show Payments  After Last Closing";
		this.chkShowPaymentsAfterLastClosing.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowPaymentsAfterLastClosing;
		location = new System.Drawing.Point(181, 0);
		checkBox3.Location = location;
		this.chkShowPaymentsAfterLastClosing.Name = "chkShowPaymentsAfterLastClosing";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowPaymentsAfterLastClosing;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkShowPaymentsAfterLastClosing.TabIndex = 0;
		this.chkShowPaymentsAfterLastClosing.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 57);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 202);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 2;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button3 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button3.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button4 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button7.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button8 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnLast.TabIndex = 8;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 6;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnFirst.TabIndex = 5;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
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
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.btnOSK);
		this.Panel1.Controls.Add(this.ToolStrip1);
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
		this.Panel1.TabIndex = 5;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button23 = this.btnOSK;
		location = new System.Drawing.Point(754, 53);
		button23.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button24 = this.btnOSK;
		size = new System.Drawing.Size(111, 44);
		button24.Size = size;
		this.btnOSK.TabIndex = 60;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.ToolStrip1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(899, 2);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 59;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.rpt3inchReport });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "Print Portrait Report";
		this.rpt3inchReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.rpt3inchReport.Name = "rpt3inchReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.rpt3inchReport;
		size = new System.Drawing.Size(144, 22);
		toolStripMenuItem.Size = size;
		this.rpt3inchReport.Text = "3 Inch Report";
		this.Service1.Credentials = null;
		this.Service1.Url = "http://dev1-04a:2573/Service.asmx";
		this.Service1.UseDefaultCredentials = false;
		this.txtInvoiceNo.AdjustmentAmount = 0.0;
		this.txtInvoiceNo.FilterByShopID = 0;
		this.txtInvoiceNo.FilterBySupplierID = 0;
		this.txtInvoiceNo.InvoiceAmount = 0.0;
		this.txtInvoiceNo.InvoiceCode = "";
		this.txtInvoiceNo.InvoiceID = 0;
		Candela.uiCtrlInvoiceCode obj = this.txtInvoiceNo;
		System.DateTime lastClosingDate = new System.DateTime(0L);
		obj.LastClosingDate = lastClosingDate;
		Candela.uiCtrlInvoiceCode obj2 = this.txtInvoiceNo;
		location = new System.Drawing.Point(8, 29);
		obj2.Location = location;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		this.txtInvoiceNo.ShopID = 0;
		Candela.uiCtrlInvoiceCode obj3 = this.txtInvoiceNo;
		size = new System.Drawing.Size(194, 20);
		obj3.Size = size;
		this.txtInvoiceNo.TabIndex = 28;
		this.txtInvoiceNo.Tag = null;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 25);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmSupplierPayments";
		this.Text = "Supplier Payments";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCity.ResumeLayout(false);
		this.TabPgSupplierPayments.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpInvoice.ResumeLayout(false);
		this.grpInvoice.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.MultiPaymentsgrp.ResumeLayout(false);
		this.grpCheque.ResumeLayout(false);
		this.grpCheque.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[11].Visible = false;
			}
			grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].Caption = "GRN Invoice Total Amount";
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				column.FormatString = string.Empty;
				column.AutoSize();
			}
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].Caption = "GRN Invoice #";
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[11].Width = 200;
			grdAllRecords.RootTable.Columns[10].Width = 220;
			grdAllRecords.RootTable.Columns[1].Width = 200;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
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
				grpInvoice.Enabled = true;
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				grpInvoice.Enabled = false;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Delete"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new SupplierPaymentDAL().Deleted(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-SP-003;SMS-SP-006", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, "---Select---", TextCompare: false) == 0, "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?SupplierName?="), cmbSupplierName.Text), ";?Amount?="), mobjModel.PaymentAmount.ToString()), ";?Time?="), mobjModel.PaymentDate), ";?PaymentMode?="), mobjModel.PaymentMode.Name), " ")), mobjModel.Supplier.SupplierID);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
						cboCities_SelectedIndexChanged(null, null);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, cmbSupplierName.Name, TextCompare: false) == 0)
			{
				DataTable all = new SupplierDAL().GetAll("DeActive");
				DataRow dataRow = all.NewRow();
				dataRow["Supplier ID"] = 0;
				dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
				all.Rows.InsertAt(dataRow, 0);
				cmbSupplierName.ValueMember = "Supplier ID";
				cmbSupplierName.DisplayMember = "Supplier Name";
				cmbSupplierName.DataSource = all;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, cmbPaymentMode.Name, TextCompare: false) == 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierPaymentTypeList.ToString()], "[Payment Type ID] <> 2");
				cmbPaymentMode.ValueMember = "Payment Type ID";
				cmbPaymentMode.DisplayMember = "Payment Type Name";
				cmbPaymentMode.DataSource = filterDataFromDataTable;
			}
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
			mobjModel = new SupplierPayments();
			SupplierPayments supplierPayments = mobjModel;
			if (btnUpdate.Enabled)
			{
				supplierPayments.ID = intPkId;
			}
			supplierPayments.CashAmount = cashAmt;
			supplierPayments.Supplier = new Supplier();
			supplierPayments.Supplier.SupplierID = Conversions.ToInteger(cmbSupplierName.SelectedValue);
			supplierPayments.Supplier.SupplierName = cmbSupplierName.Text;
			supplierPayments.PaymentDate = dtpPaymentDate.Value;
			supplierPayments.PaymentAmount = Conversions.ToDouble(txtPaymentAmount.Text.Trim());
			supplierPayments.PaymentMode = new SupplierPaymentMode();
			supplierPayments.PaymentMode.ID = Conversions.ToInteger(cmbPaymentMode.SelectedValue);
			supplierPayments.PaymentMode.Name = cmbPaymentMode.Text;
			supplierPayments.Comments = txtComments.Text.Trim().Replace("'", "''");
			supplierPayments.ChequeNo = txtNumber.Text.Trim().Replace("'", "''");
			supplierPayments.BankName = txtBankName.Text.Trim().Replace("'", "''");
			supplierPayments.IsCechkBounce = chkCheckBounce.Checked;
			supplierPayments.InvoiceShopId = txtInvoiceNo.ShopID;
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				supplierPayments.ExchanageRate = ModUtlVariables.ExchangeRate;
			}
			supplierPayments.ActivityLog = new Model.ActivityLog();
			supplierPayments.Invoice = new Invoice();
			supplierPayments.Invoice.InvoiceID = txtInvoiceNo.InvoiceID;
			supplierPayments.Shop = new Shop();
			supplierPayments.Shop = global::Utility.Utility.DeepCopy(ModUtlVariables.gObjUserInfo.ShopInfo);
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				supplierPayments.Shop.ShopID = Conversions.ToInteger(Interaction.IIf(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.gintFirstWareHouseShopID));
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				supplierPayments.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			else
			{
				supplierPayments.Shop.ShopID = -99;
			}
			supplierPayments.User = ModUtlVariables.gObjUserInfo;
			supplierPayments.ActivityLog.LogGroup = "Purchase";
			supplierPayments.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			supplierPayments.ActivityLog.ScreenTitle = Text;
			supplierPayments.ActivityLog.Source = "Supplier Payments";
			supplierPayments.SupplierLedger = new SupplierLedger();
			supplierPayments.ActivityLog.ShopID = -1;
			if (btnDelete.Enabled)
			{
				supplierPayments.SupplierLedger.SupplierAccountID = Conversion.Val(grdAllRecords.GetRow().Cells[14].Value.ToString());
			}
			supplierPayments.SupplierLedger.Shop = supplierPayments.Shop;
			supplierPayments.SupplierLedger.Supplier = supplierPayments.Supplier;
			supplierPayments.SupplierLedger.Amount = Conversions.ToDouble(txtPaymentAmount.Text);
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			supplierPayments.SupplierLedger.TransactionDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			supplierPayments.SupplierLedger.ChequeBounce = chkCheckBounce.Checked;
			supplierPayments.SupplierLedger.TransactionType = global::Utility.Utility.EnumTransactionType.Payment.ToString();
			supplierPayments.SupplierLedger.ActivityLog = supplierPayments.ActivityLog;
			supplierPayments.SupplierLedger.TransactionID = supplierPayments.ID;
			if (dtTenderPaymentDetails != null)
			{
				foreach (DataRow row in dtTenderPaymentDetails.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[2])), 0, RuntimeHelpers.GetObjectValue(row[2])), 0, TextCompare: false))
					{
						TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
						TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
						tenderPaymentDetails2.ShopId = mobjModel.Shop.ShopID;
						tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row[0]));
						tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[2]));
						tenderPaymentDetails2.RefNo = Convert.ToString(RuntimeHelpers.GetObjectValue(row[3]));
						tenderPaymentDetails2.CardNo = row["CardNo"].ToString();
						tenderPaymentDetails2.CardHolderName = row["CardHolderName"].ToString();
						tenderPaymentDetails2 = null;
						supplierPayments.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
			}
			supplierPayments = null;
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
		try
		{
			DateTime dateTime = (DateTime)new SupplierPaymentDAL().GetPurchaseLastClosingDate(Conversions.ToInteger(cmbSupplierName.SelectedValue));
			SupplierPayments paymentDetail = new SupplierPaymentDAL().GetPaymentDetail(Conversions.ToInteger(cmbSupplierName.SelectedValue), dateTime);
			txtOpeningBalance.Text = Strings.Format(Convert.ToDouble(paymentDetail.OpeningBalance), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtPurchases.Text = Strings.Format(Convert.ToDouble(paymentDetail.TotalPurchases), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtPaidAmount.Text = Strings.Format(Convert.ToDouble(paymentDetail.PaidAmount), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtReturns.Text = Strings.Format(Convert.ToDouble(paymentDetail.TotalReturns * -1.0), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtNetPayables.Text = Strings.Format(Convert.ToDouble(paymentDetail.NetPayables), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdAllRecords.DataSource = new SupplierPaymentDAL().GetAll(Conversions.ToInteger(cmbSupplierName.SelectedValue), Conversions.ToByte(Interaction.IIf(chkShowPaymentsAfterLastClosing.Checked, 1, 0)), dateTime);
			grdAllRecords.RetrieveStructure();
			txtInvoiceNo.FilterBySupplierID = Conversions.ToInteger(cmbSupplierName.SelectedValue);
			txtInvoiceNo.LastClosingDate = dateTime;
			ApplyGridSettings();
			grdAllRecords_SelectionChanged(null, null);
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
		bool result;
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = ((intPkId == 0) ? Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")) : Conversions.ToDate(Strings.Format(DBTransDate, "dd/MMM/yyyy hh:mm:ss tt")));
			CommonDAL commonDAL = new CommonDAL();
			if (cmbSupplierName.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cmbSupplierName.Focus();
				result = false;
			}
			else
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					try
					{
						if (Convert.ToDouble(txtPaymentAmount.Text.Trim()) != 0.0)
						{
							goto end_IL_00db;
						}
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAmountCantZero"));
						txtPaymentAmount.Focus();
						result = false;
						goto end_IL_0002;
						end_IL_00db:;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidValue"));
						txtPaymentAmount.Focus();
						result = false;
						ProjectData.ClearProjectError();
						goto end_IL_0002;
					}
				}
				if (cmbPaymentMode.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					cmbPaymentMode.Focus();
					result = false;
				}
				else
				{
					FillModel();
					if (Mode != global::Utility.Utility.EnumDataMode.New)
					{
						goto IL_026b;
					}
					new SupplierPaymentDAL().IsValidateForSave(mobjModel);
					if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
					{
					}
					if (mobjModel.Shop.ShopID == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMessageSupplierPayments"));
						result = false;
					}
					else
					{
						if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) || !new SupplierDAL().CheckDeactiveSupplier(mobjModel.Supplier.SupplierID))
						{
							goto IL_026b;
						}
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeactiveSupplierPayment"));
						result = false;
					}
				}
			}
			goto end_IL_0002;
			IL_046b:
			result = true;
			goto end_IL_0002;
			IL_026b:
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) != 0)
			{
				goto IL_03c6;
			}
			new SupplierPaymentDAL().IsValidateForUpdateDelete(mobjModel, Conversions.ToDate(grdAllRecords.GetRow().Cells[1].Text));
			if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpPaymentDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			if (mobjModel.Shop.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMessageSupplierPayments"));
				result = false;
			}
			else
			{
				if (!new SupplierDAL().CheckDeactiveSupplier(mobjModel.Supplier.SupplierID))
				{
					goto IL_03c6;
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Supplier payment can not be update, selected supplier is deactive");
				result = false;
			}
			goto end_IL_0002;
			IL_03c6:
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) != 0)
			{
				goto IL_046b;
			}
			new SupplierPaymentDAL().IsValidateForUpdateDelete(mobjModel, Conversions.ToDate(grdAllRecords.GetRow().Cells[1].Text));
			if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			if (mobjModel.Shop.ShopID != 0)
			{
				goto IL_046b;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMessageSupplierPayments"));
			result = false;
			end_IL_0002:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			intPkId = 0;
			InvoiceID = 0;
			grpInvoice.Enabled = true;
			txtInvoiceAmount.Text = string.Empty;
			dtpPaymentDate.Value = CBOCollectionDAL.GetServerDateTime();
			txtPaymentAmount.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtNumber.Text = string.Empty;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
			{
				if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SupplierPaymentIntegrationforStores").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)))
				{
					txtBankName.Enabled = false;
					txtBankName.Text = new SupplierPaymentDAL().GetMappedBankName(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
			}
			else
			{
				txtBankName.Text = string.Empty;
			}
			chkCheckBounce.Checked = false;
			txtAdjustmentAmount.Text = string.Empty;
			txtInvoiceNo.txtInvoiceCode.Text = string.Empty;
			txtInvoiceNo.InvoiceID = 0;
			cmbSupplierName.Focus();
			dtTenderPaymentDetails = null;
			isMultiPaymentSaveClick = false;
			cashAmt = 0.0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new SupplierPaymentDAL().Add(mobjModel))
				{
					try
					{
						objdall.SendSMS("SMS-SP-001;SMS-SP-004", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, "---Select---", TextCompare: false) == 0, "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?SupplierName?="), cmbSupplierName.Text), ";?Amount?="), mobjModel.PaymentAmount.ToString()), ";?Time?="), mobjModel.PaymentDate), ";?PaymentMode?="), mobjModel.PaymentMode.Name), " ")), mobjModel.Supplier.SupplierID);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					GetAllRecords();
					ReSetControls();
					cboCities_SelectedIndexChanged(null, null);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (!ex4.Message.Contains("Arithmetic overflow error converting numeric to data type numeric"))
			{
				throw ex4;
			}
			ModUtlGlobalFunctions.ShowErrorMessage("Amount has exceeded the limit. Please try again");
			txtPaymentAmount.Focus();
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new SupplierPaymentDAL().Update(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-SP-002;SMS-SP-005", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("?ShopName?=", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, "---Select---", TextCompare: false) == 0, "Head Office", ModUtlVariables.gObjUserInfo.ShopInfo.ShopName)), ";?SupplierName?="), cmbSupplierName.Text), ";?Amount?="), mobjModel.PaymentAmount.ToString()), ";?Time?="), mobjModel.PaymentDate), ";?PaymentMode?="), mobjModel.PaymentMode.Name), " ")), mobjModel.Supplier.SupplierID);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						GetAllRecords();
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
						cboCities_SelectedIndexChanged(null, null);
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (!ex4.Message.Contains("Arithmetic overflow error converting numeric to data type numeric"))
				{
					throw ex4;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("Amount has exceeded the limit. Please try again");
				txtPaymentAmount.Focus();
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

	private void frmDefArea_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefArea_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos(cmbSupplierName.Name);
			FillCombos(cmbPaymentMode.Name);
			Search_Supplier();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				if (btnReports.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnReports_ButtonClick(null, e2);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Supplier Payments");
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
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else
				{
					if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[3].Text), "", grdAllRecords.GetRow().Cells[3].Text));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtInvoiceNo.Text.Trim(), "", TextCompare: false) != 0)
					{
						txtInvoiceAmount.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[4].Text), "", grdAllRecords.GetRow().Cells[4].Text.Replace("$", "")));
					}
					else
					{
						txtInvoiceAmount.Text = string.Empty;
					}
					txtAdjustmentAmount.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[13].Text), "", grdAllRecords.GetRow().Cells[13].Text));
					dtpPaymentDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[1].Text), "", grdAllRecords.GetRow().Cells[1].Text));
					DBTransDate = Conversions.ToDate(grdAllRecords.GetRow().Cells[1].Value);
					txtPaymentAmount.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[2].Text), "", grdAllRecords.GetRow().Cells[2].Text));
					txtPaymentAmount.Text = Strings.FormatNumber(txtPaymentAmount.Text, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
					double value = Conversions.ToDouble(txtPaymentAmount.Text);
					txtPaymentAmount.Text = Strings.Format(Convert.ToDouble(value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[10].Text), "", grdAllRecords.GetRow().Cells[10].Text));
					cmbPaymentMode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[5].Text), "", grdAllRecords.GetRow().Cells[5].Text));
					cmbPaymentMode_SelectedIndexChanged(RuntimeHelpers.GetObjectValue(sender), e);
					txtNumber.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[6].Text), "", grdAllRecords.GetRow().Cells[6].Text));
					txtBankName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[7].Text), "", grdAllRecords.GetRow().Cells[7].Text));
					InvoiceID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[9].Text), 0, Conversion.Val(grdAllRecords.GetRow().Cells[9].Text)));
					chkCheckBounce.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[8].Text), false, grdAllRecords.GetRow().Cells[8].Text));
					dtTenderPaymentDetails = (DataTable)new SupplierPaymentDAL().GetMultiPaymentDetail(Conversions.ToInteger(cmbSupplierName.SelectedValue), intPkId, Conversions.ToInteger(grdAllRecords.GetRow().Cells[12].Text));
					cashAmt = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetRow().Cells[15].Text), "", grdAllRecords.GetRow().Cells[15].Text));
					string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
					else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
					{
						if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
						{
							if (global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
							{
								if (((double)ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == Conversions.ToDouble(grdAllRecords.GetRow().Cells[12].Text)) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[12].Text, "-99", TextCompare: false) == 0))
								{
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
								}
								else
								{
									ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[12].Text, "-99", TextCompare: false) == 0)
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
							}
							else
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells[12].Text, "-99", TextCompare: false) == 0)
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						}
						else
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
						}
					}
					else if ((double)ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == Conversions.ToDouble(grdAllRecords.GetRow().Cells[12].Text))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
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

	private void cboCities_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbPaymentMode.SelectedIndex != -1)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbPaymentMode.SelectedValue, 1, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbPaymentMode.SelectedValue, 0, TextCompare: false))))
				{
					grpCheque.Visible = false;
					MultiPaymentsgrp.Visible = false;
					btnPaymDetails.Visible = false;
					txtPaymentAmount.Enabled = true;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbPaymentMode.SelectedValue, 4, TextCompare: false))
				{
					grpCheque.Visible = false;
					MultiPaymentsgrp.Visible = true;
					btnPaymDetails.Visible = true;
					txtPaymentAmount.Enabled = false;
				}
				else
				{
					MultiPaymentsgrp.Visible = false;
					grpCheque.Visible = true;
					btnPaymDetails.Visible = false;
					txtPaymentAmount.Enabled = true;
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

	private void chkShowPaymentsAfterLastClosing_CheckedChanged(object sender, EventArgs e)
	{
		cboCities_SelectedIndexChanged(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void txtInvoiceNo_GetInvoice(uiCtrlInvoiceCode sender)
	{
		txtInvoiceAmount.Text = Conversions.ToString(sender.InvoiceAmount);
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		int num = Conversions.ToInteger(txtPurchases.Text);
		int num2 = Conversions.ToInteger(txtOpeningBalance.Text);
		int num3 = Conversions.ToInteger(txtReturns.Text);
		int num4 = checked(num2 + num - num3);
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Purchase\\rptSupplierPayment.rpt");
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("InvoiceNo", txtInvoiceNo.Text);
			hashtable.Add("SupplierName", cmbSupplierName.Text);
			hashtable.Add("Date", dtpPaymentDate.Value.ToString("yyyy-MM-dd"));
			hashtable.Add("PaymentAmount", grdAllRecords.GetRow().Cells[2].Text);
			hashtable.Add("PreviuosBalance", num4);
			hashtable.Add("NetReceivable", txtNetPayables.Text);
			hashtable.Add("PaymentMode", cmbPaymentMode.Text);
			hashtable.Add("BankName", txtBankName.Text);
			hashtable.Add("Number", txtNumber.Text);
			hashtable.Add("PaidAmount", txtPaidAmount.Text);
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public void FunAddReportPramaters3inch(string condition = "")
	{
		try
		{
			int num = Conversions.ToInteger(txtPurchases.Text);
			int num2 = Conversions.ToInteger(txtOpeningBalance.Text);
			int num3 = Conversions.ToInteger(txtReturns.Text);
			int num4 = checked(num2 + num - num3);
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\SupplierPayment3Inch.rdlc");
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("InvoiceNo", txtInvoiceNo.Text);
			hashtable.Add("SupplierName", cmbSupplierName.Text);
			hashtable.Add("Date", dtpPaymentDate.Value.ToString("yyyy-MM-dd"));
			hashtable.Add("PaymentAmount", grdAllRecords.GetRow().Cells[2].Text);
			hashtable.Add("PreviuosBalance", num4);
			hashtable.Add("NetReceivable", txtNetPayables.Text);
			hashtable.Add("PaymentMode", cmbPaymentMode.Text);
			hashtable.Add("BankName", txtBankName.Text);
			hashtable.Add("Number", txtNumber.Text);
			hashtable.Add("PaidAmount", txtPaidAmount.Text);
			hashtable.Add("PrintRights", "True");
			hashtable.Add("ExportRights", "True");
			hashtable.Add("blnEnablePointInPrice", global::Utility.Utility.gintAmountRound);
			ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
			reportViewerFor.Print = false;
			reportViewerFor.paramlist = hashtable;
			reportViewerFor.InvoiceType = "Supplier3Inch";
			reportViewerFor.ShowDialog();
			reportViewerFor.HideDetail = false;
			reportViewerFor.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount > 0)
			{
				if (true)
				{
					FunAddReportPramaters3inch();
					return;
				}
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundInGrid"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Search_Supplier()
	{
		try
		{
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbSupplierName.DisplayMember = "Supplier Name";
			cmbSupplierName.ValueMember = "Supplier ID";
			cmbSupplierName.DataSource = all;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in all.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Supplier ID"], 0, TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Supplier Name"]));
				}
			}
			cmbSupplierName.AutoCompleteCustomSource = autoCompleteStringCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSupplierPayments_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void btnPaymDetails_Click(object sender, EventArgs e)
	{
		try
		{
			CallPaymentDistribution();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void CallPaymentDistribution()
	{
		frmPaymetOptions frmPaymetOptions2 = new frmPaymetOptions();
		ModUtlGlobalFunctions.ApplyStyleSheet(frmPaymetOptions2, MyProject.Forms.frmPaymetOptions.Name);
		frmPaymetOptions2.formLoadName = "SupplierPayment";
		frmPaymetOptions2.ShowDialog();
		if (frmPaymetOptions2.DialogResult != DialogResult.Cancel)
		{
			cashAmt = Conversions.ToDouble(frmPaymetOptions2.txtCashPayment.Text);
			txtPaymentAmount.Text = frmPaymetOptions2.TextBox1.Text;
			frmPaymetOptions2.formLoadName = " ";
		}
	}

	private void rpt3inchReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount > 0)
			{
				FunAddReportPramaters3inch();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundInGrid"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount > 0)
			{
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFoundInGrid"));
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
