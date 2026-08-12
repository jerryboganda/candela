using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class EmployeeAttendenceDAL
{
	private bool DatalogEntery;

	public EmployeeAttendenceDAL()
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

	public bool IsValidateForSave(EmployeeAttendence objModel)
	{
		try
		{
			string commandText = "SELECT  Employee_ID  FROM         tblEmployeeAttendance  WHERE Employee_ID = " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + " AND Attendance_DATE = '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception("Duplicate entry is not allowed in the same date against an employee. Please update an existing record");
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

	public bool Add(EmployeeAttendence objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			empty2 = ((!objModel.TimeIn.HasValue) ? "NULL" : ("'" + objModel.TimeIn.Value.ToString("hh:mm tt") + "'"));
			empty3 = ((!objModel.TimeOut.HasValue) ? "NULL" : ("'" + objModel.TimeOut.Value.ToString("hh:mm tt") + "'"));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Leave", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Absent", TextCompare: true) == 0))
			{
				empty2 = "NULL";
				empty3 = "NULL";
			}
			if (!DatalogEntery)
			{
				empty = "INSERT INTO [tblEmployeeAttendance] ( [Shop_ID], [Employee_ID], [Attendance_Date], [Time_IN], [Time_OUT], [Status], [Comments])  VALUES ( " + Conversions.ToString(objModel.Shop.ShopID) + ", " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + ", '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "', " + empty2 + ", " + empty3 + " , '" + objModel.Status + "',N'" + objModel.Comments.Trim().Replace("'", "''") + "')  Select Ident_Current('tblEmployeeAttendance')";
				objModel.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			}
			else
			{
				objModel.ID = new DALReports().GetMaxID("tblEmployeeAttendance", "employee_attendance_id", objModel.Shop.ShopID, sqlTransaction);
				empty = "INSERT INTO [tblEmployeeAttendance] ( employee_attendance_id, [Shop_ID], [Employee_ID], [Attendance_Date], [Time_IN], [Time_OUT], [Status], [Comments])  VALUES (" + Conversions.ToString(objModel.ID) + " ,  " + Conversions.ToString(objModel.Shop.ShopID) + ", " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + ", '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "', " + empty2 + ", " + empty3 + " , '" + objModel.Status + "',N'" + objModel.Comments.Trim().Replace("'", "''") + "') ";
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objModel.ActivityLog.SQLType = "INSERT";
			objModel.ActivityLog.TableName = "tblEmployeeAttendance";
			objModel.ActivityLog.SQL = empty;
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			objModel.ActivityLog.FormAction = "Save";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.ID);
			objModel.ActivityLog.RefType = "Employee Attendence ID";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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

	public bool Update(EmployeeAttendence objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			empty2 = ((!objModel.TimeIn.HasValue) ? "NULL" : ("'" + objModel.TimeIn.Value.ToString("hh:mm tt") + "'"));
			empty3 = ((!objModel.TimeOut.HasValue) ? "NULL" : ("'" + objModel.TimeOut.Value.ToString("hh:mm tt") + "'"));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Leave", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Absent", TextCompare: true) == 0))
			{
				empty2 = "NULL";
				empty3 = "NULL";
			}
			empty = "UPDATE tblEmployeeAttendance SET  Shop_ID = " + Conversions.ToString(objModel.Shop.ShopID) + ",  Employee_ID = " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + ",  Attendance_Date = '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "',  ";
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "Both", TextCompare: true) == 0) ? (empty + " Time_IN = " + empty2 + ",   Time_OUT = " + empty3 + ",  ") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "In", TextCompare: true) == 0) ? (empty + " Time_IN = " + empty2 + ",  ") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "Out", TextCompare: true) != 0) ? (empty + " Time_IN = " + empty2 + ",   Time_OUT = " + empty3 + ",  ") : (empty + "  Time_OUT = " + empty3 + ",  "))));
			empty = empty + " Status = '" + objModel.Status + "',   comments = N'" + objModel.Comments.Trim().Replace("'", "''") + "'   WHERE Employee_Attendance_ID = " + Conversions.ToString(objModel.ID) + " and Shop_ID = " + Conversions.ToString(objModel.Shop.ShopID);
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objModel.ActivityLog.SQLType = "UPDATE";
			objModel.ActivityLog.TableName = "tblEmployeeAttendance";
			objModel.ActivityLog.SQL = empty;
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			objModel.ActivityLog.FormAction = "Update";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.ID);
			objModel.ActivityLog.RefType = "Employee Attendence ID";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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

	public bool Deleted(EmployeeAttendence objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM [tblEmployeeAttendance]  WHERE Employee_Attendance_ID = " + Conversions.ToString(objModel.ID) + " and Shop_ID = " + Conversions.ToString(objModel.Shop.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objModel.ActivityLog.SQLType = "DELETE";
			objModel.ActivityLog.TableName = "tblEmployeeAttendance";
			objModel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			objModel.ActivityLog.FormAction = "Delete";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.ID);
			objModel.ActivityLog.RefType = "Employee Attendence ID";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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
			string text = " SELECT     tblEmployeeAttendance.Employee_Attendance_ID, tblEmployeeAttendance.Shop_ID, tblEmployeeAttendance.Employee_ID, tblDefShops.shop_name [Shop],  tblDefShopEmployees.field_name [Employee], tblEmployeeAttendance.Attendance_Date [Date], tblEmployeeAttendance.Time_IN [Time In], tblEmployeeAttendance.Time_OUT [Time Out],  tblEmployeeAttendance.Status, tblEmployeeAttendance.Comments  FROM         tblEmployeeAttendance INNER JOIN tblDefShopEmployees ON tblEmployeeAttendance.Shop_ID = tblDefShopEmployees.shop_id AND   tblEmployeeAttendance.Employee_ID = tblDefShopEmployees.shop_employee_id INNER JOIN  tblDefShops ON tblEmployeeAttendance.Shop_ID = tblDefShops.shop_id ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0)
			{
				text = text + " Where tblEmployeeAttendance.Shop_ID = " + strCondition;
			}
			text += " order by tblEmployeeAttendance.Attendance_Date desc , tblDefShopEmployees.field_name asc ";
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

	/// <summary>
	///  ' 31-Aug-2012       farooq ul hassan          CR # 3778 
	///  </summary>
	/// <param name="ShopID"></param>
	/// <param name="EmployeeCode"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public string ValidateEmployee(string ShopID, string EmployeeCode)
	{
		string result = default(string);
		try
		{
			string selectCommandText = "SELECT  shop_employee_id    FROM         tblDefShopEmployees  WHERE Shop_id = " + ShopID + " AND Field_Code = '" + EmployeeCode + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable.Rows[0][0].ToString();
				return result;
			}
			result = "";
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

	public bool AutomaticAttendance(EmployeeAttendence objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			empty2 = ((!objModel.TimeIn.HasValue) ? "NULL" : ("'" + objModel.TimeIn.Value.ToString("hh:mm tt") + "'"));
			empty3 = ((!objModel.TimeOut.HasValue) ? "NULL" : ("'" + objModel.TimeOut.Value.ToString("hh:mm tt") + "'"));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Leave", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Status, "Absent", TextCompare: true) == 0))
			{
				empty2 = "NULL";
				empty3 = "NULL";
			}
			empty = " if  exists ( select * from tblEmployeeAttendance where shop_ID = " + Conversions.ToString(objModel.Shop.ShopID) + " and Employee_ID = " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + " and Attendance_Date = '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "' )  Begin  UPDATE tblEmployeeAttendance SET  Shop_ID = " + Conversions.ToString(objModel.Shop.ShopID) + ",  Employee_ID = " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + ",  Attendance_Date = '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "',  ";
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "Both", TextCompare: true) == 0) ? (empty + " Time_IN = " + empty2 + ",   Time_OUT = " + empty3 + ",  ") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "In", TextCompare: true) == 0) ? (empty + " Time_IN = " + empty2 + ",  ") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objModel.Type, "Out", TextCompare: true) != 0) ? (empty + " Time_IN = " + empty2 + ",   Time_OUT = " + empty3 + ",  ") : (empty + "  Time_OUT = " + empty3 + ",  "))));
			empty = empty + " Status = '" + objModel.Status + "',   comments = N'" + objModel.Comments.Trim().Replace("'", "''") + "'   WHERE  Shop_ID = " + Conversions.ToString(objModel.Shop.ShopID) + " and Employee_ID = " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + " And  Attendance_Date = '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "' ";
			empty += " END  else  Begin ";
			objModel.ID = new DALReports().GetMaxID("tblEmployeeAttendance", "employee_attendance_id", objModel.Shop.ShopID, sqlTransaction);
			empty = empty + " INSERT INTO [tblEmployeeAttendance] ( employee_attendance_id, [Shop_ID], [Employee_ID], [Attendance_Date], [Time_IN], [Time_OUT], [Status], [Comments])  VALUES (" + Conversions.ToString(objModel.ID) + " ,  " + Conversions.ToString(objModel.Shop.ShopID) + ", " + Conversions.ToString(objModel.Employee.ShopEmployeeID) + ", '" + objModel.AttendenceDate.ToString("yyyy-MM-dd") + "', " + empty2 + ", " + empty3 + " , '" + objModel.Status + "',N'" + objModel.Comments.Trim().Replace("'", "''") + "') ";
			empty += " END ";
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objModel.ActivityLog.SQLType = "InsOrUpd";
			objModel.ActivityLog.TableName = "tblEmployeeAttendance";
			objModel.ActivityLog.SQL = empty;
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			objModel.ActivityLog.FormAction = "Save";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.ID);
			objModel.ActivityLog.RefType = "Employee Attendence ID";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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
