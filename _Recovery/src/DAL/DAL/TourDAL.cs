using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TourDAL
{
	[DebuggerNonUserCode]
	public TourDAL()
	{
	}

	public void Add(TourMaster Tour)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" declare @TourId int ");
			stringBuilder.AppendLine(" Select @TourId = isnull(max(ID),0)+1 from tblTourMaster");
			stringBuilder.AppendLine(" WHERE Shopid =" + Conversions.ToString(Tour.ShopID));
			stringBuilder.AppendLine("Insert into tblTourMaster (ID, ShopID , TourCode, StartDate, EndDate, CompanyID , CompanyCommission , LeaderID , LeaderCommission ,");
			stringBuilder.AppendLine(" IsFreeLanceLeader, GuideID, GuideCommission, IsFreeLanceGuide, DriverID , DriverCommission , IsFreeLanceDriver, TransportMode, VehicleNumber,");
			stringBuilder.AppendLine(" VehicleDriverName, TransportCommission, EnteredUserID, EnteredDate,Status,CompanyCommisionID,LeaderCommissionID,GuideCommissionID,DriverCommissionID,VehicleCommissionID )");
			stringBuilder.AppendLine(" Values( @TourId ," + Conversions.ToString(Tour.ShopID) + ", '" + Tour.TourCode.Trim().Replace("'", "''") + "','" + Tour.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Tour.EndDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',");
			stringBuilder.AppendLine(Conversions.ToString(Tour.CompanyID) + "," + Conversions.ToString(Tour.CompanyComission) + "," + Conversions.ToString(Tour.LeaderID) + "," + Conversions.ToString(Tour.LeaderCommission) + "," + Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceLeader)) + ",");
			stringBuilder.AppendLine(Conversions.ToString(Tour.GuideID) + " ," + Conversions.ToString(Tour.GuideCommission) + "," + Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceGuide)) + "," + Conversions.ToString(Tour.DriverID) + "," + Conversions.ToString(Tour.DriverCommission) + ",");
			stringBuilder.AppendLine(Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceDriver)) + "," + Conversions.ToString(Tour.TransportMode) + ",'" + Tour.VehicleNumber.Trim().Replace("'", "''") + "','" + Tour.VehicleDriverName.Trim().Replace("'", "''") + "', ");
			stringBuilder.AppendLine(Conversions.ToString(Tour.TransportCommission) + "," + Conversions.ToString(Tour.UserID) + ", GetDate() , 1," + Conversions.ToString(Tour.CompanyCommisionID) + "," + Conversions.ToString(Tour.LeaderCommissionID) + "," + Conversions.ToString(Tour.GuideCommissionID) + "," + Conversions.ToString(Tour.DriverCommissionID) + "," + Conversions.ToString(Tour.VehicleCommissionID) + "");
			stringBuilder.AppendLine(")");
			stringBuilder.AppendLine("Select @TourId");
			Tour.ID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null));
			stringBuilder.Clear();
			stringBuilder.AppendLine("Insert into tblTourMaster (ID , ShopID,  TourCode, StartDate, EndDate, CompanyID , CompanyCommission , LeaderID , LeaderCommission ,");
			stringBuilder.AppendLine(" IsFreeLanceLeader, GuideID, GuideCommission, IsFreeLanceGuide, DriverID , DriverCommission , IsFreeLanceDriver, TransportMode, VehicleNumber,");
			stringBuilder.AppendLine(" VehicleDriverName, TransportCommission, EnteredUserID, EnteredDate,Status,CompanyCommisionID,LeaderCommissionID,GuideCommissionID,DriverCommissionID,VehicleCommissionID )");
			stringBuilder.AppendLine(" Values( " + Conversions.ToString(Tour.ID) + "," + Conversions.ToString(Tour.ShopID) + ",'" + Tour.TourCode.Trim().Replace("'", "''") + "','" + Tour.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Tour.EndDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',");
			stringBuilder.AppendLine(Conversions.ToString(Tour.CompanyID) + "," + Conversions.ToString(Tour.CompanyComission) + "," + Conversions.ToString(Tour.LeaderID) + "," + Conversions.ToString(Tour.LeaderCommission) + "," + Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceLeader)) + ",");
			stringBuilder.AppendLine(Conversions.ToString(Tour.GuideID) + " ," + Conversions.ToString(Tour.GuideCommission) + "," + Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceGuide)) + "," + Conversions.ToString(Tour.DriverID) + "," + Conversions.ToString(Tour.DriverCommission) + ",");
			stringBuilder.AppendLine(Conversions.ToString(Convert.ToByte(Tour.IsFreeLanceDriver)) + "," + Conversions.ToString(Tour.TransportMode) + ",'" + Tour.VehicleNumber.Trim().Replace("'", "''") + "','" + Tour.VehicleDriverName.Trim().Replace("'", "''") + "', ");
			stringBuilder.AppendLine(Conversions.ToString(Tour.TransportCommission) + "," + Conversions.ToString(Tour.UserID) + ", GetDate() , 1," + Conversions.ToString(Tour.CompanyCommisionID) + "," + Conversions.ToString(Tour.LeaderCommissionID) + "," + Conversions.ToString(Tour.GuideCommissionID) + "," + Conversions.ToString(Tour.DriverCommissionID) + "," + Conversions.ToString(Tour.VehicleCommissionID) + "");
			stringBuilder.AppendLine(")");
			Tour.ActivityLog.SQLType = "INSERT";
			Tour.ActivityLog.TableName = "tblTourMaster";
			Tour.ActivityLog.SQL = stringBuilder.ToString();
			UtilityDAL.BuildSQLLog(Tour.ActivityLog, sqlTransaction);
			string text = "Delete From tblPrintBarcodeForRetailTourism where shopid=" + Conversions.ToString(Tour.ShopID) + " and poscode='" + Tour.POScODE + "'";
			string commandText = text.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			foreach (TourDetail item in Tour.TourDetail)
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("Select isnull(Max(ID),0) + 1 as MaxID from tblTourDetail where ShopID = " + Conversions.ToString(Tour.ShopID));
				long num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null));
				stringBuilder.Clear();
				text = "";
				text = "Insert into tblPrintBarcodeForRetailTourism(TourCode,Barcode,GenerateDatetime,shopid,poscode,tourid) values('" + Tour.TourCode.Trim().Replace("'", "''") + "','" + item.Barcode.Trim().Replace("'", "''") + "',GetDate()," + Conversions.ToString(Tour.ShopID) + ",'" + Tour.POScODE + "'," + Conversions.ToString(Tour.ID) + ")";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				stringBuilder.AppendLine("Insert into tblTourDetail (ID, TourID , ShopID, VisitorType, Nation, City, Ethnic, Province, Barcode, AgeGroupID)");
				stringBuilder.Append(" Values (" + Conversions.ToString(num) + "," + Conversions.ToString(Tour.ID) + "," + Conversions.ToString(Tour.ShopID) + " , " + Conversions.ToString(item.VisitorType) + ",'" + item.Nation.Trim().Replace("'", "''") + "','");
				stringBuilder.Append(item.City.Trim().Replace("'", "''") + "','" + item.Ethnic.Trim().Replace("'", "''") + "','" + item.Province.Trim().Replace("'", "''") + "','");
				stringBuilder.AppendLine(item.Barcode.Trim().Replace("'", "''") + "', " + Conversions.ToString(item.AgeGroupID) + ")");
				string commandText3 = stringBuilder.ToString();
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				Tour.ActivityLog.SQLType = "INSERT";
				Tour.ActivityLog.TableName = "tblTourDetail";
				Tour.ActivityLog.SQL = stringBuilder.ToString();
				UtilityDAL.BuildSQLLog(Tour.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public void ChangeTourStatus(int TourID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Update tblTourMaster");
			stringBuilder.AppendLine(" set Status = case when (status = 1) then 2 else 1  end  where ShopID = " + Conversions.ToString(ShopID) + " and Id = " + Conversions.ToString(TourID));
			string commandText = stringBuilder.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "INSERT";
			activityLog.TableName = "tblTourDetail";
			activityLog.SQL = stringBuilder.ToString();
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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
	}

	public void UpdateCompanyCommisionInfo(DataTable dt, int UserID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Update tblTourMaster");
				stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" set CompanyCommissionClaimed = " + Conversions.ToString(1), ", CompanyCommissionClaimDate = getDate(),CompanyCommissionCalimby = "), Conversions.ToString(UserID)), " where ShopID = "), row["ShopID"]), " and Id = "), row["ID"])));
				string commandText = stringBuilder.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblTourDetail";
				activityLog.SQL = stringBuilder.ToString();
				activityLog.ShopID = Conversions.ToInteger(row["ShopID"]);
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetTours(int ShopID, string Condition = "")
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Select tbltourmaster.ID, ShopID , tbldefShops.shop_Name , TourCode, StartDate, EndDate,  isnull(tbltourmaster.CompanyID,0) CompanyID  ,  isnull(tbldefTourCompanies.Name,'') Company  , CompanyCommission , isnull(LeaderID,0)  LeaderID ,  isnull(tbldefTourleaders.Name, '') as Leader, LeaderCommission ,");
			stringBuilder.AppendLine(" IsFreeLanceLeader, isnull(GuideID,0) GuideID,  isnull(tbldefTourGuides.Name , '') as Guide  , GuideCommission, IsFreeLanceGuide, isnull(DriverID,0) DriverID, isnull(tbldefTourBusDrivers.Name,'') as Driver , DriverCommission , IsFreeLanceDriver, TransportMode, Transports." + global::Utility.Utility.gstrSystemLanguage + " as Transport, VehicleNumber,");
			stringBuilder.AppendLine(" VehicleDriverName, TransportCommission, tbltourmaster.EnteredUserID, tblsecurityUser.User_Name as [Created by]   , tbltourmaster.EnteredDate [Created Date], EditedUserID , Isnull(EditedUser.User_Name,'') as [Edited By], tblTourMaster.EditedDate as [Edited Date],  ");
			stringBuilder.AppendLine(" case when (status = 1) then 'Active' else 'Closed' End  as Status,isnull(CompanyCommissionAmount,0) as CompanyCommissionAmount,isnull(CompanyCommissionClaimed,'false') as CompanyCommissionClaimed ,isnull(LeaderCommissionAmount,0) as LeaderCommissionAmount,isnull(LeaderCommissionClaimed,'false') as LeaderCommissionClaimed,isnull(VehicleCommissionAmount,0) as VehicleCommissionAmount,isnull(VehicleCommissionClaimed,'false') as VehicleCommissionClaimed,isnull(DriverCommissionAmount,0) as DriverCommissionAmount,isnull(DriverCommissionClaimed,'false') as DriverCommissionClaimed,isnull(GuideCommissionAmount,0) as GuideCommissionAmount,isnull(GuideCommissionClaimed,'false') as GuideCommissionClaimed ");
			stringBuilder.AppendLine(" ,isnull(tbldefTourCompanies.name,'') as [Company Name],isnull(tbldefTourleaders.name,'') as [Leader Name],isnull(tbldefTourGuides.name,'') as [Guide Name],isnull(tbldefTourBusDrivers.name,'') as [Driver Name],isnull(tbltourmaster.CompanyCommisionID,0),isnull(tbltourmaster.LeaderCommissionID,0),isnull(tbltourmaster.GuideCommissionID,0),isnull(tbltourmaster.DriverCommissionID,0),isnull(tbltourmaster.VehicleCommissionID,0) from tbltourmaster");
			stringBuilder.AppendLine(" Left outer join tbldefTourCompanies on tbltourmaster.CompanyID = tbldefTourCompanies.id ");
			stringBuilder.AppendLine(" Left outer join tbldefTourleaders on tbltourmaster.LeaderID = tbldefTourleaders.id ");
			stringBuilder.AppendLine(" Left outer join tbldefTourGuides on tbltourmaster.GuideID = tbldefTourGuides.id ");
			stringBuilder.AppendLine(" Left outer join tbldefTourBusDrivers on tbltourmaster.DriverID = tbldefTourBusDrivers.id ");
			stringBuilder.AppendLine(" Inner join tbldefShops on tbltourmaster.ShopID = tbldefShops.Shop_ID");
			stringBuilder.AppendLine(" Inner Join tblsecurityUser on  tbltourmaster.EnteredUserID = tblsecurityUser.User_ID ");
			stringBuilder.AppendLine(" Left Outer Join tblsecurityUser as EditedUser on tbltourmaster.EditedUserID = EditedUser.User_ID ");
			stringBuilder.AppendLine("Left Outer Join ");
			stringBuilder.AppendLine("( select CBOId , " + global::Utility.Utility.gstrSystemLanguage + " from cbotablecollection where cbotableName = 'TransportMode' ) as Transports");
			stringBuilder.AppendLine(" on tbltourmaster.TransportMode = Transports.CBOID");
			stringBuilder.AppendLine(" where ShopID = " + Conversions.ToString(ShopID));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: true) == 0)
			{
				stringBuilder.AppendLine(" and StartDate between '" + CBOCollectionDAL.GetServerDateTime().Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + CBOCollectionDAL.GetServerDateTime().Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			}
			else
			{
				stringBuilder.AppendLine(Condition);
			}
			stringBuilder.AppendLine(" Order by ID DESC");
			return new DALReports().GetDataTable(stringBuilder.ToString());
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

	public DataTable GetTourDetail(int TourID, int ShopID)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" Select ID, VisitorType as TypeID , isnull(vtype.type,'') as Type, Nation, City, Ethnic, Province,isnull(AgeGroupID,1) as  AgeGroupID , case when (isnull(AgeGroupID,1) = 1) then 'Adult' else 'Child' end as [Age Group] ,  Barcode , 'Delete' as [Delete] ");
			stringBuilder.AppendLine(" from tblTourDetail ");
			stringBuilder.AppendLine(" left outer join ( select cboid , " + global::Utility.Utility.gstrSystemLanguage + " as Type from cbotablecollection where cbotableName = 'VisitorType' ) as VType on tblTourDetail.VisitorType = VType.cboid  ");
			stringBuilder.AppendLine(" Where TourID = " + Conversions.ToString(TourID) + " and ShopID = " + Conversions.ToString(ShopID));
			return new DALReports().GetDataTable(stringBuilder.ToString());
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

	public void Update(TourMaster objTour)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Update tblTourMaster Set");
			stringBuilder.AppendLine(" TourCode = '" + objTour.TourCode.Trim().Replace("'", "''") + "', ");
			stringBuilder.AppendLine(" StartDate = '" + objTour.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', EndDate = '" + objTour.EndDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',  ");
			stringBuilder.AppendLine(" CompanyID = " + Conversions.ToString(objTour.CompanyID) + ", CompanyCommission = " + Conversions.ToString(objTour.CompanyComission) + ", LeaderID = " + Conversions.ToString(objTour.LeaderID) + ", ");
			stringBuilder.AppendLine(" LeaderCommission = " + Conversions.ToString(objTour.LeaderCommission) + ", IsFreeLanceLeader = " + Conversions.ToString(Convert.ToByte(objTour.IsFreeLanceLeader)) + ", ");
			stringBuilder.AppendLine(" GuideID = " + Conversions.ToString(objTour.GuideID) + ", GuideCommission = " + Conversions.ToString(objTour.GuideCommission) + ", IsFreeLanceGuide = " + Conversions.ToString(Convert.ToByte(objTour.IsFreeLanceGuide)) + ",");
			stringBuilder.AppendLine(" DriverID = " + Conversions.ToString(objTour.DriverID) + ", DriverCommission = " + Conversions.ToString(objTour.DriverCommission) + ", IsFreeLanceDriver = " + Conversions.ToString(Convert.ToByte(objTour.IsFreeLanceDriver)) + ",");
			stringBuilder.AppendLine(" TransportMode = " + Conversions.ToString(objTour.TransportMode) + " , VehicleNumber = '" + objTour.VehicleNumber.Trim().Replace("'", "''") + "', ");
			stringBuilder.AppendLine(" VehicleDriverName = '" + objTour.VehicleDriverName.Trim().Replace("'", "''") + "' , TransportCommission = " + Conversions.ToString(objTour.TransportCommission) + ",");
			stringBuilder.AppendLine(" EditedUserID = " + Conversions.ToString(objTour.UserID) + ", EditedDate = GetDate(),");
			stringBuilder.AppendLine(" CompanyCommisionID = " + Conversions.ToString(objTour.CompanyCommisionID) + ",");
			stringBuilder.AppendLine(" LeaderCommissionID = " + Conversions.ToString(objTour.LeaderCommissionID) + ",");
			stringBuilder.AppendLine(" GuideCommissionID = " + Conversions.ToString(objTour.GuideCommissionID) + ",");
			stringBuilder.AppendLine(" DriverCommissionID = " + Conversions.ToString(objTour.DriverCommissionID) + ",");
			stringBuilder.AppendLine(" VehicleCommissionID = " + Conversions.ToString(objTour.VehicleCommissionID) + "");
			stringBuilder.AppendLine(" where ID = " + Conversions.ToString(objTour.ID) + " and ShopID = " + Conversions.ToString(objTour.ShopID));
			string commandText = stringBuilder.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objTour.ActivityLog.SQLType = "Update";
			objTour.ActivityLog.TableName = "tblTourMaster";
			objTour.ActivityLog.SQL = stringBuilder.ToString();
			UtilityDAL.BuildSQLLog(objTour.ActivityLog, sqlTransaction);
			stringBuilder.Clear();
			string text = "Delete From tblPrintBarcodeForRetailTourism where shopid=" + Conversions.ToString(objTour.ShopID) + " and poscode='" + objTour.POScODE + "'";
			string commandText2 = text.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			stringBuilder.AppendLine("delete from tblTourDetail where TourID = " + Conversions.ToString(objTour.ID) + " and ShopID = " + Conversions.ToString(objTour.ShopID));
			string commandText3 = stringBuilder.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			objTour.ActivityLog.SQLType = "Delete";
			objTour.ActivityLog.TableName = "tblTourDetail";
			objTour.ActivityLog.SQL = stringBuilder.ToString();
			UtilityDAL.BuildSQLLog(objTour.ActivityLog, sqlTransaction);
			foreach (TourDetail item in objTour.TourDetail)
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("Select isnull(Max(ID),0) + 1 as MaxID from tblTourDetail where ShopID = " + Conversions.ToString(objTour.ShopID));
				long num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null));
				stringBuilder.Clear();
				stringBuilder.AppendLine("Insert into tblTourDetail (ID, TourID , ShopID, VisitorType, Nation, City, Ethnic, Province, Barcode)");
				stringBuilder.Append(" Values (" + Conversions.ToString(num) + "," + Conversions.ToString(objTour.ID) + "," + Conversions.ToString(objTour.ShopID) + " , " + Conversions.ToString(item.VisitorType) + ",'" + item.Nation.Trim().Replace("'", "''") + "','");
				stringBuilder.AppendLine(item.City.Trim().Replace("'", "''") + "','" + item.Ethnic.Trim().Replace("'", "''") + "','" + item.Province.Trim().Replace("'", "''") + "','" + item.Barcode.Trim().Replace("'", "''") + "'   )");
				string commandText4 = stringBuilder.ToString();
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				objTour.ActivityLog.SQLType = "INSERT";
				objTour.ActivityLog.TableName = "tblTourDetail";
				objTour.ActivityLog.SQL = stringBuilder.ToString();
				UtilityDAL.BuildSQLLog(objTour.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool ClaimCompCom(int ShopID, int tourID, string totalNetSales, string amount, string totalTAX, string companyname, int AccountID, SecurityUser usermodel)
	{
		CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt"));
		try
		{
			string text = "UPDATE tbltourmaster SET CompanyCommissionCalimby=" + Conversions.ToString(usermodel.UserID) + ", CompanyCommissionAmount='" + amount + "',CompanyCommissionClaimDate='" + Strings.Format(dateTime, "yyyy-MM-dd hh:mm:ss tt") + "',CompanyCommissionClaimed=1,TotalNetSalesInTour='" + totalNetSales + "',TotalTAXInTour='" + totalTAX + "' where ID=" + Conversions.ToString(tourID) + " AND   shopid=" + Conversions.ToString(ShopID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tbltourmaster";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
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
		return true;
	}

	public bool ClaimDriverCom(int ShopID, int tourID, string totalNetSales, string amount, string totalTAX, string drivername, int AccountID, SecurityUser usermodel)
	{
		CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt"));
		try
		{
			string text = "UPDATE tbltourmaster SET DriverCommissionCalimby=" + Conversions.ToString(usermodel.UserID) + ",  DriverCommissionAmount='" + amount + "',DriverCommissionClaimDate='" + Strings.Format(dateTime, "yyyy-MM-dd hh:mm:ss tt") + "',DriverCommissionClaimed=1,TotalNetSalesInTour='" + totalNetSales + "',TotalTAXInTour='" + totalTAX + "' where ID=" + Conversions.ToString(tourID) + " AND   shopid=" + Conversions.ToString(ShopID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tbltourmaster";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			customerANDVendorAccounts.EntityTransactionID = tourID;
			customerANDVendorAccounts.Shop = new Shop();
			customerANDVendorAccounts.Shop.ShopID = ShopID;
			customerANDVendorAccounts.NetTotal = Convert.ToDouble(decimal.Multiply(Convert.ToDecimal(amount), -1m));
			customerANDVendorAccounts.TransactionDate = dateTime;
			customerANDVendorAccounts.TransactionComments = "Payment made to Driver (" + drivername + ")";
			customerANDVendorAccounts.TransactionMode = 55;
			customerANDVendorAccounts.Action = 1;
			customerANDVendorAccounts.AccountId = AccountID;
			customerANDVendorAccounts.TransactionEntity = "Retail Tourism Claim";
			customerANDVendorAccounts.ActivityLog = activityLog;
			customerANDVendorAccounts.ActivityLog.Source = "frmSetCommisions";
			customerANDVendorAccounts.User = usermodel;
			new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, isBankCheque: false);
			sqlTransaction.Commit();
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
		return true;
	}

	public bool ClaimLeaderCom(int ShopID, int tourID, string totalNetSales, string amount, string totalTAX, string leadername, int AccountID, SecurityUser usermodel)
	{
		CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt"));
		try
		{
			string text = "UPDATE tbltourmaster SET LeaderCommissionCalimby=" + Conversions.ToString(usermodel.UserID) + ",  LeaderCommissionAmount='" + amount + "',LeaderCommisionClaimDate='" + Strings.Format(dateTime, "yyyy-MM-dd hh:mm:ss tt") + "',LeaderCommissionClaimed=1,TotalNetSalesInTour='" + totalNetSales + "',TotalTAXInTour='" + totalTAX + "' where ID=" + Conversions.ToString(tourID) + " AND   shopid=" + Conversions.ToString(ShopID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tbltourmaster";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			customerANDVendorAccounts.EntityTransactionID = tourID;
			customerANDVendorAccounts.Shop = new Shop();
			customerANDVendorAccounts.Shop.ShopID = ShopID;
			customerANDVendorAccounts.NetTotal = Convert.ToDouble(decimal.Multiply(Convert.ToDecimal(amount), -1m));
			customerANDVendorAccounts.TransactionDate = dateTime;
			customerANDVendorAccounts.TransactionComments = "Payment made to Leader (" + leadername + ")";
			customerANDVendorAccounts.TransactionMode = 55;
			customerANDVendorAccounts.Action = 1;
			customerANDVendorAccounts.AccountId = AccountID;
			customerANDVendorAccounts.TransactionEntity = "Retail Tourism Claim";
			customerANDVendorAccounts.ActivityLog = activityLog;
			customerANDVendorAccounts.ActivityLog.Source = "frmSetCommisions";
			customerANDVendorAccounts.User = usermodel;
			new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, isBankCheque: false);
			sqlTransaction.Commit();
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
		return true;
	}

	public bool ClaimGuideCom(int ShopID, int tourID, string totalNetSales, string amount, string totalTAX, string guidename, int AccountID, SecurityUser usermodel)
	{
		CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt"));
		try
		{
			string text = "UPDATE tbltourmaster SET GuideCommissionCalimby=" + Conversions.ToString(usermodel.UserID) + ",   GuideCommissionAmount='" + amount + "',GuideCommissionClaimDate='" + Strings.Format(dateTime, "yyyy-MM-dd hh:mm:ss tt") + "',GuideCommissionClaimed=1,TotalNetSalesInTour='" + totalNetSales + "',TotalTAXInTour='" + totalTAX + "' where ID=" + Conversions.ToString(tourID) + " AND   shopid=" + Conversions.ToString(ShopID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tbltourmaster";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			customerANDVendorAccounts.EntityTransactionID = tourID;
			customerANDVendorAccounts.Shop = new Shop();
			customerANDVendorAccounts.Shop.ShopID = ShopID;
			customerANDVendorAccounts.NetTotal = Convert.ToDouble(decimal.Multiply(Convert.ToDecimal(amount), -1m));
			customerANDVendorAccounts.TransactionDate = dateTime;
			customerANDVendorAccounts.TransactionComments = "Payment made to Guide (" + guidename + ")";
			customerANDVendorAccounts.TransactionMode = 55;
			customerANDVendorAccounts.Action = 1;
			customerANDVendorAccounts.AccountId = AccountID;
			customerANDVendorAccounts.TransactionEntity = "Retail Tourism Claim";
			customerANDVendorAccounts.ActivityLog = activityLog;
			customerANDVendorAccounts.ActivityLog.Source = "frmSetCommisions";
			customerANDVendorAccounts.User = usermodel;
			new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, isBankCheque: false);
			sqlTransaction.Commit();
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
		return true;
	}

	public bool ClaimTransportCom(int ShopID, int tourID, string totalNetSales, string amount, string totalTAX, int AccountID, SecurityUser usermodel)
	{
		CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd hh:mm:ss tt"));
		try
		{
			string text = "UPDATE tbltourmaster SET  TransportCommissionCalimby=" + Conversions.ToString(usermodel.UserID) + ",    VehicleCommissionAmount='" + amount + "',VehicleCommissionClaimDate='" + Strings.Format(dateTime, "yyyy-MM-dd hh:mm:ss tt") + "',VehicleCommissionClaimed=1,TotalNetSalesInTour='" + totalNetSales + "',TotalTAXInTour='" + totalTAX + "' where ID=" + Conversions.ToString(tourID) + " AND   shopid=" + Conversions.ToString(ShopID);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tbltourmaster";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(tourID);
			activityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			customerANDVendorAccounts.EntityTransactionID = tourID;
			customerANDVendorAccounts.Shop = new Shop();
			customerANDVendorAccounts.Shop.ShopID = ShopID;
			customerANDVendorAccounts.NetTotal = Convert.ToDouble(decimal.Multiply(Convert.ToDecimal(amount), -1m));
			customerANDVendorAccounts.TransactionDate = dateTime;
			customerANDVendorAccounts.TransactionComments = "Payment made to Transport for claim";
			customerANDVendorAccounts.TransactionMode = 55;
			customerANDVendorAccounts.Action = 1;
			customerANDVendorAccounts.AccountId = AccountID;
			customerANDVendorAccounts.TransactionEntity = "Retail Tourism Claim";
			customerANDVendorAccounts.ActivityLog = activityLog;
			customerANDVendorAccounts.ActivityLog.Source = "frmSetCommisions";
			customerANDVendorAccounts.User = usermodel;
			new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, isBankCheque: false);
			sqlTransaction.Commit();
			bool result = default(bool);
			return result;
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

	public DataTable SettblSalesByTourID(int ShopID, int tourID)
	{
		try
		{
			string strSql = "SELECT tblDefShops.shop_name AS Shop,CONVERT(datetime, LEFT(tblsales.sale_date, 11)) AS Date,tblsales.sale_date AS Time,tblsales.sale_id AS Invoice,ISNULL(tblsaleslineitems.Unit_price, 0) AS [Retail Price],ISNULL(tblsaleslineitems.qty, 0) AS Quantity,ISNULL((tblsaleslineitems.unit_price * tblsaleslineitems.qty), 0) AS [Sales],ISNULL(tblsaleslineitems.product_discount_amount, 0) * ISNULL(tblsaleslineitems.qty, 0) AS Discount,ISNULL(product_mkt_Discount, 0) AS [Mkt Discount],ISNULL(product_adj_Discount, 0) [Adj Discount], tblSales.Cash_amt AS [Cash Amt], tblSales.Card_amt AS [Credit Card Amt], CASE WHEN (ISNULL(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN ISNULL(tblsaleslineitems.mem_discount_amount, 0) ELSE ISNULL(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblsaleslineitems.qty, 0) AS [Cust. Discount], (CASE WHEN tblSales.isMixSale = 'True' THEN 'Cash and CC' WHEN ISNULL(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' WHEN ISNULL(tblsales.isCreditSale, 0) > 0 THEN 'Credit Sales' ELSE 'Cash Sales' END) AS [MOP], (ISNULL(tblSalesLineItems.qty, 0) * ISNULL(tblSalesLineItems.avg_Cost, 0)) AS [Cost], CASE WHEN ISNULL(tblSales.showtagprice, 0) = 0 THEN (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) ELSE (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END)) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) - (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) END AS [Gross Margin], CASE WHEN ISNULL(tblSales.showtagprice, 0) = 0 THEN (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END)) ELSE (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (CASE WHEN (ISNULL(tblSalesLineItems.CustomerDiscount, 0) = 0) THEN ISNULL(tblSalesLineItems.mem_discount_amount, 0) ELSE ISNULL(tblSalesLineItems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) END AS [Gross Sale], ISNULL(tblsaleslineItems.vatchargedperunit, 0) * (tblSalesLineItems.qty / CASE ISNULL(tblSalesLineItems.pro_weight, 0) WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END) AS Tax, (CASE WHEN (ISNULL(tblsales.OfflineTillSaleID, 0) = 0) THEN 'False' ELSE 'True' END) AS [Offline Sale], (CASE WHEN (ISNULL(tblSalesLineItems.product_discount_amount, 0) = 0) THEN 'Non Discounted' ELSE 'Discounted' END) AS [Is Discounted], ISNULL(tblSales.ShowTagPrice, 0) AS ShowTagPrice, 0 AS [Secondary Cost], tblSales.Additional_Comments, ISNULL(TblDefReturnReasons.ReasonDescription, '') AS [Return Reason], ISNULL(tblDefDiscounts.DisCount_Name, '') AS [DiscountName], ISNULL(tblSales.SaleReturningNo, '') AS [ReturnNo] FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN tblDefDiscounts ON tblSalesLineItems.discount_ID = tblDefDiscounts.discount_ID INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN TblDefReturnReasons ON tblSalesLineItems.ReasonID = TblDefReturnReasons.ReasonID LEFT OUTER JOIN tblmemberinfo ON tblsales.member_id = tblmemberinfo.member_id AND tblsales.membershopid = tblmemberinfo.shop_id WHERE 1 = 1 AND tblDefProductPrice.End_date IS NULL AND tblDefProductPrice.end_date IS NULL and tblsales.tourid=" + Conversions.ToString(tourID) + " and tblsales.shop_id=" + Conversions.ToString(ShopID) + " ORDER BY tbldefshops.shop_name, tblsales.sale_Date, tblsales.sale_id OPTION (FORCE ORDER)";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int getAccountId()
	{
		try
		{
			string commandText = "select account_id from tbldefaccountheads where field_name='Retail Tourism Commission' and account_type='Expense'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToInteger(sqlDataReader["account_id"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		int result = default(int);
		return result;
	}

	public int getMaxTourDetailID(string shopcode, string poscode)
	{
		try
		{
			object right = checked(Strings.Len(shopcode.Trim()) + Strings.Len(poscode.Trim()) + 1);
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(max(convert(numeric,substring(barcode,", right), ",len(barcode)-1))),0)  as maxID from tbltourdetail  where barcode like '%"), shopcode.Trim()), poscode.Trim()), "%'"));
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToInteger(sqlDataReader["maxID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		int result = default(int);
		return result;
	}

	public bool CheckForHotel(int CompanyID)
	{
		try
		{
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow("select IsHotel from tblDefTourCompanies where id=" + Conversions.ToString(CompanyID) + " and IsHotel=1");
			if (dataRow != null)
			{
				return true;
			}
			return false;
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
