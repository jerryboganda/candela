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
public class CityDAL
{
	[DebuggerNonUserCode]
	public CityDAL()
	{
	}

	public bool IsValidateForSave(City objCity)
	{
		try
		{
			string commandText = "SELECT      field_name, field_code FROM         tblDefCities  WHERE field_name = N'" + objCity.CityName.Replace("'", "''") + "' AND city_id <> '" + Conversions.ToString(objCity.CityID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_name, field_code FROM         tblDefCities  WHERE field_code = N'" + objCity.CityCode.Replace("'", "''") + "'  AND city_id <> '" + Conversions.ToString(objCity.CityID) + "'";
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
	/// <param name="objCity"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(City objCity)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefCityAreas  WHERE city_id = '" + Conversions.ToString(objCity.CityID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefCityAreas)");
				}
			}
			commandText = "SELECT     *   FROM         tblDefShops  WHERE city_id = '" + Conversions.ToString(objCity.CityID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefShops)");
				}
			}
			commandText = "SELECT     *   FROM         tblMemberInfo  WHERE city_id = '" + Conversions.ToString(objCity.CityID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode + " (tblMemberInfo)");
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

	public bool Add(City objCity)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCities ( field_name, field_code, city_preference, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES ( N'" + objCity.CityName.Trim().Replace("'", "''"), "', N'"), objCity.CityCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCity.CityPerference)), "', '"), Conversions.ToString(objCity.SortOrder)), "', N'"), objCity.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCity.IsReadOnly, "ReadOnly", "")), "', "), objCity.EnteredBy), ", GetDate()) "), " Select Ident_Current('TblDefCities')"));
			objCity.CityID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCities ( city_id, field_name, field_code, city_preference, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objCity.CityID), ", N'"), objCity.CityName.Trim().Replace("'", "''")), "', N'"), objCity.CityCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCity.CityPerference)), "', '"), Conversions.ToString(objCity.SortOrder)), "', N'"), objCity.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCity.IsReadOnly, "ReadOnly", "")), "', "), objCity.EnteredBy), ", GetDate()) "));
			objCity.ActivityLog.SQLType = "INSERT";
			objCity.ActivityLog.TableName = "TblDefCities";
			objCity.ActivityLog.SQL = commandText;
			objCity.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCity.ActivityLog, sqlTransaction);
			objCity.ActivityLog.FormAction = "Save";
			objCity.ActivityLog.LogRef = Conversions.ToString(objCity.CityID);
			objCity.ActivityLog.RefType = "City ID";
			UtilityDAL.BuildActivityLog(objCity.ActivityLog, sqlTransaction);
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
	/// <param name="objCity"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(City objCity)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefCities SET  field_name = N'" + objCity.CityName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCity.CityCode.Trim().Replace("'", "''")), "', "), " city_preference = '"), Conversions.ToString(objCity.CityPerference)), "',  "), " sort_order = '"), Conversions.ToString(objCity.SortOrder)), "',  "), " comments = N'"), objCity.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objCity.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objCity.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE City_id = "), objCity.CityID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCity.ActivityLog.SQLType = "UPDATE";
			objCity.ActivityLog.TableName = "TblDefCities";
			objCity.ActivityLog.SQL = text;
			objCity.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCity.ActivityLog, sqlTransaction);
			objCity.ActivityLog.FormAction = "Update";
			objCity.ActivityLog.LogRef = Conversions.ToString(objCity.CityID);
			objCity.ActivityLog.RefType = "City ID";
			UtilityDAL.BuildActivityLog(objCity.ActivityLog, sqlTransaction);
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

	public bool Deleted(City objCity)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefCities  WHERE City_id = " + Conversions.ToString(objCity.CityID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCity.ActivityLog.SQLType = "DELETE";
			objCity.ActivityLog.TableName = "TblDefCities";
			objCity.ActivityLog.SQL = text;
			objCity.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCity.ActivityLog, sqlTransaction);
			objCity.ActivityLog.FormAction = "Delete";
			objCity.ActivityLog.LogRef = Conversions.ToString(objCity.CityID);
			objCity.ActivityLog.RefType = "City ID";
			UtilityDAL.BuildActivityLog(objCity.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     city_id [City ID], field_name [City Name], field_code [City Code], city_preference [City Preference], sort_order [Sort Order], comments [Comments], readonly [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefCities  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefCities.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefCities.editedby  ORDER BY sort_order, Field_name ";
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
