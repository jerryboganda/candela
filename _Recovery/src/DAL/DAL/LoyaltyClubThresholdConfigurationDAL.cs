using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class LoyaltyClubThresholdConfigurationDAL
{
	[DebuggerNonUserCode]
	public LoyaltyClubThresholdConfigurationDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = " Select tbldefmembertypes.member_type_id as ID,field_name as [Card Types], isnull(UpgradeToType,0) as [Upgrade To], isnull(UpgradationPoints,0) as [Upgradation Threshold Points] , isnull(BonusPointPer,0) as [Bonus Points %], ";
			text += " isnull(CardDuplicationPoints,0) as [Duplicate Card Deduction Points] ";
			text += " from tbldefmembertypes left outer join ";
			text += " tblDefLoyaltyClubThershold on tblDefLoyaltyClubThershold.member_type_id= tbldefmembertypes.member_type_id order by sort_order";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetAllMemberTypes(string strCondition = "")
	{
		try
		{
			string selectCommandText = " Select member_type_id as [Member Type ID],field_name as [Member Type Name] from tbldefMemberTypes order by sort_order";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			DataRow dataRow = dataTable.NewRow();
			dataRow["Member Type ID"] = 0;
			dataRow["Member Type Name"] = "---Select---";
			dataTable.Rows.InsertAt(dataRow, 0);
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

	public bool Update(List<LoyaltyClubThresholdConfiguration> objThresholds)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (LoyaltyClubThresholdConfiguration objThreshold in objThresholds)
			{
				string commandText = " Select ThersholdID from tblDefLoyaltyClubThershold where member_type_id = " + Conversions.ToString(objThreshold.member_type_id) + "";
				if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))) == 0)
				{
					commandText = "INSERT INTO tblDefLoyaltyClubThershold (member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, CreationDate)  VALUES ( " + Conversions.ToString(objThreshold.member_type_id) + ", " + Conversions.ToString(objThreshold.UpgradationPoints) + ", " + Conversions.ToString(objThreshold.UpgradeTo) + ", " + Conversions.ToString(objThreshold.BonusPointsPer) + ", " + Conversions.ToString(objThreshold.CardDuplicationPoints) + ",GetDate())  Select Ident_Current('tblDefLoyaltyClubThershold')";
					objThreshold.ThersholdID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblDefLoyaltyClubThershold ( ThersholdID, member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, CreationDate)  VALUES (" + Conversions.ToString(objThreshold.ThersholdID) + "," + Conversions.ToString(objThreshold.member_type_id) + ", " + Conversions.ToString(objThreshold.UpgradationPoints) + ", " + Conversions.ToString(objThreshold.UpgradeTo) + ", " + Conversions.ToString(objThreshold.BonusPointsPer) + "," + Conversions.ToString(objThreshold.CardDuplicationPoints) + ", GetDate()) ";
					objThreshold.ActivityLog.SQLType = "INSERT";
					objThreshold.ActivityLog.TableName = "tblDefLoyaltyClubThershold";
					objThreshold.ActivityLog.SQL = commandText;
					objThreshold.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objThreshold.ActivityLog, sqlTransaction);
					objThreshold.ActivityLog.FormAction = "Save";
					objThreshold.ActivityLog.LogRef = Conversions.ToString(objThreshold.ThersholdID);
					objThreshold.ActivityLog.RefType = "Threshold ID";
					UtilityDAL.BuildActivityLog(objThreshold.ActivityLog, sqlTransaction);
				}
				else
				{
					commandText = "UPDATE tblDefLoyaltyClubThershold SET  UpgradationPoints = " + Conversions.ToString(objThreshold.UpgradationPoints) + ",  BonusPointPer = " + Conversions.ToString(objThreshold.BonusPointsPer) + ",  CardDuplicationPoints = " + Conversions.ToString(objThreshold.CardDuplicationPoints) + ",   UpgradeToType = " + Conversions.ToString(objThreshold.UpgradeTo) + ",   ModificationDate= GetDate() WHERE member_type_id = " + Conversions.ToString(objThreshold.member_type_id);
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
					objThreshold.ActivityLog.SQLType = "UPDATE";
					objThreshold.ActivityLog.TableName = "tblDefLoyaltyClubThershold";
					objThreshold.ActivityLog.SQL = commandText;
					objThreshold.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objThreshold.ActivityLog, sqlTransaction);
					objThreshold.ActivityLog.FormAction = "Update";
					objThreshold.ActivityLog.LogRef = Conversions.ToString(objThreshold.member_type_id);
					objThreshold.ActivityLog.RefType = "Member Type Id";
					UtilityDAL.BuildActivityLog(objThreshold.ActivityLog, sqlTransaction);
				}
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
}
