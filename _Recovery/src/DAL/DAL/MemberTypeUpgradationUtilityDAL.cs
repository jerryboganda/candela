using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class MemberTypeUpgradationUtilityDAL
{
	[DebuggerNonUserCode]
	public MemberTypeUpgradationUtilityDAL()
	{
	}

	public DataTable GetThresholdRange(int MemberTypeId)
	{
		try
		{
			string text = " Select TH.Member_Type_ID as UpgradeFrom ,ISNULL(TH.UpgradationPoints, 0) AS Minimum, ";
			text += " ISNULL(TH1.UpgradationPoints, 0) AS Maximum, TH1.Member_Type_ID as UpgradeTO ";
			text += " from tblDefLoyaltyClubThershold TH,tblDefLoyaltyClubThershold TH1 ";
			text = text + " where TH.UpgradeToType=TH1.Member_Type_ID and TH.Member_Type_ID=" + MemberTypeId;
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

	public DataTable GetCustomersEligibleForUpgradation(int id, string status = "")
	{
		try
		{
			string text = "Select *,MemberNoString+Member_Security_code as Cust_BarCode from( SELECT  Convert(bit,0) as selector,tblMemberInfo.member_id, tblMemberInfo.member_name,   tblDefCities.field_name as city, ";
			text += " tblDefShops.shop_name, tblDefShops.shop_code,isnull(tblDefShops.ShopMembershipCode,'000') as ShopMembershipCode, ";
			text += " tblDefShops.ShopMembershipcode + '-' + CASE WHEN len(tblMemberInfo.member_no)    = 1 THEN '00000' + CONVERT(varchar(20),    tblMemberInfo.member_no) ";
			text += " WHEN Len(tblMemberInfo.member_no)    = 2 THEN '0000' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ";
			text += " WHEN Len(tblMemberInfo.member_no)    = 3 THEN '000' + CONVERT(varchar(20),    tblMemberInfo.member_no) ";
			text += " WHEN Len(tblMemberInfo.member_no)    = 4 THEN '00' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ";
			text += " WHEN Len(tblMemberInfo.member_no)     = 5 THEN '0' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ";
			text += " ELSE CONVERT(varchar(20),    tblMemberInfo.member_no)   ";
			text += " END + '-'+ ";
			text += " CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no) ";
			text += " ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no)    ";
			text += " END AS MemberNoString, ";
			text += " CONVERT(varchar(20), dbo.tblMemberInfo.member_no) + '-' + CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20), ";
			text += " tblMemberInfo.card_duplicate_no) ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END AS MemberBarCode, ";
			text += " TblMemberInfo.phone_Mobile as [Mobile],tblMemberInfo.Start_Date , tblMemberInfo.spouse_name, tblMemberInfo.expiry_date,       tblMemberInfo.Member_Security_Code, Sum(earned_points) as [Status Points],  Isnull(UpgradeToType,0) as UpgradeToID,  tblMemberInfo.Member_Type_id as UpgradeFrom, tblMemberInfo.Shop_id as [Shop Id],  'Empty' as [UpgradeTo]  ";
			text += " FROM tblMemberInfo INNER JOIN   ";
			text += " tblDefShops ON  tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN    ";
			text += " tblDefCities ON    tblDefShops.city_id = tblDefCities.city_id INNER JOIN    ";
			text += " tblDefMemberTypes ON    tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id ";
			text += " Inner join tblMemberPointsEarnings on tblMemberPointsEarnings.member_id=tblMemberInfo.member_id and tblMemberPointsEarnings.member_shop_id=tblMemberInfo.shop_id ";
			text += " left outer join tblDefLoyaltyClubThershold on tblDefLoyaltyClubThershold.member_type_id=tblMemberInfo.Member_Type_id ";
			text = text + " Where tblMemberPointsEarnings.Points_type Is null and tblMemberInfo.Member_Type_id = " + Conversions.ToString(id) + " ";
			text += " group by tblMemberInfo.member_id,member_name,tblDefCities.field_name,shop_name,shop_code,ShopMembershipCode,member_no,card_duplicate_no,phone_Mobile,Start_Date,spouse_name,expiry_date,Member_Security_Code,UpgradeToType,tblMemberInfo.Member_Type_id,tblMemberInfo.Shop_id ) as tbl ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(status, "AfterUpgrade", TextCompare: true) != 0)
			{
				DALReports dALReports = new DALReports();
				string strSql = " if exists (select * from sys.tables where name = 'tblCustomerInfo') Drop table tblCustomerInfo";
				dALReports.ExecuteQuery(strSql);
				string strSql2 = " Select *  into tblCustomerInfo from (" + text + ") as temp ";
				dALReports.ExecuteQuery(strSql2);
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

	public DataTable GetCustomers(string Fromdate, string ToDate, string UpgradeFrom, string UpgradeTo)
	{
		try
		{
			string text = " SELECT     tblMemberInfo.member_id , tblMemberInfo.member_name as [Member Name], tbldefshops.Shop_name as [Shop Name] ,tblDefMemberTypes_1.field_name as [Upgradation From] , tblDefMemberTypes.field_name  as [Upgradation To], convert(datetime ,  left(CreationDate , 11))  as [Upgradation Date] ";
			text += " FROM         TblLCTypeUpgradation INNER JOIN ";
			text += " tblDefMemberTypes AS tblDefMemberTypes_1 ON TblLCTypeUpgradation.Upgradation_from = tblDefMemberTypes_1.member_type_id INNER JOIN ";
			text += " tblDefMemberTypes ON TblLCTypeUpgradation.Upgradation_To = tblDefMemberTypes.member_type_id  ";
			text += " inner join tblMemberInfo on tblMemberInfo.Member_id = TblLCTypeUpgradation.MemberId ";
			text += " inner join tbldefshops on tbldefshops.Shop_id = TblLCTypeUpgradation.shopid and tblMemberInfo.shop_id= tbldefshops.Shop_id ";
			text = text + " Where (TblLCTypeUpgradation.CreationDate>= '" + Fromdate + "' AND TblLCTypeUpgradation.CreationDate<= '" + ToDate + "')  ";
			if (Conversions.ToDouble(UpgradeFrom) > 0.0)
			{
				text = text + " AND TblLCTypeUpgradation.Upgradation_from=" + UpgradeFrom + " ";
			}
			if (Conversions.ToDouble(UpgradeTo) > 0.0)
			{
				text = text + "  AND TblLCTypeUpgradation.Upgradation_to=" + UpgradeTo + " ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object UpgradeCardTypes(List<MemberTypeUpgradationUtility> ObjCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (MemberTypeUpgradationUtility item in ObjCustomer)
			{
				string text = " Update tblmemberinfo set Member_type_id= " + Conversions.ToString(item.UpgradeTo);
				text = text + " where member_id =" + Conversions.ToString(item.MemberID) + " AND Shop_id=" + Conversions.ToString(item.ShopID);
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "tblMemberInfo";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				text = " Update tblmemberinfo set Member_type_id= " + Conversions.ToString(item.UpgradeTo);
				text = text + " where member_id =" + Conversions.ToString(item.MemberID) + " AND Shop_id=" + Conversions.ToString(item.ShopID);
				text = text + "  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "tblMemberInfo";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "UPDATE";
				item.ActivityLog.LogRef = Conversions.ToString(item.MemberID);
				item.ActivityLog.RefType = "Customer ID";
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
				text = " Insert into TblLCTypeUpgradation(UpgradationId, MemberId, ShopId, Upgradation_from, Upgradation_To,CreationDate) ";
				text = text + " Select isnull(Max(UpgradationId),0) + 1," + Conversions.ToString(item.MemberID) + "," + Conversions.ToString(item.ShopID) + "," + Conversions.ToString(item.UpgradeFrom) + "," + Conversions.ToString(item.UpgradeTo) + ",GetDate() from TblLCTypeUpgradation ";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				text = " Update tblCustomerInfo set selector = 1 where member_id = " + Conversions.ToString(item.MemberID) + " AND [Shop Id] = " + Conversions.ToString(item.ShopID) + " ";
				string commandText3 = text;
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
}
