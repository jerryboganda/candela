using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GroupDAL
{
	[DebuggerNonUserCode]
	public GroupDAL()
	{
	}

	public bool IsValidateForSave(SecurityGroup objGroup)
	{
		try
		{
			string commandText = "SELECT      GROUP_NAME  FROM         tblSecurityGroup  WHERE GROUP_NAME = N'" + objGroup.GroupName.Replace("'", "''") + "' AND GROUP_ID <> '" + Conversions.ToString(objGroup.GroupID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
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

	public bool IsValidateForDelete(SecurityGroup objGroup)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSecurityUser  WHERE group_id = '" + Conversions.ToString(objGroup.GroupID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSecurityUser)");
				}
			}
			commandText = "SELECT     *   FROM         \ttblSecurityGroupShops  WHERE group_id = '" + Conversions.ToString(objGroup.GroupID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSecurityGroupShops)");
				}
			}
			commandText = "SELECT     *   FROM         tblSecurityFormRight  WHERE group_id = '" + Conversions.ToString(objGroup.GroupID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSecurityFormRight)");
				}
			}
			commandText = "SELECT     *   FROM         tblSecurityControlRight  WHERE groupid = '" + Conversions.ToString(objGroup.GroupID) + "'";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSecurityControlRight)");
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

	public bool Add(SecurityGroup objGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblSecurityGroup([GROUP_NAME],[GROUP_TYPE] ,[GROUP_COMMENTS],[SaleReturnLimit],[DataViewLimitation])  VALUES ( N'" + objGroup.GroupName.Trim().Replace("'", "''") + "', N'" + objGroup.GroupType + "' ,N'" + objGroup.GroupComments.Trim().Replace("'", "''") + "'," + Conversions.ToString(objGroup.SaleReturnLimit) + "," + Conversions.ToString(objGroup.DataViewLimitation) + ") Select Ident_Current('tblSecurityGroup')";
			objGroup.GroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblSecurityGroup(Group_ID , [GROUP_NAME],[GROUP_TYPE] ,[GROUP_COMMENTS],[SaleReturnLimit],[DataViewLimitation])  VALUES (" + Conversions.ToString(objGroup.GroupID) + ",  N'" + objGroup.GroupName.Trim().Replace("'", "''") + "', N'" + objGroup.GroupType + "' ,N'" + objGroup.GroupComments.Trim().Replace("'", "''") + "'," + Conversions.ToString(objGroup.SaleReturnLimit) + "," + Conversions.ToString(objGroup.DataViewLimitation) + ")";
			objGroup.ActivityLog.SQLType = "INSERT";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = commandText;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objGroup.ActivityLog, sqlTransaction);
			commandText = "insert into tblsecuritygroup(group_id , group_name,group_type ,group_comments,candela_client_id,SaleReturnLimit)  values (" + Conversions.ToString(objGroup.GroupID) + ",  '" + objGroup.GroupName.Trim().Replace("'", "\\'") + "', '" + objGroup.GroupType + "' ,'" + objGroup.GroupComments.Trim().Replace("'", "\\'") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "," + Conversions.ToString(objGroup.SaleReturnLimit) + ")";
			objGroup.ActivityLog.SQLType = "INSERT";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = commandText;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objGroup.ActivityLog, sqlTransaction);
			objGroup.ActivityLog.FormAction = "Save";
			objGroup.ActivityLog.RefType = "Group ID";
			objGroup.ActivityLog.LogRef = Conversions.ToString(objGroup.GroupID);
			UtilityDAL.BuildActivityLog(objGroup.ActivityLog, sqlTransaction);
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

	public bool Update(SecurityGroup objGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblSecurityGroup SET  GROUP_NAME = N'" + objGroup.GroupName.Trim().Replace("'", "''") + "',  GROUP_TYPE = N'" + objGroup.GroupType + "',   GROUP_COMMENTS = N'" + objGroup.GroupComments.Trim().Replace("'", "''") + "',   SaleReturnLimit = " + Conversions.ToString(objGroup.SaleReturnLimit) + "   ,DataViewLimitation=" + Conversions.ToString(objGroup.DataViewLimitation) + "  WHERE group_id = " + Conversions.ToString(objGroup.GroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objGroup.ActivityLog.SQLType = "UPDATE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objGroup.ActivityLog, sqlTransaction);
			text = "update tblsecuritygroup set  group_name = '" + objGroup.GroupName.Trim().Replace("'", "\\'") + "',  group_type = '" + objGroup.GroupType + "',   group_comments = '" + objGroup.GroupComments.Trim().Replace("'", "\\'") + "'   SaleReturnLimit = " + Conversions.ToString(objGroup.SaleReturnLimit) + "   where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and group_id = " + Conversions.ToString(objGroup.GroupID);
			objGroup.ActivityLog.SQLType = "UPDATE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objGroup.ActivityLog, sqlTransaction);
			objGroup.ActivityLog.FormAction = "Update";
			objGroup.ActivityLog.RefType = "Group ID";
			objGroup.ActivityLog.LogRef = Conversions.ToString(objGroup.GroupID);
			UtilityDAL.BuildActivityLog(objGroup.ActivityLog, sqlTransaction);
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

	public bool Deleted(SecurityGroup objGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblSecurityGroup  WHERE group_id = " + Conversions.ToString(objGroup.GroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objGroup.ActivityLog.SQLType = "DELETE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objGroup.ActivityLog, sqlTransaction);
			text = "delete from tblsecuritygroup  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and group_id = " + Conversions.ToString(objGroup.GroupID);
			objGroup.ActivityLog.SQLType = "DELETE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objGroup.ActivityLog, sqlTransaction);
			objGroup.ActivityLog.FormAction = "Delete";
			objGroup.ActivityLog.RefType = "Group ID";
			objGroup.ActivityLog.LogRef = Conversions.ToString(objGroup.GroupID);
			UtilityDAL.BuildActivityLog(objGroup.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT tblSecurityGroup.GROUP_ID as [Group ID],tblSecurityGroup.SHOP_ID as  [Shop ID], tblSecurityGroup.GROUP_NAME as  [Group Name], CboTable." + global::Utility.Utility.gstrSystemLanguage + " as [Type] , tblSecurityGroup.GROUP_TYPE as  [Group Type ID] ,tblSecurityGroup.GROUP_COMMENTS as  Comments , tblSecurityGroup.IsSelectedShop , tblSecurityGroup.SaleReturnLimit As [Sale Return Limit], isnull(tblSecurityGroup.DataViewLimitation,0) as [Data View Limitation]     FROM         (SELECT     CboID AS CboID," + global::Utility.Utility.gstrSystemLanguage + "                 FROM cboTableCollection                 WHERE      CboTableName = N'cboSecurityGoupType') CboTable RIGHT OUTER JOIN tblSecurityGroup ON CboTable.CboID = tblSecurityGroup.GROUP_TYPE  ORDER BY [Type], [Group Name]   ";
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

	public bool UpdateLimit(SecurityGroup objGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblSecurityGroup SET  SaleReturnLimit = " + Conversions.ToString(objGroup.SaleReturnLimit) + "   WHERE group_id = " + Conversions.ToString(objGroup.GroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objGroup.ActivityLog.SQLType = "UPDATE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objGroup.ActivityLog, sqlTransaction);
			text = "update tblsecuritygroup set  SaleReturnLimit = " + Conversions.ToString(objGroup.SaleReturnLimit) + "   where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and group_id = " + Conversions.ToString(objGroup.GroupID);
			objGroup.ActivityLog.SQLType = "UPDATE";
			objGroup.ActivityLog.TableName = "tblSecurityGroup";
			objGroup.ActivityLog.SQL = text;
			objGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objGroup.ActivityLog, sqlTransaction);
			objGroup.ActivityLog.FormAction = "Update";
			objGroup.ActivityLog.RefType = "Group ID";
			objGroup.ActivityLog.LogRef = Conversions.ToString(objGroup.GroupID);
			UtilityDAL.BuildActivityLog(objGroup.ActivityLog, sqlTransaction);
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
