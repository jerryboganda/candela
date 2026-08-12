using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class BarcodePrintTemplateDAL
{
	[DebuggerNonUserCode]
	public BarcodePrintTemplateDAL()
	{
	}

	public bool Add(BarcodePrintTemplate objBPT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "INSERT INTO tblBarcodePrinterTemplate (bpDesc,bpPrinter,bpPrinterPort,bpLabelWidth,bpLabelHeight,bpBarType,bpColumn,bpXDistance ,bpBarX,bpBarY,bpBarHeight,bpBarReadable,bpBarRotation,bpBarNarrow,bpBarWide,bpMaxLength,bpBarWidth,  bpPrintAreaWidth, bpPrintAreaHeight, PrintLogo,Font, PrintRFID) Values (N'" + objBPT.TemplateName + "'," + Conversions.ToString(objBPT.BarcodePrinter) + ",N'" + objBPT.PrinterPort + "'," + Conversions.ToString(objBPT.LabelWidth) + "," + Conversions.ToString(objBPT.LabelHeight) + "," + Conversions.ToString(objBPT.BarcodeType) + "," + Conversions.ToString(objBPT.LabelColumns) + ",'" + objBPT.LabelXDistance + " '," + Conversions.ToString(objBPT.BarXPosition) + "," + Conversions.ToString(objBPT.BarYPosition) + "," + Conversions.ToString(objBPT.BarHeight) + ",'" + objBPT.BarReadable + "'," + Conversions.ToString(objBPT.BarRotation) + " ,'" + objBPT.BarNarrow + "'," + Conversions.ToString(objBPT.BarWide) + " , " + Conversions.ToString(objBPT.MaxLength) + " , " + Conversions.ToString(objBPT.BarWidth) + ", " + Conversions.ToString(objBPT.PrintAreaWidth) + ", " + Conversions.ToString(objBPT.PrintAreaHeight) + ", " + Conversions.ToString(Convert.ToByte(objBPT.PrintLogo)) + " ,  '" + objBPT.Font + "', " + Conversions.ToString(Convert.ToByte(objBPT.PrintRFID)) + ") Select Ident_Current('tblBarcodePrinterTemplate')";
			objBPT.TemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objBPT.ActivityLog.SQLType = "INSERT";
			objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplate";
			objBPT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			foreach (BarcodePrintTemplateDetail barcodeDetail in objBPT.BarcodeDetails)
			{
				text = "INSERT INTO [tblBarcodePrinterTemplateDetail] (bpID,bpLabelField,bpPrintOnLabel,isBold, bpXPosition,bpYPosition,bpFont,bpFontWidth,bpFontHeight,bpRotation,bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix)  Values (" + Conversions.ToString(objBPT.TemplateID) + ", '" + barcodeDetail.LabelField.Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(barcodeDetail.PrintOnLabel)) + " , " + Conversions.ToString(Convert.ToByte(barcodeDetail.isBold)) + " , " + Conversions.ToString(barcodeDetail.X) + " , " + Conversions.ToString(barcodeDetail.Y) + " , '" + barcodeDetail.Font + " ', " + barcodeDetail.FontWidth + ", " + barcodeDetail.FontHeight + " , " + barcodeDetail.Rotation + "," + Conversions.ToString(barcodeDetail.FieldWidth) + "," + Conversions.ToString(barcodeDetail.FieldHeight) + "," + Conversions.ToString(barcodeDetail.FieldLength) + ",'" + barcodeDetail.FieldPrefix + "')";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objBPT.ActivityLog.SQLType = "INSERT";
				objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplateDetail";
				objBPT.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			}
			objBPT.ActivityLog.FormAction = "Save";
			objBPT.ActivityLog.LogRef = Conversions.ToString(objBPT.TemplateID);
			objBPT.ActivityLog.RefType = "Template ID";
			UtilityDAL.BuildActivityLog(objBPT.ActivityLog, sqlTransaction);
			if (objBPT.BarcodePrinter != 3)
			{
				text = "INSERT INTO tblTemplateProductBarcode (barcode_name,image_name,rpt_file_name,is_active,max_Product_Code,with_size_color) VALUES (N'" + objBPT.TemplateName + "','" + objBPT.ImageName + "',N'" + Conversions.ToString(objBPT.TemplateID) + "',0," + Conversions.ToString(objBPT.MaxLength) + ",1) Select Ident_Current('tblTemplateProductBarcode')";
				short num = Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				text = "INSERT INTO tblTemplateProductBarcode (template_product_barcode_id, barcode_name,image_name,rpt_file_name,is_active,max_Product_Code,with_size_color) VALUES (" + Conversions.ToString((int)num) + " ,  N'" + objBPT.TemplateName + "','" + objBPT.ImageName + "',N'" + Conversions.ToString(objBPT.TemplateID) + "',0," + Conversions.ToString(objBPT.MaxLength) + ",1)";
				objBPT.ActivityLog.SQLType = "INSERT";
				objBPT.ActivityLog.TableName = "tblTemplateProductBarcode";
				objBPT.ActivityLog.SQL = text;
			}
			if (objBPT.UserInfo.GroupInfo.GroupType != 3)
			{
				UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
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

	public bool Update(BarcodePrintTemplate objBPT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE [tblBarcodePrinterTemplate] SET [bpDesc] = '" + objBPT.TemplateName + "' ,[bpPrinter] = " + Conversions.ToString(objBPT.BarcodePrinter) + " ,[bpPrinterPort] = N'" + objBPT.PrinterPort + "' ,[bpLabelWidth] = " + Conversions.ToString(objBPT.LabelWidth) + " ,[bpLabelHeight] = " + Conversions.ToString(objBPT.LabelHeight) + " ,[bpBarType] = " + Conversions.ToString(objBPT.BarcodeType) + " ,[bpColumn] = " + Conversions.ToString(objBPT.LabelColumns) + " ,[bpXDistance] = " + objBPT.LabelXDistance + " ,[bpBarX] = " + Conversions.ToString(objBPT.BarXPosition) + " ,[bpBarY] = " + Conversions.ToString(objBPT.BarYPosition) + " ,[bpBarHeight] = " + Conversions.ToString(objBPT.BarHeight) + " ,[bpBarReadable] = '" + objBPT.BarReadable + "' ,[bpBarRotation] = " + Conversions.ToString(objBPT.BarRotation) + " ,[bpBarNarrow] = " + objBPT.BarNarrow + " ,[bpBarWide] = " + Conversions.ToString(objBPT.BarWide) + " ,[bpMaxLength] = " + Conversions.ToString(objBPT.MaxLength) + " ,[bpBarWidth] = " + Conversions.ToString(objBPT.BarWidth) + " ,[bpPrintAreaWidth] = " + Conversions.ToString(objBPT.PrintAreaWidth) + " ,[bpPrintAreaHeight] = " + Conversions.ToString(objBPT.PrintAreaHeight) + " ,[PrintLogo] = " + Conversions.ToString(Convert.ToByte(objBPT.PrintLogo)) + " ,[Font] = '" + objBPT.Font + "' ,[PrintRFID] = '" + Conversions.ToString(objBPT.PrintRFID) + "' WHERE bpID = " + Conversions.ToString(objBPT.TemplateID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objBPT.ActivityLog.SQLType = "UPDATE";
			objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplate";
			objBPT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			foreach (BarcodePrintTemplateDetail barcodeDetail in objBPT.BarcodeDetails)
			{
				if (barcodeDetail.ID == 0)
				{
					text = "INSERT INTO [tblBarcodePrinterTemplateDetail] (bpID,bpLabelField,bpPrintOnLabel,isBold, bpXPosition,bpYPosition,bpFont,bpFontWidth,bpFontHeight,bpRotation,bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix)  Values (" + Conversions.ToString(objBPT.TemplateID) + ", '" + barcodeDetail.LabelField.Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(barcodeDetail.PrintOnLabel)) + " , " + Conversions.ToString(Convert.ToByte(barcodeDetail.isBold)) + " , " + Conversions.ToString(barcodeDetail.X) + " , " + Conversions.ToString(barcodeDetail.Y) + " , '" + barcodeDetail.Font + " ', " + barcodeDetail.FontWidth + ", " + barcodeDetail.FontHeight + " , " + barcodeDetail.Rotation + "," + Conversions.ToString(barcodeDetail.FieldWidth) + "," + Conversions.ToString(barcodeDetail.FieldHeight) + "," + Conversions.ToString(barcodeDetail.FieldLength) + ",'" + barcodeDetail.FieldPrefix + "')";
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objBPT.ActivityLog.SQLType = "INSERT";
					objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplateDetail";
					objBPT.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
				}
				else
				{
					text = "UPDATE [tblBarcodePrinterTemplateDetail] Set [bpLabelField] = '" + barcodeDetail.LabelField.Replace("'", "''") + "' ,[bpPrintOnLabel] = " + Conversions.ToString(Convert.ToByte(barcodeDetail.PrintOnLabel)) + " ,[isBold] = " + Conversions.ToString(Convert.ToByte(barcodeDetail.isBold)) + " ,[bpXPosition] = " + Conversions.ToString(barcodeDetail.X) + " ,[bpYPosition] = " + Conversions.ToString(barcodeDetail.Y) + " ,[bpFont] = '" + barcodeDetail.Font + "' ,[bpFontWidth] = " + barcodeDetail.FontWidth + " ,[bpFontHeight] = " + barcodeDetail.FontHeight + " ,[bpRotation] = " + barcodeDetail.Rotation + " ,[bpFieldWidth] = " + Conversions.ToString(barcodeDetail.FieldWidth) + " ,[bpFieldHeight] = " + Conversions.ToString(barcodeDetail.FieldHeight) + " ,[bpFieldLength] = " + Conversions.ToString(barcodeDetail.FieldLength) + " ,[bpPrefix] = '" + barcodeDetail.FieldPrefix + "' WHERE bpDetailID = " + Conversions.ToString(barcodeDetail.ID);
					string commandText3 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
			}
			objBPT.ActivityLog.SQLType = "UPDATE";
			objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplateDetail";
			objBPT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			if (objBPT.BarcodePrinter != 3)
			{
				if (CheckEntryInBarcodeTemplate(objBPT.TemplateID))
				{
					text = "INSERT INTO tblTemplateProductBarcode (barcode_name,image_name,rpt_file_name,is_active, max_Product_Code, with_size_color) VALUES (N'" + objBPT.TemplateName + "','" + objBPT.ImageName + "',N'" + Conversions.ToString(objBPT.TemplateID) + "',0," + Conversions.ToString(objBPT.MaxLength) + ",0) Select Ident_Current('tblTemplateProductBarcode')";
					short num = Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
					text = "INSERT INTO tblTemplateProductBarcode (template_product_barcode_id , barcode_name,image_name,rpt_file_name,is_active, max_Product_Code, with_size_color) VALUES (" + Conversions.ToString((int)num) + " ,  N'" + objBPT.TemplateName + "','" + objBPT.ImageName + "',N'" + Conversions.ToString(objBPT.TemplateID) + "',0," + Conversions.ToString(objBPT.MaxLength) + ",0)";
					objBPT.ActivityLog.SQLType = "INSERT";
					objBPT.ActivityLog.TableName = "tblTemplateProductBarcode";
					objBPT.ActivityLog.SQL = text;
					if (objBPT.UserInfo.GroupInfo.GroupType != 3)
					{
						UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
					}
				}
				else
				{
					text = "UPDATE tblTemplateProductBarcode Set Barcode_name=N'" + objBPT.TemplateName + "',image_name = '" + objBPT.ImageName + "', max_Product_Code =  " + Conversions.ToString(objBPT.MaxLength) + " Where rpt_file_name=N'" + Conversions.ToString(objBPT.TemplateID) + "'";
					string commandText4 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
					objBPT.ActivityLog.SQLType = "UPDATE";
					objBPT.ActivityLog.TableName = "tblTemplateProductBarcode";
					objBPT.ActivityLog.SQL = text;
					if (objBPT.UserInfo.GroupInfo.GroupType != 3)
					{
						UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
					}
				}
			}
			objBPT.ActivityLog.FormAction = "Update";
			objBPT.ActivityLog.RefType = "Template ID";
			objBPT.ActivityLog.LogRef = Conversions.ToString(objBPT.TemplateID);
			UtilityDAL.BuildActivityLog(objBPT.ActivityLog, sqlTransaction);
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

	public bool Deleted(BarcodePrintTemplate objBPT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblBarcodePrinterTemplate WHERE bpID=" + Conversions.ToString(objBPT.TemplateID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objBPT.ActivityLog.SQLType = "DELETE";
			objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplate";
			objBPT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblBarcodePrinterTemplateDetail WHERE bpID=" + Conversions.ToString(objBPT.TemplateID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objBPT.ActivityLog.SQLType = "DELETE";
			objBPT.ActivityLog.TableName = "tblBarcodePrinterTemplateDetail";
			objBPT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
			objBPT.ActivityLog.FormAction = "Delete";
			objBPT.ActivityLog.RefType = "Template ID";
			objBPT.ActivityLog.LogRef = Conversions.ToString(objBPT.TemplateID);
			UtilityDAL.BuildActivityLog(objBPT.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblTemplateProductBarcode Where rpt_file_name=N'" + Conversions.ToString(objBPT.TemplateID) + "'";
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			objBPT.ActivityLog.SQLType = "DELETE";
			objBPT.ActivityLog.TableName = "tblTemplateProductBarcode";
			objBPT.ActivityLog.SQL = text;
			if (objBPT.UserInfo.GroupInfo.GroupType != 3)
			{
				UtilityDAL.BuildSQLLog(objBPT.ActivityLog, sqlTransaction);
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

	public DataTable GetAllRecord(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT bpID [Template ID],bpDesc [Template Name],Case bpPrinter when 0 then 'TCS Barcode Printer' when 1 then 'Zebera Barcode Printer (ZPL)' when 2 then 'Zebera Barcode Printer (EPL)' End [Printer],Case bpBarType when 0 then 'Code39' when 1 then 'Code128' when 2 then 'EAN13' when 3 then 'EAN8' End [Barcode Type],Convert(varchar(7),bpLabelWidth) + ' X ' + Convert(varchar(7),bpLabelHeight) [Label Size],bpColumn [Label Column], bpMaxLength as [Max Length] FROM tblBarcodePrinterTemplate order By bpID desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
		}
	}

	public DataRow RetrieveRecord(int TemplateID)
	{
		try
		{
			string text = "SELECT * FROM tblBarcodePrinterTemplate Where bpID=" + Conversions.ToString(TemplateID);
			text = "SELECT [bpID],[bpDesc],[bpPrinter],[bpPrinterPort],[bpLabelWidth],[bpLabelHeight],[bpBarType],[bpColumn],[bpXDistance],[bpBarX],[bpBarY],[bpBarHeight],[bpBarReadable]  ,[bpBarRotation],[bpBarNarrow],[bpBarWide],[bpMaxLength],[bpBarWidth],[bpPrintAreaWidth],[bpPrintAreaHeight],isNUll(PrintLogo,0) [PrintLogo],isNull(Font,'Microsoft Sans Serif') [Font], isnull(PrintRFID,0) [PrintRFID]  FROM [tblBarcodePrinterTemplate] Where bpID=" + Conversions.ToString(TemplateID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0];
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool IsValidateForSave(BarcodePrintTemplate objBTP)
	{
		try
		{
			if (DuplicateTemplateName(objBTP.TemplateID, objBTP.TemplateName))
			{
				throw new Exception("Template Name already exist");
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

	public static bool DuplicateTemplateName(int TemplateID, string TemplateName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "SELECT * FROM tblBarcodePrinterTemplate Where (bpID <>'" + Conversions.ToString(TemplateID) + "') And (bpDesc=N'" + TemplateName + "')";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CheckEntryInBarcodeTemplate(int TemplateID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "SELECT * FROM tblTemplateProductBarcode Where (rpt_file_name=N'" + Conversions.ToString(TemplateID) + "')";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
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
}
