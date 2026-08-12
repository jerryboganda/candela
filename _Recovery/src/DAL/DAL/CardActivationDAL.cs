using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CardActivationDAL
{
	[DebuggerNonUserCode]
	public CardActivationDAL()
	{
	}

	public DataTable GetAll(CardActivationModel objMbrCardActvatn)
	{
		try
		{
			string text = "SELECT     tblMemberInfo.member_name as [MemberName], tblMemberInfo.phone_Mobile as [PhoneMobile], tblMemberInfo.phone_Res as [PhoneRes],tblMemberInfo.Cust_Address as [Address], tblDefCities.field_name as [City], tblDefCityAreas.field_name as [Area], tblMemberInfo.card_approval as [CardApproval],tblMemberInfo.member_id,tblmemberinfo.shop_id  FROM         tblMemberInfo LEFT OUTER JOIN tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id LEFT OUTER JOIN tblDefCityAreas ON tblMemberInfo.city_area_id = tblDefCityAreas.city_area_id WHERE 1=1";
			if (objMbrCardActvatn.MemberID != 0)
			{
				text = text + " AND tblMemberInfo.member_id = '" + Conversions.ToString(objMbrCardActvatn.MemberID) + "' AND tblMemberInfo.shop_id = '" + Conversions.ToString(objMbrCardActvatn.Shop.ShopID) + "'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objMbrCardActvatn.NIC.ToString(), "     -       -", TextCompare: true) != 0)
			{
				text = text + " AND tblMemberInfo.nic_no = '" + objMbrCardActvatn.NIC + "'";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberInfo");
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

	public DataTable GetEmail()
	{
		try
		{
			string selectCommandText = "select DISTINCT user_email as [Email] from tblSecurityUser where group_id = '1'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberInfo");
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

	public bool InsertPinCode(ArrayList arrList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				int num = arrList.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Customer customer = (Customer)arrList[num2];
					string text = "UPDATE tblMemberInfo SET tblMemberInfo.status = 'Activate',tblMemberInfo.Card_Pin_Code='" + customer.RandomNum + "' WHERE tblMemberInfo.member_id= " + Conversions.ToString(customer.MemberID) + " and shop_id=" + Conversions.ToString(customer.Shop.ShopID) + "";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					customer.ActivityLog.ShopID = -1;
					customer.ActivityLog.SQL = text;
					customer.ActivityLog.SQLType = "Update";
					customer.ActivityLog.TableName = "tblMemberInfo";
					UtilityDAL.BuildSQLLog(customer.ActivityLog, sqlTransaction);
					text = "update tblmemberinfo set status = 'Activate',card_pin_code='" + customer.RandomNum + "' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and tblmemberinfo.member_id= " + Conversions.ToString(customer.MemberID) + " and shop_id=" + Conversions.ToString(customer.Shop.ShopID) + "";
					customer.ActivityLog.ShopID = -1;
					customer.ActivityLog.SQL = text;
					customer.ActivityLog.SQLType = "Update";
					customer.ActivityLog.TableName = "tblMemberInfo";
					UtilityDAL.BuildSQLLogForWebstore(customer.ActivityLog, sqlTransaction);
					num2++;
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
				throw ex4;
			}
			finally
			{
				sqlConnection.Close();
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}

	public DataTable GetStatus(int memberID, int shopID)
	{
		try
		{
			string selectCommandText = "SELECT status AS [Status],Card_Approval as [Approvd] FROM tblMemberInfo WHERE member_Id=" + Conversions.ToString(memberID) + " and shop_id=" + Conversions.ToString(shopID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberInfo");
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

	public string GetRandomString(string nicNo)
	{
		checked
		{
			Random random = new Random((int)Math.Round(Conversions.ToDouble(nicNo) + (double)DateTime.Now.Millisecond));
			string text = random.Next(1000, 9999).ToString();
			string value = "123456789011121314151617189".Substring(random.Next(0, "123456789011121314151617189".Length - 1), 1);
			int startIndex = random.Next(0, text.Length - 1);
			return text.Remove(startIndex, 1).Insert(startIndex, value);
		}
	}

	public string GetPinCode(int member_id, int shop_id)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string result = default(string);
		try
		{
			string commandText = "Select card_pin_code from tblMemberInfo where member_id = '" + Conversions.ToString(member_id) + "' And shop_id=" + Conversions.ToString(shop_id) + "";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = Conversions.ToString(sqlDataReader["Card_pin_code"]);
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		return result;
	}

	public DataTable GetMultiCustomerData(Customer ObjCustomer)
	{
		string text = "";
		try
		{
			string text2 = "SELECT     tblMemberInfo.member_id AS [Member Id],tblmemberinfo.member_type_id as Member_Type_ID, ISNULL(RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-', '') + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) ELSE CONVERT(varchar(20),tblMemberInfo.card_duplicate_no) END AS [Customer No], tblMemberInfo.member_name AS [Member Name], tblDefShops.shop_id AS [shop id],  tblDefCities.field_name as [City], tblMemberInfo.phone_Mobile as [Mobile No], tblMemberInfo.phone_Res, tblMemberInfo.Cust_Address as [Customer Address], tblMemberInfo.nic_no as [Customer NIC],Convert(bit,0) as [Select] FROM         tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN    (SELECT     CboID AS Id, ENGL_US AS Title  FROM cboTableCollection  WHERE      (CboTableName = 'tblDefMamberShipGroups')) AS tblDefMembershipGroups ON   tblMemberInfo.group_id = tblDefMembershipGroups.Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id ";
			text = " Where tblMemberInfo.End_date is NULL ";
			if (ObjCustomer.MemberID != 0)
			{
				text = text + " And  tblMemberInfo.member_id = '" + Conversions.ToString(ObjCustomer.MemberID) + "' AND tblMemberInfo.shop_id = '" + Conversions.ToString(ObjCustomer.Shop.ShopID) + "'";
			}
			if (ObjCustomer.ShowPendingRequests == 1)
			{
				text += " AND tblMemberInfo.status = 'Applied' AND IsNull(tblMemberInfo.card_approval,0) = '0'";
			}
			else if (ObjCustomer.ShowPendingRequests == 2)
			{
				text += " AND tblMemberInfo.status = 'Applied' AND tblMemberInfo.card_approval = '1'";
			}
			else if (ObjCustomer.ShowPendingRequests == 3)
			{
				text += " AND tblMemberInfo.status = 'Activate' AND tblMemberInfo.card_approval = '1'";
			}
			if ((Conversions.ToDouble(ObjCustomer.MemberTypeID.ToString()) > 0.0) & (ObjCustomer.MemberID == 0))
			{
				text = text + " AND tblmemberinfo.member_type_id = " + ObjCustomer.MemberTypeID + "";
			}
			if (ObjCustomer.NICNo != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomer.NICNo, "     -       -", TextCompare: true) != 0)
			{
				text = text + " AND tblMemberInfo.nic_no = '" + ObjCustomer.NICNo + "'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomer.FamilyCode, "", TextCompare: true) != 0)
			{
				text = text + " AND tblMemberInfo.family_code = '" + ObjCustomer.FamilyCode + "'";
			}
			text2 += text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CardActivation");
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

	public void UpdateManualPinCodes(List<Tuple<int, int, string>> ChangedPinCode_list)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			string empty = string.Empty;
			foreach (Tuple<int, int, string> item in ChangedPinCode_list)
			{
				empty = "update tblmemberinfo set card_pin_code='" + global::Utility.Utility.SymmetricEncryption.Encrypt(item.Item3, "f") + "' where member_id=" + Conversions.ToString(item.Item1) + " and shop_id=" + Conversions.ToString(item.Item2) + "";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
				ActivityLog activityLog = new ActivityLog();
				activityLog.ShopID = -1;
				activityLog.SQL = empty;
				activityLog.SQLType = "Update";
				activityLog.TableName = "tblMemberInfo";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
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
	}
}
