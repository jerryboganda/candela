using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class OrderTypeDal
{
	[DebuggerNonUserCode]
	public OrderTypeDal()
	{
	}

	public bool IsValidateForSave(OrderType objOrderType)
	{
		try
		{
			string commandText = "SELECT     Order_Type_code  FROM         tblDefOrderType  WHERE Order_Type_code = N'" + objOrderType.OrderTypeCode.Replace("'", "''") + "' AND Order_Type_id <> '" + Conversions.ToString(objOrderType.OrderTypeid) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception("Order Type Name Already exists");
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForDelete(OrderType objodertype)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblsales  WHERE ordertypeid = '" + Conversions.ToString(objodertype.OrderTypeid) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblsales)");
				}
			}
			commandText = "SELECT     *   FROM         tblSalesHolding  WHERE ordertypeid = '" + Conversions.ToString(objodertype.OrderTypeid) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSalesHolding)");
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(OrderType OrderType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefOrderType ( Order_Type_code, sort_order, Description, readonly, EnteredBy, EnteredDate)  VALUES (  N'" + OrderType.OrderTypeCode.Trim().Replace("'", "''"), "', "), Conversions.ToString(OrderType.SortOrder)), ", N'"), OrderType.Description.Trim().Replace("'", "''")), "', '"), Interaction.IIf(OrderType.IsReadOnly, "ReadOnly", "")), "', "), OrderType.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefOrderType')"));
			OrderType.OrderTypeid = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefOrderType ( Order_Type_id, Order_Type_code, sort_order, Description, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(OrderType.OrderTypeid), ", N'"), OrderType.OrderTypeCode.Trim().Replace("'", "''")), "', "), Conversions.ToString(OrderType.SortOrder)), ", N'"), OrderType.Description.Trim().Replace("'", "''")), "', '"), Interaction.IIf(OrderType.IsReadOnly, "ReadOnly", "")), "', "), OrderType.EnteredBy), ", GetDate()) "));
			OrderType.ActivityLog.SQLType = "INSERT";
			OrderType.ActivityLog.TableName = "tblDefOrderType";
			OrderType.ActivityLog.SQL = commandText;
			OrderType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(OrderType.ActivityLog, sqlTransaction);
			OrderType.ActivityLog.FormAction = "Save";
			OrderType.ActivityLog.LogRef = Conversions.ToString(OrderType.OrderTypeid);
			OrderType.ActivityLog.RefType = "Order Type ID";
			UtilityDAL.BuildActivityLog(OrderType.ActivityLog, sqlTransaction);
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

	public bool Update(OrderType objOrderType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefOrderType SET  Order_Type_code = N'" + objOrderType.OrderTypeCode.Trim().Replace("'", "''"), "', "), " sort_order = "), Conversions.ToString(objOrderType.SortOrder)), ",  "), " Description = N'"), objOrderType.Description.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objOrderType.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objOrderType.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE Order_Type_id = "), objOrderType.OrderTypeid));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objOrderType.ActivityLog.SQLType = "UPDATE";
			objOrderType.ActivityLog.TableName = "tblDefOrderType";
			objOrderType.ActivityLog.SQL = text;
			objOrderType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objOrderType.ActivityLog, sqlTransaction);
			objOrderType.ActivityLog.FormAction = "Update";
			objOrderType.ActivityLog.LogRef = Conversions.ToString(objOrderType.OrderTypeid);
			objOrderType.ActivityLog.RefType = "Order Type ID";
			UtilityDAL.BuildActivityLog(objOrderType.ActivityLog, sqlTransaction);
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

	public bool Deleted(OrderType objOrderType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefOrderType  WHERE Order_Type_id = " + Conversions.ToString(objOrderType.OrderTypeid);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objOrderType.ActivityLog.SQLType = "DELETE";
			objOrderType.ActivityLog.TableName = "tblDefOrderType";
			objOrderType.ActivityLog.SQL = text;
			objOrderType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objOrderType.ActivityLog, sqlTransaction);
			objOrderType.ActivityLog.FormAction = "Delete";
			objOrderType.ActivityLog.LogRef = Conversions.ToString(objOrderType.OrderTypeid);
			objOrderType.ActivityLog.RefType = "Order Type id";
			UtilityDAL.BuildActivityLog(objOrderType.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     Order_Type_id [Order Type ID],  Order_Type_code [Order Type Code],  sort_order [Sort Order], Description [Description], readonly [Read Only],  EnteredBY AS [Entered By],EnteredDate,EditedBy AS [Edited By],EditedDate  FROM         tblDefOrderType  ORDER BY sort_order, Order_Type_code ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderTypeList.ToString());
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
