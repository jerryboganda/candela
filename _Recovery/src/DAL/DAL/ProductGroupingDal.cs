using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ProductGroupingDal
{
	[DebuggerNonUserCode]
	public ProductGroupingDal()
	{
	}

	public bool Add(List<ProductAssemblyGroup> objProductGroup)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			foreach (ProductAssemblyGroup item in objProductGroup)
			{
				empty = "Insert into tblProductGroups (ProductItemId, EnteredDateTime, GroupName)  VALUES (" + Conversions.ToString(item.productItemID) + ", getdate(), '" + item.GroupName + "') SELECT SCOPE_IDENTITY() AS LastGeneratedID";
				string commandText = empty;
				long RecrodAffected = 0L;
				int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblProductGroups";
				item.ActivityLog.SQL = empty;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "INSERT";
				item.ActivityLog.LogRef = Conversions.ToString(num);
				item.ActivityLog.RefType = "Pk ID Product Group";
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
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

	public bool Update(List<ProductAssemblyGroup> objProductGroup, string GroupName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblProductGroups where GroupName = '" + GroupName + "' ";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			ProductAssemblyGroup productAssemblyGroup = new ProductAssemblyGroup();
			productAssemblyGroup.ActivityLog.SQLType = "DELETE";
			productAssemblyGroup.ActivityLog.TableName = "tblProductGroups";
			productAssemblyGroup.ActivityLog.SQL = empty;
			productAssemblyGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(productAssemblyGroup.ActivityLog, sqlTransaction);
			productAssemblyGroup.ActivityLog.FormAction = "DELETE";
			productAssemblyGroup.ActivityLog.LogRef = Conversions.ToString(0);
			productAssemblyGroup.ActivityLog.RefType = "Pk ID Product Group";
			UtilityDAL.BuildActivityLog(productAssemblyGroup.ActivityLog, sqlTransaction);
			empty = string.Empty;
			foreach (ProductAssemblyGroup item in objProductGroup)
			{
				empty = "Insert into tblProductGroups (ProductItemId, EnteredDateTime, GroupName)  VALUES (" + Conversions.ToString(item.productItemID) + ", getdate(), '" + item.GroupName + "') SELECT SCOPE_IDENTITY() AS LastGeneratedID";
				string commandText2 = empty;
				RecrodAffected = 0L;
				int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblProductGroups";
				item.ActivityLog.SQL = empty;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "INSERT";
				item.ActivityLog.LogRef = Conversions.ToString(num);
				item.ActivityLog.RefType = "Pk ID Product Group";
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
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

	public bool Deleted(string GroupName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			ProductAssemblyGroup productAssemblyGroup = new ProductAssemblyGroup();
			string empty = string.Empty;
			empty = "Delete from tblProductGroups where GroupName = '" + GroupName + "' ";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			productAssemblyGroup.ActivityLog.SQLType = "DELETE";
			productAssemblyGroup.ActivityLog.TableName = "tblProductGroups";
			productAssemblyGroup.ActivityLog.SQL = empty;
			productAssemblyGroup.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(productAssemblyGroup.ActivityLog, sqlTransaction);
			productAssemblyGroup.ActivityLog.FormAction = "DELETE";
			productAssemblyGroup.ActivityLog.LogRef = Conversions.ToString(0);
			productAssemblyGroup.ActivityLog.RefType = "Pk ID Product Group";
			UtilityDAL.BuildActivityLog(productAssemblyGroup.ActivityLog, sqlTransaction);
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
			string strSql = "select GroupName,count(pkid) as Count from tblProductGroups group by groupname ";
			return new DALReports().GetDataTable(strSql);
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

	public bool CheckUniqueGroupName(string GroupName)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GroupName, "", TextCompare: true) == 0)
		{
			return false;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "select Count(isnull(pkid,0)) as totalCount from tblProductGroups where groupname = '" + GroupName + "'";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			sqlTransaction.Commit();
			if (num > 0)
			{
				return true;
			}
			return false;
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
