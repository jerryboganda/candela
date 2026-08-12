using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class UtilityDAL
{
	[DebuggerNonUserCode]
	public UtilityDAL()
	{
	}

	public static DataTable GetLanguageBaseControls()
	{
		try
		{
			string selectCommandText = "SELECT  tblLanguageBasedControls.FORMID  [Form ID],  tblSecurityForm.FORM_NAME_New [Form Name], tblLanguageBasedControls.ControlType [Control Type], tblLanguageBasedControls.ControlName [Control Name], " + global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString() + "," + global::Utility.Utility.EnumLanguagConstants.URDU_PK.ToString() + ", " + global::Utility.Utility.EnumLanguagConstants.ARABIC_UAE.ToString() + "," + global::Utility.Utility.EnumLanguagConstants.SWEDISH.ToString() + ", " + global::Utility.Utility.EnumLanguagConstants.OTHER.ToString() + " FROM         tblLanguageBasedControls Left Outer JOIN tblSecurityForm ON tblLanguageBasedControls.FormID = tblSecurityForm.FORM_ID  ORDER BY [Form Name], [Control Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("MyLanguageBasedControlList");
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

	public static object ShopDataDeletion(DateTime varDate, int shopId, bool isReplicatedShop, SqlTransaction trans)
	{
		try
		{
			DALReports dALReports = new DALReports();
			string text = string.Empty;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			string commandText = "Select top(5) sale_id from TblSales where  Sale_date < '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(shopId) + " order by Sale_date desc";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if ((object)text == string.Empty)
					{
						if (sqlDataReader["sale_id"] != null)
						{
							text = Conversions.ToString(sqlDataReader["sale_id"]);
						}
					}
					else if (sqlDataReader["sale_id"] != null)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", sqlDataReader["sale_id"]));
					}
				}
			}
			long RecrodAffected;
			if ((object)text != string.Empty)
			{
				commandText = "select distinct TblSales.member_id from TblSales inner join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopID=tblmemberinfo.shop_id  where  Sale_date<= '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' AND TblSales.shop_id = " + Conversions.ToString(shopId) + " and tblsales.membershopid=" + Conversions.ToString(shopId) + "  and (not tblsales.sale_id in (" + text + ")) and allow_credit=1";
				DataTable dataTable = new DALReports().GetDataTable(commandText);
				InsertCustomerOpening(dataTable, Conversions.ToDate(varDate.AddDays(-1.0).ToString("yyyy-MM-dd")), shopId, text, isReplicatedShop, trans);
				commandText = "delete sl from tblsaleslineitems  sl inner join  (SELECT     sale_line_item_id,tblSalesLineItems.shop_id FROM         tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE     ((Not tblSalesLineItems.sale_id IN (" + text + ")) and tblSalesLineItems.shop_id=" + Conversions.ToString(shopId) + "  And Sale_date<'" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' )) as s on sl.sale_line_item_id=s.sale_line_item_id and sl.Shop_id=s.shop_id and sl.shop_id=" + Conversions.ToString(shopId) + "";
				string commandText2 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "delete from TblSales where  Sale_date< '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' AND shop_id = " + Conversions.ToString(shopId) + "   and (not tblsales.sale_id in (" + text + "))";
				string commandText3 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
			}
			commandText = "DELETE FROM tblAccountTransactions WHERE ";
			commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) == 0) ? (commandText + " (transaction_date <'" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(shopId) + ") and (Not sale_id is NULL  )") : (commandText + " (not sale_id in(" + text + ") And (transaction_date <'" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(shopId) + ") and (Not sale_id is NULL  ))"));
			string commandText4 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			commandText = "select Pcheck_ID as  [PhyAud ID] from tblphysicalInventoryChecks where check_date = (select max(check_date) from tblphysicalInventoryChecks where shop_id = " + Conversions.ToString(shopId) + " and status = 'Close' and  check_date   <= '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "')and shop_id = " + Conversions.ToString(shopId);
			DataTable dataTable2 = new DALReports().GetDataTable(commandText, trans);
			long num5 = default(long);
			foreach (DataRow row in dataTable2.Rows)
			{
				num5 = Conversions.ToLong(row["PhyAud ID"]);
			}
			commandText = "Delete from tblPhysicalInventoryItems   where  pcheck_id <" + Conversions.ToString(num5) + " And Shop_id = " + Conversions.ToString(shopId) + "";
			string commandText5 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
			commandText = "Delete FROM tblPhysicalInventoryChecks  where  pcheck_id <" + Conversions.ToString(num5) + " And Shop_id = " + Conversions.ToString(shopId) + "";
			string commandText6 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText6, null, ref RecrodAffected);
			commandText = "DELETE FROM tblShopWastageDetails WHERE (Dated < '" + Strings.Format(varDate, "yyyy-MMM-dd") + "') AND (shop_id = " + Conversions.ToString(shopId) + ")";
			string commandText7 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText7, null, ref RecrodAffected);
			commandText = "select isnull(max(member_receipt_id),0) From tblMemberReceipts WHERE (transaction_date <'" + Strings.Format(varDate, "yyyy-MMM-dd") + "' ) and (shop_id=" + Conversions.ToString(shopId) + ")";
			int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "DELETE FROM tblmemberreceipts WHERE (transaction_date < '" + Strings.Format(varDate, "yyyy-MMM-dd") + "' and shop_id=" + Conversions.ToString(shopId) + " and member_receipt_id <> " + Conversions.ToString(num6) + ")";
			string commandText8 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText8, null, ref RecrodAffected);
			commandText = "select isnull(max(str_id),0) From tblStrs WHERE (receive_date<'" + Strings.Format(varDate, "yyyy-MMM-dd") + "' ) AND (str_status = 'Close') and (dispatch_shop_id=" + Conversions.ToString(shopId) + " or receive_shop_id=" + Conversions.ToString(shopId) + " )";
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "Truncate table tblStrMasterShopData";
			string commandText9 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText9, null, ref RecrodAffected);
			commandText = "truncate table tblStrMasterProductShopData";
			string commandText10 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText10, null, ref RecrodAffected);
			commandText = "DELETE FROM tblStrItems WHERE (str_id IN (SELECT DISTINCT str_id FROM tblStrs";
			commandText = commandText + " WHERE (receive_date< '" + Strings.Format(varDate, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (shopId != 0)
			{
				commandText = commandText + " AND ((dispatch_shop_id = " + Conversions.ToString(shopId) + ") OR (receive_shop_id = " + Conversions.ToString(shopId) + ")) ";
			}
			if (num != 0)
			{
				commandText = commandText + " and str_id <> " + Conversions.ToString(num) + " ";
			}
			commandText += " ))";
			string commandText11 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText11, null, ref RecrodAffected);
			commandText = "Select str_master_id from tblstrs where str_id = " + Conversions.ToString(num);
			num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "DELETE strM From tblStrMaster strM inner join tblstrs on tblstrs.str_master_id=strM.str_master_id WHERE (tblstrs.receive_date< '" + Strings.Format(varDate, "yyyy-MMM-dd") + "') AND (tblstrs.str_status = 'Close')";
			if (shopId != 0)
			{
				commandText = commandText + " AND ((tblstrs.dispatch_shop_id = " + Conversions.ToString(shopId) + ") OR (tblstrs.receive_shop_id = " + Conversions.ToString(shopId) + "))";
			}
			if (num != 0)
			{
				commandText = commandText + "And tblstrs.str_id <> " + Conversions.ToString(num) + "";
			}
			string commandText12 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText12, null, ref RecrodAffected);
			commandText = "DELETE From tblStrs WHERE (receive_date< '" + Strings.Format(varDate, "yyyy-MMM-dd") + "') AND (str_status = 'Close')";
			if (shopId != 0)
			{
				commandText = commandText + " AND ((dispatch_shop_id = " + Conversions.ToString(shopId) + ") OR (receive_shop_id = " + Conversions.ToString(shopId) + "))";
			}
			if (num != 0)
			{
				commandText = commandText + "And str_id <> " + Conversions.ToString(num) + "";
			}
			string commandText13 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText13, null, ref RecrodAffected);
			commandText = "DELETE tblExchangeRequestItems FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND";
			commandText = commandText + " tblExchangeRequestItems.shop_id = tblExchangeRequests.shop_id WHERE (tblExchangeRequests.issue_date <= '" + Strings.Format(varDate, "yyyy-MMM-dd") + "') AND tblExchangeRequestItems.shop_id = " + Conversions.ToString(shopId);
			string commandText14 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText14, null, ref RecrodAffected);
			commandText = "DELETE FROM tblExchangeRequests WHERE (issue_date <'" + Strings.Format(varDate, "yyyy-MMM-dd") + "')  AND tblExchangeRequests.shop_id  = " + Conversions.ToString(shopId);
			string commandText15 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText15, null, ref RecrodAffected);
			commandText = "select isnull(max(PO_ID),0) as POID from tblpurchaseorders where shop_Id=" + Conversions.ToString(shopId) + " and UserType = 'Shop' and PO_date < '" + Strings.Format(varDate, "yyyy-MMM-dd") + "'";
			int num7 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "delete p from tblpurchaseorderdetail p inner join tblpurchaseorders on p.PO_ID=tblpurchaseorders.PO_id and p.shop_id=tblpurchaseorders.shop_id where tblpurchaseorders.po_id <> " + Conversions.ToString(num7) + " and  tblpurchaseorders.shop_id =" + Conversions.ToString(shopId) + " and tblpurchaseorders.PO_date < '" + Strings.Format(varDate, "yyyy-MMM-dd") + "'";
			string commandText16 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText16, null, ref RecrodAffected);
			commandText = "delete from tblpurchaseorders where PO_ID <> " + Conversions.ToString(num7) + " and shop_id = " + Conversions.ToString(shopId) + "and PO_date <  '" + Strings.Format(varDate, "yyyy-MMM-dd") + "'";
			string commandText17 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText17, null, ref RecrodAffected);
			commandText = "select isnull(max(tblsupplierinvoice.batch_no),0) as GRNID from tblsupplierinvoice inner join tblproductioninventory on tblproductioninventory.batch_no=tblsupplierinvoice.batch_no and tblproductioninventory.shop_id=tblsupplierinvoice.shop_id where tblsupplierinvoice.shop_Id=" + Conversions.ToString(shopId) + " and tblsupplierinvoice.invoice_no <> 'ClosingInv' and tblsupplierinvoice.invoice_date <  '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "'  and tblproductioninventory.batch_type='Purchase'";
			int num8 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			num4 = num8;
			commandText = "delete p from tblproductioninventory p inner join tblsupplierinvoice on p.batch_no=tblsupplierinvoice.batch_no and p.shop_id=tblsupplierinvoice.shop_id where p.batch_no <> " + Conversions.ToString(num8) + " and  p.shop_id =" + Conversions.ToString(shopId) + " and tblsupplierinvoice.invoice_date < '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "'  and p.batch_type='Purchase'";
			string commandText18 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText18, null, ref RecrodAffected);
			commandText = "select supp_account_id from tblsupplierAccounts where shop_Id=" + Conversions.ToString(shopId) + " and transaction_id=" + Conversions.ToString(num8) + "";
			num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "delete  from tblsupplierAccounts where shop_Id=" + Conversions.ToString(shopId) + " and transaction_id<>" + Conversions.ToString(num8) + " and tranaction_date < '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' ";
			string commandText19 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText19, null, ref RecrodAffected);
			commandText = "delete  from tblsupplierinvoice where batch_no <> " + Conversions.ToString(num8) + " and shop_id = " + Conversions.ToString(shopId) + " and invoice_no <> 'ClosingInv' and invoice_date <  '" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "' ";
			string commandText20 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText20, null, ref RecrodAffected);
			commandText = "DELETE FROM tblAccountTransactions WHERE ";
			commandText = ((num3 == 0) ? (commandText + " (transaction_date <'" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(shopId) + ") and (Entity_id <> " + Conversions.ToString(num3) + ") and (Entity_id <> " + Conversions.ToString(num6) + ") and (transaction_entity = 'Vendor Purchase' Or credit_for = 'customer Sales') and (sale_id is NULL or sale_id=0)") : (commandText + "  ( (transaction_date <'" + Strings.Format(varDate, "yyyy-MMM-dd 23:59:59") + "') AND (shop_id = " + Conversions.ToString(shopId) + ") And (Entity_id <> " + Conversions.ToString(num3) + ") and (Entity_id <> " + Conversions.ToString(num6) + ") and (transaction_entity = 'Vendor Purchase' Or credit_for = 'customer Sales')) and (sale_id is NULL or sale_id=0)"));
			string commandText21 = commandText;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText21, null, ref RecrodAffected);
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

	public static void BuildActivityLog(ActivityLog Log, SqlTransaction trans)
	{
		try
		{
			string text;
			try
			{
				text = Assembly.GetEntryAssembly().GetName().Version.ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				text = "Android";
				ProjectData.ClearProjectError();
			}
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Log.Source, string.Empty, TextCompare: true) != 0) ? ("'" + Log.Source + "'") : "NULL");
			string commandText = "INSERT INTO tblActivityLog([shop_id],[form_caption] ,[form_action],[user_id],[action_date],[log_ref],[ref_type] ,[log_group], ApplicationVersion, [Source])  VALUES(" + Conversions.ToString(Log.ShopID) + " , '" + Log.ScreenTitle.Trim().Replace("'", "''") + "', '" + Log.FormAction.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.UserID) + " , getdate() , '" + Log.LogRef.Trim().Replace("'", "''") + "' , '" + Log.RefType.Trim().Replace("'", "''") + "' , '" + Log.LogGroup.Trim().Replace("'", "''") + "','" + text.Replace(".", "") + "', " + empty + ")";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	public static void BuildSQLLogForWebstore(ActivityLog Log, SqlTransaction trans)
	{
		try
		{
			DataTable dataTable;
			if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()] == null)
			{
				string strSql = "select * from [tblListofConfigurationTables]";
				dataTable = new DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString(), dataTable);
			}
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()]).Copy();
			if (dataTable.Rows.Count < 20)
			{
				FillListOfConfigurationTables(trans);
				string strSql = "select * from [tblListofConfigurationTables]";
				dataTable = new DALReports().GetDataTable(strSql, trans);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString();
				global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetListofConfigurationTables.ToString()] = dataTable;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[TableName] = '" + Log.TableName + "'").Count > 0)
			{
				string strSql = "INSERT INTO tblDataLogForWebStore  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids)  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , '" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ",'" + Log.ShopIDList + "')";
				string commandText = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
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
	}

	public static void BuildSQLLog(ActivityLog Log, SqlTransaction trans, bool BuildDataLogOnly = false, bool Temp = false)
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Log.Source, string.Empty, TextCompare: true) != 0) ? ("'" + Log.Source + "'") : "NULL");
			if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()] == null)
			{
				string strSql = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration ORDER BY [Configuration No]";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString(), dataTable);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
			{
				DataTable dataTable;
				if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()] == null)
				{
					string strSql2 = "select * from [tblListOfReplicatedTables]";
					dataTable = new DALReports().GetDataTable(strSql2);
					dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString();
					if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()))
					{
						global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString());
					}
					global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString(), dataTable);
				}
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetReplicatedTablesList.ToString()]).Copy();
				if (global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[TableName] = '" + Log.TableName + "'").Count > 0)
				{
					string text = "INSERT INTO tblDataLogTemp  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids, [Source])  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , N'" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ",'" + Log.ShopIDList + "', " + empty + ")";
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("sql_log_entry").ToUpper(), "FALSE", TextCompare: true) != 0 && !BuildDataLogOnly)
			{
				string text = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], [Source])  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , N'" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ", " + empty + ")";
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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
	}

	public static void BuildExceptionLog(string ExpMsg, string ExpType, string InnerExp, string ScreenName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO ExceptionLogging  ([ExceptionMsg], [ExceptionType], [InnerException], [ScreenName], [Logdate])  VALUES( '" + ExpMsg.ToString().Trim().Replace("'", "''") + "', '" + ExpType.Trim().Replace("'", "''") + "' , N'" + InnerExp.ToString().Trim().Replace("'", "''") + "' ,N'" + ScreenName.ToString().Trim().Replace("'", "''") + "', getdate())";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public static void BuildMaxisExceptionLog(string ExpMsg, string ProcessName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO MaxisLog  ([ProcessName], [ErrorDescription], [ErrorDateTime])  VALUES( '" + ProcessName.ToString().Trim().Replace("'", "''") + "', '" + ExpMsg.Trim().Replace("'", "''") + "' , getdate())";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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

	public static void BuildSQLLogOnly(ActivityLog Log, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Log.Source, string.Empty, TextCompare: true) != 0) ? ("'" + Log.Source + "'") : "NULL");
			if (global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()] == null)
			{
				string strSql = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration ORDER BY [Configuration No]";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString();
				if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()))
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
				}
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString(), dataTable);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("sql_log_entry").ToUpper(), "FALSE", TextCompare: true) != 0)
			{
				string commandText = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], [Source])  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , N'" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ", " + empty + ")";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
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
	}

	public static void BuildSQLLog(ActivityLog Log, SqlTransaction trans, bool frmBackEnd)
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Log.Source, string.Empty, TextCompare: true) != 0) ? ("'" + Log.Source + "'") : "NULL");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", BackEnd: true), "f"), "1", TextCompare: true) != 0)
			{
				DataTable dataTable = new DataTable();
				string strSql = "select * from [tblListOfReplicatedTables]";
				dataTable = new DALReports().GetDataTable(strSql, trans);
				if (global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[TableName] = '" + Log.TableName + "'").Count > 0)
				{
					strSql = "INSERT INTO tblDataLogTemp  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], Shop_ids, [Source])  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , '" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ",'" + Log.ShopIDList + "', " + empty + ")";
					string commandText = strSql;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("sql_log_entry", BackEnd: true).ToUpper(), "FALSE", TextCompare: true) != 0)
			{
				string strSql = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id], [Source])  VALUES( getdate()  , '" + Log.SQLType.Trim().Replace("'", "''") + "', '" + Log.TableName.Trim().Replace("'", "''") + "' , '" + Log.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(Log.ShopID) + " , " + Conversions.ToString(Log.UserID) + ", " + empty + ")";
				string commandText2 = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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
	}

	public static bool funExecuteScriptFile(string ApplicationStartuoPath, Collection ScriptCollection, double dblSchemaVer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int count = ScriptCollection.Count;
			int num = 1;
			string text;
			long RecrodAffected;
			while (true)
			{
				int num2 = num;
				int num3 = count;
				if (num2 > num3)
				{
					break;
				}
				string path = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ApplicationStartuoPath + "\\", ScriptCollection[num]));
				text = File.ReadAllText(path).ToString();
				string commandText = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				funSaveToFile(ApplicationStartuoPath + "\\UpdateLog", text, dblSchemaVer);
				num = checked(num + 1);
			}
			text = "Update tblRCMSConfiguration Set config_value ='" + Conversions.ToString(dblSchemaVer) + "' Where config_name='Schema_Version'";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			sqlTransaction.Commit();
			funSaveToFile(ApplicationStartuoPath + "\\UpdateLog", text, dblSchemaVer);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			throw ex2;
		}
	}

	public static bool funExecuteScriptFile_ForShopRelease(string ApplicationStartuoPath, Collection ScriptCollection, double dblSchemaVer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int count = ScriptCollection.Count;
			int num = 1;
			while (true)
			{
				int num2 = num;
				int num3 = count;
				if (num2 > num3)
				{
					break;
				}
				string path = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ApplicationStartuoPath + "\\", ScriptCollection[num]));
				string text = File.ReadAllText(path).ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
				funSaveToFile(ApplicationStartuoPath + "\\UpdateLog", text, dblSchemaVer);
				num = checked(num + 1);
			}
			sqlTransaction.Commit();
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			throw ex2;
		}
	}

	public static bool funSaveToFile(string FileName, string strSql, double dblVersion)
	{
		try
		{
			bool flag = true;
			File.AppendAllText(FileName + ".Rtf", strSql);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool funExecuteShopScriptFile(string ApplicationStartuoPath, Collection ScriptCollection, double dblSchemaVer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int count = ScriptCollection.Count;
			int num = 1;
			string text = default(string);
			while (true)
			{
				int num2 = num;
				int num3 = count;
				if (num2 > num3)
				{
					break;
				}
				string path = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ApplicationStartuoPath + "\\", ScriptCollection[num]));
				text = File.ReadAllText(path).ToString();
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				funSaveToFile(ApplicationStartuoPath + "\\UpdateLog_shop", text, dblSchemaVer);
				num = checked(num + 1);
			}
			sqlTransaction.Commit();
			funSaveToFile(ApplicationStartuoPath + "\\UpdateLog_shop", text, dblSchemaVer);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			throw ex2;
		}
	}

	public static void FillListOfReplicateTable(SqlTransaction trans)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("truncate table tblListOfReplicatedTables;");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGRNPosting','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRCMSConfiguration','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShops','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrItems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopwiseWastageDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblExchangeRequestItems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopWastage','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductionInventory','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscountProducts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopProductInventory','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAccountTransaction','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductItem','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductSeasonFitness','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProduts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberInfo','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSales','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrChain','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAccountShopBAB','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopMessages','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrs','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopDailyReport','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPhysicalInventoryChecks','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblExchangeRequests','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSizes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopSeasons','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblDefShopOpenBalance','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopExpenseSharing','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopEmployees','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCreditCards','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCommissionSharing','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductGroups','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefPackagingCodes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCombinitions','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCityAreas','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCategory','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAgeGroups','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrMaster','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSecurityGroup','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblStrItemAdjustment','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblSecurityUser','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMushroomCommon','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefWastages','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSuppliers','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopGroups','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefSeasons','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductValueAdditionBy','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefMemberTypes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefMembershipGroups','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLineItems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefEmployeeType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscountShops','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDiscounts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDefects','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCreditCards','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCities','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCalendarSeasons','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAccountHeads','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblComputerList','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboSTRStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboSTRMode','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboShopType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboShopPriority','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboReceiveStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductPurchaseType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductManufacturedBy','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductLifeType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductGender','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboProductAcquireType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboMembershipStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDispatchStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountTypes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountDuration','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDiscountChargedTo','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboDeliveryMedia','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboBudgetPeriod','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberChildren','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPrice','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefOrderAttributes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderAlteration','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderAttribute','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopOrderDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopConfiguration','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberClosing','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberReceipts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPaymentType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierClosingBalance','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierAccounts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSuppPurchaseReturn','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierInvoice','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPurchaseOrderDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPurchaseOrders','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPosOpeningBalance','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPosCashFlowReport','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTemplateProductBarcode','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSecurityControlRight','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboTableCollection','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefVoucherType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefLocation','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefFinancialYear','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefFinancialYearstatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMain','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSub','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSubSub','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlCOAMainSubSubDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucher','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('cboGlVoucherType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCashBankClosing','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlConfiguration','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefGLCostCenter','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlDefGLNotes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityForm','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityFormRight','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityGroup','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityUser','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLSecurityUserLocation','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherTemp','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGlVoucherTempDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLocations','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGLActivityLog','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPriceShopBased','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductPriceCustomerBased','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblEmployeeAttendance','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProducts','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDataLog','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSupplierPayments','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblAccountTransactions','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPhysicalInventoryItems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopWastageDetails','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefProductAssembly','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPOSCashManagement','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPOSCashManagementDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblshopcashmanagement','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDispatchManagment','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefGroupPolicy','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCardDispatchCategory','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblcampaignmembers','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefmembercardrenewal','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCardDispatchDtl','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmemberpointsearnings','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmemberpointsredeemed','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmembercomplaint','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmembercomplaintdtl','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberCardStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberComplaintStatus','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMemberTransType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLoyatyClubConfiguration','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblDefDiscountCustomerType','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblSMSConfiguration','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblstrrequest','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblstrrequestdetail','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblDEFShopDepartment','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblAllowShopstoSearchProducts','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblDatalogTemp','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tbldefcurrency','No Comments');");
			stringBuilder.AppendLine("insert into tblListofReplicatedTables(TableName,Comments) Values('tblcurrencyrates','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefGroupPolicyDetail','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblOneLoadDetails','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefproductAlternateBarcode','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefproductAlternateBarcodePrice','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblcreditcardinfo','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblLineItemShopBasedInventoryConfiguration','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblNeoDynamicBCTemplates','No Comments'); ");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCustomerOrderCustomFields','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCustomFieldsDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSerializedInventory','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefTaxCodes','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblconfigcreditcardmachine','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSaleOrderCustomFieldsDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAdvanceOrders','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItemsAdvanceOrders','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesCashTenders','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefShopCommissionSharingAttrbased','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCustomerPatients','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblShopServerInfo','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblofflinePOSinfo','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubThershold','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDoctors','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefDeliveryMan','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblHomeDeliveryMaster','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblHomeDeliveryDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubPromoPoints','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefLoyaltyClubPromoPointsDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponMaster','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponLineItemDtl','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCouponDtl','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblregionwiseDefltSupp','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMOQ','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblPersonInCharge','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblBlockPrdctsForSale','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRequisitionRequestDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRequisitionRequest','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTemplate','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDetailTemplate','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAssembly','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMissedSale','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCRequisition','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCRequistionDetail','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblTalkTimePin','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefNestedProductPriceShopBased','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefcardtype','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardRegions','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefCards','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardLedger','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblGiftCardTender','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefNestedProductPriceCustomerBased','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('TblDefReturnReasons','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblCashTenders','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblProductRFID','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tbldefdiscountProductsTier','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSaleRFID','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSales','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblFBRSalesLineitems','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblAuditRFID','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefAdjustmentReason','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesAdvanceOrdersAssembly','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalespersonCommission','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefCustomerFeedback','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefOrderType','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBuyingpurpose','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblmultirowdata','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblsalestemp','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblSalesLineItemsTemp','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblDefBirthdayPolicy','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblMRPO','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRPO','No Comments');");
			stringBuilder.AppendLine("INSERT INTO tblListOfReplicatedTables (TableName,Comments) VALUES ('tblRPODetail','No Comments');");
			string commandText = stringBuilder.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Problem in filling replicated tables list");
		}
	}

	public static void FillListOfConfigurationTables(SqlTransaction trans)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("truncate table tblListofConfigurationTables;");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tbldefdiscountshops','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProductPriceShopBased','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProductPriceCustomerBased','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefAgeGroups','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefCalendarSeasons','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefCategory','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefCombinitions','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefDefects','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefLineItems','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefPackagingCodes','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProductGroups','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProductValueAdditionBy','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefShops','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProducts','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblProductItem','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefProductPrice','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefDiscounts','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefsizes','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefTouchGroups','No Comments');");
			stringBuilder.AppendLine("insert into tblListofConfigurationTables(TableName,Comments) Values('tblDefTouchGroupProduct','No Comments');");
			string commandText = stringBuilder.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void InsertCustomerOpening(DataTable dtcust, DateTime Openingdate, int shopID, string saleIdList, bool IsreplicatedShop, SqlTransaction trans = null)
	{
		try
		{
			foreach (DataRow row in dtcust.Rows)
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     closing_date AS last_closing_date  FROM          tblMemberClosing  WHERE      (member_closing_id =  (SELECT     MAX(member_closing_id) AS last_closing_id   FROM          tblMemberClosing  WHERE      (member_id = ", row[0]), ") AND (shop_id = "), shopID), ")))"));
				DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
				if (dateTime.ToString().Contains("0001"))
				{
					dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select start_date from tblmemberinfo where member_id=", row[0]), " and shop_id="), shopID), "")), null));
				}
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     ", row[0]), " AS member_no, "), row[0]), " AS member_id, "), shopID), " AS shop_id, SUM(closing_balance) AS Opening  FROM          "), " (SELECT     closing_balance  FROM          tblMemberClosing  WHERE      (member_id ="), row[0]), " ) AND (shop_id = "), shopID), ")  "), " AND (member_closing_id =  (SELECT     MAX(member_closing_id) AS last_closing_id   "), " FROM          tblMemberClosing  WHERE      (member_id = "), row[0]), ") AND (shop_id = "), shopID), ") AND  "), " (closing_date < '"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:59')))   "), " UNION   "), " SELECT     SUM(CreditAmount) AS Balance   "), " FROM         tblSales  WHERE     (member_id = "), row[0]), ") AND (memberShopID = "), shopID), ") AND  "), " (isCreditSale = 1) AND (sale_date >  '"), dateTime.AddDays(1.0).ToString("yyyy-MM-dd")), " 00:00:00') AND (sale_date < '"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:59') and sale_id not in ("), saleIdList), ")"), " UNION   "), " select (SELECT     ISNULL(SUM(amount), 0) AS Debit  FROM          tblMemberReceipts  "), " WHERE      (member_id = "), row[0]), ") AND (shop_id = "), shopID), ") AND (transaction_date >   '"), dateTime.AddDays(1.0).ToString("yyyy-MM-dd")), " 00:00:00' "), " AND (transaction_date < '"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:59'))   AND (transaction_type = 'CustPayment')) -  "), " (SELECT     ISNULL(SUM(amount), 0) AS Credit  FROM          tblMemberReceipts  "), " WHERE      (member_id = "), row[0]), ") AND (shop_id = "), shopID), ") AND (transaction_date >   '"), dateTime.AddDays(1.0).ToString("yyyy-MM-dd")), " 00:00:00') AND "), " (transaction_date < '"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:59')  AND (transaction_type = 'CustReceipt')) AS [Receipt Balance]) "), " AS Balance "));
				DataRow dataRow2 = ReturnDataRow(strSql, trans);
				if (dataRow2 != null)
				{
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, "select isnull(max(member_closing_id),0)+1 from tblmemberclosing where shop_id=" + Conversions.ToString(shopID) + "", null));
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tblMemberclosing (member_closing_ID,member_id,shop_id,closing_date,closing_balance,comments,Transcation_time) values(" + Conversions.ToString(num), ","), row[0]), ","), shopID), ",'"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:00',"), dataRow2["Opening"]), ",'Opening inserted at the time of data deletion.','"), Openingdate.ToString("yyyy-MM-dd")), " 23:59:00') "));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
					if (IsreplicatedShop)
					{
						CustomerAccountClosing customerAccountClosing = new CustomerAccountClosing();
						customerAccountClosing.ActivityLog = new ActivityLog();
						customerAccountClosing.ActivityLog.SQLType = "INSERT";
						customerAccountClosing.ActivityLog.TableName = "tblMemberClosing";
						customerAccountClosing.ActivityLog.SQL = text;
						BuildSQLLog(customerAccountClosing.ActivityLog, trans);
					}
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

	public static DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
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
}
