using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class ProductSalesPurchaseHistoryDAL
{
	[DebuggerNonUserCode]
	public ProductSalesPurchaseHistoryDAL()
	{
	}

	public DataTable GetRecords(DateTime ToDate, int ShopId, string StrCriteria = "Nothing", string ProcedureType = "Old", bool ApplyFormat = false)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.StoredProcedure;
				if (Operators.CompareString(ProcedureType, "New", TextCompare: true) == 0)
				{
					sqlCommand.CommandText = "sp_stock_new";
				}
				else if (Operators.CompareString(ProcedureType, "PhyAudit", TextCompare: true) == 0)
				{
					sqlCommand.CommandText = "sp_stock_for_PhysicalAudit";
				}
				else
				{
					sqlCommand.CommandText = "sp_stock";
				}
				sqlCommand.Connection = connection;
				sqlCommand.CommandTimeout = 2000;
				sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
				sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
				sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
				sqlCommand.Parameters["@todate"].Value = Conversions.ToString(ToDate.Date) + " 23:59:59";
				sqlCommand.Parameters["@ShopId"].Value = ShopId;
				sqlCommand.Parameters["@StrCriteria"].Value = StrCriteria;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				DataTable dataTable = new DataTable("GetRecords");
				sqlDataAdapter.Fill(dataTable);
				sqlCommand.Dispose();
				sqlCommand = null;
				if (ApplyFormat)
				{
					int num = 0;
					int num2 = dataTable.Columns.Count - 1;
					int num3 = num2;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						DataTable dataTable2 = dataTable;
						if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "ProductCode", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Product Code";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "item_name", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Product Name";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "SizeName", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Size";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "ColorName", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Colour";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "closingstock", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "System Inventory";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "price", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Price";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "Amount", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Amount";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "CostRate", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Cost Price";
						}
						else if (Operators.CompareString(dataTable2.Columns[num].ColumnName, "CostValue", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Cost Amount";
						}
						else
						{
							dataTable.Columns.Remove(dataTable2.Columns[num]);
							num--;
						}
						dataTable2 = null;
						num++;
						num4++;
					}
				}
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
}
