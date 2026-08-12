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
public class PromoPointsDAL
{
	private ActivityLog _ActivityLog;

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	[DebuggerNonUserCode]
	public PromoPointsDAL()
	{
	}

	public DataTable GetAll(int EventID, string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT tblDefLineItems.line_item_id as LineItemID, tblDefLineItems.field_code AS [LineItem], tblPromoPoints.PromoPoints as Points FROM  tblDefLineItems LEFT OUTER JOIN  (SELECT tblDefLoyaltyClubPromoPointsDetail.LineItemId, tblDefLoyaltyClubPromoPointsDetail.PromoPoints  FROM  tblDefLoyaltyClubPromoPoints INNER JOIN  tblDefLoyaltyClubPromoPointsDetail ON tblDefLoyaltyClubPromoPoints.PromoID = tblDefLoyaltyClubPromoPointsDetail.PromoID where tblDefLoyaltyClubPromoPoints.EventID=" + Conversions.ToString(EventID) + " ) AS tblPromoPoints ON tblDefLineItems.line_item_id = tblPromoPoints.lineitemID  ORDER BY tblDefLineItems.sort_order, tblDefLineItems.field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public bool Update(DataTable objlineItem, object[] objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(promoID,0) from tblDefLoyaltyClubPromoPoints where EventID=", objModel[0]), ""));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Delete from tblDefLoyaltyClubPromoPoints where promoID=", dataRow[0]), ""));
				string commandText = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog = new ActivityLog();
				ActivityLog.SQLType = "Delete";
				ActivityLog.TableName = "tblDefLoyaltyClubPromoPoints";
				ActivityLog.SQL = strSql;
				ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Delete from tblDefLoyaltyClubPromoPointsDetail where promoID=", dataRow[0]), ""));
				string commandText2 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				ActivityLog = new ActivityLog();
				ActivityLog.SQLType = "Delete";
				ActivityLog.TableName = "tblDefLoyaltyClubPromoPointsDetail";
				ActivityLog.SQL = strSql;
				ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
			}
			int num;
			if (objModel[2] == null)
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblDefLoyaltyClubPromoPoints(EventID,EventName,IsHOPromoPoints) Values(", objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), objModel[4]), "') select ident_current('tblDefLoyaltyClubPromoPoints')"));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblDefLoyaltyClubPromoPoints(promoID,EventID,EventName,IsHOPromoPoints) Values(" + Conversions.ToString(num), ","), objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), objModel[4]), "') "));
			}
			else
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblDefLoyaltyClubPromoPoints(EventID,EventName,ValidFrom,ValidTo,IsHOPromoPoints) Values(", objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), Interaction.IIf(objModel[2] == null, "NULL", Conversions.ToDate(objModel[2]).ToString("yyyy-MM-dd"))), "','"), Interaction.IIf(objModel[3] == null, "NULL", Conversions.ToDate(objModel[3]).ToString("yyyy-MM-dd"))), "','"), objModel[4]), "') select ident_current('tblDefLoyaltyClubPromoPoints')"));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblDefLoyaltyClubPromoPoints(promoID,EventID,EventName,ValidFrom,ValidTo,IsHOPromoPoints) Values(" + Conversions.ToString(num), ","), objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), Interaction.IIf(objModel[2] == null, VariantType.Null, Conversions.ToDate(objModel[2]).ToString("yyyy-MM-dd"))), "','"), Interaction.IIf(objModel[3] == null, VariantType.Null, Conversions.ToDate(objModel[3]).ToString("yyyy-MM-dd"))), "','"), objModel[4]), "') "));
			}
			ActivityLog = new ActivityLog();
			ActivityLog.SQLType = "Insert";
			ActivityLog.TableName = "tblDefLoyaltyClubPromoPoints";
			ActivityLog.SQL = strSql;
			ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
			ActivityLog = new ActivityLog();
			ActivityLog.FormAction = "Save";
			ActivityLog.LogRef = Conversions.ToString(num);
			ActivityLog.RefType = "EventID";
			UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
			foreach (DataRow row in objlineItem.Rows)
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblDefLoyaltyClubPromoPointsDetail(promoID,lineitemID,PromoPoints) Values(" + Conversions.ToString(num), ",'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[0])), 0, RuntimeHelpers.GetObjectValue(row[0]))), "',"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[2])), 0, RuntimeHelpers.GetObjectValue(row[2]))), ") select ident_current('tblDefLoyaltyClubPromoPointsDetail')"));
				int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into tblDefLoyaltyClubPromoPointsDetail(promoDtlID,promoID,lineitemID,PromoPoints) Values(" + Conversions.ToString(num2), ","), Conversions.ToString(num)), ",'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[0])), 0, RuntimeHelpers.GetObjectValue(row[0]))), "',"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[2])), 0, RuntimeHelpers.GetObjectValue(row[2]))), ") "));
				ActivityLog = new ActivityLog();
				ActivityLog.SQLType = "Insert";
				ActivityLog.TableName = "tblDefLoyaltyClubPromoPointsDetail";
				ActivityLog.SQL = strSql;
				ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
				ActivityLog = new ActivityLog();
				ActivityLog.FormAction = "Save";
				ActivityLog.LogRef = Conversions.ToString(row[0]);
				ActivityLog.RefType = "EventID";
				UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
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

	public object InsertHOData(object[] objModel)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(promoID,0) from tblDefLoyaltyClubPromoPoints where EventID=", objModel[0]), ""));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
				int num = default(int);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefLoyaltyClubPromoPoints set isHOPromoPoints=1,HoPromoPoints=", objModel[3]), ",SMS='"), objModel[4]), "' where promoID="), dataRow[0]), ""));
						string commandText = strSql;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						ActivityLog = new ActivityLog();
						ActivityLog.SQLType = "Update";
						ActivityLog.TableName = "tblDefLoyaltyClubPromoPoints";
						ActivityLog.SQL = strSql;
						ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
					}
				}
				else
				{
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblDefLoyaltyClubPromoPoints(EventID,EventName,IsHOPromoPoints,HOPromoPoints,SMS) Values(", objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), objModel[2]), "','"), objModel[3]), "','"), objModel[4].ToString().Replace("'", "''")), "') select ident_current('tblDefLoyaltyClubPromoPoints')"));
					num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblDefLoyaltyClubPromoPoints(promoID,EventID,EventName,IsHOPromoPoints,HOPromoPoints,SMS) Values(" + Conversions.ToString(num), ","), objModel[0]), ",'"), objModel[1].ToString().Replace("'", "''")), "','"), objModel[2]), "','"), objModel[3]), "','"), objModel[4].ToString().Replace("'", "''")), "') "));
					ActivityLog = new ActivityLog();
					ActivityLog.SQLType = "Insert";
					ActivityLog.TableName = "tblDefLoyaltyClubPromoPoints";
					ActivityLog.SQL = strSql;
					ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
				}
				ActivityLog = new ActivityLog();
				ActivityLog.FormAction = "Save";
				ActivityLog.LogRef = Conversions.ToString(num);
				ActivityLog.RefType = "EventID";
				UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}
}
