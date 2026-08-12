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
public class MemberEarnedPointsDAL
{
	[DebuggerNonUserCode]
	public MemberEarnedPointsDAL()
	{
	}

	public bool Add(MemberEarnedPoints objEarnedPoints, SqlTransaction trans, int SaleID, string Remarks = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "select case when MAX(Earnings_id) is null then 1 else MAX (Earnings_id )+ 1 END  from tblMemberPointsEarnings WHERE shop_id = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			empty = string.Empty;
			empty = ((objEarnedPoints.PointsType != 0) ? ("INSERT INTO tblmemberpointsearnings (Earnings_id,sale_id,Member_id,Member_Shop_Id, shop_id, earned_points, earned_points_value, earning_DateTime,Remarks,Points_Type)  VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(SaleID) + "," + Conversions.ToString(objEarnedPoints.MemberID) + "," + Conversions.ToString(objEarnedPoints.CustomerShopID) + "," + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "," + Conversions.ToString(objEarnedPoints.EarnedPoints) + "," + Conversions.ToString(objEarnedPoints.EarnedPointsValue) + ",'" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "','" + Remarks + "'," + Conversions.ToString(objEarnedPoints.PointsType) + ") ") : ("INSERT INTO tblmemberpointsearnings (Earnings_id,sale_id,Member_id,Member_Shop_Id, shop_id, earned_points, earned_points_value, earning_DateTime,Remarks)  VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(SaleID) + "," + Conversions.ToString(objEarnedPoints.MemberID) + "," + Conversions.ToString(objEarnedPoints.CustomerShopID) + "," + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "," + Conversions.ToString(objEarnedPoints.EarnedPoints) + "," + Conversions.ToString(objEarnedPoints.EarnedPointsValue) + ",'" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "','" + Remarks + "') "));
			SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
			objEarnedPoints.ActivityLog.SQLType = "INSERT";
			objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
			objEarnedPoints.ActivityLog.SQL = empty;
			objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
			if (objEarnedPoints.Shop.ShopID != 0 || ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToUpper(), "TRUE", TextCompare: true) != 0) ? true : false))
			{
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
			}
			objEarnedPoints.ActivityLog.FormAction = "INSERT";
			objEarnedPoints.ActivityLog.LogRef = Conversions.ToString(num);
			objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
			UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			if (objEarnedPoints.EarnedBonusPoints != 0)
			{
				empty = "select case when MAX(Earnings_id) is null then 1 else MAX (Earnings_id )+ 1 END  from tblMemberPointsEarnings WHERE shop_id = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " ";
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = string.Empty;
				empty = "INSERT INTO tblmemberpointsearnings (Earnings_id,sale_id,Member_id,Member_Shop_Id, shop_id, earned_points, earned_points_value, earning_DateTime,Remarks,Points_Type)  Select " + Conversions.ToString(num) + "," + Conversions.ToString(SaleID) + "," + Conversions.ToString(objEarnedPoints.MemberID) + "," + Conversions.ToString(objEarnedPoints.CustomerShopID) + "," + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "," + Conversions.ToString(objEarnedPoints.EarnedBonusPoints) + "," + Conversions.ToString(objEarnedPoints.EarnedBonusPointsValue) + ",'" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "','" + Remarks + "',  CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Bonus'  ";
				SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
				objEarnedPoints.ActivityLog.SQLType = "INSERT";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "INSERT";
				objEarnedPoints.ActivityLog.LogRef = Conversions.ToString(num);
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			}
			if (objEarnedPoints.EarnedPromoPoints != 0)
			{
				empty = "select case when MAX(Earnings_id) is null then 1 else MAX (Earnings_id )+ 1 END  from tblMemberPointsEarnings WHERE shop_id = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " ";
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = string.Empty;
				empty = "INSERT INTO tblmemberpointsearnings (Earnings_id,sale_id,Member_id,Member_Shop_Id, shop_id, earned_points, earned_points_value, earning_DateTime, Promo_Event_Id,Remarks, Points_Type)  Select " + Conversions.ToString(num) + "," + Conversions.ToString(SaleID) + "," + Conversions.ToString(objEarnedPoints.MemberID) + "," + Conversions.ToString(objEarnedPoints.CustomerShopID) + "," + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "," + Conversions.ToString(objEarnedPoints.EarnedPromoPoints) + "," + Conversions.ToString(objEarnedPoints.EarnedPromoPointsValue) + ",'" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objEarnedPoints.EventID) + ",'" + Remarks + "' , CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Promo'  ";
				SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
				objEarnedPoints.ActivityLog.SQLType = "INSERT";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "INSERT";
				objEarnedPoints.ActivityLog.LogRef = Conversions.ToString(num);
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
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

	public double GetBonusPointsPercentage(int TypeId, int MemberId = 0, int MemberShopId = 0)
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable;
			if ((TypeId == 0 && MemberId > 0 && MemberShopId > 0) ? true : false)
			{
				empty = "select  member_type_id from tblMemberInfo where member_id=" + Conversions.ToString(MemberId) + "  and shop_id= " + Conversions.ToString(MemberShopId) + " ";
				dataTable = new DALReports().GetDataTable(empty);
				TypeId = ((dataTable.Rows.Count > 0) ? Conversions.ToInteger(dataTable.Rows[0]["member_type_id"]) : 0);
			}
			empty = "Select isnull(BonusPointPer,0) as BonusPointPer from tblDefLoyaltyClubThershold where member_type_id = " + Conversions.ToString(TypeId) + " ";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToDouble(dataTable.Rows[0]["BonusPointPer"]);
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double FetchOnPointValue(int TypeId, int MemberId = 0, int MemberShopId = 0)
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable;
			if ((TypeId == 0 && MemberId > 0 && MemberShopId > 0) ? true : false)
			{
				empty = "select  member_type_id from tblMemberInfo where member_id=" + Conversions.ToString(MemberId) + "  and shop_id= " + Conversions.ToString(MemberShopId) + " ";
				dataTable = new DALReports().GetDataTable(empty);
				TypeId = ((dataTable.Rows.Count > 0) ? Conversions.ToInteger(dataTable.Rows[0]["member_type_id"]) : 0);
			}
			empty = " Select One_point_equal from tblDefGroupPolicy where member_type_id=1 = " + Conversions.ToString(TypeId) + " ";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToDouble(dataTable.Rows[0]["BonusPointPer"]);
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataRow GetPromoPoints(string saleDate, int ids)
	{
		try
		{
			string empty = string.Empty;
			empty = "Select Top 1 EventId, Sum(isnull(PromoPoints,0)) as [Promo Points]  from tbldefloyaltyclubpromopointsDetail  inner join tbldefloyaltyclubpromopoints on tbldefloyaltyclubpromopoints.PromoID  = tbldefloyaltyclubpromopointsDetail.PromoID   where '" + saleDate + "' > = ValidFrom AND '" + saleDate + "' <= ValidTo  AND (isHOPromoPoints = 0 OR isHOPromoPoints is NULL) AND lineitemid = " + Conversions.ToString(ids) + " group by EventId ";
			return new DALReports().ReturnDataRow(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Update(MemberEarnedPoints objEarnedPoints, SqlTransaction trans, int SaleID)
	{
		try
		{
			string empty = string.Empty;
			empty = "Update tblmemberpointsearnings SET Member_Id = " + Conversions.ToString(objEarnedPoints.MemberID) + ",Member_Shop_Id = " + Conversions.ToString(objEarnedPoints.CustomerShopID) + ",Earned_Points = " + Conversions.ToString(objEarnedPoints.EarnedPoints) + ",Earned_Points_Value = " + Conversions.ToString(objEarnedPoints.EarnedPointsValue) + ",earning_DateTime = '" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "' WHERE Sale_id = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " AND Points_Type is null ";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objEarnedPoints.ActivityLog.SQLType = "UPDATE";
			objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
			objEarnedPoints.ActivityLog.SQL = empty;
			objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
			objEarnedPoints.ActivityLog.FormAction = "Update";
			objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
			UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			if (objEarnedPoints.EarnedBonusPoints != 0)
			{
				empty = " Select CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Bonus' ";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = "Update tblmemberpointsearnings SET Member_Id = " + Conversions.ToString(objEarnedPoints.MemberID) + ",Member_Shop_Id = " + Conversions.ToString(objEarnedPoints.CustomerShopID) + ",Earned_Points = " + Conversions.ToString(objEarnedPoints.EarnedBonusPoints) + ",Earned_Points_Value = " + Conversions.ToString(objEarnedPoints.EarnedBonusPointsValue) + ",earning_DateTime = '" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "' WHERE Sale_id = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " AND Points_Type =  " + Conversions.ToString(num) + "";
				string commandText2 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
				objEarnedPoints.ActivityLog.SQLType = "UPDATE";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "Update";
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			}
			else
			{
				empty = " Select CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Bonus' ";
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = "DELETE FROM tblmemberpointsearnings WHERE Sale_ID = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " AND Points_Type= " + Conversions.ToString(num2) + "";
				string commandText3 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
				objEarnedPoints.ActivityLog.SQLType = "Delete";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "Delete";
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			}
			if (objEarnedPoints.EarnedPromoPoints != 0)
			{
				empty = " Select CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Promo' ";
				int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = "Update tblmemberpointsearnings SET Member_Id = " + Conversions.ToString(objEarnedPoints.MemberID) + ",Member_Shop_Id = " + Conversions.ToString(objEarnedPoints.CustomerShopID) + ",Earned_Points = " + Conversions.ToString(objEarnedPoints.EarnedPromoPoints) + ",Earned_Points_Value = " + Conversions.ToString(objEarnedPoints.EarnedPromoPointsValue) + ",earning_DateTime = '" + Strings.Format(objEarnedPoints.EarningDateTime, "yyyy-MM-dd hh:mm:ss tt") + "' , Promo_Event_Id = " + Conversions.ToString(objEarnedPoints.EventID) + "  WHERE Sale_id = " + Conversions.ToString(SaleID) + " And Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " AND Points_Type =  " + Conversions.ToString(num3) + "";
				string commandText4 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected));
				objEarnedPoints.ActivityLog.SQLType = "UPDATE";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "Update";
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			}
			else
			{
				empty = " Select CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Promo' ";
				int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = "DELETE FROM tblmemberpointsearnings WHERE Sale_ID = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + " AND Points_Type= " + Conversions.ToString(num4) + "";
				string commandText5 = empty;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected));
				objEarnedPoints.ActivityLog.SQLType = "Delete";
				objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
				objEarnedPoints.ActivityLog.SQL = empty;
				objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
				objEarnedPoints.ActivityLog.FormAction = "Delete";
				objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
				UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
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

	public bool Delete(MemberEarnedPoints objEarnedPoints, SqlTransaction trans, int SaleID)
	{
		try
		{
			string empty = string.Empty;
			empty = "DELETE FROM tblmemberpointsearnings WHERE Sale_ID = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objEarnedPoints.ActivityLog.SQLType = "Delete";
			objEarnedPoints.ActivityLog.TableName = "tblmemberpointsearnings";
			objEarnedPoints.ActivityLog.SQL = empty;
			objEarnedPoints.ActivityLog.ShopID = objEarnedPoints.Shop.ShopID;
			objEarnedPoints.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(objEarnedPoints.ActivityLog, trans);
			objEarnedPoints.ActivityLog.FormAction = "Delete";
			objEarnedPoints.ActivityLog.RefType = "MemberEarningPoint ID";
			UtilityDAL.BuildActivityLog(objEarnedPoints.ActivityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateforUpdate(MemberEarnedPoints objEarnedPoints, int SaleID)
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "SELECT * FROM tblMemberPointsEarnings where Sale_id = " + Conversions.ToString(SaleID) + " and shop_id = " + Conversions.ToString(objEarnedPoints.Shop.ShopID) + "";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				return true;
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
}
