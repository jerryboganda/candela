using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class STRTemplateDAL
{
	[DebuggerNonUserCode]
	public STRTemplateDAL()
	{
	}

	public bool Add(STRTemplate ObjSTRTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "insert into tblDefStrTemplate (field_name, line_item_id, comments)  values (N'" + ObjSTRTemplate.FieldName + "','" + Conversions.ToString(ObjSTRTemplate.LineItemID) + "',N'" + ObjSTRTemplate.Comments + "')  Select Ident_Current('tblDefStrTemplate')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			ObjSTRTemplate.ActivityLog.SQLType = "INSERT";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefStrTemplate";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			foreach (STRTemplateDetail item in ObjSTRTemplate.ListofTemplate)
			{
				text = "insert into tbldefStrTemplateDetails(str_template_id, shop_id, size_id, quantity)  values ('" + Conversions.ToString(num) + "','" + Conversions.ToString(item.ShopID) + "','" + Conversions.ToString(item.SizeID) + "','" + Conversions.ToString(item.Qty) + "')";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tbldefStrTemplateDetails";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
			}
			UtilityDAL.BuildActivityLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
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

	public DataTable GetExistingTemplate(int LineItemID)
	{
		string value = "---Select---";
		try
		{
			string selectCommandText = "Select field_name [Template Name], STR_Template_id [Template ID] from tblDefSTRTemplate where line_item_id   ='" + Conversions.ToString(LineItemID) + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("STRTemplate");
			sqlDataAdapter.Fill(dataTable);
			DataRow dataRow = dataTable.NewRow();
			dataRow["Template ID"] = 0;
			dataRow["Template Name"] = value;
			dataTable.Rows.InsertAt(dataRow, 0);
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

	public DataTable GetLineItemSizes(int LineItemID)
	{
		try
		{
			string selectCommandText = "select field_name, size_id,field_code from tblDefSizes where line_item_id ='" + Conversions.ToString(LineItemID) + "' ORder by sort_order,field_name asc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Sizes");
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

	public DataTable GetShops(int UserGroup, int UserID)
	{
		try
		{
			string selectCommandText;
			switch (UserGroup)
			{
			case 2:
				selectCommandText = "SELECT  tblDefShops.Shop_Name AS [Shop Name], tblDefShops.shop_id  as [Shop ID] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.Shop_Name";
				break;
			case 1:
				selectCommandText = "       SELECT      tblDefShops.shop_name AS [Shop Name], tblDefShops.shop_id as [Shop ID]";
				selectCommandText += " FROM         tblDefShops INNER JOIN";
				selectCommandText += "                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN";
				selectCommandText += "                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN";
				selectCommandText += "                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID";
				selectCommandText += " WHERE     (tblSecurityGroup.GROUP_ID =";
				selectCommandText += "                          (SELECT     TblSecurityUser.group_id";
				selectCommandText += "                            From TblSecurityUser";
				selectCommandText = selectCommandText + "                            WHERE      User_id = '" + Conversions.ToString(UserID) + "'))";
				selectCommandText += " ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name";
				break;
			default:
				selectCommandText = "SELECT  tblDefShops.Shop_Name AS [Shop Name], tblDefShops.shop_id as [Shop ID] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.Shop_Name";
				break;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Shops");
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

	public DataTable GetExistingTemplateDetail(int TemplateID)
	{
		try
		{
			string selectCommandText = "SELECT m.field_name [Field Name], m.line_item_id as [Line Item ID], m.comments as [comments], d.shop_id as [Shop ID], d.size_id as [Size ID], d.quantity as [Quantity] FROM tblDefStrTemplate m , tblDefStrTemplateDetails d, tbldefShops shops, tbldefSizes Sizes  Where m.str_template_id = d.str_template_id  and  d.shop_id = shops.shop_id  and d.size_id = sizes.size_id   and m.str_template_id ='" + Conversions.ToString(TemplateID) + "' order by shops.sort_order, shops.shop_name asc , sizes.sort_order, sizes.field_name asc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("TemplateDetail");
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

	public bool Delete(STRTemplate ObjSTRTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblDefSTRTemplateDetails where Str_template_id ='" + Conversions.ToString(ObjSTRTemplate.TemplateID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjSTRTemplate.ActivityLog.SQLType = "DELETE";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefSTRTemplateDetails";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			text = "Delete from tblDefSTRTemplate where Str_template_id ='" + Conversions.ToString(ObjSTRTemplate.TemplateID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjSTRTemplate.ActivityLog.SQLType = "DELETE";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefSTRTemplate";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			ObjSTRTemplate.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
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

	public bool Update(STRTemplate ObjSTRTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblDefSTRTemplateDetails where Str_template_id ='" + Conversions.ToString(ObjSTRTemplate.TemplateID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjSTRTemplate.ActivityLog.SQLType = "DELETE";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefSTRTemplateDetails";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			text = "Delete from tblDefSTRTemplate where Str_template_id ='" + Conversions.ToString(ObjSTRTemplate.TemplateID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjSTRTemplate.ActivityLog.SQLType = "DELETE";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefSTRTemplate";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			ObjSTRTemplate.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			text = "insert into tblDefStrTemplate (field_name, line_item_id, comments)  values (N'" + ObjSTRTemplate.FieldName + "','" + Conversions.ToString(ObjSTRTemplate.LineItemID) + "',N'" + ObjSTRTemplate.Comments + "')  Select Ident_Current('tblDefStrTemplate')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			ObjSTRTemplate.ActivityLog.SQLType = "INSERT";
			ObjSTRTemplate.ActivityLog.TableName = "tblDefStrTemplate";
			ObjSTRTemplate.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
			foreach (STRTemplateDetail item in ObjSTRTemplate.ListofTemplate)
			{
				text = "insert into tbldefStrTemplateDetails(str_template_id, shop_id, size_id, quantity)  values ('" + Conversions.ToString(num) + "','" + Conversions.ToString(item.ShopID) + "','" + Conversions.ToString(item.SizeID) + "','" + Conversions.ToString(item.Qty) + "')";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tbldefStrTemplateDetails";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
			}
			UtilityDAL.BuildActivityLog(ObjSTRTemplate.ActivityLog, sqlTransaction);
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

	public bool ISTemplateAlreadyExist(string TemplateName, int LineItemID)
	{
		try
		{
			string commandText = "select field_name  from tblDefSTRTemplate where field_name =N'" + TemplateName + "' and line_item_id ='" + Conversions.ToString(LineItemID) + "'";
			int num;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				num = 0;
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					num = checked(num + 1);
				}
			}
			if (num > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
