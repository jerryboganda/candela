using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class MultiCurrencyDAL
{
	[DebuggerNonUserCode]
	public MultiCurrencyDAL()
	{
	}

	public bool IsValidateForSave(MultiCurrency objMultyCurrency)
	{
		try
		{
			string commandText = "SELECT Culture_Identifier FROM tblDefCurrency  WHERE Culture_Identifier = N'" + objMultyCurrency.CultureIdentifier.Replace("'", "''") + "' AND Currency_id <> '" + Conversions.ToString(objMultyCurrency.CurrencyID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				if (objMultyCurrency.BaseCurrency)
				{
					commandText = "SELECT Culture_Identifier FROM tblDefCurrency  WHERE Base_Currency = 'True' AND Culture_Identifier =" + objMultyCurrency.CultureIdentifier;
					using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (!sqlDataReader2.HasRows)
					{
						commandText = "SELECT Culture_Identifier FROM tblDefCurrency  WHERE Base_Currency = 'True'";
						using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
						if (sqlDataReader3.HasRows)
						{
							throw new Exception(global::Utility.Utility.gstrMsgBaseCurrency);
						}
					}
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

	public bool Add(MultiCurrency objMultyCurrency)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefCurrency (Currency, Currency_Name, Iso_Currency_Code, Currency_Symbol, Culture_Identifier, Base_Currency, Secondary_Currency)  VALUES ( N'" + objMultyCurrency.CurrencyName.Trim().Replace("'", "''") + "', N'" + objMultyCurrency.CurrencyCountry.Trim().Replace("'", "''") + "', N'" + objMultyCurrency.ISOCurrencyCode.Trim().Replace("'", "''") + "', '" + objMultyCurrency.Symbol + "', N'" + objMultyCurrency.CultureIdentifier.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objMultyCurrency.BaseCurrency) + "', '" + Conversions.ToString(objMultyCurrency.SecondaryCurrency) + "')  Select Ident_Current('tblDefCurrency')";
			objMultyCurrency.CurrencyID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefCurrency (Currency_id, Currency, Currency_Name, Iso_Currency_Code,Currency_Symbol,Culture_Identifier, Base_Currency, Secondary_Currency)  VALUES ( " + Conversions.ToString(objMultyCurrency.CurrencyID) + ", N'" + objMultyCurrency.CurrencyName.Trim().Replace("'", "''") + "', N'" + objMultyCurrency.CurrencyCountry.Trim().Replace("'", "''") + "', N'" + objMultyCurrency.ISOCurrencyCode.Trim().Replace("'", "''") + "', '" + objMultyCurrency.Symbol + "', N'" + objMultyCurrency.CultureIdentifier.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objMultyCurrency.BaseCurrency) + "', '" + Conversions.ToString(objMultyCurrency.SecondaryCurrency) + "') ";
			objMultyCurrency.ActivityLog.SQLType = "INSERT";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = commandText;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMultyCurrency.ActivityLog, sqlTransaction);
			commandText = "insert into tbldefcurrency (currency_id, currency, currency_name, iso_currency_code,currency_symbol,culture_identifier, base_currency, secondary_currency,candela_client_id)  values ( " + Conversions.ToString(objMultyCurrency.CurrencyID) + ", '" + objMultyCurrency.CurrencyName.Trim().Replace("'", "\\'") + "', '" + objMultyCurrency.CurrencyCountry.Trim().Replace("'", "\\'") + "', '" + objMultyCurrency.ISOCurrencyCode.Trim().Replace("'", "\\'") + "', '" + objMultyCurrency.Symbol + "', '" + objMultyCurrency.CultureIdentifier.Trim().Replace("'", "\\'") + "', '" + Conversions.ToString(objMultyCurrency.BaseCurrency) + "', '" + Conversions.ToString(objMultyCurrency.SecondaryCurrency) + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
			objMultyCurrency.ActivityLog.SQLType = "INSERT";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = commandText;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMultyCurrency.ActivityLog, sqlTransaction);
			objMultyCurrency.ActivityLog.FormAction = "Save";
			objMultyCurrency.ActivityLog.LogRef = Conversions.ToString(objMultyCurrency.CurrencyID);
			objMultyCurrency.ActivityLog.RefType = "MultyCurrency ID";
			UtilityDAL.BuildActivityLog(objMultyCurrency.ActivityLog, sqlTransaction);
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

	public bool Update(MultiCurrency objMultyCurrency)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefCurrency SET  Currency = N'" + objMultyCurrency.CurrencyName.Trim().Replace("'", "''") + "',  Currency_Name = N'" + objMultyCurrency.CurrencyCountry.Trim().Replace("'", "''") + "',  Iso_Currency_Code = '" + objMultyCurrency.ISOCurrencyCode + "',   Currency_Symbol = '" + objMultyCurrency.Symbol + "',   Culture_Identifier = N'" + objMultyCurrency.CultureIdentifier.Trim().Replace("'", "''") + "',  Base_Currency = N'" + Conversions.ToString(objMultyCurrency.BaseCurrency) + "',   Secondary_Currency = '" + Conversions.ToString(objMultyCurrency.SecondaryCurrency) + "'  WHERE Currency_id = " + Conversions.ToString(objMultyCurrency.CurrencyID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objMultyCurrency.ActivityLog.SQLType = "UPDATE";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = text;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMultyCurrency.ActivityLog, sqlTransaction);
			text = "update tbldefcurrency set  currency = '" + objMultyCurrency.CurrencyName.Trim().Replace("'", "\\'") + "',  currency_name = '" + objMultyCurrency.CurrencyCountry.Trim().Replace("'", "\\'") + "',  iso_currency_code = '" + objMultyCurrency.ISOCurrencyCode + "',   currency_symbol = '" + objMultyCurrency.Symbol + "',   culture_identifier = '" + objMultyCurrency.CultureIdentifier.Trim().Replace("'", "\\'") + "',  base_currency = '" + Conversions.ToString(objMultyCurrency.BaseCurrency) + "',   secondary_currency = '" + Conversions.ToString(objMultyCurrency.SecondaryCurrency) + "'  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_id = " + Conversions.ToString(objMultyCurrency.CurrencyID);
			objMultyCurrency.ActivityLog.SQLType = "UPDATE";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = text;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMultyCurrency.ActivityLog, sqlTransaction);
			objMultyCurrency.ActivityLog.FormAction = "Update";
			objMultyCurrency.ActivityLog.LogRef = Conversions.ToString(objMultyCurrency.CurrencyID);
			objMultyCurrency.ActivityLog.RefType = "MultyCurrency ID";
			UtilityDAL.BuildActivityLog(objMultyCurrency.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <param name="objMultyCurrency"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(MultiCurrency objMultyCurrency)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefCurrency  WHERE Currency_id = " + Conversions.ToString(objMultyCurrency.CurrencyID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objMultyCurrency.ActivityLog.SQLType = "DELETE";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = text;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMultyCurrency.ActivityLog, sqlTransaction);
			text = "delete from tbldefcurrency  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_id = " + Conversions.ToString(objMultyCurrency.CurrencyID);
			objMultyCurrency.ActivityLog.SQLType = "DELETE";
			objMultyCurrency.ActivityLog.TableName = "tblDefCurrency";
			objMultyCurrency.ActivityLog.SQL = text;
			objMultyCurrency.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMultyCurrency.ActivityLog, sqlTransaction);
			objMultyCurrency.ActivityLog.FormAction = "Delete";
			objMultyCurrency.ActivityLog.LogRef = Conversions.ToString(objMultyCurrency.CurrencyID);
			objMultyCurrency.ActivityLog.RefType = "MultyCurrency ID";
			UtilityDAL.BuildActivityLog(objMultyCurrency.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT    Currency_id [Currency ID], Currency [Currency Name], Currency_Name [Currency Country], Iso_Currency_Code [ISO Currency Code], Currency_Symbol [Currency Symbol], Culture_Identifier [Culture Identifier], Base_Currency [Base Currency], Secondary_Currency [Secondary Currency]  FROM         tblDefCurrency  ORDER BY Currency_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetMultiCurrency.ToString());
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

	public string GetCurrencySymbol(string strCondition = "")
	{
		string result = default(string);
		try
		{
			DataTable dataTable = new DataTable();
			string strSql = "SELECT     tblDefCurrency.Currency_Symbol FROM tblDefCurrency INNER JOIN tblShopConfiguration ON tblDefCurrency.Currency_id = tblShopConfiguration.config_value WHERE  tblShopConfiguration.config_name = 'Shop_Default_Currency' and shop_id in (" + strCondition + ")";
			dataTable = new DALReports().GetDataTable(strSql);
			string text = Conversions.ToString(dataTable.Rows[0][0]);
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

	public bool DeleteValidation(int CurrencyID, string condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "SELECT  top 10   currency_id   FROM         tblsales  WHERE currency_id = '" + Conversions.ToString(CurrencyID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblsales)");
				}
			}
			commandText = "SELECT     *   FROM         tblCurrencyRates  WHERE currency_id = '" + Conversions.ToString(CurrencyID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblCurrencyRates)");
				}
			}
			commandText = "SELECT     *   FROM         tblShopConfiguration  WHERE  config_name = 'Shop_Default_Currency' and config_value = '" + Conversions.ToString(CurrencyID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblShopConfiguration)");
				}
			}
			SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(commandText: (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "Product Defination", TextCompare: true) != 0) ? ("Select count(*) as count from tblshopConfiguration where config_name like 'Shop_Default_Currency' and config_value='" + Conversions.ToString(CurrencyID) + "'") : ("select count(*) as count from tbldefproducts where CurrencyID=" + Conversions.ToString(CurrencyID) + ""), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader4.HasRows)
			{
				sqlDataReader4.Read();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader4["count"], 0, TextCompare: true))
				{
					return true;
				}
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
}
