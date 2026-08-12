using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class MemberPointsDAL
{
	[DebuggerNonUserCode]
	public MemberPointsDAL()
	{
	}

	public DataTable ReadCurrentCustomersOpeningBalance(string strSearchCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblMemberPointsEarnings.Earnings_id,  RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], dbo.tblMemberInfo.member_name AS [Customer Name], dbo.tblDefShops.shop_name AS [Shop Name],  dbo.tblMemberInfo.phone_Mobile AS [Mobile Nomber], dbo.tblMemberInfo.Cust_Address AS Address,  dbo.tblMemberPointsEarnings.earned_points AS [Points Balance],case when tblMemberPointsEarnings.earned_points = 0 then 0  when tblMemberPointsEarnings.earned_points <> 0 then (tblMemberPointsEarnings.earned_points_value /tblMemberPointsEarnings.earned_points ) end As [One Point Value],tblMemberPointsEarnings.earned_points_value AS [Net Value],dbo.tblMemberPointsEarnings.member_id, dbo.tblMemberInfo.shop_id shop_id  FROM         dbo.tblMemberInfo INNER JOIN           dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id INNER JOIN           dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN           dbo.tblMemberPointsEarnings ON dbo.tblMemberInfo.member_id = dbo.tblMemberPointsEarnings.Member_Id AND            dbo.tblMemberInfo.shop_id = dbo.tblMemberPointsEarnings.Member_Shop_Id  WHERE     (dbo.tblMemberPointsEarnings.sale_id = 0) and isnull(tblMemberPointsEarnings.Points_Type,0)!=3 " + strSearchCondition + " union  SELECT      0 as Earnings_id,  RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No],  dbo.tblMemberInfo.member_name AS [Customer Name], dbo.tblDefShops.shop_name AS [Shop Name],    dbo.tblMemberInfo.phone_Mobile AS [Mobile Nomber], dbo.tblMemberInfo.Cust_Address AS Address,  0 AS [Points Balance],0 As [One Point Value],0 As [Net Value],dbo.tblMemberInfo.member_id, dbo.tblMemberInfo.shop_id as shop_id  FROM         dbo.tblMemberInfo INNER JOIN           dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id INNER JOIN           dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id  where RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)                       + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no), 2)  not in   (SELECT     RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)                        + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no), 2)   FROM         dbo.tblMemberInfo INNER JOIN                       dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id INNER JOIN                       dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN                       dbo.tblMemberPointsEarnings ON dbo.tblMemberInfo.member_id = dbo.tblMemberPointsEarnings.Member_Id AND                       dbo.tblMemberInfo.shop_id = dbo.tblMemberPointsEarnings.Member_Shop_Id  WHERE     (dbo.tblMemberPointsEarnings.sale_id = 0) and isnull(tblMemberPointsEarnings.Points_Type,0)!=3) " + strSearchCondition;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberPointsEarnings");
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

	public DataTable SelectCustomer(int shopId, int customerID)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblMemberInfo.Cust_Address, dbo.tblDefShops.shop_name, dbo.tblMemberInfo.phone_Mobile FROM         dbo.tblMemberInfo INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id WHERE dbo.tblMemberinfo.member_id = " + Conversions.ToString(customerID) + " And dbo.tblMemberinfo.shop_id = " + Conversions.ToString(shopId) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberCardStatus");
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

	public bool Deleted(MemberPointsModal objmbrPoints, string shopName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (MemberPointsCustomers listOfCustomer in objmbrPoints.ListOfCustomers)
			{
				string commandText = "select shop_id from tbldefshops where shop_name='" + shopName + "'";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "DELETE FROM tblMemberPointsEarnings  WHERE Earnings_id = '" + Conversions.ToString(listOfCustomer.Id) + "' and member_shop_id=" + Conversions.ToString(num) + "";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objmbrPoints.ActivityLog.SQLType = "DELETE";
				objmbrPoints.ActivityLog.TableName = "tblMemberPointsEarnings";
				objmbrPoints.ActivityLog.SQL = commandText;
				objmbrPoints.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objmbrPoints.ActivityLog, sqlTransaction);
			}
			objmbrPoints.ActivityLog.FormAction = "Delete";
			objmbrPoints.ActivityLog.LogRef = "";
			objmbrPoints.ActivityLog.RefType = "Earnings_id";
			UtilityDAL.BuildActivityLog(objmbrPoints.ActivityLog, sqlTransaction);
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

	public object CustomerIDExist(int customerID, int shopId)
	{
		try
		{
			string commandText = "Select count(*) from tblMemberPointsEarnings where member_id=" + Conversions.ToString(customerID) + " And  shop_id=" + Conversions.ToString(shopId) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				short num = default(short);
				while (sqlDataReader.Read())
				{
					num = checked((short)Conversions.ToInteger(sqlDataReader[0]));
				}
				if (num > 0)
				{
					return true;
				}
				return false;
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool IsCustomerExist(int paramId, string paramCustNO, int shopid)
	{
		try
		{
			string commandText = "Select count(*) from tblMemberPointsEarnings where member_id='" + paramCustNO + "' and member_shop_id=" + Conversions.ToString(shopid) + " and Earnings_id<>" + Conversions.ToString(paramId) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				short num = default(short);
				while (sqlDataReader.Read())
				{
					num = checked((short)Conversions.ToInteger(sqlDataReader[0]));
				}
				if (num > 0)
				{
					return true;
				}
				return false;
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetShopMembers(int ShopID, int CustomerID = 0)
	{
		try
		{
			object obj = "SELECT    ISNULL(tblMemberPointsEarnings.Earnings_ID,0) as Earnings_ID, tblDefShops.shop_name as [Shop Name],ISNULL(tblMemberPointsEarnings.earned_points,0) as [Points Balance], tblMemberInfo.member_name AS [Customer Name],RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.phone_Mobile as [Mobile Nomber], tblMemberInfo.Cust_Address as [Address], tblMemberInfo.member_id, tblMemberInfo.shop_id  FROM         tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id  INNER JOIN dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id   LEFT OUTER JOIN tblMemberPointsEarnings ON tblMemberInfo.Shop_id = tblMemberPointsEarnings.Member_shop_id AND tblMemberInfo.Member_id  = tblMemberPointsEarnings.Member_ID  where tblmemberInfo.shop_id = " + Conversions.ToString(ShopID) + " ";
			if (CustomerID > 0)
			{
				obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, " AND tblMemberInfo.Member_ID = "), CustomerID), " ");
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(obj), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberPointsEarnings");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool InsertData(MemberPointsModal ObjMemberPoints)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (ObjMemberPoints == null)
			{
				return true;
			}
			foreach (MemberPointsCustomers listOfCustomer in ObjMemberPoints.ListOfCustomers)
			{
				if (listOfCustomer.Id <= 0)
				{
					string commandText = "select isnull(max(Earnings_id),0)+1 from tblmemberpointsearnings";
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblMemberPointsEarnings (earnings_id,member_id ,sale_id,earned_points_value,Member_Shop_ID, shop_id, earned_points,earning_datetime,Points_Type)  VALUES ( " + Conversions.ToString(num) + ",'" + Conversions.ToString(listOfCustomer.MemberID) + "',0,N'" + listOfCustomer.Pointsvalue + "', N'" + Conversions.ToString(listOfCustomer.MemberShopID) + "',0, N'" + listOfCustomer.earnedPoints + "',getdate(),1) ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				}
				else
				{
					string commandText = "UPDATE tblMemberPointsEarnings SET member_id=" + Conversions.ToString(listOfCustomer.MemberID) + ", member_shop_id=" + Conversions.ToString(listOfCustomer.MemberShopID) + " ,earned_points=" + listOfCustomer.earnedPoints + " ,earning_datetime = getdate(),earned_points_value = '" + listOfCustomer.Pointsvalue + "',Points_Type = 1 WHERE Earnings_id=" + Conversions.ToString(listOfCustomer.Id) + " And member_shop_id=" + Conversions.ToString(listOfCustomer.MemberShopID) + " AND Member_id=" + Conversions.ToString(listOfCustomer.MemberID) + " and sale_id=0 and shop_id=0 ";
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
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

	public int AddCustomerLoaderData(MemberPointsModal ObjMemberPoints, string LogFilePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		int num = 0;
		string empty = string.Empty;
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Customer Card No");
		try
		{
			foreach (MemberPointsCustomers listOfCustomer in ObjMemberPoints.ListOfCustomers)
			{
				empty = "Select Member_id,Shop_id from tblmemberinfo where alternate_card_no='" + listOfCustomer.exsistingCardNo + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow == null)
				{
					num = checked(num + 1);
					stringBuilder.AppendLine(listOfCustomer.exsistingCardNo);
					string path = LogFilePath + "/../CustomerLog.txt";
					if (!File.Exists(path))
					{
						File.Create(path).Dispose();
					}
					else
					{
						File.Delete(path);
						File.Create(path).Dispose();
					}
					StreamWriter streamWriter = new StreamWriter(path);
					try
					{
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.Flush();
						streamWriter.Close();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						streamWriter.Close();
						ProjectData.ClearProjectError();
					}
					continue;
				}
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select count(*) from tblmemberpointsearnings where member_id=", dataRow[0]), " and member_shop_id="), dataRow[1]), " and sale_id=0"));
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
				listOfCustomer.Pointsvalue = Conversions.ToString(Interaction.IIf(listOfCustomer.OnePointPrice == 0.0, 0, Conversions.ToDouble(listOfCustomer.earnedPoints) * listOfCustomer.OnePointPrice));
				if (num2 == 0)
				{
					empty = "select isnull(max(Earnings_id),0)+1 from tblmemberpointsearnings";
					int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblMemberPointsEarnings (earnings_id,member_id ,sale_id,Member_Shop_ID, shop_id, earned_points,earning_datetime,earned_points_value)  VALUES ( " + Conversions.ToString(num3), ",'"), dataRow[0]), "',0, '"), dataRow[1]), "',0, N'"), listOfCustomer.earnedPoints), "',getdate(), N'"), listOfCustomer.Pointsvalue), "') "));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					listOfCustomer.ActivityLog.SQLType = "INSERT";
					listOfCustomer.ActivityLog.TableName = "tblMemberPointsEarnings";
					listOfCustomer.ActivityLog.SQL = empty;
					listOfCustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(listOfCustomer.ActivityLog, sqlTransaction);
				}
				else
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Update tblmemberpointsearnings set earned_points='" + listOfCustomer.earnedPoints, "' ,earned_points_value='"), listOfCustomer.Pointsvalue), "' where member_id="), dataRow[0]), " and member_shop_id="), dataRow[1]), " and sale_id=0"));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					listOfCustomer.ActivityLog.SQLType = "UPDATE";
					listOfCustomer.ActivityLog.TableName = "tblMemberPointsEarnings";
					listOfCustomer.ActivityLog.SQL = empty;
					listOfCustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(listOfCustomer.ActivityLog, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return num;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
	}

	public int AddCustomerLoaderDataCustomerNo(MemberPointsModal ObjMemberPoints, string LogFilePath)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		int num = 0;
		string empty = string.Empty;
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Customer No");
		try
		{
			foreach (MemberPointsCustomers listOfCustomer in ObjMemberPoints.ListOfCustomers)
			{
				empty = "select Member_id,tblDefShops.Shop_id from tblMemberInfo  inner join tblDefShops on tblDefShops.shop_id = tblMemberInfo.shop_id  where RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +  RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) ='" + listOfCustomer.exsistingCardNo + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow == null)
				{
					num = checked(num + 1);
					stringBuilder.AppendLine(listOfCustomer.exsistingCardNo);
					string path = LogFilePath + "/../CustomerLog.txt";
					if (!File.Exists(path))
					{
						File.Create(path).Dispose();
					}
					else
					{
						File.Delete(path);
						File.Create(path).Dispose();
					}
					StreamWriter streamWriter = new StreamWriter(path);
					try
					{
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.Flush();
						streamWriter.Close();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						streamWriter.Close();
						ProjectData.ClearProjectError();
					}
					continue;
				}
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select count(*) from tblmemberpointsearnings where member_id=", dataRow[0]), " and member_shop_id="), dataRow[1]), " and sale_id=0"));
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
				listOfCustomer.Pointsvalue = Conversions.ToString(Interaction.IIf(listOfCustomer.OnePointPrice == 0.0, 0, Conversions.ToDouble(listOfCustomer.earnedPoints) * listOfCustomer.OnePointPrice));
				if (num2 == 0)
				{
					empty = "select isnull(max(Earnings_id),0)+1 from tblmemberpointsearnings";
					int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblMemberPointsEarnings (earnings_id,member_id ,sale_id,Member_Shop_ID, shop_id, earned_points,earning_datetime,earned_points_value)  VALUES ( " + Conversions.ToString(num3), ",'"), dataRow[0]), "',0, '"), dataRow[1]), "',0, N'"), listOfCustomer.earnedPoints), "',getdate(), N'"), listOfCustomer.Pointsvalue), "') "));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					listOfCustomer.ActivityLog.SQLType = "INSERT";
					listOfCustomer.ActivityLog.TableName = "tblMemberPointsEarnings";
					listOfCustomer.ActivityLog.SQL = empty;
					listOfCustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(listOfCustomer.ActivityLog, sqlTransaction);
				}
				else
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Update tblmemberpointsearnings set earned_points='" + listOfCustomer.earnedPoints, "' ,earned_points_value='"), listOfCustomer.Pointsvalue), "' where member_id="), dataRow[0]), " and member_shop_id="), dataRow[1]), " and sale_id=0"));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					listOfCustomer.ActivityLog.SQLType = "UPDATE";
					listOfCustomer.ActivityLog.TableName = "tblMemberPointsEarnings";
					listOfCustomer.ActivityLog.SQL = empty;
					listOfCustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(listOfCustomer.ActivityLog, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return num;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
	}

	public DataTable ReadCustomersAdjustments(string strSearchCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     tblMemberPointsEarnings.Earnings_id, tblMemberPointsEarnings.Member_Id, tblMemberPointsEarnings.Member_Shop_Id,    RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No],    tblMemberInfo.member_name AS [Customer Name], tblDefShops.shop_name AS [Shop Name],     tblMemberPointsEarnings.earned_points AS [Earned Points], tblMemberPointsEarnings.earned_points_value as [Earned Points Value],tblmemberpointsearnings.earning_datetime as [Earning Date],tblmemberpointsearnings.remarks as [Remarks]   FROM         tblMemberPointsEarnings INNER JOIN   tblMemberInfo ON tblMemberPointsEarnings.Member_Id = tblMemberInfo.member_id AND    tblMemberPointsEarnings.Member_Shop_Id = tblMemberInfo.shop_id INNER JOIN   tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id   WHERE     (tblMemberPointsEarnings.shop_id = - 1) AND (tblMemberPointsEarnings.sale_id = - 1) and isnull(tblMemberPointsEarnings.Points_Type,0)!=3";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberPointsEarnings");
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

	public bool AdjustmentDeleted(MemberPointsCustomers objCustomer, string shopName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblMemberPointsEarnings  WHERE Earnings_id = '" + Conversions.ToString(objCustomer.Id) + "' and member_shop_id=" + Conversions.ToString(objCustomer.MemberShopID) + "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCustomer.ActivityLog.SQLType = "DELETE";
			objCustomer.ActivityLog.TableName = "tblMemberPointsEarnings";
			objCustomer.ActivityLog.SQL = text;
			objCustomer.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
			objCustomer.ActivityLog.FormAction = "Delete";
			objCustomer.ActivityLog.LogRef = "";
			objCustomer.ActivityLog.RefType = "Earnings_id";
			UtilityDAL.BuildActivityLog(objCustomer.ActivityLog, sqlTransaction);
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

	public bool InsertAdjustedData(MemberPointsCustomers objCustomers)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select isnull(max(Earnings_id),0)+1 from tblmemberpointsearnings";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblMemberPointsEarnings (earnings_id,member_id ,sale_id,earned_points_value,Member_Shop_ID, shop_id, earned_points,earning_datetime,Remarks)  VALUES ( " + Conversions.ToString(num) + ",'" + Conversions.ToString(objCustomers.MemberID) + "',-1,N'" + objCustomers.Pointsvalue + "', N'" + Conversions.ToString(objCustomers.MemberShopID) + "',-1, N'" + objCustomers.earnedPoints + "','" + Strings.Format(objCustomers.Datee, "yyyy-MM-dd hh:mm:ss tt") + "','" + objCustomers.remarks + "') ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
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

	public bool UpdateAdjustedData(MemberPointsCustomers objCustomers)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblMemberPointsEarnings SET member_id=" + Conversions.ToString(objCustomers.MemberID) + ", member_shop_id=" + Conversions.ToString(objCustomers.MemberShopID) + " ,earned_points=" + objCustomers.earnedPoints + " ,earned_points_value = '" + objCustomers.Pointsvalue + "',earning_datetime = '" + Strings.Format(objCustomers.Datee, "yyyy-MM-dd hh:mm:ss tt") + "',Remarks = '" + objCustomers.remarks + "'WHERE Earnings_id=" + Conversions.ToString(objCustomers.Id) + " And member_shop_id=" + Conversions.ToString(objCustomers.MemberShopID) + " AND member_id=" + Conversions.ToString(objCustomers.MemberID) + " and shop_id=-1 and sale_id=-1";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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

	public DataTable GetGroupPolicy(string strSearchCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT   * from tblDefGroupPolicy ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDefGroupPolicy");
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
