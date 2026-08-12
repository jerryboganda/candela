using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopPriorityTemplateDAL
{
	[DebuggerNonUserCode]
	public ShopPriorityTemplateDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(Area objArea)
	{
		try
		{
			string commandText = default(string);
			using (SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForDelete(Area objArea)
	{
		try
		{
			string commandText = "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + "");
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

	public bool Add(List<ShopPriorityTemplate> lstPriority, string OldTemplateName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefShopPriorityTemplate  WHERE template_name = N'" + OldTemplateName + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			text = " select isnull(count(shop_priority_template_id), 0) from tblDefShopPriorityTemplate where template_name = '" + lstPriority[0].TemplateName + "'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			if (num > 0)
			{
				return false;
			}
			ShopPriorityTemplate current = default(ShopPriorityTemplate);
			foreach (ShopPriorityTemplate item in lstPriority)
			{
				current = item;
				text = "INSERT INTO tblDefShopPriorityTemplate (template_name, shop_id, shop_priority)  VALUES (N'" + current.TemplateName + "', " + Conversions.ToString(current.ShopID) + ", " + Conversions.ToString(current.ShopPriority) + ") SELECT Ident_Current('tblDefShopPriorityTemplate') ";
				current.ShopPriorityTemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				text = "INSERT INTO tblDefShopPriorityTemplate (shop_priority_template_id,template_name, shop_id, shop_priority)  VALUES (" + Conversions.ToString(current.ShopPriorityTemplateID) + ",N'" + current.TemplateName + "', " + Conversions.ToString(current.ShopID) + ", " + Conversions.ToString(current.ShopPriority) + ")";
				current.ActivityLog.SQLType = "INSERT";
				current.ActivityLog.TableName = "tblDefShopPriorityTemplate";
				current.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(current.ActivityLog, sqlTransaction);
			}
			current.ActivityLog.FormAction = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(OldTemplateName, string.Empty, TextCompare: true) == 0, "Save", "Update"));
			current.ActivityLog.LogRef = current.TemplateName;
			current.ActivityLog.RefType = "Template Name";
			UtilityDAL.BuildActivityLog(current.ActivityLog, sqlTransaction);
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

	public bool Update(List<ShopPriorityTemplate> lstPriority)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ShopPriorityTemplate item in lstPriority)
			{
				string text = "UPDATE tblDefShopPriorityTemplate SET  template_name = N'" + item.TemplateName + "',  shop_priority = " + Conversions.ToString(item.ShopPriority) + " WHERE template_name = N'" + item.TemplateOldName + "' and shop_id = " + Conversions.ToString(item.ShopID) + ", ";
				item.ShopPriorityTemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "tblDefShopPriorityTemplate";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "Update";
				item.ActivityLog.LogRef = item.TemplateName;
				item.ActivityLog.RefType = "Template Name";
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

	public bool Deleted(ShopPriorityTemplate objShopPriorityTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefShopPriorityTemplate  WHERE template_name = N'" + objShopPriorityTemplate.TemplateName + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopPriorityTemplate.ActivityLog.SQLType = "DELETE";
			objShopPriorityTemplate.ActivityLog.TableName = "tblDefShopPriorityTemplate";
			objShopPriorityTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopPriorityTemplate.ActivityLog, sqlTransaction);
			objShopPriorityTemplate.ActivityLog.FormAction = "Delete";
			objShopPriorityTemplate.ActivityLog.LogRef = objShopPriorityTemplate.TemplateName;
			objShopPriorityTemplate.ActivityLog.RefType = "Template Name";
			UtilityDAL.BuildActivityLog(objShopPriorityTemplate.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT DISTINCT template_name AS [Template Name]  FROM tblDefShopPriorityTemplate ORDER BY template_name";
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

	public DataTable GetExistingTemplates(int intGroupType, string strTemplateName, int intUserId, bool blnIsTemplateSelected)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = (blnIsTemplateSelected ? (intGroupType switch
			{
				1 => "SELECT  tblDefShopPriorityTemplate.shop_priority_template_id, tblDefShopPriorityTemplate.template_name AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], ISNULL(tblDefShopPriorityTemplate.shop_priority, 0) AS Priority, tblDefShops.sort_order , tblDefShops.shop_code FROM  tblDefShops LEFT OUTER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND (tblDefShopPriorityTemplate.template_name = '" + strTemplateName + "') Union All SELECT 0 AS shop_priority_template_id, '" + strTemplateName + "' AS template_name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name, 0 AS shop_priority, tblDefShops.sort_order, tblDefShops.shop_code FROM  tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShops.shop_id NOT IN (SELECT shop_id From tblDefShopPriorityTemplate WHERE (template_name = '" + strTemplateName + "'))) AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) ORDER BY tblDefShops.sort_order, tblDefShops.shop_code ", 
				2 => " If not exists(  SELECT     tblDefShopPriorityTemplate.shop_priority_template_id, tblDefShopPriorityTemplate.template_name AS Name, tblDefShops.shop_id,                      '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], ISNULL(tblDefShopPriorityTemplate.shop_priority, 0) AS Priority,                     tblDefShops.sort_order , tblDefShops.shop_code FROM         tblDefShops LEFT OUTER JOIN                     tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id WHERE     (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND (tblDefShopPriorityTemplate.template_name = '" + strTemplateName + "') AND                     (tblSecurityGroupShops.Group_Id =                        (SELECT     TblSecurityUser.group_id                          From TblSecurityUser                           WHERE      User_id = '" + Conversions.ToString(intUserId) + "')) Union All SELECT     0 AS shop_priority_template_id, 'ahsan' AS Name, tblDefShops.shop_id,                      '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], 0 AS Priority, tblDefShops.sort_order, tblDefShops.shop_code FROM         tblDefShops INNER JOIN                     tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                     tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id WHERE     (tblDefShops.shop_id NOT IN                         (SELECT     shop_id                           From tblDefShopPriorityTemplate                          WHERE      (template_name = '" + strTemplateName + "'))) AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND                    (tblSecurityGroupShops.Group_Id =                        (SELECT     TblSecurityUser.group_id                         From TblSecurityUser                          WHERE      User_id = '" + Conversions.ToString(intUserId) + "')))  SELECT     0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS [Shop Name],                     ISNULL(tblDefShopPriorityTemplate.shop_priority, 0) AS Priority    FROM         tblDefShops Left Outer JOIN                     tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id Left Outer JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id  WHERE (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop'))  AND (tblDefShopPriorityTemplate.template_name = '" + strTemplateName + "')  ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name ELSE  SELECT     tblDefShopPriorityTemplate.shop_priority_template_id, tblDefShopPriorityTemplate.template_name AS Name, tblDefShops.shop_id,                      '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], ISNULL(tblDefShopPriorityTemplate.shop_priority, 0) AS Priority,                     tblDefShops.sort_order , tblDefShops.shop_code FROM         tblDefShops LEFT OUTER JOIN                     tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id WHERE     (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND (tblDefShopPriorityTemplate.template_name = '" + strTemplateName + "') AND                     (tblSecurityGroupShops.Group_Id =                        (SELECT     TblSecurityUser.group_id                          From TblSecurityUser                           WHERE      User_id = '" + Conversions.ToString(intUserId) + "')) Union All SELECT     0 AS shop_priority_template_id, 'ahsan' AS Name, tblDefShops.shop_id,                      '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], 0 AS Priority, tblDefShops.sort_order, tblDefShops.shop_code FROM         tblDefShops INNER JOIN                     tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                     tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id WHERE     (tblDefShops.shop_id NOT IN                         (SELECT     shop_id                           From tblDefShopPriorityTemplate                          WHERE      (template_name = '" + strTemplateName + "'))) AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND                    (tblSecurityGroupShops.Group_Id =                        (SELECT     TblSecurityUser.group_id                         From TblSecurityUser                          WHERE      User_id = '" + Conversions.ToString(intUserId) + "')) ORDER BY tblDefShops.sort_order, tblDefShops.shop_code", 
				_ => "SELECT  tblDefShopPriorityTemplate.shop_priority_template_id, tblDefShopPriorityTemplate.template_name AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], ISNULL(tblDefShopPriorityTemplate.shop_priority, 0) AS Priority, tblDefShops.sort_order , tblDefShops.shop_code FROM  tblDefShops LEFT OUTER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND (tblDefShopPriorityTemplate.template_name = '" + strTemplateName + "') Union All SELECT 0 AS shop_priority_template_id, '" + strTemplateName + "' AS template_name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name, 0 AS shop_priority, tblDefShops.sort_order, tblDefShops.shop_code FROM  tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShops.shop_id NOT IN (SELECT shop_id From tblDefShopPriorityTemplate WHERE (template_name = '" + strTemplateName + "'))) AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) ORDER BY tblDefShops.sort_order, tblDefShops.shop_code ", 
			}) : (intGroupType switch
			{
				1 => "SELECT 0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS [Shop Name], 0 AS Priority FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) and closing_date is null ORDER BY tblDefShops.sort_order, tblDefShops.shop_code", 
				2 => " If not exists(  SELECT     0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS [Shop Name],                      0 AS Priority   FROM         tblDefShops INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID WHERE     (tblSecurityGroup.GROUP_ID =                          (SELECT     TblSecurityUser.group_id                            From TblSecurityUser                            WHERE      User_id = '" + Conversions.ToString(intUserId) + "')and tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) and closing_date is null  ) SELECT     0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS [Shop Name],                      0 AS Priority   FROM         tblDefShops INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id  WHERE closing_date is null and (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop'))  ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name ELSE  SELECT     0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS [Shop Name],                      0 AS Priority   FROM         tblDefShops INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID WHERE  closing_date is null and   (tblSecurityGroup.GROUP_ID =                          (SELECT     TblSecurityUser.group_id                            From TblSecurityUser                            WHERE      User_id = '" + Conversions.ToString(intUserId) + "')and tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name", 
				_ => "SELECT 0 AS shop_priority_template_id, '' AS Name, tblDefShops.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS Shop, 0 AS Priority FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) ORDER BY tblDefShops.sort_order, tblDefShops.shop_code", 
			}));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool CheckTemplateName(string TemplateName)
	{
		try
		{
			string commandText = " select isnull(count(shop_priority_template_id), 0) from tblDefShopPriorityTemplate where template_name = '" + TemplateName + "'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (num > 0)
			{
				return false;
			}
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
	}
}
