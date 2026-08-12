using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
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
public class frmDefSupplier : Form, IGeneral
{
	private enum EnumGrid
	{
		SupplierID,
		SupplierName,
		SupplierCode,
		Phone1,
		Phone2,
		Mobile,
		EMail,
		Fax,
		Address,
		ISReadOnly,
		SortOrder,
		Comments,
		ContactPerson,
		NTN,
		GLAccountID,
		City,
		EndDate,
		ThrdPartyIntg,
		GLAccountCode,
		CreditDays,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		GST_Reg_No,
		Company_Name,
		Supp_Region,
		Buss_Reg_No,
		Lead_Time,
		Credit_limit,
		MOA,
		Terms,
		Remarks,
		Return_Policy,
		Is_Sub_Supp,
		Cmb_Po_To_Main,
		main_supp,
		GLAdvanceTaxAccountCode,
		GLAdvanceTaxAccountID,
		ShopID,
		ShopName,
		HoldingTaxPercentage
	}

	private enum EnumPrsnInCharge
	{
		cboID,
		Title,
		Name,
		Designation,
		Phone,
		Email,
		Area,
		Remarks
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSupplier")]
	private TabControl _TabSupplier;

	[AccessedThroughProperty("TabPgSupplier")]
	private TabPage _TabPgSupplier;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("lblContactPerson")]
	private Label _lblContactPerson;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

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

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("txtContactPerson")]
	private TextBox _txtContactPerson;

	[AccessedThroughProperty("txtPhone1")]
	private TextBox _txtPhone1;

	[AccessedThroughProperty("ddlCity")]
	private ComboBox _ddlCity;

	[AccessedThroughProperty("lblPhone1")]
	private Label _lblPhone1;

	[AccessedThroughProperty("txtFax")]
	private TextBox _txtFax;

	[AccessedThroughProperty("lblFax")]
	private Label _lblFax;

	[AccessedThroughProperty("txtNTN")]
	private TextBox _txtNTN;

	[AccessedThroughProperty("lblNTN")]
	private Label _lblNTN;

	[AccessedThroughProperty("txtMobile")]
	private TextBox _txtMobile;

	[AccessedThroughProperty("lblMobile")]
	private Label _lblMobile;

	[AccessedThroughProperty("txtPhone2")]
	private TextBox _txtPhone2;

	[AccessedThroughProperty("lblPhone2")]
	private Label _lblPhone2;

	[AccessedThroughProperty("pnlGLAccount")]
	private Panel _pnlGLAccount;

	[AccessedThroughProperty("lblGLAccount")]
	private Label _lblGLAccount;

	[AccessedThroughProperty("txtGLAccount")]
	private uiCtrlGLAccount _txtGLAccount;

	[AccessedThroughProperty("txtEMail")]
	private TextBox _txtEMail;

	[AccessedThroughProperty("lblEMail")]
	private Label _lblEMail;

	[AccessedThroughProperty("txtOpeningBalance")]
	private TextBox _txtOpeningBalance;

	[AccessedThroughProperty("lblOpeningBalance")]
	private Label _lblOpeningBalance;

	[AccessedThroughProperty("lblOpeningDate")]
	private Label _lblOpeningDate;

	[AccessedThroughProperty("dtpOpening")]
	private DateTimePicker _dtpOpening;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblExpiry")]
	private Label _lblExpiry;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("txtThirdPartyIntg")]
	private TextBox _txtThirdPartyIntg;

	[AccessedThroughProperty("lblThrdPartIntg")]
	private Label _lblThrdPartIntg;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkIsSubSupplier")]
	private CheckBox _chkIsSubSupplier;

	[AccessedThroughProperty("cboMainSupp")]
	private ComboBox _cboMainSupp;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtCompanyName")]
	private TextBox _txtCompanyName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtGSTReg")]
	private TextBox _txtGSTReg;

	[AccessedThroughProperty("cboSupplierRegion")]
	private ComboBox _cboSupplierRegion;

	[AccessedThroughProperty("txtBussRegNo")]
	private TextBox _txtBussRegNo;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtTerms")]
	private TextBox _txtTerms;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtReturnPolicy")]
	private TextBox _txtReturnPolicy;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtLeadTime")]
	private TextBox _txtLeadTime;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("chkCombnPO")]
	private CheckBox _chkCombnPO;

	[AccessedThroughProperty("PrintDocument1")]
	private PrintDocument _PrintDocument1;

	[AccessedThroughProperty("grdPersonInCharge")]
	private GridEX _grdPersonInCharge;

	[AccessedThroughProperty("grpPrsnInCharge")]
	private GroupBox _grpPrsnInCharge;

	[AccessedThroughProperty("txtMOA")]
	private TextBox _txtMOA;

	[AccessedThroughProperty("txtCreditLimit")]
	private TextBox _txtCreditLimit;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lblSuppRegeion")]
	private Label _lblSuppRegeion;

	[AccessedThroughProperty("cboSuppRegion2")]
	private ComboBox _cboSuppRegion2;

	[AccessedThroughProperty("txtCreditDays")]
	private TextBox _txtCreditDays;

	[AccessedThroughProperty("lblCreditDays")]
	private Label _lblCreditDays;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtGLAdvanceTaxAccount")]
	private uiCtrlGLAccount _txtGLAdvanceTaxAccount;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("txtboxWithHolding")]
	private TextBox _txtboxWithHolding;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	private NameValueCollection mobjControlList;

	private Supplier mobjModel;

	private int intPkId;

	private string EndDate;

	private bool ChkEnbleSubSupp;

	internal virtual TabControl TabSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSupplier = value;
		}
	}

	internal virtual TabPage TabPgSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSupplier = value;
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

	internal virtual Label lblContactPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblContactPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblContactPerson = value;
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

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtName_Validating;
			if (_txtName != null)
			{
				_txtName.Validating -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.Validating += value2;
			}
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

	internal virtual TextBox txtContactPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContactPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtContactPerson = value;
		}
	}

	internal virtual TextBox txtPhone1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhone1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhone1 = value;
		}
	}

	internal virtual ComboBox ddlCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCity = value;
		}
	}

	internal virtual Label lblPhone1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhone1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhone1 = value;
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

	internal virtual Label lblNTN
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNTN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNTN = value;
		}
	}

	internal virtual TextBox txtMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobile = value;
		}
	}

	internal virtual Label lblMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobile = value;
		}
	}

	internal virtual TextBox txtPhone2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhone2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPhone2 = value;
		}
	}

	internal virtual Label lblPhone2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhone2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhone2 = value;
		}
	}

	internal virtual Panel pnlGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlGLAccount = value;
		}
	}

	internal virtual Label lblGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLAccount = value;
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

	internal virtual TextBox txtEMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEMail = value;
		}
	}

	internal virtual Label lblEMail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEMail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEMail = value;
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
			EventHandler value2 = txtOpeningBalance_TextChanged;
			EventHandler value3 = txtOpeningBalance_GotFocus;
			if (_txtOpeningBalance != null)
			{
				_txtOpeningBalance.Leave -= value2;
				_txtOpeningBalance.GotFocus -= value3;
			}
			_txtOpeningBalance = value;
			if (_txtOpeningBalance != null)
			{
				_txtOpeningBalance.Leave += value2;
				_txtOpeningBalance.GotFocus += value3;
			}
		}
	}

	internal virtual Label lblOpeningBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningBalance = value;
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

	internal virtual Label lblExpiry
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblExpiry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblExpiry = value;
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

	internal virtual TextBox txtThirdPartyIntg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtThirdPartyIntg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtThirdPartyIntg = value;
		}
	}

	internal virtual Label lblThrdPartIntg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblThrdPartIntg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblThrdPartIntg = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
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

	internal virtual CheckBox chkIsSubSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsSubSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsSubSupplier_CheckedChanged;
			if (_chkIsSubSupplier != null)
			{
				_chkIsSubSupplier.CheckedChanged -= value2;
			}
			_chkIsSubSupplier = value;
			if (_chkIsSubSupplier != null)
			{
				_chkIsSubSupplier.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboMainSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboMainSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboMainSupp_SelectedIndexChanged;
			if (_cboMainSupp != null)
			{
				_cboMainSupp.SelectedIndexChanged -= value2;
			}
			_cboMainSupp = value;
			if (_cboMainSupp != null)
			{
				_cboMainSupp.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtCompanyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCompanyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCompanyName = value;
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

	internal virtual TextBox txtGSTReg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGSTReg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGSTReg = value;
		}
	}

	internal virtual ComboBox cboSupplierRegion
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierRegion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplierRegion = value;
		}
	}

	internal virtual TextBox txtBussRegNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBussRegNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBussRegNo = value;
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

	internal virtual TextBox txtTerms
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTerms;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTerms = value;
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

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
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

	internal virtual TextBox txtReturnPolicy
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReturnPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReturnPolicy = value;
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

	internal virtual TextBox txtLeadTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLeadTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLeadTime = value;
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

	internal virtual CheckBox chkCombnPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCombnPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCombnPO = value;
		}
	}

	internal virtual PrintDocument PrintDocument1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDocument1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDocument1 = value;
		}
	}

	internal virtual GridEX grdPersonInCharge
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPersonInCharge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPersonInCharge = value;
		}
	}

	internal virtual GroupBox grpPrsnInCharge
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrsnInCharge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrsnInCharge = value;
		}
	}

	internal virtual TextBox txtMOA
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMOA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMOA_LostFocus;
			if (_txtMOA != null)
			{
				_txtMOA.LostFocus -= value2;
			}
			_txtMOA = value;
			if (_txtMOA != null)
			{
				_txtMOA.LostFocus += value2;
			}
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
			EventHandler value2 = txtCreditLimit_Leave;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.Leave -= value2;
			}
			_txtCreditLimit = value;
			if (_txtCreditLimit != null)
			{
				_txtCreditLimit.Leave += value2;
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

	internal virtual Label lblSuppRegeion
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSuppRegeion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSuppRegeion = value;
		}
	}

	internal virtual ComboBox cboSuppRegion2
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSuppRegion2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSuppRegion2 = value;
		}
	}

	internal virtual TextBox txtCreditDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCreditDays_KeyPress;
			EventHandler value3 = txtCreditDays_Leave;
			if (_txtCreditDays != null)
			{
				_txtCreditDays.KeyPress -= value2;
				_txtCreditDays.Leave -= value3;
			}
			_txtCreditDays = value;
			if (_txtCreditDays != null)
			{
				_txtCreditDays.KeyPress += value2;
				_txtCreditDays.Leave += value3;
			}
		}
	}

	internal virtual Label lblCreditDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditDays = value;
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

	internal virtual uiCtrlGLAccount txtGLAdvanceTaxAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLAdvanceTaxAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLAdvanceTaxAccount = value;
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

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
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

	internal virtual TextBox txtboxWithHolding
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtboxWithHolding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtboxWithHolding_Leave;
			EventHandler value3 = txtboxWithHolding_GotFocus;
			KeyPressEventHandler value4 = txtboxWithHolding_KeyPress;
			if (_txtboxWithHolding != null)
			{
				_txtboxWithHolding.Leave -= value2;
				_txtboxWithHolding.GotFocus -= value3;
				_txtboxWithHolding.KeyPress -= value4;
			}
			_txtboxWithHolding = value;
			if (_txtboxWithHolding != null)
			{
				_txtboxWithHolding.Leave += value2;
				_txtboxWithHolding.GotFocus += value3;
				_txtboxWithHolding.KeyPress += value4;
			}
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

	public frmDefSupplier()
	{
		base.Activated += frmCalendarSeason_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.Resize += frmDefSupplier_Resize;
		base.FormClosing += frmDefSupplier_FormClosing;
		base.Load += frmCalendarSeason_Load;
		__ENCAddToList(this);
		EndDate = string.Empty;
		ChkEnbleSubSupp = false;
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
		this.TabSupplier = new System.Windows.Forms.TabControl();
		this.TabPgSupplier = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpPrsnInCharge = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdPersonInCharge = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.txtMOA = new System.Windows.Forms.TextBox();
		this.txtLeadTime = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtReturnPolicy = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtTerms = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtBussRegNo = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.cboSupplierRegion = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtCompanyName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtGSTReg = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtboxWithHolding = new System.Windows.Forms.TextBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtGLAdvanceTaxAccount = new Candela.uiCtrlGLAccount();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtCreditDays = new System.Windows.Forms.TextBox();
		this.cboSuppRegion2 = new System.Windows.Forms.ComboBox();
		this.lblCreditDays = new System.Windows.Forms.Label();
		this.lblSuppRegeion = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkCombnPO = new System.Windows.Forms.CheckBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.cboMainSupp = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.chkIsSubSupplier = new System.Windows.Forms.CheckBox();
		this.lblName = new System.Windows.Forms.Label();
		this.txtThirdPartyIntg = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblThrdPartIntg = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblExpiry = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.lblOpeningDate = new System.Windows.Forms.Label();
		this.lblCity = new System.Windows.Forms.Label();
		this.dtpOpening = new System.Windows.Forms.DateTimePicker();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtOpeningBalance = new System.Windows.Forms.TextBox();
		this.lblContactPerson = new System.Windows.Forms.Label();
		this.lblOpeningBalance = new System.Windows.Forms.Label();
		this.lblAddress = new System.Windows.Forms.Label();
		this.pnlGLAccount = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtGLAccount = new Candela.uiCtrlGLAccount();
		this.lblGLAccount = new System.Windows.Forms.Label();
		this.txtContactPerson = new System.Windows.Forms.TextBox();
		this.txtFax = new System.Windows.Forms.TextBox();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.lblFax = new System.Windows.Forms.Label();
		this.lblPhone1 = new System.Windows.Forms.Label();
		this.txtNTN = new System.Windows.Forms.TextBox();
		this.ddlCity = new System.Windows.Forms.ComboBox();
		this.lblNTN = new System.Windows.Forms.Label();
		this.txtPhone1 = new System.Windows.Forms.TextBox();
		this.txtMobile = new System.Windows.Forms.TextBox();
		this.lblPhone2 = new System.Windows.Forms.Label();
		this.lblMobile = new System.Windows.Forms.Label();
		this.txtPhone2 = new System.Windows.Forms.TextBox();
		this.txtEMail = new System.Windows.Forms.TextBox();
		this.lblEMail = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.PrintDocument1 = new System.Drawing.Printing.PrintDocument();
		this.TabSupplier.SuspendLayout();
		this.TabPgSupplier.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpPrsnInCharge.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPersonInCharge).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.pnlGLAccount.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSupplier.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabSupplier.Controls.Add(this.TabPgSupplier);
		this.TabSupplier.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabSupplier = this.TabSupplier;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSupplier.Location = location;
		System.Windows.Forms.TabControl tabSupplier2 = this.TabSupplier;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSupplier2.Margin = margin;
		this.TabSupplier.Name = "TabSupplier";
		System.Windows.Forms.TabControl tabSupplier3 = this.TabSupplier;
		location = new System.Drawing.Point(0, 0);
		tabSupplier3.Padding = location;
		this.TabSupplier.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSupplier4 = this.TabSupplier;
		System.Drawing.Size size = new System.Drawing.Size(1028, 495);
		tabSupplier4.Size = size;
		this.TabSupplier.TabIndex = 1;
		this.TabPgSupplier.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSupplier = this.TabPgSupplier;
		location = new System.Drawing.Point(4, 22);
		tabPgSupplier.Location = location;
		System.Windows.Forms.TabPage tabPgSupplier2 = this.TabPgSupplier;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSupplier2.Margin = margin;
		this.TabPgSupplier.Name = "TabPgSupplier";
		System.Windows.Forms.TabPage tabPgSupplier3 = this.TabPgSupplier;
		size = new System.Drawing.Size(1020, 469);
		tabPgSupplier3.Size = size;
		this.TabPgSupplier.TabIndex = 0;
		this.TabPgSupplier.Text = "Suppliers";
		this.TabPgSupplier.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpPrsnInCharge);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1020, 469);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpPrsnInCharge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpPrsnInCharge.Controls.Add(this.UiCtrlGridBar2);
		this.grpPrsnInCharge.Controls.Add(this.grdPersonInCharge);
		System.Windows.Forms.GroupBox groupBox3 = this.grpPrsnInCharge;
		location = new System.Drawing.Point(7, 401);
		groupBox3.Location = location;
		this.grpPrsnInCharge.Name = "grpPrsnInCharge";
		System.Windows.Forms.GroupBox groupBox4 = this.grpPrsnInCharge;
		size = new System.Drawing.Size(1002, 63);
		groupBox4.Size = size;
		this.grpPrsnInCharge.TabIndex = 2;
		this.grpPrsnInCharge.TabStop = false;
		this.grpPrsnInCharge.Text = "Person in Charge";
		this.grpPrsnInCharge.Visible = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 15);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdPersonInCharge;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 25;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdPersonInCharge.AllowDrop = true;
		this.grdPersonInCharge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdPersonInCharge.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPersonInCharge.EmptyRows = true;
		this.grdPersonInCharge.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPersonInCharge.GroupByBoxVisible = false;
		this.grdPersonInCharge.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdPersonInCharge;
		location = new System.Drawing.Point(7, 48);
		gridEX.Location = location;
		this.grdPersonInCharge.Name = "grdPersonInCharge";
		this.grdPersonInCharge.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdPersonInCharge;
		size = new System.Drawing.Size(989, 9);
		gridEX2.Size = size;
		this.grdPersonInCharge.TabIndex = 0;
		this.grdPersonInCharge.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.txtCreditLimit);
		this.GroupBox4.Controls.Add(this.txtMOA);
		this.GroupBox4.Controls.Add(this.txtLeadTime);
		this.GroupBox4.Controls.Add(this.Label12);
		this.GroupBox4.Controls.Add(this.Label11);
		this.GroupBox4.Controls.Add(this.txtReturnPolicy);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.txtRemarks);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.txtTerms);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.txtBussRegNo);
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.cboSupplierRegion);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.txtCompanyName);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.txtGSTReg);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(7, 273);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(1007, 123);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtCreditLimit;
		location = new System.Drawing.Point(799, 36);
		textBox.Location = location;
		this.txtCreditLimit.MaxLength = 8;
		this.txtCreditLimit.Name = "txtCreditLimit";
		System.Windows.Forms.TextBox textBox2 = this.txtCreditLimit;
		size = new System.Drawing.Size(193, 20);
		textBox2.Size = size;
		this.txtCreditLimit.TabIndex = 27;
		this.txtCreditLimit.Tag = "";
		this.txtCreditLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtMOA;
		location = new System.Drawing.Point(113, 60);
		textBox3.Location = location;
		this.txtMOA.MaxLength = 8;
		this.txtMOA.Name = "txtMOA";
		System.Windows.Forms.TextBox textBox4 = this.txtMOA;
		size = new System.Drawing.Size(211, 20);
		textBox4.Size = size;
		this.txtMOA.TabIndex = 21;
		this.txtMOA.Tag = "";
		this.txtMOA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtLeadTime;
		location = new System.Drawing.Point(471, 34);
		textBox5.Location = location;
		this.txtLeadTime.MaxLength = 50;
		this.txtLeadTime.Name = "txtLeadTime";
		System.Windows.Forms.TextBox textBox6 = this.txtLeadTime;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtLeadTime.TabIndex = 24;
		this.txtLeadTime.Tag = "";
		System.Windows.Forms.Label label = this.Label12;
		location = new System.Drawing.Point(6, 65);
		label.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label2 = this.Label12;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label12.TabIndex = 20;
		this.Label12.Text = "MOA";
		System.Windows.Forms.Label label3 = this.Label11;
		location = new System.Drawing.Point(697, 42);
		label3.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label4 = this.Label11;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label11.TabIndex = 18;
		this.Label11.Text = "Credit Limit";
		System.Windows.Forms.TextBox textBox7 = this.txtReturnPolicy;
		location = new System.Drawing.Point(799, 60);
		textBox7.Location = location;
		this.txtReturnPolicy.MaxLength = 250;
		this.txtReturnPolicy.Multiline = true;
		this.txtReturnPolicy.Name = "txtReturnPolicy";
		System.Windows.Forms.TextBox textBox8 = this.txtReturnPolicy;
		size = new System.Drawing.Size(195, 59);
		textBox8.Size = size;
		this.txtReturnPolicy.TabIndex = 28;
		this.txtReturnPolicy.Tag = "";
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(697, 70);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.Label10.TabIndex = 16;
		this.Label10.Text = "Return Policy";
		System.Windows.Forms.TextBox textBox9 = this.txtRemarks;
		location = new System.Drawing.Point(471, 60);
		textBox9.Location = location;
		this.txtRemarks.MaxLength = 250;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox10 = this.txtRemarks;
		size = new System.Drawing.Size(212, 59);
		textBox10.Size = size;
		this.txtRemarks.TabIndex = 25;
		this.txtRemarks.Tag = "";
		System.Windows.Forms.Label label7 = this.Label9;
		location = new System.Drawing.Point(367, 63);
		label7.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label8 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label9.TabIndex = 14;
		this.Label9.Text = "Remarks";
		System.Windows.Forms.TextBox textBox11 = this.txtTerms;
		location = new System.Drawing.Point(113, 85);
		textBox11.Location = location;
		this.txtTerms.MaxLength = 250;
		this.txtTerms.Multiline = true;
		this.txtTerms.Name = "txtTerms";
		System.Windows.Forms.TextBox textBox12 = this.txtTerms;
		size = new System.Drawing.Size(212, 34);
		textBox12.Size = size;
		this.txtTerms.TabIndex = 22;
		this.txtTerms.Tag = "";
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(5, 88);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label8.TabIndex = 12;
		this.Label8.Text = "Terms";
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(367, 39);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label7.TabIndex = 10;
		this.Label7.Text = "Lead Time";
		System.Windows.Forms.TextBox textBox13 = this.txtBussRegNo;
		location = new System.Drawing.Point(113, 34);
		textBox13.Location = location;
		this.txtBussRegNo.MaxLength = 50;
		this.txtBussRegNo.Name = "txtBussRegNo";
		System.Windows.Forms.TextBox textBox14 = this.txtBussRegNo;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtBussRegNo.TabIndex = 20;
		this.txtBussRegNo.Tag = "";
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(5, 39);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Bussiness Reg #";
		this.cboSupplierRegion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplierRegion;
		location = new System.Drawing.Point(799, 9);
		comboBox.Location = location;
		this.cboSupplierRegion.Name = "cboSupplierRegion";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplierRegion;
		size = new System.Drawing.Size(193, 21);
		comboBox2.Size = size;
		this.cboSupplierRegion.TabIndex = 26;
		this.cboSupplierRegion.Tag = "IsRequired";
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(695, 10);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Supplier Region";
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(366, 10);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Company Name";
		System.Windows.Forms.TextBox textBox15 = this.txtCompanyName;
		location = new System.Drawing.Point(471, 10);
		textBox15.Location = location;
		this.txtCompanyName.MaxLength = 50;
		this.txtCompanyName.Name = "txtCompanyName";
		System.Windows.Forms.TextBox textBox16 = this.txtCompanyName;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtCompanyName.TabIndex = 23;
		this.txtCompanyName.Tag = "";
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(5, 13);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "GST Reg #";
		System.Windows.Forms.TextBox textBox17 = this.txtGSTReg;
		location = new System.Drawing.Point(113, 10);
		textBox17.Location = location;
		this.txtGSTReg.MaxLength = 50;
		this.txtGSTReg.Name = "txtGSTReg";
		System.Windows.Forms.TextBox textBox18 = this.txtGSTReg;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtGSTReg.TabIndex = 19;
		this.txtGSTReg.Tag = "";
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.txtboxWithHolding);
		this.GroupBox3.Controls.Add(this.Label17);
		this.GroupBox3.Controls.Add(this.ddlShop);
		this.GroupBox3.Controls.Add(this.Label16);
		this.GroupBox3.Controls.Add(this.Panel2);
		this.GroupBox3.Controls.Add(this.txtCreditDays);
		this.GroupBox3.Controls.Add(this.cboSuppRegion2);
		this.GroupBox3.Controls.Add(this.lblCreditDays);
		this.GroupBox3.Controls.Add(this.lblSuppRegeion);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.lblName);
		this.GroupBox3.Controls.Add(this.txtThirdPartyIntg);
		this.GroupBox3.Controls.Add(this.txtName);
		this.GroupBox3.Controls.Add(this.lblThrdPartIntg);
		this.GroupBox3.Controls.Add(this.txtCode);
		this.GroupBox3.Controls.Add(this.dtpEndDate);
		this.GroupBox3.Controls.Add(this.txtComments);
		this.GroupBox3.Controls.Add(this.lblExpiry);
		this.GroupBox3.Controls.Add(this.lblCode);
		this.GroupBox3.Controls.Add(this.lblOpeningDate);
		this.GroupBox3.Controls.Add(this.lblCity);
		this.GroupBox3.Controls.Add(this.dtpOpening);
		this.GroupBox3.Controls.Add(this.lblComments);
		this.GroupBox3.Controls.Add(this.txtOpeningBalance);
		this.GroupBox3.Controls.Add(this.lblContactPerson);
		this.GroupBox3.Controls.Add(this.lblOpeningBalance);
		this.GroupBox3.Controls.Add(this.lblAddress);
		this.GroupBox3.Controls.Add(this.pnlGLAccount);
		this.GroupBox3.Controls.Add(this.txtContactPerson);
		this.GroupBox3.Controls.Add(this.txtFax);
		this.GroupBox3.Controls.Add(this.txtAddress);
		this.GroupBox3.Controls.Add(this.lblFax);
		this.GroupBox3.Controls.Add(this.lblPhone1);
		this.GroupBox3.Controls.Add(this.txtNTN);
		this.GroupBox3.Controls.Add(this.ddlCity);
		this.GroupBox3.Controls.Add(this.lblNTN);
		this.GroupBox3.Controls.Add(this.txtPhone1);
		this.GroupBox3.Controls.Add(this.txtMobile);
		this.GroupBox3.Controls.Add(this.lblPhone2);
		this.GroupBox3.Controls.Add(this.lblMobile);
		this.GroupBox3.Controls.Add(this.txtPhone2);
		this.GroupBox3.Controls.Add(this.txtEMail);
		this.GroupBox3.Controls.Add(this.lblEMail);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(5, 7);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1010, 262);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Suppliers";
		System.Windows.Forms.TextBox textBox19 = this.txtboxWithHolding;
		location = new System.Drawing.Point(113, 206);
		textBox19.Location = location;
		this.txtboxWithHolding.Name = "txtboxWithHolding";
		System.Windows.Forms.TextBox textBox20 = this.txtboxWithHolding;
		size = new System.Drawing.Size(212, 20);
		textBox20.Size = size;
		this.txtboxWithHolding.TabIndex = 8;
		this.txtboxWithHolding.Text = "0";
		this.txtboxWithHolding.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label17;
		location = new System.Drawing.Point(9, 211);
		label21.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label22 = this.Label17;
		size = new System.Drawing.Size(101, 13);
		label22.Size = size;
		this.Label17.TabIndex = 37;
		this.Label17.Text = "Withholding Tax (%)";
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlShop;
		location = new System.Drawing.Point(113, 232);
		comboBox3.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlShop;
		size = new System.Drawing.Size(211, 21);
		comboBox4.Size = size;
		this.ddlShop.TabIndex = 36;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label16;
		location = new System.Drawing.Point(10, 236);
		label23.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label24 = this.Label16;
		size = new System.Drawing.Size(32, 13);
		label24.Size = size;
		this.Label16.TabIndex = 35;
		this.Label16.Text = "Shop";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.Label13);
		this.Panel2.Controls.Add(this.txtGLAdvanceTaxAccount);
		this.Panel2.Controls.Add(this.Label15);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(363, 231);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(641, 28);
		panel2.Size = size;
		this.Panel2.TabIndex = 16;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(335, 6);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(0, 13);
		label26.Size = size;
		this.Label13.TabIndex = 29;
		this.txtGLAdvanceTaxAccount.AccountNameLabel = this.Label13;
		this.txtGLAdvanceTaxAccount.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.txtGLAdvanceTaxAccount.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj = this.txtGLAdvanceTaxAccount;
		location = new System.Drawing.Point(109, 4);
		obj.Location = location;
		this.txtGLAdvanceTaxAccount.Name = "txtGLAdvanceTaxAccount";
		this.txtGLAdvanceTaxAccount.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj2 = this.txtGLAdvanceTaxAccount;
		size = new System.Drawing.Size(212, 20);
		obj2.Size = size;
		this.txtGLAdvanceTaxAccount.TabIndex = 16;
		this.txtGLAdvanceTaxAccount.Tag = "IsRequired";
		System.Windows.Forms.Label label27 = this.Label15;
		location = new System.Drawing.Point(5, 6);
		label27.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label28 = this.Label15;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.Label15.TabIndex = 0;
		this.Label15.Text = "Advance Tax Acc.";
		System.Windows.Forms.TextBox textBox21 = this.txtCreditDays;
		location = new System.Drawing.Point(806, 37);
		textBox21.Location = location;
		this.txtCreditDays.MaxLength = 4;
		this.txtCreditDays.Name = "txtCreditDays";
		System.Windows.Forms.TextBox textBox22 = this.txtCreditDays;
		size = new System.Drawing.Size(190, 20);
		textBox22.Size = size;
		this.txtCreditDays.TabIndex = 16;
		this.txtCreditDays.Tag = "";
		this.txtCreditDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.cboSuppRegion2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSuppRegion2;
		location = new System.Drawing.Point(806, 86);
		comboBox5.Location = location;
		this.cboSuppRegion2.Name = "cboSuppRegion2";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSuppRegion2;
		size = new System.Drawing.Size(190, 21);
		comboBox6.Size = size;
		this.cboSuppRegion2.TabIndex = 34;
		System.Windows.Forms.Label label29 = this.lblCreditDays;
		location = new System.Drawing.Point(699, 41);
		label29.Location = location;
		this.lblCreditDays.Name = "lblCreditDays";
		System.Windows.Forms.Label label30 = this.lblCreditDays;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.lblCreditDays.TabIndex = 29;
		this.lblCreditDays.Text = "Credit Days";
		System.Windows.Forms.Label label31 = this.lblSuppRegeion;
		location = new System.Drawing.Point(698, 87);
		label31.Location = location;
		this.lblSuppRegeion.Name = "lblSuppRegeion";
		System.Windows.Forms.Label label32 = this.lblSuppRegeion;
		size = new System.Drawing.Size(97, 23);
		label32.Size = size;
		this.lblSuppRegeion.TabIndex = 33;
		this.lblSuppRegeion.Text = "Supplier Region";
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.chkCombnPO);
		this.GroupBox5.Controls.Add(this.Label14);
		this.GroupBox5.Controls.Add(this.cboMainSupp);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.chkIsSubSupplier);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(693, 110);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(305, 86);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 18;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Visible = false;
		this.chkCombnPO.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCombnPO;
		location = new System.Drawing.Point(278, 37);
		checkBox.Location = location;
		this.chkCombnPO.Name = "chkCombnPO";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCombnPO;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkCombnPO.TabIndex = 2;
		this.chkCombnPO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label33 = this.Label14;
		location = new System.Drawing.Point(6, 37);
		label33.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label34 = this.Label14;
		size = new System.Drawing.Size(156, 18);
		label34.Size = size;
		this.Label14.TabIndex = 1;
		this.Label14.Text = "Combine PO To Main Supplier";
		this.cboMainSupp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cboMainSupp.Enabled = false;
		this.cboMainSupp.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboMainSupp;
		location = new System.Drawing.Point(115, 60);
		comboBox7.Location = location;
		this.cboMainSupp.Name = "cboMainSupp";
		System.Windows.Forms.ComboBox comboBox8 = this.cboMainSupp;
		size = new System.Drawing.Size(178, 21);
		comboBox8.Size = size;
		this.cboMainSupp.TabIndex = 3;
		System.Windows.Forms.Label label35 = this.Label2;
		location = new System.Drawing.Point(6, 63);
		label35.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label36 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Main Supplier";
		this.chkIsSubSupplier.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkIsSubSupplier;
		location = new System.Drawing.Point(7, 14);
		checkBox3.Location = location;
		this.chkIsSubSupplier.Name = "chkIsSubSupplier";
		this.chkIsSubSupplier.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox4 = this.chkIsSubSupplier;
		size = new System.Drawing.Size(286, 17);
		checkBox4.Size = size;
		this.chkIsSubSupplier.TabIndex = 0;
		this.chkIsSubSupplier.Text = "                                                               Is Sub Supplier";
		this.chkIsSubSupplier.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label37 = this.lblName;
		location = new System.Drawing.Point(6, 14);
		label37.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label38 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label38.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		System.Windows.Forms.TextBox textBox23 = this.txtThirdPartyIntg;
		location = new System.Drawing.Point(806, 62);
		textBox23.Location = location;
		this.txtThirdPartyIntg.MaxLength = 50;
		this.txtThirdPartyIntg.Name = "txtThirdPartyIntg";
		System.Windows.Forms.TextBox textBox24 = this.txtThirdPartyIntg;
		size = new System.Drawing.Size(190, 20);
		textBox24.Size = size;
		this.txtThirdPartyIntg.TabIndex = 17;
		this.txtThirdPartyIntg.Tag = "";
		System.Windows.Forms.TextBox textBox25 = this.txtName;
		location = new System.Drawing.Point(113, 11);
		textBox25.Location = location;
		this.txtName.MaxLength = 500;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox26 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox26.Size = size;
		this.txtName.TabIndex = 1;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label39 = this.lblThrdPartIntg;
		location = new System.Drawing.Point(697, 63);
		label39.Location = location;
		this.lblThrdPartIntg.Name = "lblThrdPartIntg";
		System.Windows.Forms.Label label40 = this.lblThrdPartIntg;
		size = new System.Drawing.Size(117, 15);
		label40.Size = size;
		this.lblThrdPartIntg.TabIndex = 32;
		this.lblThrdPartIntg.Text = "Third Part Integration";
		System.Windows.Forms.TextBox textBox27 = this.txtCode;
		location = new System.Drawing.Point(113, 38);
		textBox27.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox28 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox28.Size = size;
		this.txtCode.TabIndex = 2;
		this.txtCode.Tag = "IsRequired";
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEndDate;
		location = new System.Drawing.Point(806, 13);
		dateTimePicker.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		this.dtpEndDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEndDate;
		size = new System.Drawing.Size(190, 20);
		dateTimePicker2.Size = size;
		this.dtpEndDate.TabIndex = 16;
		System.Windows.Forms.TextBox textBox29 = this.txtComments;
		location = new System.Drawing.Point(473, 165);
		textBox29.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox30 = this.txtComments;
		size = new System.Drawing.Size(212, 31);
		textBox30.Size = size;
		this.txtComments.TabIndex = 14;
		this.txtComments.Tag = "";
		System.Windows.Forms.Label label41 = this.lblExpiry;
		location = new System.Drawing.Point(698, 13);
		label41.Location = location;
		this.lblExpiry.Name = "lblExpiry";
		System.Windows.Forms.Label label42 = this.lblExpiry;
		size = new System.Drawing.Size(73, 17);
		label42.Size = size;
		this.lblExpiry.TabIndex = 29;
		this.lblExpiry.Text = "End Date";
		System.Windows.Forms.Label label43 = this.lblCode;
		location = new System.Drawing.Point(6, 38);
		label43.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label44 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Code";
		System.Windows.Forms.Label label45 = this.lblOpeningDate;
		location = new System.Drawing.Point(368, 142);
		label45.Location = location;
		this.lblOpeningDate.Name = "lblOpeningDate";
		System.Windows.Forms.Label label46 = this.lblOpeningDate;
		size = new System.Drawing.Size(75, 17);
		label46.Size = size;
		this.lblOpeningDate.TabIndex = 24;
		this.lblOpeningDate.Text = "Opening Date";
		System.Windows.Forms.Label label47 = this.lblCity;
		location = new System.Drawing.Point(7, 157);
		label47.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label48 = this.lblCity;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.lblCity.TabIndex = 8;
		this.lblCity.Text = "City";
		this.dtpOpening.CustomFormat = "dd/MM/yyyy";
		this.dtpOpening.Enabled = false;
		this.dtpOpening.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpOpening;
		location = new System.Drawing.Point(473, 140);
		dateTimePicker3.Location = location;
		this.dtpOpening.Name = "dtpOpening";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpOpening;
		size = new System.Drawing.Size(212, 20);
		dateTimePicker4.Size = size;
		this.dtpOpening.TabIndex = 13;
		this.dtpOpening.Tag = "IsRequired";
		System.Windows.Forms.Label label49 = this.lblComments;
		location = new System.Drawing.Point(368, 168);
		label49.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label50 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblComments.TabIndex = 26;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox31 = this.txtOpeningBalance;
		location = new System.Drawing.Point(473, 115);
		textBox31.Location = location;
		this.txtOpeningBalance.MaxLength = 9;
		this.txtOpeningBalance.Name = "txtOpeningBalance";
		System.Windows.Forms.TextBox textBox32 = this.txtOpeningBalance;
		size = new System.Drawing.Size(212, 20);
		textBox32.Size = size;
		this.txtOpeningBalance.TabIndex = 12;
		this.txtOpeningBalance.Tag = "IsRequired";
		this.txtOpeningBalance.Text = "0";
		this.txtOpeningBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label51 = this.lblContactPerson;
		location = new System.Drawing.Point(6, 64);
		label51.Location = location;
		this.lblContactPerson.Name = "lblContactPerson";
		System.Windows.Forms.Label label52 = this.lblContactPerson;
		size = new System.Drawing.Size(100, 15);
		label52.Size = size;
		this.lblContactPerson.TabIndex = 4;
		this.lblContactPerson.Text = "Contact Person";
		System.Windows.Forms.Label label53 = this.lblOpeningBalance;
		location = new System.Drawing.Point(368, 118);
		label53.Location = location;
		this.lblOpeningBalance.Name = "lblOpeningBalance";
		System.Windows.Forms.Label label54 = this.lblOpeningBalance;
		size = new System.Drawing.Size(100, 15);
		label54.Size = size;
		this.lblOpeningBalance.TabIndex = 22;
		this.lblOpeningBalance.Text = "Opening Balance";
		System.Windows.Forms.Label label55 = this.lblAddress;
		location = new System.Drawing.Point(7, 90);
		label55.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label56 = this.lblAddress;
		size = new System.Drawing.Size(100, 15);
		label56.Size = size;
		this.lblAddress.TabIndex = 6;
		this.lblAddress.Text = "Address";
		this.pnlGLAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlGLAccount.Controls.Add(this.Label1);
		this.pnlGLAccount.Controls.Add(this.txtGLAccount);
		this.pnlGLAccount.Controls.Add(this.lblGLAccount);
		System.Windows.Forms.Panel panel3 = this.pnlGLAccount;
		location = new System.Drawing.Point(363, 200);
		panel3.Location = location;
		this.pnlGLAccount.Name = "pnlGLAccount";
		System.Windows.Forms.Panel panel4 = this.pnlGLAccount;
		size = new System.Drawing.Size(641, 28);
		panel4.Size = size;
		this.pnlGLAccount.TabIndex = 15;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label1;
		location = new System.Drawing.Point(335, 6);
		label57.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label58 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label58.Size = size;
		this.Label1.TabIndex = 29;
		this.txtGLAccount.AccountNameLabel = this.Label1;
		this.txtGLAccount.Anchor = System.Windows.Forms.AnchorStyles.Top;
		this.txtGLAccount.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj3 = this.txtGLAccount;
		location = new System.Drawing.Point(109, 4);
		obj3.Location = location;
		this.txtGLAccount.Name = "txtGLAccount";
		this.txtGLAccount.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj4 = this.txtGLAccount;
		size = new System.Drawing.Size(212, 20);
		obj4.Size = size;
		this.txtGLAccount.TabIndex = 15;
		this.txtGLAccount.Tag = "IsRequired";
		System.Windows.Forms.Label label59 = this.lblGLAccount;
		location = new System.Drawing.Point(5, 6);
		label59.Location = location;
		this.lblGLAccount.Name = "lblGLAccount";
		System.Windows.Forms.Label label60 = this.lblGLAccount;
		size = new System.Drawing.Size(93, 15);
		label60.Size = size;
		this.lblGLAccount.TabIndex = 0;
		this.lblGLAccount.Text = "GL Account";
		System.Windows.Forms.TextBox textBox33 = this.txtContactPerson;
		location = new System.Drawing.Point(113, 64);
		textBox33.Location = location;
		this.txtContactPerson.MaxLength = 50;
		this.txtContactPerson.Name = "txtContactPerson";
		System.Windows.Forms.TextBox textBox34 = this.txtContactPerson;
		size = new System.Drawing.Size(212, 20);
		textBox34.Size = size;
		this.txtContactPerson.TabIndex = 3;
		this.txtContactPerson.Tag = "";
		System.Windows.Forms.TextBox textBox35 = this.txtFax;
		location = new System.Drawing.Point(473, 64);
		textBox35.Location = location;
		this.txtFax.MaxLength = 20;
		this.txtFax.Name = "txtFax";
		System.Windows.Forms.TextBox textBox36 = this.txtFax;
		size = new System.Drawing.Size(212, 20);
		textBox36.Size = size;
		this.txtFax.TabIndex = 10;
		this.txtFax.Tag = "";
		System.Windows.Forms.TextBox textBox37 = this.txtAddress;
		location = new System.Drawing.Point(113, 90);
		textBox37.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox38 = this.txtAddress;
		size = new System.Drawing.Size(212, 58);
		textBox38.Size = size;
		this.txtAddress.TabIndex = 4;
		this.txtAddress.Tag = "";
		System.Windows.Forms.Label label61 = this.lblFax;
		location = new System.Drawing.Point(368, 67);
		label61.Location = location;
		this.lblFax.Name = "lblFax";
		System.Windows.Forms.Label label62 = this.lblFax;
		size = new System.Drawing.Size(100, 15);
		label62.Size = size;
		this.lblFax.TabIndex = 18;
		this.lblFax.Text = "Fax";
		System.Windows.Forms.Label label63 = this.lblPhone1;
		location = new System.Drawing.Point(7, 184);
		label63.Location = location;
		this.lblPhone1.Name = "lblPhone1";
		System.Windows.Forms.Label label64 = this.lblPhone1;
		size = new System.Drawing.Size(100, 15);
		label64.Size = size;
		this.lblPhone1.TabIndex = 10;
		this.lblPhone1.Text = "Phone 1";
		System.Windows.Forms.TextBox textBox39 = this.txtNTN;
		location = new System.Drawing.Point(473, 90);
		textBox39.Location = location;
		this.txtNTN.MaxLength = 50;
		this.txtNTN.Name = "txtNTN";
		System.Windows.Forms.TextBox textBox40 = this.txtNTN;
		size = new System.Drawing.Size(212, 20);
		textBox40.Size = size;
		this.txtNTN.TabIndex = 11;
		this.txtNTN.Tag = "";
		this.ddlCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.ddlCity;
		location = new System.Drawing.Point(113, 154);
		comboBox9.Location = location;
		this.ddlCity.Name = "ddlCity";
		System.Windows.Forms.ComboBox comboBox10 = this.ddlCity;
		size = new System.Drawing.Size(211, 21);
		comboBox10.Size = size;
		this.ddlCity.TabIndex = 5;
		System.Windows.Forms.Label label65 = this.lblNTN;
		location = new System.Drawing.Point(368, 93);
		label65.Location = location;
		this.lblNTN.Name = "lblNTN";
		System.Windows.Forms.Label label66 = this.lblNTN;
		size = new System.Drawing.Size(100, 15);
		label66.Size = size;
		this.lblNTN.TabIndex = 20;
		this.lblNTN.Text = "NTN";
		System.Windows.Forms.TextBox textBox41 = this.txtPhone1;
		location = new System.Drawing.Point(113, 181);
		textBox41.Location = location;
		this.txtPhone1.MaxLength = 20;
		this.txtPhone1.Name = "txtPhone1";
		System.Windows.Forms.TextBox textBox42 = this.txtPhone1;
		size = new System.Drawing.Size(88, 20);
		textBox42.Size = size;
		this.txtPhone1.TabIndex = 6;
		this.txtPhone1.Tag = "";
		System.Windows.Forms.TextBox textBox43 = this.txtMobile;
		location = new System.Drawing.Point(473, 12);
		textBox43.Location = location;
		this.txtMobile.MaxLength = 20;
		this.txtMobile.Name = "txtMobile";
		System.Windows.Forms.TextBox textBox44 = this.txtMobile;
		size = new System.Drawing.Size(212, 20);
		textBox44.Size = size;
		this.txtMobile.TabIndex = 8;
		this.txtMobile.Tag = "";
		System.Windows.Forms.Label label67 = this.lblPhone2;
		location = new System.Drawing.Point(203, 182);
		label67.Location = location;
		this.lblPhone2.Name = "lblPhone2";
		System.Windows.Forms.Label label68 = this.lblPhone2;
		size = new System.Drawing.Size(34, 15);
		label68.Size = size;
		this.lblPhone2.TabIndex = 12;
		this.lblPhone2.Text = "Ph 2";
		System.Windows.Forms.Label label69 = this.lblMobile;
		location = new System.Drawing.Point(368, 15);
		label69.Location = location;
		this.lblMobile.Name = "lblMobile";
		System.Windows.Forms.Label label70 = this.lblMobile;
		size = new System.Drawing.Size(100, 15);
		label70.Size = size;
		this.lblMobile.TabIndex = 14;
		this.lblMobile.Text = "Mobile";
		System.Windows.Forms.TextBox textBox45 = this.txtPhone2;
		location = new System.Drawing.Point(237, 179);
		textBox45.Location = location;
		this.txtPhone2.MaxLength = 20;
		this.txtPhone2.Name = "txtPhone2";
		System.Windows.Forms.TextBox textBox46 = this.txtPhone2;
		size = new System.Drawing.Size(88, 20);
		textBox46.Size = size;
		this.txtPhone2.TabIndex = 7;
		this.txtPhone2.Tag = "";
		System.Windows.Forms.TextBox textBox47 = this.txtEMail;
		location = new System.Drawing.Point(473, 37);
		textBox47.Location = location;
		this.txtEMail.MaxLength = 50;
		this.txtEMail.Name = "txtEMail";
		System.Windows.Forms.TextBox textBox48 = this.txtEMail;
		size = new System.Drawing.Size(212, 20);
		textBox48.Size = size;
		this.txtEMail.TabIndex = 9;
		this.txtEMail.Tag = "";
		System.Windows.Forms.Label label71 = this.lblEMail;
		location = new System.Drawing.Point(368, 40);
		label71.Location = location;
		this.lblEMail.Name = "lblEMail";
		System.Windows.Forms.Label label72 = this.lblEMail;
		size = new System.Drawing.Size(100, 15);
		label72.Size = size;
		this.lblEMail.TabIndex = 16;
		this.lblEMail.Text = "E-Mail";
		this.TabPage1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1020, 469);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Records";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(1014, 463);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 49);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(1005, 408);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 17;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1004, 30);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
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
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(0, 497);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel7 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel7.Size = size;
		this.Panel1.TabIndex = 0;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(977, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 22;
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
		this.btnCancel.TabIndex = 16;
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
		this.btnPrevious.TabIndex = 0;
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
		this.btnDelete.TabIndex = 15;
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
		this.btnNext.TabIndex = 0;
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
		this.btnUpdate.TabIndex = 14;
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
		this.btnLast.TabIndex = 0;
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
		this.btnSave.TabIndex = 13;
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
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 547);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSupplier);
		this.KeyPreview = true;
		this.Name = "frmDefSupplier";
		this.Text = "Suppliers";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSupplier.ResumeLayout(false);
		this.TabPgSupplier.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpPrsnInCharge.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPersonInCharge).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.pnlGLAccount.ResumeLayout(false);
		this.pnlGLAccount.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable all = new CityDAL().GetAll();
			ddlCity.DisplayMember = "City Name";
			ddlCity.ValueMember = "City ID";
			ddlCity.DataSource = all;
			DataTable all2 = new ShopDAL().GetAll();
			DataRow dataRow = all2.NewRow();
			dataRow["Shop ID"] = 0;
			dataRow["Shop Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow, 0);
			ddlShop.DisplayMember = "Shop Name";
			ddlShop.ValueMember = "Shop ID";
			ddlShop.DataSource = all2;
			DataTable dataTable = new DALReports().GetDataTable("select supplier_ID as [Supplier ID],field_name as [Supplier Name] from tbldefsuppliers  where isnull(is_sub_supp,0)=0  order by  field_name asc");
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2["Supplier ID"] = 0;
			dataRow2["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow2, 0);
			cboMainSupp.DisplayMember = "Supplier Name";
			cboMainSupp.ValueMember = "Supplier ID";
			cboMainSupp.DataSource = dataTable;
			DataTable all3 = new ShopTypeDAL().GetAll();
			DataRow dataRow3 = all3.NewRow();
			dataRow3["Shop Type ID"] = 0;
			dataRow3["Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all3.Rows.InsertAt(dataRow3, 0);
			cboSupplierRegion.DisplayMember = "Type Name";
			cboSupplierRegion.ValueMember = "Shop Type ID";
			cboSupplierRegion.DataSource = all3;
			cboSuppRegion2.DisplayMember = "Type Name";
			cboSuppRegion2.ValueMember = "Shop Type ID";
			cboSuppRegion2.DataSource = all3;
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new SupplierDAL().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddSupplierListToHashTable();
			if (ChkEnbleSubSupp)
			{
				DataTable allPersonInCharge = new SupplierDAL().GetAllPersonInCharge();
				grdPersonInCharge.DataSource = allPersonInCharge;
				grdPersonInCharge.RetrieveStructure();
				ApplyGrdSettingForPrsnInCharge();
			}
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			lblPhone2.Text = "Ph 2";
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[22].FormatString = "";
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				grdAllRecords.RootTable.Columns[39].Visible = false;
			}
			grdAllRecords.RootTable.Columns[39].Visible = false;
			if (pnlGLAccount.Enabled)
			{
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
			}
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[7].Width = 70;
			grdAllRecords.RootTable.Columns[5].Width = 70;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[16].Caption = "End Date";
			grdAllRecords.RootTable.Columns[37].Caption = "Advance Tax Acc.";
			grdAllRecords.RootTable.Columns[17].Visible = false;
			try
			{
				grdAllRecords.RootTable.Columns[17].Visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			grdAllRecords.RootTable.Columns[24].Visible = false;
			grdAllRecords.RootTable.Columns[25].Visible = false;
			grdAllRecords.RootTable.Columns[26].Visible = false;
			grdAllRecords.RootTable.Columns[27].Visible = false;
			grdAllRecords.RootTable.Columns[28].Visible = false;
			grdAllRecords.RootTable.Columns[29].Visible = false;
			grdAllRecords.RootTable.Columns[30].Visible = false;
			grdAllRecords.RootTable.Columns[31].Visible = false;
			grdAllRecords.RootTable.Columns[32].Visible = false;
			grdAllRecords.RootTable.Columns[33].Visible = false;
			if (!ChkEnbleSubSupp)
			{
				grdAllRecords.RootTable.Columns[34].Visible = false;
			}
			grdAllRecords.RootTable.Columns[35].Visible = false;
			grdAllRecords.RootTable.Columns[36].Visible = false;
			grdAllRecords.RootTable.Columns[19].FormatString = "";
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[41].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[41].Caption = "Withholding Tax (%)";
			grdAllRecords.RootTable.Columns[41].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[41].HeaderAlignment = TextAlignment.Far;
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

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
				{
					pnlGLAccount.Enabled = false;
					Panel2.Enabled = true;
				}
				else
				{
					pnlGLAccount.Enabled = true;
					Panel2.Enabled = true;
				}
			}
			else
			{
				pnlGLAccount.Enabled = false;
				Panel2.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			txtContactPerson.Text = string.Empty;
			txtAddress.Text = string.Empty;
			ddlCity.Text = string.Empty;
			ddlShop.SelectedValue = 0;
			txtPhone1.Text = string.Empty;
			txtPhone2.Text = string.Empty;
			txtMobile.Text = string.Empty;
			txtEMail.Text = string.Empty;
			txtFax.Text = string.Empty;
			txtNTN.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtGLAccount.txtACCode.Text = string.Empty;
			txtGLAccount.GLAccountID = 0;
			txtGLAdvanceTaxAccount.txtACCode.Text = string.Empty;
			txtGLAdvanceTaxAccount.GLAccountID = 0;
			Label13.Text = string.Empty;
			Label1.Text = string.Empty;
			txtOpeningBalance.Text = Conversions.ToString(0);
			dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
			ActiveControl = txtName;
			dtpEndDate.Checked = false;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			txtGLAccount.Text = "";
			txtGLAdvanceTaxAccount.Text = "";
			Label13.Text = "";
			Label1.Text = "";
			txtThirdPartyIntg.Text = string.Empty;
			TabSupplier.SelectedIndex = 0;
			if (ChkEnbleSubSupp)
			{
				cboSuppRegion2.Visible = false;
				lblSuppRegeion.Visible = false;
				txtGSTReg.Text = string.Empty;
				txtCompanyName.Text = string.Empty;
				cboSupplierRegion.SelectedValue = 0;
				txtBussRegNo.Text = string.Empty;
				txtLeadTime.Text = string.Empty;
				txtCreditLimit.Text = string.Empty;
				txtMOA.Text = string.Empty;
				txtTerms.Text = string.Empty;
				txtRemarks.Text = string.Empty;
				txtReturnPolicy.Text = string.Empty;
				chkIsSubSupplier.Checked = false;
				chkCombnPO.Text = string.Empty;
				cboMainSupp.SelectedValue = 0;
				grdPersonInCharge.DataSource = null;
				grdPersonInCharge.DataSource = new SupplierDAL().GetAllPersonInCharge();
				grdPersonInCharge.SetValue(6, 0);
				ApplyGrdSettingForPrsnInCharge();
			}
			else
			{
				cboSuppRegion2.SelectedValue = 0;
				cboSuppRegion2.Visible = true;
				lblSuppRegeion.Visible = true;
			}
			ddlShop.SelectedValue = 0;
			txtCreditDays.Text = string.Empty;
			txtboxWithHolding.Text = Conversions.ToString(0);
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				txtOpeningBalance.Enabled = true;
				dtpOpening.Enabled = true;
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
				chkIsSubSupplier.Enabled = true;
				chkCombnPO.Enabled = true;
				cboMainSupp.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				txtOpeningBalance.Enabled = false;
				dtpOpening.Enabled = false;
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
				chkIsSubSupplier.Enabled = false;
				cboMainSupp.Enabled = false;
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
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result;
		try
		{
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				goto IL_037b;
			}
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0 && !IsValidForIntegration())
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSupplierMappingReq"));
				btnExit.Focus();
				result = false;
			}
			else if (ChkEnbleSubSupp && chkIsSubSupplier.Checked && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboMainSupp.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidMainSupp"));
				cboMainSupp.Focus();
				result = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				txtName.Focus();
				result = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
				txtCode.Focus();
				result = false;
			}
			else if (((pnlGLAccount.Enabled && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.Tag, "IsRequired", TextCompare: false) == 0) ? true : false) && !Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLAccount.txtACCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLAccountValidation"));
				txtGLAccount.txtACCode.Focus();
				result = false;
			}
			else
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), string.Empty, TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), "0", TextCompare: false) != 0))
				{
					try
					{
						double.Parse(txtOpeningBalance.Text.Trim());
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
						txtOpeningBalance.Focus();
						result = false;
						ProjectData.ClearProjectError();
						goto end_IL_0002;
					}
				}
				if (ChkEnbleSubSupp && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSupplierRegion.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Select Supplier Region!");
					cboSupplierRegion.Focus();
					result = false;
				}
				else
				{
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), string.Empty, TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), "0", TextCompare: false) != 0)) || !(Conversions.ToDouble(txtboxWithHolding.Text.Trim()) > 100.0))
					{
						goto IL_037b;
					}
					ModUtlGlobalFunctions.ShowValidationMessage("Withholding Tax should be less than 100%");
					txtboxWithHolding.Focus();
					result = false;
				}
			}
			goto end_IL_0002;
			IL_037b:
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				result = new SupplierDAL().IsValidateForDelete(mobjModel);
			}
			else
			{
				new SupplierDAL().IsValidateForSave(mobjModel);
				result = true;
			}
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

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new Supplier();
				Supplier supplier = mobjModel;
				supplier.SupplierID = intPkId;
				supplier.SupplierName = txtName.Text.Trim();
				supplier.SupplierCode = txtCode.Text.Trim();
				supplier.ContactPerson = txtContactPerson.Text;
				supplier.Address = txtAddress.Text;
				supplier.SupplierCity = new City();
				supplier.SupplierCity.CityName = ddlCity.Text;
				supplier.ShopID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue)));
				supplier.Phone1 = txtPhone1.Text;
				supplier.Phone2 = txtPhone2.Text;
				supplier.Mobile = txtMobile.Text;
				supplier.EMail = txtEMail.Text;
				supplier.Fax = txtFax.Text;
				supplier.SupplierNTN = txtNTN.Text;
				supplier.OpeningBalance = Conversions.ToDouble(txtOpeningBalance.Text.Trim());
				Supplier supplier2 = supplier;
				DateTime openingDate = new DateTime(dtpOpening.Value.Year, dtpOpening.Value.Month, dtpOpening.Value.Day, 23, 59, 0);
				supplier2.OpeningDate = openingDate;
				supplier.Comments = txtComments.Text.Trim();
				supplier.SupplierGLAccount = new GLAccount();
				supplier.SupplierGLAccount.ID = txtGLAccount.GLAccountID;
				supplier.SupplierGLAccount.Code = txtGLAccount.txtACCode.Text.Trim();
				if (dtpEndDate.Checked)
				{
					supplier.EndDate = dtpEndDate.Value;
				}
				supplier.ThirdPartyIntg = txtThirdPartyIntg.Text;
				supplier.GST_Reg_No = txtGSTReg.Text;
				supplier.Company_Name = txtCompanyName.Text;
				if (ChkEnbleSubSupp)
				{
					supplier.Supp_Region = Conversions.ToInteger(cboSupplierRegion.SelectedValue);
				}
				else
				{
					supplier.Supp_Region = Conversions.ToInteger(cboSuppRegion2.SelectedValue);
				}
				supplier.Buss_Reg_No = txtBussRegNo.Text;
				supplier.Lead_Time = txtLeadTime.Text;
				supplier.Credit_limit = Conversions.ToDecimal(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) == 0, 0, txtCreditLimit.Text));
				supplier.MOA = Conversions.ToDecimal(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMOA.Text, string.Empty, TextCompare: false) == 0, 0, txtMOA.Text));
				supplier.Terms = txtTerms.Text;
				supplier.Remarks = txtRemarks.Text;
				supplier.Return_Policy = txtReturnPolicy.Text;
				supplier.Is_Sub_Supp = chkIsSubSupplier.Checked;
				supplier.Cmb_Po_To_Main = chkCombnPO.Checked;
				supplier.main_supp = Conversions.ToInteger(cboMainSupp.SelectedValue);
				supplier.ShopID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ddlShop.SelectedValue)));
				supplier.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
				supplier.EnteredDate = CBOCollectionDAL.GetServerDateTime();
				supplier.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
				supplier.EditedDate = CBOCollectionDAL.GetServerDateTime();
				supplier.Credit_Days = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditDays.Text, string.Empty, TextCompare: false) == 0, 0, txtCreditDays.Text));
				supplier.AdvanceTaxGLAccount = new GLAccount();
				supplier.AdvanceTaxGLAccount.ID = txtGLAdvanceTaxAccount.GLAccountID;
				supplier.AdvanceTaxGLAccount.Code = txtGLAdvanceTaxAccount.txtACCode.Text.Trim();
				supplier.ActivityLog.ShopID = -1;
				supplier.ActivityLog.ScreenTitle = TabPgSupplier.Text;
				supplier.ActivityLog.LogGroup = "Configuration -> Misc";
				supplier.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				supplier.HoldingTaxPerc = Conversions.ToDouble(txtboxWithHolding.Text.Trim());
				supplier = null;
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

	public bool Save(string Condition = "")
	{
		checked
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
					if (dialogResult == DialogResult.Yes)
					{
						DataTable dataTable = default(DataTable);
						if (ChkEnbleSubSupp)
						{
							dataTable = (DataTable)grdPersonInCharge.DataSource;
							dataTable.AcceptChanges();
						}
						if (new SupplierDAL().Add(mobjModel, (DataTable)Interaction.IIf(ChkEnbleSubSupp, dataTable, null)))
						{
							if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
							{
								ModUtlGlobalFunctions.AddGLAccountListToHashTable();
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.SupplierID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
							ReSetControls();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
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
					if (dialogResult == DialogResult.Yes)
					{
						DataTable dataTable = default(DataTable);
						if (ChkEnbleSubSupp)
						{
							dataTable = (DataTable)grdPersonInCharge.DataSource;
							dataTable.AcceptChanges();
						}
						if (new SupplierDAL().Update(mobjModel, (DataTable)Interaction.IIf(ChkEnbleSubSupp, dataTable, null)))
						{
							if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
							{
								ModUtlGlobalFunctions.AddGLAccountListToHashTable();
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.SupplierID, TextCompare: false))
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
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtName.Focus();
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
					{
						txtName.Focus();
						throw ex2;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtCode.Focus();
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new SupplierDAL().Deleted(mobjModel))
					{
						if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
						{
							ModUtlGlobalFunctions.AddGLAccountListToHashTable();
						}
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				txtName.Focus();
				throw ex2;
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

	private void frmDefSupplier_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCalendarSeason_Load(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				ddlShop.Visible = false;
				Label16.Visible = false;
			}
			try
			{
				ChkEnbleSubSupp = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_Sub_Supplier"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (ChkEnbleSubSupp)
			{
				GroupBox4.Visible = true;
				GroupBox5.Visible = true;
				chkIsSubSupplier_CheckedChanged(null, null);
				grpPrsnInCharge.Visible = true;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			GetAllRecords();
			FillCombos();
			ReSetControls();
			bool visible = false;
			try
			{
				visible = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ThirdPartyIntegration"));
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			txtThirdPartyIntg.Visible = visible;
			lblThrdPartIntg.Visible = visible;
			grdPersonInCharge.FilterMode = FilterMode.None;
			grdPersonInCharge.TotalRow = InheritableBoolean.False;
			grdPersonInCharge.RecordNavigator = false;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCalendarSeason_Activated(object sender, EventArgs e)
	{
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
				grdAllRecords.RemoveFilters();
				if (grdAllRecords.Row < 0)
				{
					if (grdAllRecords.RecordCount > 0)
					{
						grdAllRecords.Row = 0;
					}
				}
				else
				{
					grdAllRecords.Row = grdAllRecords.Row;
				}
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
					grdAllRecords_SelectionChanged(null, null);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
					grdAllRecords_SelectionChanged(null, null);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
					grdAllRecords_SelectionChanged(null, null);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
					grdAllRecords_SelectionChanged(null, null);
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
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(0))), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtContactPerson.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(12).ToString()), " ", grdAllRecords.GetValue(12).ToString()));
					txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), " ", grdAllRecords.GetValue(8).ToString()));
					ddlCity.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(15).ToString(), string.Empty, TextCompare: false) == 0, string.Empty, grdAllRecords.GetValue(15).ToString()));
					txtPhone1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
					txtPhone2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
					txtMobile.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
					txtEMail.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					txtFax.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), " ", grdAllRecords.GetValue(7).ToString()));
					txtNTN.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), " ", grdAllRecords.GetValue(13).ToString()));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), " ", grdAllRecords.GetValue(11).ToString()));
					ddlShop.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(39))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(39))));
					txtGSTReg.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(24).ToString()), " ", grdAllRecords.GetValue(24).ToString()));
					txtCompanyName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(25).ToString()), " ", grdAllRecords.GetValue(25).ToString()));
					if (ChkEnbleSubSupp)
					{
						cboSupplierRegion.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(26))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(26))));
					}
					else
					{
						cboSuppRegion2.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(26))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(26))));
					}
					txtBussRegNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(27).ToString()), " ", grdAllRecords.GetValue(27).ToString()));
					txtLeadTime.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(28).ToString()), " ", grdAllRecords.GetValue(28).ToString()));
					txtCreditLimit.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(29))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(29))))), global::Utility.Utility.gintAmountRound));
					txtMOA.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(30))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(30))))), global::Utility.Utility.gintAmountRound));
					txtTerms.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(31).ToString()), " ", grdAllRecords.GetValue(31).ToString()));
					txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(32).ToString()), " ", grdAllRecords.GetValue(32).ToString()));
					txtReturnPolicy.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(33).ToString()), " ", grdAllRecords.GetValue(33).ToString()));
					chkIsSubSupplier.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(34))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(34))));
					chkCombnPO.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(35))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(35))));
					cboMainSupp.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(36))), false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(36))));
					txtCreditDays.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(19))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(19))))));
					if (!Information.IsDate(grdAllRecords.GetValue(16).ToString()))
					{
						dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
						dtpEndDate.Checked = false;
					}
					else
					{
						dtpEndDate.Value = Conversions.ToDate(grdAllRecords.GetValue(16).ToString());
						dtpEndDate.Checked = true;
					}
					if (pnlGLAccount.Enabled)
					{
						txtGLAccount.txtACCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), " ", grdAllRecords.GetValue(18).ToString()));
						txtGLAccount.GLAccountID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))), 0, grdAllRecords.GetValue(14).ToString()));
						txtGLAccount.txtACName_Validating(null, null);
					}
					txtGLAdvanceTaxAccount.txtACCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(37).ToString()), " ", grdAllRecords.GetValue(37).ToString()));
					txtGLAdvanceTaxAccount.GLAccountID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(38))), 0, grdAllRecords.GetValue(38).ToString()));
					txtGLAdvanceTaxAccount.txtACName_Validating(null, null);
					if (ChkEnbleSubSupp)
					{
						DataTable allPersonInCharge = new SupplierDAL().GetAllPersonInCharge(intPkId);
						grdPersonInCharge.DataSource = null;
						grdPersonInCharge.DataSource = allPersonInCharge;
						ApplyGrdSettingForPrsnInCharge();
					}
					txtThirdPartyIntg.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(17).ToString()), " ", grdAllRecords.GetValue(17).ToString()));
					if (!pnlGLAccount.Enabled & Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
					{
						txtGLAccount.GLAccountID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))), 0, grdAllRecords.GetValue(14).ToString()));
						if (txtGLAccount.GLAccountID == 0)
						{
							txtGLAccount.txtACCode.Text = string.Empty;
						}
						else
						{
							txtGLAccount.txtACCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), " ", grdAllRecords.GetValue(18).ToString()));
						}
						txtGLAccount.txtACName_Validating(null, null);
					}
					txtboxWithHolding.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(41))), 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(41))))), global::Utility.Utility.gintAmountRound));
					string strSql = "select  Closing_balance,Closing_Date from tblsupplierClosingBalance where supplier_id = " + Conversions.ToString(intPkId) + "  and closing_id = (select  min(closing_id) from tblsupplierClosingBalance where supplier_id = " + Conversions.ToString(intPkId) + ")";
					DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (dataRow != null)
					{
						txtOpeningBalance.Text = Strings.Format(Convert.ToDouble(Conversion.Val(dataRow[0].ToString())), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					}
					if (dataRow != null)
					{
						dtpOpening.Value = Convert.ToDateTime(dataRow[1].ToString());
					}
					else
					{
						dtpOpening.Value = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(9).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.Focus();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Supplier");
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

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
		if (txtCode.Text.Trim().Length == 0)
		{
			txtCode.Text = txtName.Text.Trim();
		}
	}

	private void frmDefSupplier_Resize(object sender, EventArgs e)
	{
	}

	private void txtOpeningBalance_GotFocus(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), "0", TextCompare: false) == 0)
		{
			txtOpeningBalance.Text = string.Empty;
		}
	}

	private void txtOpeningBalance_TextChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOpeningBalance.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			txtOpeningBalance.Text = Conversions.ToString(0);
		}
		else
		{
			txtOpeningBalance.Text = Strings.Format(Convert.ToDouble(txtOpeningBalance.Text), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
	}

	private bool IsValidForIntegration()
	{
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && ((global::Utility.Utility.GetSystemConfigurationValue("SupplierSubSubAccHead") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SupplierSubSubAccHead"), "", TextCompare: false) == 0)))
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			grdAllRecords_SelectionChanged(null, null);
			TabSupplier.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkIsSubSupplier_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsSubSupplier.Checked)
			{
				chkCombnPO.Enabled = true;
				cboMainSupp.Enabled = true;
				txtCompanyName.Enabled = false;
				txtBussRegNo.Enabled = false;
				txtGSTReg.Enabled = false;
				txtAddress.Enabled = false;
				txtPhone1.Enabled = false;
				txtPhone2.Enabled = false;
				txtFax.Enabled = false;
				txtTerms.Enabled = false;
				txtLeadTime.Enabled = false;
			}
			else
			{
				chkCombnPO.Checked = false;
				chkCombnPO.Enabled = false;
				cboMainSupp.SelectedValue = 0;
				cboMainSupp.Enabled = false;
				txtCompanyName.Enabled = true;
				txtBussRegNo.Enabled = true;
				txtGSTReg.Enabled = true;
				txtAddress.Enabled = true;
				txtPhone1.Enabled = true;
				txtPhone2.Enabled = true;
				txtFax.Enabled = true;
				txtTerms.Enabled = true;
				txtLeadTime.Enabled = true;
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

	private void cboMainSupp_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(company_name,''),isnull(Buss_Reg_No,''),isnull(GST_Reg_No,''),isnull([Address],''),isnull(Phone1,''),isnull(Phone2,''),isnull(fax,''),isnull(Terms,''),isnull(Lead_Time,'') from tbldefsuppliers where supplier_id=", cboMainSupp.SelectedValue), "")));
			if (dataRow != null)
			{
				txtCompanyName.Text = Conversions.ToString(dataRow[0]);
				txtBussRegNo.Text = Conversions.ToString(dataRow[1]);
				txtGSTReg.Text = Conversions.ToString(dataRow[2]);
				txtAddress.Text = Conversions.ToString(dataRow[3]);
				txtPhone1.Text = Conversions.ToString(dataRow[4]);
				txtPhone2.Text = Conversions.ToString(dataRow[5]);
				txtFax.Text = Conversions.ToString(dataRow[6]);
				txtTerms.Text = Conversions.ToString(dataRow[7]);
				txtLeadTime.Text = Conversions.ToString(dataRow[8]);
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

	private void btnPersonInCharge_Click(object sender, EventArgs e)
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

	private void btnCancelGrp_Click(object sender, EventArgs e)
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

	public void ApplyGrdSettingForPrsnInCharge()
	{
		try
		{
			grdPersonInCharge.RootTable.Columns[0].Visible = false;
			grdPersonInCharge.RootTable.Columns[6].EditType = EditType.DropDownList;
			grdPersonInCharge.RootTable.Columns[6].HasValueList = true;
			DataTable all = new ShopTypeDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Shop Type ID"] = 0;
			dataRow["Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "");
			grdPersonInCharge.RootTable.Columns[6].ValueList.PopulateValueList(filterDataFromDataTable, "Shop Type ID", "Type Name");
			grdPersonInCharge.RootTable.Columns[6].Width = 100;
			grdPersonInCharge.RootTable.Columns[1].Width = 200;
			grdPersonInCharge.RootTable.Columns[2].Width = 150;
			grdPersonInCharge.RootTable.Columns[3].Width = 150;
			grdPersonInCharge.RootTable.Columns[4].Width = 100;
			grdPersonInCharge.RootTable.Columns[5].Width = 100;
			grdPersonInCharge.RootTable.Columns[6].Width = 100;
			grdPersonInCharge.RootTable.Columns[7].Width = 420;
			grdPersonInCharge.RootTable.Columns[2].MaxLength = 50;
			grdPersonInCharge.RootTable.Columns[3].MaxLength = 50;
			grdPersonInCharge.RootTable.Columns[4].MaxLength = 15;
			grdPersonInCharge.RootTable.Columns[5].MaxLength = 50;
			grdPersonInCharge.RootTable.Columns[7].MaxLength = 250;
			grdPersonInCharge.RootTable.Columns[1].EditType = EditType.NoEdit;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMOA_Leave(object sender, EventArgs e)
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

	private void txtCreditLimit_Leave(object sender, EventArgs e)
	{
		try
		{
			txtCreditLimit.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) == 0, 0, txtCreditLimit.Text))), global::Utility.Utility.gintAmountRound));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMOA_LostFocus(object sender, EventArgs e)
	{
		decimal num = new decimal(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMOA.Text, string.Empty, TextCompare: false) == 0, 0, txtMOA.Text))), global::Utility.Utility.gintAmountRound));
		txtMOA.Text = Conversions.ToString(num);
	}

	private void txtCreditDays_Leave(object sender, EventArgs e)
	{
		try
		{
			txtCreditDays.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditDays.Text, string.Empty, TextCompare: false) == 0, 0, txtCreditDays.Text))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCreditDays_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if ((!char.IsNumber(e.KeyChar) && e.KeyChar != '\b') ? true : false)
			{
				e.Handled = true;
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

	private void txtboxWithHolding_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) ? true : false)
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0 && !txtboxWithHolding.Text.Contains(".")) ? true : false)
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
			}
		}
	}

	private void txtboxWithHolding_GotFocus(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtboxWithHolding.Text.Trim(), "0", TextCompare: false) == 0)
		{
			txtboxWithHolding.Text = string.Empty;
		}
	}

	private void txtboxWithHolding_Leave(object sender, EventArgs e)
	{
		string text = txtboxWithHolding.Text.Trim();
		if (string.IsNullOrEmpty(text) || !Versioned.IsNumeric(text))
		{
			txtboxWithHolding.Text = "0";
		}
	}
}
