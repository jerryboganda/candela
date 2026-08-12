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
public class AreaDAL
{
	[DebuggerNonUserCode]
	public AreaDAL()
	{
	}

	public bool IsValidateForSave(Area objArea)
	{
		try
		{
			string commandText = "SELECT     city_area_id, city_id, field_name, field_code, sort_order,  comments, readonly FROM         tblDefCityAreas  WHERE field_name = N'" + objArea.AreaName.Replace("'", "''") + "' AND city_id = " + Conversions.ToString(objArea.CityID) + " AND city_area_id <> '" + Conversions.ToString(objArea.CityAreaID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     city_area_id, city_id, field_name, field_code, sort_order,  comments, readonly FROM         tblDefCityAreas  WHERE field_code = N'" + objArea.AreaCode.Replace("'", "''") + "' AND city_id = " + Conversions.ToString(objArea.CityID) + " AND city_area_id <> '" + Conversions.ToString(objArea.CityAreaID) + "'";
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
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Area objArea)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblMemberInfo  WHERE city_area_id = '" + Conversions.ToString(objArea.CityAreaID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblMemberInfo)");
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

	public bool Add(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCityAreas ( city_id, field_name, field_code, sort_order, comments, readonly,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objArea.CityID), ", N'"), objArea.AreaName.Trim().Replace("'", "''")), "', N'"), objArea.AreaCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objArea.SortOrder)), "', N'"), objArea.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objArea.IsReadOnly, "ReadOnly", "")), "', "), objArea.EnteredBy), ", GetDate()) "), " Select Ident_Current('TblDefCityAreas')"));
			objArea.CityAreaID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCityAreas (City_Area_ID,city_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objArea.CityAreaID), ", "), Conversions.ToString(objArea.CityID)), ", N'"), objArea.AreaName.Trim().Replace("'", "''")), "', N'"), objArea.AreaCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objArea.SortOrder)), "', N'"), objArea.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objArea.IsReadOnly, "ReadOnly", "")), "', "), objArea.EnteredBy), ", GetDate()) "));
			objArea.ActivityLog.SQLType = "INSERT";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = commandText;
			objArea.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Save";
			objArea.ActivityLog.LogRef = Conversions.ToString(objArea.CityAreaID);
			objArea.ActivityLog.RefType = "Area ID";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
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
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefCityAreas SET  city_id = " + Conversions.ToString(objArea.CityID), ", "), " field_name = N'"), objArea.AreaName.Trim().Replace("'", "''")), "', "), " field_code = N'"), objArea.AreaCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objArea.SortOrder)), "',  "), " comments = N'"), objArea.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objArea.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objArea.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE City_Area_id = "), objArea.CityAreaID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objArea.ActivityLog.SQLType = "UPDATE";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = text;
			objArea.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Update";
			objArea.ActivityLog.LogRef = Conversions.ToString(objArea.CityAreaID);
			objArea.ActivityLog.RefType = "Area ID";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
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

	public bool Deleted(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefCityAreas  WHERE City_Area_id = " + Conversions.ToString(objArea.CityAreaID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objArea.ActivityLog.SQLType = "DELETE";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = text;
			objArea.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Delete";
			objArea.ActivityLog.LogRef = Conversions.ToString(objArea.CityAreaID);
			objArea.ActivityLog.RefType = "Area ID";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     city_area_id AS [Area ID], city_id AS [City ID], field_name AS [Area Name], field_code AS [Area Code], sort_order AS [Sort Order],  comments AS Comments, readonly AS [Read Only],   EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefCityAreas   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefCityAreas.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefCityAreas.editedby  ORDER BY [Area Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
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
