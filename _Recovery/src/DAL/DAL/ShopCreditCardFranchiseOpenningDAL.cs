using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopCreditCardFranchiseOpenningDAL
{
	[DebuggerNonUserCode]
	public ShopCreditCardFranchiseOpenningDAL()
	{
	}

	public bool Add(List<ShopCreditCardFranchiseOpenning> objTPS)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objTPS, sqlTransaction);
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

	public bool Add(List<ShopCreditCardFranchiseOpenning> objTPS, SqlTransaction trans)
	{
		Application.DoEvents();
		Application.DoEvents();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmShopOpenningBalanceForCreditCardAndFrenchise", objTPS.Count, "Inserting Opening Balances");
		frmProgressBar_Dynamic2.Show();
		checked
		{
			try
			{
				foreach (ShopCreditCardFranchiseOpenning objTP in objTPS)
				{
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					string strSql = "Select SDR_ID from tblShopDailyReport Where Shop_ID=" + Conversions.ToString(objTP.ShopID) + " And SDR_Date=(Select Max(SDR_Date) from tblShopDailyReport Where Shop_ID=" + Conversions.ToString(objTP.ShopID) + ")";
					DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
					if (dataRow != null)
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Update tblShopDailyReport Set Physical_Cash_5=" + Conversions.ToString(objTP.CreditCard), " Where SDR_ID="), dataRow["SDR_ID"]));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
						objTP.ActivityLog.SQLType = "Update";
						objTP.ActivityLog.TableName = "tblShopDailyReport";
						objTP.ActivityLog.SQL = strSql;
						objTP.ActivityLog.ShopID = objTP.ShopID;
						UtilityDAL.BuildSQLLog(objTP.ActivityLog, trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objTP.OwnerShop, "2", TextCompare: true) != 0)
						{
							strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Update tblDefShopOpenBalance Set frenchise_closing_PayableTo_Ho=" + Conversions.ToString(objTP.Frenchise), " Where sdr_ref_ID="), dataRow["SDR_ID"]));
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							objTP.ActivityLog.SQLType = "Update";
							objTP.ActivityLog.TableName = "tblDefShopOpenBalance";
							objTP.ActivityLog.SQL = strSql;
							objTP.ActivityLog.ShopID = objTP.ShopID;
							UtilityDAL.BuildSQLLog(objTP.ActivityLog, trans);
						}
					}
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				return true;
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
	}
}
