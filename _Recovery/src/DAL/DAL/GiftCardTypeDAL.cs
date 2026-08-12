using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GiftCardTypeDAL
{
	[DebuggerNonUserCode]
	public GiftCardTypeDAL()
	{
	}

	public bool Add(GiftCardType objGiftCard, string region)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objGiftCard.Expiry.Trim(), string.Empty, TextCompare: true) == 0)
				{
					objGiftCard.Expiry = "0";
				}
				string commandText = "INSERT INTO tbldefCardType ( Name, Code, Comments, Created_by, Created_Date,ExpireAfterDays)  VALUES ( N'" + objGiftCard.Name.Trim().Replace("'", "''") + "', N'" + objGiftCard.Code.Trim().Replace("'", "''") + "', N'" + objGiftCard.Comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGiftCard.EnteredBy) + ", GetDate(), " + objGiftCard.Expiry.Trim() + ") Select Ident_Current('tbldefCardType')";
				objGiftCard.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tbldefCardType (ID, Name, Code, Comments, Created_by, Created_Date,ExpireAfterDays)  VALUES (" + Conversions.ToString(objGiftCard.ID) + ", N'" + objGiftCard.Name.Trim().Replace("'", "''") + "', N'" + objGiftCard.Code.Trim().Replace("'", "''") + "', N'" + objGiftCard.Comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGiftCard.EnteredBy) + ", GetDate(), " + objGiftCard.Expiry.Trim() + ")";
				objGiftCard.ActivityLog.SQLType = "INSERT";
				objGiftCard.ActivityLog.TableName = "tbldefCardType";
				objGiftCard.ActivityLog.SQL = commandText;
				objGiftCard.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objGiftCard.ActivityLog, sqlTransaction);
				objGiftCard.ActivityLog.FormAction = "Save";
				objGiftCard.ActivityLog.LogRef = Conversions.ToString(objGiftCard.ID);
				objGiftCard.ActivityLog.RefType = "Gift Card Type ID";
				UtilityDAL.BuildActivityLog(objGiftCard.ActivityLog, sqlTransaction);
				string[] array = region.Split(',');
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
					commandText = "INSERT INTO tblGiftCardRegions ( GiftCardType_Id,Region_Id)  VALUES ( N'" + Conversions.ToString(objGiftCard.ID) + "', N'" + Conversions.ToString(Convert.ToInt32(array[num2])) + "') select ident_current('tblGiftCardRegions')";
					int num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblGiftCardRegions (id, GiftCardType_Id,Region_Id)  VALUES ( " + Conversions.ToString(num5) + ",N'" + Conversions.ToString(objGiftCard.ID) + "', N'" + Conversions.ToString(Convert.ToInt32(array[num2])) + "')";
					objGiftCard.ActivityLog.SQLType = "INSERT";
					objGiftCard.ActivityLog.TableName = "tblGiftCardRegions";
					objGiftCard.ActivityLog.SQL = commandText;
					objGiftCard.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objGiftCard.ActivityLog, sqlTransaction);
					objGiftCard.ActivityLog.FormAction = "Save";
					objGiftCard.ActivityLog.LogRef = Conversions.ToString(num5);
					objGiftCard.ActivityLog.RefType = "Gift Card Region ID";
					UtilityDAL.BuildActivityLog(objGiftCard.ActivityLog, sqlTransaction);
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
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     tbldefCardType.id, tbldefCardType.Name, tbldefCardType.code as [Code],tbldefCardType.ExpireAfterDays AS [Expiry_Days], tbldefCardType.Comments, tbldefCardType.created_by as [Created_by_ID] , TblSecurityUser.User_name AS [Entered By],  tbldefCardType.created_date AS [Entered Date], tbldefCardType.modified_by AS [Edited_By_id],  TblSecurityUser_1.User_name AS [Edited By], tbldefCardType.modified_date AS [Edited Date]  FROM         TblSecurityUser AS TblSecurityUser_1 RIGHT OUTER JOIN  tbldefCardType ON TblSecurityUser_1.User_id = tbldefCardType.modified_by LEFT OUTER JOIN  TblSecurityUser ON tbldefCardType.created_by = TblSecurityUser.User_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public bool IsValidateForSave(GiftCardType objGiftCard)
	{
		try
		{
			string commandText = "SELECT      name, code FROM         tbldefcardType WHERE name = N'" + objGiftCard.Name.Replace("'", "''") + "' AND ID <> '" + Conversions.ToString(objGiftCard.ID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     name, code FROM         tbldefcardType  WHERE code = N'" + objGiftCard.Code.Replace("'", "''") + "'  AND ID <> '" + Conversions.ToString(objGiftCard.ID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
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

	public bool IsValidateForDelete(GiftCardType ObjGiftCard)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tbldefCards  WHERE card_type_id = '" + Conversions.ToString(ObjGiftCard.ID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tbldefCards)");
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

	public bool Update(GiftCardType obj, string region)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "UPDATE tbldefcardtype SET  Name = N'" + obj.Name.Trim().Replace("'", "''") + "',  Code = N'" + obj.Code.Trim().Replace("'", "''") + "',  comments = N'" + obj.Comments.Trim().Replace("'", "''") + "',   modified_by= " + Conversions.ToString(obj.EditedBy) + ",  modified_date= GetDate() ,ExpireAfterDays=" + obj.Expiry + " WHERE ID  = " + Conversions.ToString(obj.ID);
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				obj.ActivityLog.SQLType = "UPDATE";
				obj.ActivityLog.TableName = "tbldefcardtype";
				obj.ActivityLog.SQL = text;
				obj.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
				obj.ActivityLog.FormAction = "Update";
				obj.ActivityLog.LogRef = Conversions.ToString(obj.ID);
				obj.ActivityLog.RefType = "Gift Card Type ID";
				UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
				text = "Delete from tblGiftCardRegions where GiftCardType_id=" + Conversions.ToString(obj.ID) + "";
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				obj.ActivityLog.SQLType = "Delete";
				obj.ActivityLog.TableName = "tblGiftCardRegions";
				obj.ActivityLog.SQL = text;
				obj.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
				obj.ActivityLog.FormAction = "Delete";
				obj.ActivityLog.LogRef = Conversions.ToString(obj.ID);
				obj.ActivityLog.RefType = "Gift Card Type ID";
				UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
				string[] array = region.Split(',');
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
					text = "INSERT INTO tblGiftCardRegions ( GiftCardType_Id,Region_Id)  VALUES ( N'" + Conversions.ToString(obj.ID) + "', N'" + Conversions.ToString(Convert.ToInt32(array[num2])) + "') select ident_current('tblGiftCardRegions')";
					int num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
					text = "INSERT INTO tblGiftCardRegions (id, GiftCardType_Id,Region_Id)  VALUES ( " + Conversions.ToString(num5) + ",N'" + Conversions.ToString(obj.ID) + "', N'" + Conversions.ToString(Convert.ToInt32(array[num2])) + "')";
					obj.ActivityLog.SQLType = "INSERT";
					obj.ActivityLog.TableName = "tblGiftCardRegions";
					obj.ActivityLog.SQL = text;
					obj.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
					obj.ActivityLog.FormAction = "Save";
					obj.ActivityLog.LogRef = Conversions.ToString(num5);
					obj.ActivityLog.RefType = "Gift Card Region ID";
					UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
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
	}

	public bool Deleted(GiftCardType obj)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefcardtype  WHERE ID = " + Conversions.ToString(obj.ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			obj.ActivityLog.SQLType = "DELETE";
			obj.ActivityLog.TableName = "tbldefcardtype";
			obj.ActivityLog.SQL = text;
			obj.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
			obj.ActivityLog.FormAction = "Delete";
			obj.ActivityLog.LogRef = Conversions.ToString(obj.ID);
			obj.ActivityLog.RefType = "Gift Card Type ID";
			UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
			text = "Delete from tblGiftCardRegions where GiftCardType_id=" + Conversions.ToString(obj.ID) + "";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			obj.ActivityLog.SQLType = "Delete";
			obj.ActivityLog.TableName = "tblGiftCardRegions";
			obj.ActivityLog.SQL = text;
			obj.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
			obj.ActivityLog.FormAction = "Delete";
			obj.ActivityLog.LogRef = Conversions.ToString(obj.ID);
			obj.ActivityLog.RefType = "Gift Card Type ID";
			UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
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
}
