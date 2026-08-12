using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class BarcodeTemplateDesignerDAL
{
	private DataTable MyCollection;

	private SqlDataAdapter objDA;

	private string strSQL;

	[DebuggerNonUserCode]
	public BarcodeTemplateDesignerDAL()
	{
	}

	public bool Add(BarcodeTemplateDesigner mObjNDBCtemplate, int userID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string commandText = "insert into tblNeoDynamicBCTemplates (nd_templateName,nd_columns,nd_rows,nd_labelWidth,nd_labelHeight,nd_labelTopGap,nd_labelLeftGap,nd_verticalGap,nd_horizontalGap,nd_barWidth,nd_barHeight,nd_sheetTopMargin,nd_sheetLeftMargin,nd_scale,nd_LaserPrinter,nd_labelTemplateId) values ('" + mObjNDBCtemplate.TemplateName + "'," + Conversions.ToString(mObjNDBCtemplate.Columns) + "," + Conversions.ToString(mObjNDBCtemplate.Rows) + "," + Conversions.ToString(mObjNDBCtemplate.LabelWidth) + "," + Conversions.ToString(mObjNDBCtemplate.LabelHeight) + "," + Conversions.ToString(mObjNDBCtemplate.LabelTopGap) + "," + Conversions.ToString(mObjNDBCtemplate.LabelLeftGap) + "," + Conversions.ToString(mObjNDBCtemplate.VerticalGap) + "," + Conversions.ToString(mObjNDBCtemplate.HorizontalGap) + "," + Conversions.ToString(mObjNDBCtemplate.BarWidth) + "," + Conversions.ToString(mObjNDBCtemplate.BarHeight) + "," + Conversions.ToString(mObjNDBCtemplate.SheetTopMargin) + "," + Conversions.ToString(mObjNDBCtemplate.SheetLeftMargin) + ",'" + mObjNDBCtemplate.Scale + "', '" + Conversions.ToString(mObjNDBCtemplate.PrinterType) + "', " + Conversions.ToString(mObjNDBCtemplate.LabelTemplateId) + " ) Select Ident_Current('tblNeoDynamicBCTemplates')";
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			ActivityLog activityLog = new ActivityLog();
			commandText = "insert into tblNeoDynamicBCTemplates (nd_id,nd_templateName,nd_columns,nd_rows,nd_labelWidth,nd_labelHeight,nd_labelTopGap,nd_labelLeftGap,nd_verticalGap,nd_horizontalGap,nd_barWidth,nd_barHeight,nd_sheetTopMargin,nd_sheetLeftMargin,nd_scale,nd_LaserPrinter,nd_labelTemplateId ) values (" + Conversions.ToString(num) + ",'" + mObjNDBCtemplate.TemplateName + "'," + Conversions.ToString(mObjNDBCtemplate.Columns) + "," + Conversions.ToString(mObjNDBCtemplate.Rows) + "," + Conversions.ToString(mObjNDBCtemplate.LabelWidth) + "," + Conversions.ToString(mObjNDBCtemplate.LabelHeight) + "," + Conversions.ToString(mObjNDBCtemplate.LabelTopGap) + "," + Conversions.ToString(mObjNDBCtemplate.LabelLeftGap) + "," + Conversions.ToString(mObjNDBCtemplate.VerticalGap) + "," + Conversions.ToString(mObjNDBCtemplate.HorizontalGap) + "," + Conversions.ToString(mObjNDBCtemplate.BarWidth) + "," + Conversions.ToString(mObjNDBCtemplate.BarHeight) + "," + Conversions.ToString(mObjNDBCtemplate.SheetTopMargin) + "," + Conversions.ToString(mObjNDBCtemplate.SheetLeftMargin) + ",'" + mObjNDBCtemplate.Scale + "', '" + Conversions.ToString(mObjNDBCtemplate.PrinterType) + "', " + Conversions.ToString(mObjNDBCtemplate.LabelTemplateId) + ")";
			activityLog.UserID = userID;
			activityLog.SQLType = "Insert";
			activityLog.TableName = "tblNeoDynamicBCTemplates";
			activityLog.SQL = commandText;
			activityLog.FormAction = "Save";
			activityLog.LogRef = Conversions.ToString(num);
			activityLog.RefType = "nd_id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	/// <summary>
	///  delete existing template in database
	///  </summary>
	/// <param name="id">id of the template to be deleted</param>
	/// <param name="userID">current active user id of candela</param>
	/// <returns>true/false</returns>
	/// <remarks>delete existing template in database</remarks>
	public bool DeleteTemplate(int id, int userID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = "delete from tblNeoDynamicBCTemplates where nd_id=" + Conversions.ToString(id);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlTransaction trans = sqlTransaction;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.UserID = userID;
			activityLog.ShopID = -1;
			activityLog.SQLType = "Delete";
			activityLog.TableName = "tblNeoDynamicBCTemplates";
			activityLog.SQL = text;
			activityLog.FormAction = "Delete";
			activityLog.LogRef = Conversions.ToString(id);
			activityLog.RefType = "nd_id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool UpdateTemplate(BarcodeTemplateDesigner mObjNDBCtemplate, int userID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = "update tblNeoDynamicBCTemplates set nd_templateName='" + mObjNDBCtemplate.TemplateName + "' ,nd_columns=" + Conversions.ToString(mObjNDBCtemplate.Columns) + " ,nd_rows=" + Conversions.ToString(mObjNDBCtemplate.Rows) + " ,nd_labelWidth=" + Conversions.ToString(mObjNDBCtemplate.LabelWidth) + " ,nd_labelHeight=" + Conversions.ToString(mObjNDBCtemplate.LabelHeight) + " ,nd_labelTopGap=" + Conversions.ToString(mObjNDBCtemplate.LabelTopGap) + " ,nd_labelLeftGap=" + Conversions.ToString(mObjNDBCtemplate.LabelLeftGap) + " ,nd_verticalGap=" + Conversions.ToString(mObjNDBCtemplate.VerticalGap) + " ,nd_horizontalGap=" + Conversions.ToString(mObjNDBCtemplate.HorizontalGap) + " ,nd_barWidth=" + Conversions.ToString(mObjNDBCtemplate.BarWidth) + " ,nd_barHeight=" + Conversions.ToString(mObjNDBCtemplate.BarHeight) + " ,nd_sheetTopMargin=" + Conversions.ToString(mObjNDBCtemplate.SheetTopMargin) + " ,nd_sheetLeftMargin=" + Conversions.ToString(mObjNDBCtemplate.SheetLeftMargin) + " ,nd_scale='" + mObjNDBCtemplate.Scale + "' ,nd_LaserPrinter='" + Conversions.ToString(mObjNDBCtemplate.PrinterType) + "' ,nd_labelTemplateId = " + Conversions.ToString(mObjNDBCtemplate.LabelTemplateId) + " where nd_id=" + Conversions.ToString(mObjNDBCtemplate.ID);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlTransaction trans = sqlTransaction;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.UserID = userID;
			activityLog.ShopID = -1;
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblNeoDynamicBCTemplates";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(mObjNDBCtemplate.ID);
			activityLog.RefType = "nd_id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	/// <summary>
	///  Get all the templates from database
	///  </summary>
	/// <returns>Datatable contains all the templates</returns>
	/// <remarks>Get all the templates from database</remarks>
	public DataTable GetAllNDBCTemplates()
	{
		string selectCommandText = "select * from tblNeoDynamicBCTemplates Order by isActive desc";
		try
		{
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAllNDBCTemplates(int TemplateId)
	{
		string selectCommandText = "SELECT tblNeoDynamicBCTemplates.nd_id,  tblNeoDynamicBCTemplates.nd_templateName, tblNeoDynamicBCTemplates.nd_columns, tblNeoDynamicBCTemplates.nd_rows,  tblNeoDynamicBCTemplates.nd_labelWidth, tblNeoDynamicBCTemplates.nd_labelHeight, tblNeoDynamicBCTemplates.nd_labelTopGap,  tblNeoDynamicBCTemplates.nd_labelLeftGap, tblNeoDynamicBCTemplates.nd_verticalGap, tblNeoDynamicBCTemplates.nd_horizontalGap,  tblNeoDynamicBCTemplates.nd_barWidth, tblNeoDynamicBCTemplates.nd_barHeight, tblNeoDynamicBCTemplates.nd_sheetTopMargin,  tblNeoDynamicBCTemplates.nd_sheetLeftMargin, tblNeoDynamicBCTemplates.nd_scale, tblNeoDynamicBCTemplates.nd_LaserPrinter,  tblNeoDynamicBCTemplates.nd_labelTemplateId,tblBarcodePrinterTemplate.bpBarType,tblBarcodePrinterTemplate.bpID, tblBarcodePrinterTemplate.bpDesc,tblBarcodePrinterTemplate.bpPrinterPort, tblBarcodePrinterTemplate.bpLabelWidth, tblBarcodePrinterTemplate.bpLabelHeight,  tblBarcodePrinterTemplate.bpBarX, tblBarcodePrinterTemplate.bpBarY,isNull(tblBarcodePrinterTemplate.bpPrintAreaWidth,0) [bpPrintAreaWidth],isNull(tblBarcodePrinterTemplate.bpPrintAreaHeight,0) [bpPrintAreaHeight],isNull(tblBarcodePrinterTemplate.PrintLogo,0) [PrintLogo],  tblBarcodePrinterTemplateDetail.bpXPosition, tblBarcodePrinterTemplateDetail.bpYPosition,tblBarcodePrinterTemplateDetail.bpFont,tblBarcodePrinterTemplateDetail.bpFieldWidth,  tblBarcodePrinterTemplateDetail.bpFieldHeight, tblBarcodePrinterTemplateDetail.bpFieldLength,  tblBarcodePrinterTemplateDetail.bpLabelField,tblBarcodePrinterTemplateDetail.bpPrefix, isNull(tblBarcodePrinterTemplateDetail.isBold, 0) [isBold], tblBarcodePrinterTemplate.Font,  isnull( tblBarcodePrinterTemplate.bpBarReadAble,0) [bpBarReadAble], isnull( tblBarcodePrinterTemplate.PrintRFID,0) [PrintRFID]  FROM         tblBarcodePrinterTemplate INNER JOIN  tblBarcodePrinterTemplateDetail ON tblBarcodePrinterTemplate.bpID = tblBarcodePrinterTemplateDetail.bpID INNER JOIN  tblNeoDynamicBCTemplates ON tblBarcodePrinterTemplate.bpID = tblNeoDynamicBCTemplates.nd_labelTemplateId  Where tblBarcodePrinterTemplateDetail.bpPrintOnLabel = 1 AND tblNeoDynamicBCTemplates.nd_id = " + Conversions.ToString(TemplateId) + " ";
		try
		{
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetAllCustomizeTemplates()
	{
		try
		{
			string selectCommandText = "select bpID,bpDesc from tblBarcodePrinterTemplate Where bpPrinter = 3";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetCustomizeSetting(int TemplateID)
	{
		try
		{
			string selectCommandText = "select  M.bpPrinter, D.bpLabelField,D.bpPrintOnLabel,D.bpXPosition,D.bpYPosition,D.bpFont,D.bpFontWidth,D.bpFontHeight,D.bpRotation,D.bpFieldWidth,D.bpFieldHeight, D.bpFieldLength,D.bpPrefix, M.bpBarX AS [CodeX], M.bpBarY AS [CodeY] from tblBarcodePrinterTemplateDetail D Inner Join tblBarcodePrinterTemplate M ON D.bpID = M.bpID  Where D.bpPrintOnLabel = 'True' AND D.bpID = " + Conversions.ToString(TemplateID) + " ";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetLabelDetails(int LabelId)
	{
		try
		{
			string selectCommandText = "select bplabelWidth, bpLabelHeight from tblBarcodePrinterTemplate where bpId=  " + Conversions.ToString(LabelId) + "  ";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
