using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CustomReceiptDesignerDal
{
	[DebuggerNonUserCode]
	public CustomReceiptDesignerDal()
	{
	}

	public bool IsValidateForSave(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(List<SetProductRetailPrice> objPrice)
	{
		bool result = default(bool);
		return result;
	}

	public bool Save(DataTable ObjCustomReceiptDesigner, string Mode, string str = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (str != null)
			{
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, str, null, ref RecrodAffected);
			}
			string empty = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Save", TextCompare: true) == 0)
			{
				foreach (DataRow row in ObjCustomReceiptDesigner.Rows)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = ", Interaction.IIf(Conversions.ToBoolean(row["Visibility"]), 1, 0)), " ,Font = '"), row["Font"]), "'"), " ,Size = '"), row["Size"]), "'"), " ,Bold = "), Interaction.IIf(Conversions.ToBoolean(row["Bold"]), 1, 0)), " ,Italic = "), Interaction.IIf(Conversions.ToBoolean(row["Italic"]), 1, 0)), " WHERE Label = '"), row["Label"]), "'"));
					string commandText = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Reset", TextCompare: true) == 0)
			{
				foreach (DataRow row2 in ObjCustomReceiptDesigner.Rows)
				{
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["Label"], "Comments", TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["Label"], "Sales Person Name", TextCompare: true))))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 1 ,Font = 'Verdana' ,Size = '7' ,Bold = 1 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText2 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Label"], "Company Name", TextCompare: true))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 1 ,Font = 'Verdana' ,Size = '8' ,Bold = 1 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText3 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Label"], "Product Discount %", TextCompare: true))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 0 ,Font = 'Verdana' ,Size = '7' ,Bold = 0 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText4 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Label"], "Product Discount Value", TextCompare: true))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 0 ,Font = 'Verdana' ,Size = '7' ,Bold = 0 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText5 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Label"], "Product GST %", TextCompare: true))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 0 ,Font = 'Verdana' ,Size = '7' ,Bold = 0 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText6 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Label"], "Product GST Value", TextCompare: true))
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 0 ,Font = 'Verdana' ,Size = '7' ,Bold = 0 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText7 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
					}
					else
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE CustomReceiptDesigner  Set Visibility = 1 ,Font = 'Verdana' ,Size = '7' ,Bold = 0 ,Italic = 0 WHERE Label = '", row2["Label"]), "'"));
						string commandText8 = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
					}
				}
			}
			sqlTransaction.Commit();
			return true;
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
			sqlConnection.Close();
		}
	}

	public DataTable GetAll(string Section = "")
	{
		try
		{
			string selectCommandText = "select * from CustomReceiptDesigner";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomReceiptValues");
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

	public string GetSaleDataToPrint(string ShopID)
	{
		string text = "";
		string result = default(string);
		try
		{
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!(Conversions.ToDouble(ShopID) > 0.0)) ? "select top 1 sale_id,shop_id from tblSales order by sale_date desc" : ("select top 1 sale_id,shop_id from tblSales where shop_id= " + ShopID + " order by sale_date desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader["sale_id"].ToString() + "," + sqlDataReader["shop_id"].ToString();
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}
}
