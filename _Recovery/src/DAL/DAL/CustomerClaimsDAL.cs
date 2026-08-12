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
public class CustomerClaimsDAL
{
	[DebuggerNonUserCode]
	public CustomerClaimsDAL()
	{
	}

	public DataTable SearchRecords(CustomerClaimsModel ObjCustomerClaims)
	{
		string text = "";
		checked
		{
			try
			{
				string text2 = string.Empty;
				if (Conversions.ToDouble(ObjCustomerClaims.MemberID) != 0.0)
				{
					text2 = text2 + " AND (tblExchangeRequests.member_id =" + ObjCustomerClaims.MemberID + " ANd tblexchangerequests.member_shop_id= " + Conversions.ToString(ObjCustomerClaims.mem_Shop_ID) + ")";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFNoSearchFrom, "", TextCompare: true) != 0)
				{
					text2 = text2 + " AND tblExchangeRequests.erf_no BETWEEN '" + ObjCustomerClaims.CCFNoSearchFrom + "' AND '" + ObjCustomerClaims.CCFNoSearchTo + "'";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.MemberSearch, "", TextCompare: true) != 0)
				{
					text2 = text2 + " AND tblMemberInfo.member_no like '%" + ObjCustomerClaims.MemberSearch + "%'";
				}
				if (ObjCustomerClaims.DateFlag == 1)
				{
					text2 = text2 + " AND tblExchangeRequests.issue_date between '" + Strings.Format(ObjCustomerClaims.FromDateSearch, "yyyy-MM-dd") + "' and '" + Strings.Format(ObjCustomerClaims.ToDateSearch, "yyyy-MM-dd") + "'";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.ShopIDs, "", TextCompare: true) != 0)
				{
					text2 = text2 + " AND (tblDefShops.shop_id IN (" + ObjCustomerClaims.ShopIDs + "))";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFStatus, "Pending", TextCompare: true) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: true) != 0)
					{
						text2 += " AND ";
					}
					text2 += " (( tblExchangeRequestItems.pay_At_shop_date is null and tblExchangeRequestItems.disp_to_ho_date is  null and tblExchangeRequestItems.recv_at_ho_date is null and tblExchangeRequestItems.decision_at_ho_date is null and tblExchangeRequestItems.send_to_shop_date is null and tblExchangeRequestItems.close_at_shop_date is  null and tblExchangeRequestItems.verify_at_ho_date is null ) ";
				}
				Array array = default(Array);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFStatus, "Selected", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.SelectedCCF, "", TextCompare: true) != 0) ? true : false)
				{
					array = Strings.Split(ObjCustomerClaims.SelectedCCF, ",", -1, CompareMethod.Text);
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Select Any Value .. '", TextCompare: true) == 0)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Dispatched at HO'", TextCompare: true) == 0)
						{
							text2 += " AND ((tblExchangeRequestItems.disp_to_ho_date is not null ) OR";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Received at HO'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.recv_at_ho_date is not null ) OR") : (text2 + " AND ((tblExchangeRequestItems.recv_at_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Decided at HO'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.decision_at_ho_date is not null) OR") : (text2 + " AND ((tblExchangeRequestItems.decision_at_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Sent back to Shop'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.send_to_shop_date is not null ) OR") : (text2 + " AND ((tblExchangeRequestItems.send_to_shop_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Received back at Shop'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.recv_at_shop_from_ho_date is not null) OR") : (text2 + " AND ((tblExchangeRequestItems.recv_at_shop_from_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Verified at HO'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.verify_at_ho_date is not null  ) OR") : (text2 + " AND ((tblExchangeRequestItems.verify_at_ho_date is not null  ) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Closed CCF'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.close_at_shop_date is not null ) OR") : (text2 + " AND ((tblExchangeRequestItems.close_at_shop_date is not null ) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Time Barred CCF'", TextCompare: true) == 0)
						{
							text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0) ? (text2 + " (tblExchangeRequestItems.time_barred_date is not null ) OR") : (text2 + " AND ((tblExchangeRequestItems.time_barred_date is not null ) OR"));
						}
						num2++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text2, 2), "OR", TextCompare: true) == 0)
					{
						text2 = Strings.Left(text2, Strings.Len(text2) - 2);
					}
				}
				string text3 = " SELECT DISTINCT tblExchangeRequests.erf_id, tblExchangeRequests.member_id, '(' + tblDefShops.shop_code + ')  ' + tblDefShops.shop_name AS Shop_Name,  tblExchangeRequests.erf_no , CONVERT(VarChar(20), tblMemberInfo.member_no) + '-' + tblDefMemberTypes.percentage_code + '-' + CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END AS MemberNo, tblMemberInfo.member_name,tblExchangeRequests.issue_date , tblExchangeRequests.Comments, tblDefShops.shop_id FROM tblExchangeRequests INNER JOIN tblDefShops ON tblExchangeRequests.shop_id = tblDefShops.shop_id INNER JOIN tblExchangeRequestItems ON tblExchangeRequests.erf_id = tblExchangeRequestItems.erf_id AND tblExchangeRequests.shop_id = tblExchangeRequestItems.Shop_ID AND tblDefShops.shop_id = tblExchangeRequestItems.Shop_ID LEFT OUTER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON  tblExchangeRequests.member_id = tblMemberInfo.member_id ";
				text3 = " SELECT DISTINCT tblExchangeRequests.erf_id, tblExchangeRequests.member_id, '(' + tblDefShops.shop_code + ')  ' + tblDefShops.shop_name AS Shop_Name,  tblExchangeRequests.erf_no, tblExchangeRequests.Customer_name as member_name, tblExchangeRequests.issue_date, tblExchangeRequests.Comments,  tblDefShops.shop_id FROM tblExchangeRequests INNER JOIN tblDefShops ON tblExchangeRequests.shop_id = tblDefShops.shop_id INNER JOIN  tblExchangeRequestItems ON tblExchangeRequests.erf_id = tblExchangeRequestItems.erf_id AND  tblExchangeRequests.shop_id = tblExchangeRequestItems.Shop_ID LEFT OUTER JOIN  tblMemberInfo ON tblExchangeRequests.shop_id = tblMemberInfo.shop_id AND tblExchangeRequests.member_id = tblMemberInfo.member_id ";
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFStatus, "Selected", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.SelectedCCF, "", TextCompare: true) != 0) ? true : false)
				{
					if (array.Length > 0)
					{
						text3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { 0 }, null).ToString().Trim(), "'Select Any Value .. '", TextCompare: true) != 0) ? (text3 + " Where 1 = 1 " + text2 + ")") : (text3 + " Where 1 = 1 " + text2 + ""));
					}
				}
				else
				{
					text3 = text3 + " Where 1 = 1 " + text2 + ")";
				}
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text3, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable("CustomerClaimsMain");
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
	}

	public DataTable SearchRecordsDetail(CustomerClaimsModel ObjCustomerClaims)
	{
		string text = string.Empty;
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFStatus, "Pending", TextCompare: true) == 0)
				{
					text += " AND (( tblExchangeRequestItems.pay_At_shop_date is null and tblExchangeRequestItems.disp_to_ho_date is  null and tblExchangeRequestItems.recv_at_ho_date is null and tblExchangeRequestItems.decision_at_ho_date is null and tblExchangeRequestItems.send_to_shop_date is null and tblExchangeRequestItems.close_at_shop_date is  null and tblExchangeRequestItems.verify_at_ho_date is null ) ";
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.CCFStatus, "Selected", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomerClaims.SelectedCCF, "", TextCompare: true) != 0) ? true : false)
				{
					Array array = Strings.Split(ObjCustomerClaims.SelectedCCF, ",", -1, CompareMethod.Text);
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Select Any Value .. '", TextCompare: true) == 0)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Dispatched at HO'", TextCompare: true) == 0)
						{
							text += " AND ((tblExchangeRequestItems.disp_to_ho_date is not null) OR";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null), "'Received at HO'", TextCompare: true))
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.recv_at_ho_date is not null) OR") : (text + " (tblExchangeRequestItems.recv_at_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Decided at HO'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.decision_at_ho_date is not null) OR") : (text + " (tblExchangeRequestItems.decision_at_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Sent back to Shop'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.send_to_shop_date is not null ) OR") : (text + " (tblExchangeRequestItems.send_to_shop_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Received back at Shop'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.recv_at_shop_from_ho_date is not null) OR") : (text + " (tblExchangeRequestItems.recv_at_shop_from_ho_date is not null) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Verified at HO'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.verify_at_ho_date is not null  ) OR") : (text + " (tblExchangeRequestItems.verify_at_ho_date is not null  ) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Closed CCF'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.close_at_shop_date is not null ) OR") : (text + " (tblExchangeRequestItems.close_at_shop_date is not null ) OR"));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(NewLateBinding.LateIndexGet(array, new object[1] { num2 }, null).ToString().Trim(), "'Time Barred CCF'", TextCompare: true) == 0)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) != 0) ? (text + " AND ((tblExchangeRequestItems.time_barred_date is not null ) OR") : (text + " (tblExchangeRequestItems.time_barred_date is not null ) OR"));
						}
						num2++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(text, 2), "OR", TextCompare: true) == 0)
					{
						text = Strings.Left(text, Strings.Len(text) - 2);
					}
				}
				string text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "TRUE", TextCompare: true) != 0) ? (" SELECT tblExchangeRequestItems.erf_item_id, tblExchangeRequestItems.product_item_id, tblDefProducts.item_name AS ProductName, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode,  tblExchangeRequestItems.Customer_comm, case when tblExchangeRequestItems.Pay_AT_shop_date is null then 0 else 1 end  [Pay At Shop], case when tblExchangeRequestItems.disp_to_ho_date is null then 0 else 1 End  [Dispatched To Ho], case when tblExchangeRequestItems.recv_at_ho_date is null then 0 else 1 end  [Received at HO], case when tblExchangeRequestItems.decision_at_ho_date is null then 0 else 1 end  [Decided at Ho], case when tblExchangeRequestItems.send_to_shop_date is null then 0 else 1 end [Sent to Shop], case when tblExchangeRequestItems.recv_at_shop_from_ho_date is null then 0 else 1 end [Received at Shop], case when tblExchangeRequestItems.Close_at_shop_date is null then 0 else 1 end [Close At Shop],case when tblExchangeRequestItems.time_barred_date is null then 0 else 1 end [Time Barred], case when tblExchangeRequestItems.verify_at_ho_date is Null then 0 else 1 end [Verified at HO] FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND  tblExchangeRequestItems.Shop_ID = tblExchangeRequests.shop_id INNER JOIN tblProductItem ON tblExchangeRequestItems.product_item_id = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblExchangeRequestItems.erf_id = " + Conversions.ToString(ObjCustomerClaims.ERFID) + ") AND (tblExchangeRequestItems.Shop_ID IN (" + ObjCustomerClaims.ShopIDs + ")) ") : (" SELECT tblExchangeRequestItems.erf_item_id, tblExchangeRequestItems.product_item_id,  tblDefProducts.Product_number AS ProductCode, tblDefProducts.item_name AS ProductName, tblExchangeRequestItems.Customer_comm FROM tblExchangeRequestItems INNER JOIN tblExchangeRequests ON tblExchangeRequestItems.erf_id = tblExchangeRequests.erf_id AND tblExchangeRequestItems.Shop_ID = tblExchangeRequests.shop_id INNER JOIN tblProductItem ON tblExchangeRequestItems.product_item_id = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefProductCombinitions ON tblProductItem.Product_Combinition_ID = tblDefProductCombinitions.product_combinition_id AND tblDefProducts.product_id = tblDefProductCombinitions.product_id And tblDefProducts.product_id = tblDefProductCombinitions.product_id Where (tblExchangeRequestItems.erf_id = " + Conversions.ToString(ObjCustomerClaims.ERFID) + ") And (tblExchangeRequestItems.shop_id = " + ObjCustomerClaims.ShopIDs + ")  ORDER BY tblDefProducts.Product_number "));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0)
				{
					text2 = text2 + " " + text + ")";
				}
				text2 += "  ORDER BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable("CustomerClaimsDetail");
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
	}

	public DataTable GetCustomerClaims(CustomerClaimsModel ObjCustomerClaims)
	{
		try
		{
			string selectCommandText = " SELECT tblExchangeRequestItems.erf_item_id, tblMemberInfo.house_address + ' ' + tblMemberInfo.block_address + ' ' + tblMemberInfo.street_address + ', ' + tblDefCities.field_name AS MemberAddress, tblMemberInfo.phone_Res AS MemberPhone, tblExchangeRequestItems.Pay_AT_shop_date, tblExchangeRequestItems.pay_at_shop_comm, tblExchangeRequestItems.disp_to_ho_date, tblExchangeRequestItems.recv_at_ho_date, tblExchangeRequestItems.decision_at_ho_date, tblExchangeRequestItems.ho_decision, tblExchangeRequestItems.decision_at_ho_comm, tblExchangeRequestItems.send_to_shop_date, tblExchangeRequestItems.recv_at_shop_from_ho_date, tblExchangeRequestItems.Close_at_shop_date, tblExchangeRequestItems.Close_at_shop_comm, tblExchangeRequestItems.time_barred_date, tblExchangeRequestItems.time_barred_comm, tblExchangeRequestItems.verify_at_ho_date, tblExchangeRequestItems.verify_at_ho_comm, Current_Price, Discount, Member_Percentage FROM tblDefCities INNER JOIN tblMemberInfo ON tblDefCities.city_id = tblMemberInfo.city_ID RIGHT   OUTER JOIN tblExchangeRequests INNER JOIN tblExchangeRequestItems ON tblExchangeRequests.erf_id = tblExchangeRequestItems.erf_id ON tblMemberInfo.member_id = tblExchangeRequests.member_id WHERE  (tblExchangeRequestItems.erf_item_id = " + Conversions.ToString(ObjCustomerClaims.ERFID) + ") And (tblExchangeRequestItems.Shop_ID = " + ObjCustomerClaims.ShopIDs + ") ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerClaimsStatus");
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

	public bool AddRcords(CustomerClaimsModel objCustomerClaims)
	{
		bool flag = false;
		try
		{
			flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num;
			string text;
			if (!flag)
			{
				text = " Insert into tblExchangeRequests (shop_id, member_id, Sale_ID, erf_no, issue_date, Comments, Machine, Hand, Dry_Clean, Bleached, Rubbed, Tumbler, Sun, Shade, Dryer,CUstomer_name,Member_shop_id) VALUES (" + objCustomerClaims.ShopIDs + "," + Conversions.ToString(objCustomerClaims.Member.MemberID) + ", NULL, N'" + objCustomerClaims.ERFNO + "','" + Strings.Format(objCustomerClaims.IssueDate, "yyyy-MM-dd") + "', N'" + objCustomerClaims.Comments + "', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'" + objCustomerClaims.Customer_name + "','" + Conversions.ToString(objCustomerClaims.mem_Shop_ID) + "') Select Ident_Current('tblExchangeRequests') ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				num = checked((int)GetNewERFID(Conversions.ToInteger(objCustomerClaims.ShopIDs), sqlTransaction));
				text = " Insert into tblExchangeRequests (erf_id,shop_id, member_id, Sale_ID, erf_no, issue_date, Comments, Machine, Hand, Dry_Clean, Bleached, Rubbed, Tumbler, Sun, Shade, Dryer,CUstomer_name,Member_shop_id) VALUES (" + Conversions.ToString(num) + "," + objCustomerClaims.ShopIDs + "," + Conversions.ToString(objCustomerClaims.Member.MemberID) + ", NULL, N'" + objCustomerClaims.ERFNO + "','" + Strings.Format(objCustomerClaims.IssueDate, "yyyy-MM-dd") + "', N'" + objCustomerClaims.Comments + "', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'" + objCustomerClaims.Customer_name + "','" + Conversions.ToString(objCustomerClaims.mem_Shop_ID) + "')";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objCustomerClaims.ActivityLog.SQLType = "Save";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequests";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "Save";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(num);
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
			foreach (Product item in objCustomerClaims.ProductInfo)
			{
				if (!flag)
				{
					text = "Insert Into tblExchangeRequestItems (erf_id, product_item_id, Customer_comm, Shop_ID) VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(item.ProductID) + ", N'" + item.Comments + "', " + objCustomerClaims.ShopIDs + ")";
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				else
				{
					text = "Insert Into tblExchangeRequestItems (erf_item_id , erf_id, product_item_id, Customer_comm, Shop_ID) VALUES (" + Conversions.ToString(GetNewERFDetailID(Conversions.ToInteger(objCustomerClaims.ShopIDs), sqlTransaction)) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(item.ProductID) + ", N'" + item.Comments + "', " + objCustomerClaims.ShopIDs + ")";
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
				objCustomerClaims.ActivityLog.SQLType = "Save";
				objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
				objCustomerClaims.ActivityLog.SQL = text;
				objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
				objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
				UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetLatestERFNo(CustomerClaimsModel objCustomerClaims)
	{
		try
		{
			string selectCommandText = " SELECT isnull(max(convert(integer, isnull(erf_id,0))),0) + 1 AS NewERF From tblExchangeRequests WHERE (shop_id = " + objCustomerClaims.ShopIDs + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetLatestERFNo");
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

	public bool UpdateStatus_Pay_At_Shop(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  Pay_AT_shop_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', pay_at_shop_comm = N'" + objCustomerClaims.Comments + "',  Current_Price = " + Conversions.ToString(objCustomerClaims.CurrentPrice) + ",  Discount = " + Conversions.ToString(objCustomerClaims.Discount) + ",  Member_Percentage = " + Conversions.ToString(objCustomerClaims.MemberPercentage) + " WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_DispatchToHO(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  disp_to_ho_date  = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', Current_Price = " + Conversions.ToString(objCustomerClaims.CurrentPrice) + ",  Discount = " + Conversions.ToString(objCustomerClaims.Discount) + ",  Member_Percentage = " + Conversions.ToString(objCustomerClaims.MemberPercentage) + " WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_ReceiveFromHO(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  recv_at_shop_from_ho_date  = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "'  WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_CloseERF(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  Close_at_shop_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', Close_at_shop_comm = N'" + objCustomerClaims.Comments + "',  Member_Percentage = " + Conversions.ToString(objCustomerClaims.MemberPercentage) + " WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_TimeBarred(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  time_barred_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', time_barred_comm = N'" + objCustomerClaims.Comments + "'  WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_ReceiveAtHO(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  recv_at_ho_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "' WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_DecidedAtHO(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  decision_at_ho_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', decision_at_ho_comm = N'" + objCustomerClaims.Comments + "',  ho_decision = " + Conversions.ToString(objCustomerClaims.HODecision) + " WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_SendToShop(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  send_to_shop_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "'  WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateStatus_Verify(CustomerClaimsModel objCustomerClaims)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblExchangeRequestItems SET  verify_at_ho_date = '" + Strings.Format(objCustomerClaims.ToDate, "yyyy-MM-dd") + "', verify_at_ho_comm = N'" + objCustomerClaims.Comments + "'  WHERE erf_item_id = " + Conversions.ToString(objCustomerClaims.Erf_Item_ID) + " AND shop_id = " + objCustomerClaims.ShopIDs;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objCustomerClaims.ActivityLog.SQLType = "UPDATE";
			objCustomerClaims.ActivityLog.TableName = "tblExchangeRequestItems";
			objCustomerClaims.ActivityLog.SQL = text;
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(objCustomerClaims.ActivityLog, sqlTransaction);
			objCustomerClaims.ActivityLog.ShopID = Conversions.ToInteger(objCustomerClaims.ShopIDs);
			objCustomerClaims.ActivityLog.ScreenTitle = "Customer Claims";
			objCustomerClaims.ActivityLog.FormAction = "UPDATE";
			objCustomerClaims.ActivityLog.UserID = objCustomerClaims.ActivityLog.UserID;
			objCustomerClaims.ActivityLog.LogRef = Conversions.ToString(objCustomerClaims.Erf_Item_ID) + "," + objCustomerClaims.ShopIDs;
			objCustomerClaims.ActivityLog.RefType = "Erf Item Id, Shop ID";
			objCustomerClaims.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(objCustomerClaims.ActivityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	private long GetNewERFID(int ShopID, SqlTransaction Trans)
	{
		try
		{
			string strSql = "Select isnull(max(erf_id),0) + 1 from tblexchangeRequests where Shop_ID = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, Trans);
			if (dataRow != null)
			{
				return Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
			}
			throw new Exception("Error occured while retrieving new erf_id");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long GetNewERFDetailID(int ShopID, SqlTransaction Trans)
	{
		try
		{
			string strSql = "Select isnull(max(erf_item_id),0)  + 1 from tblexchangeRequestItems where Shop_ID = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, Trans);
			if (dataRow != null)
			{
				return Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
			}
			throw new Exception("Error occured while retrieving new erf_item_id");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
