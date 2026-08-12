using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using EncryptionClassLibrary.Encryption;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Utility;

public class Utility
{
	public enum EnumHashTableKeyConstants
	{
		GetUserFormList,
		GetLineItemList,
		GetSizeList,
		GetCombinationList,
		GetCategoryList,
		GetSubCategoryList,
		GetProductGroupList,
		GetProductVariable1List,
		GetProductVariable2List,
		GetProductVariable3List,
		GetProductVariable4List,
		GetProductVariable5List,
		GetCityList,
		GetTouchScreenList,
		GetTouchProducts,
		GetAreaList,
		GetCreditCardList,
		GetEmployeeTypeList,
		GetSupplierList,
		GetCalendarSeasonList,
		GetAccountHeadList,
		GetCustomerTypeList,
		GetUnitList,
		GetShopList,
		GetShopEmployeeList,
		GetShopCreditCardList,
		GetShopPriorityList,
		GetShopTypeList,
		GetShopGroupList,
		GetShopEmployeeTypeList,
		GetCustomerGroupList,
		GetSystemConfigurationList,
		GetGLAccountList,
		GetGLThirdLevelAccountList,
		GetPaymentTypeList,
		GetLanguageBasedControlList,
		GetPOStatusList,
		GetDiscountTypeList,
		GetDiscountChargeToList,
		GetDiscountSharingList,
		GetSecurityGroupTypeList,
		GetSecurityGroupList,
		GetProductList,
		GetSKUList,
		GetSKUShopWiseList,
		GetProductAttributeList,
		GetProductBasedAttributeList,
		GetProductPurchaseTypeList,
		GetProductAcquireTypeList,
		GetProductManufecturedByList,
		GetInventoryLevelTemplateList,
		GetMemberShipGroupList,
		GetDeginList,
		GetCostTypeList,
		GetUserShopList,
		GetGenderList,
		GetComputerList,
		GetStrPrintOptionList,
		GetProductHelpScreenList,
		GetEntrySequenceList,
		GetShopAccountTypeList,
		GetProductCodeDataTypeList,
		GetMushroomCommonList,
		GetGLLocationList,
		GetDiscTypeList,
		GetChargeToList,
		SetReportParametersList,
		SetReportCriteria,
		ReportViewOption,
		GetUserList,
		GetSupplierPaymentTypeList,
		GetToolBarCustomizationList,
		GetOrderStatus,
		GetTemplate,
		GetCupPieceDiscountList,
		GetRetailPriceMethodologyList,
		AddProdPriceActions,
		GetScanningModesList,
		GetMultipleLineItemDisCounts,
		GetReplicatedTablesList,
		GetMembershipType,
		GetCategoryType,
		GetCardStatusList,
		GetCardTypeList,
		GetLoyaltyClubConfigurationList,
		GetMultiCurrency,
		GetCurrencyNames,
		GetShopAreaList,
		GetSMSConfigurationList,
		GetListofConfigurationTables,
		FetchCustomersList,
		FetchCustomerSecurityList,
		GetSKUListWithNestedBarcodes,
		GetShopSettingTypeList,
		GetOrderTypeList,
		GetBuyingPurposeList
	}

	public enum EnumProjectForms
	{
		frmLogin = 0,
		MDIMain = 1,
		frmDefProduct = 2,
		frmDefShops = 3,
		frmDefCities = 4,
		frmDefCityAreas = 5,
		frmDefCategory = 6,
		frmDefCreditCards = 7,
		frmDefAgeGroups = 8,
		frmDefPackagingCodes = 9,
		frmDefLineItems = 10,
		frmDefUnits = 11,
		frmDefSubCategory = 12,
		frmSetItemAvgCost = 13,
		frmChangeProductNo_Range = 14,
		frmSetProductStatus = 15,
		frmInventorySnapshot = 16,
		frmMonthlyShopSalesReport = 17,
		frmWeeklyShopSalesReport = 18,
		frmShopInventoryExceeding = 19,
		frmInventoryLevelTemplate = 20,
		frmProductInventoryLevelAndBlock = 21,
		frmPoIntransit = 22,
		frmGrdRptPoBalanc = 23,
		frmRptGRNReport = 24,
		frmRptGRNDateWiseReport = 25,
		frmRptInTransitStock = 26,
		frmShopAutding = 27,
		frmCrptProductAudit = 28,
		frmGrdRptBinCard = 29,
		frmTimeWiseShopSalesReport = 30,
		frmCrptMemberClubList = 31,
		frmMemberReport = 32,
		frmAtsDailyWiseReconciliation = 33,
		frmEmail = 34,
		frmDefMembershipTypes = 35,
		frmDefSizes = 36,
		frmDefCombinition = 37,
		frmSalesAndReturns = 38,
		frmToolbarCustomization = 39,
		frmAttributeSelectionHelp = 40,
		frmDefEmployeeType = 41,
		frmDefProductLifeType = 42,
		frmDefProductGroups = 43,
		frmDefCalendarSeasons = 44,
		frmDefProductGender = 45,
		frmDefCombinitions = 46,
		frmDefProductValueAdditionBy = 47,
		frmDefSuppliers = 48,
		frmProductsBlocked = 49,
		frmShopAccountingTransaction = 50,
		frmShopAccountClosing = 51,
		frmPhysicalAudit = 52,
		frmPhysicalAuditSearch = 53,
		frmPhysicalReversal = 54,
		frmPhysicalAuditSession = 55,
		frmDaySummaryReport = 56,
		frmPasswordChang = 57,
		frmSearchProduct = 58,
		frmDefProductCostPrice = 59,
		frmDefShopPriorityTemplate = 60,
		frmATSDailySalesReport = 61,
		frmDailySalesReport = 62,
		frmSalesTrendAnalysis = 63,
		frmProductLabelsNew = 64,
		frmRptProductPriceNotDefined = 65,
		frmDBBackup = 66,
		frmCutPieceDiscount = 67,
		frmPurchaseOrderNew = 68,
		frmSuppPurchaseReturn = 69,
		frmCustomerReceipt = 70,
		frmMemberClosing = 71,
		frmCustomerPayment = 72,
		frmSystemConfig = 73,
		frmGroup = 74,
		frmUser = 75,
		frmMembershipInfo = 76,
		frmFormManagement = 77,
		frmGroupShopsRight = 78,
		frmSalesReportNew = 79,
		frmMembershipCardPrinting = 80,
		frmSuppPurchaseAndReturn = 81,
		frmMemberAddressBlockage = 82,
		frmSalesReportWiseSalePerson = 83,
		frmDefMembershipCard = 84,
		frmCategoryShopSalesReport = 85,
		frmDayWiseSalesReport = 86,
		frmDiscounts = 87,
		frmShopsSalesPostionReport = 88,
		frmShopWiseSales = 89,
		frmSalesAnalysisReport = 90,
		frmProductAvgCostListing = 91,
		frmProductSpecificationReport = 92,
		frmShopClosingBalanceReport = 93,
		frmProductPriceChange = 94,
		frmRptSalesAndStock = 95,
		frmRptPriceList = 96,
		frmLedger = 97,
		frmSupplierLedger = 98,
		frmRptIncomeStatement = 99,
		frmRptBusinessWorth = 100,
		frmCrptReceivablePayable = 101,
		frmCrptMembershipJoining = 102,
		frmMemberSalesReport = 103,
		frmReplication = 104,
		frmCrptPurchaseAndReturnReport = 105,
		frmShopDayWiseMovement = 106,
		frmLog = 107,
		frmProductAvgCost = 108,
		frmRptAgeingReceivable = 109,
		frmRptAgeingPayable = 110,
		frmDailySalesPostionReport = 111,
		frmShopsCCBanksReport = 112,
		frmBDDateWiseReport = 113,
		frmShopMessages = 114,
		frmERF = 115,
		frmAtsMergArticleMovementNew = 116,
		frmCrptPosCashFlow = 117,
		frmCrptShopDailyReport = 118,
		frmShopExpenseReport = 119,
		frmShopWastages = 120,
		frmStrReportNew = 121,
		frmPurchaseOrderSpreadSheet = 122,
		frmStrMasterOneToOne = 123,
		frmSuppPayments = 124,
		frmSuppAccountClosing = 125,
		frmSTRMaster1 = 126,
		frmSTRManyToOne = 127,
		frmStrByInventoryLevel = 128,
		frmAtsFranchiseSalesReport = 129,
		frmSuppPurchaseSpreadSheet = 130,
		frmAtsFranchiseDayWiseSalesReport = 131,
		frmShopIntertransferReport = 132,
		frmSTRMasterView = 133,
		frmDefAccountHeads = 134,
		frmAcccountsJnLDisplay = 135,
		frmShopInventory = 136,
		frmShopInventoryAudit = 137,
		frmShopInventorySpeadSheet = 138,
		frmShopProductStockViewer = 139,
		frmAtsDailyWiseReconcilation = 140,
		frmCutSizeReport = 141,
		frmAlteration = 142,
		frmWareHouseStcokTransferReport = 143,
		frmProductRetailPriceChange = 144,
		frmProductAssemblyCreationDismantling = 145,
		frmLogShipping = 146,
		frmSMSConfiguration = 147,
		ForAllForms = 9999
	}

	public enum EnumDataMode
	{
		New,
		Edit,
		Disabled,
		ReadOnly
	}

	public enum EnumLanguagConstants
	{
		ENGL_US = 1,
		URDU_PK,
		ARABIC_UAE,
		SWEDISH,
		OTHER
	}

	public enum EnumProductHelpCallOn
	{
		None,
		Reports,
		Forms
	}

	public enum EnumProductHelpFor
	{
		ProductList,
		SKUList,
		SKUShopWiseList,
		ProductListWithAttributes,
		SKUListWithNestedBarcodes
	}

	public enum EnumProductHelp
	{
		LineItemID,
		ProductItemID,
		ProductID,
		SizeID,
		CombinationID,
		ProductCombinitionID,
		ProductCode,
		ProductName,
		LineItemName,
		Size,
		SizeName,
		Combination,
		CombinationName,
		Price,
		CostPrice,
		Stock,
		VAT,
		OtherCode,
		IsUserDefine,
		CustomerSKUCode,
		CostType,
		VatValue,
		VatType,
		ProductSorting,
		IsLoyaltyClubItem,
		IsOneLoadLineItem,
		ProductUnit,
		IsNestedBarcode,
		NestedBarcodeID,
		CustomerSKUCode2,
		CustomerSKUCode3,
		CustomerSKUCode4,
		CustomerSKUCode5,
		ConFactor,
		BlockedItemID,
		RFIDProduct,
		HSCode,
		RRP,
		TaxAtRetail,
		NotForDiscount,
		ProductPic
	}

	public enum EnumTransactionType
	{
		CustReceipt = 1,
		CustPayment,
		Purchase,
		Payment,
		Return,
		Production,
		Receipts,
		ConsigPayment,
		ConsigReceipts
	}

	public enum EnumPaymentMode
	{
		cashPayment = 1,
		CreditPayment
	}

	public enum EnumSaleTransactionType
	{
		Cash = 1,
		CreditCard,
		Credit,
		Mixed
	}

	public enum EnumActions
	{
		Save = 1,
		Update,
		Delete
	}

	public enum EnumProductTemplateHelp
	{
		TemplateID,
		LineItemID,
		TemplateCode,
		TemplateName,
		SortOrder
	}

