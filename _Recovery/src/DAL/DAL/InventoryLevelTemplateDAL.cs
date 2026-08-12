using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class InventoryLevelTemplateDAL
{
	[DebuggerNonUserCode]
	public InventoryLevelTemplateDAL()
	{
	}

	public bool IsValidateForSave(List<InventoryLevelTemplate> objLists)
	{
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForDelete(List<InventoryLevelTemplate> objLists)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(List<InventoryLevelTemplate> objLists)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (InventoryLevelTemplate objList in objLists)
			{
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

	public bool Update(List<InventoryLevelTemplate> objLists, string Template_Name)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (objLists.Count > 0)
			{
				string text = "Delete from tblDefProdInvTemplateDetails where template_name='" + Template_Name + "'";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			}
			int num = 0;
			foreach (InventoryLevelTemplate objList in objLists)
			{
				num = checked(num + 1);
				string text = "insert into tblDefProdInvTemplateDetails (template_name, shop_id, min_level, opt_level, max_level,reorder_level)  values(N'" + objList.TemplateName + "'," + Conversions.ToString(objList.ShopID) + "," + objList.Min + " ," + Conversions.ToString(objList.Opt) + "," + objList.Max + "," + Conversions.ToString(objList.Reorder) + ")";
				string commandText2 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objList.ActivityLog.SQLType = "Save";
				objList.ActivityLog.TableName = "tblDefProdInvTemplateDetails";
				objList.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objList.ActivityLog, sqlTransaction);
				if (num == objLists.Count)
				{
					objList.ActivityLog.FormAction = "Save";
					objList.ActivityLog.RefType = "Template Name";
					objList.ActivityLog.LogRef = objList.TemplateName;
					UtilityDAL.BuildActivityLog(objList.ActivityLog, sqlTransaction);
				}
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

	public bool Deleted(InventoryLevelTemplate objmodel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblDefProdInvTemplateDetails where template_name='" + objmodel.TemplateName + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objmodel.ActivityLog.SQLType = "DELETE";
			objmodel.ActivityLog.TableName = "tblDefProdInvTemplateDetails";
			objmodel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objmodel.ActivityLog, sqlTransaction);
			objmodel.ActivityLog.FormAction = "Delete";
			objmodel.ActivityLog.RefType = "Template Name";
			objmodel.ActivityLog.LogRef = objmodel.TemplateName;
			UtilityDAL.BuildActivityLog(objmodel.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT  distinct [template_name] [Template Name] FROM [tblDefProdInvTemplateDetails] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetInventoryLevelTemplateList.ToString());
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

	public DataTable GetShops(SecurityUser objUserInfo, string TemplateName)
	{
		try
		{
			string selectCommandText = "SELECT tblDefShops.shop_id, '['+tblDefShops.shop_code +']   '+ tblDefShops.shop_name as shop_name, isnull(tblDefProdInvTemplateDetails.min_level,0) as min, isnull(tblDefProdInvTemplateDetails.opt_level,0) as opt, isnull(tblDefProdInvTemplateDetails.max_level,0) max,   tblDefProdInvTemplateDetails.template_name,isnull(tblDefProdInvTemplateDetails.reorder_level,0) Reorder  FROM (SELECT tblDefProdInvTemplateDetails.shop_id, tblDefProdInvTemplateDetails.template_name, tblDefProdInvTemplateDetails.min_level,  tblDefProdInvTemplateDetails.opt_level , tblDefProdInvTemplateDetails.max_level ,tblDefProdInvTemplateDetails.reorder_level FROM tblDefProdInvTemplateDetails WHERE (tblDefProdInvTemplateDetails.template_name = '" + TemplateName + "')) tblDefProdInvTemplateDetails RIGHT OUTER JOIN tblDefShops ON tblDefProdInvTemplateDetails.shop_id = tblDefShops.shop_id  where tbldefshops.closing_date is null ORDER BY tblDefShops.sort_order ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Shops");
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
