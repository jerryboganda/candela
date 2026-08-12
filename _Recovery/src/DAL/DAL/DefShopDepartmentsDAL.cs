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
public class DefShopDepartmentsDAL
{
	[DebuggerNonUserCode]
	public DefShopDepartmentsDAL()
	{
	}

	public bool IsValidateForSave(DefShopDepartments objShopDept)
	{
		try
		{
			string commandText = "SELECT      dept_name, dept_code FROM         tblDefshopdepartment  WHERE Shop_id = N'" + Conversions.ToString(objShopDept.Shop.ShopID) + "' AND dept_name = '" + objShopDept.ShopDepartmentName.Trim().Replace("'", "''") + "'  ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     dept_name, dept_code FROM         tblDefshopdepartment  WHERE Shop_id = N'" + Conversions.ToString(objShopDept.Shop.ShopID) + "' AND dept_code = '" + objShopDept.ShopDepartmentCode.Trim().Replace("'", "''") + "'  ";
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

	/// <summary>
	/// </summary>
	/// <param name="objShopDept"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(DefShopDepartments objShopDept)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(DefShopDepartments objShopDept)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefShopDepartment ( dept_name , dept_code , shop_id , Description, ISreadonly, EnteredBy, EnteredDate)  VALUES ( N'" + objShopDept.ShopDepartmentName.Trim().Replace("'", "''"), "', N'"), objShopDept.ShopDepartmentCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objShopDept.Shop.ShopID)), "', N'"), objShopDept.Discription.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objShopDept.IsReadOnly, "ReadOnly", "")), "', "), objShopDept.EnteredBy), ", GetDate()) "), " Select Ident_Current('TblDefShopDepartment')"));
			objShopDept.ShopDepartmentID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" INSERT INTO TblDefShopDepartment ( dept_id , dept_name , dept_code , shop_id , Description, ISreadonly, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objShopDept.ShopDepartmentID), ", N'"), objShopDept.ShopDepartmentName.Trim().Replace("'", "''")), "', N'"), objShopDept.ShopDepartmentCode.Trim().Replace("'", "''")), "',  '"), Conversions.ToString(objShopDept.Shop.ShopID)), "', N'"), objShopDept.Discription.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objShopDept.IsReadOnly, "ReadOnly", "")), "', "), objShopDept.EnteredBy), ", GetDate()) "));
			objShopDept.ActivityLog.SQLType = "INSERT";
			objShopDept.ActivityLog.TableName = "TblDefShopDepartment";
			objShopDept.ActivityLog.SQL = commandText;
			objShopDept.ActivityLog.ShopID = objShopDept.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopDept.ActivityLog, sqlTransaction);
			objShopDept.ActivityLog.FormAction = "Save";
			objShopDept.ActivityLog.LogRef = Conversions.ToString(objShopDept.ShopDepartmentID);
			objShopDept.ActivityLog.RefType = "Shop Department ID";
			UtilityDAL.BuildActivityLog(objShopDept.ActivityLog, sqlTransaction);
			objShopDept.ActivityLog.SQLType = "INSERT";
			objShopDept.ActivityLog.TableName = "TblDefShopDepartment";
			objShopDept.ActivityLog.SQL = commandText;
			objShopDept.ActivityLog.ShopID = objShopDept.Shop.ShopID;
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

	public bool Update(DefShopDepartments objShopDept)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefShopDepartment SET  dept_name = N'" + objShopDept.ShopDepartmentName.Trim().Replace("'", "''"), "', "), " dept_code = N'"), objShopDept.ShopDepartmentCode.Trim().Replace("'", "''")), "', "), " shop_id = '"), Conversions.ToString(objShopDept.Shop.ShopID)), "',  "), " Description = N'"), objShopDept.Discription.Trim().Replace("'", "''")), "',  "), " ISreadonly = '"), Interaction.IIf(objShopDept.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objShopDept.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE dept_ID = "), objShopDept.ShopDepartmentID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopDept.ActivityLog.SQLType = "UPDATE";
			objShopDept.ActivityLog.TableName = "TblDefShopDepartment";
			objShopDept.ActivityLog.SQL = text;
			objShopDept.ActivityLog.ShopID = objShopDept.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopDept.ActivityLog, sqlTransaction);
			objShopDept.ActivityLog.FormAction = "Update";
			objShopDept.ActivityLog.LogRef = Conversions.ToString(objShopDept.ShopDepartmentID);
			objShopDept.ActivityLog.RefType = "Shop Department ID";
			UtilityDAL.BuildActivityLog(objShopDept.ActivityLog, sqlTransaction);
			objShopDept.ActivityLog.SQLType = "UPDATE";
			objShopDept.ActivityLog.TableName = "TblDefshopDepartment";
			objShopDept.ActivityLog.SQL = text;
			objShopDept.ActivityLog.ShopID = objShopDept.Shop.ShopID;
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

	public bool Deleted(DefShopDepartments objShopDetp)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefShopDepartment  WHERE Dept_id = " + Conversions.ToString(objShopDetp.ShopDepartmentID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopDetp.ActivityLog.SQLType = "DELETE";
			objShopDetp.ActivityLog.TableName = "TblDefShopDepartment";
			objShopDetp.ActivityLog.SQL = text;
			objShopDetp.ActivityLog.ShopID = objShopDetp.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopDetp.ActivityLog, sqlTransaction);
			objShopDetp.ActivityLog.FormAction = "Delete";
			objShopDetp.ActivityLog.LogRef = Conversions.ToString(objShopDetp.ShopDepartmentID);
			objShopDetp.ActivityLog.RefType = "Shop Department ID";
			UtilityDAL.BuildActivityLog(objShopDetp.ActivityLog, sqlTransaction);
			objShopDetp.ActivityLog.SQLType = "DELETE";
			objShopDetp.ActivityLog.TableName = "TblDefShopDepartment";
			objShopDetp.ActivityLog.SQL = text;
			objShopDetp.ActivityLog.ShopID = objShopDetp.Shop.ShopID;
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
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "  SELECT     tbldefShopDepartment.Dept_Id [Dept ID], '[' + tblDefShops.shop_code+ ']   '+tblDefShops.shop_name    [Shop], tbldefShopDepartment.dept_Code [Dept Code], tbldefShopDepartment.dept_Name [Dept Name],    tbldefShopDepartment.Description [Description], tbldefShopDepartment.IsReadOnly [Read Only],   EnteredUser.user_name AS [Entered By],tbldefShopDepartment.EnteredDate,EditedUser.user_name AS [Edited By],tbldefShopDepartment.EditedDate  FROM         tblDefShops INNER JOIN   tbldefShopDepartment ON tblDefShops.shop_id = tbldefShopDepartment.Shop_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefShopDepartment.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefShopDepartment.editedby ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
			{
				text = text + " where (tbldefShopDepartment.shop_id = " + strCondition + "   ) ";
			}
			text += " ORDER BY  dept_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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