	public enum EnumBatchType
	{
		GRN,
		GRR,
		STRDisp,
		STRRecv,
		Sales,
		SalesReturn
	}

	public class SymmetricEncryption
	{
		public static string Encrypt(string strData, string strKey)
		{
			try
			{
				if (Operators.CompareString(strData.ToString(), "", TextCompare: false) == 0)
				{
					return strData;
				}
				Symmetric symmetric = new Symmetric(Symmetric.Provider.Rijndael);
				Data key = new Data(strKey);
				Data data = symmetric.Encrypt(new Data(strData), key);
				return data.Hex.ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}

		public static string Decrypt(string strEncryptedData, string strKey, string KeyName = "", string ScreenName = "")
		{
			try
			{
				if (strEncryptedData.Length <= 0)
				{
					return string.Empty;
				}
				if (Operators.CompareString(strEncryptedData.ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					return "False";
				}
				if (Operators.CompareString(strEncryptedData.ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					return "True";
				}
				Symmetric symmetric = new Symmetric(Symmetric.Provider.Rijndael);
				Data key = new Data(strKey);
				Data data = new Data();
				data.Hex = strEncryptedData;
				Data data2 = symmetric.Decrypt(data, key);
				return data2.ToString();
			}
			catch (IndexOutOfRangeException ex)
			{
				ProjectData.SetProjectError(ex);
				IndexOutOfRangeException ex2 = ex;
				BuildExceptionLog("System is unable to decrypt data i.e.   " + strEncryptedData + "", "", KeyName, "");
				throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
			}
			catch (FormatException ex3)
			{
				ProjectData.SetProjectError(ex3);
				FormatException ex4 = ex3;
				BuildExceptionLog("System is unable to decrypt data i.e.   " + strEncryptedData + "", "", KeyName, "");
				if (Operators.CompareString(KeyName, "", TextCompare: false) != 0)
				{
					throw new Exception("System is unable to decrypt " + KeyName + " Flag i.e. calling from " + ScreenName + "");
				}
				throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
			}
			catch (SystemException ex5)
			{
				ProjectData.SetProjectError(ex5);
				SystemException ex6 = ex5;
				BuildExceptionLog("System is unable to decrypt data i.e.   " + strEncryptedData + "", "", KeyName, "");
				throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				BuildExceptionLog("System is unable to decrypt data i.e.   " + strEncryptedData + "", "", KeyName, "");
				throw new Exception("License information is incorrect. Please contact LumenSoft Technologies (Pvt) Ltd. +92 42 111 290 290");
			}
		}
	}

	public static Hashtable gObjMyAppHashTable = new Hashtable();

	public static string gstrSystemLanguage;

	public static string gstrInputLanguage;

	public static bool gblnISPublisher;

	public static bool gblnIsReplicatedShop;

	public static bool gblnIsReplicationDone;

	public static DataTable gReportDataTable;

	public static int gintFirstWareHouseShopID;

	public static int gintShopIDforDAL = 0;

	public static string SmtpServer = "smtp.gmail.com";

	public static string MailSender = "noreply.candela@gmail.com";

	public static string PopUserName = "noreply.candela@gmail.com";

	public static string PopPassword = "lumensoft123";

	public static bool PopSSL = false;

	public static object gstrDisplayDateFormat;

	public static object gstrInsertionDateFormat = "yyyy-MM-dd";

	public static bool IsTrialVersion = false;

	public static bool IsGLTrialVersion = false;

	public static int gObjComputerID = 0;

	public static string strPOSLineItemIDs = "";

	public static bool gblnIsOfflineTill = false;

	public static string ApplicationPlatform = "x86";

	public static string gobjUserGroup = "";

	public static int gobjUserShopID = 0;

	public static string gobjPOSCode = "";

	public static int gobjUserID = 0;

	public static string CurrentDisplayGroupName = "";

	public static int gintQtyRound = 2;

	public static int gintAmountRound = 2;

	public static bool gblnDataLogEntry = false;

	public static double gBaseCurrency = 1.0;

	public static bool gblnMultiCurrencyON = false;

	public static bool blnIsLoyaltyClubOn = false;

	public static int gintWebStoreID = 0;

	public static string gstrMsgDuplicateName = "Name already exists";

	public static string gmsgGroupNameExists = "This customer group type already exists, please enter unique name.";

	public static string gstrMsgDuplicateCode = "Code already exists";

	public static string gstrMsgDuplicateCodeshopprefix = "Member shop prefix code already exists";

	public static string gstrMsgNoCity = "Please select City of this store";

	public static string gstrMsgNoShopPriority = "Please select Priority of this store";

	public static string gstrMsgNoShopGroup = "Please select Group of this store";

	public static string gstrMsgNoShopRegion = "Please select Region of this store";

	public static string gstrMsgDuplicateCodeshopprefixinput = "Member shop prefix code must be of 3 characters";

	public static string gstrMsgDuplicateValue = "Value Already Exists";

	public static string gstrMsgDependentRecordExist = "Dependent Record Exists, therefore the record can not be deleted.";

	public static string gstrMsgDependentInvoiceExist = "This record can't be deleted because dependent sales invoice exists.";

	public static string gstrMsgDefaultType = "Only one Customer Type can be default";

	public static string gstrDuplicateUserID;

	public static string gstrMsgBaseCurrency = "Base Currency Already Exist";

	public static string gstrMsgStartDateCurrency = "Start Date of New Rate Should be Greater than Start Date of Old Rate";

	public static string gstrMsgDefaultValueForLineItem = "Records can not be deleted. It is used as a default value on Product Definition.";

	private const string SERVICE_PROVIDER = "Microsoft Base Cryptographic Provider v1.0";

	private const long PROV_RSA_FULL = 1L;

	private const long PP_NAME = 4L;

	private const long PP_CONTAINER = 6L;

	private const long CRYPT_NEWKEYSET = 8L;

	private const long ALG_CLASS_DATA_ENCRYPT = 24576L;

	private const long ALG_CLASS_HASH = 32768L;

	private const long ALG_TYPE_ANY = 0L;

	private const long ALG_TYPE_STREAM = 2048L;

	private const long ALG_SID_RC4 = 1L;

	private const long ALG_SID_MD5 = 3L;

	private const long CALG_MD5 = 32771L;

	private const long CALG_RC4 = 26625L;

	private const long ENCRYPT_ALGORITHM = 26625L;

	private const string ENCRYPT_NUMBERKEY = "16006833";

	private static long lngCryptProvider;

	private static object avarSeedValues;

	private static long lngSeedLevel;

	private static long lngDecryptPointer;

	private static string[] astrEncryptionKey = new string[132];

	private const long lngALPKeyLength = 8L;

	public static string strKeyContainer;

	[DebuggerNonUserCode]
	public Utility()
	{
	}

	/// <summary>
	///  this functions will be used for creating deep copy of objects
	///  </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="item"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static T DeepCopy<T>(T item)
	{
		try
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, item);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			T result = Conversions.ToGenericParameter<T>(RuntimeHelpers.GetObjectValue(binaryFormatter.Deserialize(memoryStream)));
			memoryStream.Close();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static byte[] ConvertImageToBinary(Image image)
	{
		try
		{
			if (image == null)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			image.Save(memoryStream, ImageFormat.Jpeg);
			return memoryStream.GetBuffer();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataView GetFilterDataFromDataTable(DataTable objDataTable, string RecordFilterCriteria, string Sort = "")
	{
		return new DataView(objDataTable, RecordFilterCriteria, Sort, DataViewRowState.CurrentRows);
	}

	public static string GetSystemConfigurationValue(string Key, bool BackEnd)
	{
		try
		{
			string selectCommandText = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration where config_name='" + Key + "'ORDER BY [Configuration No]";
			string text = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text2 = text;
			if (!text2.Contains("Data Source"))
			{
				text2 = SymmetricEncryption.Decrypt(text2, "f");
				text = text2;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, text);
			DataTable dataTable = new DataTable(EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Configuration Value"].ToString();
			}
			return "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	/// <summary>
	///  Function to get system configuration value directly from database instead of collections
	///  </summary>
	/// <param name="Key">System configuration Key for which value require</param>
	/// <param name="ConnectionString">Connection string to get directly from database and will not filter from collection</param>
	/// <returns>Value for the specified key will be return as string</returns>
	/// <remarks>New function to get system configuration value directly from database instead of collections.</remarks>
	public static string GetSystemConfigurationValue(string Key, string ConnectionString)
	{
		try
		{
			string selectCommandText = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration where config_name='" + Key + "'ORDER BY [Configuration No]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, ConnectionString);
			DataTable dataTable = new DataTable(EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Configuration Value"].ToString();
			}
			return "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static string GetSystemConfigurationValue(string Key)
	{
		try
		{
			if (Operators.CompareString(Key, "EnableFBRIntegration", TextCompare: false) == 0)
			{
				return GetConfigValueForFBR(Key);
			}
			DataView filterDataFromDataTable = GetFilterDataFromDataTable((DataTable)gObjMyAppHashTable[EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()], "[Configuration Name] = '" + Key + "'");
			if (filterDataFromDataTable != null)
			{
				if (filterDataFromDataTable.Count > 0)
				{
					DataRowView dataRowView = filterDataFromDataTable[0];
					return dataRowView["Configuration Value"].ToString();
				}
				BuildExceptionLog("No key defined against  " + Key + "", "", Key, "");
			}
			else
			{
				BuildExceptionLog("No key defined against  " + Key + "", "", Key, "");
			}
			return string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void BuildExceptionLog(string ExpMsg, string ExpType, string InnerExp, string ScreenName)
	{
		SqlConnection sqlConnection = new SqlConnection();
		string text = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
		string text2 = text;
		if (!text2.Contains("Data Source"))
		{
			text2 = SymmetricEncryption.Decrypt(text2, "f");
			text = text2;
		}
		sqlConnection.ConnectionString = text;
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO ExceptionLogging  ([ExceptionMsg], [ExceptionType], [InnerException], [ScreenName], [Logdate])  VALUES( '" + ExpMsg.ToString().Trim().Replace("'", "''") + "', '" + ExpType.Trim().Replace("'", "''") + "' , N'" + InnerExp.ToString().Trim().Replace("'", "''") + "' ,N'" + ScreenName.ToString().Trim().Replace("'", "''") + "', getdate())";
			sqlCommand.Transaction = sqlTransaction;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = commandText;
			sqlCommand.ExecuteNonQuery();
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			throw ex4;
		}
	}

	public static bool CheckShowTagPriceforAnyshop(string ConnectionString, string ShopIDs, int SelectedShopCount, string isSystemLevelPriceIncludesVat)
	{
		try
		{
			string selectCommandText = "select COUNT(config_id) from tblshopconfiguration where config_Name like 'isShowTagPrice' and config_value = 'True' and Shop_Id in (" + ShopIDs + ") ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, ConnectionString);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][0], 0, TextCompare: false))
			{
				return false;
			}
			if (Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[0][0], SelectedShopCount, TextCompare: false))
			{
				throw new Exception("Configuration of \"Show Tag Price\" is different for the selected shops. Please change the shop(s) selection.");
			}
			bool flag = true;
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][0], SelectedShopCount, TextCompare: false))
			{
				selectCommandText = "select config_value , shop_id from tblshopconfiguration where config_Name like 'PriceIncludesVAT' and Shop_Id in (" + ShopIDs + ")";
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, ConnectionString);
				dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				foreach (DataRow row in dataTable.Rows)
				{
					if (Operators.ConditionalCompareObjectEqual(row[0], 2, TextCompare: false))
					{
						throw new Exception("In case of \"Show Tag Price\" ON, \"Price Includes VAT\" option should be selected at shop configuration screen.");
					}
					if ((Operators.ConditionalCompareObjectEqual(row[0], 0, TextCompare: false) && Operators.CompareString(isSystemLevelPriceIncludesVat.ToUpper(), "FALSE", TextCompare: false) == 0) ? true : false)
					{
						throw new Exception("In case of \"Show Tag Price\" ON, \"Price Includes VAT\" option should be selected at shop configuration screen.");
					}
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Utility.vb -> CheckShowTagPriceforAnyshop(). " + ex2.Message);
		}
	}

	public static void SendMail(string strTo, string strCC, string strBCC, string strSubject, string strBody, string strAttachments, bool IS_HTMLFormat)
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)ShowProgressBar_Dynamic("frmSendEmail", 100, "Sending Email");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 10;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 20;
			if (SmtpServer.Trim().Length <= 2)
			{
				frmProgressBar_Dynamic2.Dispose();
				throw new Exception("Problem found in SMTP Server configuration, please check if you have configured server properly");
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 30;
			MailMessage mailMessage = new MailMessage();
			mailMessage.From = new MailAddress(MailSender);
			if (strTo.Trim().Length > 5)
			{
				string[] array = strTo.Split(';');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (text.Trim().Length > 5)
					{
						mailMessage.To.Add(new MailAddress(text.Trim()));
					}
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 40;
			if (strCC.Trim().Length > 5)
			{
				string[] array3 = strCC.Split(';');
				string[] array4 = array3;
				foreach (string text2 in array4)
				{
					if (text2.Trim().Length > 5)
					{
						mailMessage.CC.Add(new MailAddress(text2.Trim()));
					}
				}
			}
			if (strBCC.Trim().Length > 5)
			{
				string[] array5 = strBCC.Split(';');
				string[] array6 = array5;
				foreach (string text3 in array6)
				{
					if (text3.Trim().Length > 5)
					{
						mailMessage.Bcc.Add(new MailAddress(text3.Trim()));
					}
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 50;
			if (strAttachments.Trim().Length > 2)
			{
				string[] array7 = strAttachments.Split(';');
				string[] array8 = array7;
				foreach (string text4 in array8)
				{
					if (text4.Trim().Length > 2)
					{
						mailMessage.Attachments.Add(new Attachment(text4.Trim()));
					}
				}
			}
			mailMessage.Subject = strSubject;
			mailMessage.Body = strBody;
			mailMessage.IsBodyHtml = true;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 60;
			string connectionString = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text5 = connectionString;
			if (!text5.Contains("Data Source"))
			{
				text5 = SymmetricEncryption.Decrypt(text5, "f");
				connectionString = text5;
			}
			SmtpClient smtpClient = new SmtpClient(SmtpServer);
			if (GetSystemConfigurationValue("MailServerSSL", text5) != null && Operators.CompareString(GetSystemConfigurationValue("MailServerSSL", text5), "", TextCompare: false) != 0)
			{
				PopSSL = Conversions.ToBoolean(GetSystemConfigurationValue("MailServerSSL", text5));
			}
			smtpClient.EnableSsl = PopSSL;
			smtpClient.UseDefaultCredentials = false;
			smtpClient.Credentials = new NetworkCredential(PopUserName, PopPassword);
			int num = checked((int)Math.Round(Conversion.Val(GetSystemConfigurationValue("EmailSMTPPort", text5))));
			if (num > 0)
			{
				smtpClient.Port = num;
			}
			else
			{
				smtpClient.Port = 587;
			}
			smtpClient.Timeout = 360000;
			smtpClient.Send(mailMessage);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 80;
			foreach (Attachment attachment in mailMessage.Attachments)
			{
				attachment.ContentStream.Close();
				attachment.Dispose();
			}
			mailMessage.Attachments.Clear();
			mailMessage.Attachments.Dispose();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 100;
		}
		catch (SmtpFailedRecipientException ex)
		{
			ProjectData.SetProjectError(ex);
			SmtpFailedRecipientException ex2 = ex;
			throw new Exception("The mail server says that there is no mailbox for one or more emails .");
		}
		catch (SmtpException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SmtpException ex4 = ex3;
			Exception baseException = ex4.GetBaseException();
			throw new Exception("Could not send message: " + baseException.Message);
		}
		catch (InvalidOperationException ex5)
		{
			ProjectData.SetProjectError(ex5);
			InvalidOperationException ex6 = ex5;
			throw new Exception("Please provide a correct server name.");
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
		finally
		{
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	public static bool IsNonReplicatedShop(int ShopID)
	{
		try
		{
			if (ShopID == 0)
			{
				return false;
			}
			DataTable objDataTable = ((DataTable)gObjMyAppHashTable[EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = GetFilterDataFromDataTable(objDataTable, "[Shop ID] = " + Conversions.ToString(ShopID));
			if (!Conversions.ToBoolean(filterDataFromDataTable[0]["IsReplecatedShop"].ToString()))
			{
				return true;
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

	public static bool IsNonReplicatedShop(int ShopID, bool backend)
	{
		try
		{
			string selectCommandText = " Select IsReplecatedShop from tblDefShops where shop_id=" + Conversions.ToString(ShopID) + " and IsReplecatedShop=0 ";
			string text = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text2 = text;
			if (!text2.Contains("Data Source"))
			{
				text2 = SymmetricEncryption.Decrypt(text2, "f");
				text = text2;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, text);
			DataTable dataTable = new DataTable(EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["IsReplecatedShop"]));
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static string RemoveMultipleSpaces(string value)
	{
		string value2 = new string(Conversions.ToCharArrayRankOne(value));
		string text = TrimOn(ref value2);
		return Conversions.ToString(Interaction.IIf(Strings.Len(text) == 0, value, text));
	}

	private static string TrimOn(ref string value)
	{
		string text = Strings.Replace(value, "  ", " ");
		if (Strings.Len(value) == Strings.Len(text))
		{
			return value;
		}
		return RemoveMultipleSpaces(text);
	}

	public static Form ShowProgressBar_Dynamic(string parent_Form, int TotalRows, string txt, string Activity = "")
	{
		Form form2 = default(Form);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Operators.CompareString(openForm.Name, parent_Form, TextCompare: false) == 0)
			{
				form2 = openForm;
				break;
			}
		}
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = ((!((Operators.CompareString(Activity.ToString(), "Exporting Configuration", TextCompare: false) == 0) | (Operators.CompareString(Activity.ToString(), "Importing Configuration", TextCompare: false) == 0) | (Operators.CompareString(Activity.ToString(), "Transferring Configurations / Sales", TextCompare: false) == 0))) ? new frmProgressBar_Dynamic(TotalRows, txt) : new frmProgressBar_Dynamic(TotalRows, txt, Activity.ToString()));
		frmProgressBar_Dynamic2.TopMost = true;
		frmProgressBar_Dynamic2.TopLevel = false;
		checked
		{
			if (form2 == null)
			{
				frmProgressBar_Dynamic2.StartPosition = FormStartPosition.CenterScreen;
			}
			else
			{
				frmProgressBar_Dynamic2.Parent = form2;
				Point location = default(Point);
				if (Operators.CompareString(form2.Name, "frmPhysicalAuditSession", TextCompare: false) == 0)
				{
					location.X = (int)Math.Round((double)(form2.Size.Height - frmProgressBar_Dynamic2.Height) / 2.0 - 220.0);
					location.Y = (int)Math.Round((double)(form2.Size.Width - frmProgressBar_Dynamic2.Width) / 2.0 + 400.0);
				}
				else
				{
					location.X = (int)Math.Round((double)(form2.Size.Height - frmProgressBar_Dynamic2.Height) / 2.0);
					location.Y = (int)Math.Round((double)(form2.Size.Width - frmProgressBar_Dynamic2.Width) / 2.0 + 5.0);
				}
				frmProgressBar_Dynamic2.Location = location;
				frmProgressBar_Dynamic2.StartPosition = FormStartPosition.CenterParent;
				if (form2.Width < frmProgressBar_Dynamic2.Width)
				{
					frmProgressBar_Dynamic2.Width = (int)Math.Round((double)form2.Width / 2.0);
				}
			}
			frmProgressBar_Dynamic2.ShowInTaskbar = true;
			frmProgressBar_Dynamic2.BringToFront();
			frmProgressBar_Dynamic2.Show();
			return frmProgressBar_Dynamic2;
		}
	}

	public static Form ShowDualProgressBar_Dynamic(string parent_Form, int TotalRows, string txt)
	{
		Form form2 = default(Form);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Operators.CompareString(openForm.Name, parent_Form, TextCompare: false) == 0)
			{
				form2 = openForm;
				break;
			}
		}
		frmDualProgressBar frmDualProgressBar2 = new frmDualProgressBar(TotalRows, txt);
		frmDualProgressBar2.TopMost = true;
		frmDualProgressBar2.TopLevel = false;
		checked
		{
			if (form2 == null)
			{
				frmDualProgressBar2.StartPosition = FormStartPosition.CenterScreen;
			}
			else
			{
				frmDualProgressBar2.Parent = form2;
				Point location = default(Point);
				if (Operators.CompareString(form2.Name, "frmPhysicalAuditSession", TextCompare: false) == 0)
				{
					location.X = (int)Math.Round((double)(form2.Size.Height - frmDualProgressBar2.Height) / 2.0 - 220.0);
					location.Y = (int)Math.Round((double)(form2.Size.Width - frmDualProgressBar2.Width) / 2.0 + 400.0);
				}
				else
				{
					location.X = (int)Math.Round((double)(form2.Size.Height - frmDualProgressBar2.Height) / 2.0);
					location.Y = (int)Math.Round((double)(form2.Size.Width - frmDualProgressBar2.Width) / 2.0);
				}
				frmDualProgressBar2.Location = location;
				frmDualProgressBar2.StartPosition = FormStartPosition.CenterParent;
			}
			frmDualProgressBar2.ShowInTaskbar = true;
			frmDualProgressBar2.BringToFront();
			frmDualProgressBar2.Show();
			return frmDualProgressBar2;
		}
	}

	public static string GetLoyaltyClubConfigurationValue(string Key)
	{
		try
		{
			DataView filterDataFromDataTable = GetFilterDataFromDataTable((DataTable)gObjMyAppHashTable[EnumHashTableKeyConstants.GetLoyaltyClubConfigurationList.ToString()], "[Configuration Name] = '" + Key + "'");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
			{
				DataRowView dataRowView = filterDataFromDataTable[0];
				return dataRowView["Configuration Value"].ToString();
			}
			return string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataSet ReadTextFile(string FileName, bool IsHeaderRequired = false)
	{
		if ((Operators.CompareString(FileName, "", TextCompare: false) == 0) | FileName.Contains("*"))
		{
			throw new Exception("Incorrect File Name");
		}
		StreamReader streamReader = new StreamReader(FileName);
		checked
		{
			try
			{
				bool flag = false;
				DataSet dataSet = new DataSet();
				string[] array = streamReader.ReadLine().Split(',');
				if ((array.Length == 1) & (Operators.CompareString(array[0], "", TextCompare: false) == 0))
				{
					while ((array.Length == 1) & (Operators.CompareString(array[0], "", TextCompare: false) == 0))
					{
						array = streamReader.ReadLine().Split(',');
					}
				}
				dataSet.Tables.Add("MyDataTable");
				string[] array2 = array;
				foreach (string text in array2)
				{
					flag = false;
					string text2 = "";
					int num = 0;
					while (!flag)
					{
						string text3 = text + text2;
						text3 = text3.Replace("*", "");
						text3 = text3.Replace("'", "");
						text3 = text3.Replace("&", "");
						if (!dataSet.Tables["MyDataTable"].Columns.Contains(text3))
						{
							dataSet.Tables["MyDataTable"].Columns.Add(text3);
							flag = true;
						}
						else
						{
							num++;
							text2 = "_" + num;
						}
					}
				}
				if (!IsHeaderRequired)
				{
					dataSet.Tables["MyDataTable"].Rows.Add(array);
				}
				string text4 = streamReader.ReadToEnd();
				if ((Operators.CompareString(text4, "", TextCompare: false) != 0) & (Operators.CompareString(text4, " ", TextCompare: false) != 0))
				{
					string[] array3 = text4.Split('\r');
					int num2 = 1;
					string[] array4 = array3;
					foreach (string text5 in array4)
					{
						if (!((Operators.CompareString(text5, "\n", TextCompare: false) == 0) | (Operators.CompareString(text5, "", TextCompare: false) == 0)))
						{
							num2++;
							string[] array5 = text5.Split(',');
							if (array5.Length != 1 && array5.Length != array.Length)
							{
								throw new Exception("Number of Data Columns are not equal to the number of Header Columns\r\nLine Number: " + num2);
							}
							dataSet.Tables["MyDataTable"].Rows.Add(array5);
						}
					}
				}
				return dataSet;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				streamReader.Close();
			}
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, EntryPoint = "CryptAcquireContextA", ExactSpelling = true, SetLastError = true)]
	private static extern long CryptAcquireContext(ref long phProv, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pszContainer, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pszProvider, long dwProvType, long dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptGetProvParam(long hProv, long dwParam, ref VariantType pbData, ref long pdwDataLen, long dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptCreateHash(long hProv, long Algid, long hKey, long dwFlags, ref long phHash);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptHashData(long hHash, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pbData, long dwDataLen, long dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptDeriveKey(long hProv, long Algid, long hBaseData, long dwFlags, ref long phKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptDestroyHash(long hHash);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptEncrypt(long hKey, long hHash, long Final, long dwFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pbData, ref long pdwDataLen, long dwBufLen);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptDestroyKey(long hKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptReleaseContext(long hProv, long dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long CryptDecrypt(long hKey, long hHash, long Final, long dwFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pbData, ref long pdwDataLen);

	public static string DecryptWithALP(string strData)
	{
		int try0001_dispatch = -1;
		checked
		{
			int num2 = default(int);
			string text = default(string);
			bool flag = default(bool);
			string text2 = default(string);
			string text3 = default(string);
			int num = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0001_dispatch)
					{
					default:
					{
						ProjectData.ClearProjectError();
						num2 = 2;
						if (Strings.Len(strData) == 0)
						{
							break;
						}
						string str = Strings.Right(new string('0', 8) + DoubleToBinary(Conversions.ToLong("&H" + Strings.Left(strData, 2))), 8);
						strData = Strings.Right(strData, Strings.Len(strData) - 2);
						long num3 = 8L;
						long num4;
						long num5;
						do
						{
							if (Operators.CompareString(Strings.Mid(str, (int)num3, 1), "1", TextCompare: false) == 0)
							{
								text = Strings.Left(strData, 1) + text;
								strData = Strings.Right(strData, Strings.Len(strData) - 1);
							}
							else
							{
								text = Strings.Right(strData, 1) + text;
								strData = Strings.Left(strData, Strings.Len(strData) - 1);
							}
							num3 += -1;
							num4 = num3;
							num5 = 1L;
						}
						while (num4 >= num5);
						num3 = 0L;
						while (Strings.Len(strData) != 0)
						{
							flag = !flag;
							num3++;
							if (num3 > 8)
							{
								num3 = 1L;
							}
							long num6 = Conversions.ToLong(Interaction.IIf(flag, (long)Math.Round(Conversions.ToDouble("&H" + Strings.Left(strData, 2)) - (double)Strings.Asc(Strings.Mid(text, (int)num3, 1))), (long)Math.Round(Conversions.ToDouble("&H" + Strings.Left(strData, 2)) + (double)Strings.Asc(Strings.Mid(text, (int)num3, 1)))));
							if (num6 > 255)
							{
								num6 -= 255;
							}
							else if (num6 < 0)
							{
								num6 += 255;
							}
							text2 += Conversions.ToString(Strings.Chr((int)num6));
							strData = Strings.Right(strData, Strings.Len(strData) - 2);
						}
						text3 = text2;
						break;
					}
					case 473:
						num = -1;
						switch (num2)
						{
						case 2:
							break;
						default:
							goto IL_0213;
						}
						break;
					}
				}
				catch (Exception obj) when ((obj is Exception) & (num2 != 0) & (num == 0))
				{
					ProjectData.SetProjectError((Exception)obj);
					try0001_dispatch = 473;
					continue;
				}
				break;
				IL_0213:
				throw ProjectData.CreateProjectError(-2146828237);
			}
			string result = text3;
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static string DecryptWithClipper(string strData, string strCryptKey)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num = default(int);
		int num2 = default(int);
		string text = default(string);
		string text2 = default(string);
		string text3 = default(string);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					goto IL_0009;
				case 207:
					{
						num = num2;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0009;
						case 5:
							goto IL_0016;
						case 6:
							goto IL_001f;
						case 7:
							goto IL_002b;
						case 8:
							goto IL_003f;
						case 9:
							goto IL_0051;
						case 3:
						case 4:
						case 10:
						case 11:
							goto IL_0064;
						case 12:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 13:
							goto end_IL_0001_3;
						}
						goto default;
					}
					IL_002b:
					num2 = 7;
					strData = Strings.Right(strData, checked(Strings.Len(strData) - 16));
					goto IL_003f;
					IL_003f:
					num2 = 8;
					if (Strings.Len(text) > 0)
					{
						goto IL_0051;
					}
					goto IL_0064;
					IL_001f:
					num2 = 6;
					text = Strings.Left(strData, 16);
					goto IL_002b;
					IL_0051:
					num2 = 9;
					text2 += PerformClipperDecryption(text);
					goto IL_0064;
					IL_0009:
					num2 = 2;
					InitCrypt(ref strCryptKey);
					goto IL_0064;
					IL_0064:
					num2 = 4;
					if (Strings.Len(strData) < 16)
					{
						break;
					}
					goto IL_0016;
					IL_0016:
					num2 = 5;
					text = "";
					goto IL_001f;
					end_IL_0001_2:
					break;
				}
				num2 = 12;
				text3 = text2;
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when ((obj is Exception) & (num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 207;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		string result = text3;
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string DecryptWithCSP(string strData, string strCryptKey)
	{
		int try0001_dispatch = -1;
		int num2 = default(int);
		string text2 = default(string);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num2 = 2;
					if (EncryptionCSPConnect())
					{
						long num3 = DecryptNumber(Strings.Mid(strData, 1, 8));
						string strCryptKey2 = strCryptKey + Conversions.ToString(num3);
						string text = EncryptDecrypt(Strings.Mid(strData, 9), strCryptKey2, Encrypt: false);
						text2 = text;
						EncryptionCSPDisconnect();
					}
					break;
				case 79:
					num = -1;
					switch (num2)
					{
					case 2:
						break;
					default:
						goto IL_0089;
					}
					break;
				}
			}
			catch (Exception obj) when ((obj is Exception) & (num2 != 0) & (num == 0))
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 79;
				continue;
			}
			break;
			IL_0089:
			throw ProjectData.CreateProjectError(-2146828237);
		}
		string result = text2;
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string EncryptWithALP(string strData)
	{
		int try0001_dispatch = -1;
		checked
		{
			int num2 = default(int);
			string text = default(string);
			string text2 = default(string);
			bool flag = default(bool);
			string text3 = default(string);
			string text4 = default(string);
			int num = default(int);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					switch (try0001_dispatch)
					{
					default:
					{
						ProjectData.ClearProjectError();
						num2 = 2;
						if (Strings.Len(strData) == 0)
						{
							break;
						}
						VBMath.Randomize();
						long num3 = 1L;
						long num4;
						long num5;
						do
						{
							text += Strings.Trim(Conversion.Hex(Conversion.Int(16f * VBMath.Rnd())));
							text2 += Strings.Trim(Conversions.ToString(Conversion.Int(2f * VBMath.Rnd())));
							num3++;
							num4 = num3;
							num5 = 8L;
						}
						while (num4 <= num5);
						num3 = 0L;
						while (Strings.Len(strData) != 0)
						{
							flag = !flag;
							num3++;
							if (num3 > 8)
							{
								num3 = 1L;
							}
							long num6;
							unchecked
							{
								num6 = Conversions.ToLong(Interaction.IIf(flag, (long)checked(Strings.Asc(Strings.Left(strData, 1)) + Strings.Asc(Strings.Mid(text, (int)num3, 1))), (long)checked(Strings.Asc(Strings.Left(strData, 1)) - Strings.Asc(Strings.Mid(text, (int)num3, 1)))));
							}
							if (num6 > 255)
							{
								num6 -= 255;
							}
							else if (num6 < 0)
							{
								num6 += 255;
							}
							text3 += Strings.Right(new string('0', 2) + Conversion.Hex(num6), 2);
							strData = Strings.Right(strData, Strings.Len(strData) - 1);
						}
						num3 = 1L;
						long num7;
						do
						{
							text3 = ((Operators.CompareString(Strings.Mid(text2, (int)num3, 1), "1", TextCompare: false) != 0) ? (text3 + Strings.Mid(text, (int)num3, 1)) : (Strings.Mid(text, (int)num3, 1) + text3));
							num3++;
							num7 = num3;
							num5 = 8L;
						}
						while (num7 <= num5);
						text4 = Strings.Right(new string('0', 2) + Conversion.Hex(BinaryToDouble(text2)), 2) + text3;
						break;
					}
					case 503:
						num = -1;
						switch (num2)
						{
						case 2:
							break;
						default:
							goto IL_0231;
						}
						break;
					}
				}
				catch (Exception obj) when ((obj is Exception) & (num2 != 0) & (num == 0))
				{
					ProjectData.SetProjectError((Exception)obj);
					try0001_dispatch = 503;
					continue;
				}
				break;
				IL_0231:
				throw ProjectData.CreateProjectError(-2146828237);
			}
			string result = text4;
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static string EncryptWithClipper(string strData, string strCryptKey)
	{
		string text2 = default(string);
		if (Strings.Len(strData) > 0)
		{
			InitCrypt(ref strCryptKey);
			while (Strings.Len(strData) != 0)
			{
				string text = "";
				if (Strings.Len(strData) > 6)
				{
					text = Strings.Left(strData, 6);
					strData = Strings.Right(strData, checked(Strings.Len(strData) - 6));
				}
				else
				{
					text = Strings.Left(strData + Strings.Space(6), 6);
					strData = "";
				}
				if (Strings.Len(text) > 0)
				{
					text2 += PerformClipperEncryption(text);
				}
			}
		}
		return text2;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public static string EncryptWithCSP(string strData, string strCryptKey)
	{
		int try0001_dispatch = -1;
		int num2 = default(int);
		string text2 = default(string);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
				{
					ProjectData.ClearProjectError();
					num2 = 2;
					if (!EncryptionCSPConnect())
					{
						break;
					}
					long num3 = 0L;
					string strCryptKey2 = strCryptKey + Conversions.ToString(num3);
					string text = EncryptDecrypt(strData, strCryptKey2, Encrypt: true);
					while (true)
					{
						if ((Strings.InStr(1, text, "\r") > 0) | (Strings.InStr(1, text, "\n") > 0) | (Strings.InStr(1, text, "\0") > 0) | (Strings.InStr(1, text, "\t") > 0))
						{
							num3 = checked(num3 + 1);
							strCryptKey2 = strCryptKey + Conversions.ToString(num3);
							text = EncryptDecrypt(strData, strCryptKey2, Encrypt: true);
							if (num3 == 99999999)
							{
								Information.Err().Raise(-2147220505, "EncryptWithCSP", "This Data cannot be successfully encrypted");
								text2 = "";
								break;
							}
							continue;
						}
						text2 = EncryptNumber(num3) + text;
						EncryptionCSPDisconnect();
						break;
					}
					break;
				}
				case 237:
					num = -1;
					switch (num2)
					{
					case 2:
						break;
					default:
						goto IL_0127;
					}
					break;
				}
			}
			catch (Exception obj) when ((obj is Exception) & (num2 != 0) & (num == 0))
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 237;
				continue;
			}
			break;
			IL_0127:
			throw ProjectData.CreateProjectError(-2146828237);
		}
		string result = text2;
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string GetCSPDetails()
	{
		checked
		{
			string text = default(string);
			if (EncryptionCSPConnect())
			{
				if (lngCryptProvider == 0)
				{
					text = "Not connected to CSP";
				}
				else
				{
					long pdwDataLen = 1000L;
					byte[] bytData = new byte[(int)pdwDataLen + 1];
					long hProv = lngCryptProvider;
					long dwParam = 4L;
					byte[] array = bytData;
					byte[] array2 = array;
					int num = 0;
					VariantType pbData = unchecked((VariantType)array2[num]);
					long num2 = CryptGetProvParam(hProv, dwParam, ref pbData, ref pdwDataLen, 0L);
					array[num] = (byte)pbData;
					if (num2 != 0)
					{
						text = "Cryptographic Service Provider name: " + ByteToString(ref bytData, pdwDataLen);
					}
					pdwDataLen = 1000L;
					bytData = new byte[(int)pdwDataLen + 1];
					long hProv2 = lngCryptProvider;
					long dwParam2 = 6L;
					array = bytData;
					byte[] array3 = array;
					num = 0;
					pbData = unchecked((VariantType)array3[num]);
					long num3 = CryptGetProvParam(hProv2, dwParam2, ref pbData, ref pdwDataLen, 0L);
					array[num] = (byte)pbData;
					if (num3 != 0)
					{
						text = text + "\r\nKey Container name: " + ByteToString(ref bytData, pdwDataLen);
					}
					EncryptionCSPDisconnect();
				}
			}
			else
			{
				text = "Not connected to CSP";
			}
			return text;
		}
	}

	private static long DecryptNumber(string strData)
	{
		long num = 1L;
		checked
		{
			long num2 = default(long);
			long num3;
			long num4;
			do
			{
				num2 = 10 * num2 + (Strings.Asc(Strings.Mid(strData, (int)num, 1)) - Strings.Asc(Strings.Mid("16006833", (int)num, 1)));
				num++;
				num3 = num;
				num4 = 8L;
			}
			while (num3 <= num4);
			return num2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private static string EncryptDecrypt(string strData, string strCryptKey, bool Encrypt)
	{
		string result = default(string);
		if (lngCryptProvider == 0)
		{
			Information.Err().Raise(-2147220505, "EncryptDecrypt", "Not connected to CSP");
		}
		else
		{
			long phHash = default(long);
			if (CryptCreateHash(lngCryptProvider, 32771L, 0L, 0L, ref phHash) == 0)
			{
				Information.Err().Raise(-2147220505, "EncryptDecrypt", "Error during CryptCreateHash.");
			}
			if (CryptHashData(phHash, ref strCryptKey, Strings.Len(strCryptKey), 0L) == 0)
			{
				Information.Err().Raise(-2147220505, "EncryptDecrypt", "Error during CryptHashData.");
			}
			long phKey = default(long);
			if (CryptDeriveKey(lngCryptProvider, 26625L, phHash, 0L, ref phKey) == 0)
			{
				Information.Err().Raise(-2147220505, "EncryptDecrypt", "Error during CryptDeriveKey!");
			}
			string pbData = strData;
			long pdwDataLen = Strings.Len(strData);
			if (Encrypt)
			{
				if (CryptEncrypt(phKey, 0L, 1L, 0L, ref pbData, ref pdwDataLen, pdwDataLen) == 0)
				{
					Information.Err().Raise(-2147220505, "EncryptDecrypt", "Error during CryptEncrypt.");
				}
			}
			else if (CryptDecrypt(phKey, 0L, 1L, 0L, ref pbData, ref pdwDataLen) == 0)
			{
				Information.Err().Raise(-2147220505, "EncryptDecrypt", "Error during CryptDecrypt.");
			}
			result = Strings.Mid(pbData, 1, checked((int)pdwDataLen));
			if (phKey != 0)
			{
				CryptDestroyKey(phKey);
			}
			if (phHash != 0)
			{
				CryptDestroyHash(phHash);
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private static bool EncryptionCSPConnect()
	{
		if (Strings.Len(strKeyContainer) == 0)
		{
			strKeyContainer = "FastTrack";
		}
		string pszProvider = "Microsoft Base Cryptographic Provider v1.0";
		if (CryptAcquireContext(ref lngCryptProvider, ref strKeyContainer, ref pszProvider, 1L, 8L) == 0)
		{
			string pszProvider2 = "Microsoft Base Cryptographic Provider v1.0";
			if (CryptAcquireContext(ref lngCryptProvider, ref strKeyContainer, ref pszProvider2, 1L, 0L) == 0)
			{
				Information.Err().Raise(-2147220505, "EncryptionCSPConnect", "Error during CryptAcquireContext for a new key container.\r\nA container with this name probably already exists.");
				return false;
			}
		}
		return true;
	}

	private static string EncryptNumber(long lngData)
	{
		string str = Strings.Format(lngData, "00000000");
		long num = 1L;
		checked
		{
			string text = default(string);
			long num2;
			long num3;
			do
			{
				text += Conversions.ToString(Strings.Chr((int)Math.Round((double)Strings.Asc(Strings.Mid("16006833", (int)num, 1)) + Conversion.Val(Strings.Mid(str, (int)num, 1)))));
				num++;
				num2 = num;
				num3 = 8L;
			}
			while (num2 <= num3);
			return text;
		}
	}

	private static void EncryptionCSPDisconnect()
	{
		if (lngCryptProvider != 0)
		{
			CryptReleaseContext(lngCryptProvider, 0L);
		}
	}

	private static void InitCrypt(ref string strEncryptionKey)
	{
		string[] array = new string[256]
		{
			"A3", "D7", "09", "83", "F8", "48", "F6", "F4", "B3", "21",
			"15", "78", "99", "B1", "AF", "F9", "E7", "2D", "4D", "8A",
			"CE", "4C", "CA", "2E", "52", "95", "D9", "1E", "4E", "38",
			"44", "28", "0A", "DF", "02", "A0", "17", "F1", "60", "68",
			"12", "B7", "7A", "C3", "E9", "FA", "3D", "53", "96", "84",
			"6B", "BA", "F2", "63", "9A", "19", "7C", "AE", "E5", "F5",
			"F7", "16", "6A", "A2", "39", "B6", "7B", "0F", "C1", "93",
			"81", "1B", "EE", "B4", "1A", "EA", "D0", "91", "2F", "B8",
			"55", "B9", "DA", "85", "3F", "41", "BF", "E0", "5A", "58",
			"80", "5F", "66", "0B", "D8", "90", "35", "D5", "C0", "A7",
			"33", "06", "65", "69", "45", "00", "94", "56", "6D", "98",
			"9B", "76", "97", "FC", "B2", "C2", "B0", "FE", "DB", "20",
			"E1", "EB", "D6", "E4", "DD", "47", "4A", "1D", "42", "ED",
			"9E", "6E", "49", "3C", "CD", "43", "27", "D2", "07", "D4",
			"DE", "C7", "67", "18", "89", "CB", "30", "1F", "8D", "C6",
			"8F", "AA", "C8", "74", "DC", "C9", "5D", "5C", "31", "A4",
			"70", "88", "61", "2C", "9F", "0D", "2B", "87", "50", "82",
			"54", "64", "26", "7D", "03", "40", "34", "4B", "1C", "73",
			"D1", "C4", "FD", "3B", "CC", "FB", "7F", "AB", "E6", "3E",
			"5B", "A5", "AD", "04", "23", "9C", "14", "51", "22", "F0",
			"29", "79", "71", "7E", "FF", "8C", "0E", "E2", "0C", "EF",
			"BC", "72", "75", "6F", "37", "A1", "EC", "D3", "8E", "62",
			"8B", "86", "10", "E8", "08", "77", "11", "BE", "92", "4F",
			"24", "C5", "32", "36", "9D", "CF", "F3", "A6", "BB", "AC",
			"5E", "6C", "A9", "13", "57", "25", "B5", "E3", "BD", "A8",
			"3A", "01", "05", "59", "2A", "46"
		};
		avarSeedValues = array;
		SetKey(strEncryptionKey);
	}

	private static string PerformClipperDecryption(string strData)
	{
		int try0001_dispatch = -1;
		checked
		{
			int num2 = default(int);
			string[,] array = default(string[,]);
			int num = default(int);
			int num3 = default(int);
			string text = default(string);
			long num5 = default(long);
			byte[] array2 = default(byte[]);
			string text2 = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					long num6;
					long num8;
					long num9;
					long num10;
					long num11;
					long num7;
					switch (try0001_dispatch)
					{
					default:
						num2 = 1;
						array = new string[5, 33];
						goto IL_000d;
					case 1511:
						{
							num = num2;
							switch ((num3 <= -2) ? 1 : num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0001;
							}
							int num4 = unchecked(num + 1);
							num = 0;
							switch (num4)
							{
							case 1:
								break;
							case 2:
								goto IL_000d;
							case 3:
								goto IL_0018;
							case 4:
								goto IL_0021;
							case 5:
								goto IL_0035;
							case 6:
								goto IL_0049;
							case 7:
								goto IL_005e;
							case 8:
								goto IL_0073;
							case 9:
								goto IL_007e;
							case 10:
								goto IL_008a;
							case 11:
								goto IL_0091;
							case 12:
								goto IL_009e;
							case 13:
								goto IL_00b2;
							case 14:
								goto IL_00b9;
							case 15:
								goto IL_00e4;
							case 16:
								goto IL_0136;
							case 17:
								goto IL_0157;
							case 18:
								goto IL_0178;
							case 19:
								goto IL_0189;
							case 20:
								goto IL_019a;
							case 21:
								goto IL_01b0;
							case 22:
								goto IL_01b7;
							case 23:
								goto IL_01e2;
							case 24:
								goto IL_0203;
							case 25:
								goto IL_0224;
							case 26:
								goto IL_026c;
							case 27:
								goto IL_027d;
							case 28:
								goto IL_028e;
							case 29:
								goto IL_02a4;
							case 30:
								goto IL_02ab;
							case 31:
								goto IL_02d6;
							case 32:
								goto IL_0328;
							case 33:
								goto IL_0349;
							case 34:
								goto IL_036a;
							case 35:
								goto IL_037b;
							case 36:
								goto IL_038c;
							case 37:
								goto IL_03a2;
							case 38:
								goto IL_03a9;
							case 39:
								goto IL_03d4;
							case 40:
								goto IL_03f5;
							case 41:
								goto IL_0416;
							case 42:
								goto IL_045e;
							case 43:
								goto IL_046f;
							case 44:
								goto IL_0480;
							case 45:
								goto IL_0496;
							case 46:
								goto IL_04c6;
							case 47:
								goto IL_04e0;
							case 48:
							case 49:
								goto end_IL_0001_2;
							default:
								goto end_IL_0001;
							case 50:
								goto end_IL_0001_3;
							}
							goto default;
						}
						IL_0496:
						num2 = 45;
						text = HexToString(array[1, 0] + array[2, 0] + array[3, 0] + array[4, 0]);
						goto IL_04c6;
						IL_04c6:
						num2 = 46;
						if (Strings.InStr(text, "\0") <= 0)
						{
							break;
						}
						goto IL_04e0;
						IL_0480:
						num2 = 44;
						num5++;
						num6 = num5;
						num7 = 8L;
						if (num6 <= num7)
						{
							goto IL_03a9;
						}
						goto IL_0496;
						IL_04e0:
						num2 = 47;
						text = Strings.Left(text, Strings.InStr(text, "\0") - 1);
						break;
						IL_000d:
						num2 = 2;
						array2 = new byte[33];
						goto IL_0018;
						IL_0018:
						ProjectData.ClearProjectError();
						num3 = -2;
						goto IL_0021;
						IL_0021:
						num2 = 4;
						array[1, 32] = Strings.Mid(strData, 1, 4);
						goto IL_0035;
						IL_0035:
						num2 = 5;
						array[2, 32] = Strings.Mid(strData, 5, 4);
						goto IL_0049;
						IL_0049:
						num2 = 6;
						array[3, 32] = Strings.Mid(strData, 9, 4);
						goto IL_005e;
						IL_005e:
						num2 = 7;
						array[4, 32] = Strings.Mid(strData, 13, 4);
						goto IL_0073;
						IL_0073:
						num2 = 8;
						lngSeedLevel = 32L;
						goto IL_007e;
						IL_007e:
						num2 = 9;
						lngDecryptPointer = 31L;
						goto IL_008a;
						IL_008a:
						num2 = 10;
						num5 = 0L;
						goto IL_0091;
						IL_0091:
						num2 = 11;
						array2[(int)num5] = (byte)(num5 + 1);
						goto IL_009e;
						IL_009e:
						num2 = 12;
						num5++;
						num8 = num5;
						num7 = 32L;
						if (num8 <= num7)
						{
							goto IL_0091;
						}
						goto IL_00b2;
						IL_00b2:
						num2 = 13;
						num5 = 1L;
						goto IL_00b9;
						IL_00b9:
						num2 = 14;
						array[1, (int)(lngSeedLevel - 1)] = PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_00e4;
						IL_00e4:
						num2 = 15;
						array[2, (int)(lngSeedLevel - 1)] = PerformXOR(PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey), PerformXOR(array[3, (int)lngSeedLevel], Conversion.Hex(array2[(int)(lngSeedLevel - 1)])));
						goto IL_0136;
						IL_0136:
						num2 = 16;
						array[3, (int)(lngSeedLevel - 1)] = array[4, (int)lngSeedLevel];
						goto IL_0157;
						IL_0157:
						num2 = 17;
						array[4, (int)(lngSeedLevel - 1)] = array[1, (int)lngSeedLevel];
						goto IL_0178;
						IL_0178:
						num2 = 18;
						lngDecryptPointer--;
						goto IL_0189;
						IL_0189:
						num2 = 19;
						lngSeedLevel--;
						goto IL_019a;
						IL_019a:
						num2 = 20;
						num5++;
						num9 = num5;
						num7 = 8L;
						if (num9 <= num7)
						{
							goto IL_00b9;
						}
						goto IL_01b0;
						IL_01b0:
						num2 = 21;
						num5 = 1L;
						goto IL_01b7;
						IL_01b7:
						num2 = 22;
						array[1, (int)(lngSeedLevel - 1)] = PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_01e2;
						IL_01e2:
						num2 = 23;
						array[2, (int)(lngSeedLevel - 1)] = array[3, (int)lngSeedLevel];
						goto IL_0203;
						IL_0203:
						num2 = 24;
						array[3, (int)(lngSeedLevel - 1)] = array[4, (int)lngSeedLevel];
						goto IL_0224;
						IL_0224:
						num2 = 25;
						array[4, (int)(lngSeedLevel - 1)] = PerformXOR(PerformXOR(array[1, (int)lngSeedLevel], array[2, (int)lngSeedLevel]), Conversion.Hex(array2[(int)(lngSeedLevel - 1)]));
						goto IL_026c;
						IL_026c:
						num2 = 26;
						lngDecryptPointer--;
						goto IL_027d;
						IL_027d:
						num2 = 27;
						lngSeedLevel--;
						goto IL_028e;
						IL_028e:
						num2 = 28;
						num5++;
						num10 = num5;
						num7 = 8L;
						if (num10 <= num7)
						{
							goto IL_01b7;
						}
						goto IL_02a4;
						IL_02a4:
						num2 = 29;
						num5 = 1L;
						goto IL_02ab;
						IL_02ab:
						num2 = 30;
						array[1, (int)(lngSeedLevel - 1)] = PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_02d6;
						IL_02d6:
						num2 = 31;
						array[2, (int)(lngSeedLevel - 1)] = PerformXOR(PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey), PerformXOR(array[3, (int)lngSeedLevel], Conversion.Hex(array2[(int)(lngSeedLevel - 1)])));
						goto IL_0328;
						IL_0328:
						num2 = 32;
						array[3, (int)(lngSeedLevel - 1)] = array[4, (int)lngSeedLevel];
						goto IL_0349;
						IL_0349:
						num2 = 33;
						array[4, (int)(lngSeedLevel - 1)] = array[1, (int)lngSeedLevel];
						goto IL_036a;
						IL_036a:
						num2 = 34;
						lngDecryptPointer--;
						goto IL_037b;
						IL_037b:
						num2 = 35;
						lngSeedLevel--;
						goto IL_038c;
						IL_038c:
						num2 = 36;
						num5++;
						num11 = num5;
						num7 = 8L;
						if (num11 <= num7)
						{
							goto IL_02ab;
						}
						goto IL_03a2;
						IL_03a2:
						num2 = 37;
						num5 = 1L;
						goto IL_03a9;
						IL_03a9:
						num2 = 38;
						array[1, (int)(lngSeedLevel - 1)] = PerformClipperDecryptionChunk(array[2, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_03d4;
						IL_03d4:
						num2 = 39;
						array[2, (int)(lngSeedLevel - 1)] = array[3, (int)lngSeedLevel];
						goto IL_03f5;
						IL_03f5:
						num2 = 40;
						array[3, (int)(lngSeedLevel - 1)] = array[4, (int)lngSeedLevel];
						goto IL_0416;
						IL_0416:
						num2 = 41;
						array[4, (int)(lngSeedLevel - 1)] = PerformXOR(PerformXOR(array[1, (int)lngSeedLevel], array[2, (int)lngSeedLevel]), Conversion.Hex(array2[(int)(lngSeedLevel - 1)]));
						goto IL_045e;
						IL_045e:
						num2 = 42;
						lngDecryptPointer--;
						goto IL_046f;
						IL_046f:
						num2 = 43;
						lngSeedLevel--;
						goto IL_0480;
						end_IL_0001_2:
						break;
					}
					num2 = 49;
					text2 = text;
					break;
					end_IL_0001:;
				}
				catch (Exception obj) when ((obj is Exception) & (num3 != 0) & (num == 0))
				{
					ProjectData.SetProjectError((Exception)obj);
					try0001_dispatch = 1511;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0001_3:
				break;
			}
			string result = text2;
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private static string PerformClipperDecryptionChunk(string strData, ref string[] strEncryptionKey)
	{
		string[] array = new string[7]
		{
			null,
			null,
			null,
			null,
			null,
			Strings.Mid(strData, 1, 2),
			Strings.Mid(strData, 3, 2)
		};
		checked
		{
			string strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[5], strEncryptionKey[(int)(4 * lngDecryptPointer + 3)]))) }, null));
			array[4] = PerformXOR(strData2, array[6]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[4], strEncryptionKey[(int)(4 * lngDecryptPointer + 2)]))) }, null));
			array[3] = PerformXOR(strData2, array[5]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[3], strEncryptionKey[(int)(4 * lngDecryptPointer + 1)]))) }, null));
			array[2] = PerformXOR(strData2, array[4]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[2], strEncryptionKey[(int)(4 * lngDecryptPointer)]))) }, null));
			array[1] = PerformXOR(strData2, array[3]);
			return array[1] + array[2];
		}
	}

	private static string PerformClipperEncryption(string strData)
	{
		int try0001_dispatch = -1;
		checked
		{
			int num2 = default(int);
			string[,] array = default(string[,]);
			int num = default(int);
			int num3 = default(int);
			long num5 = default(long);
			long num6 = default(long);
			string text = default(string);
			while (true)
			{
				try
				{
					/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
					long num7;
					long num9;
					long num10;
					long num11;
					long num8;
					switch (try0001_dispatch)
					{
					default:
						num2 = 1;
						array = new string[5, 33];
						goto IL_000d;
					case 1297:
						{
							num = num2;
							switch ((num3 <= -2) ? 1 : num3)
							{
							case 1:
								break;
							default:
								goto end_IL_0001;
							}
							int num4 = unchecked(num + 1);
							num = 0;
							switch (num4)
							{
							case 1:
								break;
							case 2:
								goto IL_000d;
							case 3:
								goto IL_0016;
							case 4:
								goto IL_0021;
							case 5:
								goto IL_0034;
							case 6:
								goto IL_0047;
							case 7:
								goto IL_005b;
							case 8:
								goto IL_006f;
							case 9:
								goto IL_0079;
							case 10:
								goto IL_0080;
							case 11:
								goto IL_0087;
							case 12:
								goto IL_00cf;
							case 13:
								goto IL_00fa;
							case 14:
								goto IL_011b;
							case 15:
								goto IL_013c;
							case 16:
								goto IL_0145;
							case 17:
								goto IL_0156;
							case 18:
								goto IL_016c;
							case 19:
								goto IL_0173;
							case 20:
								goto IL_0194;
							case 21:
								goto IL_01bf;
							case 22:
								goto IL_01fd;
							case 23:
								goto IL_021e;
							case 24:
								goto IL_0227;
							case 25:
								goto IL_0238;
							case 26:
								goto IL_024e;
							case 27:
								goto IL_0255;
							case 28:
								goto IL_029d;
							case 29:
								goto IL_02c8;
							case 30:
								goto IL_02e9;
							case 31:
								goto IL_030a;
							case 32:
								goto IL_0313;
							case 33:
								goto IL_0324;
							case 34:
								goto IL_033a;
							case 35:
								goto IL_0341;
							case 36:
								goto IL_0362;
							case 37:
								goto IL_038d;
							case 38:
								goto IL_03cb;
							case 39:
								goto IL_03ec;
							case 40:
								goto IL_03f5;
							case 41:
								goto IL_0406;
							case 42:
								goto end_IL_0001_2;
							default:
								goto end_IL_0001;
							case 43:
								goto end_IL_0001_3;
							}
							goto default;
						}
						IL_03ec:
						num2 = 39;
						num5++;
						goto IL_03f5;
						IL_03f5:
						num2 = 40;
						lngSeedLevel++;
						goto IL_0406;
						IL_03cb:
						num2 = 38;
						array[4, (int)(lngSeedLevel + 1)] = array[3, (int)lngSeedLevel];
						goto IL_03ec;
						IL_0406:
						num2 = 41;
						num6++;
						num7 = num6;
						num8 = 8L;
						if (num7 > num8)
						{
							break;
						}
						goto IL_0341;
						IL_000d:
						ProjectData.ClearProjectError();
						num3 = -2;
						goto IL_0016;
						IL_0016:
						num2 = 3;
						strData = StringToHex(strData);
						goto IL_0021;
						IL_0021:
						num2 = 4;
						array[1, 0] = Strings.Mid(strData, 1, 4);
						goto IL_0034;
						IL_0034:
						num2 = 5;
						array[2, 0] = Strings.Mid(strData, 5, 4);
						goto IL_0047;
						IL_0047:
						num2 = 6;
						array[3, 0] = Strings.Mid(strData, 9, 4);
						goto IL_005b;
						IL_005b:
						num2 = 7;
						array[4, 0] = Strings.Mid(strData, 13, 4);
						goto IL_006f;
						IL_006f:
						num2 = 8;
						lngSeedLevel = 0L;
						goto IL_0079;
						IL_0079:
						num2 = 9;
						num5 = 1L;
						goto IL_0080;
						IL_0080:
						num2 = 10;
						num6 = 1L;
						goto IL_0087;
						IL_0087:
						num2 = 11;
						array[1, (int)(lngSeedLevel + 1)] = PerformXOR(PerformXOR(PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey), array[4, (int)lngSeedLevel]), Conversion.Hex(num5));
						goto IL_00cf;
						IL_00cf:
						num2 = 12;
						array[2, (int)(lngSeedLevel + 1)] = PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_00fa;
						IL_00fa:
						num2 = 13;
						array[3, (int)(lngSeedLevel + 1)] = array[2, (int)lngSeedLevel];
						goto IL_011b;
						IL_011b:
						num2 = 14;
						array[4, (int)(lngSeedLevel + 1)] = array[3, (int)lngSeedLevel];
						goto IL_013c;
						IL_013c:
						num2 = 15;
						num5++;
						goto IL_0145;
						IL_0145:
						num2 = 16;
						lngSeedLevel++;
						goto IL_0156;
						IL_0156:
						num2 = 17;
						num6++;
						num9 = num6;
						num8 = 8L;
						if (num9 <= num8)
						{
							goto IL_0087;
						}
						goto IL_016c;
						IL_016c:
						num2 = 18;
						num6 = 1L;
						goto IL_0173;
						IL_0173:
						num2 = 19;
						array[1, (int)(lngSeedLevel + 1)] = array[4, (int)lngSeedLevel];
						goto IL_0194;
						IL_0194:
						num2 = 20;
						array[2, (int)(lngSeedLevel + 1)] = PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_01bf;
						IL_01bf:
						num2 = 21;
						array[3, (int)(lngSeedLevel + 1)] = PerformXOR(PerformXOR(array[1, (int)lngSeedLevel], array[2, (int)lngSeedLevel]), Conversion.Hex(num5));
						goto IL_01fd;
						IL_01fd:
						num2 = 22;
						array[4, (int)(lngSeedLevel + 1)] = array[3, (int)lngSeedLevel];
						goto IL_021e;
						IL_021e:
						num2 = 23;
						num5++;
						goto IL_0227;
						IL_0227:
						num2 = 24;
						lngSeedLevel++;
						goto IL_0238;
						IL_0238:
						num2 = 25;
						num6++;
						num10 = num6;
						num8 = 8L;
						if (num10 <= num8)
						{
							goto IL_0173;
						}
						goto IL_024e;
						IL_024e:
						num2 = 26;
						num6 = 1L;
						goto IL_0255;
						IL_0255:
						num2 = 27;
						array[1, (int)(lngSeedLevel + 1)] = PerformXOR(PerformXOR(PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey), array[4, (int)lngSeedLevel]), Conversion.Hex(num5));
						goto IL_029d;
						IL_029d:
						num2 = 28;
						array[2, (int)(lngSeedLevel + 1)] = PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_02c8;
						IL_02c8:
						num2 = 29;
						array[3, (int)(lngSeedLevel + 1)] = array[2, (int)lngSeedLevel];
						goto IL_02e9;
						IL_02e9:
						num2 = 30;
						array[4, (int)(lngSeedLevel + 1)] = array[3, (int)lngSeedLevel];
						goto IL_030a;
						IL_030a:
						num2 = 31;
						num5++;
						goto IL_0313;
						IL_0313:
						num2 = 32;
						lngSeedLevel++;
						goto IL_0324;
						IL_0324:
						num2 = 33;
						num6++;
						num11 = num6;
						num8 = 8L;
						if (num11 <= num8)
						{
							goto IL_0255;
						}
						goto IL_033a;
						IL_033a:
						num2 = 34;
						num6 = 1L;
						goto IL_0341;
						IL_0341:
						num2 = 35;
						array[1, (int)(lngSeedLevel + 1)] = array[4, (int)lngSeedLevel];
						goto IL_0362;
						IL_0362:
						num2 = 36;
						array[2, (int)(lngSeedLevel + 1)] = PerformClipperEncryptionChunk(array[1, (int)lngSeedLevel], ref astrEncryptionKey);
						goto IL_038d;
						IL_038d:
						num2 = 37;
						array[3, (int)(lngSeedLevel + 1)] = PerformXOR(PerformXOR(array[1, (int)lngSeedLevel], array[2, (int)lngSeedLevel]), Conversion.Hex(num5));
						goto IL_03cb;
						end_IL_0001_2:
						break;
					}
					num2 = 42;
					text = array[1, 32] + array[2, 32] + array[3, 32] + array[4, 32];
					break;
					end_IL_0001:;
				}
				catch (Exception obj) when ((obj is Exception) & (num3 != 0) & (num == 0))
				{
					ProjectData.SetProjectError((Exception)obj);
					try0001_dispatch = 1297;
					continue;
				}
				throw ProjectData.CreateProjectError(-2146828237);
				continue;
				end_IL_0001_3:
				break;
			}
			string result = text;
			if (num != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private static string PerformClipperEncryptionChunk(string strData, ref string[] strEncryptionKey)
	{
		string[] array = new string[7]
		{
			null,
			Strings.Mid(strData, 1, 2),
			Strings.Mid(strData, 3, 2),
			null,
			null,
			null,
			null
		};
		checked
		{
			string strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[2], strEncryptionKey[(int)(4 * lngSeedLevel)]))) }, null));
			array[3] = PerformXOR(strData2, array[1]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[3], strEncryptionKey[(int)(4 * lngSeedLevel + 1)]))) }, null));
			array[4] = PerformXOR(strData2, array[2]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[4], strEncryptionKey[(int)(4 * lngSeedLevel + 2)]))) }, null));
			array[5] = PerformXOR(strData2, array[3]);
			strData2 = Conversions.ToString(NewLateBinding.LateIndexGet(avarSeedValues, new object[1] { (byte)Math.Round(PerformTranslation(PerformXOR(array[5], strEncryptionKey[(int)(4 * lngSeedLevel + 3)]))) }, null));
			array[6] = PerformXOR(strData2, array[4]);
			return array[5] + array[6];
		}
	}

	private static double PerformTranslation(string strData)
	{
		string str = strData;
		str = Strings.Right(str, 8);
		checked
		{
			string str2 = new string('0', 8 - Strings.Len(str)) + str;
			str = "";
			long num = 1L;
			long num6;
			long num5;
			do
			{
				long num2 = (long)Math.Round(Conversion.Val("&H" + Strings.Mid(str2, (int)num, 1)));
				long num3 = 3L;
				long num4;
				do
				{
					str = (((num2 & (long)Math.Round(Math.Pow(2.0, num3))) == 0) ? (str + "0") : (str + "1"));
					num3 += -1;
					num4 = num3;
					num5 = 0L;
				}
				while (num4 >= num5);
				num++;
				num6 = num;
				num5 = 8L;
			}
			while (num6 <= num5);
			double num7 = 0.0;
			num = Strings.Len(str);
			while (true)
			{
				long num8 = num;
				num5 = 1L;
				if (num8 < num5)
				{
					break;
				}
				if (Operators.CompareString(Strings.Mid(str, (int)num, 1), "1", TextCompare: false) == 0)
				{
					long num9 = 1L;
					long num10 = Strings.Len(str) - num;
					long num11 = 2L;
					while (num10 > 0)
					{
						unchecked
						{
							while ((double)num10 / 2.0 == (double)(num10 / 2))
							{
								num11 = checked(num11 * num11) % 255;
								num10 = checked((long)Math.Round((double)num10 / 2.0));
							}
							num9 = checked(num11 * num9) % 255;
						}
						num10--;
					}
					num7 += (double)num9;
				}
				num += -1;
			}
			return num7;
		}
	}

	private static string PerformXOR(string strData, string strMask)
	{
		checked
		{
			long num = Strings.Len(strData) - Strings.Len(strMask);
			string text = default(string);
			if (num < 0)
			{
				text = Strings.Left(strMask, (int)Math.Abs(num));
				strMask = Strings.Mid(strMask, (int)(Math.Abs(num) + 1));
			}
			else if (num > 0)
			{
				text = Strings.Left(strData, (int)Math.Abs(num));
				strData = Strings.Mid(strData, (int)(num + 1));
			}
			long num2 = 1L;
			long num3 = Strings.Len(strData);
			long num4 = num2;
			while (true)
			{
				long num5 = num4;
				long num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				text += Conversion.Hex((long)Math.Round(Conversion.Val("&H" + Strings.Mid(strData, (int)num4, 1))) ^ (long)Math.Round(Conversion.Val("&H" + Strings.Mid(strMask, (int)num4, 1))));
				num4++;
			}
			return Strings.Right(text, 8);
		}
	}

	private static void SetKey(string strEncryptionKey)
	{
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				if (num == 130)
				{
					astrEncryptionKey[num + 0] = Strings.Mid(strEncryptionKey, 1, 2);
					astrEncryptionKey[num + 1] = Strings.Mid(strEncryptionKey, 3, 2);
				}
				else
				{
					astrEncryptionKey[num + 0] = Strings.Mid(strEncryptionKey, 1, 2);
					astrEncryptionKey[num + 1] = Strings.Mid(strEncryptionKey, 3, 2);
					astrEncryptionKey[num + 2] = Strings.Mid(strEncryptionKey, 5, 2);
					astrEncryptionKey[num + 3] = Strings.Mid(strEncryptionKey, 7, 2);
					astrEncryptionKey[num + 4] = Strings.Mid(strEncryptionKey, 9, 2);
					astrEncryptionKey[num + 5] = Strings.Mid(strEncryptionKey, 11, 2);
					astrEncryptionKey[num + 6] = Strings.Mid(strEncryptionKey, 13, 2);
					astrEncryptionKey[num + 7] = Strings.Mid(strEncryptionKey, 15, 2);
					astrEncryptionKey[num + 8] = Strings.Mid(strEncryptionKey, 17, 2);
					astrEncryptionKey[num + 9] = Strings.Mid(strEncryptionKey, 19, 2);
				}
				num += 10;
				num2 = num;
				num3 = 131;
			}
			while (num2 <= num3);
		}
	}

	private static double BinaryToDouble(string strData)
	{
		checked
		{
			double num = default(double);
			long num2 = default(long);
			while (Strings.Len(strData) != 0)
			{
				num = Conversions.ToDouble(Operators.AddObject(num, Interaction.IIf(Operators.CompareString(Strings.Right(strData, 1), "1", TextCompare: false) == 0, Math.Pow(2.0, num2), 0)));
				strData = Strings.Left(strData, Strings.Len(strData) - 1);
				num2++;
			}
			return num;
		}
	}

	private static string DoubleToBinary(double dblData)
	{
		checked
		{
			long num = default(long);
			string text = default(string);
			for (; !(Math.Pow(2.0, num) > dblData); num++)
			{
				text = Conversions.ToString(Operators.AddObject(Interaction.IIf(((long)Math.Round(Math.Pow(2.0, num)) & (long)Math.Round(dblData)) > 0, "1", "0"), text));
			}
			return text;
		}
	}

	private static string HexToString(string strData)
	{
		checked
		{
			string text = default(string);
			while (Strings.Len(strData) >= 2)
			{
				text += Conversions.ToString(Strings.Chr((int)Conversions.ToLong("&H" + Strings.Left(strData, 2))));
				strData = Strings.Right(strData, Strings.Len(strData) - 2);
			}
			return text;
		}
	}

	private static string StringToHex(string strData)
	{
		string text = default(string);
		while (Strings.Len(strData) != 0)
		{
			text += Strings.Right(new string('0', 2) + Conversion.Hex(Strings.Asc(Strings.Left(strData, 1))), 2);
			strData = Strings.Right(strData, checked(Strings.Len(strData) - 1));
		}
		return text;
	}

	private static string ByteToString(ref byte[] bytData, long lngDataLength)
	{
		long num = Information.LBound(bytData);
		checked
		{
			long num2 = Information.LBound(bytData) + lngDataLength;
			long num3 = num;
			string text = default(string);
			while (true)
			{
				long num4 = num3;
				long num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				text += Conversions.ToString(Strings.Chr(bytData[(int)num3]));
				num3++;
			}
			return text;
		}
	}

	/// <summary>
	///   CR#5557 Farooq-H   Event log:replace event log enteries with database table wherever it is used in candela 
	///  </summary>applica
	///  <param name="LogEventName"> Here we gave the information about The key name i.e it can be the event log name  </param>
	/// <param name="MessageEventString"> it will be used for the information which we want to save as a message like we save message in event log  </param>
	/// <remarks> This function will be used where we want to make event log in candela and alse we will replace the existing Event log with this funtion 
	///  CR Desc:  Event log:replace event log enteries with database table wherever it is used in candela Also change the reports which build from event log   </remarks>
	public static void BuildEventLog(string LogEventName, string MessageEventString, string ConnectionString)
	{
		SqlConnection sqlConnection = new SqlConnection();
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = "INSERT INTO tblEventLog([LogEventName],[LogMessage] ,[LogDate]) VALUES('" + LogEventName.ToString().Trim().Replace("'", "''") + "' , '" + MessageEventString.ToString().Trim().Replace("'", "''") + "', getdate() )";
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			try
			{
				sqlCommand.CommandText = "insert  into tblssb_errorlog ( ErrMsg , TimeStamp , ErrDescription ) values ( 'Error Due To Event log Entry in Table tblEventLog'  , getdate() , '" + ex2.Message.ToString().Trim().Replace("'", "''") + "' )";
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static DataTable GetSystemEventLog(string LogEventName, string ConnectionString)
	{
		try
		{
			string selectCommandText = " SELECT   LogDate as [Time] ,  LogMessage as [Detail]  FROM tblEventLog WHERE LogEventName = '" + LogEventName.ToString().Trim() + "'  order by Logid desc ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, ConnectionString);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static void DeleteEventLog(string LogEventName, string ConnectionString)
	{
		SqlConnection sqlConnection = new SqlConnection();
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandText = " Delete From TblEventLog where  LogEventName = '" + LogEventName.ToString().Trim() + "' ";
			sqlCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static void SendMailForAutoAlert(string strTo, string strCC, string strBCC, string strSubject, string strBody, string strAttachments, bool IS_HTMLFormat)
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)ShowProgressBar_Dynamic("frmSendEmail", 100, "Sending Email");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 10;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 20;
			if (SmtpServer.Trim().Length <= 2)
			{
				frmProgressBar_Dynamic2.Dispose();
				throw new Exception("Problem found in SMTP Server configuration, please check if you have configured server properly");
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 30;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 40;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 50;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 60;
			string connectionString = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text = connectionString;
			if (!text.Contains("Data Source"))
			{
				text = SymmetricEncryption.Decrypt(text, "f");
				connectionString = text;
			}
			if (GetSystemConfigurationValue("MailServerSSL", text) != null && Operators.CompareString(GetSystemConfigurationValue("MailServerSSL", text), "", TextCompare: false) != 0)
			{
				PopSSL = Conversions.ToBoolean(GetSystemConfigurationValue("MailServerSSL", text));
			}
			if (GetSystemConfigurationValue("Pop3Server", text) != null && Operators.CompareString(GetSystemConfigurationValue("Pop3Server", text), "", TextCompare: false) != 0)
			{
				SmtpServer = GetSystemConfigurationValue("Pop3Server", text);
			}
			if (GetSystemConfigurationValue("MailServerPassword", text) != null && Operators.CompareString(GetSystemConfigurationValue("MailServerPassword", text), "", TextCompare: false) != 0)
			{
				string systemConfigurationValue = GetSystemConfigurationValue("MailServerPassword", text);
				PopPassword = DecryptWithALP(systemConfigurationValue);
			}
			int port = checked((int)Math.Round(Conversion.Val(GetSystemConfigurationValue("EmailSMTPPort", text))));
			MailMessage mailMessage = new MailMessage();
			SmtpClient smtpClient = new SmtpClient(SmtpServer);
			mailMessage.Subject = strSubject;
			mailMessage.From = new MailAddress(strTo);
			smtpClient.Credentials = new NetworkCredential(strTo, PopPassword);
			if (strBCC.Trim().Length > 5)
			{
				string[] array = strBCC.Split(';');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (text2.Trim().Length > 5)
					{
						mailMessage.To.Add(new MailAddress(text2.Trim()));
					}
				}
			}
			if (strAttachments.Trim().Length > 2)
			{
				string[] array3 = strAttachments.Split(';');
				string[] array4 = array3;
				foreach (string text3 in array4)
				{
					if (text3.Trim().Length > 2)
					{
						mailMessage.Attachments.Add(new Attachment(text3.Trim()));
					}
				}
			}
			mailMessage.Body = strBody;
			smtpClient.EnableSsl = PopSSL;
			smtpClient.Port = port;
			smtpClient.Send(mailMessage);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 80;
			foreach (Attachment attachment in mailMessage.Attachments)
			{
				attachment.ContentStream.Close();
				attachment.Dispose();
			}
			mailMessage.Attachments.Clear();
			mailMessage.Attachments.Dispose();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 100;
		}
		catch (SmtpFailedRecipientException ex)
		{
			ProjectData.SetProjectError(ex);
			SmtpFailedRecipientException ex2 = ex;
			throw new Exception("The mail server says that there is no mailbox for one or more emails .");
		}
		catch (SmtpException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SmtpException ex4 = ex3;
			Exception baseException = ex4.GetBaseException();
			throw new Exception("Could not send message: " + baseException.Message);
		}
		catch (InvalidOperationException ex5)
		{
			ProjectData.SetProjectError(ex5);
			InvalidOperationException ex6 = ex5;
			throw new Exception("Please provide a correct server name.");
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
		finally
		{
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	public static string GetConfigValueForFBR(string ConfigName, int shop_id = 0)
	{
		try
		{
			string text = "";
			string text2 = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text3 = text2;
			if (!text3.Contains("Data Source"))
			{
				text3 = SymmetricEncryption.Decrypt(text3, "f");
				text2 = text3;
			}
			DataTable dataTable = new DataTable();
			string right = Strings.Right(GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
			if (shop_id != 0)
			{
				string selectCommandText = "select config_value  from tblrcmsconfiguration where config_Name = 'EnableFBRIntegration'";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, text2);
				dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				text = Conversions.ToString(dataTable.Rows[0]["config_value"]);
				text = SymmetricEncryption.Decrypt(text, "f", "EnableFBRIntegration", "MDI").ToString();
				string[] array = Strings.Split(text, "-");
				if (array.Length > 1)
				{
					if (Operators.CompareString(array[0].ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						return SymmetricEncryption.Encrypt(array[0], "f");
					}
				}
				else if (Operators.CompareString(text.ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					return SymmetricEncryption.Encrypt(text, "f");
				}
				selectCommandText = "select config_value , shop_id from tblShopConfiguration where config_Name = 'EnableFBRIntegration' and Shop_Id in (" + Conversions.ToString(shop_id) + ")";
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, text2);
				dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (!Information.IsNothing(dataTable))
				{
					if (dataTable.Rows.Count == 0)
					{
						text = "False";
					}
					else
					{
						text = Conversions.ToString(dataTable.Rows[0]["config_value"]);
						text = SymmetricEncryption.Decrypt(text, "f", "EnableFBRIntegration", "MDI").ToString();
					}
				}
				else
				{
					text = "False";
				}
			}
			else
			{
				string selectCommandText = "select config_value  from tblrcmsconfiguration where config_Name = 'EnableFBRIntegration'";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, text2);
				dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				text = Conversions.ToString(dataTable.Rows[0]["config_value"]);
				text = SymmetricEncryption.Decrypt(text, "f", "EnableFBRIntegration", "MDI").ToString();
			}
			string[] array2 = Strings.Split(text, "-");
			if (array2.Length > 1)
			{
				if (Operators.CompareString(array2[1].ToString(), right, TextCompare: false) == 0)
				{
					return SymmetricEncryption.Encrypt(array2[0], "f");
				}
				return SymmetricEncryption.Encrypt(array2[0], "f");
			}
			return SymmetricEncryption.Encrypt(text, "f");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Error While GetConfigValueForFBR" + ex2.Message);
		}
	}

	public static bool IsConfigurationNameExists(string Key)
	{
		try
		{
			DataView filterDataFromDataTable = GetFilterDataFromDataTable((DataTable)gObjMyAppHashTable[EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()], "[Configuration Name] = '" + Key + "'");
			if (filterDataFromDataTable == null)
			{
				return false;
			}
			if (filterDataFromDataTable.Count == 0)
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

	public static IEnumerable<TcpConnectionInformation> GetActiveTcpConnections(int port)
	{
		object obj = from connection in IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpConnections()
			where connection.LocalEndPoint.Port == port
			select connection;
		return (IEnumerable<TcpConnectionInformation>)obj;
	}
}

