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
public class ShopAreaDAL
{
	[DebuggerNonUserCode]
	public ShopAreaDAL()
	{
	}

	public bool IsValidateForSave(ShopArea objShopArea)
	{
		try
		{
			string selectCommandText = "SELECT     shop_area_id AS [Shop Area ID], shop_id AS [Shop ID], line_item_id AS [Line Item ID],('For All') as [Line Item Name] ,area AS [Area],   for_complete_shop AS [For Complete Shop] FROM         tblDefShopArea WHERE shop_id = " + Conversions.ToString(objShopArea.ShopID) + " AND for_complete_shop = 1 ORDER BY shop_id,[Line Item ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAreaList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count != 0)
			{
				throw new Exception("Area already exist for complete shop");
			}
			selectCommandText = "SELECT     shop_area_id, shop_id, line_item_id, area,for_complete_shop FROM         tblDefShopArea  WHERE shop_id = N'" + Conversions.ToString(objShopArea.ShopID) + "' AND line_item_id = N'" + Conversions.ToString(objShopArea.LineItemID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Area already exist for line item");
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

	/// <summary>
	///  Validate Record before Deleting
	///  </summary>
	/// <param name="objShopArea">Object containing Record</param>
	/// <returns>True: if validation passed and vice versa</returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ShopArea objShopArea)
	{
		return true;
	}

	public bool Add(ShopArea objShopArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopArea ( shop_id, line_item_id, area,max_quantity,max_value,for_complete_shop, EnteredBy, EnteredDate)  VALUES ( N'" + Conversions.ToString(objShopArea.ShopID), "', N'"), Conversions.ToString(objShopArea.LineItemID)), "', "), Conversions.ToString(objShopArea.Area)), ", "), Conversions.ToString(objShopArea.MaxQuantity)), ", "), Conversions.ToString(objShopArea.MaxValue)), ", "), Interaction.IIf(objShopArea.ForCompleteShop, "1", "0")), ", "), objShopArea.EnteredBy), ", GetDate()) "));
			objShopArea.ShopAreaID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objShopArea.ActivityLog.SQLType = "INSERT";
			objShopArea.ActivityLog.TableName = "tblDefShopArea";
			objShopArea.ActivityLog.SQL = text;
			objShopArea.ActivityLog.ShopID = -1;
			objShopArea.ActivityLog.FormAction = "Save";
			objShopArea.ActivityLog.LogRef = Conversions.ToString(objShopArea.ShopAreaID);
			objShopArea.ActivityLog.RefType = "Shop Area Type";
			UtilityDAL.BuildActivityLog(objShopArea.ActivityLog, sqlTransaction);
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
	///  Get all Records from Database
	///  </summary>
	/// <param name="strCondition">Condition in order to Filter Records</param>
	/// <returns>Data Table containing all Records</returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "", ShopArea objShopArea = null)
	{
		try
		{
			string selectCommandText = "SELECT     shop_area_id AS [Shop Area ID], tblDefShopArea.shop_id AS [Shop ID], tblDefShopArea.line_item_id AS [Line Item ID],ISNULL(field_name,'Complete Shop') as [Line Item Name], area AS [Area],max_quantity AS [Max Quantity],max_value AS [Max Value],   for_complete_shop AS [For Complete Shop],  EnteredUser.user_name AS [Entered By],tblDefShopArea.EnteredDate,EditedUser.user_name AS [Edited By],tblDefShopArea.EditedDate FROM         tblDefShopArea left outer join tblDefLineItems on tblDefShopArea.line_item_id = tblDefLineItems.line_item_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefShopArea.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefShopArea.editedby  WHERE tblDefShopArea.shop_id = " + Conversions.ToString(objShopArea.ShopID) + " ORDER BY tblDefShopArea.shop_id,[Line Item ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAreaList.ToString());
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

	public bool Update(ShopArea objShopArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefShopArea SET  area = " + Conversions.ToString(objShopArea.Area) + ", max_quantity = " + Conversions.ToString(objShopArea.MaxQuantity) + ", max_value = " + Conversions.ToString(objShopArea.MaxValue) + ", EditedBy= " + Conversions.ToString(objShopArea.EditedBy) + ",  EditedDate= GetDate()  WHERE shop_id = N'" + Conversions.ToString(objShopArea.ShopID) + "' AND  line_item_id = N'" + Conversions.ToString(objShopArea.LineItemID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopArea.ActivityLog.SQLType = "UPDATE";
			objShopArea.ActivityLog.TableName = "tblDefShopArea";
			objShopArea.ActivityLog.SQL = text;
			objShopArea.ActivityLog.ShopID = -1;
			objShopArea.ActivityLog.FormAction = "Update";
			objShopArea.ActivityLog.LogRef = Conversions.ToString(objShopArea.ShopAreaID);
			objShopArea.ActivityLog.RefType = "Shop Area ID";
			UtilityDAL.BuildActivityLog(objShopArea.ActivityLog, sqlTransaction);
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
	///  Delete Record from Database
	///  </summary>
	/// <param name="objShopArea">Object containing Record to Delete</param>
	/// <returns>True: if Deletion is successfully processed and vice versa</returns>
	/// <remarks></remarks>
	public bool Deleted(ShopArea objShopArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefShopArea  WHERE shop_id = N'" + Conversions.ToString(objShopArea.ShopID) + "' AND  line_item_id = N'" + Conversions.ToString(objShopArea.LineItemID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopArea.ActivityLog.SQLType = "DELETE";
			objShopArea.ActivityLog.TableName = "tblDefShopArea";
			objShopArea.ActivityLog.SQL = text;
			objShopArea.ActivityLog.ShopID = -1;
			objShopArea.ActivityLog.FormAction = "Delete";
			objShopArea.ActivityLog.LogRef = Conversions.ToString(objShopArea.ShopAreaID);
			objShopArea.ActivityLog.RefType = "Shop Area ID";
			UtilityDAL.BuildActivityLog(objShopArea.ActivityLog, sqlTransaction);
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

	public DataTable GetLineItem(ShopArea objShopArea)
	{
		try
		{
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(objShopArea.ShopID, "Shop_Line_Items");
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     CONVERT(varchar(20), vwAllLineItems.line_item_id) AS [Line Item ID], vwAllLineItems.field_name AS [Line Item Name]  FROM         (SELECT     line_item_id, product_code, field_name  FROM          dbo.tblDefLineItems) AS vwAllLineItems LEFT OUTER JOIN   (SELECT     line_item_id, product_code, field_name   FROM          dbo.tblDefLineItems AS tblDefLineItems_1  WHERE      (line_item_id IN (", Interaction.IIf(Information.IsNothing(shopConfigurationValue), "0", shopConfigurationValue)), "))) AS vwSelectedLineItems ON vwAllLineItems.line_item_id = vwSelectedLineItems.line_item_id "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
