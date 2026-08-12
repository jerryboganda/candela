using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopDAL
{
	[DebuggerNonUserCode]
	public ShopDAL()
	{
	}

	public bool IsValidateForSave(Shop objShop)
	{
		try
		{
			string commandText = "SELECT      shop_name [Shop Name], shop_code [Shop Code], ShopMembershipCode [Shop Membership Code] FROM         tblDefShops  WHERE shop_name = N'" + objShop.ShopName.Replace("'", "''") + "' AND shop_id <> '" + Conversions.ToString(objShop.ShopID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     shop_name [Shop Name], shop_code [Shop Code], ShopMembershipCode [Shop Membership Code] FROM         tblDefShops  WHERE shop_code = N'" + objShop.ShopCode.Replace("'", "''") + "'  AND shop_id <> '" + Conversions.ToString(objShop.ShopID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (!sqlDataReader2.HasRows)
				{
					commandText = "SELECT     shop_name [Shop Name], shop_code [Shop Code], ShopMembershipCode [Shop Membership Code] FROM         tblDefShops  WHERE ShopMembershipCode = '" + objShop.shopMembershipCode.Replace("'", "''") + "'  AND shop_id <> '" + Conversions.ToString(objShop.ShopID) + "'";
					using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (sqlDataReader3.HasRows)
					{
						throw new Exception(global::Utility.Utility.gstrMsgDuplicateCodeshopprefix);
					}
				}
				else if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	public bool IsValidateForDelete(Shop objShop)
	{
		try
		{
			string commandText = "SELECT     shop_id   FROM         tblDefShopEmployees  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
			}
			commandText = "SELECT     shop_id   FROM         tblDefShopCommissionSharing  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
			}
			commandText = "SELECT     shop_id   FROM         tblDefShopCreditCards  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
			}
			commandText = "SELECT     shop_id   FROM         tblShopProductInventory  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
			}
			commandText = "SELECT     shop_id   FROM         tblAccountTransactions  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader5.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
			}
			commandText = "SELECT     shop_id   FROM         tblDefProductInvLevelNBlock  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			using (SqlDataReader sqlDataReader6 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader6.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
				}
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

	private void CreateShopAccounts(SqlTransaction Trans, Shop objShop)
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()], "[Account Name] IN ('Bank Cheque','Customer','Customer Order','Cash Sales','Credit Card','Membership Cash', 'Head Office', 'Bank Account', 'Customer Claims', 'Other', 'Vendor Purchase', 'Vendor Consignment', 'Misc Income')");
			foreach (DataRowView item in filterDataFromDataTable)
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblAccountShopBAB( shop_id, Account_id, budget) values (" + Conversions.ToString(objShop.ShopID), ","), item["Account ID"]), ",0) Select Ident_Current('tblAccountShopBAB')"));
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null)));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblAccountShopBAB( account_shop_BAB_id,shop_id, Account_id, budget) values (" + Conversions.ToString(num), ","), Conversions.ToString(objShop.ShopID)), ","), item["Account ID"]), ",0)"));
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "Insert";
				activityLog.TableName = "tblAccountShopBAB";
				activityLog.SQL = commandText;
				activityLog.ShopID = objShop.ShopID;
				activityLog.UserID = objShop.ActivityLog.UserID;
				UtilityDAL.BuildSQLLog(activityLog, Trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void AddToShopConfiguration(SqlTransaction trans, Shop objShop)
	{
		try
		{
			ActivityLog activityLog = new ActivityLog();
			string selectCommandText = "  SELECT  Config_Name as [Configuration Name]   FROM    tblShopConfiguration   WHERE  SHOP_ID = '" + Conversions.ToString(objShop.ShopID) + "' and   config_name IN ( 'AssemblyConsumptionLevel', 'new_item_in_str_dispatch',  'physical_audit_implement', 'IsMembershipSecurity','isWholeSales', 'isShopAutoClosing','EnableFBRIntegration',   'gl_acc_sale','gl_acc_expense','gl_acc_bank','gl_acc_phy_audit_expense','gl_acc_cash_in_hand','gl_acc_COGS',  'gl_acc_cr_card_rec','gl_shop_code' , 'Shop_Auto_Replication', 'isGLIntegratedForShop',  'isShopBasedVAT','VATPercentage','VATType','PriceIncludesVAT','IsSubtractCustomerDiscount',  'IsSubtractUnitDiscount','IsSubtractMarketingDiscount','IsSubtractAdjustmentDiscount',  'IsDiscountTAGPrice','Customer_Display_Message','GL_Company','OfflinePOS',  'SyncOfflinePosData','IsWebShop','Addtional_Sale_Tax','Shop_Default_Currency','Emp_Attendance','Additional_Sale_Tax_Formula','Pop3Server','EMailFromAddress', 'MailServerUser','MailServerPassword', 'MailServerSSL','Shop_IP_Address','Shop_SQLInst_Name', 'Shop_Window_UserName','Shop_Candela_Path', 'Shop_Windows_Password','Restaurant_Sales','OneLoadUserName','OneLoadPassword','ShopBasedNegativeInventory','HoldInvoiceRestriction', 'ShopReConfiguredDate', 'ShopBasedInvoiceFooter', 'IsShowTagPrice','Shop_PO_Validity_Days','InvoicePrescriptionPath','ShopBasedNegativeInventorySTR','weighing_scale_path', 'RetailTourism','IsMandatoryRetailTourRestriction','txtSaleTaxPercentOnCard','chkSaleTaxOnCard','EnableSalespersonCommissiononNetSale','PrintCustomer''sInfoOnSalesReceipt','FBRPOSServiceFeeItem','Merchant_Store_Id') ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
			sqlDataAdapter.Fill(dataTable);
			bool flag = false;
			foreach (ShopConfiguration shopConfigurationItem in objShop.ShopConfigurationItems)
			{
				flag = false;
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(shopConfigurationItem.ShopConfigurationName.ToString().Trim().ToUpper(), row["Configuration Name"].ToString().Trim().ToUpper()
						.Replace("'", "''"), TextCompare: true) == 0)
					{
						selectCommandText = "UPDATE  tblShopConfiguration set   config_value = '" + shopConfigurationItem.ShopConfigurationValue + "'  WHERE shop_id='" + Conversions.ToString(objShop.ShopID) + "' and config_name='" + shopConfigurationItem.ShopConfigurationName + "'";
						Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, selectCommandText, null)));
						selectCommandText = "  Declare @Config_no int    if not exists (select * from tblshopconfiguration where shop_id=" + Conversions.ToString(objShop.ShopID) + " and config_name ='" + shopConfigurationItem.ShopConfigurationName + "' )     begin      select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(objShop.ShopID) + "  \t   Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)     VALUES (@Config_no," + Conversions.ToString(objShop.ShopID) + ",'" + shopConfigurationItem.ShopConfigurationName + "', '" + shopConfigurationItem.ShopConfigurationValue + "')     End     Else   begin   update tblShopConfiguration set  config_value = '" + shopConfigurationItem.ShopConfigurationValue + "'   where  shop_id= " + Conversions.ToString(objShop.ShopID) + " and config_name ='" + shopConfigurationItem.ShopConfigurationName + "'  End ";
						activityLog.SQLType = "Update";
						activityLog.TableName = "tblShopConfiguration";
						activityLog.SQL = selectCommandText;
						activityLog.ShopID = objShop.ShopID;
						activityLog.UserID = objShop.ActivityLog.UserID;
						UtilityDAL.BuildSQLLog(activityLog, trans);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					selectCommandText = "INSERT INTO tblShopConfiguration (config_no, shop_id, config_name, config_value) values (" + Conversions.ToString(funGetNewConfigNo(trans, objShop)) + "," + Conversions.ToString(objShop.ShopID) + ",'" + shopConfigurationItem.ShopConfigurationName + "','" + shopConfigurationItem.ShopConfigurationValue + "') Select Ident_Current('tblShopConfiguration')";
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, selectCommandText, null)));
					selectCommandText = "  Declare @Config_no int    if not exists (select * from tblshopconfiguration where shop_id=" + Conversions.ToString(objShop.ShopID) + " and config_name ='" + shopConfigurationItem.ShopConfigurationName + "' )     begin      select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(objShop.ShopID) + "  \t   Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)     VALUES (@Config_no," + Conversions.ToString(objShop.ShopID) + ",'" + shopConfigurationItem.ShopConfigurationName + "', '" + shopConfigurationItem.ShopConfigurationValue + "')     End     Else   begin   update tblShopConfiguration set  config_value = '" + shopConfigurationItem.ShopConfigurationValue + "'   where  shop_id= " + Conversions.ToString(objShop.ShopID) + " and config_name ='" + shopConfigurationItem.ShopConfigurationName + "'  End ";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblShopConfiguration";
					activityLog.SQL = selectCommandText;
					activityLog.ShopID = objShop.ShopID;
					activityLog.UserID = objShop.ActivityLog.UserID;
					UtilityDAL.BuildSQLLog(activityLog, trans);
				}
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private int funGetNewConfigNo(SqlTransaction trans, Shop objShop)
	{
		try
		{
			string commandText = "select IsNULL(max(config_no),0)+ 1 [New Configuration No] from tblShopConfiguration  where shop_id ='" + Conversions.ToString(objShop.ShopID) + "'";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool Add(Shop objShop)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into TblDefShops (shop_name, city_id, shop_group_id, shop_priority, shop_type, opening_Date, closing_Date, shop_email,phone1, phone2,sort_order, shop_code, address, comments, ownership, STN_no, NTN_no, Print_STN, print_NTN, STPercentage, ITPercentage, STApplicable, IsReplecatedShop, ShopMembershipCode, IsDisableDataSync, industrycode, EnteredBy, EnteredDate,Setting_Type,RFIDShop,TaxInfo)  values(N'" + objShop.ShopName, "',"), Conversions.ToString(objShop.City.CityID)), ","), Conversions.ToString(objShop.shopGroup.ShopGroupID)), ",'"), Conversions.ToString(objShop.shopPriority.ShopPriorityID)), "','"), Conversions.ToString(objShop.shopType.ShopTypeID)), "','"), Strings.Format(objShop.shopOpeningDate, "dd-MMM-yyyy hh:m tt")), "',"), Interaction.IIf(DateTime.Compare(objShop.shopClosingDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShop.shopClosingDate, "yyyy-MM-dd") + "'")), ",'"), objShop.shopEmail), "','"), objShop.shopPhone1), "','"), objShop.shopPhone2), "',"), objShop.SortOrder), ",N'"), objShop.ShopCode), "',N'"), objShop.shopAddress), "',N'"), objShop.Comments), "','"), objShop.shopOwnerShip), "','"), objShop.shopSTNNo), "','"), objShop.shopNTNNo), "',"), Interaction.IIf(objShop.PrintSTNNo, 1, 0)), ","), Interaction.IIf(objShop.PrintNTNNo, 1, 0)), ","), objShop.STPercentage), ","), objShop.IncomeTaxPercentage), " ,"), Interaction.IIf(objShop.IsSTApplicable, 1, 0)), ", 0, '"), objShop.shopMembershipCode.Trim().Replace("'", "''")), "' ,"), Interaction.IIf(objShop.IsDisableDataSync, 1, 0)), ", N'"), objShop.IndustryCode), "', "), objShop.EnteredBy), ", GetDate() , "), objShop.settingType), ","), Interaction.IIf(objShop.RFIDShop, 1, 0)), ",'"), objShop.TaxInfo), "') "), " Select Ident_Current('TblDefShops')"));
			objShop.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into TblDefShops (shop_id,shop_name, city_id, shop_group_id, shop_priority, shop_type, opening_Date, closing_Date, shop_email,phone1, phone2,sort_order, shop_code, address, comments, ownership, STN_no, NTN_no, Print_STN, print_NTN, STPercentage, ITPercentage, STApplicable, IsReplecatedShop, ShopMembershipCode, IsDisableDataSync, industrycode, EnteredBy, EnteredDate,Setting_Type,RFIDShop,TaxInfo)  values(" + Conversions.ToString(objShop.ShopID), " ,N'"), objShop.ShopName), "',"), Conversions.ToString(objShop.City.CityID)), ","), Conversions.ToString(objShop.shopGroup.ShopGroupID)), ",'"), Conversions.ToString(objShop.shopPriority.ShopPriorityID)), "','"), Conversions.ToString(objShop.shopType.ShopTypeID)), "','"), Strings.Format(objShop.shopOpeningDate, "yyyy-MM-dd")), "',"), Interaction.IIf(DateTime.Compare(objShop.shopClosingDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShop.shopClosingDate, "yyyy-MM-dd") + "'")), ",'"), objShop.shopEmail), "','"), objShop.shopPhone1), "','"), objShop.shopPhone2), "',"), objShop.SortOrder), ",N'"), objShop.ShopCode), "',N'"), objShop.shopAddress), "',N'"), objShop.Comments), "','"), objShop.shopOwnerShip), "','"), objShop.shopSTNNo), "','"), objShop.shopNTNNo), "',"), Interaction.IIf(objShop.PrintSTNNo, 1, 0)), ","), Interaction.IIf(objShop.PrintNTNNo, 1, 0)), ","), objShop.STPercentage), ","), objShop.IncomeTaxPercentage), " ,"), Interaction.IIf(objShop.IsSTApplicable, 1, 0)), ", 0, '"), objShop.shopMembershipCode.Trim().Replace("'", "''")), "' ,"), Interaction.IIf(objShop.IsDisableDataSync, 1, 0)), ", N'"), objShop.IndustryCode), "', "), objShop.EnteredBy), ", GetDate(), "), objShop.settingType), ","), Interaction.IIf(objShop.RFIDShop, 1, 0)), ",'"), objShop.TaxInfo), "') "));
			objShop.ActivityLog.SQLType = "INSERT";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = commandText;
			objShop.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefshops (shop_id,shop_name, city_id, shop_group_id, shop_priority, shop_type, opening_date, closing_date, shop_email,phone1, phone2,sort_order, shop_code, address, comments, ownership, stn_no, ntn_no, print_stn, print_ntn, stpercentage, itpercentage, stapplicable, isreplecatedshop, shopmembershipcode,candela_client_id)  values(" + Conversions.ToString(objShop.ShopID), " ,'"), objShop.ShopName), "',"), Conversions.ToString(objShop.City.CityID)), ","), Conversions.ToString(objShop.shopGroup.ShopGroupID)), ",'"), Conversions.ToString(objShop.shopPriority.ShopPriorityID)), "','"), Conversions.ToString(objShop.shopType.ShopTypeID)), "','"), Strings.Format(objShop.shopOpeningDate, "yyyy-MM-dd HH:mm:ss")), "',"), Interaction.IIf(DateTime.Compare(objShop.shopClosingDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShop.shopClosingDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objShop.shopEmail), "','"), objShop.shopPhone1), "','"), objShop.shopPhone2), "',"), objShop.SortOrder), ",'"), objShop.ShopCode), "','"), objShop.shopAddress), "','"), objShop.Comments), "','"), objShop.shopOwnerShip), "','"), objShop.shopSTNNo), "','"), objShop.shopNTNNo), "',"), Interaction.IIf(objShop.PrintSTNNo, 1, 0)), ","), Interaction.IIf(objShop.PrintNTNNo, 1, 0)), ","), objShop.STPercentage), ","), objShop.IncomeTaxPercentage), " ,"), Interaction.IIf(objShop.IsSTApplicable, 1, 0)), ", 0, '"), objShop.shopMembershipCode.Trim().Replace("'", "\\'")), "', "), global::Utility.Utility.gintWebStoreID), " ) "));
			objShop.ActivityLog.SQLType = "INSERT";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = commandText;
			objShop.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLogForWebstore(objShop.ActivityLog, sqlTransaction);
			CreateShopAccounts(sqlTransaction, objShop);
			AddToShopConfiguration(sqlTransaction, objShop);
			AddCreditCards(sqlTransaction, objShop);
			objShop.ActivityLog.FormAction = "Save";
			objShop.ActivityLog.LogRef = Conversions.ToString(objShop.ShopID);
			objShop.ActivityLog.RefType = "Shop ID";
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildActivityLog(objShop.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Update(Shop objShop)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tbldefshops set   shop_name = N'" + objShop.ShopName, "',"), " shop_group_id = "), Conversions.ToString(objShop.shopGroup.ShopGroupID)), ", city_id = "), Conversions.ToString(objShop.City.CityID)), ", shop_priority = '"), Conversions.ToString(objShop.shopPriority.ShopPriorityID)), "', shop_type = '"), Conversions.ToString(objShop.shopType.ShopTypeID)), "', opening_date = '"), Strings.Format(objShop.shopOpeningDate, "yyyy-MM-dd")), "', closing_Date = "), Interaction.IIf(DateTime.Compare(objShop.shopClosingDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShop.shopClosingDate, "yyyy-MM-dd") + "'")), ", shop_email = '"), objShop.shopEmail), "', phone1 = '"), objShop.shopPhone1), "', phone2= '"), objShop.shopPhone2), "', sort_order = '"), objShop.SortOrder), "', ShopMembershipCode = '"), objShop.shopMembershipCode.Trim().Replace("'", "''")), "', "), Interaction.IIf(!objShop.IsReplicatedShop, " shop_Code = N'" + objShop.ShopCode + "',", "")), " address = N'"), objShop.shopAddress), "', comments = N'"), objShop.Comments), "', ownership = '"), objShop.shopOwnerShip), "', STN_no = '"), objShop.shopSTNNo), "', NTN_no = '"), objShop.shopNTNNo), "', print_STN = '"), Interaction.IIf(objShop.PrintSTNNo, 1, 0)), "', print_NTN = '"), Interaction.IIf(objShop.PrintNTNNo, 1, 0)), "', STPercentage = '"), objShop.STPercentage), "', ITPercentage = '"), objShop.IncomeTaxPercentage), "', STApplicable = '"), Interaction.IIf(objShop.IsSTApplicable, 1, 0)), "', IsDisableDataSync = '"), Interaction.IIf(objShop.IsDisableDataSync, 1, 0)), "', industrycode = N'"), objShop.IndustryCode), "' ,"), " EditedBy= "), objShop.EditedBy), ", "), " EditedDate= GetDate() "), " , Setting_Type = "), objShop.settingType), " "), " , RFIDShop = "), Interaction.IIf(objShop.RFIDShop, 1, 0)), " "), " , TaxInfo = '"), objShop.TaxInfo), "' "), " where shop_id = "), objShop.ShopID));
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			AddToShopConfiguration(sqlTransaction, objShop);
			objShop.ActivityLog.SQLType = "UPDATE";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefshops set   shop_name = '" + objShop.ShopName, "',"), " shop_group_id = "), Conversions.ToString(objShop.shopGroup.ShopGroupID)), ", city_id = "), Conversions.ToString(objShop.City.CityID)), ", shop_priority = '"), Conversions.ToString(objShop.shopPriority.ShopPriorityID)), "', shop_type = '"), Conversions.ToString(objShop.shopType.ShopTypeID)), "', opening_date = '"), Strings.Format(objShop.shopOpeningDate, "yyyy-mm-dd hh:mm:ss")), "', closing_date = "), Interaction.IIf(DateTime.Compare(objShop.shopClosingDate, DateTime.MinValue) == 0, "null", "'" + Strings.Format(objShop.shopClosingDate, "yyyy-mm-dd hh:mm:ss") + "'")), ", shop_email = '"), objShop.shopEmail), "', phone1 = '"), objShop.shopPhone1), "', phone2= '"), objShop.shopPhone2), "', sort_order = '"), objShop.SortOrder), "', shopmembershipcode = '"), objShop.shopMembershipCode.Trim().Replace("'", "\\'")), "', "), Interaction.IIf(!objShop.IsReplicatedShop, " shop_code = '" + objShop.ShopCode + "',", "")), " address = '"), objShop.shopAddress), "', comments = '"), objShop.Comments), "', ownership = '"), objShop.shopOwnerShip), "', stn_no = '"), objShop.shopSTNNo), "', ntn_no = '"), objShop.shopNTNNo), "', print_stn = '"), Interaction.IIf(objShop.PrintSTNNo, 1, 0)), "', print_ntn = '"), Interaction.IIf(objShop.PrintNTNNo, 1, 0)), "', stpercentage = '"), objShop.STPercentage), "', itpercentage = '"), objShop.IncomeTaxPercentage), "', stapplicable = '"), Interaction.IIf(objShop.IsSTApplicable, 1, 0)), "', isdisabledatasync = '"), Interaction.IIf(objShop.IsDisableDataSync, 1, 0)), "' "), "  where shop_id = "), objShop.ShopID), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
			objShop.ActivityLog.SQLType = "UPDATE";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objShop.ActivityLog, sqlTransaction);
			objShop.ActivityLog.FormAction = "Update";
			objShop.ActivityLog.LogRef = Conversions.ToString(objShop.ShopID);
			objShop.ActivityLog.RefType = "Shop ID";
			UtilityDAL.BuildActivityLog(objShop.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Deleted(Shop objShop)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblShopConfiguration  WHERE Shop_id = " + Conversions.ToString(objShop.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objShop.ActivityLog.SQLType = "DELETE";
			objShop.ActivityLog.TableName = "tblShopConfiguration";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = objShop.ShopID;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblAccountShopBAB  WHERE shop_id = '" + Conversions.ToString(objShop.ShopID) + "'";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objShop.ActivityLog.SQLType = "DELETE";
			objShop.ActivityLog.TableName = "tblAccountShopBAB";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = objShop.ShopID;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, sqlTransaction);
			text = "DELETE FROM TblDefShops  WHERE Shop_id = " + Conversions.ToString(objShop.ShopID);
			string commandText3 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
			objShop.ActivityLog.SQLType = "DELETE";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, sqlTransaction);
			text = "delete from tbldefshops  where shop_id = " + Conversions.ToString(objShop.ShopID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objShop.ActivityLog.SQLType = "DELETE";
			objShop.ActivityLog.TableName = "TblDefShops";
			objShop.ActivityLog.SQL = text;
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objShop.ActivityLog, sqlTransaction);
			objShop.ActivityLog.FormAction = "Delete";
			objShop.ActivityLog.LogRef = Conversions.ToString(objShop.ShopID);
			objShop.ActivityLog.RefType = "Shop ID";
			UtilityDAL.BuildActivityLog(objShop.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetAllShopConfiguration()
	{
		try
		{
			string selectCommandText = " SELECT shop_id, config_value FROM tblShopConfiguration WHERE config_name = 'EnableFBRIntegration'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "SELECT tblDefShops.shop_id [shop ID],  tblDefShops.shop_name [Shop Name], tblDefShops.shop_code [Shop Code], tblDefShops.address [Address], tblDefCities.field_name [City], tblDefShops.shop_priority [Priority], [Group], tblDefShops.shop_type [Type], tblDefShops.opening_date[Opening date], tblDefShops.closing_date [Closing Date], tblDefShops.shop_email [Email], tblDefShops.phone1 [Phone 1], tblDefShops.phone2 [Phone 2], tblDefShops.sort_order [Sort Order], tblDefShops.comments [Comments], IsReplecatedShop, tblDefShops.STN_no [STN No], tblDefShops.Print_STN [Print STN], tblDefShops.NTN_no [NTN No], tblDefShops.print_NTN [Print NTN], tblDefShops.STPercentage [ST %], tblDefShops.STApplicable [Apply ST], tblDefShops.ITPercentage [Income Tax %], ShopMembershipCode [Shop Membership Code], cboTableCollection.cboID as [Ownership ID], cboTableCollection." + global::Utility.Utility.gstrSystemLanguage + " [Ownership], CASE (SELECT Config_Value as [STR New Item] FROM tblShopConfiguration WHERE Config_Name ='new_item_in_str_dispatch' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [STR New Item] FROM tblShopConfiguration WHERE Config_Name ='new_item_in_str_dispatch' and tblDefShops.Shop_ID = Shop_ID) END [STR New Item], CASE (SELECT Config_Value as [Implement Audit] FROM tblShopConfiguration WHERE Config_Name ='physical_audit_implement' and tblDefShops.Shop_ID = Shop_ID)WHEN NULL THEN '' ELSE (SELECT Config_Value as [Implement Audit] FROM tblShopConfiguration WHERE Config_Name ='physical_audit_implement' and tblDefShops.Shop_ID = Shop_ID)END [Implement Audit], CASE (SELECT Config_Value as [Enable Member Security] FROM tblShopConfiguration WHERE Config_Name ='IsMembershipSecurity' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Enable Member Security] FROM tblShopConfiguration WHERE Config_Name ='IsMembershipSecurity' and tblDefShops.Shop_ID = Shop_ID)END [Enable Member Security], CASE (SELECT Config_Value as [Allow whole Sale] FROM tblShopConfiguration WHERE Config_Name ='IsWholeSales' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Allow whole Sale] FROM tblShopConfiguration WHERE Config_Name ='IsWholeSales' and tblDefShops.Shop_ID = Shop_ID)END [Allow whole Sale], CASE (SELECT Config_Value as [Allow Shop Auto Closing] FROM tblShopConfiguration WHERE Config_Name ='isShopAutoClosing' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Allow Shop Auto Closing] FROM tblShopConfiguration WHERE Config_Name ='isShopAutoClosing' and tblDefShops.Shop_ID = Shop_ID) END [Allow Shop Auto Closing] ";
			text += " ,CASE  when (SELECT Config_Value as [GL Sales Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_sale' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Sales Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_sale' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Sales Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_sale' and tblDefShops.Shop_ID = Shop_ID)END [GL Sales Ac],  CASE  when (SELECT Config_Value as [GL Expense Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_expense' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Expense Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_expense' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Expense Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_expense' and tblDefShops.Shop_ID = Shop_ID)END [GL Expense Ac],  CASE  when (SELECT Config_Value as [GL Phy.Audit Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_phy_audit_expense' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Phy.Audit Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_phy_audit_expense' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Phy.Audit Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_phy_audit_expense' and tblDefShops.Shop_ID = Shop_ID)END [GL Phy.Audit Ac],  CASE  when (SELECT Config_Value as [GL Cash in Hand Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cash_in_hand' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Cash in Hand Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cash_in_hand' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Cash in Hand Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cash_in_hand' and tblDefShops.Shop_ID = Shop_ID)END [GL Cash in Hand Ac],  CASE  when (SELECT Config_Value as [GL COGS Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_COGS' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL COGS Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_COGS' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL COGS Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_COGS' and tblDefShops.Shop_ID = Shop_ID)END [GL COGS Ac],  CASE  when (SELECT Config_Value as [GL Cr.Card Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cr_card_rec' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Cr.Card Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cr_card_rec' and tblDefShops.Shop_ID = Shop_ID) = 0  THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Cr.Card Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_cr_card_rec' and tblDefShops.Shop_ID = Shop_ID)END [GL Cr.Card Ac],  CASE  when (SELECT Config_Value as [GL Shop Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_shop_code' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [GL Shop Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_shop_code' and tblDefShops.Shop_ID = Shop_ID) = ''  THEN '' ELSE (SELECT  (Config_Value) as [GL Shop Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_shop_code' and tblDefShops.Shop_ID = Shop_ID)END [GL Shop Ac],  CASE  when (SELECT Config_Value as [Auto Replication] FROM tblShopConfiguration WHERE Config_Name ='Shop_Auto_Replication' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [Auto Replication] FROM tblShopConfiguration WHERE Config_Name ='Shop_Auto_Replication' and tblDefShops.Shop_ID = Shop_ID) = ''  THEN '' ELSE (SELECT  (Config_Value) as [Auto Replication] FROM tblShopConfiguration WHERE Config_Name ='Shop_Auto_Replication' and tblDefShops.Shop_ID = Shop_ID)END [Auto Replication] ";
			text += ", CASE (SELECT Config_Value as [Integrated GL] FROM tblShopConfiguration WHERE Config_Name ='isGLIntegratedForShop' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Integrated GL] FROM tblShopConfiguration WHERE Config_Name ='isGLIntegratedForShop' and tblDefShops.Shop_ID = Shop_ID) END [Integrated GL] ";
			text += ", CASE (SELECT Config_Value as [ShopBasedVAT] FROM tblShopConfiguration WHERE Config_Name ='isShopBasedVAT' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [ShopBasedVAT] FROM tblShopConfiguration WHERE Config_Name ='isShopBasedVAT' and tblDefShops.Shop_ID = Shop_ID) END [ShopBasedVAT] ";
			text += ", CASE (SELECT Config_Value as [VATPercentage] FROM tblShopConfiguration WHERE Config_Name ='VATPercentage' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [VATPercentage] FROM tblShopConfiguration WHERE Config_Name ='VATPercentage' and tblDefShops.Shop_ID = Shop_ID) END [VATPercentage] ";
			text += ", CASE (SELECT Config_Value as [PriceIncludesVATSettings] FROM tblShopConfiguration WHERE Config_Name ='PriceIncludesVAT' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [PriceIncludesVATSettings] FROM tblShopConfiguration WHERE Config_Name ='PriceIncludesVAT' and tblDefShops.Shop_ID = Shop_ID) END [PriceIncludesVATSettings] ";
			text += ", CASE (SELECT Config_Value as [IsSubtractCustomerDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractCustomerDiscount' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsSubtractCustomerDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractCustomerDiscount' and tblDefShops.Shop_ID = Shop_ID) END [IsSubtractCustomerDiscountOn] ";
			text += ", CASE (SELECT Config_Value as [IsSubtractUnitDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractUnitDiscount' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsSubtractUnitDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractUnitDiscount' and tblDefShops.Shop_ID = Shop_ID) END [IsSubtractUnitDiscountOn] ";
			text += ", CASE (SELECT Config_Value as [IsSubtractMarketingDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractMarketingDiscount' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsSubtractMarketingDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractMarketingDiscount' and tblDefShops.Shop_ID = Shop_ID) END [IsSubtractMarketingDiscountOn] ";
			text += ", CASE (SELECT Config_Value as [IsSubjectAdjustmentDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractAdjustmentDiscount' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsSubjectAdjustmentDiscountOn] FROM tblShopConfiguration WHERE Config_Name ='IsSubtractAdjustmentDiscount' and tblDefShops.Shop_ID = Shop_ID) END [IsSubjectAdjustmentDiscountOn] ";
			text += ", CASE (SELECT Config_Value as [IsDiscountFromTAGPriceOn] FROM tblShopConfiguration WHERE Config_Name ='IsDiscountTAGPrice' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsDiscountFromTAGPriceOn] FROM tblShopConfiguration WHERE Config_Name ='IsDiscountTAGPrice' and tblDefShops.Shop_ID = Shop_ID) END [IsDiscountFromTAGPriceOn] ";
			text += ", CASE  when (SELECT Config_Value as [Customer Display] FROM tblShopConfiguration WHERE Config_Name ='Customer_Display_Message' and tblDefShops.Shop_ID = Shop_ID)  is null or   (SELECT Config_Value as [Customer Display] FROM tblShopConfiguration WHERE Config_Name ='Customer_Display_Message' and tblDefShops.Shop_ID = Shop_ID) = ''  THEN '' ELSE (SELECT  (Config_Value) as [Customer Display] FROM tblShopConfiguration WHERE Config_Name ='Customer_Display_Message' and tblDefShops.Shop_ID = Shop_ID)END [Customer Display] ";
			text += " , CASE (  SELECT Config_Value   FROM  ";
			text += " tblShopConfiguration WHERE Config_Name ='GL_Company' and tblDefShops.Shop_ID = Shop_ID )   WHEN NULL THEN 'None' ";
			text += " ELSE (select Location_Code as [GL Company] from tblgldefLocation where location_id =(SELECT Config_Value  ";
			text += " FROM tblShopConfiguration WHERE Config_Name ='GL_Company' and tblDefShops.Shop_ID = Shop_ID)) END [GL Company] ";
			text += ", CASE (SELECT Config_Value as [IsWebShop] FROM tblShopConfiguration WHERE Config_Name ='IsWebShop' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsWebShop] FROM tblShopConfiguration WHERE Config_Name ='IsWebShop' and tblDefShops.Shop_ID = Shop_ID) END [IsWebstore] ";
			text += ", CASE (SELECT Config_Value as [Addtional_Sale_Tax] FROM tblShopConfiguration WHERE Config_Name ='Addtional_Sale_Tax' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Addtional_Sale_Tax] FROM tblShopConfiguration WHERE Config_Name ='Addtional_Sale_Tax' and tblDefShops.Shop_ID = Shop_ID) END [Addtional_Sale_Tax] ";
			text += ", CASE (SELECT Config_Value as [Shop_Default_Currency] FROM tblShopConfiguration WHERE Config_Name ='Shop_Default_Currency' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [Shop_Default_Currency] FROM tblShopConfiguration WHERE Config_Name ='Shop_Default_Currency' and tblDefShops.Shop_ID = Shop_ID) END [Shop_Default_Currency] ";
			text += ", CASE (SELECT Config_Value as [Emp_Attendance] ";
			text += " FROM tblShopConfiguration WHERE Config_Name ='Emp_Attendance' and tblDefShops.Shop_ID = Shop_ID)  ";
			text += " WHEN NULL THEN 'Manual' ELSE (SELECT Config_Value as [Emp_Attendance] FROM tblShopConfiguration  ";
			text += " WHERE Config_Name ='Emp_Attendance' and tblDefShops.Shop_ID = Shop_ID) END [Emp_Attendance]";
			text += ", CASE (SELECT Config_Value as [Additional_Sale_Tax_Formula] ";
			text += " FROM tblShopConfiguration WHERE Config_Name ='Additional_Sale_Tax_Formula' and tblDefShops.Shop_ID = Shop_ID)  ";
			text += " WHEN NULL THEN 'Product Price + Vat' ELSE (SELECT Config_Value as [Additional_Sale_Tax_Formula] FROM tblShopConfiguration  ";
			text += " WHERE Config_Name ='Additional_Sale_Tax_Formula' and tblDefShops.Shop_ID = Shop_ID) END [Additional_Sale_Tax_Formula]";
			text += ", CASE (SELECT Config_Value as [VATType] FROM tblShopConfiguration WHERE Config_Name ='VATType' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [VATType] FROM tblShopConfiguration WHERE Config_Name ='VATType' and tblDefShops.Shop_ID = Shop_ID) END [VATType] ";
			text += ", CASE (SELECT Config_Value as [ShopBasedNegativeInventory] FROM tblShopConfiguration WHERE Config_Name ='ShopBasedNegativeInventory' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [ShopBasedNegativeInventory] FROM tblShopConfiguration WHERE Config_Name ='ShopBasedNegativeInventory' and tblDefShops.Shop_ID = Shop_ID) END [ShopBasedNegativeInventory] ";
			text += ", (SELECT Config_Value FROM tblShopConfiguration WHERE Config_Name ='holdinvoicerestriction' and tblDefShops.Shop_ID = Shop_ID) [Hold Invoice Restriction], tblDefShops.IsDisableDataSync as [IsDisableDataSync], tbldefshops.industrycode as [Industry Code] ";
			text += ",  EnteredUser.user_name AS [Entered By],tblDefShops.EnteredDate,EditedUser.user_name AS [Edited By],tblDefShops.EditedDate ";
			text += ", CASE (SELECT Config_Value as [IsShowTagPrice] FROM tblShopConfiguration WHERE Config_Name ='IsShowTagPrice' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [IsShowTagPrice] FROM tblShopConfiguration WHERE Config_Name ='IsShowTagPrice' and tblDefShops.Shop_ID = Shop_ID) END [IsShowTagPrice] ";
			text += ", CASE (SELECT Config_Value as [ShopBasedNegativeInventorySTR] FROM tblShopConfiguration WHERE Config_Name ='ShopBasedNegativeInventorySTR' and tblDefShops.Shop_ID = Shop_ID) WHEN NULL THEN '' ELSE (SELECT Config_Value as [ShopBasedNegativeInventorySTR] FROM tblShopConfiguration WHERE Config_Name ='ShopBasedNegativeInventorySTR' and tblDefShops.Shop_ID = Shop_ID) END [ShopBasedNegativeInventorySTR] ";
			text += ", tblShopType.Setting_Type ";
			text += ", isnull(tblDefShops.RFIDShop,0) as [RFID Enabled],isnull(tblDefShops.TaxInfo,'') TaxInfo, ";
			text += " CASE  when (SELECT Config_Value as [GL Bank Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_bank' and tblDefShops.Shop_ID = Shop_ID) ";
			text += " is null or   (SELECT Config_Value as [GL Bank Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_bank' and tblDefShops.Shop_ID = Shop_ID) = 0 ";
			text += " THEN '' ELSE (SELECT  convert(varchar, dbo.GetGLAccountName (Config_Value)) as [GL Bank Ac] FROM tblShopConfiguration WHERE Config_Name ='gl_acc_bank' and tblDefShops.Shop_ID = Shop_ID)END [GL Bank Ac]";
			text = text + " FROM         tblDefCities RIGHT OUTER JOIN tblDefShops  ON tblDefCities.city_id = tblDefShops.city_id LEFT OUTER JOIN (SELECT  CboID, " + global::Utility.Utility.gstrSystemLanguage + " as [Group]   FROM  cboTableCollection  WHERE CboTableName = 'tblDefShopGroup') AS tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.cboID  LEFT OUTER JOIN cboTableCollection ON cboTableCollection.cboID = tblDefShops.Ownership  LEFT OUTER JOIN (SELECT  CboID, ENGL_US as setting_type   FROM  cboTableCollection  WHERE CboTableName like 'SettingType') AS tblShopType  ON tblDefShops.setting_type = tblShopType.CboID  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefShops.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefShops.editedby  WHERE cboTableCollection.cboTableName ='cboShopOwnerShip'  ORDER BY [Sort Order],[Shop Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetCboCollectionValues()
	{
		try
		{
			string selectCommandText = "Select CboId,ENGL_US from cboTableCollection where cbotablename in ('Cbosystemconfigsetting','CbopriceincludeVat','CbopriceexcludeVat')";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public int GetFirstWareHouseShopID(int UserType)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT     MIN(tblDefShops.shop_id) AS ShopID FROM         tblDefShops  WHERE(tblDefShops.shop_group_id = 1)";
			return checked((int)Math.Round(Conversion.Val(new DALReports().GetDataTable(empty).Rows[0][0].ToString())));
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public static bool IsWholeSalesAllowed(int intShopID)
	{
		try
		{
			string commandText = " select Config_value from dbo.tblShopConfiguration  where  tblShopConfiguration.config_name = 'isWholeSales'  and shop_id = " + Conversions.ToString(intShopID) + "";
			bool result = false;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					result = Conversions.ToBoolean(sqlDataReader[0].ToString());
				}
			}
			return result;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
		}
	}

	public bool Update_Relicated_Status(Shop objShop)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tbldefshops set IsReplecatedShop =  '" + Conversions.ToString(objShop.IsReplicatedShop) + "'  where shop_id = " + Conversions.ToString(objShop.ShopID);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			objShop.ActivityLog.FormAction = "Update";
			objShop.ActivityLog.LogRef = Conversions.ToString(objShop.ShopID);
			objShop.ActivityLog.RefType = "Shop ID";
			objShop.ActivityLog.ShopID = -1;
			UtilityDAL.BuildActivityLog(objShop.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static string GetShopConfigurationValue(long shopID, string Key)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Key, "EnableFBRIntegration", TextCompare: true) == 0)
			{
				return global::Utility.Utility.GetConfigValueForFBR(Key, checked((int)shopID));
			}
			string commandText = " SELECT     config_value AS LineItemID FROM tblShopConfiguration     WHERE      (shop_id = " + Conversions.ToString(shopID) + ") AND (config_name = '" + Key + "')";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Information.IsNothing(text))
			{
				if (shopID > 0)
				{
					UtilityDAL.BuildExceptionLog("No key defined against ShopID: " + Conversions.ToString(shopID) + " and Key: " + Key + "", Conversions.ToString(shopID), Key, "");
				}
				return null;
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

	public DataTable GetCboCollectionValuesAdditionalSaleTax()
	{
		try
		{
			string selectCommandText = "Select CboId,ENGL_US from cboTableCollection where cbotablename = 'AdditionalSaleTax'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public void AddCreditCards(SqlTransaction trans, Shop objShop)
	{
		try
		{
			string selectCommandText = "select credit_card_id as [Credit card id],field_name as [Credit card] from tblDefCreditCards";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString());
			sqlDataAdapter.Fill(dataTable);
			foreach (DataRow row in dataTable.Rows)
			{
				selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblDefShopCreditCards (shop_id, Credit_card_id, comments, Credit_Card_Commission,GL_CreditCard_Acc_Id )  VALUES ('" + Conversions.ToString(objShop.ShopID), "','"), row["credit card id"]), "',NULL,0,0)  Select Ident_Current('tblDefShopCreditCards') "));
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, selectCommandText, null));
				selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopCreditCards (shop_credit_card_id,shop_id, Credit_card_id, comments, Credit_Card_Commission,GL_CreditCard_Acc_Id )  VALUES (" + Conversions.ToString(num), ",'"), Conversions.ToString(objShop.ShopID)), "','"), row["Credit card id"]), "',Null,0,0) "));
				objShop.ActivityLog.SQLType = "INSERT";
				objShop.ActivityLog.TableName = "tblDefShopCreditCards";
				objShop.ActivityLog.SQL = selectCommandText;
				objShop.ActivityLog.ShopID = objShop.ShopID;
				UtilityDAL.BuildSQLLog(objShop.ActivityLog, trans);
				selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tbldefshopcreditcards (shop_credit_card_id,shop_id, credit_card_id, comments, credit_card_commission,gl_creditcard_acc_id,candela_client_id )  values (" + Conversions.ToString(num), ",'"), Conversions.ToString(objShop.ShopID)), "','"), row["credit card id"]), "',null,0,0,"), global::Utility.Utility.gintWebStoreID), ") "));
				objShop.ActivityLog.SQLType = "INSERT";
				objShop.ActivityLog.TableName = "tblDefShopCreditCards";
				objShop.ActivityLog.SQL = selectCommandText;
				objShop.ActivityLog.ShopID = objShop.ShopID;
				UtilityDAL.BuildSQLLogForWebstore(objShop.ActivityLog, trans);
			}
			objShop.ActivityLog.FormAction = "Insert";
			objShop.ActivityLog.LogRef = "";
			objShop.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShop.ActivityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetLineItemsWithNegativeInventoryStatus(string Flag = "", int ShopID = 0)
	{
		try
		{
			string selectCommandText = default(string);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Flag, "frmDefShop", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT tblDefLineItems.line_item_id as [Line Item ID], tblDefLineItems.field_name as [Line Item Name],tblDefLineItems.field_code as [Line Item Code], isnull( InvConfig.config_value,1) as [NegativeInventoryStatus],isnull( InvConfig.config_id,0) as [ConfigID] FROM tblDefLineItems LEFT OUTER JOIN (select * from tblLineItemShopBasedInventoryConfiguration where shop_id=" + Conversions.ToString(ShopID) + ") as InvConfig ON tblDefLineItems.line_item_id = InvConfig.lineitem_id";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Flag, "frmSaleAndReturn", TextCompare: true) == 0)
			{
				selectCommandText = "select lineitem_id, config_value from tblLineItemShopBasedInventoryConfiguration where shop_id=" + Conversions.ToString(ShopID);
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public object UpdateLineItemBasedNegativeInventoryStatus(SqlTransaction trans, Shop objShop)
	{
		try
		{
			string text = "0";
			foreach (LineItemShopBasedInventoryConfiguration item in objShop.LineItemsShopConfiguration)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", item.LineItemID));
			}
			string text2 = "delete from tblLineItemShopBasedInventoryConfiguration  where shop_id =" + Conversions.ToString(objShop.ShopID) + " and lineitem_id Not IN (" + text + ")";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text2, null, ref RecrodAffected));
			RecrodAffected = 0L;
			objShop.ActivityLog.SQLType = "DELETE";
			objShop.ActivityLog.TableName = "tblLineItemShopBasedInventoryConfiguration";
			objShop.ActivityLog.SQL = text2;
			objShop.ActivityLog.ShopID = objShop.ShopID;
			UtilityDAL.BuildSQLLog(objShop.ActivityLog, trans);
			foreach (LineItemShopBasedInventoryConfiguration item2 in objShop.LineItemsShopConfiguration)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(item2.Config_ID, 0, TextCompare: true))
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblLineItemShopBasedInventoryConfiguration set config_value = ", item2.Config_value), " where "), " lineitem_id = "), item2.LineItemID), "and shop_id= "), objShop.ShopID));
					string commandText = text2;
					long RecrodAffected2 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected2));
					objShop.ActivityLog.SQLType = "UPDATE";
				}
				else
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblLineItemShopBasedInventoryConfiguration (shop_id,lineitem_id,config_value)  values (" + Conversions.ToString(objShop.ShopID), ","), item2.LineItemID), ","), item2.Config_value), ")"), "Select Ident_Current('tblLineItemShopBasedInventoryConfiguration')"));
					item2.Config_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblLineItemShopBasedInventoryConfiguration (config_id,shop_id,lineitem_id,config_value)  values (", item2.Config_ID), ","), objShop.ShopID), ","), item2.LineItemID), ","), item2.Config_value), ")"));
					objShop.ActivityLog.SQLType = "INSERT";
				}
				objShop.ActivityLog.ShopID = objShop.ShopID;
				objShop.ActivityLog.TableName = "tblLineItemShopBasedInventoryConfiguration";
				objShop.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLog(objShop.ActivityLog, trans);
			}
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsFranchise(int iShopID)
	{
		try
		{
			string commandText = "Select ownership from tblDefShops where Shop_ID = " + Conversions.ToString(iShopID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader[0], 1, TextCompare: true))
				{
					return true;
				}
				return false;
			}
			return false;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception("ShopDAL.IsFranchise -> SQL Exception : " + Conversions.ToString(ex2.Number) + " " + ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw new Exception("ShopDAL.IsFranchise -> General Exception :  " + ex4.Message);
		}
	}

	public bool GetVoucherCount(int shop_id)
	{
		try
		{
			string commandText = "select count(voucher_id) as cnt from tblGLVoucher where shop_id=" + Conversions.ToString(shop_id) + "";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(sqlDataReader[0], 0, TextCompare: true))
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

	public DataTable GetSettingTypecboCollectionValues()
	{
		try
		{
			string selectCommandText = "Select CboId [Type ID],ENGL_US [Type Name] from cboTableCollection where cbotablename = 'SettingType'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool BuildDataLogForRFID(int ShopID)
	{
		Shop shop = new Shop();
		DataTable dataTable;
		try
		{
			string text = " SELECT  'if not exists ( select * FROM   tblproductrfid where isnull(shopid,0) >= -1 and productItemid =   ' +  Convert ( varchar(100) , productItemid ) + ' ";
			text += " and RFID = ''' +  Convert ( varchar(100) ,RFID) + '''  ) ";
			text += " begin insert into tblproductrfid(productItemid ,RFID, BatchNo , ExpiryDate ,ShopID ,DocumentID, DocumentRef, EnteredDateTime) VALUES  ";
			text += " ( ' + Convert ( varchar(100) ,productItemid) + ' , ''' +  Convert ( varchar(100) ,RFID) + ''' , ''' + isnull(Convert ( varchar(100) ,BatchNo ),'') + ''' ,  ";
			text += " ''' +  isnull(Convert ( varchar(100) , ExpiryDate),'') + ''',' +  isnull(Convert ( varchar(100) , ShopID ),0) + ', ";
			text += " ' +  isnull(Convert ( varchar(100) , DocumentID),0) + ', ''' +  isnull(Convert ( varchar(100) , DocumentRef),'') + ''' , ";
			text += " ''' +  isnull(Convert ( varchar(100) , EnteredDateTime),'') + ''' ) ";
			text += " End ' FROM   tblproductrfid where isnull(shopid,0) >= -1";
			dataTable = new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DataRow row in dataTable.Rows)
			{
				shop.ActivityLog.SQLType = "INSERT";
				shop.ActivityLog.TableName = "tblProductRFID";
				shop.ActivityLog.SQL = row[0].ToString();
				shop.ActivityLog.ShopIDList = Conversions.ToString(ShopID);
				UtilityDAL.BuildSQLLog(shop.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static string SetShopConfigurationValue(long shopID, string Key, string Value)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string text = " update tblShopConfiguration  set config_value ='" + Value + "'  WHERE      (shop_id = " + Conversions.ToString(shopID) + ") AND (config_name = '" + Key + "')";
			long RecrodAffected = 0L;
			string text2 = Conversions.ToString(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblShopConfiguration";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			if (Information.IsNothing(text2))
			{
				return null;
			}
			return text2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static string RemoveOnlineStoreMapp()
	{
		try
		{
			string commandText = " update tblShopConfiguration set config_value='false' where config_name='isWebShop'";
			string text = Conversions.ToString(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Information.IsNothing(text))
			{
				return null;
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
