using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class PoTemplateDal
{
	[DebuggerNonUserCode]
	public PoTemplateDal()
	{
	}

	public DataTable GetRecords(string Criteria)
	{
		List<PoTemplate> list = new List<PoTemplate>();
		try
		{
			string empty = string.Empty;
			empty = "SELECT     isnull(tblGRNTemplate.GrnTemplateId,0) as GrnTemplateId, tblProductItem.Product_Item_Id as ProductItemId,tblDefProducts.Product_code as ProductCode,tblDefProducts.item_name as ProductName, tblDefCombinitions.field_name as Color, tblDefSizes.field_name as Size, isnull(tblGRNTemplate.CurrentRetailPrice, tblDefProductPrice.Product_Price) as CurrentRetailPrice, isnull(tblGRNTemplate.Qty,0) as Qty, isnull(tblGRNTemplate.Foc,0) as Foc, 0.0000 as TotalQty,  Isnull(tblGRNTemplate.MRP,0) as MRP, isnull(tblGRNTemplate.TP,0) as TP,0.0000 as Amount, isnull(tblGRNTemplate.DiscPercent,0) as DiscPercent, isnull(tblGRNTemplate.TOffer,0) as TOffer,0.0000 as DiscAmt,0.0000 as AmtAfterDisc, isnull(tblGRNTemplate.GstPercentTP,0) as GstPercentTP, 0.0000 as GstTpAmt,  Isnull(tblGRNTemplate.GstPercentMRP,0) as GstPercentMRP, 0.0000 as GstMrpAmt, Isnull(tblGRNTemplate.GstSuggested,0) as GstSuggested, 0.0000 as AmtAfterGst, IsNull(tblGRNTemplate.SecondDiscPercent,0) as SecondDiscPercent, isnull(tblGRNTemplate.SecondTOffer,0) as SecondTOffer, 0.0000 as SecondDiscAmt, 0.0000 as AmtAfterSecondDisc, IsNull(tblGRNTemplate.FocGstPercent,0) as FocGstPercent, 0.0000 as FocGstTpAmt ,0.0000 as FocGstMrpAmt, Isnull(tblGRNTemplate.FocGstSuggested,0) as FocGstSuggested, 0.0000 as FocGstAmt, 0.0000 as Net, 0.0000 as NetCost, tblGRNTemplate.TemplateDate, tblGRNTemplate.Active  FROM         tblDefProductPrice INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID LEFT OUTER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN (select * from tblGRNTemplate where active='True') as tblGRNTemplate ON tblProductItem.Product_Item_ID = tblGRNTemplate.ProductItemId  where tblDefProductPrice.End_date Is Null ";
			empty = Conversions.ToString(Interaction.IIf(Criteria.ToString().Trim().Length > 0, empty + " and " + Criteria, empty));
			empty += " order by tblDefProducts.sort_order, tblDefProducts.product_code, tblDefProducts.item_name, tblDefCombinitions.sort_order,tblDefCombinitions.field_name, tblDefSizes.sort_order,tblDefSizes.field_name";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool AddPotemplate(List<PoTemplate> lstPoTemplate)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			foreach (PoTemplate item in lstPoTemplate)
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				PoTemplate poTemplate = item;
				empty = "Update tblGrnTemplate set Active='False' where ProductItemId=" + Conversions.ToString(poTemplate.ProductItemId);
				SqlTransaction trans = sqlTransaction;
				string commandText = empty.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				empty2 = "INSERT INTO tblGRNTemplate  (ProductItemId, CurrentRetailPrice, Qty, Foc, MRP, TP, DiscPercent, TOffer, GstPercentTP, GstPercentMRP, GstSuggested,  SecondDiscPercent, SecondTOffer, FocGstPercent, FocGstSuggested, NetCost, TemplateDate, Active)  VALUES(" + Conversions.ToString(poTemplate.ProductItemId) + " , " + Conversions.ToString(poTemplate.CurrentRetailPrice) + "," + Conversions.ToString(poTemplate.Qty) + " ," + Conversions.ToString(poTemplate.Foc) + " ," + Conversions.ToString(poTemplate.MRP) + " ," + Conversions.ToString(poTemplate.TP) + " ," + Conversions.ToString(poTemplate.DiscPercent) + " ," + Conversions.ToString(poTemplate.TOffer) + " ," + Conversions.ToString(poTemplate.GstPercentTP) + " ," + Conversions.ToString(poTemplate.GstPercentMRP) + " ," + Conversions.ToString(poTemplate.GstSuggested) + "  ," + Conversions.ToString(poTemplate.SecondDiscPercent) + " ," + Conversions.ToString(poTemplate.SecondTOffer) + " ," + Conversions.ToString(poTemplate.FocGstPercent) + " ," + Conversions.ToString(poTemplate.FocGstSuggested) + " ," + Conversions.ToString(poTemplate.NetCost) + " ,getdate() ,'True' ) ";
				SqlTransaction trans2 = sqlTransaction;
				string commandText2 = empty2.ToString();
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
				poTemplate = null;
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction?.Rollback();
			throw ex2;
		}
		finally
		{
			if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
			{
				sqlConnection.Close();
			}
		}
	}
}
