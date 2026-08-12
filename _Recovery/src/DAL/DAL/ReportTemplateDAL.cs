using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ReportTemplateDAL
{
	[DebuggerNonUserCode]
	public ReportTemplateDAL()
	{
	}

	public bool IsValidateForSave(int TemplateID, string ReportReference, string TemplateName, bool ForSave)
	{
		try
		{
			string text = "SELECT     COUNT(*) AS TotalCount FROM         tblReportTemplateMain WHERE     (REPORT_REFERENCE = '" + ReportReference + "') AND (TEMPLATE_NAME = '" + TemplateName + "')";
			if (!ForSave)
			{
				text = text + " and TEMPLATE_MAIN_ID not in (" + Conversions.ToString(TemplateID) + ")";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null), 0, TextCompare: true))
			{
				throw new Exception("Template name already exist, Please enter a different template name ...");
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

	public DataTable GetTemplateByID(int TemplateID)
	{
		try
		{
			string empty = string.Empty;
			empty = "Select DATE_TYPE_RANGE_FLAG_FROM, RELATIVE_DAYS_FROM, FROM_DATE, DATE_TYPE_RANGE_FLAG_TO, RELATIVE_DAYS_TO, TO_DATE, REPORT_TITLE_NAME,default_flag From tblReportTemplateMain Where TEMPLATE_MAIN_ID = " + Conversions.ToString(TemplateID);
			return new DALReports().GetDataTable(empty);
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

	public bool Add(ReportTemplate objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			if (objModel.DefaultFlag == 1)
			{
				empty = "Update tblReportTemplateMain set DEFAULT_FLAG = 0  where REPORT_REFERENCE = '" + objModel.ReportReference + "'";
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			if (objModel.FromDate.HasValue)
			{
				dateTime = objModel.FromDate.Value;
			}
			if (objModel.ToDate.HasValue)
			{
				dateTime2 = objModel.ToDate.Value;
			}
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into tblReportTemplateMain (REPORT_REFERENCE, TEMPLATE_NAME, REPORT_TITLE_NAME, DEFAULT_FLAG, DATE_TYPE_RANGE_FLAG_FROM, FROM_DATE, TO_DATE, RELATIVE_DAYS_FROM, BASIC_ADVANCE_QUERY_TYPE_FLAG, ADVANCE_QUERY, ADVANCE_COMMENTS, LINE_ITEM, CATEGORY, GROUPS, SHOPS, SALESPERSON, PRODUCT_BASE_ATTRIBUTE_1, PRODUCT_BASE_ATTRIBUTE_2, DATE_TYPE_RANGE_FLAG_TO, RELATIVE_DAYS_TO, From_Product_code, To_Product_Code) Values ('" + objModel.ReportReference, "', N'"), objModel.TemplateName), "', N'"), objModel.ReportTitle.Replace("'", "''")), "',"), Conversions.ToString(objModel.DefaultFlag)), ","), Conversions.ToString(objModel.DateTypeRangeFlagFrom)), ","), Interaction.IIf(DateTime.Compare(dateTime, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime, "dd/MMM/yyyy") + "' ", "Null")), ","), Interaction.IIf(DateTime.Compare(dateTime2, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime2, "dd/MMM/yyyy") + "' ", "Null")), ","), objModel.RelativeDaysFrom), ","), objModel.BasicAdvanceQueryTypeFlag), ",N'"), Strings.Replace(objModel.AdvanceQuery, "'", "''", 1, -1, CompareMethod.Text)), "',N'"), Strings.Replace(objModel.AdvanceComments, "'", "''", 1, -1, CompareMethod.Text)), "','"), objModel.LineItemIDs), "','"), objModel.CategoryIDs), "','"), objModel.GroupIDs), "','"), objModel.ShopIDs), "','"), objModel.SalePersonIDs), "','"), objModel.ProductBaseAttribute1), "','"), objModel.ProductBaseAttribute2), "',"), objModel.DateTypeRangeFlagTo), ","), objModel.RelativeDaysTo), ", N'"), objModel.FromProductCode), "',N'"), objModel.ToProductCode), "') Select Ident_Current('tblReportTemplateMain')"));
			objModel.TemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			foreach (object key in objModel.HashTable.Keys)
			{
				string text = Conversions.ToString(key);
				empty = "Insert Into tblReportTemplateDetail (TEMPLATE_MAIN_ID, KEY_NAME, KEY_VALUES) Values (" + Conversions.ToString(objModel.TemplateID) + ",N'" + text + "',N'" + Strings.Replace(Conversions.ToString(objModel.HashTable[text]), "'", "''", 1, -1, CompareMethod.Text) + "')";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public bool Update(ReportTemplate objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			long RecrodAffected;
			if (objModel.DefaultFlag == 1)
			{
				empty = "Update tblReportTemplateMain set DEFAULT_FLAG = 0 where REPORT_REFERENCE = '" + objModel.ReportReference + "'";
				string commandText = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			if (objModel.FromDate.HasValue)
			{
				dateTime = objModel.FromDate.Value;
			}
			if (objModel.ToDate.HasValue)
			{
				dateTime2 = objModel.ToDate.Value;
			}
			ReportTemplate reportTemplate = objModel;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblReportTemplateMain  Set    REPORT_REFERENCE = '" + reportTemplate.ReportReference, "'"), " , TEMPLATE_NAME = N'"), reportTemplate.TemplateName.Trim()), "'"), " , REPORT_TITLE_NAME = N'"), reportTemplate.ReportTitle.Trim().Replace("'", "''")), "'"), " , DEFAULT_FLAG = "), Conversions.ToString(reportTemplate.DefaultFlag)), " , DATE_TYPE_RANGE_FLAG_FROM = "), Conversions.ToString(reportTemplate.DateTypeRangeFlagFrom)), " , BASIC_ADVANCE_QUERY_TYPE_FLAG = "), Conversions.ToString(reportTemplate.BasicAdvanceQueryTypeFlag)), " , ADVANCE_QUERY = N'"), reportTemplate.AdvanceQuery.Trim().Replace("'", "''")), "'"), " , ADVANCE_COMMENTS = N'"), reportTemplate.AdvanceComments.Trim().Replace("'", "''")), "'"), " , LINE_ITEM = '"), reportTemplate.LineItemIDs), "'"), " , CATEGORY = '"), reportTemplate.CategoryIDs), "'"), " , GROUPS = '"), reportTemplate.GroupIDs), "'"), " , SHOPS = '"), reportTemplate.ShopIDs), "'"), " , SALESPERSON = '"), reportTemplate.SalePersonIDs), "'"), " , PRODUCT_BASE_ATTRIBUTE_1 = '"), reportTemplate.ProductBaseAttribute1), "'"), " , PRODUCT_BASE_ATTRIBUTE_2 =   '"), reportTemplate.ProductBaseAttribute2), "'"), " , RELATIVE_DAYS_FROM = "), Conversions.ToString(reportTemplate.RelativeDaysFrom)), " , FROM_DATE = "), Interaction.IIf(DateTime.Compare(dateTime, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime, "dd/MMM/yyyy") + "' ", "Null")), " , TO_DATE = "), Interaction.IIf(DateTime.Compare(dateTime2, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime2, "dd/MMM/yyyy") + "' ", "Null")), " , DATE_TYPE_RANGE_FLAG_TO = "), reportTemplate.DateTypeRangeFlagTo), " , RELATIVE_DAYS_TO = "), reportTemplate.RelativeDaysTo), " , From_Product_code = N'"), reportTemplate.FromProductCode), "'"), " , To_Product_Code  = N'"), reportTemplate.ToProductCode), "'"), " Where TEMPLATE_MAIN_ID = "), objModel.TemplateID));
			reportTemplate = null;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			empty = "Delete From tblReportTemplateDetail Where TEMPLATE_MAIN_ID = " + Conversions.ToString(objModel.TemplateID);
			string commandText2 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			foreach (object key in objModel.HashTable.Keys)
			{
				string text = Conversions.ToString(key);
				empty = "Insert Into tblReportTemplateDetail (TEMPLATE_MAIN_ID, KEY_NAME, KEY_VALUES) Values (" + Conversions.ToString(objModel.TemplateID) + ",N'" + text + "',N'" + Strings.Replace(Conversions.ToString(objModel.HashTable[text]), "'", "''", 1, -1, CompareMethod.Text) + "')";
				string commandText3 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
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

	public bool Delete(ReportTemplate objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblReportTemplateMain where TEMPLATE_MAIN_ID = " + Conversions.ToString(objModel.TemplateID);
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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
