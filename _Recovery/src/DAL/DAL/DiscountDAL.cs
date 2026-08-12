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
public class DiscountDAL
{
	private enum EnumChargeToValue
	{
		Product = 1,
		Invoice
	}
	private enum EnumOptionSelected
	{
		All,
		Selected
	}

	[DebuggerNonUserCode]
	public DiscountDAL()
	{
	}

	public bool Add(Discount ObjDiscount)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			SqlBulkCopy sqlBulkCopy = default(SqlBulkCopy);
			try
			{
				int num;
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDefDiscounts (discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks, discount_duration,Membership_Type,Is_Campaign, Exchange_Rate,which_Customer_Type, EnteredBy, EnteredDate, QtyDiscountConfiguration,IsShopBasedPrice)   values (N'" + ObjDiscount.DiscountName, "', N'"), ObjDiscount.DiscountCode), "', Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy hh:m tt")), "',108),Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy hh:m tt")), "',108), "), Conversions.ToString(ObjDiscount.SortOrder)), ", N'"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.MembershipType), ",'"), ObjDiscount.IsCampaign), "',"), ObjDiscount.ExchangeRate), ",'"), ObjDiscount.WhichCustomerTYpe), "' , "), ObjDiscount.EnteredBy), ", GetDate(), '"), ObjDiscount.QtyDiscountConfiguration), "' , '"), ObjDiscount.IsShopBasedPrice), "') "), " Select Ident_Current('tblDefDiscounts')"));
					num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDefDiscounts (discount_id,discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks, discount_duration,Membership_Type,Is_Campaign, Exchange_Rate,which_Customer_Type, EnteredBy, EnteredDate, QtyDiscountConfiguration,IsShopBasedPrice)   values (" + Conversions.ToString(num), ",N'"), ObjDiscount.DiscountName), "', N'"), ObjDiscount.DiscountCode), "', Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy hh:m tt")), "',108),Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy hh:m tt")), "',108), "), Conversions.ToString(ObjDiscount.SortOrder)), ", N'"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.MembershipType), ",'"), ObjDiscount.IsCampaign), "',"), ObjDiscount.ExchangeRate), ",'"), ObjDiscount.WhichCustomerTYpe), "' , "), ObjDiscount.EnteredBy), ", GetDate(), '"), ObjDiscount.QtyDiscountConfiguration), "','"), ObjDiscount.IsShopBasedPrice), "') "));
					string text = "";
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
					{
						text = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
					}
					ObjDiscount.ActivityLog.SQLType = "INSERT";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
					ObjDiscount.ActivityLog.SQL = commandText;
					ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
					UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefdiscounts (discount_id,discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, is_all_time, is_all_days, days_of_weeks, discount_duration,membership_type,is_campaign, exchange_rate,which_customer_type,candela_client_id, QtyDiscountConfiguration,IsShopBasedPrice)   values (" + Conversions.ToString(num), ",'"), ObjDiscount.DiscountName), "', '"), ObjDiscount.DiscountCode), "','"), Strings.Format(ObjDiscount.Discountstartdate, "yyyy-mm-dd hh:mm:ss")), "','"), Strings.Format(ObjDiscount.DiscountEndDate, "yyyy-mm-dd hh:mm:ss")), "', "), Conversions.ToString(ObjDiscount.SortOrder)), ", '"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "yyyy-mm-dd hh:mm:ss")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "yyyy-mm-dd hh:mm:ss")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.MembershipType), ",'"), ObjDiscount.IsCampaign), "',"), ObjDiscount.ExchangeRate), ",'"), ObjDiscount.WhichCustomerTYpe), "',"), global::Utility.Utility.gintWebStoreID), ", '"), ObjDiscount.QtyDiscountConfiguration), "', '"), ObjDiscount.IsShopBasedPrice), "')"));
					ObjDiscount.ActivityLog.SQLType = "INSERT";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
					ObjDiscount.ActivityLog.SQL = commandText;
					ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
					UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				}
				else
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDefDiscounts (discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks, discount_duration, Exchange_Rate, EnteredBy, EnteredDate, QtyDiscountConfiguration,IsShopBasedPrice)   values (N'" + ObjDiscount.DiscountName, "', N'"), ObjDiscount.DiscountCode), "', Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy hh:m tt")), "',108),Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy hh:m tt")), "',108), "), Conversions.ToString(ObjDiscount.SortOrder)), ", N'"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.ExchangeRate), ", "), ObjDiscount.EnteredBy), ", GetDate(), '"), ObjDiscount.QtyDiscountConfiguration), "', '"), ObjDiscount.IsShopBasedPrice), "') "), " Select Ident_Current('tblDefDiscounts')"));
					num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblDefDiscounts (discount_id,discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks, discount_duration, Exchange_Rate, EnteredBy, EnteredDate, QtyDiscountConfiguration,IsShopBasedPrice)   values (" + Conversions.ToString(num), ",N'"), ObjDiscount.DiscountName), "', N'"), ObjDiscount.DiscountCode), "', Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy hh:m tt")), "',108),Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy hh:m tt")), "',108), "), Conversions.ToString(ObjDiscount.SortOrder)), ", N'"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.ExchangeRate), ", "), ObjDiscount.EnteredBy), ", GetDate(), '"), ObjDiscount.QtyDiscountConfiguration), "', '"), ObjDiscount.IsShopBasedPrice), "') "));
					string text2 = "";
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
					{
						text2 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
					}
					ObjDiscount.ActivityLog.SQLType = "INSERT";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
					ObjDiscount.ActivityLog.SQL = commandText;
					ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
					UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefdiscounts (discount_id,discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments,  discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, is_all_time, is_all_days, days_of_weeks, discount_duration, exchange_rate,candela_client_id, QtyDiscountConfiguration,IsShopBasedPrice)   values (" + Conversions.ToString(num), ",'"), ObjDiscount.DiscountName), "', '"), ObjDiscount.DiscountCode), "', '"), Strings.Format(ObjDiscount.Discountstartdate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(ObjDiscount.DiscountEndDate, "yyyy-MM-dd HH:mm:ss")), "', "), Conversions.ToString(ObjDiscount.SortOrder)), ", '"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "yyyy-MM-dd HH:mm:ss")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.ExchangeRate), ","), global::Utility.Utility.gintWebStoreID), ", '"), ObjDiscount.QtyDiscountConfiguration), "', '"), ObjDiscount.IsShopBasedPrice), "') "));
					ObjDiscount.ActivityLog.SQLType = "INSERT";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
					ObjDiscount.ActivityLog.SQL = commandText;
					ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
					UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				}
				sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
				if (Conversions.ToDouble(ObjDiscount.ChargedTo) != 2.0)
				{
					if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 10.0) ? true : false)
					{
						DataTable dataTable = ObjDiscount.DtProducts.Clone();
						foreach (DataRow row in ObjDiscount.DtProducts.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable.ImportRow(row);
							}
						}
						dataTable.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
						if (Conversions.ToDouble(ObjDiscount.ChargedTo) != 2.0 && ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? true : false))
						{
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[10].ColumnName, "Product_Item_ID");
							if ((Conversions.ToDouble(ObjDiscount.DiscountType) == 11.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 12.0))
							{
								sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[13].ColumnName, "DiscCategory");
							}
							sqlBulkCopy.WriteToServer(dataTable);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
							{
								sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
								string commandText = ((!((Conversions.ToDouble(ObjDiscount.DiscountType) == 11.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 12.0))) ? ("exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', " + Conversions.ToString(num) + " ,0") : ("exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', '" + Conversions.ToString(num) + " and DiscCategory=''Q''' ,0"));
								DataTable dataTable2 = new DALReports().GetDataTable(commandText, sqlTransaction);
								sqlBulkCopy.ColumnMappings.Clear();
								sqlBulkCopy.BatchSize = 1;
								dataTable2.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
								dataTable2.Columns.Add("sql_type", typeof(string), "'INSERT'");
								dataTable2.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
								dataTable2.Columns[0].ColumnName = "sql_statement";
								dataTable2.Columns[0].SetOrdinal(3);
								string text3 = string.Empty;
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
								{
									text3 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
								}
								dataTable2.Columns.Add("shop_ids", typeof(string), "'" + text3 + "'");
								dataTable2.Columns.Add("User_id", typeof(string), "");
								dataTable2.Columns.Add("shop_id", typeof(string), " '0' ");
								sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
								sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
								sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
								sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
								sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
								sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
								sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
								sqlBulkCopy.WriteToServer(dataTable2);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
							{
								sqlBulkCopy.DestinationTableName = "tblDataLogforWebstore";
								string commandText = "exec InsertGeneratorForDiscountForWebStore 'tbldefdiscountproducts', 'discount_id', " + Conversions.ToString(num) + " ,0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
								DataTable dataTable3 = new DALReports().GetDataTable(commandText, sqlTransaction);
								sqlBulkCopy.ColumnMappings.Clear();
								sqlBulkCopy.BatchSize = 1;
								dataTable3.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "#");
								dataTable3.Columns.Add("sql_type", typeof(string), "'INSERT'");
								dataTable3.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
								dataTable3.Columns[0].ColumnName = "sql_statement";
								dataTable3.Columns[0].SetOrdinal(3);
								string text4 = string.Empty;
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
								{
									text4 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
								}
								dataTable3.Columns.Add("shop_ids", typeof(string), "'" + text4 + "'");
								dataTable3.Columns.Add("User_id", typeof(string), "");
								dataTable3.Columns.Add("shop_id", typeof(string), " '0' ");
								sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
								sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
								sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
								sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
								sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
								sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
								sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
								sqlBulkCopy.WriteToServer(dataTable3);
							}
						}
						if (((Conversions.ToDouble(ObjDiscount.DiscountType) == 11.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 12.0)) && ObjDiscount.ReportTemplateOfX != null)
						{
							SaveCriteria(ObjDiscount.ReportTemplateOfX, num, sqlTransaction);
						}
					}
					else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 8.0) ? true : false)
					{
						DataTable dataTable4 = ObjDiscount.DtProductsOfXCategory.Clone();
						foreach (DataRow row2 in ObjDiscount.DtProductsOfXCategory.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable4.ImportRow(row2);
							}
						}
						dataTable4.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[13].ColumnName, "DiscCategory");
						sqlBulkCopy.WriteToServer(dataTable4);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
							{
								sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
								string commandText = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', '" + Conversions.ToString(num) + " and DiscCategory=''X''' ,0";
								DataTable dataTable5 = new DALReports().GetDataTable(commandText, sqlTransaction);
								sqlBulkCopy.ColumnMappings.Clear();
								sqlBulkCopy.BatchSize = 1;
								dataTable5.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
								dataTable5.Columns.Add("sql_type", typeof(string), "'INSERT'");
								dataTable5.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
								dataTable5.Columns[0].ColumnName = "sql_statement";
								dataTable5.Columns[0].SetOrdinal(3);
								string text5 = string.Empty;
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
								{
									text5 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
								}
								dataTable5.Columns.Add("shop_ids", typeof(string), "'" + text5 + "'");
								dataTable5.Columns.Add("User_id", typeof(string), "");
								dataTable5.Columns.Add("shop_id", typeof(string), " '0' ");
								sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
								sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
								sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
								sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
								sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
								sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
								sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
								sqlBulkCopy.WriteToServer(dataTable5);
							}
							sqlBulkCopy.ColumnMappings.Clear();
							DataTable dataTable6 = ObjDiscount.DtProductsOfYCategory.Clone();
							foreach (DataRow row3 in ObjDiscount.DtProductsOfYCategory.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "True", TextCompare: true) == 0)
								{
									dataTable6.ImportRow(row3);
								}
							}
							dataTable6.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[10].ColumnName, "Product_Item_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[13].ColumnName, "DiscCategory");
							sqlBulkCopy.WriteToServer(dataTable6);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
							{
								sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
								string commandText = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', '" + Conversions.ToString(num) + " and DiscCategory=''Y''' ,0";
								DataTable dataTable7 = new DALReports().GetDataTable(commandText, sqlTransaction);
								sqlBulkCopy.ColumnMappings.Clear();
								sqlBulkCopy.BatchSize = 1;
								dataTable7.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
								dataTable7.Columns.Add("sql_type", typeof(string), "'INSERT'");
								dataTable7.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
								dataTable7.Columns[0].ColumnName = "sql_statement";
								dataTable7.Columns[0].SetOrdinal(3);
								string text6 = string.Empty;
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
								{
									text6 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
								}
								dataTable7.Columns.Add("shop_ids", typeof(string), "'" + text6 + "'");
								dataTable7.Columns.Add("User_id", typeof(string), "");
								dataTable7.Columns.Add("shop_id", typeof(string), " '0' ");
								sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
								sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
								sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
								sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
								sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
								sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
								sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
								sqlBulkCopy.WriteToServer(dataTable7);
							}
						}
					}
					else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 9.0) ? true : false)
					{
						DataTable dataTable8 = ObjDiscount.DtProductsOfXCategory.Clone();
						foreach (DataRow row4 in ObjDiscount.DtProductsOfXCategory.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row4["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable8.ImportRow(row4);
							}
						}
						dataTable8.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[13].ColumnName, "DiscCategory");
						sqlBulkCopy.WriteToServer(dataTable8);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
							string commandText = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', '" + Conversions.ToString(num) + " and DiscCategory=''N''' ,0";
							DataTable dataTable9 = new DALReports().GetDataTable(commandText, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable9.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
							dataTable9.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable9.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
							dataTable9.Columns[0].ColumnName = "sql_statement";
							dataTable9.Columns[0].SetOrdinal(3);
							string text7 = string.Empty;
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
							{
								text7 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
							}
							dataTable9.Columns.Add("shop_ids", typeof(string), "'" + text7 + "'");
							dataTable9.Columns.Add("User_id", typeof(string), "");
							dataTable9.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable9);
						}
						if (ObjDiscount.ReportTemplateOfX != null)
						{
							SaveCriteria(ObjDiscount.ReportTemplateOfX, num, sqlTransaction);
						}
						if (ObjDiscount.ReportTemplateOfY != null)
						{
							SaveCriteria(ObjDiscount.ReportTemplateOfY, num, sqlTransaction);
						}
					}
					else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 10.0) ? true : false)
					{
						DataTable dataTable10 = ObjDiscount.DtProductsTier.Clone();
						foreach (DataRow row5 in ObjDiscount.DtProductsTier.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["Checked"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable10.ImportRow(row5);
							}
						}
						dataTable10.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
						sqlBulkCopy.DestinationTableName = "tbldefdiscountProductsTier";
						sqlBulkCopy.ColumnMappings.Add(dataTable10.Columns["discount_id"].ColumnName, "Discount_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable10.Columns["ProductItemID"].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable10.Columns["FromQty"].ColumnName, "From_Qty");
						sqlBulkCopy.ColumnMappings.Add(dataTable10.Columns["ToQty"].ColumnName, "To_Qty");
						sqlBulkCopy.ColumnMappings.Add(dataTable10.Columns["Price"].ColumnName, "Price");
						sqlBulkCopy.WriteToServer(dataTable10);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
							string commandText = "exec InsertGeneratorForDiscount 'tbldefdiscountProductsTier', 'discount_id', " + Conversions.ToString(num) + ",0";
							DataTable dataTable11 = new DALReports().GetDataTable(commandText, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable11.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
							dataTable11.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable11.Columns.Add("table_name", typeof(string), "'tbldefdiscountProductsTier'");
							dataTable11.Columns[0].ColumnName = "sql_statement";
							dataTable11.Columns[0].SetOrdinal(3);
							string text8 = string.Empty;
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
							{
								text8 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
							}
							dataTable11.Columns.Add("shop_ids", typeof(string), "'" + text8 + "'");
							dataTable11.Columns.Add("User_id", typeof(string), "");
							dataTable11.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable11);
						}
						DataTable dataTable12 = dataTable10.Clone();
						DataRow[] array = dataTable10.DefaultView.ToTable(true, "ProductItemId").Select("ProductItemId<>0");
						DataRow[] array2 = array;
						foreach (DataRow dataRow6 in array2)
						{
							DataRow[] array3 = ObjDiscount.DtProductsTier.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ProductItemId]=", dataRow6["ProductItemId"])));
							dataTable12.ImportRow(array3[0]);
						}
						dataTable12.Columns.Add("discount_type", typeof(string), ObjDiscount.DiscountType);
						sqlBulkCopy.ColumnMappings.Clear();
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable12.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable12.Columns["Price"].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable12.Columns["discount_type"].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable12.Columns["ProductItemId"].ColumnName, "Product_Item_ID");
						sqlBulkCopy.WriteToServer(dataTable12);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
							string commandText = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', " + Conversions.ToString(num) + " ,0";
							DataTable dataTable13 = new DALReports().GetDataTable(commandText, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable13.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
							dataTable13.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable13.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
							dataTable13.Columns[0].ColumnName = "sql_statement";
							dataTable13.Columns[0].SetOrdinal(3);
							string text9 = string.Empty;
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
							{
								text9 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
							}
							dataTable13.Columns.Add("shop_ids", typeof(string), "'" + text9 + "'");
							dataTable13.Columns.Add("User_id", typeof(string), "");
							dataTable13.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable13);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogforWebstore";
							string commandText = "exec InsertGeneratorForDiscountForWebStore 'tbldefdiscountproducts', 'discount_id', " + Conversions.ToString(num) + " ,0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
							DataTable dataTable14 = new DALReports().GetDataTable(commandText, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable14.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "#");
							dataTable14.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable14.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
							dataTable14.Columns[0].ColumnName = "sql_statement";
							dataTable14.Columns[0].SetOrdinal(3);
							string text10 = string.Empty;
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
							{
								text10 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
							}
							dataTable14.Columns.Add("shop_ids", typeof(string), "'" + text10 + "'");
							dataTable14.Columns.Add("User_id", typeof(string), "");
							dataTable14.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable14);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0)
				{
					DataTable dataTable15 = ObjDiscount.DtShops.Clone();
					foreach (DataRow row6 in ObjDiscount.DtShops.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row6[0].ToString(), "True", TextCompare: true) == 0)
						{
							dataTable15.ImportRow(row6);
						}
					}
					dataTable15.Columns.Add("discount_id", typeof(long), Conversions.ToString(num));
					sqlBulkCopy.DestinationTableName = "tblDefDiscountShops";
					sqlBulkCopy.ColumnMappings.Clear();
					sqlBulkCopy.ColumnMappings.Add(dataTable15.Columns["discount_id"].ColumnName, "discount_id");
					sqlBulkCopy.ColumnMappings.Add(dataTable15.Columns[1].ColumnName, "shop_id");
					sqlBulkCopy.WriteToServer(dataTable15);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
					{
						sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
						string commandText = "exec InsertGeneratorForDiscount 'tblDefDiscountShops', 'discount_id', " + Conversions.ToString(num) + ",1";
						DataTable dataTable16 = new DALReports().GetDataTable(commandText, sqlTransaction);
						sqlBulkCopy.ColumnMappings.Clear();
						sqlBulkCopy.BatchSize = 1;
						dataTable16.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
						dataTable16.Columns.Add("sql_type", typeof(string), "'INSERT'");
						dataTable16.Columns.Add("table_name", typeof(string), "'tblDefDiscountShops'");
						dataTable16.Columns[0].ColumnName = "sql_statement";
						dataTable16.Columns[0].SetOrdinal(3);
						dataTable16.Columns.Add("User_id", typeof(string), "");
						string text11 = string.Empty;
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
						{
							text11 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
						}
						dataTable16.Columns.Add("shop_ids", typeof(string), "'" + text11 + "'");
						sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
						sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
						sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
						sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
						sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
						sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
						sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
						sqlBulkCopy.WriteToServer(dataTable16);
					}
					if (((Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
					{
						sqlBulkCopy.DestinationTableName = "tblDataLogforWebstore";
						string commandText = "exec InsertGeneratorForDiscountForWebStore 'tbldefdiscountshops', 'discount_id', " + Conversions.ToString(num) + ",1," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
						DataTable dataTable17 = new DALReports().GetDataTable(commandText, sqlTransaction);
						sqlBulkCopy.ColumnMappings.Clear();
						sqlBulkCopy.BatchSize = 1;
						dataTable17.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "#");
						dataTable17.Columns.Add("sql_type", typeof(string), "'INSERT'");
						dataTable17.Columns.Add("table_name", typeof(string), "'tblDefDiscountShops'");
						dataTable17.Columns[0].ColumnName = "sql_statement";
						dataTable17.Columns[0].SetOrdinal(3);
						dataTable17.Columns.Add("User_id", typeof(string), "");
						string text12 = string.Empty;
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
						{
							text12 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1);
						}
						dataTable17.Columns.Add("shop_ids", typeof(string), "'" + text12 + "'");
						sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
						sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
						sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
						sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
						sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
						sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
						sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
						sqlBulkCopy.WriteToServer(dataTable17);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichCustomerTYpe, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0)
				{
					string[] array4 = Strings.Split(ObjDiscount.ListOfSelectedCustomerTypeID, ",", -1, CompareMethod.Text);
					int num2 = array4.Length - 1;
					int num3 = 1;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						string commandText = "insert into tblDefDiscountCustomerType (Discount_Id,Customer_Type_Id) Values (" + Conversions.ToString(num) + "," + array4[num3] + ") select ident_current('tblDefDiscountCustomerType')";
						int num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
						commandText = "insert into tblDefDiscountCustomerType (id,Discount_Id,Customer_Type_Id) Values (" + Conversions.ToString(num6) + "," + Conversions.ToString(num) + "," + array4[num3] + ")";
						ObjDiscount.ActivityLog.SQLType = "INSERT";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
						ObjDiscount.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
						commandText = "insert into tbldefdiscountcustomertype (id,discount_id,customer_type_id,candela_client_id) values (" + Conversions.ToString(num6) + "," + Conversions.ToString(num) + "," + array4[num3] + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
						ObjDiscount.ActivityLog.SQLType = "INSERT";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
						ObjDiscount.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
						num3++;
					}
				}
				ObjDiscount.ActivityLog.FormAction = "Save";
				ObjDiscount.ActivityLog.LogRef = Conversions.ToString(num);
				ObjDiscount.ActivityLog.RefType = "Discount ID";
				UtilityDAL.BuildActivityLog(ObjDiscount.ActivityLog, sqlTransaction);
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
				sqlBulkCopy.Close();
			}
		}
	}

	public bool Update(Discount ObjDiscount)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
		try
		{
			int discountID;
			string text;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefDiscounts set  discount_name = N'" + ObjDiscount.DiscountName, "', "), " discount_code = N'"), ObjDiscount.DiscountCode), "', "), " discount_start_date = Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy")), "',108), "), " discount_end_date =Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy")), "',108), "), " discount_start_time = '"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "', "), " discount_end_time ='"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "', "), " sort_order = '"), Conversions.ToString(ObjDiscount.SortOrder)), "', "), " Comments =N'"), ObjDiscount.Comments), "' , "), " discount= "), Conversions.ToString(ObjDiscount.DiscountValue)), ", "), " discount_type= '"), ObjDiscount.DiscountType), "', "), " charged_to = '"), ObjDiscount.ChargedTo), "', "), " discount_category ='"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "', "), " which_products= '"), ObjDiscount.WhichProducts), "', "), " which_shops = '"), ObjDiscount.WhichShops), "', "), " mkt_applicable_for  ='"), ObjDiscount.MktApplicableFor), "' "), " ,Is_All_Time="), Interaction.IIf(ObjDiscount.IsAllTime, 1, 0)), " , "), " Is_All_Days="), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ", "), " Days_of_Weeks='"), ObjDiscount.SelectedDaysIDs), "' ,"), " discount_duration="), ObjDiscount.DiscountDuration), ","), " Membership_Type = "), ObjDiscount.MembershipType), ","), " Is_Campaign = '"), ObjDiscount.IsCampaign), "',"), " which_Customer_Type = '"), ObjDiscount.WhichCustomerTYpe), "' ,"), " EditedBy= "), ObjDiscount.EditedBy), ", "), " QtydiscountConfiguration = '"), ObjDiscount.QtyDiscountConfiguration), "',"), " IsShopBasedPrice = '"), ObjDiscount.IsShopBasedPrice), "',"), " EditedDate= GetDate() "), " WHERE discount_id = '"), ObjDiscount.DiscountID), "'"));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				discountID = ObjDiscount.DiscountID;
				ObjDiscount.ActivityLog.SQLType = "UPDATE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = text;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefdiscounts set  discount_name = '" + ObjDiscount.DiscountName, "', "), " discount_code = '"), ObjDiscount.DiscountCode), "', "), " discount_start_date = '"), Strings.Format(ObjDiscount.Discountstartdate, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_end_date ='"), Strings.Format(ObjDiscount.DiscountEndDate, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_start_time = '"), Strings.Format(ObjDiscount.DiscountStartTime, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_end_time ='"), Strings.Format(ObjDiscount.DiscountEndTime, "yyyy-MM-dd HH:mm:ss")), "', "), " sort_order = '"), Conversions.ToString(ObjDiscount.SortOrder)), "', "), " comments ='"), ObjDiscount.Comments), "' , "), " discount= "), Conversions.ToString(ObjDiscount.DiscountValue)), ", "), " discount_type= '"), ObjDiscount.DiscountType), "', "), " charged_to = '"), ObjDiscount.ChargedTo), "', "), " discount_category ='"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "', "), " which_products= '"), ObjDiscount.WhichProducts), "', "), " which_shops = '"), ObjDiscount.WhichShops), "', "), " mkt_applicable_for  ='"), ObjDiscount.MktApplicableFor), "' "), " ,is_all_time="), Interaction.IIf(ObjDiscount.IsAllTime, 1, 0)), " , "), " is_all_days="), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ", "), " days_of_weeks='"), ObjDiscount.SelectedDaysIDs), "' ,"), " discount_duration="), ObjDiscount.DiscountDuration), ","), " membership_type = "), ObjDiscount.MembershipType), ","), " is_campaign = '"), ObjDiscount.IsCampaign), "',"), " which_customer_type = '"), ObjDiscount.WhichCustomerTYpe), "',"), " editedby= "), ObjDiscount.EditedBy), ", "), " QtydiscountConfiguration = '"), ObjDiscount.QtyDiscountConfiguration), "',"), " IsShopBasedPrice = '"), ObjDiscount.IsShopBasedPrice), "',"), " editeddate= '"), Strings.Format(ObjDiscount.EditedDate, "yyyy-MM-dd HH:mm:ss")), "' "), " where discount_id = '"), ObjDiscount.DiscountID), "' and candela_client_id = "), global::Utility.Utility.gintWebStoreID), ""));
			}
			else
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefDiscounts set  discount_name = N'" + ObjDiscount.DiscountName, "', "), " discount_code = N'"), ObjDiscount.DiscountCode), "', "), " discount_start_date = Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy")), "',108), "), " discount_end_date =Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy")), "',108), "), " discount_start_time = '"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "', "), " discount_end_time ='"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "', "), " sort_order = '"), Conversions.ToString(ObjDiscount.SortOrder)), "', "), " Comments =N'"), ObjDiscount.Comments), "' , "), " discount= "), Conversions.ToString(ObjDiscount.DiscountValue)), ", "), " discount_type= '"), ObjDiscount.DiscountType), "', "), " charged_to = '"), ObjDiscount.ChargedTo), "', "), " discount_category ='"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "', "), " which_products= '"), ObjDiscount.WhichProducts), "', "), " which_shops = '"), ObjDiscount.WhichShops), "', "), " mkt_applicable_for  ='"), ObjDiscount.MktApplicableFor), "' "), " ,Is_All_Time="), Interaction.IIf(ObjDiscount.IsAllTime, 1, 0)), " , "), " Is_All_Days="), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ", "), " Days_of_Weeks='"), ObjDiscount.SelectedDaysIDs), "' ,"), " discount_duration="), ObjDiscount.DiscountDuration), " ,"), " QtydiscountConfiguration = '"), ObjDiscount.QtyDiscountConfiguration), "',"), " IsShopBasedPrice = '"), ObjDiscount.IsShopBasedPrice), "',"), " EditedBy= "), ObjDiscount.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE discount_id = '"), ObjDiscount.DiscountID), "'"));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				discountID = ObjDiscount.DiscountID;
				ObjDiscount.ActivityLog.SQLType = "UPDATE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = text;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefdiscounts set  discount_name = '" + ObjDiscount.DiscountName, "', "), " discount_code = '"), ObjDiscount.DiscountCode), "', "), " discount_start_date = '"), Strings.Format(ObjDiscount.Discountstartdate, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_end_date ='"), Strings.Format(ObjDiscount.DiscountEndDate, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_start_time = '"), Strings.Format(ObjDiscount.DiscountStartTime, "yyyy-MM-dd HH:mm:ss")), "', "), " discount_end_time ='"), Strings.Format(ObjDiscount.DiscountEndTime, "yyyy-MM-dd HH:mm:ss")), "', "), " sort_order = '"), Conversions.ToString(ObjDiscount.SortOrder)), "', "), " comments ='"), ObjDiscount.Comments), "' , "), " discount= "), Conversions.ToString(ObjDiscount.DiscountValue)), ", "), " discount_type= '"), ObjDiscount.DiscountType), "', "), " charged_to = '"), ObjDiscount.ChargedTo), "', "), " discount_category ='"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "', "), " which_products= '"), ObjDiscount.WhichProducts), "', "), " which_shops = '"), ObjDiscount.WhichShops), "', "), " mkt_applicable_for  ='"), ObjDiscount.MktApplicableFor), "' "), " ,is_all_time="), Interaction.IIf(ObjDiscount.IsAllTime, 1, 0)), " , "), " is_all_days="), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ", "), " days_of_weeks='"), ObjDiscount.SelectedDaysIDs), "' ,"), " discount_duration="), ObjDiscount.DiscountDuration), ","), " QtydiscountConfiguration = '"), ObjDiscount.QtyDiscountConfiguration), "',"), " IsShopBasedPrice = '"), ObjDiscount.IsShopBasedPrice), "',"), " editedby="), ObjDiscount.EditedBy), ","), " editeddate= '"), Strings.Format(ObjDiscount.EditedDate, "yyyy-MM-dd HH:mm:ss")), "' "), " where discount_id = '"), ObjDiscount.DiscountID), "' and candela_client_id = "), global::Utility.Utility.gintWebStoreID), ""));
			}
			string text2 = "";
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
			{
				text2 = Strings.Mid(ObjDiscount.ListOfSelectedShopId, checked(Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1));
			}
			ObjDiscount.ActivityLog.SQLType = "UPDATE";
			ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
			ObjDiscount.ActivityLog.SQL = text;
			ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
			UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("If not Exists(Select * from tblDefDiscounts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID), "' ) "), " Begin insert into tblDefDiscounts (discount_id,discount_name, discount_code, discount_start_date, discount_end_date, sort_order, comments, "), " discount, discount_type, charged_to,  discount_category, which_products, which_shops, mkt_applicable_for,discount_start_time, discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks, discount_duration,Membership_Type,Is_Campaign, Exchange_Rate,which_Customer_Type, EnteredBy, EnteredDate, QtydiscountConfiguration,IsShopBasedPrice)  "), " values ('"), Conversions.ToString(ObjDiscount.DiscountID)), "',N'"), ObjDiscount.DiscountName), "', N'"), ObjDiscount.DiscountCode), "', Convert(datetime,'"), Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy hh:m tt")), "',108),Convert(datetime,'"), Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy hh:m tt")), "',108), "), Conversions.ToString(ObjDiscount.SortOrder)), ", N'"), ObjDiscount.Comments), "', "), ""), Conversions.ToString(ObjDiscount.DiscountValue)), ",  '"), ObjDiscount.DiscountType), "' , '"), ObjDiscount.ChargedTo), "' ,'"), Interaction.IIf(Conversions.ToBoolean(ObjDiscount.DiscountCategory), 1, 0)), "' , '"), ObjDiscount.WhichProducts), "', '"), ObjDiscount.WhichShops), "' ,'"), ObjDiscount.MktApplicableFor), "','"), Strings.Format(ObjDiscount.DiscountStartTime, "dd/MMM/yyyy hh:mm tt")), "','"), Strings.Format(ObjDiscount.DiscountEndTime, "dd/MMM/yyyy hh:mm tt")), "',"), Interaction.IIf(!ObjDiscount.IsAllTime, 0, 1)), " ,"), Interaction.IIf(ObjDiscount.IsAllDays, 1, 0)), ",'"), ObjDiscount.SelectedDaysIDs), "' ,"), ObjDiscount.DiscountDuration), ","), ObjDiscount.MembershipType), ",'"), ObjDiscount.IsCampaign), "',"), ObjDiscount.ExchangeRate), ",'"), ObjDiscount.WhichCustomerTYpe), "' , "), ObjDiscount.EnteredBy), ", GetDate(), '"), ObjDiscount.QtyDiscountConfiguration), "', '"), ObjDiscount.IsShopBasedPrice), "') End "));
			ObjDiscount.ActivityLog.SQLType = "INSERT";
			ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
			ObjDiscount.ActivityLog.SQL = text;
			ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
			UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (text2.Length > 0)
			{
				DataTable dataTable = new DALReports().GetDataTable("select Shop_ID from tbldefDiscountShops where Discount_ID = " + Conversions.ToString(discountID) + " and Shop_ID in (" + text2 + ")", sqlTransaction);
				if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						text3 = ((text3.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",", row["shop_Id"]))) : Conversions.ToString(row["shop_Id"]));
					}
				}
				string[] array = text2.Split(',');
				foreach (string text5 in array)
				{
					bool flag = false;
					string[] array2 = text3.Split(',');
					foreach (string right in array2)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, right, TextCompare: true) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						text4 = ((text4.Length != 0) ? (text4 + "," + text5) : text5);
					}
				}
			}
			if (Conversions.ToDouble(ObjDiscount.ChargedTo) != 2.0)
			{
				if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? true : false)
				{
					text = "delete from tblDefDiscountProducts Where Discount_id  = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					ObjDiscount.ActivityLog.SQLType = "DELETE";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text2;
					UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
					text = "delete from tbldefdiscountproducts where discount_id  = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
					ObjDiscount.ActivityLog.SQLType = "DELETE";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text2;
					UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				}
				else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && ObjDiscount.ClearGridPressed) ? true : false)
				{
					if (ObjDiscount.ClearGridPressed)
					{
						text = "delete from tblDefDiscountProducts Where Discount_id  = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						ObjDiscount.ActivityLog.SQLType = "DELETE";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
						ObjDiscount.ActivityLog.SQL = text;
						ObjDiscount.ActivityLog.ShopIDList = text2;
						UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
						text = "delete from tbldefdiscountproducts where discount_id  = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
						ObjDiscount.ActivityLog.SQLType = "DELETE";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
						ObjDiscount.ActivityLog.SQL = text;
						ObjDiscount.ActivityLog.ShopIDList = text2;
						UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
					}
					DataTable dataTable2 = ObjDiscount.DtProducts.Clone();
					foreach (DataRow row2 in ObjDiscount.DtProducts.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["SelectMe"].ToString(), "True", TextCompare: true) == 0)
						{
							dataTable2.ImportRow(row2);
						}
					}
					dataTable2.Columns.Add("discount_id", typeof(long), Conversions.ToString(discountID));
					if (Conversions.ToDouble(ObjDiscount.ChargedTo) != 2.0 && ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? true : false))
					{
						sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.WriteToServer(dataTable2);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
							text = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', " + Conversions.ToString(discountID) + " ,0";
							DataTable dataTable3 = new DALReports().GetDataTable(text, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable3.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
							dataTable3.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable3.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
							dataTable3.Columns[0].ColumnName = "sql_statement";
							dataTable3.Columns[0].SetOrdinal(3);
							dataTable3.Columns.Add("shop_ids", typeof(string), "'" + text2 + "'");
							dataTable3.Columns.Add("User_id", typeof(string), "");
							dataTable3.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable3);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
						{
							sqlBulkCopy.DestinationTableName = "tblDataLogforWebstore";
							text = "exec InsertGeneratorForDiscountForWebStore 'tbldefdiscountproducts', 'discount_id', " + Conversions.ToString(discountID) + " ,0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
							DataTable dataTable4 = new DALReports().GetDataTable(text, sqlTransaction);
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy.BatchSize = 1;
							dataTable4.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "#");
							dataTable4.Columns.Add("sql_type", typeof(string), "'INSERT'");
							dataTable4.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
							dataTable4.Columns[0].ColumnName = "sql_statement";
							dataTable4.Columns[0].SetOrdinal(3);
							dataTable4.Columns.Add("shop_ids", typeof(string), "'" + text2 + "'");
							dataTable4.Columns.Add("User_id", typeof(string), "");
							dataTable4.Columns.Add("shop_id", typeof(string), " '0' ");
							sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
							sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
							sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
							sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
							sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
							sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
							sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
							sqlBulkCopy.WriteToServer(dataTable4);
						}
					}
				}
				else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 10.0) ? true : false)
				{
					if (ObjDiscount.DtProducts != null)
					{
						DataTable changes = ObjDiscount.DtProducts.GetChanges(DataRowState.Added);
						long num = 0L;
						string empty = string.Empty;
						if (changes != null)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length == 0) ? true : false)
							{
								DataTable dataTable5 = ObjDiscount.DtProducts.Clone();
								dataTable5.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
								foreach (DataRow row3 in changes.Rows)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "True", TextCompare: true) == 0)
									{
										dataTable5.ImportRow(row3);
									}
								}
								sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
								sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
								sqlBulkCopy.ColumnMappings.Add(dataTable5.Columns["discount_id"].ColumnName, "discount_id");
								sqlBulkCopy.ColumnMappings.Add(dataTable5.Columns[5].ColumnName, "discount");
								sqlBulkCopy.ColumnMappings.Add(dataTable5.Columns[6].ColumnName, "discount_type");
								sqlBulkCopy.ColumnMappings.Add(dataTable5.Columns[10].ColumnName, "Product_Item_ID");
								sqlBulkCopy.WriteToServer(dataTable5);
							}
							else
							{
								foreach (DataRow row4 in changes.Rows)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row4["SelectMe"].ToString(), "True", TextCompare: true) != 0)
									{
										continue;
									}
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), " "));
									DataRow dataRow5 = new DALReports().ReturnDataRow(text, sqlTransaction);
									if (dataRow5 == null)
									{
										if ((Conversions.ToDouble(ObjDiscount.DiscountType) == 11.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 12.0))
										{
											text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID], DiscCategory) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ", 'Q') Select Ident_current('tblDefDiscountProducts')"));
											num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
											text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), " )"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID], DiscCategory)"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ", 'Q') "), " End"));
										}
										else
										{
											text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ") Select Ident_current('tblDefDiscountProducts')"));
											num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
											text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), " )"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID])"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ") "), " End"));
										}
										ObjDiscount.ActivityLog.SQLType = "insert";
										ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" replace into tbldefdiscountproducts(discount_product_id , discount_id,discount,discount_type,product_item_id, candela_client_id) values(" + Conversions.ToString(num), " , "), Conversions.ToString(ObjDiscount.DiscountID)), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ", "), global::Utility.Utility.gintWebStoreID), ") "));
										ObjDiscount.ActivityLog.SQL = text;
										UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
									}
									else
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row4[5]), ",  discount_type="), row4[6]), ",Product_Item_ID="), row4[10]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), ""));
										SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
										ObjDiscount.ActivityLog.SQLType = "update";
										ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefdiscountproducts set  discount=", row4[5]), ",  discount_type="), row4[6]), ",product_item_id="), row4[10]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and product_item_id = "), row4[10]), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
										ObjDiscount.ActivityLog.SQL = text;
										UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
									}
								}
							}
						}
						changes = ObjDiscount.DtProducts.GetChanges(DataRowState.Modified);
						DataTable dataTable6 = ObjDiscount.DtProducts.Clone();
						string text6 = string.Empty;
						dataTable6.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
						if (changes != null)
						{
							foreach (DataRow row5 in changes.Rows)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5["Discount"])))
								{
									row5["Discount"] = 0;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["SelectMe"].ToString(), "False", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["Discount Product ID"].ToString(), "", TextCompare: true) != 0) ? true : false)
								{
									text6 = text6 + "," + row5["Discount Product ID"].ToString();
									continue;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["SelectMe"].ToString(), "True", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["Discount Product ID"].ToString(), "", TextCompare: true) == 0) ? true : false)
								{
									dataTable6.ImportRow(row5);
									continue;
								}
								text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row5["Discount"]), ",  discount_type="), row5["Discount Type"]), ",Product_Item_ID="), row5["Product Item Id"]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and discount_product_id="), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row5["Discount Product ID"], ""))), ""));
								SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
								if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
								{
									ObjDiscount.ActivityLog.SQLType = "Update";
									ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
									ObjDiscount.ActivityLog.SQL = text;
									ObjDiscount.ActivityLog.ShopIDList = text3;
									UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefdiscountproducts set  discount=", row5["discount"]), ",  discount_type="), row5["discount type"]), ",product_item_id="), row5["product item id"]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and discount_product_id="), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row5["discount product id"], ""))), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
									ObjDiscount.ActivityLog.SQL = text;
									UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
								}
							}
							if (dataTable6 != null && dataTable6.Rows.Count > 0)
							{
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length == 0) ? true : false)
								{
									sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
									sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
									sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns["discount_id"].ColumnName, "discount_id");
									sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[5].ColumnName, "discount");
									sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[6].ColumnName, "discount_type");
									sqlBulkCopy.ColumnMappings.Add(dataTable6.Columns[10].ColumnName, "Product_Item_ID");
									sqlBulkCopy.WriteToServer(dataTable6);
								}
								else
								{
									foreach (DataRow row6 in dataTable6.Rows)
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row6[5]), ", "), row6[6]), " , "), row6[10]), ") Select Ident_current('tblDefDiscountProducts')"));
										num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row6[10]), " )"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID])"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row6[5]), ", "), row6[6]), " , "), row6[10]), ") "), " End"));
										ObjDiscount.ActivityLog.SQLType = "insert";
										ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" replace into tbldefdiscountproducts(discount_product_id , discount_id,discount,discount_type,product_item_id, candela_client_id) values(" + Conversions.ToString(num), " , "), Conversions.ToString(ObjDiscount.DiscountID)), " , "), row6[5]), ", "), row6[6]), " , "), row6[10]), ", "), global::Utility.Utility.gintWebStoreID), ") "));
										ObjDiscount.ActivityLog.SQL = text;
										UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
									}
								}
							}
						}
						if (text6.Length > 0)
						{
							text6 = Strings.Right(text6, checked(text6.Length - 1));
							text = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and discount_product_id in (" + text6 + ")";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
							if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
							{
								ObjDiscount.ActivityLog.SQLType = "Delete";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = text;
								ObjDiscount.ActivityLog.ShopIDList = text3;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
								text = "delete from tbldefdiscountproducts where discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and discount_product_id in (" + text6 + ") and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
								ObjDiscount.ActivityLog.SQLType = "Delete";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = text;
								ObjDiscount.ActivityLog.ShopIDList = text3;
								UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
							}
						}
						if (((Conversions.ToDouble(ObjDiscount.DiscountType) == 11.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 12.0)) && ObjDiscount.ReportTemplateOfX != null)
						{
							UpdateCriteria(ObjDiscount.ReportTemplateOfX, discountID, "X", sqlTransaction);
						}
					}
				}
				else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 8.0) ? true : false)
				{
					updateBuyXGetYFree(ObjDiscount, sqlTransaction, text3, text4);
				}
				else if ((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 9.0) ? true : false)
				{
					updateBuy1Get1Free(ObjDiscount, sqlTransaction, text3, text4);
				}
				else if (((Conversions.ToDouble(ObjDiscount.ChargedTo) == 1.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Conversions.ToDouble(ObjDiscount.DiscountType) == 10.0) ? true : false) && ObjDiscount.DtProductsTier != null)
				{
					DataTable changes2 = ObjDiscount.DtProductsTier.GetChanges(DataRowState.Added);
					long num2 = 0L;
					string empty2 = string.Empty;
					if (changes2 != null)
					{
						changes2.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
						changes2.Columns.Add("discount_type", typeof(string), ObjDiscount.DiscountType);
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length == 0) ? true : false)
						{
							DataTable dataTable7 = ObjDiscount.DtProductsTier.Clone();
							dataTable7.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
							foreach (DataRow row7 in changes2.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["Checked"].ToString(), "True", TextCompare: true) == 0)
								{
									dataTable7.ImportRow(row7);
								}
							}
							sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
							sqlBulkCopy.DestinationTableName = "tbldefdiscountProductsTier";
							sqlBulkCopy.ColumnMappings.Add(dataTable7.Columns["discount_id"].ColumnName, "Discount_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable7.Columns["ProductItemID"].ColumnName, "Product_Item_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable7.Columns["FromQty"].ColumnName, "From_Qty");
							sqlBulkCopy.ColumnMappings.Add(dataTable7.Columns["ToQty"].ColumnName, "To_Qty");
							sqlBulkCopy.ColumnMappings.Add(dataTable7.Columns["Price"].ColumnName, "Price");
							sqlBulkCopy.WriteToServer(dataTable7);
						}
						else
						{
							foreach (DataRow row8 in changes2.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["Checked"].ToString(), "True", TextCompare: true) == 0)
								{
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select * from tbldefdiscountProductsTier where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row8[2]), " and From_Qty="), row8[5]), " and To_Qty="), row8[6]), ""));
									DataRow dataRow10 = new DALReports().ReturnDataRow(text, sqlTransaction);
									if (dataRow10 == null)
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tbldefdiscountProductsTier]([discount_id],[Product_Item_Id],[From_Qty],[To_Qty],[Price]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row8[2]), ", "), row8[5]), " , "), row8[6]), ","), row8[8]), ") Select Ident_current('tbldefdiscountProductsTier')"));
										num2 = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefdiscountProductsTier where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row8[2]), " and From_Qty="), row8[5]), " and To_Qty="), row8[6]), " )"), " begin "), " INSERT INTO [tbldefdiscountProductsTier](Tier_ID , [discount_id],[Product_Item_ID],[From_Qty], [To_Qty],[Price])"), " VALUES("), num2), " , "), ObjDiscount.DiscountID), " , "), row8[2]), ", "), row8[5]), " , "), row8[6]), ","), row8[8]), ") "), " End"));
										ObjDiscount.ActivityLog.SQLType = "insert";
										ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
									}
									else
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefdiscountProductsTier set  From_Qty=", row8[5]), ",  To_Qty="), row8[6]), ",Price="), row8[8]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and Product_Item_ID = "), row8[2]), " and From_Qty="), row8[5]), " and To_Qty="), row8[6]), " "));
										SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
										ObjDiscount.ActivityLog.SQLType = "update";
										ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
									}
								}
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length == 0) ? true : false)
						{
							DataTable dataTable8 = changes2.Clone();
							DataRow[] array3 = changes2.DefaultView.ToTable(true, "ProductItemId").Select("ProductItemId<>0");
							DataRow[] array4 = array3;
							foreach (DataRow dataRow11 in array4)
							{
								DataRow[] array5 = changes2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ProductItemId]=", dataRow11["ProductItemId"]), " and Checked=true")));
								dataTable8.ImportRow(array5[0]);
							}
							sqlBulkCopy.ColumnMappings.Clear();
							sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable8.Columns[10].ColumnName, "Product_Item_ID");
							sqlBulkCopy.WriteToServer(dataTable8);
						}
						else
						{
							foreach (DataRow row9 in changes2.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row9["Checked"].ToString(), "True", TextCompare: true) == 0)
								{
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row9["ProductItemID"]), " "));
									DataRow dataRow13 = new DALReports().ReturnDataRow(text, sqlTransaction);
									if (dataRow13 == null)
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row9["Price"]), ", "), row9["discount_type"]), " , "), row9["ProductItemID"]), ") Select Ident_current('tblDefDiscountProducts')"));
										num2 = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row9["ProductItemID"]), " )"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID])"), " VALUES("), num2), " , "), ObjDiscount.DiscountID), " , "), row9["Price"]), ", "), row9["discount_type"]), " , "), row9["ProductItemID"]), ") "), " End"));
										ObjDiscount.ActivityLog.SQLType = "insert";
										ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" replace into tbldefdiscountproducts(discount_product_id , discount_id,discount,discount_type,product_item_id, candela_client_id) values(" + Conversions.ToString(num2), " , "), Conversions.ToString(ObjDiscount.DiscountID)), " , "), row9["Price"]), ", "), row9["discount_type"]), " , "), row9["ProductItemID"]), ", "), global::Utility.Utility.gintWebStoreID), ") "));
										ObjDiscount.ActivityLog.SQL = text;
										UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
									}
									else
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row9["Price"]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and Product_Item_ID = "), row9["ProductItemID"]), ""));
										SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
										ObjDiscount.ActivityLog.SQLType = "update";
										ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
										ObjDiscount.ActivityLog.SQL = text;
										ObjDiscount.ActivityLog.ShopIDList = text3;
										UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefdiscountproducts set  discount=", row9["Price"]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and product_item_id = "), row9["ProductItemID"]), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
										ObjDiscount.ActivityLog.SQL = text;
										UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
									}
								}
							}
						}
					}
					changes2 = ObjDiscount.DtProductsTier.GetChanges(DataRowState.Modified);
					DataTable dataTable9 = ObjDiscount.DtProductsTier.Clone();
					string text7 = string.Empty;
					string text8 = string.Empty;
					dataTable9.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
					if (changes2 != null)
					{
						foreach (DataRow row10 in changes2.Rows)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row10["Checked"].ToString(), "False", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row10["TierID"].ToString(), "", TextCompare: true) != 0) ? true : false)
							{
								text7 = text7 + "," + row10["TierID"].ToString();
								DataRow[] array6 = changes2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemId=", row10["ProductItemId"]), " And Checked=True")));
								if (array6.Length == 0)
								{
									text8 = text8 + "," + row10["ProductItemId"].ToString();
								}
								continue;
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row10["Checked"].ToString(), "True", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row10["TierID"].ToString(), "", TextCompare: true) == 0) ? true : false)
							{
								dataTable9.ImportRow(row10);
								continue;
							}
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefdiscountProductsTier set  From_Qty=", row10[5]), ",  To_Qty="), row10[6]), ",Price="), row10[8]), " "), "  where  discount_id="), ObjDiscount.DiscountID), " and Product_Item_ID = "), row10[2]), " and Tier_ID="), row10[0]), " "));
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
							if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
							{
								ObjDiscount.ActivityLog.SQLType = "Update";
								ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
								ObjDiscount.ActivityLog.SQL = text;
								ObjDiscount.ActivityLog.ShopIDList = text3;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
							}
						}
						if (dataTable9 != null && dataTable9.Rows.Count > 0)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length == 0) ? true : false)
							{
								sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
								sqlBulkCopy.DestinationTableName = "tbldefdiscountProductsTier";
								sqlBulkCopy.ColumnMappings.Add(dataTable9.Columns["discount_id"].ColumnName, "Discount_ID");
								sqlBulkCopy.ColumnMappings.Add(dataTable9.Columns["ProductItemID"].ColumnName, "Product_Item_ID");
								sqlBulkCopy.ColumnMappings.Add(dataTable9.Columns["FromQty"].ColumnName, "From_Qty");
								sqlBulkCopy.ColumnMappings.Add(dataTable9.Columns["ToQty"].ColumnName, "To_Qty");
								sqlBulkCopy.ColumnMappings.Add(dataTable9.Columns["Price"].ColumnName, "Price");
								sqlBulkCopy.WriteToServer(dataTable9);
							}
							else
							{
								foreach (DataRow row11 in dataTable9.Rows)
								{
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tbldefdiscountProductsTier]([discount_id],[Product_Item_Id],[From_Qty],[To_Qty],[Price]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row11[2]), ", "), row11[5]), " , "), row11[6]), ","), row11[8]), ") Select Ident_current('tbldefdiscountProductsTier')"));
									num2 = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefdiscountProductsTier where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row11[2]), " and From_Qty="), row11[5]), " and To_Qty="), row11[6]), " )"), " begin "), " INSERT INTO [tbldefdiscountProductsTier](Tier_ID , [discount_id],[Product_Item_ID],[From_Qty], [To_Qty],[Price])"), " VALUES("), num2), " , "), ObjDiscount.DiscountID), " , "), row11[2]), ", "), row11[5]), " , "), row11[6]), ","), row11[8]), ") "), " End"));
									ObjDiscount.ActivityLog.SQLType = "insert";
									ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
									ObjDiscount.ActivityLog.SQL = text;
									ObjDiscount.ActivityLog.ShopIDList = text3;
									UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
								}
							}
						}
					}
					if (text7.Length > 0)
					{
						text7 = Strings.Right(text7, checked(text7.Length - 1));
						text = "delete from tbldefdiscountProductsTier Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and Tier_ID in (" + text7 + ")";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Delete";
							ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
							ObjDiscount.ActivityLog.SQL = text;
							ObjDiscount.ActivityLog.ShopIDList = text3;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
						}
						if (text8.Length > 0)
						{
							text8 = Strings.Right(text8, checked(text8.Length - 1));
							text = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and Product_Item_ID in (" + text8 + ")";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
							if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && text3.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
							{
								ObjDiscount.ActivityLog.SQLType = "Delete";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = text;
								ObjDiscount.ActivityLog.ShopIDList = text3;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
								text = "delete from tbldefdiscountproducts where discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and Product_Item_ID in (" + text8 + ") and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
								ObjDiscount.ActivityLog.SQLType = "Delete";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = text;
								ObjDiscount.ActivityLog.ShopIDList = text3;
								UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
							}
						}
					}
				}
			}
			if (text4.Length > 0)
			{
				text = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID);
				ObjDiscount.ActivityLog.SQLType = "Delete";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = text;
				ObjDiscount.ActivityLog.ShopIDList = text4;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				text = "delete from tbldefdiscountproducts where discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "   and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
				ObjDiscount.ActivityLog.SQLType = "Delete";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = text;
				ObjDiscount.ActivityLog.ShopIDList = text4;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) != 0)
				{
					sqlBulkCopy.DestinationTableName = "tblDataLogTemp";
					text = "exec InsertGeneratorForDiscount 'tblDefDiscountProducts', 'discount_id', " + Conversions.ToString(discountID) + " ,0";
					DataTable dataTable10 = new DALReports().GetDataTable(text, sqlTransaction);
					sqlBulkCopy.ColumnMappings.Clear();
					sqlBulkCopy.BatchSize = 1;
					dataTable10.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "#");
					dataTable10.Columns.Add("sql_type", typeof(string), "'INSERT'");
					dataTable10.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
					dataTable10.Columns[0].ColumnName = "sql_statement";
					dataTable10.Columns[0].SetOrdinal(3);
					dataTable10.Columns.Add("shop_ids", typeof(string), "'" + text4 + "'");
					dataTable10.Columns.Add("User_id", typeof(string), "");
					dataTable10.Columns.Add("shop_id", typeof(string), " '0' ");
					sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
					sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
					sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
					sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
					sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
					sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
					sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
					sqlBulkCopy.WriteToServer(dataTable10);
				}
				if (((Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					sqlBulkCopy.DestinationTableName = "tblDataLogforWebstore";
					text = "exec InsertGeneratorForDiscountForWebStore 'tbldefdiscountproducts', 'discount_id', " + Conversions.ToString(discountID) + " ,0," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
					DataTable dataTable11 = new DALReports().GetDataTable(text, sqlTransaction);
					sqlBulkCopy.ColumnMappings.Clear();
					sqlBulkCopy.BatchSize = 1;
					dataTable11.Columns.Add("time_stamp", typeof(DateTime), "#" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "#");
					dataTable11.Columns.Add("sql_type", typeof(string), "'INSERT'");
					dataTable11.Columns.Add("table_name", typeof(string), "'tblDefDiscountProducts'");
					dataTable11.Columns[0].ColumnName = "sql_statement";
					dataTable11.Columns[0].SetOrdinal(3);
					dataTable11.Columns.Add("shop_ids", typeof(string), "'" + text4 + "'");
					dataTable11.Columns.Add("User_id", typeof(string), "");
					dataTable11.Columns.Add("shop_id", typeof(string), " '0' ");
					sqlBulkCopy.ColumnMappings.Add("time_stamp", "time_stamp");
					sqlBulkCopy.ColumnMappings.Add("sql_type", "sql_type");
					sqlBulkCopy.ColumnMappings.Add("table_name", "table_name");
					sqlBulkCopy.ColumnMappings.Add("sql_statement", "sql_statement");
					sqlBulkCopy.ColumnMappings.Add("shop_ids", "shop_ids");
					sqlBulkCopy.ColumnMappings.Add("User_ID", "user_id");
					sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
					sqlBulkCopy.WriteToServer(dataTable11);
				}
			}
			string text9 = "";
			if (text2.Length > 0)
			{
				DataTable dataTable12 = new DALReports().GetDataTable("Select Shop_ID from tblDefDiscountShops where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and Shop_id Not in (" + text2 + ")");
				if (dataTable12.Rows.Count > 0)
				{
					text9 = "";
					foreach (DataRow row12 in dataTable12.Rows)
					{
						text9 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text9 + ",", row12[0])) : Conversions.ToString(row12[0]));
					}
				}
			}
			text = "delete from tblDefDiscountShops Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjDiscount.ActivityLog.SQLType = "Delete";
			ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
			ObjDiscount.ActivityLog.SQL = text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) != 0)
			{
				ObjDiscount.ActivityLog.ShopIDList = text2 + "," + text9;
			}
			else
			{
				ObjDiscount.ActivityLog.ShopIDList = text2;
			}
			UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
			text = "delete from tbldefdiscountshops where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
			ObjDiscount.ActivityLog.SQLType = "Delete";
			ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
			ObjDiscount.ActivityLog.SQL = text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) != 0)
			{
				ObjDiscount.ActivityLog.ShopIDList = text2 + "," + text9;
			}
			else
			{
				ObjDiscount.ActivityLog.ShopIDList = text2;
			}
			UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
			string[] array7 = Strings.Split(ObjDiscount.ListOfSelectedShopId, ",", -1, CompareMethod.Text);
			checked
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0)
				{
					int num3 = array7.Length - 1;
					int num4 = 1;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						text = "insert into tblDefDiscountShops (Discount_id, shop_id ) values ('" + Conversions.ToString(discountID) + "','" + array7[num4] + "') Select IDent_Current('tblDefDiscountShops')";
						int num7 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
						text = "insert into tblDefDiscountShops (discount_shop_id,Discount_id, shop_id ) values (" + Conversions.ToString(num7) + ",'" + Conversions.ToString(discountID) + "','" + array7[num4] + "') Select IDent_Current('tblDefDiscountShops')";
						ObjDiscount.ActivityLog.SQLType = "INSERT";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
						ObjDiscount.ActivityLog.SQL = text;
						ObjDiscount.ActivityLog.ShopIDList = text2;
						UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
						text = "insert into tbldefdiscountshops (discount_shop_id,discount_id, shop_id,candela_client_id ) values (" + Conversions.ToString(num7) + ",'" + Conversions.ToString(discountID) + "','" + array7[num4] + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
						ObjDiscount.ActivityLog.SQLType = "INSERT";
						ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
						ObjDiscount.ActivityLog.SQL = text;
						ObjDiscount.ActivityLog.ShopIDList = text2;
						UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
						num4++;
					}
				}
				if (text9.Length > 0)
				{
					text = "delete from tblDefDiscountProducts Where Discount_id  = '" + Conversions.ToString(discountID) + "'";
					ObjDiscount.ActivityLog.SQLType = "DELETE";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text9;
					UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
					text = "delete from tbldefdiscountproducts where discount_id  = '" + Conversions.ToString(discountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
					ObjDiscount.ActivityLog.SQLType = "DELETE";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text9;
					UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				}
				ObjDiscount.ActivityLog.FormAction = "Update";
				ObjDiscount.ActivityLog.LogRef = Conversions.ToString(ObjDiscount.DiscountID);
				ObjDiscount.ActivityLog.RefType = "Discount ID";
				UtilityDAL.BuildActivityLog(ObjDiscount.ActivityLog, sqlTransaction);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichCustomerTYpe, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0)
				{
					text = "Delete from tblDefDiscountCustomerType where Discount_Id=" + Conversions.ToString(discountID) + "";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					ObjDiscount.ActivityLog.SQLType = "Delete";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text2;
					UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
					text = "delete from tbldefdiscountcustomertype where discount_id=" + Conversions.ToString(discountID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
					ObjDiscount.ActivityLog.SQLType = "Delete";
					ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
					ObjDiscount.ActivityLog.SQL = text;
					ObjDiscount.ActivityLog.ShopIDList = text2;
					UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
					if (ObjDiscount.DtCustomerType.Rows.Count > 0)
					{
						string[] array8 = ObjDiscount.ListOfSelectedCustomerTypeID.Split(',');
						int num8 = array8.Length - 1;
						int num9 = 1;
						while (true)
						{
							int num10 = num9;
							int num6 = num8;
							if (num10 > num6)
							{
								break;
							}
							text = "Insert into tblDefDiscountCustomerType(discount_id,customer_Type_id) Values(" + Conversions.ToString(discountID) + "," + array8[num9] + ") select ident_current('tblDefDiscountCustomerType')";
							int num11 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
							text = "Insert into tblDefDiscountCustomerType(id,discount_id,customer_Type_id) Values(" + Conversions.ToString(num11) + "," + Conversions.ToString(discountID) + "," + array8[num9] + ")";
							ObjDiscount.ActivityLog.SQLType = "Insert";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
							ObjDiscount.ActivityLog.SQL = text;
							ObjDiscount.ActivityLog.ShopIDList = text2;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
							text = "insert into tbldefdiscountcustomertype(id,discount_id,customer_type_id,candela_client_id) values(" + Conversions.ToString(num11) + "," + Conversions.ToString(discountID) + "," + array8[num9] + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
							ObjDiscount.ActivityLog.SQLType = "Insert";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
							ObjDiscount.ActivityLog.SQL = text;
							ObjDiscount.ActivityLog.ShopIDList = text2;
							UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
							num9++;
						}
					}
				}
				sqlTransaction.Commit();
				return true;
			}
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
			sqlBulkCopy.Close();
		}
	}

	private bool updateBuyXGetYFree(Discount ObjDiscount, SqlTransaction trans, string strExistingShops, string strNewShops)
	{
		try
		{
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
			string empty = string.Empty;
			long num = 0L;
			string text = string.Empty;
			if (ObjDiscount.DtProductsOfXCategory != null)
			{
				DataTable changes = ObjDiscount.DtProductsOfXCategory.GetChanges(DataRowState.Added);
				if (changes != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
					{
						DataTable dataTable = ObjDiscount.DtProductsOfXCategory.Clone();
						dataTable.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
						foreach (DataRow row in changes.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable.ImportRow(row);
							}
						}
						sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[13].ColumnName, "DiscCategory");
						sqlBulkCopy.WriteToServer(dataTable);
					}
					else
					{
						foreach (DataRow row2 in changes.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row2[5]), ", "), row2[6]), " , "), row2[10]), ",'X') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row2[10]), " and DiscCategory = 'X')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory)"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row2[5]), ", "), row2[6]), " , "), row2[10]), ",'X') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
				}
				DataTable changes2 = ObjDiscount.DtProductsOfXCategory.GetChanges(DataRowState.Modified);
				DataTable dataTable2 = ObjDiscount.DtProductsOfXCategory.Clone();
				dataTable2.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
				if (changes2 != null)
				{
					foreach (DataRow row3 in changes2.Rows)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "False", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Discount Product ID"].ToString(), "", TextCompare: true) != 0) ? true : false)
						{
							text = text + "," + row3["Discount Product ID"].ToString();
							continue;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "True", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Discount Product ID"].ToString(), "", TextCompare: true) == 0) ? true : false)
						{
							dataTable2.ImportRow(row3);
							continue;
						}
						string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row3["Discount"]), ",  discount_type="), row3["Discount Type"]), ",Product_Item_ID="), row3["Product Item Id"]), " , DiscCategory='X' "), "  where  discount_id="), ObjDiscount.DiscountID), " and discount_product_id="), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3["Discount Product ID"], ""))), ""));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Update";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
				if (dataTable2 != null)
				{
					if (dataTable2.Rows.Count > 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
						{
							sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[10].ColumnName, "Product_Item_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[13].ColumnName, "DiscCategory");
							sqlBulkCopy.WriteToServer(dataTable2);
						}
						else
						{
							foreach (DataRow row4 in dataTable2.Rows)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ",'X') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), " and DiscCategory = 'X')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory])"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ",'X') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
					if (text.Length > 0)
					{
						text = Strings.Right(text, checked(text.Length - 1));
						string commandText = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and discount_product_id in (" + text + ")";
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Delete";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
			}
			if (ObjDiscount.DtProductsOfYCategory != null)
			{
				DataTable changes3 = ObjDiscount.DtProductsOfYCategory.GetChanges(DataRowState.Added);
				if (changes3 != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
					{
						DataTable dataTable3 = ObjDiscount.DtProductsOfYCategory.Clone();
						dataTable3.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
						foreach (DataRow row5 in changes3.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row5["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable3.ImportRow(row5);
							}
						}
						sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable3.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable3.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable3.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable3.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable3.Columns[13].ColumnName, "DiscCategory");
						sqlBulkCopy.WriteToServer(dataTable3);
					}
					else
					{
						foreach (DataRow row6 in changes3.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row6["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row6[5]), ", "), row6[6]), " , "), row6[10]), ",'Y') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row6[10]), " and DiscCategory = 'Y')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory)"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row6[5]), ", "), row6[6]), " , "), row6[10]), ",'Y') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
				}
				DataTable changes4 = ObjDiscount.DtProductsOfYCategory.GetChanges(DataRowState.Modified);
				DataTable dataTable4 = ObjDiscount.DtProductsOfYCategory.Clone();
				dataTable4.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
				if (changes4 != null)
				{
					foreach (DataRow row7 in changes4.Rows)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["SelectMe"].ToString(), "False", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["Discount Product ID"].ToString(), "", TextCompare: true) != 0) ? true : false)
						{
							text = text + "," + row7["Discount Product ID"].ToString();
							continue;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["SelectMe"].ToString(), "True", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["Discount Product ID"].ToString(), "", TextCompare: true) == 0) ? true : false)
						{
							dataTable4.ImportRow(row7);
							continue;
						}
						string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row7["Discount"]), ",  discount_type="), row7["Discount Type"]), ",Product_Item_ID="), row7["Product Item Id"]), " , DiscCategory='Y' "), "  where  discount_id="), ObjDiscount.DiscountID), " and discount_product_id="), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row7["Discount Product ID"], ""))), ""));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Update";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
				if (dataTable4 != null)
				{
					if (dataTable4.Rows.Count > 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
						{
							sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[10].ColumnName, "Product_Item_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable4.Columns[13].ColumnName, "DiscCategory");
							sqlBulkCopy.WriteToServer(dataTable4);
						}
						else
						{
							foreach (DataRow row8 in dataTable4.Rows)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row8[5]), ", "), row8[6]), " , "), row8[10]), ",'"), row8[13]), "') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row8[10]), " and DiscCategory = '"), row8[13]), "')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory])"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row8[5]), ", "), row8[6]), " , "), row8[10]), ",'"), row8[13]), "') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
					if (text.Length > 0)
					{
						text = Strings.Right(text, checked(text.Length - 1));
						string commandText = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and discount_product_id in (" + text + ")";
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Delete";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
			}
			int discountId = default(int);
			if (ObjDiscount.ReportTemplateOfX != null)
			{
				UpdateCriteria(ObjDiscount.ReportTemplateOfX, discountId, "X", trans);
			}
			if (ObjDiscount.ReportTemplateOfY != null)
			{
				UpdateCriteria(ObjDiscount.ReportTemplateOfY, discountId, "Y", trans);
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

	private bool updateBuy1Get1Free(Discount ObjDiscount, SqlTransaction trans, string strExistingShops, string strNewShops)
	{
		try
		{
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
			string empty = string.Empty;
			long num = 0L;
			string text = string.Empty;
			if (ObjDiscount.DtProductsOfXCategory != null)
			{
				DataTable changes = ObjDiscount.DtProductsOfXCategory.GetChanges(DataRowState.Added);
				if (changes != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
					{
						DataTable dataTable = ObjDiscount.DtProductsOfXCategory.Clone();
						dataTable.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
						foreach (DataRow row in changes.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								dataTable.ImportRow(row);
							}
						}
						sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
						sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns["discount_id"].ColumnName, "discount_id");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[5].ColumnName, "discount");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[6].ColumnName, "discount_type");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[10].ColumnName, "Product_Item_ID");
						sqlBulkCopy.ColumnMappings.Add(dataTable.Columns[13].ColumnName, "DiscCategory");
						sqlBulkCopy.WriteToServer(dataTable);
					}
					else
					{
						foreach (DataRow row2 in changes.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["SelectMe"].ToString(), "True", TextCompare: true) == 0)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row2[5]), ", "), row2[6]), " , "), row2[10]), ",'N') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row2[10]), " and DiscCategory = 'N')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],DiscCategory)"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row2[5]), ", "), row2[6]), " , "), row2[10]), ",'N') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
				}
				DataTable changes2 = ObjDiscount.DtProductsOfXCategory.GetChanges(DataRowState.Modified);
				DataTable dataTable2 = ObjDiscount.DtProductsOfXCategory.Clone();
				dataTable2.Columns.Add("discount_id", typeof(long), Conversions.ToString(ObjDiscount.DiscountID));
				if (changes2 != null)
				{
					foreach (DataRow row3 in changes2.Rows)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "False", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Discount Product ID"].ToString(), "", TextCompare: true) != 0) ? true : false)
						{
							text = text + "," + row3["Discount Product ID"].ToString();
							continue;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SelectMe"].ToString(), "True", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Discount Product ID"].ToString(), "", TextCompare: true) == 0) ? true : false)
						{
							dataTable2.ImportRow(row3);
							continue;
						}
						string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefDiscountProducts set  discount=", row3["Discount"]), ",  discount_type="), row3["Discount Type"]), ",Product_Item_ID="), row3["Product Item Id"]), " , DiscCategory='N' "), "  where  discount_id="), ObjDiscount.DiscountID), " and discount_product_id="), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3["Discount Product ID"], ""))), ""));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Update";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
				if (dataTable2 != null)
				{
					if (dataTable2.Rows.Count > 0)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length == 0) ? true : false)
						{
							sqlBulkCopy = new SqlBulkCopy(trans.Connection, SqlBulkCopyOptions.FireTriggers, trans);
							sqlBulkCopy.DestinationTableName = "tblDefDiscountProducts";
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns["discount_id"].ColumnName, "discount_id");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[5].ColumnName, "discount");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[6].ColumnName, "discount_type");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[10].ColumnName, "Product_Item_ID");
							sqlBulkCopy.ColumnMappings.Add(dataTable2.Columns[13].ColumnName, "DiscCategory");
							sqlBulkCopy.WriteToServer(dataTable2);
						}
						else
						{
							foreach (DataRow row4 in dataTable2.Rows)
							{
								string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefDiscountProducts]([discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory]) VALUES(" + Conversions.ToString(ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ",'N') Select Ident_current('tblDefDiscountProducts')"));
								num = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("if not exists (select * from tbldefDiscountProducts where discount_ID =" + Conversions.ToString(ObjDiscount.DiscountID), " and Product_Item_ID = "), row4[10]), " and DiscCategory = 'N')"), " begin "), " INSERT INTO [tblDefDiscountProducts](discount_product_ID , [discount_id],[discount],[discount_type],[Product_Item_ID],[DiscCategory])"), " VALUES("), num), " , "), ObjDiscount.DiscountID), " , "), row4[5]), ", "), row4[6]), " , "), row4[10]), ",'N') "), " End"));
								ObjDiscount.ActivityLog.SQLType = "insert";
								ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
								ObjDiscount.ActivityLog.SQL = commandText;
								ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
								UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
							}
						}
					}
					if (text.Length > 0)
					{
						text = Strings.Right(text, checked(text.Length - 1));
						string commandText = "delete from tblDefDiscountProducts Where Discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "  and discount_product_id in (" + text + ")";
						SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
						if (((uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && strExistingShops.Length > 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1u : 0u)) != 0)
						{
							ObjDiscount.ActivityLog.SQLType = "Delete";
							ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
							ObjDiscount.ActivityLog.SQL = commandText;
							ObjDiscount.ActivityLog.ShopIDList = strExistingShops;
							UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, trans);
						}
					}
				}
			}
			if (ObjDiscount.ReportTemplateOfX != null)
			{
				int discountId = default(int);
				UpdateCriteria(ObjDiscount.ReportTemplateOfX, discountId, "N", trans);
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

	public bool Delete(Discount ObjDiscount)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string shopIDList = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.ListOfSelectedShopId, "", TextCompare: true) != 0) | (ObjDiscount.ListOfSelectedShopId != null))
			{
				shopIDList = Strings.Mid(ObjDiscount.ListOfSelectedShopId, checked(Strings.InStr(ObjDiscount.ListOfSelectedShopId, ",", CompareMethod.Text) + 1));
			}
			if ((global::Utility.Utility.blnIsLoyaltyClubOn && Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0) ? true : false)
			{
				string commandText = "Select count(*) from  tblSalesLineItems where discount_ID='" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				int num = 0;
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (num > 0)
				{
					throw new Exception("Some sales receipts exist against this configured discount, so this record can't be deleted");
				}
				commandText = "delete from tblDefDiscountCustomerType Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountcustomertype where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountShops Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountshops where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountProducts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountproducts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountProductsTier Where Discount_ID = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscounts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				DeleteCriteria(ObjDiscount.DiscountID, sqlTransaction);
				commandText = "delete from tbldefdiscounts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
			}
			else if ((global::Utility.Utility.blnIsLoyaltyClubOn && ((Conversions.ToDouble(ObjDiscount.DiscountType) == 8.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 9.0))) ? true : false)
			{
				string commandText = "Select count(*) from  tblSalesLineItems where discount_ID='" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				int num = 0;
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (num > 0)
				{
					throw new Exception("Some sales receipts exist against this configured discount, so this record can't be deleted");
				}
				commandText = "delete from tblDefDiscountCustomerType Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountcustomertype where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountCustomerType";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountShops Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountshops where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountProducts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountproducts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountProductsTier Where Discount_ID = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "select * from tblDiscountTemplateDetail where template_main_id in (select Template_Main_id from tblDiscountTemplateMain where discount_id= " + Conversions.ToString(ObjDiscount.DiscountID) + ")";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				commandText = "delete from tblDiscountTemplateMain where discount_id = " + Conversions.ToString(ObjDiscount.DiscountID);
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				commandText = "delete from tblDefDiscounts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscounts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
			}
			else if ((!global::Utility.Utility.blnIsLoyaltyClubOn && Conversions.ToDouble(ObjDiscount.DiscountType) != 8.0 && Conversions.ToDouble(ObjDiscount.DiscountType) != 9.0) ? true : false)
			{
				string commandText = "Select count(*) from  tblSalesLineItems where discount_ID='" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				int num = 0;
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (num > 0)
				{
					throw new Exception("Some sales receipts exist against this configured discount, so this record can't be deleted");
				}
				commandText = "delete from tblDefDiscountShops Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountshops where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountProducts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountproducts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountProductsTier Where Discount_ID = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscounts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscounts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				DeleteCriteria(ObjDiscount.DiscountID, sqlTransaction);
			}
			else if ((!global::Utility.Utility.blnIsLoyaltyClubOn && ((Conversions.ToDouble(ObjDiscount.DiscountType) == 8.0) | (Conversions.ToDouble(ObjDiscount.DiscountType) == 9.0))) ? true : false)
			{
				string commandText = "Select count(*) from  tblSalesLineItems where discount_ID='" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				int num = 0;
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (num > 0)
				{
					throw new Exception("Some sales receipts exist against this configured discount, so this record can't be deleted");
				}
				commandText = "delete from tblDefDiscountShops Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountshops where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountShops";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscountProducts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "select * from tblDiscountTemplateDetail where template_main_id in (select Template_Main_id from tblDiscountTemplateMain where discount_id= " + Conversions.ToString(ObjDiscount.DiscountID) + ")";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				commandText = "delete from tblDiscountTemplateMain where discount_id = " + Conversions.ToString(ObjDiscount.DiscountID);
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				commandText = "delete from tbldefdiscountproducts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscountProducts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscountProductsTier Where Discount_ID = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tbldefdiscountProductsTier";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tblDefDiscounts Where Discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(ObjDiscount.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefdiscounts where discount_id = '" + Conversions.ToString(ObjDiscount.DiscountID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				ObjDiscount.ActivityLog.SQLType = "DELETE";
				ObjDiscount.ActivityLog.TableName = "tblDefDiscounts";
				ObjDiscount.ActivityLog.SQL = commandText;
				ObjDiscount.ActivityLog.ShopIDList = shopIDList;
				UtilityDAL.BuildSQLLogForWebstore(ObjDiscount.ActivityLog, sqlTransaction);
			}
			ObjDiscount.ActivityLog.FormAction = "Delete";
			ObjDiscount.ActivityLog.LogRef = Conversions.ToString(ObjDiscount.DiscountID);
			ObjDiscount.ActivityLog.RefType = "Discount ID";
			UtilityDAL.BuildActivityLog(ObjDiscount.ActivityLog, sqlTransaction);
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

	public bool ISMarketingDiscountExist(Discount ObjDiscount)
	{
		try
		{
			string commandText = "SELECT discount_id [Discount ID], discount_start_date [Disc Start Date], discount_end_date [Disc End Date], which_products [Which Product], which_shops [Which Shop] From tblDefDiscounts  WHERE ((Convert(Datetime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(datetime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(Datetime,discount_start_date,106) BETWEEN convert(DateTime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) AND  Convert(DateTime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106)) OR (convert(DateTime,discount_end_date,106) BETWEEN Convert(DateTime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) AND Convert(DateTime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106)))   and charged_to = " + Conversions.ToString(2) + " and discount_id <> " + Conversions.ToString(ObjDiscount.DiscountID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				int num = 0;
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0)
						{
							return true;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0))
						{
							return true;
						}
						if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0)) && funShopFound(ObjDiscount, Conversions.ToLong(sqlDataReader["Discount ID"])))
						{
							return true;
						}
					}
				}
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

	public bool ISProductDiscountExist(Discount ObjDiscount)
	{
		bool flag = false;
		bool flag2 = false;
		try
		{
			string commandText = "SELECT discount_id [Discount ID], discount_start_date [Disc Start Date], discount_end_date [Disc End Date], which_products [Which Product], which_shops [Which Shop] From tblDefDiscounts  WHERE ((Convert(Datetime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(datetime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(Datetime,discount_start_date,106) BETWEEN convert(DateTime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) AND  Convert(DateTime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106)) OR (convert(DateTime,discount_end_date,106) BETWEEN Convert(DateTime,'" + Strings.Format(ObjDiscount.Discountstartdate, "dd-MMM-yyyy") + "',106) AND Convert(DateTime,'" + Strings.Format(ObjDiscount.DiscountEndDate, "dd-MMM-yyyy") + "',106)))   and charged_to = " + Conversions.ToString(1) + " and discount_id <> " + Conversions.ToString(ObjDiscount.DiscountID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				int num = 0;
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1 : 0)) != 0)
						{
							return true;
						}
						if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? 1 : 0)) != 0 && funProductFound(ObjDiscount, Conversions.ToLong(sqlDataReader["Discount ID"])))
						{
							return true;
						}
						if ((((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.All.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.All.ToString(), TextCompare: true) == 0) ? 1 : 0)) != 0 && funShopFound(ObjDiscount, Conversions.ToLong(sqlDataReader["Discount ID"])))
						{
							return true;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichProducts, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjDiscount.WhichShops, EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Shop"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Which Product"].ToString(), EnumOptionSelected.Selected.ToString(), TextCompare: true) == 0) ? true : false)
						{
							flag2 = (funProductFound(ObjDiscount, Conversions.ToLong(sqlDataReader["Discount ID"])) ? true : false);
							if ((funShopFound(ObjDiscount, Conversions.ToLong(sqlDataReader["Discount ID"])) && flag2) ? true : false)
							{
								return true;
							}
						}
					}
				}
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

	public DataTable GetShopList()
	{
		string text = "";
		try
		{
			string selectCommandText = "SELECT convert(bit,1) as Checked, shop_id as [Shop Id],Shop_Code as [Shop Code],shop_name as [Shop Name] FROM tblDefShops where closing_date is null ORDER BY sort_order, shop_name";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ShopList");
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

	public DataTable GetProductList(int pvDiscountID, string DiscType = "---Select---", long DiscValue = 0L, string WhereClause = "", string ProductCategory = "", string ShopBasedPriceId = "")
	{
		string text = "";
		try
		{
			if (WhereClause.Length > 0)
			{
				text = " Where " + WhereClause;
			}
			string selectCommandText = (string.IsNullOrEmpty(ShopBasedPriceId) ? ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number],ProductBasicInfo.Item_name AS [Product Name],   ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],isnull(ProductDiscountInfo.DiscCategory,'" + ProductCategory + "') as [Discount Category],ProductBasicInfo.RetailPrice, 0 as [IsNegativePrice] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory    FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo RIGHT OUTER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id " + text + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition") : ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number],ProductBasicInfo.Item_name AS [Product Name],   ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],isnull(ProductDiscountInfo.DiscCategory,'" + ProductCategory + "') as [Discount Category],   case when ShopBasedPrice is null or ShopBasedPrice = 0 then ProductBasicInfo.retailprice else ShopBasedPrice end as retailprice,   0 as [IsNegativePrice] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory    FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo RIGHT OUTER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition,  tblDefProductPriceShopBased.Price as ShopBasedPrice  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  left outer join tblDefProductPriceShopBased on tblProductItem.Product_Item_ID = tblDefProductPriceShopBased.Item_id and tblDefProductPriceShopBased.shop_id = " + ShopBasedPriceId + " " + text + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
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

	public DataTable GetAll()
	{
		string text = "";
		try
		{
			SqlDataAdapter sqlDataAdapter;
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				string text2 = "SELECT     dbo.tblDefDiscounts.discount_id AS [Discount ID], dbo.tblDefDiscounts.discount_name AS [Discount Name],  dbo.tblDefDiscounts.discount_code AS [Discount Code], dbo.tblDefDiscounts.discount_start_date AS [Start Date],   dbo.tblDefDiscounts.discount_end_date AS [End Date], dbo.tblDefDiscounts.sort_order AS [Sort Order],   dbo.tblDefDiscounts.comments AS Comments, dbo.tblDefDiscounts.discount_type AS [Discount Type ID],  dbo.cboTableCollection.ENGL_US AS [Discount Type], CASE charged_to WHEN 1 THEN 'Product' ELSE 'Invoice' END AS [Charge To],  dbo.tblDefDiscounts.discount AS Discount, convert(bit,dbo.tblDefDiscounts.discount_category) AS [CS],   dbo.tblDefDiscounts.which_products AS [Products], dbo.tblDefDiscounts.which_shops AS [Shops],  dbo.tblDefDiscounts.mkt_applicable_for AS [Marketing Applicable],dbo.tblDefDiscounts.Is_All_Time AS [All Time],  dbo.tblDefDiscounts.discount_start_time AS [Start Time],  dbo.tblDefDiscounts.discount_end_time AS [End time],  dbo.tblDefDiscounts.Is_All_Days AS [All Days], dbo.tblDefDiscounts.Days_of_Weeks AS [Days of Weeks],  dbo.tblDefDiscounts.discount_duration AS [Value], dbo.tblDefDiscounts.Is_campaign,dbo.tblDefDiscounts.which_customer_type as [customer Type],    EnteredUser.user_name AS [Entered By], dbo.tblDefDiscounts.EnteredDate,EditedUser.user_name AS [Edited By], dbo.tblDefDiscounts.EditedDate, QtydiscountConfiguration,isnull(tblDefDiscounts.IsShopBasedPrice,0) as IsShopBasedPrice  FROM         dbo.tblDefDiscounts INNER JOIN  dbo.cboTableCollection ON dbo.tblDefDiscounts.discount_type = dbo.cboTableCollection.CboID LEFT OUTER JOIN tblDefMemberTypes ON dbo.tblDefDiscounts.Membership_Type = tblDefMemberTypes.Member_Type_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id =  dbo.tblDefDiscounts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id =  dbo.tblDefDiscounts.editedby  WHERE     (dbo.cboTableCollection.CboTableName = 'cboDiscountType')";
				text2 += " order by  Discount_id desc";
				sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			}
			else
			{
				string text2 = "SELECT     dbo.tblDefDiscounts.discount_id AS [Discount ID], dbo.tblDefDiscounts.discount_name AS [Discount Name],  dbo.tblDefDiscounts.discount_code AS [Discount Code], dbo.tblDefDiscounts.discount_start_date AS [Start Date],   dbo.tblDefDiscounts.discount_end_date AS [End Date], dbo.tblDefDiscounts.sort_order AS [Sort Order],   dbo.tblDefDiscounts.comments AS Comments, dbo.tblDefDiscounts.discount_type AS [Discount Type ID],  dbo.cboTableCollection.ENGL_US AS [Discount Type], CASE charged_to WHEN 1 THEN 'Product' ELSE 'Invoice' END AS [Charge To],  dbo.tblDefDiscounts.discount AS Discount, convert(bit,dbo.tblDefDiscounts.discount_category) AS [CS],   dbo.tblDefDiscounts.which_products AS [Products], dbo.tblDefDiscounts.which_shops AS [Shops],  dbo.tblDefDiscounts.mkt_applicable_for AS [Marketing Applicable],dbo.tblDefDiscounts.Is_All_Time AS [All Time],  dbo.tblDefDiscounts.discount_start_time AS [Start Time],  dbo.tblDefDiscounts.discount_end_time AS [End time],  dbo.tblDefDiscounts.Is_All_Days AS [All Days], dbo.tblDefDiscounts.Days_of_Weeks AS [Days of Weeks],  dbo.tblDefDiscounts.discount_duration AS [Value], dbo.tblDefDiscounts.Is_campaign,dbo.tblDefDiscounts.which_customer_type as [customer Type],  EnteredUser.user_name AS [Entered By], dbo.tblDefDiscounts.EnteredDate,EditedUser.user_name AS [Edited By], dbo.tblDefDiscounts.EditedDate, QtydiscountConfiguration,isnull(tblDefDiscounts.IsShopBasedPrice,0) as IsShopBasedPrice FROM         dbo.tblDefDiscounts INNER JOIN  dbo.cboTableCollection ON dbo.tblDefDiscounts.discount_type = dbo.cboTableCollection.CboID  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id =  dbo.tblDefDiscounts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id =  dbo.tblDefDiscounts.editedby  WHERE     (dbo.cboTableCollection.CboTableName = 'cboDiscountType')";
				text2 += " order by  Discount_id desc";
				sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			}
			DataTable dataTable = new DataTable("DiscountMaster");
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

	public DataTable GetEnteredProductList(int pvDiscountID, string DiscType = "---Select---", long DiscValue = 0L, string WhereClause = "", string ShopBasedPriceId = "")
	{
		string text = "";
		try
		{
			WhereClause += " AND tblDefProductPrice.end_date is null";
			string selectCommandText = (string.IsNullOrEmpty(ShopBasedPriceId) ? ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],ProductDiscountInfo.DiscCategory as [Discount Category],ProductBasicInfo.RetailPrice, 0 as [IsNegativePrice] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory   FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo INNER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id " + WhereClause + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition") : ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],ProductDiscountInfo.DiscCategory as [Discount Category], case when ShopBasedPrice is null or ShopBasedPrice = 0 then ProductBasicInfo.RetailPrice else ShopBasedPrice end as retailprice   , 0 as [IsNegativePrice] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory   FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo INNER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition,  tblDefProductPriceShopBased.Price as ShopBasedPrice  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   left outer join tblDefProductPriceShopBased on tblProductItem.Product_Item_ID = tblDefProductPriceShopBased.Item_id and tblDefProductPriceShopBased.shop_id = " + ShopBasedPriceId + " " + WhereClause + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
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

	public DataTable GetProductListToAppend(int pvDiscountID, string DiscType = "---Select---", long DiscValue = 0L, string WhereClause = "", string ShopBasedPriceId = "")
	{
		string text = "";
		SqlCommand sqlCommand = new SqlCommand();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			string commandText = (string.IsNullOrEmpty(ShopBasedPriceId) ? ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],ProductDiscountInfo.DiscCategory as [Discount Category],ProductBasicInfo.RetailPrice, 0 as [IsNegativePrice]  FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory   FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo RIGHT OUTER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id " + WhereClause + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition") : ("Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  ISNULL(ProductDiscountInfo.discount,0) AS Discount,  isNull(ProductDiscountInfo.discount_type,  '---Select---') AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID],ProductDiscountInfo.DiscCategory as [Discount Category], case when ShopBasedPrice is null or ShopBasedPrice = 0 then ProductBasicInfo.retailprice else ShopBasedPrice end as retailprice   , 0 as [IsNegativePrice]  FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.DiscCategory   FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo RIGHT OUTER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID,tblDefProductPrice.product_price as RetailPrice, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  , tblDefProductPriceShopBased.Price as ShopBasedPrice  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  left outer join tblDefProductPriceShopBased on tblProductItem.Product_Item_ID = tblDefProductPriceShopBased.Item_id and tblDefProductPriceShopBased.shop_id = " + ShopBasedPriceId + " " + WhereClause + ")  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition"));
			sqlConnection.Open();
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandTimeout = 1800;
			sqlCommand.CommandText = commandText;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
			DataTable dataTable = new DataTable("ProductList");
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
			sqlConnection.Close();
			sqlConnection = null;
		}
	}

	public DataTable GetSelectedShopList(Discount ObjDiscount)
	{
		try
		{
			string selectCommandText = "SELECT tblDefShops.shop_id  FROM tblDefDiscountShops INNER JOIN tblDefShops ON tblDefDiscountShops.shop_id = tblDefShops.shop_id  Where (tblDefDiscountShops.discount_id = " + Conversions.ToString(ObjDiscount.DiscountID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SelectedShopList");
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

	public DataTable GetSelectedProductList(Discount ObjDiscount)
	{
		try
		{
			string selectCommandText = "SELECT tblDefDiscountProducts.Product_Item_ID,tblDefDiscountProducts.discount,tblDefDiscountProducts.discount_type FROM tblDefDiscountProducts  Where tblDefDiscountProducts.discount_id= " + Conversions.ToString(ObjDiscount.DiscountID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SelectedProductList");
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

	public DataTable GetDaysList()
	{
		string text = "";
		try
		{
			string selectCommandText = "SELECT  convert(bit,0) as [Select],CboID as ID," + global::Utility.Utility.gstrSystemLanguage + "  AS [Day]  FROM   cboTableCollection where cboTableName = 'week_days' ORDER BY  cboid";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DayList");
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

	public DataTable FillMembershipType()
	{
		try
		{
			string selectCommandText = "SELECT member_type_id as [Member Type ID],field_name as [Member Type Name] from tblDefMemberTypes";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("MembershipType");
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

	public DataTable GetCustomerType()
	{
		string text = "";
		try
		{
			string selectCommandText = " select convert(bit,1) as Checked, member_type_id as id,field_code as Customer_code,field_name as Customer_type from tblDefmembertypes order by member_type_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Customer_Type");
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

	public DataTable GetSelectedCustomerType(Discount ObjDiscount)
	{
		try
		{
			string selectCommandText = " SELECT     dbo.tblDefMemberTypes.member_type_id  FROM         dbo.tblDefDiscountCustomerType INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblDefDiscountCustomerType.Customer_Type_Id = dbo.tblDefMemberTypes.member_type_id  Where tblDefDiscountCustomerType.discount_id=" + Conversions.ToString(ObjDiscount.DiscountID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SelectedShopList");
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

	public bool validateDisc(string DiscCode = "", string DiscName = "", int DiscID = 0)
	{
		try
		{
			string text = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DiscName, "", TextCompare: true) != 0)
			{
				text = "select count(discount_name) as cont from tbldefDiscounts where Discount_name='" + DiscName + "'";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DiscCode, "", TextCompare: true) != 0)
			{
				text = "select count(discount_code) as cont from tbldefdiscounts where discount_code='" + DiscCode + "'";
			}
			if (DiscID > 0)
			{
				text = text + " and Discount_id <> " + Conversions.ToString(DiscID) + "";
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow["cont"], 0, TextCompare: true))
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

	public DataTable GetExchangeRate(SecurityUser gobjUserInfo)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string strSql;
			if (gobjUserInfo.GroupInfo.GroupType == 1)
			{
				strSql = "select Currency_id from tblDefCurrency where Base_Currency = 'True'";
				dataTable = new DALReports().GetDataTable(strSql);
			}
			else
			{
				strSql = "SELECT config_value from tblShopConfiguration where Shop_id = '" + Conversions.ToString(gobjUserInfo.ShopInfo.ShopID) + "' and config_name = 'Shop_Default_Currency' ";
				dataTable = new DALReports().GetDataTable(strSql);
			}
			strSql = string.Empty;
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblCurrencyRates.Exchange_Rate, round(tblCurrencyRates.Base_to_Currency,6) as Base_to_Currency,tblDefCurrency.Currency_Symbol FROM tblDefCurrency INNER JOIN tblCurrencyRates ON tblDefCurrency.Currency_id = tblCurrencyRates.Currency_Id where end_date is NULL and tblCurrencyRates.currency_id = '", dataTable.Rows[0][0]), "'"));
			dataTable = null;
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool funShopFound(Discount Objdiscount, long lngDiscountID)
	{
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT tblDefDiscounts.discount_id, discount_start_date, discount_end_date, which_products, which_shops  FROM tblDefDiscounts INNER JOIN  tblDefDiscountShops ON tblDefDiscounts.discount_id = tblDefDiscountShops.discount_id  WHERE  tblDefDiscounts.discount_id = " + Conversions.ToString(lngDiscountID), "  and tblDefDiscountshops.shop_id in ("), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Objdiscount.ListOfSelectedShopId, "", TextCompare: true) == 0, "0", Objdiscount.ListOfSelectedShopId)), ")"));
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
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
		finally
		{
		}
	}

	private bool funProductFound(Discount objdiscount, long lngDiscountID)
	{
		checked
		{
			try
			{
				string selectCommandText = "SELECT tblDefDiscounts.discount_id, discount_start_date, discount_end_date, which_products, which_shops, tblDefDiscountProducts.Product_Item_ID  FROM tblDefDiscounts INNER JOIN  tblDefDiscountProducts ON tblDefDiscounts.discount_id = tblDefDiscountProducts.discount_id  WHERE  tblDefDiscounts.discount_id = " + Conversions.ToString(lngDiscountID) + "";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if ((objdiscount.DtProducts == null && objdiscount.DtProductsOfXCategory == null && objdiscount.DtProductsOfXCategory == null && objdiscount.DtProductsTier == null) ? true : false)
				{
					return false;
				}
				if (objdiscount.DtProducts != null)
				{
					if (objdiscount.DtProducts.Rows.Count > dataTable.Rows.Count)
					{
						if (objdiscount.DtProducts.Constraints.Count < 1)
						{
							UniqueConstraint constraint = new UniqueConstraint("ProditemID", objdiscount.DtProducts.Columns["Product Item Id"], isPrimaryKey: true);
							objdiscount.DtProducts.Constraints.Add(constraint);
						}
						long num = 0L;
						long num2 = dataTable.Rows.Count - 1;
						long num3 = num;
						while (true)
						{
							long num4 = num3;
							long num5 = num2;
							if (num4 <= num5)
							{
								DataRow dataRow = objdiscount.DtProducts.Rows.Find(dataTable.Rows[(int)num3]["Product_Item_ID"].ToString());
								if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["SelectMe"], true, TextCompare: true)) ? true : false)
								{
									return true;
								}
								num3++;
								continue;
							}
							break;
						}
					}
					else
					{
						if (dataTable.Constraints.Count < 1)
						{
							UniqueConstraint constraint2 = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
							dataTable.Constraints.Add(constraint2);
						}
						long num6 = 0L;
						long num7 = objdiscount.DtProducts.Rows.Count - 1;
						long num8 = num6;
						while (true)
						{
							long num9 = num8;
							long num5 = num7;
							if (num9 <= num5)
							{
								DataRow dataRow = dataTable.Rows.Find(objdiscount.DtProducts.Rows[(int)num8]["Product Item Id"].ToString());
								if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objdiscount.DtProducts.Rows[(int)num8]["SelectMe"], true, TextCompare: true)) ? true : false)
								{
									return true;
								}
								num8++;
								continue;
							}
							break;
						}
					}
				}
				else if (objdiscount.DtProductsTier != null)
				{
					long num10 = 0L;
					long num11 = objdiscount.DtProductsTier.Rows.Count - 1;
					long num12 = num10;
					while (true)
					{
						long num13 = num12;
						long num5 = num11;
						if (num13 <= num5)
						{
							DataRow[] array = dataTable.Select("Product_Item_ID=" + objdiscount.DtProductsTier.Rows[(int)num12]["ProductItemId"].ToString() + "");
							if (((array != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objdiscount.DtProductsTier.Rows[(int)num12]["Checked"], true, TextCompare: true)) ? true : false) && array.Length != 0)
							{
								return true;
							}
							num12++;
							continue;
						}
						break;
					}
				}
				else
				{
					if (objdiscount.DtProductsOfXCategory != null)
					{
						if (objdiscount.DtProductsOfXCategory.Rows.Count > dataTable.Rows.Count)
						{
							if (objdiscount.DtProductsOfXCategory.Constraints.Count < 1)
							{
								UniqueConstraint constraint3 = new UniqueConstraint("ProditemID", objdiscount.DtProductsOfXCategory.Columns["Product Item Id"], isPrimaryKey: true);
								objdiscount.DtProductsOfXCategory.Constraints.Add(constraint3);
							}
							long num14 = 0L;
							long num15 = dataTable.Rows.Count - 1;
							long num16 = num14;
							while (true)
							{
								long num17 = num16;
								long num5 = num15;
								if (num17 <= num5)
								{
									DataRow dataRow = objdiscount.DtProductsOfXCategory.Rows.Find(dataTable.Rows[(int)num16]["Product_Item_ID"].ToString());
									if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["SelectMe"], true, TextCompare: true)) ? true : false)
									{
										return true;
									}
									num16++;
									continue;
								}
								break;
							}
						}
						else
						{
							if (dataTable.Constraints.Count < 1)
							{
								UniqueConstraint constraint4 = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
								dataTable.Constraints.Add(constraint4);
							}
							long num18 = 0L;
							long num19 = objdiscount.DtProductsOfXCategory.Rows.Count - 1;
							long num20 = num18;
							while (true)
							{
								long num21 = num20;
								long num5 = num19;
								if (num21 > num5)
								{
									break;
								}
								DataRow dataRow = dataTable.Rows.Find(objdiscount.DtProductsOfXCategory.Rows[(int)num20]["Product Item Id"].ToString());
								if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objdiscount.DtProductsOfXCategory.Rows[(int)num20]["SelectMe"], true, TextCompare: true)) ? true : false)
								{
									return true;
								}
								num20++;
							}
						}
					}
					if (objdiscount.DtProductsOfYCategory != null)
					{
						if (objdiscount.DtProductsOfYCategory.Rows.Count > dataTable.Rows.Count)
						{
							if (objdiscount.DtProductsOfYCategory.Constraints.Count < 1)
							{
								UniqueConstraint constraint5 = new UniqueConstraint("ProditemID", objdiscount.DtProductsOfYCategory.Columns["Product Item Id"], isPrimaryKey: true);
								objdiscount.DtProductsOfYCategory.Constraints.Add(constraint5);
							}
							long num22 = 0L;
							long num23 = dataTable.Rows.Count - 1;
							long num24 = num22;
							while (true)
							{
								long num25 = num24;
								long num5 = num23;
								if (num25 <= num5)
								{
									DataRow dataRow = objdiscount.DtProductsOfYCategory.Rows.Find(dataTable.Rows[(int)num24]["Product_Item_ID"].ToString());
									if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["SelectMe"], true, TextCompare: true)) ? true : false)
									{
										return true;
									}
									num24++;
									continue;
								}
								break;
							}
						}
						else
						{
							if (dataTable.Constraints.Count < 1)
							{
								UniqueConstraint constraint6 = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
								dataTable.Constraints.Add(constraint6);
							}
							long num26 = 0L;
							long num27 = objdiscount.DtProductsOfYCategory.Rows.Count - 1;
							long num28 = num26;
							while (true)
							{
								long num29 = num28;
								long num5 = num27;
								if (num29 > num5)
								{
									break;
								}
								DataRow dataRow = dataTable.Rows.Find(objdiscount.DtProductsOfYCategory.Rows[(int)num28]["Product Item Id"].ToString());
								if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(objdiscount.DtProductsOfYCategory.Rows[(int)num28]["SelectMe"], true, TextCompare: true)) ? true : false)
								{
									return true;
								}
								num28++;
							}
						}
					}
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

	/// <summary>
	///  this function is written against the CR # 4995 
	///  purpose of this function is to validate the duplicate products and return the list of products if found any.
	///  </summary>
	/// <param name="objdiscount"></param>
	/// <param name="lngDiscountID"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public List<int> ValidateDuplicateProducts(Discount objdiscount, long lngDiscountID)
	{
		List<int> list = new List<int>();
		checked
		{
			try
			{
				string strSql = "SELECT tblDefDiscounts.discount_id, discount_start_date, discount_end_date, which_products, which_shops, tblDefDiscountProducts.Product_Item_ID  FROM tblDefDiscounts INNER JOIN  tblDefDiscountProducts ON tblDefDiscounts.discount_id = tblDefDiscountProducts.discount_id  WHERE  tblDefDiscounts.discount_id = " + Conversions.ToString(lngDiscountID) + "";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (objdiscount.DtProducts.Rows.Count > dataTable.Rows.Count)
				{
					if (objdiscount.DtProducts.Constraints.Count < 1)
					{
						UniqueConstraint constraint = new UniqueConstraint("ProditemID", objdiscount.DtProducts.Columns["Product Item Id"], isPrimaryKey: true);
						objdiscount.DtProducts.Constraints.Add(constraint);
					}
					long num = 0L;
					long num2 = dataTable.Rows.Count - 1;
					long num3 = num;
					while (true)
					{
						long num4 = num3;
						long num5 = num2;
						if (num4 <= num5)
						{
							DataRow dataRow = objdiscount.DtProducts.Rows.Find(dataTable.Rows[(int)num3]["Product_Item_ID"].ToString());
							if (dataRow != null)
							{
								list.Add(Conversions.ToInteger(dataTable.Rows[(int)num3]["Product_Item_ID"]));
							}
							num3++;
							continue;
						}
						break;
					}
				}
				else
				{
					if (dataTable.Constraints.Count < 1)
					{
						UniqueConstraint constraint2 = new UniqueConstraint("ProditemID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
						dataTable.Constraints.Add(constraint2);
					}
					long num6 = 0L;
					long num7 = objdiscount.DtProducts.Rows.Count - 1;
					long num8 = num6;
					while (true)
					{
						long num9 = num8;
						long num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						DataRow dataRow = dataTable.Rows.Find(objdiscount.DtProducts.Rows[(int)num8]["Product Item Id"].ToString());
						if (dataRow != null)
						{
							list.Add(Conversions.ToInteger(objdiscount.DtProducts.Rows[(int)num8]["Product Item Id"]));
						}
						num8++;
					}
				}
				return list;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool SaveCriteria(ReportTemplate objModel, int DiscountId, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			if (objModel.DefaultFlag == 1)
			{
				empty = "Update tblDiscountTemplateMain set DEFAULT_FLAG = 0  where REPORT_REFERENCE = '" + objModel.ReportReference + "'";
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			if (objModel.FromDate.HasValue)
			{
				dateTime = objModel.FromDate.Value;
			}
			if (objModel.ToDate.HasValue)
			{
				dateTime2 = objModel.ToDate.Value;
			}
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert Into tblDiscountTemplateMain (Discount_Id,REPORT_REFERENCE, TEMPLATE_NAME, REPORT_TITLE_NAME, DEFAULT_FLAG, DATE_TYPE_RANGE_FLAG_FROM, FROM_DATE, TO_DATE, RELATIVE_DAYS_FROM, BASIC_ADVANCE_QUERY_TYPE_FLAG, ADVANCE_QUERY, ADVANCE_COMMENTS, LINE_ITEM, CATEGORY, GROUPS, SHOPS, SALESPERSON, PRODUCT_BASE_ATTRIBUTE_1, PRODUCT_BASE_ATTRIBUTE_2, DATE_TYPE_RANGE_FLAG_TO, RELATIVE_DAYS_TO, From_Product_code, To_Product_Code) Values (" + Conversions.ToString(DiscountId), ",'"), objModel.ReportReference), "', N'"), objModel.TemplateName), "', N'"), objModel.ReportTitle.Replace("'", "''")), "',"), Conversions.ToString(objModel.DefaultFlag)), ","), Conversions.ToString(objModel.DateTypeRangeFlagFrom)), ","), Interaction.IIf(DateTime.Compare(dateTime, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime, "dd/MMM/yyyy") + "' ", "Null")), ","), Interaction.IIf(DateTime.Compare(dateTime2, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime2, "dd/MMM/yyyy") + "' ", "Null")), ","), objModel.RelativeDaysFrom), ","), objModel.BasicAdvanceQueryTypeFlag), ",N'"), Strings.Replace(objModel.AdvanceQuery, "'", "''", 1, -1, CompareMethod.Text)), "',N'"), Strings.Replace(objModel.AdvanceComments, "'", "''", 1, -1, CompareMethod.Text)), "','"), objModel.LineItemIDs), "','"), objModel.CategoryIDs), "','"), objModel.GroupIDs), "','"), objModel.ShopIDs), "','"), objModel.SalePersonIDs), "','"), objModel.ProductBaseAttribute1), "','"), objModel.ProductBaseAttribute2), "',"), objModel.DateTypeRangeFlagTo), ","), objModel.RelativeDaysTo), ", N'"), objModel.FromProductCode), "',N'"), objModel.ToProductCode), "') Select Ident_Current('tblReportTemplateMain')"));
			objModel.TemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			if (objModel.HashTable != null)
			{
				foreach (object key in objModel.HashTable.Keys)
				{
					string text = Conversions.ToString(key);
					empty = "Insert Into tblDiscountTemplateDetail (TEMPLATE_MAIN_ID, KEY_NAME, KEY_VALUES) Values (" + Conversions.ToString(objModel.TemplateID) + ",N'" + text + "',N'" + Strings.Replace(Conversions.ToString(objModel.HashTable[text]), "'", "''", 1, -1, CompareMethod.Text) + "')";
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public bool UpdateCriteria(ReportTemplate objModel, int DiscountId, string strCategory, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			if (objModel.FromDate.HasValue)
			{
				dateTime = objModel.FromDate.Value;
			}
			if (objModel.ToDate.HasValue)
			{
				dateTime2 = objModel.ToDate.Value;
			}
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDiscountTemplateMain set REPORT_REFERENCE=N'" + objModel.ReportReference, "', TEMPLATE_NAME=N'"), objModel.TemplateName), "', REPORT_TITLE_NAME=N'"), objModel.ReportTitle.Replace("'", "''")), "', DEFAULT_FLAG="), Conversions.ToString(objModel.DateTypeRangeFlagFrom)), ",  "), " DATE_TYPE_RANGE_FLAG_FROM="), Conversions.ToString(objModel.DateTypeRangeFlagFrom)), ", FROM_DATE="), Interaction.IIf(DateTime.Compare(dateTime, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime, "dd/MMM/yyyy") + "' ", "Null")), ", TO_DATE= "), Interaction.IIf(DateTime.Compare(dateTime2, DateTime.MinValue) != 0, " '" + Strings.Format(dateTime2, "dd/MMM/yyyy") + "' ", "Null")), ","), " RELATIVE_DAYS_FROM="), objModel.RelativeDaysFrom), ", BASIC_ADVANCE_QUERY_TYPE_FLAG="), objModel.BasicAdvanceQueryTypeFlag), ","), " ADVANCE_QUERY=N'"), Strings.Replace(objModel.AdvanceQuery, "'", "''", 1, -1, CompareMethod.Text)), "', ADVANCE_COMMENTS=N'"), Strings.Replace(objModel.AdvanceComments, "'", "''", 1, -1, CompareMethod.Text)), "', LINE_ITEM='"), objModel.LineItemIDs), "', CATEGORY='"), objModel.CategoryIDs), "', GROUPS='"), objModel.GroupIDs), "', SHOPS='"), objModel.ShopIDs), "', "), " SALESPERSON='"), objModel.SalePersonIDs), "', PRODUCT_BASE_ATTRIBUTE_1='"), objModel.ProductBaseAttribute1), "', PRODUCT_BASE_ATTRIBUTE_2='"), objModel.ProductBaseAttribute2), "', DATE_TYPE_RANGE_FLAG_TO="), objModel.DateTypeRangeFlagTo), ", RELATIVE_DAYS_TO="), objModel.RelativeDaysTo), ",  "), " From_Product_code=N'"), objModel.FromProductCode), "', To_Product_Code='"), objModel.ToProductCode), "'"), " Where REPORT_REFERENCE='"), strCategory), "' and Discount_Id= "), DiscountId));
			objModel.TemplateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			return true;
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
		}
	}

	public bool DeleteCriteria(int DiscountId, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblDiscountTemplateMain Where Discount_Id= " + Conversions.ToString(DiscountId);
			SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
			return true;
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

	public DataTable ReadProductListForXandY(int pvDiscountID, string DisCategory = "X")
	{
		string text = "";
		try
		{
			string selectCommandText = "Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  convert(int,ISNULL(ProductDiscountInfo.discount,0)) AS Discount,  ISNULL(ProductDiscountInfo.discount_type,0) AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID  FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + " and tblDefDiscountProducts.DiscCategory='" + DisCategory + "')  ProductDiscountInfo INNER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id )  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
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

	public DataTable ReadProductListBuyXgetDiscount(int pvDiscountID)
	{
		string text = "";
		try
		{
			string selectCommandText = "Select DISTINCT\tProductBasicInfo.Line_item AS [Line Item], CONVERT(bit, 1) AS SelectMe,  ProductBasicInfo.Product_ID AS [Product ID],  ProductBasicInfo.Product_number AS [Product Number], ProductBasicInfo.Item_Name AS [Product Name],  convert(int,ISNULL(ProductDiscountInfo.discount,0)) AS Discount,  ISNULL(ProductDiscountInfo.discount_type,0) AS [Discount Type], ProductDiscountInfo.Product_Item_ID AS  [Select Product ItemID],  ProductBasicInfo.[size] AS [size], ProductBasicInfo.combinition AS   Combination, ProductBasicInfo.Product_Item_ID AS [Product Item Id], '' AS [Action],    ProductDiscountInfo.discount_product_id AS [Discount Product ID] FROM   (SELECT  tblDefDiscountProducts.discount_product_id, tblDefDiscountProducts.discount_id,  tblProductItem.Product_ID,  tblDefDiscountProducts.discount,  tblDefDiscountProducts.discount_type, tblDefDiscountProducts.Product_Item_ID  FROM tblDefDiscountProducts INNER JOIN  tblProductItem  ON tblDefDiscountProducts.Product_Item_ID = tblProductItem.Product_Item_ID   WHERE  tblDefDiscountProducts.Discount_id =" + Conversions.ToString(pvDiscountID) + ")  ProductDiscountInfo INNER JOIN   (SELECT     dbo.tblDefLineItems.field_code AS Line_item, dbo.tblDefProducts.Product_number,dbo.tblDefProducts.Item_Name,  dbo.tblProductItem.Product_Item_ID, dbo.tblProductItem.Product_ID,   dbo.tblDefSizes.field_name AS size, tblDefCombinitions.field_name AS combinition  FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id )  ProductBasicInfo ON  ProductDiscountInfo.Product_Item_ID = ProductBasicInfo.Product_Item_ID   ORDER BY ProductBasicInfo.Line_item, ProductBasicInfo.Product_number, ProductBasicInfo.[size],    ProductBasicInfo.combinition";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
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
