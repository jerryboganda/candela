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
public class CutPieceDiscountDAL
{
	[DebuggerNonUserCode]
	public CutPieceDiscountDAL()
	{
	}

	public DataTable GetAll(string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataColumn column = new DataColumn("SrNo", typeof(int));
				DataColumn column2 = new DataColumn("StartRange", typeof(double));
				DataColumn column3 = new DataColumn("EndRange", typeof(double));
				DataColumn column4 = new DataColumn("Discount", typeof(double));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				dataTable.Columns.Add(column3);
				dataTable.Columns.Add(column4);
				string text = "";
				string commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'CutPiece_Discount'";
				text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0)
				{
					string[] array = text.Split('|');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string[] array2 = array[num2].Split(',');
						DataRow dataRow = dataTable.NewRow();
						dataRow["SrNo"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: true) == 0, 0, array2[0].ToString()));
						dataRow["StartRange"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[1].ToString(), "", TextCompare: true) == 0, 0, array2[1].ToString()));
						dataRow["EndRange"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[2].ToString(), "", TextCompare: true) == 0, 0, array2[2].ToString()));
						dataRow["Discount"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[3].ToString(), "", TextCompare: true) == 0, 0, array2[3].ToString()));
						dataTable.Rows.Add(dataRow);
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool Update(string strCutPieceDiscount, long lngShopId, long lngUserId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "SELECT config_id FROM tblRCMSConfiguration  WHERE config_name = 'CutPiece_Discount'";
			int num = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))));
			int num2 = 133;
			if (num == 0)
			{
				commandText = "INSERT INTO tblRCMSConfiguration(config_no, config_name, config_value) VALUES(" + Conversions.ToString(num2) + ", 'CutPiece_Discount', '" + strCutPieceDiscount + "') Select Ident_Current('tblRCMSConfiguration')";
				short num3 = Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblRCMSConfiguration(config_id , config_no, config_name, config_value) VALUES(" + Conversions.ToString((int)num3) + " ,  " + Conversions.ToString(num2) + ", 'CutPiece_Discount', '" + strCutPieceDiscount + "')";
				ActivityLog activityLog = new ActivityLog();
				activityLog.FormAction = "Save";
				activityLog.ShopID = -1;
				activityLog.ScreenTitle = "CutPiece Discount";
				activityLog.LogGroup = "Configuration";
				activityLog.UserID = checked((int)lngUserId);
				activityLog.LogRef = Conversions.ToString(num2);
				activityLog.RefType = "RCMS Key";
				UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
				activityLog.SQL = commandText;
				activityLog.SQLType = "SAVE";
				activityLog.TableName = "tblRCMSConfiguration";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				commandText = "insert into tblrcmsconfiguration(config_id , config_no, config_name, config_value, candela_client_id) values(" + Conversions.ToString((int)num3) + " ,  " + Conversions.ToString(num2) + ", 'CutPiece_Discount', '" + strCutPieceDiscount + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
				activityLog.SQL = commandText;
				activityLog.SQLType = "SAVE";
				activityLog.TableName = "tblRCMSConfiguration";
				UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
			}
			else
			{
				commandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + strCutPieceDiscount + "' WHERE config_name = 'CutPiece_Discount'";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				ActivityLog activityLog2 = new ActivityLog();
				activityLog2.FormAction = "Update";
				activityLog2.ShopID = -1;
				activityLog2.ScreenTitle = "CutPiece Discount";
				activityLog2.LogGroup = "Configuration";
				activityLog2.UserID = checked((int)lngUserId);
				activityLog2.LogRef = Conversions.ToString(num2);
				activityLog2.RefType = "RCMS Key";
				UtilityDAL.BuildActivityLog(activityLog2, sqlTransaction);
				activityLog2.SQL = commandText;
				activityLog2.SQLType = "UPDATE";
				activityLog2.TableName = "tblRCMSConfiguration";
				UtilityDAL.BuildSQLLog(activityLog2, sqlTransaction);
				commandText = "update tblrcmsconfiguration set  config_value = '" + strCutPieceDiscount + "' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and config_name = 'CutPiece_Discount'";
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
}
