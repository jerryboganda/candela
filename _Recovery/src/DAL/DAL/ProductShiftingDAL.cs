using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ProductShiftingDAL
{
	[DebuggerNonUserCode]
	public ProductShiftingDAL()
	{
	}

	public bool Update(string SELECTEDLINEITEMS, int SOURCE_LINEITEM, int TARGET_LINEITEM, bool WithSizeColor, bool isChecked)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		Product product = new Product();
		try
		{
			if (WithSizeColor)
			{
				string empty = string.Empty;
				long RecrodAffected;
				if (isChecked)
				{
					empty = " UPDATE tblDefProducts SET tblDefProducts.category_id = Replacement.Replaced_Category_Id FROM tblDefProducts pi JOIN ( SELECT a.category_id AS Original_Category_Id, b.category_id AS Replaced_Category_Id FROM tblDefCategory a JOIN tblDefCategory b ON b.field_name = a.field_name WHERE a.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Category_Id = pi.category_id WHERE pi.product_id in (" + SELECTEDLINEITEMS + ") and line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
					empty = " UPDATE tblDefProducts  SET subcategory_id = Replacement.Replaced_SubCategory_Id  FROM tblDefProducts pi  JOIN (     SELECT a.defect_id AS Original_Category_Id, b.defect_id AS Replaced_SubCategory_Id     FROM tblDefDefects a     JOIN tblDefDefects b ON b.field_name = a.field_name     WHERE a.line_item_id IN (SELECT category_id FROM tblDefCategory WHERE line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + ")     AND b.line_item_id IN (SELECT category_id FROM tblDefCategory WHERE line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + ")  ) AS Replacement ON Replacement.Original_Category_Id = pi.subcategory_id  WHERE pi.product_id IN ( " + SELECTEDLINEITEMS + " )  AND pi.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText2 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
					empty = " UPDATE tblDefProducts SET tblDefProducts.Age_groups_id = Replacement.Replaced_AgeGroup_Id FROM tblDefProducts pi JOIN ( SELECT a.age_group_id AS Original_Category_Id, b.age_group_id AS Replaced_AgeGroup_Id FROM tblDefAgeGroups a JOIN tblDefAgeGroups b ON b.field_name = a.field_name WHERE a.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Category_Id = pi.Age_groups_id WHERE pi.product_id in (" + SELECTEDLINEITEMS + ") and line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText3 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
					empty = " UPDATE tblDefProducts SET tblDefProducts.Packaging_code_id = Replacement.Replaced_Package_Id FROM tblDefProducts pi JOIN ( SELECT a.packaging_code_id AS Original_Category_Id, b.packaging_code_id AS Replaced_Package_Id FROM tblDefPackagingCodes a JOIN tblDefPackagingCodes b ON b.field_name = a.field_name WHERE a.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Category_Id = pi.Packaging_code_id WHERE pi.product_id in (" + SELECTEDLINEITEMS + ") and line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText4 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
					empty = " UPDATE tblDefProducts SET tblDefProducts.Product_group_id = Replacement.Replaced_ProductGroup_Id FROM tblDefProducts pi JOIN ( SELECT a.product_group_id AS Original_Category_Id, b.product_group_id AS Replaced_ProductGroup_Id FROM tblDefProductGroups a JOIN tblDefProductGroups b ON b.field_name = a.field_name WHERE a.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Category_Id = pi.Product_group_id WHERE pi.product_id in (" + SELECTEDLINEITEMS + ") and line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText5 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
					empty = "update tblDefProducts Set line_item_Id=" + Conversions.ToString(TARGET_LINEITEM) + " Where product_id in (" + SELECTEDLINEITEMS + ") and  Line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText6 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				}
				else
				{
					empty = "update tblDefProducts Set line_item_Id=" + Conversions.ToString(TARGET_LINEITEM) + ",  Category_Id=Null, subcategory_Id=Null,  Product_group_id=Null, Age_groups_id =Null,  Packaging_code_id = Null Where product_id in (" + SELECTEDLINEITEMS + ") and  Line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
					string commandText7 = empty;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected));
					product.ActivityLog.SQLType = "UPDATE";
					product.ActivityLog.TableName = "tblDefProducts";
					product.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				}
				empty = "UPDATE tblProductItem SET tblProductItem.size_id = Replacement.Replaced_Size_Id FROM tblProductItem pi JOIN ( SELECT a.Size_Id AS Original_Size_Id, b.Size_Id AS Replaced_Size_Id  FROM tblDefSizes a JOIN tblDefSizes b  ON b.field_name = a.field_name WHERE a.line_item_id =" + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id =" + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Size_Id = pi.size_id WHERE pi.product_id in ( " + SELECTEDLINEITEMS + " )";
				string commandText8 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "UPDATE";
				product.ActivityLog.TableName = "tblProductItem";
				product.ActivityLog.SQL = empty;
				UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				empty = "UPDATE tblProductItem SET tblProductItem.Combinition_id = Replacement.Replaced_Combination_Id FROM tblProductItem pi JOIN ( SELECT a.combinition_id AS Original_Combination_Id, b.combinition_id AS Replaced_Combination_Id  FROM tblDefCombinitions a JOIN tblDefCombinitions b  ON b.field_name = a.field_name WHERE a.line_item_id =" + Conversions.ToString(SOURCE_LINEITEM) + " AND b.line_item_id =" + Conversions.ToString(TARGET_LINEITEM) + " ) AS Replacement ON Replacement.Original_Combination_Id = pi.Combinition_id WHERE pi.product_id in ( " + SELECTEDLINEITEMS + " )";
				string commandText9 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "UPDATE";
				product.ActivityLog.TableName = "tblDefProducts";
				product.ActivityLog.SQL = empty;
				UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
			}
			try
			{
				string empty2 = string.Empty;
				empty2 = "update tblDefProducts Set line_item_Id=" + Conversions.ToString(TARGET_LINEITEM) + ",  Category_Id=Null, subcategory_Id=Null,  Product_group_id=Null, Age_groups_id =Null,  Packaging_code_id = Null Where product_id in (" + SELECTEDLINEITEMS + ") and  Line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + "";
				string commandText10 = empty2;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "UPDATE";
				product.ActivityLog.TableName = "tblDefProducts";
				product.ActivityLog.SQL = empty2;
				UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				empty2 = "update tblProductItem set size_id=(Select Size_Id from tblDefSizes where line_item_id=" + Conversions.ToString(TARGET_LINEITEM) + ")   where product_id in ( " + SELECTEDLINEITEMS + " )";
				string commandText11 = empty2;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "UPDATE";
				product.ActivityLog.TableName = "tblProductItem";
				product.ActivityLog.SQL = empty2;
				UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				empty2 = "update tblProductItem set combinition_id=(Select combinition_Id from  tblDefCombinitions where line_item_id= " + Conversions.ToString(TARGET_LINEITEM) + ")  where product_id in (" + SELECTEDLINEITEMS + ")";
				string commandText12 = empty2;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "UPDATE";
				product.ActivityLog.TableName = "tblDefProducts";
				product.ActivityLog.SQL = empty2;
				UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
				product.ActivityLog.FormAction = "Update";
				product.ActivityLog.RefType = "Product Item ID";
				UtilityDAL.BuildActivityLog(product.ActivityLog, sqlTransaction);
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
			sqlTransaction.Rollback();
			throw ex6;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			sqlTransaction.Rollback();
			throw ex8;
		}
	}
}
