using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class RPODAL
{
	private bool DatalogEntery;

	private bool EnablePOApproval;

	public RPODAL()
	{
		DatalogEntery = false;
		EnablePOApproval = false;
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			EnablePOApproval = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForSave(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = default(DateTime);
		try
		{
			string commandText = "Select isNull(max(Check_Date), 0) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(objPO.shop_id) + " AND Status = '2'";
			dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
			sqlTransaction.Commit();
			if (DateTime.Compare(dateTime, objPO.rpo_date) >= 0)
			{
				throw new Exception("Date Can't be less than last closing date");
			}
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

	public bool isValidateForUpdate(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(objPO.shop_id) + " AND Status = '2'";
			DateTime t = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			if (DateTime.Compare(t, objPO.rpo_date) >= 0)
			{
				throw new Exception("Can't delete last closing date");
			}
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

	public bool IsValidateForDelete(RPO objPO)
	{
		return true;
	}

	public bool Add(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objPO, sqlTransaction);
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

	public bool AddAGPO(PurchaseOrder objPO, int MRPOID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
			purchaseOrderDAL.Add(objPO, sqlTransaction);
			string text = "update tblmrpo set mrpostatus = 'Closed' where mrpoid = " + Conversions.ToString(MRPOID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			object obj = "SELECT STUFF((SELECT ',' + convert(nvarchar(500),[RPOShopID]) FROM tblRPO where MRPOID = " + Conversions.ToString(MRPOID) + " FOR XML PATH('')),1,1,'') as [ShopID]";
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(obj), sqlTransaction);
			string shopIDList = default(string);
			if (dataRow != null)
			{
				shopIDList = dataRow[0].ToString();
			}
			objPO.ActivityLog.SQLType = "Update";
			objPO.ActivityLog.TableName = "tblMRPO";
			objPO.ActivityLog.SQL = text;
			objPO.ActivityLog.FormAction = "Update";
			objPO.ActivityLog.ShopIDList = shopIDList;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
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

	public bool AddMaster(RPO objPO, SqlTransaction trans)
	{
		try
		{
			Add(objPO, trans);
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
		finally
		{
		}
	}

	public int AddMRPO(RPO objPO, SqlTransaction trans)
	{
		try
		{
			if (objPO.rpo_id == 0)
			{
				objPO.mrpo_no = checked((int)Math.Round(GetMRPONo()));
				string commandText = "Select isnull(Max(MRPOID) ,0) + 1 as MaxID from  tblMRPO ";
				objPO.mrpo_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
				commandText = "Insert into tblMRPO    (MRPOID, MRPONO, Transactiondate,po_inv_level, supplier_id, MRPOstatus,  comments, Delivery_Date , MRPORefNo, Exchange_Rate,CreatedBy, POEditingHours,CreatedTime) Values(" + Conversions.ToString(objPO.mrpo_id) + ", " + Conversions.ToString(objPO.mrpo_no) + ", '" + Strings.Format(objPO.rpo_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'Open',  N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.rpo_ref_no.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objPO.ExchanageRate) + "," + Conversions.ToString(objPO.UserId) + "," + Conversions.ToString((int)objPO.POEditingHours) + ", getdate())";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				objPO.ActivityLog.SQLType = "INSERT";
				objPO.ActivityLog.TableName = "tblMRPO";
				objPO.ActivityLog.SQL = commandText;
				objPO.ActivityLog.FormAction = "Save";
				objPO.ActivityLog.ShopIDList = objPO.ShopList;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			}
			return objPO.mrpo_id;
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

	private bool Add(RPO objPO, SqlTransaction trans)
	{
		try
		{
			if (objPO.rpo_id == 0)
			{
				string commandText = "Select isnull(Max(RPOID) ,0) + 1 as MaxID from  tblRPO  where RPOShopID = " + Conversions.ToString(objPO.shop_id) + " ";
				objPO.rpo_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
				commandText = "";
				commandText = "Insert into tblRPO    (RPOID, MRPOID, RPOStatus,  RPOShopID) Values(" + Conversions.ToString(objPO.rpo_id) + ", " + Conversions.ToString(objPO.mrpo_id) + ", 'Open', " + Conversions.ToString(objPO.shop_id) + ")";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				objPO.ActivityLog.SQLType = "INSERT";
				objPO.ActivityLog.TableName = "tblRPO";
				objPO.ActivityLog.SQL = commandText;
				objPO.ActivityLog.FormAction = "Save";
				objPO.ActivityLog.ShopID = objPO.shop_id;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
				AddDetail(objPO, trans);
				objPO.ActivityLog.RefType = "PO No.";
				objPO.ActivityLog.LogRef = Conversions.ToString(objPO.rpo_id);
				UtilityDAL.BuildActivityLog(objPO.ActivityLog, trans);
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

	public bool AddDetail(RPO objPO, SqlTransaction trans)
	{
		try
		{
			foreach (RPODetail item in objPO.PurchaseOrderDetail)
			{
				int num = 0;
				string text = null;
				DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(item.product_item_id, trans);
				if (taxInfo != null)
				{
					num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
					text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
				}
				string commandText = "Select isnull(Max(RPODetailID) ,0) + 1 as MaxID from  tblRPODetail  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " ";
				int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
				commandText = "";
				commandText = "insert into tblRPODetail (RPODetailID, RPOID,product_item_id,po_qty,original_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id,  Product_Sampling, Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price, DiscPercent, DiscValue, DiscTotal, SalesTaxPercent, StoreInv,STRIntransit,InvLevel,POIntransit)  values(" + Conversions.ToString(num2) + ", " + Conversions.ToString(objPO.rpo_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.rpo_qty) + ", " + Conversions.ToString(item.rpo_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ",  " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(objPO.shop_id) + ",  " + Conversions.ToString(item.Sampling) + "," + Conversions.ToString(item.Scheme) + ",'" + text + "'," + Conversions.ToString(num) + "," + Conversions.ToString(item.TotalSaleTax) + ",'" + Conversions.ToString(item.TaxAtRetailPrice) + "', " + Conversions.ToString(item.DiscPerc) + ", " + Conversions.ToString(item.DiscValue) + ", " + Conversions.ToString(item.DiscTotal) + " , " + Conversions.ToString(item.SaleTaxPercent) + "  ," + Conversions.ToString(item.StoreInv) + "," + Conversions.ToString(item.STRIntransit) + "," + Conversions.ToString(item.InvLevel) + "," + Conversions.ToString(item.POIntransit) + ")";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblRPODetail";
				item.ActivityLog.ShopID = item.shop_id;
				item.ActivityLog.SQL = commandText;
				item.ActivityLog.UserID = objPO.ActivityLog.UserID;
				item.ActivityLog.ShopID = objPO.shop_id;
				UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
			}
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

	public bool Update(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objPO.rpostatus, "Finalize", TextCompare: true) == 0) ? ("UPDATE tblRPO SET    RPOStatus= '" + objPO.rpostatus + "',  FinalizedTime= getdate()    Where RPOID = " + Conversions.ToString(objPO.rpo_id) + " and RPOShopID = " + Conversions.ToString(objPO.shop_id) + " ") : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objPO.rpostatus, "Updated by Shop", TextCompare: true) != 0) ? ("UPDATE tblRPO SET    RPOStatus= '" + objPO.rpostatus + "'    Where RPOID = " + Conversions.ToString(objPO.rpo_id) + " and RPOShopID = " + Conversions.ToString(objPO.shop_id) + " ") : ("UPDATE tblRPO SET    RPOStatus= '" + objPO.rpostatus + "', UpdatedTime = getdate()    Where RPOID = " + Conversions.ToString(objPO.rpo_id) + " and RPOShopID = " + Conversions.ToString(objPO.shop_id) + " ")));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "UPDATE";
			objPO.ActivityLog.TableName = "tblRPO";
			objPO.ActivityLog.SQL = text;
			objPO.ActivityLog.ShopID = objPO.shop_id;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			UpdateDetail(sqlTransaction, objPO);
			objPO.ActivityLog.FormAction = "Update";
			objPO.ActivityLog.RefType = "PO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.rpo_id);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
			string strSql = "select count(*) from tblrpo where MRPOID=" + Conversions.ToString(objPO.mrpo_id) + " and RPOStatus = 'Finalize'  having count(rpoid) = (select count(rpoid) from tblrpo where MRPOID=" + Conversions.ToString(objPO.mrpo_id) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
			if (dataRow != null && Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[0])) > 0.0)
			{
				object obj = "SELECT STUFF((SELECT ',' + convert(nvarchar(500),[RPOShopID]) FROM tblRPO where MRPOID = " + Conversions.ToString(objPO.mrpo_id) + " FOR XML PATH('')),1,1,'') as [ShopID]";
				DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(obj), sqlTransaction);
				string shopIDList = default(string);
				if (dataRow2 != null)
				{
					shopIDList = dataRow2[0].ToString();
				}
				strSql = "update tblmrpo set MRPOStatus = 'Finalize' where mrpoid = " + Conversions.ToString(objPO.mrpo_id) + "";
				string commandText = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objPO.ActivityLog.SQLType = "UPDATE";
				objPO.ActivityLog.TableName = "tblmrpo";
				objPO.ActivityLog.SQL = strSql;
				objPO.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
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

	public bool UpdateDetail(SqlTransaction trans, RPO objPO)
	{
		string text = string.Empty;
		try
		{
			string text3;
			long RecrodAffected;
			foreach (RPODetail item in objPO.PurchaseOrderDetail)
			{
				if (item.rpo_detail_id == 0)
				{
					int num = new DALReports().GetMaxID("tblRPODetail", "RPODetailID", objPO.shop_id, trans);
					int num2 = 0;
					string text2 = null;
					DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(item.product_item_id, trans);
					if (taxInfo != null)
					{
						num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
						text2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
					}
					text3 = "insert into tblRPODetail (RPODetailID, RPOID,product_item_id,po_qty,original_qty,shop_qty,final_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id,  Product_Sampling, Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price, DiscPercent, DiscValue, DiscTotal, SalesTaxPercent, StoreInv,STRIntransit,InvLevel,POIntransit)  values(" + Conversions.ToString(num) + ", " + Conversions.ToString(objPO.rpo_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.rpo_qty) + ", " + Conversions.ToString(item.rpo_qty) + " , " + Conversions.ToString(item.shop_qty) + " ," + Conversions.ToString(item.final_qty) + " ," + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "',  " + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ",  " + Conversions.ToString(item.Sampling) + "," + Conversions.ToString(item.Scheme) + ",'" + text2 + "'," + Conversions.ToString(num2) + "," + Conversions.ToString(item.TotalSaleTax) + ",'" + Conversions.ToString(item.TaxAtRetailPrice) + "', " + Conversions.ToString(item.DiscPerc) + ", " + Conversions.ToString(item.DiscValue) + ", " + Conversions.ToString(item.DiscTotal) + " , " + Conversions.ToString(item.SaleTaxPercent) + " , " + Conversions.ToString(item.StoreInv) + "," + Conversions.ToString(item.STRIntransit) + "," + Conversions.ToString(item.InvLevel) + "," + Conversions.ToString(item.POIntransit) + " )";
					try
					{
						string commandText = text3;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						objPO.ActivityLog.SQLType = "INSERT";
					}
					catch (SqlException ex)
					{
						ProjectData.SetProjectError(ex);
						SqlException ex2 = ex;
						if (ex2.Number != 2601)
						{
							throw ex2;
						}
						text3 = "select RPODetailID from tblRPODetail    Where Product_Item_ID = " + Conversions.ToString(item.product_item_id) + " and RPOID = " + Conversions.ToString(objPO.rpo_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + "";
						num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text3, null));
						text3 = "Update tblRPODetail Set    po_qty =  " + Conversions.ToString(item.rpo_qty) + ",    shop_qty =  " + Conversions.ToString(item.shop_qty) + ",    final_qty =  " + Conversions.ToString(item.final_qty) + ",    Comments =   N'" + item.Comments.Trim().Replace("'", "''") + "',    Product_Unit_Price =  " + Conversions.ToString(item.Product_Unit_Price) + ",   shop_id  =  " + Conversions.ToString(item.shop_id) + ",   Product_Sampling = " + Conversions.ToString(item.Sampling) + ",   Product_Scheme = " + Conversions.ToString(item.Scheme) + "    , saletax = " + Conversions.ToString(item.SaleTax) + "    , DiscPercent= " + Conversions.ToString(item.DiscPerc) + "    , DiscValue= " + Conversions.ToString(item.DiscValue) + "    , DiscTotal= " + Conversions.ToString(item.DiscTotal) + "    , total_st_amount= " + Conversions.ToString(item.TotalSaleTax) + "    , SalesTaxPercent= " + Conversions.ToString(item.SaleTaxPercent) + "    Where Product_Item_ID = " + Conversions.ToString(item.product_item_id) + " and RPOID = " + Conversions.ToString(objPO.rpo_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " ";
						string commandText2 = text3;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
						objPO.ActivityLog.SQLType = "UPDATE";
						ProjectData.ClearProjectError();
					}
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0) ? (text + "," + Conversions.ToString(num)) : Conversions.ToString(num));
				}
				else
				{
					text3 = "Update tblRPODetail Set    po_qty =  " + Conversions.ToString(item.rpo_qty) + ",    shop_qty =  " + Conversions.ToString(item.shop_qty) + ",    final_qty =  " + Conversions.ToString(item.final_qty) + ",    Product_Unit_Price =  " + Conversions.ToString(item.Product_Unit_Price) + ",   shop_id  =  " + Conversions.ToString(item.shop_id) + ",   Product_Sampling = " + Conversions.ToString(item.Sampling) + ",   Product_Scheme = " + Conversions.ToString(item.Scheme) + "    , saletax = " + Conversions.ToString(item.SaleTax) + "    , DiscPercent= " + Conversions.ToString(item.DiscPerc) + "    , DiscValue= " + Conversions.ToString(item.DiscValue) + "    , DiscTotal= " + Conversions.ToString(item.DiscTotal) + "    , total_st_amount= " + Conversions.ToString(item.TotalSaleTax) + "    , SalesTaxPercent= " + Conversions.ToString(item.SaleTaxPercent) + "    Where RPODetailID = " + Conversions.ToString(item.rpo_detail_id) + " and RPOID = " + Conversions.ToString(objPO.rpo_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " ";
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0) ? (text + "," + Conversions.ToString(item.rpo_detail_id)) : Conversions.ToString(item.rpo_detail_id));
					string commandText3 = text3;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objPO.ActivityLog.SQLType = "UPDATE";
				}
				objPO.ActivityLog.TableName = "tblRPODetail";
				objPO.ActivityLog.SQL = text3;
				objPO.ActivityLog.ShopID = item.shop_id;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			}
			text3 = "Delete from tblRPODetail Where  (RPODetailID not in ( " + text + ")) and RPOID = " + Conversions.ToString(objPO.rpo_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " ";
			string commandText4 = text3;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			objPO.ActivityLog.SQL = text3;
			objPO.ActivityLog.TableName = "tblRPODetail";
			objPO.ActivityLog.ShopID = objPO.shop_id;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool Deleted(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			object obj = "SELECT STUFF((SELECT ',' + convert(nvarchar(500),[RPOShopID]) FROM tblRPO where MRPOID = " + Conversions.ToString(objPO.mrpo_id) + " FOR XML PATH('')),1,1,'') as [ShopID]";
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(obj), sqlTransaction);
			string shopIDList = default(string);
			if (dataRow != null)
			{
				shopIDList = dataRow[0].ToString();
			}
			string text = "delete from tblRPODetail where RPOID in (select rpoid from tblrpo where MRPOID = " + Conversions.ToString(objPO.mrpo_id) + ") ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblRPODetail";
			objPO.ActivityLog.SQL = text;
			objPO.shop_id = objPO.shop_id;
			objPO.ActivityLog.ShopIDList = shopIDList;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			text = "delete from tblrpo where MRPOID = " + Conversions.ToString(objPO.mrpo_id);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblRPO";
			objPO.ActivityLog.SQL = text;
			objPO.shop_id = objPO.shop_id;
			objPO.ActivityLog.ShopIDList = shopIDList;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			text = "delete from tblmrpo where MRPOID = " + Conversions.ToString(objPO.mrpo_id);
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblMRPO";
			objPO.ActivityLog.SQL = text;
			objPO.shop_id = objPO.shop_id;
			objPO.ActivityLog.ShopIDList = shopIDList;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			objPO.ActivityLog.FormAction = "Delete";
			objPO.ActivityLog.RefType = "MRPO ID";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.mrpo_id);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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
			string text = " SELECT tblMRPO.MRPOID, '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name As Shop, tblRPO.RPOID AS [RPO ID], tblMRPO.Transactiondate As [RPO Date],  tblMRPO.supplier_id [Supplier ID],   tblDefSuppliers.field_name AS [Supplier Name], tblMRPO.Delivery_Date AS Delivery, tblMRPO.po_inv_level As [Inv Level], Convert(Numeric(12,4), SUM(tblRPODetail.po_qty)) + Sum(isnull(tblRPODetail.Product_Sampling,0)) + Sum(isnull(tblRPODetail.Product_Scheme,0)) AS [System Qty],  Convert(Numeric(18,4), SUM((tblRPODetail.po_qty * tblRPODetail.Product_Unit_Price )+ isnull(tblRPODetail.Total_ST_Amount,0) - isnull(tblRPODetail.DiscTotal,0))) AS [System Value] ,    Convert(Numeric(12,4), SUM(tblRPODetail.shop_qty)) + Sum(isnull(tblRPODetail.Product_Sampling,0)) + Sum(isnull(tblRPODetail.Product_Scheme,0)) AS [Shop Qty],    Convert(Numeric(18,4), SUM((tblRPODetail.shop_qty * tblRPODetail.Product_Unit_Price )+ isnull(tblRPODetail.Total_ST_Amount,0) - isnull(tblRPODetail.DiscTotal,0))) AS [Shop Value] ,    Convert(Numeric(12,4), SUM(tblRPODetail.Final_qty)) + Sum(isnull(tblRPODetail.Product_Sampling,0)) + Sum(isnull(tblRPODetail.Product_Scheme,0)) AS [Final Qty],    Convert(Numeric(18,4), SUM((tblRPODetail.Final_qty * tblRPODetail.Product_Unit_Price )+ isnull(tblRPODetail.Total_ST_Amount,0) - isnull(tblRPODetail.DiscTotal,0))) AS [Final Value] ,    case when isnull(sum(tblRPODetail.final_qty),0) = 0 then (case when isnull(sum(tblRPODetail.shop_qty),0) =0  then     sum(tblRPODetail.po_qty * tblRPODetail.Product_Unit_Price) - sum(tblRPODetail.po_qty * tblRPODetail.Product_Unit_Price) else     sum(tblRPODetail.po_qty * tblRPODetail.Product_Unit_Price) - sum(tblRPODetail.shop_qty * tblRPODetail.Product_Unit_Price) end)     else sum(tblRPODetail.po_qty * tblRPODetail.Product_Unit_Price) - sum(tblRPODetail.final_qty * tblRPODetail.Product_Unit_Price) end  as ChangeInValue,     tblRPO.RPOStatus AS [RPO Status],  tblMRPO.MRPOstatus AS MRPOStatus ";
			text = text + " , tblRPO.RPOShopID, tblMRPO.Createdtime, tblMRPO.POEditingHours   FROM tblRPO Inner join tblMRPO on tblRPO.MRPOID =  tblMRPO.MRPOID  inner JOIN tblDefSuppliers ON tblMRPO.supplier_id = tblDefSuppliers.supplier_id inner JOIN tblRPODetail ON tblRPO.RPOID = tblRPODetail.RPOID  AND tblRPO.RPOShopID = tblRPODetail.shop_id inner JOIN     tblDefShops ON tblRPO.RPOShopID = tblDefShops.shop_id    Where   " + strCondition + "   GROUP BY tblMRPO.MRPOID, tblMRPO.Createdtime, tblMRPO.POEditingHours, tblRPO.RPOShopID, tblRPO.RPOID, tblMRPO.Transactiondate,  tblMRPO.supplier_id, tblDefSuppliers.field_name , tblMRPO.Delivery_Date, tblMRPO.po_inv_level, tblRPO.RPOStatus ,   '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name, tblMRPO.MRPOstatus    ";
			text += "  ORDER BY  '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name  , tblRPO.RPOID desc , tblMRPO.Transactiondate";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetAllMRPO(string strCondition = "")
	{
		try
		{
			string expression = Strings.Replace(strCondition, "[MRPO Date]", "TransactionDate", 1, -1, CompareMethod.Text);
			expression = Strings.Replace(expression, "[MRPO status]", "MRPOStatus", 1, -1, CompareMethod.Text);
			expression = Strings.Replace(expression, "supplier_id", "mo.supplier_id", 1, -1, CompareMethod.Text);
			string text = " with cteRunners as ( Select tblMRPO.supplier_id, tblMRPO.MRPOID [MRPO ID], MRPONO [MRPO No], Transactiondate [MRPO Date], po_inv_level [Inv Level], field_name as Supplier,  Lt.LineItem, MRPOStatus [MRPO Status], '' as Process, Total.System_Qty, Total.Shop_Qty, CASE WHEN (MRPOStatus = 'Closed' AND Total.Shop_Qty IS NULL and Total.Final_Qty IS null) THEN Total.System_Qty ELSE  Total.Final_Qty END AS Final_Qty,total.System_Value, total.Shop_Value, CASE WHEN (MRPOStatus = 'Closed' AND Total.Shop_Value IS NULL and Total.Final_Value IS null) THEN Total.System_Value ELSE  Total.Final_Value END AS Final_Value  ,total.ChangeInValue  , row_number () over ( partition by tblMRPO.MRPOID  order by tblMRPO.MRPOID desc  ) as RowN  from tblMRPO inner join tbldefsuppliers   on tblMRPO.supplier_id = tbldefsuppliers.supplier_id  Inner join (select   l.field_name as LineItem, rp.MRPOID from tblrpo rp inner join tblRPODetail rpd on rp.RPOID = rpd.RPOID and rp.RPOShopID = rpd.shop_id  inner join tblProductItem p on rpd.Product_item_id = p.Product_Item_ID inner join tbldefproducts pd  on pd.product_id = p.Product_ID inner join tblDefLineItems l on l.line_item_id = pd.line_item_id inner join tblMRPO mo on mo.MRPOID =  rp.MRPOID where    " + expression + ") Lt on lt.MRPOID = tblMRPO.MRPOID inner join (select mo.MRPOID, sum(rd.po_qty ) as System_Qty,  sum(rd.shop_qty) as Shop_Qty, sum(rd.final_qty ) as Final_Qty,  sum(rd.po_qty * rd.Product_Unit_Price) as System_Value,   sum(rd.shop_qty * rd.Product_Unit_Price) as Shop_Value,  sum(rd.final_qty * rd.Product_Unit_Price) as Final_Value, case when isnull(sum(rd.final_qty),0) = 0 then (case when isnull(sum(rd.shop_qty),0) =0  then sum(rd.po_qty * rd.Product_Unit_Price) -  sum(rd.po_qty * rd.Product_Unit_Price) else sum(rd.po_qty * rd.Product_Unit_Price) - sum(rd.shop_qty * rd.Product_Unit_Price) end)  else sum(rd.po_qty * rd.Product_Unit_Price) - sum(rd.final_qty * rd.Product_Unit_Price) end  as ChangeInValue  from tblMRPO mo inner join tblRPO r on mo.MRPOID = r.MRPOID   inner join tblRPODetail rd on r.RPOID = rd.RPOID and r.RPOShopID = rd.shop_id where " + expression + " group by mo.MRPOID) Total on Total.MrPOID = tblMRPO.MRPOID )  Select   [MRPO ID], [MRPO No],  [MRPO Date],  [Inv Level], Supplier, LineItem, [MRPO Status], Process, '' as ManualClose,   System_Qty, Shop_Qty,Final_Qty, System_Value, Shop_Value, Final_Value, ChangeInValue from cteRunners where RowN = 1 and " + strCondition + " ";
			text += "  ORDER BY  [MRPO Date] desc  ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetDetail(int ShopID, int Product_Item_ID, string strLevelType, DateTime FromDate, DateTime Todate, string strCondition = "", string ShopIDs = "", bool Group = false)
	{
		double num = 1.0;
		try
		{
			string strSql = "SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				num = Conversions.ToDouble(dataRow[0]);
			}
			strSql = " SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)));
			num2 /= num;
			double num3 = Conversions.ToDouble(GetInTransitQty(Product_Item_ID, ShopID));
			strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrItems.Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num4 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
			num4 /= num;
			double num5 = default(double);
			double num6 = default(double);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) != 0) ? true : false)
			{
				strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve  FROM tblDefProductInvLevelNBlock  WHERE  (shop_id = " + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
				num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				num5 /= num;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0)
			{
				strSql = " SELECT     SUM(tblSalesLineItems.qty / case when isnull(packsize,0)=0 then 1 else packsize end) FROM         tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  Where tblSales.shop_id in (" + ShopIDs + ") and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(Todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "' and  tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ";
				num6 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)))) ? Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null))) : 0.0);
			}
			int num7 = 0;
			strSql = "SELECT  ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) AS   Gross_Unit_Price FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Batch_type = 'Purchase') and Shop_ID =" + Conversions.ToString(ShopID) + " )  and (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Shop_ID = " + Conversions.ToString(ShopID);
			double num8;
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null))))
			{
				num8 = 0.0;
			}
			else
			{
				num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				num8 *= num;
			}
			if (num8 == 0.0)
			{
				strSql = "SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM tblRPODetail WHERE  (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ORDER BY RPODetailID DESC";
				num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				if (num8 == 0.0)
				{
					num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ") : ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
				}
			}
			double num9 = ((num2 >= 0.0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? (num5 - (num2 + num3 + num4)) : Math.Ceiling(num5 - (num2 + num3 + num4))))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? (num5 - (num3 + num4)) : Math.Ceiling(num5 - (num3 + num4))))));
			if (num9 < 0.0)
			{
				num9 = 0.0;
			}
			int num10 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? global::Utility.Utility.gintQtyRound : 0);
			strSql = "SELECT     TOP 100 PERCENT 0 AS [PODetailID],tblProductItem.Product_Item_ID AS [Product Item ID], ";
			strSql += " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ";
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,")), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price * "), global::Utility.Utility.gBaseCurrency), " AS [Product Price], 0.0 as [Margin%], "), " CONVERT( NUMERIC(20,"), num10), "),"), num9), ") As [Order Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] , "), " CONVERT( NUMERIC(20,"), num10), "), 0) As [Shop Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "), 0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Shop Value] , "), " CONVERT( NUMERIC(20,"), num10), "), 0) As [Final Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Final Value] , "), " 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Total Shop Qty], 0.0 as [Total Final Qty], 0.0 as [Cost Price],  CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor End  as [Unit Qty],cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],0 AS [Supplier ID] "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,")), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], "), " CONVERT( NUMERIC(20,"), num10), "),"), num9), ") As [Order Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] , "), " CONVERT( NUMERIC(20,"), num10), "), 0) As [Shop Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "), 0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Shop Value] , "), " CONVERT( NUMERIC(20,"), num10), "), 0) As [Final Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Final Value] , "), " 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Total Shop Qty], 0.0 as [Total Final Qty], 0.0 as [Cost Price],  CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor End  as [Unit Qty], cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],0 AS [Supplier ID] "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0) ";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt - isnull([DiscTotal],0)";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) - isnull([DiscTotal],0))";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable RetrieveRecord(int PO_Id, bool group = false, int ShopID = 0)
	{
		try
		{
			string text = " SELECT TOP 100 PERCENT tblValues.RPODetailID [RPODetailID], tblDetail.Product_Item_ID [Product Item ID], tblDetail.ProductCode [Product Code], tblDetail.ProductName [Product Name], tblDetail.ProductSize [Size], tblDetail.Combinition [Color],tblValues.PurchaseUnit [Product Unit],      Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) [Unit Rate],    tblValues.SalesTaxPercent as [Sales Tax], tblValues.[DiscPerc], tblValues.[DiscValue], tblValues.[DiscTotal], CONVERT( NUMERIC(12,2),(0 * (isNull(tblValues.SaleTax / 100, 0)) + 0)) As ProductNRate,tblValues.InvLevel as [Inv Level], tblValues.StoreInv AS [Shop Inv],0 AS [PO Intransit], tblValues.STRIntransit AS [STR Intransit],tblDetail.product_price [Product Price],  0.0 AS [Margin%],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty) [PO Qty],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Amount],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), isnull(tblValues.Shop_qty,0)) [Shop Qty],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.shop_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Shop Amount],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), isnull(tblValues.Final_qty,0)) [Final Qty],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.final_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Final Amount],  tblValues.Product_Sampling as [Sampling], tblValues.Product_Scheme as [Scheme], 0 as FOC , 0.0 as [Total Qty],0.0 as [Total Shop Qty], 0.0 as [Total Final Qty],  0.0 as [Cost Price], 0.0 as [Unit Qty], tblDetail.Manufaturer,tblDetail.Pur_Con_factor AS [Purchase Factor],tblDetail.Other_Code [Supplier Code], tblValues.supplier_id [Supplier ID] ,tblValues.SaleTax as [ST_Amt], isNull(tblValues.Total_ST_Amount,0) as [Total_ST_Amt],isnull(tblValues.Tax_At_Retail_Price,0) As [Tax_At_Retail_Price]  FROM (SELECT dbo.tblProductItem.Product_Item_ID,  ";
			text += "case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS ProductCode,  ";
			text = text + " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,                   dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,              dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor                         FROM          dbo.tblDefProducts Inner JOIN                                               dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID inner JOIN                                               dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id inner JOIN                                               dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id inner JOIN                                               dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN                                               dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id                        WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN                           (SELECT    tblRPODetail.RPODetailID, product_item_id, tblRPODetail.Product_Unit_Price, po_qty, shop_qty, final_qty, supplier_id, tblMRPO.po_inv_level AS [Inv Level],              tblRPODetail.SaleTax, tblRPODetail.Net_Unit_Rate, tblRPODetail.Comments, tblRPODetail.product_retail_price, tblRPODetail.Purchase_factor, isnull(tblRPODetail.Product_Sampling,0) as Product_Sampling, isnull(tblRPODetail.Product_Scheme,0) as Product_Scheme,isnull(tblRPODetail.Total_ST_Amount,0) as Total_ST_Amount,isnull(tblRPODetail.Tax_At_Retail_Price,0) As Tax_At_Retail_Price            ,Purchase_Unit [PurchaseUnit],isnull(tblRPODetail.DiscPercent,0) as [DiscPerc], isnull(tblRPODetail.DiscValue,0) as [DiscValue], isnull(tblRPODetail.DiscTotal,0) as [DiscTotal], isnull(tblRPODetail.SalesTaxPercent,0) as SalesTaxPercent              ,StoreInv,STRIntransit,InvLevel,POIntransit FROM tblRPO inner join tblRPODetail on tblRPO.RPOID = tblRPODetail.RPOID and tblRPO.RPOShopID = tblRPODetail.shop_id inner join tblMRPO on tblMRPO.MRPOID = tblrpo.MRPOID      WHERE  (tblRPO.RPOID = " + Conversions.ToString(PO_Id) + ") and tblRPO.RPOShopID = " + Conversions.ToString(ShopID) + ") tblValues ON              tblDetail.Product_Item_ID = tblValues.product_item_id  ORDER BY  tblValues.RPODetailID ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
			dataTable.Columns["Total Qty"].Expression = "isnull([PO Qty],0) + (isnull(FOC,0) / isnull([Purchase Factor],1))";
			dataTable.Columns["Total Shop Qty"].Expression = "isnull([Shop Qty],0) + (isnull(FOC,0) / isnull([Purchase Factor],1))";
			dataTable.Columns["Total Final Qty"].Expression = "isnull([Final Qty],0) + (isnull(FOC,0) / isnull([Purchase Factor],1))";
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif([Unit Qty] = 0, 1, isnull([Unit Qty],1))";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "(isnull([PO Qty],0) * isnull([Unit Rate],0)) + Total_ST_Amt -  isnull([DiscTotal],0)";
				dataTable.Columns["Shop Amount"].Expression = "(isnull([Shop Qty],0) * isnull([Unit Rate],0)) + Total_ST_Amt -  isnull([DiscTotal],0)";
				dataTable.Columns["Final Amount"].Expression = "(isnull([Final Qty],0) * isnull([Unit Rate],0)) + Total_ST_Amt -  isnull([DiscTotal],0)";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "(isnull([PO Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0))";
				dataTable.Columns["Shop Amount"].Expression = "(isnull([Shop Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0))";
				dataTable.Columns["Final Amount"].Expression = "(isnull([Final Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0))";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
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

	public object GetInTransitQty(int Product_Item_ID, int Shop_ID = 0)
	{
		double num3 = default(double);
		object result;
		try
		{
			string commandText = "SELECT   isnull(SUM(tblPurchaseOrderDetail.po_qty),0) AS OrderQty, tblPurchaseOrders.po_type  FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id   WHERE     (tblPurchaseOrders.status = '1') And (tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shop_ID) + ")    AND (tblPurchaseOrderDetail.product_item_id = " + Conversions.ToString(Product_Item_ID) + ")    GROUP BY tblPurchaseOrderDetail.product_item_id ,tblPurchaseOrders.po_type";
			double num = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "  SELECT   isnull(SUM(tblProductionInventory.transfer_quantity/isnull(purchase_factor,1)),0) AS ReceivedQty  FROM      tblProductionInventory  WHERE     (Batch_No IN   (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No     FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id  and  tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id      INNER JOIN tblPurchaseOrders ON  tblSupplierInvoice.po_id = tblPurchaseOrders.po_id AND tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id      AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")   UNION   SELECT     batch_no   FROM         tblSupplierInvoice   INNER JOIN          tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id      AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")))  AND (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")   AND shop_id=" + Conversions.ToString(Shop_ID) + "     GROUP BY Product_Item_ID   ";
			double num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			num3 = num - num2;
			if (num3 < 0.0)
			{
				num3 = 0.0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			result = num3;
		}
		return result;
	}

	public static double GetMRPONo()
	{
		bool flag = false;
		try
		{
			flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			string commandText = "Select (isNull(max(MRPONO), 0) + 1) As NextPoNo from tblMRPO ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	public DataTable GetInvforAllShops(string strLevelType, string strSelectedShopIDs, string strMinusShopIDs = "", string Rounding = "U")
	{
		try
		{
			string text;
			string text2;
			string text3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Rounding, "D", TextCompare: true) == 0)
			{
				text = "Floor(CONVERT(numeric(12,4),";
				text2 = ")";
				text3 = ")";
			}
			else
			{
				text = "";
				text2 = "";
				text3 = "";
			}
			string text4 = "SELECT     Product_Item_ID, SUM(isnull(InvLevels,0)) AS iL, case when (SUM(isnull(Qty,0)) < 0) then 0 else SUM(isnull(Qty,0)) end AS SInv  FROM         (SELECT     ISNULL(SUM(invLevel.inv_leve), 0) AS InvLevels, case when(ISNULL(SUM(sh.quantity), 0) < 0) then 0 else ISNULL(SUM(sh.quantity), 0) end    AS Qty, sh.Product_Item_ID, sh.shop_id, (CASE WHEN (isnull(SUM(invLevel.inv_leve),   0) - isNull(SUM(quantity/ CASE WHEN isnull(pur_con_factor,0) = 0 THEN 1 ELSE pur_con_factor END), 0) <= 0) THEN isnull(SUM(invLevel.inv_leve), 0) ELSE isNull(SUM(quantity/CASE WHEN isnull(pur_con_factor,0) = 0 THEN 1 ELSE pur_con_factor END), 0) END)    + (SUM(isnull(STInTrans.StrQty, 0))) ";
			text4 += " AS ShopInv ";
			text4 = text4 + " FROM          tblShopProductInventory AS sh INNER JOIN   tblProductItem ON sh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  (SELECT     CEILING(SUM(ISNULL(" + strLevelType + " , 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END)) AS inv_leve, IB.Product_Item_ID, shop_id  FROM          tblDefProductInvLevelNBlock IB  INNER JOIN tblProductItem ON IB.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  GROUP BY IB.Product_Item_ID, shop_id) AS invLevel ON sh.shop_id = invLevel.shop_id AND   sh.Product_Item_ID = invLevel.Product_Item_ID LEFT OUTER JOIN  (SELECT     SUM(ISNULL(tblStrItems.dispatch_quantity, 0) / CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END) AS StrQty, tblStrItems.Product_Item_ID,  tblStrs.receive_shop_id  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id   INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrs.receive_shop_id IN (" + strSelectedShopIDs + "))  GROUP BY tblStrItems.Product_Item_ID,  tblStrs.receive_shop_id) AS STInTrans ON STInTrans.Product_Item_ID = sh.Product_Item_ID and STInTrans.receive_shop_id = sh.shop_id";
			text4 = text4 + "   WHERE      (sh.shop_id IN (" + strSelectedShopIDs + "))   GROUP BY sh.shop_id, sh.Product_Item_ID) AS a  GROUP BY Product_Item_ID ORDER BY Product_Item_ID ";
			if (Strings.Len(strMinusShopIDs) > 0)
			{
				text4 = "Select M.Product_item_id, isnull(M.iL,0) as iL, " + text + "  case when (ISNULL(M.Sinv, 0) < 0) then 0 else ISNULL(M.Sinv, 0) end " + text2 + " + case when (ISNULL(W.WHQty, 0) < 0) then 0 else ISNULL(W.WHQty, 0) end " + text3 + " as SInv from  (SELECT     Product_Item_ID, SUM(InvLevels) AS iL, SUM(ShopInv) AS SInv  FROM         (SELECT     SUM(ISNULL(invLevel.inv_leve, 0)) AS InvLevels, case when(ISNULL(SUM(sh.quantity), 0) < 0) then 0 else ISNULL(SUM(sh.quantity), 0) end    AS Qty, sh.Product_Item_ID, sh.shop_id, (CASE WHEN (isnull(SUM(invLevel.inv_leve), 0) - isNull(SUM(case when(quantity<0) then 0 else quantity end / CASE WHEN isnull(pur_con_factor, 0) = 0 THEN 1 ELSE pur_con_factor END), 0)   <= 0) THEN isnull(SUM(invLevel.inv_leve), 0) ELSE isNull(SUM(case when(quantity<0) then 0 else quantity end / CASE WHEN isnull(pur_con_factor, 0) = 0 THEN 1 ELSE pur_con_factor END), 0)   END) + SUM(ISNULL(STInTrans.StrQty, 0))   AS ShopInv  FROM          tblShopProductInventory AS sh INNER JOIN  tblProductItem ON sh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  (SELECT     CEILING(SUM(ISNULL(" + strLevelType + ", 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END)) AS inv_leve, IB.Product_Item_ID, shop_id  FROM          tblDefProductInvLevelNBlock IB  INNER JOIN tblProductItem ON IB.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  GROUP BY IB.Product_Item_ID, shop_id) AS invLevel ON sh.shop_id = invLevel.shop_id AND   sh.Product_Item_ID = invLevel.Product_Item_ID LEFT OUTER JOIN  (SELECT     SUM(ISNULL(tblStrItems.dispatch_quantity, 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END) AS StrQty, tblStrItems.Product_Item_ID, tblStrs.receive_shop_id  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id  INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrs.receive_shop_id IN (" + strSelectedShopIDs + "))  GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) AS STInTrans ON STInTrans.Product_Item_ID = sh.Product_Item_ID AND   STInTrans.receive_shop_id = sh.shop_id  WHERE      (sh.shop_id IN (" + strSelectedShopIDs + "))  GROUP BY sh.shop_id, sh.Product_Item_ID) AS a  GROUP BY Product_Item_ID) M  left outer join   (SELECT     Wsh.Product_Item_ID, ISNULL(Wsh.quantity, 0) / CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END AS WHQty  FROM          tblShopProductInventory AS Wsh INNER JOIN  tblProductItem ON Wsh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (Wsh.shop_id IN (" + strMinusShopIDs + "))) W on M.Product_Item_ID = W.Product_Item_ID  order by m.Product_Item_ID ";
			}
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text4);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetStoreInventory(int ShopID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(quantity), 0) AS Qty,Product_Item_ID FROM  tblShopProductInventory  WHERE  (shop_id = " + Conversions.ToString(ShopID) + ") Group by Product_Item_ID order by Product_Item_ID ";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetStoreInventorySession(int ShopID, string SessionID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(tblShopProductInventory.quantity), 0) AS Qty,Product_Item_ID FROM  tblShopProductInventory  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + SessionID + "  )) and shopid=" + Conversions.ToString(ShopID) + ") s on s.productitemid=tblShopProductInventory.product_item_id\tand\ts.shopid=tblShopProductInventory.shop_id  WHERE  (tblShopProductInventory.shop_id = " + Conversions.ToString(ShopID) + ")  Group by tblShopProductInventory.Product_Item_ID order by tblShopProductInventory.Product_Item_ID ";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductInformation(bool Group)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID], tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text += " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ";
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				gintQtyRound = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], ", " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level], CONVERT( NUMERIC(12,"), Conversions.ToString(gintQtyRound)), "),0) As [Shop Inv], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [STR Intransit], tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [Order Qty], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As [Amount], "), " CONVERT( NUMERIC(20,"), Conversions.ToString(gintQtyRound)), "), 0) As [Shop Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(gintQtyRound == 0, 1, gintQtyRound)), "), 0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),0) As [Shop Value] , "), " CONVERT( NUMERIC(20,"), gintQtyRound), "), 0) As [Final Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(gintQtyRound == 0, 1, gintQtyRound)), "),0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),0) As [Final Value] , "), " 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments, cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID] "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE     (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				gintQtyRound2 = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level], CONVERT( NUMERIC(12,"), Conversions.ToString(gintQtyRound2)), "),0) As [Shop Inv], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "),0) As [Order Qty], CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),0) As [Amount], "), " CONVERT( NUMERIC(20,"), Conversions.ToString(gintQtyRound2)), "), 0) As [Shop Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(gintQtyRound2 == 0, 1, gintQtyRound2)), "), 0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),0) As [Shop Value] , "), " CONVERT( NUMERIC(20,"), gintQtyRound2), "), 0) As [Final Qty], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(gintQtyRound2 == 0, 1, gintQtyRound2)), "),0) * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),0) As [Final Value] , "), " 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, CONVERT( NUMERIC(12,"), global::Utility.Utility.gintQtyRound), "),0) as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty],'' AS Comments, "), " cboProductGender.field_name as Manufaturer, CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID] "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE     (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public DataTable GetProductInformationSession(bool Group, string sessionIds)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID], tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text += " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ";
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				gintQtyRound = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), s.cost) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit], tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments, cboProductGender.field_name as Manufaturer,  CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join (select distinct productitemid, shopid, max(isnull(CostPrice,0)) as Cost from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) group by productitemid, shopid) s  on s.productitemid=tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				gintQtyRound2 = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),s.cost) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax , 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],   CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound2) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty] , '' AS Comments,  cboProductGender.field_name as Manufaturer, CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join (select distinct productitemid, shopid, max(isnull(CostPrice,0)) as Cost from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) group by productitemid, shopid) s  on s.productitemid=tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public DataTable GetSTRIntQTY(int ShopID)
	{
		try
		{
			string strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty,tblStrItems.product_item_id FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') and  tblStrs.receive_shop_id =  " + Conversions.ToString(ShopID) + " Group by tblStrItems.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSTRIntQTYSession(int ShopID, string sessionIds)
	{
		try
		{
			string strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty,tblStrItems.product_item_id FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid=" + Conversions.ToString(ShopID) + ") s on s.productitemid=tblStrItems.product_item_id\tand\ts.shopid=tblStrs.receive_shop_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited')  and  tblStrs.receive_shop_id =  " + Conversions.ToString(ShopID) + " Group by tblStrItems.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetInventoryLevel(string strLevelType, int Shopid)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve,product_item_id  FROM tblDefProductInvLevelNBlock  WHERE  (shop_id = " + Conversions.ToString(Shopid) + ") Group by product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetInventoryLevelSession(string strLevelType, int Shopid, string sessionID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve,product_item_id  FROM tblDefProductInvLevelNBlock  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionID + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s on s.productitemid=tblDefProductInvLevelNBlock.product_item_id\tand\ts.shopid=tblDefProductInvLevelNBlock.shop_id  WHERE  (shop_id = " + Conversions.ToString(Shopid) + ")  Group by product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSaleQty(string WhereString, string Shopids, DateTime fromdate, DateTime todate, Day WeekDay, bool IsAvgSale, double IncreaseAvg)
	{
		try
		{
			string strSql;
			if (!IsAvgSale)
			{
				strSql = " SELECT      Sum(tblSalesLineItems.qty),tblDefProductPrice.product_item_id  FROM         tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE " + WhereString + " and (tblDefProducts.status = 1)  And tblSales.shop_id in (" + Shopids + ") and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(fromdate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "'  Group by tblDefProductPrice.product_item_id ";
			}
			else
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT AVG(QTY)", Interaction.IIf(IncreaseAvg != 0.0, " +  (Avg(qty) * " + Conversions.ToString(IncreaseAvg / 100.0) + ")", "")), " , Product_Item_ID FROM ("), " SELECT   Sum(tblSalesLineItems.qty ) as Qty ,tblDefProductPrice.product_item_id , CONVERT(DATETIME, CONVERT(VARCHAR , LEFT(SALE_dATE,11),102),102) AS DATE "), " FROM         tblSalesLineItems INNER JOIN "), " tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN "), " tblDefProducts INNER JOIN "), " tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON  "), " tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID "), " WHERE "), WhereString), " and (tblDefProducts.status = 1) "), " And tblSales.shop_id in ("), Shopids), ") and sale_date Between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(fromdate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "' "));
				if (WeekDay != Day.Default)
				{
					strSql = strSql + " and datename(dw, sale_date) =  '" + WeekDay.ToString() + "'";
				}
				strSql += " Group by tblDefProductPrice.product_item_id , CONVERT(DATETIME, CONVERT(VARCHAR , LEFT(SALE_dATE,11),102),102))a   group by Product_Item_ID ";
			}
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAvgSalesBaseQty(string WhereString, double SaleDays, DateTime todate, double InvDays)
	{
		try
		{
			string strSql = " SELECT      (Sum(tblSalesLineItems.qty)/" + Conversions.ToString(SaleDays) + ") * " + Conversions.ToString(InvDays) + ",tblDefProductPrice.product_item_id  FROM         tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE " + WhereString + " and (tblDefProducts.status = 1)  and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date.AddDays(SaleDays * -1.0)) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date.AddDays(-1.0)) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "'  Group by tblDefProductPrice.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetWeightedProductPrice(int ShopId)
	{
		try
		{
			string strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0)) else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor) end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + ") POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID ") : (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0) /Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + ") POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetWeightedProductPriceSession(int ShopId, string sessionId)
	{
		try
		{
			string strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0)) else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor) end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id  Inner join tblsessiondetail on tblsessiondetail.productitemid=pod.product_item_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ") group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  Inner join tblsessiondetail on tblsessiondetail.productitemid=PD.product_item_id   where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ")) POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblproductitem.product_item_id") : (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0) /Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase'  \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'   GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id Inner join tblsessiondetail on tblsessiondetail.productitemid=pod.product_item_id  where PO.Shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ") group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id Inner join tblsessiondetail on tblsessiondetail.productitemid=PD.product_item_id   where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ")) POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblproductitem.product_item_id"));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOInterQty(int Shopid)
	{
		try
		{
			string strSql = " SELECT     a.OrderQty - isnull(b.ReceivedQty,0)  AS IntrQty, a.product_item_id   FROM         (SELECT     ISNULL(SUM(tblPurchaseOrderDetail.po_qty), 0) AS OrderQty, tblPurchaseOrderDetail.product_item_id      FROM          tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id AND   tblPurchaseOrders.Shop_ID = tblPurchaseOrderDetail.Shop_ID and    tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType  WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")     GROUP BY tblPurchaseOrderDetail.product_item_id) AS a left outer JOIN     (SELECT     ISNULL(SUM(transfer_quantity/isnull(purchase_factor,1)), 0) AS ReceivedQty, Product_Item_ID     FROM          tblProductionInventory      WHERE      (Batch_No IN      (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id and    tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id  INNER JOIN   tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id       AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")      UNION   SELECT     tblSupplierInvoice.batch_no   FROM         tblSupplierInvoice INNER JOIN         tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id AND     tblPurchaseOrders.UserType = tblSupplierInvoice.UserType  WHERE     (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")))      AND shop_id=" + Conversions.ToString(Shopid) + "    GROUP BY Product_Item_ID) AS b ON a.product_item_id = b.Product_Item_ID   ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOInterQtySession(int Shopid, string sessionId)
	{
		try
		{
			string strSql = " SELECT     a.OrderQty - isnull(b.ReceivedQty,0)  AS IntrQty, a.product_item_id   FROM         (SELECT     ISNULL(SUM(tblPurchaseOrderDetail.po_qty), 0) AS OrderQty, tblPurchaseOrderDetail.product_item_id      FROM          tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id AND   tblPurchaseOrders.Shop_ID = tblPurchaseOrderDetail.Shop_ID and    tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s    on s.productitemid=tblPurchaseOrderDetail.product_item_id\tand\ts.shopid=tblPurchaseOrders.shop_id   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")    GROUP BY tblPurchaseOrderDetail.product_item_id) AS a left outer JOIN     (SELECT     ISNULL(SUM(transfer_quantity/isnull(purchase_factor,1)), 0) AS ReceivedQty, Product_Item_ID    FROM          tblProductionInventory     inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in(" + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s     on s.productitemid=tblproductioninventory.product_item_id\tand\ts.shopid=tblproductioninventory.shop_id       WHERE      (Batch_No IN      (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id and    tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id  INNER JOIN   tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id       AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")      UNION   SELECT     tblSupplierInvoice.batch_no   FROM         tblSupplierInvoice INNER JOIN         tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id AND     tblPurchaseOrders.UserType = tblSupplierInvoice.UserType  WHERE     (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")))      AND shop_id=" + Conversions.ToString(Shopid) + "   GROUP BY Product_Item_ID) AS b ON a.product_item_id = b.Product_Item_ID   ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataTable GetSpecialorderdetail(string strCondition = "", double shopid = 0.0, double orderid = 0.0)
	{
		try
		{
			string selectCommandText = default(string);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "masterSpecialorder", TextCompare: true) == 0)
			{
				selectCommandText = "select CONVERT(DATETIME , order_date) AS order_date,CONVERT(DATETIME , delivery_date) as delivery_date from tblSalesAdvanceOrders WHERE shop_id= " + Conversions.ToString(shopid) + "  AND sale_id =" + Conversions.ToString(orderid);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "detailSpecialorder", TextCompare: true) == 0)
			{
				selectCommandText = "  SELECT    0 AS [PODetailID], tblSalesLineItemsAdvanceOrders.Product_Item_Id AS [Product Item ID], tdp.Product_number + '-' + tds.field_code + '-' + tdc.field_code AS [Product Code],  tdp.item_name AS [Product Name], tds.field_name AS Size, tdc.field_name AS Color, ISNULL(cdt.field_name, N'Pcs') AS [Product Unit], tblSalesLineItemsAdvanceOrders.avg_Cost AS [Unit Rate],  ISNULL(tdp.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], CONVERT(NUMERIC(12, 2), tblSalesLineItemsAdvanceOrders.avg_Cost * ISNULL(tdp.Sale_Tax / 100, 0)  + tblSalesLineItemsAdvanceOrders.avg_Cost) AS ProductNRate,  CONVERT(NUMERIC(12, 1), 0) AS [Inv Level],CONVERT(NUMERIC(12, 1), 0) AS [Shop Inv], CONVERT(NUMERIC(20, 1), 0) AS [PO Intransit], CONVERT(NUMERIC(20, 1), 0) AS [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT(NUMERIC(12, 1),tblSalesLineItemsAdvanceOrders.qty) AS [Order Qty] ,(tblSalesLineItemsAdvanceOrders.qty*tblSalesLineItemsAdvanceOrders.avg_Cost) As [Amount] ,0 as [Sampling] , 0 as [Scheme] , 0 as FOC,  CONVERT(NUMERIC(12, 1),tblSalesLineItemsAdvanceOrders.qty)  as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name AS Manufaturer,  CASE tdp.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tdp.Pur_Con_factor END AS [Purchase Factor],   ISNULL(tdp.Other_Code, 0) AS [Supplier Code],0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tdp.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblSalesLineItemsAdvanceOrders INNER JOIN        tblProductItem AS tpi ON tblSalesLineItemsAdvanceOrders.Product_Item_Id = tpi.Product_Item_ID LEFT OUTER JOIN        tblDefProducts AS tdp ON tpi.Product_ID = tdp.product_id LEFT OUTER JOIN        tblDefSizes AS tds ON tpi.Size_ID = tds.size_id LEFT OUTER JOIN        tblDefCombinitions AS tdc ON tpi.Combinition_id = tdc.combinition_id LEFT OUTER JOIN        cboDiscountTypes AS cdt ON tdp.Pur_Con_Unit = cdt.discount_type_id LEFT OUTER JOIN  \t  tblDefProductPrice ON tpi.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN  \t  cboProductGender ON tdp.Gender = cboProductGender.Product_Gender_ID   WHERE     (tblSalesLineItemsAdvanceOrders.shop_id = " + Conversions.ToString(shopid) + ") AND (tblSalesLineItemsAdvanceOrders.sale_id = " + Conversions.ToString(orderid) + ") and tblDefProductPrice.end_date is null ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "detailSpecialorder", TextCompare: true) == 0)
			{
				dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
				dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif([Unit Qty] = 0, 1, isnull([Unit Qty],1))";
				dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
					{
						dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
					}
					else
					{
						dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0)";
				}
				else
				{
					dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
				}
				dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			}
			return dataTable;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool IsBlockedforPO(int ProductItemID)
	{
		try
		{
			string selectCommandText = "SELECT Product_Item_Id FROM tblProductsBlockedforPO WHERE Product_Item_Id IN ( " + Conversions.ToString(ProductItemID) + " )";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("BlockedForPO");
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetProductsOfSupplier(int SuppID)
	{
		try
		{
			string strSql = "SELECT     tblProductItem.Product_Item_ID AS [Product Item ID]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblRegionWiseDefltSupp ON tblProductItem.Product_Item_ID = tblRegionWiseDefltSupp.PrdItemID  where tblRegionWiseDefltSupp.supplierID = " + Conversions.ToString(SuppID) + "";
			return new DALReports().GetDataTable(strSql);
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

	public DataTable ApplyVendorCost(DataTable dt)
	{
		checked
		{
			try
			{
				if (dt.Rows.Count <= 0)
				{
					return dt;
				}
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				string strSql = "Select ProductItemID, VendorCost * CASE Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE Pur_Con_factor End VendorCost,   isnull(DiscountPercentage,0) DiscountPercentage, isnull(Discount,0) Discount, isnull(PurchasQty,0) PurchasQty, isnull(FOC,0) FOC from tblVendorCost C inner join tblproductitem p on c.ProductItemID = p.Product_item_id  inner join tbldefproducts pr on p.product_id = pr.product_id ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num4 = dt.Rows.Count - 1;
					int num5 = 0;
					while (true)
					{
						int num6 = num5;
						int num7 = num4;
						if (num6 > num7)
						{
							break;
						}
						DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID = ", dt.Rows[num5]["Product Item ID"])));
						if (array.Length != 0)
						{
							DataRow dataRow = array[0];
							if (dataRow != null)
							{
								dt.Rows[num5]["Unit Rate"] = RuntimeHelpers.GetObjectValue(dataRow["VendorCost"]);
								dt.Rows[num5]["DiscPerc"] = RuntimeHelpers.GetObjectValue(dataRow["DiscountPercentage"]);
								dt.Rows[num5]["DiscValue"] = RuntimeHelpers.GetObjectValue(dataRow["Discount"]);
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["PurchasQty"])) > 0.0)
								{
									dt.Rows[num5]["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"]) }, null, null, null), TextCompare: true), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"])), dataRow["FOC"]);
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Foc"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["FOC"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["Scheme"], dt.Rows[num5]["Sampling"]);
								}
								num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["DiscValue"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Unit Rate"], dt.Rows[num5]["DiscPerc"]), 100)));
								num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dt.Rows[num5]["Unit Rate"], num));
								num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dt.Rows[num5]["Unit Rate"], num2), dt.Rows[num5]["Order Qty"]));
								dt.Rows[num5]["DiscTotal"] = num3;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Total Qty"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["Order Qty"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dt.Rows[num5]["FOC"], dt.Rows[num5]["Purchase Factor"]));
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Unit Qty"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Total Qty"], dt.Rows[num5]["Purchase Factor"]);
								}
							}
						}
						num5++;
					}
				}
				return dt;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataRow GetVendorCostInfo(int ItemID, double OrderQty)
	{
		string strSql = "Select ProductItemID, VendorCost * CASE Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE Pur_Con_factor End VendorCost,  isnull(DiscountPercentage,0) DiscountPercentage, isnull(Discount,0) Discount, isnull(PurchasQty,0) PurchasQty, isnull(FOC,0) FOC from tblVendorCost C inner join tblproductitem p on c.ProductItemID = p.Product_item_id  inner join tbldefproducts pr on p.product_id = pr.product_id  where ProductItemID = " + Conversions.ToString(ItemID);
		DataRow dataRow = new DALReports().ReturnDataRow(strSql);
		if (dataRow != null)
		{
			return dataRow;
		}
		DataRow result = default(DataRow);
		return result;
	}

	public string GetRPOStatus(int POID, int shop_id)
	{
		try
		{
			string strSql = "SELECT RPOStatus FROM tblRPO WHERE RPOID = " + Conversions.ToString(POID) + " and RPOShopID = " + Conversions.ToString(shop_id) + " ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return dataRow[0].ToString();
			}
			return string.Empty;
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

	public bool ManualUpdate_MRPOStatus(RPO objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "SELECT STUFF((SELECT ',' + convert(nvarchar(500),[RPOShopID]) FROM tblRPO where MRPOID = " + Conversions.ToString(objPO.mrpo_id) + " FOR XML PATH('')),1,1,'') as [ShopID]";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
			string shopIDList = default(string);
			if (dataRow != null)
			{
				shopIDList = dataRow[0].ToString();
			}
			strSql = "UPDATE tblMRPO SET    MRPOStatus= 'Closed'    Where MRPOID = " + Conversions.ToString(objPO.mrpo_id) + " ";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "UPDATE";
			objPO.ActivityLog.TableName = "tblMRPO";
			objPO.ActivityLog.SQL = strSql;
			objPO.ActivityLog.ShopIDList = shopIDList;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			objPO.ActivityLog.FormAction = "Update";
			objPO.ActivityLog.RefType = "MRPO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.mrpo_id);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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
}
