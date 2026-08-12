using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CustomerTypeDAL
{
	private int intCampaignID;

	public CustomerTypeDAL()
	{
		intCampaignID = 0;
	}

	public bool IsValidateForSave(CustomerType objCustomerType)
	{
		try
		{
			string commandText = "select member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  readonly, sort_order, default_type  from tblDefMemberTypes  WHERE field_name = N'" + objCustomerType.customer_type_name.Replace("'", "''") + "' AND member_type_id <> '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "select member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  readonly, sort_order, default_type from tblDefMemberTypes  WHERE field_code = N'" + objCustomerType.customer_type_code.Replace("'", "''") + "' AND member_type_id <> '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
				commandText = "select member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  readonly, sort_order, default_type from tblDefMemberTypes  WHERE field_code='" + objCustomerType.customer_type_code + "' AND member_type_id <> '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
				using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateValue);
				}
			}
			else if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	/// <summary>
	/// </summary>
	/// <param name="objCustomerType"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(CustomerType objCustomerType)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblMemberInfo  WHERE member_type_id = '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblMemberInfo)");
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
	}

	public bool IsValidateForUpdate(CustomerType objCustomerType)
	{
		try
		{
			string commandText = "select member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  readonly, sort_order, default_type from tblDefMemberTypes  WHERE default_type = " + Conversions.ToString(objCustomerType.default_type) + " AND member_type_id <> '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDefaultType);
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
	}

	public bool IsValidatetoShowCampaignMembers(int id = 0)
	{
		try
		{
			string selectCommandText = "SELECT DISTINCT member_type_id from tblCampaignMembers where member_type_id = " + Conversions.ToString(id) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CardApprovalScreen");
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count <= 0)
			{
				return false;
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

	public bool Add(CustomerType objCustomerType, DataTable dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: true) == 0))
			{
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,IsActive, IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate,IsEmployeeDiscOn, PurchaseLimit, DiscountDuration,QtyLimit,DurationMonths,WholeSale)  VALUES ( N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsActive, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ", "), objCustomerType.EnteredBy), ", GetDate(),"), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), ","), objCustomerType.PurchaseLimit), ","), objCustomerType.DiscountDuration), ","), objCustomerType.QtyLimit), ","), objCustomerType.DurationMonths), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") "), " Select Ident_Current('tblDefMemberTypes')"));
				objCustomerType.customer_type_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( member_type_id,field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,IsActive, IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate,IsEmployeeDiscOn, PurchaseLimit, DiscountDuration,QtyLimit,DurationMonths,WholeSale)  VALUES ( " + Conversions.ToString(objCustomerType.customer_type_id), ",N'"), objCustomerType.customer_type_name.Trim().Replace("'", "''")), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsActive, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ", "), objCustomerType.EnteredBy), ", GetDate(),"), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), ","), objCustomerType.PurchaseLimit), ","), objCustomerType.DiscountDuration), ","), objCustomerType.QtyLimit), ","), objCustomerType.DurationMonths), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") "));
				objCustomerType.ActivityLog.SQLType = "INSERT";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = commandText;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				objCustomerType.ActivityLog.FormAction = "Save";
				objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
				objCustomerType.ActivityLog.RefType = "Member Type ID";
				UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefmembertypes ( member_type_id,field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,isactive, isvisibleonallshops,issecurityon,isredcardtype,isautoactivate, enteredby, entereddate, candela_client_id,WholeSale)  values ( " + Conversions.ToString(objCustomerType.customer_type_id), ",'"), objCustomerType.customer_type_name.Trim().Replace("'", "\\'")), "', '"), objCustomerType.customer_type_code.Trim().Replace("'", "\\'")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "\\'")), "', '"), objCustomerType.comments.Trim().Replace("'", "\\'")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsActive, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ", "), objCustomerType.EnteredBy), ", '"), objCustomerType.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss")), "', "), global::Utility.Utility.gintWebStoreID), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") "));
				objCustomerType.ActivityLog.SQLType = "INSERT";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = commandText;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
				if (dt != null)
				{
					foreach (DataRow row in dt.Rows)
					{
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblCampaignMembers (member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)Values (" + Conversions.ToString(objCustomerType.customer_type_id), ","), row[0]), ",NULL,"), row[1]), ", '"), DateTime.Now), "','"), DateTime.Now), "' )"), " Select Ident_Current('tblCampaignMembers')"));
						intCampaignID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblCampaignMembers (Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)Values (" + Conversions.ToString(intCampaignID), ","), Conversions.ToString(objCustomerType.customer_type_id)), ","), row[0]), ",NULL,"), row[1]), ", '"), DateTime.Now), "','"), DateTime.Now), "' )"));
						objCustomerType.ActivityLog.SQLType = "INSERT";
						objCustomerType.ActivityLog.TableName = "tblCampaignMembers";
						objCustomerType.ActivityLog.SQL = commandText;
						objCustomerType.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
						objCustomerType.ActivityLog.FormAction = "Save";
						objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
						objCustomerType.ActivityLog.RefType = "Member Type ID";
						UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
					}
				}
			}
			else
			{
				string commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type, IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate,WholeSale)  VALUES ( N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ","), objCustomerType.EnteredBy), ", GetDate() ,"), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), " )  "), " Select Ident_Current('tblDefMemberTypes')")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,IsActive, IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate,IsEmployeeDiscOn, DiscountDuration,QtyLimit,DurationMonths,WholeSale)  VALUES ( N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsActive, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ", "), objCustomerType.EnteredBy), ", GetDate(),"), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), ","), objCustomerType.DiscountDuration), ","), objCustomerType.QtyLimit), ","), objCustomerType.DurationMonths), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") "), " Select Ident_Current('tblDefMemberTypes')")));
				objCustomerType.customer_type_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate, WholeSale)  VALUES ( " + Conversions.ToString(objCustomerType.customer_type_id), ", N'"), objCustomerType.customer_type_name.Trim().Replace("'", "''")), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ","), objCustomerType.EnteredBy), ", GetDate() ,"), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), " ) ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberTypes ( member_type_id,field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,IsActive, IsVisibleOnAllShops,IsSecurityOn,IsRedCardType,IsAutoActivate, EnteredBy, EnteredDate,IsEmployeeDiscOn, DiscountDuration,QtyLimit,DurationMonths,WholeSale)  VALUES ( " + Conversions.ToString(objCustomerType.customer_type_id), ",N'"), objCustomerType.customer_type_name.Trim().Replace("'", "''")), "', N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "', N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsActive, 1, 0)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ", "), objCustomerType.EnteredBy), ", GetDate(),"), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), ","), objCustomerType.DiscountDuration), ","), objCustomerType.QtyLimit), ","), objCustomerType.DurationMonths), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") ")));
				objCustomerType.ActivityLog.SQLType = "INSERT";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = commandText;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				objCustomerType.ActivityLog.FormAction = "Save";
				objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
				objCustomerType.ActivityLog.RefType = "Member Type ID";
				UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefmembertypes ( member_type_id, field_name, field_code, discount_percentage, percentage_code, comments,  sort_order, default_type,isvisibleonallshops,issecurityon,isredcardtype,isautoactivate, enteredby, entereddate, candela_client_id,WholeSale)  values ( " + Conversions.ToString(objCustomerType.customer_type_id), ", '"), objCustomerType.customer_type_name.Trim().Replace("'", "\\'")), "', '"), objCustomerType.customer_type_code.Trim().Replace("'", "\\'")), "', "), Conversions.ToString(objCustomerType.discount_percentage)), ", '"), objCustomerType.percentage_code.Trim().Replace("'", "\\'")), "', '"), objCustomerType.comments.Trim().Replace("'", "\\'")), "',"), Conversions.ToString(objCustomerType.sort_order)), ", "), Conversions.ToString(objCustomerType.default_type)), ", "), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), ","), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), ","), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), ","), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), ","), objCustomerType.EnteredBy), ", '"), objCustomerType.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss")), "', "), global::Utility.Utility.gintWebStoreID), ","), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), ") "));
				objCustomerType.ActivityLog.SQLType = "INSERT";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = commandText;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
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

	public bool Update(CustomerType objCustomerType, DataTable dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "3", TextCompare: true) == 0))
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefMemberTypes SET  field_name = N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), " discount_percentage = '"), Conversions.ToString(objCustomerType.discount_percentage)), "',  "), " percentage_code = '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "',  "), " comments = N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',  "), " sort_order = '"), Conversions.ToString(objCustomerType.sort_order)), "',  "), " default_type = '"), Conversions.ToString(objCustomerType.default_type)), "',  "), " IsActive = '"), Interaction.IIf(objCustomerType.IsActive, 1, 0)), "',  "), " IsVisibleOnAllShops  = '"), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), "'  "), " , IsSecurityOn= '"), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), "'  "), " , IsRedCardType = '"), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), "'  "), " , IsAutoActivate = '"), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), "'  ,"), " EditedBy= "), objCustomerType.EditedBy), ", "), " EditedDate= GetDate()"), ", IsEmployeeDiscOn="), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), " "), ", PurchaseLimit="), objCustomerType.PurchaseLimit), " "), ", DiscountDuration="), objCustomerType.DiscountDuration), " "), ", QtyLimit="), objCustomerType.QtyLimit), " "), ", DurationMonths="), objCustomerType.DurationMonths), " "), ", WholeSale="), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), " "), " WHERE member_type_id = "), objCustomerType.customer_type_id));
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objCustomerType.ActivityLog.SQLType = "UPDATE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				objCustomerType.ActivityLog.FormAction = "Update";
				objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
				objCustomerType.ActivityLog.RefType = "Member Type ID";
				UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefmembertypes set  field_name = '" + objCustomerType.customer_type_name.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objCustomerType.customer_type_code.Trim().Replace("'", "\\'")), "', "), " discount_percentage = '"), Conversions.ToString(objCustomerType.discount_percentage)), "',  "), " percentage_code = '"), objCustomerType.percentage_code.Trim().Replace("'", "\\'")), "',  "), " comments = '"), objCustomerType.comments.Trim().Replace("'", "\\'")), "',  "), " sort_order = '"), Conversions.ToString(objCustomerType.sort_order)), "',  "), " default_type = '"), Conversions.ToString(objCustomerType.default_type)), "',  "), " isactive = '"), Interaction.IIf(objCustomerType.IsActive, 1, 0)), "',  "), " isvisibleonallshops  = '"), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), "'  "), " , issecurityon= '"), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), "'  "), " , isredcardtype = '"), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), "'  "), " , isautoactivate = '"), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), "'  ,"), " editedby= "), objCustomerType.EditedBy), ", "), " editeddate=  '"), objCustomerType.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "' "), " , WholeSale = '"), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), "'  "), " where member_type_id = "), objCustomerType.customer_type_id), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID), " "));
				objCustomerType.ActivityLog.SQLType = "Update";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
				if (dt != null)
				{
					text = "SELECT DISTINCT * FROM tblCampaignMembers where member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id);
					using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
					{
						if (sqlDataReader.HasRows)
						{
							text = "DELETE from tblCampaignMembers where member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id) + "";
							string commandText2 = text;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
							objCustomerType.ActivityLog.SQLType = "DELETE";
							objCustomerType.ActivityLog.TableName = "tblCampaignMembers";
							objCustomerType.ActivityLog.SQL = text;
							objCustomerType.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
							objCustomerType.ActivityLog.FormAction = "Delete";
							objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
							objCustomerType.ActivityLog.RefType = "Member Type ID";
							UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
						}
					}
					foreach (DataRow row in dt.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblCampaignMembers (member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)Values (" + Conversions.ToString(objCustomerType.customer_type_id), ","), row[0]), ",NULL,"), row[1]), ", '"), DateTime.Now), "','"), DateTime.Now), "' )"), " Select Ident_Current('tblCampaignMembers')"));
						intCampaignID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblCampaignMembers (Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)Values (" + Conversions.ToString(intCampaignID), ","), Conversions.ToString(objCustomerType.customer_type_id)), ","), row[0]), ",NULL,"), row[1]), ", '"), DateTime.Now), "','"), DateTime.Now), "' )"));
						objCustomerType.ActivityLog.SQLType = "INSERT";
						objCustomerType.ActivityLog.TableName = "tblCampaignMembers";
						objCustomerType.ActivityLog.SQL = text;
						objCustomerType.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
						objCustomerType.ActivityLog.FormAction = "Insert";
						objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
						objCustomerType.ActivityLog.RefType = "Member Type ID";
						UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
					}
				}
				else
				{
					text = "DELETE from tblCampaignMembers where member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id) + "";
					string commandText3 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerType.ActivityLog.SQLType = "DELETE";
					objCustomerType.ActivityLog.TableName = "tblCampaignMembers";
					objCustomerType.ActivityLog.SQL = text;
					objCustomerType.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
					objCustomerType.ActivityLog.FormAction = "DELETE";
					objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
					objCustomerType.ActivityLog.RefType = "Member Type ID";
					UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
				}
			}
			else
			{
				string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefMemberTypes SET  field_name = N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), " discount_percentage = '"), Conversions.ToString(objCustomerType.discount_percentage)), "',  "), " percentage_code = '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "',  "), " comments = N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',  "), " sort_order = '"), Conversions.ToString(objCustomerType.sort_order)), "',  "), " default_type = '"), Conversions.ToString(objCustomerType.default_type)), "',  "), " IsVisibleOnAllShops  = '"), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), "'   "), " , IsSecurityOn= '"), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), "'  "), " , IsRedCardType = '"), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), "'  "), " , IsAutoActivate = '"), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), "'  ,"), " EditedBy= "), objCustomerType.EditedBy), ", "), " EditedDate= GetDate()"), " , WholeSale= "), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), " "), " WHERE member_type_id = "), objCustomerType.customer_type_id)) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefMemberTypes SET  field_name = N'" + objCustomerType.customer_type_name.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCustomerType.customer_type_code.Trim().Replace("'", "''")), "', "), " discount_percentage = '"), Conversions.ToString(objCustomerType.discount_percentage)), "',  "), " percentage_code = '"), objCustomerType.percentage_code.Trim().Replace("'", "''")), "',  "), " comments = N'"), objCustomerType.comments.Trim().Replace("'", "''")), "',  "), " sort_order = '"), Conversions.ToString(objCustomerType.sort_order)), "',  "), " default_type = '"), Conversions.ToString(objCustomerType.default_type)), "',  "), " IsActive = '"), Interaction.IIf(objCustomerType.IsActive, 1, 0)), "',  "), " IsVisibleOnAllShops  = '"), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), "'  "), " , IsSecurityOn= '"), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), "'  "), " , IsRedCardType = '"), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), "'  "), " , IsAutoActivate = '"), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), "'  ,"), " EditedBy= "), objCustomerType.EditedBy), ", "), " EditedDate= GetDate()"), ", IsEmployeeDiscOn="), Interaction.IIf(objCustomerType.IsEmployeeDisc, 1, 0)), " "), ", QtyLimit="), objCustomerType.QtyLimit), " "), ", DurationMonths="), objCustomerType.DurationMonths), " "), " , WholeSale = '"), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), "'  "), " WHERE member_type_id = "), objCustomerType.customer_type_id)));
				string commandText4 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
				objCustomerType.ActivityLog.SQLType = "UPDATE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefmembertypes set  field_name = '" + objCustomerType.customer_type_name.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objCustomerType.customer_type_code.Trim().Replace("'", "\\'")), "', "), " discount_percentage = '"), Conversions.ToString(objCustomerType.discount_percentage)), "',  "), " percentage_code = '"), objCustomerType.percentage_code.Trim().Replace("'", "\\'")), "',  "), " comments = '"), objCustomerType.comments.Trim().Replace("'", "\\'")), "',  "), " sort_order = '"), Conversions.ToString(objCustomerType.sort_order)), "',  "), " default_type = '"), Conversions.ToString(objCustomerType.default_type)), "',  "), " isvisibleonallshops  = '"), Interaction.IIf(objCustomerType.IsVisibleONAllShops, 1, 0)), "'   "), " , issecurityon= '"), Interaction.IIf(objCustomerType.IsSecurityOn == -1, 1, 0)), "'  "), " , isredcardtype = '"), Interaction.IIf(objCustomerType.IsRedCardType, 1, 0)), "'  "), " , isautoactivate = '"), Interaction.IIf(objCustomerType.IsAutoActivate, 1, 0)), "'  ,"), " editedby= "), objCustomerType.EditedBy), ", "), " editeddate= '"), objCustomerType.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "' "), " , WholeSale= "), Interaction.IIf(objCustomerType.IsWholeSale, 1, 0)), " "), " where member_type_id = "), objCustomerType.customer_type_id), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID), " "));
				objCustomerType.ActivityLog.SQLType = "Update";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
			}
			objCustomerType.ActivityLog.FormAction = "Update";
			objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
			objCustomerType.ActivityLog.RefType = "Member Type ID";
			UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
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

	public bool Deleted(CustomerType objCustomerType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				string text = "DELETE FROM tblDefMemberTypes  WHERE member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id);
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objCustomerType.ActivityLog.SQLType = "DELETE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				text = "delete from tbldefmembertypes  where member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
				objCustomerType.ActivityLog.SQLType = "DELETE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
				text = "DELETE From tblCampaignMembers WHERE member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id);
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objCustomerType.ActivityLog.SQLType = "DELETE";
				objCustomerType.ActivityLog.TableName = "tblCampaignMembers";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
			}
			else
			{
				string text = "DELETE FROM tblDefMemberTypes  WHERE member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id);
				string commandText3 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
				objCustomerType.ActivityLog.SQLType = "DELETE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCustomerType.ActivityLog, sqlTransaction);
				text = "delete from tbldefmembertypes  where member_type_id = " + Conversions.ToString(objCustomerType.customer_type_id) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
				objCustomerType.ActivityLog.SQLType = "DELETE";
				objCustomerType.ActivityLog.TableName = "tblDefMemberTypes";
				objCustomerType.ActivityLog.SQL = text;
				objCustomerType.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objCustomerType.ActivityLog, sqlTransaction);
			}
			objCustomerType.ActivityLog.FormAction = "Delete";
			objCustomerType.ActivityLog.LogRef = Conversions.ToString(objCustomerType.customer_type_id);
			objCustomerType.ActivityLog.RefType = "Member Type ID";
			UtilityDAL.BuildActivityLog(objCustomerType.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = (global::Utility.Utility.blnIsLoyaltyClubOn ? "SELECT tblDefMemberTypes.member_type_id AS [Customer Type ID], tblDefMemberTypes.field_name AS [Customer Type Name], tblDefMemberTypes.field_code AS [Customer Type Code],tblDefMemberTypes.discount_percentage AS [Discount Percentage], tblDefMemberTypes.percentage_code AS [Percentage Code], tblDefMemberTypes.comments AS Comments, isNull(tblDefMemberTypes.readonly,0) AS [Read Only], tblDefMemberTypes.sort_order AS [Sort Order], isnull(tblDefMemberTypes.default_type, 0) AS [Default Type], tblDefMemberTypes.EarningPointsPercentage AS [Earning Points Percentage], isNull(tblDefMemberTypes.IsActive,1) AS [Active], isNull(cboTableCollection.ENGL_US,1) as [Category Type] , isNull(tblDefMemberTypes.IsVisibleOnAllShops ,0) AS [IsVisibleOnAllShops],isNull(tblDefMemberTypes.IsSecurityOn,0) AS [IsSecurityOn],isnull(tbldefmembertypes.isredcardtype,0) as [IsRedCardCustomerType], isnull(tbldefmembertypes.IsAutoActivate,0) as [Auto Activate],   isnull(IsEmployeeDiscOn,0) [Discount Limit], isnull(PurchaseLimit,0) [Purchase Limit], isnull(DiscountDuration,0) [Duration],  EnteredUser.user_name AS [Entered By],tblDefMemberTypes.EnteredDate,EditedUser.user_name AS [Edited By],tblDefMemberTypes.EditedDate, isnull(tblDefMemberTypes.QtyLimit,0) [Qty Limit],isnull(tblDefMemberTypes.DurationMonths,0) [Duration Months],isnull(tbldefmembertypes.WholeSale,0) as [WholeSale]  FROM  tblDefMemberTypes INNER JOIN cboTableCollection ON IsNull(tblDefMemberTypes.TypeCategoryID,1) = cboTableCollection.CboID     LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefMemberTypes.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefMemberTypes.editedby  WHERE (cboTableCollection.CboTableName = 'CboCategoryType') ORDER BY [Customer Type Name]" : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType").ToString(), "1", TextCompare: true) != 0) ? "SELECT     member_type_id AS [Customer Type ID], field_name AS [Customer Type Name], field_code AS [Customer Type Code],discount_percentage AS [Discount Percentage], percentage_code AS [Percentage Code], comments AS Comments, isNull(readonly,0) AS [Read Only], sort_order AS [Sort Order], isnull(default_type, 0) AS [Default Type], EarningPointsPercentage AS [Earning Points Percentage] ,isNull(tblDefMemberTypes.IsActive,1) AS [Active], 1 as [Category Type], isNull(tblDefMemberTypes.IsVisibleOnAllShops ,0) AS [IsVisibleOnAllShops],isNull(tblDefMemberTypes.IsSecurityOn,0) AS [IsSecurityOn], isnull(tbldefmembertypes.isredcardtype,0) as [IsRedCardCustomerType], isnull(tbldefmembertypes.IsAutoActivate,0) as [IsAutoActivate],  isnull(IsEmployeeDiscOn,0) [Discount Limit], isnull(PurchaseLimit,0) [Purchase Limit], isnull(DiscountDuration,0) [Duration], EnteredUser.user_name AS [Entered By],tblDefMemberTypes.EnteredDate,EditedUser.user_name AS [Edited By],tblDefMemberTypes.EditedDate,0 [Qty Limit],0 [Duration Months],isnull(tbldefmembertypes.WholeSale,0) as [WholeSale]  FROM         tblDefMemberTypes   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefMemberTypes.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefMemberTypes.editedby  ORDER BY [Customer Type Name]" : "SELECT tblDefMemberTypes.member_type_id AS [Customer Type ID], tblDefMemberTypes.field_name AS [Customer Type Name], tblDefMemberTypes.field_code AS [Customer Type Code],tblDefMemberTypes.discount_percentage AS [Discount Percentage], tblDefMemberTypes.percentage_code AS [Percentage Code], tblDefMemberTypes.comments AS Comments, isNull(tblDefMemberTypes.readonly,0) AS [Read Only], tblDefMemberTypes.sort_order AS [Sort Order], isnull(tblDefMemberTypes.default_type, 0) AS [Default Type], tblDefMemberTypes.EarningPointsPercentage AS [Earning Points Percentage], isNull(tblDefMemberTypes.IsActive,1) AS [Active], isNull(cboTableCollection.ENGL_US,1) as [Category Type] , isNull(tblDefMemberTypes.IsVisibleOnAllShops ,0) AS [IsVisibleOnAllShops],isNull(tblDefMemberTypes.IsSecurityOn,0) AS [IsSecurityOn],isnull(tbldefmembertypes.isredcardtype,0) as [IsRedCardCustomerType], isnull(tbldefmembertypes.IsAutoActivate,0) as [Auto Activate],  isnull(IsEmployeeDiscOn,0) [Discount Limit], 0 [Purchase Limit], 0 [Duration],  EnteredUser.user_name AS [Entered By],tblDefMemberTypes.EnteredDate,EditedUser.user_name AS [Edited By],tblDefMemberTypes.EditedDate,isnull(tblDefMemberTypes.QtyLimit,0) [Qty Limit],isnull(tblDefMemberTypes.DurationMonths,0) [Duration Months],isnull(tbldefmembertypes.WholeSale,0) as [WholeSale]  FROM  tblDefMemberTypes INNER JOIN cboTableCollection ON IsNull(tblDefMemberTypes.TypeCategoryID,1) = cboTableCollection.CboID     LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefMemberTypes.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefMemberTypes.editedby  WHERE (cboTableCollection.CboTableName = 'CboCategoryType') ORDER BY [Customer Type Name]"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text.ToString(), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString());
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

	public DataTable GetLineItemDiscount()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Multiple_Customer_Disc"), "True", TextCompare: true) == 0)
			{
				stringBuilder.AppendLine(" if exists (select * from tempdb.dbo.sysobjects o where o.xtype in ('U') and o.id = object_ID(N'tempdb..[#tblTempCType]') ) ");
				stringBuilder.AppendLine(" Drop table #tblTempCType ");
				stringBuilder.AppendLine(" create table #tblTempCType ([Customer Type ID] int null ,[Customer Type Name] varchar(250) null,[Customer Type Code] varchar(50) null,[Line Item Id] numeric null,  [Discount Percentage] numeric (18,4) null,[Percentage Code] Varchar(2) null,[Read Only] varchar(50) null,[Sort Oder] numeric(10,0) null,[Default Type] bit not null,[Earning Points Percentage] numeric (18,0) null) ");
				stringBuilder.AppendLine(" Declare @CTypeID int,@Comments varchar(250),@Disc numeric (18,4),@Cname varchar(250),@CCode varchar(50),@PCode varchar(2),@readonly Varchar(50),@sortid Numeric(10,0),@Default_type bit,@Earningpoint numeric(18,0)");
				stringBuilder.AppendLine(" declare cType cursor for ");
				stringBuilder.AppendLine(" select member_Type_id,field_name,field_code, comments,percentage_code,IsNull(readonly,0), sort_order,isnull(default_type, 0),EarningPointsPercentage from tbldefmembertypes ");
				stringBuilder.AppendLine(" open cType ");
				stringBuilder.AppendLine(" fetch next from cType into @CTypeID,@Cname,@CCode,@Comments,@PCode,@readonly,@sortid,@Default_type ,@Earningpoint ");
				stringBuilder.AppendLine(" WHILE @@FETCH_STATUS = 0 ");
				stringBuilder.AppendLine(" BEGIN ");
				stringBuilder.Append(" if not (@comments = '' or @comments is null) ");
				stringBuilder.Append(" BEGIN ");
				stringBuilder.AppendLine(" insert into #tblTempCType ");
				stringBuilder.AppendLine(" Select @CTypeID,@Cname,@CCode,substring(items,1,charindex(',',items)-1),substring(items, charindex(',',items)+1,len(items) ),@PCode,@readonly,@sortid,@Default_type,@Earningpoint ");
				stringBuilder.AppendLine(" from Split2(@comments,'|') ");
				stringBuilder.Append(" End ");
				stringBuilder.AppendLine(" fetch next from cType into @CTypeID,@Cname,@CCode,@Comments,@PCode,@readonly,@sortid,@Default_type ,@Earningpoint ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" Close Ctype ");
				stringBuilder.AppendLine(" Deallocate Ctype ");
				stringBuilder.AppendLine(" select * from #tblTempCType order by  [Customer Type Name] ");
			}
			else
			{
				stringBuilder.AppendLine(" if exists (select * from tempdb.dbo.sysobjects o where o.xtype in ('U') and o.id = object_ID(N'tempdb..[#tblTempCType]') ) ");
				stringBuilder.AppendLine(" Drop table #tblTempCType ");
				stringBuilder.AppendLine(" create table #tblTempCType ([Customer Type ID] int null ,[Customer Type Name] varchar(250) null,[Customer Type Code] varchar(50) null,[Line Item Id] numeric null,  [Discount Percentage] numeric (18,4) null,[Percentage Code] varchar(2) null,Comments Varchar(250),[Read Only] varchar(50) null,[Sort Oder] numeric(10,0) null,[Default Type] bit not null,[Earning Points Percentage] numeric (18,0) null) ");
				stringBuilder.AppendLine(" Declare @CTypeID int,@Cname varchar(250),@CCode varchar(50),@Disc numeric (18,4),@PCode varchar(2),@Comments varchar(250),@readonly Varchar(50),@sortid Numeric(10,0),@Default_type bit,@Earningpoint numeric(18,0) ");
				stringBuilder.AppendLine(" declare CType cursor  for");
				stringBuilder.AppendLine(" SELECT     member_type_id, field_name,field_code,discount_percentage, percentage_code,comments, isNull(readonly,0), sort_order , isnull(default_type, 0), EarningPointsPercentage from tblDefMemberTypes ");
				stringBuilder.AppendLine(" open CType ");
				stringBuilder.AppendLine(" fetch next from CType ");
				stringBuilder.AppendLine(" into @CTypeID,@Cname,@CCode,@Disc,@PCode,@Comments ,@readonly,@sortid ,@Default_type,@Earningpoint ");
				stringBuilder.AppendLine(" WHILE @@FETCH_STATUS = 0 ");
				stringBuilder.AppendLine(" BEGIN ");
				stringBuilder.AppendLine(" insert into #tblTempCType ");
				stringBuilder.AppendLine(" Select @CTypeID,@Cname,@CCode,Line_Item_ID,@Disc,@PCode,@Comments ,@readonly,@sortid ,@Default_type,@Earningpoint from tbldeflineitems ");
				stringBuilder.AppendLine(" fetch next from CType ");
				stringBuilder.AppendLine(" into @CTypeID,@Cname,@CCode,@Disc,@PCode,@Comments ,@readonly,@sortid ,@Default_type,@Earningpoint ");
				stringBuilder.AppendLine(" End ");
				stringBuilder.AppendLine(" Close CType ");
				stringBuilder.AppendLine(" deallocate CType ");
				stringBuilder.AppendLine(" select * from #tblTempCType order by [Customer Type Name] ");
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(stringBuilder.ToString(), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString());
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

	public bool Deletecomments()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefMemberTypes SET comments = N'' where comments is not Null or comments <> '' ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			CustomerType customerType = new CustomerType();
			customerType.ActivityLog.SQLType = "Update";
			customerType.ActivityLog.TableName = "tblDefMemberTypes";
			customerType.ActivityLog.SQL = text;
			customerType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(customerType.ActivityLog, sqlTransaction);
			customerType.ActivityLog.SQLType = "Update";
			customerType.ActivityLog.TableName = "tblDefMemberTypes";
			customerType.ActivityLog.SQL = text;
			customerType.ActivityLog.ShopID = -1;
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

	public DataTable GetAllCategoryType(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  cboID [Category Type ID] , " + global::Utility.Utility.gstrSystemLanguage + "  AS [Category Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'CboCategoryType' ORDER BY [Sort Order] ,  [Category Type Name]";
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

	public DataTable GetAllLoadCustomers(int MemberTypeID)
	{
		try
		{
			object obj = "SELECT tblMemberInfo.member_id AS [Member ID], tblMemberInfo.shop_id AS [Shop ID], tblMemberInfo.member_no AS [Member No],tblDefShops.shop_code AS [Shop Code], tblMemberInfo.member_name AS [Member Name], tblMemberInfo.start_date AS [Start Date], tblMemberInfo.expiry_date AS [Expiry Date]  FROM tblMemberInfo INNER JOIN tblCampaignMembers ON tblMemberInfo.member_id = tblCampaignMembers.member_id AND tblMemberInfo.Shop_ID = tblCampaignMembers.Shop_ID INNER JOIN tblDefMemberTypes ON tblCampaignMembers.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN tblDefShops ON tblDefShops.shop_id = tblmemberInfo.shop_id WHERE tblCampaignMembers.Member_Type_Id = " + Conversions.ToString(MemberTypeID) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(obj), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("LoadCustomers");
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

	public object IsValidRedCardType(CustomerType objCustomerType)
	{
		try
		{
			string text = "select member_type_id from tblDefMemberTypes  WHERE IsRedCardType = 1 ";
			if (objCustomerType.customer_type_id != 0)
			{
				text = text + " AND member_type_id <> '" + Conversions.ToString(objCustomerType.customer_type_id) + "'";
			}
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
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
	}

	public bool IsAutoActivateType(string FieldName)
	{
		try
		{
			object obj = "select IsAutoActivate from tblDefMemberTypes where Field_Name = '" + FieldName + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(obj), SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "True", TextCompare: true) == 0) ? true : false)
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

	public bool isUniqueMobileNo(string FieldName, Customer objCustomer = null)
	{
		try
		{
			object obj = "select phone_Mobile from tblMemberInfo where phone_Mobile = '" + FieldName + "' ";
			if (objCustomer != null)
			{
				obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "AND  not (shop_id = "), objCustomer.Shop.ShopID), " and  Member_id = "), objCustomer.MemberID), " )  ");
			}
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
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
	}
}
