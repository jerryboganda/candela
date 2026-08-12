using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TouchScreenDAL
{
	[DebuggerNonUserCode]
	public TouchScreenDAL()
	{
	}

	public bool IsValidateForSave(TouchScreen objTouchScreen)
	{
		try
		{
			string commandText = "SELECT      Touch_Group_Order, Touch_Group_Name FROM         tblDefTouchGroups  WHERE Touch_Group_Name = N'" + objTouchScreen.TouchGroupName.Replace("'", "''") + "' AND Touch_Group_ID <> '" + Conversions.ToString(objTouchScreen.TouchGroupID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Touch_Group_Order, Touch_Group_Name FROM         tblDefTouchGroups  WHERE Touch_Group_Order = " + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "  AND Touch_Group_ID <> " + Conversions.ToString(objTouchScreen.TouchGroupID) + "";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Group order already exists");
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

	public bool IsValidateForDelete(TouchScreen objTouchScreen)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefTouchGroupProduct  WHERE Touch_Group_ID = '" + Conversions.ToString(objTouchScreen.TouchGroupID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefTouchGroupProduct)");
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

	public bool Add(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefTouchGroups ( Touch_Group_Name, Touch_Group_Order,Color,Product_Pic)  VALUES (N'" + objTouchScreen.TouchGroupName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "','" + objTouchScreen.SColor + "','" + objTouchScreen.ProductPic + "')  Select Ident_Current('tblDefTouchGroups')";
			objTouchScreen.TouchGroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefTouchGroups ( Touch_Group_ID, Touch_Group_Name, Touch_Group_Order,Color,Product_Pic)  VALUES (" + Conversions.ToString(objTouchScreen.TouchGroupID) + ", N'" + objTouchScreen.TouchGroupName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "','" + objTouchScreen.SColor + "','" + objTouchScreen.ProductPic + "') ";
			objTouchScreen.ActivityLog.SQLType = "INSERT";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "Save";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_Group_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
			commandText = "insert into tbldeftouchgroups (touch_group_id, touch_group_name, touch_group_order,candela_client_id)  values (" + Conversions.ToString(objTouchScreen.TouchGroupID) + ",N'" + objTouchScreen.TouchGroupName.Trim().Replace("'", "\\'") + "', '" + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
			objTouchScreen.ActivityLog.SQLType = "INSERT";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLogForWebstore(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool AddSub(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefTouchSubGroups (Touch_Group_ID,Touch_SubGroup_Name, Touch_SubGroup_Order,Color,Product_Pic)  VALUES (" + Conversions.ToString(objTouchScreen.Touch_Group_ID) + ",'" + objTouchScreen.TouchSubGroupName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTouchScreen.TouchSubGroup_Orders) + "','" + objTouchScreen.SColorSub + "','" + objTouchScreen.SubProductPic + "')  Select Ident_Current('tblDefTouchSubGroups')";
			objTouchScreen.TouchSubGroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefTouchSubGroups (Touch_SubGroup_ID,Touch_Group_ID,Touch_SubGroup_Name, Touch_SubGroup_Order,Color,Product_Pic)  VALUES (" + Conversions.ToString(objTouchScreen.TouchSubGroupID) + "," + Conversions.ToString(objTouchScreen.Touch_Group_ID) + ",'" + objTouchScreen.TouchSubGroupName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTouchScreen.TouchSubGroup_Orders) + "','" + objTouchScreen.SColorSub + "','" + objTouchScreen.SubProductPic + "') ";
			objTouchScreen.ActivityLog.SQLType = "INSERT";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchSubGroups";
			objTouchScreen.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "Save";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchSubGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_SubGroup_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool UpdateSub(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTouchSubGroups SET  Touch_SubGroup_Name = N'" + objTouchScreen.TouchSubGroupName.Trim().Replace("'", "''") + "',  Touch_SubGroup_Order = " + Conversions.ToString(objTouchScreen.TouchSubGroup_Orders) + ",Color='" + objTouchScreen.SColorSub + "'  ,Product_Pic='" + objTouchScreen.SubProductPic + "'   WHERE Touch_SubGroup_ID = " + Conversions.ToString(objTouchScreen.TouchSubGroupID);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objTouchScreen.ActivityLog.SQLType = "UPDATE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchSubGroups";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "UPDATE";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchSubGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_SubGroup_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool DeletedSub(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTouchSubGroups  WHERE Touch_SubGroup_ID = " + Conversions.ToString(objTouchScreen.TouchSubGroupID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTouchScreen.ActivityLog.SQLType = "DELETE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchSubGroups";
			objTouchScreen.ActivityLog.SQL = text;
			objTouchScreen.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "Delete";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchSubGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_SubGroup_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool IsValidateForSaveSub(TouchScreen objTouchScreen)
	{
		try
		{
			string commandText = "SELECT      Touch_SubGroup_Order, Touch_SubGroup_Name FROM         tblDefTouchSubGroups  WHERE Touch_SubGroup_Name = N'" + objTouchScreen.TouchSubGroupName.Replace("'", "''") + "' AND Touch_SubGroup_ID <> '" + Conversions.ToString(objTouchScreen.TouchSubGroupID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Touch_SubGroup_Order, Touch_SubGroup_Name FROM         tblDefTouchSubGroups  WHERE Touch_SubGroup_Order = " + Conversions.ToString(objTouchScreen.TouchSubGroup_Orders) + "  AND Touch_SubGroup_ID <> " + Conversions.ToString(objTouchScreen.TouchSubGroupID) + "";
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

	public bool Add1(List<TouchScreen> objTouchScreens)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (TouchScreen objTouchScreen in objTouchScreens)
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefTouchGroupProduct ( Touch_Group_ID, TouchProduct_Name, Touch_Product_order, TouchProduct_Item_ID,Touch_SubGroup_ID)  VALUES ('" + Conversions.ToString(objTouchScreen.Touch_Group_ID), "',N'"), objTouchScreen.TouchProduct_Name.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objTouchScreen.Touch_Product_order)), "','"), Conversions.ToString(objTouchScreen.TouchProduct_Item_ID)), "',"), Interaction.IIf(objTouchScreen.Touch_SubGroup_IDPRO == 0, "null", objTouchScreen.Touch_SubGroup_IDPRO)), ") "), " Select Ident_Current('tblDefTouchGroupProduct')"));
				objTouchScreen.TouchGroupID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldeftouchgroupproduct ( touch_product_id,touch_group_id, touchproduct_name, touch_product_order, touchproduct_item_id,Touch_SubGroup_ID)  values (" + Conversions.ToString(objTouchScreen.TouchGroupID), ",'"), Conversions.ToString(objTouchScreen.Touch_Group_ID)), "',N'"), objTouchScreen.TouchProduct_Name.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objTouchScreen.Touch_Product_order)), "','"), Conversions.ToString(objTouchScreen.TouchProduct_Item_ID)), "',"), Interaction.IIf(objTouchScreen.Touch_SubGroup_IDPRO == 0, "null", objTouchScreen.Touch_SubGroup_IDPRO)), ") "));
				objTouchScreen.ActivityLog.SQLType = "INSERT";
				objTouchScreen.ActivityLog.TableName = "tblDefTouchGroupProduct";
				objTouchScreen.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
				objTouchScreen.ActivityLog.SQLType = "INSERT";
				objTouchScreen.ActivityLog.TableName = "tblDefTouchGroupProduct";
				objTouchScreen.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLogForWebstore(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool Update(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefTouchGroups SET  Touch_Group_Name = N'" + objTouchScreen.TouchGroupName.Trim().Replace("'", "''") + "',  Touch_Group_Order = '" + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "' ,Color='" + objTouchScreen.SColor + "'  ,Product_Pic='" + objTouchScreen.ProductPic + "'  WHERE [Touch_Group_ID] = " + Conversions.ToString(objTouchScreen.TouchGroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objTouchScreen.ActivityLog.SQLType = "UPDATE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "Update";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_Group_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
			text = "update tbldeftouchgroups set  touch_group_name = N'" + objTouchScreen.TouchGroupName.Trim().Replace("'", "\\'") + "',  touch_group_order = '" + Conversions.ToString(objTouchScreen.TouchGroup_Orders) + "' where touch_group_id = " + Conversions.ToString(objTouchScreen.TouchGroupID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objTouchScreen.ActivityLog.SQLType = "UPDATE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(objTouchScreen.ActivityLog, sqlTransaction);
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

	public bool Deleted(TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefTouchGroups  WHERE Touch_Group_ID = " + Conversions.ToString(objTouchScreen.TouchGroupID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objTouchScreen.ActivityLog.SQLType = "DELETE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.FormAction = "Delete";
			objTouchScreen.ActivityLog.LogRef = Conversions.ToString(objTouchScreen.TouchGroupID);
			objTouchScreen.ActivityLog.RefType = "Touch_Group_ID";
			UtilityDAL.BuildActivityLog(objTouchScreen.ActivityLog, sqlTransaction);
			text = "delete from tbldeftouchgroups  where touch_group_id = " + Conversions.ToString(objTouchScreen.TouchGroupID) + " and candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objTouchScreen.ActivityLog.SQLType = "DELETE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroups";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(objTouchScreen.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     Touch_group_Id As [Touch Group ID],Touch_Group_Name As [Touch Group Name], Touch_Group_Order As [Touch Group Order],Color as ColorCode,Product_Pic  FROM         tblDefTouchGroups  ORDER BY Touch_Group_Name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetTouchScreenList.ToString());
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

	public DataTable GetTuchGroups()
	{
		try
		{
			string selectCommandText = "SELECT Touch_Group_ID, Touch_Group_Name,Color,Product_pic FROM tblDefTouchGroups order by Touch_Group_Order ASC";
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

	public DataTable GetTuchSubGroups(int Value, bool GetAll = false)
	{
		try
		{
			string selectCommandText = (GetAll ? "select Touch_SubGroup_ID,Touch_SubGroup_Name,Color,Product_pic, Touch_Group_ID  FROM tblDefTouchSubGroups order by Touch_SubGroup_Order ASC" : ("select Touch_SubGroup_ID,Touch_Group_ID,Touch_SubGroup_Name,Color,Product_pic  FROM tblDefTouchSubGroups where Touch_Group_ID = " + Conversions.ToString(Value) + " order by Touch_SubGroup_Order ASC"));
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

	public DataTable GetDetail(string Product_Code)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		DataTable result = default(DataTable);
		try
		{
			string selectCommandText = "SELECT  Product_code as [Product Code],item_name As [Product Name], '' as [Touch Product Name], '' as [Touch Product Order] FROM tblDefProducts Where Product_code = '" + Product_Code + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable3);
			result = dataTable3;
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

	public DataTable GetDetailByGroups(int GroupId = 0)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		DataTable result = default(DataTable);
		try
		{
			string text = "SELECT   tblDefTouchGroupProduct.TouchProduct_Item_ID as [ProductItemID],  tblDefProducts.Product_code AS [Product Code],  tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code Full],  tblDefProducts.item_name AS [Product Name], tblDefTouchGroupProduct.TouchProduct_Name AS [Touch Product Name],  tblDefTouchGroupProduct.Touch_Product_order AS [Touch Product Order], tblDefTouchGroupProduct.touch_group_id, tblDefLineItems.IsAssortmentEnabled  ,tblDefProducts.Product_Pic , Touch_SubGroup_ID FROM         tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefTouchGroupProduct ON tblProductItem.Product_Item_ID = tblDefTouchGroupProduct.TouchProduct_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id";
			if (GroupId != 0)
			{
				text = text + " Where tblDefTouchGroupProduct.touch_group_id= " + Conversions.ToString(GroupId);
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable3);
			result = dataTable3;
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

	public object GetAllTuochProducts(int GroupId, string QuerrySelection)
	{
		DataTable dataTable = new DataTable();
		string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(QuerrySelection, "ProductGroupQuerry", TextCompare: true) != 0) ? ("SELECT     dbo.tblDefTouchGroupProduct.TouchProduct_Item_ID AS [Product ItemId], dbo.tblDefProducts.Product_code AS [Product code],  dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefTouchGroupProduct.TouchProduct_Name AS [Touch Product Name],         dbo.tblDefTouchGroupProduct.Touch_Product_order AS [Touch Product order], 'Delete' as [Delete],dbo.tblDefTouchGroupProduct.Touch_SubGroup_Id AS [Touch Sub Group Id]  FROM         dbo.tblProductItem INNER JOIN        dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN        dbo.tblDefTouchGroupProduct ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefTouchGroupProduct.TouchProduct_Item_ID  WHERE     (dbo.tblDefTouchGroupProduct.Touch_SubGroup_ID = " + Conversions.ToString(GroupId) + ")") : ("SELECT     dbo.tblDefTouchGroupProduct.TouchProduct_Item_ID AS [Product ItemId], dbo.tblDefProducts.Product_code AS [Product code],  dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefTouchGroupProduct.TouchProduct_Name AS [Touch Product Name],         dbo.tblDefTouchGroupProduct.Touch_Product_order AS [Touch Product order], 'Delete' as [Delete],dbo.tblDefTouchGroupProduct.Touch_SubGroup_Id AS [Touch Sub Group Id]  FROM         dbo.tblProductItem INNER JOIN        dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN        dbo.tblDefTouchGroupProduct ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefTouchGroupProduct.TouchProduct_Item_ID  WHERE     (dbo.tblDefTouchGroupProduct.Touch_Group_ID = " + Conversions.ToString(GroupId) + ")"));
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public object GetAllTuochSubGroups(int Touch_Group_ID)
	{
		DataTable dataTable = new DataTable();
		string selectCommandText = "SELECT    tblDefTouchGroups.Touch_Group_Name as [Group Name],tblDefTouchSubGroups.Touch_SubGroup_ID , tblDefTouchSubGroups.Touch_SubGroup_Name As [Sub Group Name], tblDefTouchSubGroups.Touch_SubGroup_Order As [Sub Group Order],tblDefTouchSubGroups.Color As [Color],tblDefTouchSubGroups.Product_Pic As [Picture]FROM tblDefTouchSubGroups join tblDefTouchGroups on tblDefTouchGroups.Touch_Group_ID = tblDefTouchSubGroups.Touch_Group_ID WHERE     (dbo.tblDefTouchSubGroups.Touch_Group_ID = " + Conversions.ToString(Touch_Group_ID) + ")";
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public object DeleteProducts(int GroupId)
	{
		DataTable dataTable = new DataTable();
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "Delete from tblDefTouchGroupProduct Where Touch_Group_ID='" + Conversions.ToString(GroupId) + "'";
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Connection = new SqlConnection(SQLHelper.CON_STR);
		sqlCommand.Connection.Open();
		sqlCommand.ExecuteNonQuery();
		object result = default(object);
		return result;
	}

	public bool DeleteProducts(int GroupId, int SubGroupId, TouchScreen objTouchScreen)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = ((SubGroupId != 0) ? ("Delete from tblDefTouchGroupProduct Where Touch_Group_ID=" + Conversions.ToString(GroupId) + " and Touch_SubGroup_ID=" + Conversions.ToString(SubGroupId) + "") : ("Delete from tblDefTouchGroupProduct Where Touch_Group_ID=" + Conversions.ToString(GroupId) + ""));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			text = "delete from tbldeftouchgroupproduct where touch_group_id=" + Conversions.ToString(GroupId) + " and Touch_SubGroup_ID=" + Conversions.ToString(SubGroupId) + "";
			objTouchScreen.ActivityLog.SQLType = "DELETE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroupProduct";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objTouchScreen.ActivityLog, sqlTransaction);
			objTouchScreen.ActivityLog.SQLType = "DELETE";
			objTouchScreen.ActivityLog.TableName = "tblDefTouchGroupProduct";
			objTouchScreen.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(objTouchScreen.ActivityLog, sqlTransaction);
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

	public static int? GetGroupIdByDisplayGroupName(string displayGroupName)
	{
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			string cmdText = "SELECT Touch_Group_ID FROM tblDefTouchGroups WHERE Touch_Group_Name = @DisplayGroupName";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@DisplayGroupName", displayGroupName);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				return Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			MessageBox.Show("Database error: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show("An error occurred: " + ex4.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		int? result = default(int?);
		return result;
	}

	public static int? GetSubGroupIdByDisplayGroupName(string displaySubGroupName)
	{
		try
		{
			using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			string cmdText = "SELECT Touch_SubGroup_ID FROM tblDefTouchSubGroups WHERE Touch_SubGroup_Name = @DisplaySubGroupName";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@DisplaySubGroupName", displaySubGroupName);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				return Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			MessageBox.Show("Database error: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show("An error occurred: " + ex4.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		int? result = default(int?);
		return result;
	}

	public static bool CheckProductsWithoutSubgroup(int groupId)
	{
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string cmdText = "SELECT COUNT(*) FROM tblDefTouchGroupProduct WHERE Touch_Group_ID = @GroupId AND Touch_SubGroup_ID IS NULL";
		using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@GroupId", groupId);
		int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
		return num > 0;
	}

	public static bool CheckSubgroup(int groupId)
	{
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string cmdText = "SELECT COUNT(*) FROM tblDefTouchSubGroups WHERE Touch_Group_ID = @GroupId";
		using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@GroupId", groupId);
		int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
		return num > 0;
	}

	public static bool DeleteProductById(int productId)
	{
		bool result;
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string cmdText = "DELETE FROM tblDefTouchGroupProduct WHERE TouchProduct_Item_ID = @ProductItemId";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection, sqlTransaction);
			sqlCommand.Parameters.AddWithValue("@ProductItemId", productId);
			try
			{
				sqlCommand.ExecuteNonQuery();
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "tblDefTouchGroupProduct";
				activityLog.SQL = "DELETE FROM tblDefTouchGroupProduct WHERE TouchProduct_Item_ID = " + Conversions.ToString(productId) + "";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				result = false;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public static string GetGroupNameByProductId(int productId)
	{
		string result = default(string);
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			sqlConnection.Open();
			string cmdText = "SELECT g.Touch_Group_Name FROM tblDefTouchGroups g INNER JOIN tblDefTouchGroupProduct p ON p.Touch_Group_ID = g.Touch_Group_ID WHERE p.TouchProduct_Item_ID = @ProductId";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@ProductId", productId);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			if (objectValue != null)
			{
				result = objectValue.ToString();
				return result;
			}
		}
		return result;
	}

	public static bool HasAssociatedProducts(int subgroupId)
	{
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string cmdText = "SELECT COUNT(*) FROM tblDefTouchGroupProduct WHERE Touch_SubGroup_ID = @subgroupid";
		using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@subgroupid", subgroupId);
		int num = Conversions.ToInteger(sqlCommand.ExecuteScalar());
		return num > 0;
	}

	public bool IsDisplayGroupNameUnique(string displayGroupName, bool isEditMode, string oldDisplayGroupName = "")
	{
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string text = "SELECT COUNT(*) FROM tblDefTouchGroups WHERE Touch_Group_Name = @DisplayGroupName";
		if (isEditMode)
		{
			text += " AND Touch_Group_Name <> @OldDisplayGroupName";
		}
		using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@DisplayGroupName", displayGroupName);
		if (isEditMode)
		{
			sqlCommand.Parameters.AddWithValue("@OldDisplayGroupName", oldDisplayGroupName);
		}
		int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
		return num == 0;
	}

	public bool IsDisplaySubGroupNameUnique(string displaySubGroupName, bool isSubGroupEditMode, string oldDisplaySubGroupName = "")
	{
		if ((isSubGroupEditMode && displaySubGroupName.Equals(oldDisplaySubGroupName, StringComparison.OrdinalIgnoreCase)) ? true : false)
		{
			return true;
		}
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string text = "SELECT COUNT(*) FROM tblDefTouchSubGroups WHERE Touch_SubGroup_Name = @DisplaySubGroupName";
		if (isSubGroupEditMode)
		{
			text += " AND Touch_SubGroup_Name <> @OldDisplaySubGroupName";
		}
		using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@DisplaySubGroupName", displaySubGroupName);
		if (isSubGroupEditMode)
		{
			sqlCommand.Parameters.AddWithValue("@OldDisplaySubGroupName", oldDisplaySubGroupName);
		}
		int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
		return num == 0;
	}

	public static DataTable GetProducts()
	{
		DataTable dataTable = new DataTable();
		try
		{
			string selectCommandText = "SELECT product_id, Product_code, item_name, product_price AS Average_cost FROM tblDefProducts p LEFT JOIN tblDefProductPrice pp ON product_id = product_item_id WHERE NOT EXISTS (SELECT 1 FROM tblDefTouchGroupProduct dgi WHERE dgi.TouchProduct_Item_ID = p.product_id)";
			using SqlConnection selectConnection = new SqlConnection(SQLHelper.CON_STR);
			using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, selectConnection);
			sqlDataAdapter.Fill(dataTable);
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			MessageBox.Show("Database error: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show("An unexpected error occurred: " + ex4.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	public static DataTable GetGroupsByDisplayGroupName(string displayGroupName)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string cmdText = "SELECT Touch_Group_ID FROM tblDefTouchGroups WHERE Touch_Group_Name = @DisplayGroupName";
			int num;
			using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
			{
				sqlConnection.Open();
				using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				sqlCommand.Parameters.AddWithValue("@DisplayGroupName", displayGroupName);
				object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
				if (objectValue == null)
				{
					MessageBox.Show("Display Group not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return dataTable;
				}
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
			}
			string selectCommandText = "SELECT g.Touch_Group_ID AS GroupID, g.Touch_Group_Name AS GroupName, s.Touch_SubGroup_ID AS SubGroupID, s.Touch_SubGroup_Name AS SubGroupName FROM tblDefTouchGroups g JOIN tblDefTouchSubGroups s ON g.Touch_Group_ID = s.Touch_Group_ID WHERE g.Touch_Group_ID = @DisplayGroupID";
			using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, new SqlConnection(SQLHelper.CON_STR));
			sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayGroupID", num);
			sqlDataAdapter.Fill(dataTable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error retrieving data: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	public DataTable GetTouchGroups()
	{
		string cmdText = "SELECT Touch_Group_Name, Touch_Group_ID, Color, Product_Pic FROM tblDefTouchGroups";
		DataTable dataTable = new DataTable();
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			sqlConnection.Open();
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			using SqlDataReader reader = sqlCommand.ExecuteReader();
			dataTable.Load(reader);
		}
		return dataTable;
	}

	public Tuple<string, int, string, string> GetDisplayGroupDetails(string displayGroupName)
	{
		Tuple<string, int, string, string> result = null;
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			sqlConnection.Open();
			string cmdText = "SELECT Touch_Group_Name, Touch_Group_Order, Color, Product_Pic FROM tblDefTouchGroups WHERE Touch_Group_Name = @DisplayGroupName";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@DisplayGroupName", displayGroupName);
			object obj = sqlCommand.ExecuteReader();
			try
			{
				if (Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "Read", new object[0], null, null, null)))
				{
					string item = NewLateBinding.LateIndexGet(obj, new object[1] { "Touch_Group_Name" }, null).ToString();
					int item2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(obj, new object[1] { "Touch_Group_Order" }, null)));
					string item3 = NewLateBinding.LateIndexGet(obj, new object[1] { "Color" }, null).ToString();
					string item4 = NewLateBinding.LateIndexGet(obj, new object[1] { "Product_Pic" }, null).ToString();
					result = new Tuple<string, int, string, string>(item, item2, item3, item4);
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		return result;
	}

	public Tuple<string, int, string, string> GetDisplaySubGroupDetails(string subGroupName)
	{
		Tuple<string, int, string, string> result = null;
		using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
		{
			sqlConnection.Open();
			string cmdText = "SELECT Touch_SubGroup_Name, Touch_SubGroup_Order, Color, Product_Pic FROM tblDefTouchSubGroups WHERE Touch_SubGroup_Name = @SubGroupName";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@SubGroupName", subGroupName);
			object obj = sqlCommand.ExecuteReader();
			try
			{
				if (Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "Read", new object[0], null, null, null)))
				{
					string item = NewLateBinding.LateIndexGet(obj, new object[1] { "Touch_SubGroup_Name" }, null).ToString();
					int item2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(NewLateBinding.LateIndexGet(obj, new object[1] { "Touch_SubGroup_Order" }, null)));
					string item3 = NewLateBinding.LateIndexGet(obj, new object[1] { "Color" }, null).ToString();
					string item4 = NewLateBinding.LateIndexGet(obj, new object[1] { "Product_Pic" }, null).ToString();
					result = new Tuple<string, int, string, string>(item, item2, item3, item4);
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		return result;
	}

	public bool DoesProductExistInGroup(int productId)
	{
		string cmdText = "SELECT COUNT(*) FROM tblDefTouchGroupProduct dgp WHERE dgp.TouchProduct_Item_ID = @ProductId";
		using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
		sqlCommand.Parameters.AddWithValue("@ProductId", productId);
		sqlConnection.Open();
		int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar()));
		return num > 0;
	}
}
