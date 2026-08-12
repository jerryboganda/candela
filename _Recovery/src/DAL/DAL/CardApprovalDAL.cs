using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CardApprovalDAL
{
	[DebuggerNonUserCode]
	public CardApprovalDAL()
	{
	}

	public DataTable GetAll(Customer ObjCustomer)
	{
		string text = "";
		try
		{
			string text2 = "SELECT tblMemberInfo.member_id as [Member Id],tblmemberinfo.member_type_id as Member_Type_ID, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No] ,  tblMemberInfo.member_name [Member Name], tblDefShops.shop_name [Shop Name], CASE WHEN len(tblMemberInfo.member_no) = 1 THEN '00000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 2 THEN '0000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 3 THEN '000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 4 THEN '00' +CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 5 THEN '0' + CONVERT(varchar(20),tblMemberInfo.member_no) ELSE CONVERT(varchar(20), tblMemberInfo.member_no) END + '-' + tblDefMemberTypes.percentage_code + '-' + CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END AS [Member No String],tblMemberInfo.start_date [Start Date], tblMemberInfo.expiry_date as [Expiry Date], tblDefMembershipGroups.Title [Field Name],CASE When (tblMemberInfo.end_date is NULL) THEN  tblMemberInfo.status  ELSE 'Expired'  END AS Status,Convert(bit,0) as [Approved], tblDefShops.shop_id [shop id] FROM tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN (select cboId as Id," + global::Utility.Utility.gstrSystemLanguage + " as Title from cbotablecollection where cboTableName='tblDefMamberShipGroups') tblDefMembershipGroups ON tblMemberInfo.group_id = tblDefMembershipGroups.Id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id ";
			text = "Where  tblMemberInfo.End_date is NULL  ";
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomer.NICNo, "     -       -", TextCompare: true) != 0)
			{
				text = text + " AND tblMemberInfo.nic_no = '" + ObjCustomer.NICNo + "'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomer.FamilyCode, "", TextCompare: true) != 0)
			{
				text = text + " AND tblMemberInfo.family_code = '" + ObjCustomer.FamilyCode + "'";
			}
			text2 += text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CardApprovalScreen");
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

	public DataTable Update(Customer Objcustomer, ArrayList arrlst, int Status = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		string text2 = Conversions.ToString(0);
		checked
		{
			try
			{
				int num = arrlst.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string[] array = Strings.Split(Conversions.ToString(arrlst[num2]), "&", -1, CompareMethod.Text);
					text2 = array[0];
					string text3 = array[1];
					string text4 = array[2];
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.ToString(), "True", TextCompare: true) == 0)
					{
						switch (Status)
						{
						case 0:
							text = "UPDATE tblmemberinfo SET card_approval = '" + text4 + "' WHERE member_Id=" + text2 + " and Shop_Id=" + text3;
							break;
						case 1:
							text = "UPDATE tblmemberinfo SET Status='Applied',card_approval = 0 WHERE member_Id=" + text2 + " and Shop_Id=" + text3;
							break;
						case 2:
							text = "UPDATE tblmemberinfo SET Status='Applied',card_approval = 1 WHERE member_Id=" + text2 + " and Shop_Id=" + text3;
							break;
						}
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						Objcustomer.ActivityLog.SQLType = "UPDATE";
						Objcustomer.ActivityLog.TableName = "tblmemberinfo";
						Objcustomer.ActivityLog.SQL = text;
						Objcustomer.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(Objcustomer.ActivityLog, sqlTransaction);
						switch (Status)
						{
						case 0:
							text = "update tblmemberinfo set card_approval = '" + text4 + "' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and member_id=" + text2 + " and shop_id=" + text3;
							break;
						case 1:
							text = "update tblmemberinfo set status='Applied',card_approval = 0 where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and  member_Id=" + text2 + " and shop_id=" + text3;
							break;
						case 2:
							text = "update tblmemberinfo set status='Applied',card_approval = 1 where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and  member_Id=" + text2 + " and shop_id=" + text3;
							break;
						}
						Objcustomer.ActivityLog.SQLType = "UPDATE";
						Objcustomer.ActivityLog.TableName = "tblmemberinfo";
						Objcustomer.ActivityLog.SQL = text;
						Objcustomer.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(Objcustomer.ActivityLog, sqlTransaction);
					}
					num2++;
				}
				Objcustomer.ActivityLog.FormAction = "UPDATE";
				Objcustomer.ActivityLog.LogRef = text2;
				Objcustomer.ActivityLog.RefType = "Customer ID";
				UtilityDAL.BuildActivityLog(Objcustomer.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				DataTable result = default(DataTable);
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
			}
		}
	}

	public DataTable GetCardStatus(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  cboID [Card Status ID] , " + global::Utility.Utility.gstrSystemLanguage + "  AS [Card Status Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'CboCardStatus' ORDER BY [Sort Order] ,  [Card Status Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAcquireTypeList.ToString());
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
