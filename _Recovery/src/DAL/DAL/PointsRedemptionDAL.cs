using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DAL.HOWebService;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class PointsRedemptionDAL
{
	[DebuggerNonUserCode]
	public PointsRedemptionDAL()
	{
	}

	public bool Add(Model.PointsRedemption objRedeemedPoints, SqlTransaction trans, int ShopID, bool IsFinjaCustomer = false)
	{
		bool flag = false;
		try
		{
			string empty = string.Empty;
			int num = default(int);
			if (IsReplicatedShop(ShopID))
			{
				DAL.HOWebService.PointsRedemption pointsRedemption = new DAL.HOWebService.PointsRedemption();
				pointsRedemption.AvailablePoints = objRedeemedPoints.AvailablePoints;
				pointsRedemption.AvailableValue = objRedeemedPoints.AvailableValue;
				pointsRedemption.Member_Id = objRedeemedPoints.Member_Id;
				pointsRedemption.Member_Shop_Id = objRedeemedPoints.Member_Shop_Id;
				pointsRedemption.One_Point_Value = objRedeemedPoints.One_Point_Value;
				pointsRedemption.RedeemedPoints = objRedeemedPoints.RedeemedPoints;
				pointsRedemption.RedeemedValue = objRedeemedPoints.RedeemedValue;
				pointsRedemption.RedemptionDateTime = objRedeemedPoints.RedemptionDateTime;
				pointsRedemption.Sale_Id = objRedeemedPoints.Sale_Id;
				pointsRedemption.Shop_Id = objRedeemedPoints.Shop_Id;
				pointsRedemption._RedemptionDateTime = objRedeemedPoints._RedemptionDateTime;
				pointsRedemption.OrderId = objRedeemedPoints.OrderId;
				pointsRedemption.IsFinjaCustomer = IsFinjaCustomer;
				pointsRedemption.Points_Type = objRedeemedPoints.Points_Type;
				flag = new Service().InsertPointsRedemption(pointsRedemption);
			}
			else
			{
				empty = "select IsNull(Max(Redeemed_id),0)+1 from tblMemberPointsRedeemed";
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = string.Empty;
				empty = ((objRedeemedPoints.Points_Type != 3) ? ("INSERT INTO [dbo].[tblMemberPointsRedeemed]([Redeemed_id],[member_id],[Member_Shop_Id], [sale_id],[shop_id],[Redeemed_points],[Redeemed_points_value],  [Redeemed_DateTime],[Creation_date])  Values(" + Conversions.ToString(num) + "," + Conversions.ToString(objRedeemedPoints.Member_Id) + "," + Conversions.ToString(objRedeemedPoints.Member_Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.Sale_Id) + "," + Conversions.ToString(objRedeemedPoints.Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.RedeemedPoints) + "," + Conversions.ToString(objRedeemedPoints.RedeemedValue) + ", ' " + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "' ,getdate() )") : ("INSERT INTO [dbo].[tblMemberPointsRedeemed]([Redeemed_id],[member_id],[Member_Shop_Id], [sale_id],[shop_id],[Redeemed_points],[Redeemed_points_value],  [Redeemed_DateTime],[Creation_date], [Points_Type])  Values(" + Conversions.ToString(num) + "," + Conversions.ToString(objRedeemedPoints.Member_Id) + "," + Conversions.ToString(objRedeemedPoints.Member_Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.Sale_Id) + "," + Conversions.ToString(objRedeemedPoints.Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.RedeemedPoints) + "," + Conversions.ToString(objRedeemedPoints.RedeemedValue) + ", ' " + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "' ,getdate(), " + Conversions.ToString(objRedeemedPoints.Points_Type) + ")"));
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				flag = true;
			}
			if (!flag)
			{
				throw new Exception("Transaction at HO failed, please check internet connection");
			}
			if (IsReplicatedShop(objRedeemedPoints.Shop_Id))
			{
				num = 0;
				empty = "select IsNull(Max(Redeemed_id),0)+1 from tblMemberPointsRedeemed WHERE shop_id = " + Conversions.ToString(objRedeemedPoints.Shop_Id) + " ";
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = ((objRedeemedPoints.Points_Type != 3) ? ("INSERT INTO [dbo].[tblMemberPointsRedeemed]([Redeemed_id],[member_id],[Member_Shop_Id], [sale_id],[shop_id],[Redeemed_points],[Redeemed_points_value],  [Redeemed_DateTime],[Creation_date])  Values(" + Conversions.ToString(num) + "," + Conversions.ToString(objRedeemedPoints.Member_Id) + "," + Conversions.ToString(objRedeemedPoints.Member_Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.Sale_Id) + "," + Conversions.ToString(objRedeemedPoints.Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.RedeemedPoints) + "," + Conversions.ToString(objRedeemedPoints.RedeemedValue) + ", ' " + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "' ,getdate() )") : ("INSERT INTO [dbo].[tblMemberPointsRedeemed]([Redeemed_id],[member_id],[Member_Shop_Id], [sale_id],[shop_id],[Redeemed_points],[Redeemed_points_value],  [Redeemed_DateTime],[Creation_date], [Points_Type])  Values(" + Conversions.ToString(num) + "," + Conversions.ToString(objRedeemedPoints.Member_Id) + "," + Conversions.ToString(objRedeemedPoints.Member_Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.Sale_Id) + "," + Conversions.ToString(objRedeemedPoints.Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.RedeemedPoints) + "," + Conversions.ToString(objRedeemedPoints.RedeemedValue) + ", ' " + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "' ,getdate(), " + Conversions.ToString(objRedeemedPoints.Points_Type) + ")"));
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			}
			objRedeemedPoints.ActivityLog.FormAction = "INSERT";
			objRedeemedPoints.ActivityLog.LogRef = Conversions.ToString(num);
			objRedeemedPoints.ActivityLog.RefType = "MemberRedemptionPoint ID";
			UtilityDAL.BuildActivityLog(objRedeemedPoints.ActivityLog, trans);
			string commandText = "Select [Redeemed_id] from tblMemberPointsRedeemed where shop_id=" + Conversions.ToString(objRedeemedPoints.Shop_Id) + " and sale_id=" + Conversions.ToString(objRedeemedPoints.Sale_Id) + " and [member_id]=" + Conversions.ToString(objRedeemedPoints.Member_Id) + " and [Redeemed_DateTime]='" + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "'";
			int num2 = 0;
			num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			if ((num2 == 0) & flag)
			{
				throw new Exception("Issue occours while points redumption at Branch.Sale has been reverted, please try again.");
			}
			try
			{
				if (IsFinjaCustomer)
				{
					SqlParameter[] commandParameters = new SqlParameter[6]
					{
						SQLHelper.CreateParameter("@member_Id", SqlDbType.Int, objRedeemedPoints.Member_Id),
						SQLHelper.CreateParameter("@shop_id", SqlDbType.Int, objRedeemedPoints.Shop_Id),
						SQLHelper.CreateParameter("@member_shop_id", SqlDbType.Int, objRedeemedPoints.Member_Shop_Id),
						SQLHelper.CreateParameter("@sale_id", SqlDbType.Int, objRedeemedPoints.Sale_Id),
						SQLHelper.CreateParameter("@redeem_point", SqlDbType.Int, objRedeemedPoints.RedeemedPoints),
						SQLHelper.CreateParameter("@transaction_Date", SqlDbType.DateTime, objRedeemedPoints.RedemptionDateTime)
					};
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "UpdateConsumePoints", commandParameters, ref RecrodAffected);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool IsReplicatedShop(int ShopID)
	{
		try
		{
			string commandText = "Select isreplecatedShop from tbldefshops where shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToBoolean(sqlDataReader["isreplecatedShop"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool Delete(Model.PointsRedemption objRedemedPoints, SqlTransaction trans, int SaleID)
	{
		try
		{
			string empty = string.Empty;
			empty = "DELETE FROM tblmemberpointsredeemed WHERE Sale_ID = " + Conversions.ToString(SaleID) + " AND Shop_ID = " + Conversions.ToString(objRedemedPoints.Shop_Id) + "";
			string commandText = empty;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objRedemedPoints.ActivityLog.SQLType = "Delete";
			objRedemedPoints.ActivityLog.TableName = "tblmemberpointsredeemed";
			objRedemedPoints.ActivityLog.SQL = empty;
			objRedemedPoints.ActivityLog.ShopID = objRedemedPoints.Shop_Id;
			UtilityDAL.BuildSQLLog(objRedemedPoints.ActivityLog, trans);
			objRedemedPoints.ActivityLog.FormAction = "Delete";
			objRedemedPoints.ActivityLog.RefType = "MemberRedeemedPoints ID";
			UtilityDAL.BuildActivityLog(objRedemedPoints.ActivityLog, trans);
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
