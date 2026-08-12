using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using Candela.OLoad;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Web.Services3.Security.Tokens;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefShop : Form, IGeneral
{
	private enum EnumTabPages
	{
		pgShop,
		pgShopEmployee,
		pgShopAccounts,
		pgShopSharing,
		pgShopCreditCards,
		pgShopLineItems,
		pgAllShops,
		pgShopArea,
		pgMisc,
		pgShopSharingAttrDisc
	}

	private enum EnumGridShop
	{
		ShopID,
		ShopName,
		ShopCode,
		ShopAddress,
		ShopCity,
		ShopPriority,
		ShopGroup,
		ShopType,
		ShopOpeningDate,
		ShopClosingDate,
		ShopEmail,
		ShopPhone1,
		ShopPhone2,
		SortOrder,
		Comments,
		IsReplecatedShop,
		STN,
		STNPrint,
		NTN,
		NTNPrint,
		STRate,
		STApplicable,
		ITRate,
		ShopMemebershipCode,
		ShopOwnershipID,
		ShopOwnership,
		STRNewItem,
		ImplementAudit,
		EnableMemberSecurity,
		AllowWholeSale,
		AllowShopAutoClosing,
		GLSales,
		GLExpense,
		GLPhyAuditExp,
		GLCashInHand,
		GLCOGS,
		GLCrCardReceived,
		GLShop,
		Auto_Replication,
		IsGLIntegrated,
		ShopBasedVAT,
		VATPercentage,
		PriceIncludesVATSettings,
		IsSubtractCustomerDiscountOn,
		IsSubtractUnitDiscountOn,
		IsSubtractMarketingDiscountOn,
		IsSubjectAdjustmentDiscountOn,
		IsDiscountFromTAGPriceOn,
		CustomerDisplay,
		GLCompany,
		IsWebShop,
		Addtional_Sale_Tax,
		ShopCurrency,
		EmpAttendance,
		AdditionalSaleTaxFormula,
		VATType,
		ShopBasedNegativeInventory,
		holdInvoiceRestriction,
		IsDisableDataSync,
		IndustryCode,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		IsShowTagPrice,
		ShopBasedNegativeInventorySTR,
		Setting_Type,
		RFIDEnable,
		TaxInfo,
		GLBank
	}

	private enum EnumGridShopEmployees
	{
		ShopEmployeeID,
		ShopID,
		ShopEmployeeName,
		ShopEmployeeCode,
		ShopEmployeeType,
		ShopEmployeeSalary,
		ShopEmployeePhone,
		ShopEmployeeEmail,
		ShopEmployeeRegistrationNumber,
		ShopEmployeeStartDate,
		ShopEmployeeEndDate,
		ShopEmployeeIsSalePerson,
		SortOrder,
		ISReadOnly,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate,
		SPCommission
	}

	private enum EnumGridShopAccounts
	{
		ShopBABID,
		ShopID,
		AccountID,
		IsSelected,
		AcountName,
		Comments,
		InActive,
		IsReadOnly,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private enum EnumGridShopCreditCards
	{
		ShopCreditCardID,
		ShopID,
		CreditCardID,
		IsSelected,
		CreditCardName,
		Commission,
		Comments,
		IsReadOnly,
		DiscountPerc,
		DiscountMaxLimit,
		GL_CreditCard_ID,
		GL_CreditCard_Code,
		GL_CreditCard_Name,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private enum EnumGridShopDiscountSharing
	{
		DiscountSharingID,
		DiscountID,
		DiscountType,
		ShopShare,
		HOShare,
		Comments,
		StartDate,
		EndDate,
		StartDateForUpdate,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private enum EnumGridShopDiscountSharingAttrBased
	{
		DiscountSharingID,
		DiscountID,
		DiscountType,
		ShopShare,
		HOShare,
		Comments,
		StartDate,
		EndDate,
		StartDateForUpdate,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private enum EnumGridShopLineItems
	{
		LineItemID,
		LineItemCode,
		IsSelected,
		AcountName
	}

	private enum EnumGridShopArea
	{
		ShopAreaID,
		ShopID,
		LineItemID,
		LineItemName,
		Area,
		MaxQuantity,
		MaxValue,
		ForCompleteShop,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private enum EnumGridNegativeInventory
	{
		LineItemID,
		LineItemCode,
		LineItemName,
		NegativeInventoryStatus,
		ConfigID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabShop")]
	private TabControl _TabShop;

	[AccessedThroughProperty("TabPgShopEmployees")]
	private TabPage _TabPgShopEmployees;

	[AccessedThroughProperty("TabPgShop")]
	private TabPage _TabPgShop;

	[AccessedThroughProperty("grpInvoiceOptions")]
	private GroupBox _grpInvoiceOptions;

	[AccessedThroughProperty("chkSaleTaxApplicable")]
	private CheckBox _chkSaleTaxApplicable;

	[AccessedThroughProperty("chkPrintNTNNo")]
	private CheckBox _chkPrintNTNNo;

	[AccessedThroughProperty("chkPrintSTNNo")]
	private CheckBox _chkPrintSTNNo;

	[AccessedThroughProperty("lblIncomeTaxRate")]
	private Label _lblIncomeTaxRate;

	[AccessedThroughProperty("txtITPercentage")]
	private TextBox _txtITPercentage;

	[AccessedThroughProperty("lblSaleTaxRate")]
	private Label _lblSaleTaxRate;

	[AccessedThroughProperty("lblNTNNo")]
	private Label _lblNTNNo;

	[AccessedThroughProperty("txtSTPercentage")]
	private TextBox _txtSTPercentage;

	[AccessedThroughProperty("txtNTNNo")]
	private TextBox _txtNTNNo;

	[AccessedThroughProperty("txtSTNNo")]
	private TextBox _txtSTNNo;

	[AccessedThroughProperty("lblSaleTaxNo")]
	private Label _lblSaleTaxNo;

	[AccessedThroughProperty("grpShopDefinition")]
	private GroupBox _grpShopDefinition;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtShopComments")]
	private TextBox _txtShopComments;

	[AccessedThroughProperty("txtShopPhone2")]
	private TextBox _txtShopPhone2;

	[AccessedThroughProperty("txtShopPhone1")]
	private TextBox _txtShopPhone1;

	[AccessedThroughProperty("txtShopEmail")]
	private TextBox _txtShopEmail;

	[AccessedThroughProperty("dtpShopClosingDate")]
	private DateTimePicker _dtpShopClosingDate;

	[AccessedThroughProperty("dtpShopOpeningDate")]
	private DateTimePicker _dtpShopOpeningDate;

	[AccessedThroughProperty("ddlShopType")]
	private ComboBox _ddlShopType;

	[AccessedThroughProperty("ddlShopGroup")]
	private ComboBox _ddlShopGroup;

	[AccessedThroughProperty("ddlShopPriority")]
	private ComboBox _ddlShopPriority;

	[AccessedThroughProperty("ddlShopCity")]
	private ComboBox _ddlShopCity;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("txtShopSortOrder")]
	private TextBox _txtShopSortOrder;

	[AccessedThroughProperty("txtShopCode")]
	private TextBox _txtShopCode;

	[AccessedThroughProperty("txtShopName")]
	private TextBox _txtShopName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("TabPgShopAccounts")]
	private TabPage _TabPgShopAccounts;

	[AccessedThroughProperty("TabPgShopCreditCard")]
	private TabPage _TabPgShopCreditCard;

	[AccessedThroughProperty("TabPgAllShopList")]
	private TabPage _TabPgAllShopList;

	[AccessedThroughProperty("grdShopEmployees")]
	private GridEX _grdShopEmployees;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("lblEmployeeSalary")]
	private Label _lblEmployeeSalary;

	[AccessedThroughProperty("lblEmployeeCode")]
	private Label _lblEmployeeCode;

	[AccessedThroughProperty("lblEmployeeName")]
	private Label _lblEmployeeName;

	[AccessedThroughProperty("txtShopEmployeeCode")]
	private TextBox _txtShopEmployeeCode;

	[AccessedThroughProperty("txtShopEmployeeName")]
	private TextBox _txtShopEmployeeName;

	[AccessedThroughProperty("lblEmployeeType")]
	private Label _lblEmployeeType;

	[AccessedThroughProperty("lblShopInfo1")]
	private Label _lblShopInfo1;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("lblShopInfo2")]
	private Label _lblShopInfo2;

	[AccessedThroughProperty("TabPgFranchiseDiscount")]
	private TabPage _TabPgFranchiseDiscount;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("TextBox25")]
	private TextBox _TextBox25;

	[AccessedThroughProperty("TextBox26")]
	private TextBox _TextBox26;

	[AccessedThroughProperty("TextBox27")]
	private TextBox _TextBox27;

	[AccessedThroughProperty("TextBox28")]
	private TextBox _TextBox28;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("txtEmployeeSalary")]
	private TextBox _txtEmployeeSalary;

	[AccessedThroughProperty("ddlEmployeeType")]
	private ComboBox _ddlEmployeeType;

	[AccessedThroughProperty("dtpEmployeeEndDate")]
	private DateTimePicker _dtpEmployeeEndDate;

	[AccessedThroughProperty("dtpEmployeeStartDate")]
	private DateTimePicker _dtpEmployeeStartDate;

	[AccessedThroughProperty("chkSetAsSalesPerson")]
	private CheckBox _chkSetAsSalesPerson;

	[AccessedThroughProperty("lblEmployeeEndDate")]
	private Label _lblEmployeeEndDate;

	[AccessedThroughProperty("lblEmployeeStartDate")]
	private Label _lblEmployeeStartDate;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("grdFranchiseDiscounts")]
	private GridEX _grdFranchiseDiscounts;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("lblShopInfo3")]
	private Label _lblShopInfo3;

	[AccessedThroughProperty("grdShopAccounts")]
	private GridEX _grdShopAccounts;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdShopCreditCards")]
	private GridEX _grdShopCreditCards;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("lblShopInfo4")]
	private Label _lblShopInfo4;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("GrdAllRecords")]
	private GridEX _GrdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblShopInfo5")]
	private Label _lblShopInfo5;

	[AccessedThroughProperty("lblVatperc")]
	private Label _lblVatperc;

	[AccessedThroughProperty("lblPhone2")]
	private Label _lblPhone2;

	[AccessedThroughProperty("lblEmail")]
	private Label _lblEmail;

	[AccessedThroughProperty("lblGroup")]
	private Label _lblGroup;

	[AccessedThroughProperty("lblPriority")]
	private Label _lblPriority;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("lblOpeningDate")]
	private Label _lblOpeningDate;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("grpMemberShopPrefix")]
	private GroupBox _grpMemberShopPrefix;

	[AccessedThroughProperty("lblMemberShopPrefix")]
	private Label _lblMemberShopPrefix;

	[AccessedThroughProperty("txtShopMembershipCode")]
	private TextBox _txtShopMembershipCode;

	[AccessedThroughProperty("grpOwnership")]
	private GroupBox _grpOwnership;

	[AccessedThroughProperty("optFranchised")]
	private RadioButton _optFranchised;

	[AccessedThroughProperty("optCompanyOwned")]
	private RadioButton _optCompanyOwned;

	[AccessedThroughProperty("grpMisc")]
	private GroupBox _grpMisc;

	[AccessedThroughProperty("chkAllowShopAutoClosing")]
	private CheckBox _chkAllowShopAutoClosing;

	[AccessedThroughProperty("chkEnableMemberCardSecurity")]
	private CheckBox _chkEnableMemberCardSecurity;

	[AccessedThroughProperty("chkAllowWholeSales")]
	private CheckBox _chkAllowWholeSales;

	[AccessedThroughProperty("chkNewItemInSTR")]
	private CheckBox _chkNewItemInSTR;

	[AccessedThroughProperty("chkPhyAuditImplementation")]
	private CheckBox _chkPhyAuditImplementation;

	[AccessedThroughProperty("grpGLAccounts")]
	private GroupBox _grpGLAccounts;

	[AccessedThroughProperty("txtGLCrCardReceived")]
	private uiCtrlGLAccount _txtGLCrCardReceived;

	[AccessedThroughProperty("txtGLCOGS")]
	private uiCtrlGLAccount _txtGLCOGS;

	[AccessedThroughProperty("txtGLCashInHand")]
	private uiCtrlGLAccount _txtGLCashInHand;

	[AccessedThroughProperty("txtGLExpense")]
	private uiCtrlGLAccount _txtGLExpense;

	[AccessedThroughProperty("txtGLSale")]
	private uiCtrlGLAccount _txtGLSale;

	[AccessedThroughProperty("lblGLShopAc")]
	private Label _lblGLShopAc;

	[AccessedThroughProperty("lblCRCardRecvAc")]
	private Label _lblCRCardRecvAc;

	[AccessedThroughProperty("lblGLCOGSAc")]
	private Label _lblGLCOGSAc;

	[AccessedThroughProperty("lblCashInHandAc")]
	private Label _lblCashInHandAc;

	[AccessedThroughProperty("lblGLExpAc")]
	private Label _lblGLExpAc;

	[AccessedThroughProperty("lblGLSaleAc")]
	private Label _lblGLSaleAc;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("lvlPriod")]
	private Label _lvlPriod;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("lblSTRate")]
	private Label _lblSTRate;

	[AccessedThroughProperty("chkSaleTax")]
	private CheckBox _chkSaleTax;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("opttemp")]
	private RadioButton _opttemp;

	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[AccessedThroughProperty("CheckBox7")]
	private CheckBox _CheckBox7;

	[AccessedThroughProperty("chkShowHistory")]
	private CheckBox _chkShowHistory;

	[AccessedThroughProperty("TabPgShopLineItems")]
	private TabPage _TabPgShopLineItems;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdShopLineItms")]
	private GridEX _grdShopLineItms;

	[AccessedThroughProperty("UiCtrlGridBar6")]
	private uiCtrlGridBar _UiCtrlGridBar6;

	[AccessedThroughProperty("lblShopInfo6")]
	private Label _lblShopInfo6;

	[AccessedThroughProperty("txtGLShop")]
	private TextBox _txtGLShop;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnMakeShopNRepl")]
	private Button _btnMakeShopNRepl;

	[AccessedThroughProperty("cmbUser")]
	private ComboBox _cmbUser;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtMins")]
	private NumericUpDown _txtMins;

	[AccessedThroughProperty("chkIntegratedWithGL")]
	private CheckBox _chkIntegratedWithGL;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("uichkShopBasedVAT")]
	private CheckBox _uichkShopBasedVAT;

	[AccessedThroughProperty("txtVATPercentage")]
	private TextBox _txtVATPercentage;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("chkSubtractCustomerDiscount")]
	private CheckBox _chkSubtractCustomerDiscount;

	[AccessedThroughProperty("chkSubtractUnitDiscount")]
	private CheckBox _chkSubtractUnitDiscount;

	[AccessedThroughProperty("ddlPriceIncludesVAT")]
	private ComboBox _ddlPriceIncludesVAT;

	[AccessedThroughProperty("chkSubtractMarketingDiscount")]
	private CheckBox _chkSubtractMarketingDiscount;

	[AccessedThroughProperty("chkSubtractAdjustmentDiscount")]
	private CheckBox _chkSubtractAdjustmentDiscount;

	[AccessedThroughProperty("chkDiscountTAGPrice")]
	private CheckBox _chkDiscountTAGPrice;

	[AccessedThroughProperty("lblPhone1")]
	private Label _lblPhone1;

	[AccessedThroughProperty("txt_Poldisplay1")]
	private TextBox _txt_Poldisplay1;

	[AccessedThroughProperty("lbl_Poldisplay")]
	private Label _lbl_Poldisplay;

	[AccessedThroughProperty("txtGLPhyAuditExpense")]
	private uiCtrlGLAccount _txtGLPhyAuditExpense;

	[AccessedThroughProperty("lblPhyAuditExpAc")]
	private Label _lblPhyAuditExpAc;

	[AccessedThroughProperty("grp_CustomerDisplay")]
	private GroupBox _grp_CustomerDisplay;

	[AccessedThroughProperty("txt_Poldisplay2")]
	private TextBox _txt_Poldisplay2;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("grpGLCompany")]
	private GroupBox _grpGLCompany;

	[AccessedThroughProperty("ddlGLCompany")]
	private ComboBox _ddlGLCompany;

	[AccessedThroughProperty("lblCompany")]
	private Label _lblCompany;

	[AccessedThroughProperty("chkIsWebShop")]
	private CheckBox _chkIsWebShop;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("lbl_percent")]
	private Label _lbl_percent;

	[AccessedThroughProperty("txt_AdditionalSaleTax")]
	private TextBox _txt_AdditionalSaleTax;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("lstLineItem")]
	private ListBox _lstLineItem;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtSaleMarktHO")]
	private TextBox _txtSaleMarktHO;

	[AccessedThroughProperty("txtAdjDiscntHO")]
	private TextBox _txtAdjDiscntHO;

	[AccessedThroughProperty("txtSalesPrdctsHO")]
	private TextBox _txtSalesPrdctsHO;

	[AccessedThroughProperty("txtrglesalesHO")]
	private TextBox _txtrglesalesHO;

	[AccessedThroughProperty("txtAdjDiscntShop")]
	private TextBox _txtAdjDiscntShop;

	[AccessedThroughProperty("txtSaleMarktShop")]
	private TextBox _txtSaleMarktShop;

	[AccessedThroughProperty("txtSalesPrdctsShop")]
	private TextBox _txtSalesPrdctsShop;

	[AccessedThroughProperty("txtRglrSalesShop")]
	private TextBox _txtRglrSalesShop;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("lblShopCurrency")]
	private Label _lblShopCurrency;

	[AccessedThroughProperty("ddlShopCurrency")]
	private ComboBox _ddlShopCurrency;

	[AccessedThroughProperty("TabPgShopArea")]
	private TabPage _TabPgShopArea;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("lblShopInfo7")]
	private Label _lblShopInfo7;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("txtShopArea")]
	private TextBox _txtShopArea;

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

	[AccessedThroughProperty("pnlButtonBar")]
	private Panel _pnlButtonBar;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("TextBox6")]
	private TextBox _TextBox6;

	[AccessedThroughProperty("TextBox7")]
	private TextBox _TextBox7;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("lstLineItemArea")]
	private ListBox _lstLineItemArea;

	[AccessedThroughProperty("chkForCompleteShop")]
	private CheckBox _chkForCompleteShop;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("txtShopMaxValue")]
	private TextBox _txtShopMaxValue;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("txtShopMaxQuantity")]
	private TextBox _txtShopMaxQuantity;

	[AccessedThroughProperty("grdShopArea")]
	private GridEX _grdShopArea;

	[AccessedThroughProperty("UiCtrlGridBar7")]
	private uiCtrlGridBar _UiCtrlGridBar7;

	[AccessedThroughProperty("ddlEmpAttndnce")]
	private ComboBox _ddlEmpAttndnce;

	[AccessedThroughProperty("lblEmpAttndnce")]
	private Label _lblEmpAttndnce;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("ddlAdditionalSaleTaxFormula")]
	private ComboBox _ddlAdditionalSaleTaxFormula;

	[AccessedThroughProperty("TabMisc")]
	private TabPage _TabMisc;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("Misc")]
	private GroupBox _Misc;

	[AccessedThroughProperty("lblShopWindowUserName")]
	private Label _lblShopWindowUserName;

	[AccessedThroughProperty("lblShopCandelaPath")]
	private Label _lblShopCandelaPath;

	[AccessedThroughProperty("txtshopIP")]
	private TextBox _txtshopIP;

	[AccessedThroughProperty("txtShopCandelaPath")]
	private TextBox _txtShopCandelaPath;

	[AccessedThroughProperty("lblShopIPAddress")]
	private Label _lblShopIPAddress;

	[AccessedThroughProperty("lblShopSQLInstName")]
	private Label _lblShopSQLInstName;

	[AccessedThroughProperty("txtShopWindowuser")]
	private TextBox _txtShopWindowuser;

	[AccessedThroughProperty("txtSQLInstnc")]
	private TextBox _txtSQLInstnc;

	[AccessedThroughProperty("lblShopInfo8")]
	private Label _lblShopInfo8;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("txtShopWindowPass")]
	private TextBox _txtShopWindowPass;

	[AccessedThroughProperty("grpEmailServer")]
	private GroupBox _grpEmailServer;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("lblUserName")]
	private Label _lblUserName;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[AccessedThroughProperty("chkSSL")]
	private CheckBox _chkSSL;

	[AccessedThroughProperty("lblServer")]
	private Label _lblServer;

	[AccessedThroughProperty("txtMailServer")]
	private TextBox _txtMailServer;

	[AccessedThroughProperty("lblGLCCardRecAccText")]
	private Label _lblGLCCardRecAccText;

	[AccessedThroughProperty("lblGLCOGSAccText")]
	private Label _lblGLCOGSAccText;

	[AccessedThroughProperty("chkRestaurant")]
	private CheckBox _chkRestaurant;

	[AccessedThroughProperty("grpOneLoadConfig")]
	private GroupBox _grpOneLoadConfig;

	[AccessedThroughProperty("OneLoadPass")]
	private Label _OneLoadPass;

	[AccessedThroughProperty("txtOneLoadPass")]
	private TextBox _txtOneLoadPass;

	[AccessedThroughProperty("lblOneLoadUserName")]
	private Label _lblOneLoadUserName;

	[AccessedThroughProperty("TxtOneLoadUserName")]
	private TextBox _TxtOneLoadUserName;

	[AccessedThroughProperty("btnOLUserValidity")]
	private Button _btnOLUserValidity;

	[AccessedThroughProperty("ddlVATType")]
	private ComboBox _ddlVATType;

	[AccessedThroughProperty("grpNegativeInventory")]
	private GroupBox _grpNegativeInventory;

	[AccessedThroughProperty("ddlShopBasedNegativeInv")]
	private ComboBox _ddlShopBasedNegativeInv;

	[AccessedThroughProperty("lnklblCustomizeLineItems")]
	private LinkLabel _lnklblCustomizeLineItems;

	[AccessedThroughProperty("lblNegativeInventory")]
	private Label _lblNegativeInventory;

	[AccessedThroughProperty("grdCustomizeLineItems")]
	private GridEX _grdCustomizeLineItems;

	[AccessedThroughProperty("grpbxShopInvoiceFooter")]
	private GroupBox _grpbxShopInvoiceFooter;

	[AccessedThroughProperty("txtShopInvoiceFooter")]
	private TextBox _txtShopInvoiceFooter;

	[AccessedThroughProperty("chkbxShopInvoiceFooter")]
	private CheckBox _chkbxShopInvoiceFooter;

	[AccessedThroughProperty("lblHoldInvoiceRestriction")]
	private Label _lblHoldInvoiceRestriction;

	[AccessedThroughProperty("ddlHoldInvoiceRestriction")]
	private ComboBox _ddlHoldInvoiceRestriction;

	[AccessedThroughProperty("chkDisableDataSync")]
	private CheckBox _chkDisableDataSync;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("txtIndustryCode")]
	private TextBox _txtIndustryCode;

	[AccessedThroughProperty("TabPgAtrrDisc")]
	private TabPage _TabPgAtrrDisc;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("TextBox11")]
	private TextBox _TextBox11;

	[AccessedThroughProperty("TextBox12")]
	private TextBox _TextBox12;

	[AccessedThroughProperty("TextBox13")]
	private TextBox _TextBox13;

	[AccessedThroughProperty("TextBox14")]
	private TextBox _TextBox14;

	[AccessedThroughProperty("TextBox15")]
	private TextBox _TextBox15;

	[AccessedThroughProperty("TextBox16")]
	private TextBox _TextBox16;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("Label54")]
	private Label _Label54;

	[AccessedThroughProperty("Label55")]
	private Label _Label55;

	[AccessedThroughProperty("lstAttr")]
	private ListBox _lstAttr;

	[AccessedThroughProperty("chkshowHistoryAttrDisc")]
	private CheckBox _chkshowHistoryAttrDisc;

	[AccessedThroughProperty("grdAttrDisc")]
	private GridEX _grdAttrDisc;

	[AccessedThroughProperty("UiCtrlGridBar8")]
	private uiCtrlGridBar _UiCtrlGridBar8;

	[AccessedThroughProperty("lblShopInfoAtrrDisc")]
	private Label _lblShopInfoAtrrDisc;

	[AccessedThroughProperty("chkShowTagPrice")]
	private CheckBox _chkShowTagPrice;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("cmbConsumptionLevel")]
	private ComboBox _cmbConsumptionLevel;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("GroupBox46")]
	private GroupBox _GroupBox46;

	[AccessedThroughProperty("btnBrowsePrescriptionPath")]
	private Button _btnBrowsePrescriptionPath;

	[AccessedThroughProperty("txtPrescriptionPath")]
	private TextBox _txtPrescriptionPath;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("lblNegativeInventorySTR")]
	private Label _lblNegativeInventorySTR;

	[AccessedThroughProperty("ddlShopBasedNegativeInvSTR")]
	private ComboBox _ddlShopBasedNegativeInvSTR;

	[AccessedThroughProperty("txtShopEmployeeRegNumber")]
	private TextBox _txtShopEmployeeRegNumber;

	[AccessedThroughProperty("txtShopEmployeePhone")]
	private TextBox _txtShopEmployeePhone;

	[AccessedThroughProperty("txtShopEmployeeEmail")]
	private TextBox _txtShopEmployeeEmail;

	[AccessedThroughProperty("lblEmployeeRegNumber")]
	private Label _lblEmployeeRegNumber;

	[AccessedThroughProperty("lblEmployeePhone")]
	private Label _lblEmployeePhone;

	[AccessedThroughProperty("lblEmployeeEmail")]
	private Label _lblEmployeeEmail;

	[AccessedThroughProperty("cmbSettingType")]
	private ComboBox _cmbSettingType;

	[AccessedThroughProperty("Label57")]
	private Label _Label57;

	[AccessedThroughProperty("lnkANum")]
	private LinkLabel _lnkANum;

	[AccessedThroughProperty("chkInActive")]
	private CheckBox _chkInActive;

	[AccessedThroughProperty("chkRFID")]
	private CheckBox _chkRFID;

	[AccessedThroughProperty("btnSyncRFIDData")]
	private Button _btnSyncRFIDData;

	[AccessedThroughProperty("GrpRetail")]
	private GroupBox _GrpRetail;

	[AccessedThroughProperty("rdoptional")]
	private RadioButton _rdoptional;

	[AccessedThroughProperty("Mandatory")]
	private RadioButton _Mandatory;

	[AccessedThroughProperty("chkRetailToursim")]
	private CheckBox _chkRetailToursim;

	[AccessedThroughProperty("lblSPCommission")]
	private Label _lblSPCommission;

	[AccessedThroughProperty("txtSPCommission")]
	private TextBox _txtSPCommission;

	[AccessedThroughProperty("lblCommissionType")]
	private Label _lblCommissionType;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnCreditCard")]
	private ToolStripMenuItem _btnCreditCard;

	[AccessedThroughProperty("btnAccountHead")]
	private ToolStripMenuItem _btnAccountHead;

	[AccessedThroughProperty("btnEmpType")]
	private ToolStripMenuItem _btnEmpType;

	[AccessedThroughProperty("btnCity")]
	private ToolStripMenuItem _btnCity;

	[AccessedThroughProperty("btnSysConfig")]
	private ToolStripMenuItem _btnSysConfig;

	[AccessedThroughProperty("GroupBox21")]
	private GroupBox _GroupBox21;

	[AccessedThroughProperty("chkSaleTaxOnCard")]
	private CheckBox _chkSaleTaxOnCard;

	[AccessedThroughProperty("txtSaleTaxPercentOnCard")]
	private TextBox _txtSaleTaxPercentOnCard;

	[AccessedThroughProperty("Label58")]
	private Label _Label58;

	[AccessedThroughProperty("ChkSalespersonCommission")]
	private CheckBox _ChkSalespersonCommission;

	[AccessedThroughProperty("chkPrintCustomersInfoOnSale")]
	private CheckBox _chkPrintCustomersInfoOnSale;

	[AccessedThroughProperty("Label59")]
	private Label _Label59;

	[AccessedThroughProperty("txtTaxInfo")]
	private TextBox _txtTaxInfo;

	[AccessedThroughProperty("EnableFBRIntegration")]
	private CheckBox _EnableFBRIntegration;

	[AccessedThroughProperty("FBRPOSServiceGroupBox")]
	private GroupBox _FBRPOSServiceGroupBox;

	[AccessedThroughProperty("GridEX2")]
	private GridEX _GridEX2;

	[AccessedThroughProperty("Label60")]
	private Label _Label60;

	[AccessedThroughProperty("FBRPOSServiceFeeItem")]
	private ComboBox _FBRPOSServiceFeeItem;

	[AccessedThroughProperty("lblFBRStartDate")]
	private Label _lblFBRStartDate;

	[AccessedThroughProperty("txtStartDate")]
	private TextBox _txtStartDate;

	[AccessedThroughProperty("txtMerchantStoreId")]
	private TextBox _txtMerchantStoreId;

	[AccessedThroughProperty("Label61")]
	private Label _Label61;

	[AccessedThroughProperty("MapSupplierGLAccount")]
	private Button _MapSupplierGLAccount;

	[AccessedThroughProperty("txtAllowedTab")]
	private TextBox _txtAllowedTab;

	[AccessedThroughProperty("Label62")]
	private Label _Label62;

	private NameValueCollection mobjControlList;

	private Shop mobjShopModel;

	private ShopEmployee mobjShopEmployeeModel;

	private ShopAccounts mobjShopAccountModel;

	private ShopCreditCards mobjShopCreditCardModel;

	private ShopDiscountSharing mobjShopDiscountSharingModel;

	private ShopDiscountSharing mobjShopDiscountSharingModel1;

	private ShopDiscountSharing mobjShopDiscountSharingModel2;

	private ShopDiscountSharing mobjShopDiscountSharingModel3;

	private ShopDiscountSharing mobjShopDiscountSharingModel4;

	private ShopDiscountSharingAttrDisc mobjShopDiscountSharingModelAttrDisc;

	private ShopEmail mobjShopEmail;

	private ShopArea mobjShopArea;

	private ShopMisc mobjShopMisc;

	private bool mblnIsAnyShopSelected;

	private int mintPkShopId;

	private string scalepath;

	private int mintPkShopEmployeeID;

	private bool mblnIsReplecatedShop;

	private DataTable mdtUserList;

	private int mintColIndexInSharingGrid;

	private string mstrLineItemsList;

	private double rest;

	private bool DataLogEntry;

	private DataTable dtShopSharing;

	private string EmployeeTabMode;

	private int ShopInActiveStatus;

	private bool RFIDDBValue;

	private frmSupplierAccountMapping mfrmSupplierAccountMapping;

	internal virtual TabControl TabShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabShop_Selecting;
			EventHandler value3 = TabShop_SelectedIndexChanged;
			if (_TabShop != null)
			{
				_TabShop.Selecting -= value2;
				_TabShop.SelectedIndexChanged -= value3;
			}
			_TabShop = value;
			if (_TabShop != null)
			{
				_TabShop.Selecting += value2;
				_TabShop.SelectedIndexChanged += value3;
			}
		}
	}

	internal virtual TabPage TabPgShopEmployees
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopEmployees;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopEmployees = value;
		}
	}

	internal virtual TabPage TabPgShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShop = value;
		}
	}

	internal virtual GroupBox grpInvoiceOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoiceOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoiceOptions = value;
		}
	}

	internal virtual CheckBox chkSaleTaxApplicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaleTaxApplicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSaleTaxApplicable = value;
		}
	}

	internal virtual CheckBox chkPrintNTNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintNTNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintNTNNo = value;
		}
	}

	internal virtual CheckBox chkPrintSTNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintSTNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintSTNNo = value;
		}
	}

	internal virtual Label lblIncomeTaxRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIncomeTaxRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIncomeTaxRate = value;
		}
	}

	internal virtual TextBox txtITPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtITPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtITPercentage_Validating;
			if (_txtITPercentage != null)
			{
				_txtITPercentage.Validating -= value2;
			}
			_txtITPercentage = value;
			if (_txtITPercentage != null)
			{
				_txtITPercentage.Validating += value2;
			}
		}
	}

	internal virtual Label lblSaleTaxRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSaleTaxRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSaleTaxRate = value;
		}
	}

	internal virtual Label lblNTNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNTNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNTNNo = value;
		}
	}

	internal virtual TextBox txtSTPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtSTPercentage_Validating;
			if (_txtSTPercentage != null)
			{
				_txtSTPercentage.Validating -= value2;
			}
			_txtSTPercentage = value;
			if (_txtSTPercentage != null)
			{
				_txtSTPercentage.Validating += value2;
			}
		}
	}

	internal virtual TextBox txtNTNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNTNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNTNNo = value;
		}
	}

	internal virtual TextBox txtSTNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSTNNo = value;
		}
	}

	internal virtual Label lblSaleTaxNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSaleTaxNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSaleTaxNo = value;
		}
	}

	internal virtual GroupBox grpShopDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopDefinition = value;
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

	internal virtual TextBox txtShopComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopComments = value;
		}
	}

	internal virtual TextBox txtShopPhone2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopPhone2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopPhone2 = value;
		}
	}

	internal virtual TextBox txtShopPhone1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopPhone1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopPhone1 = value;
		}
	}

	internal virtual TextBox txtShopEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmail = value;
		}
	}

	internal virtual DateTimePicker dtpShopClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopClosingDate = value;
		}
	}

	internal virtual DateTimePicker dtpShopOpeningDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpShopOpeningDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpShopOpeningDate = value;
		}
	}

	internal virtual ComboBox ddlShopType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopType = value;
		}
	}

	internal virtual ComboBox ddlShopGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopGroup = value;
		}
	}

	internal virtual ComboBox ddlShopPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopPriority = value;
		}
	}

	internal virtual ComboBox ddlShopCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopCity = value;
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

	internal virtual TextBox txtShopSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopSortOrder = value;
		}
	}

	internal virtual TextBox txtShopCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopCode = value;
		}
	}

	internal virtual TextBox txtShopName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopName = value;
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

	internal virtual TabPage TabPgShopAccounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopAccounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopAccounts = value;
		}
	}

	internal virtual TabPage TabPgShopCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopCreditCard = value;
		}
	}

	internal virtual TabPage TabPgAllShopList
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAllShopList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAllShopList = value;
		}
	}

	internal virtual GridEX grdShopEmployees
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopEmployees;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdShopEmployees_SelectionChanged;
			if (_grdShopEmployees != null)
			{
				_grdShopEmployees.SelectionChanged -= value2;
			}
			_grdShopEmployees = value;
			if (_grdShopEmployees != null)
			{
				_grdShopEmployees.SelectionChanged += value2;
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

	internal virtual Label lblEmployeeSalary
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeSalary = value;
		}
	}

	internal virtual Label lblEmployeeCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeCode = value;
		}
	}

	internal virtual Label lblEmployeeName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeName = value;
		}
	}

	internal virtual TextBox txtShopEmployeeCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmployeeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmployeeCode = value;
		}
	}

	internal virtual TextBox txtShopEmployeeName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmployeeName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmployeeName = value;
		}
	}

	internal virtual Label lblEmployeeType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeType = value;
		}
	}

	internal virtual Label lblShopInfo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo1 = value;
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

	internal virtual Label lblShopInfo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo2 = value;
		}
	}

	internal virtual TabPage TabPgFranchiseDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgFranchiseDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgFranchiseDiscount = value;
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

	internal virtual TextBox TextBox25
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox25 = value;
		}
	}

	internal virtual TextBox TextBox26
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox26 = value;
		}
	}

	internal virtual TextBox TextBox27
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox27 = value;
		}
	}

	internal virtual TextBox TextBox28
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox28 = value;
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

	internal virtual TextBox txtEmployeeSalary
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmployeeSalary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEmployeeSalary = value;
		}
	}

	internal virtual ComboBox ddlEmployeeType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlEmployeeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlEmployeeType_SelectedValueChanged;
			if (_ddlEmployeeType != null)
			{
				_ddlEmployeeType.SelectedValueChanged -= value2;
			}
			_ddlEmployeeType = value;
			if (_ddlEmployeeType != null)
			{
				_ddlEmployeeType.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpEmployeeEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEmployeeEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEmployeeEndDate = value;
		}
	}

	internal virtual DateTimePicker dtpEmployeeStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEmployeeStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEmployeeStartDate = value;
		}
	}

	internal virtual CheckBox chkSetAsSalesPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSetAsSalesPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSetAsSalesPerson_CheckedChanged;
			if (_chkSetAsSalesPerson != null)
			{
				_chkSetAsSalesPerson.CheckedChanged -= value2;
			}
			_chkSetAsSalesPerson = value;
			if (_chkSetAsSalesPerson != null)
			{
				_chkSetAsSalesPerson.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblEmployeeEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeEndDate = value;
		}
	}

	internal virtual Label lblEmployeeStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeStartDate = value;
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

	internal virtual GridEX grdFranchiseDiscounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdFranchiseDiscounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdFranchiseDiscounts_UpdatingCell;
			if (_grdFranchiseDiscounts != null)
			{
				_grdFranchiseDiscounts.UpdatingCell -= value2;
			}
			_grdFranchiseDiscounts = value;
			if (_grdFranchiseDiscounts != null)
			{
				_grdFranchiseDiscounts.UpdatingCell += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
		}
	}

	internal virtual Label lblShopInfo3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo3 = value;
		}
	}

	internal virtual GridEX grdShopAccounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopAccounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdShopAccounts_UpdatingCell;
			if (_grdShopAccounts != null)
			{
				_grdShopAccounts.UpdatingCell -= value2;
			}
			_grdShopAccounts = value;
			if (_grdShopAccounts != null)
			{
				_grdShopAccounts.UpdatingCell += value2;
			}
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

	internal virtual GridEX grdShopCreditCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopCreditCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdShopCreditCards_CellValueChanged;
			UpdatingCellEventHandler value3 = grdShopCreditCards_UpdatingCell;
			KeyEventHandler value4 = grdShopCreditCards_KeyUp;
			if (_grdShopCreditCards != null)
			{
				_grdShopCreditCards.CellValueChanged -= value2;
				_grdShopCreditCards.UpdatingCell -= value3;
				_grdShopCreditCards.KeyUp -= value4;
			}
			_grdShopCreditCards = value;
			if (_grdShopCreditCards != null)
			{
				_grdShopCreditCards.CellValueChanged += value2;
				_grdShopCreditCards.UpdatingCell += value3;
				_grdShopCreditCards.KeyUp += value4;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual Label lblShopInfo4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo4 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual GridEX GrdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdAllRecords = value;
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

	internal virtual Label lblShopInfo5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo5 = value;
		}
	}

	internal virtual Label lblVatperc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVatperc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVatperc = value;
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

	internal virtual Label lblGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroup = value;
		}
	}

	internal virtual Label lblPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPriority = value;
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

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
		}
	}

	internal virtual GroupBox grpMemberShopPrefix
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberShopPrefix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberShopPrefix = value;
		}
	}

	internal virtual Label lblMemberShopPrefix
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemberShopPrefix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemberShopPrefix = value;
		}
	}

	internal virtual TextBox txtShopMembershipCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopMembershipCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtShopMembershipCode_KeyPress;
			if (_txtShopMembershipCode != null)
			{
				_txtShopMembershipCode.KeyPress -= value2;
			}
			_txtShopMembershipCode = value;
			if (_txtShopMembershipCode != null)
			{
				_txtShopMembershipCode.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox grpOwnership
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOwnership;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOwnership = value;
		}
	}

	internal virtual RadioButton optFranchised
	{
		[DebuggerNonUserCode]
		get
		{
			return _optFranchised;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optFranchised = value;
		}
	}

	internal virtual RadioButton optCompanyOwned
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCompanyOwned;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCompanyOwned = value;
		}
	}

	internal virtual GroupBox grpMisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMisc = value;
		}
	}

	internal virtual CheckBox chkAllowShopAutoClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowShopAutoClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowShopAutoClosing = value;
		}
	}

	internal virtual CheckBox chkEnableMemberCardSecurity
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableMemberCardSecurity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnableMemberCardSecurity = value;
		}
	}

	internal virtual CheckBox chkAllowWholeSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowWholeSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllowWholeSales = value;
		}
	}

	internal virtual CheckBox chkNewItemInSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNewItemInSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNewItemInSTR = value;
		}
	}

	internal virtual CheckBox chkPhyAuditImplementation
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPhyAuditImplementation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPhyAuditImplementation = value;
		}
	}

	internal virtual GroupBox grpGLAccounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGLAccounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGLAccounts = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLCrCardReceived
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLCrCardReceived;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlGLAccount.GLAccount obj = txtGLCrCardReceived_GetGLAccount;
			if (_txtGLCrCardReceived != null)
			{
				_txtGLCrCardReceived.GetGLAccount -= obj;
			}
			_txtGLCrCardReceived = value;
			if (_txtGLCrCardReceived != null)
			{
				_txtGLCrCardReceived.GetGLAccount += obj;
			}
		}
	}

	internal virtual uiCtrlGLAccount txtGLCOGS
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLCOGS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlGLAccount.GLAccount obj = txtGLCOGS_GetGLAccount;
			if (_txtGLCOGS != null)
			{
				_txtGLCOGS.GetGLAccount -= obj;
			}
			_txtGLCOGS = value;
			if (_txtGLCOGS != null)
			{
				_txtGLCOGS.GetGLAccount += obj;
			}
		}
	}

	internal virtual uiCtrlGLAccount txtGLCashInHand
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLCashInHand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLCashInHand = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLExpense = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLSale = value;
		}
	}

	internal virtual Label lblGLShopAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLShopAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLShopAc = value;
		}
	}

	internal virtual Label lblCRCardRecvAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCRCardRecvAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCRCardRecvAc = value;
		}
	}

	internal virtual Label lblGLCOGSAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLCOGSAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLCOGSAc = value;
		}
	}

	internal virtual Label lblCashInHandAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCashInHandAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCashInHandAc = value;
		}
	}

	internal virtual Label lblGLExpAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLExpAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLExpAc = value;
		}
	}

	internal virtual Label lblGLSaleAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLSaleAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLSaleAc = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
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

	internal virtual Label lvlPriod
	{
		[DebuggerNonUserCode]
		get
		{
			return _lvlPriod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lvlPriod = value;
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

	internal virtual Label lblSTRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRate = value;
		}
	}

	internal virtual CheckBox chkSaleTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaleTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSaleTax = value;
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox3 = value;
		}
	}

	internal virtual RadioButton opttemp
	{
		[DebuggerNonUserCode]
		get
		{
			return _opttemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_opttemp = value;
		}
	}

	internal virtual CheckBox CheckBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox5 = value;
		}
	}

	internal virtual CheckBox CheckBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox7 = value;
		}
	}

	internal virtual CheckBox chkShowHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowHistory_CheckedChanged;
			if (_chkShowHistory != null)
			{
				_chkShowHistory.CheckedChanged -= value2;
			}
			_chkShowHistory = value;
			if (_chkShowHistory != null)
			{
				_chkShowHistory.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgShopLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopLineItems = value;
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

	internal virtual GridEX grdShopLineItms
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopLineItms;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShopLineItms = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar6 = value;
		}
	}

	internal virtual Label lblShopInfo6
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo6 = value;
		}
	}

	internal virtual TextBox txtGLShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLShop = value;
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

	internal virtual Button btnMakeShopNRepl
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMakeShopNRepl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMakeShopNRepl_Click;
			if (_btnMakeShopNRepl != null)
			{
				_btnMakeShopNRepl.Click -= value2;
			}
			_btnMakeShopNRepl = value;
			if (_btnMakeShopNRepl != null)
			{
				_btnMakeShopNRepl.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbUser = value;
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

	internal virtual NumericUpDown txtMins
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMins;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMins = value;
		}
	}

	internal virtual CheckBox chkIntegratedWithGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIntegratedWithGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIntegratedWithGL_CheckedChanged;
			if (_chkIntegratedWithGL != null)
			{
				_chkIntegratedWithGL.CheckedChanged -= value2;
			}
			_chkIntegratedWithGL = value;
			if (_chkIntegratedWithGL != null)
			{
				_chkIntegratedWithGL.CheckedChanged += value2;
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

	internal virtual CheckBox uichkShopBasedVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _uichkShopBasedVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uichkShopBasedVAT = value;
		}
	}

	internal virtual TextBox txtVATPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVATPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtVATPercentage_KeyPress;
			if (_txtVATPercentage != null)
			{
				_txtVATPercentage.KeyPress -= value2;
			}
			_txtVATPercentage = value;
			if (_txtVATPercentage != null)
			{
				_txtVATPercentage.KeyPress += value2;
			}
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

	internal virtual CheckBox chkSubtractCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubtractCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubtractCustomerDiscount = value;
		}
	}

	internal virtual CheckBox chkSubtractUnitDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubtractUnitDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubtractUnitDiscount = value;
		}
	}

	internal virtual ComboBox ddlPriceIncludesVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlPriceIncludesVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlPriceIncludesVAT = value;
		}
	}

	internal virtual CheckBox chkSubtractMarketingDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubtractMarketingDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubtractMarketingDiscount = value;
		}
	}

	internal virtual CheckBox chkSubtractAdjustmentDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSubtractAdjustmentDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSubtractAdjustmentDiscount = value;
		}
	}

	internal virtual CheckBox chkDiscountTAGPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscountTAGPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDiscountTAGPrice = value;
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

	internal virtual TextBox txt_Poldisplay1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Poldisplay1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txt_Poldisplay1 = value;
		}
	}

	internal virtual Label lbl_Poldisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_Poldisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_Poldisplay = value;
		}
	}

	internal virtual uiCtrlGLAccount txtGLPhyAuditExpense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGLPhyAuditExpense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGLPhyAuditExpense = value;
		}
	}

	internal virtual Label lblPhyAuditExpAc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhyAuditExpAc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhyAuditExpAc = value;
		}
	}

	internal virtual GroupBox grp_CustomerDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _grp_CustomerDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grp_CustomerDisplay = value;
		}
	}

	internal virtual TextBox txt_Poldisplay2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_Poldisplay2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txt_Poldisplay2 = value;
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

	internal virtual GroupBox grpGLCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGLCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGLCompany = value;
		}
	}

	internal virtual ComboBox ddlGLCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlGLCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlGLCompany = value;
		}
	}

	internal virtual Label lblCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCompany = value;
		}
	}

	internal virtual CheckBox chkIsWebShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsWebShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsWebShop = value;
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

	internal virtual Label lbl_percent
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_percent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_percent = value;
		}
	}

	internal virtual TextBox txt_AdditionalSaleTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_AdditionalSaleTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_additionaltax_KeyPress;
			if (_txt_AdditionalSaleTax != null)
			{
				_txt_AdditionalSaleTax.KeyPress -= value2;
			}
			_txt_AdditionalSaleTax = value;
			if (_txt_AdditionalSaleTax != null)
			{
				_txt_AdditionalSaleTax.KeyPress += value2;
			}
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

	internal virtual ListBox lstLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstLineItem_SelectedIndexChanged;
			if (_lstLineItem != null)
			{
				_lstLineItem.SelectedIndexChanged -= value2;
			}
			_lstLineItem = value;
			if (_lstLineItem != null)
			{
				_lstLineItem.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtSaleMarktHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleMarktHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSaleMarktHO = value;
		}
	}

	internal virtual TextBox txtAdjDiscntHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjDiscntHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjDiscntHO = value;
		}
	}

	internal virtual TextBox txtSalesPrdctsHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesPrdctsHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSalesPrdctsHO = value;
		}
	}

	internal virtual TextBox txtrglesalesHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtrglesalesHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtrglesalesHO = value;
		}
	}

	internal virtual TextBox txtAdjDiscntShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjDiscntShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjDiscntShop = value;
		}
	}

	internal virtual TextBox txtSaleMarktShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleMarktShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSaleMarktShop = value;
		}
	}

	internal virtual TextBox txtSalesPrdctsShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesPrdctsShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSalesPrdctsShop = value;
		}
	}

	internal virtual TextBox txtRglrSalesShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRglrSalesShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRglrSalesShop = value;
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

	internal virtual Label lblShopCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopCurrency = value;
		}
	}

	internal virtual ComboBox ddlShopCurrency
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopCurrency;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopCurrency = value;
		}
	}

	internal virtual TabPage TabPgShopArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopArea = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
		}
	}

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual Label lblShopInfo7
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo7 = value;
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

	internal virtual TextBox txtShopArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopArea = value;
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

	internal virtual Panel pnlButtonBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlButtonBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlButtonBar = value;
		}
	}

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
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

	internal virtual ListBox lstLineItemArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItemArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstLineItemArea_SelectedIndexChanged;
			if (_lstLineItemArea != null)
			{
				_lstLineItemArea.SelectedIndexChanged -= value2;
			}
			_lstLineItemArea = value;
			if (_lstLineItemArea != null)
			{
				_lstLineItemArea.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkForCompleteShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkForCompleteShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkForCompleteShop_CheckedChanged;
			if (_chkForCompleteShop != null)
			{
				_chkForCompleteShop.CheckedChanged -= value2;
			}
			_chkForCompleteShop = value;
			if (_chkForCompleteShop != null)
			{
				_chkForCompleteShop.CheckedChanged += value2;
			}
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

	internal virtual TextBox txtShopMaxValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopMaxValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopMaxValue = value;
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

	internal virtual TextBox txtShopMaxQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopMaxQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopMaxQuantity = value;
		}
	}

	internal virtual GridEX grdShopArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdShopArea_SelectionChanged;
			if (_grdShopArea != null)
			{
				_grdShopArea.SelectionChanged -= value2;
			}
			_grdShopArea = value;
			if (_grdShopArea != null)
			{
				_grdShopArea.SelectionChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar7
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar7 = value;
		}
	}

	internal virtual ComboBox ddlEmpAttndnce
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlEmpAttndnce;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlEmpAttndnce = value;
		}
	}

	internal virtual Label lblEmpAttndnce
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmpAttndnce;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmpAttndnce = value;
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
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

	internal virtual ComboBox ddlAdditionalSaleTaxFormula
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlAdditionalSaleTaxFormula;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlAdditionalSaleTaxFormula = value;
		}
	}

	internal virtual TabPage TabMisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMisc = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual GroupBox Misc
	{
		[DebuggerNonUserCode]
		get
		{
			return _Misc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Misc = value;
		}
	}

	internal virtual Label lblShopWindowUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopWindowUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopWindowUserName = value;
		}
	}

	internal virtual Label lblShopCandelaPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopCandelaPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopCandelaPath = value;
		}
	}

	internal virtual TextBox txtshopIP
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtshopIP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtshopIP = value;
		}
	}

	internal virtual TextBox txtShopCandelaPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopCandelaPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopCandelaPath = value;
		}
	}

	internal virtual Label lblShopIPAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopIPAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopIPAddress = value;
		}
	}

	internal virtual Label lblShopSQLInstName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopSQLInstName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopSQLInstName = value;
		}
	}

	internal virtual TextBox txtShopWindowuser
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopWindowuser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopWindowuser = value;
		}
	}

	internal virtual TextBox txtSQLInstnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSQLInstnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSQLInstnc = value;
		}
	}

	internal virtual Label lblShopInfo8
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfo8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfo8 = value;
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

	internal virtual TextBox txtShopWindowPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopWindowPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopWindowPass = value;
		}
	}

	internal virtual GroupBox grpEmailServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpEmailServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpEmailServer = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual Label lblUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserName = value;
		}
	}

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserName = value;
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

	internal virtual CheckBox chkSSL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSSL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSSL = value;
		}
	}

	internal virtual Label lblServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServer = value;
		}
	}

	internal virtual TextBox txtMailServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMailServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMailServer = value;
		}
	}

	internal virtual Label lblGLCCardRecAccText
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLCCardRecAccText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLCCardRecAccText = value;
		}
	}

	internal virtual Label lblGLCOGSAccText
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGLCOGSAccText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGLCOGSAccText = value;
		}
	}

	internal virtual CheckBox chkRestaurant
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRestaurant;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRestaurant = value;
		}
	}

	internal virtual GroupBox grpOneLoadConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOneLoadConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOneLoadConfig = value;
		}
	}

	internal virtual Label OneLoadPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _OneLoadPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OneLoadPass = value;
		}
	}

	internal virtual TextBox txtOneLoadPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOneLoadPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOneLoadPass = value;
		}
	}

	internal virtual Label lblOneLoadUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOneLoadUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOneLoadUserName = value;
		}
	}

	internal virtual TextBox TxtOneLoadUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtOneLoadUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtOneLoadUserName = value;
		}
	}

	internal virtual Button btnOLUserValidity
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOLUserValidity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOLUserValidity_Click;
			if (_btnOLUserValidity != null)
			{
				_btnOLUserValidity.Click -= value2;
			}
			_btnOLUserValidity = value;
			if (_btnOLUserValidity != null)
			{
				_btnOLUserValidity.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlVATType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlVATType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlVATType_SelectedIndexChanged;
			if (_ddlVATType != null)
			{
				_ddlVATType.SelectedIndexChanged -= value2;
			}
			_ddlVATType = value;
			if (_ddlVATType != null)
			{
				_ddlVATType.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpNegativeInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpNegativeInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpNegativeInventory = value;
		}
	}

	internal virtual ComboBox ddlShopBasedNegativeInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopBasedNegativeInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopBasedNegativeInv = value;
		}
	}

	internal virtual LinkLabel lnklblCustomizeLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnklblCustomizeLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnklblCustomizeLineItems_LinkClicked;
			if (_lnklblCustomizeLineItems != null)
			{
				_lnklblCustomizeLineItems.LinkClicked -= value2;
			}
			_lnklblCustomizeLineItems = value;
			if (_lnklblCustomizeLineItems != null)
			{
				_lnklblCustomizeLineItems.LinkClicked += value2;
			}
		}
	}

	internal virtual Label lblNegativeInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNegativeInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNegativeInventory = value;
		}
	}

	internal virtual GridEX grdCustomizeLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomizeLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomizeLineItems = value;
		}
	}

	internal virtual GroupBox grpbxShopInvoiceFooter
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpbxShopInvoiceFooter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpbxShopInvoiceFooter = value;
		}
	}

	internal virtual TextBox txtShopInvoiceFooter
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopInvoiceFooter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopInvoiceFooter = value;
		}
	}

	internal virtual CheckBox chkbxShopInvoiceFooter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkbxShopInvoiceFooter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkbxShopInvoiceFooter_CheckedChanged;
			if (_chkbxShopInvoiceFooter != null)
			{
				_chkbxShopInvoiceFooter.CheckedChanged -= value2;
			}
			_chkbxShopInvoiceFooter = value;
			if (_chkbxShopInvoiceFooter != null)
			{
				_chkbxShopInvoiceFooter.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblHoldInvoiceRestriction
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHoldInvoiceRestriction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHoldInvoiceRestriction = value;
		}
	}

	internal virtual ComboBox ddlHoldInvoiceRestriction
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlHoldInvoiceRestriction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlHoldInvoiceRestriction = value;
		}
	}

	internal virtual CheckBox chkDisableDataSync
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDisableDataSync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDisableDataSync = value;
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

	internal virtual TextBox txtIndustryCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIndustryCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIndustryCode = value;
		}
	}

	internal virtual TabPage TabPgAtrrDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAtrrDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAtrrDisc = value;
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

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
		}
	}

	internal virtual Label Label48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label48 = value;
		}
	}

	internal virtual Label Label49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label49 = value;
		}
	}

	internal virtual Label Label50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label50 = value;
		}
	}

	internal virtual Label Label51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label51 = value;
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

	internal virtual TextBox TextBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox13 = value;
		}
	}

	internal virtual TextBox TextBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox14 = value;
		}
	}

	internal virtual TextBox TextBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox15 = value;
		}
	}

	internal virtual TextBox TextBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox16 = value;
		}
	}

	internal virtual Label Label52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label52 = value;
		}
	}

	internal virtual Label Label53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label53 = value;
		}
	}

	internal virtual Label Label54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label54 = value;
		}
	}

	internal virtual Label Label55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label55 = value;
		}
	}

	internal virtual ListBox lstAttr
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAttr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstAttr_SelectedIndexChanged;
			if (_lstAttr != null)
			{
				_lstAttr.SelectedIndexChanged -= value2;
			}
			_lstAttr = value;
			if (_lstAttr != null)
			{
				_lstAttr.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkshowHistoryAttrDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkshowHistoryAttrDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkshowHistoryAttrDisc_CheckedChanged;
			if (_chkshowHistoryAttrDisc != null)
			{
				_chkshowHistoryAttrDisc.CheckedChanged -= value2;
			}
			_chkshowHistoryAttrDisc = value;
			if (_chkshowHistoryAttrDisc != null)
			{
				_chkshowHistoryAttrDisc.CheckedChanged += value2;
			}
		}
	}

	internal virtual GridEX grdAttrDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAttrDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdAttrDisc_UpdatingCell;
			if (_grdAttrDisc != null)
			{
				_grdAttrDisc.UpdatingCell -= value2;
			}
			_grdAttrDisc = value;
			if (_grdAttrDisc != null)
			{
				_grdAttrDisc.UpdatingCell += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar8
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar8 = value;
		}
	}

	internal virtual Label lblShopInfoAtrrDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopInfoAtrrDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopInfoAtrrDisc = value;
		}
	}

	internal virtual CheckBox chkShowTagPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowTagPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowTagPrice = value;
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual ComboBox cmbConsumptionLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbConsumptionLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbConsumptionLevel = value;
		}
	}

	internal virtual Label Label56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label56 = value;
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

	internal virtual Button btnBrowsePrescriptionPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowsePrescriptionPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowsePrescriptionPath_Click;
			if (_btnBrowsePrescriptionPath != null)
			{
				_btnBrowsePrescriptionPath.Click -= value2;
			}
			_btnBrowsePrescriptionPath = value;
			if (_btnBrowsePrescriptionPath != null)
			{
				_btnBrowsePrescriptionPath.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPrescriptionPath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrescriptionPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrescriptionPath = value;
		}
	}

	internal virtual FolderBrowserDialog FolderBrowserDialog
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog = value;
		}
	}

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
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

	internal virtual Label lblNegativeInventorySTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNegativeInventorySTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNegativeInventorySTR = value;
		}
	}

	internal virtual ComboBox ddlShopBasedNegativeInvSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopBasedNegativeInvSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopBasedNegativeInvSTR = value;
		}
	}

	internal virtual TextBox txtShopEmployeeRegNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmployeeRegNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmployeeRegNumber = value;
		}
	}

	internal virtual TextBox txtShopEmployeePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmployeePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmployeePhone = value;
		}
	}

	internal virtual TextBox txtShopEmployeeEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShopEmployeeEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShopEmployeeEmail = value;
		}
	}

	internal virtual Label lblEmployeeRegNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeRegNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeRegNumber = value;
		}
	}

	internal virtual Label lblEmployeePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeePhone = value;
		}
	}

	internal virtual Label lblEmployeeEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEmployeeEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEmployeeEmail = value;
		}
	}

	internal virtual ComboBox cmbSettingType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSettingType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSettingType = value;
		}
	}

	internal virtual Label Label57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label57 = value;
		}
	}

	internal virtual LinkLabel lnkANum
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkANum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkANum_LinkClicked;
			if (_lnkANum != null)
			{
				_lnkANum.LinkClicked -= value2;
			}
			_lnkANum = value;
			if (_lnkANum != null)
			{
				_lnkANum.LinkClicked += value2;
			}
		}
	}

	internal virtual CheckBox chkInActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInActive = value;
		}
	}

	internal virtual CheckBox chkRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkRFID = value;
		}
	}

	internal virtual Button btnSyncRFIDData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSyncRFIDData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnSyncRFIDData = value;
		}
	}

	internal virtual GroupBox GrpRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpRetail = value;
		}
	}

	internal virtual RadioButton rdoptional
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoptional;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoptional = value;
		}
	}

	internal virtual RadioButton Mandatory
	{
		[DebuggerNonUserCode]
		get
		{
			return _Mandatory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Mandatory = value;
		}
	}

	internal virtual CheckBox chkRetailToursim
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRetailToursim;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRetailToursim_CheckedChanged;
			if (_chkRetailToursim != null)
			{
				_chkRetailToursim.CheckedChanged -= value2;
			}
			_chkRetailToursim = value;
			if (_chkRetailToursim != null)
			{
				_chkRetailToursim.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblSPCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSPCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSPCommission = value;
		}
	}

	internal virtual TextBox txtSPCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSPCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSPCommission_TextChanged;
			if (_txtSPCommission != null)
			{
				_txtSPCommission.TextChanged -= value2;
			}
			_txtSPCommission = value;
			if (_txtSPCommission != null)
			{
				_txtSPCommission.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblCommissionType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCommissionType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCommissionType = value;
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
			_btnReports = value;
		}
	}

	internal virtual ToolStripMenuItem btnCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreditCard_Click;
			if (_btnCreditCard != null)
			{
				_btnCreditCard.Click -= value2;
			}
			_btnCreditCard = value;
			if (_btnCreditCard != null)
			{
				_btnCreditCard.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnAccountHead
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAccountHead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAccountHead_Click;
			if (_btnAccountHead != null)
			{
				_btnAccountHead.Click -= value2;
			}
			_btnAccountHead = value;
			if (_btnAccountHead != null)
			{
				_btnAccountHead.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnEmpType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmpType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEmpType_Click;
			if (_btnEmpType != null)
			{
				_btnEmpType.Click -= value2;
			}
			_btnEmpType = value;
			if (_btnEmpType != null)
			{
				_btnEmpType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCity_Click;
			if (_btnCity != null)
			{
				_btnCity.Click -= value2;
			}
			_btnCity = value;
			if (_btnCity != null)
			{
				_btnCity.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnSysConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSysConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSysConfig_Click;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click -= value2;
			}
			_btnSysConfig = value;
			if (_btnSysConfig != null)
			{
				_btnSysConfig.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox21 = value;
		}
	}

	internal virtual CheckBox chkSaleTaxOnCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaleTaxOnCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaleTaxOnCard_CheckedChanged;
			if (_chkSaleTaxOnCard != null)
			{
				_chkSaleTaxOnCard.CheckedChanged -= value2;
			}
			_chkSaleTaxOnCard = value;
			if (_chkSaleTaxOnCard != null)
			{
				_chkSaleTaxOnCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSaleTaxPercentOnCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSaleTaxPercentOnCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_additionaltax_KeyPress;
			if (_txtSaleTaxPercentOnCard != null)
			{
				_txtSaleTaxPercentOnCard.KeyPress -= value2;
			}
			_txtSaleTaxPercentOnCard = value;
			if (_txtSaleTaxPercentOnCard != null)
			{
				_txtSaleTaxPercentOnCard.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label58
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label58 = value;
		}
	}

	internal virtual CheckBox ChkSalespersonCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkSalespersonCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkSalespersonCommission = value;
		}
	}

	internal virtual CheckBox chkPrintCustomersInfoOnSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintCustomersInfoOnSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintCustomersInfoOnSale = value;
		}
	}

	internal virtual Label Label59
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label59 = value;
		}
	}

	internal virtual TextBox txtTaxInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTaxInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTaxInfo = value;
		}
	}

	internal virtual CheckBox EnableFBRIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _EnableFBRIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_EnableFBRIntegration = value;
		}
	}

	internal virtual GroupBox FBRPOSServiceGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _FBRPOSServiceGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FBRPOSServiceGroupBox = value;
		}
	}

	internal virtual GridEX GridEX2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX2 = value;
		}
	}

	internal virtual Label Label60
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label60 = value;
		}
	}

	internal virtual ComboBox FBRPOSServiceFeeItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _FBRPOSServiceFeeItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FBRPOSServiceFeeItem_SelectedValueChanged;
			if (_FBRPOSServiceFeeItem != null)
			{
				_FBRPOSServiceFeeItem.SelectedValueChanged -= value2;
			}
			_FBRPOSServiceFeeItem = value;
			if (_FBRPOSServiceFeeItem != null)
			{
				_FBRPOSServiceFeeItem.SelectedValueChanged += value2;
			}
		}
	}

	internal virtual Label lblFBRStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFBRStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFBRStartDate = value;
		}
	}

	internal virtual TextBox txtStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStartDate = value;
		}
	}

	internal virtual TextBox txtMerchantStoreId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMerchantStoreId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMerchantStoreId = value;
		}
	}

	internal virtual Label Label61
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label61 = value;
		}
	}

	internal virtual Button MapSupplierGLAccount
	{
		[DebuggerNonUserCode]
		get
		{
			return _MapSupplierGLAccount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = MapSupplierGLAccount_Click;
			if (_MapSupplierGLAccount != null)
			{
				_MapSupplierGLAccount.Click -= value2;
			}
			_MapSupplierGLAccount = value;
			if (_MapSupplierGLAccount != null)
			{
				_MapSupplierGLAccount.Click += value2;
			}
		}
	}

	internal virtual TextBox txtAllowedTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAllowedTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtAllowedTab_KeyPress;
			if (_txtAllowedTab != null)
			{
				_txtAllowedTab.KeyPress -= value2;
			}
			_txtAllowedTab = value;
			if (_txtAllowedTab != null)
			{
				_txtAllowedTab.KeyPress += value2;
			}
		}
	}

	internal virtual Label Label62
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label62 = value;
		}
	}

	public frmDefShop()
	{
		base.Activated += frmDefShop_Activated;
		base.Load += frmDefShop_Load;
		base.KeyDown += frmDefShop_KeyDown;
		base.FormClosing += frmDefShop_FormClosing;
		__ENCAddToList(this);
		mblnIsReplecatedShop = false;
		mintColIndexInSharingGrid = 0;
		mstrLineItemsList = "0";
		DataLogEntry = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		EmployeeTabMode = string.Empty;
		ShopInActiveStatus = 0;
		RFIDDBValue = false;
		mfrmSupplierAccountMapping = new frmSupplierAccountMapping();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDefShop));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabShop = new System.Windows.Forms.TabControl();
		this.TabPgShop = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkIntegratedWithGL = new System.Windows.Forms.CheckBox();
		this.grpGLCompany = new System.Windows.Forms.GroupBox();
		this.lblCompany = new System.Windows.Forms.Label();
		this.ddlGLCompany = new System.Windows.Forms.ComboBox();
		this.txtGLShop = new System.Windows.Forms.TextBox();
		this.lblGLShopAc = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkSalespersonCommission = new System.Windows.Forms.CheckBox();
		this.GroupBox21 = new System.Windows.Forms.GroupBox();
		this.chkSaleTaxOnCard = new System.Windows.Forms.CheckBox();
		this.txtSaleTaxPercentOnCard = new System.Windows.Forms.TextBox();
		this.Label58 = new System.Windows.Forms.Label();
		this.chkShowTagPrice = new System.Windows.Forms.CheckBox();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.ddlAdditionalSaleTaxFormula = new System.Windows.Forms.ComboBox();
		this.Label45 = new System.Windows.Forms.Label();
		this.txt_AdditionalSaleTax = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.lbl_percent = new System.Windows.Forms.Label();
		this.chkDiscountTAGPrice = new System.Windows.Forms.CheckBox();
		this.chkSubtractMarketingDiscount = new System.Windows.Forms.CheckBox();
		this.chkSubtractAdjustmentDiscount = new System.Windows.Forms.CheckBox();
		this.chkSubtractCustomerDiscount = new System.Windows.Forms.CheckBox();
		this.chkSubtractUnitDiscount = new System.Windows.Forms.CheckBox();
		this.ddlPriceIncludesVAT = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ddlVATType = new System.Windows.Forms.ComboBox();
		this.txtVATPercentage = new System.Windows.Forms.TextBox();
		this.uichkShopBasedVAT = new System.Windows.Forms.CheckBox();
		this.lblVatperc = new System.Windows.Forms.Label();
		this.grpMemberShopPrefix = new System.Windows.Forms.GroupBox();
		this.lblMemberShopPrefix = new System.Windows.Forms.Label();
		this.txtShopMembershipCode = new System.Windows.Forms.TextBox();
		this.grpOwnership = new System.Windows.Forms.GroupBox();
		this.optFranchised = new System.Windows.Forms.RadioButton();
		this.optCompanyOwned = new System.Windows.Forms.RadioButton();
		this.grpMisc = new System.Windows.Forms.GroupBox();
		this.grp_CustomerDisplay = new System.Windows.Forms.GroupBox();
		this.txt_Poldisplay2 = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.txt_Poldisplay1 = new System.Windows.Forms.TextBox();
		this.lbl_Poldisplay = new System.Windows.Forms.Label();
		this.txtGLPhyAuditExpense = new Candela.uiCtrlGLAccount();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblPhyAuditExpAc = new System.Windows.Forms.Label();
		this.chkRestaurant = new System.Windows.Forms.CheckBox();
		this.chkEnableMemberCardSecurity = new System.Windows.Forms.CheckBox();
		this.chkIsWebShop = new System.Windows.Forms.CheckBox();
		this.chkAllowShopAutoClosing = new System.Windows.Forms.CheckBox();
		this.chkAllowWholeSales = new System.Windows.Forms.CheckBox();
		this.chkNewItemInSTR = new System.Windows.Forms.CheckBox();
		this.chkPhyAuditImplementation = new System.Windows.Forms.CheckBox();
		this.grpGLAccounts = new System.Windows.Forms.GroupBox();
		this.MapSupplierGLAccount = new System.Windows.Forms.Button();
		this.lblGLCCardRecAccText = new System.Windows.Forms.Label();
		this.lblGLCOGSAccText = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtGLCrCardReceived = new Candela.uiCtrlGLAccount();
		this.txtGLCOGS = new Candela.uiCtrlGLAccount();
		this.txtGLCashInHand = new Candela.uiCtrlGLAccount();
		this.txtGLExpense = new Candela.uiCtrlGLAccount();
		this.txtGLSale = new Candela.uiCtrlGLAccount();
		this.lblCRCardRecvAc = new System.Windows.Forms.Label();
		this.lblGLCOGSAc = new System.Windows.Forms.Label();
		this.lblCashInHandAc = new System.Windows.Forms.Label();
		this.lblGLExpAc = new System.Windows.Forms.Label();
		this.lblGLSaleAc = new System.Windows.Forms.Label();
		this.dtpShopClosingDate = new System.Windows.Forms.DateTimePicker();
		this.grpInvoiceOptions = new System.Windows.Forms.GroupBox();
		this.chkDisableDataSync = new System.Windows.Forms.CheckBox();
		this.btnMakeShopNRepl = new System.Windows.Forms.Button();
		this.Label10 = new System.Windows.Forms.Label();
		this.chkSaleTaxApplicable = new System.Windows.Forms.CheckBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtMins = new System.Windows.Forms.NumericUpDown();
		this.chkPrintNTNNo = new System.Windows.Forms.CheckBox();
		this.chkPrintSTNNo = new System.Windows.Forms.CheckBox();
		this.lblIncomeTaxRate = new System.Windows.Forms.Label();
		this.txtITPercentage = new System.Windows.Forms.TextBox();
		this.lblSaleTaxRate = new System.Windows.Forms.Label();
		this.Label59 = new System.Windows.Forms.Label();
		this.lblNTNNo = new System.Windows.Forms.Label();
		this.txtSTPercentage = new System.Windows.Forms.TextBox();
		this.txtTaxInfo = new System.Windows.Forms.TextBox();
		this.txtNTNNo = new System.Windows.Forms.TextBox();
		this.txtSTNNo = new System.Windows.Forms.TextBox();
		this.lblSaleTaxNo = new System.Windows.Forms.Label();
		this.grpShopDefinition = new System.Windows.Forms.GroupBox();
		this.btnSyncRFIDData = new System.Windows.Forms.Button();
		this.chkRFID = new System.Windows.Forms.CheckBox();
		this.chkInActive = new System.Windows.Forms.CheckBox();
		this.cmbSettingType = new System.Windows.Forms.ComboBox();
		this.Label57 = new System.Windows.Forms.Label();
		this.Label47 = new System.Windows.Forms.Label();
		this.txtIndustryCode = new System.Windows.Forms.TextBox();
		this.ddlHoldInvoiceRestriction = new System.Windows.Forms.ComboBox();
		this.lblHoldInvoiceRestriction = new System.Windows.Forms.Label();
		this.ddlEmpAttndnce = new System.Windows.Forms.ComboBox();
		this.lblEmpAttndnce = new System.Windows.Forms.Label();
		this.lblShopCurrency = new System.Windows.Forms.Label();
		this.lblPhone1 = new System.Windows.Forms.Label();
		this.ddlShopCurrency = new System.Windows.Forms.ComboBox();
		this.lblOpeningDate = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.lblPhone2 = new System.Windows.Forms.Label();
		this.lblEmail = new System.Windows.Forms.Label();
		this.lblGroup = new System.Windows.Forms.Label();
		this.lblPriority = new System.Windows.Forms.Label();
		this.lblCity = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtShopComments = new System.Windows.Forms.TextBox();
		this.txtShopPhone2 = new System.Windows.Forms.TextBox();
		this.txtShopPhone1 = new System.Windows.Forms.TextBox();
		this.txtShopEmail = new System.Windows.Forms.TextBox();
		this.dtpShopOpeningDate = new System.Windows.Forms.DateTimePicker();
		this.ddlShopType = new System.Windows.Forms.ComboBox();
		this.ddlShopGroup = new System.Windows.Forms.ComboBox();
		this.ddlShopPriority = new System.Windows.Forms.ComboBox();
		this.ddlShopCity = new System.Windows.Forms.ComboBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.txtShopSortOrder = new System.Windows.Forms.TextBox();
		this.txtShopCode = new System.Windows.Forms.TextBox();
		this.txtShopName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.TabPgShopEmployees = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdShopEmployees = new Janus.Windows.GridEX.GridEX();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.lblCommissionType = new System.Windows.Forms.Label();
		this.lblSPCommission = new System.Windows.Forms.Label();
		this.txtSPCommission = new System.Windows.Forms.TextBox();
		this.lnkANum = new System.Windows.Forms.LinkLabel();
		this.txtShopEmployeeRegNumber = new System.Windows.Forms.TextBox();
		this.txtShopEmployeePhone = new System.Windows.Forms.TextBox();
		this.txtShopEmployeeEmail = new System.Windows.Forms.TextBox();
		this.lblEmployeeRegNumber = new System.Windows.Forms.Label();
		this.lblEmployeePhone = new System.Windows.Forms.Label();
		this.lblEmployeeEmail = new System.Windows.Forms.Label();
		this.lblEmployeeEndDate = new System.Windows.Forms.Label();
		this.lblEmployeeStartDate = new System.Windows.Forms.Label();
		this.chkSetAsSalesPerson = new System.Windows.Forms.CheckBox();
		this.dtpEmployeeEndDate = new System.Windows.Forms.DateTimePicker();
		this.dtpEmployeeStartDate = new System.Windows.Forms.DateTimePicker();
		this.txtEmployeeSalary = new System.Windows.Forms.TextBox();
		this.cmbUser = new System.Windows.Forms.ComboBox();
		this.ddlEmployeeType = new System.Windows.Forms.ComboBox();
		this.lblShopInfo1 = new System.Windows.Forms.Label();
		this.lblEmployeeSalary = new System.Windows.Forms.Label();
		this.lblEmployeeCode = new System.Windows.Forms.Label();
		this.lblEmployeeName = new System.Windows.Forms.Label();
		this.txtShopEmployeeCode = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtShopEmployeeName = new System.Windows.Forms.TextBox();
		this.lblEmployeeType = new System.Windows.Forms.Label();
		this.TabPgShopAccounts = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.grdShopAccounts = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.lblShopInfo2 = new System.Windows.Forms.Label();
		this.TabPgFranchiseDiscount = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtSaleMarktHO = new System.Windows.Forms.TextBox();
		this.txtAdjDiscntHO = new System.Windows.Forms.TextBox();
		this.txtSalesPrdctsHO = new System.Windows.Forms.TextBox();
		this.txtrglesalesHO = new System.Windows.Forms.TextBox();
		this.txtAdjDiscntShop = new System.Windows.Forms.TextBox();
		this.txtSaleMarktShop = new System.Windows.Forms.TextBox();
		this.txtSalesPrdctsShop = new System.Windows.Forms.TextBox();
		this.txtRglrSalesShop = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.lstLineItem = new System.Windows.Forms.ListBox();
		this.chkShowHistory = new System.Windows.Forms.CheckBox();
		this.grdFranchiseDiscounts = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.lblShopInfo3 = new System.Windows.Forms.Label();
		this.TabPgShopCreditCard = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grdShopCreditCards = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.lblShopInfo4 = new System.Windows.Forms.Label();
		this.TabPgShopLineItems = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grdShopLineItms = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar6 = new Candela.uiCtrlGridBar();
		this.lblShopInfo6 = new System.Windows.Forms.Label();
		this.TabPgShopArea = new System.Windows.Forms.TabPage();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.Label44 = new System.Windows.Forms.Label();
		this.txtShopMaxValue = new System.Windows.Forms.TextBox();
		this.Label43 = new System.Windows.Forms.Label();
		this.txtShopMaxQuantity = new System.Windows.Forms.TextBox();
		this.chkForCompleteShop = new System.Windows.Forms.CheckBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.grdShopArea = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar7 = new Candela.uiCtrlGridBar();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this.TextBox6 = new System.Windows.Forms.TextBox();
		this.TextBox7 = new System.Windows.Forms.TextBox();
		this.TextBox8 = new System.Windows.Forms.TextBox();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label40 = new System.Windows.Forms.Label();
		this.Label41 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.lstLineItemArea = new System.Windows.Forms.ListBox();
		this.lblShopInfo7 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.txtShopArea = new System.Windows.Forms.TextBox();
		this.TabPgAllShopList = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.GrdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lblShopInfo5 = new System.Windows.Forms.Label();
		this.TabMisc = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.txtAllowedTab = new System.Windows.Forms.TextBox();
		this.Label62 = new System.Windows.Forms.Label();
		this.txtMerchantStoreId = new System.Windows.Forms.TextBox();
		this.lblFBRStartDate = new System.Windows.Forms.Label();
		this.txtStartDate = new System.Windows.Forms.TextBox();
		this.Label61 = new System.Windows.Forms.Label();
		this.FBRPOSServiceGroupBox = new System.Windows.Forms.GroupBox();
		this.GridEX2 = new Janus.Windows.GridEX.GridEX();
		this.Label60 = new System.Windows.Forms.Label();
		this.FBRPOSServiceFeeItem = new System.Windows.Forms.ComboBox();
		this.EnableFBRIntegration = new System.Windows.Forms.CheckBox();
		this.chkPrintCustomersInfoOnSale = new System.Windows.Forms.CheckBox();
		this.GrpRetail = new System.Windows.Forms.GroupBox();
		this.rdoptional = new System.Windows.Forms.RadioButton();
		this.Mandatory = new System.Windows.Forms.RadioButton();
		this.chkRetailToursim = new System.Windows.Forms.CheckBox();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.lblNegativeInventorySTR = new System.Windows.Forms.Label();
		this.ddlShopBasedNegativeInvSTR = new System.Windows.Forms.ComboBox();
		this.GroupBox46 = new System.Windows.Forms.GroupBox();
		this.btnBrowsePrescriptionPath = new System.Windows.Forms.Button();
		this.txtPrescriptionPath = new System.Windows.Forms.TextBox();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.Label56 = new System.Windows.Forms.Label();
		this.cmbConsumptionLevel = new System.Windows.Forms.ComboBox();
		this.grpbxShopInvoiceFooter = new System.Windows.Forms.GroupBox();
		this.txtShopInvoiceFooter = new System.Windows.Forms.TextBox();
		this.chkbxShopInvoiceFooter = new System.Windows.Forms.CheckBox();
		this.grpNegativeInventory = new System.Windows.Forms.GroupBox();
		this.grdCustomizeLineItems = new Janus.Windows.GridEX.GridEX();
		this.lblNegativeInventory = new System.Windows.Forms.Label();
		this.lnklblCustomizeLineItems = new System.Windows.Forms.LinkLabel();
		this.ddlShopBasedNegativeInv = new System.Windows.Forms.ComboBox();
		this.grpOneLoadConfig = new System.Windows.Forms.GroupBox();
		this.btnOLUserValidity = new System.Windows.Forms.Button();
		this.OneLoadPass = new System.Windows.Forms.Label();
		this.txtOneLoadPass = new System.Windows.Forms.TextBox();
		this.lblOneLoadUserName = new System.Windows.Forms.Label();
		this.TxtOneLoadUserName = new System.Windows.Forms.TextBox();
		this.grpEmailServer = new System.Windows.Forms.GroupBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblUserName = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.chkSSL = new System.Windows.Forms.CheckBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.txtMailServer = new System.Windows.Forms.TextBox();
		this.lblShopInfo8 = new System.Windows.Forms.Label();
		this.Misc = new System.Windows.Forms.GroupBox();
		this.Label46 = new System.Windows.Forms.Label();
		this.txtShopWindowPass = new System.Windows.Forms.TextBox();
		this.lblShopWindowUserName = new System.Windows.Forms.Label();
		this.lblShopCandelaPath = new System.Windows.Forms.Label();
		this.txtshopIP = new System.Windows.Forms.TextBox();
		this.txtShopCandelaPath = new System.Windows.Forms.TextBox();
		this.lblShopIPAddress = new System.Windows.Forms.Label();
		this.lblShopSQLInstName = new System.Windows.Forms.Label();
		this.txtShopWindowuser = new System.Windows.Forms.TextBox();
		this.txtSQLInstnc = new System.Windows.Forms.TextBox();
		this.TabPgAtrrDisc = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.Label48 = new System.Windows.Forms.Label();
		this.Label49 = new System.Windows.Forms.Label();
		this.Label50 = new System.Windows.Forms.Label();
		this.Label51 = new System.Windows.Forms.Label();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.TextBox10 = new System.Windows.Forms.TextBox();
		this.TextBox11 = new System.Windows.Forms.TextBox();
		this.TextBox12 = new System.Windows.Forms.TextBox();
		this.TextBox13 = new System.Windows.Forms.TextBox();
		this.TextBox14 = new System.Windows.Forms.TextBox();
		this.TextBox15 = new System.Windows.Forms.TextBox();
		this.TextBox16 = new System.Windows.Forms.TextBox();
		this.Label52 = new System.Windows.Forms.Label();
		this.Label53 = new System.Windows.Forms.Label();
		this.Label54 = new System.Windows.Forms.Label();
		this.Label55 = new System.Windows.Forms.Label();
		this.lstAttr = new System.Windows.Forms.ListBox();
		this.chkshowHistoryAttrDisc = new System.Windows.Forms.CheckBox();
		this.grdAttrDisc = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar8 = new Candela.uiCtrlGridBar();
		this.lblShopInfoAtrrDisc = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.TextBox25 = new System.Windows.Forms.TextBox();
		this.TextBox26 = new System.Windows.Forms.TextBox();
		this.TextBox27 = new System.Windows.Forms.TextBox();
		this.TextBox28 = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.lvlPriod = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.lblSTRate = new System.Windows.Forms.Label();
		this.chkSaleTax = new System.Windows.Forms.CheckBox();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this.opttemp = new System.Windows.Forms.RadioButton();
		this.CheckBox5 = new System.Windows.Forms.CheckBox();
		this.CheckBox7 = new System.Windows.Forms.CheckBox();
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
		this.pnlButtonBar = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCreditCard = new System.Windows.Forms.ToolStripMenuItem();
		this.btnAccountHead = new System.Windows.Forms.ToolStripMenuItem();
		this.btnEmpType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCity = new System.Windows.Forms.ToolStripMenuItem();
		this.btnSysConfig = new System.Windows.Forms.ToolStripMenuItem();
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
		this.TabShop.SuspendLayout();
		this.TabPgShop.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpGLCompany.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox21.SuspendLayout();
		this.GroupBox16.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpMemberShopPrefix.SuspendLayout();
		this.grpOwnership.SuspendLayout();
		this.grpMisc.SuspendLayout();
		this.grp_CustomerDisplay.SuspendLayout();
		this.grpGLAccounts.SuspendLayout();
		this.grpInvoiceOptions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMins).BeginInit();
		this.grpShopDefinition.SuspendLayout();
		this.TabPgShopEmployees.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopEmployees).BeginInit();
		this.GroupBox7.SuspendLayout();
		this.TabPgShopAccounts.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopAccounts).BeginInit();
		this.TabPgFranchiseDiscount.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdFranchiseDiscounts).BeginInit();
		this.TabPgShopCreditCard.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopCreditCards).BeginInit();
		this.TabPgShopLineItems.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopLineItms).BeginInit();
		this.TabPgShopArea.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopArea).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.TabPgAllShopList.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).BeginInit();
		this.TabMisc.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.FBRPOSServiceGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).BeginInit();
		this.GrpRetail.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox46.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.grpbxShopInvoiceFooter.SuspendLayout();
		this.grpNegativeInventory.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomizeLineItems).BeginInit();
		this.grpOneLoadConfig.SuspendLayout();
		this.grpEmailServer.SuspendLayout();
		this.Misc.SuspendLayout();
		this.TabPgAtrrDisc.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAttrDisc).BeginInit();
		this.pnlButtonBar.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.SuspendLayout();
		this.TabShop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabShop.Controls.Add(this.TabPgShop);
		this.TabShop.Controls.Add(this.TabPgShopEmployees);
		this.TabShop.Controls.Add(this.TabPgShopAccounts);
		this.TabShop.Controls.Add(this.TabPgFranchiseDiscount);
		this.TabShop.Controls.Add(this.TabPgShopCreditCard);
		this.TabShop.Controls.Add(this.TabPgShopLineItems);
		this.TabShop.Controls.Add(this.TabPgShopArea);
		this.TabShop.Controls.Add(this.TabPgAllShopList);
		this.TabShop.Controls.Add(this.TabMisc);
		this.TabShop.Controls.Add(this.TabPgAtrrDisc);
		System.Windows.Forms.TabControl tabShop = this.TabShop;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabShop.Location = location;
		System.Windows.Forms.TabControl tabShop2 = this.TabShop;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShop2.Margin = margin;
		this.TabShop.Name = "TabShop";
		System.Windows.Forms.TabControl tabShop3 = this.TabShop;
		location = new System.Drawing.Point(0, 0);
		tabShop3.Padding = location;
		this.TabShop.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShop4 = this.TabShop;
		System.Drawing.Size size = new System.Drawing.Size(1028, 586);
		tabShop4.Size = size;
		this.TabShop.TabIndex = 1;
		this.TabShop.Tag = "";
		this.TabPgShop.Controls.Add(this.GroupBox6);
		this.TabPgShop.Controls.Add(this.grpGLCompany);
		this.TabPgShop.Controls.Add(this.GroupBox2);
		this.TabPgShop.Controls.Add(this.grpMemberShopPrefix);
		this.TabPgShop.Controls.Add(this.grpOwnership);
		this.TabPgShop.Controls.Add(this.grpMisc);
		this.TabPgShop.Controls.Add(this.grpGLAccounts);
		this.TabPgShop.Controls.Add(this.Label2);
		this.TabPgShop.Controls.Add(this.grpInvoiceOptions);
		this.TabPgShop.Controls.Add(this.grpShopDefinition);
		System.Windows.Forms.TabPage tabPgShop = this.TabPgShop;
		location = new System.Drawing.Point(4, 22);
		tabPgShop.Location = location;
		this.TabPgShop.Name = "TabPgShop";
		System.Windows.Forms.TabPage tabPgShop2 = this.TabPgShop;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShop2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShop3 = this.TabPgShop;
		size = new System.Drawing.Size(1020, 560);
		tabPgShop3.Size = size;
		this.TabPgShop.TabIndex = 0;
		this.TabPgShop.Text = "Definition";
		this.TabPgShop.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkIntegratedWithGL);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(517, 359);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(132, 32);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 21;
		this.GroupBox6.TabStop = false;
		this.chkIntegratedWithGL.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIntegratedWithGL;
		location = new System.Drawing.Point(5, 11);
		checkBox.Location = location;
		this.chkIntegratedWithGL.Name = "chkIntegratedWithGL";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIntegratedWithGL;
		size = new System.Drawing.Size(125, 18);
		checkBox2.Size = size;
		this.chkIntegratedWithGL.TabIndex = 5;
		this.chkIntegratedWithGL.Text = "GL Integration";
		this.chkIntegratedWithGL.UseVisualStyleBackColor = true;
		this.grpGLCompany.Controls.Add(this.lblCompany);
		this.grpGLCompany.Controls.Add(this.ddlGLCompany);
		this.grpGLCompany.Controls.Add(this.txtGLShop);
		this.grpGLCompany.Controls.Add(this.lblGLShopAc);
		this.grpGLCompany.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpGLCompany;
		location = new System.Drawing.Point(654, 357);
		groupBox3.Location = location;
		this.grpGLCompany.Name = "grpGLCompany";
		System.Windows.Forms.GroupBox groupBox4 = this.grpGLCompany;
		size = new System.Drawing.Size(354, 34);
		groupBox4.Size = size;
		this.grpGLCompany.TabIndex = 20;
		this.grpGLCompany.TabStop = false;
		System.Windows.Forms.Label label = this.lblCompany;
		location = new System.Drawing.Point(5, 14);
		label.Location = location;
		this.lblCompany.Name = "lblCompany";
		System.Windows.Forms.Label label2 = this.lblCompany;
		size = new System.Drawing.Size(69, 15);
		label2.Size = size;
		this.lblCompany.TabIndex = 22;
		this.lblCompany.Text = "GL Company";
		this.ddlGLCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlGLCompany.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlGLCompany;
		location = new System.Drawing.Point(77, 10);
		comboBox.Location = location;
		this.ddlGLCompany.Name = "ddlGLCompany";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlGLCompany;
		size = new System.Drawing.Size(134, 21);
		comboBox2.Size = size;
		this.ddlGLCompany.TabIndex = 21;
		this.ddlGLCompany.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox = this.txtGLShop;
		location = new System.Drawing.Point(304, 12);
		textBox.Location = location;
		this.txtGLShop.MaxLength = 3;
		this.txtGLShop.Name = "txtGLShop";
		System.Windows.Forms.TextBox textBox2 = this.txtGLShop;
		size = new System.Drawing.Size(43, 20);
		textBox2.Size = size;
		this.txtGLShop.TabIndex = 13;
		this.txtGLShop.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblGLShopAc;
		location = new System.Drawing.Point(217, 15);
		label3.Location = location;
		this.lblGLShopAc.Name = "lblGLShopAc";
		System.Windows.Forms.Label label4 = this.lblGLShopAc;
		size = new System.Drawing.Size(83, 15);
		label4.Size = size;
		this.lblGLShopAc.TabIndex = 12;
		this.lblGLShopAc.Text = "GL Shop";
		this.GroupBox2.Controls.Add(this.ChkSalespersonCommission);
		this.GroupBox2.Controls.Add(this.GroupBox21);
		this.GroupBox2.Controls.Add(this.chkShowTagPrice);
		this.GroupBox2.Controls.Add(this.GroupBox16);
		this.GroupBox2.Controls.Add(this.chkDiscountTAGPrice);
		this.GroupBox2.Controls.Add(this.chkSubtractMarketingDiscount);
		this.GroupBox2.Controls.Add(this.chkSubtractAdjustmentDiscount);
		this.GroupBox2.Controls.Add(this.chkSubtractCustomerDiscount);
		this.GroupBox2.Controls.Add(this.chkSubtractUnitDiscount);
		this.GroupBox2.Controls.Add(this.ddlPriceIncludesVAT);
		this.GroupBox2.Controls.Add(this.Label12);
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.GroupBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(515, 165);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(494, 196);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.ChkSalespersonCommission.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ChkSalespersonCommission.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox chkSalespersonCommission = this.ChkSalespersonCommission;
		location = new System.Drawing.Point(6, 171);
		chkSalespersonCommission.Location = location;
		this.ChkSalespersonCommission.Name = "ChkSalespersonCommission";
		System.Windows.Forms.CheckBox chkSalespersonCommission2 = this.ChkSalespersonCommission;
		size = new System.Drawing.Size(269, 17);
		chkSalespersonCommission2.Size = size;
		this.ChkSalespersonCommission.TabIndex = 152;
		this.ChkSalespersonCommission.Tag = "EnableSalespersonCommissiononNetSale";
		this.ChkSalespersonCommission.Text = "Enable Salesperson Commission on Net Sale";
		this.ChkSalespersonCommission.UseVisualStyleBackColor = true;
		this.GroupBox21.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox21.Controls.Add(this.chkSaleTaxOnCard);
		this.GroupBox21.Controls.Add(this.txtSaleTaxPercentOnCard);
		this.GroupBox21.Controls.Add(this.Label58);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox21;
		location = new System.Drawing.Point(281, 152);
		groupBox7.Location = location;
		this.GroupBox21.Name = "GroupBox21";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox21;
		size = new System.Drawing.Size(209, 43);
		groupBox8.Size = size;
		this.GroupBox21.TabIndex = 31;
		this.GroupBox21.TabStop = false;
		this.GroupBox21.Text = "Sale Tax on Card's Payment";
		this.chkSaleTaxOnCard.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkSaleTaxOnCard;
		location = new System.Drawing.Point(192, 1);
		checkBox3.Location = location;
		this.chkSaleTaxOnCard.Name = "chkSaleTaxOnCard";
		System.Windows.Forms.CheckBox checkBox4 = this.chkSaleTaxOnCard;
		size = new System.Drawing.Size(15, 14);
		checkBox4.Size = size;
		this.chkSaleTaxOnCard.TabIndex = 0;
		this.chkSaleTaxOnCard.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtSaleTaxPercentOnCard;
		location = new System.Drawing.Point(6, 17);
		textBox3.Location = location;
		this.txtSaleTaxPercentOnCard.Name = "txtSaleTaxPercentOnCard";
		System.Windows.Forms.TextBox textBox4 = this.txtSaleTaxPercentOnCard;
		size = new System.Drawing.Size(178, 21);
		textBox4.Size = size;
		this.txtSaleTaxPercentOnCard.TabIndex = 33;
		this.txtSaleTaxPercentOnCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label58.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label58;
		location = new System.Drawing.Point(190, 21);
		label5.Location = location;
		this.Label58.Name = "Label58";
		System.Windows.Forms.Label label6 = this.Label58;
		size = new System.Drawing.Size(19, 13);
		label6.Size = size;
		this.Label58.TabIndex = 32;
		this.Label58.Text = "%";
		this.chkShowTagPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkShowTagPrice.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.chkShowTagPrice;
		location = new System.Drawing.Point(300, 83);
		checkBox5.Location = location;
		this.chkShowTagPrice.Name = "chkShowTagPrice";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShowTagPrice;
		size = new System.Drawing.Size(188, 17);
		checkBox6.Size = size;
		this.chkShowTagPrice.TabIndex = 30;
		this.chkShowTagPrice.Text = "Sow Tag Price";
		this.chkShowTagPrice.UseVisualStyleBackColor = true;
		this.GroupBox16.Controls.Add(this.ddlAdditionalSaleTaxFormula);
		this.GroupBox16.Controls.Add(this.Label45);
		this.GroupBox16.Controls.Add(this.txt_AdditionalSaleTax);
		this.GroupBox16.Controls.Add(this.Label14);
		this.GroupBox16.Controls.Add(this.lbl_percent);
		this.GroupBox16.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox16;
		location = new System.Drawing.Point(6, 104);
		groupBox9.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox16;
		size = new System.Drawing.Size(486, 42);
		groupBox10.Size = size;
		this.GroupBox16.TabIndex = 20;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "Additional Sale Tax";
		this.ddlAdditionalSaleTaxFormula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlAdditionalSaleTaxFormula.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlAdditionalSaleTaxFormula;
		location = new System.Drawing.Point(282, 14);
		comboBox3.Location = location;
		this.ddlAdditionalSaleTaxFormula.Name = "ddlAdditionalSaleTaxFormula";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlAdditionalSaleTaxFormula;
		size = new System.Drawing.Size(193, 21);
		comboBox4.Size = size;
		this.ddlAdditionalSaleTaxFormula.TabIndex = 35;
		this.ddlAdditionalSaleTaxFormula.Tag = "";
		System.Windows.Forms.Label label7 = this.Label45;
		location = new System.Drawing.Point(220, 16);
		label7.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label8 = this.Label45;
		size = new System.Drawing.Size(56, 15);
		label8.Size = size;
		this.Label45.TabIndex = 34;
		this.Label45.Text = "Formula";
		System.Windows.Forms.TextBox textBox5 = this.txt_AdditionalSaleTax;
		location = new System.Drawing.Point(107, 14);
		textBox5.Location = location;
		this.txt_AdditionalSaleTax.Name = "txt_AdditionalSaleTax";
		System.Windows.Forms.TextBox textBox6 = this.txt_AdditionalSaleTax;
		size = new System.Drawing.Size(80, 21);
		textBox6.Size = size;
		this.txt_AdditionalSaleTax.TabIndex = 33;
		this.txt_AdditionalSaleTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.Label14;
		location = new System.Drawing.Point(1, 17);
		label9.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label10 = this.Label14;
		size = new System.Drawing.Size(121, 15);
		label10.Size = size;
		this.Label14.TabIndex = 30;
		this.Label14.Text = "Rate";
		this.lbl_percent.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lbl_percent;
		location = new System.Drawing.Point(193, 17);
		label11.Location = location;
		this.lbl_percent.Name = "lbl_percent";
		System.Windows.Forms.Label label12 = this.lbl_percent;
		size = new System.Drawing.Size(19, 13);
		label12.Size = size;
		this.lbl_percent.TabIndex = 32;
		this.lbl_percent.Text = "%";
		this.chkDiscountTAGPrice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkDiscountTAGPrice.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox7 = this.chkDiscountTAGPrice;
		location = new System.Drawing.Point(300, 90);
		checkBox7.Location = location;
		this.chkDiscountTAGPrice.Name = "chkDiscountTAGPrice";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDiscountTAGPrice;
		size = new System.Drawing.Size(188, 17);
		checkBox8.Size = size;
		this.chkDiscountTAGPrice.TabIndex = 29;
		this.chkDiscountTAGPrice.Text = "Discount from TAG Price";
		this.chkDiscountTAGPrice.UseVisualStyleBackColor = true;
		this.chkDiscountTAGPrice.Visible = false;
		this.chkSubtractMarketingDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkSubtractMarketingDiscount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox9 = this.chkSubtractMarketingDiscount;
		location = new System.Drawing.Point(300, 63);
		checkBox9.Location = location;
		this.chkSubtractMarketingDiscount.Name = "chkSubtractMarketingDiscount";
		System.Windows.Forms.CheckBox checkBox10 = this.chkSubtractMarketingDiscount;
		size = new System.Drawing.Size(188, 17);
		checkBox10.Size = size;
		this.chkSubtractMarketingDiscount.TabIndex = 28;
		this.chkSubtractMarketingDiscount.Text = "Subtract Marketing Discount";
		this.chkSubtractMarketingDiscount.UseVisualStyleBackColor = true;
		this.chkSubtractAdjustmentDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkSubtractAdjustmentDiscount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox11 = this.chkSubtractAdjustmentDiscount;
		location = new System.Drawing.Point(5, 83);
		checkBox11.Location = location;
		this.chkSubtractAdjustmentDiscount.Name = "chkSubtractAdjustmentDiscount";
		System.Windows.Forms.CheckBox checkBox12 = this.chkSubtractAdjustmentDiscount;
		size = new System.Drawing.Size(289, 17);
		checkBox12.Size = size;
		this.chkSubtractAdjustmentDiscount.TabIndex = 27;
		this.chkSubtractAdjustmentDiscount.Text = "Subtract Adjustment Discount";
		this.chkSubtractAdjustmentDiscount.UseVisualStyleBackColor = true;
		this.chkSubtractCustomerDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkSubtractCustomerDiscount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox13 = this.chkSubtractCustomerDiscount;
		location = new System.Drawing.Point(300, 43);
		checkBox13.Location = location;
		this.chkSubtractCustomerDiscount.Name = "chkSubtractCustomerDiscount";
		System.Windows.Forms.CheckBox checkBox14 = this.chkSubtractCustomerDiscount;
		size = new System.Drawing.Size(188, 17);
		checkBox14.Size = size;
		this.chkSubtractCustomerDiscount.TabIndex = 26;
		this.chkSubtractCustomerDiscount.Text = "Subtract Customer Discount";
		this.chkSubtractCustomerDiscount.UseVisualStyleBackColor = true;
		this.chkSubtractUnitDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkSubtractUnitDiscount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox15 = this.chkSubtractUnitDiscount;
		location = new System.Drawing.Point(5, 66);
		checkBox15.Location = location;
		this.chkSubtractUnitDiscount.Name = "chkSubtractUnitDiscount";
		System.Windows.Forms.CheckBox checkBox16 = this.chkSubtractUnitDiscount;
		size = new System.Drawing.Size(289, 17);
		checkBox16.Size = size;
		this.chkSubtractUnitDiscount.TabIndex = 25;
		this.chkSubtractUnitDiscount.Text = "Subtract Unit Discount";
		this.chkSubtractUnitDiscount.UseVisualStyleBackColor = true;
		this.ddlPriceIncludesVAT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlPriceIncludesVAT.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlPriceIncludesVAT;
		location = new System.Drawing.Point(113, 42);
		comboBox5.Location = location;
		this.ddlPriceIncludesVAT.Name = "ddlPriceIncludesVAT";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlPriceIncludesVAT;
		size = new System.Drawing.Size(182, 21);
		comboBox6.Size = size;
		this.ddlPriceIncludesVAT.TabIndex = 24;
		this.ddlPriceIncludesVAT.Tag = "IsRequired";
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(6, 44);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(117, 20);
		label14.Size = size;
		this.Label12.TabIndex = 23;
		this.Label12.Text = "Price includes VAT";
		this.GroupBox3.Controls.Add(this.ddlVATType);
		this.GroupBox3.Controls.Add(this.txtVATPercentage);
		this.GroupBox3.Controls.Add(this.uichkShopBasedVAT);
		this.GroupBox3.Controls.Add(this.lblVatperc);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(5, 7);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(486, 33);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 6;
		this.GroupBox3.TabStop = false;
		this.ddlVATType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlVATType.FormattingEnabled = true;
		this.ddlVATType.Items.AddRange(new object[2] { "Percentage", "SLABS" });
		System.Windows.Forms.ComboBox comboBox7 = this.ddlVATType;
		location = new System.Drawing.Point(249, 9);
		comboBox7.Location = location;
		this.ddlVATType.Name = "ddlVATType";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlVATType;
		size = new System.Drawing.Size(93, 21);
		comboBox8.Size = size;
		this.ddlVATType.TabIndex = 23;
		System.Windows.Forms.TextBox textBox7 = this.txtVATPercentage;
		location = new System.Drawing.Point(420, 10);
		textBox7.Location = location;
		this.txtVATPercentage.MaxLength = 5;
		this.txtVATPercentage.Name = "txtVATPercentage";
		System.Windows.Forms.TextBox textBox8 = this.txtVATPercentage;
		size = new System.Drawing.Size(50, 21);
		textBox8.Size = size;
		this.txtVATPercentage.TabIndex = 22;
		this.txtVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.uichkShopBasedVAT.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.uichkShopBasedVAT.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox17 = this.uichkShopBasedVAT;
		location = new System.Drawing.Point(4, 10);
		checkBox17.Location = location;
		this.uichkShopBasedVAT.Name = "uichkShopBasedVAT";
		System.Windows.Forms.CheckBox checkBox18 = this.uichkShopBasedVAT;
		size = new System.Drawing.Size(180, 17);
		checkBox18.Size = size;
		this.uichkShopBasedVAT.TabIndex = 5;
		this.uichkShopBasedVAT.Text = "Shop Based VAT";
		this.uichkShopBasedVAT.UseVisualStyleBackColor = true;
		this.lblVatperc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.lblVatperc;
		location = new System.Drawing.Point(365, 13);
		label15.Location = location;
		this.lblVatperc.Name = "lblVatperc";
		System.Windows.Forms.Label label16 = this.lblVatperc;
		size = new System.Drawing.Size(50, 15);
		label16.Size = size;
		this.lblVatperc.TabIndex = 20;
		this.lblVatperc.Text = "VAT %";
		this.grpMemberShopPrefix.Controls.Add(this.lblMemberShopPrefix);
		this.grpMemberShopPrefix.Controls.Add(this.txtShopMembershipCode);
		this.grpMemberShopPrefix.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.grpMemberShopPrefix;
		location = new System.Drawing.Point(513, 6);
		groupBox13.Location = location;
		this.grpMemberShopPrefix.Name = "grpMemberShopPrefix";
		System.Windows.Forms.GroupBox groupBox14 = this.grpMemberShopPrefix;
		size = new System.Drawing.Size(200, 36);
		groupBox14.Size = size;
		this.grpMemberShopPrefix.TabIndex = 2;
		this.grpMemberShopPrefix.TabStop = false;
		this.grpMemberShopPrefix.Text = "MemberShop";
		System.Windows.Forms.Label label17 = this.lblMemberShopPrefix;
		location = new System.Drawing.Point(6, 15);
		label17.Location = location;
		this.lblMemberShopPrefix.Name = "lblMemberShopPrefix";
		System.Windows.Forms.Label label18 = this.lblMemberShopPrefix;
		size = new System.Drawing.Size(109, 15);
		label18.Size = size;
		this.lblMemberShopPrefix.TabIndex = 0;
		this.lblMemberShopPrefix.Text = "Member Shop Prefix";
		System.Windows.Forms.TextBox textBox9 = this.txtShopMembershipCode;
		location = new System.Drawing.Point(152, 12);
		textBox9.Location = location;
		this.txtShopMembershipCode.MaxLength = 3;
		this.txtShopMembershipCode.Name = "txtShopMembershipCode";
		System.Windows.Forms.TextBox textBox10 = this.txtShopMembershipCode;
		size = new System.Drawing.Size(43, 20);
		textBox10.Size = size;
		this.txtShopMembershipCode.TabIndex = 1;
		this.txtShopMembershipCode.Tag = "IsRequired";
		this.grpOwnership.Controls.Add(this.optFranchised);
		this.grpOwnership.Controls.Add(this.optCompanyOwned);
		this.grpOwnership.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.grpOwnership;
		location = new System.Drawing.Point(717, 6);
		groupBox15.Location = location;
		this.grpOwnership.Name = "grpOwnership";
		System.Windows.Forms.GroupBox groupBox16 = this.grpOwnership;
		size = new System.Drawing.Size(289, 36);
		groupBox16.Size = size;
		this.grpOwnership.TabIndex = 3;
		this.grpOwnership.TabStop = false;
		this.grpOwnership.Text = "Ownership";
		this.optFranchised.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.optFranchised;
		location = new System.Drawing.Point(160, 15);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.optFranchised;
		margin = new System.Windows.Forms.Padding(0);
		radioButton2.Margin = margin;
		this.optFranchised.Name = "optFranchised";
		System.Windows.Forms.RadioButton radioButton3 = this.optFranchised;
		size = new System.Drawing.Size(124, 17);
		radioButton3.Size = size;
		this.optFranchised.TabIndex = 1;
		this.optFranchised.Text = "Franchised";
		this.optFranchised.UseVisualStyleBackColor = true;
		this.optCompanyOwned.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCompanyOwned.Checked = true;
		System.Windows.Forms.RadioButton radioButton4 = this.optCompanyOwned;
		location = new System.Drawing.Point(4, 14);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.optCompanyOwned;
		margin = new System.Windows.Forms.Padding(0);
		radioButton5.Margin = margin;
		this.optCompanyOwned.Name = "optCompanyOwned";
		System.Windows.Forms.RadioButton radioButton6 = this.optCompanyOwned;
		size = new System.Drawing.Size(129, 17);
		radioButton6.Size = size;
		this.optCompanyOwned.TabIndex = 0;
		this.optCompanyOwned.TabStop = true;
		this.optCompanyOwned.Text = "Company Owned";
		this.optCompanyOwned.UseVisualStyleBackColor = true;
		this.grpMisc.Controls.Add(this.grp_CustomerDisplay);
		this.grpMisc.Controls.Add(this.txtGLPhyAuditExpense);
		this.grpMisc.Controls.Add(this.lblPhyAuditExpAc);
		this.grpMisc.Controls.Add(this.chkRestaurant);
		this.grpMisc.Controls.Add(this.chkEnableMemberCardSecurity);
		this.grpMisc.Controls.Add(this.chkIsWebShop);
		this.grpMisc.Controls.Add(this.chkAllowShopAutoClosing);
		this.grpMisc.Controls.Add(this.chkAllowWholeSales);
		this.grpMisc.Controls.Add(this.chkNewItemInSTR);
		this.grpMisc.Controls.Add(this.chkPhyAuditImplementation);
		this.grpMisc.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpMisc;
		location = new System.Drawing.Point(513, 43);
		groupBox17.Location = location;
		this.grpMisc.Name = "grpMisc";
		System.Windows.Forms.GroupBox groupBox18 = this.grpMisc;
		size = new System.Drawing.Size(493, 124);
		groupBox18.Size = size;
		this.grpMisc.TabIndex = 4;
		this.grpMisc.TabStop = false;
		this.grpMisc.Text = "Misc";
		this.grp_CustomerDisplay.Controls.Add(this.txt_Poldisplay2);
		this.grp_CustomerDisplay.Controls.Add(this.Label13);
		this.grp_CustomerDisplay.Controls.Add(this.txt_Poldisplay1);
		this.grp_CustomerDisplay.Controls.Add(this.lbl_Poldisplay);
		System.Windows.Forms.GroupBox groupBox19 = this.grp_CustomerDisplay;
		location = new System.Drawing.Point(236, 12);
		groupBox19.Location = location;
		this.grp_CustomerDisplay.Name = "grp_CustomerDisplay";
		System.Windows.Forms.GroupBox groupBox20 = this.grp_CustomerDisplay;
		size = new System.Drawing.Size(248, 80);
		groupBox20.Size = size;
		this.grp_CustomerDisplay.TabIndex = 8;
		this.grp_CustomerDisplay.TabStop = false;
		this.grp_CustomerDisplay.Text = "Customer Display Message";
		System.Windows.Forms.TextBox textBox11 = this.txt_Poldisplay2;
		location = new System.Drawing.Point(54, 47);
		textBox11.Location = location;
		this.txt_Poldisplay2.MaxLength = 20;
		this.txt_Poldisplay2.Multiline = true;
		this.txt_Poldisplay2.Name = "txt_Poldisplay2";
		System.Windows.Forms.TextBox textBox12 = this.txt_Poldisplay2;
		size = new System.Drawing.Size(188, 24);
		textBox12.Size = size;
		this.txt_Poldisplay2.TabIndex = 11;
		System.Windows.Forms.Label label19 = this.Label13;
		location = new System.Drawing.Point(9, 47);
		label19.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label20 = this.Label13;
		size = new System.Drawing.Size(42, 22);
		label20.Size = size;
		this.Label13.TabIndex = 10;
		this.Label13.Text = "Line 2";
		System.Windows.Forms.TextBox textBox13 = this.txt_Poldisplay1;
		location = new System.Drawing.Point(54, 20);
		textBox13.Location = location;
		this.txt_Poldisplay1.MaxLength = 20;
		this.txt_Poldisplay1.Multiline = true;
		this.txt_Poldisplay1.Name = "txt_Poldisplay1";
		System.Windows.Forms.TextBox textBox14 = this.txt_Poldisplay1;
		size = new System.Drawing.Size(188, 22);
		textBox14.Size = size;
		this.txt_Poldisplay1.TabIndex = 9;
		System.Windows.Forms.Label label21 = this.lbl_Poldisplay;
		location = new System.Drawing.Point(6, 20);
		label21.Location = location;
		this.lbl_Poldisplay.Name = "lbl_Poldisplay";
		System.Windows.Forms.Label label22 = this.lbl_Poldisplay;
		size = new System.Drawing.Size(42, 22);
		label22.Size = size;
		this.lbl_Poldisplay.TabIndex = 8;
		this.lbl_Poldisplay.Text = "Line 1";
		this.txtGLPhyAuditExpense.AccountNameLabel = this.Label2;
		this.txtGLPhyAuditExpense.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj = this.txtGLPhyAuditExpense;
		location = new System.Drawing.Point(343, 77);
		obj.Location = location;
		this.txtGLPhyAuditExpense.Name = "txtGLPhyAuditExpense";
		this.txtGLPhyAuditExpense.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj2 = this.txtGLPhyAuditExpense;
		size = new System.Drawing.Size(141, 20);
		obj2.Size = size;
		this.txtGLPhyAuditExpense.TabIndex = 7;
		this.txtGLPhyAuditExpense.Tag = "IsRequired";
		this.txtGLPhyAuditExpense.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label2;
		location = new System.Drawing.Point(997, 156);
		label23.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label24 = this.Label2;
		size = new System.Drawing.Size(0, 13);
		label24.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Visible = false;
		System.Windows.Forms.Label label25 = this.lblPhyAuditExpAc;
		location = new System.Drawing.Point(237, 77);
		label25.Location = location;
		this.lblPhyAuditExpAc.Name = "lblPhyAuditExpAc";
		System.Windows.Forms.Label label26 = this.lblPhyAuditExpAc;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblPhyAuditExpAc.TabIndex = 6;
		this.lblPhyAuditExpAc.Text = "Phy. Audit Exp.";
		this.lblPhyAuditExpAc.Visible = false;
		this.chkRestaurant.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox19 = this.chkRestaurant;
		location = new System.Drawing.Point(6, 72);
		checkBox19.Location = location;
		this.chkRestaurant.Name = "chkRestaurant";
		System.Windows.Forms.CheckBox checkBox20 = this.chkRestaurant;
		size = new System.Drawing.Size(189, 17);
		checkBox20.Size = size;
		this.chkRestaurant.TabIndex = 4;
		this.chkRestaurant.Text = "Restaurant Version";
		this.chkRestaurant.UseVisualStyleBackColor = true;
		this.chkEnableMemberCardSecurity.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox21 = this.chkEnableMemberCardSecurity;
		location = new System.Drawing.Point(236, 99);
		checkBox21.Location = location;
		this.chkEnableMemberCardSecurity.Name = "chkEnableMemberCardSecurity";
		System.Windows.Forms.CheckBox checkBox22 = this.chkEnableMemberCardSecurity;
		size = new System.Drawing.Size(189, 17);
		checkBox22.Size = size;
		this.chkEnableMemberCardSecurity.TabIndex = 3;
		this.chkEnableMemberCardSecurity.Text = "Enable Member Card Security";
		this.chkEnableMemberCardSecurity.UseVisualStyleBackColor = true;
		this.chkEnableMemberCardSecurity.Visible = false;
		this.chkIsWebShop.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox23 = this.chkIsWebShop;
		location = new System.Drawing.Point(6, 108);
		checkBox23.Location = location;
		this.chkIsWebShop.Name = "chkIsWebShop";
		System.Windows.Forms.CheckBox checkBox24 = this.chkIsWebShop;
		size = new System.Drawing.Size(189, 17);
		checkBox24.Size = size;
		this.chkIsWebShop.TabIndex = 4;
		this.chkIsWebShop.Text = "Online Store";
		this.chkIsWebShop.UseVisualStyleBackColor = true;
		this.chkAllowShopAutoClosing.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox25 = this.chkAllowShopAutoClosing;
		location = new System.Drawing.Point(6, 90);
		checkBox25.Location = location;
		this.chkAllowShopAutoClosing.Name = "chkAllowShopAutoClosing";
		System.Windows.Forms.CheckBox checkBox26 = this.chkAllowShopAutoClosing;
		size = new System.Drawing.Size(189, 17);
		checkBox26.Size = size;
		this.chkAllowShopAutoClosing.TabIndex = 4;
		this.chkAllowShopAutoClosing.Text = "Allow Shop Auto Closing";
		this.chkAllowShopAutoClosing.UseVisualStyleBackColor = true;
		this.chkAllowWholeSales.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox27 = this.chkAllowWholeSales;
		location = new System.Drawing.Point(6, 53);
		checkBox27.Location = location;
		this.chkAllowWholeSales.Name = "chkAllowWholeSales";
		System.Windows.Forms.CheckBox checkBox28 = this.chkAllowWholeSales;
		size = new System.Drawing.Size(189, 17);
		checkBox28.Size = size;
		this.chkAllowWholeSales.TabIndex = 2;
		this.chkAllowWholeSales.Text = "Allow Whole Sales";
		this.chkAllowWholeSales.UseVisualStyleBackColor = true;
		this.chkNewItemInSTR.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox29 = this.chkNewItemInSTR;
		location = new System.Drawing.Point(6, 34);
		checkBox29.Location = location;
		this.chkNewItemInSTR.Name = "chkNewItemInSTR";
		System.Windows.Forms.CheckBox checkBox30 = this.chkNewItemInSTR;
		size = new System.Drawing.Size(189, 17);
		checkBox30.Size = size;
		this.chkNewItemInSTR.TabIndex = 1;
		this.chkNewItemInSTR.Text = "Allow New Items in STR Dispatch";
		this.chkNewItemInSTR.UseVisualStyleBackColor = true;
		this.chkPhyAuditImplementation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox31 = this.chkPhyAuditImplementation;
		location = new System.Drawing.Point(6, 13);
		checkBox31.Location = location;
		this.chkPhyAuditImplementation.Name = "chkPhyAuditImplementation";
		System.Windows.Forms.CheckBox checkBox32 = this.chkPhyAuditImplementation;
		size = new System.Drawing.Size(189, 17);
		checkBox32.Size = size;
		this.chkPhyAuditImplementation.TabIndex = 0;
		this.chkPhyAuditImplementation.Text = "Physical Audit Implementation";
		this.chkPhyAuditImplementation.UseVisualStyleBackColor = true;
		this.grpGLAccounts.Controls.Add(this.MapSupplierGLAccount);
		this.grpGLAccounts.Controls.Add(this.lblGLCCardRecAccText);
		this.grpGLAccounts.Controls.Add(this.lblGLCOGSAccText);
		this.grpGLAccounts.Controls.Add(this.Label6);
		this.grpGLAccounts.Controls.Add(this.Label5);
		this.grpGLAccounts.Controls.Add(this.Label4);
		this.grpGLAccounts.Controls.Add(this.Label3);
		this.grpGLAccounts.Controls.Add(this.Label1);
		this.grpGLAccounts.Controls.Add(this.txtGLCrCardReceived);
		this.grpGLAccounts.Controls.Add(this.txtGLCOGS);
		this.grpGLAccounts.Controls.Add(this.txtGLCashInHand);
		this.grpGLAccounts.Controls.Add(this.txtGLExpense);
		this.grpGLAccounts.Controls.Add(this.txtGLSale);
		this.grpGLAccounts.Controls.Add(this.lblCRCardRecvAc);
		this.grpGLAccounts.Controls.Add(this.lblGLCOGSAc);
		this.grpGLAccounts.Controls.Add(this.lblCashInHandAc);
		this.grpGLAccounts.Controls.Add(this.lblGLExpAc);
		this.grpGLAccounts.Controls.Add(this.lblGLSaleAc);
		this.grpGLAccounts.Controls.Add(this.dtpShopClosingDate);
		this.grpGLAccounts.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.grpGLAccounts;
		location = new System.Drawing.Point(516, 389);
		groupBox21.Location = location;
		this.grpGLAccounts.Name = "grpGLAccounts";
		System.Windows.Forms.GroupBox groupBox22 = this.grpGLAccounts;
		size = new System.Drawing.Size(493, 131);
		groupBox22.Size = size;
		this.grpGLAccounts.TabIndex = 5;
		this.grpGLAccounts.TabStop = false;
		this.grpGLAccounts.Text = "GL Accounts";
		this.grpGLAccounts.Visible = false;
		System.Windows.Forms.Button mapSupplierGLAccount = this.MapSupplierGLAccount;
		location = new System.Drawing.Point(341, 16);
		mapSupplierGLAccount.Location = location;
		this.MapSupplierGLAccount.Name = "MapSupplierGLAccount";
		System.Windows.Forms.Button mapSupplierGLAccount2 = this.MapSupplierGLAccount;
		size = new System.Drawing.Size(121, 27);
		mapSupplierGLAccount2.Size = size;
		this.MapSupplierGLAccount.TabIndex = 44;
		this.MapSupplierGLAccount.Text = "GL Supplier Mapping";
		this.MapSupplierGLAccount.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label27 = this.lblGLCCardRecAccText;
		location = new System.Drawing.Point(240, 109);
		label27.Location = location;
		this.lblGLCCardRecAccText.Name = "lblGLCCardRecAccText";
		System.Windows.Forms.Label label28 = this.lblGLCCardRecAccText;
		size = new System.Drawing.Size(249, 15);
		label28.Size = size;
		this.lblGLCCardRecAccText.TabIndex = 21;
		this.lblGLCCardRecAccText.Text = "GL Credit Card Title";
		System.Windows.Forms.Label label29 = this.lblGLCOGSAccText;
		location = new System.Drawing.Point(240, 87);
		label29.Location = location;
		this.lblGLCOGSAccText.Name = "lblGLCOGSAccText";
		System.Windows.Forms.Label label30 = this.lblGLCOGSAccText;
		size = new System.Drawing.Size(244, 15);
		label30.Size = size;
		this.lblGLCOGSAccText.TabIndex = 20;
		this.lblGLCOGSAccText.Text = "GL COGS Acc Title";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label6;
		location = new System.Drawing.Point(241, 46);
		label31.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label32 = this.Label6;
		size = new System.Drawing.Size(0, 13);
		label32.Size = size;
		this.Label6.TabIndex = 19;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label5;
		location = new System.Drawing.Point(496, 46);
		label33.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label34 = this.Label5;
		size = new System.Drawing.Size(0, 13);
		label34.Size = size;
		this.Label5.TabIndex = 18;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label4;
		location = new System.Drawing.Point(496, 20);
		label35.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label36 = this.Label4;
		size = new System.Drawing.Size(0, 13);
		label36.Size = size;
		this.Label4.TabIndex = 17;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label3;
		location = new System.Drawing.Point(240, 72);
		label37.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label38 = this.Label3;
		size = new System.Drawing.Size(0, 13);
		label38.Size = size;
		this.Label3.TabIndex = 16;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label1;
		location = new System.Drawing.Point(241, 20);
		label39.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label40 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label40.Size = size;
		this.Label1.TabIndex = 14;
		this.txtGLCrCardReceived.AccountNameLabel = this.Label5;
		this.txtGLCrCardReceived.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj3 = this.txtGLCrCardReceived;
		location = new System.Drawing.Point(106, 107);
		obj3.Location = location;
		this.txtGLCrCardReceived.Name = "txtGLCrCardReceived";
		this.txtGLCrCardReceived.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj4 = this.txtGLCrCardReceived;
		size = new System.Drawing.Size(129, 20);
		obj4.Size = size;
		this.txtGLCrCardReceived.TabIndex = 11;
		this.txtGLCrCardReceived.Tag = "IsRequired";
		this.txtGLCOGS.AccountNameLabel = this.Label4;
		this.txtGLCOGS.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj5 = this.txtGLCOGS;
		location = new System.Drawing.Point(106, 85);
		obj5.Location = location;
		this.txtGLCOGS.Name = "txtGLCOGS";
		this.txtGLCOGS.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj6 = this.txtGLCOGS;
		size = new System.Drawing.Size(129, 20);
		obj6.Size = size;
		this.txtGLCOGS.TabIndex = 9;
		this.txtGLCOGS.Tag = "IsRequired";
		this.txtGLCashInHand.AccountNameLabel = this.Label3;
		this.txtGLCashInHand.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj7 = this.txtGLCashInHand;
		location = new System.Drawing.Point(106, 63);
		obj7.Location = location;
		this.txtGLCashInHand.Name = "txtGLCashInHand";
		this.txtGLCashInHand.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj8 = this.txtGLCashInHand;
		size = new System.Drawing.Size(129, 20);
		obj8.Size = size;
		this.txtGLCashInHand.TabIndex = 7;
		this.txtGLCashInHand.Tag = "IsRequired";
		this.txtGLExpense.AccountNameLabel = this.Label6;
		this.txtGLExpense.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj9 = this.txtGLExpense;
		location = new System.Drawing.Point(106, 40);
		obj9.Location = location;
		this.txtGLExpense.Name = "txtGLExpense";
		this.txtGLExpense.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj10 = this.txtGLExpense;
		size = new System.Drawing.Size(129, 20);
		obj10.Size = size;
		this.txtGLExpense.TabIndex = 3;
		this.txtGLExpense.Tag = "IsRequired";
		this.txtGLSale.AccountNameLabel = this.Label1;
		this.txtGLSale.GLAccountID = 0;
		Candela.uiCtrlGLAccount obj11 = this.txtGLSale;
		location = new System.Drawing.Point(106, 16);
		obj11.Location = location;
		this.txtGLSale.Name = "txtGLSale";
		this.txtGLSale.ShowAccountLevel = Candela.uiCtrlGLAccount.GLAccountLevels.DetailLevel;
		Candela.uiCtrlGLAccount obj12 = this.txtGLSale;
		size = new System.Drawing.Size(129, 20);
		obj12.Size = size;
		this.txtGLSale.TabIndex = 1;
		this.txtGLSale.Tag = "IsRequired";
		System.Windows.Forms.Label label41 = this.lblCRCardRecvAc;
		location = new System.Drawing.Point(6, 109);
		label41.Location = location;
		this.lblCRCardRecvAc.Name = "lblCRCardRecvAc";
		System.Windows.Forms.Label label42 = this.lblCRCardRecvAc;
		size = new System.Drawing.Size(75, 15);
		label42.Size = size;
		this.lblCRCardRecvAc.TabIndex = 10;
		this.lblCRCardRecvAc.Text = "CR Card Rec.";
		System.Windows.Forms.Label label43 = this.lblGLCOGSAc;
		location = new System.Drawing.Point(6, 85);
		label43.Location = location;
		this.lblGLCOGSAc.Name = "lblGLCOGSAc";
		System.Windows.Forms.Label label44 = this.lblGLCOGSAc;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblGLCOGSAc.TabIndex = 8;
		this.lblGLCOGSAc.Text = "GL COGS";
		System.Windows.Forms.Label label45 = this.lblCashInHandAc;
		location = new System.Drawing.Point(6, 63);
		label45.Location = location;
		this.lblCashInHandAc.Name = "lblCashInHandAc";
		System.Windows.Forms.Label label46 = this.lblCashInHandAc;
		size = new System.Drawing.Size(100, 15);
		label46.Size = size;
		this.lblCashInHandAc.TabIndex = 6;
		this.lblCashInHandAc.Text = "Cash in Hand";
		System.Windows.Forms.Label label47 = this.lblGLExpAc;
		location = new System.Drawing.Point(6, 40);
		label47.Location = location;
		this.lblGLExpAc.Name = "lblGLExpAc";
		System.Windows.Forms.Label label48 = this.lblGLExpAc;
		size = new System.Drawing.Size(100, 15);
		label48.Size = size;
		this.lblGLExpAc.TabIndex = 2;
		this.lblGLExpAc.Text = "GL Exp.";
		System.Windows.Forms.Label label49 = this.lblGLSaleAc;
		location = new System.Drawing.Point(6, 16);
		label49.Location = location;
		this.lblGLSaleAc.Name = "lblGLSaleAc";
		System.Windows.Forms.Label label50 = this.lblGLSaleAc;
		size = new System.Drawing.Size(100, 15);
		label50.Size = size;
		this.lblGLSaleAc.TabIndex = 0;
		this.lblGLSaleAc.Text = "GL Sale";
		this.dtpShopClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpShopClosingDate;
		location = new System.Drawing.Point(341, 53);
		dateTimePicker.Location = location;
		this.dtpShopClosingDate.Name = "dtpShopClosingDate";
		this.dtpShopClosingDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpShopClosingDate;
		size = new System.Drawing.Size(121, 20);
		dateTimePicker2.Size = size;
		this.dtpShopClosingDate.TabIndex = 17;
		this.dtpShopClosingDate.Visible = false;
		this.grpInvoiceOptions.Controls.Add(this.chkDisableDataSync);
		this.grpInvoiceOptions.Controls.Add(this.btnMakeShopNRepl);
		this.grpInvoiceOptions.Controls.Add(this.Label10);
		this.grpInvoiceOptions.Controls.Add(this.chkSaleTaxApplicable);
		this.grpInvoiceOptions.Controls.Add(this.Label11);
		this.grpInvoiceOptions.Controls.Add(this.txtMins);
		this.grpInvoiceOptions.Controls.Add(this.chkPrintNTNNo);
		this.grpInvoiceOptions.Controls.Add(this.chkPrintSTNNo);
		this.grpInvoiceOptions.Controls.Add(this.lblIncomeTaxRate);
		this.grpInvoiceOptions.Controls.Add(this.txtITPercentage);
		this.grpInvoiceOptions.Controls.Add(this.lblSaleTaxRate);
		this.grpInvoiceOptions.Controls.Add(this.Label59);
		this.grpInvoiceOptions.Controls.Add(this.lblNTNNo);
		this.grpInvoiceOptions.Controls.Add(this.txtSTPercentage);
		this.grpInvoiceOptions.Controls.Add(this.txtTaxInfo);
		this.grpInvoiceOptions.Controls.Add(this.txtNTNNo);
		this.grpInvoiceOptions.Controls.Add(this.txtSTNNo);
		this.grpInvoiceOptions.Controls.Add(this.lblSaleTaxNo);
		this.grpInvoiceOptions.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.grpInvoiceOptions;
		location = new System.Drawing.Point(9, 364);
		groupBox23.Location = location;
		this.grpInvoiceOptions.Name = "grpInvoiceOptions";
		System.Windows.Forms.GroupBox groupBox24 = this.grpInvoiceOptions;
		size = new System.Drawing.Size(500, 156);
		groupBox24.Size = size;
		this.grpInvoiceOptions.TabIndex = 1;
		this.grpInvoiceOptions.TabStop = false;
		this.grpInvoiceOptions.Text = "Invoice Options";
		this.chkDisableDataSync.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox33 = this.chkDisableDataSync;
		location = new System.Drawing.Point(332, 86);
		checkBox33.Location = location;
		this.chkDisableDataSync.Name = "chkDisableDataSync";
		System.Windows.Forms.CheckBox checkBox34 = this.chkDisableDataSync;
		size = new System.Drawing.Size(160, 17);
		checkBox34.Size = size;
		this.chkDisableDataSync.TabIndex = 9;
		this.chkDisableDataSync.Text = "Disable For Data Sync.";
		this.chkDisableDataSync.UseVisualStyleBackColor = true;
		this.btnMakeShopNRepl.Enabled = false;
		System.Windows.Forms.Button button = this.btnMakeShopNRepl;
		location = new System.Drawing.Point(371, 124);
		button.Location = location;
		this.btnMakeShopNRepl.Name = "btnMakeShopNRepl";
		System.Windows.Forms.Button button2 = this.btnMakeShopNRepl;
		size = new System.Drawing.Size(120, 23);
		button2.Size = size;
		this.btnMakeShopNRepl.TabIndex = 11;
		this.btnMakeShopNRepl.Text = "Disable Replication";
		this.btnMakeShopNRepl.UseVisualStyleBackColor = true;
		this.btnMakeShopNRepl.Visible = false;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label10;
		location = new System.Drawing.Point(314, 136);
		label51.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label52 = this.Label10;
		size = new System.Drawing.Size(28, 13);
		label52.Size = size;
		this.Label10.TabIndex = 17;
		this.Label10.Text = "mins";
		this.chkSaleTaxApplicable.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox35 = this.chkSaleTaxApplicable;
		location = new System.Drawing.Point(332, 65);
		checkBox35.Location = location;
		this.chkSaleTaxApplicable.Name = "chkSaleTaxApplicable";
		System.Windows.Forms.CheckBox checkBox36 = this.chkSaleTaxApplicable;
		size = new System.Drawing.Size(160, 17);
		checkBox36.Size = size;
		this.chkSaleTaxApplicable.TabIndex = 8;
		this.chkSaleTaxApplicable.Text = "Sales Tax Applicable";
		this.chkSaleTaxApplicable.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label11;
		location = new System.Drawing.Point(7, 131);
		label53.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label54 = this.Label11;
		size = new System.Drawing.Size(233, 13);
		label54.Size = size;
		this.Label11.TabIndex = 16;
		this.Label11.Text = "Database replicaion should be done after every ";
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtMins;
		location = new System.Drawing.Point(246, 129);
		numericUpDown.Location = location;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtMins;
		decimal maximum = new decimal(new int[4] { 1500, 0, 0, 0 });
		numericUpDown2.Maximum = maximum;
		this.txtMins.Name = "txtMins";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.txtMins;
		size = new System.Drawing.Size(60, 20);
		numericUpDown3.Size = size;
		this.txtMins.TabIndex = 18;
		this.chkPrintNTNNo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox37 = this.chkPrintNTNNo;
		location = new System.Drawing.Point(332, 41);
		checkBox37.Location = location;
		this.chkPrintNTNNo.Name = "chkPrintNTNNo";
		System.Windows.Forms.CheckBox checkBox38 = this.chkPrintNTNNo;
		size = new System.Drawing.Size(160, 17);
		checkBox38.Size = size;
		this.chkPrintNTNNo.TabIndex = 5;
		this.chkPrintNTNNo.Text = "Print";
		this.chkPrintNTNNo.UseVisualStyleBackColor = true;
		this.chkPrintSTNNo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox39 = this.chkPrintSTNNo;
		location = new System.Drawing.Point(332, 19);
		checkBox39.Location = location;
		this.chkPrintSTNNo.Name = "chkPrintSTNNo";
		System.Windows.Forms.CheckBox checkBox40 = this.chkPrintSTNNo;
		size = new System.Drawing.Size(160, 17);
		checkBox40.Size = size;
		this.chkPrintSTNNo.TabIndex = 2;
		this.chkPrintSTNNo.Text = "Print";
		this.chkPrintSTNNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label55 = this.lblIncomeTaxRate;
		location = new System.Drawing.Point(7, 110);
		label55.Location = location;
		this.lblIncomeTaxRate.Name = "lblIncomeTaxRate";
		System.Windows.Forms.Label label56 = this.lblIncomeTaxRate;
		size = new System.Drawing.Size(100, 15);
		label56.Size = size;
		this.lblIncomeTaxRate.TabIndex = 9;
		this.lblIncomeTaxRate.Text = "Income Tax (%)";
		System.Windows.Forms.TextBox textBox15 = this.txtITPercentage;
		location = new System.Drawing.Point(113, 107);
		textBox15.Location = location;
		this.txtITPercentage.MaxLength = 9;
		this.txtITPercentage.Name = "txtITPercentage";
		System.Windows.Forms.TextBox textBox16 = this.txtITPercentage;
		size = new System.Drawing.Size(103, 20);
		textBox16.Size = size;
		this.txtITPercentage.TabIndex = 10;
		System.Windows.Forms.Label label57 = this.lblSaleTaxRate;
		location = new System.Drawing.Point(7, 88);
		label57.Location = location;
		this.lblSaleTaxRate.Name = "lblSaleTaxRate";
		System.Windows.Forms.Label label58 = this.lblSaleTaxRate;
		size = new System.Drawing.Size(100, 15);
		label58.Size = size;
		this.lblSaleTaxRate.TabIndex = 6;
		this.lblSaleTaxRate.Text = "Sale Tax (%)";
		System.Windows.Forms.Label label59 = this.Label59;
		location = new System.Drawing.Point(7, 65);
		label59.Location = location;
		this.Label59.Name = "Label59";
		System.Windows.Forms.Label label60 = this.Label59;
		size = new System.Drawing.Size(100, 15);
		label60.Size = size;
		this.Label59.TabIndex = 3;
		this.Label59.Text = "Tax Formation";
		System.Windows.Forms.Label label61 = this.lblNTNNo;
		location = new System.Drawing.Point(7, 41);
		label61.Location = location;
		this.lblNTNNo.Name = "lblNTNNo";
		System.Windows.Forms.Label label62 = this.lblNTNNo;
		size = new System.Drawing.Size(100, 15);
		label62.Size = size;
		this.lblNTNNo.TabIndex = 3;
		this.lblNTNNo.Text = "NTN #";
		System.Windows.Forms.TextBox textBox17 = this.txtSTPercentage;
		location = new System.Drawing.Point(113, 84);
		textBox17.Location = location;
		this.txtSTPercentage.MaxLength = 9;
		this.txtSTPercentage.Name = "txtSTPercentage";
		System.Windows.Forms.TextBox textBox18 = this.txtSTPercentage;
		size = new System.Drawing.Size(103, 20);
		textBox18.Size = size;
		this.txtSTPercentage.TabIndex = 7;
		System.Windows.Forms.TextBox textBox19 = this.txtTaxInfo;
		location = new System.Drawing.Point(113, 62);
		textBox19.Location = location;
		this.txtTaxInfo.MaxLength = 50;
		this.txtTaxInfo.Name = "txtTaxInfo";
		System.Windows.Forms.TextBox textBox20 = this.txtTaxInfo;
		size = new System.Drawing.Size(212, 20);
		textBox20.Size = size;
		this.txtTaxInfo.TabIndex = 4;
		this.txtTaxInfo.Tag = "";
		System.Windows.Forms.TextBox textBox21 = this.txtNTNNo;
		location = new System.Drawing.Point(113, 38);
		textBox21.Location = location;
		this.txtNTNNo.MaxLength = 50;
		this.txtNTNNo.Name = "txtNTNNo";
		System.Windows.Forms.TextBox textBox22 = this.txtNTNNo;
		size = new System.Drawing.Size(212, 20);
		textBox22.Size = size;
		this.txtNTNNo.TabIndex = 4;
		this.txtNTNNo.Tag = "";
		System.Windows.Forms.TextBox textBox23 = this.txtSTNNo;
		location = new System.Drawing.Point(113, 15);
		textBox23.Location = location;
		this.txtSTNNo.MaxLength = 50;
		this.txtSTNNo.Name = "txtSTNNo";
		System.Windows.Forms.TextBox textBox24 = this.txtSTNNo;
		size = new System.Drawing.Size(212, 20);
		textBox24.Size = size;
		this.txtSTNNo.TabIndex = 1;
		this.txtSTNNo.Tag = "";
		System.Windows.Forms.Label label63 = this.lblSaleTaxNo;
		location = new System.Drawing.Point(7, 20);
		label63.Location = location;
		this.lblSaleTaxNo.Name = "lblSaleTaxNo";
		System.Windows.Forms.Label label64 = this.lblSaleTaxNo;
		size = new System.Drawing.Size(100, 15);
		label64.Size = size;
		this.lblSaleTaxNo.TabIndex = 0;
		this.lblSaleTaxNo.Text = "Sales Tax #";
		this.grpShopDefinition.Controls.Add(this.btnSyncRFIDData);
		this.grpShopDefinition.Controls.Add(this.chkRFID);
		this.grpShopDefinition.Controls.Add(this.chkInActive);
		this.grpShopDefinition.Controls.Add(this.cmbSettingType);
		this.grpShopDefinition.Controls.Add(this.Label57);
		this.grpShopDefinition.Controls.Add(this.Label47);
		this.grpShopDefinition.Controls.Add(this.txtIndustryCode);
		this.grpShopDefinition.Controls.Add(this.ddlHoldInvoiceRestriction);
		this.grpShopDefinition.Controls.Add(this.lblHoldInvoiceRestriction);
		this.grpShopDefinition.Controls.Add(this.ddlEmpAttndnce);
		this.grpShopDefinition.Controls.Add(this.lblEmpAttndnce);
		this.grpShopDefinition.Controls.Add(this.lblShopCurrency);
		this.grpShopDefinition.Controls.Add(this.lblPhone1);
		this.grpShopDefinition.Controls.Add(this.ddlShopCurrency);
		this.grpShopDefinition.Controls.Add(this.lblOpeningDate);
		this.grpShopDefinition.Controls.Add(this.lblType);
		this.grpShopDefinition.Controls.Add(this.lblPhone2);
		this.grpShopDefinition.Controls.Add(this.lblEmail);
		this.grpShopDefinition.Controls.Add(this.lblGroup);
		this.grpShopDefinition.Controls.Add(this.lblPriority);
		this.grpShopDefinition.Controls.Add(this.lblCity);
		this.grpShopDefinition.Controls.Add(this.lblComments);
		this.grpShopDefinition.Controls.Add(this.txtShopComments);
		this.grpShopDefinition.Controls.Add(this.txtShopPhone2);
		this.grpShopDefinition.Controls.Add(this.txtShopPhone1);
		this.grpShopDefinition.Controls.Add(this.txtShopEmail);
		this.grpShopDefinition.Controls.Add(this.dtpShopOpeningDate);
		this.grpShopDefinition.Controls.Add(this.ddlShopType);
		this.grpShopDefinition.Controls.Add(this.ddlShopGroup);
		this.grpShopDefinition.Controls.Add(this.ddlShopPriority);
		this.grpShopDefinition.Controls.Add(this.ddlShopCity);
		this.grpShopDefinition.Controls.Add(this.lblAddress);
		this.grpShopDefinition.Controls.Add(this.lblSortOrder);
		this.grpShopDefinition.Controls.Add(this.lblCode);
		this.grpShopDefinition.Controls.Add(this.txtAddress);
		this.grpShopDefinition.Controls.Add(this.txtShopSortOrder);
		this.grpShopDefinition.Controls.Add(this.txtShopCode);
		this.grpShopDefinition.Controls.Add(this.txtShopName);
		this.grpShopDefinition.Controls.Add(this.lblName);
		this.grpShopDefinition.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.grpShopDefinition;
		location = new System.Drawing.Point(9, -1);
		groupBox25.Location = location;
		this.grpShopDefinition.Name = "grpShopDefinition";
		System.Windows.Forms.GroupBox groupBox26 = this.grpShopDefinition;
		size = new System.Drawing.Size(500, 356);
		groupBox26.Size = size;
		this.grpShopDefinition.TabIndex = 0;
		this.grpShopDefinition.TabStop = false;
		this.grpShopDefinition.Text = "Shop Definition";
		System.Windows.Forms.Button button3 = this.btnSyncRFIDData;
		location = new System.Drawing.Point(339, 327);
		button3.Location = location;
		this.btnSyncRFIDData.Name = "btnSyncRFIDData";
		System.Windows.Forms.Button button4 = this.btnSyncRFIDData;
		size = new System.Drawing.Size(99, 20);
		button4.Size = size;
		this.btnSyncRFIDData.TabIndex = 43;
		this.btnSyncRFIDData.Text = "Sync RFID Data";
		this.btnSyncRFIDData.UseVisualStyleBackColor = true;
		this.chkRFID.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox41 = this.chkRFID;
		location = new System.Drawing.Point(246, 329);
		checkBox41.Location = location;
		this.chkRFID.Name = "chkRFID";
		System.Windows.Forms.CheckBox checkBox42 = this.chkRFID;
		size = new System.Drawing.Size(245, 18);
		checkBox42.Size = size;
		this.chkRFID.TabIndex = 42;
		this.chkRFID.Text = "RFID";
		this.chkRFID.UseVisualStyleBackColor = true;
		this.chkInActive.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox43 = this.chkInActive;
		location = new System.Drawing.Point(257, 151);
		checkBox43.Location = location;
		this.chkInActive.Name = "chkInActive";
		System.Windows.Forms.CheckBox checkBox44 = this.chkInActive;
		size = new System.Drawing.Size(233, 18);
		checkBox44.Size = size;
		this.chkInActive.TabIndex = 41;
		this.chkInActive.Text = "Inactive";
		this.chkInActive.UseVisualStyleBackColor = true;
		this.cmbSettingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSettingType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbSettingType;
		location = new System.Drawing.Point(113, 327);
		comboBox9.Location = location;
		this.cmbSettingType.Name = "cmbSettingType";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbSettingType;
		size = new System.Drawing.Size(121, 21);
		comboBox10.Size = size;
		this.cmbSettingType.TabIndex = 40;
		this.Label57.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label57;
		location = new System.Drawing.Point(7, 330);
		label65.Location = location;
		this.Label57.Name = "Label57";
		System.Windows.Forms.Label label66 = this.Label57;
		size = new System.Drawing.Size(67, 13);
		label66.Size = size;
		this.Label57.TabIndex = 39;
		this.Label57.Text = "Setting Type";
		System.Windows.Forms.Label label67 = this.Label47;
		location = new System.Drawing.Point(257, 176);
		label67.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label68 = this.Label47;
		size = new System.Drawing.Size(100, 15);
		label68.Size = size;
		this.Label47.TabIndex = 37;
		this.Label47.Text = "Industry Code";
		System.Windows.Forms.TextBox textBox25 = this.txtIndustryCode;
		location = new System.Drawing.Point(370, 175);
		textBox25.Location = location;
		this.txtIndustryCode.MaxLength = 50;
		this.txtIndustryCode.Name = "txtIndustryCode";
		System.Windows.Forms.TextBox textBox26 = this.txtIndustryCode;
		size = new System.Drawing.Size(124, 20);
		textBox26.Size = size;
		this.txtIndustryCode.TabIndex = 38;
		this.txtIndustryCode.Tag = "";
		this.ddlHoldInvoiceRestriction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlHoldInvoiceRestriction.FormattingEnabled = true;
		this.ddlHoldInvoiceRestriction.Items.AddRange(new object[3] { "None", "Warning", "Block" });
		System.Windows.Forms.ComboBox comboBox11 = this.ddlHoldInvoiceRestriction;
		location = new System.Drawing.Point(373, 302);
		comboBox11.Location = location;
		this.ddlHoldInvoiceRestriction.Name = "ddlHoldInvoiceRestriction";
		System.Windows.Forms.ComboBox comboBox12 = this.ddlHoldInvoiceRestriction;
		size = new System.Drawing.Size(121, 21);
		comboBox12.Size = size;
		this.ddlHoldInvoiceRestriction.TabIndex = 36;
		this.ddlHoldInvoiceRestriction.Tag = "";
		this.lblHoldInvoiceRestriction.AutoSize = true;
		System.Windows.Forms.Label label69 = this.lblHoldInvoiceRestriction;
		location = new System.Drawing.Point(243, 308);
		label69.Location = location;
		this.lblHoldInvoiceRestriction.Name = "lblHoldInvoiceRestriction";
		System.Windows.Forms.Label label70 = this.lblHoldInvoiceRestriction;
		size = new System.Drawing.Size(120, 13);
		label70.Size = size;
		this.lblHoldInvoiceRestriction.TabIndex = 35;
		this.lblHoldInvoiceRestriction.Text = "Hold Invoice Restriction";
		this.ddlEmpAttndnce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlEmpAttndnce.FormattingEnabled = true;
		this.ddlEmpAttndnce.Items.AddRange(new object[3] { "Manual", "Automatic", "Both" });
		System.Windows.Forms.ComboBox comboBox13 = this.ddlEmpAttndnce;
		location = new System.Drawing.Point(113, 302);
		comboBox13.Location = location;
		this.ddlEmpAttndnce.Name = "ddlEmpAttndnce";
		System.Windows.Forms.ComboBox comboBox14 = this.ddlEmpAttndnce;
		size = new System.Drawing.Size(121, 21);
		comboBox14.Size = size;
		this.ddlEmpAttndnce.TabIndex = 34;
		this.lblEmpAttndnce.AutoSize = true;
		System.Windows.Forms.Label label71 = this.lblEmpAttndnce;
		location = new System.Drawing.Point(7, 308);
		label71.Location = location;
		this.lblEmpAttndnce.Name = "lblEmpAttndnce";
		System.Windows.Forms.Label label72 = this.lblEmpAttndnce;
		size = new System.Drawing.Size(86, 13);
		label72.Size = size;
		this.lblEmpAttndnce.TabIndex = 33;
		this.lblEmpAttndnce.Text = "Emp Attendance";
		System.Windows.Forms.Label label73 = this.lblShopCurrency;
		location = new System.Drawing.Point(256, 227);
		label73.Location = location;
		this.lblShopCurrency.Name = "lblShopCurrency";
		System.Windows.Forms.Label label74 = this.lblShopCurrency;
		size = new System.Drawing.Size(100, 15);
		label74.Size = size;
		this.lblShopCurrency.TabIndex = 32;
		this.lblShopCurrency.Text = "Shop Currency";
		this.lblShopCurrency.Visible = false;
		this.lblPhone1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label75 = this.lblPhone1;
		location = new System.Drawing.Point(7, 203);
		label75.Location = location;
		this.lblPhone1.Name = "lblPhone1";
		System.Windows.Forms.Label label76 = this.lblPhone1;
		size = new System.Drawing.Size(100, 15);
		label76.Size = size;
		this.lblPhone1.TabIndex = 28;
		this.lblPhone1.Text = "Phone1";
		this.ddlShopCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopCurrency.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.ddlShopCurrency;
		location = new System.Drawing.Point(370, 224);
		comboBox15.Location = location;
		this.ddlShopCurrency.Name = "ddlShopCurrency";
		System.Windows.Forms.ComboBox comboBox16 = this.ddlShopCurrency;
		size = new System.Drawing.Size(121, 21);
		comboBox16.Size = size;
		this.ddlShopCurrency.TabIndex = 31;
		this.ddlShopCurrency.Tag = "";
		this.ddlShopCurrency.Visible = false;
		System.Windows.Forms.Label label77 = this.lblOpeningDate;
		location = new System.Drawing.Point(7, 150);
		label77.Location = location;
		this.lblOpeningDate.Name = "lblOpeningDate";
		System.Windows.Forms.Label label78 = this.lblOpeningDate;
		size = new System.Drawing.Size(100, 15);
		label78.Size = size;
		this.lblOpeningDate.TabIndex = 14;
		this.lblOpeningDate.Text = "Opening Date";
		System.Windows.Forms.Label label79 = this.lblType;
		location = new System.Drawing.Point(257, 124);
		label79.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label80 = this.lblType;
		size = new System.Drawing.Size(100, 15);
		label80.Size = size;
		this.lblType.TabIndex = 12;
		this.lblType.Text = "Type";
		System.Windows.Forms.Label label81 = this.lblPhone2;
		location = new System.Drawing.Point(257, 200);
		label81.Location = location;
		this.lblPhone2.Name = "lblPhone2";
		System.Windows.Forms.Label label82 = this.lblPhone2;
		size = new System.Drawing.Size(100, 15);
		label82.Size = size;
		this.lblPhone2.TabIndex = 22;
		this.lblPhone2.Text = "Phone2";
		System.Windows.Forms.Label label83 = this.lblEmail;
		location = new System.Drawing.Point(7, 178);
		label83.Location = location;
		this.lblEmail.Name = "lblEmail";
		System.Windows.Forms.Label label84 = this.lblEmail;
		size = new System.Drawing.Size(100, 15);
		label84.Size = size;
		this.lblEmail.TabIndex = 18;
		this.lblEmail.Text = "Email";
		System.Windows.Forms.Label label85 = this.lblGroup;
		location = new System.Drawing.Point(7, 124);
		label85.Location = location;
		this.lblGroup.Name = "lblGroup";
		System.Windows.Forms.Label label86 = this.lblGroup;
		size = new System.Drawing.Size(100, 15);
		label86.Size = size;
		this.lblGroup.TabIndex = 10;
		this.lblGroup.Text = "Group";
		System.Windows.Forms.Label label87 = this.lblPriority;
		location = new System.Drawing.Point(257, 99);
		label87.Location = location;
		this.lblPriority.Name = "lblPriority";
		System.Windows.Forms.Label label88 = this.lblPriority;
		size = new System.Drawing.Size(100, 15);
		label88.Size = size;
		this.lblPriority.TabIndex = 8;
		this.lblPriority.Text = "Priority";
		System.Windows.Forms.Label label89 = this.lblCity;
		location = new System.Drawing.Point(7, 99);
		label89.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label90 = this.lblCity;
		size = new System.Drawing.Size(100, 15);
		label90.Size = size;
		this.lblCity.TabIndex = 6;
		this.lblCity.Text = "City";
		System.Windows.Forms.Label label91 = this.lblComments;
		location = new System.Drawing.Point(7, 248);
		label91.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label92 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label92.Size = size;
		this.lblComments.TabIndex = 26;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.TextBox textBox27 = this.txtShopComments;
		location = new System.Drawing.Point(113, 248);
		textBox27.Location = location;
		this.txtShopComments.MaxLength = 250;
		this.txtShopComments.Multiline = true;
		this.txtShopComments.Name = "txtShopComments";
		System.Windows.Forms.TextBox textBox28 = this.txtShopComments;
		size = new System.Drawing.Size(380, 49);
		textBox28.Size = size;
		this.txtShopComments.TabIndex = 27;
		System.Windows.Forms.TextBox textBox29 = this.txtShopPhone2;
		location = new System.Drawing.Point(371, 200);
		textBox29.Location = location;
		this.txtShopPhone2.MaxLength = 25;
		this.txtShopPhone2.Name = "txtShopPhone2";
		System.Windows.Forms.TextBox textBox30 = this.txtShopPhone2;
		size = new System.Drawing.Size(121, 20);
		textBox30.Size = size;
		this.txtShopPhone2.TabIndex = 23;
		System.Windows.Forms.TextBox textBox31 = this.txtShopPhone1;
		location = new System.Drawing.Point(113, 200);
		textBox31.Location = location;
		this.txtShopPhone1.MaxLength = 25;
		this.txtShopPhone1.Name = "txtShopPhone1";
		System.Windows.Forms.TextBox textBox32 = this.txtShopPhone1;
		size = new System.Drawing.Size(121, 20);
		textBox32.Size = size;
		this.txtShopPhone1.TabIndex = 21;
		System.Windows.Forms.TextBox textBox33 = this.txtShopEmail;
		location = new System.Drawing.Point(113, 175);
		textBox33.Location = location;
		this.txtShopEmail.MaxLength = 50;
		this.txtShopEmail.Name = "txtShopEmail";
		System.Windows.Forms.TextBox textBox34 = this.txtShopEmail;
		size = new System.Drawing.Size(121, 20);
		textBox34.Size = size;
		this.txtShopEmail.TabIndex = 19;
		this.txtShopEmail.Tag = "";
		this.dtpShopOpeningDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpShopOpeningDate;
		location = new System.Drawing.Point(113, 150);
		dateTimePicker3.Location = location;
		this.dtpShopOpeningDate.Name = "dtpShopOpeningDate";
		this.dtpShopOpeningDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpShopOpeningDate;
		size = new System.Drawing.Size(121, 20);
		dateTimePicker4.Size = size;
		this.dtpShopOpeningDate.TabIndex = 15;
		this.ddlShopType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.ddlShopType;
		location = new System.Drawing.Point(372, 124);
		comboBox17.Location = location;
		this.ddlShopType.Name = "ddlShopType";
		System.Windows.Forms.ComboBox comboBox18 = this.ddlShopType;
		size = new System.Drawing.Size(121, 21);
		comboBox18.Size = size;
		this.ddlShopType.TabIndex = 13;
		this.ddlShopType.Tag = "IsRequired";
		this.ddlShopGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox19 = this.ddlShopGroup;
		location = new System.Drawing.Point(113, 124);
		comboBox19.Location = location;
		this.ddlShopGroup.Name = "ddlShopGroup";
		System.Windows.Forms.ComboBox comboBox20 = this.ddlShopGroup;
		size = new System.Drawing.Size(121, 21);
		comboBox20.Size = size;
		this.ddlShopGroup.TabIndex = 11;
		this.ddlShopGroup.Tag = "IsRequired";
		this.ddlShopPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopPriority.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox21 = this.ddlShopPriority;
		location = new System.Drawing.Point(372, 99);
		comboBox21.Location = location;
		this.ddlShopPriority.Name = "ddlShopPriority";
		System.Windows.Forms.ComboBox comboBox22 = this.ddlShopPriority;
		size = new System.Drawing.Size(121, 21);
		comboBox22.Size = size;
		this.ddlShopPriority.TabIndex = 9;
		this.ddlShopPriority.Tag = "IsRequired";
		this.ddlShopCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox23 = this.ddlShopCity;
		location = new System.Drawing.Point(113, 99);
		comboBox23.Location = location;
		this.ddlShopCity.Name = "ddlShopCity";
		System.Windows.Forms.ComboBox comboBox24 = this.ddlShopCity;
		size = new System.Drawing.Size(121, 21);
		comboBox24.Size = size;
		this.ddlShopCity.TabIndex = 7;
		this.ddlShopCity.Tag = "IsRequired";
		System.Windows.Forms.Label label93 = this.lblAddress;
		location = new System.Drawing.Point(7, 44);
		label93.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label94 = this.lblAddress;
		size = new System.Drawing.Size(100, 15);
		label94.Size = size;
		this.lblAddress.TabIndex = 4;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.Label label95 = this.lblSortOrder;
		location = new System.Drawing.Point(7, 224);
		label95.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label96 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label96.Size = size;
		this.lblSortOrder.TabIndex = 24;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.Label label97 = this.lblCode;
		location = new System.Drawing.Point(331, 19);
		label97.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label98 = this.lblCode;
		size = new System.Drawing.Size(96, 15);
		label98.Size = size;
		this.lblCode.TabIndex = 2;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox35 = this.txtAddress;
		location = new System.Drawing.Point(113, 44);
		textBox35.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox36 = this.txtAddress;
		size = new System.Drawing.Size(380, 49);
		textBox36.Size = size;
		this.txtAddress.TabIndex = 5;
		System.Windows.Forms.TextBox textBox37 = this.txtShopSortOrder;
		location = new System.Drawing.Point(113, 224);
		textBox37.Location = location;
		this.txtShopSortOrder.MaxLength = 9;
		this.txtShopSortOrder.Name = "txtShopSortOrder";
		System.Windows.Forms.TextBox textBox38 = this.txtShopSortOrder;
		size = new System.Drawing.Size(121, 20);
		textBox38.Size = size;
		this.txtShopSortOrder.TabIndex = 25;
		System.Windows.Forms.TextBox textBox39 = this.txtShopCode;
		location = new System.Drawing.Point(429, 19);
		textBox39.Location = location;
		this.txtShopCode.MaxLength = 6;
		this.txtShopCode.Name = "txtShopCode";
		System.Windows.Forms.TextBox textBox40 = this.txtShopCode;
		size = new System.Drawing.Size(63, 20);
		textBox40.Size = size;
		this.txtShopCode.TabIndex = 3;
		this.txtShopCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox41 = this.txtShopName;
		location = new System.Drawing.Point(113, 19);
		textBox41.Location = location;
		this.txtShopName.MaxLength = 50;
		this.txtShopName.Name = "txtShopName";
		System.Windows.Forms.TextBox textBox42 = this.txtShopName;
		size = new System.Drawing.Size(212, 20);
		textBox42.Size = size;
		this.txtShopName.TabIndex = 1;
		this.txtShopName.Tag = "IsRequired";
		System.Windows.Forms.Label label99 = this.lblName;
		location = new System.Drawing.Point(7, 19);
		label99.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label100 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label100.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.TabPgShopEmployees.Controls.Add(this.GroupBox12);
		this.TabPgShopEmployees.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabPgShopEmployees = this.TabPgShopEmployees;
		location = new System.Drawing.Point(4, 22);
		tabPgShopEmployees.Location = location;
		this.TabPgShopEmployees.Name = "TabPgShopEmployees";
		System.Windows.Forms.TabPage tabPgShopEmployees2 = this.TabPgShopEmployees;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShopEmployees2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShopEmployees3 = this.TabPgShopEmployees;
		size = new System.Drawing.Size(1020, 560);
		tabPgShopEmployees3.Size = size;
		this.TabPgShopEmployees.TabIndex = 1;
		this.TabPgShopEmployees.Text = "Employees";
		this.TabPgShopEmployees.UseVisualStyleBackColor = true;
		this.GroupBox12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox12.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox12.Controls.Add(this.grdShopEmployees);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox12;
		location = new System.Drawing.Point(9, 278);
		groupBox27.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox12;
		size = new System.Drawing.Size(1003, 236);
		groupBox28.Size = size;
		this.GroupBox12.TabIndex = 21;
		this.GroupBox12.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdShopEmployees;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdShopEmployees.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShopEmployees.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdShopEmployees.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopEmployees.EmptyRows = true;
		this.grdShopEmployees.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShopEmployees.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdShopEmployees;
		location = new System.Drawing.Point(4, 40);
		gridEX.Location = location;
		this.grdShopEmployees.Name = "grdShopEmployees";
		this.grdShopEmployees.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdShopEmployees;
		size = new System.Drawing.Size(996, 190);
		gridEX2.Size = size;
		this.grdShopEmployees.TabIndex = 7;
		this.grdShopEmployees.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopEmployees.Tag = "";
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.lblCommissionType);
		this.GroupBox7.Controls.Add(this.lblSPCommission);
		this.GroupBox7.Controls.Add(this.txtSPCommission);
		this.GroupBox7.Controls.Add(this.lnkANum);
		this.GroupBox7.Controls.Add(this.txtShopEmployeeRegNumber);
		this.GroupBox7.Controls.Add(this.txtShopEmployeePhone);
		this.GroupBox7.Controls.Add(this.txtShopEmployeeEmail);
		this.GroupBox7.Controls.Add(this.lblEmployeeRegNumber);
		this.GroupBox7.Controls.Add(this.lblEmployeePhone);
		this.GroupBox7.Controls.Add(this.lblEmployeeEmail);
		this.GroupBox7.Controls.Add(this.lblEmployeeEndDate);
		this.GroupBox7.Controls.Add(this.lblEmployeeStartDate);
		this.GroupBox7.Controls.Add(this.chkSetAsSalesPerson);
		this.GroupBox7.Controls.Add(this.dtpEmployeeEndDate);
		this.GroupBox7.Controls.Add(this.dtpEmployeeStartDate);
		this.GroupBox7.Controls.Add(this.txtEmployeeSalary);
		this.GroupBox7.Controls.Add(this.cmbUser);
		this.GroupBox7.Controls.Add(this.ddlEmployeeType);
		this.GroupBox7.Controls.Add(this.lblShopInfo1);
		this.GroupBox7.Controls.Add(this.lblEmployeeSalary);
		this.GroupBox7.Controls.Add(this.lblEmployeeCode);
		this.GroupBox7.Controls.Add(this.lblEmployeeName);
		this.GroupBox7.Controls.Add(this.txtShopEmployeeCode);
		this.GroupBox7.Controls.Add(this.Label8);
		this.GroupBox7.Controls.Add(this.txtShopEmployeeName);
		this.GroupBox7.Controls.Add(this.lblEmployeeType);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox7;
		location = new System.Drawing.Point(9, 6);
		groupBox29.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox7;
		size = new System.Drawing.Size(1003, 266);
		groupBox30.Size = size;
		this.GroupBox7.TabIndex = 5;
		this.GroupBox7.TabStop = false;
		this.lblCommissionType.AutoSize = true;
		this.lblCommissionType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label101 = this.lblCommissionType;
		location = new System.Drawing.Point(745, 144);
		label101.Location = location;
		this.lblCommissionType.Name = "lblCommissionType";
		System.Windows.Forms.Label label102 = this.lblCommissionType;
		size = new System.Drawing.Size(16, 13);
		label102.Size = size;
		this.lblCommissionType.TabIndex = 30;
		this.lblCommissionType.Text = "%";
		System.Windows.Forms.Label label103 = this.lblSPCommission;
		location = new System.Drawing.Point(446, 143);
		label103.Location = location;
		this.lblSPCommission.Name = "lblSPCommission";
		System.Windows.Forms.Label label104 = this.lblSPCommission;
		size = new System.Drawing.Size(130, 15);
		label104.Size = size;
		this.lblSPCommission.TabIndex = 29;
		this.lblSPCommission.Text = "Salesperson Commission";
		System.Windows.Forms.TextBox textBox43 = this.txtSPCommission;
		location = new System.Drawing.Point(582, 138);
		textBox43.Location = location;
		this.txtSPCommission.MaxLength = 9;
		this.txtSPCommission.Name = "txtSPCommission";
		System.Windows.Forms.TextBox textBox44 = this.txtSPCommission;
		size = new System.Drawing.Size(156, 20);
		textBox44.Size = size;
		this.txtSPCommission.TabIndex = 13;
		this.lnkANum.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkANum;
		location = new System.Drawing.Point(331, 118);
		linkLabel.Location = location;
		this.lnkANum.Name = "lnkANum";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkANum;
		size = new System.Drawing.Size(94, 13);
		linkLabel2.Size = size;
		this.lnkANum.TabIndex = 27;
		this.lnkANum.TabStop = true;
		this.lnkANum.Text = "License A Number";
		this.lnkANum.Visible = false;
		System.Windows.Forms.TextBox textBox45 = this.txtShopEmployeeRegNumber;
		location = new System.Drawing.Point(526, 112);
		textBox45.Location = location;
		this.txtShopEmployeeRegNumber.Name = "txtShopEmployeeRegNumber";
		System.Windows.Forms.TextBox textBox46 = this.txtShopEmployeeRegNumber;
		size = new System.Drawing.Size(212, 20);
		textBox46.Size = size;
		this.txtShopEmployeeRegNumber.TabIndex = 12;
		System.Windows.Forms.TextBox textBox47 = this.txtShopEmployeePhone;
		location = new System.Drawing.Point(526, 86);
		textBox47.Location = location;
		this.txtShopEmployeePhone.Name = "txtShopEmployeePhone";
		System.Windows.Forms.TextBox textBox48 = this.txtShopEmployeePhone;
		size = new System.Drawing.Size(212, 20);
		textBox48.Size = size;
		this.txtShopEmployeePhone.TabIndex = 11;
		System.Windows.Forms.TextBox textBox49 = this.txtShopEmployeeEmail;
		location = new System.Drawing.Point(526, 58);
		textBox49.Location = location;
		this.txtShopEmployeeEmail.Name = "txtShopEmployeeEmail";
		System.Windows.Forms.TextBox textBox50 = this.txtShopEmployeeEmail;
		size = new System.Drawing.Size(212, 20);
		textBox50.Size = size;
		this.txtShopEmployeeEmail.TabIndex = 10;
		System.Windows.Forms.Label label105 = this.lblEmployeeRegNumber;
		location = new System.Drawing.Point(446, 117);
		label105.Location = location;
		this.lblEmployeeRegNumber.Name = "lblEmployeeRegNumber";
		System.Windows.Forms.Label label106 = this.lblEmployeeRegNumber;
		size = new System.Drawing.Size(100, 15);
		label106.Size = size;
		this.lblEmployeeRegNumber.TabIndex = 23;
		this.lblEmployeeRegNumber.Text = "Registration No.";
		System.Windows.Forms.Label label107 = this.lblEmployeePhone;
		location = new System.Drawing.Point(446, 87);
		label107.Location = location;
		this.lblEmployeePhone.Name = "lblEmployeePhone";
		System.Windows.Forms.Label label108 = this.lblEmployeePhone;
		size = new System.Drawing.Size(100, 15);
		label108.Size = size;
		this.lblEmployeePhone.TabIndex = 22;
		this.lblEmployeePhone.Text = "Phone No.";
		System.Windows.Forms.Label label109 = this.lblEmployeeEmail;
		location = new System.Drawing.Point(446, 56);
		label109.Location = location;
		this.lblEmployeeEmail.Name = "lblEmployeeEmail";
		System.Windows.Forms.Label label110 = this.lblEmployeeEmail;
		size = new System.Drawing.Size(100, 15);
		label110.Size = size;
		this.lblEmployeeEmail.TabIndex = 21;
		this.lblEmployeeEmail.Text = "Email";
		System.Windows.Forms.Label label111 = this.lblEmployeeEndDate;
		location = new System.Drawing.Point(8, 190);
		label111.Location = location;
		this.lblEmployeeEndDate.Name = "lblEmployeeEndDate";
		System.Windows.Forms.Label label112 = this.lblEmployeeEndDate;
		size = new System.Drawing.Size(100, 15);
		label112.Size = size;
		this.lblEmployeeEndDate.TabIndex = 20;
		this.lblEmployeeEndDate.Text = "End Date";
		System.Windows.Forms.Label label113 = this.lblEmployeeStartDate;
		location = new System.Drawing.Point(8, 164);
		label113.Location = location;
		this.lblEmployeeStartDate.Name = "lblEmployeeStartDate";
		System.Windows.Forms.Label label114 = this.lblEmployeeStartDate;
		size = new System.Drawing.Size(100, 15);
		label114.Size = size;
		this.lblEmployeeStartDate.TabIndex = 19;
		this.lblEmployeeStartDate.Text = "Start Date";
		this.chkSetAsSalesPerson.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox45 = this.chkSetAsSalesPerson;
		location = new System.Drawing.Point(6, 214);
		checkBox45.Location = location;
		this.chkSetAsSalesPerson.Name = "chkSetAsSalesPerson";
		System.Windows.Forms.CheckBox checkBox46 = this.chkSetAsSalesPerson;
		size = new System.Drawing.Size(226, 17);
		checkBox46.Size = size;
		this.chkSetAsSalesPerson.TabIndex = 8;
		this.chkSetAsSalesPerson.Text = "Set As Sales Person";
		this.chkSetAsSalesPerson.UseVisualStyleBackColor = true;
		this.dtpEmployeeEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpEmployeeEndDate;
		location = new System.Drawing.Point(113, 190);
		dateTimePicker5.Location = location;
		this.dtpEmployeeEndDate.Name = "dtpEmployeeEndDate";
		this.dtpEmployeeEndDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpEmployeeEndDate;
		size = new System.Drawing.Size(119, 20);
		dateTimePicker6.Size = size;
		this.dtpEmployeeEndDate.TabIndex = 7;
		this.dtpEmployeeStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpEmployeeStartDate;
		location = new System.Drawing.Point(113, 164);
		dateTimePicker7.Location = location;
		this.dtpEmployeeStartDate.Name = "dtpEmployeeStartDate";
		this.dtpEmployeeStartDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpEmployeeStartDate;
		size = new System.Drawing.Size(119, 20);
		dateTimePicker8.Size = size;
		this.dtpEmployeeStartDate.TabIndex = 6;
		System.Windows.Forms.TextBox textBox51 = this.txtEmployeeSalary;
		location = new System.Drawing.Point(113, 138);
		textBox51.Location = location;
		this.txtEmployeeSalary.MaxLength = 9;
		this.txtEmployeeSalary.Name = "txtEmployeeSalary";
		System.Windows.Forms.TextBox textBox52 = this.txtEmployeeSalary;
		size = new System.Drawing.Size(212, 20);
		textBox52.Size = size;
		this.txtEmployeeSalary.TabIndex = 5;
		this.cmbUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbUser.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox25 = this.cmbUser;
		location = new System.Drawing.Point(113, 237);
		comboBox25.Location = location;
		this.cmbUser.Name = "cmbUser";
		System.Windows.Forms.ComboBox comboBox26 = this.cmbUser;
		size = new System.Drawing.Size(119, 21);
		comboBox26.Size = size;
		this.cmbUser.TabIndex = 9;
		this.cmbUser.Tag = "IsRequired";
		this.ddlEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlEmployeeType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox27 = this.ddlEmployeeType;
		location = new System.Drawing.Point(113, 111);
		comboBox27.Location = location;
		this.ddlEmployeeType.Name = "ddlEmployeeType";
		System.Windows.Forms.ComboBox comboBox28 = this.ddlEmployeeType;
		size = new System.Drawing.Size(212, 21);
		comboBox28.Size = size;
		this.ddlEmployeeType.TabIndex = 4;
		this.ddlEmployeeType.Tag = "IsRequired";
		this.lblShopInfo1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo1.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label115 = this.lblShopInfo1;
		location = new System.Drawing.Point(2, 8);
		label115.Location = location;
		this.lblShopInfo1.Name = "lblShopInfo1";
		System.Windows.Forms.Label label116 = this.lblShopInfo1;
		size = new System.Drawing.Size(1000, 40);
		label116.Size = size;
		this.lblShopInfo1.TabIndex = 9;
		this.lblShopInfo1.Text = "Selected Shop Info";
		this.lblShopInfo1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label117 = this.lblEmployeeSalary;
		location = new System.Drawing.Point(8, 138);
		label117.Location = location;
		this.lblEmployeeSalary.Name = "lblEmployeeSalary";
		System.Windows.Forms.Label label118 = this.lblEmployeeSalary;
		size = new System.Drawing.Size(100, 15);
		label118.Size = size;
		this.lblEmployeeSalary.TabIndex = 150;
		this.lblEmployeeSalary.Text = "Salary";
		System.Windows.Forms.Label label119 = this.lblEmployeeCode;
		location = new System.Drawing.Point(8, 85);
		label119.Location = location;
		this.lblEmployeeCode.Name = "lblEmployeeCode";
		System.Windows.Forms.Label label120 = this.lblEmployeeCode;
		size = new System.Drawing.Size(100, 15);
		label120.Size = size;
		this.lblEmployeeCode.TabIndex = 7;
		this.lblEmployeeCode.Text = "Code";
		System.Windows.Forms.Label label121 = this.lblEmployeeName;
		location = new System.Drawing.Point(8, 59);
		label121.Location = location;
		this.lblEmployeeName.Name = "lblEmployeeName";
		System.Windows.Forms.Label label122 = this.lblEmployeeName;
		size = new System.Drawing.Size(100, 15);
		label122.Size = size;
		this.lblEmployeeName.TabIndex = 6;
		this.lblEmployeeName.Text = "Name";
		System.Windows.Forms.TextBox textBox53 = this.txtShopEmployeeCode;
		location = new System.Drawing.Point(113, 85);
		textBox53.Location = location;
		this.txtShopEmployeeCode.MaxLength = 50;
		this.txtShopEmployeeCode.Name = "txtShopEmployeeCode";
		System.Windows.Forms.TextBox textBox54 = this.txtShopEmployeeCode;
		size = new System.Drawing.Size(212, 20);
		textBox54.Size = size;
		this.txtShopEmployeeCode.TabIndex = 3;
		this.txtShopEmployeeCode.Tag = "IsRequired";
		System.Windows.Forms.Label label123 = this.Label8;
		location = new System.Drawing.Point(7, 239);
		label123.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label124 = this.Label8;
		size = new System.Drawing.Size(100, 15);
		label124.Size = size;
		this.Label8.TabIndex = 110;
		this.Label8.Text = "Attach User";
		System.Windows.Forms.TextBox textBox55 = this.txtShopEmployeeName;
		location = new System.Drawing.Point(113, 59);
		textBox55.Location = location;
		this.txtShopEmployeeName.MaxLength = 50;
		this.txtShopEmployeeName.Name = "txtShopEmployeeName";
		System.Windows.Forms.TextBox textBox56 = this.txtShopEmployeeName;
		size = new System.Drawing.Size(212, 20);
		textBox56.Size = size;
		this.txtShopEmployeeName.TabIndex = 2;
		this.txtShopEmployeeName.Tag = "IsRequired";
		System.Windows.Forms.Label label125 = this.lblEmployeeType;
		location = new System.Drawing.Point(7, 113);
		label125.Location = location;
		this.lblEmployeeType.Name = "lblEmployeeType";
		System.Windows.Forms.Label label126 = this.lblEmployeeType;
		size = new System.Drawing.Size(100, 15);
		label126.Size = size;
		this.lblEmployeeType.TabIndex = 100;
		this.lblEmployeeType.Text = "Type";
		this.TabPgShopAccounts.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgShopAccounts = this.TabPgShopAccounts;
		location = new System.Drawing.Point(4, 22);
		tabPgShopAccounts.Location = location;
		this.TabPgShopAccounts.Name = "TabPgShopAccounts";
		System.Windows.Forms.TabPage tabPgShopAccounts2 = this.TabPgShopAccounts;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShopAccounts2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShopAccounts3 = this.TabPgShopAccounts;
		size = new System.Drawing.Size(1020, 560);
		tabPgShopAccounts3.Size = size;
		this.TabPgShopAccounts.TabIndex = 2;
		this.TabPgShopAccounts.Text = "Accounts";
		this.TabPgShopAccounts.UseVisualStyleBackColor = true;
		this.GroupBox8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox8.Controls.Add(this.grdShopAccounts);
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox8.Controls.Add(this.lblShopInfo2);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox8;
		location = new System.Drawing.Point(9, 6);
		groupBox31.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox8;
		size = new System.Drawing.Size(1003, 512);
		groupBox32.Size = size;
		this.GroupBox8.TabIndex = 6;
		this.GroupBox8.TabStop = false;
		this.grdShopAccounts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdShopAccounts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopAccounts.EmptyRows = true;
		this.grdShopAccounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShopAccounts.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdShopAccounts;
		location = new System.Drawing.Point(6, 85);
		gridEX3.Location = location;
		this.grdShopAccounts.Name = "grdShopAccounts";
		this.grdShopAccounts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdShopAccounts;
		size = new System.Drawing.Size(991, 421);
		gridEX4.Size = size;
		this.grdShopAccounts.TabIndex = 12;
		this.grdShopAccounts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopAccounts.Tag = "";
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdShopAccounts;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 10;
		this.lblShopInfo2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo2.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label127 = this.lblShopInfo2;
		location = new System.Drawing.Point(2, 8);
		label127.Location = location;
		this.lblShopInfo2.Name = "lblShopInfo2";
		System.Windows.Forms.Label label128 = this.lblShopInfo2;
		size = new System.Drawing.Size(1000, 40);
		label128.Size = size;
		this.lblShopInfo2.TabIndex = 9;
		this.lblShopInfo2.Text = "Selected Shop Info";
		this.lblShopInfo2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgFranchiseDiscount.Controls.Add(this.GroupBox9);
		System.Windows.Forms.TabPage tabPgFranchiseDiscount = this.TabPgFranchiseDiscount;
		location = new System.Drawing.Point(4, 22);
		tabPgFranchiseDiscount.Location = location;
		this.TabPgFranchiseDiscount.Name = "TabPgFranchiseDiscount";
		System.Windows.Forms.TabPage tabPgFranchiseDiscount2 = this.TabPgFranchiseDiscount;
		margin = new System.Windows.Forms.Padding(3);
		tabPgFranchiseDiscount2.Padding = margin;
		System.Windows.Forms.TabPage tabPgFranchiseDiscount3 = this.TabPgFranchiseDiscount;
		size = new System.Drawing.Size(1020, 560);
		tabPgFranchiseDiscount3.Size = size;
		this.TabPgFranchiseDiscount.TabIndex = 3;
		this.TabPgFranchiseDiscount.Text = "Franchise Discount";
		this.TabPgFranchiseDiscount.UseVisualStyleBackColor = true;
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox9.Controls.Add(this.GroupBox4);
		this.GroupBox9.Controls.Add(this.chkShowHistory);
		this.GroupBox9.Controls.Add(this.grdFranchiseDiscounts);
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox9.Controls.Add(this.lblShopInfo3);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox9;
		location = new System.Drawing.Point(9, 6);
		groupBox33.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox9;
		size = new System.Drawing.Size(1003, 512);
		groupBox34.Size = size;
		this.GroupBox9.TabIndex = 7;
		this.GroupBox9.TabStop = false;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox4.Controls.Add(this.Label29);
		this.GroupBox4.Controls.Add(this.Label22);
		this.GroupBox4.Controls.Add(this.Label21);
		this.GroupBox4.Controls.Add(this.Label20);
		this.GroupBox4.Controls.Add(this.txtSaleMarktHO);
		this.GroupBox4.Controls.Add(this.txtAdjDiscntHO);
		this.GroupBox4.Controls.Add(this.txtSalesPrdctsHO);
		this.GroupBox4.Controls.Add(this.txtrglesalesHO);
		this.GroupBox4.Controls.Add(this.txtAdjDiscntShop);
		this.GroupBox4.Controls.Add(this.txtSaleMarktShop);
		this.GroupBox4.Controls.Add(this.txtSalesPrdctsShop);
		this.GroupBox4.Controls.Add(this.txtRglrSalesShop);
		this.GroupBox4.Controls.Add(this.Label19);
		this.GroupBox4.Controls.Add(this.Label18);
		this.GroupBox4.Controls.Add(this.Label17);
		this.GroupBox4.Controls.Add(this.Label16);
		this.GroupBox4.Controls.Add(this.lstLineItem);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox4;
		location = new System.Drawing.Point(6, 82);
		groupBox35.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox4;
		size = new System.Drawing.Size(132, 424);
		groupBox36.Size = size;
		this.GroupBox4.TabIndex = 13;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Line Item";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label129 = this.Label29;
		location = new System.Drawing.Point(166, 138);
		label129.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label130 = this.Label29;
		size = new System.Drawing.Size(54, 13);
		label130.Size = size;
		this.Label29.TabIndex = 16;
		this.Label29.Text = "HO Share";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label131 = this.Label22;
		location = new System.Drawing.Point(166, 109);
		label131.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label132 = this.Label22;
		size = new System.Drawing.Size(63, 13);
		label132.Size = size;
		this.Label22.TabIndex = 15;
		this.Label22.Text = "Shop Share";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label133 = this.Label21;
		location = new System.Drawing.Point(166, 70);
		label133.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label134 = this.Label21;
		size = new System.Drawing.Size(54, 13);
		label134.Size = size;
		this.Label21.TabIndex = 14;
		this.Label21.Text = "HO Share";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label135 = this.Label20;
		location = new System.Drawing.Point(166, 37);
		label135.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label136 = this.Label20;
		size = new System.Drawing.Size(63, 13);
		label136.Size = size;
		this.Label20.TabIndex = 13;
		this.Label20.Text = "Shop Share";
		System.Windows.Forms.TextBox textBox57 = this.txtSaleMarktHO;
		location = new System.Drawing.Point(390, 135);
		textBox57.Location = location;
		this.txtSaleMarktHO.Name = "txtSaleMarktHO";
		System.Windows.Forms.TextBox textBox58 = this.txtSaleMarktHO;
		size = new System.Drawing.Size(126, 20);
		textBox58.Size = size;
		this.txtSaleMarktHO.TabIndex = 12;
		System.Windows.Forms.TextBox textBox59 = this.txtAdjDiscntHO;
		location = new System.Drawing.Point(256, 135);
		textBox59.Location = location;
		this.txtAdjDiscntHO.Name = "txtAdjDiscntHO";
		System.Windows.Forms.TextBox textBox60 = this.txtAdjDiscntHO;
		size = new System.Drawing.Size(100, 20);
		textBox60.Size = size;
		this.txtAdjDiscntHO.TabIndex = 11;
		System.Windows.Forms.TextBox textBox61 = this.txtSalesPrdctsHO;
		location = new System.Drawing.Point(390, 63);
		textBox61.Location = location;
		this.txtSalesPrdctsHO.Name = "txtSalesPrdctsHO";
		System.Windows.Forms.TextBox textBox62 = this.txtSalesPrdctsHO;
		size = new System.Drawing.Size(126, 20);
		textBox62.Size = size;
		this.txtSalesPrdctsHO.TabIndex = 10;
		System.Windows.Forms.TextBox textBox63 = this.txtrglesalesHO;
		location = new System.Drawing.Point(256, 63);
		textBox63.Location = location;
		this.txtrglesalesHO.Name = "txtrglesalesHO";
		System.Windows.Forms.TextBox textBox64 = this.txtrglesalesHO;
		size = new System.Drawing.Size(100, 20);
		textBox64.Size = size;
		this.txtrglesalesHO.TabIndex = 9;
		System.Windows.Forms.TextBox textBox65 = this.txtAdjDiscntShop;
		location = new System.Drawing.Point(256, 109);
		textBox65.Location = location;
		this.txtAdjDiscntShop.Name = "txtAdjDiscntShop";
		System.Windows.Forms.TextBox textBox66 = this.txtAdjDiscntShop;
		size = new System.Drawing.Size(100, 20);
		textBox66.Size = size;
		this.txtAdjDiscntShop.TabIndex = 8;
		System.Windows.Forms.TextBox textBox67 = this.txtSaleMarktShop;
		location = new System.Drawing.Point(390, 109);
		textBox67.Location = location;
		this.txtSaleMarktShop.Name = "txtSaleMarktShop";
		System.Windows.Forms.TextBox textBox68 = this.txtSaleMarktShop;
		size = new System.Drawing.Size(126, 20);
		textBox68.Size = size;
		this.txtSaleMarktShop.TabIndex = 7;
		System.Windows.Forms.TextBox textBox69 = this.txtSalesPrdctsShop;
		location = new System.Drawing.Point(390, 37);
		textBox69.Location = location;
		this.txtSalesPrdctsShop.Name = "txtSalesPrdctsShop";
		System.Windows.Forms.TextBox textBox70 = this.txtSalesPrdctsShop;
		size = new System.Drawing.Size(126, 20);
		textBox70.Size = size;
		this.txtSalesPrdctsShop.TabIndex = 6;
		System.Windows.Forms.TextBox textBox71 = this.txtRglrSalesShop;
		location = new System.Drawing.Point(256, 37);
		textBox71.Location = location;
		this.txtRglrSalesShop.Name = "txtRglrSalesShop";
		System.Windows.Forms.TextBox textBox72 = this.txtRglrSalesShop;
		size = new System.Drawing.Size(100, 20);
		textBox72.Size = size;
		this.txtRglrSalesShop.TabIndex = 5;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label137 = this.Label19;
		location = new System.Drawing.Point(256, 93);
		label137.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label138 = this.Label19;
		size = new System.Drawing.Size(104, 13);
		label138.Size = size;
		this.Label19.TabIndex = 4;
		this.Label19.Text = "Adjustment Discount";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label139 = this.Label18;
		location = new System.Drawing.Point(385, 93);
		label139.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label140 = this.Label18;
		size = new System.Drawing.Size(134, 13);
		label140.Size = size;
		this.Label18.TabIndex = 3;
		this.Label18.Text = "Discount Sales (Marketing)";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label141 = this.Label17;
		location = new System.Drawing.Point(387, 22);
		label141.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label142 = this.Label17;
		size = new System.Drawing.Size(129, 13);
		label142.Size = size;
		this.Label17.TabIndex = 2;
		this.Label17.Text = "Discount Sales (Products)";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label143 = this.Label16;
		location = new System.Drawing.Point(253, 22);
		label143.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label144 = this.Label16;
		size = new System.Drawing.Size(73, 13);
		label144.Size = size;
		this.Label16.TabIndex = 1;
		this.Label16.Text = "Regular Sales";
		this.lstLineItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstLineItem.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstLineItem;
		location = new System.Drawing.Point(6, 19);
		listBox.Location = location;
		this.lstLineItem.Name = "lstLineItem";
		System.Windows.Forms.ListBox listBox2 = this.lstLineItem;
		size = new System.Drawing.Size(120, 381);
		listBox2.Size = size;
		this.lstLineItem.TabIndex = 0;
		this.chkShowHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkShowHistory.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox47 = this.chkShowHistory;
		location = new System.Drawing.Point(888, 59);
		checkBox47.Location = location;
		this.chkShowHistory.Name = "chkShowHistory";
		System.Windows.Forms.CheckBox checkBox48 = this.chkShowHistory;
		size = new System.Drawing.Size(109, 17);
		checkBox48.Size = size;
		this.chkShowHistory.TabIndex = 12;
		this.chkShowHistory.Text = "Show History";
		this.chkShowHistory.UseVisualStyleBackColor = true;
		this.grdFranchiseDiscounts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdFranchiseDiscounts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdFranchiseDiscounts.EmptyRows = true;
		this.grdFranchiseDiscounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdFranchiseDiscounts.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdFranchiseDiscounts;
		location = new System.Drawing.Point(144, 101);
		gridEX5.Location = location;
		this.grdFranchiseDiscounts.Name = "grdFranchiseDiscounts";
		this.grdFranchiseDiscounts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdFranchiseDiscounts;
		size = new System.Drawing.Size(853, 394);
		gridEX6.Size = size;
		this.grdFranchiseDiscounts.TabIndex = 11;
		this.grdFranchiseDiscounts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdFranchiseDiscounts.Tag = "NotSearchScreen";
		this.UiCtrlGridBar4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdFranchiseDiscounts;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(877, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar4.TabIndex = 10;
		this.lblShopInfo3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo3.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label145 = this.lblShopInfo3;
		location = new System.Drawing.Point(2, 8);
		label145.Location = location;
		this.lblShopInfo3.Name = "lblShopInfo3";
		System.Windows.Forms.Label label146 = this.lblShopInfo3;
		size = new System.Drawing.Size(1000, 40);
		label146.Size = size;
		this.lblShopInfo3.TabIndex = 9;
		this.lblShopInfo3.Text = "Selected Shop Info";
		this.lblShopInfo3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgShopCreditCard.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPgShopCreditCard = this.TabPgShopCreditCard;
		location = new System.Drawing.Point(4, 22);
		tabPgShopCreditCard.Location = location;
		this.TabPgShopCreditCard.Name = "TabPgShopCreditCard";
		System.Windows.Forms.TabPage tabPgShopCreditCard2 = this.TabPgShopCreditCard;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShopCreditCard2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShopCreditCard3 = this.TabPgShopCreditCard;
		size = new System.Drawing.Size(1020, 560);
		tabPgShopCreditCard3.Size = size;
		this.TabPgShopCreditCard.TabIndex = 4;
		this.TabPgShopCreditCard.Text = "Credit Cards";
		this.TabPgShopCreditCard.UseVisualStyleBackColor = true;
		this.GroupBox10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox10.Controls.Add(this.grdShopCreditCards);
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox10.Controls.Add(this.lblShopInfo4);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox10;
		location = new System.Drawing.Point(9, 6);
		groupBox37.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox10;
		size = new System.Drawing.Size(1003, 512);
		groupBox38.Size = size;
		this.GroupBox10.TabIndex = 7;
		this.GroupBox10.TabStop = false;
		this.grdShopCreditCards.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdShopCreditCards.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopCreditCards.EmptyRows = true;
		this.grdShopCreditCards.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShopCreditCards.GroupByBoxVisible = false;
		this.grdShopCreditCards.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdShopCreditCards;
		location = new System.Drawing.Point(6, 85);
		gridEX7.Location = location;
		this.grdShopCreditCards.Name = "grdShopCreditCards";
		this.grdShopCreditCards.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdShopCreditCards;
		size = new System.Drawing.Size(991, 421);
		gridEX8.Size = size;
		this.grdShopCreditCards.TabIndex = 12;
		this.grdShopCreditCards.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopCreditCards.Tag = "NotSearchScreen";
		this.UiCtrlGridBar5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdShopCreditCards;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar5.TabIndex = 10;
		this.lblShopInfo4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo4.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label147 = this.lblShopInfo4;
		location = new System.Drawing.Point(2, 8);
		label147.Location = location;
		this.lblShopInfo4.Name = "lblShopInfo4";
		System.Windows.Forms.Label label148 = this.lblShopInfo4;
		size = new System.Drawing.Size(1000, 40);
		label148.Size = size;
		this.lblShopInfo4.TabIndex = 9;
		this.lblShopInfo4.Text = "Selected Shop Info";
		this.lblShopInfo4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgShopLineItems.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgShopLineItems = this.TabPgShopLineItems;
		location = new System.Drawing.Point(4, 22);
		tabPgShopLineItems.Location = location;
		this.TabPgShopLineItems.Name = "TabPgShopLineItems";
		System.Windows.Forms.TabPage tabPgShopLineItems2 = this.TabPgShopLineItems;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShopLineItems2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShopLineItems3 = this.TabPgShopLineItems;
		size = new System.Drawing.Size(1020, 560);
		tabPgShopLineItems3.Size = size;
		this.TabPgShopLineItems.TabIndex = 6;
		this.TabPgShopLineItems.Text = "Line Items";
		this.TabPgShopLineItems.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.grdShopLineItms);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar6);
		this.GroupBox1.Controls.Add(this.lblShopInfo6);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox39.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 512);
		groupBox40.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grdShopLineItms.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdShopLineItms.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopLineItms.EmptyRows = true;
		this.grdShopLineItms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShopLineItms.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdShopLineItms;
		location = new System.Drawing.Point(6, 85);
		gridEX9.Location = location;
		this.grdShopLineItms.Name = "grdShopLineItms";
		this.grdShopLineItms.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdShopLineItms;
		size = new System.Drawing.Size(991, 421);
		gridEX10.Size = size;
		this.grdShopLineItms.TabIndex = 2;
		this.grdShopLineItms.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopLineItms.Tag = "NotSearchScreen";
		this.UiCtrlGridBar6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar6;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar6.MyGrid = this.grdShopLineItms;
		this.UiCtrlGridBar6.Name = "UiCtrlGridBar6";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar6;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar6.TabIndex = 1;
		this.lblShopInfo6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo6.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label149 = this.lblShopInfo6;
		location = new System.Drawing.Point(2, 8);
		label149.Location = location;
		this.lblShopInfo6.Name = "lblShopInfo6";
		System.Windows.Forms.Label label150 = this.lblShopInfo6;
		size = new System.Drawing.Size(1000, 40);
		label150.Size = size;
		this.lblShopInfo6.TabIndex = 0;
		this.lblShopInfo6.Text = "Selected Shop Info";
		this.lblShopInfo6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabPgShopArea.Controls.Add(this.GroupBox13);
		System.Windows.Forms.TabPage tabPgShopArea = this.TabPgShopArea;
		location = new System.Drawing.Point(4, 22);
		tabPgShopArea.Location = location;
		this.TabPgShopArea.Name = "TabPgShopArea";
		System.Windows.Forms.TabPage tabPgShopArea2 = this.TabPgShopArea;
		size = new System.Drawing.Size(1020, 560);
		tabPgShopArea2.Size = size;
		this.TabPgShopArea.TabIndex = 8;
		this.TabPgShopArea.Text = "Shop Area";
		this.TabPgShopArea.UseVisualStyleBackColor = true;
		this.GroupBox13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox13.Controls.Add(this.Label44);
		this.GroupBox13.Controls.Add(this.txtShopMaxValue);
		this.GroupBox13.Controls.Add(this.Label43);
		this.GroupBox13.Controls.Add(this.txtShopMaxQuantity);
		this.GroupBox13.Controls.Add(this.chkForCompleteShop);
		this.GroupBox13.Controls.Add(this.GroupBox14);
		this.GroupBox13.Controls.Add(this.GroupBox15);
		this.GroupBox13.Controls.Add(this.lblShopInfo7);
		this.GroupBox13.Controls.Add(this.Label38);
		this.GroupBox13.Controls.Add(this.txtShopArea);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox13;
		location = new System.Drawing.Point(9, 6);
		groupBox41.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox13;
		size = new System.Drawing.Size(1003, 518);
		groupBox42.Size = size;
		this.GroupBox13.TabIndex = 6;
		this.GroupBox13.TabStop = false;
		System.Windows.Forms.Label label151 = this.Label44;
		location = new System.Drawing.Point(234, 125);
		label151.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label152 = this.Label44;
		size = new System.Drawing.Size(58, 15);
		label152.Size = size;
		this.Label44.TabIndex = 26;
		this.Label44.Text = "Max Value";
		System.Windows.Forms.TextBox textBox73 = this.txtShopMaxValue;
		location = new System.Drawing.Point(304, 122);
		textBox73.Location = location;
		this.txtShopMaxValue.MaxLength = 7;
		this.txtShopMaxValue.Name = "txtShopMaxValue";
		System.Windows.Forms.TextBox textBox74 = this.txtShopMaxValue;
		size = new System.Drawing.Size(212, 20);
		textBox74.Size = size;
		this.txtShopMaxValue.TabIndex = 6;
		this.txtShopMaxValue.Tag = "";
		System.Windows.Forms.Label label153 = this.Label43;
		location = new System.Drawing.Point(234, 99);
		label153.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label154 = this.Label43;
		size = new System.Drawing.Size(70, 15);
		label154.Size = size;
		this.Label43.TabIndex = 24;
		this.Label43.Text = "Max Quantity";
		System.Windows.Forms.TextBox textBox75 = this.txtShopMaxQuantity;
		location = new System.Drawing.Point(304, 96);
		textBox75.Location = location;
		this.txtShopMaxQuantity.MaxLength = 7;
		this.txtShopMaxQuantity.Name = "txtShopMaxQuantity";
		System.Windows.Forms.TextBox textBox76 = this.txtShopMaxQuantity;
		size = new System.Drawing.Size(212, 20);
		textBox76.Size = size;
		this.txtShopMaxQuantity.TabIndex = 5;
		this.txtShopMaxQuantity.Tag = "";
		this.chkForCompleteShop.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox49 = this.chkForCompleteShop;
		location = new System.Drawing.Point(522, 72);
		checkBox49.Location = location;
		this.chkForCompleteShop.Name = "chkForCompleteShop";
		System.Windows.Forms.CheckBox checkBox50 = this.chkForCompleteShop;
		size = new System.Drawing.Size(116, 17);
		checkBox50.Size = size;
		this.chkForCompleteShop.TabIndex = 4;
		this.chkForCompleteShop.Text = "For Complete Shop";
		this.chkForCompleteShop.UseVisualStyleBackColor = true;
		this.GroupBox14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox14.Controls.Add(this.grdShopArea);
		this.GroupBox14.Controls.Add(this.UiCtrlGridBar7);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox14;
		location = new System.Drawing.Point(143, 148);
		groupBox43.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox14;
		size = new System.Drawing.Size(858, 364);
		groupBox44.Size = size;
		this.GroupBox14.TabIndex = 22;
		this.GroupBox14.TabStop = false;
		this.grdShopArea.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShopArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdShopArea.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopArea.EmptyRows = true;
		this.grdShopArea.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShopArea.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdShopArea;
		location = new System.Drawing.Point(6, 38);
		gridEX11.Location = location;
		this.grdShopArea.Name = "grdShopArea";
		this.grdShopArea.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdShopArea;
		size = new System.Drawing.Size(848, 316);
		gridEX12.Size = size;
		this.grdShopArea.TabIndex = 4;
		this.grdShopArea.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopArea.Tag = "NotSearchScreen";
		this.UiCtrlGridBar7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar7;
		location = new System.Drawing.Point(6, 7);
		uiCtrlGridBar12.Location = location;
		this.UiCtrlGridBar7.MyGrid = this.grdShopArea;
		this.UiCtrlGridBar7.Name = "UiCtrlGridBar7";
		Candela.uiCtrlGridBar uiCtrlGridBar13 = this.UiCtrlGridBar7;
		size = new System.Drawing.Size(846, 25);
		uiCtrlGridBar13.Size = size;
		this.UiCtrlGridBar7.TabIndex = 3;
		this.GroupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox15.Controls.Add(this.Label30);
		this.GroupBox15.Controls.Add(this.Label31);
		this.GroupBox15.Controls.Add(this.Label34);
		this.GroupBox15.Controls.Add(this.Label37);
		this.GroupBox15.Controls.Add(this.TextBox1);
		this.GroupBox15.Controls.Add(this.TextBox3);
		this.GroupBox15.Controls.Add(this.TextBox4);
		this.GroupBox15.Controls.Add(this.TextBox5);
		this.GroupBox15.Controls.Add(this.TextBox6);
		this.GroupBox15.Controls.Add(this.TextBox7);
		this.GroupBox15.Controls.Add(this.TextBox8);
		this.GroupBox15.Controls.Add(this.TextBox9);
		this.GroupBox15.Controls.Add(this.Label39);
		this.GroupBox15.Controls.Add(this.Label40);
		this.GroupBox15.Controls.Add(this.Label41);
		this.GroupBox15.Controls.Add(this.Label42);
		this.GroupBox15.Controls.Add(this.lstLineItemArea);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox15;
		location = new System.Drawing.Point(6, 51);
		groupBox45.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox15;
		size = new System.Drawing.Size(132, 461);
		groupBox46.Size = size;
		this.GroupBox15.TabIndex = 14;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "Line Item";
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label155 = this.Label30;
		location = new System.Drawing.Point(166, 138);
		label155.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label156 = this.Label30;
		size = new System.Drawing.Size(54, 13);
		label156.Size = size;
		this.Label30.TabIndex = 16;
		this.Label30.Text = "HO Share";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label157 = this.Label31;
		location = new System.Drawing.Point(166, 109);
		label157.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label158 = this.Label31;
		size = new System.Drawing.Size(63, 13);
		label158.Size = size;
		this.Label31.TabIndex = 15;
		this.Label31.Text = "Shop Share";
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label159 = this.Label34;
		location = new System.Drawing.Point(166, 70);
		label159.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label160 = this.Label34;
		size = new System.Drawing.Size(54, 13);
		label160.Size = size;
		this.Label34.TabIndex = 14;
		this.Label34.Text = "HO Share";
		this.Label37.AutoSize = true;
		System.Windows.Forms.Label label161 = this.Label37;
		location = new System.Drawing.Point(166, 37);
		label161.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label162 = this.Label37;
		size = new System.Drawing.Size(63, 13);
		label162.Size = size;
		this.Label37.TabIndex = 13;
		this.Label37.Text = "Shop Share";
		System.Windows.Forms.TextBox textBox77 = this.TextBox1;
		location = new System.Drawing.Point(390, 135);
		textBox77.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox78 = this.TextBox1;
		size = new System.Drawing.Size(126, 20);
		textBox78.Size = size;
		this.TextBox1.TabIndex = 12;
		System.Windows.Forms.TextBox textBox79 = this.TextBox3;
		location = new System.Drawing.Point(256, 135);
		textBox79.Location = location;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox80 = this.TextBox3;
		size = new System.Drawing.Size(100, 20);
		textBox80.Size = size;
		this.TextBox3.TabIndex = 11;
		System.Windows.Forms.TextBox textBox81 = this.TextBox4;
		location = new System.Drawing.Point(390, 63);
		textBox81.Location = location;
		this.TextBox4.Name = "TextBox4";
		System.Windows.Forms.TextBox textBox82 = this.TextBox4;
		size = new System.Drawing.Size(126, 20);
		textBox82.Size = size;
		this.TextBox4.TabIndex = 10;
		System.Windows.Forms.TextBox textBox83 = this.TextBox5;
		location = new System.Drawing.Point(256, 63);
		textBox83.Location = location;
		this.TextBox5.Name = "TextBox5";
		System.Windows.Forms.TextBox textBox84 = this.TextBox5;
		size = new System.Drawing.Size(100, 20);
		textBox84.Size = size;
		this.TextBox5.TabIndex = 9;
		System.Windows.Forms.TextBox textBox85 = this.TextBox6;
		location = new System.Drawing.Point(256, 109);
		textBox85.Location = location;
		this.TextBox6.Name = "TextBox6";
		System.Windows.Forms.TextBox textBox86 = this.TextBox6;
		size = new System.Drawing.Size(100, 20);
		textBox86.Size = size;
		this.TextBox6.TabIndex = 8;
		System.Windows.Forms.TextBox textBox87 = this.TextBox7;
		location = new System.Drawing.Point(390, 109);
		textBox87.Location = location;
		this.TextBox7.Name = "TextBox7";
		System.Windows.Forms.TextBox textBox88 = this.TextBox7;
		size = new System.Drawing.Size(126, 20);
		textBox88.Size = size;
		this.TextBox7.TabIndex = 7;
		System.Windows.Forms.TextBox textBox89 = this.TextBox8;
		location = new System.Drawing.Point(390, 37);
		textBox89.Location = location;
		this.TextBox8.Name = "TextBox8";
		System.Windows.Forms.TextBox textBox90 = this.TextBox8;
		size = new System.Drawing.Size(126, 20);
		textBox90.Size = size;
		this.TextBox8.TabIndex = 6;
		System.Windows.Forms.TextBox textBox91 = this.TextBox9;
		location = new System.Drawing.Point(256, 37);
		textBox91.Location = location;
		this.TextBox9.Name = "TextBox9";
		System.Windows.Forms.TextBox textBox92 = this.TextBox9;
		size = new System.Drawing.Size(100, 20);
		textBox92.Size = size;
		this.TextBox9.TabIndex = 5;
		this.Label39.AutoSize = true;
		System.Windows.Forms.Label label163 = this.Label39;
		location = new System.Drawing.Point(256, 93);
		label163.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label164 = this.Label39;
		size = new System.Drawing.Size(104, 13);
		label164.Size = size;
		this.Label39.TabIndex = 4;
		this.Label39.Text = "Adjustment Discount";
		this.Label40.AutoSize = true;
		System.Windows.Forms.Label label165 = this.Label40;
		location = new System.Drawing.Point(385, 93);
		label165.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label166 = this.Label40;
		size = new System.Drawing.Size(134, 13);
		label166.Size = size;
		this.Label40.TabIndex = 3;
		this.Label40.Text = "Discount Sales (Marketing)";
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label167 = this.Label41;
		location = new System.Drawing.Point(387, 22);
		label167.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label168 = this.Label41;
		size = new System.Drawing.Size(129, 13);
		label168.Size = size;
		this.Label41.TabIndex = 2;
		this.Label41.Text = "Discount Sales (Products)";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label169 = this.Label42;
		location = new System.Drawing.Point(253, 22);
		label169.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label170 = this.Label42;
		size = new System.Drawing.Size(73, 13);
		label170.Size = size;
		this.Label42.TabIndex = 1;
		this.Label42.Text = "Regular Sales";
		this.lstLineItemArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstLineItemArea.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox3 = this.lstLineItemArea;
		location = new System.Drawing.Point(6, 19);
		listBox3.Location = location;
		this.lstLineItemArea.Name = "lstLineItemArea";
		System.Windows.Forms.ListBox listBox4 = this.lstLineItemArea;
		size = new System.Drawing.Size(120, 420);
		listBox4.Size = size;
		this.lstLineItemArea.TabIndex = 7;
		this.lblShopInfo7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo7.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label171 = this.lblShopInfo7;
		location = new System.Drawing.Point(2, 8);
		label171.Location = location;
		this.lblShopInfo7.Name = "lblShopInfo7";
		System.Windows.Forms.Label label172 = this.lblShopInfo7;
		size = new System.Drawing.Size(1000, 40);
		label172.Size = size;
		this.lblShopInfo7.TabIndex = 9;
		this.lblShopInfo7.Text = "Selected Shop Info";
		this.lblShopInfo7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label173 = this.Label38;
		location = new System.Drawing.Point(234, 73);
		label173.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label174 = this.Label38;
		size = new System.Drawing.Size(66, 15);
		label174.Size = size;
		this.Label38.TabIndex = 7;
		this.Label38.Text = "Area(Sq. Ft)";
		System.Windows.Forms.TextBox textBox93 = this.txtShopArea;
		location = new System.Drawing.Point(304, 70);
		textBox93.Location = location;
		this.txtShopArea.MaxLength = 7;
		this.txtShopArea.Name = "txtShopArea";
		System.Windows.Forms.TextBox textBox94 = this.txtShopArea;
		size = new System.Drawing.Size(212, 20);
		textBox94.Size = size;
		this.txtShopArea.TabIndex = 3;
		this.txtShopArea.Tag = "IsRequired";
		this.TabPgAllShopList.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPgAllShopList = this.TabPgAllShopList;
		location = new System.Drawing.Point(4, 22);
		tabPgAllShopList.Location = location;
		this.TabPgAllShopList.Name = "TabPgAllShopList";
		System.Windows.Forms.TabPage tabPgAllShopList2 = this.TabPgAllShopList;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAllShopList2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAllShopList3 = this.TabPgAllShopList;
		size = new System.Drawing.Size(1020, 560);
		tabPgAllShopList3.Size = size;
		this.TabPgAllShopList.TabIndex = 5;
		this.TabPgAllShopList.Text = "All Shop List";
		this.TabPgAllShopList.UseVisualStyleBackColor = true;
		this.GroupBox11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox11.Controls.Add(this.GrdAllRecords);
		this.GroupBox11.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox11.Controls.Add(this.lblShopInfo5);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox47 = this.GroupBox11;
		location = new System.Drawing.Point(9, 6);
		groupBox47.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox48 = this.GroupBox11;
		size = new System.Drawing.Size(1003, 512);
		groupBox48.Size = size;
		this.GroupBox11.TabIndex = 8;
		this.GroupBox11.TabStop = false;
		this.GrdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GrdAllRecords.EmptyRows = true;
		this.GrdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GrdAllRecords.GroupByBoxVisible = false;
		this.GrdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdAllRecords = this.GrdAllRecords;
		location = new System.Drawing.Point(6, 85);
		grdAllRecords.Location = location;
		this.GrdAllRecords.Name = "GrdAllRecords";
		this.GrdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX grdAllRecords2 = this.GrdAllRecords;
		size = new System.Drawing.Size(991, 421);
		grdAllRecords2.Size = size;
		this.GrdAllRecords.TabIndex = 11;
		this.GrdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar14 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar14.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GrdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar15 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(994, 25);
		uiCtrlGridBar15.Size = size;
		this.UiCtrlGridBar1.TabIndex = 10;
		this.lblShopInfo5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo5.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label175 = this.lblShopInfo5;
		location = new System.Drawing.Point(2, 8);
		label175.Location = location;
		this.lblShopInfo5.Name = "lblShopInfo5";
		System.Windows.Forms.Label label176 = this.lblShopInfo5;
		size = new System.Drawing.Size(1000, 40);
		label176.Size = size;
		this.lblShopInfo5.TabIndex = 9;
		this.lblShopInfo5.Text = "Selected Shop Info";
		this.lblShopInfo5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TabMisc.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabMisc = this.TabMisc;
		location = new System.Drawing.Point(4, 22);
		tabMisc.Location = location;
		this.TabMisc.Name = "TabMisc";
		System.Windows.Forms.TabPage tabMisc2 = this.TabMisc;
		size = new System.Drawing.Size(1020, 560);
		tabMisc2.Size = size;
		this.TabMisc.TabIndex = 9;
		this.TabMisc.Text = "Misc";
		this.TabMisc.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.txtAllowedTab);
		this.GroupBox17.Controls.Add(this.Label62);
		this.GroupBox17.Controls.Add(this.txtMerchantStoreId);
		this.GroupBox17.Controls.Add(this.lblFBRStartDate);
		this.GroupBox17.Controls.Add(this.txtStartDate);
		this.GroupBox17.Controls.Add(this.Label61);
		this.GroupBox17.Controls.Add(this.FBRPOSServiceGroupBox);
		this.GroupBox17.Controls.Add(this.EnableFBRIntegration);
		this.GroupBox17.Controls.Add(this.chkPrintCustomersInfoOnSale);
		this.GroupBox17.Controls.Add(this.GrpRetail);
		this.GroupBox17.Controls.Add(this.GroupBox20);
		this.GroupBox17.Controls.Add(this.GroupBox46);
		this.GroupBox17.Controls.Add(this.GroupBox19);
		this.GroupBox17.Controls.Add(this.grpbxShopInvoiceFooter);
		this.GroupBox17.Controls.Add(this.grpNegativeInventory);
		this.GroupBox17.Controls.Add(this.grpOneLoadConfig);
		this.GroupBox17.Controls.Add(this.grpEmailServer);
		this.GroupBox17.Controls.Add(this.lblShopInfo8);
		this.GroupBox17.Controls.Add(this.Misc);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox49 = this.GroupBox17;
		location = new System.Drawing.Point(0, 3);
		groupBox49.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox50 = this.GroupBox17;
		size = new System.Drawing.Size(1012, 516);
		groupBox50.Size = size;
		this.GroupBox17.TabIndex = 16;
		this.GroupBox17.TabStop = false;
		System.Windows.Forms.TextBox textBox95 = this.txtAllowedTab;
		location = new System.Drawing.Point(641, 191);
		textBox95.Location = location;
		this.txtAllowedTab.MaxLength = 100;
		this.txtAllowedTab.Name = "txtAllowedTab";
		System.Windows.Forms.TextBox textBox96 = this.txtAllowedTab;
		size = new System.Drawing.Size(77, 20);
		textBox96.Size = size;
		this.txtAllowedTab.TabIndex = 119;
		this.txtAllowedTab.Tag = "Shop_IP_Address";
		System.Windows.Forms.Label label177 = this.Label62;
		location = new System.Drawing.Point(470, 193);
		label177.Location = location;
		this.Label62.Name = "Label62";
		System.Windows.Forms.Label label178 = this.Label62;
		size = new System.Drawing.Size(154, 17);
		label178.Size = size;
		this.Label62.TabIndex = 118;
		this.Label62.Text = "Allowed Tab at Shop:";
		System.Windows.Forms.TextBox textBox97 = this.txtMerchantStoreId;
		location = new System.Drawing.Point(14, 483);
		textBox97.Location = location;
		this.txtMerchantStoreId.Name = "txtMerchantStoreId";
		System.Windows.Forms.TextBox textBox98 = this.txtMerchantStoreId;
		size = new System.Drawing.Size(190, 20);
		textBox98.Size = size;
		this.txtMerchantStoreId.TabIndex = 117;
		this.txtMerchantStoreId.Tag = "Merchant_Store_Id";
		System.Windows.Forms.Label label179 = this.lblFBRStartDate;
		location = new System.Drawing.Point(465, 466);
		label179.Location = location;
		this.lblFBRStartDate.Name = "lblFBRStartDate";
		System.Windows.Forms.Label label180 = this.lblFBRStartDate;
		size = new System.Drawing.Size(144, 15);
		label180.Size = size;
		this.lblFBRStartDate.TabIndex = 114;
		this.lblFBRStartDate.Text = "FBR Integration Start Date";
		this.lblFBRStartDate.Visible = false;
		this.txtStartDate.Enabled = false;
		System.Windows.Forms.TextBox textBox99 = this.txtStartDate;
		location = new System.Drawing.Point(611, 464);
		textBox99.Location = location;
		this.txtStartDate.MaxLength = 100;
		this.txtStartDate.Name = "txtStartDate";
		System.Windows.Forms.TextBox textBox100 = this.txtStartDate;
		size = new System.Drawing.Size(145, 20);
		textBox100.Size = size;
		this.txtStartDate.TabIndex = 113;
		this.txtStartDate.Tag = "txtStartDate";
		this.txtStartDate.Visible = false;
		this.Label61.AutoSize = true;
		System.Windows.Forms.Label label181 = this.Label61;
		location = new System.Drawing.Point(18, 460);
		label181.Location = location;
		this.Label61.Name = "Label61";
		System.Windows.Forms.Label label182 = this.Label61;
		size = new System.Drawing.Size(145, 13);
		label182.Size = size;
		this.Label61.TabIndex = 115;
		this.Label61.Text = "Merchant Store ID (Zero Slip)";
		this.FBRPOSServiceGroupBox.Controls.Add(this.GridEX2);
		this.FBRPOSServiceGroupBox.Controls.Add(this.Label60);
		this.FBRPOSServiceGroupBox.Controls.Add(this.FBRPOSServiceFeeItem);
		System.Windows.Forms.GroupBox fBRPOSServiceGroupBox = this.FBRPOSServiceGroupBox;
		location = new System.Drawing.Point(769, 446);
		fBRPOSServiceGroupBox.Location = location;
		this.FBRPOSServiceGroupBox.Name = "FBRPOSServiceGroupBox";
		System.Windows.Forms.GroupBox fBRPOSServiceGroupBox2 = this.FBRPOSServiceGroupBox;
		size = new System.Drawing.Size(221, 59);
		fBRPOSServiceGroupBox2.Size = size;
		this.FBRPOSServiceGroupBox.TabIndex = 112;
		this.FBRPOSServiceGroupBox.TabStop = false;
		gridEXLayout.LayoutString = resources.GetString("GridEX2_DesignTimeLayout.LayoutString");
		this.GridEX2.DesignTimeLayout = gridEXLayout;
		this.GridEX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX2.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX13 = this.GridEX2;
		location = new System.Drawing.Point(16, 82);
		gridEX13.Location = location;
		this.GridEX2.Name = "GridEX2";
		Janus.Windows.GridEX.GridEX gridEX14 = this.GridEX2;
		size = new System.Drawing.Size(497, 188);
		gridEX14.Size = size;
		this.GridEX2.TabIndex = 2;
		this.GridEX2.Visible = false;
		this.Label60.AutoSize = true;
		System.Windows.Forms.Label label183 = this.Label60;
		location = new System.Drawing.Point(8, 14);
		label183.Location = location;
		this.Label60.Name = "Label60";
		System.Windows.Forms.Label label184 = this.Label60;
		size = new System.Drawing.Size(113, 13);
		label184.Size = size;
		this.Label60.TabIndex = 1;
		this.Label60.Text = "FBR POS Service Fee";
		this.FBRPOSServiceFeeItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.FBRPOSServiceFeeItem.FormattingEnabled = true;
		this.FBRPOSServiceFeeItem.Items.AddRange(new object[3] { "---- Select ----", "Manual entry for FBR POS Service Fee", "Auto entry for FBR POS Service Fee" });
		System.Windows.Forms.ComboBox fBRPOSServiceFeeItem = this.FBRPOSServiceFeeItem;
		location = new System.Drawing.Point(5, 30);
		fBRPOSServiceFeeItem.Location = location;
		this.FBRPOSServiceFeeItem.Name = "FBRPOSServiceFeeItem";
		System.Windows.Forms.ComboBox fBRPOSServiceFeeItem2 = this.FBRPOSServiceFeeItem;
		size = new System.Drawing.Size(201, 21);
		fBRPOSServiceFeeItem2.Size = size;
		this.FBRPOSServiceFeeItem.TabIndex = 1;
		this.EnableFBRIntegration.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox enableFBRIntegration = this.EnableFBRIntegration;
		location = new System.Drawing.Point(464, 442);
		enableFBRIntegration.Location = location;
		this.EnableFBRIntegration.Name = "EnableFBRIntegration";
		System.Windows.Forms.CheckBox enableFBRIntegration2 = this.EnableFBRIntegration;
		size = new System.Drawing.Size(292, 17);
		enableFBRIntegration2.Size = size;
		this.EnableFBRIntegration.TabIndex = 111;
		this.EnableFBRIntegration.Tag = "EnableFBRIntegration";
		this.EnableFBRIntegration.Text = "Enable FBR Integration";
		this.EnableFBRIntegration.UseVisualStyleBackColor = true;
		this.chkPrintCustomersInfoOnSale.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox51 = this.chkPrintCustomersInfoOnSale;
		location = new System.Drawing.Point(464, 487);
		checkBox51.Location = location;
		this.chkPrintCustomersInfoOnSale.Name = "chkPrintCustomersInfoOnSale";
		System.Windows.Forms.CheckBox checkBox52 = this.chkPrintCustomersInfoOnSale;
		size = new System.Drawing.Size(292, 17);
		checkBox52.Size = size;
		this.chkPrintCustomersInfoOnSale.TabIndex = 111;
		this.chkPrintCustomersInfoOnSale.Tag = "PrintCustomer''sInfoOnSalesReceipt";
		this.chkPrintCustomersInfoOnSale.Text = "Print Customer's Info on Sales Receipt";
		this.chkPrintCustomersInfoOnSale.UseVisualStyleBackColor = true;
		this.GrpRetail.Controls.Add(this.rdoptional);
		this.GrpRetail.Controls.Add(this.Mandatory);
		this.GrpRetail.Controls.Add(this.chkRetailToursim);
		System.Windows.Forms.GroupBox grpRetail = this.GrpRetail;
		location = new System.Drawing.Point(217, 460);
		grpRetail.Location = location;
		this.GrpRetail.Name = "GrpRetail";
		System.Windows.Forms.GroupBox grpRetail2 = this.GrpRetail;
		size = new System.Drawing.Size(206, 45);
		grpRetail2.Size = size;
		this.GrpRetail.TabIndex = 110;
		this.GrpRetail.TabStop = false;
		this.rdoptional.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoptional;
		location = new System.Drawing.Point(105, 20);
		radioButton7.Location = location;
		this.rdoptional.Name = "rdoptional";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoptional;
		size = new System.Drawing.Size(64, 17);
		radioButton8.Size = size;
		this.rdoptional.TabIndex = 110;
		this.rdoptional.Tag = "IsMandatoryRetailTourRestriction";
		this.rdoptional.Text = "Optional";
		this.rdoptional.UseVisualStyleBackColor = true;
		this.Mandatory.AutoSize = true;
		this.Mandatory.Checked = true;
		System.Windows.Forms.RadioButton mandatory = this.Mandatory;
		location = new System.Drawing.Point(12, 19);
		mandatory.Location = location;
		this.Mandatory.Name = "Mandatory";
		System.Windows.Forms.RadioButton mandatory2 = this.Mandatory;
		size = new System.Drawing.Size(75, 17);
		mandatory2.Size = size;
		this.Mandatory.TabIndex = 109;
		this.Mandatory.TabStop = true;
		this.Mandatory.Tag = "IsMandatoryRetailTourRestriction";
		this.Mandatory.Text = "Mandatory";
		this.Mandatory.UseVisualStyleBackColor = true;
		this.chkRetailToursim.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox53 = this.chkRetailToursim;
		location = new System.Drawing.Point(12, 0);
		checkBox53.Location = location;
		this.chkRetailToursim.Name = "chkRetailToursim";
		System.Windows.Forms.CheckBox checkBox54 = this.chkRetailToursim;
		size = new System.Drawing.Size(129, 17);
		checkBox54.Size = size;
		this.chkRetailToursim.TabIndex = 108;
		this.chkRetailToursim.Tag = "RetailTourism";
		this.chkRetailToursim.Text = "Enable Retail Tourism";
		this.chkRetailToursim.UseVisualStyleBackColor = true;
		this.GroupBox20.Controls.Add(this.GridEX1);
		this.GroupBox20.Controls.Add(this.lblNegativeInventorySTR);
		this.GroupBox20.Controls.Add(this.ddlShopBasedNegativeInvSTR);
		System.Windows.Forms.GroupBox groupBox51 = this.GroupBox20;
		location = new System.Drawing.Point(736, 211);
		groupBox51.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox52 = this.GroupBox20;
		size = new System.Drawing.Size(258, 54);
		groupBox52.Size = size;
		this.GroupBox20.TabIndex = 5;
		this.GroupBox20.TabStop = false;
		gridEXLayout2.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout2;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX15 = this.GridEX1;
		location = new System.Drawing.Point(16, 82);
		gridEX15.Location = location;
		this.GridEX1.Name = "GridEX1";
		Janus.Windows.GridEX.GridEX gridEX16 = this.GridEX1;
		size = new System.Drawing.Size(497, 188);
		gridEX16.Size = size;
		this.GridEX1.TabIndex = 2;
		this.GridEX1.Visible = false;
		this.lblNegativeInventorySTR.AutoSize = true;
		System.Windows.Forms.Label label185 = this.lblNegativeInventorySTR;
		location = new System.Drawing.Point(13, 12);
		label185.Location = location;
		this.lblNegativeInventorySTR.Name = "lblNegativeInventorySTR";
		System.Windows.Forms.Label label186 = this.lblNegativeInventorySTR;
		size = new System.Drawing.Size(127, 13);
		label186.Size = size;
		this.lblNegativeInventorySTR.TabIndex = 1;
		this.lblNegativeInventorySTR.Text = "Nagative inventory (STR)";
		this.ddlShopBasedNegativeInvSTR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopBasedNegativeInvSTR.FormattingEnabled = true;
		this.ddlShopBasedNegativeInvSTR.Items.AddRange(new object[3] { "---- Select ----", "Warn -ve inventory on dispatch", "Block -ve inventory on dispatch" });
		System.Windows.Forms.ComboBox comboBox29 = this.ddlShopBasedNegativeInvSTR;
		location = new System.Drawing.Point(16, 28);
		comboBox29.Location = location;
		this.ddlShopBasedNegativeInvSTR.Name = "ddlShopBasedNegativeInvSTR";
		System.Windows.Forms.ComboBox comboBox30 = this.ddlShopBasedNegativeInvSTR;
		size = new System.Drawing.Size(236, 21);
		comboBox30.Size = size;
		this.ddlShopBasedNegativeInvSTR.TabIndex = 1;
		this.GroupBox46.Controls.Add(this.btnBrowsePrescriptionPath);
		this.GroupBox46.Controls.Add(this.txtPrescriptionPath);
		System.Windows.Forms.GroupBox groupBox53 = this.GroupBox46;
		location = new System.Drawing.Point(9, 403);
		groupBox53.Location = location;
		this.GroupBox46.Name = "GroupBox46";
		System.Windows.Forms.GroupBox groupBox54 = this.GroupBox46;
		size = new System.Drawing.Size(414, 51);
		groupBox54.Size = size;
		this.GroupBox46.TabIndex = 107;
		this.GroupBox46.TabStop = false;
		this.GroupBox46.Text = "Receipt Prescription Path";
		System.Windows.Forms.Button button5 = this.btnBrowsePrescriptionPath;
		location = new System.Drawing.Point(320, 19);
		button5.Location = location;
		this.btnBrowsePrescriptionPath.Name = "btnBrowsePrescriptionPath";
		System.Windows.Forms.Button button6 = this.btnBrowsePrescriptionPath;
		size = new System.Drawing.Size(65, 23);
		button6.Size = size;
		this.btnBrowsePrescriptionPath.TabIndex = 1;
		this.btnBrowsePrescriptionPath.Text = "Browse";
		this.btnBrowsePrescriptionPath.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox101 = this.txtPrescriptionPath;
		location = new System.Drawing.Point(5, 21);
		textBox101.Location = location;
		this.txtPrescriptionPath.Name = "txtPrescriptionPath";
		System.Windows.Forms.TextBox textBox102 = this.txtPrescriptionPath;
		size = new System.Drawing.Size(286, 20);
		textBox102.Size = size;
		this.txtPrescriptionPath.TabIndex = 0;
		this.txtPrescriptionPath.Tag = "InvoicePrescriptionPath";
		this.GroupBox19.Controls.Add(this.Label56);
		this.GroupBox19.Controls.Add(this.cmbConsumptionLevel);
		System.Windows.Forms.GroupBox groupBox55 = this.GroupBox19;
		location = new System.Drawing.Point(9, 341);
		groupBox55.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox56 = this.GroupBox19;
		size = new System.Drawing.Size(414, 52);
		groupBox56.Size = size;
		this.GroupBox19.TabIndex = 28;
		this.GroupBox19.TabStop = false;
		this.GroupBox19.Text = "Assembly Configuration";
		this.Label56.AutoSize = true;
		System.Windows.Forms.Label label187 = this.Label56;
		location = new System.Drawing.Point(13, 22);
		label187.Location = location;
		this.Label56.Name = "Label56";
		System.Windows.Forms.Label label188 = this.Label56;
		size = new System.Drawing.Size(144, 13);
		label188.Size = size;
		this.Label56.TabIndex = 1;
		this.Label56.Text = "Assembly Consumption Level";
		this.cmbConsumptionLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbConsumptionLevel.FormattingEnabled = true;
		this.cmbConsumptionLevel.Items.AddRange(new object[2] { "1", "2" });
		System.Windows.Forms.ComboBox comboBox31 = this.cmbConsumptionLevel;
		location = new System.Drawing.Point(173, 15);
		comboBox31.Location = location;
		this.cmbConsumptionLevel.Name = "cmbConsumptionLevel";
		System.Windows.Forms.ComboBox comboBox32 = this.cmbConsumptionLevel;
		size = new System.Drawing.Size(211, 21);
		comboBox32.Size = size;
		this.cmbConsumptionLevel.TabIndex = 0;
		this.grpbxShopInvoiceFooter.Controls.Add(this.txtShopInvoiceFooter);
		this.grpbxShopInvoiceFooter.Controls.Add(this.chkbxShopInvoiceFooter);
		System.Windows.Forms.GroupBox groupBox57 = this.grpbxShopInvoiceFooter;
		location = new System.Drawing.Point(464, 57);
		groupBox57.Location = location;
		this.grpbxShopInvoiceFooter.Name = "grpbxShopInvoiceFooter";
		System.Windows.Forms.GroupBox groupBox58 = this.grpbxShopInvoiceFooter;
		size = new System.Drawing.Size(530, 136);
		groupBox58.Size = size;
		this.grpbxShopInvoiceFooter.TabIndex = 3;
		this.grpbxShopInvoiceFooter.TabStop = false;
		this.txtShopInvoiceFooter.Enabled = false;
		System.Windows.Forms.TextBox textBox103 = this.txtShopInvoiceFooter;
		location = new System.Drawing.Point(16, 19);
		textBox103.Location = location;
		this.txtShopInvoiceFooter.MaxLength = 999;
		this.txtShopInvoiceFooter.Multiline = true;
		this.txtShopInvoiceFooter.Name = "txtShopInvoiceFooter";
		System.Windows.Forms.TextBox textBox104 = this.txtShopInvoiceFooter;
		size = new System.Drawing.Size(497, 113);
		textBox104.Size = size;
		this.txtShopInvoiceFooter.TabIndex = 1;
		this.chkbxShopInvoiceFooter.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox55 = this.chkbxShopInvoiceFooter;
		location = new System.Drawing.Point(10, 0);
		checkBox55.Location = location;
		this.chkbxShopInvoiceFooter.Name = "chkbxShopInvoiceFooter";
		System.Windows.Forms.CheckBox checkBox56 = this.chkbxShopInvoiceFooter;
		size = new System.Drawing.Size(150, 17);
		checkBox56.Size = size;
		this.chkbxShopInvoiceFooter.TabIndex = 0;
		this.chkbxShopInvoiceFooter.Text = "Shop based invoice footer";
		this.chkbxShopInvoiceFooter.UseVisualStyleBackColor = true;
		this.grpNegativeInventory.Controls.Add(this.grdCustomizeLineItems);
		this.grpNegativeInventory.Controls.Add(this.lblNegativeInventory);
		this.grpNegativeInventory.Controls.Add(this.lnklblCustomizeLineItems);
		this.grpNegativeInventory.Controls.Add(this.ddlShopBasedNegativeInv);
		System.Windows.Forms.GroupBox groupBox59 = this.grpNegativeInventory;
		location = new System.Drawing.Point(464, 211);
		groupBox59.Location = location;
		this.grpNegativeInventory.Name = "grpNegativeInventory";
		System.Windows.Forms.GroupBox groupBox60 = this.grpNegativeInventory;
		size = new System.Drawing.Size(271, 55);
		groupBox60.Size = size;
		this.grpNegativeInventory.TabIndex = 4;
		this.grpNegativeInventory.TabStop = false;
		gridEXLayout3.LayoutString = resources.GetString("grdCustomizeLineItems_DesignTimeLayout.LayoutString");
		this.grdCustomizeLineItems.DesignTimeLayout = gridEXLayout3;
		this.grdCustomizeLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdCustomizeLineItems.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX17 = this.grdCustomizeLineItems;
		location = new System.Drawing.Point(16, 82);
		gridEX17.Location = location;
		this.grdCustomizeLineItems.Name = "grdCustomizeLineItems";
		Janus.Windows.GridEX.GridEX gridEX18 = this.grdCustomizeLineItems;
		size = new System.Drawing.Size(497, 166);
		gridEX18.Size = size;
		this.grdCustomizeLineItems.TabIndex = 2;
		this.grdCustomizeLineItems.Visible = false;
		this.lblNegativeInventory.AutoSize = true;
		System.Windows.Forms.Label label189 = this.lblNegativeInventory;
		location = new System.Drawing.Point(13, 11);
		label189.Location = location;
		this.lblNegativeInventory.Name = "lblNegativeInventory";
		System.Windows.Forms.Label label190 = this.lblNegativeInventory;
		size = new System.Drawing.Size(96, 13);
		label190.Size = size;
		this.lblNegativeInventory.TabIndex = 1;
		this.lblNegativeInventory.Text = "Nagative inventory";
		this.lnklblCustomizeLineItems.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnklblCustomizeLineItems;
		location = new System.Drawing.Point(153, 11);
		linkLabel3.Location = location;
		this.lnklblCustomizeLineItems.Name = "lnklblCustomizeLineItems";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnklblCustomizeLineItems;
		size = new System.Drawing.Size(101, 13);
		linkLabel4.Size = size;
		this.lnklblCustomizeLineItems.TabIndex = 0;
		this.lnklblCustomizeLineItems.TabStop = true;
		this.lnklblCustomizeLineItems.Text = "Customize line items";
		this.ddlShopBasedNegativeInv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopBasedNegativeInv.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox33 = this.ddlShopBasedNegativeInv;
		location = new System.Drawing.Point(16, 29);
		comboBox33.Location = location;
		this.ddlShopBasedNegativeInv.Name = "ddlShopBasedNegativeInv";
		System.Windows.Forms.ComboBox comboBox34 = this.ddlShopBasedNegativeInv;
		size = new System.Drawing.Size(244, 21);
		comboBox34.Size = size;
		this.ddlShopBasedNegativeInv.TabIndex = 1;
		this.grpOneLoadConfig.Controls.Add(this.btnOLUserValidity);
		this.grpOneLoadConfig.Controls.Add(this.OneLoadPass);
		this.grpOneLoadConfig.Controls.Add(this.txtOneLoadPass);
		this.grpOneLoadConfig.Controls.Add(this.lblOneLoadUserName);
		this.grpOneLoadConfig.Controls.Add(this.TxtOneLoadUserName);
		System.Windows.Forms.GroupBox groupBox61 = this.grpOneLoadConfig;
		location = new System.Drawing.Point(8, 229);
		groupBox61.Location = location;
		this.grpOneLoadConfig.Name = "grpOneLoadConfig";
		System.Windows.Forms.GroupBox groupBox62 = this.grpOneLoadConfig;
		size = new System.Drawing.Size(415, 105);
		groupBox62.Size = size;
		this.grpOneLoadConfig.TabIndex = 2;
		this.grpOneLoadConfig.TabStop = false;
		this.grpOneLoadConfig.Text = "One Load Configuration";
		System.Windows.Forms.Button button7 = this.btnOLUserValidity;
		location = new System.Drawing.Point(299, 77);
		button7.Location = location;
		this.btnOLUserValidity.Name = "btnOLUserValidity";
		System.Windows.Forms.Button button8 = this.btnOLUserValidity;
		size = new System.Drawing.Size(88, 23);
		button8.Size = size;
		this.btnOLUserValidity.TabIndex = 2;
		this.btnOLUserValidity.Text = "Check Validity";
		this.btnOLUserValidity.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label oneLoadPass = this.OneLoadPass;
		location = new System.Drawing.Point(14, 58);
		oneLoadPass.Location = location;
		this.OneLoadPass.Name = "OneLoadPass";
		System.Windows.Forms.Label oneLoadPass2 = this.OneLoadPass;
		size = new System.Drawing.Size(142, 15);
		oneLoadPass2.Size = size;
		this.OneLoadPass.TabIndex = 27;
		this.OneLoadPass.Text = "Password";
		System.Windows.Forms.TextBox textBox105 = this.txtOneLoadPass;
		location = new System.Drawing.Point(174, 55);
		textBox105.Location = location;
		this.txtOneLoadPass.MaxLength = 100;
		this.txtOneLoadPass.Name = "txtOneLoadPass";
		this.txtOneLoadPass.PasswordChar = '|';
		System.Windows.Forms.TextBox textBox106 = this.txtOneLoadPass;
		size = new System.Drawing.Size(212, 20);
		textBox106.Size = size;
		this.txtOneLoadPass.TabIndex = 1;
		this.txtOneLoadPass.Tag = "OnaLoadPassword";
		System.Windows.Forms.Label label191 = this.lblOneLoadUserName;
		location = new System.Drawing.Point(14, 28);
		label191.Location = location;
		this.lblOneLoadUserName.Name = "lblOneLoadUserName";
		System.Windows.Forms.Label label192 = this.lblOneLoadUserName;
		size = new System.Drawing.Size(144, 15);
		label192.Size = size;
		this.lblOneLoadUserName.TabIndex = 25;
		this.lblOneLoadUserName.Text = "User Name";
		System.Windows.Forms.TextBox txtOneLoadUserName = this.TxtOneLoadUserName;
		location = new System.Drawing.Point(174, 25);
		txtOneLoadUserName.Location = location;
		this.TxtOneLoadUserName.MaxLength = 100;
		this.TxtOneLoadUserName.Name = "TxtOneLoadUserName";
		System.Windows.Forms.TextBox txtOneLoadUserName2 = this.TxtOneLoadUserName;
		size = new System.Drawing.Size(212, 20);
		txtOneLoadUserName2.Size = size;
		this.TxtOneLoadUserName.TabIndex = 0;
		this.TxtOneLoadUserName.Tag = "OneLoadUserName";
		this.grpEmailServer.Controls.Add(this.lblPassword);
		this.grpEmailServer.Controls.Add(this.txtPassword);
		this.grpEmailServer.Controls.Add(this.lblUserName);
		this.grpEmailServer.Controls.Add(this.txtUserName);
		this.grpEmailServer.Controls.Add(this.Label15);
		this.grpEmailServer.Controls.Add(this.txtEmail);
		this.grpEmailServer.Controls.Add(this.chkSSL);
		this.grpEmailServer.Controls.Add(this.lblServer);
		this.grpEmailServer.Controls.Add(this.txtMailServer);
		this.grpEmailServer.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox63 = this.grpEmailServer;
		location = new System.Drawing.Point(6, 58);
		groupBox63.Location = location;
		this.grpEmailServer.Name = "grpEmailServer";
		System.Windows.Forms.GroupBox groupBox64 = this.grpEmailServer;
		size = new System.Drawing.Size(417, 162);
		groupBox64.Size = size;
		this.grpEmailServer.TabIndex = 1;
		this.grpEmailServer.TabStop = false;
		this.grpEmailServer.Text = "Email Server";
		System.Windows.Forms.Label label193 = this.lblPassword;
		location = new System.Drawing.Point(16, 104);
		label193.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label194 = this.lblPassword;
		size = new System.Drawing.Size(100, 15);
		label194.Size = size;
		this.lblPassword.TabIndex = 25;
		this.lblPassword.Text = "Password:";
		System.Windows.Forms.TextBox textBox107 = this.txtPassword;
		location = new System.Drawing.Point(176, 101);
		textBox107.Location = location;
		this.txtPassword.MaxLength = 100;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '|';
		System.Windows.Forms.TextBox textBox108 = this.txtPassword;
		size = new System.Drawing.Size(212, 20);
		textBox108.Size = size;
		this.txtPassword.TabIndex = 3;
		this.txtPassword.Tag = "MailServerPassword";
		System.Windows.Forms.Label label195 = this.lblUserName;
		location = new System.Drawing.Point(16, 78);
		label195.Location = location;
		this.lblUserName.Name = "lblUserName";
		System.Windows.Forms.Label label196 = this.lblUserName;
		size = new System.Drawing.Size(154, 15);
		label196.Size = size;
		this.lblUserName.TabIndex = 23;
		this.lblUserName.Text = "User Name:";
		System.Windows.Forms.TextBox textBox109 = this.txtUserName;
		location = new System.Drawing.Point(176, 75);
		textBox109.Location = location;
		this.txtUserName.MaxLength = 100;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox110 = this.txtUserName;
		size = new System.Drawing.Size(212, 20);
		textBox110.Size = size;
		this.txtUserName.TabIndex = 2;
		this.txtUserName.Tag = "MailServerUser";
		System.Windows.Forms.Label label197 = this.Label15;
		location = new System.Drawing.Point(16, 51);
		label197.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label198 = this.Label15;
		size = new System.Drawing.Size(100, 15);
		label198.Size = size;
		this.Label15.TabIndex = 21;
		this.Label15.Text = "Email Address:";
		System.Windows.Forms.TextBox textBox111 = this.txtEmail;
		location = new System.Drawing.Point(176, 48);
		textBox111.Location = location;
		this.txtEmail.MaxLength = 100;
		this.txtEmail.Name = "txtEmail";
		System.Windows.Forms.TextBox textBox112 = this.txtEmail;
		size = new System.Drawing.Size(212, 20);
		textBox112.Size = size;
		this.txtEmail.TabIndex = 1;
		this.txtEmail.Tag = "EMailFromAddress";
		this.chkSSL.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox57 = this.chkSSL;
		location = new System.Drawing.Point(15, 129);
		checkBox57.Location = location;
		this.chkSSL.Name = "chkSSL";
		System.Windows.Forms.CheckBox checkBox58 = this.chkSSL;
		size = new System.Drawing.Size(374, 24);
		checkBox58.Size = size;
		this.chkSSL.TabIndex = 4;
		this.chkSSL.Tag = "MailServerSSL";
		this.chkSSL.Text = "Enable SSL:";
		this.chkSSL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label199 = this.lblServer;
		location = new System.Drawing.Point(16, 25);
		label199.Location = location;
		this.lblServer.Name = "lblServer";
		System.Windows.Forms.Label label200 = this.lblServer;
		size = new System.Drawing.Size(154, 17);
		label200.Size = size;
		this.lblServer.TabIndex = 9;
		this.lblServer.Text = "Outgoing Mail Server (SMTP):";
		System.Windows.Forms.TextBox textBox113 = this.txtMailServer;
		location = new System.Drawing.Point(176, 22);
		textBox113.Location = location;
		this.txtMailServer.MaxLength = 100;
		this.txtMailServer.Name = "txtMailServer";
		System.Windows.Forms.TextBox textBox114 = this.txtMailServer;
		size = new System.Drawing.Size(212, 20);
		textBox114.Size = size;
		this.txtMailServer.TabIndex = 0;
		this.txtMailServer.Tag = "Pop3Server";
		this.lblShopInfo8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfo8.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfo8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfo8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label201 = this.lblShopInfo8;
		location = new System.Drawing.Point(7, 14);
		label201.Location = location;
		this.lblShopInfo8.Name = "lblShopInfo8";
		System.Windows.Forms.Label label202 = this.lblShopInfo8;
		size = new System.Drawing.Size(1000, 40);
		label202.Size = size;
		this.lblShopInfo8.TabIndex = 27;
		this.lblShopInfo8.Text = "Selected Shop Info";
		this.lblShopInfo8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Misc.Controls.Add(this.Label46);
		this.Misc.Controls.Add(this.txtShopWindowPass);
		this.Misc.Controls.Add(this.lblShopWindowUserName);
		this.Misc.Controls.Add(this.lblShopCandelaPath);
		this.Misc.Controls.Add(this.txtshopIP);
		this.Misc.Controls.Add(this.txtShopCandelaPath);
		this.Misc.Controls.Add(this.lblShopIPAddress);
		this.Misc.Controls.Add(this.lblShopSQLInstName);
		this.Misc.Controls.Add(this.txtShopWindowuser);
		this.Misc.Controls.Add(this.txtSQLInstnc);
		System.Windows.Forms.GroupBox misc = this.Misc;
		location = new System.Drawing.Point(464, 284);
		misc.Location = location;
		this.Misc.Name = "Misc";
		System.Windows.Forms.GroupBox misc2 = this.Misc;
		size = new System.Drawing.Size(417, 143);
		misc2.Size = size;
		this.Misc.TabIndex = 0;
		this.Misc.TabStop = false;
		this.Misc.Text = "Misc";
		this.Misc.Visible = false;
		System.Windows.Forms.Label label203 = this.Label46;
		location = new System.Drawing.Point(6, 69);
		label203.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label204 = this.Label46;
		size = new System.Drawing.Size(136, 15);
		label204.Size = size;
		this.Label46.TabIndex = 27;
		this.Label46.Text = "Shop Windows Password";
		System.Windows.Forms.TextBox textBox115 = this.txtShopWindowPass;
		location = new System.Drawing.Point(177, 64);
		textBox115.Location = location;
		this.txtShopWindowPass.MaxLength = 100;
		this.txtShopWindowPass.Name = "txtShopWindowPass";
		this.txtShopWindowPass.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox116 = this.txtShopWindowPass;
		size = new System.Drawing.Size(212, 20);
		textBox116.Size = size;
		this.txtShopWindowPass.TabIndex = 2;
		this.txtShopWindowPass.Tag = "Shop_Windows_Password";
		System.Windows.Forms.Label label205 = this.lblShopWindowUserName;
		location = new System.Drawing.Point(6, 45);
		label205.Location = location;
		this.lblShopWindowUserName.Name = "lblShopWindowUserName";
		System.Windows.Forms.Label label206 = this.lblShopWindowUserName;
		size = new System.Drawing.Size(136, 15);
		label206.Size = size;
		this.lblShopWindowUserName.TabIndex = 21;
		this.lblShopWindowUserName.Text = "Shop Windows User Name";
		System.Windows.Forms.Label label207 = this.lblShopCandelaPath;
		location = new System.Drawing.Point(6, 117);
		label207.Location = location;
		this.lblShopCandelaPath.Name = "lblShopCandelaPath";
		System.Windows.Forms.Label label208 = this.lblShopCandelaPath;
		size = new System.Drawing.Size(100, 15);
		label208.Size = size;
		this.lblShopCandelaPath.TabIndex = 25;
		this.lblShopCandelaPath.Text = "Shop Candela Path";
		System.Windows.Forms.TextBox textBox117 = this.txtshopIP;
		location = new System.Drawing.Point(177, 16);
		textBox117.Location = location;
		this.txtshopIP.MaxLength = 100;
		this.txtshopIP.Name = "txtshopIP";
		System.Windows.Forms.TextBox textBox118 = this.txtshopIP;
		size = new System.Drawing.Size(212, 20);
		textBox118.Size = size;
		this.txtshopIP.TabIndex = 0;
		this.txtshopIP.Tag = "Shop_IP_Address";
		System.Windows.Forms.TextBox textBox119 = this.txtShopCandelaPath;
		location = new System.Drawing.Point(177, 112);
		textBox119.Location = location;
		this.txtShopCandelaPath.MaxLength = 100;
		this.txtShopCandelaPath.Name = "txtShopCandelaPath";
		System.Windows.Forms.TextBox textBox120 = this.txtShopCandelaPath;
		size = new System.Drawing.Size(212, 20);
		textBox120.Size = size;
		this.txtShopCandelaPath.TabIndex = 4;
		this.txtShopCandelaPath.Tag = "Shop_Candela_Path";
		System.Windows.Forms.Label label209 = this.lblShopIPAddress;
		location = new System.Drawing.Point(6, 19);
		label209.Location = location;
		this.lblShopIPAddress.Name = "lblShopIPAddress";
		System.Windows.Forms.Label label210 = this.lblShopIPAddress;
		size = new System.Drawing.Size(154, 17);
		label210.Size = size;
		this.lblShopIPAddress.TabIndex = 9;
		this.lblShopIPAddress.Text = "Shop IP Address";
		System.Windows.Forms.Label label211 = this.lblShopSQLInstName;
		location = new System.Drawing.Point(6, 93);
		label211.Location = location;
		this.lblShopSQLInstName.Name = "lblShopSQLInstName";
		System.Windows.Forms.Label label212 = this.lblShopSQLInstName;
		size = new System.Drawing.Size(100, 15);
		label212.Size = size;
		this.lblShopSQLInstName.TabIndex = 23;
		this.lblShopSQLInstName.Text = "Shop SQL Instance Name";
		System.Windows.Forms.TextBox textBox121 = this.txtShopWindowuser;
		location = new System.Drawing.Point(177, 40);
		textBox121.Location = location;
		this.txtShopWindowuser.MaxLength = 100;
		this.txtShopWindowuser.Name = "txtShopWindowuser";
		System.Windows.Forms.TextBox textBox122 = this.txtShopWindowuser;
		size = new System.Drawing.Size(212, 20);
		textBox122.Size = size;
		this.txtShopWindowuser.TabIndex = 1;
		this.txtShopWindowuser.Tag = "Shop_Window_UserName";
		System.Windows.Forms.TextBox textBox123 = this.txtSQLInstnc;
		location = new System.Drawing.Point(177, 88);
		textBox123.Location = location;
		this.txtSQLInstnc.MaxLength = 100;
		this.txtSQLInstnc.Name = "txtSQLInstnc";
		System.Windows.Forms.TextBox textBox124 = this.txtSQLInstnc;
		size = new System.Drawing.Size(212, 20);
		textBox124.Size = size;
		this.txtSQLInstnc.TabIndex = 3;
		this.txtSQLInstnc.Tag = "Shop_SQLInst_Name";
		this.TabPgAtrrDisc.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgAtrrDisc = this.TabPgAtrrDisc;
		location = new System.Drawing.Point(4, 22);
		tabPgAtrrDisc.Location = location;
		this.TabPgAtrrDisc.Name = "TabPgAtrrDisc";
		System.Windows.Forms.TabPage tabPgAtrrDisc2 = this.TabPgAtrrDisc;
		margin = new System.Windows.Forms.Padding(3);
		tabPgAtrrDisc2.Padding = margin;
		System.Windows.Forms.TabPage tabPgAtrrDisc3 = this.TabPgAtrrDisc;
		size = new System.Drawing.Size(1020, 560);
		tabPgAtrrDisc3.Size = size;
		this.TabPgAtrrDisc.TabIndex = 10;
		this.TabPgAtrrDisc.Text = "Attribute Based Franchise Discount";
		this.TabPgAtrrDisc.UseVisualStyleBackColor = true;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.GroupBox18);
		this.GroupBox5.Controls.Add(this.chkshowHistoryAttrDisc);
		this.GroupBox5.Controls.Add(this.grdAttrDisc);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar8);
		this.GroupBox5.Controls.Add(this.lblShopInfoAtrrDisc);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox65 = this.GroupBox5;
		location = new System.Drawing.Point(6, 4);
		groupBox65.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox66 = this.GroupBox5;
		size = new System.Drawing.Size(1003, 512);
		groupBox66.Size = size;
		this.GroupBox5.TabIndex = 8;
		this.GroupBox5.TabStop = false;
		this.GroupBox18.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox18.Controls.Add(this.Label48);
		this.GroupBox18.Controls.Add(this.Label49);
		this.GroupBox18.Controls.Add(this.Label50);
		this.GroupBox18.Controls.Add(this.Label51);
		this.GroupBox18.Controls.Add(this.TextBox2);
		this.GroupBox18.Controls.Add(this.TextBox10);
		this.GroupBox18.Controls.Add(this.TextBox11);
		this.GroupBox18.Controls.Add(this.TextBox12);
		this.GroupBox18.Controls.Add(this.TextBox13);
		this.GroupBox18.Controls.Add(this.TextBox14);
		this.GroupBox18.Controls.Add(this.TextBox15);
		this.GroupBox18.Controls.Add(this.TextBox16);
		this.GroupBox18.Controls.Add(this.Label52);
		this.GroupBox18.Controls.Add(this.Label53);
		this.GroupBox18.Controls.Add(this.Label54);
		this.GroupBox18.Controls.Add(this.Label55);
		this.GroupBox18.Controls.Add(this.lstAttr);
		System.Windows.Forms.GroupBox groupBox67 = this.GroupBox18;
		location = new System.Drawing.Point(6, 82);
		groupBox67.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox68 = this.GroupBox18;
		size = new System.Drawing.Size(132, 424);
		groupBox68.Size = size;
		this.GroupBox18.TabIndex = 13;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Manufacture Type";
		this.Label48.AutoSize = true;
		System.Windows.Forms.Label label213 = this.Label48;
		location = new System.Drawing.Point(166, 138);
		label213.Location = location;
		this.Label48.Name = "Label48";
		System.Windows.Forms.Label label214 = this.Label48;
		size = new System.Drawing.Size(54, 13);
		label214.Size = size;
		this.Label48.TabIndex = 16;
		this.Label48.Text = "HO Share";
		this.Label49.AutoSize = true;
		System.Windows.Forms.Label label215 = this.Label49;
		location = new System.Drawing.Point(166, 109);
		label215.Location = location;
		this.Label49.Name = "Label49";
		System.Windows.Forms.Label label216 = this.Label49;
		size = new System.Drawing.Size(63, 13);
		label216.Size = size;
		this.Label49.TabIndex = 15;
		this.Label49.Text = "Shop Share";
		this.Label50.AutoSize = true;
		System.Windows.Forms.Label label217 = this.Label50;
		location = new System.Drawing.Point(166, 70);
		label217.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label218 = this.Label50;
		size = new System.Drawing.Size(54, 13);
		label218.Size = size;
		this.Label50.TabIndex = 14;
		this.Label50.Text = "HO Share";
		this.Label51.AutoSize = true;
		System.Windows.Forms.Label label219 = this.Label51;
		location = new System.Drawing.Point(166, 37);
		label219.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label220 = this.Label51;
		size = new System.Drawing.Size(63, 13);
		label220.Size = size;
		this.Label51.TabIndex = 13;
		this.Label51.Text = "Shop Share";
		System.Windows.Forms.TextBox textBox125 = this.TextBox2;
		location = new System.Drawing.Point(390, 135);
		textBox125.Location = location;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox126 = this.TextBox2;
		size = new System.Drawing.Size(126, 20);
		textBox126.Size = size;
		this.TextBox2.TabIndex = 12;
		System.Windows.Forms.TextBox textBox127 = this.TextBox10;
		location = new System.Drawing.Point(256, 135);
		textBox127.Location = location;
		this.TextBox10.Name = "TextBox10";
		System.Windows.Forms.TextBox textBox128 = this.TextBox10;
		size = new System.Drawing.Size(100, 20);
		textBox128.Size = size;
		this.TextBox10.TabIndex = 11;
		System.Windows.Forms.TextBox textBox129 = this.TextBox11;
		location = new System.Drawing.Point(390, 63);
		textBox129.Location = location;
		this.TextBox11.Name = "TextBox11";
		System.Windows.Forms.TextBox textBox130 = this.TextBox11;
		size = new System.Drawing.Size(126, 20);
		textBox130.Size = size;
		this.TextBox11.TabIndex = 10;
		System.Windows.Forms.TextBox textBox131 = this.TextBox12;
		location = new System.Drawing.Point(256, 63);
		textBox131.Location = location;
		this.TextBox12.Name = "TextBox12";
		System.Windows.Forms.TextBox textBox132 = this.TextBox12;
		size = new System.Drawing.Size(100, 20);
		textBox132.Size = size;
		this.TextBox12.TabIndex = 9;
		System.Windows.Forms.TextBox textBox133 = this.TextBox13;
		location = new System.Drawing.Point(256, 109);
		textBox133.Location = location;
		this.TextBox13.Name = "TextBox13";
		System.Windows.Forms.TextBox textBox134 = this.TextBox13;
		size = new System.Drawing.Size(100, 20);
		textBox134.Size = size;
		this.TextBox13.TabIndex = 8;
		System.Windows.Forms.TextBox textBox135 = this.TextBox14;
		location = new System.Drawing.Point(390, 109);
		textBox135.Location = location;
		this.TextBox14.Name = "TextBox14";
		System.Windows.Forms.TextBox textBox136 = this.TextBox14;
		size = new System.Drawing.Size(126, 20);
		textBox136.Size = size;
		this.TextBox14.TabIndex = 7;
		System.Windows.Forms.TextBox textBox137 = this.TextBox15;
		location = new System.Drawing.Point(390, 37);
		textBox137.Location = location;
		this.TextBox15.Name = "TextBox15";
		System.Windows.Forms.TextBox textBox138 = this.TextBox15;
		size = new System.Drawing.Size(126, 20);
		textBox138.Size = size;
		this.TextBox15.TabIndex = 6;
		System.Windows.Forms.TextBox textBox139 = this.TextBox16;
		location = new System.Drawing.Point(256, 37);
		textBox139.Location = location;
		this.TextBox16.Name = "TextBox16";
		System.Windows.Forms.TextBox textBox140 = this.TextBox16;
		size = new System.Drawing.Size(100, 20);
		textBox140.Size = size;
		this.TextBox16.TabIndex = 5;
		this.Label52.AutoSize = true;
		System.Windows.Forms.Label label221 = this.Label52;
		location = new System.Drawing.Point(256, 93);
		label221.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label222 = this.Label52;
		size = new System.Drawing.Size(104, 13);
		label222.Size = size;
		this.Label52.TabIndex = 4;
		this.Label52.Text = "Adjustment Discount";
		this.Label53.AutoSize = true;
		System.Windows.Forms.Label label223 = this.Label53;
		location = new System.Drawing.Point(385, 93);
		label223.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label224 = this.Label53;
		size = new System.Drawing.Size(134, 13);
		label224.Size = size;
		this.Label53.TabIndex = 3;
		this.Label53.Text = "Discount Sales (Marketing)";
		this.Label54.AutoSize = true;
		System.Windows.Forms.Label label225 = this.Label54;
		location = new System.Drawing.Point(387, 22);
		label225.Location = location;
		this.Label54.Name = "Label54";
		System.Windows.Forms.Label label226 = this.Label54;
		size = new System.Drawing.Size(129, 13);
		label226.Size = size;
		this.Label54.TabIndex = 2;
		this.Label54.Text = "Discount Sales (Products)";
		this.Label55.AutoSize = true;
		System.Windows.Forms.Label label227 = this.Label55;
		location = new System.Drawing.Point(253, 22);
		label227.Location = location;
		this.Label55.Name = "Label55";
		System.Windows.Forms.Label label228 = this.Label55;
		size = new System.Drawing.Size(73, 13);
		label228.Size = size;
		this.Label55.TabIndex = 1;
		this.Label55.Text = "Regular Sales";
		this.lstAttr.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstAttr.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox5 = this.lstAttr;
		location = new System.Drawing.Point(6, 19);
		listBox5.Location = location;
		this.lstAttr.Name = "lstAttr";
		System.Windows.Forms.ListBox listBox6 = this.lstAttr;
		size = new System.Drawing.Size(120, 381);
		listBox6.Size = size;
		this.lstAttr.TabIndex = 0;
		this.chkshowHistoryAttrDisc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkshowHistoryAttrDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox59 = this.chkshowHistoryAttrDisc;
		location = new System.Drawing.Point(888, 59);
		checkBox59.Location = location;
		this.chkshowHistoryAttrDisc.Name = "chkshowHistoryAttrDisc";
		System.Windows.Forms.CheckBox checkBox60 = this.chkshowHistoryAttrDisc;
		size = new System.Drawing.Size(109, 17);
		checkBox60.Size = size;
		this.chkshowHistoryAttrDisc.TabIndex = 12;
		this.chkshowHistoryAttrDisc.Text = "Show History";
		this.chkshowHistoryAttrDisc.UseVisualStyleBackColor = true;
		this.grdAttrDisc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAttrDisc.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAttrDisc.EmptyRows = true;
		this.grdAttrDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAttrDisc.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX19 = this.grdAttrDisc;
		location = new System.Drawing.Point(144, 101);
		gridEX19.Location = location;
		this.grdAttrDisc.Name = "grdAttrDisc";
		this.grdAttrDisc.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX20 = this.grdAttrDisc;
		size = new System.Drawing.Size(853, 394);
		gridEX20.Size = size;
		this.grdAttrDisc.TabIndex = 11;
		this.grdAttrDisc.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAttrDisc.Tag = "NotSearchScreen";
		this.UiCtrlGridBar8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar16 = this.UiCtrlGridBar8;
		location = new System.Drawing.Point(5, 51);
		uiCtrlGridBar16.Location = location;
		this.UiCtrlGridBar8.MyGrid = this.grdAttrDisc;
		this.UiCtrlGridBar8.Name = "UiCtrlGridBar8";
		Candela.uiCtrlGridBar uiCtrlGridBar17 = this.UiCtrlGridBar8;
		size = new System.Drawing.Size(877, 25);
		uiCtrlGridBar17.Size = size;
		this.UiCtrlGridBar8.TabIndex = 10;
		this.lblShopInfoAtrrDisc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblShopInfoAtrrDisc.BackColor = System.Drawing.Color.Transparent;
		this.lblShopInfoAtrrDisc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblShopInfoAtrrDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label229 = this.lblShopInfoAtrrDisc;
		location = new System.Drawing.Point(2, 8);
		label229.Location = location;
		this.lblShopInfoAtrrDisc.Name = "lblShopInfoAtrrDisc";
		System.Windows.Forms.Label label230 = this.lblShopInfoAtrrDisc;
		size = new System.Drawing.Size(1000, 40);
		label230.Size = size;
		this.lblShopInfoAtrrDisc.TabIndex = 9;
		this.lblShopInfoAtrrDisc.Text = "Selected Shop Info";
		this.lblShopInfoAtrrDisc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label24.BackColor = System.Drawing.SystemColors.Control;
		this.Label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label231 = this.Label24;
		location = new System.Drawing.Point(2, 8);
		label231.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label232 = this.Label24;
		size = new System.Drawing.Size(1000, 40);
		label232.Size = size;
		this.Label24.TabIndex = 9;
		this.Label24.Text = "Label1";
		this.Label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label233 = this.Label25;
		location = new System.Drawing.Point(8, 140);
		label233.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label234 = this.Label25;
		size = new System.Drawing.Size(100, 15);
		label234.Size = size;
		this.Label25.TabIndex = 8;
		this.Label25.Text = "Label4";
		System.Windows.Forms.Label label235 = this.Label26;
		location = new System.Drawing.Point(8, 111);
		label235.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label236 = this.Label26;
		size = new System.Drawing.Size(100, 15);
		label236.Size = size;
		this.Label26.TabIndex = 7;
		this.Label26.Text = "Label3";
		System.Windows.Forms.Label label237 = this.Label27;
		location = new System.Drawing.Point(8, 85);
		label237.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label238 = this.Label27;
		size = new System.Drawing.Size(100, 15);
		label238.Size = size;
		this.Label27.TabIndex = 6;
		this.Label27.Text = "Label2";
		System.Windows.Forms.TextBox textBox141 = this.TextBox25;
		location = new System.Drawing.Point(114, 137);
		textBox141.Location = location;
		this.TextBox25.MaxLength = 250;
		this.TextBox25.Multiline = true;
		this.TextBox25.Name = "TextBox25";
		System.Windows.Forms.TextBox textBox142 = this.TextBox25;
		size = new System.Drawing.Size(212, 86);
		textBox142.Size = size;
		this.TextBox25.TabIndex = 5;
		System.Windows.Forms.TextBox textBox143 = this.TextBox26;
		location = new System.Drawing.Point(114, 111);
		textBox143.Location = location;
		this.TextBox26.MaxLength = 9;
		this.TextBox26.Name = "TextBox26";
		System.Windows.Forms.TextBox textBox144 = this.TextBox26;
		size = new System.Drawing.Size(103, 20);
		textBox144.Size = size;
		this.TextBox26.TabIndex = 4;
		System.Windows.Forms.TextBox textBox145 = this.TextBox27;
		location = new System.Drawing.Point(114, 85);
		textBox145.Location = location;
		this.TextBox27.MaxLength = 50;
		this.TextBox27.Name = "TextBox27";
		System.Windows.Forms.TextBox textBox146 = this.TextBox27;
		size = new System.Drawing.Size(212, 20);
		textBox146.Size = size;
		this.TextBox27.TabIndex = 3;
		this.TextBox27.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox147 = this.TextBox28;
		location = new System.Drawing.Point(113, 59);
		textBox147.Location = location;
		this.TextBox28.MaxLength = 50;
		this.TextBox28.Name = "TextBox28";
		System.Windows.Forms.TextBox textBox148 = this.TextBox28;
		size = new System.Drawing.Size(212, 20);
		textBox148.Size = size;
		this.TextBox28.TabIndex = 2;
		this.TextBox28.Tag = "IsRequired";
		System.Windows.Forms.Label label239 = this.Label28;
		location = new System.Drawing.Point(7, 60);
		label239.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label240 = this.Label28;
		size = new System.Drawing.Size(100, 15);
		label240.Size = size;
		this.Label28.TabIndex = 0;
		this.Label28.Text = "Label1";
		System.Windows.Forms.Label label241 = this.Label23;
		location = new System.Drawing.Point(7, 120);
		label241.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label242 = this.Label23;
		size = new System.Drawing.Size(100, 15);
		label242.Size = size;
		this.Label23.TabIndex = 21;
		this.Label23.Text = "City";
		System.Windows.Forms.Label label243 = this.lvlPriod;
		location = new System.Drawing.Point(257, 120);
		label243.Location = location;
		this.lvlPriod.Name = "lvlPriod";
		System.Windows.Forms.Label label244 = this.lvlPriod;
		size = new System.Drawing.Size(100, 15);
		label244.Size = size;
		this.lvlPriod.TabIndex = 22;
		this.lvlPriod.Text = "Priority";
		System.Windows.Forms.Label label245 = this.Label35;
		location = new System.Drawing.Point(7, 146);
		label245.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label246 = this.Label35;
		size = new System.Drawing.Size(100, 15);
		label246.Size = size;
		this.Label35.TabIndex = 28;
		this.Label35.Text = "Type";
		System.Windows.Forms.Label label247 = this.Label36;
		location = new System.Drawing.Point(7, 173);
		label247.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label248 = this.Label36;
		size = new System.Drawing.Size(100, 15);
		label248.Size = size;
		this.Label36.TabIndex = 29;
		this.Label36.Text = "Opening Date";
		System.Windows.Forms.Label label249 = this.Label32;
		location = new System.Drawing.Point(7, 199);
		label249.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label250 = this.Label32;
		size = new System.Drawing.Size(100, 15);
		label250.Size = size;
		this.Label32.TabIndex = 25;
		this.Label32.Text = "Email";
		System.Windows.Forms.Label label251 = this.Label33;
		location = new System.Drawing.Point(257, 225);
		label251.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label252 = this.Label33;
		size = new System.Drawing.Size(100, 15);
		label252.Size = size;
		this.Label33.TabIndex = 26;
		this.Label33.Text = "Phone2";
		System.Windows.Forms.Label label253 = this.Label9;
		location = new System.Drawing.Point(7, 20);
		label253.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label254 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label254.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Sales Tax #";
		System.Windows.Forms.Label label255 = this.Label7;
		location = new System.Drawing.Point(7, 71);
		label255.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label256 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label256.Size = size;
		this.Label7.TabIndex = 7;
		this.Label7.Text = "Sale Tax (%)";
		System.Windows.Forms.Label label257 = this.lblSTRate;
		location = new System.Drawing.Point(7, 71);
		label257.Location = location;
		this.lblSTRate.Name = "lblSTRate";
		System.Windows.Forms.Label label258 = this.lblSTRate;
		size = new System.Drawing.Size(100, 15);
		label258.Size = size;
		this.lblSTRate.TabIndex = 7;
		this.lblSTRate.Text = "Sale Tax (%)";
		this.chkSaleTax.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox61 = this.chkSaleTax;
		location = new System.Drawing.Point(332, 19);
		checkBox61.Location = location;
		this.chkSaleTax.Name = "chkSaleTax";
		System.Windows.Forms.CheckBox checkBox62 = this.chkSaleTax;
		size = new System.Drawing.Size(160, 17);
		checkBox62.Size = size;
		this.chkSaleTax.TabIndex = 10;
		this.chkSaleTax.Text = "Print";
		this.chkSaleTax.UseVisualStyleBackColor = true;
		this.CheckBox3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox63 = this.CheckBox3;
		location = new System.Drawing.Point(332, 69);
		checkBox63.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox64 = this.CheckBox3;
		size = new System.Drawing.Size(160, 17);
		checkBox64.Size = size;
		this.CheckBox3.TabIndex = 12;
		this.CheckBox3.Text = "Sales Tax Applicable";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.opttemp.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.opttemp.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.opttemp;
		location = new System.Drawing.Point(4, 14);
		radioButton9.Location = location;
		System.Windows.Forms.RadioButton radioButton10 = this.opttemp;
		margin = new System.Windows.Forms.Padding(0);
		radioButton10.Margin = margin;
		this.opttemp.Name = "opttemp";
		System.Windows.Forms.RadioButton radioButton11 = this.opttemp;
		size = new System.Drawing.Size(129, 17);
		radioButton11.Size = size;
		this.opttemp.TabIndex = 9;
		this.opttemp.TabStop = true;
		this.opttemp.Text = "Company Owned";
		this.opttemp.UseVisualStyleBackColor = true;
		this.CheckBox5.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox65 = this.CheckBox5;
		location = new System.Drawing.Point(6, 38);
		checkBox65.Location = location;
		this.CheckBox5.Name = "CheckBox5";
		System.Windows.Forms.CheckBox checkBox66 = this.CheckBox5;
		size = new System.Drawing.Size(189, 17);
		checkBox66.Size = size;
		this.CheckBox5.TabIndex = 12;
		this.CheckBox5.Text = "Allow New Items in STR Dispatch";
		this.CheckBox5.UseVisualStyleBackColor = true;
		this.CheckBox7.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox67 = this.CheckBox7;
		location = new System.Drawing.Point(6, 84);
		checkBox67.Location = location;
		this.CheckBox7.Name = "CheckBox7";
		System.Windows.Forms.CheckBox checkBox68 = this.CheckBox7;
		size = new System.Drawing.Size(189, 17);
		checkBox68.Size = size;
		this.CheckBox7.TabIndex = 14;
		this.CheckBox7.Text = "Enable Member Card Security";
		this.CheckBox7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button9.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button10 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
		button13.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button14 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(66, 1);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button23.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button24 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
		button25.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button26 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button27 = this.btnExit;
		location = new System.Drawing.Point(965, 1);
		button27.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button28 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.pnlButtonBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pnlButtonBar.Controls.Add(this.ToolStrip1);
		this.pnlButtonBar.Controls.Add(this.btnExit);
		this.pnlButtonBar.Controls.Add(this.btnFirst);
		this.pnlButtonBar.Controls.Add(this.btnCancel);
		this.pnlButtonBar.Controls.Add(this.btnPrevious);
		this.pnlButtonBar.Controls.Add(this.btnDelete);
		this.pnlButtonBar.Controls.Add(this.btnNext);
		this.pnlButtonBar.Controls.Add(this.btnUpdate);
		this.pnlButtonBar.Controls.Add(this.btnLast);
		this.pnlButtonBar.Controls.Add(this.btnSave);
		this.pnlButtonBar.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.pnlButtonBar;
		location = new System.Drawing.Point(0, 547);
		panel.Location = location;
		this.pnlButtonBar.Name = "pnlButtonBar";
		System.Windows.Forms.Panel panel2 = this.pnlButtonBar;
		size = new System.Drawing.Size(1028, 50);
		panel2.Size = size;
		this.pnlButtonBar.TabIndex = 5;
		this.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		size = new System.Drawing.Size(20, 20);
		toolStrip.ImageScalingSize = size;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		location = new System.Drawing.Point(639, 6);
		toolStrip2.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip3 = this.ToolStrip1;
		size = new System.Drawing.Size(61, 39);
		toolStrip3.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.btnCreditCard, this.btnAccountHead, this.btnEmpType, this.btnCity, this.btnSysConfig });
		this.btnReports.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Red;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnReports.ToolTipText = "Related Operations";
		this.btnCreditCard.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCreditCard.Name = "btnCreditCard";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCreditCard;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem.Size = size;
		this.btnCreditCard.Text = "Credit Cards";
		this.btnAccountHead.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnAccountHead.Name = "btnAccountHead";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnAccountHead;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem2.Size = size;
		this.btnAccountHead.Text = "Account Heads";
		this.btnEmpType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnEmpType.Name = "btnEmpType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnEmpType;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem3.Size = size;
		this.btnEmpType.Text = "Employee Type";
		this.btnCity.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCity.Name = "btnCity";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnCity;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem4.Size = size;
		this.btnCity.Text = "City Definition";
		this.btnSysConfig.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnSysConfig.Name = "btnSysConfig";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnSysConfig;
		size = new System.Drawing.Size(189, 22);
		toolStripMenuItem5.Size = size;
		this.btnSysConfig.Text = "System Configuration";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 599);
		this.ClientSize = size;
		this.Controls.Add(this.pnlButtonBar);
		this.Controls.Add(this.TabShop);
		this.KeyPreview = true;
		this.Name = "frmDefShop";
		this.Text = "Shop Definition";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabShop.ResumeLayout(false);
		this.TabPgShop.ResumeLayout(false);
		this.TabPgShop.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.grpGLCompany.ResumeLayout(false);
		this.grpGLCompany.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox21.ResumeLayout(false);
		this.GroupBox21.PerformLayout();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox16.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpMemberShopPrefix.ResumeLayout(false);
		this.grpMemberShopPrefix.PerformLayout();
		this.grpOwnership.ResumeLayout(false);
		this.grpMisc.ResumeLayout(false);
		this.grp_CustomerDisplay.ResumeLayout(false);
		this.grp_CustomerDisplay.PerformLayout();
		this.grpGLAccounts.ResumeLayout(false);
		this.grpGLAccounts.PerformLayout();
		this.grpInvoiceOptions.ResumeLayout(false);
		this.grpInvoiceOptions.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMins).EndInit();
		this.grpShopDefinition.ResumeLayout(false);
		this.grpShopDefinition.PerformLayout();
		this.TabPgShopEmployees.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopEmployees).EndInit();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.TabPgShopAccounts.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopAccounts).EndInit();
		this.TabPgFranchiseDiscount.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdFranchiseDiscounts).EndInit();
		this.TabPgShopCreditCard.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopCreditCards).EndInit();
		this.TabPgShopLineItems.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopLineItms).EndInit();
		this.TabPgShopArea.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox14.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopArea).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.TabPgAllShopList.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdAllRecords).EndInit();
		this.TabMisc.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox17.PerformLayout();
		this.FBRPOSServiceGroupBox.ResumeLayout(false);
		this.FBRPOSServiceGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).EndInit();
		this.GrpRetail.ResumeLayout(false);
		this.GrpRetail.PerformLayout();
		this.GroupBox20.ResumeLayout(false);
		this.GroupBox20.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox46.ResumeLayout(false);
		this.GroupBox46.PerformLayout();
		this.GroupBox19.ResumeLayout(false);
		this.GroupBox19.PerformLayout();
		this.grpbxShopInvoiceFooter.ResumeLayout(false);
		this.grpbxShopInvoiceFooter.PerformLayout();
		this.grpNegativeInventory.ResumeLayout(false);
		this.grpNegativeInventory.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomizeLineItems).EndInit();
		this.grpOneLoadConfig.ResumeLayout(false);
		this.grpOneLoadConfig.PerformLayout();
		this.grpEmailServer.ResumeLayout(false);
		this.grpEmailServer.PerformLayout();
		this.Misc.ResumeLayout(false);
		this.Misc.PerformLayout();
		this.TabPgAtrrDisc.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox18.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAttrDisc).EndInit();
		this.pnlButtonBar.ResumeLayout(false);
		this.pnlButtonBar.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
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
			DataTable shopBasedInventory = new CBOCollectionDAL().GetShopBasedInventory();
			ddlShopBasedNegativeInv.DisplayMember = "Negative Inventory Title";
			ddlShopBasedNegativeInv.ValueMember = "Negative Inventory ID";
			ddlShopBasedNegativeInv.DataSource = shopBasedInventory;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()], "");
			ddlShopCity.DisplayMember = "City Name";
			ddlShopCity.ValueMember = "City ID";
			ddlShopCity.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopPriorityList.ToString()], "");
			ddlShopPriority.DisplayMember = "Priority Name";
			ddlShopPriority.ValueMember = "Priority ID";
			ddlShopPriority.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopGroupList.ToString()], "");
			ddlShopGroup.DisplayMember = "Group Name";
			ddlShopGroup.ValueMember = "Shop Group ID";
			ddlShopGroup.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString()], "");
			ddlShopType.DisplayMember = "Type Name";
			ddlShopType.ValueMember = "Shop Type ID";
			ddlShopType.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString()], "");
			ddlEmployeeType.DisplayMember = "Employee Type Name";
			ddlEmployeeType.ValueMember = "Employee Type ID";
			ddlEmployeeType.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString()], "");
			ddlShopCurrency.DisplayMember = "Currency Name";
			ddlShopCurrency.ValueMember = "Currency ID";
			ddlShopCurrency.DataSource = filterDataFromDataTable;
			DataTable cboCollectionValues = new ShopDAL().GetCboCollectionValues();
			ddlPriceIncludesVAT.DisplayMember = "ENGL_US";
			ddlPriceIncludesVAT.ValueMember = "CBOID";
			ddlPriceIncludesVAT.DataSource = cboCollectionValues;
			DataTable cboCollectionValuesAdditionalSaleTax = new ShopDAL().GetCboCollectionValuesAdditionalSaleTax();
			ddlAdditionalSaleTaxFormula.DisplayMember = "ENGL_US";
			ddlAdditionalSaleTaxFormula.ValueMember = "CBOID";
			ddlAdditionalSaleTaxFormula.DataSource = cboCollectionValuesAdditionalSaleTax;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString()], "");
			cmbSettingType.DisplayMember = "Type Name";
			cmbSettingType.ValueMember = "Type ID";
			cmbSettingType.DataSource = filterDataFromDataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetGLLocationList.ToString()]).Copy();
				if (dataTable.Rows.Count > 0)
				{
					ddlGLCompany.DisplayMember = "Location Code";
					ddlGLCompany.ValueMember = "Location ID";
					ddlGLCompany.DataSource = dataTable;
				}
			}
			Shop shop = new Shop();
			shop.ShopID = mintPkShopId;
			DataTable lineItem = new ShopDiscountSharingDAL().GetLineItem(mintPkShopId);
			FillCombosLineitem(lineItem);
			DataTable dt = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()]).Copy();
			FillListAttribute(dt);
			ShopArea shopArea = new ShopArea();
			shopArea.ShopID = mintPkShopId;
			DataTable lineItem2 = new ShopAreaDAL().GetLineItem(shopArea);
			FillCombosLineitemArea(lineItem2);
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (TabShop.SelectedTab == TabPgShopArea)
			{
				ShopArea shopArea = new ShopArea();
				shopArea.ShopID = mintPkShopId;
				DataTable all = new ShopAreaDAL().GetAll("", shopArea);
				grdShopArea.ClearStructure();
				grdShopArea.DataSource = all;
				grdShopArea.RetrieveStructure();
				ApplyGridSettings();
			}
			else if ((TabShop.SelectedTab == TabPgAllShopList) | (TabShop.SelectedIndex == 0))
			{
				DataTable all2 = new ShopDAL().GetAll();
				GrdAllRecords.ClearStructure();
				GrdAllRecords.DataSource = all2;
				GrdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				ModUtlGlobalFunctions.AddShopListToHashTable();
				FillMiscTabValues();
			}
			else if (TabShop.SelectedTab == TabPgShopEmployees)
			{
				ModUtlGlobalFunctions.AddShopEmployeeListToHashTable();
				DataTable all3 = new ShopEmployeeDAL().GetAll();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all3, " [Shop ID] = " + Conversions.ToString(mintPkShopId));
				grdShopEmployees.ClearStructure();
				grdShopEmployees.DataSource = filterDataFromDataTable.ToTable("ShopEmployee");
				grdShopEmployees.RetrieveStructure();
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(mdtUserList, "Shop_id = " + Conversions.ToString(mintPkShopId));
				DataTable dataTable = filterDataFromDataTable.ToTable();
				DataRow dataRow = dataTable.NewRow();
				dataRow["User_name"] = ModUtlVariables.gstrComboZeroIndexString;
				dataRow["User_id"] = 0;
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbUser.DisplayMember = "User_name";
				cmbUser.ValueMember = "User_id";
				cmbUser.DataSource = dataTable;
				ApplyGridSettings();
			}
			else if (TabShop.SelectedTab == TabPgShopAccounts)
			{
				Shop shop = new Shop();
				shop.ShopID = mintPkShopId;
				DataTable all4 = new ShopAccountsDAL().GetAll(shop);
				grdShopAccounts.ClearStructure();
				grdShopAccounts.DataSource = all4;
				grdShopAccounts.RetrieveStructure();
				ApplyGridSettings();
			}
			else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
			{
				Shop shop2 = new Shop();
				shop2.ShopID = mintPkShopId;
				DataTable all5 = new ShopDiscountSharingDAL().GetAll(shop2, Conversions.ToInteger(lstLineItem.SelectedValue), Condition);
				grdFranchiseDiscounts.ClearStructure();
				grdFranchiseDiscounts.DataSource = all5;
				grdFranchiseDiscounts.RetrieveStructure();
				ApplyGridSettings();
				shop2 = null;
			}
			else if (TabShop.SelectedTab == TabPgAtrrDisc)
			{
				Shop shop3 = new Shop();
				shop3.ShopID = mintPkShopId;
				DataTable allAttrDisc = new ShopDiscountSharingDAL().GetAllAttrDisc(shop3.ShopID, Conversions.ToInteger(lstAttr.SelectedValue), Condition);
				grdAttrDisc.ClearStructure();
				grdAttrDisc.DataSource = allAttrDisc;
				grdAttrDisc.RetrieveStructure();
				ApplyGridSettings();
				shop3 = null;
			}
			else if (TabShop.SelectedTab == TabPgShopCreditCard)
			{
				Shop shop4 = new Shop();
				shop4.ShopID = mintPkShopId;
				DataTable all6 = new ShopCreditCardDAL().GetAll(shop4);
				grdShopCreditCards.ClearStructure();
				grdShopCreditCards.DataSource = all6;
				grdShopCreditCards.RetrieveStructure();
				ApplyGridSettings();
			}
			else if (TabShop.SelectedTab == TabPgShopLineItems)
			{
				Shop shop5 = new Shop();
				shop5.ShopID = mintPkShopId;
				DataTable all7 = new ShopLineItemsDAL().GetAll(shop5);
				grdShopLineItms.ClearStructure();
				grdShopLineItms.DataSource = all7;
				grdShopLineItms.RetrieveStructure();
				ApplyGridSettings();
			}
			else if (TabShop.SelectedTab == TabMisc)
			{
				FillMiscTabValues();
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
			if (TabShop.SelectedTab == TabPgShopArea)
			{
				grdShopArea.RootTable.Columns[0].FormatString = "";
				grdShopArea.RootTable.Columns[3].FormatString = "";
				grdShopArea.RootTable.Columns[5].FormatString = "";
				grdShopArea.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopArea.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopArea.RootTable.Columns[0].Visible = false;
				grdShopArea.RootTable.Columns[1].Visible = false;
				grdShopArea.RootTable.Columns[2].Visible = false;
				grdShopArea.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdShopArea.RootTable.Columns[3].Width = 150;
				grdShopArea.RootTable.Columns[4].Width = 150;
				grdShopArea.RootTable.Columns[5].Width = 150;
				grdShopArea.RootTable.Columns[6].Width = 150;
				grdShopArea.RootTable.Columns[7].Width = 150;
				grdShopArea.RootTable.Columns[7].ColumnType = ColumnType.CheckBox;
				grdShopArea.TotalRow = InheritableBoolean.True;
				grdShopArea.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdShopArea.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdShopArea.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdShopArea.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopArea.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopArea.RootTable.Columns[8].FormatString = "";
				grdShopArea.RootTable.Columns[10].FormatString = "";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShopArea", grdShopArea);
			}
			else if (TabShop.SelectedTab == TabPgShopEmployees)
			{
				grdShopEmployees.RootTable.Columns[0].FormatString = "";
				grdShopEmployees.RootTable.Columns[1].FormatString = "";
				grdShopEmployees.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdShopEmployees.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopEmployees.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Manage_SPCommission"), "False", TextCompare: false) == 0)
				{
					grdShopEmployees.RootTable.Columns[18].Visible = false;
				}
				grdShopEmployees.RootTable.Columns[18].Caption = "Salesperson commission";
				grdShopEmployees.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdShopEmployees.RootTable.Columns[12].FormatString = "";
				grdShopEmployees.RootTable.Columns[0].Visible = false;
				grdShopEmployees.RootTable.Columns[1].Visible = false;
				grdShopEmployees.RootTable.Columns[13].Visible = false;
				grdShopEmployees.RootTable.Columns[12].Visible = false;
				grdShopEmployees.RootTable.Columns[11].Visible = false;
				grdShopEmployees.RootTable.Columns[6].Visible = true;
				grdShopEmployees.RootTable.Columns[6].Caption = "Phone No.";
				grdShopEmployees.RootTable.Columns[7].Visible = true;
				grdShopEmployees.RootTable.Columns[7].Caption = "Email";
				grdShopEmployees.RootTable.Columns[8].Visible = true;
				grdShopEmployees.RootTable.Columns[8].Caption = "Registration No.";
				grdShopEmployees.RootTable.Columns[2].Width = 200;
				grdShopEmployees.RootTable.Columns[7].Width = 200;
				grdShopEmployees.RootTable.Columns[4].Width = 100;
				grdShopEmployees.RootTable.Columns[12].Width = 70;
				grdShopEmployees.RootTable.Columns[14].FormatString = "";
				grdShopEmployees.RootTable.Columns[16].FormatString = "";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShopEmployees", grdShopEmployees);
			}
			else if (TabShop.SelectedTab == TabPgShopAccounts)
			{
				grdShopAccounts.RootTable.Columns[0].FormatString = "";
				grdShopAccounts.RootTable.Columns[1].FormatString = "";
				grdShopAccounts.RootTable.Columns[2].FormatString = "";
				grdShopAccounts.RootTable.Columns[0].Visible = false;
				grdShopAccounts.RootTable.Columns[1].Visible = false;
				grdShopAccounts.RootTable.Columns[2].Visible = false;
				grdShopAccounts.RootTable.Columns[7].Visible = false;
				grdShopAccounts.RootTable.Columns[3].Width = 70;
				grdShopAccounts.RootTable.Columns[4].Width = 200;
				grdShopAccounts.RootTable.Columns[5].Width = 400;
				grdShopAccounts.RootTable.Columns[5].MaxLength = 250;
				grdShopAccounts.RootTable.Columns[3].ColumnType = ColumnType.CheckBox;
				string empty = string.Empty;
				grdShopAccounts.RootTable.Columns[8].FormatString = "";
				grdShopAccounts.RootTable.Columns[10].FormatString = "";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllShopAccounts", grdShopAccounts);
				grdShopAccounts.FilterMode = FilterMode.Automatic;
				grdShopAccounts.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdShopAccounts.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdShopAccounts.RootTable.Columns[10].EditType = EditType.NoEdit;
				grdShopAccounts.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdShopAccounts.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdShopAccounts.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdShopAccounts.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
				grdShopAccounts.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				grdShopAccounts.RootTable.Columns[10].FilterEditType = FilterEditType.TextBox;
				grdShopAccounts.RootTable.Columns[11].FilterEditType = FilterEditType.TextBox;
				grdShopAccounts.RootTable.Columns[3].EditType = EditType.CheckBox;
				grdShopAccounts.RootTable.Columns[6].EditType = EditType.CheckBox;
				grdShopAccounts.RootTable.Columns[5].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
			}
			else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
			{
				grdFranchiseDiscounts.RootTable.Columns[0].Selectable = false;
				grdFranchiseDiscounts.RootTable.Columns[1].Selectable = false;
				grdFranchiseDiscounts.RootTable.Columns[2].Selectable = false;
				grdFranchiseDiscounts.RootTable.Columns[4].Selectable = false;
				grdFranchiseDiscounts.RootTable.Columns[0].FormatString = "";
				grdFranchiseDiscounts.RootTable.Columns[1].FormatString = "";
				grdFranchiseDiscounts.RootTable.Columns[4].FormatString = "";
				grdFranchiseDiscounts.RootTable.Columns[3].FormatString = "";
				grdFranchiseDiscounts.RootTable.Columns[0].Visible = false;
				grdFranchiseDiscounts.RootTable.Columns[1].Visible = false;
				if (chkShowHistory.Checked)
				{
					grdFranchiseDiscounts.RootTable.Columns[7].Visible = true;
				}
				else
				{
					grdFranchiseDiscounts.RootTable.Columns[7].Visible = false;
				}
				grdFranchiseDiscounts.RootTable.Columns[2].Width = 150;
				grdFranchiseDiscounts.RootTable.Columns[5].Width = 400;
				grdFranchiseDiscounts.RootTable.Columns[4].Width = 70;
				grdFranchiseDiscounts.RootTable.Columns[3].Width = 70;
				grdFranchiseDiscounts.RootTable.Columns[6].Width = 70;
				grdFranchiseDiscounts.RootTable.Columns[7].Width = 70;
				grdFranchiseDiscounts.RootTable.Columns[8].Visible = false;
				grdFranchiseDiscounts.RootTable.Columns[9].FormatString = "";
				grdFranchiseDiscounts.RootTable.Columns[11].FormatString = "";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdFranchiseDiscounts", grdFranchiseDiscounts);
				grdFranchiseDiscounts.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdFranchiseDiscounts.RootTable.Columns[10].EditType = EditType.NoEdit;
				grdFranchiseDiscounts.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdFranchiseDiscounts.RootTable.Columns[12].EditType = EditType.NoEdit;
				grdFranchiseDiscounts.RootTable.Columns[3].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
				grdFranchiseDiscounts.RootTable.Columns[5].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
			}
			else if (TabShop.SelectedTab == TabPgAtrrDisc)
			{
				grdAttrDisc.RootTable.Columns[0].Selectable = false;
				grdAttrDisc.RootTable.Columns[1].Selectable = false;
				grdAttrDisc.RootTable.Columns[2].Selectable = false;
				grdAttrDisc.RootTable.Columns[4].Selectable = false;
				grdAttrDisc.RootTable.Columns[0].FormatString = "";
				grdAttrDisc.RootTable.Columns[1].FormatString = "";
				grdAttrDisc.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAttrDisc.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAttrDisc.RootTable.Columns[0].Visible = false;
				grdAttrDisc.RootTable.Columns[1].Visible = false;
				if (chkshowHistoryAttrDisc.Checked)
				{
					grdAttrDisc.RootTable.Columns[7].Visible = true;
				}
				else
				{
					grdAttrDisc.RootTable.Columns[7].Visible = false;
				}
				grdAttrDisc.RootTable.Columns[2].Width = 150;
				grdAttrDisc.RootTable.Columns[5].Width = 400;
				grdAttrDisc.RootTable.Columns[4].Width = 70;
				grdAttrDisc.RootTable.Columns[3].Width = 70;
				grdAttrDisc.RootTable.Columns[6].Width = 70;
				grdAttrDisc.RootTable.Columns[7].Width = 70;
				grdAttrDisc.RootTable.Columns[8].Visible = false;
				grdAttrDisc.RootTable.Columns[9].FormatString = "";
				grdAttrDisc.RootTable.Columns[11].FormatString = "";
				grdAttrDisc.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdAttrDisc.RootTable.Columns[10].EditType = EditType.NoEdit;
				grdAttrDisc.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdAttrDisc.RootTable.Columns[12].EditType = EditType.NoEdit;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAttrDisc", grdAttrDisc);
			}
			else if (TabShop.SelectedTab == TabPgShopCreditCard)
			{
				grdShopCreditCards.RootTable.Columns[0].FormatString = "";
				grdShopCreditCards.RootTable.Columns[1].FormatString = "";
				grdShopCreditCards.RootTable.Columns[2].FormatString = "";
				grdShopCreditCards.RootTable.Columns[5].FormatString = "";
				grdShopCreditCards.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdShopCreditCards.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdShopCreditCards.RootTable.Columns[0].Visible = false;
				grdShopCreditCards.RootTable.Columns[1].Visible = false;
				grdShopCreditCards.RootTable.Columns[2].Visible = false;
				grdShopCreditCards.RootTable.Columns[7].Visible = false;
				grdShopCreditCards.RootTable.Columns[3].Width = 70;
				grdShopCreditCards.RootTable.Columns[4].Width = 170;
				grdShopCreditCards.RootTable.Columns[6].Width = 400;
				grdShopCreditCards.RootTable.Columns[5].Width = 80;
				grdShopCreditCards.RootTable.Columns[6].MaxLength = 250;
				grdShopCreditCards.RootTable.Columns[11].MaxLength = 80;
				grdShopCreditCards.RootTable.Columns[3].ColumnType = ColumnType.CheckBox;
				if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
				{
					grdShopCreditCards.RootTable.Columns[11].Width = 70;
					grdShopCreditCards.RootTable.Columns[11].Visible = true;
					grdShopCreditCards.RootTable.Columns[11].Caption = "GL Account";
					grdShopCreditCards.RootTable.Columns[11].Visible = true;
					grdShopCreditCards.RootTable.Columns[12].Visible = true;
					grdShopCreditCards.RootTable.Columns[12].Width = 250;
					grdShopCreditCards.RootTable.Columns[10].Visible = false;
				}
				else
				{
					grdShopCreditCards.RootTable.Columns[11].Visible = false;
					grdShopCreditCards.RootTable.Columns[12].Visible = false;
					grdShopCreditCards.RootTable.Columns[10].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShopCreditCards", grdShopCreditCards);
				grdShopCreditCards.RootTable.Columns[12].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[13].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[14].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[15].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[16].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdShopCreditCards.RootTable.Columns[5].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
				grdShopCreditCards.RootTable.Columns[6].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
				grdShopCreditCards.RootTable.Columns[11].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
				grdShopCreditCards.RootTable.Columns[9].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
				grdShopCreditCards.RootTable.Columns[8].CellStyle.BackColor = Color.FromArgb(255, 254, 210);
			}
			else if ((TabShop.SelectedTab == TabPgAllShopList) | (TabShop.SelectedIndex == 0))
			{
				GrdAllRecords.RootTable.Columns[0].FormatString = "";
				GrdAllRecords.RootTable.Columns[20].FormatString = "";
				GrdAllRecords.RootTable.Columns[22].FormatString = "";
				GrdAllRecords.RootTable.Columns[13].FormatString = "";
				GrdAllRecords.RootTable.Columns[25].FormatString = "";
				GrdAllRecords.RootTable.Columns[0].Visible = false;
				GrdAllRecords.RootTable.Columns[5].Visible = false;
				GrdAllRecords.RootTable.Columns[7].Visible = false;
				GrdAllRecords.RootTable.Columns[8].Visible = false;
				GrdAllRecords.RootTable.Columns[10].Visible = false;
				GrdAllRecords.RootTable.Columns[14].Visible = false;
				GrdAllRecords.RootTable.Columns[17].Visible = false;
				GrdAllRecords.RootTable.Columns[19].Visible = false;
				GrdAllRecords.RootTable.Columns[20].Visible = false;
				GrdAllRecords.RootTable.Columns[22].Visible = false;
				GrdAllRecords.RootTable.Columns[21].Visible = false;
				GrdAllRecords.RootTable.Columns[24].Visible = false;
				GrdAllRecords.RootTable.Columns[58].Visible = false;
				GrdAllRecords.RootTable.Columns[23].Visible = false;
				GrdAllRecords.RootTable.Columns[27].Visible = false;
				GrdAllRecords.RootTable.Columns[26].Visible = false;
				GrdAllRecords.RootTable.Columns[29].Visible = false;
				GrdAllRecords.RootTable.Columns[30].Visible = false;
				GrdAllRecords.RootTable.Columns[28].Visible = false;
				GrdAllRecords.RootTable.Columns[31].Visible = false;
				GrdAllRecords.RootTable.Columns[32].Visible = false;
				GrdAllRecords.RootTable.Columns[33].Visible = false;
				GrdAllRecords.RootTable.Columns[34].Visible = false;
				GrdAllRecords.RootTable.Columns[35].Visible = false;
				GrdAllRecords.RootTable.Columns[36].Visible = false;
				GrdAllRecords.RootTable.Columns[37].Visible = false;
				GrdAllRecords.RootTable.Columns[64].Visible = false;
				GrdAllRecords.RootTable.Columns[1].Width = 150;
				GrdAllRecords.RootTable.Columns[3].Width = 500;
				GrdAllRecords.RootTable.Columns[13].Width = 70;
				GrdAllRecords.RootTable.Columns[60].FormatString = "";
				GrdAllRecords.RootTable.Columns[62].FormatString = "";
				GrdAllRecords.RootTable.Columns[68].Visible = false;
				GrdAllRecords.RootTable.Columns[50].Caption = "Online Store";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", GrdAllRecords);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabShop.TabPages[TabShop.SelectedIndex].Name, "TabPgShopLineItems", TextCompare: false) == 0)
			{
				grdShopLineItms.RootTable.Columns[0].FormatString = "";
				grdShopLineItms.RootTable.Columns[0].Visible = false;
				grdShopLineItms.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdShopLineItms.RootTable.Columns[2].Width = 70;
				grdShopLineItms.RootTable.Columns[3].Width = 200;
				grdShopLineItms.RootTable.Columns[2].ColumnType = ColumnType.CheckBox;
				grdShopLineItms.RootTable.Columns[0].Visible = false;
				grdShopLineItms.RootTable.Columns[1].EditType = EditType.NoEdit;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShopLineItms", grdShopLineItms);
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

	public void SetConfigurationBaseSetting()
	{
		if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
		{
			grpGLAccounts.Visible = true;
		}
		else
		{
			grpGLAccounts.Visible = false;
		}
		string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "3", TextCompare: false) == 0)
		{
			optFranchised.Enabled = true;
		}
		else
		{
			optFranchised.Enabled = false;
		}
		try
		{
			if (ModUtlGlobalFunctions.RestaurantModule())
			{
				chkRestaurant.Enabled = true;
			}
			else
			{
				chkRestaurant.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Manage_SPCommission"), "False", TextCompare: false) == 0)
		{
			txtSPCommission.Visible = false;
			lblSPCommission.Visible = false;
			lblCommissionType.Visible = false;
		}
		else
		{
			txtSPCommission.Visible = true;
			lblSPCommission.Visible = true;
			lblCommissionType.Visible = true;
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
				if (TabShop.SelectedIndex == 0)
				{
					btnFirst.Enabled = false;
					btnPrevious.Enabled = false;
					btnNext.Enabled = false;
					btnLast.Enabled = false;
				}
				else if (TabShop.SelectedTab == TabMisc)
				{
					btnFirst.Enabled = false;
					btnPrevious.Enabled = false;
					btnNext.Enabled = false;
					btnLast.Enabled = false;
				}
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
		checked
		{
			try
			{
				string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					txtShopArea.Text = string.Empty;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, "tabpgShopArea");
				}
				else if ((TabShop.SelectedTab == TabPgAllShopList) | (TabShop.SelectedIndex == 0))
				{
					mintPkShopId = 0;
					txtShopName.Text = string.Empty;
					txtShopCode.Text = string.Empty;
					txtAddress.Text = string.Empty;
					txtIndustryCode.Text = string.Empty;
					ddlShopCity.SelectedIndex = 0;
					ddlShopPriority.SelectedIndex = 0;
					ddlShopGroup.SelectedIndex = 0;
					ddlShopType.SelectedIndex = 0;
					ddlEmpAttndnce.SelectedIndex = 0;
					ddlAdditionalSaleTaxFormula.SelectedIndex = 0;
					cmbSettingType.SelectedIndex = 0;
					ddlHoldInvoiceRestriction.SelectedIndex = 0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
					{
						ddlGLCompany.SelectedValue = Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_Company") + "");
					}
					else
					{
						grpGLCompany.Visible = false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "3", TextCompare: false) == 0)
					{
						lblShopCurrency.Visible = true;
						ddlShopCurrency.Visible = true;
						ddlShopCurrency.SelectedIndex = 0;
					}
					else
					{
						lblShopCurrency.Visible = false;
						ddlShopCurrency.Visible = false;
					}
					dtpShopOpeningDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
					dtpShopClosingDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
					dtpShopOpeningDate.Checked = false;
					dtpShopClosingDate.Checked = false;
					chkInActive.Checked = false;
					ShopInActiveStatus = 0;
					txtShopEmail.Text = string.Empty;
					txtShopPhone1.Text = string.Empty;
					txtShopPhone2.Text = string.Empty;
					txtShopSortOrder.Text = string.Empty;
					txtShopComments.Text = string.Empty;
					mblnIsReplecatedShop = false;
					txt_AdditionalSaleTax.Text = string.Empty;
					txtSTNNo.Text = string.Empty;
					txtNTNNo.Text = string.Empty;
					txtTaxInfo.Text = string.Empty;
					txtSTPercentage.Text = "0";
					txtITPercentage.Text = "0";
					chkPrintSTNNo.Checked = false;
					chkPrintNTNNo.Checked = false;
					chkSaleTaxApplicable.Checked = false;
					chkDisableDataSync.Checked = false;
					txtShopMembershipCode.Text = string.Empty;
					optCompanyOwned.Checked = true;
					chkRestaurant.Checked = false;
					chkPhyAuditImplementation.Checked = false;
					chkNewItemInSTR.Checked = false;
					chkAllowWholeSales.Checked = false;
					chkEnableMemberCardSecurity.Checked = false;
					chkAllowShopAutoClosing.Checked = false;
					chkIsWebShop.Checked = false;
					chkIntegratedWithGL.Checked = false;
					chkShowTagPrice.Checked = false;
					chkDiscountTAGPrice.Checked = false;
					chkSubtractAdjustmentDiscount.Checked = false;
					chkSubtractMarketingDiscount.Checked = false;
					chkSubtractUnitDiscount.Checked = true;
					chkSubtractCustomerDiscount.Checked = true;
					uichkShopBasedVAT.Checked = false;
					chkSaleTaxOnCard.Checked = false;
					txtSaleTaxPercentOnCard.Text = "";
					txtSaleTaxPercentOnCard.Enabled = false;
					ddlVATType.SelectedIndex = 0;
					ddlShopBasedNegativeInv.SelectedIndex = 0;
					txtVATPercentage.Text = "0";
					ddlPriceIncludesVAT.SelectedIndex = 0;
					txt_Poldisplay1.Text = "";
					txt_Poldisplay2.Text = "";
					if ((Conversions.ToDouble(text) == 1.0) | (Conversions.ToDouble(text) == 2.0))
					{
						txtMins.Visible = false;
						Label11.Visible = false;
						Label10.Visible = false;
					}
					else
					{
						txtMins.Visible = true;
						txtMins.Value = 0m;
						Label11.Visible = true;
						Label10.Visible = true;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
					{
						SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
						txtGLSale.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_sale"));
						txtGLSale.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_sale") + ""));
						txtGLSale.txtACName_Validating(null, null);
						txtGLExpense.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_exp"));
						txtGLExpense.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_exp") + ""));
						txtGLExpense.txtACName_Validating(null, null);
						txtGLCashInHand.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_cashInHand"));
						txtGLCashInHand.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_cashInHand") + ""));
						txtGLCashInHand.txtACName_Validating(null, null);
						txtGLCOGS.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_COGS"));
						txtGLCOGS.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_COGS") + ""));
						txtGLCOGS.txtACName_Validating(null, null);
						txtGLCrCardReceived.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_CrCard"));
						txtGLCrCardReceived.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_CrCard") + ""));
						txtGLCrCardReceived.txtACName_Validating(null, null);
						lblGLCOGSAccText.Text = txtGLCOGS.AccountNameLabel.Text;
						lblGLCCardRecAccText.Text = txtGLCrCardReceived.AccountNameLabel.Text;
						mfrmSupplierAccountMapping.txtSupplierBankAccount.Text = systemConfigurationDAL.getDetail_Code(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_Bank"));
						mfrmSupplierAccountMapping.txtSupplierBankAccount.GLAccountID = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Default_gl_acc_Bank") + ""));
						mfrmSupplierAccountMapping.txtSupplierBankAccount.txtACName_Validating(null, null);
						mfrmSupplierAccountMapping.lblSupplierBank.Text = mfrmSupplierAccountMapping.txtSupplierBankAccount.AccountNameLabel.Text;
					}
					if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SupplierPaymentIntegrationforStores").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0)))
					{
						MapSupplierGLAccount.Enabled = true;
					}
					else
					{
						MapSupplierGLAccount.Enabled = false;
					}
					txtGLShop.Text = string.Empty;
					TabShop.SelectTab(0);
					txtShopName.Focus();
					lblShopInfo1.Text = string.Empty;
					lblShopInfo2.Text = string.Empty;
					lblShopInfo3.Text = string.Empty;
					lblShopInfo4.Text = string.Empty;
					lblShopInfo5.Text = string.Empty;
					lblShopInfoAtrrDisc.Text = string.Empty;
					txtshopIP.Text = string.Empty;
					txtShopWindowuser.Text = string.Empty;
					txtShopWindowPass.Text = string.Empty;
					txtSQLInstnc.Text = string.Empty;
					txtShopCandelaPath.Text = string.Empty;
					txtMailServer.Text = string.Empty;
					txtEmail.Text = string.Empty;
					txtUserName.Text = string.Empty;
					txtMerchantStoreId.Text = string.Empty;
					txtPassword.Text = string.Empty;
					chkSSL.Checked = false;
					TxtOneLoadUserName.Text = string.Empty;
					txtOneLoadPass.Text = string.Empty;
					txtAllowedTab.Text = string.Empty;
					txtMerchantStoreId.Text = string.Empty;
					txtShopMembershipCode.Enabled = true;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(0));
					mblnIsAnyShopSelected = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
					{
						btnMakeShopNRepl.Visible = false;
					}
					try
					{
						chkRFID.Checked = false;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled"), "False", TextCompare: false) == 0)
						{
							chkRFID.Visible = false;
						}
						else
						{
							chkRFID.Visible = true;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						chkRFID.Visible = false;
						ProjectData.ClearProjectError();
					}
					btnSyncRFIDData.Visible = false;
					ChkSalespersonCommission.Checked = false;
					RFIDDBValue = false;
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					mintPkShopEmployeeID = 0;
					txtShopEmployeeCode.Text = string.Empty;
					txtShopEmployeeName.Text = string.Empty;
					txtShopEmployeePhone.Text = string.Empty;
					txtShopEmployeeEmail.Text = string.Empty;
					txtShopEmployeeRegNumber.Text = string.Empty;
					lnkANum.Visible = false;
					ddlEmployeeType.SelectedIndex = 0;
					txtEmployeeSalary.Text = Conversions.ToString(0);
					dtpEmployeeStartDate.Text = Conversions.ToString(DateTime.Today);
					dtpEmployeeStartDate.Checked = true;
					dtpEmployeeEndDate.Text = Conversions.ToString(DateTime.Today);
					dtpEmployeeEndDate.Checked = false;
					chkSetAsSalesPerson.Checked = true;
					txtSPCommission.Text = string.Empty;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(1));
				}
				else if (TabShop.SelectedTab != TabPgShopAccounts)
				{
					if (TabShop.SelectedTab == TabPgFranchiseDiscount)
					{
						GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
						ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(3));
					}
					else if (TabShop.SelectedTab == TabPgAtrrDisc)
					{
						GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
						ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(9));
					}
					else if (TabShop.SelectedTab != TabPgShopCreditCard)
					{
					}
				}
				txtShopInvoiceFooter.Text = string.Empty;
				chkbxShopInvoiceFooter.Checked = false;
				chkPrintCustomersInfoOnSale.Checked = false;
				EnableFBRIntegration.Checked = false;
				txtStartDate.Text = string.Empty;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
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
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString().Trim(), "tabpgShopArea", TextCompare: false) == 0) & (TabShop.SelectedTab == TabPgShopArea))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
					grdShopArea.Enabled = false;
					txtShopArea.Clear();
					txtShopMaxQuantity.Clear();
					txtShopMaxValue.Clear();
					txtShopArea.Focus();
					lstLineItemArea.Enabled = true;
					chkForCompleteShop.Enabled = true;
					chkForCompleteShop.Checked = false;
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
					grdShopArea.Enabled = true;
					grdShopArea.Focus();
					grdShopArea_SelectionChanged(null, null);
					lstLineItemArea.Enabled = false;
					chkForCompleteShop.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdShopArea.Enabled = true;
					grdShopArea.Focus();
					lstLineItemArea.Enabled = false;
				}
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedIndex == 0))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					txtShopCode.Enabled = true;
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
					btnMakeShopNRepl.Visible = false;
					SetNavigationButtons(Mode);
					GrdAllRecords.Enabled = false;
					chkRFID.Enabled = true;
					chkInActive.Visible = false;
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
					if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
					{
						if (mblnIsReplecatedShop)
						{
							txtShopCode.Enabled = false;
						}
						else
						{
							txtShopCode.Enabled = true;
						}
					}
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					GrdAllRecords.Enabled = true;
					GrdAllRecords.Focus();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
					{
						chkInActive.Visible = false;
					}
					else
					{
						chkInActive.Visible = true;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					GrdAllRecords.Enabled = true;
					GrdAllRecords.Focus();
				}
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedTab == TabPgShopEmployees))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
					grdShopEmployees.Enabled = false;
					EmployeeTabMode = "NEW";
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
					grdShopEmployees.Enabled = true;
					grdShopEmployees.Focus();
					EmployeeTabMode = "EDIT";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = true;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdShopEmployees.Enabled = true;
					grdShopEmployees.Focus();
					EmployeeTabMode = "READONLY";
				}
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedTab == TabPgShopAccounts))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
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
					grdShopAccounts.Enabled = true;
					grdShopAccounts.Focus();
				}
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedTab == TabPgShopCreditCard))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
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
					grdShopCreditCards.Enabled = true;
					grdShopCreditCards.Focus();
				}
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedTab == TabPgFranchiseDiscount))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdFranchiseDiscounts.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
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
					btnCancel.Enabled = true;
					SetNavigationButtons(Mode);
					grdFranchiseDiscounts.Enabled = true;
					grdFranchiseDiscounts.Focus();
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
					grdFranchiseDiscounts.Enabled = true;
					grdFranchiseDiscounts.Focus();
				}
			}
			else if (TabShop.SelectedTab == TabPgAtrrDisc)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
					grdAttrDisc.Enabled = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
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
					btnCancel.Enabled = true;
					SetNavigationButtons(Mode);
					grdAttrDisc.Enabled = true;
					grdAttrDisc.Focus();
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
					grdAttrDisc.Enabled = true;
					grdAttrDisc.Focus();
				}
			}
			else if (TabShop.SelectedTab == TabPgAllShopList)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdShopEmployees.Enabled = false;
			}
			else if (((double)TabShop.SelectedIndex == Conversions.ToDouble(Condition.ToString().Trim())) & (TabShop.SelectedTab == TabPgShopLineItems))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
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
					grdShopAccounts.Enabled = true;
					grdShopAccounts.Focus();
				}
			}
			else if (TabShop.SelectedTab == TabMisc && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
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
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar5.btnExport.Enabled = false;
				UiCtrlGridBar6.btnExport.Enabled = false;
				UiCtrlGridBar7.btnExport.Enabled = false;
				UiCtrlGridBar8.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar3.btnPrint.Enabled = false;
				UiCtrlGridBar4.btnPrint.Enabled = false;
				UiCtrlGridBar5.btnPrint.Enabled = false;
				UiCtrlGridBar6.btnPrint.Enabled = false;
				UiCtrlGridBar7.btnPrint.Enabled = false;
				UiCtrlGridBar8.btnPrint.Enabled = false;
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
		checked
		{
			bool result = default(bool);
			try
			{
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopArea.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAreaRequired"));
							txtShopArea.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopArea.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtShopArea.Text.Trim())) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtShopArea.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMaxQuantity.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtShopMaxQuantity.Text.Trim())) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtShopMaxQuantity.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMaxValue.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtShopMaxValue.Text.Trim())) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
							txtShopMaxValue.Focus();
							result = false;
							return result;
						}
						if (Mode == global::Utility.Utility.EnumDataMode.Edit)
						{
							FillModel();
							result = true;
							return result;
						}
					}
					FillModel();
					if ((chkForCompleteShop.Enabled && chkForCompleteShop.Checked) ? true : false)
					{
						if (grdShopArea.RowCount != 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAreaExistLineItem"));
							result = false;
							return result;
						}
						mobjShopArea.LineItemID = -1;
						mobjShopArea.ForCompleteShop = true;
						result = true;
						return result;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
					{
						result = new ShopAreaDAL().IsValidateForDelete(mobjShopArea);
						return result;
					}
					new ShopAreaDAL().IsValidateForSave(mobjShopArea);
					result = true;
					return result;
				}
				if ((TabShop.SelectedTab == TabPgAllShopList) | (TabShop.SelectedIndex == 0))
				{
					int num = (int)Math.Round(Conversion.Val(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Shop_License"), "f")));
					string strSql = "SELECT COUNT(shop_id) FROM tbldefshops where closing_date is null ";
					DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					int num2 = default(int);
					if (dataRow != null)
					{
						num2 = (int)Math.Round(Conversion.Val(dataRow[0].ToString() + ""));
					}
					if (Mode == global::Utility.Utility.EnumDataMode.New && num2 >= num)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopLicReq"));
						result = false;
						return result;
					}
					if (!chkInActive.Checked && num2 + ShopInActiveStatus > num)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Total defined shops are more than the licensed shops. Please deactivate some unused shops");
						result = false;
						return result;
					}
					if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopName.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
							txtShopName.Focus();
							result = false;
							return result;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
							txtShopCode.Focus();
							result = false;
							return result;
						}
						if (ddlShopCity.SelectedIndex == 0)
						{
							throw new Exception(global::Utility.Utility.gstrMsgNoCity);
						}
						if (ddlShopPriority.SelectedIndex == 0)
						{
							throw new Exception(global::Utility.Utility.gstrMsgNoShopPriority);
						}
						if (ddlShopGroup.SelectedIndex == 0)
						{
							throw new Exception(global::Utility.Utility.gstrMsgNoShopGroup);
						}
						if (ddlShopType.SelectedIndex == 0)
						{
							throw new Exception(global::Utility.Utility.gstrMsgNoShopRegion);
						}
						if (!dtpShopOpeningDate.Checked)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOpeningDateRequired"));
							dtpShopOpeningDate.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopSortOrder.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtShopSortOrder.Text.Trim()))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
							txtShopSortOrder.Focus();
							result = false;
							return result;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMembershipCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMemberShopPrefixReq"));
							txtShopMembershipCode.Focus();
							result = false;
							return result;
						}
						if (txtShopMembershipCode.Text.Trim().Length < 3)
						{
							throw new Exception(global::Utility.Utility.gstrMsgDuplicateCodeshopprefixinput);
						}
						if (chkIntegratedWithGL.Checked)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGLShop.Text, string.Empty, TextCompare: false) == 0)
							{
								ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLShopCode"));
								txtGLShop.Focus();
								result = false;
								return result;
							}
							if (ddlGLCompany.SelectedIndex == 0)
							{
								ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSlctGLCmpny"));
								ddlGLCompany.Focus();
								result = false;
								return result;
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							txtShopSortOrder.Text = Conversions.ToString(0);
						}
						else
						{
							if (Conversion.Val(txtVATPercentage.Text.Trim()) > 100.0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueGr100Validation"));
								txtVATPercentage.Focus();
								result = false;
								return result;
							}
							if (unchecked(0 - (double.TryParse(txt_AdditionalSaleTax.Text.Trim(), out rest) ? 1 : 0)) > 100)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueGr100Validation"));
								txt_AdditionalSaleTax.Focus();
								result = false;
								return result;
							}
						}
						if (chkSaleTaxOnCard.Checked && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSaleTaxPercentOnCard.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSaleTaxPercentOnCard.Text, "0", TextCompare: false) == 0)))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Please enter a valid value in Sale Tax on Card's Payment");
							txtSaleTaxPercentOnCard.Focus();
							result = false;
							return result;
						}
						if ((chkIntegratedWithGL.Checked && txtGLShop.Text.Trim().Length < 3) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgGLshopCodeValidation"));
							txtGLShop.Focus();
							result = false;
							return result;
						}
						if ((chkShowTagPrice.Checked && ddlPriceIncludesVAT.SelectedIndex == 2) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShowTagPriceAndPriceExcludeVat"));
							ddlPriceIncludesVAT.Focus();
							result = false;
							return result;
						}
						if (((chkShowTagPrice.Checked && ddlPriceIncludesVAT.SelectedIndex == 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), "False", TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShowTagPriceAndPriceExcludeVat"));
							ddlPriceIncludesVAT.Focus();
							result = false;
							return result;
						}
						if (Mode == global::Utility.Utility.EnumDataMode.Edit)
						{
							bool voucherCount = new ShopDAL().GetVoucherCount(mintPkShopId);
							bool flag = false;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
							{
								flag = true;
							}
							if (flag)
							{
								bool flag2 = Conversions.ToBoolean(GrdAllRecords.GetValue(39));
								object objectValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(chkIntegratedWithGL.Checked, true, false));
								if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(flag2, objectValue, TextCompare: false), voucherCount)))
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGLintegrationVal"));
									result = false;
									return result;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(49).ToString(), ddlGLCompany.Text, TextCompare: false) != 0) & voucherCount)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGLComapnyVal"));
									result = false;
									return result;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(37).ToString(), txtGLShop.Text, TextCompare: false) != 0) & voucherCount)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgGLShopCodeVal"));
									result = false;
									return result;
								}
							}
						}
					}
					if ((TabShop.SelectedIndex == 0 && global::Utility.Utility.EnumDataMode.New == Mode) ? true : false)
					{
						FillModel("New");
					}
					else
					{
						FillModel();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
					{
						result = new ShopDAL().IsValidateForDelete(mobjShopModel);
						return result;
					}
					new ShopDAL().IsValidateForSave(mobjShopModel);
					result = true;
					return result;
				}
				if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopEmployeeName.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
							txtShopEmployeeName.Focus();
							result = false;
							return result;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopEmployeeCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
							txtShopEmployeeCode.Focus();
							result = false;
							return result;
						}
						if (ddlEmployeeType.SelectedIndex == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgComboSelectionRequired"));
							ddlEmployeeType.Focus();
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeSalary.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtEmployeeSalary.Text.Trim())) ? true : false)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
							txtEmployeeSalary.Focus();
							result = false;
							return result;
						}
						if (dtpEmployeeStartDate.Checked & dtpEmployeeEndDate.Checked)
						{
							if (DateTime.Compare(dtpEmployeeEndDate.Value, dtpEmployeeStartDate.Value) < 0)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndDateValidation"));
								dtpEmployeeEndDate.Focus();
								result = false;
								return result;
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeSalary.Text.Trim(), string.Empty, TextCompare: false) == 0)
						{
							txtEmployeeSalary.Text = Conversions.ToString(0);
						}
						if (chkSetAsSalesPerson.Checked & (cmbUser.SelectedIndex > 0))
						{
							string strSql2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select * from tblDefShopEmployees Where readonly=", cmbUser.SelectedValue), " And shop_employee_id <> "), mintPkShopEmployeeID));
							DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
							if (dataRow2 != null)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrUserMapSalesperson"));
								cmbUser.Focus();
								result = false;
								return result;
							}
						}
					}
					FillModel();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
					{
						result = new ShopEmployeeDAL().IsValidateForDelete(mobjShopEmployeeModel);
						return result;
					}
					new ShopEmployeeDAL().IsValidateForSave(mobjShopEmployeeModel);
					result = true;
					return result;
				}
				if (TabShop.SelectedTab == TabPgShopAccounts)
				{
					grdShopAccounts.UpdateData();
					grdShopAccounts.RetrieveStructure();
					ApplyGridSettings();
					bool flag3 = false;
					GridEXRow[] rows = grdShopAccounts.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[3].Value, true, TextCompare: false))
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgAcSeletion_ShopForm"));
					}
					FillModel();
					result = new ShopAccountsDAL().IsValidateForUpdate(mobjShopAccountModel);
					return result;
				}
				if (TabShop.SelectedTab == TabPgShopCreditCard)
				{
					grdShopCreditCards.UpdateData();
					bool flag4 = false;
					GridEXRow[] rows2 = grdShopCreditCards.GetRows();
					foreach (GridEXRow gridEXRow2 in rows2)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow2.Cells[3].Value, true, TextCompare: false))
						{
							flag4 = true;
							break;
						}
					}
					if (!flag4)
					{
						throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgCrCardSeletion"));
					}
					FillModel();
					result = new ShopCreditCardDAL().IsValidateForUpdate(mobjShopCreditCardModel);
					return result;
				}
				if (TabShop.SelectedTab == TabPgFranchiseDiscount)
				{
					FillModel();
					if (new ShopDiscountSharingDAL().isValidStartdate(mobjShopDiscountSharingModel, Conversions.ToInteger(lstLineItem.SelectedValue)))
					{
						result = true;
						return result;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgStartDateofDiscount"));
					result = false;
					return result;
				}
				if (TabShop.SelectedTab == TabPgAtrrDisc)
				{
					FillModel();
					if (new ShopDiscountSharingDAL().isValidStartdateAttrDisc(mobjShopDiscountSharingModelAttrDisc, Conversions.ToInteger(lstAttr.SelectedValue)))
					{
						result = true;
						return result;
					}
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgStartDateofDiscount"));
					result = false;
					return result;
				}
				if (TabShop.SelectedTab == TabPgShopLineItems)
				{
					FillModel();
					result = true;
					return result;
				}
				if (TabShop.SelectedTab == TabMisc)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmail.Text, txtUserName.Text, TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgEmailDoesNotMatch"));
						result = false;
						return result;
					}
					if (!EnableFBRIntegration.Checked & EnableFBRIntegration.Visible)
					{
						string strSql3 = "Select FBRInvoiceNo from tblSales where shop_id = " + Conversions.ToString(mintPkShopId) + " and  FBRInvoiceNo is not null and len(FBRInvoiceNo)>0";
						DataTable dataTable = new DALReports().GetDataTable(strSql3);
						if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("You can't Switch OFF FBR Integration as there are FBR Integrated sales against this shop.");
							result = false;
							return result;
						}
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAllowedTab.Text.Trim(), string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtAllowedTab.Text.Trim())) ? true : false)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
						txtAllowedTab.Focus();
						result = false;
						return result;
					}
					if (Conversion.Val(txtAllowedTab.Text + "") > 0.0)
					{
						int num3 = 0;
						try
						{
							num3 = Conversions.ToInteger(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("AllowedTab"), "f").ToString());
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							num3 = 0;
							ProjectData.ClearProjectError();
						}
						if (num3 == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Total allowed tab is 0, you can not set this value for shop");
							result = false;
							return result;
						}
						ShopEmailDAL shopEmailDAL = new ShopEmailDAL();
						int alreadyAssignedTab = shopEmailDAL.GetAlreadyAssignedTab(mintPkShopId);
						if (Conversion.Val(txtAllowedTab.Text + "") > (double)(num3 - alreadyAssignedTab))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Total allowed tabs are " + Conversions.ToString(num3) + " and already assigned to other shops are " + Conversions.ToString(alreadyAssignedTab) + ". \r\n You cannot assign more than " + Conversions.ToString(num3 - alreadyAssignedTab) + " ");
							result = false;
							return result;
						}
					}
					FillModel();
					result = true;
					return result;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Area already exist for complete shop", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAreaExistCompleteShop"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "Area already exist for line item", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAreaExistLineItem"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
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

	public void FillModel(string Condition = "")
	{
		int lErl = 45;
		checked
		{
			try
			{
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					mobjShopArea = new ShopArea();
					ShopArea shopArea = mobjShopArea;
					shopArea.ShopID = mintPkShopId;
					shopArea.Area = Conversions.ToInteger(txtShopArea.Text.Trim());
					shopArea.MaxQuantity = Convert.ToInt32(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMaxQuantity.Text.Trim(), "", TextCompare: false) == 0, "0", txtShopMaxQuantity.Text.Trim())));
					shopArea.MaxValue = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMaxValue.Text.Trim(), "", TextCompare: false) == 0, "0.00", txtShopMaxValue.Text.Trim()))));
					if (grdShopArea.Enabled)
					{
						shopArea.LineItemID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdShopArea.GetValue(2).ToString()), "", grdShopArea.GetValue(2).ToString()));
					}
					else
					{
						shopArea.LineItemID = Conversions.ToInteger(lstLineItemArea.SelectedValue);
					}
					shopArea.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					shopArea.EnteredDate = CBOCollectionDAL.GetServerDateTime();
					shopArea.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					shopArea.EditedDate = CBOCollectionDAL.GetServerDateTime();
					shopArea.ActivityLog.ShopID = -1;
					shopArea.ActivityLog.ScreenTitle = TabPgShopArea.Text;
					shopArea.ActivityLog.LogGroup = "Configuration";
					shopArea.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopArea = null;
				}
				else if (TabShop.SelectedTab == TabPgShop)
				{
					mobjShopModel = new Shop();
					Shop shop = mobjShopModel;
					shop.ShopID = mintPkShopId;
					shop.ShopName = txtShopName.Text.Replace("'", "''").Trim();
					shop.ShopCode = txtShopCode.Text.Replace("'", "''").Trim();
					shop.shopAddress = txtAddress.Text.Replace("'", "''").Trim();
					shop.City.CityID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(ddlShopCity.SelectedValue));
					shop.shopPriority.ShopPriorityID = Conversions.ToInteger(ddlShopPriority.SelectedValue);
					shop.shopGroup.ShopGroupID = Conversions.ToInteger(ddlShopGroup.SelectedValue);
					shop.shopType.ShopTypeID = Conversions.ToInteger(ddlShopType.SelectedValue);
					shop.shopOpeningDate = Conversions.ToDate(Interaction.IIf(!dtpShopOpeningDate.Checked, DateTime.MinValue, dtpShopOpeningDate.Value.Date.ToString("yyyy-MM-dd")));
					shop.shopClosingDate = Conversions.ToDate(Interaction.IIf(!chkInActive.Checked, DateTime.MinValue, DateTime.Now.Date.ToString("yyyy-MM-dd")));
					shop.shopEmail = txtShopEmail.Text.Replace("'", "''").Trim();
					shop.shopPhone1 = txtShopPhone1.Text.Replace("'", "''").Trim();
					shop.shopPhone2 = txtShopPhone2.Text.Replace("'", "''").Trim();
					shop.SortOrder = (int)Math.Round(Conversion.Val(txtShopSortOrder.Text.Replace("'", "''").Trim()));
					shop.Comments = txtShopComments.Text.Replace("'", "''").Trim();
					shop.settingType = Conversions.ToInteger(cmbSettingType.SelectedValue);
					shop.RFIDShop = chkRFID.Checked;
					shop.shopSTNNo = txtSTNNo.Text.Replace("'", "''").Trim();
					shop.shopNTNNo = txtNTNNo.Text.Replace("'", "''").Trim();
					shop.TaxInfo = txtTaxInfo.Text.Replace("'", "''").Trim();
					shop.STPercentage = Conversion.Val(txtSTPercentage.Text.Replace("'", "").Trim());
					shop.IncomeTaxPercentage = Conversion.Val(txtITPercentage.Text.Replace("'", "").Trim());
					shop.PrintSTNNo = chkPrintSTNNo.Checked;
					shop.PrintNTNNo = chkPrintNTNNo.Checked;
					shop.IsSTApplicable = chkSaleTaxApplicable.Checked;
					shop.shopMembershipCode = txtShopMembershipCode.Text.Replace("'", "''").Trim();
					shop.shopOwnerShip = Conversions.ToInteger(Interaction.IIf(optCompanyOwned.Checked, 2, 1));
					shop.IsDisableDataSync = Conversions.ToBoolean(Interaction.IIf(chkDisableDataSync.Checked, 1, 0));
					shop.IndustryCode = txtIndustryCode.Text.Replace("'", "''").Trim();
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "new_item_in_str_dispatch";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkNewItemInSTR.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "physical_audit_implement";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkPhyAuditImplementation.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsMembershipSecurity";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkEnableMemberCardSecurity.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsWholeSales";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkAllowWholeSales.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "isShopAutoClosing";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkAllowShopAutoClosing.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "isWebShop";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkIsWebShop.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "isShopBasedVAT";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(uichkShopBasedVAT.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "chkSaleTaxOnCard";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkSaleTaxOnCard.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "txtSaleTaxPercentOnCard";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Conversion.Val(txtSaleTaxPercentOnCard.Text + ""));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "VATType";
					shop.ShopConfigItem.ShopConfigurationValue = ddlVATType.Text;
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "ShopBasedNegativeInventory";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlShopBasedNegativeInv.SelectedValue);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "VATPercentage";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(Conversion.Val(txtVATPercentage.Text) == 0.0, 0, Conversion.Val(txtVATPercentage.Text)));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "PriceIncludesVAT";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlPriceIncludesVAT.SelectedValue);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsSubtractCustomerDiscount";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkSubtractCustomerDiscount.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsSubtractUnitDiscount";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkSubtractUnitDiscount.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsSubtractMarketingDiscount";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkSubtractMarketingDiscount.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsSubtractAdjustmentDiscount";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkSubtractAdjustmentDiscount.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsDiscountTAGPrice";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkDiscountTAGPrice.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsShowTagPrice";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkShowTagPrice.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "HoldInvoiceRestriction";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlHoldInvoiceRestriction.SelectedIndex);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "isGLIntegratedForShop";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkIntegratedWithGL.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_sale";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(txtGLSale.txtACCode.Text.Length > 0, txtGLSale.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_expense";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(txtGLExpense.txtACCode.Text.Length > 0, txtGLExpense.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_phy_audit_expense";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(txtGLPhyAuditExpense.GLAccountID);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_cash_in_hand";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(txtGLCashInHand.txtACCode.Text.Length > 0, txtGLCashInHand.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_COGS";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(txtGLCOGS.txtACCode.Text.Length > 0, txtGLCOGS.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_cr_card_rec";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(txtGLCrCardReceived.txtACCode.Text.Length > 0, txtGLCrCardReceived.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_acc_Bank";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(mfrmSupplierAccountMapping.txtSupplierBankAccount.txtACCode.Text.Length > 0, mfrmSupplierAccountMapping.txtSupplierBankAccount.GLAccountID, 0));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "gl_shop_code";
					shop.ShopConfigItem.ShopConfigurationValue = txtGLShop.Text;
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_Auto_Replication";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(txtMins.Value);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Customer_Display_Message";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txt_Poldisplay1.Text, "", TextCompare: false) == 0, "WELCOME", txt_Poldisplay1.Text), "~"), txt_Poldisplay2.Text));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "GL_Company";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlGLCompany.SelectedValue);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Addtional_Sale_Tax";
					shop.ShopConfigItem.ShopConfigurationValue = Conversion.Val(txt_AdditionalSaleTax.Text).ToString();
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_Default_Currency";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlShopCurrency.SelectedValue);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Emp_Attendance";
					shop.ShopConfigItem.ShopConfigurationValue = ddlEmpAttndnce.Text;
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Additional_Sale_Tax_Formula";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlAdditionalSaleTaxFormula.SelectedValue);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Pop3Server";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtMailServer.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "EMailFromAddress";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtEmail.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "MailServerUser";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtUserName.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Merchant_Store_Id";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtMerchantStoreId.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "MailServerPassword";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtPassword.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "MailServerSSL";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(unchecked((int)chkSSL.CheckState));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_IP_Address";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtshopIP.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_SQLInst_Name";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtSQLInstnc.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_Window_UserName";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtShopWindowuser.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_Candela_Path";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(txtShopCandelaPath.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "AssemblyConsumptionLevel";
					shop.ShopConfigItem.ShopConfigurationValue = "2";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "ShopBasedNegativeInventorySTR";
					shop.ShopConfigItem.ShopConfigurationValue = "1";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_Windows_Password";
					shop.ShopConfigItem.ShopConfigurationValue = global::Utility.Utility.SymmetricEncryption.Encrypt(txtShopWindowPass.Text, "f");
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Restaurant_Sales";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkRestaurant.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "OneLoadUserName";
					shop.ShopConfigItem.ShopConfigurationValue = funFilterReserveText(TxtOneLoadUserName.Text);
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "OneLoadPassword";
					shop.ShopConfigItem.ShopConfigurationValue = global::Utility.Utility.SymmetricEncryption.Encrypt(txtOneLoadPass.Text, "f");
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.IsReplicatedShop = mblnIsReplecatedShop;
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "ShopReConfiguredDate";
					shop.ShopConfigItem.ShopConfigurationValue = DateTime.Now.ToString("yyyy-MM-dd");
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "Shop_PO_Validity_Days";
					shop.ShopConfigItem.ShopConfigurationValue = "14";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "InvoicePrescriptionPath";
					shop.ShopConfigItem.ShopConfigurationValue = "";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "PrintCustomer''sInfoOnSalesReceipt";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkPrintCustomersInfoOnSale.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "New", TextCompare: false) == 0)
					{
						shop.ShopConfigItem = new ShopConfiguration();
						shop.ShopConfigItem.ShopConfigurationName = "EnableFBRIntegration";
						shop.ShopConfigItem.ShopConfigurationValue = global::Utility.Utility.SymmetricEncryption.Encrypt("False", "f");
						shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
						shop.ShopConfigItem = new ShopConfiguration();
						shop.ShopConfigItem.ShopConfigurationName = "FBRPOSServiceFeeItem";
						shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(0);
						shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					}
					scalepath = new ShopDeviceConfigDAL().getvalidation(shop.ShopID);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(scalepath, "no", TextCompare: false) == 0)
					{
						shop.ShopConfigItem = new ShopConfiguration();
						shop.ShopConfigItem.ShopConfigurationName = "Weighing_scale_path";
						shop.ShopConfigItem.ShopConfigurationValue = "";
						shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					}
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "ShopBasedInvoiceFooter";
					if ((chkbxShopInvoiceFooter.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopInvoiceFooter.Text.Trim(), "", TextCompare: false) != 0) ? true : false)
					{
						shop.ShopConfigItem.ShopConfigurationValue = txtShopInvoiceFooter.Text.Trim().Replace("'", "''");
					}
					else
					{
						shop.ShopConfigItem.ShopConfigurationValue = "";
					}
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "RetailTourism";
					shop.ShopConfigItem.ShopConfigurationValue = "False";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "IsMandatoryRetailTourRestriction";
					shop.ShopConfigItem.ShopConfigurationValue = "True";
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.ShopConfigItem = new ShopConfiguration();
					shop.ShopConfigItem.ShopConfigurationName = "EnableSalespersonCommissiononNetSale";
					shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(ChkSalespersonCommission.Checked, "True", "False"));
					shop.ShopConfigurationItems.Add(shop.ShopConfigItem);
					shop.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					shop.EnteredDate = CBOCollectionDAL.GetServerDateTime();
					shop.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					shop.EditedDate = CBOCollectionDAL.GetServerDateTime();
					shop.ActivityLog.ShopID = -1;
					shop.ActivityLog.ScreenTitle = TabPgShop.Text;
					shop.ActivityLog.LogGroup = "Configuration";
					shop.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shop = null;
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					mobjShopEmployeeModel = new ShopEmployee();
					ShopEmployee shopEmployee = mobjShopEmployeeModel;
					shopEmployee.ShopEmployeeID = mintPkShopEmployeeID;
					shopEmployee.Shop.ShopID = mintPkShopId;
					shopEmployee.EmployeeCode = txtShopEmployeeCode.Text.Replace("'", "''").Trim();
					shopEmployee.EmployeeName = txtShopEmployeeName.Text.Replace("'", "''").Trim();
					shopEmployee.EmployeePhone = txtShopEmployeePhone.Text.Replace("'", "''").Trim();
					shopEmployee.EmployeeEmail = txtShopEmployeeEmail.Text.Replace("'", "''").Trim();
					shopEmployee.EmployeeRegistrationNumber = txtShopEmployeeRegNumber.Text.Replace("'", "''").Trim();
					shopEmployee.EmployeeType.EmployeeTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(ddlEmployeeType.SelectedValue));
					shopEmployee.EmployeeSalary = (long)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeSalary.Text, "", TextCompare: false) == 0, 0.0, txtEmployeeSalary.Text))));
					shopEmployee.EmployeeStartDate = Conversions.ToDate(Interaction.IIf(!dtpEmployeeStartDate.Checked, DateTime.MinValue, dtpEmployeeStartDate.Value.Date.ToString("yyyy-MM-dd")));
					shopEmployee.EmployeeEndDate = Conversions.ToDate(Interaction.IIf(!dtpEmployeeEndDate.Checked, DateTime.MinValue, dtpEmployeeEndDate.Value.Date.ToString("yyyy-MM-dd")));
					shopEmployee.IsSalesPerson = chkSetAsSalesPerson.Checked;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSPCommission.Text, "", TextCompare: false) == 0)
					{
						shopEmployee.SPCommission = 0.0;
					}
					else
					{
						shopEmployee.SPCommission = Conversions.ToDouble(txtSPCommission.Text);
					}
					shopEmployee.AttachedUser = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(cmbUser.SelectedValue)));
					shopEmployee.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					shopEmployee.EnteredDate = CBOCollectionDAL.GetServerDateTime();
					shopEmployee.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					shopEmployee.EditedDate = CBOCollectionDAL.GetServerDateTime();
					shopEmployee.ActivityLog.ShopID = -1;
					shopEmployee.ActivityLog.ScreenTitle = TabPgShopEmployees.Text;
					shopEmployee.ActivityLog.LogGroup = "Configuration";
					shopEmployee.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopEmployee = null;
				}
				else if (TabShop.SelectedTab == TabPgShopAccounts)
				{
					mobjShopAccountModel = new ShopAccounts();
					ShopAccounts shopAccounts = mobjShopAccountModel;
					mobjShopAccountModel.Shop = new Shop();
					mobjShopAccountModel.Shop.ShopID = mintPkShopId;
					GridEXRow[] rows = grdShopAccounts.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						if (Conversions.ToBoolean(gridEXRow.Cells[3].Value))
						{
							ShopAccounts shopAccounts2 = new ShopAccounts();
							shopAccounts2.ShopBABID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow.Cells[0].Value)));
							shopAccounts2.Shop = new Shop();
							shopAccounts2.Shop.ShopID = mintPkShopId;
							shopAccounts2.AccountHead = new AccountHead();
							shopAccounts2.AccountHead.AccountID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow.Cells[2].Value)));
							shopAccounts2.Comments = gridEXRow.Cells[5].Text.Trim();
							shopAccounts2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
							shopAccounts2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
							shopAccounts2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							shopAccounts2.EditedDate = CBOCollectionDAL.GetServerDateTime();
							shopAccounts2.InActive = Conversions.ToBoolean(gridEXRow.Cells[6].Value);
							shopAccounts.ShopAccountList.Add(shopAccounts2);
						}
					}
					shopAccounts.ActivityLog.ShopID = -1;
					shopAccounts.ActivityLog.ScreenTitle = TabPgShopAccounts.Text;
					shopAccounts.ActivityLog.LogGroup = "Configuration";
					shopAccounts.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopAccounts = null;
				}
				else if (TabShop.SelectedTab == TabPgShopCreditCard)
				{
					mobjShopCreditCardModel = new ShopCreditCards();
					ShopCreditCards shopCreditCards = mobjShopCreditCardModel;
					mobjShopCreditCardModel.Shop = new Shop();
					mobjShopCreditCardModel.Shop.ShopID = mintPkShopId;
					GridEXRow[] rows2 = grdShopCreditCards.GetRows();
					foreach (GridEXRow gridEXRow2 in rows2)
					{
						if (Conversions.ToBoolean(gridEXRow2.Cells[3].Value))
						{
							ShopCreditCards shopCreditCards2 = new ShopCreditCards();
							shopCreditCards2.ShopCreditCardID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow2.Cells[0].Value)));
							shopCreditCards2.Shop = new Shop();
							shopCreditCards2.Shop.ShopID = mintPkShopId;
							shopCreditCards2.CreditCard = new CreditCard();
							shopCreditCards2.CreditCard.CreditCardID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow2.Cells[2].Value)));
							shopCreditCards2.Comments = gridEXRow2.Cells[6].Text.Trim();
							shopCreditCards2.ShopCreditCardCommission = Conversion.Val("" + gridEXRow2.Cells[5].Text.Trim());
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
							{
								shopCreditCards2.GLID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow2.Cells[10].Value)));
							}
							shopCreditCards2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
							shopCreditCards2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
							shopCreditCards2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							shopCreditCards2.EditedDate = CBOCollectionDAL.GetServerDateTime();
							shopCreditCards2.DiscountPercentage = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow2.Cells[8].Value)));
							shopCreditCards2.DiscountMaxLimit = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow2.Cells[9].Value)));
							shopCreditCards.ShopCreditCardList.Add(shopCreditCards2);
						}
					}
					shopCreditCards.ActivityLog.ShopID = -1;
					shopCreditCards.ActivityLog.ScreenTitle = TabPgShopCreditCard.Text;
					shopCreditCards.ActivityLog.LogGroup = "Configuration";
					shopCreditCards.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopCreditCards = null;
				}
				else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
				{
					mobjShopDiscountSharingModel = new ShopDiscountSharing();
					ShopDiscountSharing shopDiscountSharing = mobjShopDiscountSharingModel;
					mobjShopDiscountSharingModel.Shop = new Shop();
					mobjShopDiscountSharingModel.Shop.ShopID = mintPkShopId;
					if (!btnNew.Enabled)
					{
						mobjShopDiscountSharingModel.IsNewEntry = true;
					}
					else
					{
						mobjShopDiscountSharingModel.IsNewEntry = false;
					}
					GridEXRow[] rows3 = grdFranchiseDiscounts.GetRows();
					foreach (GridEXRow gridEXRow3 in rows3)
					{
						ShopDiscountSharing shopDiscountSharing2 = new ShopDiscountSharing();
						shopDiscountSharing2.Shop = new Shop();
						shopDiscountSharing2.Shop.ShopID = mintPkShopId;
						shopDiscountSharing2.ShopDiscountSharingID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow3.Cells[0].Value)));
						shopDiscountSharing2.DiscountID = (int)Math.Round(Conversion.Val("" + gridEXRow3.Cells[1].Text.Trim()));
						shopDiscountSharing2.DiscountType = gridEXRow3.Cells[2].Text.Trim();
						shopDiscountSharing2.ShopShare = new decimal(Conversion.Val("" + gridEXRow3.Cells[3].Text.Trim()));
						shopDiscountSharing2.HOShare = new decimal(Conversion.Val("" + gridEXRow3.Cells[4].Text.Trim()));
						shopDiscountSharing2.Comments = gridEXRow3.Cells[5].Text.Trim();
						shopDiscountSharing2.StartDate = Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow3.Cells[6].Text.Trim(), "", TextCompare: false) == 0, DateTime.MinValue, gridEXRow3.Cells[6].Text.Trim()));
						shopDiscountSharing2.StartDateForUpdate = Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow3.Cells[8].Text.Trim(), "", TextCompare: false) == 0, DateTime.MinValue, gridEXRow3.Cells[8].Text.Trim()));
						shopDiscountSharing2.line_item_id = Conversions.ToInteger(lstLineItem.SelectedValue);
						shopDiscountSharing.ShopDiscountSharingLists.Add(shopDiscountSharing2);
						shopDiscountSharing2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
						shopDiscountSharing2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
						shopDiscountSharing2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
						shopDiscountSharing2.EditedDate = CBOCollectionDAL.GetServerDateTime();
					}
					shopDiscountSharing.ActivityLog.ShopID = -1;
					shopDiscountSharing.ActivityLog.ScreenTitle = TabPgFranchiseDiscount.Text;
					shopDiscountSharing.ActivityLog.LogGroup = "Configuration";
					shopDiscountSharing.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopDiscountSharing = null;
				}
				else if (TabShop.SelectedTab == TabPgAtrrDisc)
				{
					mobjShopDiscountSharingModelAttrDisc = new ShopDiscountSharingAttrDisc();
					ShopDiscountSharingAttrDisc shopDiscountSharingAttrDisc = mobjShopDiscountSharingModelAttrDisc;
					mobjShopDiscountSharingModelAttrDisc.Shop = new Shop();
					mobjShopDiscountSharingModelAttrDisc.Shop.ShopID = mintPkShopId;
					if (!btnNew.Enabled)
					{
						mobjShopDiscountSharingModelAttrDisc.IsNewEntry = true;
					}
					else
					{
						mobjShopDiscountSharingModelAttrDisc.IsNewEntry = false;
					}
					GridEXRow[] rows4 = grdAttrDisc.GetRows();
					foreach (GridEXRow gridEXRow4 in rows4)
					{
						ShopDiscountSharingAttrDisc shopDiscountSharingAttrDisc2 = new ShopDiscountSharingAttrDisc();
						shopDiscountSharingAttrDisc2.Shop = new Shop();
						shopDiscountSharingAttrDisc2.Shop.ShopID = mintPkShopId;
						shopDiscountSharingAttrDisc2.ShopDiscountSharingID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow4.Cells[0].Value)));
						shopDiscountSharingAttrDisc2.DiscountID = (int)Math.Round(Conversion.Val("" + gridEXRow4.Cells[1].Text.Trim()));
						shopDiscountSharingAttrDisc2.DiscountType = gridEXRow4.Cells[2].Text.Trim();
						shopDiscountSharingAttrDisc2.ShopShare = new decimal(Conversion.Val("" + gridEXRow4.Cells[3].Text.Trim()));
						shopDiscountSharingAttrDisc2.HOShare = new decimal(Conversion.Val("" + gridEXRow4.Cells[4].Text.Trim()));
						shopDiscountSharingAttrDisc2.Comments = gridEXRow4.Cells[5].Text.Trim();
						shopDiscountSharingAttrDisc2.StartDate = Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow4.Cells[6].Text.Trim(), "", TextCompare: false) == 0, DateTime.MinValue, gridEXRow4.Cells[6].Text.Trim()));
						shopDiscountSharingAttrDisc2.StartDateForUpdate = Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow4.Cells[8].Text.Trim(), "", TextCompare: false) == 0, DateTime.MinValue, gridEXRow4.Cells[8].Text.Trim()));
						shopDiscountSharingAttrDisc2.Attribute_id = Conversions.ToInteger(lstAttr.SelectedValue);
						if ((decimal.Compare(shopDiscountSharingAttrDisc2.HOShare, 0m) != 0) & (decimal.Compare(shopDiscountSharingAttrDisc2.ShopShare, 0m) != 0))
						{
							shopDiscountSharingAttrDisc.ShopDiscountSharingListsAttr.Add(shopDiscountSharingAttrDisc2);
						}
						shopDiscountSharingAttrDisc2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
						shopDiscountSharingAttrDisc2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
						shopDiscountSharingAttrDisc2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
						shopDiscountSharingAttrDisc2.EditedDate = CBOCollectionDAL.GetServerDateTime();
					}
					shopDiscountSharingAttrDisc.ActivityLog.ShopID = -1;
					shopDiscountSharingAttrDisc.ActivityLog.ScreenTitle = TabPgFranchiseDiscount.Text;
					shopDiscountSharingAttrDisc.ActivityLog.LogGroup = "Configuration";
					shopDiscountSharingAttrDisc.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopDiscountSharingAttrDisc = null;
				}
				else if (TabShop.SelectedTab == TabPgShopLineItems)
				{
					GridEXRow[] rows5 = grdShopLineItms.GetRows();
					foreach (GridEXRow gridEXRow5 in rows5)
					{
						if (Conversions.ToBoolean(gridEXRow5.Cells[2].Value))
						{
							mstrLineItemsList = mstrLineItemsList + "," + Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", gridEXRow5.Cells[0].Value)));
						}
					}
				}
				else
				{
					if (TabShop.SelectedTab != TabMisc)
					{
						return;
					}
					mobjShopMisc = new ShopMisc();
					ShopMisc shopMisc = mobjShopMisc;
					shopMisc.Shop = new Shop();
					shopMisc.Shop.ShopID = mintPkShopId;
					shopMisc.ShopIP = funFilterReserveText(txtshopIP.Text);
					shopMisc.ShopSqlinstancename = funFilterReserveText(txtSQLInstnc.Text);
					shopMisc.ShopWindowusername = funFilterReserveText(txtShopWindowuser.Text);
					shopMisc.ShopCAndelaPath = funFilterReserveText(txtShopCandelaPath.Text);
					shopMisc.ShopWindowPass = global::Utility.Utility.SymmetricEncryption.Encrypt(txtShopWindowPass.Text, "f");
					shopMisc.MailServer = funFilterReserveText(txtMailServer.Text);
					shopMisc.EmailAddress = funFilterReserveText(txtEmail.Text);
					shopMisc.UserName = funFilterReserveText(txtUserName.Text);
					shopMisc.Password = funFilterReserveText(txtPassword.Text);
					shopMisc.EnableSSL = chkSSL.CheckState != CheckState.Unchecked;
					shopMisc.Merchantshop = funFilterReserveText(txtMerchantStoreId.Text);
					shopMisc.OneLoadUserName = funFilterReserveText(TxtOneLoadUserName.Text);
					shopMisc.OneLoadPass = global::Utility.Utility.SymmetricEncryption.Encrypt(txtOneLoadPass.Text, "f");
					shopMisc.ActivityLog.ShopID = -1;
					shopMisc.ActivityLog.ScreenTitle = TabMisc.Text;
					shopMisc.ActivityLog.LogGroup = "Configuration";
					shopMisc.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "ShopBasedNegativeInventory";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlShopBasedNegativeInv.SelectedValue);
					shopMisc.Shop.ShopConfigurationItems = new List<ShopConfiguration>();
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "ShopBasedNegativeInventorySTR";
					int shopID = shopMisc.Shop.ShopID;
					bool flag = IsReplicatedShop(shopID);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STR_Auto_Process").ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STR_Auto_Dispatch").ToUpper(), "TRUE", TextCompare: false) == 0))
					{
						if (flag == Conversions.ToBoolean("False"))
						{
							shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(1);
						}
						else
						{
							shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlShopBasedNegativeInvSTR.SelectedIndex + 1);
						}
					}
					else
					{
						shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(ddlShopBasedNegativeInvSTR.SelectedIndex + 1);
					}
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "FBRPOSServiceFeeItem";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(FBRPOSServiceFeeItem.SelectedIndex);
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "AllowTab_AtShop";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = txtAllowedTab.Text;
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "AssemblyConsumptionLevel";
					if (cmbConsumptionLevel.SelectedIndex == 0)
					{
						shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = "1";
					}
					else
					{
						shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = "2";
					}
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					GridEXRow[] rows6 = grdCustomizeLineItems.GetRows();
					foreach (GridEXRow gridEXRow6 in rows6)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(gridEXRow6.Cells[3].Value, 1, TextCompare: false))
						{
							shopMisc.Shop.LineItemShopConfig = new LineItemShopBasedInventoryConfiguration();
							shopMisc.Shop.LineItemShopConfig.LineItemID = RuntimeHelpers.GetObjectValue(gridEXRow6.Cells[0].Value);
							shopMisc.Shop.LineItemShopConfig.Config_value = RuntimeHelpers.GetObjectValue(gridEXRow6.Cells[3].Value);
							shopMisc.Shop.LineItemShopConfig.Config_ID = RuntimeHelpers.GetObjectValue(gridEXRow6.Cells[4].Value);
							shopMisc.Shop.LineItemsShopConfiguration.Add(shopMisc.Shop.LineItemShopConfig);
						}
					}
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "ShopBasedInvoiceFooter";
					if ((chkbxShopInvoiceFooter.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopInvoiceFooter.Text.Trim(), "", TextCompare: false) != 0) ? true : false)
					{
						shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = txtShopInvoiceFooter.Text.Trim().Replace("'", "''");
					}
					else
					{
						shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = "";
					}
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "RetailTourism";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(chkRetailToursim.Checked);
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "IsMandatoryRetailTourRestriction";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Mandatory.Checked);
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "PrintCustomer''sInfoOnSalesReceipt";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(chkPrintCustomersInfoOnSale.Checked, "True", "False"));
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.Shop.ShopConfigItem = new ShopConfiguration();
					shopMisc.Shop.ShopConfigItem.ShopConfigurationName = "EnableFBRIntegration";
					shopMisc.Shop.ShopConfigItem.ShopConfigurationValue = Conversions.ToString(Interaction.IIf(EnableFBRIntegration.Checked, global::Utility.Utility.SymmetricEncryption.Encrypt("True-" + Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5), "f"), global::Utility.Utility.SymmetricEncryption.Encrypt("False-" + Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5), "f")));
					shopMisc.Shop.ShopConfigurationItems.Add(shopMisc.Shop.ShopConfigItem);
					shopMisc.PrescriptionPath = txtPrescriptionPath.Text.Trim().Replace("'", "''");
					shopMisc = null;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex, lErl);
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

	public static bool IsReplicatedShop(int ShopID)
	{
		try
		{
			string commandText = "Select isreplecatedShop from tbldefshops where shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToBoolean(sqlDataReader["isreplecatedShop"]);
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

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabShop.SelectedTab == TabPgShopArea)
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
								if (chkForCompleteShop.Checked)
								{
									mobjShopArea.LineItemID = -1;
									mobjShopArea.ForCompleteShop = true;
								}
								if (new ShopAreaDAL().Add(mobjShopArea))
								{
									GetAllRecords();
									short num = (short)(grdShopArea.RowCount - 1);
									short num2 = 0;
									while (true)
									{
										short num3 = num2;
										short num4 = num;
										if (num3 > num4)
										{
											break;
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdShopArea.GetRow(num2).Cells[2].Value, mobjShopArea.LineItemID, TextCompare: false))
										{
											grdShopArea.Row = num2;
											break;
										}
										num2 = (short)unchecked(num2 + 1);
									}
									grdShopArea_SelectionChanged(null, null);
									ReSetControls();
								}
							}
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						txtShopArea.Focus();
						throw ex2;
					}
				}
				else if (TabShop.SelectedTab == TabPgShop)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult2 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult2 == DialogResult.Yes && new ShopDAL().Add(mobjShopModel))
							{
								GetAllRecords();
								short num5 = (short)(GrdAllRecords.RowCount - 1);
								short num6 = 0;
								while (true)
								{
									short num7 = num6;
									short num4 = num5;
									if (num7 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow(num6).Cells[0].Value, mobjShopModel.ShopID, TextCompare: false))
									{
										GrdAllRecords.Row = num6;
										break;
									}
									num6 = (short)unchecked(num6 + 1);
								}
								grdAllRecords_SelectionChanged(null, null);
								ReSetControls();
							}
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
							txtShopName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex4;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
							txtShopCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.New))
						{
							DialogResult dialogResult3 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult3 == DialogResult.Yes && new ShopEmployeeDAL().Add(mobjShopEmployeeModel))
							{
								GetAllRecords();
								short num8 = (short)(grdShopEmployees.RowCount - 1);
								short num9 = 0;
								while (true)
								{
									short num10 = num9;
									short num4 = num8;
									if (num10 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdShopEmployees.GetRow(num9).Cells[0].Value, mobjShopEmployeeModel.ShopEmployeeID, TextCompare: false))
									{
										grdShopEmployees.Row = num9;
										break;
									}
									num9 = (short)unchecked(num9 + 1);
								}
								grdShopEmployees_SelectionChanged(null, null);
								ReSetControls();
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
							txtShopEmployeeName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex6;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
							txtShopEmployeeCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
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
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult == DialogResult.Yes && new ShopAreaDAL().Update(mobjShopArea))
							{
								GetAllRecords();
								short num = (short)(grdShopArea.RowCount - 1);
								short num2 = 0;
								while (true)
								{
									short num3 = num2;
									short num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdShopArea.GetRow(num2).Cells[2].Value, mobjShopArea.LineItemID, TextCompare: false))
									{
										grdShopArea.Row = num2;
										break;
									}
									num2 = (short)unchecked(num2 + 1);
								}
								grdShopArea_SelectionChanged(null, null);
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
						txtShopArea.Focus();
						throw ex2;
					}
				}
				else if (TabShop.SelectedTab == TabPgShop)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult2 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult2 == DialogResult.Yes && new ShopDAL().Update(mobjShopModel))
							{
								try
								{
									if (chkRFID.Visible && chkRFID.Checked && chkRFID.Checked != RFIDDBValue)
									{
										ModUtlGlobalFunctions.ShowProgressBar("Creating Datalog for RFIDs", this);
										if (!new ShopDAL().BuildDataLogForRFID(mobjShopModel.ShopID))
										{
										}
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									ProjectData.ClearProjectError();
								}
								finally
								{
									ModUtlGlobalFunctions.EndProgressBar(this);
								}
								GetAllRecords();
								short num5 = (short)(GrdAllRecords.RowCount - 1);
								short num6 = 0;
								while (true)
								{
									short num7 = num6;
									short num4 = num5;
									if (num7 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetRow(num6).Cells[0].Value, mobjShopModel.ShopID, TextCompare: false))
									{
										GrdAllRecords.Row = num6;
										break;
									}
									num6 = (short)unchecked(num6 + 1);
								}
								grdAllRecords_SelectionChanged(null, null);
								ReSetControls();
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
							txtShopName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex6;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
							txtShopCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult3 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult3 == DialogResult.Yes && new ShopEmployeeDAL().Update(mobjShopEmployeeModel))
							{
								GetAllRecords();
								short num8 = (short)(grdShopEmployees.RowCount - 1);
								short num9 = 0;
								while (true)
								{
									short num10 = num9;
									short num4 = num8;
									if (num10 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdShopEmployees.GetRow(num9).Cells[0].Value, mobjShopEmployeeModel.ShopEmployeeID, TextCompare: false))
									{
										grdShopEmployees.Row = num9;
										break;
									}
									num9 = (short)unchecked(num9 + 1);
								}
								grdShopEmployees_SelectionChanged(null, null);
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex8.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
							txtShopName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex8.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex8;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
							txtShopCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
				else if (TabShop.SelectedTab == TabPgShopAccounts)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult4 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult4 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult4 == DialogResult.Yes && new ShopAccountsDAL().Update(mobjShopAccountModel))
							{
								GetAllRecords();
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						throw ex10;
					}
				}
				else if (TabShop.SelectedTab == TabPgShopCreditCard)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult5 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult5 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult5 == DialogResult.Yes && new ShopCreditCardDAL().Update(mobjShopCreditCardModel))
							{
								GetAllRecords();
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						throw ex12;
					}
				}
				else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult6 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult6 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult6 == DialogResult.Yes)
							{
								if (new ShopDiscountSharingDAL().Update(mobjShopDiscountSharingModel, Conversions.ToInteger(lstLineItem.SelectedValue)))
								{
									GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
									if (ModUtlVariables.gblnShowAfterUpdateMessages)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									}
								}
								else
								{
									ModUtlGlobalFunctions.ShowErrorMessage("Start date of new discount must b greater than start date or previous discount");
								}
							}
						}
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						throw ex14;
					}
				}
				else if (TabShop.SelectedTab == TabPgAtrrDisc)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult7 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult7 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult7 == DialogResult.Yes)
							{
								if (new ShopDiscountSharingDAL().UpdateAttrDisc(mobjShopDiscountSharingModelAttrDisc, Conversions.ToInteger(lstAttr.SelectedValue)))
								{
									GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
									ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
									if (ModUtlVariables.gblnShowAfterUpdateMessages)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
									}
								}
								else
								{
									ModUtlGlobalFunctions.ShowErrorMessage("Start date of new discount must b greater than start date or previous discount");
								}
							}
						}
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						throw ex16;
					}
				}
				else if (TabShop.SelectedTab == TabPgShopLineItems)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult8 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult8 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult8 == DialogResult.Yes && new ShopLineItemsDAL().Update(mintPkShopId, mstrLineItemsList, ModUtlVariables.gObjUserInfo.UserID))
							{
								mstrLineItemsList = "0";
								GetAllRecords();
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						throw ex18;
					}
				}
				else if (TabShop.SelectedTab == TabMisc)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult9 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult9 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult9 == DialogResult.Yes && new ShopEmailDAL().UpdateMisc(mobjShopMisc, "frmDefShop", ModUtlVariables.gObjUserInfo.UserID))
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(8));
								FillGridCustomizeLineItems();
								FillMiscTabValues();
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						throw ex20;
					}
				}
			}
			catch (Exception ex21)
			{
				ProjectData.SetProjectError(ex21);
				Exception ex22 = ex21;
				throw ex22;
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
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
						{
							DialogResult dialogResult = DialogResult.Yes;
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							if (dialogResult == DialogResult.Yes && new ShopAreaDAL().Deleted(mobjShopArea))
							{
								int num = grdShopArea.Row;
								GetAllRecords();
								grdShopArea_SelectionChanged(null, null);
								if (num > grdShopArea.RowCount - 1)
								{
									num = grdShopArea.RowCount - 1;
								}
								if (num >= 0)
								{
									grdShopArea.Row = num;
								}
							}
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						txtShopArea.Focus();
						throw ex2;
					}
				}
				else if (TabShop.SelectedTab == TabPgShop)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
						{
							DialogResult dialogResult2 = DialogResult.Yes;
							dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							if (dialogResult2 == DialogResult.Yes && new ShopDAL().Deleted(mobjShopModel))
							{
								int num2 = GrdAllRecords.Row;
								GetAllRecords();
								grdAllRecords_SelectionChanged(null, null);
								if (num2 > GrdAllRecords.RowCount - 1)
								{
									num2 = GrdAllRecords.RowCount - 1;
								}
								if (num2 >= 0)
								{
									GrdAllRecords.Row = num2;
								}
							}
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
							txtShopName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex4;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
							txtShopCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
						{
							DialogResult dialogResult3 = DialogResult.Yes;
							dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							if (dialogResult3 == DialogResult.Yes && new ShopEmployeeDAL().Deleted(mobjShopEmployeeModel))
							{
								int num3 = GrdAllRecords.Row;
								GetAllRecords();
								grdShopEmployees_SelectionChanged(null, null);
								if (num3 > grdShopEmployees.RowCount - 1)
								{
									num3 = grdShopEmployees.RowCount - 1;
								}
								if (num3 >= 0)
								{
									grdShopEmployees.Row = num3;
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
							txtShopName.Focus();
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
							{
								txtShopEmployeeName.Focus();
								throw ex6;
							}
							ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
							txtShopCode.Focus();
						}
						ProjectData.ClearProjectError();
					}
				}
				else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult4 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult4 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							}
							if (dialogResult4 == DialogResult.Yes && new ShopDiscountSharingDAL().Delete(mobjShopDiscountSharingModel, Conversions.ToInteger(lstLineItem.SelectedValue)))
							{
								GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
								ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(3));
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						throw ex8;
					}
				}
				else if (TabShop.SelectedTab == TabPgAtrrDisc)
				{
					try
					{
						if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
						{
							DialogResult dialogResult5 = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult5 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
							}
							if (dialogResult5 == DialogResult.Yes && new ShopDiscountSharingDAL().DeleteAttrDisc(mobjShopDiscountSharingModelAttrDisc, Conversions.ToInteger(lstAttr.SelectedValue)))
							{
								GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
								ApplySecurity(global::Utility.Utility.EnumDataMode.New, Conversions.ToString(3));
								if (ModUtlVariables.gblnShowAfterUpdateMessages)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
								}
							}
						}
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						throw ex10;
					}
				}
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				throw ex12;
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

	private void ddlVATType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlVATType.Text, "Percentage", TextCompare: false) == 0)
		{
			txtVATPercentage.Enabled = true;
			txtVATPercentage.Focus();
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlVATType.Text, "SLABS", TextCompare: false) == 0)
		{
			txtVATPercentage.Enabled = false;
			txtVATPercentage.Text = Conversions.ToString(0);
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
				if (TabShop.SelectedTab == TabPgShopArea)
				{
					if (grdShopArea.RowCount != 0)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "tabpgShopArea");
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.New, "tabpgShopArea");
					}
				}
				else if (TabShop.SelectedIndex == 0)
				{
					grdAllRecords_SelectionChanged(null, null);
					FillMiscTabValues();
				}
				else if (TabShop.SelectedTab == TabPgShopEmployees)
				{
					grdShopEmployees_SelectionChanged(null, null);
				}
				else if (TabShop.SelectedTab == TabPgShopAccounts)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(2));
				}
				else if (TabShop.SelectedTab == TabPgShopCreditCard)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(4));
				}
				else if (TabShop.SelectedTab == TabPgFranchiseDiscount)
				{
					if (optCompanyOwned.Checked)
					{
						GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
						ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
						return;
					}
					GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
					if (chkShowHistory.Checked)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
					}
				}
				else if (TabShop.SelectedTab == TabPgAtrrDisc)
				{
					if (optCompanyOwned.Checked)
					{
						GetAllRecords(global::Utility.Utility.EnumDataMode.New.ToString());
						ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
						return;
					}
					GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
					if (chkshowHistoryAttrDisc.Checked)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(9));
					}
				}
				else if (TabShop.SelectedTab == TabPgShopLineItems)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(5));
				}
				else if (TabShop.SelectedTab == TabMisc)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(8));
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
			mobjShopModel = null;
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
					GrdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (GrdAllRecords.Row > 0)
					{
						GrdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (GrdAllRecords.Row >= 0)
					{
						GrdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					GrdAllRecords.Row = GrdAllRecords.RowCount - 1;
				}
				if (TabShop.SelectedIndex == 0)
				{
					FillMiscTabValues();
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

	private void chkSetAsSalesPerson_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSetAsSalesPerson.Checked)
		{
			cmbUser.Enabled = true;
		}
		else
		{
			cmbUser.Enabled = false;
		}
	}

	private void frmDefShop_Activated(object sender, EventArgs e)
	{
		GrdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmDefShop_Load(object sender, EventArgs e)
	{
		try
		{
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				TabShop.TabPages.Remove(TabPgFranchiseDiscount);
				TabShop.TabPages.Remove(TabPgAllShopList);
				grpOwnership.Visible = false;
				GroupBox20.Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "2", TextCompare: false) == 0)
			{
				TabShop.TabPages.Remove(TabPgFranchiseDiscount);
				grpOwnership.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "3", TextCompare: false) != 0)
			{
				TabShop.TabPages.Remove(TabPgShopLineItems);
			}
			cmbUser.Enabled = false;
			mdtUserList = new SecurityUserDAL().GetUserListWithShopID();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			TabShop.SelectTab(0);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0)
			{
				chkIntegratedWithGL.Visible = true;
			}
			else
			{
				chkIntegratedWithGL.Visible = false;
			}
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
			{
				TabShop.TabPages.Remove(TabPgFranchiseDiscount);
				TabShop.TabPages.Remove(TabPgShopAccounts);
				TabShop.TabPages.Remove(TabPgAllShopList);
				TabShop.TabPages.Remove(TabPgShopEmployees);
				TabShop.TabPages.Remove(TabPgAtrrDisc);
			}
			string left2 = global::Utility.Utility.GetSystemConfigurationValue("AttributeBasedFranchisediscount").ToString().ToUpper();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "TRUE", TextCompare: false) == 0)
			{
				int index = 3;
				TabShop.TabPages.Remove(TabPgFranchiseDiscount);
				TabShop.TabPages.Remove(TabPgAtrrDisc);
				TabShop.TabPages.Insert(index, TabPgAtrrDisc);
			}
			else
			{
				TabShop.TabPages.Remove(TabPgAtrrDisc);
			}
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString(), "", TextCompare: false) == 0, "FALSE", global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper()), "FALSE", TextCompare: false))
				{
					EnableFBRIntegration.Visible = false;
					FBRPOSServiceGroupBox.Visible = false;
					lblFBRStartDate.Visible = false;
					txtStartDate.Visible = false;
				}
				else
				{
					EnableFBRIntegration.Visible = true;
					FBRPOSServiceGroupBox.Visible = true;
					lblFBRStartDate.Visible = false;
					txtStartDate.Visible = false;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				EnableFBRIntegration.Visible = false;
				FBRPOSServiceGroupBox.Visible = false;
				lblFBRStartDate.Visible = false;
				txtStartDate.Visible = false;
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopifyIntegration").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkIsWebShop.Enabled = false;
			}
			else
			{
				chkIsWebShop.Enabled = true;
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

	private void frmDefShop_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Shop Definition");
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

	private void TabShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabShop.SelectedTab == TabPgShopArea)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedIndex == 0)
		{
			grdAllRecords_SelectionChanged(GrdAllRecords, null);
		}
		else if (TabShop.SelectedIndex == 1)
		{
			btnSave_Click(btnNew, e);
		}
		else if (TabShop.SelectedIndex == 2)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedIndex == 4)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedIndex == 3)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedTab == TabPgAtrrDisc)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedTab == TabPgAllShopList)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(6));
		}
		else if (TabShop.SelectedTab == TabPgShopLineItems)
		{
			btnSave_Click(btnCancel, e);
		}
		else if (TabShop.SelectedTab == TabMisc)
		{
			btnSave_Click(btnCancel, e);
		}
	}

	private void TabShop_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (((e.TabPageIndex == 1) | (e.TabPageIndex == 2) | (e.TabPageIndex == 3) | (e.TabPageIndex == 4) | (e.TabPageIndex == 6) | (e.TabPageIndex == 5) | (e.TabPageIndex == 7) | (e.TabPageIndex == 8) | (e.TabPageIndex == 9)) && !mblnIsAnyShopSelected)
		{
			e.Cancel = true;
		}
		else if ((TabShop.SelectedTab != TabPgAllShopList) & (TabShop.SelectedIndex != 0))
		{
			if (TabShop.SelectedIndex == 3)
			{
				GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
			}
			else if (TabShop.SelectedTab == TabPgAtrrDisc)
			{
				GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
			}
			else
			{
				GetAllRecords();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (((DataTable)GrdAllRecords.DataSource).Rows.Count == 0)
				{
					ReSetControls();
				}
				else
				{
					if (GrdAllRecords.GetRow() == null)
					{
						return;
					}
					if (GrdAllRecords.GetRow().RowType == RowType.TotalRow)
					{
						GrdAllRecords.Row -= 1;
					}
					else
					{
						if (GrdAllRecords.GetRow().RowType == RowType.FilterRow)
						{
							return;
						}
						mintPkShopId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(GrdAllRecords.GetValue(0).ToString())));
						txtShopName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(1).ToString()), "", GrdAllRecords.GetValue(1).ToString()));
						txtShopCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(2).ToString()), "", GrdAllRecords.GetValue(2).ToString()));
						txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(3).ToString()), "", GrdAllRecords.GetValue(3).ToString()));
						ddlShopCity.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(4).ToString()), ModUtlVariables.gstrComboZeroIndexString, GrdAllRecords.GetValue(4).ToString()));
						ddlEmpAttndnce.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(53).ToString()), "Manual", GrdAllRecords.GetValue(53).ToString()));
						txtIndustryCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(59).ToString()), "", GrdAllRecords.GetValue(59).ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(57).ToString(), string.Empty, TextCompare: false) != 0)
						{
							ddlHoldInvoiceRestriction.SelectedIndex = Conversions.ToInteger(GrdAllRecords.GetValue(57).ToString());
						}
						else
						{
							ddlHoldInvoiceRestriction.SelectedIndex = 0;
						}
						ddlAdditionalSaleTaxFormula.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(54).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(54).ToString(), "", TextCompare: false) == 0), ddlPriceIncludesVAT.SelectedIndex == 0, GrdAllRecords.GetValue(54).ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(55).ToString(), string.Empty, TextCompare: false) != 0)
						{
							ddlVATType.Text = GrdAllRecords.GetValue(55).ToString();
						}
						else
						{
							ddlVATType.SelectedIndex = 0;
						}
						ddlShopBasedNegativeInv.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(56).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(56).ToString(), "", TextCompare: false) == 0), ddlShopBasedNegativeInv.SelectedIndex == 0, GrdAllRecords.GetValue(56).ToString()));
						if (Information.IsDBNull(GrdAllRecords.GetValue(65).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(65).ToString(), "", TextCompare: false) == 0))
						{
							ddlShopBasedNegativeInvSTR.SelectedIndex = 0;
						}
						else
						{
							ddlShopBasedNegativeInvSTR.SelectedIndex = Convert.ToInt32(GrdAllRecords.GetValue(65).ToString()) - 1;
						}
						if (Information.IsDBNull(GrdAllRecords.GetValue(66).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(66).ToString(), "", TextCompare: false) == 0))
						{
							cmbSettingType.SelectedIndex = 0;
						}
						else
						{
							cmbSettingType.Text = GrdAllRecords.GetValue(66).ToString();
						}
						try
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(GrdAllRecords.GetValue(67))))
							{
								if (Conversions.ToBoolean(GrdAllRecords.GetValue(67)))
								{
									chkRFID.Checked = true;
								}
								else
								{
									chkRFID.Checked = false;
								}
							}
							else
							{
								chkRFID.Checked = false;
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							chkRFID.Checked = false;
							ProjectData.ClearProjectError();
						}
						RFIDDBValue = chkRFID.Checked;
						if (FillGridCustomizeLineItems())
						{
							grdCustomizeLineItems.Visible = true;
							grpNegativeInventory.Height = 250;
							grpNegativeInventory.Width = 510;
						}
						else
						{
							grdCustomizeLineItems.Visible = false;
							grpNegativeInventory.Height = 80;
							grpNegativeInventory.Width = 510;
						}
						ddlShopPriority.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(5).ToString()), 1, GrdAllRecords.GetValue(5).ToString()));
						ddlShopGroup.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(6).ToString()), ModUtlVariables.gstrComboZeroIndexString, GrdAllRecords.GetValue(6).ToString()));
						ddlShopType.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(7).ToString()), 0, GrdAllRecords.GetValue(7).ToString()));
						if (!Information.IsDate(GrdAllRecords.GetValue(8).ToString()))
						{
							dtpShopOpeningDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
							dtpEmployeeStartDate.Checked = false;
						}
						else
						{
							dtpShopOpeningDate.Text = Conversions.ToString(Conversions.ToDate(GrdAllRecords.GetValue(8).ToString()));
							dtpShopOpeningDate.Checked = true;
							dtpEmployeeStartDate.Checked = true;
						}
						if (!Information.IsDate(GrdAllRecords.GetValue(9).ToString()))
						{
							dtpShopClosingDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
							dtpEmployeeStartDate.Checked = false;
							dtpShopClosingDate.Checked = false;
							chkInActive.Checked = false;
							ShopInActiveStatus = 0;
						}
						else
						{
							dtpShopClosingDate.Text = Conversions.ToString(Conversions.ToDate(GrdAllRecords.GetValue(9).ToString()));
							dtpEmployeeStartDate.Checked = true;
							dtpShopClosingDate.Checked = true;
							chkInActive.Checked = true;
							ShopInActiveStatus = 1;
						}
						txtShopEmail.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(10).ToString()), "", GrdAllRecords.GetValue(10).ToString()));
						txtShopPhone1.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(11).ToString()), "", GrdAllRecords.GetValue(11).ToString()));
						txtShopPhone2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(12).ToString()), "", GrdAllRecords.GetValue(12).ToString()));
						txtShopSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(13).ToString()), "", GrdAllRecords.GetValue(13).ToString()));
						txtShopComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(14).ToString()), "", GrdAllRecords.GetValue(14).ToString()));
						mblnIsReplecatedShop = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(15).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtSTNNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(16).ToString()), "0", GrdAllRecords.GetValue(16).ToString()));
						chkPrintSTNNo.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(17).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtNTNNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(18).ToString()), "", GrdAllRecords.GetValue(18).ToString()));
						chkPrintNTNNo.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(19).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtSTPercentage.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(20).ToString()), "0", GrdAllRecords.GetValue(20).ToString()));
						chkSaleTaxApplicable.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(21).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtITPercentage.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(22).ToString()), "0", GrdAllRecords.GetValue(22).ToString()));
						chkDisableDataSync.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(58).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtShopMembershipCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(23).ToString()), 0, GrdAllRecords.GetValue(23).ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtShopMembershipCode.Text.Trim(), "", TextCompare: false) == 0)
						{
							txtShopMembershipCode.Enabled = true;
						}
						else
						{
							txtShopMembershipCode.Enabled = false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(24).ToString(), "2", TextCompare: false) == 0)
						{
							optCompanyOwned.Checked = true;
						}
						else
						{
							optFranchised.Checked = true;
						}
						chkPhyAuditImplementation.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(27).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkNewItemInSTR.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(26).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkAllowShopAutoClosing.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(30).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkIsWebShop.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(50).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txt_AdditionalSaleTax.Text = Conversions.ToString(Conversion.Val(GrdAllRecords.GetValue(51).ToString()));
						chkIntegratedWithGL.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(39).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtTaxInfo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(68).ToString()), "", GrdAllRecords.GetValue(68).ToString()));
						try
						{
							if (ModUtlGlobalFunctions.RestaurantModule())
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "Restaurant_Sales").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									chkRestaurant.Checked = true;
								}
								else
								{
									chkRestaurant.Checked = false;
								}
							}
							else
							{
								chkRestaurant.Checked = false;
								chkRestaurant.Enabled = false;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							chkRestaurant.Checked = false;
							chkRestaurant.Enabled = false;
							ProjectData.ClearProjectError();
						}
						uichkShopBasedVAT.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(40).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkSubtractCustomerDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(43).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkSubtractUnitDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(44).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkSubtractMarketingDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(45).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkSubtractAdjustmentDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(46).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkDiscountTAGPrice.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(47).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "chkSaleTaxOnCard").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							chkSaleTaxOnCard.Checked = true;
							txtSaleTaxPercentOnCard.Enabled = true;
						}
						else
						{
							chkSaleTaxOnCard.Checked = false;
							txtSaleTaxPercentOnCard.Enabled = false;
						}
						txtSaleTaxPercentOnCard.Text = ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "txtSaleTaxPercentOnCard");
						chkShowTagPrice.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(64).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						txtVATPercentage.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(41).ToString()), "", GrdAllRecords.GetValue(41).ToString()));
						ddlPriceIncludesVAT.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(42).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(42).ToString(), "", TextCompare: false) == 0), ddlPriceIncludesVAT.SelectedIndex == 0, GrdAllRecords.GetValue(42).ToString()));
						string text = GrdAllRecords.GetValue(48).ToString();
						string[] array = text.Split('~');
						if (array.Length > 1)
						{
							txt_Poldisplay1.Text = array[0].ToString();
							txt_Poldisplay2.Text = array[1].ToString();
						}
						else
						{
							txt_Poldisplay1.Text = array[0].ToString();
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(GrdAllRecords.GetValue(38), "", TextCompare: false))
						{
							txtMins.Value = 0m;
						}
						else
						{
							txtMins.Value = Conversions.ToDecimal(GrdAllRecords.GetValue(38));
						}
						chkAllowWholeSales.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(29).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						chkEnableMemberCardSecurity.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(28).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "EnableSalespersonCommissiononNetSale").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							ChkSalespersonCommission.Checked = true;
						}
						else
						{
							ChkSalespersonCommission.Checked = false;
						}
						txtGLSale.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(31).ToString()), "", GrdAllRecords.GetValue(31).ToString()));
						txtGLSale.txtACName_Validating(null, null);
						txtGLExpense.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(32).ToString()), "", GrdAllRecords.GetValue(32).ToString()));
						txtGLExpense.txtACName_Validating(null, null);
						txtGLPhyAuditExpense.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(33).ToString()), "", GrdAllRecords.GetValue(33).ToString()));
						txtGLPhyAuditExpense.txtACName_Validating(null, null);
						txtGLCashInHand.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(34).ToString()), "", GrdAllRecords.GetValue(34).ToString()));
						txtGLCashInHand.txtACName_Validating(null, null);
						txtGLCOGS.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(35).ToString()), "", GrdAllRecords.GetValue(35).ToString()));
						txtGLCOGS.txtACName_Validating(null, null);
						lblGLCOGSAccText.Text = txtGLCOGS.AccountNameLabel.Text;
						txtGLCrCardReceived.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(36).ToString()), "", GrdAllRecords.GetValue(36).ToString()));
						txtGLCrCardReceived.txtACName_Validating(null, null);
						lblGLCCardRecAccText.Text = txtGLCrCardReceived.AccountNameLabel.Text;
						mfrmSupplierAccountMapping.txtSupplierBankAccount.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(69).ToString()), "", GrdAllRecords.GetValue(69).ToString()));
						mfrmSupplierAccountMapping.txtSupplierBankAccount.txtACName_Validating(null, null);
						mfrmSupplierAccountMapping.lblSupplierBank.Text = mfrmSupplierAccountMapping.txtSupplierBankAccount.AccountNameLabel.Text;
						txtGLShop.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(37).ToString()), "", GrdAllRecords.GetValue(37).ToString()));
						ddlGLCompany.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(49).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(49).ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(49).ToString(), "None", TextCompare: false) == 0), "---Select---", GrdAllRecords.GetValue(49).ToString()));
						ddlShopCurrency.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(GrdAllRecords.GetValue(52).ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GrdAllRecords.GetValue(52).ToString(), "", TextCompare: false) == 0), 0, GrdAllRecords.GetValue(52).ToString()));
						string text2 = "";
						text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(txtShopName.Text + "  (", txtShopCode.Text), ")      ("), Interaction.IIf(optCompanyOwned.Checked, optCompanyOwned.Text, optFranchised.Text)), ")"));
						lblShopInfo1.Font = new Font(lblShopInfo1.Font.FontFamily, 18f, lblShopInfo1.Font.Style, lblShopInfo1.Font.Unit);
						lblShopInfo2.Font = new Font(lblShopInfo2.Font.FontFamily, 18f, lblShopInfo2.Font.Style, lblShopInfo2.Font.Unit);
						lblShopInfo3.Font = new Font(lblShopInfo3.Font.FontFamily, 18f, lblShopInfo3.Font.Style, lblShopInfo3.Font.Unit);
						lblShopInfo4.Font = new Font(lblShopInfo4.Font.FontFamily, 18f, lblShopInfo4.Font.Style, lblShopInfo4.Font.Unit);
						lblShopInfo5.Font = new Font(lblShopInfo5.Font.FontFamily, 18f, lblShopInfo5.Font.Style, lblShopInfo5.Font.Unit);
						lblShopInfo6.Font = new Font(lblShopInfo1.Font.FontFamily, 18f, lblShopInfo1.Font.Style, lblShopInfo1.Font.Unit);
						lblShopInfo7.Font = new Font(lblShopInfo7.Font.FontFamily, 18f, lblShopInfo7.Font.Style, lblShopInfo7.Font.Unit);
						lblShopInfo8.Font = new Font(lblShopInfo8.Font.FontFamily, 18f, lblShopInfo8.Font.Style, lblShopInfo8.Font.Unit);
						lblShopInfoAtrrDisc.Font = new Font(lblShopInfoAtrrDisc.Font.FontFamily, 18f, lblShopInfoAtrrDisc.Font.Style, lblShopInfoAtrrDisc.Font.Unit);
						lblShopInfo1.Text = text2;
						lblShopInfo2.Text = text2;
						lblShopInfo3.Text = text2;
						lblShopInfo4.Text = text2;
						lblShopInfo5.Text = text2;
						lblShopInfo6.Text = text2;
						lblShopInfo7.Text = text2;
						lblShopInfo8.Text = text2;
						lblShopInfoAtrrDisc.Text = text2;
						mblnIsAnyShopSelected = true;
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
						if (!((TabShop.SelectedTab != TabPgAllShopList) & (TabShop.SelectedIndex != 0)))
						{
							return;
						}
						grdShopEmployees.SelectionChanged -= grdShopEmployees_SelectionChanged;
						if (TabShop.SelectedTab == TabPgShopArea)
						{
							GetAllRecords();
							if (grdShopArea.RowCount != 0)
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, "tabpgShopArea");
							}
							else
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.New, "tabpgShopArea");
							}
						}
						else if (TabShop.SelectedIndex == 3)
						{
							GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
							if (optFranchised.Checked)
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
							}
							else
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
							}
						}
						else if (TabShop.SelectedIndex == 9)
						{
							GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
							if (optFranchised.Checked)
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(9));
							}
							else
							{
								ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
							}
						}
						else
						{
							GetAllRecords();
						}
						if (TabShop.SelectedIndex == 1)
						{
							btnSave_Click(btnCancel, e);
						}
						grdShopEmployees.SelectionChanged += grdShopEmployees_SelectionChanged;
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
		}
	}

	private void grdShopEmployees_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdShopEmployees.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdShopEmployees.GetRow() == null)
				{
					return;
				}
				if (grdShopEmployees.GetRow().RowType == RowType.TotalRow)
				{
					grdShopEmployees.Row = checked(grdShopEmployees.Row - 1);
				}
				else
				{
					if (grdShopEmployees.GetRow().RowType == RowType.FilterRow)
					{
						return;
					}
					mintPkShopEmployeeID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(0).ToString()), 0, Convert.ToInt32(grdShopEmployees.GetValue(0).ToString())));
					txtShopEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(2).ToString()), "", grdShopEmployees.GetValue(2).ToString()));
					txtShopEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(3).ToString()), "", grdShopEmployees.GetValue(3).ToString()));
					txtEmployeeSalary.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(5).ToString()), 0, grdShopEmployees.GetValue(5).ToString()));
					txtShopEmployeeEmail.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(7).ToString()), "", grdShopEmployees.GetValue(7).ToString()));
					txtShopEmployeePhone.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(6).ToString()), "", grdShopEmployees.GetValue(6).ToString()));
					txtShopEmployeeRegNumber.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(8).ToString()), 0, grdShopEmployees.GetValue(8).ToString()));
					ddlEmployeeType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(4).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdShopEmployees.GetValue(4).ToString()));
					txtSPCommission.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopEmployees.GetValue(8).ToString()), 0, grdShopEmployees.GetValue(18).ToString()));
					if (!Information.IsDate(grdShopEmployees.GetValue(9).ToString()))
					{
						dtpEmployeeStartDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
						dtpEmployeeStartDate.Checked = false;
					}
					else
					{
						dtpEmployeeStartDate.Text = Conversions.ToString(Conversions.ToDate(grdShopEmployees.GetValue(9).ToString()));
						dtpEmployeeStartDate.Checked = true;
					}
					if (!Information.IsDate(grdShopEmployees.GetValue(10).ToString()))
					{
						dtpEmployeeEndDate.Text = Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date);
						dtpEmployeeEndDate.Checked = false;
					}
					else
					{
						dtpEmployeeEndDate.Text = Conversions.ToString(Conversions.ToDate(grdShopEmployees.GetValue(10).ToString()));
						dtpEmployeeEndDate.Checked = true;
					}
					chkSetAsSalesPerson.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdShopEmployees.GetValue(11).ToString().ToUpper(), "1", TextCompare: false) == 0, true, false));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdShopEmployees.GetValue(13).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly, Conversions.ToString(1));
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(1));
					}
					try
					{
						cmbUser.SelectedValue = Conversion.Val(grdShopEmployees.GetRow().Cells[13].Value.ToString());
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						cmbUser.SelectedIndex = 0;
						ProjectData.ClearProjectError();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlEmployeeType.Text.ToUpper(), "PHARMACIST", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(EmployeeTabMode, "EDIT", TextCompare: false) == 0)
						{
							lnkANum.Visible = true;
						}
					}
					else
					{
						lnkANum.Visible = false;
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

	private void grdShopAccounts_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index == 3 && (Conversions.ToBoolean(e.InitialValue) & Conversions.ToBoolean(grdShopAccounts.GetRow().Cells[7].Value)))
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
		}
		if (e.Column.Index == 6 && Conversions.ToBoolean(grdShopAccounts.GetRow().Cells[7].Value))
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
		}
	}

	private void grdShopCreditCards_KeyUp(object sender, KeyEventArgs e)
	{
		if ((e.KeyData != Keys.F1 || grdShopCreditCards.Col == 11) && e.KeyData == Keys.F1)
		{
			uiCtrlGLAccount uiCtrlGLAccount2 = new uiCtrlGLAccount();
			frmAccountHelp frmAccountHelp2 = new frmAccountHelp();
			frmAccountHelp2.ShowDialog();
			if (frmAccountHelp2.Tag != null)
			{
				grdShopCreditCards.SetValue(10, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[0].Value));
				grdShopCreditCards.SetValue(12, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[3].Value));
				grdShopCreditCards.SetValue(11, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[2].Value));
			}
			frmAccountHelp2 = null;
		}
	}

	private void grdShopCreditCards_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		int result2;
		if (e.Column.Index == 3)
		{
			if (!(Conversions.ToBoolean(e.InitialValue) & Conversions.ToBoolean(grdShopCreditCards.GetRow().Cells[7].Value)))
			{
			}
		}
		else if (e.Column.Index == 5)
		{
			if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) > 100.0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				grdShopCreditCards.GetRow().Cells[3].Value = 0;
			}
			else if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) == 0.0)
			{
				e.Value = DBNull.Value;
				grdShopCreditCards.GetRow().Cells[3].Value = 0;
			}
			else
			{
				grdShopCreditCards.GetRow().Cells[3].Value = 1;
			}
		}
		else if (e.Column.Index == 8)
		{
			if ((!int.TryParse(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)), out var result) || result <= 0 || result > 100) ? true : false)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
		}
		else if (e.Column.Index == 9 && (!int.TryParse(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)), out result2) || result2 <= 0))
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
		}
	}

	private void grdFranchiseDiscounts_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index != 3)
		{
			return;
		}
		if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) > 100.0)
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			return;
		}
		if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) == 0.0)
		{
			grdFranchiseDiscounts.GetRow().Cells[4].Value = DBNull.Value;
			e.Value = DBNull.Value;
			return;
		}
		grdFranchiseDiscounts.GetRow().Cells[4].Value = 100.0 - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value));
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdFranchiseDiscounts.GetRow().Cells[6].Value)))
		{
			grdFranchiseDiscounts.GetRow().Cells[6].Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
	}

	private void chkShowHistory_CheckedChanged(object sender, EventArgs e)
	{
		if (chkShowHistory.Checked)
		{
			GetAllRecords("Show History");
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
			return;
		}
		GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
		if (optCompanyOwned.Checked)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
		}
		else
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
		}
	}

	private void txtSTPercentage_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtSTPercentage.Text))
			{
				txtSTPercentage.Text = "0.00";
			}
			if ((Conversion.Val(txtSTPercentage.Text) < 0.0) | (Conversion.Val(txtSTPercentage.Text) > 100.0))
			{
				txtSTPercentage.Text = "0.00";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtITPercentage_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtITPercentage.Text))
			{
				txtITPercentage.Text = "0.00";
			}
			if ((Conversion.Val(txtITPercentage.Text) < 0.0) | (Conversion.Val(txtITPercentage.Text) > 100.0))
			{
				txtITPercentage.Text = "0.00";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtShopMembershipCode_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!(((Strings.Asc(e.KeyChar) >= 97) & (Strings.Asc(e.KeyChar) <= 122)) | ((Strings.Asc(e.KeyChar) >= 64) & (Strings.Asc(e.KeyChar) <= 90))) && !(((Strings.Asc(e.KeyChar) >= 47) & (Strings.Asc(e.KeyChar) <= 58)) | (Strings.Asc(e.KeyChar) <= 8)))
			{
				e.KeyChar = '\0';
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

	private void chkIntegratedWithGL_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if ((chkIntegratedWithGL.Checked && grdShopCreditCards.RootTable != null) ? true : false)
			{
				grpGLAccounts.Visible = true;
				grdShopCreditCards.RootTable.Columns[11].Visible = true;
				grdShopCreditCards.RootTable.Columns[12].Visible = true;
			}
			else if ((!chkIntegratedWithGL.Checked && grdShopCreditCards.RootTable != null) ? true : false)
			{
				grpGLAccounts.Visible = false;
				grdShopCreditCards.RootTable.Columns[11].Visible = false;
				grdShopCreditCards.RootTable.Columns[12].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtVATPercentage_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!Versioned.IsNumeric(e.KeyChar))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\b')
		{
			e.Handled = false;
		}
		if (e.KeyChar == '.' && !txtVATPercentage.Text.Contains("."))
		{
			e.Handled = false;
		}
	}

	private void txt_additionaltax_KeyPress(object sender, KeyPressEventArgs e)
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
			if (e.KeyChar == '.')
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

	public void FillCombosLineitem(DataTable dt)
	{
		try
		{
			lstLineItem.DisplayMember = "Line Item Name";
			lstLineItem.ValueMember = "Line Item ID";
			lstLineItem.DataSource = dt;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillListAttribute(DataTable dt)
	{
		try
		{
			lstAttr.DisplayMember = "Manufacturer Name";
			lstAttr.ValueMember = "Code";
			dt.Rows.RemoveAt(0);
			lstAttr.DataSource = dt;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillCombosLineitemArea(DataTable dt)
	{
		try
		{
			lstLineItemArea.DisplayMember = "Line Item Name";
			lstLineItemArea.ValueMember = "Line Item ID";
			lstLineItemArea.DataSource = dt;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (optCompanyOwned.Checked)
			{
				if (chkShowHistory.Checked)
				{
					GetAllRecords("Show History");
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
				}
				else
				{
					GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(3));
				}
			}
			else if (chkShowHistory.Checked)
			{
				GetAllRecords("Show History");
			}
			else
			{
				GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(3));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lstAttr_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (optCompanyOwned.Checked)
			{
				if (chkshowHistoryAttrDisc.Checked)
				{
					GetAllRecords("Show History");
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
				}
				else
				{
					GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
				}
			}
			else if (chkshowHistoryAttrDisc.Checked)
			{
				GetAllRecords("Show History");
			}
			else
			{
				GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(9));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdShopArea_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdShopArea.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdShopArea.GetRow() != null)
			{
				if (grdShopArea.GetRow().RowType == RowType.TotalRow)
				{
					grdShopArea.Row = checked(grdShopArea.Row - 1);
				}
				else if (grdShopArea.GetRow().RowType != RowType.FilterRow)
				{
					txtShopArea.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopArea.GetValue(4).ToString()), "", grdShopArea.GetValue(4).ToString()));
					txtShopMaxQuantity.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopArea.GetValue(5).ToString()), "", grdShopArea.GetValue(5).ToString()));
					txtShopMaxValue.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdShopArea.GetValue(6).ToString()), "", grdShopArea.GetValue(6).ToString()));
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

	private void lstLineItemArea_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txtShopArea.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkForCompleteShop_CheckedChanged(object sender, EventArgs e)
	{
		if (chkForCompleteShop.Checked)
		{
			lstLineItemArea.Enabled = false;
		}
		else
		{
			lstLineItemArea.Enabled = true;
		}
		txtShopArea.Focus();
	}

	private void btnMakeShopNRepl_Click(object sender, EventArgs e)
	{
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	private void txtGLCOGS_GetGLAccount(uiCtrlGLAccount sender)
	{
		try
		{
			lblGLCOGSAccText.Text = txtGLCOGS.AccountNameLabel.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtGLCrCardReceived_GetGLAccount(uiCtrlGLAccount sender)
	{
		try
		{
			lblGLCCardRecAccText.Text = txtGLCrCardReceived.AccountNameLabel.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillMiscTabValues()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailTourismModule").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkRetailToursim.Visible = true;
			}
			else
			{
				chkRetailToursim.Visible = false;
			}
			txtPrescriptionPath.Text = ShopDAL.GetShopConfigurationValue(mintPkShopId, "InvoicePrescriptionPath");
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(mintPkShopId, "ShopBasedInvoiceFooter");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(shopConfigurationValue, "", TextCompare: false) != 0)
			{
				chkbxShopInvoiceFooter.Checked = true;
				txtShopInvoiceFooter.Text = shopConfigurationValue;
			}
			else
			{
				chkbxShopInvoiceFooter.Checked = false;
				txtShopInvoiceFooter.Text = "";
			}
			txtAllowedTab.Text = string.Empty;
			DataTable allShopMisc = new ShopEmailDAL().GetAllShopMisc(mintPkShopId);
			if (allShopMisc.Rows.Count > 0)
			{
				try
				{
					foreach (DataRow row in allShopMisc.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Pop3Server", TextCompare: false))
						{
							txtMailServer.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "EMailFromAddress", TextCompare: false))
						{
							txtEmail.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "MailServerUser", TextCompare: false))
						{
							txtUserName.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "MailServerPassword", TextCompare: false))
						{
							txtPassword.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "MailServerSSL", TextCompare: false))
						{
							string value = row["config_value"].ToString();
							CheckBox checkBox = chkSSL;
							bool result = checkBox.Checked;
							bool.TryParse(value, out result);
							checkBox.Checked = result;
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Shop_IP_Address", TextCompare: false))
						{
							txtshopIP.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Merchant_Store_Id", TextCompare: false))
						{
							txtMerchantStoreId.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Shop_Window_UserName", TextCompare: false))
						{
							txtShopWindowuser.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Shop_SQLInst_Name", TextCompare: false))
						{
							txtSQLInstnc.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Shop_Candela_Path", TextCompare: false))
						{
							txtShopCandelaPath.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Shop_Windows_Password", TextCompare: false))
						{
							txtShopWindowPass.Text = global::Utility.Utility.SymmetricEncryption.Decrypt(row["config_value"].ToString(), "f");
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "OneLoadUserName", TextCompare: false))
						{
							TxtOneLoadUserName.Text = row["config_value"].ToString();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "OneLoadPassword", TextCompare: false))
						{
							txtOneLoadPass.Text = global::Utility.Utility.SymmetricEncryption.Decrypt(row["config_value"].ToString(), "f");
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "AssemblyConsumptionLevel", TextCompare: false))
						{
							int num = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "", TextCompare: false) != 0) ? Convert.ToInt32(row["config_value"].ToString()) : 2);
							if (num == 1)
							{
								cmbConsumptionLevel.SelectedIndex = 0;
							}
							else
							{
								cmbConsumptionLevel.SelectedIndex = 1;
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "RetailTourism", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								chkRetailToursim.Checked = true;
								Mandatory.Enabled = true;
								rdoptional.Enabled = true;
							}
							else
							{
								chkRetailToursim.Checked = false;
								Mandatory.Enabled = false;
								rdoptional.Enabled = false;
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "IsMandatoryRetailTourRestriction", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								Mandatory.Checked = true;
								rdoptional.Checked = false;
							}
							else
							{
								Mandatory.Checked = false;
								rdoptional.Checked = true;
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "ShopBasedNegativeInventory", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "", TextCompare: false) == 0)
							{
								ddlShopBasedNegativeInv.SelectedValue = 0;
							}
							else
							{
								ddlShopBasedNegativeInv.SelectedValue = Convert.ToInt32(row["config_value"].ToString());
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "Merchant_Store_Id", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "", TextCompare: false) == 0)
							{
								txtMerchantStoreId.SelectedText = "";
							}
							else
							{
								txtMerchantStoreId.SelectedText = Conversions.ToString(Convert.ToInt32(row["config_value"].ToString()));
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "ShopBasedNegativeInventorySTR", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "", TextCompare: false) == 0)
							{
								ddlShopBasedNegativeInvSTR.SelectedIndex = 0;
							}
							else
							{
								ddlShopBasedNegativeInvSTR.SelectedIndex = Convert.ToInt32(Conversions.ToDouble(row["config_value"].ToString()) - 1.0);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "FBRPOSServiceFeeItem", TextCompare: false))
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["config_value"].ToString(), "", TextCompare: false) == 0))
							{
								FBRPOSServiceFeeItem.SelectedIndex = 0;
							}
							else
							{
								FBRPOSServiceFeeItem.SelectedIndex = Convert.ToInt32(row["config_value"].ToString());
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["config_name"], "AllowTab_AtShop", TextCompare: false))
						{
							txtAllowedTab.Text = row["config_value"].ToString();
						}
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("OneLoadPassword"), "f"), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("OneLoadUserName"), "", TextCompare: false) == 0))
					{
						grpOneLoadConfig.Enabled = false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				txtshopIP.Text = string.Empty;
				txtShopWindowuser.Text = string.Empty;
				txtSQLInstnc.Text = string.Empty;
				txtShopCandelaPath.Text = string.Empty;
				txtShopWindowPass.Text = string.Empty;
				txtMailServer.Text = string.Empty;
				txtEmail.Text = string.Empty;
				txtMerchantStoreId.Text = string.Empty;
				txtUserName.Text = string.Empty;
				txtPassword.Text = string.Empty;
				chkSSL.Checked = false;
				txtOneLoadPass.Text = string.Empty;
				TxtOneLoadUserName.Text = string.Empty;
				txtAllowedTab.Text = string.Empty;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailTourismModule").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				GrpRetail.Visible = true;
			}
			else
			{
				GrpRetail.Visible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "PrintCustomer''sInfoOnSalesReceipt").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkPrintCustomersInfoOnSale.Checked = true;
			}
			else
			{
				chkPrintCustomersInfoOnSale.Checked = false;
			}
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(ShopDAL.GetShopConfigurationValue(Conversions.ToLong(GrdAllRecords.GetValue(0)), "EnableFBRIntegration"), "f").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					EnableFBRIntegration.Checked = true;
					FBRPOSServiceFeeItem.Enabled = true;
					txtStartDate.Text = string.Empty;
				}
				else
				{
					EnableFBRIntegration.Checked = false;
					EnableFBRIntegration.Enabled = true;
					FBRPOSServiceFeeItem.Enabled = false;
					txtStartDate.Text = string.Empty;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage("Error while setting FBR Configuration");
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	private void btnOLUserValidity_Click(object sender, EventArgs e)
	{
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OneLoadUserName");
			string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("OneLoadPassword"), "f");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Oneload user name/password is required at System Configuration screen.");
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			if (MyProject.Forms.frmSaleAndReturn.CheckInternetConnectivity())
			{
				Application.DoEvents();
				Application.DoEvents();
				oneloadpartnterServiceWse oneloadpartnterServiceWse2 = new oneloadpartnterServiceWse();
				MESSAGE_REQUEST3 mESSAGE_REQUEST = new MESSAGE_REQUEST3();
				MESSAGE_RESPONSE5 mESSAGE_RESPONSE = new MESSAGE_RESPONSE5();
				UsernameToken token = new UsernameToken(systemConfigurationValue, text, PasswordOption.SendPlainText);
				oneloadpartnterServiceWse2.RequestSoapContext.Security.Tokens.Add(token);
				mESSAGE_REQUEST.USER_NAME = TxtOneLoadUserName.Text;
				mESSAGE_REQUEST.PASSWORD = txtOneLoadPass.Text;
				mESSAGE_REQUEST.SOURCE_ID = Conversions.ToString(1);
				Application.DoEvents();
				Application.DoEvents();
				mESSAGE_RESPONSE = oneloadpartnterServiceWse2.authenticate(mESSAGE_REQUEST);
				Application.DoEvents();
				Application.DoEvents();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mESSAGE_RESPONSE.RESPONSE_CODE, "000", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidUserPassword"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidUserPassword"));
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgConnError"));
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void lnklblCustomizeLineItems_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			grdCustomizeLineItems.Visible = true;
			grpNegativeInventory.Height = 276;
			grpNegativeInventory.Width = 510;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool FillGridCustomizeLineItems()
	{
		bool result;
		try
		{
			DataTable lineItemBasedInventory = new CBOCollectionDAL().GetLineItemBasedInventory();
			DataView list = new DataView(lineItemBasedInventory);
			grdCustomizeLineItems.RootTable.Columns[3].HasValueList = true;
			grdCustomizeLineItems.RootTable.Columns[3].ValueList.PopulateValueList(list, "Negative Inventory ID", "Negative Inventory Title");
			DataTable lineItemsWithNegativeInventoryStatus = new ShopDAL().GetLineItemsWithNegativeInventoryStatus("frmDefShop", mintPkShopId);
			grdCustomizeLineItems.DataSource = lineItemsWithNegativeInventoryStatus;
			grdCustomizeLineItems.ColumnAutoSizeMode = ColumnAutoSizeMode.DiaplayedCells;
			grdCustomizeLineItems.FilterMode = FilterMode.None;
			result = global::Utility.Utility.GetFilterDataFromDataTable(lineItemsWithNegativeInventoryStatus, "[NegativeInventoryStatus] > 1").Count > 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void chkbxShopInvoiceFooter_CheckedChanged(object sender, EventArgs e)
	{
		if (chkbxShopInvoiceFooter.Checked)
		{
			txtShopInvoiceFooter.Enabled = true;
		}
		else
		{
			txtShopInvoiceFooter.Enabled = false;
		}
	}

	private void grdAttrDisc_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index != 3)
		{
			return;
		}
		if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) > 100.0)
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			return;
		}
		if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value)) == 0.0)
		{
			grdAttrDisc.GetRow().Cells[4].Value = DBNull.Value;
			e.Value = DBNull.Value;
			return;
		}
		grdAttrDisc.GetRow().Cells[4].Value = 100.0 - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", e.Value));
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAttrDisc.GetRow().Cells[6].Value)))
		{
			grdAttrDisc.GetRow().Cells[6].Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
	}

	private void chkshowHistoryAttrDisc_CheckedChanged(object sender, EventArgs e)
	{
		if (chkshowHistoryAttrDisc.Checked)
		{
			GetAllRecords("Show History");
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
			return;
		}
		GetAllRecords(global::Utility.Utility.EnumDataMode.Edit.ToString());
		if (optCompanyOwned.Checked)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled, Conversions.ToString(9));
		}
		else
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(9));
		}
	}

	private void frmDefShop_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void btnBrowsePrescriptionPath_Click(object sender, EventArgs e)
	{
		try
		{
			if (FolderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string text = FolderBrowserDialog.SelectedPath;
				if (!text.EndsWith("\\"))
				{
					text += "\\";
				}
				txtPrescriptionPath.Text = text;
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

	private void ddlEmployeeType_SelectedValueChanged(object sender, EventArgs e)
	{
	}

	private void lnkANum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			frmAddLicenseInfo frmAddLicenseInfo2 = new frmAddLicenseInfo();
			frmAddLicenseInfo2.ShopID = mintPkShopId;
			frmAddLicenseInfo2.EmployeeID = mintPkShopEmployeeID;
			frmAddLicenseInfo2.EmployeeName = txtShopEmployeeName.Text;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAddLicenseInfo2, frmAddLicenseInfo2.Name);
			frmAddLicenseInfo2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkRetailToursim_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkRetailToursim.Checked)
			{
				Mandatory.Enabled = true;
				rdoptional.Enabled = true;
			}
			else
			{
				Mandatory.Enabled = false;
				rdoptional.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtSPCommission_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtSPCommission.Text.Trim()))
		{
			txtSPCommission.Text = "";
		}
	}

	private void btnCreditCard_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefCreditCard);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnSysConfig_Click(object sender, EventArgs e)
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

	private void btnCity_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefCity);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnAccountHead_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefAccountHeads);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnEmpType_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDefEmployeeType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void chkSaleTaxOnCard_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSaleTaxOnCard.Checked)
		{
			txtSaleTaxPercentOnCard.Enabled = true;
		}
		else
		{
			txtSaleTaxPercentOnCard.Enabled = false;
		}
	}

	private void FBRPOSServiceFeeItem_SelectedValueChanged(object sender, EventArgs e)
	{
		if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FBRPOSServiceFeeItem"), "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FBRPOSServiceFeeItem"), "", TextCompare: false) == 0) | Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("FBRPOSServiceFeeItem"))) && FBRPOSServiceFeeItem.SelectedIndex != 0)
		{
			FBRPOSServiceFeeItem.SelectedIndex = 0;
			ModUtlGlobalFunctions.ShowInformationMessage("To enable this setting, you need to first map FBR POS Service Fee Item at system configuration");
		}
	}

	private void MapSupplierGLAccount_Click(object sender, EventArgs e)
	{
		mfrmSupplierAccountMapping.StartPosition = FormStartPosition.CenterParent;
		mfrmSupplierAccountMapping.WindowState = FormWindowState.Normal;
		ModUtlGlobalFunctions.ApplyStyleSheet(mfrmSupplierAccountMapping, mfrmSupplierAccountMapping.Name);
		mfrmSupplierAccountMapping.ShowDialog();
	}

	private void txtAllowedTab_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Strings.Asc(e.KeyChar) == 46)
			{
				e.KeyChar = '\0';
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

	private void grdShopCreditCards_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		if (e.Column == grdShopCreditCards.RootTable.Columns[11])
		{
			HandleGLCreditCardCodeChange((GridEX)sender);
		}
	}

	private void HandleGLCreditCardCodeChange(GridEX grid)
	{
		GridEXRow currentRow = grid.CurrentRow;
		if (currentRow != null)
		{
			GridEXCell gridEXCell = currentRow.Cells[11];
			GridEXCell gridEXCell2 = currentRow.Cells[12];
			if (!string.IsNullOrEmpty(gridEXCell.Text) && ((!string.IsNullOrEmpty(gridEXCell.Text) && !string.IsNullOrEmpty(gridEXCell2.Text)) ? true : false))
			{
				gridEXCell2.Value = "";
			}
		}
	}
}
