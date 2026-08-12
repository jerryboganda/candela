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
public class ShopEmployeeDAL
{
	[DebuggerNonUserCode]
	public ShopEmployeeDAL()
	{
	}

	public bool IsValidateForSave(ShopEmployee objShopEmployee)
	{
		try
		{
			string commandText = "SELECT      field_code FROM         tblDefShopEmployees  WHERE (field_Code = N'" + objShopEmployee.EmployeeCode + "' AND shop_id = '" + Conversions.ToString(objShopEmployee.Shop.ShopID) + "' ) AND Shop_Employee_id <> '" + Conversions.ToString(objShopEmployee.ShopEmployeeID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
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

	public DataTable RegistrationNoExist(int salepersonid, int shopid)
	{
		DataTable dataTable = new DataTable();
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string selectCommandText = "SELECT registrationnumber FROM tblDefShopEmployees WHERE shop_id = '" + Conversions.ToString(shopid) + "' AND Shop_Employee_id = '" + Conversions.ToString(salepersonid) + "'";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
			sqlDataAdapter?.Dispose();
		}
	}

	public bool IsValidateForDelete(ShopEmployee objShopEmployee)
	{
		try
		{
			string commandText = "SELECT employee_id   From tblSales  WHERE employee_id = '" + Conversions.ToString(objShopEmployee.ShopEmployeeID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSales)");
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

	public bool Add(ShopEmployee objShopEmployee)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert into tblDefShopEmployees(employee_type_id, field_name, field_Code , salary, Phone, Email, RegistrationNumber, start_date, end_date,IsSalesperson ,readonly, shop_id, EnteredBy, EnteredDate,SPCommission)  VALUES ( '" + Conversions.ToString(objShopEmployee.EmployeeType.EmployeeTypeID), "', N'"), objShopEmployee.EmployeeName.Trim()), "', N'"), objShopEmployee.EmployeeCode.Trim()), "', '"), Conversions.ToString(objShopEmployee.EmployeeSalary)), "' , '"), objShopEmployee.EmployeePhone), "','"), objShopEmployee.EmployeeEmail), "','"), objShopEmployee.EmployeeRegistrationNumber), "',"), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeStartDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeStartDate, "yyyy-MM-dd") + "'")), ", "), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeEndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeEndDate, "yyyy-MM-dd") + "'")), ","), Interaction.IIf(objShopEmployee.IsSalesPerson, 1, 0)), ", "), objShopEmployee.AttachedUser), ", "), objShopEmployee.Shop.ShopID), ", "), objShopEmployee.EnteredBy), ", GetDate(),"), objShopEmployee.SPCommission), ") "), " Select Ident_Current('tblDefShopEmployees')"));
			objShopEmployee.ShopEmployeeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert into tblDefShopEmployees(shop_employee_id,employee_type_id, field_name, field_Code , salary, Phone, Email, RegistrationNumber, start_date, end_date,IsSalesperson ,readonly, shop_id, EnteredBy, EnteredDate,SPCommission)  VALUES ( " + Conversions.ToString(objShopEmployee.ShopEmployeeID), ",'"), Conversions.ToString(objShopEmployee.EmployeeType.EmployeeTypeID)), "', N'"), objShopEmployee.EmployeeName.Trim()), "', N'"), objShopEmployee.EmployeeCode.Trim()), "', '"), Conversions.ToString(objShopEmployee.EmployeeSalary)), "', '"), objShopEmployee.EmployeePhone), "','"), objShopEmployee.EmployeeEmail), "','"), objShopEmployee.EmployeeRegistrationNumber), "', "), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeStartDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeStartDate, "yyyy-MM-dd") + "'")), ", "), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeEndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeEndDate, "yyyy-MM-dd") + "'")), ","), Interaction.IIf(objShopEmployee.IsSalesPerson, 1, 0)), ", "), objShopEmployee.AttachedUser), ", "), objShopEmployee.Shop.ShopID), ", "), objShopEmployee.EnteredBy), ", GetDate(),"), objShopEmployee.SPCommission), ") "));
			objShopEmployee.ActivityLog.SQLType = "INSERT";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = commandText;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopEmployee.ActivityLog, sqlTransaction);
			objShopEmployee.ActivityLog.SQLType = "INSERT";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = commandText;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			objShopEmployee.ActivityLog.FormAction = "Save";
			objShopEmployee.ActivityLog.LogRef = Conversions.ToString(objShopEmployee.ShopEmployeeID);
			objShopEmployee.ActivityLog.RefType = "Shop Employee ID";
			UtilityDAL.BuildActivityLog(objShopEmployee.ActivityLog, sqlTransaction);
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

	public bool Update(ShopEmployee objShopEmployee)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefShopEmployees SET  field_name = N'" + objShopEmployee.EmployeeName.Trim(), "', "), " field_code = N'"), objShopEmployee.EmployeeCode.Trim()), "', "), " salary = '"), Conversions.ToString(objShopEmployee.EmployeeSalary)), "',  "), " Phone= '"), objShopEmployee.EmployeePhone), "' ,"), " Email= '"), objShopEmployee.EmployeeEmail), "' ,"), " RegistrationNumber= '"), objShopEmployee.EmployeeRegistrationNumber), "' ,"), " Employee_Type_id = '"), Conversions.ToString(objShopEmployee.EmployeeType.EmployeeTypeID)), "',  "), " Start_Date = "), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeStartDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeStartDate, "yyyy-MM-dd") + "'")), ",  "), " End_Date = "), Interaction.IIf(DateTime.Compare(objShopEmployee.EmployeeEndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objShopEmployee.EmployeeEndDate, "yyyy-MM-dd") + "'")), ",  "), " IsSalesperson = '"), Interaction.IIf(objShopEmployee.IsSalesPerson, 1, 0)), "', "), "readonly = '"), objShopEmployee.AttachedUser), "' ,"), " EditedBy= "), objShopEmployee.EditedBy), ", "), " SPCommission= "), objShopEmployee.SPCommission), ", "), " EditedDate= GetDate() "), " WHERE shop_employee_id = "), objShopEmployee.ShopEmployeeID), "and shop_id ="), objShopEmployee.Shop.ShopID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopEmployee.ActivityLog.SQLType = "UPDATE";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = text;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopEmployee.ActivityLog, sqlTransaction);
			objShopEmployee.ActivityLog.SQLType = "UPDATE";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = text;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			objShopEmployee.ActivityLog.FormAction = "Update";
			objShopEmployee.ActivityLog.LogRef = Conversions.ToString(objShopEmployee.ShopEmployeeID);
			objShopEmployee.ActivityLog.RefType = "Shop Employee ID";
			UtilityDAL.BuildActivityLog(objShopEmployee.ActivityLog, sqlTransaction);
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

	public bool Deleted(ShopEmployee objShopEmployee)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefShopEmployees  WHERE shop_employee_id = " + Conversions.ToString(objShopEmployee.ShopEmployeeID) + " and shop_id =" + Conversions.ToString(objShopEmployee.Shop.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopEmployee.ActivityLog.SQLType = "DELETE";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = text;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopEmployee.ActivityLog, sqlTransaction);
			objShopEmployee.ActivityLog.SQLType = "DELETE";
			objShopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
			objShopEmployee.ActivityLog.SQL = text;
			objShopEmployee.ActivityLog.ShopID = objShopEmployee.Shop.ShopID;
			objShopEmployee.ActivityLog.FormAction = "Delete";
			objShopEmployee.ActivityLog.LogRef = Conversions.ToString(objShopEmployee.ShopEmployeeID);
			objShopEmployee.ActivityLog.RefType = "Shop Employee ID";
			UtilityDAL.BuildActivityLog(objShopEmployee.ActivityLog, sqlTransaction);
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
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblDefShopEmployees.shop_employee_id AS [Shop Employee ID], tblDefShopEmployees.shop_id AS [Shop ID],  tblDefShopEmployees.field_name AS [Shop Employee Name], tblDefShopEmployees.field_Code AS [Shop Employee Code],  tblDefEmployeeType.field_name AS Type, tblDefShopEmployees.salary AS Salary, tblDefShopEmployees.Phone As Phone,tblDefShopEmployees.Email As Email,tblDefShopEmployees.RegistrationNumber As RegistrationNumber, tblDefShopEmployees.start_date AS [Start Date],  tblDefShopEmployees.end_date AS [End Date], tblDefShopEmployees.IsSalesperson AS [Is Sales Person], tblDefShopEmployees.sort_order AS [Sort Order], tblDefShopEmployees.readonly AS [Read Only],  EnteredUser.user_name AS [Entered By],tblDefShopEmployees.EnteredDate,EditedUser.user_name AS [Edited By],tblDefShopEmployees.EditedDate,SPCommission  FROM         tblDefShopEmployees INNER JOIN   tblDefEmployeeType ON tblDefShopEmployees.employee_type_id = tblDefEmployeeType.employee_type_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefShopEmployees.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefShopEmployees.editedby ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition.Trim(), "Active Employee Only", TextCompare: true) == 0, " where isnull(tblDefShopEmployees.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate())) ", "")), " ORDER BY [Shop Employee Name] "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString());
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

	public bool AddLicenseInfo(LicenseInfo objLicense)
	{
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			string commandText = "insert into tblEmployeeLicenseInfo( ShopID, EmployeeID, StartDate,EndDate,LicenseNo) values (" + Conversions.ToString(objLicense.ShopID) + "," + Conversions.ToString(objLicense.EmployeeID) + ",'" + objLicense.StartDate.ToString("yyyy-MM-dd") + "','" + objLicense.EndDate.ToString("yyyy-MM-dd") + "','" + objLicense.LicenseNo + "') Select Ident_Current('tblEmployeeLicenseInfo')";
			objLicense.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "insert into tblEmployeeLicenseInfo(ID, ShopID, EmployeeID, StartDate,EndDate,LicenseNo) values (" + Conversions.ToString(objLicense.ID) + "," + Conversions.ToString(objLicense.ShopID) + "," + Conversions.ToString(objLicense.EmployeeID) + ",'" + objLicense.StartDate.ToString("yyyy-MM-dd") + "','" + objLicense.EndDate.ToString("yyyy-MM-dd") + "','" + objLicense.LicenseNo + "') ";
			objLicense.ActivityLog.SQLType = "INSERT";
			objLicense.ActivityLog.TableName = "tblEmployeeLicenseInfo";
			objLicense.ActivityLog.SQL = commandText;
			objLicense.ActivityLog.ShopID = objLicense.ShopID;
			UtilityDAL.BuildSQLLog(objLicense.ActivityLog, sqlTransaction);
			objLicense.ActivityLog.FormAction = "Save";
			objLicense.ActivityLog.LogRef = Conversions.ToString(objLicense.ID);
			objLicense.ActivityLog.RefType = "City ID";
			UtilityDAL.BuildActivityLog(objLicense.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	public DataTable GetAllLicenseInfo(int EmployeeID, int ShopID)
	{
		try
		{
			string selectCommandText = " select tblEmployeeLicenseinfo.ID,tblDefShopEmployees.shop_id,tblDefShopEmployees.shop_employee_id,tblEmployeeLicenseinfo.startdate as [Start Date],tblEmployeeLicenseinfo.endDate as [End Date],tblEmployeeLicenseinfo.LicenseNo as [License No.] from tblEmployeeLicenseinfo inner join tblDefShopEmployees  on tblDefShopEmployees.shop_employee_id=tblEmployeeLicenseinfo.employeeID and tblDefShopEmployees.shop_id=tblEmployeeLicenseinfo.shopid where tblDefShopEmployees.shop_employee_id=" + Conversions.ToString(EmployeeID) + " and tblDefShopEmployees.shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString());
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

	public bool UpdateEmployeeLicenseInfo(LicenseInfo objLicenseInfo)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "UPDATE tblEmployeeLicenseinfo SET  startDate = N'" + Strings.Format(objLicenseInfo.StartDate, "yyyy-MM-dd") + "',  EndDate = N'" + Strings.Format(objLicenseInfo.EndDate, "yyyy-MM-dd") + "',  LicenseNo = '" + objLicenseInfo.LicenseNo + "'   WHERE ShopID = " + Conversions.ToString(objLicenseInfo.ShopID) + "and EmployeeID =" + Conversions.ToString(objLicenseInfo.EmployeeID) + " and ID=" + Conversions.ToString(objLicenseInfo.ID) + "";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objLicenseInfo.ActivityLog.SQLType = "UPDATE";
			objLicenseInfo.ActivityLog.TableName = "tblEmployeeLicenseinfo";
			objLicenseInfo.ActivityLog.SQL = empty;
			objLicenseInfo.ActivityLog.ShopID = objLicenseInfo.ShopID;
			UtilityDAL.BuildSQLLog(objLicenseInfo.ActivityLog, sqlTransaction);
			objLicenseInfo.ActivityLog.FormAction = "Update";
			objLicenseInfo.ActivityLog.LogRef = Conversions.ToString(objLicenseInfo.ID);
			objLicenseInfo.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objLicenseInfo.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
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
			sqlConnection.Close();
		}
	}

	public bool SwitchSalesperson(int SourceShopId, int DestinationShopId, string SalespersonIds, int UserID)
	{
		if ((SourceShopId == 0) | (DestinationShopId == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SalespersonIds, string.Empty, TextCompare: true) == 0))
		{
			return false;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string[] array = SalespersonIds.Split(',');
			string[] array2 = array;
			foreach (string text in array2)
			{
				string sQL = "update tbldefshopemployees set IsSalesperson = 0 ,shop_id = " + Conversions.ToString(DestinationShopId) + " , readonly = 0 where shop_employee_id = " + text + " and shop_id = " + Conversions.ToString(SourceShopId) + " ";
				ShopEmployee shopEmployee = new ShopEmployee();
				shopEmployee.ActivityLog.SQLType = "UPDATE";
				shopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
				shopEmployee.ActivityLog.SQL = sQL;
				shopEmployee.ActivityLog.ShopID = SourceShopId;
				UtilityDAL.BuildSQLLog(shopEmployee.ActivityLog, sqlTransaction);
				shopEmployee.ActivityLog.SQLType = "UPDATE";
				shopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
				shopEmployee.ActivityLog.SQL = sQL;
				shopEmployee.ActivityLog.ShopID = SourceShopId;
				shopEmployee.ActivityLog.FormAction = "Save";
				shopEmployee.ActivityLog.LogRef = text;
				shopEmployee.ActivityLog.RefType = "Shop Employee ID";
				UtilityDAL.BuildActivityLog(shopEmployee.ActivityLog, sqlTransaction);
				sQL = " select shop_employee_id,shop_id,field_name,field_Code,employee_type_id,isnull(salary,0) salary, isnull(start_date,0) start_date,IsSalesperson,isnull(phone,'') phone,isnull(Email,'') Email,isnull(RegistrationNumber,'') RegistrationNumber,";
				sQL = sQL + " isnull(SPCommission,0) SPCommission from tbldefshopemployees where shop_employee_id = " + text + " and shop_id = " + Conversions.ToString(SourceShopId) + " ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sQL, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					string text2 = "";
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert into tblDefShopEmployees(shop_employee_id,employee_type_id, field_name, field_Code , salary, Phone, Email, RegistrationNumber, start_date, IsSalesperson , shop_id, EnteredBy, EnteredDate,SPCommission)  VALUES ( ", dataTable.Rows[0].ItemArray[0]), ", '"), dataTable.Rows[0].ItemArray[4]), "', N'"), dataTable.Rows[0].ItemArray[2]), "', N'"), dataTable.Rows[0].ItemArray[3]), "', '"), dataTable.Rows[0].ItemArray[5]), "', '"), dataTable.Rows[0].ItemArray[8]), "','"), dataTable.Rows[0].ItemArray[9]), "','"), dataTable.Rows[0].ItemArray[10]), "', '"), dataTable.Rows[0].ItemArray[6]), "',"), dataTable.Rows[0].ItemArray[7]), ", "), DestinationShopId), ", "), UserID), ", GetDate(),"), dataTable.Rows[0].ItemArray[11]), ")   "));
					sQL = "if exists(select * from tbldefshopemployees where shop_employee_id = " + text + " and shop_id = " + Conversions.ToString(DestinationShopId) + ") Begin ";
					sQL = sQL + " update tbldefshopemployees set shop_id = " + Conversions.ToString(DestinationShopId) + " , readonly = 0 where shop_employee_id = " + text + " and shop_id = " + Conversions.ToString(SourceShopId) + " End ";
					sQL = sQL + " else Begin " + text2 + " End";
					shopEmployee = new ShopEmployee();
					shopEmployee.ActivityLog.SQLType = "Insert";
					shopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
					shopEmployee.ActivityLog.SQL = sQL;
					shopEmployee.ActivityLog.ShopID = DestinationShopId;
					UtilityDAL.BuildSQLLog(shopEmployee.ActivityLog, sqlTransaction);
					shopEmployee.ActivityLog.SQLType = "Insert";
					shopEmployee.ActivityLog.TableName = "tblDefShopEmployees";
					shopEmployee.ActivityLog.SQL = sQL;
					shopEmployee.ActivityLog.ShopID = DestinationShopId;
					shopEmployee.ActivityLog.FormAction = "Save";
					shopEmployee.ActivityLog.LogRef = text;
					shopEmployee.ActivityLog.RefType = "Shop Employee ID";
					UtilityDAL.BuildActivityLog(shopEmployee.ActivityLog, sqlTransaction);
				}
				sQL = "update tbldefshopemployees set shop_id = " + Conversions.ToString(DestinationShopId) + " , readonly = 0 where shop_employee_id = " + text + " and shop_id = " + Conversions.ToString(SourceShopId) + " ";
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, sQL, null)));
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
