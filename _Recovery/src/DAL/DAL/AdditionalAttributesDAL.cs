using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class AdditionalAttributesDAL
{
	[DebuggerNonUserCode]
	public AdditionalAttributesDAL()
	{
	}

	public bool Update(AdditionalAttributes objAdditionalAttributes)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = objAdditionalAttributes.AttributeCaption.Replace("'", "''");
			string text2 = "UPDATE tblDefAttributes SET AttributeCaption = '" + text + "',  EditedUserID= " + Conversions.ToString(objAdditionalAttributes.EditedBy) + ",  EditedDateTime= GetDate()  WHERE AttributeID = " + Conversions.ToString(objAdditionalAttributes.AttributeID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
			objAdditionalAttributes.ActivityLog.SQLType = "UPDATE";
			objAdditionalAttributes.ActivityLog.TableName = "tblDefAttributes";
			objAdditionalAttributes.ActivityLog.SQL = text2;
			objAdditionalAttributes.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAdditionalAttributes.ActivityLog, sqlTransaction);
			objAdditionalAttributes.ActivityLog.FormAction = "Update";
			objAdditionalAttributes.ActivityLog.LogRef = Conversions.ToString(objAdditionalAttributes.AttributeID);
			objAdditionalAttributes.ActivityLog.RefType = "Attribute ID";
			UtilityDAL.BuildActivityLog(objAdditionalAttributes.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     * FROM         tblDefAttributes ";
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
}
