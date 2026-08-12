using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class AtsMonthlySalesReportDal
{
	[DebuggerNonUserCode]
	public AtsMonthlySalesReportDal()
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
				DateTime dateTime = StartDate;
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Shop Name";
				dataTable.Columns.Add(dataColumn);
				int num = (int)DateAndTime.DateDiff(DateInterval.Month, StartDate, EndDate);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = "" + dateTime.Date.ToString("MMM-yyyy");
					dataTable.Columns.Add(dataColumn);
					dateTime = dateTime.AddMonths(1);
					num2++;
				}
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				dataColumn.ColumnName = "Total";
				dataTable.Columns.Add(dataColumn);
				int num5 = objDT.Rows.Count - 1;
				num2 = 0;
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					string left = Conversions.ToString(objDT.Rows[num2]["shop_name"]);
					if (num2 == 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2]["shop_name"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					if (Conversions.ToBoolean(Operators.AndObject(num2 > 0, Operators.NotObject(Operators.CompareObjectEqual(left, dataTable.Rows[0][0], TextCompare: true)))))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2]["shop_name"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					int num7 = dataTable.Columns.Count - 1;
					int num8 = 1;
					while (true)
					{
						int num9 = num8;
						num4 = num7;
						if (num9 > num4)
						{
							break;
						}
						if (Conversion.Val(dataTable.Rows[0][num8].ToString()) == 0.0)
						{
							dataTable.Rows[0][num8] = 0;
						}
						if (Operators.ConditionalCompareObjectEqual(objDT.Rows[num2]["SalesDate"], dataTable.Columns[num8].ColumnName, TextCompare: true))
						{
							if (Operators.CompareString(FigureType, "Qty", TextCompare: true) == 0)
							{
								dataTable.Rows[0][num8] = Conversion.Val(dataTable.Rows[0][num8].ToString()) + Conversion.Val(objDT.Rows[num2]["Qty"].ToString());
								dataTable.Rows[0]["Total"] = Conversion.Val(dataTable.Rows[0]["Total"].ToString()) + Conversion.Val(objDT.Rows[num2]["Qty"].ToString());
							}
							else
							{
								dataTable.Rows[0][num8] = Conversion.Val(dataTable.Rows[0][num8].ToString()) + (Conversion.Val(objDT.Rows[num2]["SalesAmt"].ToString()) - (Conversion.Val(objDT.Rows[num2]["Discount"].ToString()) + Conversion.Val(objDT.Rows[num2]["Mem_Discount"].ToString()) + Conversion.Val(objDT.Rows[num2]["mark_discount"].ToString()) - Conversion.Val(objDT.Rows[num2]["adjustment_amount"].ToString())));
								dataTable.Rows[0]["Total"] = Conversion.Val(dataTable.Rows[0]["Total"].ToString()) + (Conversion.Val(objDT.Rows[num2]["SalesAmt"].ToString()) - (Conversion.Val(objDT.Rows[num2]["Discount"].ToString()) + Conversion.Val(objDT.Rows[num2]["Mem_Discount"].ToString()) + Conversion.Val(objDT.Rows[num2]["mark_discount"].ToString()) - Conversion.Val(objDT.Rows[num2]["adjustment_amount"].ToString())));
							}
						}
						num8++;
					}
					num2++;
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
