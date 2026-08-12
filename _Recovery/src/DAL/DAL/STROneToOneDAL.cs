using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class STROneToOneDAL
{
	private bool DatalogEntry;

	/// <summary>
	/// </summary>
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(SetProductStatus objSetProductStatus)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	public STROneToOneDAL()
	{
		DatalogEntry = false;
		try
		{
			bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out DatalogEntry);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool Add(STROneToOne objStr1to1)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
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
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(SetProductStatus objSetProductStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string[] array = objSetProductStatus.ProductList.Split(',');
			foreach (string text in array)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					string text2 = "update tblDefProducts set status= " + Conversions.ToString(objSetProductStatus.Status) + " where product_id = " + text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
					objSetProductStatus.ActivityLog.SQLType = "UPDATE";
					objSetProductStatus.ActivityLog.TableName = "TblDefProducts";
					objSetProductStatus.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(objSetProductStatus.ActivityLog, sqlTransaction);
				}
			}
			objSetProductStatus.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objSetProductStatus.ActivityLog, sqlTransaction);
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

	public bool Deleted(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT tblDefProducts.product_id as [Product Id], '' as [Sr No], tblDefProducts.Product_number as [Product Code], tblDefProducts.item_name as [Product Name],  CASE tblDefProducts.status WHEN '0' THEN 'In-Active' ELSE 'Active' END as [Status], convert (bit, 0) as [Active DeActive]   FROM tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id " + strCondition;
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

	public double GetShopProductQtyCrnt(STROneToOne objModel, string strCallFrom = "")
	{
		try
		{
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Quantity from tblShopProductInventory WHERE Shop_ID =  ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCallFrom, "D", TextCompare: true) == 0, objModel.ToShopID, objModel.FromShopID)), " AND Product_Item_ID = "), objModel.Product_Item_ID));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToDouble(Interaction.IIf(!(Information.IsDBNull(dataTable.Rows[0]["Quantity"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["Quantity"].ToString(), "", TextCompare: true) == 0)), dataTable.Rows[0]["Quantity"].ToString(), 0));
			}
			return 0.0;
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

	public double SingleShopOrderedQty(STROneToOne objModel)
	{
		checked
		{
			try
			{
				double num = GetShopProductQtyCrnt(objModel);
				string text = "SELECT tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItems.str_quantity, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_Shop_Adj FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID";
				if (DatalogEntry)
				{
					text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				text = text + " WHERE (tblStrs.dispatch_status = 'Awaited' or tblStrs.dispatch_status = 'In Process') AND tblStrs.dispatch_shop_id = " + Conversions.ToString(objModel.FromShopID) + " AND tblStrItems.Product_Item_ID = " + Conversions.ToString(objModel.Product_Item_ID);
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					int num2 = dataTable.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num, Interaction.IIf(!Information.IsDBNull(dataTable.Rows[num3]["str_quantity"].ToString()), dataTable.Rows[num3]["str_quantity"].ToString(), 0)));
						num3++;
					}
				}
				return num;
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

	public double GetShopProductQtyInProcess(STROneToOne objModel)
	{
		try
		{
			double shopProductQtyCrnt = GetShopProductQtyCrnt(objModel, "D");
			return shopProductQtyCrnt + SingleShopProductQtyInTransit(objModel);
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
		}
	}

	public double SingleShopProductQtyInTransit(STROneToOne objModel)
	{
		checked
		{
			try
			{
				double num = 0.0;
				string text = "SELECT tblStrs.dispatch_shop_id, tblStrs.receive_shop_id, tblStrItems.Product_Item_ID, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItems.str_quantity, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_Shop_Adj FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID";
				if (DatalogEntry)
				{
					text += " and tblStrItems.str_id = tblStrItemAdjustment.str_id";
				}
				text = text + " WHERE (tblStrs.str_status <> 'Close') AND (tblStrs.dispatch_status <> 'Awaited') AND (tblStrs.Dispatch_shop_id = " + Conversions.ToString(objModel.ToShopID) + " OR tblStrs.Receive_shop_id = " + Conversions.ToString(objModel.ToShopID) + ") AND tblStrItems.Product_Item_ID = " + Conversions.ToString(objModel.Product_Item_ID);
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					int num2 = dataTable.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3]["dispatch_status"].ToString(), "Dispatched", TextCompare: true) == 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num3]["receive_status"], "Awaited", TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num3]["Receive_Shop_ID"], objModel.ToShopID, TextCompare: true))))
						{
							num += Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(!(Information.IsDBNull(dataTable.Rows[num3]["dispatch_quantity"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3]["dispatch_quantity"].ToString(), "", TextCompare: true) == 0)), dataTable.Rows[num3]["dispatch_quantity"].ToString(), 0)));
						}
						else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num3]["str_status"], "Inventory Update", TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num3]["Dispatch_shop_id"], objModel.ToShopID, TextCompare: true))))
						{
							num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Interaction.IIf(!(Information.IsDBNull(dataTable.Rows[num3]["str_Shop_Adj"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3]["str_Shop_Adj"].ToString(), "", TextCompare: true) == 0)), dataTable.Rows[num3]["str_Shop_Adj"].ToString(), 0)));
						}
						num3++;
					}
				}
				return num;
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

	public DataTable FillMasterSTRGrid(STROneToOne objModel)
	{
		checked
		{
			try
			{
				string selectCommandText = "SELECT tblDefProducts.Product_Pic, tblProductItem.Product_Item_ID, tblDefProducts.Product_number, tblDefProducts.Item_Name, tblDefCombinitions.Combinition_ID, tblDefCombinitions.field_code AS ProductCombinitionCode, tblDefCombinitions.field_name AS Combinition, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS Size, tblProductItem.Size_ID FROM tblDefProducts LEFT OUTER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblDefProducts.product_id = tblProductItem.Product_ID WHERE tblProductItem.Product_Item_ID IN (" + objModel.Product_Item_IDs + ") ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_name, tblDefCombinitions.sort_order, tblDefCombinitions.field_name";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count <= 0)
				{
					throw new Exception("STR cannot be populated. The selected Code(s) may not have selected size definitions.");
				}
				DataTable dataTable2 = new DataTable();
				if (dataTable2.Columns.Count <= 0)
				{
					DataColumn column = new DataColumn("SrNo", typeof(int));
					dataTable2.Columns.Add(column);
					DataColumn column2 = new DataColumn("PrdPic", typeof(string));
					dataTable2.Columns.Add(column2);
					DataColumn column3 = new DataColumn("PrdItemID", typeof(int));
					dataTable2.Columns.Add(column3);
					DataColumn column4 = new DataColumn("PrdCode", typeof(string));
					dataTable2.Columns.Add(column4);
					DataColumn column5 = new DataColumn("PrdName", typeof(string));
					dataTable2.Columns.Add(column5);
					DataColumn column6 = new DataColumn("ColorID", typeof(int));
					dataTable2.Columns.Add(column6);
					DataColumn column7 = new DataColumn("ColorCode", typeof(string));
					dataTable2.Columns.Add(column7);
					DataColumn column8 = new DataColumn("ColorName", typeof(string));
					dataTable2.Columns.Add(column8);
					DataColumn column9 = new DataColumn("SizeID", typeof(int));
					dataTable2.Columns.Add(column9);
					DataColumn column10 = new DataColumn("SizeCode", typeof(string));
					dataTable2.Columns.Add(column10);
					DataColumn column11 = new DataColumn("SizeName", typeof(string));
					dataTable2.Columns.Add(column11);
				}
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable2.NewRow();
					dataRow["SrNo"] = num2 + 1;
					dataRow["PrdPic"] = dataTable.Rows[num2]["product_pic"].ToString();
					dataRow["PrdItemID"] = dataTable.Rows[num2]["product_Item_id"].ToString();
					dataRow["PrdCode"] = dataTable.Rows[num2]["Product_number"].ToString();
					dataRow["PrdName"] = dataTable.Rows[num2]["Item_Name"].ToString();
					dataRow["ColorID"] = dataTable.Rows[num2]["combinition_ID"].ToString();
					dataRow["ColorCode"] = dataTable.Rows[num2]["ProductCombinitionCode"].ToString();
					dataRow["ColorName"] = dataTable.Rows[num2]["Combinition"].ToString();
					dataRow["SizeID"] = dataTable.Rows[num2]["Size_ID"].ToString();
					dataRow["SizeCode"] = dataTable.Rows[num2]["sizeCode"].ToString();
					dataRow["SizeName"] = dataTable.Rows[num2]["Size"].ToString();
					num2++;
				}
				return dataTable2;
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

	public double GetShopInvLevelQty(STROneToOne objModel)
	{
		try
		{
			string selectCommandText = "SELECT shop_id, Product_Item_ID, " + objModel.InvLevel_ColName + " FROM tblDefProductInvLevelNBlock  WHERE (shop_id = " + Conversions.ToString(objModel.ToShopID) + ") and (product_item_id =" + Conversions.ToString(objModel.Product_Item_ID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToDouble(dataTable.Rows[0][objModel.InvLevel_ColName].ToString());
			}
			return 0.0;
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

	public DataTable ShopOrderedQty_InvLevel(STROneToOne objModel)
	{
		try
		{
			string text = "select a.currentqty, a.str_qty, a.invlevelqty, isnull(a.currentqty,0) - isnull(a.str_qty,0) as [Source Qty],  a.product_item_id, a.shop_id from (SELECT     ISNULL(Inv.quantity, 0) AS CurrentQty, STR.STR_Qty, ISNULL(Inv_Level.Inv_LevelQty, 0) AS InvLevelQty, Inv.Product_Item_ID,   " + Conversions.ToString(objModel.FromShopID) + " as shop_id FROM         dbo.tblShopProductInventory Inv left OUTER JOIN  (SELECT     TOP 100 PERCENT dbo.tblStrItems.Product_Item_ID, SUM(dbo.tblStrItems.str_quantity) AS STR_Qty, dbo.tblStrs.dispatch_shop_id  FROM          dbo.tblStrs INNER JOIN dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN  dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID LEFT OUTER JOIN  dbo.tblStrItemAdjustment ON dbo.tblStrItems.str_item_id = dbo.tblStrItemAdjustment.str_item_id AND   dbo.tblStrItems.Dispatch_Shop_ID = dbo.tblStrItemAdjustment.Dispatch_Shop_ID AND   dbo.tblStrItems.Receive_Shop_ID = dbo.tblStrItemAdjustment.Receive_Shop_ID ";
			if (DatalogEntry)
			{
				text += " and tblStrItems.str_id = tblStrItemAdjustment.STR_id ";
			}
			text = text + " WHERE      (dbo.tblStrs.dispatch_status = 'Awaited') AND (dbo.tblStrs.dispatch_shop_id = " + Conversions.ToString(objModel.FromShopID) + ")  GROUP BY dbo.tblStrItems.Product_Item_ID, dbo.tblStrs.dispatch_shop_id) STR ON Inv.Product_Item_ID = STR.Product_Item_ID AND   Inv.shop_id = STR.dispatch_shop_id LEFT OUTER JOIN (SELECT     shop_id, Product_Item_ID, " + objModel.InvLevel_ColName + " AS Inv_LevelQty  FROM          dbo.tblDefProductInvLevelNBlock) Inv_Level ON Inv.shop_id = Inv_Level.shop_id AND Inv.Product_Item_ID = Inv_Level.Product_Item_ID where inv.shop_id = " + Conversions.ToString(objModel.FromShopID) + "  )a  order by a.product_item_id";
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

	public DataTable GetShopProductQtyCrnt_invLevel(STROneToOne objModel)
	{
		try
		{
			string selectCommandText = "Select tblShopProductInventory.Product_Item_ID, Quantity [Source Qty], ISNULL(Inv_Level.Inv_LevelQty, 0) AS InvLevelQty from tblShopProductInventory  LEFT OUTER JOIN (SELECT     shop_id, Product_Item_ID, " + objModel.InvLevel_ColName + " AS Inv_LevelQty  FROM          dbo.tblDefProductInvLevelNBlock) Inv_Level ON tblShopProductInventory.shop_id = Inv_Level.shop_id AND tblShopProductInventory.Product_Item_ID = Inv_Level.Product_Item_ID  WHERE tblShopProductInventory.Shop_ID =  " + Conversions.ToString(objModel.FromShopID) + "  order by tblShopProductInventory.product_item_id";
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
