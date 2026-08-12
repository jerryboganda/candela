using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class GenerateReportAlertsDal
{
	private enum FormsEnum
	{
		frmAtsInventorySnapshot,
		rptDayWiseSaleReport,
		frmRptGrnReport,
		rptShopWiseSalesReport,
		frmArticleMovementReportMultipleShop,
		rptSalesAndStock
	}
	public enum EnumAlertsSequence
	{
		Daily,
		Weekly,
		Monthly
	}

	private List<string> AlertIds;

	public GenerateReportAlertsDal()
	{
		AlertIds = new List<string>();
	}

	private object ExcelExport(DataTable MyDataTable, string FileName)
	{
		checked
		{
			if (MyDataTable != null && MyDataTable.Columns.Count != 0)
			{
				object obj = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				if (obj == null)
				{
					Interaction.MsgBox("It appears that Excel is not installed on this machine. This operation requires MS Excel to be installed on this machine.", MsgBoxStyle.Critical);
					return null;
				}
				object obj2 = obj;
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj2, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSet(obj2, null, "SheetsInNewWorkbook", new object[1] { 1 }, null, null);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj2, null, "Worksheets", new object[1] { 1 }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				int num = 1;
				foreach (DataColumn column in MyDataTable.Columns)
				{
					object instance = obj2;
					object[] array = new object[2] { 1, num };
					object[] arguments = array;
					bool[] array2 = new bool[2] { false, true };
					object instance2 = NewLateBinding.LateGet(instance, null, "Cells", arguments, null, null, array2);
					if (array2[1])
					{
						num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					NewLateBinding.LateSetComplex(instance2, null, "Value", new object[1] { column.Caption }, null, null, OptimisticSet: false, RValueBase: true);
					object instance3 = obj2;
					array = new object[2] { 1, num };
					object[] arguments2 = array;
					array2 = new bool[2] { false, true };
					object instance4 = NewLateBinding.LateGet(instance3, null, "Cells", arguments2, null, null, array2);
					if (array2[1])
					{
						num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
					}
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					num++;
				}
				num = 2;
				foreach (DataRow row in MyDataTable.Rows)
				{
					int num2 = 1;
					foreach (DataColumn column2 in MyDataTable.Columns)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.ColumnName, "rowguid", TextCompare: true) != 0)
						{
							object instance5 = obj2;
							object[] array = new object[2] { num, num2 };
							object[] arguments3 = array;
							bool[] array2 = new bool[2] { true, true };
							object instance6 = NewLateBinding.LateGet(instance5, null, "Cells", arguments3, null, null, array2);
							if (array2[0])
							{
								num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
							}
							if (array2[1])
							{
								num2 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							NewLateBinding.LateSetComplex(instance6, null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(row[column2.ColumnName]) }, null, null, OptimisticSet: false, RValueBase: true);
							num2++;
						}
					}
					num++;
				}
				obj2 = null;
				if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(obj)))
				{
					if (File.Exists(FileName))
					{
						File.Delete(FileName);
					}
					object instance7 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Workbooks", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null);
					object[] array3 = new object[2] { true, FileName };
					object[] arguments4 = array3;
					bool[] array2 = new bool[2] { false, true };
					NewLateBinding.LateCall(instance7, null, "Close", arguments4, null, null, array2, IgnoreReturn: true);
					if (array2[1])
					{
						FileName = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(string));
					}
					NewLateBinding.LateCall(obj, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
					obj = null;
				}
				return obj;
			}
			object result = default(object);
			return result;
		}
	}

	public void CSVExport(DataTable MyDataTable, string FileName)
	{
		checked
		{
			StreamWriter streamWriter = default(StreamWriter);
			try
			{
				if (MyDataTable == null || MyDataTable.Columns.Count == 0 || 1 == 0 || FileName.Length <= 0)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				streamWriter = (File.Exists(FileName) ? new StreamWriter(FileName) : new StreamWriter(FileName));
				StringBuilder stringBuilder2 = stringBuilder;
				object obj = "";
				int num = MyDataTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, Strings.Replace(MyDataTable.Columns[num2].Caption, ",", "", 1, -1, CompareMethod.Text)), ", ");
					num2++;
				}
				stringBuilder2.AppendLine(Conversions.ToString(obj));
				int num5 = MyDataTable.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					obj = "";
					int num8 = MyDataTable.Columns.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, Strings.Replace(MyDataTable.Rows[num6][num9].ToString(), ",", "", 1, -1, CompareMethod.Text)), ", ");
						num9++;
					}
					stringBuilder2.AppendLine(Conversions.ToString(obj));
					num6++;
				}
				stringBuilder2 = null;
				streamWriter.Write(stringBuilder.ToString());
				streamWriter.AutoFlush = true;
				streamWriter.Flush();
				stringBuilder = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
					streamWriter.Dispose();
				}
			}
		}
	}

	public void GenerateInventorySnapshot(string FileName)
	{
	}

	public string AutoGnerateAlerts(string path)
	{
		int num = 0;
		checked
		{
			try
			{
				string text = "false";
				object obj = DateTime.Today.TimeOfDay;
				SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
				AlertIds.Clear();
				string selectCommandText = "SELECT     * FROM         tblAlertsMaster where GeneratedStatus = '" + text + "' and Convert(Datetime, convert(varchar, GETDATE(), 102) + ' '  + CONVERT(VARCHAR(8),CONVERT(Datetime,GeneratedTime),108)) <= GETDATE() ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable("AlertsTable");
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					DataTable dataTable2 = dataTable;
					num = 1;
					int num2 = dataTable2.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Daily"].ToString(), "True", TextCompare: true) == 0)
						{
							string text2 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text2.Length > 0)
							{
								string[] array = text2.Split(',');
								AlertIds.Add(dataTable2.Rows[num3]["Alert_id"].ToString());
								string[] array2 = array;
								foreach (string inputStr in array2)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Daily.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Weekly"].ToString(), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Enum.GetName(typeof(DayOfWeek), DateAndTime.Today.DayOfWeek), systemConfigurationDAL.GetByKey("AlertWeekDay"), TextCompare: true) == 0))
						{
							string text3 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text3.Length > 0)
							{
								string[] array3 = text3.Split(',');
								string[] array4 = array3;
								foreach (string inputStr2 in array4)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr2)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Weekly.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Monthly"].ToString(), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DateAndTime.Today.Day.ToString(), systemConfigurationDAL.GetByKey("AlertMonthDay").ToString(), TextCompare: true) == 0))
						{
							string text4 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text4.Length > 0)
							{
								string[] array5 = text4.Split(',');
								string[] array6 = array5;
								foreach (string inputStr3 in array6)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr3)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Monthly.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						num3++;
					}
					dataTable2 = null;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					selectCommandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt") + "'  WHERE config_name = 'Alert_Generated_Date'";
					string commandText = selectCommandText;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					sqlTransaction.Commit();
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
				setStatusOfReports();
				if (num > 0)
				{
					return "Reports generated sucessfully";
				}
				return " ";
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	public string ManualGenerateAlerts(string path)
	{
		int num = 0;
		checked
		{
			try
			{
				string text = "false";
				SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
				AlertIds.Clear();
				string selectCommandText = "SELECT     * FROM         tblAlertsMaster where GeneratedStatus = '" + text + "' ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable("AlertsTable");
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					DataTable dataTable2 = dataTable;
					num = 1;
					int num2 = dataTable2.Rows.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Daily"].ToString(), "True", TextCompare: true) == 0)
						{
							string text2 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text2.Length > 0)
							{
								string[] array = text2.Split(',');
								AlertIds.Add(dataTable2.Rows[num3]["Alert_id"].ToString());
								string[] array2 = array;
								foreach (string inputStr in array2)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Daily.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Weekly"].ToString(), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Enum.GetName(typeof(DayOfWeek), DateAndTime.Today.DayOfWeek), systemConfigurationDAL.GetByKey("AlertWeekDay"), TextCompare: true) == 0))
						{
							string text3 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text3.Length > 0)
							{
								string[] array3 = text3.Split(',');
								string[] array4 = array3;
								foreach (string inputStr2 in array4)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr2)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Weekly.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[num3]["Monthly"].ToString(), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DateAndTime.Today.Day.ToString(), systemConfigurationDAL.GetByKey("AlertMonthDay").ToString(), TextCompare: true) == 0))
						{
							string text4 = dataTable2.Rows[num3]["report_template_list"].ToString();
							if (text4.Length > 0)
							{
								string[] array5 = text4.Split(',');
								string[] array6 = array5;
								foreach (string inputStr3 in array6)
								{
									GenerateReports((int)Math.Round(Conversion.Val(inputStr3)), dataTable2.Rows[num3]["user_list"].ToString(), EnumAlertsSequence.Monthly.ToString(), path, Conversions.ToInteger(dataTable2.Rows[num3]["Alert_id"]));
								}
							}
						}
						num3++;
					}
					dataTable2 = null;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					selectCommandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt") + "'  WHERE config_name = 'Alert_Generated_Date'";
					string commandText = selectCommandText;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					sqlTransaction.Commit();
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
				setStatusOfReports();
				if (num > 0)
				{
					return "Reports generated sucessfully";
				}
				return " ";
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	public void setStatusOfReports()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		object right = "true";
		if (AlertIds.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (string alertId in AlertIds)
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblAlertsMaster set GeneratedStatus='", right), "' where alert_id="), alertId), ""));
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			}
			sqlTransaction.Commit();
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
	}

	public void GenerateReports(int TemplateId, string userIds, string Sequence, string path, int AlertID)
	{
		try
		{
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable("Select * From tblReportTemplateMain Where TEMPLATE_MAIN_ID = " + Conversions.ToString(TemplateId)).Copy();
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			DataTable dataTable2 = dataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.frmAtsInventorySnapshot.ToString(), TextCompare: true) == 0)
			{
				AtsInventorySnapshotDal atsInventorySnapshotDal = new AtsInventorySnapshotDal();
				int num = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " Inventory Snapshot Report", Sequence + " Inventory Snapshot Report as on " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num) + ".csv";
				if (Conversions.ToBoolean(dataTable2.Rows[0]["Date_type_range_flag_to"]))
				{
					int num2 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime toDate = CBOCollectionDAL.GetServerDateTime().AddDays(num2);
					CSVExport(atsInventorySnapshotDal.GetRecords(toDate, Conversions.ToInteger(dataTable2.Rows[0]["Shops"].ToString()), dataTable2.Rows[0]["advance_query"].ToString(), Conversions.ToString(Value: true)), fileName);
				}
				else
				{
					CSVExport(atsInventorySnapshotDal.GetRecords(Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString()), Conversions.ToInteger(dataTable2.Rows[0]["Shops"].ToString()), dataTable2.Rows[0]["advance_query"].ToString(), Conversions.ToString(Value: true)), fileName);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.rptDayWiseSaleReport.ToString(), TextCompare: true) == 0)
			{
				ShopSalesReportDAL shopSalesReportDAL = new ShopSalesReportDAL();
				int num3 = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " Day Wise Sales Report", Sequence + " Day Wise Sales Report as on " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num3) + ".csv";
				bool flag = Conversions.ToBoolean(dataTable2.Rows[0]["Date_Type_Range_Flag_From"]);
				bool flag2 = Conversions.ToBoolean(dataTable2.Rows[0]["Date_type_range_flag_to"]);
				if ((!flag2 && !flag) ? true : false)
				{
					CSVExport(shopSalesReportDAL.GetDayWiseShopSalesReportData(Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString()), Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString()), dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else if ((flag && !flag2) ? true : false)
				{
					int num4 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
					DateTime fromDate = CBOCollectionDAL.GetServerDateTime().AddDays(num4);
					CSVExport(shopSalesReportDAL.GetDayWiseShopSalesReportData(fromDate, Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString()), dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else if ((!flag && flag2) ? true : false)
				{
					int num5 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime toDate2 = CBOCollectionDAL.GetServerDateTime().AddDays(num5);
					CSVExport(shopSalesReportDAL.GetDayWiseShopSalesReportData(Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString()), toDate2, dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else
				{
					int num6 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
					DateTime fromDate2 = CBOCollectionDAL.GetServerDateTime().AddDays(num6);
					int num7 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime toDate3 = CBOCollectionDAL.GetServerDateTime().AddDays(num7);
					CSVExport(shopSalesReportDAL.GetDayWiseShopSalesReportData(fromDate2, toDate3, dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.frmRptGrnReport.ToString(), TextCompare: true) == 0)
			{
				RptGRNReportDal rptGRNReportDal = new RptGRNReportDal();
				int num8 = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " GRN Item Wise Report", Sequence + " GRN Item Wise Report as on " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num8) + ".csv";
				RptGrnReport rptGrnReport = new RptGrnReport();
				rptGrnReport.ItemWise = 1;
				rptGrnReport.ShopIDs = dataTable2.Rows[0]["Shops"].ToString();
				rptGrnReport.vendorIDs = "";
				rptGrnReport.LineItemIDs = "";
				rptGrnReport.ProductCode = "";
				bool flag3 = Conversions.ToBoolean(dataTable2.Rows[0]["Date_Type_Range_Flag_From"]);
				bool flag4 = Conversions.ToBoolean(dataTable2.Rows[0]["Date_type_range_flag_to"]);
				if ((!flag4 && !flag3) ? true : false)
				{
					if ((dataTable2.Rows[0].IsNull("from_date") && dataTable2.Rows[0].IsNull("to_date")) ? true : false)
					{
						rptGrnReport.ApplyDate = 0;
					}
					else
					{
						rptGrnReport.FromDate = Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString());
						rptGrnReport.ToDate = Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString());
						rptGrnReport.ApplyDate = 1;
					}
				}
				else if ((flag3 && !flag4) ? true : false)
				{
					if (dataTable2.Rows[0].IsNull("to_date"))
					{
						rptGrnReport.ApplyDate = 0;
					}
					else
					{
						int num9 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
						DateTime dateTime = CBOCollectionDAL.GetServerDateTime().AddDays(num9);
						rptGrnReport.FromDate = dateTime;
						rptGrnReport.ToDate = Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString());
						rptGrnReport.ApplyDate = 1;
					}
				}
				else if ((!flag3 && flag4) ? true : false)
				{
					if (dataTable2.Rows[0].IsNull("from_date"))
					{
						rptGrnReport.ApplyDate = 0;
					}
					else
					{
						int num10 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
						DateTime dateTime2 = CBOCollectionDAL.GetServerDateTime().AddDays(num10);
						rptGrnReport.FromDate = Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString());
						rptGrnReport.ToDate = dateTime2;
						rptGrnReport.ApplyDate = 1;
					}
				}
				else
				{
					int num11 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
					DateTime dateTime3 = CBOCollectionDAL.GetServerDateTime().AddDays(num11);
					int num12 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime dateTime4 = CBOCollectionDAL.GetServerDateTime().AddDays(num12);
					rptGrnReport.FromDate = dateTime3.Date;
					rptGrnReport.ToDate = dateTime4.Date;
					rptGrnReport.ApplyDate = 1;
				}
				CSVExport(rptGRNReportDal.GetRecords(rptGrnReport), fileName);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.rptShopWiseSalesReport.ToString(), TextCompare: true) == 0)
			{
				rptShopWiseSalesReportDal rptShopWiseSalesReportDal2 = new rptShopWiseSalesReportDal();
				int num13 = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " Shop Wise Sales Summary Report", Sequence + " Shop Wise Sales Summary Report as on " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num13) + ".csv";
				bool flag5 = Conversions.ToBoolean(dataTable2.Rows[0]["Date_Type_Range_Flag_From"]);
				bool flag6 = Conversions.ToBoolean(dataTable2.Rows[0]["Date_type_range_flag_to"]);
				if ((!flag6 && !flag5) ? true : false)
				{
					CSVExport(rptShopWiseSalesReportDal2.GetRecords(Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString()), Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString()), dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else if ((flag5 && !flag6) ? true : false)
				{
					int num14 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
					DateTime fromDate3 = CBOCollectionDAL.GetServerDateTime().AddDays(num14);
					CSVExport(rptShopWiseSalesReportDal2.GetRecords(fromDate3, Conversions.ToDate(dataTable2.Rows[0]["to_date"].ToString()), dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else if ((!flag5 && flag6) ? true : false)
				{
					int num15 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime toDate4 = CBOCollectionDAL.GetServerDateTime().AddDays(num15);
					CSVExport(rptShopWiseSalesReportDal2.GetRecords(Conversions.ToDate(dataTable2.Rows[0]["from_date"].ToString()), toDate4, dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
				else
				{
					int num16 = Conversions.ToInteger(dataTable2.Rows[0]["Relative_days_from"]);
					DateTime fromDate4 = CBOCollectionDAL.GetServerDateTime().AddDays(num16);
					int num17 = Conversions.ToInteger(dataTable2.Rows[0]["relative_days_to"]);
					DateTime toDate5 = CBOCollectionDAL.GetServerDateTime().AddDays(num17);
					CSVExport(rptShopWiseSalesReportDal2.GetRecords(fromDate4, toDate5, dataTable2.Rows[0]["Shops"].ToString(), dataTable2.Rows[0]["advance_query"].ToString()), fileName);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.frmArticleMovementReportMultipleShop.ToString(), TextCompare: true) == 0)
			{
				ArticleMovementSingleShopDAL articleMovementSingleShopDAL = new ArticleMovementSingleShopDAL();
				int num18 = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " Article Movement Report ", Sequence + " Article Movement Report as on " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num18) + ".csv";
				CSVExport(articleMovementSingleShopDAL.getRecords(Conversions.ToInteger(dataTable2.Rows[0]["TEMPLATE_MAIN_ID"].ToString())), fileName);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0]["REPORT_REFERENCE"].ToString(), FormsEnum.rptSalesAndStock.ToString(), TextCompare: true) == 0)
			{
				SalesAndStockDAL salesAndStockDAL = new SalesAndStockDAL();
				int num19 = AddMessageLog(getUsersList(userIds, "E-Mail"), Sequence + " Sales And Stock Report ", Sequence + " As On " + Conversions.ToString(DateTime.Now), path, "E-Mail", AlertID);
				string fileName = path + "\\" + Conversions.ToString(num19) + ".csv";
				CSVExport(salesAndStockDAL.getRecords(Conversions.ToInteger(dataTable2.Rows[0]["TEMPLATE_MAIN_ID"].ToString())), fileName);
			}
			dataTable2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string getUsersList(string UserIds, string TypeofList)
	{
		try
		{
			DALReports dALReports = new DALReports();
			string text = string.Empty;
			DataTable dataTable = dALReports.GetDataTable("select * from TblSecurityUser where user_id in (" + UserIds + ")");
			foreach (DataRow row in dataTable.Rows)
			{
				if (Regex.IsMatch(row["user_email"].ToString(), "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$"))
				{
					text = text + row["user_email"].ToString() + "; ";
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int AddMessageLog(string MessageTo, string MessageTitle, string MessageBody, string Attachment_Path, string MessageType, int AlertID)
	{
		try
		{
			string commandText = "INSERT INTO tblAlertMessages  (Message_To, Message_Title, Message_Body, Message_Type,MasterID)  VALUES('" + MessageTo + "','" + MessageTitle + "' ,'" + MessageBody + "'  ,'" + MessageType + "'," + Conversions.ToString(AlertID) + " ) Select Ident_Current('tblAlertMessages')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "Update tblAlertMessages set Attachment_Path = '" + Attachment_Path + "\\" + Conversions.ToString(num) + ".csv' where Message_Log_ID = " + Conversions.ToString(num);
			DALReports dALReports = new DALReports();
			dALReports.ExecuteQuery(commandText);
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
