using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopMessages
{
	private bool DatalogEntery;

	public DataTable GetRecords(ShopMessage ObjShopMessages)
	{
		string text = "";
		try
		{
			string text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjShopMessages.ShopIDs, "", TextCompare: true) == 0) ? "" : (" AND (tblshopmessages.message_from in (" + ObjShopMessages.ShopIDs + ") or tblshopmessages.message_to in (" + ObjShopMessages.ShopIDs + "))"));
			if ((ObjShopMessages.MessageStatus == 0) | (ObjShopMessages.MessageStatus == 1))
			{
				text2 = text2 + " AND tblshopmessages.message_status = " + Conversions.ToString(ObjShopMessages.MessageStatus);
			}
			string text3 = " SELECT tblShopMessages.Message_id, tblShopMessages.Message_from as Message_from_id, tblShopMessages.Message_to as Message_to_id, tblShopMessages.message_date, tblShopMessages.message_content,  CASE WHEN tblshopmessages.Message_from = -1 THEN 'Head Office' ELSE tbldefshops.shop_name END AS Message_From, CASE WHEN tblshopmessages.Message_to = -1 THEN 'Head Office' ELSE tbldefshops.shop_name END AS Message_To, CASE WHEN tblShopMessages.message_status=1 then 'Read' ELSE 'Unread' END AS Message_Status  FROM tblShopMessages LEFT JOIN tblDefShops ON tblDefShops.shop_id = tblShopMessages.message_from OR tblDefShops.shop_id = tblShopMessages.message_to ";
			text3 = text3 + " Where 1 = 1 AND LEFT(CONVERT(varchar,tblshopmessages.message_Date,120),10) >= '" + Strings.Format(ObjShopMessages.FromDate, "yyyy-MM-dd") + "' and LEFT(CONVERT(varchar,tblshopmessages.message_Date,120),10) <= '" + Strings.Format(ObjShopMessages.ToDate, "yyyy-MM-dd") + "' " + text2;
			text3 += " ORDER BY tblShopMessages.message_date DESC ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text3, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ShopMessages");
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

	public bool AddRcords(ShopMessage objShopMessage)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				Array array = Strings.Split(objShopMessage.ShopIDs, ",", -1, CompareMethod.Text);
				int length = array.Length;
				int num = length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string text;
					if (!DatalogEntery)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" Insert into tblshopmessages (message_date, message_from, message_to,message_content,message_status)  values ('" + Strings.Format(objShopMessage.MessageDate, "yyyy-MM-dd"), "',"), Interaction.IIf(Conversions.ToDouble(objShopMessage.MessageFrom) == -1.0, objShopMessage.MessageFrom, RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null)))), ","), Interaction.IIf(Conversions.ToDouble(objShopMessage.MessageTo) == -1.0, objShopMessage.MessageTo, RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null)))), ",N'"), objShopMessage.MessageContext), "',0) "));
					}
					else
					{
						int maxID = GetMaxID("tblshopmessages", "message_id", Conversions.ToInteger(objShopMessage.MessageFrom), sqlTransaction);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Insert into tblshopmessages (message_id, message_date, message_from, message_to,message_content,message_status)  values (" + Conversions.ToString(maxID), ", '"), Strings.Format(objShopMessage.MessageDate, "yyyy-MM-dd")), "',"), Interaction.IIf(Conversions.ToDouble(objShopMessage.MessageFrom) == -1.0, objShopMessage.MessageFrom, RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null)))), ","), Interaction.IIf(Conversions.ToDouble(objShopMessage.MessageTo) == -1.0, objShopMessage.MessageTo, RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null)))), ",N'"), objShopMessage.MessageContext), "',0)"));
					}
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					objShopMessage.ActivityLog.SQLType = "INSERT";
					objShopMessage.ActivityLog.TableName = "tblshopmessages";
					objShopMessage.ActivityLog.SQL = text;
					objShopMessage.ActivityLog.ShopID = Conversions.ToInteger(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null));
					UtilityDAL.BuildSQLLog(objShopMessage.ActivityLog, sqlTransaction);
					num2++;
				}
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
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool UpdateRcords(ShopMessage objShopMessage)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblshopmessages set message_status = 1 where message_id = " + Conversions.ToString(objShopMessage.MessageID) + " and message_from = " + objShopMessage.MessageFrom;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objShopMessage.ActivityLog.SQLType = "INSERT";
			objShopMessage.ActivityLog.TableName = "tblshopmessages";
			objShopMessage.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopMessage.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Delete(ShopMessage objShopMessage)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblshopmessages  WHERE Message_id = " + Conversions.ToString(objShopMessage.MessageID) + " and message_from = " + objShopMessage.MessageFrom;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopMessage.ActivityLog.SQLType = "DELETE";
			objShopMessage.ActivityLog.TableName = "tblshopmessages";
			objShopMessage.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopMessage.ActivityLog, sqlTransaction);
			objShopMessage.ActivityLog.FormAction = "Delete";
			objShopMessage.ActivityLog.LogRef = Conversions.ToString(objShopMessage.MessageID);
			objShopMessage.ActivityLog.RefType = "Message ID";
			UtilityDAL.BuildActivityLog(objShopMessage.ActivityLog, sqlTransaction);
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

	public string funCheckHOShopMessages(int ShopID)
	{
		string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblShopMessages.message_date, tblShopMessages.message_content, tblDefShops.shop_name  FROM tblShopMessages LEFT OUTER JOIN tblDefShops ON tblShopMessages.message_from = tblDefShops.shop_id  Where (message_to = ", Interaction.IIf(ShopID == 0, -1, ShopID)), ") And (message_status = 0) "), " ORDER BY message_date DESC "));
		DALReports dALReports = new DALReports();
		DataTable dataTable = dALReports.GetDataTable(strSql);
		string text = "";
		checked
		{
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
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("(" + Conversions.ToString(num2 + 1), ") From "), Interaction.IIf(dataTable.Rows[num2]["shop_name"].ToString().Length == 0, "Head Office", dataTable.Rows[num2]["shop_name"].ToString())), " "), " On "), dataTable.Rows[num2]["message_date"].ToString()), ""), "\r\n"), " --------------------------- "), "\r\n"), dataTable.Rows[num2]["message_content"].ToString()), "  "), "\r\n"), " --------------------------- "), "\r\n"));
				num2++;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0)
			{
				return "";
			}
			return text + "\r\n\r\n\r\nDouble click to change status .. ";
		}
	}

	public ShopMessages()
	{
		DatalogEntery = false;
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private int GetMaxID(string TableName, string ColumnName, int Shop_ID, SqlTransaction trans)
	{
		try
		{
			string text = "";
			text = "Select isnull(Max(" + ColumnName + "),0) + 1 as MaxID from " + TableName + " where message_from = " + Conversions.ToString(Shop_ID);
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0])));
			}
			throw new Exception("Error occured while retrieving new " + TableName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
