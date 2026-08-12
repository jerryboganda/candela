using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[StandardModule]
internal sealed class ModUtlGlobalFunctions
{
	public static List<int> listofMissingFilesNumbers = new List<int>();

	private static DataTable dtLangData;

	private static frmProgressbar frm = new frmProgressbar();

	private static Color setColor;

	private static bool blnCheckGroups = false;

	public static void FillApplicationHashTable()
	{
		FillLoyaltyClubData();
		MyProject.Forms.frmLogin.prgBar1.Minimum = 0;
		MyProject.Forms.frmLogin.prgBar1.Maximum = 105;
		MyProject.Forms.frmLogin.prgBar1.Value = 1;
		MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Data Dictionay";
		Application.DoEvents();
		SetDataDictionaryVariables();
		MyProject.Forms.frmLogin.prgBar1.Value = 1;
		MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Security Controls";
		Application.DoEvents();
		AddUserFormListToHashTable();
		checked
		{
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading LineItems";
			Application.DoEvents();
			AddLineItemListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Sizes";
			Application.DoEvents();
			AddSizeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Combinitions";
			Application.DoEvents();
			AddCombinitionListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Categories";
			Application.DoEvents();
			AddCategoryListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Sub Categories";
			Application.DoEvents();
			AddSubCategoryListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Groups";
			Application.DoEvents();
			AddProductGroupListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Variable 1";
			Application.DoEvents();
			AddProductVariable1ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Variable 2";
			Application.DoEvents();
			AddProductVariable2ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Variable 3";
			Application.DoEvents();
			AddProductVariable3ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Variable 4";
			Application.DoEvents();
			AddProductVariable4ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Variable 5";
			Application.DoEvents();
			AddProductVariable5ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Cities";
			Application.DoEvents();
			AddCityListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Areas";
			Application.DoEvents();
			AddAreaListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Credit Cards";
			Application.DoEvents();
			AddCreditCardListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Employee Types";
			Application.DoEvents();
			AddEmployeeTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Suppliers";
			Application.DoEvents();
			AddSupplierListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Calendar Seasons";
			Application.DoEvents();
			AddCalendarSeasonListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Account Heads";
			Application.DoEvents();
			AddAccountHeadListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Customer Types";
			Application.DoEvents();
			AddCustomerTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Unit Lists";
			Application.DoEvents();
			AddUnitListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shops";
			Application.DoEvents();
			AddShopListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Employees";
			Application.DoEvents();
			AddShopEmployeeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Credit Cards";
			Application.DoEvents();
			AddShopCreditCardListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Priorities";
			Application.DoEvents();
			AddShopPriorityListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Types";
			Application.DoEvents();
			AddShopTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Groups";
			Application.DoEvents();
			AddShopGroupListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Setting Types";
			Application.DoEvents();
			AddShopSettingTypeListToHashTable();
			try
			{
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Currency";
				Application.DoEvents();
				AddCurrencyListToHashTable();
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Multi Currency Data";
				Application.DoEvents();
				FillDataforMultiCurrency();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading WebStore Configuration";
			Application.DoEvents();
			WebStoreConfigurationValue();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Customer Groups";
			Application.DoEvents();
			AddCustomerGroupListToHashTable();
			string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading GL Accounts";
			Application.DoEvents();
			AddGLAccountListToHashTable();
			text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading GL Accounts";
			Application.DoEvents();
			AddGLThirdLevelAccountListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Payment Types";
			Application.DoEvents();
			AddPaymentTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading System Configurations";
			Application.DoEvents();
			AddSystemConfigurationListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Products ";
			Application.DoEvents();
			AddProductListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading SKU";
			Application.DoEvents();
			AddSKUListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Maximum++;
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading SKU List With Nested Barcodes ";
			Application.DoEvents();
			AddSKUListWithNestedBarcodesToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading SKU Shop Wise";
			Application.DoEvents();
			AddSKUShopWiseListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Purchase Types";
			Application.DoEvents();
			AddProductPurchaseTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Acquire Types";
			Application.DoEvents();
			AddProductAcquireTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Manufacturers";
			Application.DoEvents();
			AddProductManufacturerListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Member Ship Group List";
			Application.DoEvents();
			AddMemberShipGroupListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Design List";
			Application.DoEvents();
			AddDesginListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Cost Type List";
			Application.DoEvents();
			AddCostTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading User Shops";
			Application.DoEvents();
			AddUserShopListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading User PO Statuses";
			Application.DoEvents();
			AddPOStatusListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading User Discount Types";
			Application.DoEvents();
			AddDiscountTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading User Discount Charge To";
			Application.DoEvents();
			AddDiscountChargeToListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Discount Sharing";
			Application.DoEvents();
			AddGetDiscountSharingListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Security Group Types";
			Application.DoEvents();
			AddSecurityGroupTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Security Groups";
			Application.DoEvents();
			AddSecurityGroupListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Gender List";
			Application.DoEvents();
			AddGenderListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Computer List";
			Application.DoEvents();
			AddComputerListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Code Data Type List";
			Application.DoEvents();
			AddProductCodeDataTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Shop Account Type List";
			Application.DoEvents();
			AddShopAccountTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Entry Sequence List";
			Application.DoEvents();
			AddEntrySequenceListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Help Screen List";
			Application.DoEvents();
			AddProductHelpScreenListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Str Print Option List";
			Application.DoEvents();
			AddStrPrintOptionListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Mushroom Common List";
			Application.DoEvents();
			AddMushroomCommonListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Category Type";
			Application.DoEvents();
			AddCategoryTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Card Status";
			Application.DoEvents();
			AddCardStatusListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Card Type";
			Application.DoEvents();
			AddCardTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading GL Location List";
			Application.DoEvents();
			AddGLLocationListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Discount Type List";
			Application.DoEvents();
			AddDiscTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Charge List";
			Application.DoEvents();
			AddChargeToListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading User List";
			Application.DoEvents();
			AddUserListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Supplier Payment Types";
			Application.DoEvents();
			AddSupplierPaymentTypeListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Custom Tool Bar ";
			Application.DoEvents();
			AddCustomToolBarListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Cut-Piece Discounts ";
			Application.DoEvents();
			AddCutPieceDiscountListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Template List";
			Application.DoEvents();
			AddTemplateListToHashTable();
			if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.AndObject(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ByPassAttributeCollection"), "False", TextCompare: false) == 0, true, false)), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2), Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)))
			{
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Attributes for Reports ";
				Application.DoEvents();
				AddProductAttributeToHashTable();
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Based Attributes for Reports ";
				Application.DoEvents();
				AddProductBasedAttributeToHashTable();
			}
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Retail Price Methodolgy List ";
			Application.DoEvents();
			AddRetailPriceMethodologyListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Order & Alteration Status";
			Application.DoEvents();
			AddOrderStatusListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Product Price Change Possiblities";
			Application.DoEvents();
			AddProdPriceActionsListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Scanning Modes";
			Application.DoEvents();
			AddSanningModesListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Customer Type For Multiple Line Items";
			Application.DoEvents();
			AddMultipleLineItemDisCounts();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading SMS Records For SMS Configuration";
			Application.DoEvents();
			AddSMSConfigurationListForSMSSendingToHashTable();
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
			{
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Customers List";
				Application.DoEvents();
				AddCustomersListToHashTable();
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Customers Security";
				Application.DoEvents();
				AddCustomersSecurityListToHashTable();
			}
			try
			{
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Loyality Club Configurations";
				Application.DoEvents();
				AddLoyaltyClubConfigurationListToHashTable();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading List of Configuration Tables";
				string strSql = "select * from [tblListofConfigurationTables]";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString(), dataTable);
				MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			}
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = string.Empty;
			Application.DoEvents();
			Application.DoEvents();
			MyProject.Forms.frmLogin.prgBar1.Value = 0;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & global::Utility.Utility.gblnIsReplicatedShop)
			{
				global::Utility.Utility.SmtpServer = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Pop3Server");
				global::Utility.Utility.MailSender = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "EMailFromAddress");
				global::Utility.Utility.PopUserName = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerUser");
				global::Utility.Utility.PopPassword = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerPassword");
				global::Utility.Utility.PopSSL = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerSSL"), "True", TextCompare: false) == 0, true, false));
				if ((string.IsNullOrEmpty(global::Utility.Utility.SmtpServer) && string.IsNullOrEmpty(global::Utility.Utility.MailSender) && string.IsNullOrEmpty(global::Utility.Utility.PopUserName) && string.IsNullOrEmpty(global::Utility.Utility.PopPassword)) ? true : false)
				{
					global::Utility.Utility.SmtpServer = global::Utility.Utility.GetSystemConfigurationValue("Pop3Server");
					global::Utility.Utility.MailSender = global::Utility.Utility.GetSystemConfigurationValue("EMailFromAddress");
					global::Utility.Utility.PopUserName = global::Utility.Utility.GetSystemConfigurationValue("MailServerUser");
					global::Utility.Utility.PopPassword = global::Utility.Utility.DecryptWithALP(global::Utility.Utility.GetSystemConfigurationValue("MailServerPassword"));
					global::Utility.Utility.PopSSL = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MailServerSSL"), "True", TextCompare: false) == 0, true, false));
				}
			}
			else
			{
				global::Utility.Utility.SmtpServer = global::Utility.Utility.GetSystemConfigurationValue("Pop3Server");
				global::Utility.Utility.MailSender = global::Utility.Utility.GetSystemConfigurationValue("EMailFromAddress");
				global::Utility.Utility.PopUserName = global::Utility.Utility.GetSystemConfigurationValue("MailServerUser");
				global::Utility.Utility.PopPassword = global::Utility.Utility.DecryptWithALP(global::Utility.Utility.GetSystemConfigurationValue("MailServerPassword"));
				global::Utility.Utility.PopSSL = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MailServerSSL"), "True", TextCompare: false) == 0, true, false));
			}
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "True", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 2;
				}
				else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "False", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 0;
				}
				else
				{
					global::Utility.Utility.gintAmountRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint")));
				}
				global::Utility.Utility.gintQtyRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor")));
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void FillApplicationHashTablePOS()
	{
		FillLoyaltyClubData();
		MyProject.Forms.frmPOSLogin.prgBar1.Minimum = 0;
		MyProject.Forms.frmPOSLogin.prgBar1.Maximum = 105;
		MyProject.Forms.frmPOSLogin.prgBar1.Value = 1;
		MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Data Dictionay";
		Application.DoEvents();
		SetDataDictionaryVariables();
		MyProject.Forms.frmPOSLogin.prgBar1.Value = 1;
		MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Security Controls";
		Application.DoEvents();
		AddUserFormListToHashTable();
		checked
		{
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading LineItems";
			Application.DoEvents();
			AddLineItemListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Sizes";
			Application.DoEvents();
			AddSizeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Combinitions";
			Application.DoEvents();
			AddCombinitionListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Categories";
			Application.DoEvents();
			AddCategoryListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Sub Categories";
			Application.DoEvents();
			AddSubCategoryListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Groups";
			Application.DoEvents();
			AddProductGroupListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Variable 1";
			Application.DoEvents();
			AddProductVariable1ListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Variable 2";
			Application.DoEvents();
			AddProductVariable2ListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Variable 3";
			Application.DoEvents();
			AddProductVariable3ListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Variable 4";
			Application.DoEvents();
			AddProductVariable4ListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Variable 5";
			Application.DoEvents();
			AddProductVariable5ListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Cities";
			Application.DoEvents();
			AddCityListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Areas";
			Application.DoEvents();
			AddAreaListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Credit Cards";
			Application.DoEvents();
			AddCreditCardListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Employee Types";
			Application.DoEvents();
			AddEmployeeTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Suppliers";
			Application.DoEvents();
			AddSupplierListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Calendar Seasons";
			Application.DoEvents();
			AddCalendarSeasonListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Account Heads";
			Application.DoEvents();
			AddAccountHeadListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Customer Types";
			Application.DoEvents();
			AddCustomerTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Unit Lists";
			Application.DoEvents();
			AddUnitListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shops";
			Application.DoEvents();
			AddShopListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Employees";
			Application.DoEvents();
			AddShopEmployeeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Credit Cards";
			Application.DoEvents();
			AddShopCreditCardListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Priorities";
			Application.DoEvents();
			AddShopPriorityListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Types";
			Application.DoEvents();
			AddShopTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Groups";
			Application.DoEvents();
			AddShopGroupListToHashTable();
			MyProject.Forms.frmLogin.prgBar1.Value = MyProject.Forms.frmLogin.prgBar1.Value + 1;
			MyProject.Forms.frmLogin.lblStatusBarComment.Text = "Loading Setting Types";
			Application.DoEvents();
			AddShopSettingTypeListToHashTable();
			try
			{
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Currency";
				Application.DoEvents();
				AddCurrencyListToHashTable();
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Multi Currency Data";
				Application.DoEvents();
				FillDataforMultiCurrency();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading WebStore Configuration";
			Application.DoEvents();
			WebStoreConfigurationValue();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Customer Groups";
			Application.DoEvents();
			AddCustomerGroupListToHashTable();
			string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading GL Accounts";
			Application.DoEvents();
			AddGLAccountListToHashTable();
			text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading GL Accounts";
			Application.DoEvents();
			AddGLThirdLevelAccountListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Payment Types";
			Application.DoEvents();
			AddPaymentTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading System Configurations";
			Application.DoEvents();
			AddSystemConfigurationListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Products ";
			Application.DoEvents();
			AddProductListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading SKU";
			Application.DoEvents();
			AddSKUListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Maximum++;
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading SKU List With Nested Barcodes ";
			Application.DoEvents();
			AddSKUListWithNestedBarcodesToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading SKU Shop Wise";
			Application.DoEvents();
			AddSKUShopWiseListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Purchase Types";
			Application.DoEvents();
			AddProductPurchaseTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Acquire Types";
			Application.DoEvents();
			AddProductAcquireTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Manufacturers";
			Application.DoEvents();
			AddProductManufacturerListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Member Ship Group List";
			Application.DoEvents();
			AddMemberShipGroupListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Design List";
			Application.DoEvents();
			AddDesginListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Cost Type List";
			Application.DoEvents();
			AddCostTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading User Shops";
			Application.DoEvents();
			AddUserShopListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading User PO Statuses";
			Application.DoEvents();
			AddPOStatusListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading User Discount Types";
			Application.DoEvents();
			AddDiscountTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading User Discount Charge To";
			Application.DoEvents();
			AddDiscountChargeToListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Discount Sharing";
			Application.DoEvents();
			AddGetDiscountSharingListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Security Group Types";
			Application.DoEvents();
			AddSecurityGroupTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Security Groups";
			Application.DoEvents();
			AddSecurityGroupListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Gender List";
			Application.DoEvents();
			AddGenderListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Computer List";
			Application.DoEvents();
			AddComputerListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Code Data Type List";
			Application.DoEvents();
			AddProductCodeDataTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Shop Account Type List";
			Application.DoEvents();
			AddShopAccountTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Entry Sequence List";
			Application.DoEvents();
			AddEntrySequenceListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Help Screen List";
			Application.DoEvents();
			AddProductHelpScreenListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Str Print Option List";
			Application.DoEvents();
			AddStrPrintOptionListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Mushroom Common List";
			Application.DoEvents();
			AddMushroomCommonListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Category Type";
			Application.DoEvents();
			AddCategoryTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Card Status";
			Application.DoEvents();
			AddCardStatusListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Card Type";
			Application.DoEvents();
			AddCardTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading GL Location List";
			Application.DoEvents();
			AddGLLocationListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Discount Type List";
			Application.DoEvents();
			AddDiscTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Charge List";
			Application.DoEvents();
			AddChargeToListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading User List";
			Application.DoEvents();
			AddUserListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Supplier Payment Types";
			Application.DoEvents();
			AddSupplierPaymentTypeListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Custom Tool Bar ";
			Application.DoEvents();
			AddCustomToolBarListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Cut-Piece Discounts ";
			Application.DoEvents();
			AddCutPieceDiscountListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Template List";
			Application.DoEvents();
			AddTemplateListToHashTable();
			if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.AndObject(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ByPassAttributeCollection"), "False", TextCompare: false) == 0, true, false)), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2), Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)))
			{
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Attributes for Reports ";
				Application.DoEvents();
				AddProductAttributeToHashTable();
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Based Attributes for Reports ";
				Application.DoEvents();
				AddProductBasedAttributeToHashTable();
			}
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Retail Price Methodolgy List ";
			Application.DoEvents();
			AddRetailPriceMethodologyListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Order & Alteration Status";
			Application.DoEvents();
			AddOrderStatusListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Product Price Change Possiblities";
			Application.DoEvents();
			AddProdPriceActionsListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Scanning Modes";
			Application.DoEvents();
			AddSanningModesListToHashTable();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Customer Type For Multiple Line Items";
			Application.DoEvents();
			AddMultipleLineItemDisCounts();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading SMS Records For SMS Configuration";
			Application.DoEvents();
			AddSMSConfigurationListForSMSSendingToHashTable();
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0) | (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection"), "", TextCompare: false) == 0))
			{
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Customers List";
				Application.DoEvents();
				AddCustomersListToHashTable();
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Customers Security";
				Application.DoEvents();
				AddCustomersSecurityListToHashTable();
			}
			try
			{
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading Loyality Club Configurations";
				Application.DoEvents();
				AddLoyaltyClubConfigurationListToHashTable();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = "Loading List of Configuration Tables";
				string strSql = "select * from [tblListofConfigurationTables]";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString(), dataTable);
				MyProject.Forms.frmPOSLogin.prgBar1.Value = MyProject.Forms.frmPOSLogin.prgBar1.Value + 1;
			}
			MyProject.Forms.frmPOSLogin.lblStatusBarComment.Text = string.Empty;
			Application.DoEvents();
			Application.DoEvents();
			MyProject.Forms.frmPOSLogin.prgBar1.Value = 0;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & global::Utility.Utility.gblnIsReplicatedShop)
			{
				global::Utility.Utility.SmtpServer = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Pop3Server");
				global::Utility.Utility.MailSender = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "EMailFromAddress");
				global::Utility.Utility.PopUserName = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerUser");
				global::Utility.Utility.PopPassword = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerPassword");
				global::Utility.Utility.PopSSL = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "MailServerSSL"), "True", TextCompare: false) == 0, true, false));
			}
			else
			{
				global::Utility.Utility.SmtpServer = global::Utility.Utility.GetSystemConfigurationValue("Pop3Server");
				global::Utility.Utility.MailSender = global::Utility.Utility.GetSystemConfigurationValue("EMailFromAddress");
				global::Utility.Utility.PopUserName = global::Utility.Utility.GetSystemConfigurationValue("MailServerUser");
				global::Utility.Utility.PopPassword = global::Utility.Utility.DecryptWithALP(global::Utility.Utility.GetSystemConfigurationValue("MailServerPassword"));
				global::Utility.Utility.PopSSL = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MailServerSSL"), "True", TextCompare: false) == 0, true, false));
			}
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "True", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 2;
				}
				else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "False", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 0;
				}
				else
				{
					global::Utility.Utility.gintAmountRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint")));
				}
				global::Utility.Utility.gintQtyRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor")));
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
		}
	}

	public static int GetMaxNoOfXML(string FilePath, string shopid)
	{
		int result = default(int);
		try
		{
			int num = 0;
			List<FileInfo> list = new List<FileInfo>();
			DirectoryInfo directoryInfo = new DirectoryInfo(FilePath);
			FileInfo[] files = directoryInfo.GetFiles("M-" + shopid + "*.xml", SearchOption.TopDirectoryOnly);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				list.Add(fileInfo);
				string name = fileInfo.Name;
				string[] array2 = name.Split('-');
				string[] array3 = array2[3].Split('.');
				if (num < Convert.ToInt32(array3[0]))
				{
					num = Convert.ToInt32(array3[0]);
				}
			}
			result = num;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// END OF ''''CR # 3116     implemented by Farooq ul hassan  '=====
	///   ''===== ''''CR # 3697     implemented by Farooq ul hassan  '==============================
	public static int GETNoOFFiles(string FilePath, string shopid)
	{
		int result = default(int);
		try
		{
			int num = 0;
			List<FileInfo> list = new List<FileInfo>();
			DirectoryInfo directoryInfo = new DirectoryInfo(FilePath);
			FileInfo[] files = directoryInfo.GetFiles("M-" + shopid + "*.xml", SearchOption.TopDirectoryOnly);
			num = files.Length;
			result = num;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void SetVariablesBeforeLogin()
	{
		try
		{
			global::Utility.Utility.gstrSystemLanguage = global::Utility.Utility.GetSystemConfigurationValue("SystemLanguage");
			global::Utility.Utility.gstrInputLanguage = global::Utility.Utility.GetSystemConfigurationValue("InputLanguage");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsRightToLeft"), "True", TextCompare: false) == 0)
			{
				ModUtlVariables.gEnumIsRightToLeft = RightToLeft.Yes;
			}
			else
			{
				ModUtlVariables.gEnumIsRightToLeft = RightToLeft.No;
			}
			global::Utility.Utility.gblnIsOfflineTill = new RegisterNewClientDAL().IsOfflineTill();
			AddLanguageBasedControlList();
			SetDataDictionaryVariables();
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			if (string.Equals(sqlConnectionStringBuilder.InitialCatalog, "CandelaTrainingMode", StringComparison.InvariantCultureIgnoreCase))
			{
				ModUtlVariables.gblnIsTrainingMode = true;
				ModUtlVariables.gobjDisabledFieldtBKColor = Color.LightGreen;
			}
			try
			{
				bool flag = frmLogin.IsPublisher(ConfigurationManager.AppSettings["StrDBServerName"].ToString());
				if (flag & string.Equals(ConfigurationManager.AppSettings["StrDBServerName"].ToString().Split('\\')[0], Environment.MachineName, StringComparison.InvariantCultureIgnoreCase))
				{
					string commandText = " if not exists (select * from tblrcmsconfiguration where config_name='HoCandelaPath') begin  Declare @maxcount int select @maxcount= isnull(max(config_no)+1,0) from tblrcmsconfiguration  insert into tblrcmsconfiguration (config_no,config_name,config_value) values (@maxcount,'HoCandelaPath','" + Application.StartupPath + "') end  else begin update tblrcmsconfiguration set config_value='" + Application.StartupPath + "' where config_name='HoCandelaPath' end";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public static void SetVariablesAfterLogin()
	{
		checked
		{
			try
			{
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "True", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 2;
				}
				else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint"), "False", TextCompare: false) == 0)
				{
					global::Utility.Utility.gintAmountRound = 0;
				}
				else
				{
					global::Utility.Utility.gintAmountRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("isEnableDecimalPoint")));
				}
				global::Utility.Utility.gintQtyRound = (int)Math.Round(Conversion.Val("" + global::Utility.Utility.GetSystemConfigurationValue("Rounding_Factor")));
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
				{
					if ((RestaurantModule() && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false)
					{
						ModUtlVariables.gblnRestaurant_Sales = true;
					}
					else
					{
						ModUtlVariables.gblnRestaurant_Sales = false;
					}
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					bool flag;
					try
					{
						flag = (((RestaurantModule() && Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Restaurant_Sales").ToUpper(), "TRUE", TextCompare: false) == 0) ? true : false) ? true : false);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						flag = false;
						ProjectData.ClearProjectError();
					}
					if ((((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) | flag) && RestaurantModule()) ? true : false)
					{
						ModUtlVariables.gblnRestaurant_Sales = true;
					}
					else
					{
						ModUtlVariables.gblnRestaurant_Sales = false;
					}
				}
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
				{
					ModUtlVariables.gblnTableConfig = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TableConfiguration").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					bool flag2 = default(bool);
					try
					{
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						flag2 = false;
						ProjectData.ClearProjectError();
					}
					if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TableConfiguration").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) | flag2)
					{
						ModUtlVariables.gblnTableConfig = true;
					}
					else
					{
						ModUtlVariables.gblnTableConfig = false;
					}
				}
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3 && ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop) ? true : false)
				{
					global::Utility.Utility.gintFirstWareHouseShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
				else
				{
					global::Utility.Utility.gintFirstWareHouseShopID = -99;
				}
				global::Utility.Utility.gstrDisplayDateFormat = global::Utility.Utility.GetSystemConfigurationValue("DisplayDateFormat");
				SQLReportUtils sQLReportUtils = new SQLReportUtils();
				sQLReportUtils.SetInvoiceVariables();
				try
				{
					bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out global::Utility.Utility.gblnDataLogEntry);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
		}
	}

	public static void AddCustomToolBarListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetToolBarCustomizationList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetToolBarCustomizationList.ToString());
		}
		ToolBarCustomizationDAL toolBarCustomizationDAL = new ToolBarCustomizationDAL();
		DataTable allRecords = toolBarCustomizationDAL.GetAllRecords(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
		DataRow dataRow = allRecords.NewRow();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetToolBarCustomizationList.ToString(), allRecords);
	}

	public static void AddUserListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetUserList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetUserList.ToString());
		}
		SecurityUserDAL securityUserDAL = new SecurityUserDAL();
		DataTable userList = securityUserDAL.GetUserList();
		DataRow dataRow = userList.NewRow();
		dataRow["User_id"] = 0;
		dataRow["User_name"] = ModUtlVariables.gstrComboZeroIndexString;
		userList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetUserList.ToString(), userList);
	}

	public static void AddGLLocationListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetGLLocationList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetGLLocationList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable gLLocationList = cBOCollectionDAL.GetGLLocationList();
		DataRow dataRow = gLLocationList.NewRow();
		dataRow["Location ID"] = 0;
		dataRow["Location Code"] = ModUtlVariables.gstrComboZeroIndexString;
		gLLocationList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetGLLocationList.ToString(), gLLocationList);
	}

	public static void AddUserFormListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString());
		}
		SecurityUserDAL securityUserDAL = new SecurityUserDAL();
		DataTable userFormRights = securityUserDAL.GetUserFormRights(ModUtlVariables.gObjUserInfo.UserID);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString(), userFormRights);
	}

	public static void AddSecurityGroupListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString());
		}
		GroupDAL groupDAL = new GroupDAL();
		DataTable all = groupDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Group ID"] = 0;
		dataRow["Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString(), all);
	}

	public static void AddMushroomCommonListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable mushroomCommonList = cBOCollectionDAL.GetMushroomCommonList();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString(), mushroomCommonList);
	}

	public static void AddCutPieceDiscountListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCupPieceDiscountList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCupPieceDiscountList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable cutPieceDiscount = cBOCollectionDAL.GetCutPieceDiscount();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCupPieceDiscountList.ToString(), cutPieceDiscount);
	}

	public static void AddProductCodeDataTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductCodeDataTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductCodeDataTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable productCodeDataTypeList = cBOCollectionDAL.GetProductCodeDataTypeList();
		DataRow dataRow = productCodeDataTypeList.NewRow();
		dataRow["Product Code Data Type ID"] = 0;
		dataRow["Product Code Data Type Title"] = ModUtlVariables.gstrComboZeroIndexString;
		productCodeDataTypeList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductCodeDataTypeList.ToString(), productCodeDataTypeList);
	}

	public static void AddShopAccountTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAccountTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAccountTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable shopAccountTypeList = cBOCollectionDAL.GetShopAccountTypeList();
		DataRow dataRow = shopAccountTypeList.NewRow();
		dataRow["Shop Account Type ID"] = 0;
		dataRow["Shop Account Type Title"] = ModUtlVariables.gstrComboZeroIndexString;
		shopAccountTypeList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAccountTypeList.ToString(), shopAccountTypeList);
	}

	public static void AddTemplateListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetTemplate.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetTemplate.ToString());
		}
		TemplateDAL templateDAL = new TemplateDAL();
		DataTable all = templateDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Template ID"] = 0;
		dataRow["Template Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetTemplate.ToString(), all);
	}

	public static void AddEntrySequenceListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetEntrySequenceList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetEntrySequenceList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable entrySequenceList = cBOCollectionDAL.GetEntrySequenceList();
		DataRow dataRow = entrySequenceList.NewRow();
		dataRow["Entry Sequence ID"] = 0;
		dataRow["Entry Sequence Title"] = ModUtlVariables.gstrComboZeroIndexString;
		entrySequenceList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetEntrySequenceList.ToString(), entrySequenceList);
	}

	public static void AddProductHelpScreenListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductHelpScreenList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductHelpScreenList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable productHelpScreenList = cBOCollectionDAL.GetProductHelpScreenList();
		DataRow dataRow = productHelpScreenList.NewRow();
		dataRow["Product Help Screen ID"] = 0;
		dataRow["Product Help Screen Title"] = ModUtlVariables.gstrComboZeroIndexString;
		productHelpScreenList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductHelpScreenList.ToString(), productHelpScreenList);
	}

	public static void AddStrPrintOptionListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetStrPrintOptionList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetStrPrintOptionList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable strPrintOptionsList = cBOCollectionDAL.GetStrPrintOptionsList();
		DataRow dataRow = strPrintOptionsList.NewRow();
		dataRow["Str Print Option ID"] = 0;
		dataRow["Str Print Option Title"] = ModUtlVariables.gstrComboZeroIndexString;
		strPrintOptionsList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetStrPrintOptionList.ToString(), strPrintOptionsList);
	}

	public static void AddSMSConfigurationListForSMSSendingToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable sMSConfigurationList = cBOCollectionDAL.GetSMSConfigurationList();
		DataRow dataRow = sMSConfigurationList.NewRow();
		dataRow["SMS Code"] = 0;
		dataRow["Screen Name"] = ModUtlVariables.gstrComboZeroIndexString;
		sMSConfigurationList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString(), sMSConfigurationList);
	}

	public static void AddComputerListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable computerList = cBOCollectionDAL.GetComputerList();
		DataRow dataRow = computerList.NewRow();
		dataRow["Computer Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["POS Code"] = "";
		computerList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString(), computerList);
	}

	public static void AddGenderListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable genderList = cBOCollectionDAL.GetGenderList();
		DataRow dataRow = genderList.NewRow();
		dataRow["Gender ID"] = 0;
		dataRow["Gender Title"] = ModUtlVariables.gstrComboZeroIndexString;
		genderList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString(), genderList);
	}

	public static void AddSecurityGroupTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable securityGroupTypeList = cBOCollectionDAL.GetSecurityGroupTypeList();
		DataRow dataRow = securityGroupTypeList.NewRow();
		dataRow["Security  Group Type ID"] = 0;
		dataRow["Security Group Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		securityGroupTypeList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupTypeList.ToString(), securityGroupTypeList);
	}

	public static void AddLineItemListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
		}
		LineItemDAL lineItemDAL = new LineItemDAL();
		DataTable all;
		if ((Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "3", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) ? true : false)
		{
			string empty = string.Empty;
			empty = new GroupLineItemRightsDAL().LineItemIDs(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
			all = lineItemDAL.GetAll("", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), empty);
		}
		else
		{
			all = lineItemDAL.GetAll("", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
		}
		DataRow dataRow = all.NewRow();
		dataRow["Line Item ID"] = 0;
		dataRow["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString(), all);
	}

	public static void AddSizeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString());
		}
		SizeDAL sizeDAL = new SizeDAL();
		DataTable all = sizeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Size ID"] = 0;
		dataRow["Size Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString(), all);
	}

	public static void AddCombinitionListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString());
		}
		CombinationDAL combinationDAL = new CombinationDAL();
		DataTable all = combinationDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Combinition ID"] = 0;
		dataRow["Combinition Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString(), all);
	}

	public static void AddCategoryListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
		}
		CategoryDAL categoryDAL = new CategoryDAL();
		DataTable all = categoryDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Category ID"] = 0;
		dataRow["Category Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString(), all);
	}

	public static void AddSubCategoryListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString());
		}
		SubCategoryDAL subCategoryDAL = new SubCategoryDAL();
		DataTable all = subCategoryDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["SubCategory ID"] = 0;
		dataRow["SubCategory Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString(), all);
	}

	public static void AddProductGroupListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString());
		}
		ProductGroupDAL productGroupDAL = new ProductGroupDAL();
		DataTable all = productGroupDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Product Group ID"] = 0;
		dataRow["Product Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductGroupList.ToString(), all);
	}

	public static void AddProductVariable1ListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString());
		}
		ProductVariable1DAL productVariable1DAL = new ProductVariable1DAL();
		DataTable all = productVariable1DAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["ProductVariable1 ID"] = 0;
		dataRow[global::Utility.Utility.GetSystemConfigurationValue("Age Group") + " Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable1List.ToString(), all);
	}

	public static void AddProductVariable2ListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString());
		}
		ProductVariable2DAL productVariable2DAL = new ProductVariable2DAL();
		DataTable all = productVariable2DAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["ProductVariable2 ID"] = 0;
		dataRow[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + " Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable2List.ToString(), all);
	}

	public static void AddProductVariable3ListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString());
		}
		ProductVariable3DAL productVariable3DAL = new ProductVariable3DAL();
		DataTable all = productVariable3DAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["ProductVariable3 ID"] = 0;
		dataRow[global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString(), all);
	}

	public static void AddProductVariable4ListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString());
		}
		ProductVariable4DAL productVariable4DAL = new ProductVariable4DAL();
		DataTable all = productVariable4DAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["ProductVariable4 ID"] = 0;
		dataRow[global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + " Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable4List.ToString(), all);
	}

	public static void AddProductVariable5ListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString());
		}
		ProductVariable5DAL productVariable5DAL = new ProductVariable5DAL();
		DataTable all = productVariable5DAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["ProductVariable5 ID"] = 0;
		dataRow[global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + " Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable5List.ToString(), all);
	}

	public static void AddCityListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
		}
		CityDAL cityDAL = new CityDAL();
		DataTable all = cityDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["City ID"] = 0;
		dataRow["City Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString(), all);
	}

	public static void AddTouchScreenListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetTouchScreenList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetTouchScreenList.ToString());
		}
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		DataTable all = touchScreenDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Touch Group ID"] = 0;
		dataRow["Touch Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetTouchScreenList.ToString(), all);
	}

	public static void AddAreaListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
		}
		AreaDAL areaDAL = new AreaDAL();
		DataTable all = areaDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Area ID"] = 0;
		dataRow["Area Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString(), all);
	}

	public static void AddCreditCardListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString());
		}
		CreditCardDAL creditCardDAL = new CreditCardDAL();
		DataTable dataTable = ((!((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))) ? creditCardDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString().Trim()) : creditCardDAL.GetAll());
		DataRow dataRow = dataTable.NewRow();
		dataRow["Credit Card ID"] = 0;
		dataRow["Credit Card Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataTable.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString(), dataTable);
	}

	public static void AddEmployeeTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString());
		}
		EmployeeTypeDAL employeeTypeDAL = new EmployeeTypeDAL();
		DataTable all = employeeTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Employee Type ID"] = 0;
		dataRow["Employee Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString(), all);
	}

	public static void AddSupplierListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
		}
		SupplierDAL supplierDAL = new SupplierDAL();
		DataTable all = supplierDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Supplier ID"] = 0;
		dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString(), all);
	}

	public static void AddCalendarSeasonListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString());
		}
		CalSeasonDAL calSeasonDAL = new CalSeasonDAL();
		DataTable all = calSeasonDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Calendar Season ID"] = 0;
		dataRow["Calendar Season Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString(), all);
	}

	public static void AddAccountHeadListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString());
		}
		AccountHeadDAL accountHeadDAL = new AccountHeadDAL();
		DataTable all = accountHeadDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Account ID"] = 0;
		dataRow["Account Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString(), all);
	}

	public static void AddCustomerTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString());
		}
		CustomerTypeDAL customerTypeDAL = new CustomerTypeDAL();
		DataTable all = customerTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Customer Type ID"] = 0;
		dataRow["Customer Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString(), all);
	}

	public static void AddCategoryTypeListToHashTable()
	{
		try
		{
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryType.ToString()))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryType.ToString());
			}
			CustomerTypeDAL customerTypeDAL = new CustomerTypeDAL();
			DataTable allCategoryType = customerTypeDAL.GetAllCategoryType();
			DataRow dataRow = allCategoryType.NewRow();
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryType.ToString(), allCategoryType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void AddCardStatusListToHashTable()
	{
		try
		{
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCardStatusList.ToString()))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCardStatusList.ToString());
			}
			CardApprovalDAL cardApprovalDAL = new CardApprovalDAL();
			DataTable cardStatus = cardApprovalDAL.GetCardStatus();
			DataRow dataRow = cardStatus.NewRow();
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCardStatusList.ToString(), cardStatus);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void AddCardTypeListToHashTable()
	{
		try
		{
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCardTypeList.ToString()))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCardTypeList.ToString());
			}
			CustomerDAL customerDAL = new CustomerDAL();
			DataTable cardType = customerDAL.GetCardType();
			DataRow dataRow = cardType.NewRow();
			dataRow["Card Type ID"] = 0;
			dataRow["Card Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType.Rows.InsertAt(dataRow, 0);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCardTypeList.ToString(), cardType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void AddUnitListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString());
		}
		UnitDAL unitDAL = new UnitDAL();
		DataTable all = unitDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Unit ID"] = 0;
		dataRow["Unit Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetUnitList.ToString(), all);
	}

	public static void AddShopListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
		}
		ShopDAL shopDAL = new ShopDAL();
		DataTable all = shopDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Shop ID"] = 0;
		dataRow["Shop Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString(), all);
	}

	public static void AddShopEmployeeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString());
		}
		ShopEmployeeDAL shopEmployeeDAL = new ShopEmployeeDAL();
		DataTable all = shopEmployeeDAL.GetAll("Active Employee Only");
		DataRow dataRow = all.NewRow();
		dataRow["Shop Employee ID"] = 0;
		dataRow["Shop Employee Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString(), all);
	}

	public static void AddShopCreditCardListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString());
		}
		ShopCreditCardDAL shopCreditCardDAL = new ShopCreditCardDAL();
		DataTable all = shopCreditCardDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Shop Credit Card ID"] = 0;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString(), all);
	}

	public static void AddShopPriorityListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopPriorityList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopPriorityList.ToString());
		}
		ShopPriorityDAL shopPriorityDAL = new ShopPriorityDAL();
		DataTable all = shopPriorityDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Priority ID"] = 0;
		dataRow["Priority Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopPriorityList.ToString(), all);
	}

	public static void AddShopTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString());
		}
		ShopTypeDAL shopTypeDAL = new ShopTypeDAL();
		DataTable all = shopTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Shop Type ID"] = 0;
		dataRow["Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString(), all);
	}

	public static void AddShopGroupListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopGroupList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopGroupList.ToString());
		}
		ShopGroupDAL shopGroupDAL = new ShopGroupDAL();
		DataTable all = shopGroupDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Shop Group ID"] = 0;
		dataRow["Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopGroupList.ToString(), all);
	}

	public static void AddShopSettingTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString());
		}
		ShopDAL shopDAL = new ShopDAL();
		DataTable settingTypecboCollectionValues = shopDAL.GetSettingTypecboCollectionValues();
		DataRow dataRow = settingTypecboCollectionValues.NewRow();
		dataRow["Type ID"] = 0;
		dataRow["Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		settingTypecboCollectionValues.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString(), settingTypecboCollectionValues);
	}

	public static void AddCustomerGroupListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerGroupList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerGroupList.ToString());
		}
		CustomerGroupDAL customerGroupDAL = new CustomerGroupDAL();
		DataTable all = customerGroupDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Customer Group ID"] = 0;
		dataRow["Customer Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerGroupList.ToString(), all);
	}

	public static void AddSystemConfigurationListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
		}
		SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
		DataTable all = systemConfigurationDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Configuration No"] = 0;
		dataRow["Configuration Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		if (ModUtlVariables.gObjUserInfo != null)
		{
			string strSql = "Select isnull(DataViewLimitation,0) as [DataViewLimitation] from tblSecurityGroup where group_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + " ";
			DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(strSql);
			if (Operators.ConditionalCompareObjectNotEqual(dataRow2[0], 0, TextCompare: false))
			{
				DataRow[] array = all.Select("[Configuration Name]='DataViewLimitation'");
				array[0]["Configuration Value"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
				all.AcceptChanges();
			}
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString(), all);
	}

	public static void AddGLAccountListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString());
		}
		GLAccountDAL gLAccountDAL = new GLAccountDAL();
		DataTable all = gLAccountDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["GL Account ID"] = 0;
		dataRow["Account Code"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetGLAccountList.ToString(), all);
	}

	public static void AddGLThirdLevelAccountListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString());
		}
		GLAccountDAL gLAccountDAL = new GLAccountDAL();
		DataTable thirdLevelAccounts = gLAccountDAL.GetThirdLevelAccounts();
		DataRow dataRow = thirdLevelAccounts.NewRow();
		dataRow["GL Account ID"] = 0;
		dataRow["Account Code"] = ModUtlVariables.gstrComboZeroIndexString;
		thirdLevelAccounts.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetGLThirdLevelAccountList.ToString(), thirdLevelAccounts);
	}

	public static void AddPaymentTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetPaymentTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetPaymentTypeList.ToString());
		}
		PaymentTypeDAL paymentTypeDAL = new PaymentTypeDAL();
		DataTable all = paymentTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Payment Type ID"] = 0;
		dataRow["Payment Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetPaymentTypeList.ToString(), all);
	}

	public static void AddSupplierPaymentTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierPaymentTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierPaymentTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable supplierPaymentTypeList = cBOCollectionDAL.GetSupplierPaymentTypeList();
		DataRow dataRow = supplierPaymentTypeList.NewRow();
		dataRow["Payment Type ID"] = 0;
		dataRow["Payment Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		supplierPaymentTypeList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierPaymentTypeList.ToString(), supplierPaymentTypeList);
	}

	public static void AddLanguageBasedControlList()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString());
		}
		DataTable languageBaseControls = UtilityDAL.GetLanguageBaseControls();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString(), languageBaseControls);
	}

	public static void AddProductListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
		}
		ProductDAL productDAL = new ProductDAL();
		DataTable productHelpList;
		DateTime? dtDateForRetailPrice = default(DateTime?);
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "3", TextCompare: false) == 0)
		{
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)
			{
				string empty = string.Empty;
				empty = new GroupLineItemRightsDAL().LineItemIDs(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), empty);
			}
			else
			{
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
			}
		}
		else
		{
			productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.ProductList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString(), productHelpList);
	}

	public static void AddSKUListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString());
		}
		int num = 0;
		if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID > 0)
		{
			num = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		}
		else if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
		{
			num = checked((int)Math.Round(Conversion.Val(new ShopDAL().GetAll().Rows[0][0].ToString())));
			ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = num;
		}
		ProductDAL productDAL = new ProductDAL();
		DataTable productHelpList;
		DateTime? dtDateForRetailPrice = default(DateTime?);
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "3", TextCompare: false) == 0)
		{
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)
			{
				string empty = string.Empty;
				empty = new GroupLineItemRightsDAL().LineItemIDs(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), empty);
			}
			else
			{
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
			}
		}
		else
		{
			productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
		}
		try
		{
			bool.TryParse(ShopDAL.GetShopConfigurationValue(num, "isShopBasedVAT"), out var result);
			string empty2 = string.Empty;
			empty2 = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT");
			bool result2;
			if (Conversions.ToDouble(empty2) != 0.0)
			{
				result2 = Conversions.ToDouble(empty2) == 1.0;
			}
			else
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result2);
			}
			if (result2)
			{
				productHelpList.Columns["Vat Value"].Expression = " iif([Vat Type]='Percentage', Price - (Price/ (1 + (Vat / 100))),[Vat])";
			}
			else
			{
				productHelpList.Columns["Vat Value"].Expression = "iif([Vat Type]='Percentage', Price * (VAT / 100),[Vat])";
			}
			if (result)
			{
				double.TryParse(ShopDAL.GetShopConfigurationValue(num, "VATPercentage"), out var result3);
				productHelpList.Columns["Vat"].Expression = Conversions.ToString(result3);
				productHelpList.Columns["Vat Type"].Expression = "'Percentage'";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString(), productHelpList);
	}

	public static void AddSKUListWithNestedBarcodesToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString());
		}
		ProductDAL productDAL = new ProductDAL();
		DataTable productHelpList;
		DateTime? dtDateForRetailPrice = default(DateTime?);
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "3", TextCompare: false) == 0)
		{
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)
			{
				string empty = string.Empty;
				empty = new GroupLineItemRightsDAL().LineItemIDs(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID);
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), empty);
			}
			else
			{
				productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
			}
		}
		else
		{
			productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
		}
		try
		{
			int num = 0;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID > 0)
			{
				num = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			else if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
			{
				num = checked((int)Math.Round(Conversion.Val(new ShopDAL().GetAll().Rows[0][0].ToString())));
			}
			bool.TryParse(ShopDAL.GetShopConfigurationValue(num, "isShopBasedVAT"), out var result);
			string empty2 = string.Empty;
			empty2 = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT");
			bool result2;
			if (Conversions.ToDouble(empty2) != 0.0)
			{
				result2 = Conversions.ToDouble(empty2) == 1.0;
			}
			else
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result2);
			}
			if (result2)
			{
				productHelpList.Columns["Vat Value"].Expression = " iif([Vat Type]='Percentage', Price - (Price/ (1 + (Vat / 100))),[Vat])";
			}
			else
			{
				productHelpList.Columns["Vat Value"].Expression = "iif([Vat Type]='Percentage', Price * (VAT / 100),[Vat])";
			}
			if (result)
			{
				double.TryParse(ShopDAL.GetShopConfigurationValue(num, "VATPercentage"), out var result3);
				productHelpList.Columns["Vat"].Expression = Conversions.ToString(result3);
				productHelpList.Columns["Vat Type"].Expression = "'Percentage'";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString(), productHelpList);
	}

	public static void AddSKUShopWiseListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString());
		}
		ProductDAL productDAL = new ProductDAL();
		DateTime? dtDateForRetailPrice = default(DateTime?);
		DataTable productHelpList = productDAL.GetProductHelpList(global::Utility.Utility.EnumProductHelpFor.SKUShopWiseList, dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString());
		try
		{
			int num = 0;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID > 0)
			{
				num = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			else if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
			{
				num = checked((int)Math.Round(Conversion.Val(new ShopDAL().GetAll().Rows[0][0].ToString())));
			}
			bool.TryParse(ShopDAL.GetShopConfigurationValue(num, "isShopBasedVAT"), out var result);
			string empty = string.Empty;
			empty = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT");
			bool result2;
			if (Conversions.ToDouble(empty) != 0.0)
			{
				result2 = Conversions.ToDouble(empty) == 1.0;
			}
			else
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result2);
			}
			if (result2)
			{
				productHelpList.Columns["Vat Value"].Expression = " iif([Vat Type]='Percentage', Price - (Price/ (1 + (Vat / 100))),[Vat])";
			}
			else
			{
				productHelpList.Columns["Vat Value"].Expression = "iif([Vat Type]='Percentage', Price * (VAT / 100),[Vat])";
			}
			if (result)
			{
				double.TryParse(ShopDAL.GetShopConfigurationValue(num, "VATPercentage"), out var result3);
				productHelpList.Columns["Vat"].Expression = Conversions.ToString(result3);
				productHelpList.Columns["Vat Type"].Expression = "'Percentage'";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUShopWiseList.ToString(), productHelpList);
	}

	public static void AddProductPurchaseTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString());
		}
		PurchaseTypeDAL purchaseTypeDAL = new PurchaseTypeDAL();
		DataTable all = purchaseTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Purchase Type ID"] = 0;
		dataRow["Code"] = 0;
		dataRow["Purchase Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductPurchaseTypeList.ToString(), all);
	}

	public static void AddProductAcquireTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString());
		}
		AcquireTypeDAL acquireTypeDAL = new AcquireTypeDAL();
		DataTable all = acquireTypeDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Acquire Type ID"] = 0;
		dataRow["Code"] = 0;
		dataRow["Acquire Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString(), all);
	}

	public static void AddProductManufacturerListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString());
		}
		ManufacturerDAL manufacturerDAL = new ManufacturerDAL();
		DataTable all = manufacturerDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Manufacturer ID"] = 0;
		dataRow["Code"] = 0;
		dataRow["Manufacturer Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductManufecturedByList.ToString(), all);
	}

	public static void AddMultipleLineItemDisCounts()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString());
		}
		CustomerTypeDAL customerTypeDAL = new CustomerTypeDAL();
		DataTable lineItemDiscount = customerTypeDAL.GetLineItemDiscount();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString(), lineItemDiscount);
	}

	public static void AddInventoryLevelTemplateListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetInventoryLevelTemplateList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetInventoryLevelTemplateList.ToString());
		}
		InventoryLevelTemplateDAL inventoryLevelTemplateDAL = new InventoryLevelTemplateDAL();
		DataTable all = inventoryLevelTemplateDAL.GetAll();
		DataRow dataRow = all.NewRow();
		dataRow["Template Name"] = ModUtlVariables.gstrComboZeroIndexString;
		all.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetInventoryLevelTemplateList.ToString(), all);
	}

	public static void AddMemberShipGroupListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable memberShipGroups = cBOCollectionDAL.GetMemberShipGroups();
		DataRow dataRow = memberShipGroups.NewRow();
		dataRow["Member Ship Group Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Member Ship Group ID"] = 0;
		memberShipGroups.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString(), memberShipGroups);
	}

	public static void AddDesginListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetDeginList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetDeginList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable designs = cBOCollectionDAL.GetDesigns();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetDeginList.ToString(), designs);
	}

	public static void AddCostTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetCostTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetCostTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable costTypes = cBOCollectionDAL.GetCostTypes();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetCostTypeList.ToString(), costTypes);
	}

	public static void AddUserShopListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString());
		}
		SecurityUserDAL securityUserDAL = new SecurityUserDAL();
		DataTable userShops = securityUserDAL.GetUserShops(ModUtlVariables.gObjUserInfo);
		DataRow dataRow = userShops.NewRow();
		dataRow["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Shop ID"] = 0;
		userShops.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString(), userShops);
	}

	public static void AddPOStatusListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetPOStatusList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetPOStatusList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable pOStatusList = cBOCollectionDAL.GetPOStatusList();
		DataRow dataRow = pOStatusList.NewRow();
		dataRow["PO Status Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["PO Status ID"] = 0;
		pOStatusList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetPOStatusList.ToString(), pOStatusList);
	}

	public static void AddDiscountTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable discountTypeList = cBOCollectionDAL.GetDiscountTypeList();
		DataRow dataRow = discountTypeList.NewRow();
		dataRow["Discount Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Discount Type ID"] = 0;
		discountTypeList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString(), discountTypeList);
	}

	public static void AddDiscountChargeToListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountChargeToList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountChargeToList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable discountChargeToList = cBOCollectionDAL.GetDiscountChargeToList();
		DataRow dataRow = discountChargeToList.NewRow();
		dataRow["Charge To Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Charge To ID"] = 0;
		discountChargeToList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountChargeToList.ToString(), discountChargeToList);
	}

	public static void AddDiscTypeListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable dataTable = cBOCollectionDAL.AddDiscountTypeList();
		DataRow dataRow = dataTable.NewRow();
		dataRow["Discount Type Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Discount Type ID"] = 0;
		dataTable.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscTypeList.ToString(), dataTable);
	}

	public static void AddProdPriceActionsListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable productPriceActions = cBOCollectionDAL.GetProductPriceActions();
		DataRow dataRow = productPriceActions.NewRow();
		dataRow["Action Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Action ID"] = 0;
		productPriceActions.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString(), productPriceActions);
	}

	public static void AddSanningModesListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetScanningModesList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetScanningModesList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable scanningModes = cBOCollectionDAL.GetScanningModes();
		DataRow dataRow = scanningModes.NewRow();
		dataRow["Scanning Mode Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Scanning Mode ID"] = 0;
		scanningModes.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetScanningModesList.ToString(), scanningModes);
	}

	public static void AddChargeToListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetChargeToList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetChargeToList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable dataTable = cBOCollectionDAL.AddChargeToList();
		DataRow dataRow = dataTable.NewRow();
		dataRow["Charge To ID"] = 0;
		dataRow["Charge To Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataTable.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetChargeToList.ToString(), dataTable);
	}

	public static void AddGetDiscountSharingListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountSharingList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountSharingList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable discountSharingList = cBOCollectionDAL.GetDiscountSharingList();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountSharingList.ToString(), discountSharingList);
	}

	public static void AddProductAttributeToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString());
		}
		DAL.DALReports dALReports = new DAL.DALReports();
		DataTable productAttributes = dALReports.GetProductAttributes();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString(), productAttributes);
	}

	public static void AddProductBasedAttributeToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetProductBasedAttributeList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetProductBasedAttributeList.ToString());
		}
		DAL.DALReports dALReports = new DAL.DALReports();
		DataTable productBasedAttributes = dALReports.GetProductBasedAttributes();
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetProductBasedAttributeList.ToString(), productBasedAttributes);
	}

	public static void AddRetailPriceMethodologyListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetRetailPriceMethodologyList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetRetailPriceMethodologyList.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable retailPriceMethodologyList = cBOCollectionDAL.GetRetailPriceMethodologyList();
		DataRow dataRow = retailPriceMethodologyList.NewRow();
		dataRow["Retail Price Methodology ID"] = 0;
		dataRow["Retail Price Methodology Title"] = ModUtlVariables.gstrComboZeroIndexString;
		retailPriceMethodologyList.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetRetailPriceMethodologyList.ToString(), retailPriceMethodologyList);
	}

	public static void AddCurrencyListToHashTable()
	{
		try
		{
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString()))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString());
			}
			MultiCurrencyDAL multiCurrencyDAL = new MultiCurrencyDAL();
			DataTable all = multiCurrencyDAL.GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Currency ID"] = 0;
			dataRow["Currency Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString(), all);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void AddCustomersListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
		}
		CustomerDAL customerDAL = new CustomerDAL();
		DataTable value = customerDAL.PopulateCustomerList(ModUtlVariables.gObjUserInfo);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString(), value);
	}

	public static void AddCustomersSecurityListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString());
		}
		CustomerDAL customerDAL = new CustomerDAL();
		DataTable value = customerDAL.PopulateCustomersSecurityList(ModUtlVariables.gObjUserInfo);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString(), value);
	}

	public static bool CanUserViewThisForm(string enumFromName, ref bool IsForm, string UserType = "")
	{
		if ((Operators.CompareString(UserType, "", TextCompare: false) != 0) & (Operators.CompareString(UserType, string.Empty, TextCompare: false) != 0))
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString()], "[Form Name] ='" + enumFromName + "' and [Control Name] ='View' ");
			if (filterDataFromDataTable.Count > 0)
			{
				if (string.IsNullOrEmpty(Strings.Trim(Strings.Replace(filterDataFromDataTable[0]["Visible At"].ToString(), "\t", ""))))
				{
					return true;
				}
				if (Operators.CompareString(Strings.Trim(Strings.Replace(filterDataFromDataTable[0]["Visible At"].ToString(), "\t", "")).ToUpper(), UserType.ToUpper(), TextCompare: false) == 0)
				{
					return true;
				}
				if (Operators.CompareString(Strings.Trim(Strings.Replace(filterDataFromDataTable[0]["Visible At"].ToString(), "\t", "")).ToUpper(), "BOTH", TextCompare: false) == 0)
				{
					return true;
				}
				return false;
			}
			return true;
		}
		DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString()], "[Form Name] ='" + enumFromName + "' and [Control Name] ='View' ");
		if (filterDataFromDataTable2.Count > 0)
		{
			if (Operators.CompareString(filterDataFromDataTable2[0]["Form Category"].ToString().Split('>')[0].Trim(), "Reports", TextCompare: false) == 0)
			{
				IsForm = false;
			}
			else
			{
				IsForm = true;
			}
			return true;
		}
		return false;
	}

	public static NameValueCollection GetFormSecurityControls(string strFromName)
	{
		checked
		{
			try
			{
				NameValueCollection nameValueCollection = new NameValueCollection();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString()], "[Form Name] ='" + strFromName + "'");
				if (filterDataFromDataTable.Count > 0)
				{
					int num = filterDataFromDataTable.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						nameValueCollection.Add(filterDataFromDataTable[num2]["Control Name"].ToString(), filterDataFromDataTable[num2]["Control Caption"].ToString());
						num2++;
					}
					return nameValueCollection;
				}
				return nameValueCollection;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public static void SetStripMenuDropdown(ToolStripMenuItem objMenuItem, string formID, DataView dtRights)
	{
		try
		{
			foreach (object dropDownItem in objMenuItem.DropDownItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(dropDownItem);
				if (!(objectValue is ToolStripDropDownItem))
				{
					continue;
				}
				NewLateBinding.LateSet(objectValue, null, "Font", new object[1] { ModUtlVariables.gobjDefaultFontSettingForMenu }, null, null);
				DataRow[] array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("[Form ID] = " + Conversions.ToString(9999), " AND [Control Type] = 'Menu'  AND [Control Name] = '"), NewLateBinding.LateGet(objectValue, null, "Name", new object[0], null, null, null)), "' ")));
				if (array != null && array.Length > 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow in array2)
					{
						if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue, null, "Name", new object[0], null, null, null), dataRow["Control Name"], TextCompare: false))
						{
							NewLateBinding.LateSet(objectValue, null, "Text", new object[1] { dataRow[global::Utility.Utility.gstrSystemLanguage].ToString() }, null, null);
						}
					}
				}
				Write_Lang_Script(Conversions.ToString(NewLateBinding.LateGet(objectValue, null, "name", new object[0], null, null, null)), Conversions.ToString(NewLateBinding.LateGet(objectValue, null, "text", new object[0], null, null, null)));
				try
				{
					ToolStripItem toolStripItem = (ToolStripItem)objectValue;
					if ((toolStripItem.Tag != null && Operators.CompareString(toolStripItem.Tag.ToString().Trim(), string.Empty, TextCompare: false) != 0) ? true : false)
					{
						dtRights.RowFilter = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Form Name] = '", toolStripItem.Tag), "' and [Control Name] = 'View'"));
						if (dtRights.Count == 0)
						{
							if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RightBasedMenuHiding").ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								toolStripItem.Visible = false;
							}
							else
							{
								toolStripItem.Enabled = false;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "HasDropDownItems", new object[0], null, null, null)))
				{
					SetStripMenuDropdown((ToolStripMenuItem)objectValue, formID, dtRights);
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private static void Write_Lang_Script(string ControlName, string ControlValue)
	{
		if (ModUtlVariables.strMenuLangSQL == null)
		{
			ModUtlVariables.strMenuLangSQL = new StringBuilder();
		}
		ModUtlVariables.strMenuLangSQL.AppendLine("If not Exists(SELECT * FROM tblLanguageBasedControls WHERE ControlType='Menu' and ControlName='" + ControlName + "' ) \r\n  Begin \r\n  INSERT INTO [dbo].[tblLanguageBasedControls] ([FormID],[ControlType],[ControlName],[ENGL_US],[Urdu_PK],[Arabic_UAE]) \r\n  VALUES ('9999','Menu','" + ControlName + "',N'" + ControlValue + "','', '')");
		ModUtlVariables.strMenuLangSQL.AppendLine("End");
		ModUtlVariables.strMenuLangSQL.AppendLine("\r\n");
	}

	public static void ApplyStyleSheet(Control objCtrl, string FormID, string strCallingFrom = "Form")
	{
		checked
		{
			try
			{
				bool flag = default(bool);
				DataRow[] array = default(DataRow[]);
				DataRow dataRow;
				if (objCtrl is Form)
				{
					Form form = (Form)objCtrl;
					try
					{
						if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WL").ToLower(), "1", TextCompare: false) == 0)
						{
							form.ShowIcon = false;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (form.IsMdiContainer)
					{
						flag = true;
					}
					string text = Application.StartupPath + "\\Images\\Candela-Background-blur.jpg";
					if (File.Exists(text))
					{
						if ((Operators.CompareString(form.Name, "frmLogin", TextCompare: false) != 0) & !ModUtlVariables.gblnIsTrainingMode)
						{
							form.BackgroundImage = Image.FromFile(text);
							form.BackgroundImageLayout = ImageLayout.Stretch;
						}
						else if ((Operators.CompareString(form.Name, "frmLogin", TextCompare: false) != 0) & ModUtlVariables.gblnIsTrainingMode)
						{
							form.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
						}
					}
					else if (Operators.CompareString(form.Name, "frmLogin", TextCompare: false) != 0)
					{
						form.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
					}
					if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
					{
						dtLangData = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = ( '" + FormID + "')").ToTable("LangData");
					}
					if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
					{
						form.RightToLeftLayout = true;
					}
					form.RightToLeft = ModUtlVariables.gEnumIsRightToLeft;
					if (dtLangData != null)
					{
						array = dtLangData.Select(" [Control Type] = 'FormTitle' AND [Control Name] = 'FormTitle'");
					}
					if (array != null && array.Length != 0)
					{
						DataRow[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							dataRow = array2[i];
							form.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
						}
					}
				}
				dataRow = null;
				array = null;
				foreach (Control control in objCtrl.Controls)
				{
					if (control.HasChildren)
					{
						if (control is TabControl)
						{
							TabControl tabControl = (TabControl)control;
							tabControl.Font = ModUtlVariables.gobjDefaultFontSettingForTabs;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								tabControl.Left = tabControl.Parent.Size.Width - (tabControl.Left + tabControl.Width);
								tabControl.RightToLeft = RightToLeft.Yes;
								tabControl.RightToLeftLayout = true;
							}
							if (dtLangData != null)
							{
								array = dtLangData.Select(" [Control Type] = 'Tab' AND [Control Name] like '" + tabControl.Name + "%'");
							}
							if (array != null && array.Length > 0)
							{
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
									foreach (TabPage tabPage in tabControl.TabPages)
									{
										DataRow[] array3 = array;
										for (int j = 0; j < array3.Length; j++)
										{
											dataRow = array3[j];
											string[] array4 = dataRow["Control Name"].ToString().Split('.');
											if (Operators.CompareString(tabPage.Name, array4[1], TextCompare: false) == 0)
											{
												tabPage.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
												tabPage.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
												break;
											}
										}
									}
									num2++;
								}
							}
							tabControl.SizeMode = TabSizeMode.FillToRight;
							dataRow = null;
							array = null;
						}
						else if (control is uiCtrlGridBar)
						{
							uiCtrlGridBar uiCtrlGridBar2 = (uiCtrlGridBar)control;
							bool result = false;
							string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
							try
							{
								bool.TryParse(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Candela Basic"), "f"), out result);
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
							if ((Operators.CompareString(left, "1", TextCompare: false) == 0) & result)
							{
								uiCtrlGridBar2.btnEmail.Enabled = false;
								uiCtrlGridBar2.btnSaveLayout.Enabled = false;
							}
							if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
							{
								array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Control Type] = 'DataDictionary' AND [Control Name] in('lblGridTtile', 'btnGridControlCSV', 'btnSaveLayout', 'btnApplyGridFormatting')");
							}
							if (array != null && array.Length != 0)
							{
								DataRow[] array5 = array;
								for (int k = 0; k < array5.Length; k++)
								{
									dataRow = array5[k];
									if (Operators.CompareString(strCallingFrom, "Form", TextCompare: false) == 0)
									{
										uiCtrlGridBar2.btnSaveLayout.Visible = false;
									}
									if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "lblGridTtile", TextCompare: false))
									{
										uiCtrlGridBar2.lblGridTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
									}
									else if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "btnSaveLayout", TextCompare: false))
									{
										ModUtlVariables.gObjToolTip.SetToolTip(uiCtrlGridBar2.btnSaveLayout, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
									}
									else if (Operators.ConditionalCompareObjectEqual(dataRow["Control Name"], "btnApplyGridFormatting", TextCompare: false))
									{
										ModUtlVariables.gObjToolTip.SetToolTip(uiCtrlGridBar2.btnApplyGridFormatting, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
									}
									else
									{
										ModUtlVariables.gObjToolTip.SetToolTip(uiCtrlGridBar2.btnCSV, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
									}
								}
							}
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlGridBar2.Left = uiCtrlGridBar2.Parent.Size.Width - (uiCtrlGridBar2.Left + uiCtrlGridBar2.Width);
								uiCtrlGridBar2.RightToLeft = RightToLeft.Yes;
							}
							dataRow = null;
							array = null;
						}
						else if (control is uiListControl)
						{
							uiListControl uiListControl2 = (uiListControl)control;
							if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
							{
								array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("([Form Name] IN ( '" + FormID.ToString() + "') OR [Form ID] = " + Conversions.ToString(9999) + ") AND [Control Name] like '" + uiListControl2.Name + "%'");
							}
							if (array != null && array.Length != 0)
							{
								int num5 = array.Length - 1;
								int num6 = 0;
								while (true)
								{
									int num7 = num6;
									int num4 = num5;
									if (num7 > num4)
									{
										break;
									}
									DataRow[] array6 = array;
									for (int l = 0; l < array6.Length; l++)
									{
										dataRow = array6[l];
										string[] array7 = dataRow["Control Name"].ToString().Split('.');
										if (Operators.CompareString(uiListControl2.lblHeading.Name, array7[1], TextCompare: false) == 0)
										{
											uiListControl2.HeadingText = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
											break;
										}
									}
									num6++;
								}
							}
							uiListControl2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiListControl2.RightToLeft = RightToLeft.Yes;
								uiListControl2.Left = uiListControl2.Parent.Size.Width - (uiListControl2.Left + uiListControl2.Width);
							}
							dataRow = null;
							array = null;
						}
						else if (control is uiCtrlGLAccount)
						{
							uiCtrlGLAccount uiCtrlGLAccount2 = (uiCtrlGLAccount)control;
							uiCtrlGLAccount2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlGLAccount2.RightToLeft = RightToLeft.Yes;
								uiCtrlGLAccount2.Left = uiCtrlGLAccount2.Parent.Size.Width - (uiCtrlGLAccount2.Left + uiCtrlGLAccount2.Width);
							}
						}
						else if (control is uiCtrlAddSupplier)
						{
							uiCtrlAddSupplier uiCtrlAddSupplier2 = (uiCtrlAddSupplier)control;
							uiCtrlAddSupplier2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlAddSupplier2.RightToLeft = RightToLeft.Yes;
								uiCtrlAddSupplier2.Left = uiCtrlAddSupplier2.Parent.Size.Width - (uiCtrlAddSupplier2.Left + uiCtrlAddSupplier2.Width);
							}
						}
						else if (control is uiCtrlCustomerCode)
						{
							uiCtrlCustomerCode uiCtrlCustomerCode2 = (uiCtrlCustomerCode)control;
							uiCtrlCustomerCode2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlCustomerCode2.RightToLeft = RightToLeft.Yes;
								uiCtrlCustomerCode2.Left = uiCtrlCustomerCode2.Parent.Size.Width - (uiCtrlCustomerCode2.Left + uiCtrlCustomerCode2.Width);
							}
						}
						else if (control is uiCtrlEmployeeCode)
						{
							uiCtrlEmployeeCode uiCtrlEmployeeCode2 = (uiCtrlEmployeeCode)control;
							uiCtrlEmployeeCode2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlEmployeeCode2.RightToLeft = RightToLeft.Yes;
								uiCtrlEmployeeCode2.Left = uiCtrlEmployeeCode2.Parent.Size.Width - (uiCtrlEmployeeCode2.Left + uiCtrlEmployeeCode2.Width);
							}
						}
						else if (control is uiCtrlProductCode)
						{
							uiCtrlProductCode uiCtrlProductCode2 = (uiCtrlProductCode)control;
							uiCtrlProductCode2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlProductCode2.RightToLeft = RightToLeft.Yes;
								uiCtrlProductCode2.Left = uiCtrlProductCode2.Parent.Size.Width - (uiCtrlProductCode2.Left + uiCtrlProductCode2.Width);
							}
						}
						else if (control is uiCtrlReportTemplate)
						{
							uiCtrlReportTemplate uiCtrlReportTemplate2 = (uiCtrlReportTemplate)control;
							uiCtrlReportTemplate2.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								uiCtrlReportTemplate2.RightToLeft = RightToLeft.Yes;
							}
							if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
							{
								array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Control Name] like '" + uiCtrlReportTemplate2.Name + "%'");
							}
							if (array != null && array.Length != 0)
							{
								int num8 = array.Length - 1;
								int num9 = 0;
								while (true)
								{
									int num10 = num9;
									int num4 = num8;
									if (num10 <= num4)
									{
										DataRow[] array8 = array;
										for (int m = 0; m < array8.Length; m++)
										{
											dataRow = array8[m];
											ModUtlVariables.gObjToolTip.SetToolTip(uiCtrlReportTemplate2.btnManageTemplate, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
										}
										num9++;
										continue;
									}
									break;
								}
							}
						}
						else if (control is SplitContainer)
						{
							SplitContainer splitContainer = (SplitContainer)control;
							splitContainer.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								splitContainer.RightToLeft = RightToLeft.Yes;
								splitContainer.Left = splitContainer.Parent.Size.Width - (splitContainer.Left + splitContainer.Width);
							}
							Brush brush = new LinearGradientBrush(control.Bounds, Color.FromArgb(80, 133, 187), Color.FromArgb(53, 106, 160), LinearGradientMode.Vertical);
							control.CreateGraphics().FillRectangle(brush, control.Bounds);
						}
						else if (control is SplitterPanel)
						{
							SplitterPanel splitterPanel = (SplitterPanel)control;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								splitterPanel.Left = splitterPanel.Parent.Size.Width - (splitterPanel.Left + control.Width);
								splitterPanel.RightToLeft = RightToLeft.Yes;
							}
							Brush brush = new LinearGradientBrush(splitterPanel.Bounds, Color.FromArgb(80, 133, 187), Color.FromArgb(53, 106, 160), LinearGradientMode.Vertical);
							splitterPanel.CreateGraphics().FillRectangle(brush, splitterPanel.Bounds);
						}
						else if (control is FlowLayoutPanel)
						{
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								control.Left = control.Parent.Size.Width - (control.Left + control.Width);
								control.RightToLeft = RightToLeft.Yes;
							}
							Brush brush = new LinearGradientBrush(control.Bounds, Color.FromArgb(80, 133, 187), Color.FromArgb(53, 106, 160), LinearGradientMode.Vertical);
							control.CreateGraphics().FillRectangle(brush, control.Bounds);
						}
						else if (control is PictureBox)
						{
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								control.RightToLeft = RightToLeft.Yes;
								control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							}
						}
						else if (control is Panel)
						{
							control.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								control.RightToLeft = RightToLeft.Yes;
								control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							}
						}
						else if (control is GroupBox)
						{
							control.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							control.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								control.RightToLeft = RightToLeft.Yes;
								control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							}
							if (dtLangData != null)
							{
								array = dtLangData.Select(" [Control Type] = 'GroupBox' AND [Control Name] = '" + control.Name + "'");
							}
							if (array != null && array.Length > 0)
							{
								DataRow[] array9 = array;
								for (int n = 0; n < array9.Length; n++)
								{
									dataRow = array9[n];
									control.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
								}
							}
							dataRow = null;
							array = null;
						}
						else if (control is Panel)
						{
							control.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
							if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
							{
								control.RightToLeft = RightToLeft.Yes;
								control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							}
						}
						ApplyStyleSheet(control, FormID, Conversions.ToString(Interaction.IIf(Operators.CompareString(strCallingFrom, "Form", TextCompare: false) == 0, "Form", "Report")));
					}
					if (control is TextBox)
					{
						control.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							control.RightToLeft = RightToLeft.Yes;
						}
						TextBox textBox = (TextBox)control;
						if (textBox.Multiline)
						{
							textBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
						}
						if (control.Tag != null)
						{
							if (Operators.CompareString(control.Tag.ToString(), "IsRequired", TextCompare: false) == 0)
							{
								control.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
							}
							else if (Operators.CompareString(control.Tag.ToString(), "ReadOnly", TextCompare: false) == 0)
							{
								control.BackColor = ModUtlVariables.gobjDisabledFieldtBKColor;
								((TextBox)control).ReadOnly = true;
								((TextBox)control).TabStop = false;
							}
						}
					}
					else if (control is uiCtrlScreenLock)
					{
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
						}
					}
					else if (control is MaskedTextBox)
					{
						control.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
							control.RightToLeft = RightToLeft.Yes;
						}
						if (control.Tag != null && Operators.ConditionalCompareObjectEqual(control.Tag, "IsRequired", TextCompare: false))
						{
							control.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
					else if (control is Label)
					{
						Label label = (Label)control;
						if ((Operators.CompareString(strCallingFrom, "Form", TextCompare: false) == 0 && Operators.CompareString(label.AccessibleDescription, "Title", TextCompare: false) != 0) ? true : false)
						{
							label.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
						}
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							label.Left = label.Parent.Size.Width - (label.Left + label.Width);
							label.RightToLeft = RightToLeft.Yes;
						}
						if (dtLangData != null)
						{
							array = dtLangData.Select(" [Control Type] = 'Label' AND [Control Name] = '" + label.Name + "'");
						}
						if (array != null && array.Length > 0)
						{
							DataRow[] array10 = array;
							for (int num11 = 0; num11 < array10.Length; num11++)
							{
								dataRow = array10[num11];
								label.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
							}
						}
						dataRow = null;
						array = null;
					}
					else if (control is ComboBox)
					{
						ComboBox comboBox = (ComboBox)control;
						comboBox.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						comboBox.RightToLeft = ModUtlVariables.gEnumIsRightToLeft;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							comboBox.Left = comboBox.Parent.Size.Width - (comboBox.Left + comboBox.Width);
							comboBox.RightToLeft = RightToLeft.Yes;
						}
						if (comboBox.Tag != null && Operators.ConditionalCompareObjectEqual(comboBox.Tag, "IsRequired", TextCompare: false))
						{
							comboBox.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
					else if (control is NumericUpDown)
					{
						NumericUpDown numericUpDown = (NumericUpDown)control;
						numericUpDown.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						numericUpDown.RightToLeft = ModUtlVariables.gEnumIsRightToLeft;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							numericUpDown.Left = numericUpDown.Parent.Size.Width - (numericUpDown.Left + numericUpDown.Width);
							numericUpDown.RightToLeft = RightToLeft.Yes;
						}
						if (numericUpDown.Tag != null && Operators.ConditionalCompareObjectEqual(numericUpDown.Tag, "IsRequired", TextCompare: false))
						{
							numericUpDown.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
					else if (control is MultiColumnCombo)
					{
						MultiColumnCombo multiColumnCombo = (MultiColumnCombo)control;
						multiColumnCombo.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						multiColumnCombo.RightToLeft = ModUtlVariables.gEnumIsRightToLeft;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							multiColumnCombo.Left = multiColumnCombo.Parent.Size.Width - (multiColumnCombo.Left + multiColumnCombo.Width);
							multiColumnCombo.RightToLeft = RightToLeft.Yes;
						}
						if (multiColumnCombo.Tag != null && Operators.ConditionalCompareObjectEqual(multiColumnCombo.Tag, "IsRequired", TextCompare: false))
						{
							multiColumnCombo.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
					else if (control is GridEX)
					{
						GridEX gridEX = (GridEX)control;
						if (ModUtlVariables.gblnIsTrainingMode)
						{
							if (File.Exists(Application.StartupPath + "\\Images\\bg_training_mode.png"))
							{
								gridEX.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\bg_training_mode.png");
								gridEX.BackgroundImageDrawMode = BackgroundImageDrawMode.Tile;
							}
							gridEX.DefaultAlphaLevel = 125;
							gridEX.DefaultAlphaMode = AlphaMode.UseAlpha;
						}
						gridEX.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						gridEX.TotalRow = InheritableBoolean.True;
						gridEX.AlternatingColors = true;
						gridEX.RecordNavigator = true;
						gridEX.AllowRemoveColumns = InheritableBoolean.True;
						gridEX.VisualStyle = VisualStyle.Office2003;
						gridEX.AlternatingRowFormatStyle.BackColor = Color.FromArgb(225, 236, 252);
						gridEX.GroupTotals = GroupTotals.Always;
						gridEX.VisualStyle = VisualStyle.Office2007;
						gridEX.TotalRowPosition = TotalRowPosition.BottomFixed;
						gridEX.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
						gridEX.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
						gridEX.DefaultFilterRowComparison = FilterConditionOperator.Contains;
						if (Operators.CompareString(strCallingFrom, "Form", TextCompare: false) != 0)
						{
							gridEX.GroupByBoxVisible = true;
							gridEX.GroupTotals = GroupTotals.Always;
							gridEX.HideColumnsWhenGrouped = InheritableBoolean.True;
							gridEX.FilterMode = FilterMode.Automatic;
							gridEX.FilterRowInfoText = "Search here....";
						}
						if (Operators.ConditionalCompareObjectNotEqual(gridEX.Tag, "NotSearchScreen", TextCompare: false))
						{
							gridEX.FilterMode = FilterMode.Automatic;
							gridEX.FilterRowInfoText = "Search here....";
						}
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							gridEX.Left = gridEX.Parent.Size.Width - (gridEX.Left + gridEX.Width);
							gridEX.RightToLeft = RightToLeft.Yes;
						}
					}
					else if (control is DateTimePicker)
					{
						DateTimePicker dateTimePicker = (DateTimePicker)control;
						dateTimePicker.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						dateTimePicker.KeyDown += Dtp_KeyDown;
						if (dateTimePicker.Format == DateTimePickerFormat.Time)
						{
							dateTimePicker.Format = DateTimePickerFormat.Custom;
							dateTimePicker.CustomFormat = "hh:mm:ss tt";
						}
						else if (dateTimePicker.Format == DateTimePickerFormat.Long)
						{
							dateTimePicker.Format = DateTimePickerFormat.Custom;
							dateTimePicker.CustomFormat = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
						}
						else if (dateTimePicker.Format == DateTimePickerFormat.Short)
						{
							dateTimePicker.Format = DateTimePickerFormat.Custom;
							dateTimePicker.CustomFormat = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
						}
						else if (dateTimePicker.Format != DateTimePickerFormat.Custom)
						{
							dateTimePicker.Format = DateTimePickerFormat.Custom;
							dateTimePicker.CustomFormat = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
						}
						else if (dateTimePicker.CustomFormat == null)
						{
							dateTimePicker.CustomFormat = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
						}
						else if ((dateTimePicker.Format != DateTimePickerFormat.Custom || !dateTimePicker.CustomFormat.Contains("hh tt")) && 0 == 0)
						{
							if ((dateTimePicker.Format == DateTimePickerFormat.Custom && !dateTimePicker.CustomFormat.Contains("hh:mm")) ? true : false)
							{
								dateTimePicker.CustomFormat = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
							}
							else if ((dateTimePicker.Format == DateTimePickerFormat.Custom && dateTimePicker.CustomFormat.Contains("hh:mm tt") && dateTimePicker.CustomFormat.Contains("dd")) ? true : false)
							{
								dateTimePicker.CustomFormat = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
							}
							else if ((dateTimePicker.Format == DateTimePickerFormat.Custom && dateTimePicker.CustomFormat.Contains("hh:mm:ss tt") && dateTimePicker.CustomFormat.Contains("dd")) ? true : false)
							{
								dateTimePicker.CustomFormat = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
							}
							else if ((dateTimePicker.Format == DateTimePickerFormat.Custom && dateTimePicker.CustomFormat.Contains("hh:mm:ss") && dateTimePicker.CustomFormat.Contains("dd")) ? true : false)
							{
								dateTimePicker.CustomFormat = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
							}
						}
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							dateTimePicker.Left = dateTimePicker.Parent.Size.Width - (dateTimePicker.Left + dateTimePicker.Width);
						}
						if (dateTimePicker.Tag != null && Operators.ConditionalCompareObjectEqual(dateTimePicker.Tag, "IsRequired", TextCompare: false))
						{
							dateTimePicker.CalendarMonthBackground = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
						if (Operators.CompareString(strCallingFrom.ToUpper(), "FORM", TextCompare: false) == 0)
						{
							continue;
						}
						try
						{
							int result2 = 0;
							int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result2);
							if (result2 > 0)
							{
								NameValueCollection formSecurityControls = GetFormSecurityControls("frmDefSecurityUser");
								if (formSecurityControls["DataViewLimitation"] != null)
								{
									dateTimePicker.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(result2 * -1);
								}
							}
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							ProjectData.ClearProjectError();
						}
					}
					else if (control is ListBox)
					{
						ListBox listBox = (ListBox)control;
						listBox.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							listBox.Left = listBox.Parent.Size.Width - (listBox.Left + listBox.Width);
							listBox.RightToLeft = RightToLeft.Yes;
						}
						if (listBox.Tag != null && Operators.ConditionalCompareObjectEqual(listBox.Tag, "IsRequired", TextCompare: false))
						{
							listBox.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
					else if (control is CheckBox)
					{
						CheckBox checkBox = (CheckBox)control;
						checkBox.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							checkBox.Left = checkBox.Parent.Size.Width - (checkBox.Left + checkBox.Width);
							checkBox.RightToLeft = RightToLeft.Yes;
						}
						if (checkBox.Tag != null && Operators.ConditionalCompareObjectEqual(checkBox.Tag, "IsRequired", TextCompare: false))
						{
							checkBox.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
						if (dtLangData != null)
						{
							array = dtLangData.Select(" [Control Type] = 'CheckBox' AND [Control Name] = '" + checkBox.Name + "'");
						}
						if (array != null && array.Length > 0)
						{
							DataRow[] array11 = array;
							for (int num12 = 0; num12 < array11.Length; num12++)
							{
								dataRow = array11[num12];
								checkBox.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
							}
						}
						dataRow = null;
						array = null;
					}
					else if (control is Button)
					{
						Button button = (Button)control;
						if ((Operators.CompareString(button.Name, "btnFirst", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnPrevious", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnNext", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnLast", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnNew", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnSave", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnUpdate", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnDelete", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnCancel", TextCompare: false) == 0) | (Operators.CompareString(button.Name, "btnExit", TextCompare: false) == 0))
						{
							button.FlatStyle = FlatStyle.Flat;
							button.FlatAppearance.BorderSize = 0;
							button.FlatAppearance.MouseDownBackColor = Color.Transparent;
							button.FlatAppearance.MouseOverBackColor = Color.Transparent;
							button.BackColor = Color.Transparent;
							button.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
							btnFirst_MouseLeave(button, null);
							button.MouseEnter += btnFirst_MouseEnter;
							button.MouseDown += btnFirst_MouseDown;
							button.MouseUp += btnFirst_MouseUp;
							button.MouseLeave += btnFirst_MouseLeave;
						}
						if (!(button.Parent is uiCtrlGridBar))
						{
							button.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
							Brush brush = new LinearGradientBrush(button.Bounds, Color.FromArgb(18, 95, 199), Color.FromArgb(175, 200, 245), LinearGradientMode.Vertical);
							button.CreateGraphics().FillRectangle(brush, button.Bounds);
							button.BackColor = Color.FromArgb(255, 201, 222, 250);
						}
						if (dtLangData != null)
						{
							array = dtLangData.Select(" [Control Name] = '" + button.Name + "'");
						}
						if (array != null && array.Length > 0)
						{
							if (Conversions.ToBoolean(Operators.OrObject(button.Tag == null, Operators.CompareObjectEqual(button.Tag, string.Empty, TextCompare: false))))
							{
								DataRow[] array12 = array;
								for (int num13 = 0; num13 < array12.Length; num13++)
								{
									dataRow = array12[num13];
									button.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
								}
							}
							ModUtlVariables.gObjToolTip.AutoPopDelay = 5000;
							ModUtlVariables.gObjToolTip.InitialDelay = 1000;
							ModUtlVariables.gObjToolTip.ReshowDelay = 500;
							ModUtlVariables.gObjToolTip.ShowAlways = true;
							DataRow[] array13 = array;
							for (int num14 = 0; num14 < array13.Length; num14++)
							{
								dataRow = array13[num14];
								ModUtlVariables.gObjToolTip.SetToolTip(button, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
							}
						}
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							button.Left = button.Parent.Size.Width - (button.Left + button.Width);
							button.RightToLeft = RightToLeft.Yes;
						}
						dataRow = null;
						array = null;
					}
					else if (control is PictureBox)
					{
						PictureBox pictureBox = (PictureBox)control;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							pictureBox.Left = pictureBox.Parent.Size.Width - (pictureBox.Left + pictureBox.Width);
							pictureBox.RightToLeft = RightToLeft.Yes;
						}
					}
					else if (control is RadioButton)
					{
						RadioButton radioButton = (RadioButton)control;
						radioButton.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							radioButton.Left = radioButton.Parent.Size.Width - (radioButton.Left + radioButton.Width);
							radioButton.RightToLeft = RightToLeft.Yes;
						}
						if (dtLangData != null)
						{
							array = dtLangData.Select(" [Control Type] = 'RadioButton' AND [Control Name] = '" + radioButton.Name + "'");
						}
						if (array != null && array.Length > 0)
						{
							DataRow[] array14 = array;
							for (int num15 = 0; num15 < array14.Length; num15++)
							{
								dataRow = array14[num15];
								radioButton.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
							}
						}
						dataRow = null;
						array = null;
					}
					else if ((control is ToolStrip && !flag) ? true : false)
					{
						ToolStrip toolStrip = (ToolStrip)control;
						try
						{
							foreach (ToolStripSplitButton item in toolStrip.Items)
							{
								foreach (ToolStripMenuItem dropDownItem in item.DropDownItems)
								{
									dropDownItem.Font = ModUtlVariables.gobjDefaultFontSettingForMenu;
									if (dtLangData != null)
									{
										array = dtLangData.Select(" [Control Type] = 'CommandButtonToolTip'  AND [Control Name] = '" + dropDownItem.Name + "'");
									}
									if (array == null || array.Length <= 0)
									{
										continue;
									}
									DataRow[] array15 = array;
									for (int num16 = 0; num16 < array15.Length; num16++)
									{
										dataRow = array15[num16];
										if (Operators.ConditionalCompareObjectEqual(dropDownItem.Name, dataRow["Control Name"], TextCompare: false))
										{
											dropDownItem.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
										}
									}
								}
								dataRow = null;
								array = null;
							}
						}
						catch (Exception ex7)
						{
							ProjectData.SetProjectError(ex7);
							Exception ex8 = ex7;
							ProjectData.ClearProjectError();
						}
					}
					else if (control is MenuStrip)
					{
						MenuStrip menuStrip = (MenuStrip)control;
						DataView defaultView = new SecurityUserDAL().GetUserFormRights(ModUtlVariables.gObjUserInfo.UserID).Copy().DefaultView;
						foreach (ToolStripMenuItem item2 in menuStrip.Items)
						{
							item2.Font = ModUtlVariables.gobjDefaultFontSettingForMenu;
							if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
							{
								array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Form ID] = " + Conversions.ToString(9999) + " AND [Control Type] = 'Menu'  AND [Control Name] = '" + item2.Name + "' ");
							}
							if (array != null && array.Length > 0)
							{
								DataRow[] array16 = array;
								for (int num17 = 0; num17 < array16.Length; num17++)
								{
									dataRow = array16[num17];
									if (Operators.ConditionalCompareObjectEqual(item2.Name, dataRow["Control Name"], TextCompare: false))
									{
										item2.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
									}
								}
							}
							SetStripMenuDropdown(item2, FormID.ToString(), defaultView);
						}
						dataRow = null;
						array = null;
					}
					else
					{
						if (!(control is uiCtrlReportCriteria))
						{
							continue;
						}
						uiCtrlReportCriteria uiCtrlReportCriteria2 = (uiCtrlReportCriteria)control;
						if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()] != null)
						{
							array = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()]).Select("[Form ID] = " + Conversions.ToString(9999) + " AND [Control Type] = 'uiCtrlReportCriteria'  AND [Control Name] in('" + uiCtrlReportCriteria2.btnRemove.Name + "', '" + uiCtrlReportCriteria2.tabpgSelectedProducts.Name + "') ");
						}
						if (array == null || array.Length <= 0)
						{
							continue;
						}
						DataRow[] array17 = array;
						for (int num18 = 0; num18 < array17.Length; num18++)
						{
							dataRow = array17[num18];
							if (Operators.ConditionalCompareObjectEqual(uiCtrlReportCriteria2.btnRemove.Name, dataRow["Control Name"], TextCompare: false))
							{
								ModUtlVariables.gObjToolTip.SetToolTip(uiCtrlReportCriteria2.btnRemove, Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage]))));
							}
							else if (Operators.ConditionalCompareObjectEqual(uiCtrlReportCriteria2.tabpgSelectedProducts.Name, dataRow["Control Name"], TextCompare: false))
							{
								uiCtrlReportCriteria2.tabpgSelectedProducts.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])), "", RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])));
							}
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

	public static void ApplyRTL(Control objCtrl)
	{
		checked
		{
			try
			{
				foreach (Control control in objCtrl.Controls)
				{
					if (control.HasChildren)
					{
						if (control is GroupBox)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
						}
						else if (control is Panel)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
						}
						else if (control is FlowLayoutPanel)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
						}
						else if (control is SplitContainer)
						{
							SplitContainer splitContainer = (SplitContainer)control;
							splitContainer.Left = splitContainer.Parent.Size.Width - (splitContainer.Left + splitContainer.Width);
						}
						else if (control is SplitterPanel)
						{
							SplitterPanel splitterPanel = (SplitterPanel)control;
							splitterPanel.Left = splitterPanel.Parent.Size.Width - (splitterPanel.Left + control.Width);
						}
						ApplyRTL(control);
					}
					if (control is PictureBox)
					{
						control.Left = control.Parent.Size.Width - (control.Left + control.Width);
					}
					else if (control is Button)
					{
						Button button = (Button)control;
						button.Left = button.Parent.Size.Width - (button.Left + button.Width);
					}
					if (control is uiCtrlGridBar)
					{
						uiCtrlGridBar uiCtrlGridBar2 = (uiCtrlGridBar)control;
						uiCtrlGridBar2.Left = uiCtrlGridBar2.Parent.Size.Width - (uiCtrlGridBar2.Left + uiCtrlGridBar2.Width);
					}
					else if (control is uiListControl)
					{
						uiListControl uiListControl2 = (uiListControl)control;
						uiListControl2.Left = uiListControl2.Parent.Size.Width - (uiListControl2.Left + uiListControl2.Width);
					}
					else if (control is uiCtrlGLAccount)
					{
						uiCtrlGLAccount uiCtrlGLAccount2 = (uiCtrlGLAccount)control;
						uiCtrlGLAccount2.Left = uiCtrlGLAccount2.Parent.Size.Width - (uiCtrlGLAccount2.Left + uiCtrlGLAccount2.Width);
					}
					else if (control is uiCtrlAddSupplier)
					{
						uiCtrlAddSupplier uiCtrlAddSupplier2 = (uiCtrlAddSupplier)control;
						uiCtrlAddSupplier2.Left = uiCtrlAddSupplier2.Parent.Size.Width - (uiCtrlAddSupplier2.Left + uiCtrlAddSupplier2.Width);
					}
					else if (control is uiCtrlCustomerCode)
					{
						uiCtrlCustomerCode uiCtrlCustomerCode2 = (uiCtrlCustomerCode)control;
						uiCtrlCustomerCode2.Left = uiCtrlCustomerCode2.Parent.Size.Width - (uiCtrlCustomerCode2.Left + uiCtrlCustomerCode2.Width);
					}
					else if (control is uiCtrlEmployeeCode)
					{
						uiCtrlEmployeeCode uiCtrlEmployeeCode2 = (uiCtrlEmployeeCode)control;
						uiCtrlEmployeeCode2.Left = uiCtrlEmployeeCode2.Parent.Size.Width - (uiCtrlEmployeeCode2.Left + uiCtrlEmployeeCode2.Width);
					}
					else if (control is uiCtrlProductCode)
					{
						uiCtrlProductCode uiCtrlProductCode2 = (uiCtrlProductCode)control;
						uiCtrlProductCode2.Left = uiCtrlProductCode2.Parent.Size.Width - (uiCtrlProductCode2.Left + uiCtrlProductCode2.Width);
					}
					else if (control is uiCtrlReportTemplate)
					{
						uiCtrlReportTemplate uiCtrlReportTemplate2 = (uiCtrlReportTemplate)control;
						uiCtrlReportTemplate2.Left = uiCtrlReportTemplate2.Parent.Size.Width - (uiCtrlReportTemplate2.Left + uiCtrlReportTemplate2.Width);
					}
					else if (control is TextBox)
					{
						control.Left = control.Parent.Size.Width - (control.Left + control.Width);
					}
					else if (control is uiCtrlScreenLock)
					{
						if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
						{
							control.Left = control.Parent.Size.Width - (control.Left + control.Width);
						}
					}
					else if (control is MaskedTextBox)
					{
						control.Left = control.Parent.Size.Width - (control.Left + control.Width);
					}
					else if (control is Label)
					{
						Label label = (Label)control;
						label.Left = label.Parent.Size.Width - (label.Left + label.Width);
					}
					else if (control is LinkLabel)
					{
						control.Left = control.Parent.Size.Width - (control.Left + control.Width);
					}
					else if (control is ComboBox)
					{
						ComboBox comboBox = (ComboBox)control;
						comboBox.Left = comboBox.Parent.Size.Width - (comboBox.Left + comboBox.Width);
					}
					else if (control is NumericUpDown)
					{
						NumericUpDown numericUpDown = (NumericUpDown)control;
						numericUpDown.Left = numericUpDown.Parent.Size.Width - (numericUpDown.Left + numericUpDown.Width);
					}
					else if (control is MultiColumnCombo)
					{
						MultiColumnCombo multiColumnCombo = (MultiColumnCombo)control;
						multiColumnCombo.Left = multiColumnCombo.Parent.Size.Width - (multiColumnCombo.Left + multiColumnCombo.Width);
					}
					else if (control is GridEX)
					{
						GridEX gridEX = (GridEX)control;
						gridEX.Left = gridEX.Parent.Size.Width - (gridEX.Left + gridEX.Width);
					}
					else if (control is DateTimePicker)
					{
						DateTimePicker dateTimePicker = (DateTimePicker)control;
						dateTimePicker.Left = dateTimePicker.Parent.Size.Width - (dateTimePicker.Left + dateTimePicker.Width);
					}
					else if (control is ListBox)
					{
						ListBox listBox = (ListBox)control;
						listBox.Left = listBox.Parent.Size.Width - (listBox.Left + listBox.Width);
					}
					else if (control is CheckBox)
					{
						CheckBox checkBox = (CheckBox)control;
						checkBox.Left = checkBox.Parent.Size.Width - (checkBox.Left + checkBox.Width);
					}
					else if (control is RadioButton)
					{
						RadioButton radioButton = (RadioButton)control;
						radioButton.Left = radioButton.Parent.Size.Width - (radioButton.Left + radioButton.Width);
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
	}

	public static void Dtp_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F3)
		{
			((DateTimePicker)sender).Value = CBOCollectionDAL.GetServerDateTime();
		}
	}

	public static DialogResult ShowInformationMessage(string Message)
	{
		try
		{
			MessageBoxManager.OK = ModUtlVariables.MsgBox_OK;
			Application.DoEvents();
			MessageBoxManager.Register();
			Application.DoEvents();
			return MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	public static void ShowErrorMessage(string Message)
	{
		try
		{
			MessageBoxManager.OK = ModUtlVariables.MsgBox_OK;
			MessageBoxManager.Register();
			MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	public static void ShowValidationMessage(string Message)
	{
		try
		{
			MessageBoxManager.OK = ModUtlVariables.MsgBox_OK;
			MessageBoxManager.Register();
			MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	public static DialogResult ShowConfirmationMessage(string Message, MessageBoxDefaultButton DefaultButton)
	{
		try
		{
			MessageBoxManager.Yes = ModUtlVariables.MsgBox_Yes;
			MessageBoxManager.No = ModUtlVariables.MsgBox_No;
			MessageBoxManager.Register();
			return MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question, DefaultButton);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	public static DialogResult ShowConfirmationMessageForSericeChargesOnFineDinning(string Message, string Btn1Text, MessageBoxDefaultButton DefaultButton)
	{
		try
		{
			MessageBoxManager.Yes = Btn1Text;
			MessageBoxManager.No = "Cancel";
			MessageBoxManager.Register();
			return MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question, DefaultButton);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	public static DialogResult ShowRetryMessage(string Message, MessageBoxDefaultButton DefaultButton)
	{
		try
		{
			MessageBoxManager.Yes = "Yes";
			MessageBoxManager.No = "Retry";
			MessageBoxManager.Cancel = "Cancel";
			MessageBoxManager.Register();
			return MessageBox.Show(Message, ModUtlVariables.gstrMsgTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, DefaultButton);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			MessageBoxManager.Unregister();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public static void SetMyImageList()
	{
		ModUtlVariables.gobjMyImageListForOperationBar = new ImageList();
		ImageList gobjMyImageListForOperationBar = ModUtlVariables.gobjMyImageListForOperationBar;
		Size imageSize = new Size(32, 32);
		gobjMyImageListForOperationBar.ImageSize = imageSize;
		ModUtlVariables.gobjMyImageListForOperationBar.ColorDepth = ColorDepth.Depth32Bit;
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Excel", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Excel.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Print", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\print.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Cancel", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Cancel.ICO"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Save", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Save.ICO"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Update", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Update.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Delete", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Delete.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("New", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\New.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Exit", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Exit.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("First", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\First.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Next", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Next.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Previous", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Previous.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Last", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Last.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Help", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Help.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Add", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Plus.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Eexecute", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\execute.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Clear", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Clear.ico"));
		ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("OpenPopUP", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\OpenPopUP.ico"));
		try
		{
			ModUtlVariables.gobjMyImageListForOperationBar.Images.Add("Candela2", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Candela2.ico"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlVariables.gobjMyBigImageListForOperationBar = new ImageList();
		ImageList gobjMyBigImageListForOperationBar = ModUtlVariables.gobjMyBigImageListForOperationBar;
		imageSize = new Size(48, 48);
		gobjMyBigImageListForOperationBar.ImageSize = imageSize;
		ModUtlVariables.gobjMyBigImageListForOperationBar.ColorDepth = ColorDepth.Depth32Bit;
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("Print", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\print.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("first_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\first_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("next_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\next_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("previous_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\previous_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("last_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\last_down.ICO"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("new_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\new_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("save_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\save_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("edit_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\edit_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("delete_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\delete_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cancel_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cancel_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("Exit_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Exit_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cash_down", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cash_down.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("first_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\first_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("next_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\next_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("previous_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\previous_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("last_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\last_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("new_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\new_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("save_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\save_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("edit_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\edit_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("delete_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\delete_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cancel_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cancel_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("Exit_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Exit_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cash_over", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cash_over.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("first_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\first_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("next_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\next_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("previous_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\previous_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("last_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\last_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("new_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\new_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("save_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\save_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("edit_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\edit_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("delete_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\delete_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cancel_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cancel_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("Exit_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Exit_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cash_up", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cash_up.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("first", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\first.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("next", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\next.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("previous", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\previous.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("last", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\last.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("new", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\new.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("save", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\save.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("update", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Update.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("delete", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\delete.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("cancel_new", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\cancel_new.ico"));
		ModUtlVariables.gobjMyBigImageListForOperationBar.Images.Add("Exit", new Icon(MyProject.Application.Info.DirectoryPath.ToString() + "\\Images\\Exit.ico"));
	}

	public static void SetActiveLanguage(global::Utility.Utility.EnumLanguagConstants SelectedLang)
	{
		CultureInfo cultureInfo = default(CultureInfo);
		CultureInfo cultureInfo3 = default(CultureInfo);
		foreach (InputLanguage installedInputLanguage in InputLanguage.InstalledInputLanguages)
		{
			switch ((int)SelectedLang)
			{
			case 2:
				if (Operators.CompareString(installedInputLanguage.Culture.Name, "ur-PK", TextCompare: false) == 0)
				{
					InputLanguage.CurrentInputLanguage = installedInputLanguage;
					installedInputLanguage.Culture.DateTimeFormat.DateSeparator = "/";
					InputLanguage.CurrentInputLanguage.Culture.DateTimeFormat = installedInputLanguage.Culture.DateTimeFormat;
					InputLanguage.CurrentInputLanguage.Culture.NumberFormat = installedInputLanguage.Culture.NumberFormat;
					InputLanguage.CurrentInputLanguage.Culture.NumberFormat.NativeDigits = installedInputLanguage.Culture.NumberFormat.NativeDigits;
					string gstrInputLanguage = global::Utility.Utility.gstrInputLanguage;
					if (Operators.CompareString(gstrInputLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) == 0)
					{
						cultureInfo = new CultureInfo("en-US");
					}
					else if (Operators.CompareString(gstrInputLanguage, global::Utility.Utility.EnumLanguagConstants.URDU_PK.ToString(), TextCompare: false) == 0)
					{
						cultureInfo = new CultureInfo("ur-PK");
					}
					if (cultureInfo != null)
					{
						InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo);
					}
					ModUtlVariables.gobjDefaultFontSettingForLables = new Font(new FontFamily("Tahoma"), 8f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForInput = new Font(new FontFamily("Tahoma"), 8f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForMenu = new Font(new FontFamily("Tahoma"), 9f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForTabs = new Font(new FontFamily("Tahoma"), 10f, FontStyle.Bold);
					return;
				}
				break;
			case 1:
				if (Operators.CompareString(installedInputLanguage.Culture.Name, "en-US", TextCompare: false) == 0)
				{
					InputLanguage.CurrentInputLanguage = installedInputLanguage;
					InputLanguage.CurrentInputLanguage.Culture.DateTimeFormat = installedInputLanguage.Culture.DateTimeFormat;
					InputLanguage.CurrentInputLanguage.Culture.NumberFormat = installedInputLanguage.Culture.NumberFormat;
					InputLanguage.CurrentInputLanguage.Culture.NumberFormat.NativeDigits = installedInputLanguage.Culture.NumberFormat.NativeDigits;
					CultureInfo cultureInfo2 = new CultureInfo("en-US");
					cultureInfo2.DateTimeFormat.DateSeparator = "/";
					Thread.CurrentThread.CurrentUICulture = cultureInfo2;
					Thread.CurrentThread.CurrentCulture = cultureInfo2;
					ModUtlVariables.gobjDefaultFontSettingForLables = new Font(new FontFamily("Microsoft Sans Serif"), 8f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForInput = new Font(new FontFamily("Microsoft Sans Serif"), 8f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForMenu = new Font(new FontFamily("Microsoft Sans Serif"), 9f, FontStyle.Regular);
					ModUtlVariables.gobjDefaultFontSettingForTabs = new Font(new FontFamily("Microsoft Sans Serif"), 10f, FontStyle.Bold);
					string gstrInputLanguage2 = global::Utility.Utility.gstrInputLanguage;
					if (Operators.CompareString(gstrInputLanguage2, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) == 0)
					{
						cultureInfo3 = new CultureInfo("en-US");
					}
					else if (Operators.CompareString(gstrInputLanguage2, global::Utility.Utility.EnumLanguagConstants.URDU_PK.ToString(), TextCompare: false) == 0)
					{
						cultureInfo3 = new CultureInfo("ur-PK");
					}
					else if (Operators.CompareString(gstrInputLanguage2, global::Utility.Utility.EnumLanguagConstants.ARABIC_UAE.ToString(), TextCompare: false) == 0)
					{
						cultureInfo3 = new CultureInfo("ja-JP");
					}
					if (cultureInfo3 != null)
					{
						InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(cultureInfo3);
					}
					return;
				}
				break;
			case 3:
				if (Operators.CompareString(installedInputLanguage.Culture.Name, "ja-JP", TextCompare: false) != 0)
				{
					break;
				}
				InputLanguage.CurrentInputLanguage = installedInputLanguage;
				installedInputLanguage.Culture.DateTimeFormat.DateSeparator = "/";
				InputLanguage.CurrentInputLanguage.Culture.DateTimeFormat = installedInputLanguage.Culture.DateTimeFormat;
				InputLanguage.CurrentInputLanguage.Culture.NumberFormat = installedInputLanguage.Culture.NumberFormat;
				InputLanguage.CurrentInputLanguage.Culture.NumberFormat.NativeDigits = installedInputLanguage.Culture.NumberFormat.NativeDigits;
				try
				{
					if (ConfigurationManager.AppSettings["LabelFontSetting"] != null)
					{
						string[] array = ConfigurationManager.AppSettings["LabelFontSetting"].ToString().Split('/');
						ModUtlVariables.gobjDefaultFontSettingForLables = new Font(new FontFamily(array[0]), Conversions.ToInteger(array[1]), FontStyle.Regular);
					}
					else
					{
						ModUtlVariables.gobjDefaultFontSettingForLables = new Font(new FontFamily("Gill Sans MT Condensed"), 8f, FontStyle.Regular);
					}
					if (ConfigurationManager.AppSettings["InputFontSetting"] != null)
					{
						string[] array2 = ConfigurationManager.AppSettings["InputFontSetting"].ToString().Split('/');
						ModUtlVariables.gobjDefaultFontSettingForInput = new Font(new FontFamily(array2[0]), Conversions.ToInteger(array2[1]), FontStyle.Regular);
					}
					else
					{
						ModUtlVariables.gobjDefaultFontSettingForInput = new Font(new FontFamily("Gill Sans MT Condensed"), 8f, FontStyle.Regular);
					}
					if (ConfigurationManager.AppSettings["MenuFontSetting"] != null)
					{
						string[] array3 = ConfigurationManager.AppSettings["MenuFontSetting"].ToString().Split('/');
						ModUtlVariables.gobjDefaultFontSettingForMenu = new Font(new FontFamily(array3[0]), Conversions.ToInteger(array3[1]), FontStyle.Regular);
					}
					else
					{
						ModUtlVariables.gobjDefaultFontSettingForMenu = new Font(new FontFamily("Microsoft Sans Serif"), 9f, FontStyle.Regular);
					}
					if (ConfigurationManager.AppSettings["TabFontSetting"] != null)
					{
						string[] array4 = ConfigurationManager.AppSettings["TabFontSetting"].ToString().Split('/');
						ModUtlVariables.gobjDefaultFontSettingForTabs = new Font(new FontFamily(array4[0]), Conversions.ToInteger(array4[1]), FontStyle.Bold);
					}
					else
					{
						ModUtlVariables.gobjDefaultFontSettingForTabs = new Font(new FontFamily("Gill Sans MT Condensed"), 10f, FontStyle.Bold);
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
	}

	public static void SetDataDictionaryVariables()
	{
		checked
		{
			try
			{
				string text = " 'ApplicationTitle' , 'MsgSaveConfirmation', 'MsgUpdateConfirmation', 'MsgAfterUpdate', 'MsgNameRequired', 'MsgCodeRequired' , 'MsgComboSelectionRequired', 'MsgWrongInput' , 'MsgDependentRecordExist', 'MsgDelete', 'MsgExit', 'MsgExport', 'MsgRightToViewOption', 'MsgValueRequired' ,'MsgDuplicateUserID', 'MsgPasswordMatch', 'MsgDeleteByEndDate', 'gstrComboZeroIndexString',  'gMsgAccountValidation','gMsgAlterationDetailValidation', 'gMsgAmountCantZero','gMsgAmountValidation','gMsgAssPrdGrdPopulate', 'gStrMsgPersonalEdition', 'gStrMsgProfessionalEdition', 'gStrMsgEnterPriseEdition'";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form ID] = " + Conversions.ToString(9999) + "   AND [Control Name] in (" + text + ")");
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					int num = filterDataFromDataTable.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						object left = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName];
						if (Operators.ConditionalCompareObjectEqual(left, "ApplicationTitle", TextCompare: false))
						{
							ModUtlVariables.gstrMsgTitle = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgSaveConfirmation", TextCompare: false))
						{
							ModUtlVariables.gstrMsgSave = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgAfterUpdate", TextCompare: false))
						{
							ModUtlVariables.gstrMsgAfterUpdate = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgUpdateConfirmation", TextCompare: false))
						{
							ModUtlVariables.gstrMsgUpdate = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgNameRequired", TextCompare: false))
						{
							ModUtlVariables.gstrMsgNameRequired = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgCodeRequired", TextCompare: false))
						{
							ModUtlVariables.gstrMsgCodeRequired = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgComboSelectionRequired", TextCompare: false))
						{
							ModUtlVariables.gstrMsgComboSelectionRequired = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgWrongInput", TextCompare: false))
						{
							ModUtlVariables.gstrMsgWrongInput = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgDependentRecordExist", TextCompare: false))
						{
							global::Utility.Utility.gstrMsgDependentRecordExist = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgDelete", TextCompare: false))
						{
							ModUtlVariables.gstrMsgDelete = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgExit", TextCompare: false))
						{
							ModUtlVariables.gstrMsgExit = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgExport", TextCompare: false))
						{
							ModUtlVariables.gstrMsgAfterExport = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgRightToViewOption", TextCompare: false))
						{
							ModUtlVariables.gstrMsgRightToViewOption = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgValueRequired", TextCompare: false))
						{
							ModUtlVariables.gstrValueRequired = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgDuplicateUserID", TextCompare: false))
						{
							global::Utility.Utility.gstrDuplicateUserID = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgDeleteByEndDate", TextCompare: false))
						{
							ModUtlVariables.gstrMsgDeleteByEndDate = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "MsgPasswordMatch", TextCompare: false))
						{
							ModUtlVariables.gstrMsgPasswordMatch = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gstrComboZeroIndexString", TextCompare: false))
						{
							ModUtlVariables.gstrComboZeroIndexString = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gMsgAccountValidation", TextCompare: false))
						{
							ModUtlVariables.gMsgAccountValidation = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gMsgAlterationDetailValidation", TextCompare: false))
						{
							ModUtlVariables.gMsgAlterationDetailValidation = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gMsgAmountCantZero", TextCompare: false))
						{
							ModUtlVariables.gMsgAmountCantZero = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gMsgAmountValidation", TextCompare: false))
						{
							ModUtlVariables.gMsgAmountValidation = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gMsgAssPrdGrdPopulate", TextCompare: false))
						{
							ModUtlVariables.gMsgAssPrdGrdPopulate = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gStrMsgPersonalEdition", TextCompare: false))
						{
							ModUtlVariables.gStrMsgPersonalEdition = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gStrMsgProfessionalEdition", TextCompare: false))
						{
							ModUtlVariables.gStrMsgProfessionalEdition = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						else if (Operators.ConditionalCompareObjectEqual(left, "gStrMsgEnterPriseEdition", TextCompare: false))
						{
							ModUtlVariables.gStrMsgEnterPriseEdition = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						}
						num2++;
					}
				}
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form ID] = " + Conversions.ToString(9999) + "   AND [Control Type] = 'DataDictionary'  AND [Control Name] = 'MsgBox_OK' ");
				if (filterDataFromDataTable2 != null && filterDataFromDataTable2.Count > 0)
				{
					ModUtlVariables.MsgBox_OK = filterDataFromDataTable2[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
				}
				filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form ID] = " + Conversions.ToString(9999) + " AND  [Control Type] = 'DataDictionary'  AND [Control Name] = 'MsgBox_Yes' ");
				if (filterDataFromDataTable2 != null && filterDataFromDataTable2.Count > 0)
				{
					ModUtlVariables.MsgBox_Yes = filterDataFromDataTable2[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
				}
				filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], " [Form ID] = " + Conversions.ToString(9999) + " AND  [Control Type] = 'DataDictionary'  AND [Control Name] = 'MsgBox_No' ");
				if (filterDataFromDataTable2 != null && filterDataFromDataTable2.Count > 0)
				{
					ModUtlVariables.MsgBox_No = filterDataFromDataTable2[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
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

	public static void AddOrderStatusListToHashTable()
	{
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString()))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString());
		}
		CBOCollectionDAL cBOCollectionDAL = new CBOCollectionDAL();
		DataTable orderStatus = cBOCollectionDAL.GetOrderStatus();
		DataRow dataRow = orderStatus.NewRow();
		dataRow["Status Name"] = ModUtlVariables.gstrComboZeroIndexString;
		dataRow["Status ID"] = 0;
		orderStatus.Rows.InsertAt(dataRow, 0);
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString(), orderStatus);
	}

	public static string GetProductCodeMask(bool blnGetProductCodeOnly = false)
	{
		string text = "";
		int count = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
		bool flag = blnGetProductCodeOnly;
		bool flag2 = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_datatype"), "1", TextCompare: false) == 0, false, true));
		bool flag3 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
		if (!flag && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
		{
			return "";
		}
		text = ((!flag2) ? new string('A', count) : new string('9', count));
		return ">" + text;
	}

	public static void proEnableShops(uiListControl lstShop)
	{
		if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
		{
			lstShop.Visible = false;
			lstShop.ListItem.SelectedIndex = 0;
		}
		else
		{
			lstShop.Visible = true;
			lstShop.ListItem.SelectedIndex = 0;
		}
	}

	public static void SetShopComboOnMDI(bool ShowShopCombo = false)
	{
		try
		{
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				return;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					MDIParent1 mDIParent = (MDIParent1)openForm;
					mDIParent.ddlShop.Visible = ShowShopCombo;
					mDIParent.lblMDIShopSelection.Visible = ShowShopCombo;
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

	private static Control GetParent(Control ctl)
	{
		Control result = default(Control);
		try
		{
			if (ctl is Form)
			{
				result = ctl;
				return result;
			}
			result = GetParent(ctl.Parent);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void SetGridBarColor(Control frm, bool status)
	{
		try
		{
			if (status)
			{
				((Button)frm.Controls.Find("btnSaveLayout", searchAllChildren: true)[0]).Image = Image.FromFile(Application.StartupPath + "\\Images\\grid_Setting_Saved.jpg");
			}
			else
			{
				((Button)frm.Controls.Find("btnSaveLayout", searchAllChildren: true)[0]).Image = Image.FromFile(Application.StartupPath + "\\Images\\save_grid_Setting.jpg");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private static int GetTemplateControl(Control grd)
	{
		Control parent = GetParent(grd);
		if (parent == null)
		{
			return 0;
		}
		int result = default(int);
		foreach (Control control3 in parent.Controls)
		{
			if (!(control3 is uiCtrlReportTemplate))
			{
				continue;
			}
			foreach (Control control4 in control3.Controls)
			{
				if (control4 is ComboBox)
				{
					result = Conversions.ToInteger(((ComboBox)control4).SelectedValue);
					return result;
				}
			}
		}
		return result;
	}

	public static void saveGridTemplatete(GridEX grd, string FormName, string keyString = "")
	{
		if (!Directory.Exists(Application.StartupPath + "\\GridLayouts"))
		{
			Directory.CreateDirectory(Application.StartupPath + "\\GridLayouts");
		}
		string text = "";
		text = ((Operators.CompareString(keyString, "", TextCompare: false) != 0) ? (Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grd.Name + "_" + FormName + "&" + keyString) : (Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grd.Name + "_" + FormName));
		int templateControl = GetTemplateControl(grd.Parent);
		if (templateControl != 0)
		{
			text = text + "$" + Conversions.ToString(templateControl);
		}
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		FileStream fileStream = new FileStream(text, FileMode.Create);
		grd.SaveLayoutFile(fileStream);
		fileStream.Close();
		ShowValidationMessage(GetMessageString("gMSGgrdTemplateSaved"));
	}

	public static void deleteGridTemplates(string grdName, string strFormName)
	{
		string searchPattern = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName + "*";
		string[] files = Directory.GetFiles(Application.StartupPath + "\\GridLayouts\\", searchPattern);
		int num = 0;
		checked
		{
			int num2 = files.Length - 1;
			num = 0;
			while (true)
			{
				int num3 = num;
				int num4 = num2;
				if (num3 > num4)
				{
					break;
				}
				File.Delete(files[num]);
				num++;
			}
			ShowValidationMessage(GetMessageString("gMSGClearGridTemplates"));
		}
	}

	public static void deleteDefault(string grdName, string strFormName, string keyName = "", bool msgHide = true)
	{
		if (Operators.CompareString(keyName, "", TextCompare: false) == 0)
		{
			if (File.Exists(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName))
			{
				File.Delete(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName);
				if (msgHide)
				{
					ShowValidationMessage(GetMessageString("gMSGDefaultGridTemplateDeleted"));
				}
				return;
			}
		}
		else if (File.Exists(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName + "&" + keyName))
		{
			File.Delete(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName + "&" + keyName);
			if (msgHide)
			{
				ShowValidationMessage(GetMessageString("gMSGDefaultGridTemplateDeleted"));
			}
			return;
		}
		ShowValidationMessage(GetMessageString("gMSGNoTemplateAttached"));
	}

	public static void deleteSpecific(string grdName, string strFormName, string templateIDs)
	{
		string[] array = Strings.Split(templateIDs, ",");
		checked
		{
			int num = array.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (File.Exists(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName + "$" + array[num2].ToString()))
					{
						File.Delete(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grdName + "_" + strFormName + "$" + array[num2].ToString());
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private static void loadTemplate(string FormName, GridEX grd, string keyString = "")
	{
		string text = "";
		text = ((Operators.CompareString(keyString, "", TextCompare: false) != 0) ? (Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grd.Name + "_" + FormName + "&" + keyString) : (Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + grd.Name + "_" + FormName));
		int templateControl = GetTemplateControl(grd);
		if (templateControl != 0)
		{
			text = text + "$" + Conversions.ToString(templateControl);
		}
		if (File.Exists(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open);
			grd.LoadLayoutFile(fileStream);
			fileStream.Close();
			setColor = Color.Red;
			Control parent = GetParent(grd);
			if (parent != null)
			{
				SetGridBarColor(GetParent(grd), status: false);
			}
		}
		else
		{
			Control parent2 = GetParent(grd);
			if (parent2 != null)
			{
				SetGridBarColor(GetParent(grd), status: false);
			}
		}
	}

	private static void FormatGridExChildTables(GridEXTable table)
	{
		try
		{
			foreach (GridEXTable childTable in table.ChildTables)
			{
				foreach (GridEXColumn column in childTable.Columns)
				{
					if (Operators.CompareString(column.Type.ToString(), "System.DateTime", TextCompare: false) == 0)
					{
						column.FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
						column.HeaderAlignment = TextAlignment.Far;
						column.TextAlignment = TextAlignment.Far;
					}
					else if ((Operators.CompareString(column.Type.ToString(), "System.Double", TextCompare: false) == 0) | (Operators.CompareString(column.Type.ToString(), "System.Decimal", TextCompare: false) == 0) | (Operators.CompareString(column.Type.ToString(), "System.Integer", TextCompare: false) == 0))
					{
						column.HeaderAlignment = TextAlignment.Far;
						column.TextAlignment = TextAlignment.Far;
					}
				}
				if (childTable.ChildTables.Count > 0)
				{
					FormatGridExChildTables(childTable);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public static void ApplyGridCaptions(string FormName, string grdName, GridEX grd, string KeyString = "")
	{
		foreach (GridEXColumn column in grd.RootTable.Columns)
		{
			if (Operators.CompareString(column.Type.ToString(), "System.DateTime", TextCompare: false) == 0)
			{
				column.FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				column.HeaderAlignment = TextAlignment.Far;
				column.TextAlignment = TextAlignment.Far;
			}
			else if ((Operators.CompareString(column.Type.ToString(), "System.Double", TextCompare: false) == 0) | (Operators.CompareString(column.Type.ToString(), "System.Decimal", TextCompare: false) == 0) | (Operators.CompareString(column.Type.ToString(), "System.Integer", TextCompare: false) == 0))
			{
				column.HeaderAlignment = TextAlignment.Far;
				column.TextAlignment = TextAlignment.Far;
			}
		}
		FormatGridExChildTables(grd.RootTable);
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + FormName + "' AND [Control Name] like '" + grdName + "%'");
		checked
		{
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				int num = filterDataFromDataTable.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					foreach (GridEXColumn column2 in grd.RootTable.Columns)
					{
						if ((object)column2.Type == typeof(DateTime))
						{
							column2.FilterEditType = FilterEditType.CalendarCombo;
						}
						else
						{
							column2.FilterEditType = FilterEditType.TextBox;
						}
						column2.ButtonDisplayMode = CellButtonDisplayMode.Always;
						string[] array = (string[])NewLateBinding.LateGet(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName], null, "Split", new object[1] { "." }, null, null, null);
						if (array.Length > 2)
						{
							array[1] = string.Join(".", array, 1, array.Length - 1);
						}
						if (Operators.CompareString(column2.Key, array[1], TextCompare: false) == 0)
						{
							column2.Caption = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
							column2.HeaderStyle.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
							break;
						}
					}
					num2++;
				}
				grd.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
			}
			if (!CheckGroups(grd.RootTable))
			{
				if (Operators.CompareString(KeyString, "", TextCompare: false) == 0)
				{
					loadTemplate(FormName, grd);
				}
				else
				{
					loadTemplate(FormName, grd, KeyString);
				}
			}
		}
	}

	public static bool CheckGroups(GridEXTable table)
	{
		bool result = default(bool);
		try
		{
			blnCheckGroups = false;
			if (table.Groups.Count <= 0)
			{
				foreach (GridEXTable childTable in table.ChildTables)
				{
					CheckGroups(childTable);
				}
			}
			else
			{
				blnCheckGroups = true;
			}
			result = blnCheckGroups;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void ApplyMultiComboCaptions(string FormName, string cmbName, MultiColumnCombo cmb)
	{
		foreach (GridEXColumn column in cmb.DropDownList.Columns)
		{
			if (Operators.CompareString(column.Type.ToString(), "System.DateTime", TextCompare: false) == 0)
			{
				column.FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			}
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + FormName + "' AND [Control Name] like '" + cmbName + "%'");
		if (filterDataFromDataTable == null || filterDataFromDataTable.Count == 0)
		{
			return;
		}
		checked
		{
			int num = filterDataFromDataTable.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				foreach (GridEXColumn column2 in cmb.DropDownList.Columns)
				{
					string[] array = (string[])NewLateBinding.LateGet(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName], null, "Split", new object[1] { "." }, null, null, null);
					if (Operators.CompareString(column2.Key, array[1], TextCompare: false) == 0)
					{
						column2.Caption = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						column2.HeaderStyle.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
						break;
					}
				}
				num2++;
			}
			cmb.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
		}
	}

	public static void NumericInput(KeyPressEventArgs e, TextBox txt, bool AllowDecimal = true)
	{
		short num = checked((short)Strings.Asc(e.KeyChar));
		if (AllowDecimal)
		{
			if ((num == 46) & (Strings.InStr(txt.Text, ".") > 0))
			{
				e.Handled = true;
			}
			else if (((num < 48) | (num > 57)) & (num != 46) & (num != 8))
			{
				e.Handled = true;
			}
		}
		else if (((num < 48) | (num > 57)) & (num != 8))
		{
			e.Handled = true;
		}
	}

	public static void Numeric_Input(KeyPressEventArgs e, TextBox txt, int NoOfDigit, bool AllowDecimal = true)
	{
		short num = checked((short)Strings.Asc(e.KeyChar));
		if (AllowDecimal)
		{
			if ((num == 46) & (Strings.InStr(txt.Text, ".") > 0))
			{
				e.Handled = true;
				return;
			}
			if (((num < 48) | (num > 57)) & (num != 46) & (num != 8))
			{
				if (Strings.Len(Strings.Mid(Conversions.ToString((int)num), 1, Conversions.ToInteger(Operators.SubtractObject(Interaction.IIf(Strings.InStr(Conversions.ToString((int)num), ".") > 0, Strings.InStr(Conversions.ToString((int)num), "."), Strings.Len(num)), 1)))) > NoOfDigit)
				{
					e.Handled = true;
					return;
				}
				e.Handled = true;
			}
			if ((!((num < 48) | (num > 57)) & (num != 46) & (num != 8)) && checked(Strings.Len(Strings.Mid(Conversions.ToString(Conversion.Val(txt.Text + Conversions.ToString(e.KeyChar))), 1, Conversions.ToInteger(Interaction.IIf(Strings.InStr(Conversions.ToString(Conversion.Val(txt.Text + Conversions.ToString(e.KeyChar))), ".") > 0, Strings.InStr(Conversions.ToString(Conversion.Val(txt.Text + Conversions.ToString(e.KeyChar))), "."), Conversion.Val(Conversions.ToString(txt.Text.Length) + Conversions.ToString(e.KeyChar)))))) - 1) > NoOfDigit)
			{
				e.Handled = true;
			}
		}
		else if (((num < 48) | (num > 57)) & (num != 8))
		{
			e.Handled = true;
		}
	}

	public static void Input_ForGridCell(UpdatingCellEventArgs e, bool IsNumeric, int NoOfDigit = 5)
	{
		Type typeFromHandle = typeof(Strings);
		object[] array = new object[1];
		array[0] = RuntimeHelpers.GetObjectValue(e.Value);
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		object value = NewLateBinding.LateGet(null, typeFromHandle, "Asc", array2, null, null, array3);
		if (array3[0])
		{
			e.Value = RuntimeHelpers.GetObjectValue(array2[0]);
		}
		short num = Conversions.ToShort(value);
		string text = "";
		text = e.Value.ToString();
		if (Strings.InStr(text, ".") != 0)
		{
			if (Strings.Split(text, ".")[0].ToString().Length > NoOfDigit)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
		}
		else if (text.Length > NoOfDigit)
		{
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
		}
	}

	public static void AlphaNumericInput(KeyPressEventArgs e, TextBox txt)
	{
		short num = checked((short)Strings.Asc(e.KeyChar));
		if (((num < 48) | (num > 57)) & ((num < 65) | (num > 90)) & ((num < 97) | (num > 122)) & (num != 8))
		{
			e.Handled = true;
		}
	}

	public static void TabPage_DrawItem(object sender, DrawItemEventArgs e)
	{
		TabControl tabControl = (TabControl)sender;
	}

	public static DataTable MergeProductAttribute(DataTable dtReport, string strSKUID_Name, string AttributeList)
	{
		checked
		{
			DataTable result = default(DataTable);
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString()]).Copy();
				UniqueConstraint constraint = new UniqueConstraint("Product_Item_ID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				if (!dtReport.Columns.Contains(strSKUID_Name))
				{
					result = dtReport;
					return result;
				}
				string[] array = AttributeList.Split(',');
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
					DataColumn dataColumn = new DataColumn();
					if (!dtReport.Columns.Contains(array[num2]))
					{
						dataColumn.ColumnName = array[num2];
						dtReport.Columns.Add(dataColumn);
					}
					num2++;
				}
				int num5 = dtReport.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(dtReport.Rows[num6][strSKUID_Name]));
					if (dataRow != null)
					{
						int num8 = array.Length - 1;
						int num9 = 0;
						while (true)
						{
							int num10 = num9;
							num4 = num8;
							if (num10 > num4)
							{
								break;
							}
							dtReport.Rows[num6][array[num9]] = RuntimeHelpers.GetObjectValue(dataRow[dtReport.Columns[array[num9]].ColumnName]);
							num9++;
						}
					}
					num6++;
				}
				result = dtReport;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static DataTable MergeProductBasedAttribute(DataTable dtReport, string strSKUID_Name, string AttributeList)
	{
		checked
		{
			DataTable result = default(DataTable);
			try
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductBasedAttributeList.ToString()]).Copy();
				UniqueConstraint constraint = new UniqueConstraint("Product_ID", dataTable.Columns["Product_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				if (!dtReport.Columns.Contains(strSKUID_Name))
				{
					result = dtReport;
					return result;
				}
				string[] array = AttributeList.Split(',');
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
					DataColumn dataColumn = new DataColumn();
					if (!dtReport.Columns.Contains(array[num2]))
					{
						dataColumn.ColumnName = array[num2];
						dtReport.Columns.Add(dataColumn);
					}
					num2++;
				}
				int num5 = dtReport.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(dtReport.Rows[num6][strSKUID_Name]));
					if (dataRow != null)
					{
						int num8 = array.Length - 1;
						int num9 = 0;
						while (true)
						{
							int num10 = num9;
							num4 = num8;
							if (num10 > num4)
							{
								break;
							}
							dtReport.Rows[num6][array[num9]] = RuntimeHelpers.GetObjectValue(dataRow[dtReport.Columns[array[num9]].ColumnName]);
							num9++;
						}
					}
					num6++;
				}
				result = dtReport;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static void ShowProgressBar(string ProgressText = "", Control parent = null)
	{
		Application.DoEvents();
		frm = new frmProgressbar();
		frm.TopLevel = true;
		frm.TopMost = true;
		checked
		{
			if (parent != null)
			{
				frm.TopLevel = false;
				frm.Parent = parent;
				Point location = default(Point);
				location.X = (int)Math.Round((double)(parent.Size.Height - MyProject.Forms.frmProgressbar.Height) / 2.0);
				location.Y = (int)Math.Round((double)(parent.Size.Width - MyProject.Forms.frmProgressbar.Width) / 2.0);
				frm.Location = location;
			}
			frm.ShowInTaskbar = false;
			frm.StartPosition = FormStartPosition.CenterScreen;
			frm.BringToFront();
			frm.Opacity = 90.0;
			if (Operators.CompareString(ProgressText, string.Empty, TextCompare: false) != 0)
			{
				frm.ProgressText = ProgressText;
			}
			frm.Show();
			Application.DoEvents();
		}
	}

	public static void EndProgressBar(Control parent = null)
	{
		if (parent != null)
		{
			foreach (Form openForm in Application.OpenForms)
			{
				if ((Operators.CompareString(openForm.Name, MyProject.Forms.frmProgressbar.Name, TextCompare: false) == 0 && openForm.Parent == parent) ? true : false)
				{
					openForm.Close();
					break;
				}
			}
			return;
		}
		frm.Close();
	}

	public static void ShowProgressBar(int intTotalRows, string ProgressText = "", Control parent = null)
	{
		Application.DoEvents();
		Application.DoEvents();
	}

	public static string GetMessageString(string key)
	{
		string result;
		try
		{
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()];
			DataRow[] array = dataTable.Select("[Control Name]='" + key + "'");
			DataRow[] array2 = array;
			int num = 0;
			if (num < array2.Length)
			{
				DataRow dataRow = array2[num];
				result = ((Strings.Len(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])) != 0) ? Conversions.ToString(dataRow[global::Utility.Utility.gstrSystemLanguage]) : ("No data defined against " + key));
			}
			else
			{
				result = "No data defined against " + key;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "No data defined against " + key;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void btnFirst_MouseDown(object sender, MouseEventArgs e)
	{
		Button button = (Button)sender;
		switch (button.Name)
		{
		case "btnFirst":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "first_down";
			}
			else
			{
				button.ImageKey = "last_down";
			}
			break;
		case "btnNext":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "next_down";
			}
			else
			{
				button.ImageKey = "previous_down";
			}
			break;
		case "btnPrevious":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "previous_down";
			}
			else
			{
				button.ImageKey = "next_down";
			}
			break;
		case "btnLast":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "last_down";
			}
			else
			{
				button.ImageKey = "first_down";
			}
			break;
		case "btnNew":
			button.ImageKey = "new_down";
			break;
		case "btnSave":
			button.ImageKey = "save_down";
			break;
		case "btnUpdate":
			button.ImageKey = "edit_down";
			break;
		case "btnDelete":
			button.ImageKey = "delete_down";
			break;
		case "btnCancel":
			button.ImageKey = "cancel_down";
			break;
		case "btnExit":
			button.ImageKey = "Exit_down";
			break;
		}
	}

	private static void btnFirst_MouseEnter(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		switch (button.Name)
		{
		case "btnFirst":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "first_over";
			}
			else
			{
				button.ImageKey = "last_over";
			}
			break;
		case "btnNext":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "next_over";
			}
			else
			{
				button.ImageKey = "previous_over";
			}
			break;
		case "btnPrevious":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "previous_over";
			}
			else
			{
				button.ImageKey = "next_over";
			}
			break;
		case "btnLast":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "last_over";
			}
			else
			{
				button.ImageKey = "first_over";
			}
			break;
		case "btnNew":
			button.ImageKey = "new_over";
			break;
		case "btnSave":
			button.ImageKey = "save_over";
			break;
		case "btnUpdate":
			button.ImageKey = "edit_over";
			break;
		case "btnDelete":
			button.ImageKey = "delete_over";
			break;
		case "btnCancel":
			button.ImageKey = "cancel_over";
			break;
		case "btnExit":
			button.ImageKey = "Exit_over";
			break;
		}
	}

	private static void btnFirst_MouseUp(object sender, MouseEventArgs e)
	{
		Button button = (Button)sender;
		switch (button.Name)
		{
		case "btnFirst":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "first_up";
			}
			else
			{
				button.ImageKey = "last_up";
			}
			break;
		case "btnNext":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "next_up";
			}
			else
			{
				button.ImageKey = "previous_up";
			}
			break;
		case "btnPrevious":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "previous_up";
			}
			else
			{
				button.ImageKey = "next_up";
			}
			break;
		case "btnLast":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "last_up";
			}
			else
			{
				button.ImageKey = "first_up";
			}
			break;
		case "btnNew":
			button.ImageKey = "new_up";
			break;
		case "btnSave":
			button.ImageKey = "save_up";
			break;
		case "btnUpdate":
			button.ImageKey = "edit_up";
			break;
		case "btnDelete":
			button.ImageKey = "delete_up";
			break;
		case "btnCancel":
			button.ImageKey = "cancel_up";
			break;
		case "btnExit":
			button.ImageKey = "Exit_up";
			break;
		}
	}

	private static void btnFirst_MouseLeave(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		switch (button.Name)
		{
		case "btnFirst":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "first_up";
			}
			else
			{
				button.ImageKey = "last_up";
			}
			break;
		case "btnNext":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "next_up";
			}
			else
			{
				button.ImageKey = "previous_up";
			}
			break;
		case "btnPrevious":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "previous_up";
			}
			else
			{
				button.ImageKey = "next_up";
			}
			break;
		case "btnLast":
			if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
			{
				button.ImageKey = "last_up";
			}
			else
			{
				button.ImageKey = "first_up";
			}
			break;
		case "btnNew":
			button.ImageKey = "new_up";
			break;
		case "btnSave":
			button.ImageKey = "save_up";
			break;
		case "btnUpdate":
			button.ImageKey = "edit_up";
			break;
		case "btnDelete":
			button.ImageKey = "delete_up";
			break;
		case "btnCancel":
			button.ImageKey = "cancel_new";
			break;
		case "btnExit":
			button.ImageKey = "Exit_up";
			break;
		}
	}

	public static string strReplicate(string str, int intD)
	{
		string text = "";
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = intD;
			if (num2 > num3)
			{
				break;
			}
			text += str;
			num = checked(num + 1);
		}
		return text;
	}

	public static string AmtInWord(decimal Num)
	{
		string text = Conversions.ToString(Num);
		checked
		{
			string text3;
			if (Strings.InStr(1, text, ".") != 0)
			{
				string text2 = Strings.Mid(text, Strings.InStr(1, text, ".") + 1);
				if (Strings.Len(text2) == 1)
				{
					text2 += "0";
				}
				if (Strings.Len(text2) > 2)
				{
					text2 = Strings.Mid(text2, 1, 2);
				}
				text = Strings.Mid(text, 1, Strings.InStr(1, text, ".") - 1);
				text3 = Conversions.ToString(Operators.AddObject(Operators.AddObject(NumToWord(new decimal(Conversions.ToDouble(text))), Interaction.IIf(Conversions.ToDouble(text) == 1.0, " Rupee ", " Rupees ")), Interaction.IIf(Conversions.ToDouble(text2) > 0.0, " and" + cWord3(new decimal(Conversions.ToDouble(text2))) + " Paisa", "")));
			}
			else
			{
				text3 = Conversions.ToString(Operators.AddObject(NumToWord(new decimal(Conversions.ToDouble(text))), Interaction.IIf(Conversions.ToDouble(text) == 1.0, " Rupee ", " Rupees ")));
			}
			return text3 + " Only";
		}
	}

	public static string NumToWord(decimal Num)
	{
		string text = Conversions.ToString(Num);
		if (Strings.Len(text) <= 3)
		{
			return cWord3(new decimal(Conversions.ToDouble(text)));
		}
		return checked(cWordG3(new decimal(Conversions.ToDouble(Strings.Mid(text, 1, Strings.Len(text) - 3)))) + " " + cWord3(new decimal(Conversions.ToDouble(Strings.Mid(text, Strings.Len(text) - 2)))));
	}

	public static string cWordG3(decimal Num)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		text = Conversions.ToString(Num);
		if (Strings.Len(text) % 2 != 0)
		{
			text3 = Conversions.ToString(Conversions.ToDouble(Strings.Mid(text, 1, 1)));
			if (Operators.CompareString(text3, "0", TextCompare: false) != 0)
			{
				text2 = retWord(Conversions.ToDecimal(text3));
				text3 = Conversions.ToString(Conversions.ToDouble("1" + strReplicate("0", checked(Strings.Len(text) - 1)) + "000"));
				text2 = text2 + " " + retWord(Conversions.ToDecimal(text3));
			}
			text = Strings.Mid(text, 2);
		}
		while (Strings.Len(text) != 0)
		{
			text3 = Conversions.ToString(Conversions.ToDouble(Strings.Mid(text, 1, 2)));
			if (Operators.CompareString(text3, "0", TextCompare: false) != 0)
			{
				text2 = text2 + " " + cWord3(Conversions.ToDecimal(text3));
				text3 = Conversions.ToString(Conversions.ToDouble("1" + strReplicate("0", checked(Strings.Len(text) - 2)) + "000"));
				text2 = text2 + " " + retWord(Conversions.ToDecimal(text3));
			}
			text = Strings.Mid(text, 3);
		}
		return text2;
	}

	public static string cWord3(decimal Num)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		if (decimal.Compare(Num, 0m) < 0)
		{
			Num = decimal.Multiply(Num, -1m);
		}
		text = Conversions.ToString(Num);
		if (Strings.Len(text) == 3)
		{
			text3 = Conversions.ToString(Conversions.ToDouble(Strings.Mid(text, 1, 1)));
			text2 = retWord(Conversions.ToDecimal(text3)) + " Hundred";
			text = Strings.Mid(text, 2, Strings.Len(text));
		}
		if (Strings.Len(text) <= 2)
		{
			text2 = ((!((Conversions.ToDouble(text) >= 0.0) & (Conversions.ToDouble(text) <= 20.0))) ? (text2 + " " + retWord(new decimal(Conversions.ToDouble(Strings.Mid(text, 1, 1) + "0"))) + " " + retWord(new decimal(Conversions.ToDouble(Strings.Mid(text, 2, 1))))) : (text2 + " " + retWord(new decimal(Conversions.ToDouble(text)))));
		}
		text = Conversions.ToString(Num);
		return text2;
	}

	public static string retWord(decimal Num)
	{
		string result = "";
		object[,] array = new object[32, 2]
		{
			{ 0, "" },
			{ 1, "One" },
			{ 2, "Two" },
			{ 3, "Three" },
			{ 4, "Four" },
			{ 5, "Five" },
			{ 6, "Six" },
			{ 7, "Seven" },
			{ 8, "Eight" },
			{ 9, "Nine" },
			{ 10, "Ten" },
			{ 11, "Eleven" },
			{ 12, "Twelve" },
			{ 13, "Thirteen" },
			{ 14, "Fourteen" },
			{ 15, "Fifteen" },
			{ 16, "Sixteen" },
			{ 17, "Seventeen" },
			{ 18, "Eighteen" },
			{ 19, "Nineteen" },
			{ 20, "Twenty" },
			{ 30, "Thirty" },
			{ 40, "Forty" },
			{ 50, "Fifty" },
			{ 60, "Sixty" },
			{ 70, "Seventy" },
			{ 80, "Eighty" },
			{ 90, "Ninety" },
			{ 100, "Hundred" },
			{ 1000, "Thousand" },
			{ 100000, "Lakh" },
			{ 10000000, "Crore" }
		};
		int num = Information.UBound(array);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			if (Operators.ConditionalCompareObjectEqual(Num, array[num2, 0], TextCompare: false))
			{
				result = Conversions.ToString(array[num2, 1]);
				break;
			}
			num2 = checked(num2 + 1);
		}
		return result;
	}

	public static void AddLoyaltyClubConfigurationListToHashTable()
	{
	}

	public static void FillDataforMultiCurrency()
	{
		if ((global::Utility.Utility.GetSystemConfigurationValue("MultiCurrency") != null && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MultiCurrency"), "", TextCompare: false) != 0) ? true : false)
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MultiCurrency"), "True", TextCompare: false) == 0)
			{
				global::Utility.Utility.gblnMultiCurrencyON = true;
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("MultiCurrency"), "False", TextCompare: false) == 0)
			{
				global::Utility.Utility.gblnMultiCurrencyON = false;
				global::Utility.Utility.gBaseCurrency = 1.0;
				ModUtlVariables.CurrencySymbol = string.Empty;
			}
		}
		else
		{
			global::Utility.Utility.gblnMultiCurrencyON = false;
			global::Utility.Utility.gBaseCurrency = 1.0;
			ModUtlVariables.CurrencySymbol = string.Empty;
		}
		if (global::Utility.Utility.gblnMultiCurrencyON)
		{
			ModUtlVariables.ExchangeRate = 1.0;
			global::Utility.Utility.gBaseCurrency = 1.0;
			ModUtlVariables.CurrencySymbol = string.Empty;
			DataTable dataTable = new DataTable();
			dataTable = new DiscountDAL().GetExchangeRate(ModUtlVariables.gObjUserInfo);
			if (dataTable.Rows.Count > 0)
			{
				ModUtlVariables.ExchangeRate = Conversions.ToDouble(dataTable.Rows[0][0]);
				ModUtlVariables.BaseToCurrency = Conversions.ToDouble(dataTable.Rows[0][1]);
				global::Utility.Utility.gBaseCurrency = ModUtlVariables.BaseToCurrency;
				ModUtlVariables.CurrencySymbol = Conversions.ToString(dataTable.Rows[0][2]);
			}
		}
	}

	public static void FillLoyaltyClubData()
	{
		try
		{
			bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("MemberClubPointSystemAvailable"), out global::Utility.Utility.blnIsLoyaltyClubOn);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static void WebStoreConfigurationValue()
	{
		try
		{
			int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id"), out global::Utility.Utility.gintWebStoreID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public static void ValidateFiles(int intShopID, string strShopCode, string CallingForm)
	{
		checked
		{
			try
			{
				string text = "";
				if (Operators.CompareString(CallingForm, "HO", TextCompare: false) == 0)
				{
					text = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + strShopCode + "\\Sent\\"));
				}
				else if (Operators.CompareString(CallingForm, "Shop", TextCompare: false) == 0)
				{
					text = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Sent\\"));
				}
				string strPassword = "lumensoft";
				int num = 0;
				int startIndex = 0;
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					string text2 = text + fileInfo.ToString();
					while (text2.ToString().IndexOf('\\', startIndex) != -1)
					{
						num = text2.ToString().IndexOf('\\', startIndex);
						startIndex = num + 1;
					}
					string text3 = text2.ToString().Substring(0, text2.Length - 8);
					string text4 = text2.ToString().Substring(0, num + 1);
					text3 = text3.Substring(num + 1);
					string text5 = text3.Replace('_', '.');
					text3 = text4 + text3.Replace('_', '.');
					byte[] bytKey = CreateKey(strPassword);
					byte[] bytIV = CreateIV(strPassword);
					try
					{
						DecryptValidateFile(text + fileInfo.ToString(), text3, bytKey, bytIV);
						DecompressValidateFile(text, text5, fileInfo.Name);
						if (File.Exists(Path.Combine(text, text5)))
						{
							File.Delete(Path.Combine(text, text5));
						}
						if (File.Exists(Path.Combine(text, text5.Replace(".zip", ""))))
						{
							File.Delete(Path.Combine(text, text5.Replace(".zip", "")));
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						string commandText = "";
						if (Operators.CompareString(CallingForm, "HO", TextCompare: false) == 0)
						{
							commandText = "Exec usp_Dsync_ReCreateDataForShop " + Conversions.ToString(intShopID) + ", '" + strShopCode + "', '" + fileInfo.Name.Remove(fileInfo.Name.IndexOf("_")) + "'";
						}
						else if (Operators.CompareString(CallingForm, "Shop", TextCompare: false) == 0)
						{
							commandText = "Exec usp_Dsync_ReCreateDataForHO " + Conversions.ToString(intShopID) + ", '" + strShopCode + "', '" + Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\")) + "', '" + fileInfo.Name.Remove(fileInfo.Name.IndexOf("_")) + "'";
						}
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
						ProjectData.ClearProjectError();
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void DecryptValidateFile(string strInputFile, string strOutputFile, byte[] bytKey, byte[] bytIV)
	{
		FileStream fileStream = default(FileStream);
		FileStream fileStream2 = default(FileStream);
		try
		{
			fileStream = new FileStream(strInputFile, FileMode.Open, FileAccess.Read);
			fileStream2 = new FileStream(strOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
			fileStream2.SetLength(0L);
			byte[] array = new byte[4097];
			long num = 0L;
			long length = fileStream.Length;
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			CryptoStream cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
			int num2;
			for (; num < length; num = checked(num + num2))
			{
				num2 = fileStream.Read(array, 0, 4096);
				cryptoStream.Write(array, 0, num2);
			}
			cryptoStream.Close();
			fileStream.Flush();
			fileStream.Close();
			fileStream2.Flush();
			fileStream2.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			fileStream.Flush();
			fileStream.Close();
			fileStream2.Flush();
			fileStream2.Close();
			File.Delete(strInputFile);
			if (File.Exists(strOutputFile))
			{
				File.Delete(strOutputFile);
			}
			throw ex2;
		}
	}

	public static void DecompressValidateFile(string strFilePath, string strZipFileName, string strEncryptedFile)
	{
		checked
		{
			string text = default(string);
			try
			{
				byte[] buffer = File.ReadAllBytes(Path.Combine(strFilePath, strZipFileName));
				MemoryStream memoryStream = new MemoryStream(buffer);
				GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
				byte[] array = new byte[4];
				memoryStream.Position = memoryStream.Length - 5;
				memoryStream.Read(array, 0, 4);
				int num = BitConverter.ToInt32(array, 0);
				memoryStream.Position = 0L;
				byte[] array2 = new byte[num - 1 + 1];
				gZipStream.Read(array2, 0, num);
				text = strZipFileName.Substring(strZipFileName.LastIndexOf("\\") + 1);
				text = text.Remove(text.LastIndexOf("."));
				File.WriteAllBytes(Path.Combine(strFilePath, text), array2);
				gZipStream.Dispose();
				memoryStream.Dispose();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				File.Delete(Path.Combine(strFilePath, strEncryptedFile));
				File.Delete(Path.Combine(strFilePath, strZipFileName));
				if (File.Exists(Path.Combine(strFilePath, text)))
				{
					File.Delete(Path.Combine(strFilePath, text));
				}
				throw ex2;
			}
		}
	}

	public static byte[] CreateKey(string strPassword)
	{
		char[] array = strPassword.ToCharArray();
		int upperBound = array.GetUpperBound(0);
		checked
		{
			byte[] array2 = new byte[upperBound + 1];
			int upperBound2 = array.GetUpperBound(0);
			int num = 0;
			int num3;
			while (true)
			{
				int num2 = num;
				num3 = upperBound2;
				if (num2 > num3)
				{
					break;
				}
				array2[num] = (byte)Strings.Asc(array[num]);
				num++;
			}
			SHA512Managed sHA512Managed = new SHA512Managed();
			byte[] array3 = sHA512Managed.ComputeHash(array2);
			byte[] array4 = new byte[32];
			int num4 = 0;
			int num5;
			do
			{
				array4[num4] = array3[num4];
				num4++;
				num5 = num4;
				num3 = 31;
			}
			while (num5 <= num3);
			return array4;
		}
	}

	public static byte[] CreateIV(string strPassword)
	{
		char[] array = strPassword.ToCharArray();
		int upperBound = array.GetUpperBound(0);
		checked
		{
			byte[] array2 = new byte[upperBound + 1];
			int upperBound2 = array.GetUpperBound(0);
			int num = 0;
			int num3;
			while (true)
			{
				int num2 = num;
				num3 = upperBound2;
				if (num2 > num3)
				{
					break;
				}
				array2[num] = (byte)Strings.Asc(array[num]);
				num++;
			}
			SHA512Managed sHA512Managed = new SHA512Managed();
			byte[] array3 = sHA512Managed.ComputeHash(array2);
			byte[] array4 = new byte[16];
			int num4 = 32;
			int num5;
			do
			{
				array4[num4 - 32] = array3[num4];
				num4++;
				num5 = num4;
				num3 = 47;
			}
			while (num5 <= num3);
			return array4;
		}
	}

	public static string GetLastExecutedFile(int ShopId)
	{
		string result = default(string);
		try
		{
			string text = "";
			string commandText = "select isnull(max(convert(int,left(file_no,charindex('-',file_no)-1))),0) as MaxFileNO from tblssbmessagestatus where type='Received' and (status = 'Ok' or status is null ) and  shop_id = " + Conversions.ToString(ShopId);
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				text = sqlDataReader["MaxFileNO"].ToString().Trim();
				result = text;
				return result;
			}
			sqlDataReader = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void CheckFileSequence(int LastFileNumber, string callingForm, string ShopCode)
	{
		checked
		{
			try
			{
				listofMissingFilesNumbers.Clear();
				List<int> list = new List<int>();
				LastFileNumber++;
				string text = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."));
				if ((Operators.CompareString(callingForm, "ShopFTP", TextCompare: false) == 0) | (Operators.CompareString(callingForm, "ShopFS", TextCompare: false) == 0))
				{
					text += "\\DatalogFiles\\HO\\Received\\";
				}
				else if (Operators.CompareString(callingForm, "HO", TextCompare: false) == 0)
				{
					text = text + "\\DatalogFiles\\" + ShopCode + "\\Received\\";
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
				int num = 0;
				if (files.Length == 0)
				{
					return;
				}
				int num2 = 0;
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					string[] array2 = fileInfo.Name.ToString().Split('_');
					list.Add(Convert.ToInt32(array2[0].ToString()));
				}
				list.Sort();
				int num3 = LastFileNumber;
				int num4 = list[list.Count - 1];
				num = num3;
				while (true)
				{
					int num5 = num;
					int num6 = num4;
					if (num5 > num6)
					{
						break;
					}
					if (list[num2] == num)
					{
						if (!CheckSizeOfFileAndDeleteFile(text + Conversions.ToString(num) + "_xml_zip.encrypt"))
						{
							listofMissingFilesNumbers.Add(num);
						}
						num2++;
					}
					else
					{
						if (File.Exists(text + "Executed\\" + Conversions.ToString(num) + ".xml"))
						{
							File.Copy(text + "Executed\\" + Conversions.ToString(num) + ".xml", text + Conversions.ToString(num) + ".xml");
							File.Delete(text + "Executed\\" + Conversions.ToString(num) + ".xml");
						}
						else
						{
							listofMissingFilesNumbers.Add(num);
						}
						if (File.Exists(text + "Executed\\" + Conversions.ToString(num) + ".xml.zip"))
						{
							File.Copy(text + "Executed\\" + Conversions.ToString(num) + ".xml.zip", text + Conversions.ToString(num) + ".xml.zip");
							File.Delete(text + "Executed\\" + Conversions.ToString(num) + ".xml.zip");
							if (listofMissingFilesNumbers.Contains(num))
							{
								listofMissingFilesNumbers.Remove(num);
							}
						}
						else if (!listofMissingFilesNumbers.Contains(num))
						{
							listofMissingFilesNumbers.Add(num);
						}
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public static bool CheckSizeOfFileAndDeleteFile(string filePathAndName)
	{
		bool result = default(bool);
		try
		{
			FileInfo fileInfo = MyProject.Computer.FileSystem.GetFileInfo(filePathAndName);
			if (fileInfo.Length <= 0)
			{
				File.Delete(filePathAndName);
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
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void DeCompressByte(string SrcPath, bool checkAddList = false)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(SrcPath);
		FileInfo[] files = directoryInfo.GetFiles("*.zip");
		List<long> list = new List<long>();
		FileInfo[] array = files;
		checked
		{
			foreach (FileInfo fileInfo in array)
			{
				try
				{
					byte[] buffer = File.ReadAllBytes(Path.Combine(SrcPath, fileInfo.Name));
					MemoryStream memoryStream = new MemoryStream(buffer);
					GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
					byte[] array2 = new byte[4];
					memoryStream.Position = memoryStream.Length - 5;
					memoryStream.Read(array2, 0, 4);
					int num = BitConverter.ToInt32(array2, 0);
					memoryStream.Position = 0L;
					byte[] array3 = new byte[num - 1 + 1];
					gZipStream.Read(array3, 0, num);
					string text = fileInfo.Name.ToString().Substring(fileInfo.Name.ToString().LastIndexOf("\\") + 1);
					text = text.Remove(text.LastIndexOf("."));
					File.WriteAllBytes(Path.Combine(SrcPath, text), array3);
					gZipStream.Dispose();
					memoryStream.Dispose();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (checkAddList)
					{
						listofMissingFilesNumbers.Add((int)Convert.ToInt64(fileInfo.Name.Remove(Conversions.ToInteger(".xml.zip"))));
						if (File.Exists(fileInfo.DirectoryName + fileInfo.Name.Replace(".zip", "")))
						{
							File.Delete(fileInfo.DirectoryName + fileInfo.Name.Replace(".zip", ""));
						}
						fileInfo.Delete();
						ProjectData.ClearProjectError();
						continue;
					}
					throw ex2;
				}
			}
		}
	}

	public static void DecryptFile(string strFiletoDecrypt, bool checkAddList = false)
	{
		string strPassword = "lumensoft";
		int num = 0;
		int startIndex = 0;
		DirectoryInfo directoryInfo = new DirectoryInfo(strFiletoDecrypt);
		FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
		List<long> list = new List<long>();
		FileInfo[] array = files;
		checked
		{
			foreach (FileInfo fileInfo in array)
			{
				string text = strFiletoDecrypt + fileInfo.ToString();
				while (text.ToString().IndexOf('\\', startIndex) != -1)
				{
					num = text.ToString().IndexOf('\\', startIndex);
					startIndex = num + 1;
				}
				string text2 = text.ToString().Substring(0, text.Length - 8);
				string text3 = text.ToString().Substring(0, num + 1);
				text2 = text2.Substring(num + 1);
				text2 = text3 + text2.Replace('_', '.');
				byte[] bytKey = CreateKey(strPassword);
				byte[] bytIV = CreateIV(strPassword);
				EncryptOrDecryptFile(strFiletoDecrypt + fileInfo.ToString(), text2, bytKey, bytIV, "Decrypt", checkAddList);
			}
		}
	}

	public static void EncryptOrDecryptFile(string strInputFile, string strOutputFile, byte[] bytKey, byte[] bytIV, string Direction, bool checkAddList = false)
	{
		checked
		{
			FileStream fileStream = default(FileStream);
			FileStream fileStream2 = default(FileStream);
			try
			{
				fileStream = new FileStream(strInputFile, FileMode.Open, FileAccess.Read);
				fileStream2 = new FileStream(strOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
				fileStream2.SetLength(0L);
				byte[] array = new byte[4097];
				long num = 0L;
				long length = fileStream.Length;
				RijndaelManaged rijndaelManaged = new RijndaelManaged();
				CryptoStream cryptoStream = default(CryptoStream);
				if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
				{
					cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateEncryptor(bytKey, bytIV), CryptoStreamMode.Write);
				}
				else if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
				}
				int num2;
				for (; num < length; num += num2)
				{
					num2 = fileStream.Read(array, 0, 4096);
					cryptoStream.Write(array, 0, num2);
				}
				cryptoStream.Close();
				fileStream.Flush();
				fileStream.Flush();
				fileStream.Close();
				fileStream2.Close();
				if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
				{
					FileInfo fileInfo = new FileInfo(strInputFile);
					fileInfo.Delete();
				}
				if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					FileInfo fileInfo2 = new FileInfo(strInputFile);
					fileInfo2.Delete();
				}
			}
			catch (Exception projectError) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				ProjectData.SetProjectError(projectError);
				return Information.Err().Number == 53;
			}).Invoke())
			{
				MessageBox.Show("Please check to make sure the path and filename are correct and if the file exists. \n" + strInputFile);
				ProjectData.ClearProjectError();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				fileStream.Flush();
				fileStream.Flush();
				fileStream.Close();
				fileStream2.Close();
				if (checkAddList)
				{
					FileInfo fileInfo3 = new FileInfo(strInputFile);
					listofMissingFilesNumbers.Add((int)Convert.ToInt64(fileInfo3.Name.Replace("_xml_zip.encrypt", "")));
					if (File.Exists(strOutputFile))
					{
						File.Delete(strOutputFile);
					}
					File.Delete(strInputFile);
				}
				else if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
				{
					MessageBox.Show("File '" + strInputFile.Remove(0, strInputFile.LastIndexOf("\\") + 1) + "' cannot be decrypted due to following reason(s): \n1. File is not properly downloaded.\n2. Or file generated is corrupt.\n" + ex2.Message);
				}
				else
				{
					MessageBox.Show("File '" + strInputFile.Remove(0, strInputFile.LastIndexOf("\\") + 1) + "' cannot be encrypted.\n" + ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
		}
	}

	public static bool CheckIfFtpFileExists(string fileUri, string userName, string Password)
	{
		FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(fileUri);
		ftpWebRequest.Credentials = new NetworkCredential(userName, Password);
		ftpWebRequest.Method = "SIZE";
		bool result;
		try
		{
			FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
		}
		catch (WebException ex)
		{
			ProjectData.SetProjectError(ex);
			WebException ex2 = ex;
			FtpWebResponse ftpWebResponse2 = (FtpWebResponse)ex2.Response;
			if (FtpStatusCode.ActionNotTakenFileUnavailable == ftpWebResponse2.StatusCode)
			{
				result = false;
				ProjectData.ClearProjectError();
				goto IL_0075;
			}
			ProjectData.ClearProjectError();
		}
		result = true;
		goto IL_0075;
		IL_0075:
		return result;
	}

	public static void DataTransferFromHO()
	{
		try
		{
			string strSql = "select shop_id,shop_code,shop_name from tbldefshops where IsReplecatedShop=1 order by shop_name asc";
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(strSql);
			string text = ConfigurationManager.AppSettings["StrDBServerName"].ToString();
			string text2 = ConfigurationManager.AppSettings["StrDBName"].ToString();
			string text3 = ConfigurationManager.AppSettings["StrPassword"].ToString();
			if (!text3.Contains("lumensoft"))
			{
				text3 = global::Utility.Utility.SymmetricEncryption.Decrypt(text3, "f");
			}
			string text4 = "";
			text4 = MyProject.Forms.MDIParent1.MaintainDSyncSession(CreateSession: true, "HoManual", "HO");
			if (Operators.CompareString(text4, "Ready", TextCompare: false) != 0)
			{
				throw new Exception("Data transfer already in process. Please try again later. Status: " + text4);
			}
			string ftpHost = default(string);
			string ftpUserName = default(string);
			string ftpPassword = default(string);
			string systemConfigurationValue = default(string);
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FTPTransferMode").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				ftpHost = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPServer"), "f");
				ftpUserName = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPUser"), "f");
				ftpPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPPassword"), "f");
				systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FTPCompany");
			}
			foreach (DataRow row in dataTable.Rows)
			{
				int num = Conversions.ToInteger(row["shop_id"]);
				string text5 = Conversions.ToString(row["shop_code"]);
				string text6 = Conversions.ToString(row["shop_name"]);
				if (!Directory.Exists(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text5)))
				{
					Directory.CreateDirectory(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text5 + "\\Sent\\Transferred"));
					Directory.CreateDirectory(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text5 + "\\Received\\Executed"));
				}
				string ftpPath = "/" + systemConfigurationValue + "/" + text5 + "/ToReceive/";
				string text7 = "/" + systemConfigurationValue + "/" + text5 + "/ToSend/";
				strSql = " exec usp_Dsync_PrepareDataForShop " + Conversions.ToString(num) + " , '" + text5 + "', 5000, 0, 'Y'";
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				try
				{
					if (dataTable2 == null)
					{
						throw new Exception("Data cannot be prepared for shop: " + text6);
					}
					if (dataTable2.Rows.Count > 0 && Operators.CompareString(Strings.Left(dataTable2.Rows[0][0].ToString(), 3), "Err", TextCompare: false) == 0)
					{
						throw new Exception(dataTable2.Rows[0][0].ToString());
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FTPTransferMode").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					ftpUpload(ftpPath, Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text5 + "\\Sent\\")), ftpHost, ftpUserName, ftpPassword);
				}
			}
			if (!ValidateDataSentAndTruncate())
			{
				throw new Exception("There exists some pending data to be transferred. Please try again.");
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public static bool ValidateDataSentAndTruncate()
	{
		bool result;
		try
		{
			string strSql = "if not exists (select * from tbldatalogtemp) select 'No pending record found.' else select 'Pending record found.' ";
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (Operators.ConditionalCompareObjectEqual(dataRow[0], "Pending record found.", TextCompare: false))
			{
				result = false;
			}
			else
			{
				strSql = "if not exists (select * from tbldatalogshopwisetemp) select 'No pending record found.' else select 'Pending record found.' ";
				dataRow = new DAL.DALReports().ReturnDataRow(strSql);
				if (Operators.ConditionalCompareObjectEqual(dataRow[0], "Pending record found.", TextCompare: false))
				{
					result = false;
				}
				else
				{
					strSql = "if not exists (select * from tbldatalogshopwise where sentstatus<>'Sent') select 'No pending record found.' else select 'Pending record found.' ";
					dataRow = new DAL.DALReports().ReturnDataRow(strSql);
					if (Operators.ConditionalCompareObjectEqual(dataRow[0], "Pending record found.", TextCompare: false))
					{
						result = false;
					}
					else
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalog", null);
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalogshopwise", null);
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalogtemp", null);
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalogshopwisetemp", null);
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalogtemptemp", null);
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "truncate table tbldatalogshopwisetemptemp", null);
						result = true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void ftpUpload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		string text = "";
		bool flag = true;
		if (Operators.CompareString(ftpPath.ToString().Substring(1, 1), "/", TextCompare: false) != 0)
		{
			ftpPath = "/" + ftpPath.ToString();
		}
		ftpPath = ftpPath.ToString().Replace("\\", "/");
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(localPath);
			FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost.ToString() + ftpPath.ToString() + fileInfo.Name));
				ftpWebRequest.Method = "STOR";
				ftpWebRequest.Timeout = 500000;
				ftpWebRequest.Credentials = new NetworkCredential(ftpUserName.ToString(), ftpPassword.ToString());
				byte[] array2 = File.ReadAllBytes(localPath.ToString() + fileInfo.Name);
				ftpWebRequest.ContentLength = array2.Length;
				Stream requestStream = ftpWebRequest.GetRequestStream();
				requestStream.Write(array2, 0, array2.Length);
				requestStream.Flush();
				requestStream.Close();
				requestStream.Dispose();
				FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
				text = text + "\r\n" + fileInfo.Name + " " + ftpWebResponse.StatusDescription.ToString();
				try
				{
					if (File.Exists(localPath + "Transferred\\" + fileInfo.Name))
					{
						fileInfo.Delete();
					}
					else
					{
						fileInfo.MoveTo(localPath + "Transferred\\" + fileInfo.Name);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				ftpWebResponse.Close();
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

	public static bool ApplyDataViewLimitation(DateTimePicker dtp, int DaysToAdd = 0)
	{
		checked
		{
			bool result2 = default(bool);
			try
			{
				int result = 0;
				int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
				if (result > 0)
				{
					NameValueCollection formSecurityControls = GetFormSecurityControls("frmDefSecurityUser");
					if (formSecurityControls["DataViewLimitation"] != null)
					{
						if ((DaysToAdd > 0 && DaysToAdd < result) ? true : false)
						{
							dtp.Value = CBOCollectionDAL.GetServerDateTime().AddDays(DaysToAdd * -1);
						}
						else if (DaysToAdd > 0)
						{
							dtp.Value = CBOCollectionDAL.GetServerDateTime().AddDays(result * -1);
						}
						result2 = true;
						return result2;
					}
					result2 = false;
					return result2;
				}
				result2 = false;
				return result2;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result2;
		}
	}

	public static string ValidatePhoneNumb(string strPhNoToValidate)
	{
		checked
		{
			string result = default(string);
			try
			{
				string text = strPhNoToValidate.Trim().Replace("-", "").Replace(" ", "")
					.Replace(".", "");
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					result = text;
					return result;
				}
				if (Operators.CompareString(text.Substring(0, 1), "+", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if (Operators.CompareString(text.Substring(0, 3), "920", TextCompare: false) == 0)
				{
					text = "92" + text.Remove(0, 3);
				}
				text = Conversions.ToString(Operators.ConcatenateObject(Interaction.IIf(text.Trim().StartsWith("0"), "", "0"), text));
				if (Operators.CompareString(text.Substring(0, 1), "0", TextCompare: false) == 0)
				{
					text = text.Substring(1, text.Length - 1);
					if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
					{
						text = "92" + text;
					}
				}
				if ((text.Length == 11) & (Operators.CompareString(text.Substring(0, 3), "92", TextCompare: false) != 0))
				{
					text = "92" + text;
				}
				result = text;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	/// <summary>
	///  To show Candela help screen
	///  </summary>
	/// <param name="FileName">HTML help file name. Name should be without extension for example("Transfer Utility Help") and file should be placed in Help folder under Candela installation folder</param>
	/// <remarks></remarks>
	public static void ShowCandelaHelp(string FileName)
	{
		try
		{
			WebBrowser webBrowser = new WebBrowser();
			webBrowser.Dock = DockStyle.Fill;
			Uri url = new Uri(Application.StartupPath + "\\help\\" + FileName + ".html");
			webBrowser.Url = url;
			Form form = new Form();
			form.Text = "Candela Help";
			form.StartPosition = FormStartPosition.CenterScreen;
			form.Size = new Size
			{
				Height = 552,
				Width = 749
			};
			form.ShowIcon = false;
			form.Controls.Add(webBrowser);
			form.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static string BuildMobileForBizSMS(string MobileNumber)
	{
		string text = string.Empty;
		checked
		{
			try
			{
				int num = 0;
				if (MobileNumber.Length > 0)
				{
					string text2 = MobileNumber.Trim().ToString();
					if (text2.Length >= 10)
					{
						string text3 = text2.Substring(0, 2);
						text = text2.Trim().Replace("-", "").Replace(" ", "")
							.Replace(".", "");
						if (Operators.CompareString(text.Substring(0, 1), "+", TextCompare: false) == 0)
						{
							text = text.Substring(1, text.Length - 1);
							if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
							{
								text = "92" + text;
							}
						}
						if (Operators.CompareString(text.Substring(0, 1), "0", TextCompare: false) == 0)
						{
							text = text.Substring(1, text.Length - 1);
							if (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0)
							{
								text = "92" + text;
							}
						}
						if (Operators.CompareString(text.Substring(0, 3), "920", TextCompare: false) == 0)
						{
							text = "92" + text.Remove(0, 3);
						}
						if ((text.Length == 11) & (Operators.CompareString(text.Substring(0, 2), "92", TextCompare: false) != 0))
						{
							text = "92" + text;
						}
					}
				}
				if (text.Length != 12)
				{
					ShowValidationMessage(GetMessageString("gMsgMobNoValidation"));
					return Conversions.ToString(Value: false);
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public static int FetchUserId(string UserName)
	{
		int num = 0;
		int result = default(int);
		try
		{
			string text = "";
			string commandText = "select User_Id from tblsecurityuser where user_log_id='" + UserName + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				num = Conversions.ToInteger(sqlDataReader["User_Id"].ToString().Trim());
				result = num;
				return result;
			}
			sqlDataReader = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string FetchPassword(string UserId)
	{
		string text = "";
		string result = default(string);
		try
		{
			string text2 = "";
			string commandText = "select user_log_password from tblsecurityuser where user_id='" + UserId + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				text = sqlDataReader["user_log_password"].ToString().Trim();
			}
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static int FetchUserGroupId(int UserId)
	{
		int result = default(int);
		try
		{
			string text = "";
			string commandText = "select Group_id from tblsecurityuser where User_Id='" + Conversions.ToString(UserId) + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				UserId = Conversions.ToInteger(sqlDataReader["Group_id"].ToString().Trim());
				result = UserId;
				return result;
			}
			sqlDataReader = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool HasUserRights(string formName, string ControlName, int UserGroupId)
	{
		string text = "";
		int num = 0;
		try
		{
			text = "SELECT ControlId FROM tblSecurityFormControl WHERE FormID= dbo.GetFormID('" + formName + "') and controlName='" + ControlName + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				num = Conversions.ToInteger(sqlDataReader["ControlId"].ToString().Trim());
				sqlDataReader = null;
				if (num != 0)
				{
					text = "SELECT count(*) as Rights FROM  tblSecurityControlRight Where ControlId='" + Conversions.ToString(num) + "' and GroupId='" + Conversions.ToString(UserGroupId) + "'";
					sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
					if (!sqlDataReader.HasRows)
					{
						return false;
					}
					sqlDataReader.Read();
					num = Conversions.ToInteger(sqlDataReader["Rights"].ToString().Trim());
					sqlDataReader = null;
				}
				if (num > 0)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void ExportToCSV(string ReferenceID, string Path, GridEX grd)
	{
		if (!Directory.Exists(Application.StartupPath + "\\" + Path))
		{
			Directory.CreateDirectory(Application.StartupPath + "\\" + Path);
		}
		string text = Application.StartupPath + "\\" + Path + "\\" + ReferenceID + ".csv";
		if (text.Length <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StreamWriter streamWriter;
		if (!File.Exists(text))
		{
			streamWriter = new StreamWriter(text);
		}
		else
		{
			File.Delete(text);
			streamWriter = new StreamWriter(text);
		}
		StringBuilder stringBuilder2 = stringBuilder;
		object obj = "";
		checked
		{
			int num = grd.RootTable.Columns.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (grd.RootTable.Columns[num2].Visible)
				{
					obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, grd.RootTable.Columns[num2].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
				}
				num2++;
			}
			stringBuilder2.AppendLine(Conversions.ToString(obj));
			obj = ", ";
			int num5 = grd.RootTable.ChildTables.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				int num8 = grd.RootTable.ChildTables[num6].Columns.Count - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					if (grd.RootTable.ChildTables[num6].Columns[num9].Visible)
					{
						obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(grd.RootTable.ChildTables[num6].Columns[num9].Caption, ",", "")), ", ");
					}
					num9++;
				}
				stringBuilder2.AppendLine(Conversions.ToString(obj));
				num6++;
			}
			int num11 = grd.RowCount - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				obj = "";
				int num14 = grd.RootTable.Columns.Count - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					num4 = num14;
					if (num16 > num4)
					{
						break;
					}
					if (grd.RootTable.Columns[num15].Visible)
					{
						obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(grd.GetRow(num12).Cells[num15].Text, ",", "")), ", ");
					}
					num15++;
				}
				stringBuilder2.AppendLine(Conversions.ToString(obj));
				int num17 = grd.RootTable.ChildTables.Count - 1;
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					GridEXRow[] childRows = grd.GetRow(num12).GetChildRows();
					foreach (GridEXRow gridEXRow in childRows)
					{
						string text2 = ", ";
						int num20 = grd.RootTable.ChildTables[num18].Columns.Count - 1;
						int num21 = 0;
						while (true)
						{
							int num22 = num21;
							num4 = num20;
							if (num22 > num4)
							{
								break;
							}
							if (grd.RootTable.ChildTables[num18].Columns[num21].Visible)
							{
								text2 = text2 + Strings.Replace(gridEXRow.Cells[num21].Text, ",", "") + ", ";
							}
							num21++;
						}
						stringBuilder2.AppendLine(text2);
					}
					num18++;
				}
				num12++;
			}
			stringBuilder2 = null;
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.AutoFlush = true;
			streamWriter.Close();
			stringBuilder = null;
		}
	}

	public static void ExportDataTableToCSV(string ReferenceID, string Path, DataTable grd)
	{
		if (!Directory.Exists(Application.StartupPath + "\\" + Path))
		{
			Directory.CreateDirectory(Application.StartupPath + "\\" + Path);
		}
		string text = Application.StartupPath + "\\" + Path + "\\" + ReferenceID + ".csv";
		if (text.Length <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StreamWriter streamWriter;
		if (!File.Exists(text))
		{
			streamWriter = new StreamWriter(text);
		}
		else
		{
			File.Delete(text);
			streamWriter = new StreamWriter(text);
		}
		StringBuilder stringBuilder2 = stringBuilder;
		object obj = "";
		checked
		{
			int num = grd.Columns.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, grd.Columns[num2].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
				num2++;
			}
			stringBuilder2.AppendLine(Conversions.ToString(obj));
			obj = ", ";
			int num5 = grd.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				obj = "";
				int num8 = grd.Columns.Count - 1;
				int num9 = 0;
				while (true)
				{
					int num10 = num9;
					num4 = num8;
					if (num10 > num4)
					{
						break;
					}
					obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(grd.Rows[num6][num9].ToString(), ",", "")), ", ");
					num9++;
				}
				stringBuilder2.AppendLine(Conversions.ToString(obj));
				num6++;
			}
			stringBuilder2 = null;
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.AutoFlush = true;
			streamWriter.Close();
			stringBuilder = null;
		}
	}

	public static bool HomeDeliveryModule()
	{
		bool result;
		try
		{
			string[] array = Strings.Split(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), "-");
			string[] array2 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("HomeDeliveryModule"), "f"), "-");
			result = ((array2.Length > 1 && array.Length > 1) ? true : false) && (((Operators.CompareString(array2[0], "1", TextCompare: false) == 0 && Operators.CompareString(array2[1], array[checked(array.Length - 1)], TextCompare: false) == 0) ? true : false) ? true : false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Implemented in Issue # 704 this function will check if the RestaurantModule is On or Off
	///  </summary>
	/// <returns>Boolean</returns>
	/// <remarks></remarks>
	public static bool RestaurantModule()
	{
		bool result;
		try
		{
			string[] array = Strings.Split(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), "-");
			string[] array2 = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("6F5527660872411B4598F61684B13DA4FC48B688900169C4DF3FA75A34ABA191"), "f"), "-");
			result = ((array2.Length > 1 && array.Length > 1) ? true : false) && (((Operators.CompareString(array2[0], "Yes", TextCompare: false) == 0 && Operators.CompareString(array2[1], array[checked(array.Length - 1)], TextCompare: false) == 0) ? true : false) ? true : false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DataTable FillRequisitionSource()
	{
		DataTable result = default(DataTable);
		try
		{
			DataTable dataTable = new DataTable("Source");
			dataTable.Columns.Add("ID", typeof(int));
			dataTable.Columns.Add("Name", typeof(string));
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.Add(dataRow);
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = 1;
			dataRow2[1] = "Min";
			dataTable.Rows.Add(dataRow2);
			DataRow dataRow3 = dataTable.NewRow();
			dataRow3[0] = 2;
			dataRow3[1] = "Optimal";
			dataTable.Rows.Add(dataRow3);
			DataRow dataRow4 = dataTable.NewRow();
			dataRow4[0] = 3;
			dataRow4[1] = "Max";
			dataTable.Rows.Add(dataRow4);
			DataRow dataRow5 = dataTable.NewRow();
			dataRow5[0] = 4;
			dataRow5[1] = "Missed Sales";
			dataTable.Rows.Add(dataRow5);
			DataRow dataRow6 = dataTable.NewRow();
			dataRow6[0] = 5;
			dataRow6[1] = "None";
			dataTable.Rows.Add(dataRow6);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DateTime FormatDateToCandela(string ExpiryDate)
	{
		string text = "";
		checked
		{
			try
			{
				string text2 = ExpiryDate.Split(' ')[0];
				string[] array = default(string[]);
				if (text2.Contains("/"))
				{
					array = text2.Split('/');
				}
				int num = 0;
				if (array.Length != 0)
				{
					int num2 = array.Length - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 <= num4)
						{
							if ((num == 0) & (array[0].Length == 1))
							{
								array[num] = "0" + array[num];
							}
							if ((num == 1) & (array[1].Length == 1))
							{
								array[num] = "0" + array[num];
							}
							text = text + array[num] + "-";
							num++;
							continue;
						}
						break;
					}
				}
				else
				{
					text = "2000-01-01";
				}
				text = text.TrimEnd('-');
				return DateTime.ParseExact(text, "MM-dd-yyyy", CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public static string ByteArrayToString(SqlBinary Binary)
	{
		StringBuilder stringBuilder = new StringBuilder(checked(Binary.Length * 2));
		byte[] value = Binary.Value;
		foreach (byte b in value)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static void ExportDataTableToTextFile(DataTable table, string FolderName, string fileName, string Delimeter, bool CreateHeader = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (CreateHeader)
		{
			foreach (DataColumn column2 in table.Columns)
			{
				stringBuilder.Append(column2.ColumnName + Delimeter);
			}
			stringBuilder.AppendLine();
		}
		foreach (DataRow row in table.Rows)
		{
			foreach (DataColumn column3 in table.Columns)
			{
				stringBuilder.Append(row[column3].ToString() + Delimeter);
			}
			stringBuilder.Remove(checked(stringBuilder.ToString().Length - 1), 1);
			stringBuilder.AppendLine();
		}
		if (!Directory.Exists(Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\Sales Export"))))
		{
			Directory.CreateDirectory(Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\Sales Export")));
		}
		using StreamWriter streamWriter = new StreamWriter(fileName + ".txt");
		streamWriter.Write(stringBuilder.ToString());
	}
}
