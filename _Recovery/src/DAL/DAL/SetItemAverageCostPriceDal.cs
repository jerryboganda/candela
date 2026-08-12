using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SetItemAverageCostPriceDal
{
	[DebuggerNonUserCode]
	public SetItemAverageCostPriceDal()
	{
	}

	public bool IsValidateForSave(AverageCostPriceList objSetItemAverageCostPrice)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetItemAverageCostPrice"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(AverageCostPriceList objSetItemAverageCostPrice)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(AverageCostPriceList objSetItemAverageCostPrice)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetItemAverageCostPrice"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(AverageCostPriceList objSetItemAverageCostPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "";
				try
				{
					text = "if not exists (select * from sys.tables o where o.type in ('U') and o.object_id = object_ID(N'tblCostTempUpdate') )  begin  CREATE TABLE [dbo].[tblCostTempUpdate]([PkId] [int] IDENTITY(1,1) NOT NULL,\t[ProductItemID] [int] NULL,  [Rate] [numeric](18, 4) NULL,CONSTRAINT [PK_tblCostTempUpdate] PRIMARY KEY CLUSTERED ([PkId] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF,  IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY]  End Else Begin Truncate table tblCostTempUpdate End";
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					string text2 = "Insert into tblCostTempUpdate (ProductItemID, Rate )";
					text2 += " SELECT     Production.Product_Item_ID ,  Production.Rate   FROM         dbo.tblProductItem INNER JOIN    (select distinct CalculatedCostPrice.product_item_id, Isnull(Cost ,0) as Rate   from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,         dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost    FROM dbo.tblSupplierInvoice INNER JOIN   dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and   dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date),    tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON    dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id     Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv     on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and  latestinv.InvDate=   DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and    tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost) as CostQuery )    as CalculatedCostPrice)  AS Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID AND   dbo.tblProductItem.Avg_Cost_Price <> Production.Rate ";
					string commandText2 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					string strSql = "select  'update tblProductItem set Avg_Cost_Price = ' + convert(nvarchar(100), s.Rate) + '  where Product_Item_ID = ' + convert(nvarchar(100),s.ProductItemID) + '' from tblCostTempUpdate s; ";
					DataTable dataTable = new DALReports().GetDataTable(strSql, sqlTransaction);
					text2 = "UPDATE tblProductItem SET  tblProductItem.Avg_Cost_Price = ISNULL(Rate, 0) FROM tblProductItem, (  SELECT     Production.Product_Item_ID ,  Production.Rate   FROM         dbo.tblProductItem INNER JOIN    (select distinct CalculatedCostPrice.product_item_id, Isnull(Cost ,0) as Rate   from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,         dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost    FROM dbo.tblSupplierInvoice INNER JOIN   dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and  dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date),    tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id     Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv     on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and  latestinv.InvDate=   DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and    tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost) as CostQuery )    as CalculatedCostPrice)  AS Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID AND   dbo.tblProductItem.Avg_Cost_Price <> Production.Rate  ) As tblAvgRate  WHERE tblProductItem.Product_Item_ID = tblAvgRate.Product_Item_ID and tblProductItem.Avg_Cost_Price <> tblAvgRate.Rate  ";
					string commandText3 = text2;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
					objSetItemAverageCostPrice.ActivityLog.SQLType = "UPDATE";
					objSetItemAverageCostPrice.ActivityLog.TableName = "tblProductItem";
					objSetItemAverageCostPrice.ActivityLog.SQL = text2;
					objSetItemAverageCostPrice.ActivityLog.ShopID = -1;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						int num = dataTable.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								objSetItemAverageCostPrice.ActivityLog.SQL = dataTable.Rows[num2][0].ToString();
								UtilityDAL.BuildSQLLog(objSetItemAverageCostPrice.ActivityLog, sqlTransaction);
								num2++;
								continue;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				objSetItemAverageCostPrice.ActivityLog.FormAction = "Update";
				objSetItemAverageCostPrice.ActivityLog.LogRef = "All Products";
				objSetItemAverageCostPrice.ActivityLog.RefType = "Set Average Cost";
				UtilityDAL.BuildActivityLog(objSetItemAverageCostPrice.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
			}
			catch (SqlException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SqlException ex4 = ex3;
				sqlTransaction.Rollback();
				throw ex4;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Deleted(AverageCostPriceList objSetItemAverageCostPrice)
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
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			string selectCommandText = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: true) == 0))) ? "SELECT     Production.Product_Item_ID AS [Item Id],  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS [Product Code],   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_name AS Size, dbo.tblDefCombinitions.field_name AS Combination,   tblProductItem.[Avg_Cost_Price ] AS [C Avg Cost], Production.Rate AS [N Avg Cost]  FROM         dbo.tblProductItem INNER JOIN  (select distinct CalculatedCostPrice.product_item_id, Isnull(Cost ,0) as Rate from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,       dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost    FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and  latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost) as CostQuery ) as CalculatedCostPrice)  AS Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID AND   dbo.tblProductItem.Avg_Cost_Price <> Production.Rate INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id " : "SELECT     Production.Product_Item_ID AS [Item Id],  dbo.tblDefProducts.Product_number  [Product Code],   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_name AS Size, dbo.tblDefCombinitions.field_name AS Combination,   tblProductItem.[Avg_Cost_Price ] AS [C Avg Cost], Production.Rate AS [N Avg Cost]  FROM         dbo.tblProductItem INNER JOIN  (select distinct CalculatedCostPrice.product_item_id, Isnull(Cost ,0) as Rate from (  select * from(   SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,       dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Cost    FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id   inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id  Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and  latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <=getdate()   GROUP BY dbo.tblProductionInventory.Product_Item_ID  , dbo.tblProductionInventory.WeightedAvgCost) as CostQuery ) as CalculatedCostPrice)  AS Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID AND   dbo.tblProductItem.Avg_Cost_Price <> Production.Rate INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id ");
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

	public void UpdateCAvgCostPrice(AverageCostPriceList objSetItemAverageCostPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "update dbo.tblProductionInventory set  WeightedAvgCost = b.Avg_cost_price  from tblProductItem as b  where(dbo.tblProductionInventory.Product_item_id = b.Product_item_id)";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objSetItemAverageCostPrice.ActivityLog.FormAction = "Update";
			objSetItemAverageCostPrice.ActivityLog.LogRef = "All Products";
			objSetItemAverageCostPrice.ActivityLog.RefType = "Set Average Cost";
			UtilityDAL.BuildActivityLog(objSetItemAverageCostPrice.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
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
