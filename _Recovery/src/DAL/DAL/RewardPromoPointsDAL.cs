using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class RewardPromoPointsDAL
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
	public RewardPromoPointsDAL()
	{
	}

	public DataTable GetAllEvents(string strCondition = "")
	{
		try
		{
			string selectCommandText = " select tblColl.cboID,tblColl.ENGL_US from tblDefLoyaltyClubPromoPoints as promoPoints inner join  (SELECT CboID,ENGL_US   FROM cboTableCollection  WHERE (CboTableName = 'cboPromoProintsActions') ) as tblColl on promoPoints.EventID=tblColl.cboID  where promoPoints.isHOPromoPoints = 1 ";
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

	public int SearchPromoPoints(string strSql)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(strSql, sqlConnection);
			return Conversions.ToInteger(sqlCommand.ExecuteScalar());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable SearchCustomers(DateTime FromDate, DateTime ToDate, int EventID = 0, int CardType = 0)
	{
		try
		{
			string text = " SELECT RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6)  + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name as [Customer Name], tblDefMemberTypes.field_name as [Member Type],  tblMemberInfo.phone_Mobile as [Contact #] ,cast(0 as bit) as [Select], tblMemberInfo.member_id, tblMemberInfo.shop_id,tbldefMemberTypes.member_type_id   FROM  tblMemberInfo INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id where 1=1 ";
			if (CardType > 0)
			{
				text = text + " And tblDefMemberTypes.member_type_id=" + Conversions.ToString(CardType) + "  ";
			}
			switch (EventID)
			{
			case 7:
				text = text + " And month(member_dob) between month('" + Strings.Format(FromDate, "yyyy-MM-dd") + "') and month('" + Strings.Format(ToDate, "yyyy-MM-dd") + "') and day(member_dob) between day('" + Strings.Format(FromDate, "yyyy-MM-dd") + "') and day('" + Strings.Format(ToDate, "yyyy-MM-dd") + "') ";
				break;
			case 6:
				text = text + " And month(member_anni) between month('" + Strings.Format(FromDate, "yyyy-MM-dd") + "') and month('" + Strings.Format(ToDate, "yyyy-MM-dd") + "') and day(member_anni) between day('" + Strings.Format(FromDate, "yyyy-MM-dd") + "') and day('" + Strings.Format(ToDate, "yyyy-MM-dd") + "')  ";
				break;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public bool Save(List<RewardPromoPoints> objCustomers)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (RewardPromoPoints objCustomer in objCustomers)
			{
				string commandText = "select isnull(max(Earnings_id),0)+1 from tblmemberpointsearnings";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblMemberPointsEarnings (earnings_id,member_id ,sale_id,earned_points_value,Member_Shop_ID, shop_id, earned_points,earning_datetime,points_Type,Promo_Event_ID)  VALUES ( " + Conversions.ToString(num) + ",'" + Conversions.ToString(objCustomer.MemberID) + "',0," + Conversions.ToString(objCustomer.promoPointsValue) + ", N'" + Conversions.ToString(objCustomer.MemberShopID) + "',0, N'" + Conversions.ToString(objCustomer.promoPoints) + "',getDate(),1," + Conversions.ToString(objCustomer.EventID) + ") ";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ActivityLog = new ActivityLog();
				ActivityLog.FormAction = "Save";
				ActivityLog.LogRef = Conversions.ToString(num);
				ActivityLog.RefType = "Earnings_id";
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

	public DataTable SearchSavedCustomers(DateTime FromDate, DateTime ToDate, int EventID = 0)
	{
		try
		{
			string text = "SELECT RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6)  + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name AS [Customer Name],   tblDefMemberTypes.field_name AS [Member Type],tblDefLoyaltyClubPromoPoints.EventName, tblMemberInfo.phone_Mobile AS [Contact #], CAST(0 AS bit) AS [Select], tblMemberInfo.member_id,  tblMemberInfo.shop_id, tblDefMemberTypes.member_type_id, tblMemberPointsEarnings.earned_points as [Earned Points], tblMemberPointsEarnings.earning_DateTime as [Earning Date]  FROM  tblMemberInfo INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id AND   tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id INNER JOIN tblDefLoyaltyClubPromoPoints ON tblMemberPointsEarnings.Promo_Event_Id = tblDefLoyaltyClubPromoPoints.EventId where tblMemberPointsEarnings.earning_Datetime between '" + Strings.Format(FromDate, "yyyy/MM/dd") + " 00:00:00' and '" + Strings.Format(ToDate, "yyyy/MM/dd") + " 23:59:59' and isHOPromoPoints=1  ";
			if (EventID > 0)
			{
				text = text + " and tblMemberPointsEarnings.promo_event_id =" + Conversions.ToString(EventID) + "";
			}
			text += " order by tblMemberPointsEarnings.earning_datetime desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetAllEventsList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT CboID,ENGL_US   FROM cboTableCollection  WHERE (CboTableName = 'cboPromoProintsActions') ";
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
}
