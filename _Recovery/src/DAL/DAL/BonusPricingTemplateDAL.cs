using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class BonusPricingTemplateDAL
{
	private ActivityLog activityLog;

	private SqlConnection conn;

	public BonusPricingTemplateDAL()
	{
		activityLog = new ActivityLog();
		conn = new SqlConnection(SQLHelper.CON_STR);
	}

	public double getPrice(int ItemId)
	{
		try
		{
			conn.Open();
			string cmdText = "Select tblProductItem.Avg_Cost_Price*(case when (tbldefproducts.Pur_Con_factor = 0) then 1 else tbldefproducts.Pur_Con_factor end)  from tblProductItem inner join tbldefproducts On tbldefproducts.product_id = tblProductItem.Product_ID where Product_Item_ID = " + Conversions.ToString(ItemId) + "";
			SqlCommand sqlCommand = new SqlCommand(cmdText, conn);
			return Conversions.ToDouble(sqlCommand.ExecuteScalar());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
	}

	public DataRow getProductDetails(int ItemId)
	{
		try
		{
			string strSql = "Select tblDefProducts.Technical_details from tblDefProducts inner join tblProductItem On tbldefproducts.product_id = tblProductItem.Product_ID where tblProductItem.Product_Item_ID = " + Conversions.ToString(ItemId) + "";
			return new DALReports().ReturnDataRow(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object Save(BonusPricingTemplate objMaster, List<PricingTemplateDetail> objDetail)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string commandText = "insert into tblTemplate(TemplateCode,TemplateName,SupplierId,StartDate) values(  '" + objMaster.TemplateCode.Trim().Replace("'", "''") + "' , ' " + objMaster.TemplateName.Trim().Replace("'", "''") + " ', " + Conversions.ToString(objMaster.SupplierId) + ", '" + objMaster.StartDate.ToString("yyyy-MM-dd") + "' ) Select Ident_Current('tblTemplate') ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "insert into tblTemplate(Id,TemplateCode,TemplateName,SupplierId,StartDate) values(  " + Conversions.ToString(num) + ",'" + objMaster.TemplateCode + "' , ' " + objMaster.TemplateName + " ', " + Conversions.ToString(objMaster.SupplierId) + ", '" + objMaster.StartDate.ToString("yyyy-MM-dd") + "' )  ";
			activityLog.SQLType = "Save";
			activityLog.TableName = "tblTemplate";
			activityLog.SQL = commandText;
			activityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			foreach (PricingTemplateDetail item in objDetail)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDetailTemplate(P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code) values(" + Conversions.ToString(num), " ,"), Conversions.ToString(item.ProductItemId)), " , "), Conversions.ToString(item.MinQuantity)), ", "), Conversions.ToString(item.MaxQuantity)), " , "), Conversions.ToString(item.DiscountPrice)), " , "), " "), Conversions.ToString(item.Sampling)), ", "), Conversions.ToString(item.Scheme)), " , "), Conversions.ToString(item.FOC)), ","), Interaction.IIf(string.IsNullOrEmpty(item.VendorCode), "NULL", "'" + item.VendorCode.ToString().Replace("'", "''") + "'")), ")  Select Ident_Current('tblDetailTemplate') "));
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDetailTemplate(id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code) values(" + Conversions.ToString(num2), ","), Conversions.ToString(num)), " ,"), Conversions.ToString(item.ProductItemId)), " , "), Conversions.ToString(item.MinQuantity)), ", "), Conversions.ToString(item.MaxQuantity)), " , "), Conversions.ToString(item.DiscountPrice)), " , "), " "), Conversions.ToString(item.Sampling)), ", "), Conversions.ToString(item.Scheme)), " , "), Conversions.ToString(item.FOC)), ","), Interaction.IIf(string.IsNullOrEmpty(item.VendorCode), "NULL", "'" + item.VendorCode.ToString().Replace("'", "''") + "'")), ") "));
				activityLog.SQLType = "Save";
				activityLog.TableName = "tblDetailTemplate";
				activityLog.SQL = commandText;
				activityLog.ShopID = 0;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			activityLog.FormAction = "Save";
			activityLog.LogRef = Conversions.ToString(num);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
		return true;
	}

	public object Update(BonusPricingTemplate objMaster, DataTable dt)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string text = "Update tblTemplate set TemplateCode = '" + objMaster.TemplateCode.Trim().Replace("'", "''") + "', TemplateName = '" + objMaster.TemplateName.Trim().Replace("'", "''") + "', SupplierId = " + Conversions.ToString(objMaster.SupplierId) + ", StartDate = '" + objMaster.StartDate.ToString("yyyy-MM-dd") + "'  where Id = " + Conversions.ToString(objMaster.TemplateId) + "";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			activityLog.SQLType = "update";
			activityLog.TableName = "tblTemplate";
			activityLog.SQL = text;
			activityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			dataTable = dt.GetChanges(DataRowState.Added);
			dataTable2 = dt.GetChanges(DataRowState.Modified);
			dataTable3 = dt.GetChanges(DataRowState.Deleted);
			if (dataTable3 != null)
			{
				foreach (DataRow row in dataTable3.Rows)
				{
					int num = Conversions.ToInteger(row[0, DataRowVersion.Original]);
					text = "Delete from tblDetailTemplate where id = " + Conversions.ToString(num) + " ";
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					activityLog.SQLType = "Delete";
					activityLog.TableName = "tblDetailTemplate";
					activityLog.SQL = text;
					activityLog.ShopID = 0;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			if (dataTable != null)
			{
				foreach (DataRow row2 in dataTable.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblDetailTemplate(P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code) values(" + Conversions.ToString(objMaster.TemplateId), " ,"), row2["ProductItemId"]), " , "), row2["MinQuantity"]), ", "), row2["MaxQuantity"]), " , "), row2["Cost Price Excluding GST"]), " , "), " "), row2["Sampling"]), ", "), row2["Bonus"]), " , "), row2["FOC"]), ","), Interaction.IIf(string.IsNullOrEmpty(row2["SupplierProductRefrenceCode"].ToString()), "NULL", "'" + row2["SupplierProductRefrenceCode"].ToString().Replace("'", "''") + "'")), ") Select Ident_Current('tblDetailTemplate') "));
					int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblDetailTemplate(id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code) values(" + Conversions.ToString(num2), ","), Conversions.ToString(objMaster.TemplateId)), " ,"), row2["ProductItemId"]), " , "), row2["MinQuantity"]), ", "), row2["MaxQuantity"]), " , "), row2["Cost Price Excluding GST"]), " , "), " "), row2["Sampling"]), ", "), row2["Bonus"]), " , "), row2["FOC"]), ","), Interaction.IIf(string.IsNullOrEmpty(row2["SupplierProductRefrenceCode"].ToString()), "NULL", "'" + row2["SupplierProductRefrenceCode"].ToString().Replace("'", "''") + "'")), ") "));
					activityLog.SQLType = "Save";
					activityLog.TableName = "tblDetailTemplate";
					activityLog.SQL = text;
					activityLog.ShopID = 0;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			if (dataTable2 != null)
			{
				foreach (DataRow row3 in dataTable2.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblDetailTemplate set  MinQuantity = ", row3["MinQuantity"]), " , MaxQuantity = "), row3["MaxQuantity"]), " , DiscountPrice ="), row3["Cost Price Excluding GST"]), " , Sampling = "), row3["Sampling"]), " ,Scheme = "), row3["Bonus"]), " , FOC = "), row3["FOC"]), ",Vendor_Code="), Interaction.IIf(string.IsNullOrEmpty(row3["SupplierProductRefrenceCode"].ToString()), "NULL", "'" + row3["SupplierProductRefrenceCode"].ToString().Replace("'", "''") + "'")), " where id = "), row3["id"]), "  "));
					string commandText3 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					activityLog.SQLType = "update";
					activityLog.TableName = "tblDetailTemplate";
					activityLog.SQL = text;
					activityLog.ShopID = 0;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(objMaster.TemplateId);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
	}

	public object Search(string strCondition, int ProductItemID = 0)
	{
		try
		{
			string text;
			if (ProductItemID == 0)
			{
				text = "Select Distinct tblTemplate.Id,TemplateCode,TemplateName,tblDefSuppliers.field_name As [Supplier Name],StartDate from tblTemplate inner join tblDetailTemplate On tblDetailtemplate.P_Id = tblTemplate.Id inner join tblDefSuppliers On tblDefSuppliers.supplier_id = tblTemplate.SupplierId ";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
				{
					text = text + " where " + strCondition + " ";
				}
				text += " Order By StartDate Desc ";
			}
			else
			{
				text = "Select Distinct tblTemplate.Id,TemplateCode,TemplateName,tblDefSuppliers.field_name As [Supplier Name],StartDate from tblTemplate inner join tblDetailTemplate On tblDetailtemplate.P_Id = tblTemplate.Id inner join tblDefSuppliers On tblDefSuppliers.supplier_id = tblTemplate.SupplierId";
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) == 0) ? (text + " where tblDetailtemplate.ProductItemID = " + Conversions.ToString(ProductItemID) + " ") : (text + " where " + strCondition + " and tblDetailtemplate.ProductItemID = " + Conversions.ToString(ProductItemID) + "  "));
				text += " Order By StartDate Desc ";
			}
			return new DALReports().GetDataTable(text.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object Delete(string P_ID)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string text = "Select * from tblDetailTemplate where P_Id = " + P_ID + "";
			DataTable dataTable = new DALReports().GetDataTable(text.ToString());
			long RecrodAffected;
			foreach (DataRow row in dataTable.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Delete from tblDetailTemplate where id = ", row["id"]), ""));
				string commandText = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				activityLog.SQLType = "Delete";
				activityLog.TableName = "tblDetailTemplate";
				activityLog.SQL = text;
				activityLog.ShopID = 0;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			text = "Delete from tblTemplate where Id = " + P_ID + "";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog.SQLType = "Delete";
			activityLog.TableName = "tblTemplate";
			activityLog.SQL = text;
			activityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Delete";
			activityLog.LogRef = P_ID;
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			conn.Close();
		}
		object result = default(object);
		return result;
	}

	public object SaveOrderDay(Tuple<string, int, string> objTuple)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string commandText = "insert into tblOrderDay(Activity,ShopID,Days) values('" + objTuple.Item1 + "' , " + Conversions.ToString(objTuple.Item2) + " , '" + objTuple.Item3 + "') ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			activityLog.FormAction = "Save";
			activityLog.LogRef = Conversions.ToString(num);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
		return true;
	}

	public object UpdateOrderDay(Tuple<string, int, string, int> objTuple)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string commandText = "Update tblOrderDay set Activity='" + objTuple.Item1 + "',ShopID=" + Conversions.ToString(objTuple.Item2) + ",Days='" + objTuple.Item3 + "' where ID=" + Conversions.ToString(objTuple.Item4) + "";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			activityLog.FormAction = "Save";
			activityLog.LogRef = Conversions.ToString(num);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
		return true;
	}

	public object DeleteOrderDay(int id)
	{
		conn.Open();
		SqlTransaction sqlTransaction = conn.BeginTransaction();
		try
		{
			string commandText = "delete from tblOrderDay where ID=" + Conversions.ToString(id) + "";
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			activityLog.FormAction = "Delete";
			activityLog.LogRef = Conversions.ToString(id);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			conn.Close();
		}
		return true;
	}

	public DataTable GetAll(int shopID = 0)
	{
		try
		{
			string text = "select tblOrderDay.ID,tbldefshops.shop_id,tbldefshops.shop_name as [Shop Name],tblOrderDay.days as [Days] from tblOrderDay Inner join tbldefshops on tbldefshops.shop_id=tblOrderDay.shopID ";
			if (shopID > 0)
			{
				text = text + " where tblOrderDay.shopID=" + Conversions.ToString(shopID) + "";
			}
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
}
