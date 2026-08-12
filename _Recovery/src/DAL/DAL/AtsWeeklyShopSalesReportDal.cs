using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class AtsWeeklyShopSalesReportDal
{
	[DebuggerNonUserCode]
	public AtsWeeklyShopSalesReportDal()
	{
	}

	public bool ExecuteQuery(string strSql, string strCondition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, strSql, null, ref RecrodAffected));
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

	public DataTable GetDataTable(string strSql)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.CommandTimeout = 300;
			sqlCommand.Connection = sqlConnection;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public DataTable MakeDAteAsColumn(DataTable objDT, DateTime StartDate, DateTime EndDate, string FigureType)
	{
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				DayOfWeek dayOfWeek = DayOfWeek.Sunday;
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Shop Name";
				dataTable.Columns.Add(dataColumn);
				int num = 0;
				int num2;
				int num3;
				do
				{
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = "" + dayOfWeek;
					dataTable.Columns.Add(dataColumn);
					dayOfWeek++;
					num++;
					num2 = num;
					num3 = 6;
				}
				while (num2 <= num3);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Total";
				dataTable.Columns.Add(dataColumn);
				int num4 = objDT.Rows.Count - 1;
				num = 0;
				while (true)
				{
					int num5 = num;
					num3 = num4;
					if (num5 > num3)
					{
						break;
					}
					string left = Conversions.ToString(objDT.Rows[num]["shop_name"]);
					if (num == 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDT.Rows[num]["shop_name"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					if (Conversions.ToBoolean(Operators.AndObject(num > 0, Operators.NotObject(Operators.CompareObjectEqual(left, dataTable.Rows[0][0], TextCompare: true)))))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDT.Rows[num]["shop_name"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					int num6 = dataTable.Columns.Count - 1;
					int num7 = 1;
					while (true)
					{
						int num8 = num7;
						num3 = num6;
						if (num8 > num3)
						{
							break;
						}
						if (Conversion.Val(dataTable.Rows[0][num7].ToString()) == 0.0)
						{
							dataTable.Rows[0][num7] = 0;
						}
						if (Operators.ConditionalCompareObjectEqual(objDT.Rows[num]["SalesDate"], dataTable.Columns[num7].ColumnName, TextCompare: true))
						{
							if (Operators.CompareString(FigureType, "Qty", TextCompare: true) == 0)
							{
								dataTable.Rows[0][num7] = Conversion.Val(dataTable.Rows[0][num7].ToString()) + Conversion.Val(objDT.Rows[num]["Qty"].ToString());
								dataTable.Rows[0]["Total"] = Conversion.Val(dataTable.Rows[0]["Total"].ToString()) + Conversion.Val(objDT.Rows[num]["Qty"].ToString());
							}
							else
							{
								dataTable.Rows[0][num7] = Conversion.Val(dataTable.Rows[0][num7].ToString()) + (Conversion.Val(objDT.Rows[num]["SalesAmt"].ToString()) - (Conversion.Val(objDT.Rows[num]["Discount"].ToString()) + Conversion.Val(objDT.Rows[num]["Mem_Discount"].ToString()) + Conversion.Val(objDT.Rows[num]["mark_discount"].ToString()) - Conversion.Val(objDT.Rows[num]["adjustment_amount"].ToString())));
								dataTable.Rows[0]["Total"] = Conversion.Val(dataTable.Rows[0]["Total"].ToString()) + (Conversion.Val(objDT.Rows[num]["SalesAmt"].ToString()) - (Conversion.Val(objDT.Rows[num]["Discount"].ToString()) + Conversion.Val(objDT.Rows[num]["Mem_Discount"].ToString()) + Conversion.Val(objDT.Rows[num]["mark_discount"].ToString()) - Conversion.Val(objDT.Rows[num]["adjustment_amount"].ToString())));
							}
						}
						num7++;
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return dataTable;
		}
	}
}
