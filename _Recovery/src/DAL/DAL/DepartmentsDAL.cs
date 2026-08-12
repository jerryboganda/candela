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
public class DepartmentsDAL
{
	[DebuggerNonUserCode]
	public DepartmentsDAL()
	{
	}

	public bool Add(Department objDept)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefDepartment ( DeptName, DeptCode, DeptType, SortOrder, MIVariance, Comments,Readonly, CompanyName,ContactPerson,  MobileNo,OfficeNo, EmailId, CompanyAddress, EnteredUserId, EnteredDate )  VALUES ( N'" + objDept.DeptName.Trim().Replace("'", "''"), "', N'"), objDept.DeptCode.Trim().Replace("'", "''")), "', '"), objDept.DeptType.Trim().Replace("'", "''")), "', "), " "), Conversions.ToString(objDept.SortOrder)), ","), Conversions.ToString(objDept.MIVariance)), ", N'"), objDept.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objDept.IsReadonly, "ReadOnly", "")), "', "), " N'"), objDept.CompanyName.Trim().Replace("'", "''")), "',N'"), objDept.ContactPerson.Trim().Replace("'", "''")), "', N'"), objDept.MobileNo.Trim().Replace("'", "''")), "', "), " N'"), objDept.OfficeNo.Trim().Replace("'", "''")), "', N'"), objDept.EmailId.Trim().Replace("'", "''")), "',N'"), objDept.CompanyAddress.Trim().Replace("'", "''")), "',"), " "), objDept.EnteredUserId), ", '"), Strings.Format(objDept.EnteredDate, "yyyy/MM/dd hh:mm:ss tt")), "') "), " Select Ident_Current('tblmmDefDepartment')"));
			objDept.DeptId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefDepartment (DeptId , DeptName, DeptCode, DeptType, SortOrder, MIVariance, Comments,Readonly, CompanyName,ContactPerson,  MobileNo,OfficeNo, EmailId, CompanyAddress, EnteredUserId, EnteredDate )  VALUES ( " + Conversions.ToString(objDept.DeptId), ", N'"), objDept.DeptName.Trim().Replace("'", "''")), "', N'"), objDept.DeptCode.Trim().Replace("'", "''")), "', '"), objDept.DeptType.Trim().Replace("'", "''")), "', "), " "), Conversions.ToString(objDept.SortOrder)), ","), Conversions.ToString(objDept.MIVariance)), ", N'"), objDept.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objDept.IsReadonly, "ReadOnly", "")), "', "), " N'"), objDept.CompanyName.Trim().Replace("'", "''")), "',N'"), objDept.ContactPerson.Trim().Replace("'", "''")), "', N'"), objDept.MobileNo.Trim().Replace("'", "''")), "', "), " N'"), objDept.OfficeNo.Trim().Replace("'", "''")), "', N'"), objDept.EmailId.Trim().Replace("'", "''")), "',N'"), objDept.CompanyAddress.Trim().Replace("'", "''")), "',"), " "), objDept.EnteredUserId), ", '"), objDept.EnteredDate), "'"));
			objDept.ActivityLog.SQLType = "INSERT";
			objDept.ActivityLog.TableName = "tblmmDefDepartment";
			objDept.ActivityLog.SQL = commandText;
			objDept.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDept.ActivityLog, sqlTransaction);
			objDept.ActivityLog.FormAction = "Save";
			objDept.ActivityLog.LogRef = Conversions.ToString(objDept.DeptId);
			objDept.ActivityLog.RefType = "Dept Id";
			UtilityDAL.BuildActivityLog(objDept.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     D.DeptId, D.DeptName AS [Department Name], D.DeptCode AS [Department Code], D.DeptType AS [Department Type], D.SortOrder AS [Sort Order], D.MIVariance,  D.Comments, D.Readonly, D.CompanyName AS [Company Name], D.ContactPerson AS [Contact Person], D.MobileNo AS [Mobile No], D.OfficeNo AS [Office No], D.EmailId AS [Email Id], D.CompanyAddress AS Address, D.EnteredUserId, D.EnteredDate [Entered Date],U.User_name [Entered User Name], D.EditedUserId,D.EditedDate [Edited Date], TblSecurityUser.User_Name [Edited User Name]  FROM         tblmmDefDepartment AS D INNER JOIN TblSecurityUser AS U ON D.EnteredUserId = U.User_id LEFT OUTER JOIN TblSecurityUser ON D.EditedUserId = TblSecurityUser.User_id  Order By D.SortOrder";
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

	public bool Update(Department objDept)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmDefDepartment SET  DeptName = N'" + objDept.DeptName, "', "), " DeptCode = N'"), objDept.DeptCode.Trim().Replace("'", "''")), "', "), " DeptType = N'"), objDept.DeptType.Trim().Replace("'", "''")), "', "), " MIVariance = "), Conversions.ToString(objDept.MIVariance)), ",  "), " SortOrder = "), Conversions.ToString(objDept.SortOrder)), ",  "), " Comments = N'"), objDept.Comments.Trim().Replace("'", "''")), "',  "), " Readonly = N'"), Interaction.IIf(objDept.IsReadonly, "ReadOnly", "")), "', "), " CompanyName = N'"), objDept.CompanyName.Trim().Replace("'", "''")), "',  "), " ContactPerson = N'"), objDept.ContactPerson.Trim().Replace("'", "''")), "',  "), " MobileNo = N'"), objDept.MobileNo.Trim().Replace("'", "''")), "',  "), " OfficeNo = N'"), objDept.OfficeNo.Trim().Replace("'", "''")), "',  "), " EmailId = N'"), objDept.EmailId.Trim().Replace("'", "''")), "',  "), " CompanyAddress = N'"), objDept.CompanyAddress.Trim().Replace("'", "''")), "',  "), " EditedUserId = "), objDept.EditedUserId), ",  "), " EditedDate = '"), Strings.Format(objDept.EnteredDate, "yyyy/MM/dd hh:mm:ss tt")), "'  "), " WHERE DeptId = "), objDept.DeptId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDept.ActivityLog.SQLType = "UPDATE";
			objDept.ActivityLog.TableName = "tblmmDefDepartment";
			objDept.ActivityLog.SQL = text;
			objDept.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDept.ActivityLog, sqlTransaction);
			objDept.ActivityLog.FormAction = "Update";
			objDept.ActivityLog.LogRef = Conversions.ToString(objDept.DeptId);
			objDept.ActivityLog.RefType = "Dept ID";
			UtilityDAL.BuildActivityLog(objDept.ActivityLog, sqlTransaction);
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

	public bool Deleted(Department objDept)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmDefDepartment  WHERE DeptId = " + Conversions.ToString(objDept.DeptId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDept.ActivityLog.SQLType = "DELETE";
			objDept.ActivityLog.TableName = "tblmmDefDepartment";
			objDept.ActivityLog.SQL = text;
			objDept.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDept.ActivityLog, sqlTransaction);
			objDept.ActivityLog.FormAction = "Delete";
			objDept.ActivityLog.LogRef = Conversions.ToString(objDept.DeptId);
			objDept.ActivityLog.RefType = "Dept ID";
			UtilityDAL.BuildActivityLog(objDept.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 547)
			{
				sqlTransaction.Rollback();
				throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
			}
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
