using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class LanguageTranslaterDAL
{
	[DebuggerNonUserCode]
	public LanguageTranslaterDAL()
	{
	}

	public bool Update(List<LanguageTranslater> objRights)
	{
		try
		{
			if (objRights == null)
			{
				return false;
			}
			if (objRights.Count == 0)
			{
				return false;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				foreach (LanguageTranslater objRight in objRights)
				{
					string text = "update tbllanguagebasedControls Set Engl_US = N'" + objRight.Engl_US.ToString().Replace("'", "''") + "', Urdu_PK = N'" + objRight.Urdu_PK.ToString().Replace("'", "''") + "',  Arabic_UAE = N'" + objRight.Arabic_UAE.ToString().Replace("'", "''") + "', Swedish = N'" + objRight.Swedish.ToString().Replace("'", "''") + "', Other = N'" + objRight.Other.ToString().Replace("'", "''") + "' Where ID = " + Conversions.ToString(objRight.ControlID);
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
					objRights[0].ActivityLog.SQL = text;
					objRights[0].ActivityLog.TableName = "tbllanguagebasedControls";
					objRights[0].ActivityLog.SQLType = "UPDATE";
					UtilityDAL.BuildSQLLog(objRights[0].ActivityLog, sqlTransaction);
				}
				objRights[0].ActivityLog.FormAction = "Update";
				UtilityDAL.BuildActivityLog(objRights[0].ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	public DataTable GetAll(string ObjectType, string Category)
	{
		try
		{
			string text = "SELECT     tblLanguageBasedControls.ID, tblSecurityForm.Form_Name_New as FormID,  tblSecurityForm.form_label AS [Form Caption], tblLanguageBasedControls.ControlType AS [Control Type],  tblLanguageBasedControls.ControlName AS [Control Name], tblLanguageBasedControls.Engl_US, tblLanguageBasedControls.Urdu_PK, tblLanguageBasedControls.Arabic_UAE   FROM tblLanguageBasedControls Left Outer Join tblSecurityForm ON tblLanguageBasedControls.FormID = tblSecurityForm.form_id  Where tblLanguageBasedControls.FormID <> '" + ObjectType + "'";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Category, "", TextCompare: true) != 0)
			{
				text = text + " And tblSecurityForm.Form_Category in (" + Category + ")";
			}
			text += " ORDER BY tblSecurityForm.form_label,tblLanguageBasedControls.ControlType";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GroupRights");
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

	public DataTable GetAllMenuCategories()
	{
		try
		{
			string selectCommandText = "SELECT DISTINCT FORM_CATEGORY,  SortOrder      FROM   tblSecurityForm WHERE     FORM_CATEGORY <> 'NULL'   AND IsInUse = 1  ORDER BY SortOrder";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("MenuCategories");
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
