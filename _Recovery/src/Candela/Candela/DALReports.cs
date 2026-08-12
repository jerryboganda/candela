using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

public class DALReports
{
	[DebuggerNonUserCode]
	public DALReports()
	{
	}

	public bool ExecuteQuery(string strSql, string strCondition = "", SqlParameter[] commandParameters = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, strSql, commandParameters, ref RecrodAffected));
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
			sqlCommand.CommandTimeout = 30000;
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

	public DataTable GetDataTable(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Transaction = trans;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			return dataSet.Tables[0];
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
			if (trans == null)
			{
				sqlDataAdapter = null;
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	public DataTable ReturnDataTableFromServer(string strSql, string ConnStr)
	{
		SqlConnection sqlConnection = new SqlConnection(ConnStr);
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.CommandTimeout = 30000;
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

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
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
			sqlDataAdapter = null;
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public DataTable MakeSizeAsColumn(DataTable objSTDT, DataTable objDT, string Size_ColName, int Size_ColPosition, string Prod_Code_ColName, string Color_ColName = "", string Size_QtyColName = "", string Size_ValueColName = "", string Stock_QtyColName = "", string Stock_ValueColName = "", bool Show_Color = true, bool Show_Stock = true, bool ShowSize_QtyAndValue = true, bool TotalQty = true, bool TotalValue = true, int ExcludeLastCol = 0, bool OptStkQty = true, bool OptStkValue = true, DataTable objdtSize = null)
	{
		if (Show_Stock)
		{
			UniqueConstraint constraint = new UniqueConstraint("Product_Item_ID", objSTDT.Columns["Product_Item_ID"], isPrimaryKey: true);
			objSTDT.Constraints.Add(constraint);
		}
		checked
		{
			int num = objdtSize.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					DataColumn dataColumn4 = new DataColumn();
					dataColumn4.DataType = typeof(double);
					DataRow[] array = objDT.Select("Size= '" + objdtSize.Rows[num2][0].ToString() + "' ");
					if (ShowSize_QtyAndValue)
					{
						if (array.Length != 0)
						{
							dataColumn.ColumnName = "" + objdtSize.Rows[num2][0].ToString() + "-Val";
							dataColumn2.ColumnName = "" + objdtSize.Rows[num2][0].ToString() + "-Qty";
							if (!objDT.Columns.Contains("" + objdtSize.Rows[num2][0].ToString() + "-Qty"))
							{
								objDT.Columns.Add(dataColumn2);
							}
							if (!objDT.Columns.Contains("" + objdtSize.Rows[num2][0].ToString() + "-VAL"))
							{
								objDT.Columns.Add(dataColumn);
							}
						}
						if (Show_Stock && array.Length != 0)
						{
							dataColumn4.ColumnName = "" + objdtSize.Rows[num2][0].ToString() + "-ST Val";
							dataColumn3.ColumnName = "" + objdtSize.Rows[num2][0].ToString() + "-ST Qty";
							if (!objDT.Columns.Contains("" + objdtSize.Rows[num2][0].ToString() + "-ST Qty"))
							{
								objDT.Columns.Add(dataColumn3);
							}
							if (!objDT.Columns.Contains("" + objdtSize.Rows[num2][0].ToString() + "-ST VAL"))
							{
								objDT.Columns.Add(dataColumn4);
							}
						}
					}
					else if (array.Length != 0)
					{
						dataColumn.ColumnName = "" + objdtSize.Rows[num2][0].ToString();
						if (!objDT.Columns.Contains("" + objdtSize.Rows[num2][0].ToString()))
						{
							objDT.Columns.Add(dataColumn);
						}
					}
				}
				num2++;
			}
			string text = "";
			string left = "";
			string left2 = "";
			DataColumn dataColumn5 = new DataColumn();
			DataColumn dataColumn6 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn6.DataType = typeof(double);
			DataColumn dataColumn7 = new DataColumn();
			DataColumn dataColumn8 = new DataColumn();
			dataColumn5.ColumnName = "Total Sales";
			dataColumn6.ColumnName = "Total Qty";
			dataColumn7.DataType = typeof(double);
			dataColumn8.DataType = typeof(double);
			if (TotalQty && !objDT.Columns.Contains("Total Qty"))
			{
				objDT.Columns.Add(dataColumn6);
			}
			if (TotalValue && !objDT.Columns.Contains("Total Sales"))
			{
				objDT.Columns.Add(dataColumn5);
			}
			if (Show_Stock)
			{
				Application.DoEvents();
				dataColumn7.ColumnName = "Total Stock Value";
				dataColumn8.ColumnName = "Total Stock Qty";
				if (!objDT.Columns.Contains("Total Stock Qty"))
				{
					objDT.Columns.Add(dataColumn8);
				}
				if (!objDT.Columns.Contains("Total Stock Value"))
				{
					objDT.Columns.Add(dataColumn7);
				}
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (Show_Color)
				{
					int num5 = objDT.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num6 = num2;
						int num4 = num5;
						if (num6 <= num4)
						{
							objDT.Rows[num2][7] = objDT.Rows[num2][5].ToString();
							objDT.Rows[num2][8] = objDT.Rows[num2][4].ToString();
							num2++;
							continue;
						}
						break;
					}
				}
				else
				{
					int num7 = objDT.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num8 = num2;
						int num4 = num7;
						if (num8 > num4)
						{
							break;
						}
						objDT.Rows[num2][5] = objDT.Rows[num2][4].ToString();
						objDT.Rows[num2][6] = objDT.Rows[num2][3].ToString();
						num2++;
					}
				}
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				int num9 = objDT.Rows.Count - 1;
				num2 = 0;
				double num11 = default(double);
				double num12 = default(double);
				double num13 = default(double);
				double num14 = default(double);
				while (true)
				{
					int num10 = num2;
					int num4 = num9;
					if (num10 > num4)
					{
						break;
					}
					if (Show_Color)
					{
						if (!((Operators.CompareString(left, objDT.Rows[num2][Prod_Code_ColName].ToString(), TextCompare: false) == 0) & (Operators.CompareString(left2, objDT.Rows[num2][Color_ColName].ToString(), TextCompare: false) == 0)))
						{
							text = Conversions.ToString(num2);
							left = objDT.Rows[num2][Prod_Code_ColName].ToString();
							left2 = objDT.Rows[num2][Color_ColName].ToString();
							num11 = 0.0;
							num12 = 0.0;
							num13 = 0.0;
							num14 = 0.0;
						}
					}
					else if (Operators.CompareString(left, objDT.Rows[num2][Prod_Code_ColName].ToString(), TextCompare: false) != 0)
					{
						text = Conversions.ToString(num2);
						left = objDT.Rows[num2][Prod_Code_ColName].ToString();
						num11 = 0.0;
						num12 = 0.0;
						num13 = 0.0;
						num14 = 0.0;
					}
					int num15 = objDT.Columns.Count - (1 + ExcludeLastCol);
					int num16 = Size_ColPosition;
					while (true)
					{
						int num17 = num16;
						num4 = num15;
						if (num17 > num4)
						{
							break;
						}
						if (ShowSize_QtyAndValue)
						{
							if (Operators.CompareString(objDT.Rows[num2][Size_ColName].ToString(), Strings.Mid(objDT.Columns[num16].ColumnName, 1, Strings.Len(objDT.Columns[num16].ColumnName) - 4), TextCompare: false) == 0)
							{
								if (Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 3), "Val", TextCompare: false) == 0)
								{
									if (Size_ColPosition == 5)
									{
										objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_ValueColName])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16])), 0, RuntimeHelpers.GetObjectValue(objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16]))));
									}
									else
									{
										objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_ValueColName]);
									}
									num11 = Conversions.ToDouble(Operators.AddObject(num11, Interaction.IIf(Operators.CompareString(objDT.Rows[num2][Size_ValueColName].ToString(), "", TextCompare: false) == 0, 0, objDT.Rows[num2][Size_ValueColName].ToString())));
								}
								else if (Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 3), "Qty", TextCompare: false) == 0)
								{
									if (Size_ColPosition == 5)
									{
										objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_QtyColName])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16])), 0, RuntimeHelpers.GetObjectValue(objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16]))));
									}
									else
									{
										objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num16] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_QtyColName]);
									}
									num12 = Conversions.ToDouble(Operators.AddObject(num12, objDT.Rows[num2][Size_QtyColName]));
								}
							}
							if (Show_Stock && ((Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 6), "ST Qty", TextCompare: false) == 0) | (Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 6), "ST Val", TextCompare: false) == 0)))
							{
								Application.DoEvents();
								DataRow dataRow = objSTDT.Rows.Find(RuntimeHelpers.GetObjectValue(objDT.Rows[num2]["Product_Item_ID"]));
								if (dataRow != null)
								{
									if (Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 6), "ST Qty", TextCompare: false) == 0)
									{
										if (Operators.ConditionalCompareObjectEqual(Strings.Mid(objDT.Columns[num16].ColumnName, 1, Strings.Len(objDT.Columns[num16].ColumnName) - 7), dataRow["Size"], TextCompare: false))
										{
											objDT.Rows[Conversions.ToInteger(text)][num16] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])));
											num14 = Conversions.ToDouble(Operators.AddObject(num14, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"]))));
										}
									}
									else if (Operators.CompareString(Strings.Right(objDT.Columns[num16].ColumnName, 6), "ST Val", TextCompare: false) == 0 && Operators.ConditionalCompareObjectEqual(Strings.Mid(objDT.Columns[num16].ColumnName, 1, Strings.Len(objDT.Columns[num16].ColumnName) - 7), dataRow["Size"], TextCompare: false))
									{
										objDT.Rows[Conversions.ToInteger(text)][num16] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])));
										num13 = Conversions.ToDouble(Operators.AddObject(num13, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"]))));
									}
								}
							}
						}
						else if (Operators.CompareString(objDT.Rows[num2][Size_ColName].ToString(), objDT.Columns[num16].ColumnName, TextCompare: false) == 0)
						{
							objDT.Rows[Conversions.ToInteger(text)][num16] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_ValueColName]);
							num11 = Conversions.ToDouble(Operators.AddObject(num11, objDT.Rows[num2][Size_ValueColName]));
						}
						num16++;
					}
					if (TotalValue)
					{
						objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Sales"] = num11;
					}
					if (TotalQty)
					{
						objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Qty"] = num12;
					}
					if (Show_Stock)
					{
						if (OptStkQty)
						{
							objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Stock Value"] = num13;
						}
						if (OptStkValue)
						{
							objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Stock Qty"] = num14;
						}
					}
					num2++;
				}
			}
			objDT.Columns.Remove(Size_ColName);
			objDT.Columns.Remove(Size_ValueColName);
			objDT.Columns.Remove(Size_QtyColName);
			return objDT;
		}
	}
}
