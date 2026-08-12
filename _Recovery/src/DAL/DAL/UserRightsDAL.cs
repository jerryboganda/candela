using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class UserRightsDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public UserRightsDAL()
	{
		strSQL = string.Empty;
	}

	public DataTable GetAll(int GroupID, int UserID)
	{
		try
		{
			strSQL = "SELECT UDR.GroupID as [Group ID], UDR.userid as [User ID], D.deptid as [Dept ID], D.deptname as [Dept Name], convert(bit,0) as selector    FROM tblmmDefDepartment as D left outer join   ( select * from tblmmDefUserDeptRights   where UserID = " + Conversions.ToString(UserID) + " and GroupID = " + Conversions.ToString(GroupID) + ")as UDR  ON UDR.deptID = D.deptID";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public DataTable GetUsers(int GroupID)
	{
		try
		{
			strSQL = "SELECt TblSecurityUser.User_name as [User Name], TblSecurityUser.User_id as [User ID] FROM TblSecurityUser INNER JOIN tblSecurityGroup ON TblSecurityUser.GROUP_ID = tblSecurityGroup.GROUP_ID where tblSecurityGroup.GROUP_ID = " + Conversions.ToString(GroupID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Update(UserRights objUserRights)
	{
		try
		{
			if (objUserRights == null)
			{
				return false;
			}
			if (objUserRights.DepartmentID == null)
			{
				return false;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string text = "Insert Into tblmmDefUserDeptRights ( GroupID , UserID, DeptID, EditedUserID, EditedDate)  Values(@GroupID , @UserID, @DeptID, " + Conversions.ToString(objUserRights.EditedUserID) + ", '" + objUserRights.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "') select ident_current('tblmmDefUserDeptRights') ";
				string text2 = "Delete From tblmmDefUserDeptRights  Where GroupID = @GroupID and UserID = @UserID";
				SqlParameter[] array = new SqlParameter[3]
				{
					SQLHelper.CreateParameter("@GroupID", SqlDbType.BigInt, objUserRights.GroupID),
					SQLHelper.CreateParameter("@UserID", SqlDbType.BigInt, objUserRights.UserID),
					SQLHelper.CreateParameter("@DeptID", SqlDbType.BigInt, null)
				};
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, array, ref RecrodAffected);
				objUserRights.ActivityLog.SQLType = "DELETE";
				objUserRights.ActivityLog.TableName = "tblmmDefUserDeptRights";
				objUserRights.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLog(objUserRights.ActivityLog, sqlTransaction);
				foreach (Department item in objUserRights.DepartmentID)
				{
					array[2].Value = item.DeptId;
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, array)));
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblmmDefUserDeptRights";
					item.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				}
				objUserRights.ActivityLog.FormAction = "Update";
				objUserRights.ActivityLog.LogRef = Conversions.ToString(objUserRights.GroupID);
				objUserRights.ActivityLog.RefType = "Group ID";
				UtilityDAL.BuildActivityLog(objUserRights.ActivityLog, sqlTransaction);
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
		catch (SqlException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SqlException ex6 = ex5;
			throw ex6;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
	}
}
